"""Footprint setups (rules 4F, 5a, 5b of research/orderflow.md) on real BTC ticks: volume bought and sold at market per price row of each 5-minute bar.
Tick data: data.binance.vision aggTrades, pre-summed to $0.5 steps in DATA/fp/YYYY-MM.npz (k = bar number * 1e6 + 2 * price, buy, sell)."""
import glob
from itertools import groupby
import numpy as np, pandas as pd
from engine import DATA, Tape
from orderflow import Five, K, W0, W1, END, B0


class Cells:
    def __init__(self, b):
        z = [np.load(f) for f in sorted(glob.glob(f'{DATA}/fp/*.npz'))]
        self.k, self.buy, self.sell = (np.concatenate([x[c] for x in z]) for c in ('k', 'buy', 'sell'))
        t = (b.date.repeat(W1 - W0) - pd.Timedelta(hours=6) + pd.to_timedelta(np.tile(np.arange(W0, W1) * K, b.n), unit='min')).tz_localize('America/New_York')
        self.bar = ((t - pd.Timestamp('1970-01-01', tz='UTC')) // pd.Timedelta(minutes=5)).to_numpy().reshape(b.n, -1)
        self.at = np.searchsorted(self.k, self.bar * 1_000_000), np.searchsorted(self.k, (self.bar + 1) * 1_000_000)

    def rows(self, d, i, s, h):
        """Buys and sells per row of height h, row 0 at the low (for shorts: at the high, with buys and sells swapped)."""
        a, z = self.at[0][d, i - W0], self.at[1][d, i - W0]
        if z - a < 2: return None
        px, u, v = (self.k[a:z] % 1_000_000) / 2 * s, self.buy[a:z], self.sell[a:z]; r = ((px - px.min()) / h + 1e-6).astype(int)
        if s < 0: u, v = v, u
        return np.bincount(r, u), np.bincount(r, v)


def scan(b):
    """All three setups in one pass -> lists of signals in the format of orderflow.trades (mirrored back to real prices), plus the retest orders."""
    c = Cells(b); f4, f5, rt = [], [], []
    for s in (1, -1):
        f = Five(b, s, b.D); ll = f.ro(f.L, 20, 'min'); vw = b.vwap() * s; has = c.at[1] - c.at[0] > 1
        for d, i in np.argwhere(has) + (0, W0):
            A = f.A[d, i - 1]; h = max(.1 * A, b.tick)
            if not A > 0: continue
            low20 = f.L[d, i] <= ll[d, i] and f.pos[d, i] >= .5; up = f.C[d, i] > vw[d, i * K + K - 1] and f.C[d, i] - f.O[d, i] > 0
            if not (low20 or up): continue
            q = c.rows(d, i, s, h)
            if q is None: continue
            B, S = q; n = len(B)
            if low20: f4.append((int(d), int(i), s, s * (f.L[d, i] - .25 * A), None, bool((B + S)[0] <= .3 * (B + S).mean()), 0, A))
            if up:
                im = (B[1:] >= 3 * S[:-1]) & (B[1:] >= B.mean()); im = np.r_[False, im]                      # diagonal: buys at a row against sells one row below
                run = top = 0
                for k in range(n):
                    run = run + 1 if im[k] else 0
                    if run >= 3: top = k; size = run
                L0 = f.L[d, i]; ok = top > 0 and f.C[d, i] > L0 + (top + 1) * h - 1e-9
                body = (f.C[d, i] - f.O[d, i]) / A
                lo, hi = (L0 + (top - size + 1) * h, L0 + (top + 1) * h) if ok else (f.O[d, i], (f.O[d, i] + f.C[d, i]) / 2)      # no stack: the bar's body stands in for it
                f5.append((int(d), int(i), s, s * (lo - .25 * A), None, bool(ok), 0, A, body)); rt.append((int(d), int(i), s, lo, hi, bool(ok), A, body))
    key = lambda x: x[:2]
    return sorted(f4, key=key), sorted(f5, key=key), sorted(rt, key=key)


def retest(b, name, orders, mode='all'):
    """5b: limit at the top of the stack for 12 bars, cancelled by a 5-minute close below the stack.
    Walks minute by minute with every order live at once: going order by order would let an unfilled order reveal the future to the next one."""
    t = Tape(b, name)
    for d, g in groupby((o for o in orders if mode == 'all' or o[5] == (mode == 'with')), key=lambda o: o[0]):
        g = [((o[1] + 1) * K, *o[2:5], o[6]) for o in g]; live, busy = [], -1
        for j in range(g[0][0], END - 5):
            live += [o for o in g if o[0] == j and j > busy]
            if j > busy:
                for o in live:
                    j0, s, lo, hi, A = o
                    if (b.L[d, j] if s > 0 else -b.H[d, j]) <= hi - b.tick:           # traded through the limit
                        px = min(hi, s * b.O[d, j]); R = max(px - (lo - .25 * A), .5 * A)
                        if R <= 3 * A: busy = t.take(d, j, s, s * px, s * (px - R), tgt=s * (px + 2 * R), last=END); live = []
                        else: live = [x for x in live if x is not o]
                        break
            live = [o for o in live if j + 1 - o[0] < 12 * K and not ((j + 1) % K == 0 and o[1] * b.C[d, j] < o[2])]
    return t
