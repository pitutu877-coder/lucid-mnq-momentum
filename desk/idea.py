"""One idea through every gate: python3 desk/idea.py <function in candidates.py> [market to trade] [other markets to check ...]
The function must need nothing but the bars: give every setting a default, f(b, m=30, ...).
Example: python3 desk/idea.py early_dip US100 US500 M2K MYM"""
import sys
import numpy as np, pandas as pd
import candidates
from engine import Bars, at_price
from run import HEAD, NQ, coin, facts, play, say, tables, weaker
from score import daily, fair, row, table, tstat
from strategies import one_micro

START = '2014-11-01'


def main(name, market='US100', *others):
    f = getattr(candidates, name); c = Bars('US100', START); core = one_micro(c).df(); n = c.n
    bars = {m: c if m == 'US100' else Bars(m, START) for m in (market, *(others or [m for m in ('US100', 'US500', 'M2K', 'MYM') if m != market]))}
    T_ = {m: f(b).df() for m, b in bars.items()}; print(table([row(m, T_[m], b, daily(core, c)) for m, b in bars.items()]) + '\n(corr = with our plan)\n')
    b, t = bars[market], T_[market]; r = fair(t, b); luck = [fair(k, b).mean() for k in (coin(t, b, s) for s in range(20))]
    blocks = [x.mean() for _, x in r.groupby(t.date.dt.year // 3)]
    # account: our plan alone, with the idea, and with the idea when its edge is gone
    px = b.C[-1, 1000]; now = at_price(t, px, b.cost); usd = (now.risk * now.pv).median(); q = int(np.clip(round(150 / usd), 1, 3)); wide = now.risk * now.pv > 285; now = now[~wide]
    now['d'] = pd.Series(np.arange(n), c.date).reindex(now.date).to_numpy(); now = now.dropna(subset=['d']); now[['risk', 'pts', 'mae', 'mfe']] *= q
    gone = weaker(now, 0, 0); base = at_price(core, NQ, c.cost); a = int(np.searchsorted(c.date, max(t.date.min(), pd.Timestamp('2015-01-02')))); st = np.arange(a, n - 126)
    print(f'account test, {q} micro(s) of {market}, median stop ${usd*q:.0f}, {wide.sum()} trades left out because one micro would risk more than $285, start days from {c.date[a].date()}\n{HEAD}'); got = {}
    for lab, x in (('our plan alone', [base]), ('the idea alone', [now]), ('our plan + the idea', [base, now]), ('our plan + the idea, its edge gone', [base, gone])):
        X = tables(pd.concat(x).astype({'d': int}).sort_values(['d', 'j']), n)
        for k in (1, 3): got[lab, k] = facts(play(X, st, k)); say(f'{lab}, {k} eval{"s" if k > 1 else ""}', got[lab, k])
    gain = [got['our plan + the idea', k][4] - got['our plan alone', k][4] for k in (1, 3)]
    print('\ngates'); g = lambda ok, text: print('  PASS ' if ok else '  FAIL ', text)
    g(len(t) >= 200, f'{len(t)} trades (200 needed)'); g(tstat(r) >= 3, f't value {tstat(r):+.1f} after costs (3 needed, because many ideas were tried)')
    g(min(blocks) > 0, f'every block of three years positive ({" ".join(f"{x:+.2f}" for x in blocks)} R)'); g(r.mean() > max(luck), f'{r.mean():+.3f}R beats all 20 coin flippers (best {max(luck):+.3f}R)')
    g(sum(fair(T_[m], bars[m]).mean() > 0 for m in bars) >= .75 * len(bars), 'positive in at least 3 of 4 markets'); x = r.tail(max(60, int((t.date >= t.date.max() - pd.DateOffset(months=6)).sum()))); g(x.mean() > 0, f'still alive: last {len(x)} trades {x.mean():+.3f}R')
    g(max(gain) >= 5, f'adds to the payout odds after 6 months: {gain[0]:+.0f} points with 1 eval, {gain[1]:+.0f} with 3 (less than 5 is noise)')
    print('All PASS = red team next. Fails only "still alive" = bench: paper-trade it until its last 60 signals made money. Anything else = dead. Neighbour settings are not checked here.')


if __name__ == '__main__': main(*sys.argv[1:]) if len(sys.argv) > 1 else print(__doc__)
