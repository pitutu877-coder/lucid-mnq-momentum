"""Self-checks with hand-computed answers: python3 desk/test_desk.py"""
import numpy as np, pandas as pd
from types import SimpleNamespace as NS
from engine import walk as walk4, stop_entry, T, at_price, Bars
from lucid import day_table, account
from run import coin, weaker

walk = lambda *a, **k: walk4(*a, **k)[:3]

def bars(rows, tick=.25):
    a = np.array(rows, float).T[:, None, :]
    return NS(O=a[0], H=a[1], L=a[2], C=a[3], tick=tick)

def test_walk():
    b = bars([(100, 101, 99, 100), (100, 104, 95, 103), (103, 111, 102, 110), (90, 92, 88, 91)])
    assert walk(b, 0, 0, 1, 100, 95, tgt=104, last=3) == (1, -5, -5)          # stop and target in one bar: stop wins
    assert walk(b, 0, 0, 1, 100, 94, tgt=110.75, last=3) == (2, 10.75, -5)    # 111 trades 1 tick through 110.75
    assert walk(b, 0, 0, 1, 100, 94, tgt=111, last=3)[0] == 3                 # touched but not through: no fill
    assert walk(b, 0, 0, 1, 100, 94, last=3) == (3, -10, -10)                 # gap: filled at the open 90, not at 94
    assert walk(b, 0, 0, -1, 100, 105, tgt=95.25, last=3)[1] == 4.75          # short side is the mirror image
    assert walk(b, 0, 0, 1, 100, 94, last=2) == (2, 10, -5)                   # time exit at the last close
    assert walk(b, 0, 0, 1, 100, 99, last=3) == (0, -1, -1)                   # the stop can be hit on the entry bar
    sg = np.array([[False, True, False, False]])
    assert walk(b, 0, 0, 1, 100, 94, sig=sg, last=3) == (2, 3, -5)            # signal at the close of bar 1 -> open of bar 2
    # trail 1R after +1R (R=6): bar 1 best 104 (<106), bar 2 best 111 -> stop 105 from bar 3 on, which opens at 90
    assert walk(b, 0, 0, 1, 100, 94, trail=(1, 1), last=3) == (3, -10, -10)
    b2 = bars([(100, 101, 99, 100), (100, 107, 100, 106), (106, 106, 99, 104), (104, 104, 103, 103)])
    assert walk(b2, 0, 0, 1, 100, 94, trail=(1, 1), last=3) == (2, 1, -1)     # best 107 -> stop 101, hit on the next bar
    assert walk(b2, 0, 0, 1, 100, 94, be=1, last=3) == (2, 0, -1)             # break-even after +1R

def test_stop_entry():
    b = bars([(100, 101, 99, 100), (100, 104, 95, 103), (106, 111, 102, 110)])
    assert stop_entry(b, 0, 0, 2, up=105, dn=80) == (2, 1, 106)               # gap over the trigger: fill at the open
    assert stop_entry(b, 0, 0, 2, up=103, dn=96)[1] == 0                      # both sides in one minute: no trade
    assert stop_entry(b, 0, 0, 2, up=200, dn=50) is None

def test_mfe():
    b = bars([(100, 120, 99, 100), (100, 104, 95, 103), (103, 111, 102, 110), (90, 92, 88, 91)])
    assert walk4(b, 0, 0, 1, 100, 94, last=3)[3] == 10.75                     # entry-bar high does not count, exit bar neither
    assert walk4(b, 0, 0, 1, 100, 95, last=3)[3] == 0

def test_day_table():
    # one trade a day: risk 10 pts, $2 a point -> $20 a contract; $100 risk -> 5 contracts
    t = dict(d=[0, 1, 1, 2], j=[1, 1, 9, 1], x=[5, 5, 12, 5], risk=[10, 10, 10, 10], pts=[20, -10, 5, 30], mae=[-3, -10, -1, -2], mfe=[25, 0, 6, 80], pv=[2] * 4)
    p, l, n = day_table(t, 4, 100)
    assert p.tolist() == [200, -50, 300, 0] and l.tolist() == [-30, -110, -20, 0] and n.tolist() == [1, 2, 1, 0]
    assert day_table(t, 4, 100, cap=250)[0].tolist() == [250, -50, 250, 0]    # +80 open: the cap order at $250 fills
    assert day_table(t, 4, 100, stop=100)[0].tolist() == [200, -100, 300, 0]  # done for the day after -$100
    assert day_table(t, 4, 100, maxq=2)[0].tolist() == [80, -20, 120, 0]

