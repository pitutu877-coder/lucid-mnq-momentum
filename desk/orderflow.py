"""The order-flow setups that are taught most, as exact rules (research/orderflow.md, section 3A).
mode: 'with' = the flow condition holds, 'failed' = same price pattern but the flow condition does not hold, 'all' = flow ignored.
Order flow is worth something only if 'with' beats 'failed'."""
import numpy as np, pandas as pd
from engine import T, Tape

K = 5                                                                        # minutes per bar
B0 = T(9, 30) // K                                                           # first regular-session bar
W0, W1, END = T(10) // K, T(15) // K, T(15, 54)                              # signals 10:00-14:59, flat 15:55
LOOK = lambda x, n, f: getattr(pd.Series(x).rolling(n), f)()


def est_delta(b):
    """Stand-in where no buyer/seller data exists (NQ, ES, gold): where in its range the minute closed, times volume."""
    r = b.H - b.L
    return np.where(r > 0, (2 * (b.C - b.L) / np.where(r > 0, r, 1) - 1) * b.V, 0.)


def profile(b, share=.7, bins=100):
    """Value area low, high and busiest price of each day's 09:30-16:00."""
    out = np.full((3, b.n), np.nan); s = slice(T(9, 30), T(16)); P = (b.H + b.L + b.C)[:, s] / 3
    for d in range(b.n):
        h, e = np.histogram(P[d], bins, weights=b.V[d, s]); lo = hi = int(h.argmax()); got = h[lo]; need = share * h.sum()
        while got < need:
            up, dn = h[hi + 1] if hi + 1 < bins else -1, h[lo - 1] if lo else -1
            if up >= dn: hi += 1; got += up
            else: lo -= 1; got += dn
        out[:, d] = e[lo], e[hi + 1], (e[h.argmax()] + e[h.argmax() + 1]) / 2
    return out


