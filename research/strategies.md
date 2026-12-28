# Strategies that are not order flow: verdicts, evidence, honest odds

Finished 2026-12-23 by Scout (strategy research). The tests use 1-minute prices from 2015 to November 2026, with costs and worst-case fills. "Desk" is the team lead's test in `desk/`. "Scout" is my own. These are replays of the past, not live results.

## 1. The two-minute version

Every idea we tested has one verdict.

- **Starter:** the strongest evidence we have. We trade it.
- **Bench:** good evidence, but something still speaks against trading it now. Simulation only.
- **Reserve:** cannot be judged yet, because something is missing. Do not trade it. Do not test it again until the missing piece is there.
- **Dead:** judged and failed. Do not test it again.

### Starters
One micro Nasdaq contract (MNQ), two setups, never two positions at once.

| Setup | In one line | When (New York) | Trades a month | Winners | Profit factor | Source |
|---|---|---|---|---|---|---|
| **Noise band** | Price leaves its normal range for that time of day: go with it | every half hour, 10:00 to 15:30 | 19 | 35% | 1.34 | [S] [Zarattini, Aziz, Barbon](https://papers.ssrn.com/sol3/papers.cfm?abstract_id=4824172) |
| **Morning breakout** | Price moves half of yesterday's range away from the open: go with it | 09:35 to 10:35 | 4 | 55% | 1.23 | Larry Williams' idea, retested by [R] [Kaidendos](https://github.com/Kaidendos/mnq-research-lab) |

Profit factor is dollars won divided by dollars lost. Above 1 makes money.

Together: 3,302 trades, +$23.50 per trade at today's price, and at today's price positive in every year since 2015. At the prices of the time 2016 and 2017 lost a little. Only 38 of 100 trades win. Without an edge it would be 32. The worst fall from a high was $4,381 with one micro, and a Lucid 25K account allows $1,000. So some evaluations will be lost even if everything keeps working.

**One warning:** both starters fail one of the desk's own seven tests. They make real money only on the Nasdaq, and the test asks for a profit in three of four index markets. They pass the other tests that we could apply (section 9).

### The odds on a Lucid 25K Flex (same table as in `TRADING_PLAN.md`)

| | Passed | First payout within 2 months | 3 months | 4 months | 6 months | Average after 6 months |
|---|---|---|---|---|---|---|
| **Plan with this: half of our edge** | | | | | | |
| 1 evaluation ($53) | 47% | 11% | 19% | 22% | **23%** | +$172 |
| up to 2, one after the other ($106) | 72% | 13% | 26% | 34% | **39%** | +$301 |
| up to 3, one after the other ($160) | 85% | 13% | 27% | 38% | **50%** | +$364 |
| **If the future is as good as 2015 to 2026** | | | | | | |
| 1 evaluation | 59% | 18% | 29% | 34% | 35% | +$318 |
| up to 2 | 90% | 21% | 40% | 52% | 63% | +$548 |
| up to 3 | 96% | 21% | 41% | 55% | 71% | +$592 |
| **No edge left, only luck** | | | | | | |
| 1 evaluation | 34% | 6% | 10% | 11% | 12% | +$52 |
| up to 3 | 71% | 7% | 16% | 22% | 30% | +$115 |

"Passed" for two or three evaluations means at least one passed. With half of the edge anything from 8 to 30 is possible for one evaluation, and from 22 to 63 for three (red team, first payout within 6 months).

**A payout within two months needs luck: 11 to 18 times out of 100 with one evaluation.** A fair plan is six months and money for three evaluations, $160. Then it is a little less than every second time. The red team's own rebuild gives 20 (one evaluation) and 45 (three) instead of 23 and 50.

**Why only half of the edge?** All years together the starters made +$23.50 a trade. Since June 2024, just after the noise-band paper came out, it was +$19.80, and without their single best trade +$11.50. The noise band alone fell from $27 to $15, and to $5 without that trade. The breakout rose from $13 to $42, on only 119 trades. The plan's half is +$11. So half is a fair guess, not a pessimistic one. [O, with the desk's code]

### Bench

| Setup | In one line | Why it sits out | Source |
|---|---|---|---|
| **Early dip** | Nasdaq below yesterday's close at 06:30: buy, sell at 07:30 | It passed every test except one: it has lost money since April 2026. It comes in when its last 60 paper signals made money | Found by Scout. Closest paper: [S] [The Overnight Drift](https://www.newyorkfed.org/research/staff_reports/sr917) |
| **Opening drive** | The first 15 minutes run in one direction almost without looking back: go with it at 09:45 | Built into the bot as separate modes. It makes the answer come sooner, not better, so it is used only after DEMO has shown a clean one (section 3.5) | Older project, rule 15 in `research/orderflow.md` |

What the accounts themselves can add (size, several at once, the 50K, money from payouts) is in section 3.6.

### Reserve (exact rules in section 4)

| Idea | Market | What is missing | Source |
|---|---|---|---|
| **Russell fade:** the Russell 2000 is stretched for days, bet on the way back | M2K | Enough trades: only 170 on nervous days since 2019. It adds 3 to 4 points to the payout odds, less than the error of the test | [R] [dylbryant28](https://github.com/dylbryant28/futures-strategy-research) |
| **Follow a big economic surprise** | MNQ, MES | A history of forecasts | [R] [rezazamani2329](https://github.com/rezazamani2329/BlackRock-Project-State-Dependent-Intraday-Response-of-S-P-500-Futures-to-Macroeconomic-Surprises) |
| **Buy just before inflation data (CPI)** | MNQ | Proof that the stop fills near its price | [R] [mulhamfetna](https://github.com/mulhamfetna/trading-strategy-finder) |
| **Buy the evening before the Fed decision** | MNQ, MES | Lucid's written yes to holding overnight. All of the gain comes at night | [R] [open-familyoffice](https://github.com/8W9aG/open-familyoffice) |
| **Buy the evening before the ISM report** | MNQ | The same yes, and enough trades: it has one a month | [S] [Hu, Pan, Wang, Zhu](https://www.nber.org/papers/w25817) |

### Dead: do not spend time on these
Opening ranges on every market, breaks of yesterday's, the overnight or the Asian range, squeezes, the first or last half hour, gap plays, news minutes without forecasts, moving averages, VWAP fades, value area, RSI on the Nasdaq, daily dip buying, holding overnight, calendar days, rebalancing, currency fixes, crude inventory day, "ES leads NQ", ICT "power of three", scalping, and our own two starters on any market except the Nasdaq. Section 5 gives every one of them its reason and its source.

### How many prop traders get paid at all?
**Roughly 6 to 17 of every 100 people who start.** A data firm looked at 300,000 accounts at ten firms and found 7. Topstep's own numbers for 2025 work out to 17. How sure is that? Fairly sure about the range, not about the exact number. Few firms publish anything, and Lucid publishes nothing about its evaluations. Section 7 has every number, its source and how far to trust it.

## 2. How to read the rest

- **Source marks.** [R] I opened the document itself and read the parts that matter here (GitHub repositories, arXiv papers). [S] I only saw a search engine's summary, because this machine cannot open ordinary web pages. Check an [S] number before relying on it. [O] I computed it myself. [D] desk result.
- **Grades.** A = peer reviewed and repeated by others on later data. B = independent backtest with costs. C = author or seller claim. D = anecdote.
- **R** is profit as a share of the money risked. +0.17R with $140 at risk is +$24.
- **bp** is one hundredth of one percent. For one MNQ it is about $5.60 today.
- **PF** is the profit factor.
- **t** says how far a result is from luck. 2 is weak, 3 is decent. After hundreds of tries a 2 means nothing. The desk asks for 3.
- **sd** (standard deviation) is the normal size of a move, measured over the last 60 days.
- **Blocks** are results by period. Desk: 2015-17, 2018-20, 2021-23, 2024-26. Scout: 2015-18, 2019-20, 2021-23, 2024-26.
- **"0 of 24 versions"** means that none of 24 variants passed that author's test. At dylbryant28 the test is: made money in every period.
- **Times** are New York. Signals use finished bars, the fill is the next bar's open.
- **Costs per round trip** (Lucid fee plus one tick each side): MNQ, M2K and MYM $2.00, MES $3.50, MGC $3.60, MCL $3.00.

## 3. Exact rules: starters and bench

### 3.1 Noise band (starter)
- **Lines:** for every minute of the day, take the average distance between price and the 09:30 open over the last 14 days. Upper line = the higher of today's open and yesterday's 16:00 close, plus that distance. Lower line = the lower of the two, minus it.
- **Entry:** check at the end of every half hour from 10:00 to 15:30. Above the upper line and above VWAP (the volume-weighted average price since 09:30): buy. Below the lower line and below VWAP: sell.
- **Stop:** 0.25% of price, about $140 for one MNQ. **Exit:** at the first half-hour check where price is back inside the line or across VWAP, otherwise at 16:00. **Filter:** none.
- **Data:** 1-minute bars. **Trades:** 19 a month.
- **Why it exists:** big funds and option dealers must trade the same way for hours. Whoever steps in front of them pays.
- **Evidence, grade B:**
  - Desk, on its own: +0.17R, t 4.7, 2,844 trades, blocks +.09 +.22 +.25 +.13. Scout: +0.145R, t 3.9, blocks for the same years +.03 +.18 +.23 +.12.
  - dylbryant28 on real CME prices: PF 1.34 in 2015-22 and 1.30 in 2023-26, but only 1.10 in 2010-14, the years the author kept aside until the end. [R] https://github.com/dylbryant28/futures-strategy-research
  - Chuk: one MNQ made +$10.26 a day in 2020 to July 2026, one of two survivors of 144 tests. [S] https://papers.ssrn.com/sol3/papers.cfm?abstract_id=7609644
  - VigorTas on 16 years of futures: t 2.7, nearly all of it after 2018. Since the paper came out still positive, but with t 1.4. On the S&P it lost. [S] https://github.com/VigorTas/beat-the-market-replication
  - Vertex: +$10.18 a day since 2020, but -$3.00 a day in 2005-19. [R] https://github.com/jeffscottward/vertex-research-public
  - Against: jonakote tested a version of it with real spreads in 2024-26. It made +0.22R a trade on the Nasdaq, but in 2024 random directions did just as well. The author did not accept it. [R] https://github.com/jonakote/tradex
- **Main way it fails:** it only works on the Nasdaq, and mostly since 2018. The S&P version lost 8.1% in the year to August 2026. [S] https://testedalpha.com/en/research/ssrn-4824172-spy-noise-area-intraday-momentum One extra point of slippage on the stop takes 22% of the profit (Chuk).
- **It is getting weaker.** From 2018 to May 2024 it made +0.23R a trade. Since June 2024, when everybody could read the paper, +0.11R (602 trades, t 1.2). More than half of that is one single trade on 9 April 2025. Without it: +0.05R. So never skip a day, and never plan with the old numbers. [O, with the desk's code]

### 3.2 Morning breakout (starter)
- **Entry:** from 09:35 to 10:35 keep a buy stop at the 09:30 open plus half of yesterday's range (09:30-16:00), and a sell stop at the open minus half of it. The first one touched counts.
- **Stop:** back at the open. **Target:** another half range. **Exit:** 16:00 at the latest.
- **No trade** when yesterday's range was above 1% of price, or when the level is hit while another trade is open.
- **Data:** 1-minute bars. **Trades:** 4 a month.
- **Why it exists:** a big early move means one side is trapped or must keep trading. The other side is people fading it.
- **Evidence, grade B:**
  - Desk, inside the plan: +0.10R, t 2.6, 577 trades. On its own and on all days: +0.11R, t 4.2, 1,201 trades. Scout: +0.09R, t 3.4.
  - It has held up better than the noise band: +0.13R from 2018 to May 2024, +0.20R since (119 trades). [O, with the desk's code]
  - Kaidendos tried about 1,500 settings on MNQ, and volatility breakout was one of two families that survived. [R] https://github.com/Kaidendos/mnq-research-lab
  - Against: measured from the evening open instead of 09:30, it lost on nearly every market. [R] https://github.com/gallicchiod/retail-futures-edge-study
- **Main way it fails:** 2016, 2017 and 2020 lost money, and with four trades a month a bad year is hard to tell from bad luck. It earns only 14% of the plan's profit.

### 3.3 Early dip (bench)
- **Entry:** at 06:30, if the price is below yesterday's 16:00 close, buy MNQ. If it is above, do nothing.
- **Exit:** the close of the 07:29 bar. **Stop:** 0.10 x the average day range of the last 14 days, about $72 for one MNQ.
- **Switch:** it plays only while its last 60 paper signals made money in total.
- **Data:** raw 1-minute prices, never the shifted MNQ file (section 10). **Trades:** 9 a month.
- **Why it could exist:** whoever bought during the overnight fall wants to be paid for the risk, and US traders arrive. The paper linked in section 1 found the same lopsided pattern at other night hours: falls bounce, rises do not. [S] The dip follows New York time: in the weeks when London is four hours ahead instead of five, it still starts at 06:30. [O]
- **Evidence, grade B- (nobody else has tested this hour):**
  - Desk, with its own code (`python3 desk/idea.py early_dip`): +0.18R, t 5.4, PF 1.49, 1,286 trades, blocks +.17 +.16 +.21 +.18. The S&P made +0.10R (t 2.6), the Russell +0.12R (2.7), the Dow +0.05R (1.5).
  - Scout: +2.2 bp a trade, t 3.6, PF 1.37, blocks 1.10 / 1.49 / 1.63 / 1.27.
  - It came out of a map of 8,578 half-hour tests. The hour was chosen on 2015-20 and held in 2021-23 and 2024-26. "Only after falls" and "until 07:30" were chosen later, so my numbers flatter it a little.
  - Real CME prices for 58 days in early 2026 show the same hour with a correlation of 1.0000. [O]
- **Account test** (desk, one micro of the starters, two of the dip, three evaluations, full edge): first payout within 2 months 34% instead of 21%, within 6 months 78% instead of 71%. If its edge is gone from now on: 24% and 66%.
- **Main way it fails, and it may be happening now:** its last 60 trades lost 0.21R each. Real MNQ from 21 October to 18 December: 19 trades, -12.7 bp each. [O] If nothing had changed, a stretch that bad would still show up somewhere in the history 12% of the time. [O]

### 3.4 Filters for the noise band: dead, because they do not change the odds

| Filter | R per trade | t | Blocks |
|---|---|---|---|
| None (the plan) | +0.17 | 4.7 | +.09 +.22 +.25 +.13 |
| Only when the VIX is calm | +0.19 | 4.8 | +.05 +.15 +.38 +.15 |
| Only in the direction of the overnight gap, and not the day after a move above 2 sd ([R] [dylbryant28](https://github.com/dylbryant28/futures-strategy-research)) | +0.22 | 5.1 | +.14 +.25 +.27 +.19 |

These are desk numbers. My own are lower (+0.145R, +0.159R, +0.187R) but in the same order. A filter makes each trade better but removes trades. In the account test all three give the same odds within the error, so the plan uses none.

### 3.5 Can the starters be made better? (25 December)

**By tuning them: no.** We changed one thing at a time, 49 times: normal range of 30 or 60 days, wider and narrower bands, stops from 0.15 to 0.50% or tied to the day range, other check times, fewer trades, no re-entry after a loss, other exits, gap, trend and volume filters, and for the breakout other distances, stops, targets, hours and ranges. Judged by payouts, on 2015-20 and 2021-26 separately.
- Nothing helped clearly in both halves. The twelve best were compared with the plan on the same random weeks: between -6 and +3 points, with an error of 2 to 6.
- Warning example: a noise-band stop of 0.15% gives 89 of 100 paid in 2021-26 (plan 74) and 56 in 2015-20 (plan 66). A stop of 0.50% does the opposite, 62 and 72.

**MMZ: no.** Traded by the real bot code. Its London turn was made on 2021-23. In 2015-20, which it had never seen, it earns nothing: 182 trades, +$1 each, PF 1.01. "Auto" stays slightly positive (PF 1.12, then 1.26), but next to the plan it changes the payouts by -2 points (error 4).

**By adding the opening drive: the answer comes sooner, not better.** Checked by the red team on 26 December with its own code (3,543 of 3,551 trades the same).
- **Rule:** from 09:30 to 09:44 price never goes more than 0.05% against the open and at 09:45 it is at least 0.15% away from it: go with it at 09:45. Stop two ticks behind those 15 minutes, no trade if that is more than 0.5% of price. Out at 16:00. One position at a time, together with the plan, and the breakout may then trigger until 15:00. In the bot: modes OneMicroDriveEval and OneMicroDriveFunded.
- **On its own, as it would be traded:** 519 trades, +$44 each, PF 1.44, t 3.1, 38% winners. 2015-20, before anybody had looked at it: +$21 a trade, PF 1.20, t 1.1, which can still be luck. 2021-26: +$72, PF 1.74, t 3.3. 2015 and 2020 lost a little. On the S&P, Russell and Dow it is close to zero. The five best trades bring 30% of its profit.
- **Inside the plan:** 409 drives, 3 a month. 37% of what they earn is only moved over from the noise band and the breakout. It adds $984 a year, but only $63 a year in 2015-20.
- **Real futures** (15-minute bars, June 2020 to September 2026, 1,554 days): the same answer on 97.7% of the days, 234 trades, +$60 each, PF 1.60, the same as on the index.
- **Next to the plan, half of the edge, 40 random sets:**

| | paid within 2, 3 and 6 months | budget lost without a payout within 2, 3 and 6 months |
|---|---|---|
| 1 evaluation, plan | 11, 19, 23 | 62, 73, 77 |
| 1 evaluation, with the drive | 15, 21, 23 | 67, 75, 77 |
| 3 evaluations, plan | 13, 27, 50 | 6, 15, 42 |
| 3 evaluations, with the drive | 19, 35, 53 | 8, 21, 44 |

- **Why it is faster:** more trades. A coin toss at 09:45 brings half to three quarters of the same speed, in 2015-20 nearly all of it. A third of the speed comes from the longer breakout alone, without any drive.
- **Red team's planning numbers** (drive at 40% of its edge): 18, 32 and 49 with three evaluations, 14, 19 and 20 with one. If the drive is worth nothing, it costs 2 to 3 points after six months.
- **If the breakout orders were never cancelled at 09:45:** the bot closes the second micro at once. Simulated on twelve years, 292 times, with no effect on the result (+$39). [O]
- It fails the gate that counts, payouts after six months. We use it only for the speed, and only after DEMO has shown one clean drive.

### 3.6 More profit or more speed from the accounts? (26 December)

One year, with the opening drive, half of the edge. Each version was compared with the plan on the same random years. Error of the average between alternative histories: about $50, with several accounts up to $270. The red team rebuilt the versions with a pot. [O]

| Version | paid within 2, 3, 6, 12 months | average | Verdict |
|---|---|---|---|
| **The plan:** three evaluations, one after the other | 19, 34, 53, 54 | +$560 | |
| Every payout fills a pot for up to three more, one at a time (`python3 desk/run.py year`) | the same | +$810 | **in the plan** |
| The same pot, two or three accounts side by side, at most one new one a month | the same | +$900, +$930 | bench |
| $160 of every payout, no ceiling, three side by side | the same | +$1,180 | no: 12 of 100 years end far behind the plan, the worst by $4,660. In a dead second year it costs up to $2,873 |
| Two contracts in the evaluation | 29, 42, 49, 49 | +$470 | bench. All three evaluations are lost within three months in 45 instead of 20 of 100 years |
| Two contracts in the funded account | 22, 36, 47, 48 | +$510 | no |
| Buy the next evaluation when the last one has passed | 18, 34, 47, 48 | +$550 | no |
| Two 50K accounts ($178) with two contracts | 22, 36, 45, 45 | +$560 | no |
| Later payouts only at +$1,500 or +$2,000, or no daily cap after the first payout | the same | $30 to $50 more | too small, error $20 |
| All three on the first day, the same bot | 14, 21, 23, 23 | +$570 | no: one chance, three times the money |
| All three on the first day, each with other setups | 18, 29, 43, 46 | +$590 | no |

- **More accounts are no edge, only more tries.** Every extra evaluation brings $124 to $143 with half of our edge and still $38 to $47 with a coin toss, because an evaluation costs only $53. They stop paying only for a bot that loses about $13 a trade.
- **Accounts bought on the same morning are the same account twice.** They make the same trades and die on the same day. Side by side all three were gone on one day in 67 of 100 years with a payout.
- **The three setups never hold opposite positions,** also not in different accounts: 0 cases in twelve years, 524 with one list turned around. All three bet away from the day's open and have their stop at or before it.
- **Live is not the end.** Every account with a payout becomes a live account with $1,000 of room. To this bot that is worth about $500 to $700, if live prices cost nothing there. We count it as $0.

### 3.7 Alpha decay, or something else? (27 December)

The question: do accounts die because the strategy dies, and is one that has been in plus since January safer? [O] for everything here.

- **2026, all 38 rules in `desk/`, one micro,** index until 18 November, then real MNQ futures until 18 December: the plan with the opening drive has the highest total, +$9,286 (279 trades, 38% winners, PF 1.41, 9 of 12 months in plus; May -$798, July -$1,843). The plan without it: +$7,038. Next: break of yesterday's high or low +$7,433 (PF 1.26), overnight break +$6,531 (1.23), follow a big gap +$6,193 (1.43). We knew this year's data when we chose, so this proves nothing about next year.
- **Picking what has worked since January does not help.** 33 strategies that are not ours, 2015 to 2026, result per trade in units of a normal loss: the best since January had +0.23 until it was picked and +0.03 in the next one to three months, the same as all others (+0.03). Best of the last 12 months: +0.21, then +0.04 to +0.06. A strategy in plus in one year was in plus in the next 62% of the time, one in minus 58%.
- **An on/off switch does not help either.** Trading a setup only while its last 20, 40, 60 or 100 trades are in plus: after a losing stretch the next trades were as good in 2015-20 and better in 2021-26.
- **Decay in our own setups:** none to be seen yet. Since the noise band was published (May 2024) the plan with the drive has PF 1.43 (743 trades), before 1.32. The noise band alone went from 1.38 to 1.28.
- **Markets like now** (average day range 1.97%, wilder than on 79 of 100 days): 738 trades since 2015, 34% winners, +$32 each, PF 1.37, the same in both halves.
- **In the replay, size is what kills accounts.** The real bot code (4.6, old modes as in 4.4), with the VIX filter, each account started on another day, dead also when an open trade touches the loss line:

| Mode | started 16 Nov to 8 Dec, real futures: lost of 15 | started January to August 2026, index: lost of 32, passed |
|---|---|---|
| Eval ($650 a trade, the default before 4.5) | 15 | 22, 10 |
| Eval1M | 15 | 17, 15 |
| EvalHighPass | 9 | 19, 13 |
| EvalSteady | 14 | 24, 8 |
| **OneMicroEval** | **0** | 11, 19 |
| **OneMicroDriveEval** | **0** | 15, 17 |


## 4. Reserve: exact rules

### 4.1 Russell fade (M2K), grade B
- **Signal:** RSI(14, Wilder's version) on hourly closes of the regular session (10:29, 11:29 and so on), running across days without night bars. Below 30: buy M2K at the next minute. Above 70: sell.
- **Filter:** only when yesterday's VIX close was above 1.05 x its 20-day average ("nervous" days, 28% of all days).
- **Stop:** 0.5 x the average day range, about $108 for one M2K. **Exit:** first hourly close with RSI back at 50, otherwise 15:59.
- **Lucid's hedging rule:** long one index and short another counts as hedging. [S] [Lucid page](https://support.lucidtrading.com/en/articles/11404734-prohibited-hedging) So skip it while an opposite Nasdaq trade is open, and close it when one opens.
- **Data:** 1-minute M2K bars and the daily VIX. **Trades:** 1.6 a month on nervous days, 4 a month on all days.
- **Why it exists:** funds push small stocks for days. Whoever takes the other side gets paid, and the pay rises with the VIX. [S] https://www.nber.org/papers/w17653 On daily prices since 2000 the Russell fund gives moves back, while the Nasdaq fund keeps going at longer horizons. [R] https://arxiv.org/abs/2606.29591
- **Evidence:**
  - dylbryant28 on real Russell futures, 15-minute version: PF 1.12 in 2015-22 and 1.52 in 2023-26. With 30-minute bars 42 of 48 settings made money. [R] https://github.com/dylbryant28/futures-strategy-research
  - Desk: +0.11R, t 2.7 on all days, +0.24R on nervous days (170 trades), +0.05R on calm days.
  - Scout: PF 1.43, t 2.8 on all days. With the hedging rule PF 1.52 (360 trades). On nervous days with the hedging rule PF 2.27, t 3.1 (142 trades).
- **What is missing:** 200 trades on nervous days. On all days it has enough, but t 2.7 is below the desk's 3.
- **Main way it fails:** few trades, and 2023-24 was weak. The same rule loses on the Nasdaq, S&P, gold, crude, silver and currencies.

### 4.2 Follow a big economic surprise (MNQ, MES), grade B
- **Rule:** surprise = actual number minus the median forecast, divided by the sd of that release's earlier surprises (at least 24). Trade only if it is 1 or more. Good news for stocks = buy, bad = sell, with the sign learned from past first-minute moves. Enter one minute after the release (08:31 or 10:01), leave 29 minutes after it.
- **Releases:** CPI, retail sales, JOLTS, ISM manufacturing, University of Michigan, factory orders, GDP. Leave out the jobs report, PCE and ISM services.
- **Stop:** the source has none. My suggestion, untested: 1.5 x the size of the release minute, at least 0.25%.
- **Trades:** about 20 a year. **Data:** prices plus a forecast history, which we do not have. One study used a free calendar called London Strategic Edge. [R] https://github.com/unaifmm/information-diffusion-nasdaq-sp500
- **Why:** it takes time to work out what a number means, and few orders stand in the market right after it.
- **Evidence:** public trade logs for 2019-26 with costs. Surprises of 1 or more: NQ 157 trades, +8.0 bp, PF 1.93, ES 169 trades, PF 2.00. All surprises: PF 1.22. [R for the logs, O for the cut at 1] https://github.com/rezazamani2329/BlackRock-Project-State-Dependent-Intraday-Response-of-S-P-500-Futures-to-Macroeconomic-Surprises
- **Main way it fails:** without 2022 the NQ profit factor drops to 1.46. Following the release minute without forecasts does not work (section 5).

### 4.3 Buy just before CPI (MNQ, also MYM and M2K), grade B-
- **Rule:** buy at 08:25 on CPI day. Stop 0.10% below, target 0.40% above, out at 08:44 at the latest. News trading is allowed on Flex. [S] [Lucid page](https://support.lucidtrading.com/en/articles/11404728-other-trading-activities)
- **Trades:** one a month. **Data:** a news calendar and prices.
- **Why:** traders pay to be protected before the number. When the fear goes, the price jumps up more often than down.
- **Evidence:** on 1-second bars +$331 per full NQ contract and event, 116 events. The author sells testing services. [R] https://github.com/mulhamfetna/trading-strategy-finder Scout: 94 events, +6.6 bp, PF 2.01, t 2.8, but 0.54 in 2019-20. The same trade does nothing for the jobs report, producer prices or the Fed, and it loses on retail sales. [O]
- **Main way it fails:** about half the trades are stopped within a second of the release. A real stop can fill much worse than 0.10%.

### 4.4 Buy the evening before the Fed decision (MNQ, MES), grade A for the old effect, B today
- **Rule:** buy at 18:01 the evening before, sell at 13:54, before the 14:00 decision. **Trades:** 8 a year.
- **Why:** a reward for holding risk into an uncertain event.
- **Evidence:** Scout 2019-26, 62 meetings on MNQ: +28 bp, t 2.2. The night part (until 09:29) made +26 bp, t 2.8. The day part made nothing. 2025-26 lost. For the S&P fund the effect was +53 bp per meeting in 2006-11 and +9 to +16 since. [R] https://github.com/8W9aG/open-familyoffice One paper says it was gone after 2015 [S] https://pmc.ncbi.nlm.nih.gov/articles/PMC7525326/ , another site finds it alive to 2024 [S] https://www.quantseeker.com/p/trading-the-fed-the-pre-fomc-drift
- **Main way it fails:** Lucid's pages disagree about holding through the night (section 9). Ask first.

### 4.5 Buy the evening before the ISM report (MNQ), grade B-
- **Rule:** buy at 18:01 the evening before the ISM manufacturing report (first business day of the month), sell at 09:54.
- **Why:** the same reward as before the Fed.
- **Evidence:** the published study found +9 bp before ISM and +10 bp before the jobs report. [S] https://www.nber.org/papers/w25817 Scout 2019-26: ISM +16 bp on MNQ, t 1.8, +8 bp on the S&P, t 1.2. Nothing before CPI, producer prices, retail sales or the jobs report.
- **Main way it fails:** a monthly trade with t 1.8 can easily be luck.

## 5. Dead: every idea, one reason, the source

One usual setting per idea, never tuned, 2015 to November 2026, all costs included. R numbers are for the Nasdaq unless the row says otherwise. Payout chances are for three evaluations within six months, with our full edge. "The others" are the S&P, Russell and Dow. The exact code of most desk rules is in `desk/candidates.py`. If a new idea fails, add one row here.

### Breakouts

| Idea | Why it is dead | Source |
|---|---|---|
| Opening range on the indices: first break of the first 5, 15, 30 or 60 minutes, stop at the other end | The best of four versions reaches t 2.5, and on the others there is next to nothing (-0.01 to +0.04R) | [D]. 0 of 24 versions [R] https://github.com/dylbryant28/futures-strategy-research , 0 of 225 on nine futures [S] https://papers.ssrn.com/sol3/papers.cfm?abstract_id=7428398 , failed on new data [S] https://www.quantconnect.com/forum/discussion/21814/opening-range-breakout-on-nasdaq-100-futures-pre-registered-replicated-with-real-orders-failed-out-of-sample |
| Opening range on crude, gold, silver, euro, yen | No plain version makes money worth having. Crude lost in all 21 settings (PF 0.69 to 0.99). Gold with heavy opening volume worked only since 2024 | [D], [O]. Gold [S] https://ripbacktest.com/posts/gold-opening-range-breakout/ . One study liked crude in 2017-21 [R] https://github.com/gallicchiod/retail-futures-edge-study |
| Opening range on Fridays only (30 minutes) | PF 1.26, but the best of five weekdays is easily luck: t 2.1, a loss in 2019-20, nothing on other markets | [O]. Found by [S] https://papers.ssrn.com/sol3/papers.cfm?abstract_id=7589980 , rejected by [R] https://github.com/jonakote/tradex because the result flips when the entry is confirmed a few minutes later |
| First five-minute candle: at 09:35 go with it, stop at its other end, target ten times the risk | +0.11R with t 2.5. It adds more risk than profit: with it the chance of a payout within six months falls from 71 to 49 of 100 | [D]. Breaks even at 2.2 cents of slippage on the QQQ fund [R] https://github.com/giovannibrusco/qqq-opening-bias-5min |
| First hour: two 5-minute closes beyond the 09:30-10:29 range, target half the range | +0.05R with t 1.9, below zero on the others, no real gain in the payout odds | [D]. The author got +0.19R twice [R] https://github.com/stefandevelops/nq-prop-trading |
| Break of the overnight high or low before 12:00 | +0.10R with t 2.8, nothing on the others. With it the chance of a payout falls from 71 to 50 of 100 | [D]. No outside test found |
| Break of yesterday's high or low | +0.05R with t 1.4, below zero on the others | [D]. 0 of 8 versions at dylbryant28 [R] |
| Break after an inside day | +0.01R, and -0.15 to -0.24R on the others | [D] |
| Morning breakout only after the narrowest day of seven | It is our own starter on two days a month, so it adds nothing. On the Russell and the Dow it loses | [D]. A similar rule lost in the 7,394-trial study [R] |
| New high or low of the day after 15:00 | Made money until 2023, has lost 0.33R a trade since 2024 | [D] |
| London break of the Asian range | Zero, and below zero on the others | [D]. In a seller's own test 13 of 18 versions lost [S] https://www.backtestingmax.com/backtests/london-breakout |
| Squeeze: Bollinger bands inside the Keltner channel, 15 minutes | -0.03R | [D]. Keltner channel 0 of 8 at dylbryant28 [R] |

### Going with the move

| Idea | Why it is dead | Source |
|---|---|---|
| The first half hour predicts the last one | -0.02R, and clearly negative on the others (t -3.3 to -4.6) | [D]. Old study [S] https://econpapers.repec.org/RePEc:eee:jfinec:v:129:y:2018:i:2:p:394-414 . 0 of 24 at dylbryant28 [R], negative on 7 instruments [R] https://github.com/talalmalikllc-debug/market-anomaly-replications , on the S&P since 2022 [S] https://ohlcv.io/posts/backtesting-pitfalls/04-bar-resolution/ |
| Last half hour after a wild day (move above 2 sd): follow it | One trade a month with t 1.5, and the Russell loses | [O]. 1 of 12 versions at dylbryant28 [R]. Close to passing in [R] https://arxiv.org/abs/2609.14859 . How the effect works [R] https://arxiv.org/abs/2608.03703 |
| Join a trend day at 14:00 | +0.04R with t 1.1, a loss since 2024 | [D]. A similar rule 0 of 8 at dylbryant28 [R] |
| Follow the move from 08:30 to 09:29 | +0.07R with t 0.6, a loss on the S&P and Russell | [D] |
| Follow a big gap | +0.02R with t 0.4 | [D]. 2 of 8 versions at dylbryant28 [R] |
| Follow the news minute without knowing the forecast | 08:30: zero. 10:00: +0.12R, but only 120 trades, t 1.2, and nothing on the S&P | [D]. With forecasts it is in reserve (4.2) |
| Moving averages and channels (EMA 9/21 on 5 minutes, Donchian, Keltner) | +0.01R with t 0.4 | [D]. 0 of 32 versions at dylbryant28 [R] |
| Trend following that is flat every evening, 11 markets | Sharpe -0.95 after costs | [O]. Even the normal version, held for months, has become much weaker in the last ten years [R] https://arxiv.org/abs/2611.15646 |

### Betting on a return

| Idea | Why it is dead | Source |
|---|---|---|
| Fade a small gap | +0.03R with t 1.2, zero or less on the others | [D]. A 0.3% gap fade on the S&P lost $28,658 in 1,877 trades [S] https://thinridge.io/s/overnight-gap-es |
| Failed gap ("Oops", Larry Williams) | +0.12R with t 1.5, a loss since 2024 | [D] |
| Fade price 2 sd away from VWAP | Loses on all four indices (PF 0.80 or less) | [D]. 0 of 24 versions at dylbryant28 [R] |
| 80% value-area rule | -0.07R, zero or less on the others | [D]. -0.10R in a similar test [R] https://github.com/stefandevelops/nq-prop-trading |
| RSI 30/70 fade on the Nasdaq, S&P or Dow (30 minutes) | -0.04R with t -2.1, about zero on the other two | [D]. Only the Russell version is in reserve (4.1) |
| TikTok's "80% winners" on the Nasdaq: buy when RSI(14) on 5 minutes falls under 30, sell when it is back over 50. The video names no stop, so we used 0.5% | It wins 51 of 100 trades, 59 without a stop, and the losses are bigger than the wins: -0.05R with t -2.6, PF 0.88, a loss on all four indices. Next to our plan it cuts the chance of a payout from 71 to 47 of 100 | [D], 2,174 trades |
| TikTok's "HOD/LOD indicator": zones where the day's high and low "are likely to form", fixed at the daily open, traded as support and resistance. The formula is hidden, so we used the usual one: open plus / minus the average distance to the high / low of the last 14 days | Only 8.5% of the highs and lows form in the zone, 59% never reach it. After the touch it is a coin toss whether price comes back or goes on (50 of 100), also at every other distance from 0.4 to 1.6 times the average, so another formula for the distance would not help. As a trade -0.01R with t -0.5, a loss on all four indices, best of 36 versions t 1.1. It bets against our noise band: with it the chance of a payout falls from 71 to 37 of 100 | [D]. |
| A paid options-data service on TikTok: a big option strike (GEX) plus the edge of the overnight value area; price pushes through, buyers are trapped (delta), sell when it falls back | The edge of the overnight area is a coin toss: 50 of 100 first touches come back first. The failed push loses on all four indices (-0.03 to -0.11R, 8,243 trades). With really trapped traders it gets worse, not better: Bitcoin and Ether -0.13R before costs, 0.00R without them. Both videos explain a crash day afterwards. Not tested: live option flow and the exact strikes of each day, there is no free history | [O]. |
| Buying dips on daily charts: RSI(2), three down days, weak close, VIX jump, Bollinger bands, pivots | Ten desk versions on the Nasdaq, the best has t 1.6. Ten on the S&P, the best has 1.9 | [D] for the first four, 0 of 40 versions for RSI(2), bands, pivots and the day after a big move at dylbryant28 [R] |
| Fade a big overnight move on the Russell (above 1.5 sd) | PF 1.34 with t 1.6: the Russell fade again, only weaker | [O]. Paper [S] https://www.cxoadvisory.com/technical-trading/overnightintraday-return-reversal-trading/ . Seen but not tradable [R] https://github.com/talalmalikllc-debug/market-anomaly-replications |
| Fade a move bigger than the VIX expects | PF 0.75, S&P 0.83. Only the Russell works, which is the Russell fade again | [O]. Idea from [S] https://papers.ssrn.com/sol3/papers.cfm?abstract_id=7364204 |

### Night, calendar, big flows

| Idea | Why it is dead | Source |
|---|---|---|
| Holding the Nasdaq or gold overnight (18:01 to 07:59) | Nasdaq +0.02R with t 1.8. Gold looked good only because of a data error (t 0.9 on clean prices) | [D], [O]. The gold fund 2004-26 fails too [R] https://github.com/8W9aG/open-familyoffice |
| Buying at 02:00 (the "overnight drift") | Zero, and below zero on the others. Its discoverers say it has been gone since 2021 | [D], [S] https://libertystreeteconomics.newyorkfed.org/2026/07/the-disappearing-overnight-drift/ |
| Turn of the month: buy at 09:30, sell at 16:00 on the last day and the first three | +0.04R with t 1.3, zero on the others, and its stop of about $680 is far too wide for this account | [D]. 0 of 4 markets at dylbryant28 [R] |
| Tuesday after a down Monday | t 1.5 at best, a loss in 2021-23, fewer than two trades a month | [O]. dylbryant28 finds it positive on four indices [R], but it would still be too rare to carry an account |
| The day before a holiday | t 0.9 at best, about eight trades a year | [O], [S] https://www.fractiz.com/patterns/pre-holiday/ . Positive on three of four indices at dylbryant28 [R], same problem |
| Pension-fund rebalancing: when stocks have outrun bonds, sell the next day | t 2.0, but simply betting against yesterday's move does almost as well, and all of the gain comes at night | [O]. The paper finds about 16 bp per normal-sized signal [S] https://www.nber.org/papers/w33554 |
| Bonds at the end of the month | Sharpe 0.78 until September 2024, -0.26 since | [R] https://github.com/Phianhcr123/Treasury-hunt |
| Treasury auctions | Nothing left after one tick of cost. Lucid has no treasury contracts anyway | [S] https://ohlcv.io/posts/treasury-auction-cycle/ . 0 of 10 at dylbryant28 [R] |
| Price pulled to big strikes on expiry Fridays | S&P PF 1.16 with a losing last block, Nasdaq 0.81 to 1.08 | [O], [S] https://flashalpha.com/articles/gamma-expiry-research-spy-qqq-expiry-impact-walls-delta-backtest |
| Big option strikes as turning points (S&P, multiples of 50) | Price comes back first after 48 of 100 touches, beside the strikes after 49 to 51. A coin toss | [O], 2015-26 |
| **GEX as a day filter**, the older project's best-rated rule: no noise band and breakout when yesterday's GEX is in the lowest quarter of 40 days | It was made on 2021-26 and looks good there (+$37 a trade against +$8). On 2015-20, which it had never seen, it is the other way round: it throws out the best days (+$36 against +$12), and the chance of a payout with three evaluations falls from 66 to 23 of 100. In 2021-26 it falls too, from 74 to 65. Positive or negative GEX makes no difference (t -0.2 and +0.1) | [O], daily GEX since 2011 from https://squeezemetrics.com/monitor/dix |

### Other markets

| Idea | Why it is dead | Source |
|---|---|---|
| Our two starters on other markets | Too little on the S&P (+0.06R with t 1.9, +0.03R with t 0.9), losses on the Russell, Dow, gold, silver, crude, euro and yen | [D]. The same at dylbryant28 [R]. S&P PF 1.08 [S] https://ripbacktest.com/posts/noise-area-breakout-nq/ |
| Crude on inventory day | Following the first 15 minutes: PF 1.11 at best, 0.79 since 2024. Fading them loses in every version | [O], [R] https://github.com/8W9aG/open-familyoffice |
| The S&P moves first, the Nasdaq follows | The gap closed in 2022 | [R] https://github.com/unaifmm/information-diffusion-nasdaq-sp500 |
| Currency fixes (London, Frankfurt, Tokyo) | Real in the study, eaten by costs | [S] https://onlinelibrary.wiley.com/doi/full/10.1111/jofi.13306 . Nothing left in 2021-26 [R] https://github.com/talalmalikllc-debug/market-anomaly-replications |
| Gold after a euro shock or after a fall in stocks | Euro: +2 bp before costs. Stocks: PF 0.90 to 1.10 with about one trade a month | [R] https://github.com/8W9aG/open-familyoffice , [O]. dylbryant28 disagrees on stocks: 5 of 6 versions positive [R] |

### Popular systems and big outside studies

| Idea | Why it is dead | Source |
|---|---|---|
| ICT "power of three" (AMD) on the Nasdaq | 484 signal days: it knows nothing about direction beyond the daily trend | [R] https://arxiv.org/abs/2610.35887 |
| Scalping | 0 of 4,800 settings earned a single payout in a five-month test. Over five years 150 of 6,000 did, the best one $11 on average | [R] https://github.com/Kaidendos/mnq-research-lab |
| 14 popular Nasdaq rule families, 2021-25 | None passed. Also none of eight rules for "wild opening" days (big first half hour, big gap, heavy volume) by the same author | [R] https://arxiv.org/abs/2605.04004 , [R] https://arxiv.org/abs/2605.11423 |
| Index pairs, gold's afternoon fix, round numbers, one-minute jumps, lunch breakouts, volume spikes, triple witching | 0 of 102 versions on real CME prices. We did not repeat them | [R] https://github.com/dylbryant28/futures-strategy-research |

The twelve order-flow setups are in `research/orderflow.md`. None of them beat the price alone. I also mapped every half hour of the day on 12 markets (8,578 tests, chosen on 2015-20). Four cells still paid their costs in both later periods. One of them became the early dip. [O]

## 6. The 7,394-trial study: what survived, what did not

Source: Dennis Gallicchio, closed in November 2026, extended in December. [R] https://github.com/gallicchiod/retail-futures-edge-study

- **Size:** 7,394 logged trials in 133 campaigns on Nasdaq, S&P, gold, bitcoin and more. Of 112 lines of research, 54 were tested, 40 could not be tested because the data were too few, 18 were out of reach.
- **Survived: WHEN a big move comes.** The model scored 0.89 on the Nasdaq in its 2024-25 exam (0.5 is a coin, 1.0 is perfect). But a simple rule with the hour of the day and recent volatility is almost as good.
- **Did not survive: WHICH WAY.** No rule for direction beat its costs. Direction was mostly right 48.5 to 52.5% of the time. A 30-minute Nasdaq trade needs 52.1% just to break even.
- **The final MNQ system lost $28,029** in 2020-23. Buying every time would have made $3,675.
- **Best simple day-trading rules, none good enough:** VWAP fade on the S&P (Sharpe 0.45), first five-minute candle and VWAP fade on the Nasdaq (0.43 each), 15-minute opening range on the Nasdaq (0.39), 30-minute opening range on crude with a volume filter (0.38).
- **How to square this with our two starters:** the study asks whether one rule beats luck after counting every rule ever tried. By that hard standard our starters are "likely", not "proven".
- **Lessons to copy:** check the entry price first (most early miracles were a look into the future). Count every try. Compare with always buying and with random entries. Work out beforehand whether you have enough data to see the effect.

## 7. How many prop traders get paid, and what the paid ones do

### Evaluations and payouts, and how sure the numbers are

| Who | Passed | Got a payout | Paid per 100 who start | How sure | Source |
|---|---|---|---|---|---|
| Topstep 2025 | 16.8% of evaluations, 51.8% of people | 33.3% of funded people | **17** | Good. The firm's own yearly numbers, quoted the same way by several sources. But only one firm | [R] https://arxiv.org/abs/2609.14859 , [S] https://propdatalab.com/prop-firm-pass-rates/ |
| Topstep 2024 | 12.4% of evaluations, 46.6% of people | 28.3% of funded people | **13** | Fair. Same kind of numbers, seen only in summaries | [S] https://traderssecondbrain.com/guides/topstep-statistics |
| Ten firms, 300,000 accounts (FPFX, 2024) | 14% of people | 45% of those | **7** | Fair. One data set that everybody copies, mostly currency firms. A review of six firms also found 7 | [R] https://arxiv.org/abs/2609.14859 , [S] https://traderssecondbrain.com/guides/prop-firm-statistics |
| MyFundedFutures | 20.0% of people | 39.2% or 28.6% of funded people | **6 to 8** | Weak. Two sources give different payout shares | [S] https://thepropjournalist.com/analysis/prop-firm-pass-rates/ , [R] Hall |
| Tradeify, August 2025 to July 2026 | 17.2% of evaluations, 40.3% of people | not published | unknown | Fair for passing, nothing on payouts | [S] The Prop Journalist, same page |
| Earn2Trade 2024 | 10.4% | not published | unknown | Fair | [R] Hall |
| Take Profit Trader | 36.2% now, 20.4% in 2023 | not published | unknown | Weak. The number nearly doubled and I found no reason | [S] The Prop Journalist, [R] Hall |
| FunderPro | 7.35% | not published | unknown | Weak. One number without details | [S] The Prop Journalist |
| **Lucid, evaluations** | not published | not published | **unknown** | Nobody outside Lucid knows | [S] The Prop Journalist |
| **Lucid, live accounts**, September 2026 | | 18% of live accounts | does not fit here | Fair. The firm's own statement, reported by news sites. It says nothing about evaluations | [S] https://fundedtruth.com/prop-firm-news/lucid-trading-admits-most-live-accounts-fail-fast-now-offers-a-cash-out-instead/ |

"Hall" is the arXiv paper in the first row. "Paid per 100 who start" for Topstep and MyFundedFutures is my arithmetic: people who passed x funded people who got paid.

- **The range is as sure as it gets today.** Hall collected every published number the author could find and says the share of people who ever get paid runs from single digits to the high teens. I found nothing higher. Two things can shift it: firms that publish are probably the better ones, which would make the truth lower. Some data may count buyers who never traded, which would make it higher for people who do (Hall).
- **What this says about our own table.** In our replay even pure luck passes 34 of 100 evaluations. Topstep's real customers passed 17 of 100 under Topstep's rules. Either most people bet too big and trade too often, or our replay is too friendly. We cannot tell which. So expect less than our table says, not more.
- **Lucid live accounts:** half are blown within one day. [S] https://proptraderedge.com/tips/lucid-says-nearly-half-of-live-accounts-are-blown-on-day-one-why/ So the payouts before the live stage are the real goal. A live account is a bonus.
- **Only 13 of 50 firms** publish any pass rate (The Prop Journalist). Numbers on seller sites such as "76% pass Lucid" come from 51 self-reports. Grade D. [S] https://www.proptraderz.com/prop-firms/lucid-trading/
- **An outside simulation of our exact product** (Lucid Flex 25K, two MNQ, noise band): 28% passed, after 33 days in the middle case. The worst year cost $2,760. [R] https://github.com/dylbryant28/futures-strategy-research

### What paid traders look like
- **FundedNext, February 2026 (the firm's own numbers):** 8,340 paid traders shared $15.19 million, about $1,800 each. An outside tracker saw about $13 million. The typical paid futures trader won 63% of trades with a profit factor of 1.66 and asked for the first payout 9 days after funding. [S] https://fundednext.com/blog/fundednext-payout-report-feb-2026
- **Why accounts die:** they hit a loss limit. One source blames loss limits for about 70 of 100 failures, a second one for 65 to 85. Breaking the consistency rule explains 10 to 15, running out of time 5 to 10. Missing the profit target is not a main cause anywhere. [R] https://arxiv.org/abs/2609.14859
- **Fewer trades, more payouts:** Hall simulated a funded trader without any edge. With one trade a day 35% got paid, with three 30%, with five 23%, with ten 12%, with twenty 4%.
- **A course seller's list, grade D:** 43% of paid traders trade one market, 60% hold winners at least twice as long as losers. No method is given. [S] https://www.trader-dale.com/11-crucial-steps-to-prop-firm-success-the-blueprint-for-consistent-profits-12th-feb-25/
- **Careful:** these lists only describe the winners. They do not say what the losers did, so they cannot prove what works.
- **Ours looks different:** 38% winners with bigger wins. That is fine for the maths, but you will sit through many small losses.

### Day traders in general (abstracts only)
- **Brazil:** of the people who day-traded index futures for more than 300 days, 97% lost money. 0.4% earned more than a bank teller. They did not get better with practice. [S] https://ideas.repec.org/p/fgv/eesptd/525.html
- **Taiwan, 1992-2006:** fewer than 1% of day traders made money year after year. [S] https://ideas.repec.org/a/eee/finmar/v18y2014icp1-24.html
- **India, 2024-25:** 91% of individual futures and options traders lost money. [S] https://www.business-standard.com/markets/news/net-losses-of-traders-in-fo-widens-in-fy25-sebi-study-125070701221_1.html
- **USA:** the most active households earned 11.4% a year when the market made 17.9%. [S] https://ideas.repec.org/a/bla/jfinan/v55y2000i2p773-806.html

## 8. Bet size: the maths behind "one micro"

I simulated the Lucid 25K rules: $1,250 target, trailing $1,000 line that stops at +$100, open losses count, best day at most 40% of profit. [O] "Swing" is the normal size of a day's result in dollars. "Strength" is the yearly Sharpe ratio: average daily profit divided by the swing, times 16.

| Strength of the method | Best swing if you want it in 42 trading days | Passed | Best swing if you take a year | Passed |
|---|---|---|---|---|
| 0 (pure luck) | $250 | 26% | $100 | 30% |
| 1 | $200 | 38% | $75 | 57% |
| 2 | $200 | 51% | $75 | 84% |
| 3 | $200 | 65% | $75 | 96% |

- **One micro of our plan swings about $274 a day** and makes $26, a strength of 1.5. With half of the edge it is about 0.7. One micro is already a bit more than ideal. Two micros would be far too much.
- **The deadline is expensive.** The same method passes 51% in two months and 84% in a year. Lucid sets no time limit on the evaluation. Our own hurry does.
- **Luck passes 26 to 30% here and 34% in the plan.** My model uses smooth random days. The plan takes the edge out of our real trades, with many small losses and a few big wins. Use the plan's number. The textbook formula room / (room + target) = 1,000 / 2,250 says 44%, but the trailing line eats part of it. Hall finds that it takes 14 to 17 points. [R] https://arxiv.org/abs/2609.14859
- **Bold or careful?** If the game is against you, a few big bets are best. If it is in your favour, many small ones are. [S] http://users.stat.umn.edu/~sudde001/personal_page/Goals.pdf So a pass with huge bets proves nothing about skill.
- **Betting a share of the distance to the floor** is the classic answer to a drawdown limit. [S] https://onlinelibrary.wiley.com/doi/abs/10.1111/j.1467-9965.1993.tb00044.x Kaidendos found that it turns blown accounts into stuck ones. So count payouts, not survivors. [R] https://github.com/Kaidendos/mnq-research-lab
- **Do not speed up.** In Hall's model an account with twenty trades a day in both stages gets paid 1% of the time. Twenty in the evaluation and one a day when funded: 9%. One a day in both stages: about 8% (my arithmetic). So at our pace, about one trade a day, there is nothing to gain from more trades.
- **The 40% rule costs little.** At one trade a day it costs nothing in Hall's model. In the desk's test the 50% version of the account changes the odds by about one point. Only 5 days in 100 make more than $500, and the daily profit cap in the plan takes care of them.
- **My model is friendly:** no crashes, no surprise days. Real odds are lower.

## 9. What this changes, and where our numbers differ

**Beliefs that changed**
1. "Everything that bets on a return is dead" is true for the Nasdaq and S&P. It is not true for the Russell, or for nervous markets. On nervous days the hourly RSI fade had a better profit factor than on calm days on all four indices. [O]
2. "The noise band needs the VIX filter" is wrong for passing accounts. No filter gives the same odds.
3. "Trading the night always hurts" was based on ten add-ons that were breakouts and all-night longs. The early dip was different, but it is off now.
4. "80% paid within two months" is out of reach. With half of our edge it is 11 to 13 of 100, with all of it 18 to 21.
5. Our own starters are not as clean as our rules for new ideas. Tested like any other idea, the noise band has t 4.7 and the breakout t 4.2, every three-year block is positive, both beat 20 coin flippers, and both made money lately (last 124 and last 60 trades). But both are positive in only two of four index markets, where the desk asks for three. No other idea died from that test alone. [O, with the desk's code]
6. Agreed by outside sources: the noise band is a Nasdaq thing, the last half hour and the overnight drift are dead, most of the 100 classics are dead.

**Open question for Lucid:** one page allows trading from 18:00 to 16:45 ([S] [hours](https://support.lucidtrading.com/en/articles/11404729-allowed-trading-times)), another says overnight holding is not permitted on sim accounts ([S] [FAQ](https://lucidtrading.com/general-faq/)). Get a written answer before any trade in sections 4.4 or 4.5. The early dip opens and closes in the same morning.

**Where desk and Scout differ**

| | Desk | Scout | Why |
|---|---|---|---|
| Noise band, no filter | +0.17R, t 4.7 | +0.145R, t 3.9 | Desk charges costs at today's price level. I charge one point per trade in every year, which is heavy when the Nasdaq stood at 4,500 |
| Early dip | +0.18R, t 5.4, PF 1.49 | +2.2 bp, t 3.6, PF 1.37 | Same reason |
| Early dip since April 2026 | -3.6 bp | -5.1 bp | Separate code and stops, same message |
| Russell fade on nervous days | +0.24R, 170 trades | PF 2.27, 142 trades | I drop trades that would break the hedging rule |
| Early dip in the account test | 2 months: 34% instead of 21%, with two micros | 3 months: 48% instead of 41%, with one micro | Different size, same direction |
| Pure luck passes one evaluation | 34% | 26 to 30% | Real trade shapes against smooth random days (section 8) |

Where a profit differs, plan with the lower number. For luck, the higher number is the careful one.

## 10. Data notes and limits

- **The long MNQ, ES and MGC files are not CME data.** Before 20 October 2026 the minutes are Dukascopy prices for the Nasdaq-100, S&P 500 and gold, with each day shifted to the futures level. The source says so itself. [R] https://github.com/lanml05/mnq-replay (index.html, line 560)
- **Inside a day they are fine.** Against real CME bars (20 January to 15 April 2026) the open-to-close move matches with a correlation of 0.9999. [O]
- **The daily shift leaks the day's result** across the 17:00-18:00 break. It made gold rules look good. The desk now uses the raw US100 file for all final numbers, and the core results did not change.
- **Volume is the broker's, not the CME's.** Volume, VWAP and delta rules on these files say nothing sure about CME order flow.
- **Missing evenings.** From April 2015 to March 2018 the index files start at 02:00 instead of 18:00, so the overnight rules test a shorter night in those years. From April 2024 to September 2025 many Nasdaq evenings start 4 to 8 minutes late. [O]
- **Free source** for 1-minute history of indices, gold, silver, crude and currencies: https://github.com/tradesensedev/dukascopy-data. It states no licence, so do not republish the files.
- **How many tries:** about 900 logged rule tests, plus the map of 8,578. With that many looks, trust a result only if it has t above 3, held up in later years, and works with neighbouring settings.
- **What I could not do:** open ordinary websites (all [S] items), test on real CME history before 2026, or test real fills around news.
