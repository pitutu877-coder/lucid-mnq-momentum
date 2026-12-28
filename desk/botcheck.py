"""Does the NinjaTrader bot trade what the backtest says? python3 desk/botcheck.py     (needs the .NET 8 SDK: apt install dotnet-sdk-8.0)
Runs the unchanged ninjatrader/LucidFAST.cs on the backtest's own minutes, on a PC clock in Berlin, and compares every trade.
Then it runs the two plan modes live and checks that they set the daily profit cap as the plan says."""
import os, subprocess, tempfile
from concurrent.futures import ThreadPoolExecutor
import numpy as np, pandas as pd
from engine import Bars
from lucid import EVAL, FUND
from run import EC, FC
from strategies import one_micro

HERE = os.path.dirname(os.path.abspath(__file__))
PLAN = dict(Mode='Custom', UseMmz=False, UseIct=False, UseBreakout=True, UseNoise=True, UseVixFilter=False, PhoneAlerts=False, MaxQty=1)
FREE = dict(RiskUsd=1e6, HardCapUsd=1e6, DayLossUsd=1e6, DayProfitUsd=0, DailyLossLimitUsd=0)                    # no dollar limits: compares the rules alone
MONEY = dict(RiskUsd=280, HardCapUsd=280, DayLossUsd=550, DayProfitUsd=500)                                      # the plan in the evaluation


def build(tmp):
    r = subprocess.run(['dotnet', 'build', f'{HERE}/botcheck/botcheck.csproj', '-c', 'Release', '-v', 'q', '-o', f'{tmp}/out', f'-p:BaseIntermediateOutputPath={tmp}/obj/'], capture_output=True, text=True)
    if r.returncode: raise SystemExit(r.stdout)