def test_budget():
    """Two tries are worth x + (1 - x) * x when time is no limit (coin worth +-500 a day)."""
    from plan import budget
    p = np.array([[500., -500.] * 50]); l = np.minimum(p, 0); z = np.zeros((1, 100)); use = np.arange(100)
    assert budget(p, l, z, z, use, 2, H=60)[1] == [0, 0]                      # a funded account that never moves never pays
    one, two = budget(p, l, p, l, use, 2, H=400)[1]
    assert abs(two - (one + (1 - one) * one)) < .002 and .05 < one < 8 / 27   # 8/27 = chance to pass: (2/3)^3, two losses in a row from the top are fatal

def test_overlap():
    t = dict(d=[0, 0, 0], j=[1, 3, 9], x=[5, 8, 12], risk=[10] * 3, pts=[20, -10, 5], mae=[-3, -10, -1], mfe=[25, 0, 6], pv=[2] * 3)    # trade 2 starts inside trade 1
    p, l, n = day_table(t, 1, 100, single=False)
    assert (p[0], l[0], n[0]) == (150, -130, 3)                               # +200 -100 +50; both open: -30 and -100 together
    assert day_table(t, 1, 100)[0][0] == 250                                  # one at a time: trade 2 is skipped
    assert day_table(t, 1, 100, stop=150, single=False)[0][0] == 210          # $100 at risk leaves $50: only 2 contracts for trade 2 -> +200 -40 +50
    assert day_table(t, 1, 100, cap=90, single=False)[0][0] == 90             # the pair ends at +100, so it crossed +90 on the way

def test_account():
    n = 60; z = np.zeros(n)
    def go(pnl, low=None, **k):
        p = np.r_[pnl, np.zeros(n - len(pnl))]; l = np.minimum(p, 0) if low is None else np.r_[low, np.zeros(n - len(low))]
        return {a: b[0] for a, b in account(p[None], l[None], p[None], l[None], [0], H=n, wait=1, **k).items()}
    assert go([500, 500, 250])['passed'] == 2                                 # best day 500 = 40% of 1,250
    assert go([510, 500, 240])['passed'] == -1                                # 510 is above 40% of 1,250: not yet
    assert go([510, 500, 240, 25])['passed'] == 3                             # 1,275 x 40% = 510: now it fits
    assert go([-400, -600])['failed'] == 1                                    # touches -1,000
    assert go([400, -500, -499], None)['failed'] == -1                        # line trails to -600: low is -599
    assert go([400, -500, -500], None)['failed'] == 2                         # -600 touches the trailed line
    assert go([300, 0], [-1000, 0])['failed'] == 0                            # touched during the day, even if it closed green
    f = [500, 500, 250, 0]                                                    # pass on day 2, wait day 3, funded from day 4
    r = go(f + [250] * 4)
    assert r['paid'] == -1                                                    # 4 good days only
    r = go(f + [250] * 5)
    assert (r['paid'], r['amount']) == (8, .9 * 625)                          # half of 1,250, you keep 90%
    assert go(f + [100] * 9)['paid'] == -1 and go(f + [100] * 10)['paid'] == 13   # needs +1,000 for the 500 minimum
    assert go(f + [600, 600, 600, 600, 600])['amount'] == .9 * 1000           # payout cap
    g = f + [250] * 5; r = go(g + [0, 0] + [200] * 5, payouts=5)              # 625 left, two days of waiting, then 5 good days to 1,625
    assert (r['paid'], r['count'], r['amount']) == (8, 2, .9 * (625 + 812.5))
    assert go(g + [-900, -900], payouts=5)['blown'] == -1                     # no trades while the request is open
    assert go(g + [0, 0, -524], payouts=5)['blown'] == -1 and go(g + [0, 0, -525], payouts=5)['blown'] == 11      # the line jumped to +100
    assert go([-310], now=dict(bal=-690))['failed'] == 0 and go([-309], now=dict(bal=-690))['failed'] == -1      # an account that is already running
    assert go([100], now=dict(ph=1, bal=900, top=900, good=4))['paid'] == 0 and go([100], now=dict(ph=1, bal=900, top=900, good=3))['paid'] == -1
    r = go([-1000] + f, tries=2); assert (r['failed'], r['passed'], r['evals']) == (0, 3, 2)
    h = g + [0, 0, -600]                                                      # one payout, then the account is lost
    assert [go(h + [-1000] * 9, payouts=5, tries=t, refill=q)['evals'] for t, q in ((1, 0), (1, 3), (3, 3))] == [1, 4, 6]      # a payout fills the pot for three more, the own ones come first
    assert go(h + h, payouts=2, tries=3)['evals'] == 3                        # Lucid counts five payouts per account, not all together

