"""Strategies. Each takes Bars and returns a Tape. Everything used at bar i is known at the close of bar i."""
import numpy as np, pandas as pd
from engine import DATA, T, Tape, stop_entry

O930, C1559 = T(9, 30), T(15, 59)


def vix_calm(b, k=1.05):
    """True when yesterday's VIX close is at most k x its 20-day mean. Needs data/vix.csv (Cboe's VIX_History.csv)."""
    v = pd.read_csv(f'{DATA}/vix.csv', parse_dates=['DATE']).set_index('DATE').CLOSE
    ok = (v <= k * v.rolling(20).mean()).shift(1)                        # the last close before today
    return ok.reindex(b.date, method='ffill').fillna(False).to_numpy(bool)


def noise_sigma(b, look=14, open_slot=O930):
    """Mean |move from the open| at each minute over the previous `look` days."""
    mv = np.abs(b.C / b.O[:, open_slot][:, None] - 1)
    return pd.DataFrame(mv).rolling(look).mean().shift(1).to_numpy()


def gap_side(b, k=2.):
    """Side of the overnight gap (+1 / -1), 0 on the day after a close-to-close move above k standard deviations of the 60 days before it."""
    pc = b.prev(b.rC); r = pd.Series(b.rC / pc - 1); wild = (r.abs() > k * r.rolling(60).std().shift(1)).shift(1, fill_value=False)
    return np.where(wild, 0, np.nan_to_num(np.sign(b.rO - pc)))


def nm(b, stop_pct=.25, every=30, band=1., vix=False, gap=False, first=29, final=359):
    """Noise band (Zarattini/Aziz/Barbon): leave the normal area with the move, out when back inside or across VWAP.
    vix: only on days vix_calm allows. gap: only in the direction of gap_side."""
    t = Tape(b, 'NM'); sg, vw = noise_sigma(b) * band, b.vwap(); pc = b.prev(b.rC); ok = vix_calm(b) if vix else np.ones(b.n, bool); gs = gap_side(b) if gap else None
    up = np.fmax(b.rO, pc)[:, None] * (1 + sg); dn = np.fmin(b.rO, pc)[:, None] * (1 - sg)
    chk = np.zeros(b.C.shape[1], bool); chk[O930 + first:O930 + 390:every] = True
    out = {1: (b.C < np.fmax(up, vw)) & chk, -1: (b.C > np.fmin(dn, vw)) & chk}
    for d in range(15, b.n):
        if not ok[d]: continue
        busy = -1
        for i in range(O930 + first, O930 + final + 1, every):
            if i < busy: continue
            c = b.C[d, i]; side = 1 if c > up[d, i] and c > vw[d, i] else -1 if c < dn[d, i] and c < vw[d, i] else 0
            if side and (gs is None or side == gs[d]):
                px = b.O[d, i + 1]
                busy = t.take(d, i + 1, side, px, px - side * c * stop_pct / 100, sig=out[side])
    return t


def vb(b, k=.5, stop=.5, tgt=.5, a=T(9, 35), z=T(10, 34), ok=None):
    """Volatility breakout (Larry Williams): stop orders at the 09:30 open +/- k x yesterday's range."""
    t = Tape(b, 'VB'); R = b.prev(b.rH - b.rL)
    for d in range(1, b.n):
        if ok is not None and not ok[d]: continue
        e = stop_entry(b, d, a, z, b.rO[d] + k * R[d], b.rO[d] - k * R[d])
        if e and e[1]:
            j, s, px = e; lvl = b.rO[d] + s * k * R[d]
            t.take(d, j, s, px, lvl - s * stop * R[d], tgt=lvl + s * tgt * R[d])
    return t


def drive_signal(b, m=15, back=.05, go=.15):
    """Opening drive: the first m minutes never go more than back % against the 09:30 open and end at least go % away from it.
    Side and stop distance (two ticks behind those minutes) for an entry at the next bar's open."""
    z = O930 + m; hi, lo, o, c, px = b.H[:, O930:z].max(1), b.L[:, O930:z].min(1), b.rO, b.C[:, z - 1], b.O[:, z]
    s = np.where((lo >= o * (1 - back / 100)) & (c >= o * (1 + go / 100)), 1, np.where((hi <= o * (1 + back / 100)) & (c <= o * (1 - go / 100)), -1, 0))
    return s, np.where(s > 0, px - lo, hi - px) + 2 * b.tick


def one_micro(b, z=None, wide=.005, noise=True, breakout=True, drive=False):
    """The plan as the bot trades it: nm without filter and vb in one account, never two positions.
    vb is skipped when its stop is more than `wide` of the price away (yesterday's range above 1%), or when its level is hit during another trade.
    drive: plus the opening drive at 09:45, held until the close, and vb until 14:59 instead of 10:34."""
    z = z or (T(14, 59) if drive else T(10, 34)); j9 = T(9, 45); ds, dr = drive_signal(b) if drive else (np.zeros(b.n, int), None)
    t = Tape(b, 'NM + VB'); sg, vw, pc = noise_sigma(b), b.vwap(), b.prev(b.rC); R = b.prev(b.rH - b.rL)
    up = np.fmax(b.rO, pc)[:, None] * (1 + sg); dn = np.fmin(b.rO, pc)[:, None] * (1 - sg)
    chk = np.zeros(b.C.shape[1], bool); chk[O930 + 29:O930 + 390:30] = True
    out = {1: (b.C < np.fmax(up, vw)) & chk, -1: (b.C > np.fmin(dn, vw)) & chk}
    for d in range(15, b.n):
        busy, e, r = -1, None, .5 * R[d]
        if breakout and r <= wide * b.rO[d]: e = stop_entry(b, d, T(9, 35), z, b.rO[d] + r, b.rO[d] - r)
        def enter_vb():
            j, s, px = e
            if s and j > busy: lvl = b.rO[d] + s * r; return t.take(d, j, s, px, lvl - s * r, tgt=lvl + s * r)
            return busy                                                      # hit while busy: no breakout trade today
        if ds[d] and dr[d] <= wide * b.O[d, j9]:
            if e and e[0] < j9: busy = enter_vb(); e = None
            if busy < j9: px = b.O[d, j9]; busy = t.take(d, j9, int(ds[d]), px, px - ds[d] * dr[d])
        for i in range(O930 + 29, O930 + 360, 30):
            if e and e[0] <= i: busy = enter_vb(); e = None
            if i < busy or not noise: continue
            c = b.C[d, i]; side = 1 if c > max(up[d, i], vw[d, i]) else -1 if c < min(dn[d, i], vw[d, i]) else 0
            if side: px = b.O[d, i + 1]; busy = t.take(d, i + 1, side, px, px - side * c * .0025, sig=out[side])
    return t
