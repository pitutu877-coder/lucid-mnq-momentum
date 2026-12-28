"""Where does an account stand, and what are its odds from here? The plan's rules, this account only, no new purchase.
  python3 desk/odds.py eval 24310 top=25250    the balance now and the highest balance at the end of any day. best=320: the best day so far in $, if above $500
  python3 desk/odds.py funded 25430 good=2     good = days of $100 or more since the last payout. After a payout add line=25100
  ... micros=3                                 the same with bigger bets, to see what that would do
  ... drive=1                                  for an account that trades with the opening drive (modes OneMicroDrive...)"""
import sys
import numpy as np, pandas as pd
from engine import Bars, at_price
from run import NQ, play, shuffled, tables, weaker
from strategies import one_micro


def main(kind, balance, *more, H=126):
    a = dict(top=0, best=0, good=0, line=None, micros=1, drive=0) | {k: float(v) for k, v in (x.split('=') for x in more)}
    bal = float(balance) - 25000; top = max(a['top'] - 25000, bal, 0); line = a['line'] - 25000 if a['line'] else min(top - 1000, 100); fund = kind == 'funded'
    assert kind in ('eval', 'funded') and bal > line, 'eval or funded, and a balance above the loss line'
    b = Bars('US100', '2014-11-01'); t = at_price(one_micro(b, drive=bool(a['drive'])).df(), NQ, b.cost); n0 = int(np.searchsorted(b.date, pd.Timestamp('2015-01-02')))
    m = int(a['micros']); k = min(m, int(550 // (2 * t.risk.median())))                                      # the day stop of $550 also limits the size
    print(f'{kind} account at ${25000+bal:,.0f}, loss line ${25000+line:,.0f}: ${bal-line:,.0f} of room. {m} micro{"s" if m > 1 else ""}{f" (the day stop allows {k} on a normal trade)" if k < m else ""}, a normal loss is about ${-2*t.pts[t.pts < 0].median()*k:.0f}')
    print(f'Lucid must show the same loss line. If not, add {"line=" if fund else "top=highest balance at the end of any day, or line="}the line Lucid shows.')
    print(f'{"":36s} {"" if fund else "  passes"}     lost | payout within 2, 3, 6 months')
    for name, k in (('half of our edge (plan with this)', .5), ('as good as 2015 to 2026', 1.), ('no edge, only luck', 0.)):
        r = []
        for s in range(8):
            Z, st = shuffled(tables(weaker(t, k, s), b.n, micros=int(a['micros'])), n0, b.n, H, m=2000, seed=s)
            x = play(Z, st, now=dict(ph=int(fund), bal=bal, top=top, line=line, best=a['best'], good=int(a['good'])))
            r.append([(x['passed'] >= 0).mean(), ((x['failed'] >= 0) | (x['blown'] >= 0) & (x['paid'] < 0)).mean(), *(((x['paid'] >= 0) & (x['paid'] < 21 * q)).mean() for q in (2, 3, 6))])
        r = 100 * np.mean(r, 0); print(f'{name:36s} {"" if fund else f"{r[0]:7.0f}%"} {r[1]:7.0f}% | {r[2]:12.0f}% {r[3]:6.0f}% {r[4]:6.0f}%')
    print('lost = before a payout, within six months. Give or take 10 points.')


if __name__ == '__main__': main(*sys.argv[1:]) if len(sys.argv) > 2 else print(__doc__)
