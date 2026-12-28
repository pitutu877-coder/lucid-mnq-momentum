// Just enough of NinjaTrader 8 to run ninjatrader/LucidFAST.cs unchanged on 1-minute bars.
// Fills are cautious: market = next open, stop = its price or the open if price gapped past it, stop before target,
// target needs one tick through and never fills in the minute of the entry.
using System;
using System.Collections.Generic;
using System.Linq;
using NinjaTrader.Cbi;
using NinjaTrader.Data;

namespace NinjaTrader.Core { public static class Globals { public static class GeneralOptions { public static TimeZoneInfo TimeZoneInfo; } } }
namespace NinjaTrader.NinjaScript.Indicators { public class Unused { } }
namespace NinjaTrader.Data
{
    public enum BarsPeriodType { Tick, Minute, Day }
    public class BarsPeriod { public BarsPeriodType BarsPeriodType = BarsPeriodType.Minute; public int Value = 1; }
}
namespace NinjaTrader.Cbi
{
    public enum MarketPosition { Long, Short, Flat }
    public enum OrderAction { Buy, BuyToCover, Sell, SellShort }
    public enum OrderType { Limit, Market, MIT, StopLimit, StopMarket }
    public enum OrderState { Initialized, Submitted, Accepted, TriggerPending, Working, ChangePending, ChangeSubmitted, CancelPending, CancelSubmitted, Cancelled, Rejected, PartFilled, Filled, Unknown }
    public enum ErrorCode { NoError }
    public enum TimeInForce { Day, Gtc }
    public enum AccountItem { CashValue }
    public enum Currency { UsDollar }
    public class MasterInstrument
    {
        public string Name = "MNQ"; public double PointValue = 2, TickSize = .25;
        public double RoundToTickSize(double p) { return Math.Round(p / TickSize, MidpointRounding.AwayFromZero) * TickSize; }
    }
    public class Instrument { public MasterInstrument MasterInstrument = new MasterInstrument(); public string FullName = "MNQ"; }
    public class Position { public MarketPosition MarketPosition = MarketPosition.Flat; public int Quantity; public Instrument Instrument; }
    public class PositionEventArgs : EventArgs { }
    public class Account
    {
        public static List<Account> All = new List<Account>(); public string Name = "Sim101"; public double Cash = 25000; public List<Position> Positions = new List<Position>();
#pragma warning disable 67
        public event EventHandler<PositionEventArgs> PositionUpdate;
        public double Get(AccountItem i, Currency c) { return Cash; }
    }
    public class Order
    {
        public string Name, Oco; public OrderState OrderState = OrderState.Working; public OrderType OrderType; public OrderAction OrderAction;
        public int Quantity, Filled; public double AverageFillPrice, LimitPrice, StopPrice; public long Born;
        public bool IsBuy { get { return OrderAction == OrderAction.Buy || OrderAction == OrderAction.BuyToCover; } }
    }
    public class Execution { public Order Order; }
}
namespace NinjaTrader.NinjaScript
{
    public enum State { SetDefaults, Configure, DataLoaded, Historical, Transition, Realtime, Terminated }
    public enum Calculate { OnBarClose, OnEachTick, OnPriceChange }
    public enum StartBehavior { WaitUntilFlat, ImmediatelySubmit }
    public enum RealtimeErrorHandling { StopCancelClose, IgnoreAllErrors }
    public class NinjaScriptPropertyAttribute : Attribute { }
    public class Series<T> { readonly T[] a = new T[4096]; int n; public void Add(T x) { a[n++ & 4095] = x; } public T this[int ago] { get { return a[(n - 1 - ago) & 4095]; } } }
}
namespace NinjaTrader.NinjaScript.Strategies
{
    public abstract class Strategy
    {
        public string Description, Name; public Calculate Calculate; public bool IsUnmanaged, IsExitOnSessionCloseStrategy; public StartBehavior StartBehavior;
        public TimeInForce TimeInForce; public RealtimeErrorHandling RealtimeErrorHandling; public int BarsRequiredToTrade, BarsInProgress;
        public State State; public Account Account = new Account(); public Position Position = new Position(); public Instrument Instrument = new Instrument(); public BarsPeriod BarsPeriod = new BarsPeriod();
        static Series<T>[] Two<T>() { return new[] { new Series<T>(), new Series<T>() }; }
        public readonly Series<DateTime>[] Times = Two<DateTime>();
        public readonly Series<double>[] Opens = Two<double>(), Highs = Two<double>(), Lows = Two<double>(), Closes = Two<double>(), Volumes = Two<double>();
        public readonly int[] CurrentBars = { -1, -1 };
        public int CurrentBar { get { return CurrentBars[BarsInProgress]; } }
        public Series<DateTime> Time { get { return Times[BarsInProgress]; } }
        public Series<double> Open { get { return Opens[BarsInProgress]; } } public Series<double> High { get { return Highs[BarsInProgress]; } }
        public Series<double> Low { get { return Lows[BarsInProgress]; } } public Series<double> Close { get { return Closes[BarsInProgress]; } }

        protected virtual void OnStateChange() { }
        protected virtual void OnBarUpdate() { }
        protected virtual void OnOrderUpdate(Order order, double limitPrice, double stopPrice, int quantity, int filled, double averageFillPrice, OrderState orderState, DateTime time, ErrorCode error, string comment) { }
        protected virtual void OnExecutionUpdate(Execution execution, string executionId, double price, int quantity, MarketPosition marketPosition, string orderId, DateTime time) { }

