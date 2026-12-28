# MNQ momentum on a Lucid Flex 25K, with one micro contract

A NinjaTrader 8 bot, the backtest behind it and honest odds: what three simple Nasdaq setups can do on a prop-firm evaluation, and what they can't.

**Read this first**
- Backtests show what would have happened. They promise nothing. This is no financial advice.
- **The most likely end of a single evaluation is that the fee is gone.** See the table.
- The current version of the bot has not run in a real NinjaTrader yet, only in a replay of twelve years of prices.
- Not connected with Lucid Trading, NinjaTrader or CME. Rules and prices were read in December 2026 and change often.

## The three setups

Always one micro contract (MNQ), one position at a time, at most $280 risk a trade, flat at 16:00 New York.

| Setup | In one line |
|---|---|
| **Noise band** | Price leaves its normal range for that time of day: go with it. Every half hour from 10:00 |
| **Morning breakout** | Price moves half of yesterday's range away from the open: go with it. 09:35 to 10:35 |
| **Opening drive** | The first 15 minutes run in one direction almost without looking back: go with it at 09:45. Optional |

The exact rules are in [TRADING_PLAN.md](TRADING_PLAN.md).

## The odds, counting only half of the past edge

A strategy almost always earns less after it was found, so we don't plan with the backtest itself. Out of 100, first two setups, January 2015 to November 2026, all costs included:

| | First payout within 2 months | 3 months | 6 months |
|---|---|---|---|
| One evaluation ($53) | 11 | 19 | 23 |
| Up to three, one after the other ($160) | 13 | 27 | 50 |
| Up to three, pure luck | 7 | 16 | 30 |

## What we learned

- **Size kills accounts, not bad strategies.** On the same days in 2026 the same bot lost 64 of 100 evaluations with $300 to $650 a trade and 41 with one micro.
- **Picking what has worked since January does not help.** The best of 33 strategies was no better than the average in the months after.
- **Three accounts with the same bot are one chance, not three.** They make the same trades and die on the same day.
- **Order flow:** no edge found, neither in Bitcoin and Ether since 2020 nor in 64 days of real MNQ order flow.
- About 40 other ideas failed too. The list is in [research/strategies.md](research/strategies.md).

## What is in here

| Path | What it is |
|---|---|
| [TRADING_PLAN.md](TRADING_PLAN.md) | The plan: setups, account, odds, what speaks against it, when to stop |
| [ninjatrader/LucidFAST.cs](ninjatrader/LucidFAST.cs), [SETUP.md](ninjatrader/SETUP.md) | The bot, and how to connect a Lucid account |
| `desk/` | Backtest, account simulation, tests |
| [research/lucid_rules.md](research/lucid_rules.md) | Lucid's Flex rules with quotes and links |
| [research/strategies.md](research/strategies.md), [orderflow.md](research/orderflow.md) | Every idea with a verdict, and how to learn order flow for free |

## Run it yourself

Python 3 with numpy and pandas. The first command downloads about 90 MB of free prices.

```bash
python3 desk/get_data.py
```

```bash
python3 desk/run.py
```

`run.py drive` adds the opening drive, `run.py year` shows a whole year with money from payouts. `desk/test_desk.py` checks the backtest: on a random walk no strategy may earn anything. `desk/botcheck.py` runs the unchanged bot on the same prices and compares every trade (needs the .NET 8 SDK).

The prices are a broker's Nasdaq index, not the futures themselves. The source states no licence, so they are not part of this repository.
