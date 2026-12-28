"""1-minute bars -> trades. Worst-case fills: stop before target, targets need 1 tick through, costs always included."""
import os
import numpy as np, pandas as pd

DATA = os.environ.get('DESK_DATA', os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'data'))      # filled by get_data.py
S = 1380                                            # minutes in a Globex day, 18:00 -> 17:00 New York
# symbol: (tick, $ per point of the contract traded on Lucid, cost of a round trip in points = Lucid fees + 1 tick slippage per side)
SPEC = {'MNQ': (.25, 2., 1.), 'US100': (.25, 2., 1.), 'US500': (.25, 5., .7), 'ES': (.25, 5., .7), 'M2K': (.1, 5., .4), 'MYM': (1., .5, 4.), 'MGC': (.1, 10., .36), 'SIL': (.005, 1000., .0132), 'MCL': (.01, 100., .03),
        '6E': (.00005, 125000., .0001384), '6J': (5e-7, 12.5e6, 1.384e-6), '6B': (.0001, 62500., .000277), '6A': (.00005, 1e5, .000148), '6C': (.00005, 1e5, .000148),
        'BTC': (.1, .1, 0.), 'ETH': (.01, .1, 0.)}      # US100 / US500: raw index CFD, traded as MNQ / MES. ES prices are traded as MES. BTC and ETH only serve the order-flow test, Lucid has no crypto


def T(h, m=0):
    """New York clock time -> slot (minutes since 18:00)."""
    return (h * 60 + m - 1080) % 1440


class Bars:
    """Day x minute matrices O H L C V. Only full regular sessions are kept (half days dropped).
    opens: New York time of the market's own open. The clock is shifted so that this time sits at '09:30' for every strategy."""
    def __init__(self, sym, start='2018-01-01', end='2027-01-01', opens=(9, 30)):
        a = np.load(f'{DATA}/{sym}_1m.npy')
        ny = pd.DatetimeIndex(pd.to_datetime(a[:, 0].astype('int64'), unit='s', utc=True)).tz_convert('America/New_York').tz_localize(None)
        ny = ny + pd.Timedelta(minutes=570 - opens[0] * 60 - opens[1])
        slot = (ny.hour * 60 + ny.minute - 1080).to_numpy() % 1440
        day = (ny + pd.Timedelta(hours=6)).normalize().to_numpy()        # the 18:00 session belongs to the next date
        ok = (slot < S) & (day >= np.datetime64(start)) & (day < np.datetime64(end))
        ok &= np.isin(day.astype('datetime64[D]').astype(int) % 7, (2, 3), invert=True)    # no Saturday or Sunday (crypto)
        a, slot, day = a[ok], slot[ok], day[ok]
        dates, d = np.unique(day, return_inverse=True)
        M = np.full((a.shape[1] - 1, len(dates), S), np.nan)           # a 7th file column is delta (buyers minus sellers)
        M[:, d, slot] = a[:, 1:].T
        rth = slice(T(9, 30), T(16))
        full = (~np.isnan(M[3][:, rth])).sum(1) >= 380
        M, dates = M[:, full], dates[full]
        c = pd.DataFrame(M[3]).ffill(axis=1).to_numpy()                  # quiet minutes: flat bar at the last close
        gap = np.isnan(M[3])
        for i in range(4):
            M[i][gap] = c[gap]
        for i in range(4, len(M)):
            M[i][gap] = 0
        pc = np.c_[M[0][:, :1], c[:, :-1]]                               # bad prints: open >2% away from both the last and its own close
        bad = (np.abs(M[0] / pc - 1) > .02) & (np.abs(M[0] / c - 1) > .02)
        self.repaired = [(str(dates[i])[:10], int(j)) for i, j in np.argwhere(bad)]
        M[0][bad] = pc[bad]; M[1][bad] = np.maximum(pc, c)[bad]; M[2][bad] = np.minimum(pc, c)[bad]
        self.sym, self.O, self.H, self.L, self.C, self.V = sym, *M[:5]
        self.D = M[5] if len(M) > 5 else None
        self.date = pd.DatetimeIndex(dates); self.n = len(dates)
        self.tick, self.pv, self.cost = SPEC[sym]
        self.rO, self.rC = self.O[:, T(9, 30)], self.C[:, T(15, 59)]
        self.rH, self.rL = np.nanmax(self.H[:, rth], 1), np.nanmin(self.L[:, rth], 1)

    def prev(self, x, k=1):
        """Value of the previous trading day (never today)."""
        r = np.full(len(x), np.nan); r[k:] = x[:-k]; return r

    def vwap(self, a=T(9, 30), z=T(16)):
        """Session VWAP including the current bar; NaN outside [a, z)."""
        p = (self.H + self.L + self.C)[:, a:z] / 3 * self.V[:, a:z]
        w = np.full_like(self.C, np.nan)
        with np.errstate(all='ignore'):
            w[:, a:z] = np.cumsum(p, 1) / np.cumsum(self.V[:, a:z], 1)
        return w