def bot(b, tmp, settings, days=slice(None), late=0, pc='Europe/Berlin', tag='x', live=None, pay=-1):
    """Trades of the bot: day, entry slot, side, entry price, points before costs, how it ended.
    live: day from which the bot trades live on a fresh $25,000 account (before it: history). pay: minutes from 18:00 after the fifth good day until the payout leaves, 0 = during that day after 15:30, -1 = no payouts."""
    dd = np.arange(b.n)[days]; ok = ~np.isnan(b.C[dd]); d, s = np.nonzero(ok)
    ny0 = (b.date[dd] - pd.Timedelta(hours=6)).to_numpy().astype('datetime64[m]').astype(float)
    np.c_[ny0[d] + s, *(x[dd][ok] for x in (b.O, b.H, b.L, b.C, b.V))].astype('<f8').tofile(f'{tmp}/{tag}.bin')
    os.makedirs(home := f'{tmp}/{tag}_pc/Documents'); start = 0 if live is None else ny0[live - dd[0]]                                # the bot keeps its account state in Documents
    r = subprocess.run(['dotnet', f'{tmp}/out/botcheck.dll', f'{tmp}/{tag}.bin', f'{tmp}/{tag}.csv', pc, str(late), str(start), str(pay), *(f'{k}={v}' for k, v in {**PLAN, **settings}.items())],
                       capture_output=True, text=True, cwd=home, env={**os.environ, 'HOME': os.path.dirname(home)})
    if r.returncode: raise SystemExit(r.stderr[-3000:])
    f = pd.read_csv(f'{tmp}/{tag}.csv', parse_dates=['ny'])
    if f.empty: return f                                                                                             # no trade at all, as in a locked mode
    e, x = f.iloc[::2].reset_index(drop=True), f.iloc[1::2].reset_index(drop=True)
    assert len(f) % 2 == 0 and e.name.str.match('NM|VB|OD').all() and x.name.str.startswith('X').all() and (e.side == -x.side).all() and (f.qty == 1).all(), 'entries and exits must alternate, one micro at a time'
    ses = e.ny + pd.Timedelta(hours=6); day = ses.dt.normalize()
    return pd.DataFrame(dict(date=day, j=((ses - day).dt.total_seconds() // 60).astype(int), side=e.side, px=e.price, gross=e.side * (x.price - e.price), end=x.name, setup=e.name.str[:2]))


def dollars(a, b): return (2 * a.gross - 1).groupby(a.date).sum().reindex(b.date, fill_value=0.).to_numpy()


def plan_modes(b, tmp, H=252, drive=False):
    """The modes OneMicroEval / OneMicroFunded (drive: OneMicroDrive...) trading live, against the bot with the cap set by hand every morning: every day must be identical.
    A payout leaves the funded account during the fifth good day, the same evening, at 11:00 the next day, or three evenings later. The bot rests until then, and one day longer when the money left after the close."""
    k = b.n - 3 * 252; caps = [*EC, None]; name = 'OneMicroDrive' if drive else 'OneMicro'; runs = [(name + m, w, d) for m, w in (('Eval', -1), ('Funded', 0), ('Funded', 30), ('Funded', 1020), ('Funded', 3 * 1440 + 30))[::3 if drive else 1] for d in range(k, b.n - H + 1, 63)]          # payouts do not depend on the setups: one timing is enough for the drive
    hand = lambda cap: dollars(bot(b, tmp, {**MONEY, 'UseDrive': drive, 'DayProfitUsd': cap or 0}, slice(k - 40, None), tag=f'cap{cap}{drive}'), b)
    live = lambda r: dollars(bot(b, tmp, dict(Mode=r[0], MaxQty=20), slice(r[2] - 40, r[2] + H), tag=f'{r[0]}{r[1]}_{r[2]}', live=r[2], pay=r[1]), b)
    with ThreadPoolExecutor(4) as x: T = dict(zip(caps, x.map(hand, caps))); L = list(x.map(live, runs))
    ends = {}
    for (m, w, d), got in zip(runs, L):
        ev = m.endswith('Eval'); bal = best = good = paid = off = 0; line = -EVAL['mll']; end = 'still running'
        for i in range(d, d + H):
            need = max(EVAL['target'], best / EVAL['cons']) - bal; cap = EC[min(np.searchsorted(EC, need - 1e-9), len(EC) - 1)] if ev else FC[int(bal < 400)]
            want = 0. if off else T[cap][i]
            assert abs(got[i] - want) < 1e-6, (m, w, b.date[i], cap, got[i], want)
            bal += got[i]; best = max(best, got[i]); good += got[i] >= FUND['day_min']; line = max(line, min(bal - EVAL['mll'], EVAL['lock']))
            if bal <= line: end = 'lost'; break
            if ev and bal >= max(EVAL['target'], best / EVAL['cons']): end = 'passed'; break
            if off:
                off -= 1
                if not off: bal -= min(FUND['share'] * bal, FUND['pay_max']); good = 0; paid += 1; line = EVAL['lock']
            elif not ev and good >= FUND['days'] and bal >= 1000: off = w // 1440 + 1                                                         # days without trading
        assert not ev or not got[i + 1:].any(), (m, b.date[d], end, 'the bot must stop')                                                   # a lost funded account is closed by Lucid
        ends.setdefault((m, w), []).append((end, paid))
    for (m, w), e in ends.items():
        x = [q[0] for q in e]; print(f'{m}: {len(e)} live accounts, every day as with the cap set by hand:', ', '.join(f'{x.count(q)} {q}' for q in sorted(set(x))), '' if w < 0 else f'| {sum(q[1] for q in e)} payouts, the money leaves ' + (f'{w / 60:.1f} hours after 18:00' if w else 'during the fifth good day'))


def compare(a, t, b, name):
    """a = bot, t = backtest."""
    t = t.assign(gross=t.pts + b.cost); m = a.merge(t[['date', 'j', 'side', 'px', 'gross']], on=['date', 'j', 'side'], how='outer', suffixes=('_bot', '_test'), indicator=True); both = m[m._merge == 'both']
    print(f'{name}: bot {len(a)} trades, backtest {len(t)}, the same day, minute and side {len(both)} = {100*len(both)/max(len(a), len(t)):.1f}%')
    print(f'   points before costs: bot {a.gross.sum():+.0f}, backtest {t.gross.sum():+.0f}; on the common trades {both.gross_bot.sum():+.0f} and {both.gross_test.sum():+.0f}, result within 1 point in {100*(abs(both.gross_bot-both.gross_test) <= 1).mean():.1f}%')
    return m


if __name__ == '__main__':
    b = Bars('US100', '2014-11-01')
    with tempfile.TemporaryDirectory() as tmp:
        build(tmp)
        k = b.n - 252; jobs = [(drive, money) for drive in (False, True) for money in (False, True)]
        with ThreadPoolExecutor(4) as x: B = dict(zip(jobs, x.map(lambda j: bot(b, tmp, {**(MONEY if j[1] else FREE), 'UseDrive': j[0]}, slice(k - 40, None) if j[1] else slice(None), tag=f'{j[0]}{j[1]}'), jobs)))
        for drive in (False, True):
            print('\n--- the plan with the opening drive' if drive else '--- the plan'); compare(B[drive, False], one_micro(b, wide=9, drive=drive).df(), b, 'rules alone, 2015-2026')
            t = one_micro(b, drive=drive).df(); a = B[drive, True]; a = a[a.date >= b.date[k]]; compare(a, t[t.d >= k], b, "with the plan's dollar settings, last 12 months")
            day = dollars(a, b); print(f'   best day {day.max():+.0f}$ (cap 500), worst day {day.min():+.0f}$ (stop 550)')
            plan_modes(b, tmp, drive=drive)
        old = ('Eval', 'EvalSteady', 'Funded', 'Eval1M', 'Funded1M', 'EvalHighPass', 'FundedSafe', 'FundedBalanced')                                  # locked since v4.7. Without the lock this stops with "ICT module: not rebuilt here"
        with ThreadPoolExecutor(4) as x: assert not sum(map(len, x.map(lambda m: bot(b, tmp, dict(Mode=m, MaxQty=20), slice(b.n - 60, None), tag=m, live=b.n - 30), old))), 'a locked old mode has traded'
        print('\nthe eight old modes are locked: no orders, neither in history nor live')
