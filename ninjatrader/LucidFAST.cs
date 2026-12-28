#region Using declarations
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using NinjaTrader.Cbi;
using NinjaTrader.Data;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.Indicators;
#endregion

// =====================================================================================================
//  LucidFAST v4.7 - one micro MNQ on a Lucid Flex 25K - NinjaTrader 8. SIMULATION ACCOUNT FIRST.
//  Past results only, no financial advice. Some comments below name older research scripts that are not part of this repository.
//  This version has not run in a real NinjaTrader yet, only in the replay of desk/botcheck.py.
//
//  CHART    MNQ (current contract), 1-MINUTE bars, trading hours "CME US Index Futures ETH", 60 days to load.
//  MODES    OneMicroEval / OneMicroFunded             noise band + morning breakout (TRADING_PLAN.md)
//           OneMicroDriveEval / OneMicroDriveFunded   the same plus the opening drive, breakout until 15:00
//           Custom                                    the values in the properties
//           all others                                older plans with $200 to $650 a trade. LOCKED unless "Unlock the old modes" is ticked:
//                                                     in a replay of 2026 the four old evaluation modes lost 64 of 100 accounts, one micro 41.
//  RULES    Always one micro, one position at a time, at most $280 risk a trade, day stop $550, flat at 16:00 New York. The profit at which
//           the day ends comes from the account's balance every morning at 09:30.
//    Noise     10:00-15:30, every 30 minutes on 5-minute bars: close outside the noise area and beyond VWAP -> market entry, stop 0.25%,
//              exit at a check when price is back inside or across VWAP.
//    Breakout  09:35-10:35 (15:00 with the drive). Stop entries at the 09:30 open +/- 0.5 x yesterday's 09:30-16:00 range, stop at the
//              open, target the same distance further. Not after a day with a range above 1%.
//    Drive     Price never goes more than 0.05% against the 09:30 open until 09:44 and is at least 0.15% away from it by then: go with it
//              at 09:45, stop two ticks behind those 15 minutes, out at 16:00.
//    MMZ, ICT  Only in the old modes and in Custom.
//  ACCOUNT  The bot sees from the balance when the evaluation is passed or lost and when a payout is ready or has left, and stops or rests.
//           State: Documents\NinjaTrader 8\LucidFAST_state\<account>.txt. Starting on an account in progress: put its numbers in group 11.
//  GUARDS   Daily loss: no trade that could take the day past -$550 (Lucid's limit is $600). Hedge: no position opposite to another account
//           whose name starts with "LF", because Lucid forbids that. A position that belongs to no trade is closed within two minutes.
//  PHONE    With an ntfy topic URL in Documents\NTMonitor\phone_url.txt the bot sends its plan, entries and exits to your phone.
// =====================================================================================================
namespace NinjaTrader.NinjaScript.Strategies
{
    public enum LucidFastMode { Eval, EvalSteady, Funded, Custom, Eval1M, Funded1M, EvalHighPass, FundedSafe, FundedBalanced, OneMicroEval, OneMicroFunded, OneMicroDriveEval, OneMicroDriveFunded }
    public enum LucidDrawSource { AutoOnly, HisLinesElseAuto, HisLinesPlusAuto, HisLinesOnly }
    public enum LucidMmzStyle { Auto, TurnLondon, BreakAndGo, TurnAll }

    // <shadow> plain C# (no NinjaTrader types) - also compiled by the offline test that compares it with the Node backtest.
    // Shadow trades of the two MMZ styles (no orders), with the same fills and exits as the backtest (mmz2.js + ict.js execDay):
    // stop entries fill at the trigger (or the bar open if it gapped past), market entries at the next bar open; a bar that
    // touches the stop exits there first; targets need 1 tick through; breakeven at +1R; out at the 15:59 close; 1 point cost.
    public class LucidMmzShadowTrade
    {
        public bool Open;
        public int Dir;
        public double E, Stop, Tgt, R, Cur, Mfe, Rmul;
        private bool beOn;
        public void Reset() { Open = false; Rmul = 0; }
        public void Start(int dir, double e, double stop, double tgt)
        {
            Dir = dir; E = e; Stop = stop; Tgt = tgt; R = dir * (e - stop); Cur = stop; Mfe = 0; beOn = false; Open = R > 0;
        }
        public void CloseAt(double x) { if (!Open) return; Rmul += (Dir * (x - E) - 1.0) / R; Open = false; }
        public void Bar(double o, double h, double l, double c, bool fillBar, bool last)
        {
            if (!Open) return;
            if (!fillBar)
            {
                if (Dir > 0 ? o <= Cur : o >= Cur) { CloseAt(o); return; }
                if (!double.IsNaN(Tgt) && (Dir > 0 ? o >= Tgt : o <= Tgt)) { CloseAt(o); return; }
            }
            if (Dir > 0 ? l <= Cur : h >= Cur) { CloseAt(Cur); return; }
            if (!fillBar && !double.IsNaN(Tgt) && (Dir > 0 ? h >= Tgt + 0.25 : l <= Tgt - 0.25)) { CloseAt(Tgt); return; }
            Mfe = Math.Max(Mfe, !fillBar ? (Dir > 0 ? h - E : E - l) : Dir * (c - E));
            if (!beOn && Mfe >= R) { beOn = true; Cur = E; }
            if (last) CloseAt(c);
        }
    }
    public class LucidMmzStyles
    {
        public readonly LucidMmzShadowTrade Turn = new LucidMmzShadowTrade(), Brk = new LucidMmzShadowTrade();
        public bool Active;
        public const double MaxRiskPts = 300.0 / 0.7 / 2.0;    // the backtest ($300 risk) skips a trade when 1 micro risks more
        private readonly List<double> lv = new List<double>();
        private double o930, pct, tol, conf, buf, bConf, bBuf, upExt, dnExt, hi, lo, prevC, pStop, pTgt;
        private bool upOn, dnOn, turnDone, brkDone, brkPend;
        private int lonPat, pDir;
        public void BeginDay(double open930, List<double> levels, int london, double tolPct, double confPct, double bufPct, double brkConfPct, double brkBufPct)
        {
            lv.Clear(); foreach (double v in levels) if (!double.IsNaN(v) && !double.IsInfinity(v)) lv.Add(v);
            o930 = open930; pct = open930 / 100.0; tol = tolPct * pct; conf = confPct * pct; buf = bufPct * pct; bConf = brkConfPct * pct; bBuf = brkBufPct * pct;
            upOn = dnOn = turnDone = brkDone = brkPend = false; hi = double.NegativeInfinity; lo = double.PositiveInfinity; prevC = double.NaN;
            lonPat = london; Turn.Reset(); Brk.Reset(); Active = lv.Count > 0 && open930 > 0;
        }
        private double Next(int dir, double e, double r)
        {
            double best = double.NaN;
            foreach (double v in lv) if (dir * (v - e) >= r) best = double.IsNaN(best) ? v : (dir > 0 ? Math.Min(best, v) : Math.Max(best, v));
            return best;
        }
        private void OpenTurn(int dir, double trig, double ext, double o, double h, double l, double c, bool last)
        {
            double stop = ext - dir * buf, rp = dir * (trig - stop);
            if (rp > MaxRiskPts || rp <= 0) return;
            double tgt = Next(dir, trig, rp);
            double e = dir > 0 ? Math.Max(trig, o) : Math.Min(trig, o);
            Turn.Start(dir, e, stop, tgt);
            if (Turn.Open) Turn.Bar(o, h, l, c, true, last);
        }
        // one RTH 1-minute bar (oMin = New York minute of the bar OPEN, 570 = 09:30 ... 959 = 15:59)
        public void Bar(int oMin, double o, double h, double l, double c)
        {
            if (!Active || oMin < 570 || oMin > 959) return;
            bool last = oMin == 959;
            if (brkPend) { brkPend = false; Brk.Start(pDir, o, pStop, pTgt); if (Brk.Open) Brk.Bar(o, h, l, c, true, last); }
            else if (Brk.Open) Brk.Bar(o, h, l, c, false, last);
            if (Turn.Open) Turn.Bar(o, h, l, c, false, last);
            if (!turnDone && oMin <= 600)
            {
                if (upOn && l <= upExt - conf) { turnDone = true; if (lonPat == -1) OpenTurn(-1, upExt - conf, upExt, o, h, l, c, last); }
                if (!turnDone && dnOn && h >= dnExt + conf) { turnDone = true; if (lonPat == 1) OpenTurn(1, dnExt + conf, dnExt, o, h, l, c, last); }
                if (!turnDone)
                {
                    foreach (double v in lv)
                    {
                        if (v > o930 && h >= v - tol && hi < v - tol) { upExt = upOn ? Math.Max(upExt, h) : h; upOn = true; }
                        if (v < o930 && l <= v + tol && lo > v + tol) { dnExt = dnOn ? Math.Min(dnExt, l) : l; dnOn = true; }
                    }
                    if (upOn) upExt = Math.Max(upExt, h);
                    if (dnOn) dnExt = Math.Min(dnExt, l);
                    hi = Math.Max(hi, h); lo = Math.Min(lo, l);
                    if (oMin == 600) turnDone = true;
                }
            }
            if (!brkDone && oMin <= 599)
            {
                int bd = 0; double bv = 0;
                foreach (double v in lv)
                {
                    if (v > o930 && c > v + bConf && (oMin == 570 || prevC <= v + bConf)) { bv = v; bd = 1; }
                    else if (v < o930 && c < v - bConf && (oMin == 570 || prevC >= v - bConf)) { bv = v; bd = -1; }
                }
                if (bd != 0)
                {
                    brkDone = true;
                    double stop0 = bv - bd * bBuf, rr = Math.Max(bd * (c - stop0), 0.05 * pct);
                    double tg = Next(bd, c, rr); if (double.IsNaN(tg)) tg = c + bd * 2 * rr;
                    if (rr <= MaxRiskPts) { brkPend = true; pDir = bd; pStop = c - bd * rr; pTgt = tg; }
                }
            }
            prevC = c;
        }
        public void EndDay(double lastClose) { if (Turn.Open) Turn.CloseAt(lastClose); if (Brk.Open) Brk.CloseAt(lastClose); brkPend = false; Active = false; }
    }
    // </shadow>

    // <plan1m> plain C# (no NinjaTrader types) - also compiled by the offline test that compares it with the Node backtest
    // (m1_plan.js). The one-month plan: which modules, risk and daily cap to use today, from the account's balance (profit
    // since the start), best day, days of $100+ and eval attempt. Lucid 25K Flex rules as in the backtest (ict.js).
    public class LucidDay1M
    {
        public bool Mmz, Vb, Nm, Ict, BreakAndGo, TurnLondon, Off;
        public double Risk, DayLoss, Cap;
        public string Phase = "";
    }
    // Account size (v4.4): the eval plans were built for the 25K Flex. On a 50K Flex (start balance 50000) the eval rules are
    // target $3,000, max loss $2,000, daily loss $1,200, and every dollar amount of the eval plan is multiplied by Sc = 1.5
    // (plan50_lab.js). The funded plans always use the 25K numbers.
    public class LucidSize
    {
        public double Target = 1250, Mll = 1000, Dll = 600, Sc = 1;
        public string Name = "25K";
        public static readonly LucidSize K25 = new LucidSize();
        public static LucidSize For(double startBalance)
        {
            if (startBalance >= 49999) return new LucidSize { Target = 3000, Mll = 2000, Dll = 1200, Sc = 1.5, Name = "50K" };
            return K25;
        }
        public double D(double usd) { return Math.Round(usd * Sc); }
    }
    public static class LucidPlan1M
    {
        public static readonly double[] EvalCaps = { 100, 150, 200, 250, 300, 350, 400, 450, 500, 550, 625 };
        public static readonly double[] FundCaps = { 100, 150, 200, 300, 400, 500, 625 };
        public const double Target = 1250, ResetAt = -300, PhaseB = 800, PayoutBal = 1000;
        // Lucid eval consistency rule: best day <= cons x total profit (cons 0.4 = Lucid standard, 0.5 = paid add-on).
        // Pass = profit >= max($1,250, best day / cons). The biggest day the plan allows is cons x $1,250 ($500 at 40%,
        // $625 at 50%), so the eval can still pass at $1,250.
        public static double Need(double best, double cons) { return Need(best, cons, LucidSize.K25); }
        public static double Need(double best, double cons, LucidSize z) { return Math.Max(z.Target, best / cons); }
        public static double MaxDay(double cons) { return MaxDay(cons, LucidSize.K25); }
        public static double MaxDay(double cons, LucidSize z) { return Math.Min(z.D(625), cons * z.Target); }
        // the day stops at what is still needed to pass, max MaxDay
        public static double EvalCap(double bal, double best, double cons) { return EvalCap(bal, best, cons, LucidSize.K25); }
        public static double EvalCap(double bal, double best, double cons, LucidSize z)
        {
            double x = Math.Min(MaxDay(cons, z), Need(best, cons, z) - bal + 25);
            foreach (double c in EvalCaps) if (z.D(c) >= x) return z.D(c);
            return MaxDay(cons, z);
        }
        public static double NeedCap(double bal)
        {
            double x = PayoutBal - bal + 25;
            foreach (double c in FundCaps) if (c >= x) return c;
            return 0;
        }
        public static LucidDay1M Eval(int attempt, double bal, double best, double cons) { return Eval(attempt, bal, best, cons, LucidSize.K25); }
        public static LucidDay1M Eval(int attempt, double bal, double best, double cons, LucidSize z)
        {
            LucidDay1M d = new LucidDay1M();
            d.Risk = z.D(650); d.DayLoss = z.D(600); d.Cap = EvalCap(bal, best, cons, z); d.Mmz = true; d.Vb = true; d.Ict = true;
            if (attempt <= 1) { d.Nm = true; d.Phase = "first eval: all 4 modules (MMZ Auto)"; }
            else { d.BreakAndGo = true; d.Phase = "eval after a reset (attempt " + attempt + "): MMZ break & go + breakout + ICT"; }
            return d;
        }
        public static LucidDay1M Funded(double bal, int qual)
        {
            LucidDay1M d = new LucidDay1M();
            d.Risk = 400; d.DayLoss = 400; d.Mmz = true; d.Vb = true; d.Ict = true;
            if (qual >= 5 && bal < PayoutBal) { d.Nm = true; d.Cap = NeedCap(bal); d.Phase = "funded, 5 days of $100+ done: all 4 modules, the day stops at +$1,000"; }
            else if (bal >= PhaseB) { d.BreakAndGo = true; d.Cap = 150; d.Phase = "funded, balance +$800 or more: break & go + breakout + ICT, the day stops at +$150"; }
            else { d.Nm = true; d.Phase = "funded, balance below +$800: all 4 modules, no daily cap"; }
            return d;
        }

