"""Free 1-minute price history -> data/<name>_1m.npy (columns: unix seconds, open, high, low, close, volume).
  python3 desk/get_data.py              the plan's market, US100 (Nasdaq-100 index), about 90 MB
  python3 desk/get_data.py US500 M2K    other markets, names in DUKA
  python3 desk/get_data.py BTC ETH      crypto with the true volume of buyers and sellers, for orderflow.py
  python3 desk/get_data.py ticks        BTC footprints for footprint.py: 28 months, about 17 GB to download, 30 minutes
Sources: github.com/tradesensedev/dukascopy-data (Dukascopy prices, no licence stated: own tests only, never publish them) and data.binance.vision."""
import gzip, io, os, sys, time, urllib.error, urllib.request, zipfile
from concurrent.futures import ThreadPoolExecutor
import numpy as np, pandas as pd
from engine import DATA

DUKA = dict(US100='US100', US500='US500', M2K='USSC2000IDXUSD', MYM='USA30IDXUSD', MCL='USOIL', SIL='XAGUSD', XAU='XAUUSD', **{'6E': 'EURUSD', '6J': 'USDJPY', '6B': 'GBPUSD', '6A': 'AUDUSD', '6C': 'USDCAD'})
BIN = 'https://s3-ap-northeast-1.amazonaws.com/data.binance.vision/data/futures/um/monthly/'


def get(url, tries=4):
    """Bytes, or None when the file does not exist."""
    for i in range(tries):
        try:
            with urllib.request.urlopen(url, timeout=120) as r: return r.read()
        except urllib.error.HTTPError as e:
            if e.code == 404: return None
            if i == tries - 1: raise
        except OSError:
            if i == tries - 1: raise
        time.sleep(2 ** i)


def duka(name):
    """Mid of bid and ask. USDJPY and USDCAD are turned upside down to match the futures."""
    def year(y):
        q = [get(f'https://github.com/tradesensedev/dukascopy-data/releases/download/m1-{DUKA[name]}/{DUKA[name]}_{y}_{s}.csv.gz') for s in ('bid', 'ask')]
        if None in q: return None
        b, a = (pd.read_csv(io.BytesIO(gzip.decompress(x))).drop_duplicates('timestamp').set_index('timestamp') for x in q)
        i = b.index.intersection(a.index); b, a = b.loc[i], a.loc[i]; k = ['open', 'high', 'low', 'close']; m = ((b[k] + a[k]) / 2).to_numpy()
        return np.c_[i.to_numpy() / 1000, m, b.volume.to_numpy()]
    with ThreadPoolExecutor(4) as p: x = np.concatenate([r for r in p.map(year, range(2015, pd.Timestamp.now().year + 1)) if r is not None])
    if name in ('6J', '6C'): x[:, 1:5] = 1 / x[:, [1, 3, 2, 4]]
    return x


def crypto(name):
    """7th column = volume bought at market minus volume sold at market."""
    def month(m):
        z = get(f'{BIN}klines/{name}USDT/1m/{name}USDT-1m-{m}.zip')
        if z is None: return None
        with zipfile.ZipFile(io.BytesIO(z)) as f: raw = f.read(f.namelist()[0])
        d = pd.read_csv(io.BytesIO(raw), header=0 if raw[:4] == b'open' else None).to_numpy(float); t = d[:, 0]
        return np.c_[np.where(t > 1e14, t / 1e6, t / 1e3), d[:, 1:6], 2 * d[:, 9] - d[:, 5]]
    with ThreadPoolExecutor(4) as p: return np.concatenate([r for r in p.map(month, pd.period_range('2020-01', pd.Timestamp.now(), freq='M').astype(str)) if r is not None])


def ticks():
    """Every BTC trade of Feb, May, Aug, Nov -> volume bought and sold per 5-minute bar and $0.5 of price."""
    os.makedirs(f'{DATA}/fp', exist_ok=True)
    for m in (f'{y}-{k:02d}' for y in range(2020, 2027) for k in (2, 5, 8, 11)):
        out = f'{DATA}/fp/{m}.npz'
        if os.path.exists(out): continue
        parts = []
        with zipfile.ZipFile(io.BytesIO(get(f'{BIN}aggTrades/BTCUSDT/BTCUSDT-aggTrades-{m}.zip'))) as f:
            name = f.namelist()[0]; head = f.open(name).read(3) == b'agg'
            for c in pd.read_csv(f.open(name), header=None, skiprows=int(head), usecols=[1, 2, 5, 6], names=list('ipqabtm'), chunksize=6_000_000):
                sold = c.m.astype(str).str.lower().to_numpy() == 'true'      # the buyer was waiting, so the seller came to the market
                k, i = np.unique(c.t.to_numpy() // 300_000 * 1_000_000 + np.round(c.p.to_numpy() * 2).astype('i8'), return_inverse=True); q = c.q.to_numpy()
                parts.append((k, np.bincount(i, np.where(sold, 0, q)), np.bincount(i, np.where(sold, q, 0))))
        k, i = np.unique(np.concatenate([p[0] for p in parts]), return_inverse=True)
        np.savez(out, k=k, **{n: np.bincount(i, np.concatenate([p[j] for p in parts])).astype('f4') for j, n in ((1, 'buy'), (2, 'sell'))}); print(m, len(k), 'cells', flush=True)


if __name__ == '__main__':
    os.makedirs(DATA, exist_ok=True)
    for n in sys.argv[1:] or ['US100']:
        if n == 'ticks': ticks(); continue
        x = duka(n) if n in DUKA else crypto(n); x = x[np.unique(x[:, 0], return_index=True)[1]]; np.save(f'{DATA}/{n}_1m.npy', x)
        print(n, len(x), 'minutes', *(pd.to_datetime(x[i, 0], unit='s') for i in (0, -1)), flush=True)
