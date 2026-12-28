"""Every other idea we tested: ONE default setting each, taken from its source or its usual textbook form, never tuned.
A decision at bar i uses only data up to the close of bar i and is filled at the open of bar i+1 (or at a resting stop order)."""
import numpy as np, pandas as pd
from engine import T, Tape, stop_entry
from strategies import O930, C1559, drive_signal, nm, vb

LAST = T(15, 59)


def atr(b, k=14):
    """Average regular-session range of the last k days, known before today."""
    return pd.Series(b.rH - b.rL).rolling(k).mean().shift(1).to_numpy()


def span(b, a, z):
    """High and low of slots [a, z)."""
    with np.errstate(all='ignore'): return np.fmax.reduce(b.H[:, a:z], 1), np.fmin.reduce(b.L[:, a:z], 1)


def at(b, name, day_side, j, stop, last=LAST, tgt=None):
    """One trade a day at the open of slot j; day_side and stop (distance) are arrays per day, 0 or NaN = no trade."""
    t = Tape(b, name)
    for d in np.flatnonzero(np.nan_to_num(day_side) != 0):
        s, px = int(day_side[d]), b.O[d, j]
        if stop[d] > 0: t.take(d, j, s, px, px - s * stop[d], last=last, tgt=None if tgt is None else px + s * tgt[d])
    return t


def brk(b, name, hi, lo, a, z, stop=None, last=LAST, ok=None, tgt=None):
    """First touch beyond hi / lo between slots a and z. stop: distance per day, None = the other side of the range."""
    t = Tape(b, name)
    for d in range(b.n):
        if not np.isfinite(hi[d]) or (ok is not None and not ok[d]): continue
        e = stop_entry(b, d, a, z, hi[d] + b.tick, lo[d] - b.tick)
        if e and e[1] and (stop is None or stop[d] > 0):
            j, s, px = e
            t.take(d, j, s, px, (lo[d] if s > 0 else hi[d]) if stop is None else px - s * stop[d], last=last, tgt=None if tgt is None else px + s * tgt[d])
    return t


# ---------- breakouts ----------
def orb(b, m): return brk(b, f'Opening range {m} min', *span(b, O930, O930 + m), O930 + m, T(12))

def orb_candle(b):
    """Zarattini: enter 09:35 in the direction of the first 5-minute candle, stop at its other end, target 10R."""
    hi, lo = span(b, O930, O930 + 5); s = np.sign(b.C[:, O930 + 4] - b.rO); px = b.O[:, O930 + 5]; R = np.where(s > 0, px - lo, hi - px)
    return at(b, 'First 5-min candle, 10R', s, O930 + 5, R, tgt=10 * R)

def first_hour(b, stop_pct=.12, tgt=.5):
    """stefandevelops: two 5-minute closes beyond the first-hour range, stop just back inside, target half the range."""
    t = Tape(b, 'First hour, 2 closes outside'); a = T(10, 30); hi, lo = span(b, O930, a)
    for d in range(b.n):
        for i in range(a + 9, T(13), 5):
            c, p = b.C[d, i], b.C[d, i - 5]; s = 1 if min(c, p) > hi[d] else -1 if max(c, p) < lo[d] else 0
            if s:
                e = hi[d] if s > 0 else lo[d]; px, goal = b.O[d, i + 1], e + s * tgt * (hi[d] - lo[d])
                if s * (goal - px) > 0: t.take(d, i + 1, s, px, e - s * e * stop_pct / 100, tgt=goal, last=T(15, 54))
                break
    return t

def overnight_break(b): return brk(b, 'Overnight high/low break', *span(b, 0, O930), O930, T(12), .25 * atr(b))
def prev_day_break(b): return brk(b, "Yesterday's high/low break", b.prev(b.rH), b.prev(b.rL), O930, T(14), .25 * atr(b))
def inside_day(b): return brk(b, 'Break after an inside day', b.prev(b.rH), b.prev(b.rL), O930, T(14), .25 * atr(b), ok=(b.prev(b.rH) < b.prev(b.rH, 2)) & (b.prev(b.rL) > b.prev(b.rL, 2)))
def power_hour(b): return brk(b, 'New day high/low after 15:00', *span(b, O930, T(15)), T(15), T(15, 45), .1 * atr(b))

def nr7(b):
    r = pd.Series(b.rH - b.rL); t = vb(b, ok=(r <= r.rolling(7).min()).shift(1).fillna(False).to_numpy(bool)); t.name = 'VB after narrowest day of 7'
    return t

