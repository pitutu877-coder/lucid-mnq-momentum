"""The chosen plan, start to finish: python3 desk/run.py          (with the opening drive as a third setup: python3 desk/run.py drive)
A whole year, and what the pot after a payout brings: python3 desk/run.py year
Always ONE micro MNQ, two setups (noise band + morning breakout), fixed rules for the Lucid Flex 25K, compared with coin flippers who follow the same rules."""
import sys
import numpy as np, pandas as pd
from engine import Bars, T, Tape, at_price
from lucid import EVAL, FUND, account, day_table
from strategies import one_micro

NQ = 28129.5                                                                 # today's level: old trades are replayed as the same % moves
EC, FC = np.arange(50, 501, 50), (150, None)                                 # day caps: eval = what is missing, at most $500; funded = $150 from +$400 on
MONTHS = (2, 3, 4, 6)
J945 = T(9, 45)


def tables(t, n, stop=550, micros=1):
    """Day results with every day cap for the eval, then for the funded account."""
    f = lambda caps: tuple(np.array(x) for x in zip(*(day_table(t, n, 1e9, stop, c, maxq=micros)[:2] for c in caps)))
    return *f(EC), *f(FC)


def play(X, starts, tries=1, H=126, ask=1000, calm=400, payouts=5, refill=0, now=None):
    """The fixed plan: ask for a payout as soon as +$`ask` and five $100 days are there."""
    erow = lambda bal, line, best, k, a: np.minimum(np.searchsorted(EC, np.maximum(EVAL['target'], best / EVAL['cons']) - bal - 1e-9), len(EC) - 1)
    return account(*X, starts, H=H, erow=erow, frow=lambda bal, line, good, k, a: np.where(bal < calm, 1, 0), take=lambda bal, line, k, a: bal >= ask, tries=tries, payouts=payouts, refill=refill, now=now)


def facts(a):
    """pass %, first payout within 2/3/4/6 months %, payouts, net $, ends in plus %"""
    net = a['amount'] - EVAL['price'] * a['evals']; by = [100 * ((a['paid'] >= 0) & (a['paid'] < 21 * m)).mean() for m in MONTHS]
    return np.array([100 * (a['passed'] >= 0).mean(), *by, a['count'].mean(), net.mean(), 100 * (net > 0).mean()])


HEAD = f'{"":46s}  pass | first payout within 2, 3, 4, 6 months | payouts | net in 6 months | in plus'
def say(name, r): print(f'{name:46s} {r[0]:4.0f}% | {r[1]:9.0f}% {r[2]:6.0f}% {r[3]:6.0f}% {r[4]:6.0f}%      | {r[5]:7.2f} | {r[6]:+14.0f}$ | {r[7]:6.0f}%', flush=True)