class Five:
    """5-minute bars of every day, seen from one side: for shorts the prices and the delta are mirrored, so each rule is written once, for longs."""
    def __init__(self, b, side, D):
        n = b.C.shape[1] // K; r = lambda x: x[:, :n * K].reshape(b.n, n, K); s = self.s = side
        H, L = (b.H, b.L) if s > 0 else (-b.L, -b.H)
        self.O, self.C = s * r(b.O)[..., 0], s * r(b.C)[..., -1]
        with np.errstate(all='ignore'): self.H, self.L = np.fmax.reduce(r(H), 2), np.fmin.reduce(r(L), 2)
        self.V, self.D = r(b.V).sum(2), s * r(D).sum(2); self.sh = self.C.shape; self.L1, self.D1 = L, s * D          # L1, D1: 1-minute
        f = lambda x: x.ravel(); g = lambda x: np.asarray(x).reshape(self.sh)
        pc = pd.Series(f(self.C)).shift(1).to_numpy()                                       # true range with the gap, as usual; the one at 18:00 is out of the 14 bars long before the first signal
        tr = np.fmax(f(self.H) - f(self.L), np.fmax(abs(f(self.H) - pc), abs(f(self.L) - pc)))
        self.A = g(LOOK(tr, 14, 'mean')); self.V20 = g(LOOK(f(self.V), 20, 'mean').shift(1)); self.D20 = g(LOOK(abs(f(self.D)), 20, 'mean').shift(1))
        self.pos = (self.C - self.L) / np.maximum(self.H - self.L, 1e-9); self.ro = lambda x, n, m: g(LOOK(f(x), n, m))
        self.cvd = np.zeros(self.sh); self.cvd[:, B0:] = np.cumsum(self.D[:, B0:], 1)
        rth = slice(B0, T(16) // K); lo = self.L[:, rth].min(1); hi = self.H[:, rth].max(1)
        va = profile(b); val, vah = (va[0], va[1]) if s > 0 else (-va[1], -va[0])
        self.pdl, self.val, self.vah = b.prev(lo), b.prev(val), b.prev(vah)
        with np.errstate(all='ignore'): self.onl = np.fmin.reduce(self.L[:, :B0], 1)
        self.ibl, self.ibh = self.L[:, B0:B0 + 12].min(1), self.H[:, B0:B0 + 12].max(1)
        self.orl, self.orh = self.L[:, B0:B0 + 6].min(1), self.H[:, B0:B0 + 6].max(1)
    def levels(self, d, i, va=True):
        return [x for x in (self.pdl[d], self.onl[d], self.ibl[d] if i >= B0 + 12 else np.nan, self.val[d] if va else np.nan) if x == x]


# Each rule yields (day, trigger bar, stop, target or None = 2R, flow ok?, keep stop as is?) in mirrored prices, longs only.
def r1_absorption(f):
    m = (f.V >= 2 * f.V20) & (f.pos >= .5)
    for d, i in np.argwhere(m[:, W0:W1]) + (0, W0):
        A = f.A[d, i]
        if any(x - .5 * A <= f.L[d, i] <= x + .25 * A for x in f.levels(d, i)):
            up = [q for q in range(i + 1, i + 4) if f.C[d, q] > f.C[d, i]]; turn = [q for q in up if f.D[d, q] > 0]
            ok = f.D[d, i] <= -f.D20[d, i] and len(turn) > 0; q = turn[0] if ok else up[0] if up else None
            if q: yield d, q, f.L[d, i:q + 1].min() - .25 * A, None, ok, 0

def r2_bar_divergence(f):
    m = f.L <= f.ro(f.L, 20, 'min')
    for d, i in np.argwhere(m[:, W0:W1]) + (0, W0): yield d, i, f.L[d, i] - .25 * f.A[d, i], None, f.D[d, i] > 0, 0

def confirm(f, d, i):
    """First close above the previous bar's high within 3 bars."""
    for q in range(i + 1, i + 4):
        if f.C[d, q] > f.H[d, q - 1]: return q, f.L[d, i:q + 1].min() - .25 * f.A[d, i]
    return None, None

def r3_cvd_divergence(f):
    m = f.L <= f.ro(f.L, 12, 'min')
    for d, i in np.argwhere(m[:, W0:W1]) + (0, W0):
        a = max(B0, i - 60)
        if i - 5 < a: continue
        p = a + int(f.L[d, a:i - 4].argmin())
        if f.L[d, i] < f.L[d, p]:
            q, st = confirm(f, d, i)
            if q: yield d, q, st, None, f.cvd[d, i] > f.cvd[d, p], 0

def r4_exhaustion(f):
    s = lambda x, k: np.c_[np.full((len(x), k), np.nan), x[:, :-k]]
    m = (f.L < s(f.L, 1)) & (s(f.L, 1) < s(f.L, 2)) & (f.V < s(f.V, 1)) & (s(f.V, 1) < s(f.V, 2)) & (f.L <= f.ro(f.L, 20, 'min')); fl = (f.D > s(f.D, 1)) & (s(f.D, 1) > s(f.D, 2))
    for d, i in np.argwhere(m[:, W0:W1]) + (0, W0):
        q, st = confirm(f, d, i)
        if q: yield d, q, st, None, fl[d, i], 0

def r6_trapped(f):
    """Flow test on 1-minute delta: heavy selling from the first minute below the level to the low, net buying from there to the trigger."""
    for d in range(f.sh[0]):
        out = []
        for x, a in ((f.pdl[d], W0), (f.onl[d], W0), (f.ibl[d], max(W0, B0 + 12))):
            if x != x: continue
            for i in np.flatnonzero((f.L[d, a - 1:W1 - 1] >= x) & (f.L[d, a:W1] < x)) + a:     # first trade below the level
                q = next((i + k for k in range(3) if f.C[d, i + k] > x), None)
                if q is None: continue
                lo = f.L[d, i:q + 1].min()
                if .1 <= (x - lo) / f.A[d, i] <= 1:
                    u, v = i * K + int(np.argmax(f.L1[d, i * K:(q + 1) * K] < x)), i * K + int(np.nanargmin(f.L1[d, i * K:(q + 1) * K]))
                    out.append((d, q, lo - .25 * f.A[d, i], None, f.D1[d, u:v + 1].sum() <= -f.D20[d, i] and f.D1[d, v + 1:(q + 1) * K].sum() > 0, 0)); break
        yield from sorted(out, key=lambda t: t[1])

def r7_opening_range(f):
    for d in range(f.sh[0]):
        up = np.flatnonzero(f.C[d, W0:T(13) // K] > f.orh[d]); dn = np.flatnonzero(f.C[d, W0:T(13) // K] < f.orl[d])
        if len(up) and (not len(dn) or up[0] < dn[0]):
            i = W0 + up[0]; yield d, i, f.orl[d], f.C[d, i] + f.orh[d] - f.orl[d], f.D[d, i] > 0 and f.cvd[d, i] > 0, 1

def r8_first_hour(f):
    a = B0 + 12
    for d in range(f.sh[0]):
        two = lambda x: np.flatnonzero(x[1:] & x[:-1]) + 1
        up, dn = two(f.C[d, a:T(13) // K] > f.ibh[d]), two(f.C[d, a:T(13) // K] < f.ibl[d])
        if len(up) and (not len(dn) or up[0] < dn[0]):
            i = a + up[0]; yield d, i, f.ibh[d] - f.A[d, i], f.ibh[d] + .5 * (f.ibh[d] - f.ibl[d]), f.D[d, i] > 0 and f.D[d, i - 1] > 0, 0

def r9_delta_surge(f):
    ph = f.ro(np.c_[np.full((f.sh[0], 1), np.nan), f.H[:, :-1]], 20, 'max'); m = (f.V >= 1.5 * f.V20) & (f.pos >= .75) & (f.C > ph)
    for d, i in np.argwhere(m[:, W0:W1]) + (0, W0): yield d, i, f.L[d, i] - .25 * f.A[d, i], None, f.D[d, i] >= 2.5 * f.D20[d, i], 0

def r10_value_area(f):
    for d in range(1, f.sh[0]):
        if not f.O[d, B0] < f.val[d]: continue
        for i in range(B0 + 11, T(13) // K, 6):
            if all(f.val[d] < f.C[d, k] < f.vah[d] for k in (i, i - 6)):
                yield d, i, f.val[d] - f.A[d, i], f.vah[d], f.D[d, i - 11:i + 1].sum() > 0, 1; break

RULES = [(1, 'Absorption at a level', r1_absorption), (2, 'Delta divergence, one bar', r2_bar_divergence), (3, 'CVD divergence, two lows', r3_cvd_divergence), (4, 'Exhaustion, three pushes', r4_exhaustion),
         (6, 'Trapped traders / failed auction', r6_trapped), (7, 'Opening-range break + delta', r7_opening_range), (8, 'First-hour acceptance + delta', r8_first_hour), (9, 'Delta surge continuation', r9_delta_surge), (10, 'Value-area 80% rule + delta', r10_value_area)]


def signals(b, rule, D=None):
    """All pattern hits of one rule, both sides, in time order: (day, trigger bar, side, stop, target, flow ok, free stop)."""
    D = b.D if D is None else D; o = []
    if D is None: raise ValueError('no buyer and seller volume in these bars. D=est_delta(b) works, but it is a guess from the price and proves nothing about order flow')
    for s in (1, -1):
        f = Five(b, s, D)
        o += [(int(d), int(i), s, s * st, None if tg is None else s * tg, bool(ok), fr, f.A[d, i]) for d, i, st, tg, ok, fr in rule(f)]
    return sorted(o, key=lambda x: x[:2])


def trades(b, name, sig, mode='with'):
    """Turns signals into trades: next minute's open, stop between 0.5 and 3 ATR, one position, same side again after 60 minutes."""
    t = Tape(b, name); day, busy, last = -1, -1, {}
    for d, i, s, st, tg, ok, free, A in sig:
        if mode != 'all' and ok != (mode == 'with'): continue
        if d != day: day, busy, last = d, -1, {}
        j = (i + 1) * K
        if j <= busy or j - last.get(s, -99) < 60 or j > END - 5: continue
        px = b.O[d, j]; R = s * (px - st)
        if not free: R = max(R, .5 * A)
        if not R > 0 or (not free and R > 3 * A) or (tg is not None and s * (tg - px) <= 0): continue
        busy = t.take(d, j, s, px, px - s * R, tgt=px + s * 2 * R if tg is None else tg, last=END); last[s] = j
    return t