def opening_drive(b, m=15, back=.05, go=.15):
    """Older project: go with a one-way first quarter of an hour, hold until the close (rule: strategies.drive_signal)."""
    return at(b, f'Opening drive {m} min', drive_signal(b, m, back, go)[0], O930 + m, drive_signal(b, m, back, go)[1])

def asia_break(b):
    """London breakout: range 19:00-02:59, break 03:00-07:00, stop other side, out before the US data."""
    return brk(b, 'London break of Asia range', *span(b, T(19), T(3)), T(3), T(7), last=T(8, 24))

def squeeze(b, n=20):
    """15-minute Bollinger inside Keltner, then the first close outside the Bollinger band; stop 1.5 ATR, out at the close."""
    t = Tape(b, 'Squeeze breakout 15 min'); g = np.arange(O930 + 14, LAST + 1, 15)
    c = b.C[:, g]; h = np.stack([b.H[:, i - 14:i + 1].max(1) for i in g], 1); l = np.stack([b.L[:, i - 14:i + 1].min(1) for i in g], 1)
    C, H, L = (pd.Series(x.ravel()) for x in (c, h, l)); m, sd = C.rolling(n).mean(), C.rolling(n).std(); a = (H - L).rolling(n).mean()
    sq = (2 * sd < 1.5 * a).shift(1, fill_value=False); s = np.where(sq & (C > m + 2 * sd), 1, np.where(sq & (C < m - 2 * sd), -1, 0)).reshape(c.shape); a = a.to_numpy().reshape(c.shape)
    for d in range(1, b.n):
        busy = -1
        for q in np.flatnonzero(s[d, :-2]):
            j = g[q] + 1
            if j > busy: px = b.O[d, j]; busy = t.take(d, j, int(s[d, q]), px, px - s[d, q] * 1.5 * a[d, q])
    return t


# ---------- momentum at a fixed time ----------
def news(b, h, m, x=3.):
    """Follow a release minute at least x times its usual size for 29 minutes (price-only stand-in for a data surprise)."""
    i = T(h, m); r = b.C[:, i] / b.O[:, i] - 1; use = pd.Series(np.abs(r)).rolling(60).mean().shift(1).to_numpy(); px = b.O[:, i + 1]
    return at(b, f'Follow the {h:02d}:{m:02d} news minute', np.where(np.abs(r) >= x * use, np.sign(r), 0), i + 1, np.maximum(1.5 * np.abs(r), .0025) * px, last=i + 29)

def last_half_hour(b):
    """Gao, Han, Li, Zhou: the first half hour (from yesterday's close) predicts the last one."""
    return at(b, 'First half hour -> last', np.sign(b.C[:, T(9, 59)] - b.prev(b.rC)), T(15, 30), .25 * atr(b))

def big_down_close(b, x=.02):
    """Hall 2026: short 15:31-15:59 when the day is down x or more at 15:30, stop 0.5%."""
    return at(b, f'Short last half hour after -{100*x:.0f}%', np.where(b.C[:, T(15, 30)] / b.prev(b.rC) - 1 <= -x, -1, 0), T(15, 31), .005 * b.O[:, T(15, 31)])

def afternoon_trend(b):
    mv = b.C[:, T(13, 59)] - b.rO; return at(b, 'Join a trend day at 14:00', np.where(np.abs(mv) > .5 * atr(b), np.sign(mv), 0), T(14), .25 * atr(b))

def premarket(b):
    mv = b.C[:, T(9, 29)] - b.O[:, T(8, 30)]; return at(b, 'Follow 08:30-09:29', np.where(np.abs(mv) > .25 * atr(b), np.sign(mv), 0), O930, .25 * atr(b))

def gap_go(b):
    g = b.rO - b.prev(b.rC); return at(b, 'Follow a gap > 0.5 ATR', np.where(np.abs(g) > .5 * atr(b), np.sign(g), 0), O930 + 1, .25 * atr(b))


# ---------- reversals ----------
def gap_fade(b):
    g = b.rO - b.prev(b.rC); a = atr(b); ok = (np.abs(g) > .1 * a) & (np.abs(g) < .5 * a)
    return at(b, 'Fade a small gap to the close', np.where(ok, -np.sign(g), 0), O930 + 1, np.abs(g), tgt=np.abs(g), last=T(12))

def oops(b):
    """Larry Williams: open beyond yesterday's extreme, enter when price comes back inside, stop at today's extreme."""
    t = Tape(b, 'Oops (failed gap)'); ph, pl = b.prev(b.rH), b.prev(b.rL)
    for d in range(1, b.n):
        s = 1 if b.rO[d] < pl[d] else -1 if b.rO[d] > ph[d] else 0
        if s:
            e = stop_entry(b, d, O930 + 1, T(12), pl[d] if s > 0 else None, ph[d] if s < 0 else None)
            if e: j, s, px = e; t.take(d, j, s, px, b.L[d, O930:j].min() - b.tick if s > 0 else b.H[d, O930:j].max() + b.tick)
    return t