def coin(t, b, seed):
    """Same days, moments and stops, but long or short by coin toss. Out at the exit time of another trade: the real one knows when the trend ended."""
    g = np.random.default_rng(seed); o = Tape(b, 'coin'); x = t.groupby(t.j // 30).x.transform(lambda v: g.permutation(v.to_numpy()))
    for d, j, e, R in zip(t.d.astype(int), t.j.astype(int), x.astype(int), t.risk): s = 1 if g.random() < .5 else -1; o.take(d, j, s, b.O[d, j], b.O[d, j] - s * R, last=max(e, j + 1))
    return o.df()


def weaker(t, k, seed):
    """The same trades with only k of the edge: as many winners as needed (drawn at random) become losers like the others."""
    g = np.random.default_rng(seed); w = (t.pts > 0).to_numpy(); a, l = t.pts[w].mean(), -t.pts[~w].mean(); p = (1 - k) * (1 - l / (a + l) / w.mean())
    i = np.flatnonzero(w & (g.random(len(t)) < p)); o = g.choice(np.flatnonzero(~w), len(i)); z = t.copy(); r = z.risk.to_numpy()
    for c in ('pts', 'mae', 'mfe'): v = z[c].to_numpy().copy(); v[i] = (v / r)[o] * r[i]; z[c] = v
    return z


def shuffled(X, n0, n, H, m=4000, block=10, seed=1):
    """m new half years made of random two-week pieces of history -> day tables and start days."""
    g = np.random.default_rng(seed); i = (g.integers(n0, n - block, (m, H // block + 1))[..., None] + np.arange(block)).reshape(m, -1)[:, :H].ravel()
    return tuple(x[:, i] for x in X), np.arange(m) * H


def main(H=126, drive=False):
    b = Bars('US100', '2014-11-01'); n = b.n; raw = one_micro(b, drive=drive).df(); t = at_price(raw, NQ, b.cost); t['usd'] = 2 * t.pts; y = t.date.dt.year
    print(f'{b.date[0].date()} to {b.date[-1].date()}, {n} days, {len(t)} trades, all costs included, one micro at NQ {NQ:.0f}\n')
    print(f'year   trades  winners  profit factor  average  year in $   (breakout, noise band{", drive" if drive else ""})')
    for k in [*sorted(y.unique()), 'all']:
        q = t if k == 'all' else t[y == k]; v = q.side.abs() > 0; e = q.usd; r = q.risk / q.px > .00251; o = drive & (q.j == J945); w = (r | (q.j < 959)) & ~o      # breakouts have wider stops or start before 10:00, the drive starts at 09:45
        print(f'{k}   {len(q):5d}   {100*(e>0).mean():5.0f}%  {e[e>0].sum()/-e[e<0].sum():10.2f}   {e.mean():+7.1f}$  {e.sum():+8.0f}$   ({e[w].sum():+.0f}$, {e[~w & ~o].sum():+.0f}$' + (f', {e[o].sum():+.0f}$)' if drive else ')'))
    c = t.usd.cumsum(); lose = (t.usd <= 0).astype(int); print(f'worst fall from a high ${(c.cummax()-c).max():.0f}, longest losing streak {lose.groupby((lose == 0).cumsum()).sum().max()} trades, {len(t)/n*21:.0f} trades a month\n')
    X = tables(t, n); n0 = int(np.searchsorted(b.date, pd.Timestamp('2015-01-02'))); st = np.arange(n0, n - H); ys = b.date.year.to_numpy()[st]
    print(HEAD)
    for q in (1, 2, 3): say(f'history, {q} eval{"s" if q > 1 else ""} (${EVAL["price"]*q:.0f} at most)', facts(play(X, st, q)))
    a = play(X, st); f = lambda m: facts({k: v[m] for k, v in a.items()}); say('   1 eval, started 2015-2020', f(ys < 2021)); say('   1 eval, started 2021-2026', f(ys > 2020))
    print('   1 eval, paid within 6 months by start year:', ' '.join(f'{k}: {f(ys == k)[4]:.0f}%' for k in range(2015, 2027)))
    for name, k in (('reshuffled history', 1.), ('HALF THE EDGE (plan with this)', .5), ('no edge left', 0.)):
        T = [weaker(t, k, s) for s in range(8)]; Z = [shuffled(tables(z, n), n0, n, H, m=2000, seed=s) for s, z in enumerate(T)]
        print(f'{name}: {100*np.mean([(z.pts > 0).mean() for z in T]):.0f} of 100 trades win, {2*np.mean([z.pts.mean() for z in T]):+.0f}$ a trade')
        for q in (1, 2, 3): say(f'   {q} eval{"s" if q > 1 else ""}', np.mean([facts(play(*z, q)) for z in Z], 0))
    R = np.array([[facts(play(tables(at_price(coin(raw, b, s), NQ, b.cost), n), st, q)) for q in (1, 3)] for s in range(20)])
    for i, q in enumerate((1, 3)): say(f'random direction (20 runs), {q} eval{"s" if q > 1 else ""}', R[:, i].mean(0))
    print(f'   best coin of 20: {R[:,0,4].max():.0f}% paid within 6 months, net {R[:,0,6].max():+.0f}$ (1 eval)')


def year(H=252, m=1000, sets=24):
    """Three evals from own money, one after the other. The pot: every payout pays for up to three more, still one at a time."""
    b = Bars('US100', '2014-11-01'); n = b.n; n0 = int(np.searchsorted(b.date, pd.Timestamp('2015-01-02'))); t = at_price(one_micro(b, drive=True).df(), NQ, b.cost)
    print(f'One year, with the opening drive, ${3*EVAL["price"]:.0f} of own money at most, {m*sets} random years\n{"":40s} paid | average | middle year | middle paid year | evals')
    for name, k in (('HALF THE EDGE (plan with this)', .5), ('no edge left', 0.)):
        R = []
        for s in range(sets):
            X, st = shuffled(tables(weaker(t, k, s), n), n0, n, H, m=m, seed=s); a, p = (play(X, st, 3, H=H, refill=q) for q in (0, 3)); v, w = (x['amount'] - EVAL['price'] * x['evals'] for x in (a, p)); ok = a['paid'] >= 0; f = lambda x, e: [100 * ok.mean(), x.mean(), np.median(x), np.median(x[ok]), e.mean()]
            up, down = w > v + 1, w < v - 1; R.append([*f(v, a['evals']), *f(w, p['evals']), 100 * up.mean(), np.median((w - v)[up]), 100 * down.mean(), np.median((w - v)[down]), (w - v).min()])
        R = np.array(R); r = R.mean(0); print(name)
        for q, x in (('every payout is yours', r[:5]), ('every payout fills the pot to $160', r[5:10])): print(f'   {q:37s} {x[0]:3.0f}% | {x[1]:+6.0f}$ | {x[2]:+10.0f}$ | {x[3]:+15.0f}$ | {x[4]:5.1f}')
        print(f'   the pot makes {r[10]:.0f} of 100 years better (middle {r[11]:+.0f}$) and {r[12]:.0f} worse (middle {r[13]:+.0f}$, at most {R[:, 14].min():+.0f}$)')


if __name__ == '__main__': year() if 'year' in sys.argv else main(drive='drive' in sys.argv)