        // ---- HIGH-PASS plan (modes EvalHighPass / FundedSafe): more evals pass and fewer funded accounts are blown; the first
        // payout comes later (mostly month 2-3). Backtest m2_*.js.
        public const double HpProtectRoom = 400, HpLateDay = 12, SafePhaseB = 600;
        // day cap on the $100..$625 grid of the $150 / $300 settings
        public static double EvalCapSmall(double bal, double best, double cons) { return EvalCapSmall(bal, best, cons, LucidSize.K25); }
        public static double EvalCapSmall(double bal, double best, double cons, LucidSize z)
        {
            double x = Math.Min(MaxDay(cons, z), Need(best, cons, z) - bal + 25);
            foreach (double c in FundCaps) if (z.D(c) >= x) return z.D(c);
            return MaxDay(cons, z);
        }
        // first eval: MMZ London turn + breakout + noise + ICT at $300; $150 when the balance is within $400 of the max-loss
        // line; $650 from the 13th trading day of the eval on. After a reset: the same as the one-month plan.
        // (50K: every dollar amount x 1.5 - $450 / $225 within $600 of the line / $975.)
        public static LucidDay1M EvalHP(int attempt, double bal, double best, double room, int day, double cons) { return EvalHP(attempt, bal, best, room, day, cons, LucidSize.K25); }
        public static LucidDay1M EvalHP(int attempt, double bal, double best, double room, int day, double cons, LucidSize z)
        {
            if (attempt >= 2) return Eval(attempt, bal, best, cons, z);
            LucidDay1M d = new LucidDay1M();
            d.Mmz = true; d.TurnLondon = true; d.Vb = true; d.Nm = true; d.Ict = true;
            double risk = 300;
            if (day >= HpLateDay) risk = 650;
            if (room < z.D(HpProtectRoom)) risk = 150;
            d.Risk = z.D(risk); d.DayLoss = z.D(risk == 150 ? 300 : 600);
            d.Cap = risk == 650 ? EvalCap(bal, best, cons, z) : EvalCapSmall(bal, best, cons, z);
            d.Phase = "high-pass first eval (day " + (day + 1) + "): MMZ London turn + breakout + noise + ICT, $" + d.Risk
                + (risk == 150 ? " (close to the max-loss line)" : risk == 650 ? " (day 13 or later)" : "")
                + (z.Sc != 1 ? " [" + z.Name + " eval]" : "");
            return d;
        }
        // funded: breakout + noise + ICT (no MMZ), $200; below +$600 day stop $400, no cap; +$600 or more day stop $200 and the
        // day stops at +$150; 5 days of $100+ but below +$1,000: the day stops at +$1,000.
        // ---- FundedBalanced (2026-11-21, goal "at least 2 payouts out of 5 accounts bought one per week"; m2_five*.js):
        // below +$600 MMZ London turn + breakout + noise + ICT at $300, daily stop $600, no cap; +$600 or more break & go +
        // breakout + ICT at $200, daily stop $200, the day stops at +$150; 5 days of $100+ but below +$1,000: the first mix
        // with the day stopping at +$1,000. Meant to follow Eval1M.
        public static LucidDay1M FundedBalanced(double bal, int qual)
        {
            LucidDay1M d = new LucidDay1M();
            d.Mmz = true; d.Vb = true; d.Ict = true;
            if (qual >= 5 && bal < PayoutBal) { d.TurnLondon = true; d.Nm = true; d.Risk = 300; d.DayLoss = 600; d.Cap = NeedCap(bal); d.Phase = "balanced funded, 5 days of $100+ done: MMZ London turn + breakout + noise + ICT $300, the day stops at +$1,000"; }
            else if (bal >= SafePhaseB) { d.BreakAndGo = true; d.Risk = 200; d.DayLoss = 200; d.Cap = 150; d.Phase = "balanced funded, balance +$600 or more: break & go + breakout + ICT $200, the day stops at +$150"; }
            else { d.TurnLondon = true; d.Nm = true; d.Risk = 300; d.DayLoss = 600; d.Phase = "balanced funded, balance below +$600: MMZ London turn + breakout + noise + ICT $300, daily stop $600"; }
            return d;
        }
        public static LucidDay1M FundedSafe(double bal, int qual)
        {
            LucidDay1M d = new LucidDay1M();
            d.Vb = true; d.Nm = true; d.Ict = true; d.Risk = 200;
            if (qual >= 5 && bal < PayoutBal) { d.DayLoss = 400; d.Cap = NeedCap(bal); d.Phase = "safe funded, 5 days of $100+ done: breakout + noise + ICT $200, the day stops at +$1,000"; }
            else if (bal >= SafePhaseB) { d.DayLoss = 200; d.Cap = 150; d.Phase = "safe funded, balance +$600 or more: breakout + noise + ICT $200, the day stops at +$150"; }
            else { d.DayLoss = 400; d.Phase = "safe funded, balance below +$600: breakout + noise + ICT $200, day stop $400"; }
            return d;
        }
        // ---- ONE MICRO (modes OneMicroEval / OneMicroFunded, v4.5; TRADING_PLAN.md, tested by desk/run.py and desk/botcheck.py):
        // breakout + noise band with always one micro. Eval: the day stops at what is still needed, in steps of $50, at most
        // $500 (40%). Funded: no cap below +$400, from there the day stops at +$150.
        public static LucidDay1M OneMicroEval(double bal, double best, double cons)
        {
            LucidDay1M d = OneMicroFunded(0);
            d.Cap = Math.Max(50, Math.Min(MaxDay(cons), Math.Ceiling((Need(best, cons) - bal) / 50 - 1e-9) * 50));
            return d;
        }
        public static LucidDay1M OneMicroFunded(double bal)
        {
            LucidDay1M d = new LucidDay1M();
            d.Vb = true; d.Nm = true; d.Risk = 280; d.DayLoss = 550; d.Cap = bal < 400 ? 0 : 150; d.Phase = "one micro, breakout + noise band";
            return d;
        }
    }
    // The account rules of the backtest driven by daily results (pnl, and the day's lowest point including open trades).
    // Used while NinjaTrader replays history (and when the live account balance cannot be read), and by the offline test.
    public class LucidAcct1M
    {
        public bool IsFunded, Locked;
        public double Bal, Hi, Floor = -1000, Best, Cyc, Cons = 0.5;
        public int Qual, Attempt = 1, Payouts, Day;
        public int Plan;          // 0 = one-month plan (Eval1M / Funded1M), 1 = high-pass plan (EvalHighPass / FundedSafe),
                                  // 2 = Eval1M followed by FundedBalanced, 3 = one micro (OneMicroEval / OneMicroFunded)
        public LucidSize Z = LucidSize.K25;   // eval account size (v4.4); funded always 25K
        public void NewEval(int attempt) { IsFunded = false; Bal = 0; Hi = 0; Floor = -Z.Mll; Best = 0; Cyc = 0; Qual = 0; Locked = false; Attempt = attempt; Day = 0; }
        public void NewFunded() { IsFunded = true; Bal = 0; Hi = 0; Floor = -1000; Best = 0; Cyc = 0; Qual = 0; Locked = false; Day = 0; }
        public LucidDay1M Today()
        {
            if (Plan == 3) return IsFunded ? LucidPlan1M.OneMicroFunded(Bal) : LucidPlan1M.OneMicroEval(Bal, Best, Cons);
            if (IsFunded) return Plan == 2 ? LucidPlan1M.FundedBalanced(Bal, Qual) : Plan == 1 ? LucidPlan1M.FundedSafe(Bal, Qual) : LucidPlan1M.Funded(Bal, Qual);
            return Plan == 1 ? LucidPlan1M.EvalHP(Attempt, Bal, Best, Bal - Floor, Day, Cons, Z) : LucidPlan1M.Eval(Attempt, Bal, Best, Cons, Z);
        }
        // returns "pass", "fail", "reset" (eval) or "payout", "blown" (funded), or ""
        public string EndDay(double pnl, double low)
        {
            Day++;
            if (!IsFunded)
            {
                if (low <= -Z.Dll) { pnl = -Z.Dll; low = -Z.Dll; }
                if (Bal + low <= Floor) return "fail";
                Bal += pnl; if (pnl > Best) Best = pnl;
                if (Bal <= Floor) return "fail";
                if (Bal > Hi) { Hi = Bal; Floor = Math.Min(Hi - Z.Mll, 100); }
                if (Bal >= LucidPlan1M.Need(Best, Cons, Z)) return "pass";
                if (Plan != 3 && Attempt >= 2 && Bal <= Z.D(LucidPlan1M.ResetAt)) return "reset";
                return "";
            }
            if (!Locked && low <= -600) { pnl = -600; low = -600; }
            if (Bal + low <= Floor) return "blown";
            Bal += pnl; Cyc += pnl; if (pnl >= 100) Qual++;
            if (Bal <= Floor) return "blown";
            if (!Locked && Bal > Hi) { Hi = Bal; Floor = Math.Min(Hi - 1000, 100); if (Floor >= 100) Locked = true; }
            double req = Math.Min(0.5 * Bal, 1000);
            if (Qual >= 5 && Cyc > 0 && Bal >= 1000 && req >= 500) { Bal -= req; Payouts++; Floor = 100; Locked = true; Qual = 0; Cyc = 0; return "payout"; }
            return "";
        }
    }
    // </plan1m>