def vwap_fade(b, k=2.):
    """Fade a 5-minute close 2 sd from VWAP, target VWAP, stop 1 sd further."""
    t = Tape(b, 'Fade 2 sd from VWAP'); w = b.vwap(); v = b.V[:, O930:LAST + 1]; p = (b.H + b.L + b.C)[:, O930:LAST + 1] / 3
    with np.errstate(all='ignore'): sd = np.sqrt(np.maximum(np.cumsum(p * p * v, 1) / np.cumsum(v, 1) - w[:, O930:LAST + 1] ** 2, 0))
    for d in range(b.n):
        busy = -1
        for i in range(T(10) + 4, T(15), 5):
            q = sd[d, i - O930]; z = b.C[d, i] - w[d, i]
            if i >= busy and q > 0 and abs(z) > k * q:
                s = -int(np.sign(z)); px = b.O[d, i + 1]
                if s * (w[d, i] - px) > 0: busy = t.take(d, i + 1, s, px, w[d, i] - s * (k + 1) * q, tgt=w[d, i])
    return t

def rsi_fade(b, m=30, lo=30, hold=8, n=14, stop=.5):
    """RSI on m-minute closes of the regular session, running across days: below lo buy, above 100 - lo sell. Out at RSI 50, after `hold` bars or at the close."""
    t = Tape(b, f'Fade RSI {lo}/{100 - lo}, {m} min'); g = np.arange(O930 + m - 1, LAST + 1, m); x = pd.Series(b.C[:, g].ravel()).diff(); a = atr(b)
    up, dn = (v.ewm(alpha=1 / n, adjust=False).mean() for v in (x.clip(lower=0), -x.clip(upper=0))); q = (100 * up / (up + dn)).to_numpy().reshape(b.n, -1)
    X = {s: np.zeros(b.C.shape, bool) for s in (1, -1)}; X[1][:, g] = q >= 50; X[-1][:, g] = q <= 50
    for d in range(20, b.n):
        busy = -1
        for k in np.flatnonzero((q[d, :-1] < lo) | (q[d, :-1] > 100 - lo)):
            j = g[k] + 1
            if j > busy and a[d] > 0: s = 1 if q[d, k] < lo else -1; px = b.O[d, j]; busy = t.take(d, j, s, px, px - s * stop * a[d], last=min(g[k] + hold * m, LAST), sig=X[s])
    return t

def rsi_dip(b, m=5, lo=30, out=50, n=14, stop=.5):
    """TikTok's "80% winners": buy when the 5-minute RSI goes under 30, sell when it is back over 50, flat at 15:59. The video names no stop: 0.5% of the price, the widest the plan allows."""
    t = Tape(b, f'Buy RSI under {lo}, {m} min'); g = np.arange(O930 + m - 1, LAST + 1, m); x = pd.Series(b.C[:, g].ravel()).diff()
    up, dn = (v.ewm(alpha=1 / n, adjust=False).mean() for v in (x.clip(lower=0), -x.clip(upper=0))); q = (100 * up / (up + dn)).to_numpy()
    new = np.r_[False, (q[1:] < lo) & (q[:-1] >= lo)].reshape(b.n, -1); X = np.zeros(b.C.shape, bool); X[:, g] = q.reshape(b.n, -1) > out
    for d in range(20, b.n):
        busy = -1
        for k in np.flatnonzero(new[d, :-1]):
            j = g[k] + 1
            if j > busy: px = b.O[d, j]; busy = t.take(d, j, 1, px, px * (1 - stop / 100), sig=X)
    return t

def day_zones(b, n=14, a=0, z0=T(18, 1), k=1., stop=.5, goal=True):
    """TikTok's "HOD/LOD indicator": the day's open (slot a) plus / minus the average distance of the last n days from the open to the high / low, fixed all day.
    Fade the first touch of each zone, target the open. The video hides its formula and names no stop: usual average, 0.5% of the price."""
    t = Tape(b, f'Fade the average day high/low, {n} days'); H, L = b.H[:, a:LAST + 1], b.L[:, a:LAST + 1]; o = pd.DataFrame(b.O[:, a:]).bfill(axis=1).iloc[:, 0].to_numpy()
    m = lambda x: k * pd.Series(x).rolling(n).mean().shift(1).to_numpy(); hi, lo = np.nanmax(H, 1), np.nanmin(L, 1); up, dn = o + m(hi - o), o - m(o - lo); z = slice(max(z0, a), T(15, 30))
    for d in range(n, b.n):
        for s, x in ((-1, b.H[d, z] >= up[d]), (1, b.L[d, z] <= dn[d])):
            if x.any(): j = z.start + int(np.argmax(x)) + 1; px = b.O[d, j]; t.take(d, j, s, px, px * (1 - s * stop / 100), tgt=o[d] if goal and s * (o[d] - px) > 0 else None)
    return t