def walk(b, d, j, side, px, stop, tgt=None, last=T(15, 59), sig=None, trail=None, be=None):
    """Exit of one trade filled in bar j at px. sig[d, i] True = leave at the open of bar i+1.
    trail=(after_R, dist_R): stop follows the best price of PAST bars. be=R: stop to entry after +R.
    Returns (exit slot, points before cost, worst open points, best open points)."""
    s = side
    hi, lo = (b.H[d, j:last + 1], b.L[d, j:last + 1]) if s > 0 else (-b.L[d, j:last + 1], -b.H[d, j:last + 1])
    op, cl, p, st = b.O[d, j:last + 1] * s, b.C[d, j:last + 1] * s, px * s, stop * s
    n = len(lo); R = p - st
    line = np.full(n, st)
    if trail or be:
        best = np.maximum.accumulate(np.r_[cl[0], hi[1:]])               # on the entry bar only its close is known to be ours
        past = np.r_[-np.inf, best[:-1]]
        if be: line = np.where(past - p >= be * R, np.maximum(line, p), line)
        if trail: line = np.where(past - p >= trail[0] * R, np.maximum(line, past - trail[1] * R), line)
        line = np.maximum.accumulate(line)
    first = lambda x: int(np.argmax(x)) if x.any() else n
    i_s = first(lo <= line)
    i_t = n
    if tgt is not None:
        ht = hi >= tgt * s + b.tick; ht[0] = False                       # never a target on the entry bar
        i_t = first(ht)
    i_g = n
    if sig is not None and n > 2:
        x = sig[d, j + 1:last]                                           # decided at the close, done at the next open
        i_g = first(x) + 2 if x.any() else n
    e = min(i_s, i_t, i_g, n - 1)
    if i_g == e and i_g < n: out = op[e]; worst = min(lo[:e].min(), out)
    elif i_s == e: out = min(line[e], op[e]) if e else line[0]; worst = min(lo[:e].min(), out) if e else out
    elif i_t == e: out = tgt * s; worst = lo[:e + 1].min()
    else: out = cl[e]; worst = lo[:e + 1].min()
    top = np.r_[cl[0], hi[1:e] if e == i_s or e == i_g else hi[1:e + 1]].max() - b.tick       # must trade through to fill a limit
    return j + e, out - p, min(worst - p, 0.), max(top - p, 0.)


def stop_entry(b, d, a, z, up=None, dn=None):
    """First bar in [a, z] that trades through a buy stop (up) or sell stop (dn). Returns (slot, side, fill) or None."""
    h = b.H[d, a:z + 1] >= up if up is not None else np.zeros(z + 1 - a, bool)
    l = b.L[d, a:z + 1] <= dn if dn is not None else np.zeros(z + 1 - a, bool)
    x = h | l
    if not x.any(): return None
    i = int(np.argmax(x)); j = a + i
    if h[i] and l[i]: return j, 0, np.nan                                # both sides in one minute: unknowable, skip the day
    return (j, 1, max(up, b.O[d, j])) if h[i] else (j, -1, min(dn, b.O[d, j]))


def at_price(t, px, cost):
    """The same percentage moves at another price level (today's): fees, slippage and the size of one contract then weigh what they weigh today."""
    t, k = t.copy(), px / t.px
    for c in ('pts', 'mae', 'mfe'): t[c] = (t[c] + cost) * k - cost
    t['risk'] *= k; t['px'] = px; t['r'] = t.pts / t.risk
    return t


COLS = ['d', 'j', 'x', 'side', 'px', 'risk', 'pts', 'mae', 'mfe']


class Tape(list):
    """Collects trades; pts and mae are net of cost and in points of the contract."""
    def __init__(self, b, name): super().__init__(); self.b, self.name = b, name
    def take(self, d, j, side, px, stop, **kw):
        R = side * (px - stop)
        if not R > 0: return j
        x, pts, mae, mfe = walk(self.b, d, j, side, px, stop, **kw)
        self.append((d, j, x, side, px, R, pts - self.b.cost, mae - self.b.cost, mfe - self.b.cost)); return x
    def df(self):
        t = pd.DataFrame(self, columns=COLS)
        t['date'] = self.b.date[t.d.astype(int)] if len(t) else pd.DatetimeIndex([])
        t['pv'], t['name'] = self.b.pv, self.name
        t['r'] = t.pts / t.risk
        return t
