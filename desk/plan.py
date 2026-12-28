"""Best bet size for every situation of a Lucid Flex 25K account, by backward induction over the days left."""
import numpy as np
from lucid import EVAL, FUND, day_table

U = 50.                                                                      # $ grid of the balance


def rows(t, n, risks, caps, stop=550, **kw):
    """Day tables for every (risk, cap) pair; row 0 = do not trade."""
    acts = [(0, None)] + [(r, c) for r in risks for c in caps]
    T_ = [day_table(t, n, r, stop, c, **kw)[:2] if r else (np.zeros(n), np.zeros(n)) for r, c in acts]
    return acts, np.array([x[0] for x in T_]), np.array([x[1] for x in T_])


def odds(p, l):
    """Days -> distinct (profit, low) outcomes in grid steps and their probability. Lows are rounded against us."""
    g = np.round(p / U).astype(int); q = np.stack([g, np.minimum(np.floor(l / U + 1e-9).astype(int), g)], 1)
    u, c = np.unique(q, axis=0, return_counts=True); return u[:, 0], u[:, 1], c / len(p)


def solve(ep, el, fp, fl, use, H=42, wait=1, pay=lambda a: np.ones_like(a), again=None, more=False, E=EVAL, F=FUND):
    """use: days the odds are learned from. pay(a): value of a payout of $a (default 1 = chance of a payout).
    again: value per day of having one more eval to start (from the solution with one eval less), None = no more tries.
    more: the account goes on after a payout (balance down, line at +$100, two days without trades).
    Returns the row to use, pe[k, bal, line] and pf[k, bal, line, good], when to ask for a payout, tk[k, bal, line],
    and the value per day of a fresh eval and of a fresh funded account."""
    lo = int(E['mll'] / U); lk = int(E['lock'] / U); L, G = lo + lk + 1, F['days']   # lines run from -mll to +lock
    Ne, Nf = lo + int(E['target'] / U), lo + int(F['pay_max'] / F['share'] / U) + 1
    def table(P, Lw, N, goods):
        """Reachable states, and per row the next-state index for every (outcome, state). N*L*goods = dead, +1 = target reached."""
        b, ln, c = (x.ravel() for x in np.meshgrid(np.arange(N) - lo, np.arange(L) - lo, np.arange(goods), indexing='ij')); o = []
        s = np.flatnonzero((b > ln) & ((ln == lk) | (b <= ln + lo))); b, ln, c = b[s], ln[s], c[s]
        for r in range(len(P)):
            g, l, w = (x[:, None] for x in odds(P[r, use], Lw[r, use]))
            nb = b + g; nl = np.maximum(ln, np.minimum(nb - lo, lk)); nc = np.minimum(c + (g * U >= F['day_min']), G) if goods > 1 else c
            i = (np.clip(nb + lo, 0, N - 1) * L + nl + lo) * goods + nc
            if goods == 1: i = np.where(nb * U >= E['target'], N * L + 1, i)
            o.append((np.where(b + l <= ln, N * L * goods, i), w.ravel()))
        return s, o
    (se, te), (sf, tf) = table(ep, el, Ne, 1), table(fp, fl, Nf, G + 1)
    bal = (np.arange(Nf) - lo) * U; gross = np.minimum(F['share'] * bal, F['pay_max']); can = gross >= F['pay_min']; prize = np.where(can, pay(F['split'] * gross), 0.)
    left = np.where(can, np.floor((bal - gross) / U).astype(int) + lo, 0); tk = np.zeros((H, Nf, L), bool)
    ve, vf = np.zeros((H + wait + 2, Ne * L)), np.zeros((H + wait + 2, Nf * L * (G + 1))); pe, pf = np.zeros((H, Ne * L), np.int16), np.zeros((H, Nf * L * (G + 1)), np.int16)
    e0, f0 = lo * L, lo * L * (G + 1)                                        # fresh accounts: balance 0, line -mll
    for k in range(H - 1, -1, -1):
        new = 0. if again is None else again[k + 1]
        keep = vf[k + 1].reshape(Nf, L, G + 1).copy(); got = prize + (vf[k + 3].reshape(keep.shape)[left, L - 1, 0] if more else 0.)
        tk[k] = can[:, None] & (got[:, None] >= keep[..., G]); keep[..., G] = np.where(tk[k], got[:, None], keep[..., G])      # at 5 good days: take the payout or wait for a bigger one
        nx = np.r_[keep.ravel(), new]
        q = np.stack([w @ nx.take(i) for i, w in tf]); pf[k, sf] = q.argmax(0); vf[k, sf] = q.max(0)
        nx = np.r_[ve[k + 1], new, vf[k + wait + 1][f0]]
        q = np.stack([w @ nx.take(i) for i, w in te]); pe[k, se] = q.argmax(0); ve[k, se] = q.max(0)
    return pe.reshape(H, Ne, L), pf.reshape(H, Nf, L, G + 1), tk, ve[:, e0], vf[:, f0]


def budget(ep, el, fp, fl, use, tries=1, H=42, price=0., E=EVAL, F=FUND, **kw):
    """Solves for 1, 2 .. tries evals. price: what the next eval costs, in the units of pay (0 when only the chance counts).
    Returns the arguments erow, frow and take for lucid.account, the chance (or value) with each budget, and the raw tables."""
    P, v, new = [], [], None
    for _ in range(tries):
        *p, new, _ = solve(ep, el, fp, fl, use, H, again=None if new is None else np.maximum(new - price, 0.), E=E, F=F, **kw); P.append(p); v.append(new[0])
    A, B, C = (np.stack([p[i] for p in P[::-1]]) for i in range(3))          # attempt 1 plays the policy with the most tries left
    lo, days = int(E['mll'] / U), F['days']; f = lambda x, n: np.clip(np.floor(x / U + 1e-9).astype(int) + lo, 0, n - 1)
    return dict(erow=lambda bal, line, best, k, a: A[a - 1, k, f(bal, A.shape[2]), f(line, A.shape[3])],
                frow=lambda bal, line, good, k, a: B[a - 1, k, f(bal, B.shape[2]), f(line, B.shape[3]), np.minimum(good, days)],
                take=lambda bal, line, k, a: C[a - 1, k, f(bal, C.shape[2]), f(line, C.shape[3])]), v, (A, B, C)