def value_area(b, share=.7, bins=100):
    """80% rule: open outside yesterday's value area, two 30-minute closes back inside, target the other side."""
    t = Tape(b, '80% value-area rule'); a = atr(b)
    for d in range(1, b.n):
        p, v = ((b.H + b.L + b.C)[d - 1, O930:LAST + 1] / 3), b.V[d - 1, O930:LAST + 1]
        h, e = np.histogram(p, bins, weights=v); k = lo = hi = int(h.argmax()); got = h[k]
        while got < share * h.sum():
            up, dn = h[hi + 1] if hi + 1 < bins else -1, h[lo - 1] if lo else -1
            if up >= dn: hi += 1; got += up
            else: lo -= 1; got += dn
        vl, vh = e[lo], e[hi + 1]; s = 1 if b.rO[d] < vl else -1 if b.rO[d] > vh else 0
        for i in range(T(10, 29), T(14), 30) if s else ():
            if vl < b.C[d, i] < vh and vl < b.C[d, i - 30] < vh:
                px = b.O[d, i + 1]; goal, st = (vh, vl) if s > 0 else (vl, vh)
                if s * (goal - px) > 0 and a[d] > 0: t.take(d, i + 1, s, px, st - s * .1 * a[d], tgt=goal)
                break
    return t


def early_dip(b, a=T(6, 30), z=T(7, 29), stop=.1):
    """Scout's find: below yesterday's 16:00 close at 06:30, buy and sell an hour later. On the bench since it loses from April 2026 on."""
    x = b.C[:, a - 1] < b.prev(b.rC); return at(b, 'Early dip 06:30', np.where(x, 1, 0), a, stop * atr(b), last=z)


# ---------- drifts ----------
def drift(b, name, a, z, side=1, ok=None): return at(b, name, np.full(b.n, side) if ok is None else np.where(ok, side, 0), a, atr(b), last=z)
def gold_night(b): return drift(b, 'Long 18:01-07:59', T(18, 1), T(7, 59))
def europe_open(b): return drift(b, 'Long 02:00-02:59', T(2), T(2, 59))
def month_turn(b):
    m = b.date.month.to_numpy(); left = np.r_[m[1:] != m[:-1], False]; first = pd.Series(np.r_[True, m[1:] != m[:-1]]).rolling(3, 1).max().to_numpy(bool)
    return drift(b, 'Long at turn of month', O930, LAST, ok=left | first)     # shortcut: 'last day of the month' read from the data; the exchange calendar gives it in advance


# ---------- indicators on 5-minute bars, always in the market from 09:55 ----------
def ema_cross(b, f=9, s=21):
    t = Tape(b, f'EMA {f}/{s} cross 5 min'); g = np.arange(O930 + 4, LAST + 1, 5); c = pd.Series(b.C[:, g].ravel()); a = atr(b)
    up = (c.ewm(span=f).mean() > c.ewm(span=s).mean()).to_numpy().reshape(b.n, -1)
    X = np.zeros(b.C.shape, bool); X[:, g[1:]] = up[:, 1:] != up[:, :-1]          # every cross after the entry is against us
    for d in range(b.n):
        busy = -1
        for i in np.flatnonzero(X[d, :LAST - 5]):
            if i >= max(busy, T(9, 54)) and a[d] > 0:
                side = 1 if up[d, (i - O930) // 5] else -1; px = b.O[d, i + 1]; busy = t.take(d, i + 1, side, px, px - side * .25 * a[d], sig=X)
    return t


def every(b):
    """All of them on one instrument."""
    f = [lambda b: orb(b, 5), lambda b: orb(b, 15), lambda b: orb(b, 30), lambda b: orb(b, 60), orb_candle, first_hour, overnight_break, prev_day_break, inside_day, power_hour, nr7,
         asia_break, squeeze, lambda b: news(b, 8, 30), lambda b: news(b, 10, 0), last_half_hour, big_down_close, opening_drive, afternoon_trend, premarket, gap_go, gap_fade, oops, vwap_fade, day_zones, value_area, rsi_fade, rsi_dip, early_dip,
         gold_night, europe_open, month_turn, ema_cross]
    for g in f: yield g(b)