    // <hedgerule> pure rule of the hedge guard (no NinjaTrader types; tested offline by hedge_rule_test.js)
    public class LucidGuardPos { public string Acct; public string Root; public int Qty; }   // Qty: + long, - short contracts
    public static class LucidHedgeRule
    {
        public static readonly string[] IndexRoots = new string[] { "NQ", "MNQ", "ES", "MES", "YM", "MYM", "RTY", "M2K" };
        public static bool IsIndex(string root) { return root != null && Array.IndexOf(IndexRoots, root.Trim().ToUpperInvariant()) >= 0; }
        // account name starts with one of the prefixes (comma / semicolon / space separated; empty = "LF", every Lucid account)
        public static bool Watched(string name, string prefixes)
        {
            if (string.IsNullOrEmpty(name)) return false;
            string list = string.IsNullOrWhiteSpace(prefixes) ? "LF" : prefixes;
            foreach (string p in list.Split(new char[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
                if (name.StartsWith(p.Trim(), StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
        public static string Mask(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            return name.Length > 8 ? name.Substring(0, 3) + "..." + name.Substring(name.Length - 4) : name;
        }
        // the first watched OTHER account that holds the opposite side of an index future (dir +1 = long, -1 = short), or null
        public static string Opposite(int dir, string own, string prefixes, IEnumerable<LucidGuardPos> held)
        {
            if (dir == 0 || held == null) return null;
            foreach (LucidGuardPos p in held)
            {
                if (p == null || p.Qty == 0 || !IsIndex(p.Root) || !Watched(p.Acct, prefixes)) continue;
                if (!string.IsNullOrEmpty(own) && string.Equals(p.Acct, own, StringComparison.OrdinalIgnoreCase)) continue;
                if (Math.Sign(p.Qty) == -Math.Sign(dir))
                    return Mask(p.Acct) + " is " + (p.Qty > 0 ? "long " : "short ") + Math.Abs(p.Qty) + " " + p.Root.Trim().ToUpperInvariant();
            }
            return null;
        }
    }
    // </hedgerule>

    public class LucidFAST : Strategy
    {
        private class DayLv
        {
            public DateTime Date;
            public double FH = double.NaN, FL = double.NaN, RH = double.NaN, RL = double.NaN, RC = double.NaN;
            public double AH = double.NaN, AL = double.NaN, LH = double.NaN, LL = double.NaN;
            public double NH = double.NaN, NL = double.NaN, OH = double.NaN, OL = double.NaN;
            public double MOpen = double.NaN, O830 = double.NaN;
        }

        private const string MmzLongName = "MMZ Long", MmzShortName = "MMZ Short", VbLongName = "VB Long", VbShortName = "VB Short";
        private const string NmLongName = "NM Long", NmShortName = "NM Short", IctLongName = "ICT Long", IctShortName = "ICT Short", OdLongName = "OD Long", OdShortName = "OD Short";
        private const string StopName = "X Stop", TargetName = "X Target", CloseName = "X Close", DupName = "X Dup";

        // effective settings (from the mode)
        private bool useMmz, useVb, useNm, useIct;
        private double effRisk, effDayLoss, effDayProfit, effHardCap;

        private TimeZoneInfo nyTz;
        private SortedDictionary<DateTime, double> vix;
        private DateTime vixLoadedOn = DateTime.MinValue;
        private DayLv cur, prev;
        private readonly List<DayLv> hist = new List<DayLv>();
        private bool warned, rthStarted, skipToday, vixDay;
        private int ocoCount;
        private double dayPnl;

        // MMZ
        private bool mmzDone, armS, armL;
        private double o930 = double.NaN, mHi = double.NaN, mLo = double.NaN, upExt = double.NaN, dnExt = double.NaN;
        private readonly List<double> draws = new List<double>();
        private double trigS, trigL, stopS, stopL, tgtS, tgtL;
        private readonly Dictionary<DateTime, List<double>> hisLines = new Dictionary<DateTime, List<double>>();
        private bool hisToday;
        private double mTolPct = 0.02, mConfPct = 0.40;      // MMZ settings in use today (his lines or the automatic draws)
        private int mmzQty;
        private Order mmzLong, mmzShort;
        // MMZ v2: style of the day (0 none, 1 turn, 2 break & go), London filter, shadow history for Auto
        private LucidMmzStyle effStyle;
        private int todayStyle, lonPat;
        private bool allowS = true, allowL = true;
        private double brkPrevC = double.NaN, lastRthClose = double.NaN;
        private readonly LucidMmzStyles shadow = new LucidMmzStyles();
        private readonly List<double> shTurn = new List<double>(), shBrk = new List<double>();
        // phone alerts (ntfy URL from the property or Documents\NTMonitor\phone_url.txt)
        private string phoneUrl = "", mmzPlan = "";
        // one-month plan (Eval1M / Funded1M): today's settings come from the live account (or the replay account vAcct)
        private bool is1M, nmToday = true, shadowOn, real1M, stateCleared, eodDone;
        private readonly LucidAcct1M vAcct = new LucidAcct1M();
        private LucidSize size = LucidSize.K25;   // eval account size from "Account start balance" (v4.4); funded modes stay 25K
        private double dayLow, bal1M, best1M;
        private int attempt1M = 1, qual1M;
        private string plan1M = "";
        // breakout
        private bool vbDone, vbLive;
        private double vbBuy, vbSell, vbStopPts, vbTgtPts;
        private int vbQty;
        private Order vbLong, vbShort;
        // opening drive
        private bool useDrive, odDone = true;
        private double odOpen, odHi, odLo, odStop;
        private Order odOrder;
        // ICT (1-minute)
        private double orHigh, orLow, ictStopPx;
        private bool orReady, ictLongSeen, ictShortSeen, ictTaken;
        // noise band (5-minute series)
        private List<double>[] slots;
        private readonly List<KeyValuePair<int, double>> todayMoves = new List<KeyValuePair<int, double>>();
        private double nmOpen, nmPrevClose, nmLastClose, sumPV, sumV, nmStopPts;
        private DateTime nmDate = DateTime.MinValue;
        private bool nmActive;
        private Order nmOrder, ictOrder;

        // the open trade
        private string active = "";
        private int tDir, tQty, tFillBar = -1;
        private double tEntry = double.NaN, tStop = double.NaN, tTarget = double.NaN, tR = double.NaN, tMfe;
        private bool tBE;
        private Order stopOrder, targetOrder, closeOrder, dupOrder;
        private int orphanBars;      // minutes with a position that belongs to no trade
        private double dayStartCash = double.NaN;      // account cash at the start of the trading day (18:00 NY) or at the start
        // hedge guard (v4.3): watched accounts and the notes already sent today
        private readonly List<Account> guardWatch = new List<Account>();
        private readonly HashSet<string> guardSaid = new HashSet<string>();

        private static readonly int[] NoTradeDays = new int[] { 20261126, 20261127, 20261224, 20261225, 20270101, 20270118,
            20270215, 20270326, 20270531, 20270618, 20270705, 20270906, 20271125, 20271126, 20271224 };

        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "LucidFAST v4.7 (the old modes are locked; OneMicroEval / OneMicroFunded = TRADING_PLAN.md, 60 days to load; OneMicroDriveEval / OneMicroDriveFunded = the same plus the opening drive; eval plans also for the 50K: start balance 50000): MMZ v2 + breakout + noise band + ICT in one account, one position at a time, with the high-pass plan (EvalHighPass / FundedSafe) and the one-month plan (Eval1M / Funded1M), plus the cross-account hedge guard. MNQ 1-minute, 380 days loaded. Sim first.";
                Name = "LucidFAST";
                Calculate = Calculate.OnBarClose;
                IsUnmanaged = true;
                IsExitOnSessionCloseStrategy = false;
                StartBehavior = StartBehavior.WaitUntilFlat;
                TimeInForce = TimeInForce.Day;
                RealtimeErrorHandling = RealtimeErrorHandling.StopCancelClose;
                BarsRequiredToTrade = 1;
                Mode = LucidFastMode.OneMicroEval;      // a freshly added bot trades the plan with one micro (before v4.5: Eval, $650 a trade)
                UnlockOldModes = false;
                UseMmz = true; UseBreakout = true; UseNoise = true; UseIct = true; UseDrive = false;
                RiskUsd = 650; DayLossUsd = 600; DayProfitUsd = 625; HardCapUsd = 600; MaxQty = 20;
                CommissionPerSide = 0.5;
                UseVixFilter = true; VixRatio = 1.05;
                LookDays = 14; BandMult = 1.0; StopPct = 0.25;
                IctLegBars = 45; IctTrailR = 2.0; IctTrailAfterR = 1.0; IctLastEntryMinute = 720; IctExitMinute = 955;
                EntryK = 0.5; StopR = 0.5; TargetR = 0.5;
                MmzTolPct = 0.02; MmzConfPct = 0.40; MmzStopBufPct = 0.01;
                DrawSource = LucidDrawSource.AutoOnly; DrawsFile = ""; MmzHisTolPct = 0.05; MmzHisConfPct = 0.25;
                MmzStyle = LucidMmzStyle.Auto; AutoDays = 250; AutoMinDays = 120; AutoFallback = LucidMmzStyle.BreakAndGo;
                BrkConfPct = 0.02; BrkStopPct = 0.10;
                PhoneAlerts = true; PhoneUrl = "";
                StartBalance = 25000; EvalAttempt = 1; StartBestDay = 0; StartQualDays = 0; StartEvalDays = 0; ResetState = false;
                EvalConsistencyPct = 40; DailyLossLimitUsd = 600; DllBufferUsd = 50;
                HedgeGuard = true; HedgeGuardAccounts = "LF";
            }
            else if (State == State.Configure)
            {
                AddDataSeries(BarsPeriodType.Minute, 5);
                if (Mode == LucidFastMode.Eval) { useMmz = true; useVb = true; useNm = true; useIct = true; effRisk = 650; effDayLoss = 600; effDayProfit = 625; effHardCap = 600; effStyle = LucidMmzStyle.Auto; }
                else if (Mode == LucidFastMode.EvalSteady) { useMmz = true; useVb = true; useNm = true; useIct = true; effRisk = 350; effDayLoss = 600; effDayProfit = 625; effHardCap = 600; effStyle = LucidMmzStyle.Auto; }
                else if (Mode == LucidFastMode.Funded) { useMmz = true; useVb = true; useNm = true; useIct = true; effRisk = 300; effDayLoss = 550; effDayProfit = 0; effHardCap = 550; effStyle = LucidMmzStyle.TurnLondon; }
                else if (Mode == LucidFastMode.Eval1M || Mode == LucidFastMode.Funded1M || Mode == LucidFastMode.EvalHighPass || Mode == LucidFastMode.FundedSafe || Mode == LucidFastMode.FundedBalanced || OneMicro())
                {
                    // starting values only - every morning at 09:30 the plan sets the modules, risk and caps for the day
                    is1M = true; useMmz = true; useVb = true; useNm = true; useIct = true; effStyle = LucidMmzStyle.Auto;
                    size = EvalMode() && !OneMicro() ? LucidSize.For(StartBalance) : LucidSize.K25;
                    if ((!EvalMode() || OneMicro()) && StartBalance >= 49999) Print("LucidFAST: WARNING - the funded plans and the one-micro plan are built for a 25K account; this one starts at " + StartBalance + ".");
                    effRisk = EvalMode() ? size.D(650) : 400; effDayLoss = EvalMode() ? size.D(600) : 400;
                    effDayProfit = EvalMode() ? size.D(625) : 0; effHardCap = size.D(600);
                    vAcct.Plan = OneMicro() ? 3 : Mode == LucidFastMode.FundedBalanced ? 2 : HighPass() ? 1 : 0;
                    vAcct.Cons = Cons();
                    vAcct.Z = size;
                    if (EvalMode()) effDayProfit = LucidPlan1M.MaxDay(Cons(), size);
                    if (EvalMode()) vAcct.NewEval(Math.Max(1, EvalAttempt)); else vAcct.NewFunded();
                    if (OneMicro()) { LucidDay1M d = vAcct.Today(); useMmz = d.Mmz; useIct = d.Ict; effRisk = effHardCap = d.Risk; effDayLoss = d.DayLoss; effDayProfit = d.Cap; }
                }
                else { useMmz = UseMmz; useVb = UseBreakout; useNm = UseNoise; useIct = UseIct; effRisk = RiskUsd; effDayLoss = DayLossUsd; effDayProfit = DayProfitUsd; effHardCap = HardCapUsd; effStyle = MmzStyle; }
                nmToday = useNm;
                useDrive = Mode == LucidFastMode.OneMicroDriveEval || Mode == LucidFastMode.OneMicroDriveFunded || (Mode == LucidFastMode.Custom && UseDrive);
                shadowOn = !OneMicro() && (is1M || (useMmz && effStyle == LucidMmzStyle.Auto));
            }
            else if (State == State.DataLoaded)
            {
                nyTz = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                slots = new List<double>[78];
                for (int i = 0; i < 78; i++) slots[i] = new List<double>();
                vix = new SortedDictionary<DateTime, double>();
                if (UseVixFilter && !OneMicro()) LoadVix();
                mTolPct = MmzTolPct; mConfPct = MmzConfPct;
                LoadHisLines();
                LoadPhoneUrl();
            }
            else if (State == State.Realtime && Locked()) Phone("LucidFAST is LOCKED", LockText());
            else if (State == State.Realtime)
            {
                dayStartCash = AcctCash();
                if (mmzLong != null) mmzLong = GetRealtimeOrder(mmzLong);
                if (mmzShort != null) mmzShort = GetRealtimeOrder(mmzShort);
                if (vbLong != null) vbLong = GetRealtimeOrder(vbLong);
                if (vbShort != null) vbShort = GetRealtimeOrder(vbShort);
                if (nmOrder != null) nmOrder = GetRealtimeOrder(nmOrder);
                if (ictOrder != null) ictOrder = GetRealtimeOrder(ictOrder);
                if (odOrder != null) odOrder = GetRealtimeOrder(odOrder);
                if (stopOrder != null) stopOrder = GetRealtimeOrder(stopOrder);
                if (targetOrder != null) targetOrder = GetRealtimeOrder(targetOrder);
                if (closeOrder != null) closeOrder = GetRealtimeOrder(closeOrder);
                if (dupOrder != null) dupOrder = GetRealtimeOrder(dupOrder);
                if (shadowOn)
                    Print("LucidFAST: MMZ style Auto has " + shTurn.Count + " days of shadow history" + (shTurn.Count < AutoMinDays ? " - TOO FEW, using " + AutoFallback + " until " + AutoMinDays + " (set Days to load >= 380)" : "")
                        + ". Last " + Math.Min(AutoDays, shTurn.Count) + " days: London turn " + SumLast(shTurn).ToString("0.0") + "R, break & go " + SumLast(shBrk).ToString("0.0") + "R.");
                // one-month plan started during the NY session (09:30-16:00): today's settings again, now from the live account
                DateTime nyNow = TimeZoneInfo.ConvertTime(DateTime.Now, nyTz);
                int nowMin = nyNow.Hour * 60 + nyNow.Minute;
                if (is1M && rthStarted && cur != null && nyNow.Date == cur.Date && nowMin >= 570 && nowMin < 960)
                {
                    bool off = skipToday;
                    Plan1M();
                    if (skipToday && !off) { CancelMmzEntries(); CancelVbEntries(); }
                    Print("LucidFAST: " + plan1M);
                }
                int nWatch = WatchAccounts(true);
                string guardTxt = HedgeGuard ? "Hedge guard on: watching " + nWatch + " other account(s) for opposite positions." : "Hedge guard OFF.";
                Print("LucidFAST started in " + Mode + " mode: MMZ " + (useMmz ? "on (" + effStyle + ")" : "off") + ", breakout " + (useVb ? "on" : "off")
                    + ", noise band " + (nmToday ? "on" : "off") + ", ICT " + (useIct ? "on" : "off") + ", risk $" + effRisk + ", daily stop $" + effDayLoss
                    + ", daily profit cap " + (effDayProfit > 0 ? "$" + effDayProfit : "off") + (is1M ? " (the one-month plan sets these every morning at 09:30 NY from the account)" : "") + "."
                    + (DailyLossLimitUsd > 0 ? " Daily loss guard: never past -$" + (DailyLossLimitUsd - DllBufferUsd) + " today (Lucid limit $" + DailyLossLimitUsd + "), counted from $" + Math.Round(dayStartCash, 2) + " cash." : "") + " " + guardTxt);
                Phone("LucidFAST started", Mode + " mode, MMZ " + (useMmz ? effStyle.ToString() : "off") + ", risk $" + effRisk + ", daily stop $" + effDayLoss
                    + (shadowOn ? ". Auto history: " + shTurn.Count + " days" + (shTurn.Count < AutoMinDays ? " (too few - load 380 days)" : "") : "")
                    + (is1M && plan1M.Length > 0 && rthStarted ? "\n" + plan1M : "") + "\n" + guardTxt);
            }
            else if (State == State.Terminated)
            {
                WatchAccounts(false);
            }
        }

        // ---------------------------------------------------------------- helpers
        private DateTime ToNy(DateTime t)
        {
            DateTime u = DateTime.SpecifyKind(t, DateTimeKind.Unspecified);
            return TimeZoneInfo.ConvertTime(u, Core.Globals.GeneralOptions.TimeZoneInfo, nyTz);
        }
        private static double MaxN(double a, double b) { return double.IsNaN(a) ? b : Math.Max(a, b); }
        private static double MinN(double a, double b) { return double.IsNaN(a) ? b : Math.Min(a, b); }
        private static int Wk(DateTime d) { int jd = (int)Math.Round((d.Date - new DateTime(1970, 1, 1)).TotalDays); return (int)Math.Floor((jd + 3) / 7.0); }
        private double Rnd(double price) { return Instrument.MasterInstrument.RoundToTickSize(price); }
        private bool Flat() { return active == "" && Position.MarketPosition == MarketPosition.Flat && !IsWorking(nmOrder) && !IsWorking(ictOrder) && !IsWorking(odOrder); }
        private void Log(string s) { if (State == State.Realtime) Print("LucidFAST " + Time[0].ToString("yyyy-MM-dd HH:mm") + ": " + s); }
        private void LoadPhoneUrl()
        {
            phoneUrl = "";
            if (!PhoneAlerts) return;
            try
            {
                if (!string.IsNullOrWhiteSpace(PhoneUrl)) phoneUrl = PhoneUrl.Trim();
                else
                {
                    string f = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NTMonitor", "phone_url.txt");
                    if (File.Exists(f)) phoneUrl = File.ReadAllText(f).Trim();
                }
                if (phoneUrl.Length > 0) ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }
            catch { phoneUrl = ""; }
        }
        // push a short message to the phone (ntfy) in the background; live trading only
        private void Phone(string title, string msg)
        {
            if (State != State.Realtime || string.IsNullOrEmpty(phoneUrl)) return;
            string url = phoneUrl, t = title, m = msg;
            Task.Run(() =>
            {
                try
                {
                    using (WebClient wc = new WebClient())
                    {
                        wc.Encoding = System.Text.Encoding.UTF8;
                        wc.Headers.Add("Title", t);
                        wc.UploadString(url, "POST", m);
                    }
                }
                catch { }
            });
        }

        // ---------------------------------------------------------------- hedge guard (v4.3, live only)
        // 1 = another watched account holds the opposite side of an index future, 0 = no, -1 = the accounts could not be read
        private int HedgeConflict(int dir, out string who)
        {
            who = "";
            if (!HedgeGuard || State != State.Realtime || dir == 0 || Account == null) return 0;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    List<LucidGuardPos> held = new List<LucidGuardPos>();
                    Account[] accts;
                    lock (Account.All) accts = Account.All.ToArray();
                    foreach (Account a in accts)
                    {
                        if (a == null || a == Account || a.Name == Account.Name || !LucidHedgeRule.Watched(a.Name, HedgeGuardAccounts)) continue;
                        Position[] ps;
                        lock (a.Positions) ps = a.Positions.ToArray();
                        foreach (Position p in ps)
                        {
                            if (p == null || p.Instrument == null || p.MarketPosition == MarketPosition.Flat) continue;
                            held.Add(new LucidGuardPos { Acct = a.Name, Root = p.Instrument.MasterInstrument.Name,
                                Qty = p.MarketPosition == MarketPosition.Long ? p.Quantity : -p.Quantity });
                        }
                    }
                    string opp = LucidHedgeRule.Opposite(dir, Account.Name, HedgeGuardAccounts, held);
                    if (opp == null) return 0;
                    who = opp;
                    return 1;
                }
                catch (Exception e) { who = "the other accounts could not be read (" + e.Message + ")"; }
            }
            return -1;
        }
        // true = do not send this entry (another account holds the opposite side, or the accounts could not be read)
        private bool HedgeBlocked(int dir, string what)
        {
            string who;
            if (HedgeConflict(dir, out who) == 0) return false;
            GuardNote(what + " skipped: " + who);
            return true;
        }
        // print + phone each new situation once a day
        private void GuardNote(string msg)
        {
            if (!guardSaid.Add(msg)) return;
            string me = Account != null ? LucidHedgeRule.Mask(Account.Name) : "";
            Print("LucidFAST hedge guard [" + me + "] " + DateTime.Now.ToString("HH:mm:ss") + ": " + msg);
            Phone("LucidFAST hedge guard", me + ": " + msg);
        }
        // live check at every 1-minute bar and on every position change of a watched account: cancel working entry orders that
        // would open the opposite side of another account, and close the open trade when another account now holds the opposite side
        private void HedgeSweep()
        {
            if (!HedgeGuard || State != State.Realtime) return;
            string who = "";
            if ((IsWorking(vbLong) && HedgeConflict(1, out who) != 0) || (IsWorking(vbShort) && HedgeConflict(-1, out who) != 0))
            { CancelVbEntries(); GuardNote("breakout orders cancelled: " + who); }
            if (IsWorking(mmzLong) && HedgeConflict(1, out who) != 0) { CancelOrder(mmzLong); GuardNote("MMZ buy stop cancelled: " + who); }
            if (IsWorking(mmzShort) && HedgeConflict(-1, out who) != 0) { CancelOrder(mmzShort); GuardNote("MMZ sell stop cancelled: " + who); }
            if (active != "" && Position.MarketPosition != MarketPosition.Flat && !IsWorking(closeOrder))
            {
                int d = Position.MarketPosition == MarketPosition.Long ? 1 : -1;
                if (HedgeConflict(d, out who) == 1) GuardExit(d, who);
            }
        }
        // close the open trade because another account holds the opposite side - only if this account really holds the strategy's
        // position (a trade already closed by hand must not turn into a new position)
        private void GuardExit(int d, string who)
        {
            int real = AccountQty();
            if (real == int.MinValue || real * d < Position.Quantity)
            {
                GuardNote("another account holds the opposite side (" + who + ") but this account's position ("
                    + (real == int.MinValue ? "unreadable" : real.ToString()) + ") is not the strategy's (" + (d * Position.Quantity) + ") - NOT closing, check it by hand");
                return;
            }
            GuardNote(active + (d > 0 ? " long" : " short") + " closed: " + who + " (Lucid: no opposite positions across accounts)");
            ExitNow("hedge guard");
        }
        // this account's real position in this contract: + long / - short contracts, int.MinValue = could not be read
        private int AccountQty()
        {
            try
            {
                Position[] ps;
                lock (Account.Positions) ps = Account.Positions.ToArray();
                foreach (Position p in ps)
                    if (p != null && p.Instrument != null && p.Instrument.FullName == Instrument.FullName)
                        return p.MarketPosition == MarketPosition.Long ? p.Quantity : p.MarketPosition == MarketPosition.Short ? -p.Quantity : 0;
                return 0;
            }
            catch { return int.MinValue; }
        }
        // subscribe to the position changes of the watched accounts (the guard then reacts within a second, not at the next bar)
        private int WatchAccounts(bool on)
        {
            try
            {
                lock (guardWatch)
                {
                    foreach (Account a in guardWatch) a.PositionUpdate -= OnOtherPosition;
                    guardWatch.Clear();
                    if (!on || !HedgeGuard || Account == null) return 0;
                    Account[] accts;
                    lock (Account.All) accts = Account.All.ToArray();
                    foreach (Account a in accts)
                        if (a != null && a != Account && a.Name != Account.Name && LucidHedgeRule.Watched(a.Name, HedgeGuardAccounts))
                        { a.PositionUpdate += OnOtherPosition; guardWatch.Add(a); }
                    return guardWatch.Count;
                }
            }
            catch (Exception e)
            {
                Print("LucidFAST hedge guard: could not subscribe to the other accounts (" + e.Message + "); it still checks at every bar and before every order.");
                return 0;
            }
        }
        private void OnOtherPosition(object sender, PositionEventArgs e)
        {
            if (State != State.Realtime) return;
            try { TriggerCustomEvent(o => HedgeSweep(), null); } catch { }
        }

        private double SumLast(List<double> a) { double s = 0; for (int i = Math.Max(0, a.Count - AutoDays); i < a.Count; i++) s += a[i]; return s; }
        // MMZ style of the day: 0 none, 1 turn (London), 2 break & go, 3 turn (all directions)
        private int PickStyle(out string why)
        {
            LucidMmzStyle st = effStyle;
            if (st == LucidMmzStyle.Auto)
            {
                if (shTurn.Count >= AutoMinDays)
                {
                    double sT = SumLast(shTurn), sB = SumLast(shBrk);
                    why = "Auto: last " + Math.Min(AutoDays, shTurn.Count) + " days London turn " + sT.ToString("0.0") + "R, break & go " + sB.ToString("0.0") + "R";
                    if (sB > Math.Max(0, sT)) return 2;
                    return sT > 0 ? 1 : 0;
                }
                st = AutoFallback;
                why = "Auto has only " + shTurn.Count + " days of history (needs " + AutoMinDays + "): using " + AutoFallback;
            }
            else why = st.ToString();
            return st == LucidMmzStyle.BreakAndGo ? 2 : st == LucidMmzStyle.TurnLondon ? 1 : st == LucidMmzStyle.TurnAll ? 3 : 0;
        }

        // ---------------------------------------------------------------- one-month plan: live account state
        // One file per account: the 09:30 balance of the last trading day, the highest balance, the best day, the days of
        // $100+ and the eval attempt. Status 0 = trading, 1 = eval passed, 2 = eval failed (waiting for a reset),
        // 3 = payout ready (waiting until the payout has left the account), 4 = it has left since yesterday's close: no trading today.
        private class State1M { public string Day = "", Start = ""; public double Cash, Hi, Best, End; public int Qual, Attempt = 1, Status, Off; }
        private bool EvalMode() { return Mode == LucidFastMode.Eval1M || Mode == LucidFastMode.EvalHighPass || Mode == LucidFastMode.OneMicroEval || Mode == LucidFastMode.OneMicroDriveEval; }
        private bool OneMicro() { return Mode == LucidFastMode.OneMicroEval || Mode == LucidFastMode.OneMicroFunded || Mode == LucidFastMode.OneMicroDriveEval || Mode == LucidFastMode.OneMicroDriveFunded; }
        // v4.7: an old plan without the unlock tick. The bot then does nothing at all, it also manages no open position.
        private bool Locked() { return !OneMicro() && Mode != LucidFastMode.Custom && !UnlockOldModes; }
        private string LockText()
        {
            return "The old mode " + Mode + " is locked, the bot places NO orders. Choose " + (Mode.ToString().StartsWith("Eval") ? "OneMicroDriveEval or OneMicroEval" : "OneMicroDriveFunded or OneMicroFunded") + " (TRADING_PLAN.md).";
        }
        private string NextMode() { return OneMicro() ? (useDrive ? "OneMicroDriveFunded" : "OneMicroFunded") : HighPass() ? "FundedSafe" : "FundedBalanced"; }
        private bool HighPass() { return Mode == LucidFastMode.EvalHighPass || Mode == LucidFastMode.FundedSafe; }
        private double Cons() { return Math.Max(10, Math.Min(100, EvalConsistencyPct)) / 100.0; }
        // trading days of the current eval attempt before today (the high-pass plan raises the risk from the 13th day on)
        private int EvalDay(State1M s)
        {
            DateTime st;
            if (!DateTime.TryParseExact(s.Start, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out st)) return s.Off;
            int n = 0; foreach (DayLv h in hist) if (h.Date >= st && h.Date < cur.Date) n++;
            return s.Off + n;
        }
        private string StatePath()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NinjaTrader 8", "LucidFAST_state");
            string name = Account != null ? Account.Name : "unknown";
            foreach (char ch in Path.GetInvalidFileNameChars()) name = name.Replace(ch, '_');
            return Path.Combine(dir, name + ".txt");
        }
        private State1M LoadState(double cash)
        {
            string path = StatePath();
            if (ResetState && !stateCleared) { stateCleared = true; try { if (File.Exists(path)) File.Delete(path); } catch { } }
            State1M s = new State1M();
            try
            {
                if (File.Exists(path))
                {
                    foreach (string raw in File.ReadAllLines(path))
                    {
                        int eq = raw.IndexOf('='); if (eq <= 0) continue;
                        string k = raw.Substring(0, eq).Trim(), v = raw.Substring(eq + 1).Trim();
                        double x; double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out x);
                        if (k == "day") s.Day = v; else if (k == "cash") s.Cash = x; else if (k == "hi") s.Hi = x; else if (k == "best") s.Best = x;
                        else if (k == "qual") s.Qual = (int)x; else if (k == "attempt") s.Attempt = Math.Max(1, (int)x); else if (k == "status") s.Status = (int)x;
                        else if (k == "end") s.End = x; else if (k == "start") s.Start = v; else if (k == "off") s.Off = (int)x;
                    }
                    return s;
                }
            }
            catch (Exception e) { Print("LucidFAST: could not read " + path + " (" + e.Message + "), starting from the settings."); }
            s.Cash = cash; s.Hi = Math.Max(cash, StartBalance); s.Best = StartBestDay; s.Qual = StartQualDays; s.Attempt = Math.Max(1, EvalAttempt); s.Off = Math.Max(0, StartEvalDays);
            Print("LucidFAST: new state for account " + (Account != null ? Account.Name : "?") + " (balance " + cash.ToString("0.00", CultureInfo.InvariantCulture)
                + ", best day $" + s.Best + ", $100 days " + s.Qual + ", eval attempt " + s.Attempt + ").");
            return s;
        }
        private void SaveState(State1M s)
        {
            try
            {
                string path = StatePath();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, "# LucidFAST one-month plan, account " + (Account != null ? Account.Name : "?") + " (delete this file, or set 'Forget the saved state', to start over)\r\n"
                    + "day=" + s.Day + "\r\ncash=" + s.Cash.ToString("0.00", CultureInfo.InvariantCulture) + "\r\nhi=" + s.Hi.ToString("0.00", CultureInfo.InvariantCulture)
                    + "\r\nbest=" + s.Best.ToString("0.00", CultureInfo.InvariantCulture) + "\r\nqual=" + s.Qual + "\r\nattempt=" + s.Attempt + "\r\nstatus=" + s.Status
                    + "\r\nend=" + s.End.ToString("0.00", CultureInfo.InvariantCulture) + "\r\nstart=" + s.Start + "\r\noff=" + s.Off + "\r\n");
            }
            catch (Exception e) { Print("LucidFAST: could not save the plan state (" + e.Message + ")."); }
        }
        // read the live account at 09:30 (once a trading day) and decide today's settings; false if the balance is not available
        private bool LiveDay(out LucidDay1M d)
        {
            d = null;
            double cash = 0;
            try { cash = Account.Get(AccountItem.CashValue, Currency.UsDollar); } catch { cash = 0; }
            if (!(cash > 0)) return false;
            State1M s = LoadState(cash);
            string today = cur.Date.ToString("yyyyMMdd", CultureInfo.InvariantCulture), ev = "";
            bool eval = EvalMode();
            if (s.Start == "") s.Start = today;
            if (s.Day != "" && s.Day != today)
            {
                double ch = cash - s.Cash; bool late = s.End > 0 && cash - s.End <= -400;     // late: the money left after yesterday's close
                if (s.Status == 4) s.Status = 0;
                if (eval && Math.Abs(cash - StartBalance) < 0.5 && Math.Abs(s.Cash - StartBalance) >= 0.5)
                { s.Attempt++; s.Best = 0; s.Hi = cash; s.Status = 0; s.Start = today; s.Off = 0; ev = "RESET noticed (balance back at the start): eval attempt " + s.Attempt + ". "; }
                else if (!eval && (late || (s.Status == 3 && ch <= -400)))      // Lucid pauses the account until the end of the trading day (18:00 to 17:00) in which a payout was requested
                { s.Qual = 0; s.Status = late ? 4 : 0; dayStartCash = cash; ev = "Payout noticed (balance -$" + Math.Round(late ? s.End - cash : -ch) + "): counting the $100 days again. " + (late ? "Lucid may have paused the account for today, so trading goes on tomorrow. " : ""); }
                else { if (ch > s.Best) s.Best = ch; if (ch >= 100) s.Qual++; }
            }
            if (s.Day != today) { s.Hi = Math.Max(s.Hi, cash); s.Day = today; s.Cash = cash; s.End = 0; }
            // the balance at this morning's snapshot (a restart later in the day does not count today's trades twice)
            double bal = s.Cash - StartBalance, hiBal = s.Hi - StartBalance, floor = Math.Min(hiBal - (eval ? size.Mll : 1000), 100);
            if (eval)
            {
                d = OneMicro() ? LucidPlan1M.OneMicroEval(bal, s.Best, Cons()) : HighPass() ? LucidPlan1M.EvalHP(s.Attempt, bal, s.Best, bal - floor, EvalDay(s), Cons(), size) : LucidPlan1M.Eval(s.Attempt, bal, s.Best, Cons(), size);
                if (bal >= LucidPlan1M.Need(s.Best, Cons(), size)) { d.Off = true; if (s.Status != 1) Phone("LucidFAST: EVAL PASSED", "Balance +$" + Math.Round(bal) + ". No more trading on this eval. " + (size.Sc != 1 ? "LucidFAST has no " + size.Name + " funded plan yet - do not attach it to the funded account until one is built." : "Run " + NextMode() + " on the funded account.")); s.Status = 1; }
                else if (bal <= floor) { d.Off = true; if (s.Status != 2) Phone("LucidFAST: EVAL FAILED", "Balance " + Math.Round(bal) + " (max loss reached). Reset the eval; the strategy trades again once the balance is back at the start."); s.Status = 2; }
                else if (s.Status != 0) s.Status = 0;
            }
            else
            {
                d = OneMicro() ? LucidPlan1M.OneMicroFunded(bal) : Mode == LucidFastMode.FundedBalanced ? LucidPlan1M.FundedBalanced(bal, s.Qual) : HighPass() ? LucidPlan1M.FundedSafe(bal, s.Qual) : LucidPlan1M.Funded(bal, s.Qual);
                if (s.Status >= 3) d.Off = true;
                else if (s.Qual >= 5 && bal >= LucidPlan1M.PayoutBal) { d.Off = true; s.Status = 3; Phone("LucidFAST: PAYOUT READY", "Balance +$" + Math.Round(bal) + " and " + s.Qual + " days of $100+. Request the payout now. No trading until it has left the account."); }
            }
            SaveState(s);
            bal1M = bal; best1M = s.Best; qual1M = s.Qual; attempt1M = s.Attempt;
            plan1M = ev + (eval ? "Eval attempt " + s.Attempt + ", balance " + (bal >= 0 ? "+$" : "-$") + Math.Round(Math.Abs(bal)) + ", best day $" + Math.Round(s.Best)
                + ", still needed $" + Math.Round(Math.Max(0, LucidPlan1M.Need(s.Best, Cons(), size) - bal)) + " (consistency " + EvalConsistencyPct + "%" + (size.Sc != 1 ? ", " + size.Name + " account" : "") + ")"
                : "Funded, balance " + (bal >= 0 ? "+$" : "-$") + Math.Round(Math.Abs(bal)) + ", days of $100+: " + s.Qual + " of 5");
            return true;
        }
        // today's settings for Eval1M / Funded1M (live account when trading live, else the replay account)
        private void Plan1M()
        {
            LucidDay1M d = null;
            real1M = State == State.Realtime && LiveDay(out d);
            if (!real1M || d == null)
            {
                d = vAcct.Today();
                bal1M = vAcct.Bal; best1M = vAcct.Best; qual1M = vAcct.Qual; attempt1M = vAcct.Attempt;
                plan1M = (State == State.Realtime ? "ACCOUNT BALANCE NOT AVAILABLE - using the strategy's own count. " : "(replay) ")
                    + (vAcct.IsFunded ? "Funded, balance " + Math.Round(vAcct.Bal) + ", days of $100+: " + vAcct.Qual : "Eval attempt " + vAcct.Attempt + ", balance " + Math.Round(vAcct.Bal) + ", best day " + Math.Round(vAcct.Best));
            }
            useMmz = d.Mmz; useVb = d.Vb; nmToday = d.Nm; useIct = d.Ict;
            effStyle = d.BreakAndGo ? LucidMmzStyle.BreakAndGo : d.TurnLondon ? LucidMmzStyle.TurnLondon : LucidMmzStyle.Auto;
            effRisk = d.Risk; effDayLoss = d.DayLoss; effDayProfit = d.Cap; effHardCap = OneMicro() ? d.Risk : size.D(600);
            if (d.Off) { skipToday = true; plan1M += ". NO TRADING TODAY."; }
            else plan1M += ". Today: " + d.Phase + (useDrive ? " + opening drive" : "") + ", risk $" + d.Risk + ", daily stop $" + d.DayLoss + ", day stops at " + (d.Cap > 0 ? "+$" + d.Cap : "no cap") + "."
                + (DailyLossLimitUsd > 0 ? " Daily loss guard: never past -$" + (DailyLossLimitUsd - DllBufferUsd) + " (Lucid limit $" + DailyLossLimitUsd + ")." : "");
        }
        // 16:00: phone notes for the plan (live only)
        private void EndOfDay1M()
        {
            if (!is1M || eodDone || State != State.Realtime || !real1M) return;
            eodDone = true;
            double balEnd = bal1M + dayPnl;
            if (!EvalMode()) { double c0 = AcctCash(); if (c0 > 0) { State1M e = LoadState(c0); e.End = e.Status == 3 ? c0 : Math.Max(c0, StartBalance + balEnd); SaveState(e); } }      // the balance of this evening before any payout, to recognise one (also one asked for during the day)
            if (EvalMode())
            {
                double need = LucidPlan1M.Need(Math.Max(best1M, dayPnl), Cons(), size);
                if (balEnd >= need) Phone("LucidFAST: eval target reached", "Balance about +$" + Math.Round(balEnd) + ". Lucid should show the eval as passed. Next: " + (size.Sc != 1 ? "no bot on the " + size.Name + " funded account yet (no " + size.Name + " funded plan)." : NextMode() + " on the funded account."));
                else if (!OneMicro() && attempt1M >= 2 && balEnd <= size.D(LucidPlan1M.ResetAt)) Phone("LucidFAST: RESET THIS EVAL", "Balance about -$" + Math.Round(-balEnd) + " (attempt " + attempt1M + "). The plan resets now: reset the eval in Lucid today so it starts fresh tomorrow.");
            }
            else
            {
                int q = qual1M + (dayPnl >= 100 ? 1 : 0);
                if (q >= 5 && balEnd >= LucidPlan1M.PayoutBal) Phone("LucidFAST: PAYOUT READY", "Balance about +$" + Math.Round(balEnd) + " and " + q + " days of $100+. Request the payout.");
            }
        }

