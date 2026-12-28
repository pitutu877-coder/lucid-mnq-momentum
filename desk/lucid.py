"""Lucid Flex 25K: eval -> funded -> first payout, from day results. Vectorised over start days."""
from itertools import groupby
import numpy as np

EVAL = dict(target=1250, mll=1000, lock=100, cons=.40, price=53.2)           # research/lucid_rules.md, 2026-12-22, daily limit ON
FUND = dict(mll=1000, lock=100, days=5, day_min=100, share=.5, pay_min=500, pay_max=1000, split=.9)


def day_table(t, n, risk, stop=None, cap=None, maxq=20, single=True):
    """Trades (sorted by day and entry) -> $ result, worst intraday $ and number of trades per day at one risk setting.
    maxq: 20 micros in the eval, 10 in the funded account until +$1,000. stop: use $550, Lucid pauses the account at -$600.
    stop / cap: finished for the day at that realised loss / profit (cap = resting limit order).
    single: one position at a time. Otherwise trades may overlap: their worst moments are then assumed to coincide (against us)."""
    pnl, low, cnt = np.zeros(n), np.zeros(n), np.zeros(n, int)
    def book(d, real, c):
        res, best = sum(k[0] for k in c), c[0][2] if len(c) == 1 else -np.inf
        low[d] = min(low[d], real + sum(k[1] for k in c))
        if cap and real + max(res, best) >= cap: res = cap - real
        real += res; pnl[d] = real; low[d] = min(low[d], real)
        return real, bool((stop and real <= -stop + 1) or (cap and real >= cap - 25))
    for d, g in groupby(zip(*(np.asarray(t[k]).tolist() for k in ('d', 'j', 'x', 'risk', 'pts', 'mae', 'mfe', 'pv'))), key=lambda r: r[0]):
        real, done, c, end = 0., False, [], -1                               # c: trades open together, as $ (result, worst, best, risk)
        for _, j, x, R, pts, mae, mfe, pv in g:
            if c and j >= end: (real, done), c = book(d, real, c), []
            if done: break
            if c and single: continue
            unit = R * pv; left = stop + real - sum(k[3] for k in c) if stop else np.inf; bud = min(risk, left)
            q = min(bud // unit, maxq)
            if q < 1:
                if bud < .7 * unit or unit > left + 40: continue             # one micro may risk up to 1.43 x the budget, but never past the $600 day limit
                q = 1
            c.append((pts * q * pv, mae * q * pv, mfe * q * pv, unit * q)); end = max(end, x); cnt[d] += 1
        if c: book(d, real, c)
    return pnl, low, cnt


def account(ep, el, fp, fl, starts, H=42, erow=None, frow=None, take=None, wait=1, tries=1, payouts=1, refill=0, E=EVAL, F=FUND, now=None):
    """ep/el: eval $ and intraday low, [risk row, day]; fp/fl the same for the funded account.
    erow(bal, line, best, day, attempt) / frow(bal, line, good, day, attempt) pick the row from what is known before the day starts,
    take(bal, line, day, attempt) says whether to ask for a payout as soon as it is allowed (default yes).
    One account per start day, H trading days long; tries = evals the budget allows, a new one starts the day after a loss.
    refill: every payout fills a pot up to this many more evals, for when those of the budget are used up.
    After `payouts` payouts from one account it is finished (Lucid moves it live). Days are counted from the purchase (first day = 0). -1 = did not happen.
    now: an account that is already running, e.g. dict(ph=0, bal=-690, top=0, line=-1000, best=120, good=0), $ from the start balance."""
    s = np.asarray(starts); m = len(s); N = ep.shape[1]
    ph, bal, top, line = np.zeros(m, int), np.zeros(m), np.zeros(m), np.full(m, -float(E['mll']))      # ph: 0 eval, 1 funded, 2 finished, 3 lost
    best, good, hold, got, may = np.zeros(m), np.zeros(m, int), np.zeros(m, int), np.zeros(m, int), np.full(m, tries)      # got: payouts from this account, may: evals allowed so far
    for k, v in (now or {}).items(): dict(ph=ph, bal=bal, top=top, line=line, best=best, good=good)[k][:] = v
    out = {k: np.full(m, -1) for k in ('passed', 'failed', 'blown', 'paid')} | dict(amount=np.zeros(m), evals=np.ones(m, int), count=np.zeros(m, int))
    first = lambda k, x, d: np.put(out[k], np.flatnonzero(x & (out[k] < 0)), d)
    erow, frow, take = erow or (lambda *a: np.zeros(m, int)), frow or (lambda *a: np.zeros(m, int)), take or (lambda *a: np.ones(m, bool))
    for k in range(H):
        d = s + k; rest = hold > 0; hold[rest] -= 1; act = (d < N) & (ph < 2) & ~rest; d = np.minimum(d, N - 1)
        ev, fu, n_ = act & (ph == 0), act & (ph == 1), out['evals'].copy()
        re, rf = erow(bal, line, best, k, n_), frow(bal, line, good, k, n_)
        p = np.where(ev, ep[re, d], np.where(fu, fp[rf, d], 0.)); l = np.where(ev, el[re, d], np.where(fu, fl[rf, d], 0.))
        dead = act & (np.minimum(bal + l, bal + p) <= line)
        bal += p; best = np.where(ev, np.maximum(best, p), best); good += fu & (p >= F['day_min'])
        top = np.maximum(top, bal); line = np.where(act, np.maximum(line, np.minimum(top - np.where(ev, E['mll'], F['mll']), E['lock'])), line)
        first('failed', dead & ev, k); first('blown', dead & fu, k)
        ok = ev & ~dead & (bal >= E['target']) & (best <= E['cons'] * bal + 1e-9); first('passed', ok, k)
        g = np.minimum(F['share'] * bal, F['pay_max']); pay = fu & ~dead & (good >= F['days']) & (g >= F['pay_min']) & take(bal, line, k, n_); first('paid', pay, k)
        out['amount'] += np.where(pay, F['split'] * g, 0.); out['count'] += pay; bal = np.where(pay, bal - g, bal); line[pay] = F['lock']; good[pay] = 0; hold[pay] = 2      # no trades while the request is open
        got += pay; may = np.where(pay, np.maximum(n_, tries) + refill, may); ph[pay & (got >= payouts)] = 2; ph[dead] = 3
        z = dead & (n_ < may) & (k + 1 < H); out['evals'][z] += 1; ph[z] = 0; ph[ok] = 1; hold[ok] = wait
        z |= ok; bal[z] = top[z] = best[z] = 0; good[z] = got[z] = 0; line[z] = -E['mll']
    return out