def test_at_price():
    t = pd.DataFrame(dict(px=[100., 200.], risk=[1., 2.], pts=[1.5, -2.5], mae=[-.5, -2.5], mfe=[1.5, -.5], pv=2.))    # cost .5: gross +2%, -1%
    a = at_price(t, 1000., .5)
    assert a.pts.tolist() == [19.5, -10.5] and a.risk.tolist() == [10., 10.] and a.mae.tolist() == [-.5, -10.5]

def test_no_edge_on_a_random_walk():
    """No rule may earn anything on pure noise. Catches look-ahead: this test found one in footprint.retest."""
    import strategies as S, candidates as C, orderflow as F, footprint as P
    n, k, rng = 260, 40, np.random.default_rng(7)                            # k steps a minute: with few steps limit orders fill far beyond their price
    p = 20000 * np.exp(np.cumsum(rng.normal(0, .0004 / k ** .5, (n, 1380 * k)), 1).reshape(n, 1380, k)); o = np.c_[np.full(n, 20000.), p[:, :-1, -1]]
    b = object.__new__(Bars); b.O, b.C, b.H, b.L, b.V = o, p[..., -1], np.maximum(p.max(2), o), np.minimum(p.min(2), o), np.ones_like(o)
    b.D, b.n, b.date, b.tick, b.pv, b.cost, r = rng.normal(0, 1, o.shape), n, pd.bdate_range('2020-01-01', periods=n), .25, 2., 0., slice(T(9, 30), T(16))
    b.rO, b.rC, b.rH, b.rL = b.O[:, T(9, 30)], b.C[:, T(15, 59)], b.H[:, r].max(1), b.L[:, r].min(1)
    def check(t, name=None):
        x = t.r if name else t.df().r
        if len(x) > 30: z = x.mean() / x.std() * len(x) ** .5; assert abs(z) < 3.5, (name or t.name, len(x), round(x.mean(), 3), round(z, 1))
    for t in (S.nm(b, vix=False), S.vb(b), S.vb(b, z=T(15)), S.one_micro(b, wide=1), S.one_micro(b, wide=1, drive=True), *C.every(b)): check(t)
    x, y = (sorted(map(tuple, k)) for k in (S.one_micro(b, breakout=False), S.nm(b, vix=False))); assert x == y              # alone it is the same noise band
    x, y = (sorted(map(tuple, k)) for k in (S.one_micro(b, wide=1, noise=False), S.vb(b))); assert x == [k for k in y if k[0] >= 15]
    x, y = (sorted(map(tuple, k)) for k in (S.one_micro(b, wide=1, noise=False, breakout=False, drive=True), C.opening_drive(b))); assert x == [k for k in y if k[0] >= 15]      # and alone the same drive
    for x in (S.one_micro(b, wide=1).df(), S.one_micro(b, wide=1, drive=True).df()): assert (x.j.to_numpy()[1:] > x.x.to_numpy()[:-1])[x.d.to_numpy()[1:] == x.d.to_numpy()[:-1]].all()      # never two positions
    for _, name, rule in F.RULES:
        for m in ('with', 'failed'): check(F.trades(b, name, F.signals(b, rule), m))
    t = S.one_micro(b, wide=1).df(); check(pd.concat([coin(t, b, s) for s in range(4)]), 'coin')                             # the luck benchmark must not know when to get out
    od = []
    for s in (1, -1):
        f = F.Five(b, s, b.D)
        for d, i in np.argwhere(f.C[:, F.W0:F.W1] > f.O[:, F.W0:F.W1])[::7] + (0, F.W0):
            if f.A[d, i - 1] > 0: od.append((d, i, s, f.O[d, i], (f.O[d, i] + f.C[d, i]) / 2, False, f.A[d, i - 1]))
    check(P.retest(b, 'retest', sorted(od, key=lambda x: x[:2])))
    b.D = None                                                                                                             # price-only data must not pass for order flow
    try: F.signals(b, F.RULES[0][2]); assert False, 'signals without buyer and seller volume'
    except ValueError: pass

def test_weaker():
    g = np.random.default_rng(99); w = g.random(20000) < .45; p = np.where(w, 20., -10.); t = pd.DataFrame(dict(risk=10., pts=p, mae=np.minimum(p, -1), mfe=np.maximum(p, 1)))
    assert weaker(t, 1, 0).equals(t)
    for k in (0, .5): assert abs(weaker(t, k, 0).pts.mean() - k * t.pts.mean()) < .25, k                                      # k = share of the edge that is left

def test_clock():
    assert (T(18), T(0), T(9, 30), T(16, 59)) == (0, 360, 930, 1379)

if __name__ == '__main__':
    for k, f in list(globals().items()):
        if k.startswith('test_'): f(); print('ok', k)