        private static bool IsWorking(Order o)
        {
            return o != null && (o.OrderState == OrderState.Working || o.OrderState == OrderState.Accepted
                || o.OrderState == OrderState.Submitted || o.OrderState == OrderState.TriggerPending
                || o.OrderState == OrderState.ChangePending || o.OrderState == OrderState.ChangeSubmitted || o.OrderState == OrderState.PartFilled);
        }
        private static bool OrderEnded(OrderState s) { return s == OrderState.Filled || s == OrderState.Cancelled || s == OrderState.Rejected || s == OrderState.Unknown; }
        private static Order Track(Order held, Order upd, bool ended) { if (held == null || held == upd) return ended ? null : upd; return held; }
        private void CancelIfWorking(Order o) { if (IsWorking(o)) CancelOrder(o); }
        private void CancelMmzEntries() { CancelIfWorking(mmzLong); CancelIfWorking(mmzShort); }
        private void CancelVbEntries() { CancelIfWorking(vbLong); CancelIfWorking(vbShort); vbLive = false; }

        private void LoadVix()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (WebClient wc = new WebClient())
                {
                    string csv = wc.DownloadString("https://cdn.cboe.com/api/global/us_indices/daily_prices/VIX_History.csv");
                    string[] lines = csv.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 1; i < lines.Length; i++)
                    {
                        string[] p = lines[i].Trim().Split(',');
                        if (p.Length < 5) continue;
                        DateTime d; double c;
                        if (DateTime.TryParseExact(p[0], "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)
                            && double.TryParse(p[4], NumberStyles.Float, CultureInfo.InvariantCulture, out c))
                            vix[d.Date] = c;
                    }
                }
                vixLoadedOn = DateTime.Now.Date;
                Print("LucidFAST: VIX history loaded, " + vix.Count + " days.");
            }
            catch (Exception e) { Print("LucidFAST: VIX download failed (" + e.Message + "). The VIX filter is OFF until it works."); }
        }
        // his lines by day, one line per day:  2026-11-20: 26169 26091 25948   (commas also fine, # = comment)
        private string HisLinesPath()
        {
            if (!string.IsNullOrWhiteSpace(DrawsFile)) return DrawsFile.Trim();
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NinjaTrader 8", "LucidFAST_draws.txt");
        }
        private void LoadHisLines()
        {
            try
            {
                string path = HisLinesPath();
                if (!File.Exists(path)) { Print("LucidFAST: no lines file at " + path + " - MMZ uses the automatic draws."); return; }
                hisLines.Clear();
                foreach (string raw in File.ReadAllLines(path))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    int colon = line.IndexOf(':');
                    if (colon < 8) continue;
                    DateTime d;
                    if (!DateTime.TryParseExact(line.Substring(0, colon).Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) continue;
                    List<double> lv = new List<double>();
                    foreach (string p in line.Substring(colon + 1).Split(new char[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        double v;
                        if (double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v > 0) lv.Add(v);
                    }
                    if (lv.Count > 0) hisLines[d.Date] = lv;
                }
                Print("LucidFAST: own lines loaded for " + hisLines.Count + " day(s) from " + path);
            }
            catch (Exception e) { Print("LucidFAST: could not read the lines file (" + e.Message + ")."); }
        }

        private bool VixSkip(DateTime nyDate)
        {
            if (!UseVixFilter || OneMicro() || vix == null || vix.Count < 25) return false;
            List<DateTime> before = vix.Keys.Where(d => d < nyDate.Date).ToList();
            if (before.Count < 20) return false;
            double last = vix[before[before.Count - 1]], sum = 0;
            for (int i = before.Count - 20; i < before.Count; i++) sum += vix[before[i]];
            return last > VixRatio * (sum / 20.0);
        }

        // contracts for a stop distance in points, with what is left of the day's loss budget (the backtest rule)
        private int QtyFor(double stopPts)
        {
            double pv = Instrument.MasterInstrument.PointValue, risk1 = stopPts * pv;
            if (risk1 <= 0 || dayPnl <= -effDayLoss + 1e-9) return 0;
            if (effDayProfit > 0 && dayPnl >= effDayProfit - 25) return 0;
            double budget = Math.Min(effRisk, effDayLoss + dayPnl);
            int n = (int)Math.Floor(budget / risk1);
            if (n < 1 && budget >= 0.7 * risk1) n = 1;
            n = Math.Min(n, OneMicro() ? 1 : MaxQty);
            if (n * risk1 > effHardCap) n = (int)Math.Floor(effHardCap / risk1);
            // hard daily loss guard (v4.2): all contracts at the stop, plus commission and 2 ticks of slippage each, must fit
            // in what is left to the Lucid daily loss limit minus the buffer
            double room = DllRoom();
            if (room < double.MaxValue)
            {
                double worst1 = risk1 + 2 * CommissionPerSide + 2 * Instrument.MasterInstrument.TickSize * pv;
                if (n * worst1 > room) n = (int)Math.Floor(Math.Max(room, 0) / worst1);
            }
            return Math.Max(n, 0);
        }
        private double AcctCash()
        {
            try { double c = Account.Get(AccountItem.CashValue, Currency.UsDollar); return c > 0 ? c : double.NaN; } catch { return double.NaN; }
        }
        // what may still be lost today before the guard line (Lucid daily loss limit minus the buffer): today's loss is the
        // larger of the strategy's own count and the drop of the account cash since the start of the day (hand trades count)
        private double DllRoom()
        {
            if (DailyLossLimitUsd <= 0) return double.MaxValue;
            double lost = Math.Max(0, -dayPnl);
            if (State == State.Realtime && !double.IsNaN(dayStartCash))
            {
                double c = AcctCash();
                if (!double.IsNaN(c)) lost = Math.Max(lost, dayStartCash - c);
            }
            return DailyLossLimitUsd - DllBufferUsd - lost;
        }

        private void NewDay(DateTime tday)
        {
            // one-month plan, replay account: book the finished day (same rules as the backtest)
            if (is1M && cur != null && rthStarted && !skipToday)
            {
                string ev = vAcct.EndDay(dayPnl, Math.Min(dayLow, dayPnl));
                if (EvalMode()) { if (ev == "pass") vAcct.NewEval(1); else if (ev == "fail" || ev == "reset") vAcct.NewEval(vAcct.Attempt + 1); }
                else if (ev == "blown") vAcct.NewFunded();
                if (ev != "" && State == State.Realtime && !real1M) Print("LucidFAST (own count): " + ev);
            }
            dayLow = 0; eodDone = false; guardSaid.Clear();
            if (cur != null) { hist.Add(cur); if (hist.Count > 30) hist.RemoveAt(0); prev = cur; }
            if (shadow.Active)
            {
                shadow.EndDay(lastRthClose);
                shTurn.Add(shadow.Turn.Rmul); shBrk.Add(shadow.Brk.Rmul);
                if (shTurn.Count > 600) { shTurn.RemoveAt(0); shBrk.RemoveAt(0); }
            }
            todayStyle = 0; allowS = allowL = true; brkPrevC = double.NaN;
            cur = new DayLv(); cur.Date = tday;
            rthStarted = false; dayPnl = 0;
            if (State == State.Realtime) dayStartCash = AcctCash();   // Lucid's trading day starts at 18:00 NY
            skipToday = Array.IndexOf(NoTradeDays, tday.Year * 10000 + tday.Month * 100 + tday.Day) >= 0;
            vixDay = false;
            mmzDone = true; vbDone = true; vbLive = false; armS = armL = false;
            upExt = dnExt = mHi = mLo = o930 = double.NaN; draws.Clear();
            orReady = false; ictLongSeen = ictShortSeen = ictTaken = false; orHigh = double.MinValue; orLow = double.MaxValue;
            odDone = true;
        }

        // ---------------------------------------------------------------- bars
        protected override void OnBarUpdate()
        {
            if (Locked()) { if (!warned) { Print("LucidFAST: " + LockText()); warned = true; } return; }
            if (BarsInProgress == 1) { if (CurrentBars[1] >= 1 && (useNm || is1M)) NoiseUpdate(); return; }
            if (BarsInProgress != 0 || CurrentBar < IctLegBars + 3) return;
            if (BarsPeriod.BarsPeriodType != BarsPeriodType.Minute || BarsPeriod.Value != 1)
            {
                if (!warned) { Print("LucidFAST: use a 1-minute MNQ chart (ETH trading hours)."); warned = true; }
                return;
            }
            DateTime nyOpen = ToNy(Time[0]).AddMinutes(-1);          // NinjaTrader stamps a bar with its CLOSE time
            int oMin = nyOpen.Hour * 60 + nyOpen.Minute;
            DateTime tday = oMin >= 1080 ? nyOpen.Date.AddDays(1) : nyOpen.Date;
            if (cur == null || tday != cur.Date) NewDay(tday);
            if (State == State.Realtime && HedgeGuard) HedgeSweep();     // hedge guard (v4.3): before today's entries are placed
            double h = High[0], l = Low[0], o = Open[0], c = Close[0];

            // ---- session levels
            cur.FH = MaxN(cur.FH, h); cur.FL = MinN(cur.FL, l);
            if (oMin >= 1200) { cur.AH = MaxN(cur.AH, h); cur.AL = MinN(cur.AL, l); }
            if (oMin >= 120 && oMin < 300) { cur.LH = MaxN(cur.LH, h); cur.LL = MinN(cur.LL, l); }
            if (oMin >= 300 && oMin < 570) { cur.NH = MaxN(cur.NH, h); cur.NL = MinN(cur.NL, l); }
            if (oMin >= 1080 || oMin < 570) { cur.OH = MaxN(cur.OH, h); cur.OL = MinN(cur.OL, l); }
            if (oMin >= 570 && oMin < 960) { cur.RH = MaxN(cur.RH, h); cur.RL = MinN(cur.RL, l); if (oMin == 959) cur.RC = c; }
            if (oMin == 0) cur.MOpen = o;
            if (oMin == 510) cur.O830 = o;

            // ---- 09:30: the day's plan
            if (!rthStarted && oMin >= 570 && oMin < 960)
            {
                rthStarted = true;
                if (is1M) Plan1M();                                    // the one-month plan sets today's modules, risk and caps
                bool ready = prev != null && hist.Count >= 2 && !skipToday;
                if (UseVixFilter && !OneMicro() && State == State.Realtime && vixLoadedOn < DateTime.Now.Date) LoadVix();
                vixDay = VixSkip(cur.Date);
                vbDone = true;
                if (useVb && ready && !double.IsNaN(prev.RH) && !double.IsNaN(prev.RL) && prev.RH > prev.RL)
                {
                    double r = prev.RH - prev.RL;
                    vbBuy = Rnd(o + EntryK * r); vbSell = Rnd(o - EntryK * r); vbStopPts = StopR * r; vbTgtPts = TargetR * r; vbDone = false;
                }
                odDone = !useDrive || !ready || oMin != 570; odOpen = o; odHi = h; odLo = l;
                mmzDone = true; todayStyle = 0; mmzPlan = "";
                // London pattern: London (02:00-05:00) took only the Asia (20:00-24:00) high -> +1, only the Asia low -> -1
                bool upB = cur.LH > cur.AH, dnB = cur.LL < cur.AL;
                lonPat = upB && !dnB ? 1 : (dnB && !upB ? -1 : 0);
                double[] lv = null;
                if (prev != null && hist.Count >= 2)
                {
                    double pwH = double.NaN, pwL = double.NaN; int wkNow = Wk(cur.Date), pw = int.MinValue;
                    for (int j = hist.Count - 1; j >= 0 && j >= hist.Count - 12; j--) if (Wk(hist[j].Date) < wkNow) { pw = Wk(hist[j].Date); break; }
                    if (pw != int.MinValue)
                        for (int j = hist.Count - 1; j >= 0 && j >= hist.Count - 12; j--)
                            if (Wk(hist[j].Date) == pw) { pwH = MaxN(pwH, hist[j].FH); pwL = MinN(pwL, hist[j].FL); }
                    lv = new double[] { prev.FH, prev.FL, cur.AH, cur.AL, cur.LH, cur.LL, prev.RH, prev.RL, cur.NH, cur.NL, cur.OH, cur.OL, pwH, pwL, cur.MOpen, cur.O830, prev.RC };
                    // shadow trades of both MMZ styles every day (history for Auto)
                    if (shadowOn) shadow.BeginDay(o, new List<double>(lv), lonPat, MmzTolPct, MmzConfPct, MmzStopBufPct, BrkConfPct, BrkStopPct);
                }
                if (useMmz && ready && lv != null)
                {
                    o930 = o;
                    // his lines for today (re-read the file every morning while live)
                    if (State == State.Realtime) LoadHisLines();
                    List<double> his;
                    bool hasHis = hisLines.TryGetValue(cur.Date, out his) && his.Count > 0;
                    bool useAuto = DrawSource == LucidDrawSource.AutoOnly || DrawSource == LucidDrawSource.HisLinesPlusAuto || (DrawSource == LucidDrawSource.HisLinesElseAuto && !hasHis);
                    hisToday = DrawSource != LucidDrawSource.AutoOnly && hasHis;
                    draws.Clear();
                    if (useAuto) foreach (double v in lv) if (!double.IsNaN(v) && !double.IsInfinity(v)) draws.Add(v);
                    if (hisToday) draws.AddRange(his);
                    mTolPct = hisToday ? MmzHisTolPct : MmzTolPct;
                    mConfPct = hisToday ? MmzHisConfPct : MmzConfPct;
                    string why;
                    todayStyle = PickStyle(out why);
                    allowS = todayStyle != 1 || lonPat == -1;
                    allowL = todayStyle != 1 || lonPat == 1;
                    mmzDone = draws.Count == 0 || todayStyle == 0 || (todayStyle == 1 && lonPat == 0) || (DrawSource == LucidDrawSource.HisLinesOnly && !hasHis);
                    if (hasHis) Log("own lines today: " + string.Join(" ", his.Select(x => x.ToString("0.##", CultureInfo.InvariantCulture)).ToArray())
                        + (hisToday ? (useAuto ? " - MMZ trades them + the automatic draws" : " - MMZ trades them") : " - not traded (setting 'MMZ uses' = AutoOnly)"));
                    mmzPlan = "MMZ style today: " + (todayStyle == 2 ? "BREAK & GO" : todayStyle == 1 ? "TURN, London direction" : todayStyle == 3 ? "TURN, both directions" : "none")
                        + " (" + why + ")" + (todayStyle == 1 ? (lonPat == 0 ? " - London took both or neither Asia side: no MMZ today" : (lonPat > 0 ? " - London went UP: longs only" : " - London went DOWN: shorts only")) : "");
                    Log(mmzPlan);
                }
                string plan = Mode + " mode. " + (skipToday ? (is1M && plan1M.Contains("NO TRADING") ? "No trading today. " : "HOLIDAY - no trading. ") : "") + (vixDay ? "VIX day: noise band and ICT stand aside. " : "")
                    + "Breakout " + (vbDone ? "off" : "BUY STOP " + vbBuy + " / SELL STOP " + vbSell + " from 09:35")
                    + " | MMZ " + (mmzDone ? "off" : draws.Count + " draws") + " | noise band " + (nmToday ? "on" : "off") + " | ICT " + (useIct ? "on" : "off") + (useDrive ? " | opening drive at 09:45 " + (odDone ? "off" : "on") : "");
                Log(plan);
                if (is1M) Log(plan1M);
                Phone("LucidFAST 09:30 plan", (is1M ? plan1M + "\n" : "") + plan + (mmzPlan.Length > 0 ? "\n" + mmzPlan : ""));
            }
            bool rth = oMin >= 570 && oMin < 960 && rthStarted;
            if (rth) { if (shadow.Active) shadow.Bar(oMin, o, h, l, c); lastRthClose = c; }

            // ---- safety net (v4.5): the stop can fill while the bot is closing the trade; the closing order then opens a new position
            // without a stop. Two minutes in a row, so that an entry that is just being filled is left alone.
            orphanBars = active == "" && Position.MarketPosition != MarketPosition.Flat ? orphanBars + 1 : 0;
            if (orphanBars >= 2) ExitNow("this position belongs to no trade");

            // ---- manage the open trade (1-minute closes)
            if (active != "" && Position.MarketPosition != MarketPosition.Flat)
            {
                if (!double.IsNaN(tEntry)) dayLow = Math.Min(dayLow, dayPnl + tDir * ((tDir > 0 ? l : h) - tEntry) * Position.Quantity * Instrument.MasterInstrument.PointValue);
                double ex = CurrentBar == tFillBar ? tDir * (c - tEntry) : tDir * ((tDir > 0 ? h : l) - tEntry);
                tMfe = Math.Max(tMfe, ex);
                if (active == "MMZ" && !tBE && !double.IsNaN(tR) && tMfe >= tR)
                {
                    tBE = true;
                    if (tDir * (c - tEntry) > 0 && IsWorking(stopOrder)) { ChangeOrder(stopOrder, stopOrder.Quantity, 0, Rnd(tEntry)); tStop = Rnd(tEntry); Log("MMZ stop to breakeven " + tStop); }
                    else ExitNow("MMZ breakeven");
                }
                if (active == "ICT")
                {
                    if (oMin >= IctExitMinute) ExitNow("ICT 15:55");
                    else if (IctTrailR > 0 && !double.IsNaN(tR) && tR > 0 && tMfe >= IctTrailAfterR * tR)
                    {
                        double ns = Rnd(tEntry + tDir * (tMfe - IctTrailR * tR));
                        if (tDir * (ns - tStop) > 0)
                        {
                            if (tDir * (c - ns) > 0 && IsWorking(stopOrder)) { ChangeOrder(stopOrder, stopOrder.Quantity, 0, ns); tStop = ns; }
                            else ExitNow("ICT trailing stop");
                        }
                    }
                }
            }

            // ---- MMZ v2, BREAK & GO: first 1-minute close beyond a draw (09:30-09:59) -> market entry
            if (rth && !mmzDone && todayStyle == 2)
            {
                if (oMin > 599) mmzDone = true;
                else
                {
                    double pct = o930 / 100.0, bc = BrkConfPct * pct, bv = 0; int bd = 0;
                    foreach (double v in draws)
                    {
                        if (v > o930 && c > v + bc && (oMin == 570 || brkPrevC <= v + bc)) { bv = v; bd = 1; }
                        else if (v < o930 && c < v - bc && (oMin == 570 || brkPrevC >= v - bc)) { bv = v; bd = -1; }
                    }
                    if (bd != 0)
                    {
                        mmzDone = true;
                        double stop0 = bv - bd * BrkStopPct * pct, rr = Math.Max(bd * (c - stop0), 0.05 * pct);
                        double tg = NextDraw(bd, c, rr); if (double.IsNaN(tg)) tg = c + bd * 2 * rr;
                        if (bd > 0) { stopL = Rnd(c - rr); tgtL = Rnd(tg); } else { stopS = Rnd(c + rr); tgtS = Rnd(tg); }
                        int n = QtyFor(rr);
                        if (Flat() && n >= 1)
                        {
                            if (!HedgeBlocked(bd, "MMZ break & go " + (bd > 0 ? "long" : "short")))
                            {
                                if (bd > 0) mmzLong = SubmitOrderUnmanaged(0, OrderAction.Buy, OrderType.Market, n, 0, 0, "", MmzLongName);
                                else mmzShort = SubmitOrderUnmanaged(0, OrderAction.SellShort, OrderType.Market, n, 0, 0, "", MmzShortName);
                                Log("MMZ break & go " + (bd > 0 ? "LONG " : "SHORT ") + n + " micro(s) through " + bv + ", stop " + (bd > 0 ? stopL : stopS) + ", target " + (bd > 0 ? tgtL : tgtS));
                            }
                        }
                        else Log("MMZ break & go through " + bv + " skipped (" + (Flat() ? "no size left today" : "another module is in a trade") + ")");
                    }
                }
            }
            if (rth) brkPrevC = c;

            // ---- MMZ v2, TURN 09:30-10:00 (London direction only when the style is TurnLondon)
            if (rth && !mmzDone && (todayStyle == 1 || todayStyle == 3))
            {
                double pct = o930 / 100.0;
                bool hitS = armS && l <= trigS, hitL = !hitS && armL && h >= trigL;
                if (hitS || hitL) { mmzDone = true; CancelMmzEntries(); }
                else
                {
                    double tol = mTolPct * pct;
                    foreach (double v in draws)
                    {
                        if (v > o930 && h >= v - tol && (double.IsNaN(mHi) || mHi < v - tol)) upExt = MaxN(upExt, h);
                        if (v < o930 && l <= v + tol && (double.IsNaN(mLo) || mLo > v + tol)) dnExt = MinN(dnExt, l);
                    }
                    if (!double.IsNaN(upExt)) upExt = Math.Max(upExt, h);
                    if (!double.IsNaN(dnExt)) dnExt = Math.Min(dnExt, l);
                    mHi = MaxN(mHi, h); mLo = MinN(mLo, l);
                    if (oMin >= 600) { mmzDone = true; CancelMmzEntries(); }
                    else
                    {
                        armS = !double.IsNaN(upExt); armL = !double.IsNaN(dnExt);
                        if (armS) { trigS = Rnd(upExt - mConfPct * pct); stopS = Rnd(upExt + MmzStopBufPct * pct); tgtS = NextDraw(-1, trigS, stopS - trigS); }
                        if (armL) { trigL = Rnd(dnExt + mConfPct * pct); stopL = Rnd(dnExt - MmzStopBufPct * pct); tgtL = NextDraw(1, trigL, trigL - stopL); }
                        mmzQty = QtyFor((mConfPct + MmzStopBufPct) * pct);
                        if (Flat() && mmzQty >= 1) PlaceMmz(c); else CancelMmzEntries();
                    }
                }
            }

            // ---- breakout 09:35-10:35 (with the opening drive until 15:00)
            if (rth && !vbDone)
            {
                if (oMin >= 575 && (h >= vbBuy || l <= vbSell) && !vbLive) { vbDone = true; CancelVbEntries(); Log("breakout level hit while busy - no breakout trade today"); }
                if (!vbDone)
                {
                    if (oMin >= (useDrive ? 899 : 634)) { vbDone = true; CancelVbEntries(); }
                    else if (oMin >= 574 && Flat() && !vbLive)
                    {
                        vbQty = QtyFor(vbStopPts);
                        if (vbQty >= 1)
                        {
                            // hedge guard (live only): no side that would be opposite to another account's position
                            if (c >= vbBuy) { if (!HedgeBlocked(1, "breakout long")) { vbLive = true; vbLong = SubmitOrderUnmanaged(0, OrderAction.Buy, OrderType.Market, vbQty, 0, 0, "", VbLongName); } }
                            else if (c <= vbSell) { if (!HedgeBlocked(-1, "breakout short")) { vbLive = true; vbShort = SubmitOrderUnmanaged(0, OrderAction.SellShort, OrderType.Market, vbQty, 0, 0, "", VbShortName); } }
                            else
                            {
                                bool okL = !HedgeBlocked(1, "breakout buy stop"), okS = !HedgeBlocked(-1, "breakout sell stop");
                                if (okL || okS)
                                {
                                    vbLive = true;
                                    ocoCount++;
                                    string oco = "FASTVB" + cur.Date.ToString("yyyyMMdd") + "_" + ocoCount;
                                    if (okL) vbLong = SubmitOrderUnmanaged(0, OrderAction.Buy, OrderType.StopMarket, vbQty, 0, vbBuy, oco, VbLongName);
                                    if (okS) vbShort = SubmitOrderUnmanaged(0, OrderAction.SellShort, OrderType.StopMarket, vbQty, 0, vbSell, oco, VbShortName);
                                }
                            }
                        }
                        else { vbDone = true; Log("breakout: no size left today"); }
                    }
                    else if (!Flat() && vbLive && active != "VB") CancelVbEntries();
                }
            }

            // ---- opening drive: after the breakout block, so that its working stop orders are cancelled first
            if (rth && !odDone)
            {
                odHi = Math.Max(odHi, h); odLo = Math.Min(odLo, l);
                if (oMin >= 584)
                {
                    odDone = true;
                    int dir = oMin > 584 ? 0 : odLo >= odOpen * 0.9995 && c >= odOpen * 1.0015 ? 1 : odHi <= odOpen * 1.0005 && c <= odOpen * 0.9985 ? -1 : 0;
                    if (dir != 0)
                    {
                        double tick2 = 2 * Instrument.MasterInstrument.TickSize;
                        odStop = Rnd(dir > 0 ? odLo - tick2 : odHi + tick2);
                        int n = QtyFor(dir * (c - odStop));
                        if (!Flat() || n < 1) Log("opening drive " + (dir > 0 ? "up" : "down") + " skipped (" + (Flat() ? "its stop would cost too much" : "another trade is open") + ")");
                        else if (!HedgeBlocked(dir, "opening drive " + (dir > 0 ? "long" : "short")))
                        {
                            CancelMmzEntries(); CancelVbEntries();
                            odOrder = SubmitOrderUnmanaged(0, dir > 0 ? OrderAction.Buy : OrderAction.SellShort, OrderType.Market, n, 0, 0, "", dir > 0 ? OdLongName : OdShortName);
                            Log("OPENING DRIVE " + (dir > 0 ? "LONG " : "SHORT ") + n + " micro(s), stop " + odStop);
                        }
                    }
                }
            }

            // ---- ICT opening-range BOS module (1-minute)
            if (rth && useIct && !skipToday)
            {
                if (oMin >= 570 && oMin <= 599)
                {
                    orHigh = Math.Max(orHigh, h); orLow = Math.Min(orLow, l);
                    if (oMin == 599) orReady = true;
                }
                else if (orReady && !ictTaken && oMin >= 600 && oMin <= IctLastEntryMinute)
                {
                    int dir = 0;
                    if (!ictLongSeen && c > orHigh) { ictLongSeen = true; dir = 1; }
                    else if (!ictShortSeen && c < orLow) { ictShortSeen = true; dir = -1; }
                    if (dir != 0)
                    {
                        bool fvg = false;
                        for (int a = 0; a <= 2 && !fvg; a++) fvg = dir > 0 ? Low[a] > High[a + 2] : High[a] < Low[a + 2];
                        if (fvg)
                        {
                            ictTaken = true;                                   // one module signal a day (backtest rule)
                            if (!vixDay && Flat())
                            {
                                double ext = dir > 0 ? MIN(Low, IctLegBars)[0] : MAX(High, IctLegBars)[0];
                                double stop = Rnd(ext - dir * 1.0);
                                if (dir * (c - stop) > 0)
                                {
                                    int n = QtyFor(dir * (c - stop));
                                    if (n >= 1 && !HedgeBlocked(dir, "ICT " + (dir > 0 ? "long" : "short")))
                                    {
                                        ictStopPx = stop;
                                        ictOrder = SubmitOrderUnmanaged(0, dir > 0 ? OrderAction.Buy : OrderAction.SellShort, OrderType.Market, n, 0, 0, "", dir > 0 ? IctLongName : IctShortName);
                                        Log("ICT BOS " + (dir > 0 ? "LONG " : "SHORT ") + n + " micro(s), stop " + stop);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // ---- after the close: one-month plan notes (reset / target reached / payout ready)
            if (is1M && rthStarted && oMin >= 960 && oMin < 1080 && Position.MarketPosition == MarketPosition.Flat) EndOfDay1M();

            // ---- 16:00 (or outside the NY session): flat
            if (oMin >= 959 || !rth)
            {
                CancelMmzEntries(); CancelVbEntries();
                if (oMin >= 959 && Position.MarketPosition != MarketPosition.Flat) ExitNow("16:00");
            }
        }

        // noise band on the 5-minute series - same rules as NoiseMomentumLucid (entries only when the account is flat)
        private void NoiseUpdate()
        {
            DateTime ny = ToNy(Times[1][0]);
            int cMin = ny.Hour * 60 + ny.Minute, oMin = cMin - 5;
            bool weekday = ny.DayOfWeek != DayOfWeek.Saturday && ny.DayOfWeek != DayOfWeek.Sunday;
            bool rth = weekday && oMin >= 570 && oMin < 960;
            if (rth && oMin == 570)
            {
                nmOpen = Opens[1][0]; nmPrevClose = nmLastClose; sumPV = 0; sumV = 0; todayMoves.Clear();
                nmDate = ny.Date; nmActive = true;
            }
            if (!rth || !nmActive || ny.Date != nmDate) return;
            double cl = Closes[1][0];
            double hlc3 = (Highs[1][0] + Lows[1][0] + cl) / 3.0;
            sumPV += hlc3 * Volumes[1][0]; sumV += Volumes[1][0];
            double vw = sumV > 0 ? sumPV / sumV : cl;
            int slot = Math.Min(Math.Max((cMin - 575) / 5, 0), 77);
            double ub = double.NaN, lb = double.NaN;
            if (slots[slot].Count >= LookDays && nmPrevClose > 0 && nmOpen > 0)
            {
                double sig = slots[slot].Average() * BandMult;
                ub = Math.Max(nmOpen, nmPrevClose) * (1 + sig);
                lb = Math.Min(nmOpen, nmPrevClose) * (1 - sig);
            }
            if (nmOpen > 0) todayMoves.Add(new KeyValuePair<int, double>(slot, Math.Abs(cl / nmOpen - 1)));
            nmLastClose = cl;
            if (cMin >= 960)
            {
                foreach (KeyValuePair<int, double> mv in todayMoves) { slots[mv.Key].Add(mv.Value); if (slots[mv.Key].Count > LookDays) slots[mv.Key].RemoveAt(0); }
                todayMoves.Clear(); nmActive = false; return;
            }
            if (double.IsNaN(ub) || double.IsNaN(lb) || cMin % 30 != 0 || cMin < 600) return;
            // exit check for an open noise-band trade
            if (active == "NM" && Position.MarketPosition != MarketPosition.Flat)
            {
                if ((tDir > 0 && cl < Math.Max(ub, vw)) || (tDir < 0 && cl > Math.Min(lb, vw))) ExitNow("noise band exit");
                return;
            }
            if (cMin > 930 || skipToday || vixDay || !nmToday || cur == null || cur.Date != ny.Date || !Flat()) return;
            int dir = cl > ub && cl > vw ? 1 : (cl < lb && cl < vw ? -1 : 0);
            if (dir == 0) return;
            double stopPts = cl * StopPct / 100.0;
            int n = QtyFor(stopPts);
            if (n < 1) return;
            if (HedgeBlocked(dir, "noise band " + (dir > 0 ? "long" : "short"))) return;
            nmStopPts = stopPts;
            CancelMmzEntries(); CancelVbEntries();
            nmOrder = SubmitOrderUnmanaged(0, dir > 0 ? OrderAction.Buy : OrderAction.SellShort, OrderType.Market, n, 0, 0, "", dir > 0 ? NmLongName : NmShortName);
            Log("noise band " + (dir > 0 ? "LONG " : "SHORT ") + n + " micro(s)");
        }

        private double NextDraw(int dir, double entry, double R)
        {
            double best = double.NaN;
            foreach (double v in draws) if (dir * (v - entry) >= R) best = double.IsNaN(best) ? v : (dir > 0 ? Math.Min(best, v) : Math.Max(best, v));
            return best;
        }

        private void PlaceMmz(double close)
        {
            // the first turn of the day decides: a turn against London's direction ends MMZ for the day without a trade
            // (hedge guard, live only: a side that would be opposite to another account's position is not sent)
            if (armS && close <= trigS) { CancelMmzEntries(); if (allowS && !HedgeBlocked(-1, "MMZ short")) mmzShort = SubmitOrderUnmanaged(0, OrderAction.SellShort, OrderType.Market, mmzQty, 0, 0, "", MmzShortName); else mmzDone = true; armS = false; armL = false; return; }
            if (armL && close >= trigL) { CancelMmzEntries(); if (allowL && !HedgeBlocked(1, "MMZ long")) mmzLong = SubmitOrderUnmanaged(0, OrderAction.Buy, OrderType.Market, mmzQty, 0, 0, "", MmzLongName); else mmzDone = true; armS = false; armL = false; return; }
            if (armS && allowS)
            {
                if (!IsWorking(mmzShort)) { if (!HedgeBlocked(-1, "MMZ sell stop")) { mmzShort = SubmitOrderUnmanaged(0, OrderAction.SellShort, OrderType.StopMarket, mmzQty, 0, trigS, "", MmzShortName); Log("MMZ armed: SELL STOP " + trigS); } }
                else if (mmzShort.StopPrice != trigS || mmzShort.Quantity != mmzQty) ChangeOrder(mmzShort, mmzQty, 0, trigS);
            }
            if (armL && allowL)
            {
                if (!IsWorking(mmzLong)) { if (!HedgeBlocked(1, "MMZ buy stop")) { mmzLong = SubmitOrderUnmanaged(0, OrderAction.Buy, OrderType.StopMarket, mmzQty, 0, trigL, "", MmzLongName); Log("MMZ armed: BUY STOP " + trigL); } }
                else if (mmzLong.StopPrice != trigL || mmzLong.Quantity != mmzQty) ChangeOrder(mmzLong, mmzQty, 0, trigL);
            }
        }

        private void ExitNow(string why)
        {
            if (Position.MarketPosition == MarketPosition.Flat || IsWorking(closeOrder)) return;
            CancelIfWorking(stopOrder); CancelIfWorking(targetOrder);
            closeOrder = SubmitOrderUnmanaged(0, Position.MarketPosition == MarketPosition.Long ? OrderAction.Sell : OrderAction.BuyToCover, OrderType.Market, Position.Quantity, 0, 0, "", CloseName);
            Log("exit (" + why + ")");
        }

        // ---------------------------------------------------------------- orders and fills
        protected override void OnOrderUpdate(Order order, double limitPrice, double stopPrice, int quantity, int filled,
            double averageFillPrice, OrderState orderState, DateTime time, ErrorCode error, string comment)
        {
            bool ended = OrderEnded(orderState);
            string n = order.Name;
            if (n == MmzLongName) mmzLong = Track(mmzLong, order, ended);
            else if (n == MmzShortName) mmzShort = Track(mmzShort, order, ended);
            else if (n == VbLongName) vbLong = Track(vbLong, order, ended);
            else if (n == VbShortName) vbShort = Track(vbShort, order, ended);
            else if (n == NmLongName || n == NmShortName) nmOrder = Track(nmOrder, order, ended);
            else if (n == IctLongName || n == IctShortName) ictOrder = Track(ictOrder, order, ended);
            else if (n == OdLongName || n == OdShortName) odOrder = Track(odOrder, order, ended);
            else if (n == StopName) stopOrder = Track(stopOrder, order, ended);
            else if (n == TargetName) targetOrder = Track(targetOrder, order, ended);
            else if (n == CloseName) closeOrder = Track(closeOrder, order, ended);
            else if (n == DupName) dupOrder = Track(dupOrder, order, ended);
            if (orderState == OrderState.Rejected) { Print("LucidFAST: order " + n + " rejected: " + comment); Phone("LucidFAST ORDER REJECTED", n + ": " + comment); }
        }

        protected override void OnExecutionUpdate(Execution execution, string executionId, double price, int quantity,
            MarketPosition marketPosition, string orderId, DateTime time)
        {
            Order o = execution.Order;
            if (o == null) return;
            double pv = Instrument.MasterInstrument.PointValue;
            string n = o.Name;
            string module = n.StartsWith("MMZ") ? "MMZ" : n.StartsWith("VB") ? "VB" : n.StartsWith("NM") ? "NM" : n.StartsWith("ICT") ? "ICT" : n.StartsWith("OD") ? "OD" : "";
            if (module != "")
            {
                int dir = n.EndsWith("Long") ? 1 : -1;
                if (active != "")
                {
                    // a second entry filled while a trade is open: close this extra position right away
                    dupOrder = SubmitOrderUnmanaged(0, dir > 0 ? OrderAction.Sell : OrderAction.BuyToCover, OrderType.Market, quantity, 0, 0, "", DupName);
                    dayPnl -= 2 * CommissionPerSide * quantity;
                    if (module == "MMZ") mmzDone = true; else if (module == "VB") vbDone = true;
                    return;
                }
                if (o.OrderState != OrderState.Filled) return;
                active = module;
                tDir = dir; tQty = o.Filled; tEntry = o.AverageFillPrice; tFillBar = CurrentBars[0]; tMfe = 0; tBE = false;
                if (module == "MMZ")
                {
                    mmzDone = true;
                    tStop = dir > 0 ? stopL : stopS;
                    if (dir * (tEntry - tStop) <= 0) tStop = Rnd(tEntry - dir * (mConfPct + MmzStopBufPct) * o930 / 100.0);
                    tTarget = dir > 0 ? tgtL : tgtS;
                }
                else if (module == "VB") { vbDone = true; vbLive = false; tStop = Rnd(tEntry - dir * vbStopPts); tTarget = Rnd(tEntry + dir * vbTgtPts); }
                else if (module == "NM") { tStop = Rnd(tEntry - dir * nmStopPts); tTarget = double.NaN; }
                else { double st = module == "OD" ? odStop : ictStopPx; tStop = dir * (tEntry - st) > 0 ? st : Rnd(tEntry - dir * 20); tTarget = double.NaN; }
                tR = Math.Abs(tEntry - tStop);
                CancelMmzEntries(); CancelVbEntries();
                // hedge guard (v4.3, live only): the entry filled while another account holds the opposite side -> close it at once
                string hWho;
                if (HedgeConflict(dir, out hWho) == 1)
                {
                    closeOrder = SubmitOrderUnmanaged(0, dir > 0 ? OrderAction.Sell : OrderAction.BuyToCover, OrderType.Market, tQty, 0, 0, "", CloseName);
                    GuardNote(module + (dir > 0 ? " long" : " short") + " filled while " + hWho + " - closed at once (Lucid: no opposite positions across accounts)");
                    return;
                }
                // hard daily loss guard at the fill: if the fill came in worse than planned, pull the stop in so the trade still
                // fits in what is left to the daily loss limit (tR keeps the planned distance for breakeven / trailing)
                double roomF = DllRoom();
                if (roomF < double.MaxValue)
                {
                    double tick = Instrument.MasterInstrument.TickSize;
                    double maxPts = (Math.Max(roomF, 0) / tQty - 2 * CommissionPerSide - 2 * tick * pv) / pv;
                    if (dir * (tEntry - tStop) > maxPts)
                    {
                        double g = dir > 0 ? Math.Ceiling((tEntry - Math.Max(maxPts, tick)) / tick - 1e-9) * tick : Math.Floor((tEntry + Math.Max(maxPts, tick)) / tick + 1e-9) * tick;
                        double px = dir > 0 ? GetCurrentBid() : GetCurrentAsk();
                        if (maxPts < tick || dir * (px - g) < 2 * tick)
                        {
                            // no room for a stop below the market: close the trade now
                            closeOrder = SubmitOrderUnmanaged(0, dir > 0 ? OrderAction.Sell : OrderAction.BuyToCover, OrderType.Market, tQty, 0, 0, "", CloseName);
                            Log("daily loss guard: no room left for this trade - closed at once");
                            Phone("LucidFAST daily loss guard", module + " trade closed at once: not enough room left to the daily loss limit.");
                            return;
                        }
                        Log("daily loss guard: stop pulled in from " + tStop + " to " + g);
                        tStop = g;
                    }
                }
                if (effDayProfit > 0)
                {
                    double capPx = Rnd(tEntry + dir * (Math.Max(effDayProfit - dayPnl, 0) / (tQty * pv) + 2 * CommissionPerSide / pv));
                    if (double.IsNaN(tTarget) || dir * (capPx - tTarget) < 0) tTarget = capPx;
                }
                ocoCount++;
                string oco = "FASTX" + cur.Date.ToString("yyyyMMdd") + "_" + ocoCount;
                stopOrder = SubmitOrderUnmanaged(0, dir > 0 ? OrderAction.Sell : OrderAction.BuyToCover, OrderType.StopMarket, tQty, 0, tStop, oco, StopName);
                if (!double.IsNaN(tTarget))
                    targetOrder = SubmitOrderUnmanaged(0, dir > 0 ? OrderAction.Sell : OrderAction.BuyToCover, OrderType.Limit, tQty, tTarget, 0, oco, TargetName);
                if (State == State.Realtime)
                    Print("LucidFAST: " + module + (dir > 0 ? " LONG " : " SHORT ") + tQty + " @ " + tEntry + ", stop " + tStop + (double.IsNaN(tTarget) ? "" : ", target " + tTarget));
                Phone("LucidFAST entry", module + (dir > 0 ? " LONG " : " SHORT ") + tQty + " MNQ @ " + tEntry + ", stop " + tStop + (double.IsNaN(tTarget) ? "" : ", target " + tTarget)
                    + " (risk about $" + Math.Round(Math.Abs(tEntry - tStop) * tQty * pv) + ")");
                return;
            }
            if (n == StopName || n == TargetName || n == CloseName)
            {
                if (!double.IsNaN(tEntry)) dayPnl += tDir * (price - tEntry) * quantity * pv - 2 * CommissionPerSide * quantity;
                dayLow = Math.Min(dayLow, dayPnl);
                if (Position.MarketPosition == MarketPosition.Flat || (o.OrderState == OrderState.Filled && o.Filled >= tQty))
                {
                    if (n != StopName) CancelIfWorking(stopOrder);
                    if (n != TargetName) CancelIfWorking(targetOrder);
                    if (State == State.Realtime) Print("LucidFAST: " + active + " trade closed (" + n + "), day P&L $" + Math.Round(dayPnl, 2));
                    Phone("LucidFAST exit", active + " trade closed at " + price + " (" + (n == StopName ? "stop" : n == TargetName ? "target" : "closed") + "), day P&L $" + Math.Round(dayPnl, 2));
                    active = ""; tEntry = double.NaN; tStop = double.NaN; tTarget = double.NaN; tR = double.NaN; tBE = false;
                }
            }
        }

        #region Properties
        [NinjaScriptProperty]
        [Display(Name = "Mode (OneMicroEval then OneMicroFunded = TRADING_PLAN.md; OneMicroDriveEval then OneMicroDriveFunded = the same plus the opening drive; Custom = your own settings; all others are old and locked)", Order = 0, GroupName = "1. Mode")]
        public LucidFastMode Mode { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Unlock the old modes ($200 to $650 a trade: too much for $1,000 of room)", Order = 1, GroupName = "1. Mode")]
        public bool UnlockOldModes { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Custom: MMZ module", Order = 1, GroupName = "2. Custom settings (used only in Custom mode)")]
        public bool UseMmz { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Custom: breakout module", Order = 2, GroupName = "2. Custom settings (used only in Custom mode)")]
        public bool UseBreakout { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Custom: noise band", Order = 3, GroupName = "2. Custom settings (used only in Custom mode)")]
        public bool UseNoise { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Custom: ICT module", Order = 4, GroupName = "2. Custom settings (used only in Custom mode)")]
        public bool UseIct { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Custom: opening drive", Order = 9, GroupName = "2. Custom settings (used only in Custom mode)")]
        public bool UseDrive { get; set; }
        [NinjaScriptProperty]
        [Range(20, 5000)]
        [Display(Name = "Custom: risk per trade ($)", Order = 5, GroupName = "2. Custom settings (used only in Custom mode)")]
        public double RiskUsd { get; set; }
        [NinjaScriptProperty]
        [Range(50, 5000)]
        [Display(Name = "Custom: daily stop ($)", Order = 6, GroupName = "2. Custom settings (used only in Custom mode)")]
        public double DayLossUsd { get; set; }
        [NinjaScriptProperty]
        [Range(0, 10000)]
        [Display(Name = "Custom: daily profit cap ($, 0 = off)", Order = 7, GroupName = "2. Custom settings (used only in Custom mode)")]
        public double DayProfitUsd { get; set; }
        [NinjaScriptProperty]
        [Range(50, 5000)]
        [Display(Name = "Custom: hard cap per trade ($)", Order = 8, GroupName = "2. Custom settings (used only in Custom mode)")]
        public double HardCapUsd { get; set; }

        [NinjaScriptProperty]
        [Range(1, 20)]
        [Display(Name = "Max micros", Order = 1, GroupName = "3. Always")]
        public int MaxQty { get; set; }
        [NinjaScriptProperty]
        [Range(0.0, 10.0)]
        [Display(Name = "Commission per side per contract ($)", Order = 2, GroupName = "3. Always")]
        public double CommissionPerSide { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "VIX filter for noise band and ICT", Order = 3, GroupName = "3. Always")]
        public bool UseVixFilter { get; set; }
        [NinjaScriptProperty]
        [Range(1.0, 2.0)]
        [Display(Name = "VIX ratio", Order = 4, GroupName = "3. Always")]
        public double VixRatio { get; set; }

        [NinjaScriptProperty]
        [Range(2, 60)]
        [Display(Name = "Noise: days for the average move", Order = 1, GroupName = "4. Noise band")]
        public int LookDays { get; set; }
        [NinjaScriptProperty]
        [Range(0.1, 5.0)]
        [Display(Name = "Noise: area width (x average move)", Order = 2, GroupName = "4. Noise band")]
        public double BandMult { get; set; }
        [NinjaScriptProperty]
        [Range(0.05, 5.0)]
        [Display(Name = "Noise: hard stop (% of price)", Order = 3, GroupName = "4. Noise band")]
        public double StopPct { get; set; }

        [NinjaScriptProperty]
        [Range(5, 120)]
        [Display(Name = "ICT: stop = extreme of the last N one-minute bars", Order = 1, GroupName = "5. ICT module")]
        public int IctLegBars { get; set; }
        [NinjaScriptProperty]
        [Range(0, 10)]
        [Display(Name = "ICT: trailing stop distance (R), 0 = off", Order = 2, GroupName = "5. ICT module")]
        public double IctTrailR { get; set; }
        [NinjaScriptProperty]
        [Range(0, 10)]
        [Display(Name = "ICT: start trailing after (R)", Order = 3, GroupName = "5. ICT module")]
        public double IctTrailAfterR { get; set; }
        [NinjaScriptProperty]
        [Range(600, 900)]
        [Display(Name = "ICT: last entry bar (minutes after midnight NY)", Order = 4, GroupName = "5. ICT module")]
        public int IctLastEntryMinute { get; set; }
        [NinjaScriptProperty]
        [Range(600, 959)]
        [Display(Name = "ICT: exit at (minutes after midnight NY)", Order = 5, GroupName = "5. ICT module")]
        public int IctExitMinute { get; set; }

        [NinjaScriptProperty]
        [Range(0.05, 3.0)]
        [Display(Name = "Breakout: entry distance (x yesterday range)", Order = 1, GroupName = "6. Breakout")]
        public double EntryK { get; set; }
        [NinjaScriptProperty]
        [Range(0.05, 3.0)]
        [Display(Name = "Breakout: stop distance (x yesterday range)", Order = 2, GroupName = "6. Breakout")]
        public double StopR { get; set; }
        [NinjaScriptProperty]
        [Range(0.05, 3.0)]
        [Display(Name = "Breakout: target distance (x yesterday range)", Order = 3, GroupName = "6. Breakout")]
        public double TargetR { get; set; }

        [NinjaScriptProperty]
        [Range(0.0, 1.0)]
        [Display(Name = "MMZ: touch tolerance (% of price)", Order = 1, GroupName = "7. MMZ module")]
        public double MmzTolPct { get; set; }
        [NinjaScriptProperty]
        [Range(0.05, 2.0)]
        [Display(Name = "MMZ: reversal needed (% of price)", Order = 2, GroupName = "7. MMZ module")]
        public double MmzConfPct { get; set; }
        [NinjaScriptProperty]
        [Range(0.0, 1.0)]
        [Display(Name = "MMZ: stop buffer beyond the turn (% of price)", Order = 3, GroupName = "7. MMZ module")]
        public double MmzStopBufPct { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "MMZ uses (own lines / automatic draws)", Order = 1, GroupName = "8. Own lines (a text file)")]
        public LucidDrawSource DrawSource { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Lines file (empty = Documents\\NinjaTrader 8\\LucidFAST_draws.txt)", Order = 2, GroupName = "8. Own lines (a text file)")]
        public string DrawsFile { get; set; }
        [NinjaScriptProperty]
        [Range(0.0, 1.0)]
        [Display(Name = "Own lines: touch tolerance (% of price)", Order = 3, GroupName = "8. Own lines (a text file)")]
        public double MmzHisTolPct { get; set; }
        [NinjaScriptProperty]
        [Range(0.05, 2.0)]
        [Display(Name = "Own lines: reversal needed (% of price)", Order = 4, GroupName = "8. Own lines (a text file)")]
        public double MmzHisConfPct { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Custom: MMZ style (Eval modes = Auto, Funded = TurnLondon)", Order = 1, GroupName = "9. MMZ v2")]
        public LucidMmzStyle MmzStyle { get; set; }
        [NinjaScriptProperty]
        [Range(20, 600)]
        [Display(Name = "Auto: trading days compared", Order = 2, GroupName = "9. MMZ v2")]
        public int AutoDays { get; set; }
        [NinjaScriptProperty]
        [Range(1, 600)]
        [Display(Name = "Auto: minimum days of history", Order = 3, GroupName = "9. MMZ v2")]
        public int AutoMinDays { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Auto: style while history is too short", Order = 4, GroupName = "9. MMZ v2")]
        public LucidMmzStyle AutoFallback { get; set; }
        [NinjaScriptProperty]
        [Range(0.0, 1.0)]
        [Display(Name = "Break & go: close beyond the draw (% of price)", Order = 5, GroupName = "9. MMZ v2")]
        public double BrkConfPct { get; set; }
        [NinjaScriptProperty]
        [Range(0.01, 2.0)]
        [Display(Name = "Break & go: stop on the other side of the draw (% of price)", Order = 6, GroupName = "9. MMZ v2")]
        public double BrkStopPct { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Phone alerts (09:30 plan, entries, exits, rejected orders)", Order = 1, GroupName = "10. Phone alerts")]
        public bool PhoneAlerts { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "ntfy URL (empty = Documents\\NTMonitor\\phone_url.txt)", Order = 2, GroupName = "10. Phone alerts")]
        public string PhoneUrl { get; set; }

        [NinjaScriptProperty]
        [Range(1000, 10000000)]
        [Display(Name = "Account start balance ($) - 25000 for a Lucid 25K, 50000 for a 50K (eval plans scale to the 50K rules)", Order = 1, GroupName = "11. Plans (Eval1M / Funded1M / FundedBalanced / EvalHighPass / FundedSafe)")]
        public double StartBalance { get; set; }
        [NinjaScriptProperty]
        [Range(1, 100)]
        [Display(Name = "Eval attempt when there is no saved state (1 = first eval, 2 = after a reset)", Order = 2, GroupName = "11. Plans (Eval1M / Funded1M / FundedBalanced / EvalHighPass / FundedSafe)")]
        public int EvalAttempt { get; set; }
        [NinjaScriptProperty]
        [Range(0, 100000)]
        [Display(Name = "Eval in progress: best day so far ($)", Order = 3, GroupName = "11. Plans (Eval1M / Funded1M / FundedBalanced / EvalHighPass / FundedSafe)")]
        public double StartBestDay { get; set; }
        [NinjaScriptProperty]
        [Range(0, 100)]
        [Display(Name = "Funded in progress: days of $100+ so far", Order = 4, GroupName = "11. Plans (Eval1M / Funded1M / FundedBalanced / EvalHighPass / FundedSafe)")]
        public int StartQualDays { get; set; }
        [NinjaScriptProperty]
        [Range(0, 500)]
        [Display(Name = "Eval in progress: trading days since it started (EvalHighPass raises the risk from day 13)", Order = 6, GroupName = "11. Plans (Eval1M / Funded1M / FundedBalanced / EvalHighPass / FundedSafe)")]
        public int StartEvalDays { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Forget the saved state for this account (start from the values above)", Order = 5, GroupName = "11. Plans (Eval1M / Funded1M / FundedBalanced / EvalHighPass / FundedSafe)")]
        public bool ResetState { get; set; }
        [NinjaScriptProperty]
        [Range(10, 100)]
        [Display(Name = "Eval consistency rule (%) - 40 = Lucid standard, 50 = with the paid add-on (best day <= this % of the profit)", Order = 7, GroupName = "11. Plans (Eval1M / Funded1M / FundedBalanced / EvalHighPass / FundedSafe)")]
        public int EvalConsistencyPct { get; set; }
        [NinjaScriptProperty]
        [Range(0, 100000)]
        [Display(Name = "Lucid daily loss limit ($) - the strategy never risks past this minus the buffer (0 = off)", Order = 1, GroupName = "12. Daily loss guard")]
        public double DailyLossLimitUsd { get; set; }
        [NinjaScriptProperty]
        [Range(0, 1000)]
        [Display(Name = "Safety buffer below the limit ($) - room for slippage", Order = 2, GroupName = "12. Daily loss guard")]
        public double DllBufferUsd { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Hedge guard: never take or hold the opposite side of another watched account (NQ/MNQ/ES/MES/YM/MYM/RTY/M2K; live only)", Order = 1, GroupName = "13. Cross-account hedge guard")]
        public bool HedgeGuard { get; set; }
        [NinjaScriptProperty]
        [Display(Name = "Watched accounts: name prefixes, comma-separated (LF = every Lucid account)", Order = 2, GroupName = "13. Cross-account hedge guard")]
        public string HedgeGuardAccounts { get; set; }
        #endregion
    }
}
