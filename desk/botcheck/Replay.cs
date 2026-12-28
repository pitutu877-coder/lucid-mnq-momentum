// botcheck <bars> <trades.csv> <PC time zone> <position after execution: 0/1> <live from this minute, 0 = never> <payout: minutes from 18:00 after the fifth good day until the money leaves, 0 = during that day after 15:30, -1 = no payouts> [Setting=value ...]
// bars: doubles, one row per minute = New York clock at the open (minutes since 1970), open, high, low, close, volume
using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using NinjaTrader.Cbi;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.Strategies;

static class Replay
{
    static void Main(string[] a)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        TimeZoneInfo pc = TimeZoneInfo.FindSystemTimeZoneById(a[2]), ny = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        NinjaTrader.Core.Globals.GeneralOptions.TimeZoneInfo = pc;
        LucidFAST bot = new LucidFAST { PositionLate = a[3] == "1" }; bot.Go(State.SetDefaults);
        for (int i = 6; i < a.Length; i++)
        {
            string[] kv = a[i].Split('='); var p = typeof(LucidFAST).GetProperty(kv[0]) ?? throw new Exception("unknown setting " + kv[0]);
            p.SetValue(bot, p.PropertyType.IsEnum ? Enum.Parse(p.PropertyType, kv[1]) : Convert.ChangeType(kv[1], p.PropertyType));
        }
        bot.Go(State.Configure); bot.Go(State.DataLoaded); bot.Go(State.Historical);
        using (StreamWriter w = new StreamWriter(a[1]))
        {
            w.WriteLine("ny,name,side,qty,price");
            bot.OnFill = (t, o, px) => w.WriteLine(TimeZoneInfo.ConvertTime(t, pc, ny).AddMinutes(-1).ToString("yyyy-MM-dd HH:mm") + "," + o.Name + "," + (o.IsBuy ? 1 : -1) + "," + o.Quantity + "," + px);
            double[] x = MemoryMarshal.Cast<byte, double>(File.ReadAllBytes(a[0])).ToArray(); DateTime e0 = new DateTime(1970, 1, 1);
            double live = double.Parse(a[4]), morning = 25000; bool on = false; int pay = int.Parse(a[5]), good = 0, left = -1; long evening = 0;
            for (int i = 0; i < x.Length; i += 6)
            {
                if (live > 0 && !on && x[i] >= live) { on = true; bot.Account.Cash = 25000; bot.Go(State.Transition); bot.Go(State.Realtime); }
                long day = (long)(x[i] + 360) / 1440; double min = (x[i] + 360) % 1440;            // a trading day starts at 18:00
                if (on && pay >= 0 && day != evening && min >= 30)                                  // Lucid's side, every evening: count the good days
                {
                    evening = day; if (bot.Account.Cash - morning >= 100) good++;
                    if (left > 0) left--; else if (good >= 5 && bot.Account.Cash >= 26000) left = pay / 1440;
                    morning = bot.Account.Cash;
                }
                bool sameDay = pay == 0 && good == 4 && min >= 1290 && bot.Position.MarketPosition == MarketPosition.Flat && bot.Account.Cash - morning >= 100 && bot.Account.Cash >= 26000;
                if (sameDay || left == 0 && min >= pay % 1440) { morning = bot.Account.Cash -= Math.Min(1000, (bot.Account.Cash - 25000) / 2); good = 0; left = -1; }   // half of the profit, at most $1,000
                bot.Minute(TimeZoneInfo.ConvertTime(e0.AddMinutes(x[i] + 1), ny, pc), x[i + 1], x[i + 2], x[i + 3], x[i + 4], x[i + 5]);
            }
        }
    }
}