        protected void AddDataSeries(BarsPeriodType t, int v) { if (t != BarsPeriodType.Minute || v != 5) throw new NotSupportedException(); }
        protected void Print(object o) { Console.Error.WriteLine(o); }
        protected Order GetRealtimeOrder(Order o) { return o; }
        protected double GetCurrentBid() { return last; }
        protected double GetCurrentAsk() { return last; }
        protected void TriggerCustomEvent(Action<object> a, object s) { a(s); }
        protected Series<double> MIN(Series<double> x, int n) { throw new NotSupportedException("ICT module: not rebuilt here"); }
        protected Series<double> MAX(Series<double> x, int n) { throw new NotSupportedException("ICT module: not rebuilt here"); }

        // ---- orders
        readonly List<Order> book = new List<Order>(); long bar; double last, flow; DateTime now; public bool PositionLate; public Action<DateTime, Order, double> OnFill = delegate { };
        void Tell(Order o) { OnOrderUpdate(o, o.LimitPrice, o.StopPrice, o.Quantity, o.Filled, o.AverageFillPrice, o.OrderState, now, ErrorCode.NoError, ""); }
        void Side(Order o)      // NinjaTrader rejects such a stop, and the position would stay without one
        {
            if (o.OrderType == OrderType.StopMarket && (o.IsBuy ? o.StopPrice < last : o.StopPrice > last)) throw new Exception(now + ": " + o.Name + " at " + o.StopPrice + " is on the wrong side of the price " + last);
        }
        protected Order SubmitOrderUnmanaged(int series, OrderAction a, OrderType t, int q, double limit, double stop, string oco, string name)
        {
            Order o = new Order { OrderAction = a, OrderType = t, Quantity = q, LimitPrice = limit, StopPrice = stop, Oco = oco, Name = name, Born = bar };
            Side(o); book.Add(o); Tell(o); return o;
        }
        protected void ChangeOrder(Order o, int q, double limit, double stop) { o.Quantity = q; o.LimitPrice = limit; o.StopPrice = stop; Side(o); Tell(o); }
        protected void CancelOrder(Order o) { if (book.Remove(o)) { o.OrderState = OrderState.Cancelled; Tell(o); } }
        void Fill(Order o, double px)
        {
            book.Remove(o); o.OrderState = OrderState.Filled; o.Filled = o.Quantity; o.AverageFillPrice = px; last = px; OnFill(now, o, px);
            foreach (Order x in book.Where(x => o.Oco != "" && x.Oco == o.Oco).ToArray()) CancelOrder(x);
            Tell(o);
            int s = (Position.MarketPosition == MarketPosition.Long ? 1 : Position.MarketPosition == MarketPosition.Short ? -1 : 0) * Position.Quantity + (o.IsBuy ? 1 : -1) * o.Quantity;
            flow -= (o.IsBuy ? 1 : -1) * o.Quantity * px * Instrument.MasterInstrument.PointValue + .5 * o.Quantity; if (s == 0) { Account.Cash += flow; flow = 0; }      // cash moves when the position is closed
            Action set = () => { Position.Quantity = Math.Abs(s); Position.MarketPosition = s > 0 ? MarketPosition.Long : s < 0 ? MarketPosition.Short : MarketPosition.Flat; };
            if (!PositionLate) set();
            OnExecutionUpdate(new Execution { Order = o }, "", px, o.Quantity, Position.MarketPosition, "", now);
            if (PositionLate) set();
        }
        void Match(double o, double h, double l)
        {
            foreach (OrderType t in new[] { OrderType.Market, OrderType.StopMarket, OrderType.Limit })
                for (bool again = true; again;)
                {
                    again = false;
                    // of two entry stops the one nearer to the open goes first
                    foreach (Order x in book.Where(x => x.OrderType == t).OrderBy(x => Math.Abs(x.StopPrice - o)).ToArray())
                    {
                        if (!book.Contains(x)) continue;
                        bool old = x.Born < bar; double px;                                              // not old: born within this minute, its open is already over
                        if (t == OrderType.Market) { if (!old) continue; px = o; }
                        else if (t == OrderType.StopMarket) { if (x.IsBuy ? h < x.StopPrice : l > x.StopPrice) continue; px = !old ? x.StopPrice : x.IsBuy ? Math.Max(o, x.StopPrice) : Math.Min(o, x.StopPrice); }
                        else { if (!old || (x.IsBuy ? l > x.LimitPrice - .25 : h < x.LimitPrice + .25)) continue; px = x.LimitPrice; }
                        Fill(x, px); again = true;
                    }
                }
        }
        // ---- the replay
        public void Go(State s) { State = s; OnStateChange(); }
        void Push(int k, DateTime t, double o, double h, double l, double c, double v)
        {
            Times[k].Add(t); Opens[k].Add(o); Highs[k].Add(h); Lows[k].Add(l); Closes[k].Add(c); Volumes[k].Add(v);
            CurrentBars[k]++; BarsInProgress = k; OnBarUpdate(); BarsInProgress = 0;
        }
        DateTime end5; double o5, h5, l5, c5, v5; bool open5;
        void Close5() { if (open5) { open5 = false; Push(1, end5, o5, h5, l5, c5, v5); } }
        public void Minute(DateTime close, double o, double h, double l, double c, double v)       // PC clock, stamped with the closing time as NinjaTrader does
        {
            DateTime e = close.AddMinutes((5 - close.Minute % 5) % 5);
            if (e != end5) Close5();
            bar++; now = close; Match(o, h, l); last = c;
            if (!open5) { open5 = true; end5 = e; o5 = o; h5 = h; l5 = l; v5 = 0; }
            h5 = Math.Max(h5, h); l5 = Math.Min(l5, l); c5 = c; v5 += v;
            Push(0, close, o, h, l, c, v);
            if (close == e) Close5();
        }
    }
}
