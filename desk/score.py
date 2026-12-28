"""How good is a list of trades? Average R per trade by 3-year block, with fees and slippage weighing what they weigh at today's price."""
import numpy as np, pandas as pd

ERAS = [('15-17', '2015', '2018'), ('18-20', '2018', '2021'), ('21-23', '2021', '2024'), ('24-26', '2024', '2027')]
tstat = lambda x: x.mean() / x.std() * len(x) ** .5 if len(x) > 5 and x.std() > 0 else np.nan
sharpe = lambda x: x.mean() / x.std() * 252 ** .5


def fair(t, b):
    """R per trade when the cost is the same share of the price as today."""
    return (t.pts + b.cost - t.px * b.cost / b.C[-1, 1000]) / t.risk


def daily(t, b, dates=None):
    """Sum of R per day on a common calendar."""
    return fair(t, b).groupby(t.date).sum().reindex(b.date if dates is None else dates, fill_value=0.)


def row(name, t, b, core=None):
    """One line of the league table as a dict."""
    if len(t) < 30: return dict(name=name, market=b.sym, n=len(t))
    r = fair(t, b); o = dict(name=name, market=b.sym, n=len(t))
    for e, a, z in ERAS:
        x = r[(t.date >= a) & (t.date < z)]; o[e] = x.mean() if len(x) > 5 else np.nan
    d = daily(t, b)
    o |= dict(R=r.mean(), t=tstat(r), pf=r[r > 0].sum() / -r[r < 0].sum(), win=(r > 0).mean(), sharpe=sharpe(d[t.date.min():]))
    if core is not None: j = pd.concat([d, core], axis=1, join='inner'); o['corr'] = j.corr().iloc[0, 1]
    return o


def table(rows):
    d = pd.DataFrame(rows); f = {c: '{:+.2f}'.format for c in d.columns if d[c].dtype == float}
    return d.to_string(index=False, formatters=f, na_rep='-')
