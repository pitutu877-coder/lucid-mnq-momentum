# Order flow: what it is, how to learn it free, exact rules to test, and what the evidence says

Status 2026-12-23: all six sections written. Author: Flow (order-flow research). Past results and research, not financial advice.

**New to this?** Read the short answer, section 1 and section 6. Then follow the 4-week plan in section 2.5. Sections 3 to 5 are for looking things up.

## The short answer

1. **Order flow is real and worth understanding. It is not a crystal ball.** It explains very well why price moved just now. It says almost nothing about the next 5 to 60 minutes.
2. **We tested twelve order-flow signals on Bitcoin and nine of them also on Ether, 2020 to 2026, where the real buy and sell volume is free.** None passed. "Trapped traders" even did worse when order flow confirmed it. We sent nine of the rules through a Lucid simulation, and eight did no better than luck. So do not trade your evaluation on order-flow signals. (Section 4)
3. **One rule held up on Nasdaq, and it does not need order flow:** price breaks the first hour's range and *stays* outside it (rule 8). It is small (about +0.06R per trade after costs, less than your noise band or volatility breakout), and it did not pay on the S&P, gold or oil. Adding order flow did not improve it.
4. **You can learn all of this for $0.** The path is in section 2. Do not buy a course, a footprint tool or data now.
5. **Bitcoin is not Nasdaq.** Two small tests on 64 days of real MNQ order flow found no edge. A full test over a year is still missing. It can be done for $0 with NinjaTrader. After that, Databento's free $125 buys about one more year of NQ trades. (Section 5)
6. **Parts of it help you even without an edge:** seeing what kind of day it is, not entering late, knowing where stops sit, staying out of news minutes. We put numbers on each of them. (Section 6)

## How this was researched (read this first)

- **[R]** = I opened and read it: GitHub repositories, papers from arXiv, and the transcripts of five YouTube videos stored in a public repository.
- **[S]** = I could **not** open it. I only saw a search engine's extract. That is every ordinary website in this file: all teachers' pages, NinjaTrader, Databento, Lucid, TradingView, forums, and papers that are not on arXiv. Check an [S] number before you rely on it.
- **Links:** I checked that each one was in the search results on 22 or 23 December 2026, or in a public file that I read (videos 4, 12 and 13, and the papers and repositories). If it is marked [S], I could not check what is on the page today.
- **[O]** = counted by us on our own data.
- I did not watch any video.
- **About our long Nasdaq and S&P files:** until October 2026 they hold a broker's index prices moved to the futures level, not CME data (Scout found this, see `strategies.md`). Inside one day the prices match the real futures almost perfectly. The volume does not count. So on Nasdaq we could test price rules, but no order flow. Real buy and sell volume we only had for Bitcoin and Ether.

**Words for the numbers**
- **R** = the money you risk on one trade. Lose at the stop = -1R. Win twice your risk = +2R. "+0.08R per trade" means: risk $100, make $8 on average.
- **bp** (basis point) = one hundredth of a percent. At NQ 28,000 that is 2.8 points.
- **Cost of one MNQ round trip** = about $2, or 1 NQ point, or 0.4 bp (commission plus one tick of slippage each way).
- **PF** (profit factor) = money won divided by money lost. Below 1.0 you lose.
- **t or z** = how sure we are that a result is not luck. Below 2 = could easily be luck. We asked for 2.8, because we tested many rules at once and one of them always looks good by chance.

---

## 1. Order flow in 10 minutes

### 1.1 Two kinds of orders

- A **limit order** waits. "I buy at 25,000.00, not higher." All waiting orders together are the **order book**.
- A **market order** is in a hurry. "I buy now, at whatever price is offered."
- Every trade is one hurried order meeting one waiting order. So there is **always exactly one buyer for every seller**. "More buyers than sellers" is never true.
- What can differ is **who was in a hurry**. That is all order flow is: how much was bought in a hurry, how much was sold in a hurry, and at which price.

### 1.2 How price moves

A tiny order book:

| Price | Waiting to buy | Waiting to sell |
|---|---|---|
| 25,000.75 | | 12 |
| 25,000.50 | | 8 |
| 25,000.25 | | 5 |
| 25,000.00 | 6 | |
| 24,999.75 | 9 | |

- Somebody buys 5 contracts at market. He takes all 5 at 25,000.25. The next seller is at 25,000.50. **Price went up one tick, because the waiting sellers at one price ran out.**
- Now imagine that new sellers keep refilling 25,000.25. Fifty contracts are bought in a hurry and price does not move. That is **absorption**.
- So price depends on two things: how hard people push, and how much is standing in the way. Order-flow tools show the push well. They show the wall badly, because waiting orders can be pulled at any moment.

### 1.3 The words you will hear

"What we found" is explained in section 4.

| Word | What it is | What teachers say it tells you | What we found |
|---|---|---|---|
| **Delta** | Hurried buys minus hurried sells in one bar | Who is in control | True for the bar itself. Useless for the next bar |
| **CVD** (cumulative delta) | Delta added up since the open | A new price low without a new CVD low = turn coming | No edge |
| **Footprint** | A candle opened up: buys and sells at every price inside it | The "x-ray" of the bar | Good for understanding. Three footprint signals tested, no edge |
| **Imbalance** | At one price, buys are 3 times the sells one price lower (or the reverse) | Aggression | Mostly the mark of a big candle |
| **Stacked imbalance** | 3 or more of those on top of each other | Strong hands, price will hold there | No better than any other big candle. Buying the retest did worse |
| **Absorption** | A lot of selling, but price stops falling | A big buyer is there, price will turn | No edge |
| **Exhaustion** | The push gets weaker and weaker at the extreme | The move is over | No edge |
| **Trapped traders** (failed auction, sweep) | Price breaks a level, people jump in, price comes back | Their stops will push price the other way | Lost money on both coins, and did worse when delta confirmed it |
| **Big prints** | Single very large trades | "Smart money" | Not tested by us. Weak or zero elsewhere |
| **DOM, heatmap** | The live order book | Where the walls are | Your own wall test is still collecting data |
| **Volume profile** | Volume per price instead of per time | See the next three rows | |
| - POC | The busiest price of the day | A magnet | No edge as an entry level |
| - VAH, VAL | Top and bottom of the zone with 70% of the volume | Fair price is inside | The "80% rule" does not reach 80% |
| - HVN, LVN | High and low volume prices | Price slows at an HVN and jumps through an LVN | Fading a touch of either had no edge in our data. LVN entries lost elsewhere |
| **VWAP** | Average price of the day, weighted by volume | Above = buyers in control | Handy as a map. As an entry level it had no edge in our data and lost money elsewhere |
| **OFI** (order-flow imbalance) | Delta plus the changes in the waiting orders | The scientists' version of delta | Best explanation of the present moment. Dead within seconds to minutes |
| **VPIN** | How one-sided the volume has been lately | Danger, a big move may come | Disputed. At best it warns of movement, not of direction |

### 1.4 How to read one footprint bar

Left = sold in a hurry. Right = bought in a hurry.

```
  price       sold | bought
25,010.00       12 |   4
25,009.75       30 |  41
25,009.50       22 |  95
25,009.25       18 |  88
25,009.00       64 |  52
```

1. **Add up.** Bought 280, sold 146. Volume 426. Delta = 280 - 146 = **+134**. Buyers were in more of a hurry.
2. **How one-sided is that?** 134 / 426 = 31%. On Bitcoin only 1 five-minute bar in 10 is that one-sided [O].
3. **Imbalance: compare diagonally.** Buyers lift the price above, sellers hit the price below. So compare the buys at one price with the sells one row *lower*. 95 against 18 is more than 3 to 1: imbalance. 88 against 64 is not. 41 against 22 is not. So one imbalance, and no stack.
4. **The top row.** Only 4 bought at the high. Teachers call that exhaustion.
5. **Now the honest question:** the bar already went up. Does any of this tell you what the *next* bar does? See 1.5.

### 1.5 The one idea that matters most: "explains" is not "predicts"

We measured it with real buy and sell volume, New York hours, 2020 to 2026 [O]:

| 5-minute bars | Bitcoin | Ether |
|---|---|---|
| Share of the **same** bar's move that delta explains | 59% | 57% |
| Share of the **next** bar's move that delta explains | 0.1% | 0.1% |
| After the 10% most one-sided bars, the next bar goes the same way | 47% of the time | 47% of the time |

The picture is the same with 15- and 30-minute bars.

This is the trap in almost every order-flow video. The teacher scrolls back to a big move, opens the footprint, and there is the big delta. Of course there is. It is the same event seen twice. The question that pays you is a different one: **when you see that delta live, what happens afterwards?**

Delta does not even have to agree with price. Over a whole New York session the two point in different directions about 1 day in 4 [O]. On 2 November 2026 more Bitcoin was bought in a hurry than sold, and it still fell 1.9%. That happens when waiting sellers keep refilling, or waiting buyers step back. You do not see either of them in the delta. And the next session goes up just as often after a day of buying (49%) as after a day of selling (51%) [O].

Why does it not predict? Researchers have a good answer. Big players split large orders into many small ones, so hurried buying tends to be followed by more hurried buying. Everyone can see that, so the market prepares for it. Expected buys then move price only a little, and a surprise sell moves it more. What everybody can already see is already in the price ([Lillo and Farmer](https://arxiv.org/abs/cond-mat/0311053), [Bouchaud, Farmer and Lillo](https://arxiv.org/abs/0809.0822)) [R].

### 1.6 What order flow cannot show you

- **Who it is.** The data has no names. "Institutions are buying here" is a guess.
- **Why they trade.** A fund that sells NQ to protect a pile of shares looks exactly like a fund that thinks NQ will fall.
- **What is hidden.** Orders can be hidden, refilled, or cancelled in the last moment.
- **What comes next.** News, and everybody else who looks at the same screen.

---

## 2. The free learning path

**How to use this list**
- **[R]** = I read the whole text (for videos: the transcript). **Everything without [R] I could not open.** I only know from the search engine that the page exists and what it is about. Times are my estimates.
- **Look at the last column first.** Almost everybody who teaches order flow for free sells something: software, a course, a membership or evaluations. That does not make them liars. It does mean that none of them has a reason to show you a losing test.
- You do not need all of it. The 4-week plan in 2.5 tells you what to open and when.

### 2.1 Start here: how a trade happens

| # | What and where | Who | What you learn | Time | What they sell |
|---|---|---|---|---|---|
| 1 | [CME education hub](https://www.cmegroup.com/education) and the [trading simulator course](https://www.cmegroup.com/education/courses/using-the-trading-simulator.html) | CME Group, the exchange where MNQ trades | Order types, the price ladder, contract sizes. Free practice account with $100,000 of play money, prices 10 minutes late | 2 h | Nothing directly. They earn a fee on every contract you trade |
| 2 | [Ten free order-flow lessons](https://www.jigsawtrading.com/free-order-flow-analysis-lessons/) | Jigsaw Trading (Peter Davies) | Bids, offers, market and limit orders, the ladder, the tape, delta charts, hidden (iceberg) orders. The best ordered free course I found | 3-4 h | Jigsaw software and courses |
| 3 | [Introduction to Order Flow, PDF](https://jigsawtrading.com/wp-content/uploads/2014/02/IntroductionToOrderFlow.pdf) | Jigsaw Trading | The same ideas on paper. Good for reading twice | 45 min | Same |
| 4 | [Video: order flow from scratch](https://www.youtube.com/watch?v=Pz8f0wWW12M) [R, transcript] | Team behind the DeepCharts software | Footprint, big prints, volume profile, low-volume prices, failed auctions, on NQ. Says "high win rate" and never gives a number | about 40 min | DeepCharts, courses |
| 5 | [Market profile](https://en.wikipedia.org/wiki/Market_profile) | Wikipedia | Where POC and value area come from | 15 min | Nothing |

### 2.2 The tools: read a footprint and a profile

| # | What and where | Who | What you learn | Time | What they sell |
|---|---|---|---|---|---|
| 6 | [Volumetric bars, help page](https://ninjatrader.com/support/helpguides/nt8/order_flow_volumetric_bars.htm) | NinjaTrader | Exact definitions of delta and imbalance in the platform you already use. Its default imbalance ratio is 1.5, not 3 | 20 min | Platform, brokerage, order-flow add-on |
| 7 | [How to find and trade imbalance](https://atas.net/atas-possibilities/cluster-charts-footprint/how-to-find-and-trade-imbalance/) | ATAS | Diagonal imbalance, step by step, with pictures | 20 min | ATAS platform |
| 8 | [Bookmap course, 4 parts](https://bookmap.com/education/) (free login) | Bookmap | The live order book, absorption against exhaustion, volume profile | 2 h | Bookmap platform |
| 9 | [Scalping with order flow](https://nexusfi.com/a/strategies/scalping-futures-order-flow) and [delta divergence](https://nexusfi.com/a/market-structure/delta-divergence-futures-trading) | NexusFi, a large futures forum | Written rules for the usual setups. Clearer than most videos | 40 min | Paid membership |
| 10 | [Webinar: key parts of a volume profile](https://convergenttrading.com/key-vp-components/) (2021) | FuturesTrader71, Convergent Trading | How a careful discretionary trader uses the profile to plan a day | 1 h | Paid membership |
| 11 | Videos: [absorption](https://www.youtube.com/watch?v=SvgBq6FEUMU), [absorption in the footprint](https://www.youtube.com/watch?v=uaeV2-DcJc8), [the price ladder](https://www.youtube.com/watch?v=KuickgU9kYw) | Axia Futures, a London trading firm | What professionals look at on the ladder | 1 h | Courses |
| 12 | [Video: simplest order-flow model (IVB)](https://www.youtube.com/watch?v=cUTsoU-15Tc) [R, transcript] | Fabio Valentini, DeepCharts | The 30-minute opening range as an order-flow plan. This is our rule 7. Claims that the first target is reached 65-70% of the time | about 27 min | DeepCharts (he is a [co-founder](https://www.chartacademy.com/instructors/fabio-valentini)), courses |
| 13 | [Video: two simple delta trades](https://www.youtube.com/watch?v=YEuEKi6v0pQ) [R, transcript] | Carmine Rosato | A replay of two winning trades. Watch it as an exercise: he shows two winners and no losers | about 20 min | Courses |
| 14 | [Free masterclass, 5 lessons](https://www.chartacademy.com/masterclass/complete-order-flow-trading-system) (free login) | Fabio Valentini at Chart Academy | His whole method in order: balance, profile, CVD, footprint | about 1.4 h | The site is [paid by sponsors](https://www.chartacademy.com/manifesto): prop firms, brokers and tool makers who want to reach you |

### 2.3 The honest numbers: read this before you believe 2.1 and 2.2

| # | What and where | Who | What you learn | Time | What they sell |
|---|---|---|---|---|---|
| 15 | [Cumulative delta](https://tradeify.co/education/cumulative-delta), [order-flow analysis](https://tradeify.co/education/order-flow-analysis), [volume profile](https://tradeify.co/education/volume-profile) | Tradeify | A rare teacher who *counts*. Calls delta "a weak forecast" | 45 min | Prop-firm evaluations, so a competitor of Lucid |
| 16 | [NQ order-flow study](https://github.com/sharifndlovu123/trading-ict) [R] | One independent trader | 94 million NQ trades of 2024. A nice pattern in the first half of the year vanished in the second | 30 min | Nothing that I saw |
| 17 | [NQ prop-trading playbook](https://github.com/stefandevelops/nq-prop-trading) [R] | One independent trader | The famous teachers' rules, coded and tested with costs, losers shown. The best single free document I found | 1 h | Nothing that I saw |
| 18 | [Retail futures edge study](https://github.com/gallicchiod/retail-futures-edge-study) [R] | One independent trader | Why following big trades does not pay for small traders | 30 min | Nothing that I saw |
| 19 | [Paper: bounce or break at price extremes](https://arxiv.org/abs/2009.09993) [R] | Sokolovsky and Arnaboldi | Read the first version and the last version. The first reports a fantastic result. The last, tested properly, takes it back. Best lesson about backtests I know | 30 min | Nothing |
| 20 | [Paper: the price impact of order book events](https://arxiv.org/abs/1011.6402) [R] | Cont, Kukanov, Stoikov | Order flow explains the present moment. Read the introduction and the end, skip the maths | 30 min | Nothing |
| 21 | [Day trading for a living?](https://ssrn.com/abstract=3423101) [S] | Chague, De-Losso, Giovannetti | What happened to everybody who started day trading index futures in Brazil from 2013 to 2015 | 20 min | Nothing |

### 2.4 Practice without paying

| # | What and where | What you get | Limits |
|---|---|---|---|
| 22 | [ATAS "Start"](https://atas.net/pricing/) | Live **crypto** footprints for free [S] | Futures 15 minutes late |
| 23 | [Bookmap "Digital"](https://bookmap.com/packages) | Live crypto order book for free [S] | Futures delayed |
| 24 | NinjaTrader with Market Replay | Real MNQ days, replayed at your speed | One day per download, about the last 90 days ([source](https://support.ninjatrader.com/s/article/How-Can-I-Learn-How-Long-NinjaTrader-s-Historical-Data-Goes-Back?language=en_US)) [S]. |
| 25 | [Binance public files](https://github.com/binance/binance-public-data/) | Free data: every minute of Bitcoin futures, with how much was bought in a hurry. You can work out delta yourself (day 13) | Crypto only. This is the data we tested on [O] |

**What not to pay for (yet):** courses, "mentorships", signal groups, indicator packs, a second data feed. I found no seller who shows a full list of trades with costs. One evaluation costs you about $53. A $500 course is nine evaluations.

**Watch out for fake tests.** One page calls itself a [backtest of Valentini's strategy](https://steptotrade.com/order-flow-trading-strategy-backtest-fabio-valentinas/). Its win rate and its 100 trades are "estimated", and it used volume spikes instead of order flow [S].

### 2.5 The 4-week plan, one hour a day, five days a week

Rule for all four weeks: **no order-flow trade with real money.** Keep trading only what is already tested.

**Every trading day, 5 minutes extra: the auction diary.** At 10:30 write down where MNQ opened (inside or outside yesterday's range) and the high and low of the first hour. At 16:00 write down whether price broke that range on one side, on both, or not at all. *You got it when* you can do it without looking anything up, and after 20 days you have about 15 one-sided days. That is the normal share (section 6.1).

**Week 1: how a trade happens**

| Day | Do this | You are done when you can... |
|---|---|---|
| 1 | Section 1 of this file, then Jigsaw lesson 1 | explain to a friend why there is a buyer for every seller |
| 2 | CME simulator course: order types and price ladder | place a limit, a market and a stop order in the simulator without looking it up |
| 3 | Jigsaw lessons 2 to 5 | say which order moves price and which one stops it |
| 4 | Jigsaw lessons 6 to 10 | define delta, CVD and iceberg in one sentence each |
| 5 | Video 4, pen in hand. Write down every claim that has a number and every claim that has none | show two lists. The second one will be longer |

**Week 2: read the tools**

| Day | Do this | You are done when you can... |
|---|---|---|
| 6 | NinjaTrader and ATAS pages (6, 7) | work out delta and imbalances of the bar in section 1.4 by hand |
| 7 | Bookmap parts 1 and 2 | tell absorption from exhaustion |
| 8 | Wikipedia page, then the FuturesTrader71 webinar | draw POC, VAH and VAL on yesterday's MNQ chart |
| 9 | Video 12 (IVB) and rule 7 in section 3 | write the rule down so exactly that two people would take the same trades |
| 10 | Axia videos, then video 13 | name three things the teacher knew only afterwards |

**Week 3: check the claims**

| Day | Do this | You are done when you can... |
|---|---|---|
| 11 | Section 4 of this file, up to 4.3 | say in one sentence what "yes pile against no pile" means |
| 12 | Tradeify pages (15) | name the real hit rate of a delta divergence |
| 13 | **Make your own delta.** Take the Bitcoin futures minutes for 2 November 2026 from the Binance files (25): folder `futures/um`, `BTCUSDT`, `1m`. Open the file in a spreadsheet. Column F is the volume, column J is what was bought in a hurry. Delta of a minute = 2 x J - F. Add the deltas up from top to bottom: that is CVD. Draw it next to the price | get the numbers in the answers below |
| 14 | NQ study (16), then the playbook (17), sections 15 and 16 | say which two setups survived and which three did not |
| 15 | `ORDERFLOW_ABSORPTION_REPORT.md` in this project, then paper 19 | find the mistake yourself: what did the test know too early? |

**Week 4: test yourself**

| Day | Do this | You are done when you have... |
|---|---|---|
| 16-19 | **The 50-call log.** Open a footprint (22, 23 or 24). Ten or more times a day, write "up" or "down" for the next 15 minutes, *before* it happens. Then write what happened | 50 calls, none left out |
| 20 | Count. **With 50 calls you need at least 32 right to beat a coin.** With fewer, you have learned something that is worth more than a course | an honest number |

About that number: even if you really are right 55% of the time, you need about 600 calls to prove it. A feeling after ten good trades proves nothing.

**Answers (look only after you tried)**
- **Day 3:** the market order moves price, the limit order stops it.
- **Day 6:** delta +134. One imbalance, at 25,009.50 (95 against 18). No stack.
- **Day 12:** in Tradeify's count over 48 days bullish divergences were right 57% of the time, when 47% is normal. Bearish ones were no better than normal [S].
- **Day 13:** volume 115,437. Bought in a hurry 58,222. Delta +1,006. Highest CVD +2,134 at 14:32 UTC. In the file for the whole month this day is rows 1,442 to 2,881 [O]. Now look at the price: it fell 1.9% on a day with more hurried buying than selling.
- **Day 14:** the first-hour acceptance and the 15-minute opening range survived. Absorption, failed auction and the 80% rule did not [R].
- **Day 15:** it counted "levels that held" with candles that came after the entry.
- **After week 4:** you got it when you can watch an order-flow video and say, for each claim, whether it is about the *same* bar or about the *next* one.

---

## 3. Setups as exact rules

### 3A. The ten setups to test first

*All ten were tested on 2026-12-23 with exactly these rules. None passed. The results are in section 4.2. The rules stay here unchanged, so that they can be run again on real NQ order flow.*

**Shared definitions (use the same for all ten)**
- Clock: New York. Bars: 5-minute bars built from 1-minute data. Weekdays only, also for BTC and ETH.
- `A` = average true range of the last 14 bars. `V` = bar volume. `V20` = average volume of the 20 bars before.
- `d` = taker buys minus taker sells of the bar. `D20` = average of |d| over the 20 bars before. `CVD` = running sum of d since 09:30.
- `pos` = (close - low) / (high - low), so 1 = closed at the high.
- Levels: PDH/PDL = high/low of yesterday 09:30-16:00. ONH/ONL = high/low 18:00-09:29. IBH/IBL = high/low 09:30-10:29, usable from 10:30. VAH/VAL/POC = yesterday's 70% value area and busiest price, 09:30-16:00.
- "Near a low level X" = the bar's low is between X - 0.5A and X + 0.25A.
- Entry = open of the next 1-minute bar after the trigger bar closes. Stop and target hit in the same minute = stop.
- Signals 10:00-14:59 unless the rule says otherwise. (Before 10:00 the 20-bar average still contains quiet pre-market bars, so "2x volume" would fire almost every morning.) Everything flat at 15:55.
- Stop distance at least 0.5A. Skip the trade if it is above 3A (rules 7 and 10 exempt). One open trade per setup. Same setup and side again only after 60 minutes.
- **All rules are written for longs. Shorts are the exact mirror.**

**The rules**

1. **Absorption at a level** [1-minute delta]. Condition: low near PDL, ONL, IBL or VAL; V >= 2 x V20; d <= -1 x D20; pos >= 0.5. Trigger: first bar within the next 3 that has both d > 0 and a close above the absorption bar's close. Stop: 0.25A below the lowest low since the absorption bar. Target: 2R. Exit: 15:55.
2. **Delta divergence, one bar** [1-minute delta]. Condition: low is the lowest of the last 20 bars and d > 0. Trigger: the same bar. Stop: 0.25A below its low. Target: 2R. Exit: 15:55.
3. **CVD divergence, two lows** [1-minute delta]. Condition: low is the lowest of the last 12 bars and lower than the lowest low found 5 to 60 bars back in the same session, while CVD is higher than it was at that earlier low. Trigger: within 3 bars, first close above the previous bar's high. Stop: 0.25A below the lowest low since the signal. Target: 2R. Exit: 15:55.
4. **Exhaustion, three pushes** [1-minute delta]. Condition: three bars in a row with lower lows, each with less volume and less net selling than the one before; the third low is the lowest of 20 bars. Trigger, stop, target, exit: as rule 3. **Footprint version 4F:** at a 20-bar low, volume in the lowest row <= 30% of the bar's average row and pos >= 0.5; enter on the next open.
5. **Stacked imbalance** [footprint; row height = 0.1A rounded to the tick, so a normal bar has about 10 rows]. Condition: at least 3 rows in a row where buys at the row >= 3 x sells one row below, each with buys >= the bar's average buys per row; bar closes above the stack and above the session VWAP. **5a follow:** enter next open. **5b retest:** limit buy at the top row of the stack, live for 12 bars, cancelled by a 5-minute close below the stack. Stop: 0.25A below the lowest row of the stack. Target: 2R. Exit: 15:55.
6. **Trapped traders / failed auction** [1-minute delta]. Condition: price trades 0.1A to 1.0A below PDL, ONL or IBL (the "sweep"). Trigger: within 3 bars of the first trade below, a bar closes back above the level. Flow test, on 1-minute delta: from the first minute below the level to the minute of the lowest low, summed d <= -1 x D20 (sellers piled in); from there to the trigger close, summed d > 0 (buyers took over). Stop: 0.25A below the lowest low. Target: 2R. Exit: 15:55. First sweep per level per day only. *Corrected 2026-12-23: the first text counted the trigger bar among the selling bars. Seven out of ten sweeps start and end inside one 5-minute bar [O], and those could then never pass.*
7. **Opening-range breakout with delta (the "IVB" version)** [1-minute delta]. Range: 09:30-09:59. Trigger: first 5-minute close above the range high, 10:00-12:59, with d > 0 and CVD since 09:30 > 0. Stop: range low. Target: one range height above entry. Exit: 15:55. One trade a day.
8. **First-hour range acceptance with delta** [1-minute delta]. Range: 09:30-10:29. Trigger: two 5-minute closes in a row above the range high before 13:00, both bars with d > 0; first side to do it only. Stop: 1A below the range high. Target: range high + 0.5 x range height. Exit: 15:55. One trade a day.
9. **Delta surge continuation (initiative bar)** [1-minute delta]. Condition: d >= 2.5 x D20; V >= 1.5 x V20; pos >= 0.75; close above the highest high of the 20 bars before. Trigger: the same bar. Stop: 0.25A below its low. Target: 2R. Exit: 15:55.
10. **Value-area 80% rule with delta** [1-minute delta plus yesterday's profile]. Condition: the 09:30 open is below VAL; then two 30-minute closes in a row inside the value area, by 13:00; summed d of those two half hours > 0. Stop: 1A below VAL. Target: VAH. Exit: 15:55.

**How often they fire, and where each number comes from**

Counts are signals per week on BTC 5-minute bars, New York hours, 2020-2026, before the trigger candle [O]. ETH gives nearly the same counts.

| Rule | Per week | Taught number and source | What I had to choose myself |
|---|---|---|---|
| 1 | 0.6 (1.0 at 1.5x volume) | 20-bar average, 1.5x to about 2x volume in public TradingView scripts [S] [example](https://www.tradingview.com/scripts/absorptionvol/). Enter on the first bar where delta flips [S] [NexusFi](https://nexusfi.com/a/strategies/scalping-futures-order-flow) | "heavy selling" = 1 x D20; pos 0.5 |
| 2 | 11.9 (one in five new extremes) | New extreme with the opposite delta sign [S] [NexusFi](https://nexusfi.com/a/market-structure/delta-divergence-futures-trading) | 20 bars |
| 3 | 3.5 | 5 bars each side of a swing [S] [CVD script](https://in.tradingview.com/script/V5NHdMI3-CVD-Delta-Divergence-JOAT/); swings 5 to 60 bars apart [S] [script](https://my.tradingview.com/script/CvmYR19U-RSI-WMA-VWMA-Divergence-Indicator) | confirmation candle |
| 4 | 1.0 | Three pushes, each lighter; very little volume at the last price [S] [FXStreet](https://www.fxstreet.com/education/order-flow-exhaustion-fading-move-or-just-a-pause-202612090746) | 30% row = our own test |
| 5 | needs tick data | 300% ratio, 3 rows [S] [Tradeify](https://tradeify.co/post/footprint-chart-trading-for-beginner-day-traders), [LuxAlgo](https://docs.luxalgo.com/platform/charts/order-flow/footprint). Pullback entry [S] [NexusFi](https://nexusfi.com/a/strategies/scalping-futures-order-flow) | row height 0.1A; minimum size per row |
| 6 | 7.3 (before the "sellers piled in" test) | Sweep, delta flip, at least 2:1 [S] [NinjaTrader](https://ninjatrader.com/futures/blogs/how-to-trade-liquidity-traps-in-futures/) | 0.1A to 1.0A; 3 bars |
| 7 | 4.7 without delta, 3.8 with | 30-minute range, 5-minute close, delta filter, stop at range low, target 1x range [S] [validation report](https://studylib.net/doc/28971368/fabio-ivb-model--the-institutional-protocol). Same model in the video transcript [R] https://www.youtube.com/watch?v=cUTsoU-15Tc | shorts (the report is long only) |
| 8 | 3.8 without delta, 2.2 with | Rule without delta, exactly as tested on NQ [R] [nq-prop-trading](https://github.com/stefandevelops/nq-prop-trading). Its 30-point stop = about 1A | the delta condition |
| 9 | 7.0 | "Delta and volume above average, close with it" [R] https://www.youtube.com/watch?v=Pz8f0wWW12M; 1.5 x 20-bar volume [R] [nq-l2-scalping](https://github.com/robbyrobaz/nq-l2-scalping) | 2.5x delta = our own test; no standard exists |
| 10 | 0.7 (0.9 on Nasdaq) | 70% area, two half-hour closes, target the far edge [S] [Tradeify](https://tradeify.co/education/volume-profile), [NexusFi](https://nexusfi.com/a/concepts/80-percent-rule) | the delta condition; 1A stop |

**What the teachers claim.** Most sources above give no number at all. The ones that do:
- Stacked imbalance (5) at a big level: "75-80% win rates" on ES and NQ ([FuturesHive](https://www.futureshive.com/blog/footprint-charts-complete-guide-2025)). Another teacher says 48% for the same signal, "below breakeven after commissions" ([NexusFi](https://nexusfi.com/a/strategies/advanced-footprint-chart-patterns)). As far as I could see, neither shows the trades [S].
- Delta divergence (2, 3) at a big level: 70-75% ([FuturesHive](https://www.futureshive.com/blog/footprint-charts-complete-guide-2025)), again without any data [S].
- Opening range with delta (7): the first target is reached 65-70% of the time ([video](https://www.youtube.com/watch?v=cUTsoU-15Tc)) [R]. A report counts 823 trades, 58% won, PF 1.28 after costs, buying only ([report](https://studylib.net/doc/28971368/fabio-ivb-model--the-institutional-protocol)) [S].
- First-hour acceptance (8), without delta: +0.19R per trade after costs, in both test periods ([nq-prop-trading](https://github.com/stefandevelops/nq-prop-trading)) [R].
- 80% rule (10): "80%". It is only a name.

**What to run on which data**
- BTC and ETH 1-minute bars (true delta): rules 1, 2, 3, 4, 6, 7, 8, 9, 10.
- BTC ticks (true footprints): rules 4F, 5a, 5b.
- NQ, ES, gold with estimated delta: only 7, 8, 9 and 10, and read them as price-and-volume tests. On BTC, where the truth is known, a 5-minute delta estimated from the bar's shape has a correlation of only 0.5 to 0.7 with the real one and gets the sign right 70 to 79% of the time [O]. What it gets right is mostly the price move itself. A win on NQ with estimated delta is not evidence for order flow.
- *Added 2026-12-23:* the long MNQ and ES files carry a broker's volume, not CME volume (see `strategies.md`). On those files, read only the price part of rules 2, 3, 6, 7 and 8.

**How to judge them without fooling ourselves**
- Always run each rule three ways: with the flow condition, with the flow condition removed, and only the trades where the flow condition failed. Order flow helps only if "passed" beats "failed".
- Also log the forward move at 5, 15, 30 and 60 minutes and at 15:55, in basis points. That answers the exit question without tuning exits.
- Ten rules means luck will produce a "winner". Ask for z of at least 2.8 on passed minus failed (5% shared over ten tests), the same sign on BTC and ETH, and the same sign in both halves of the data.
- Show results before costs, at 0.5 basis points (what MNQ costs) and at 10 basis points (what crypto really costs).
- In rules 7 and 8 the filter can only do so much: on BTC delta already agrees with 8 out of 10 opening-range breaks and with 6 out of 10 first-hour breaks [O].

### 3B. Eleven more setups, so the list is complete

You will meet these in videos. Same shared definitions as in 3A, again written for longs. They were not in the first test round, because they need data we do not have yet, or because somebody has already tested them and they lost.

**The rules**

11. **Big-print follow** [single trades]. A "big print" = a trade among the largest 0.1% of the last 20 sessions. Teachers on NQ point at 60 to 105 contracts [R]. Condition: at least 3 big buys inside the body of a 5-minute bar, bar closes above all of them and above the session VWAP. Trigger: the same bar. Stop: 0.25A below the lowest of those prints. Target: 2R. Signals 10:00-14:59. Exit: 15:55.
12. **Big-print fade** [single trades]. Condition: at a 20-bar low, or near PDL, ONL or IBL, at least 3 big *sells* in the lower wick. Trigger: that bar, or one of the next 3, closes above all of those prints. Stop: 0.25A below the low. Target: 2R. Signals 10:00-14:59. Exit: 15:55.
13. **Naked POC, first touch** [1-minute bars; delta optional]. A naked POC = the busiest price of one of the last 20 sessions that no later cash session has traded at. Condition: price comes down to it for the first time, 10:00-14:59. Trigger: limit buy at the POC. With delta: wait until the bar that touches it closes back above it with d > 0, enter on the next open. Stop: 1A below the POC. Target: 2R. Exit: 15:55.
14. **Low-volume pullback (LVN)** [1-minute bars; delta optional]. Condition: a leg up today of at least 3A. Build the volume profile of that leg in rows of 0.1A. LVN = the thinnest row in the middle half of the leg, with at most 30% of the busiest row's volume. Trigger: first 5-minute bar that trades down into the LVN, closes above it with pos >= 0.5, and has d > 0. Stop: 0.5A below the LVN. Target: 2R. Signals 10:00-14:59, first one per side per day. Exit: 15:55.
15. **Opening drive with delta** [1-minute delta]. Condition at 09:45: since the open, price was never more than 0.05% below the open, it is now at least 0.15% above it, and CVD > 0. Trigger: enter on the 09:45 open. Stop: 2 ticks below the low of those 15 minutes. Target: none. Exit: 15:55. One trade a day.
16. **Order-flow imbalance (OFI) momentum** [1-minute delta; the real OFI also needs the order book]. Condition: the bar's |d| / V is in the top tenth of the last 20 sessions (on Bitcoin: 31% or more). Trigger: the same bar, in its direction. Stop: 1A. Target: none. Exit: after 15 minutes. Signals 10:00-14:59.
17. **VPIN filter** [volume with side]. Not an entry. Cut the volume into buckets of 1/50 of a normal day. VPIN = average of |buys - sells| / bucket size over the last 50 buckets. If it is in the top fifth of the last 20 sessions: no reversal trades (rules 1, 2, 3, 4, 6, 12, 13), or half size.
18. **Opening-range breakout, 15 minutes, with delta** [1-minute delta]. Range: 09:30-09:44. Trigger: 5-minute close above the range high before 13:00, with d > 0 and CVD > 0. Stop: range low. Target: 2R. At most two tries per direction. Exit: 15:55.
19. **IVB pullback** [1-minute delta]. Starts after the breakout of rule 7. Build the 70% value area of the 09:30-09:59 range. Condition: before 13:30 price comes back to between the VAH and the POC of that range, without a 5-minute close below its VAL. Trigger: first 5-minute bar there with d > 0 and a close above its open. Stop: 0.25A below that VAL. Target: 2R. Exit: 15:55.
20. **Last half hour with CVD** [1-minute delta]. At 15:30: price above yesterday's 16:00 close and CVD > 0. Trigger: buy the 15:30 open. Stop: 1A. Target: none. Exit: 15:55. One trade a day.
21. **Delta as a filter on the bots you already have** [1-minute delta]. Take a signal of the noise band (NM) or the volatility breakout (VB) only if the signal bar's d and the CVD both point the same way. Change nothing else. This is the one order-flow test that could be worth money quickly, because these two already make money in the backtest without it. It needs real NQ delta.

**How often, who teaches it, what came out**

Per week = MNQ, price part only, 2020-2026 [O]. In brackets: Bitcoin with the delta condition, unless the table says otherwise. The MNQ counts of 13, 14 and 19 use broker volume, so they are rough.

| Rule | Per week | Source, and what it claims | What tests show |
|---|---|---|---|
| 11 | not counted | [Video](https://www.youtube.com/watch?v=Pz8f0wWW12M) [R]. A big trade in the candle's body = follow it (Andrea Cimi, quoted in the [playbook](https://github.com/stefandevelops/nq-prop-trading)) [R]. No number claimed | Two small coins: -0.18 bp after 15 minutes, +0.47 bp after 60, against about 10 bp of cost ([study](https://github.com/gallicchiod/retail-futures-edge-study)) [R]. Following MNQ volume spikes: about zero before costs ([paper](https://arxiv.org/abs/2605.04004)) [R] |
| 12 | not counted | Same teachers: a big trade in the wick = absorption. No number claimed | No clean test found |
| 13 | 2.0 at the touch, 1.0 with the close back (Bitcoin without delta: 2.3 and 1.3) | [NexusFi](https://nexusfi.com/a/market-structure/naked-vpoc-futures-trading), [LuxAlgo](https://www.luxalgo.com/library/concept/naked-poc.md) [S]. I found no tested number | This project, tested together with value-area edges and similar levels: PF 0.79-1.02, then 0.86-0.92 [O] |
| 14 | 3.9 (3.5) | [TradingView script](https://www.tradingview.com/script/j35ygZIm-LVN-Rejection-Acceptance-Strategy/), [TradeZella](https://www.tradezella.com/strategies/low-volume-node) [S]. I found no tested number | NQ ticks, March 2026, four settings: PF 0.75-0.94 before commission ([data](https://github.com/robbyrobaz/nq-l2-scalping)) [R] |
| 15 | 1.0 (0.8) | Our own test, price only | PF 1.42 in 2021-23 and 1.51 in 2024-26 on MNQ, but it did not help the evaluation plan [O]. Delta can hardly add anything: it already agrees in 94% of cases on Bitcoin [O] |
| 16 | about 30 (30) | From research papers, not from teachers | **Wrong sign.** After the most one-sided 5-minute bars the next 5 minutes go *against* them: -0.67 bp on Bitcoin (t -4.4), -0.43 bp on Ether (t -2.2) [O]. Too small to trade the other way round |
| 17 | blocks about one fifth of the time | [Easley, Lopez de Prado, O'Hara](https://www.stern.nyu.edu/sites/default/files/assets/documents/con_035928.pdf) [S]: warns before violent moves | Disputed: [Andersen and Bondarenko](https://ideas.repec.org/a/eee/finmar/v17y2014icp53-64.html) say it adds nothing to volume and volatility [S] |
| 18 | 5.0 (4.0) | [Playbook](https://github.com/stefandevelops/nq-prop-trading) [R]: +0.14R (312 trades), then +0.14R (64). Half of its 24 versions made less than +0.05R | Mixed. [NQ report](https://www.mql5.com/en/blogs/post/776235): +0.13R before costs, +0.002R after [S]. [QuantConnect](https://www.quantconnect.com/forum/discussion/21814/opening-range-breakout-on-nasdaq-100-futures-pre-registered-replicated-with-real-orders-failed-out-of-sample/): failed on new data [S] |
| 19 | 3.2 (Bitcoin without delta: 3.4) | [Video](https://www.youtube.com/watch?v=cUTsoU-15Tc) [R]: 1:2 to 1:2.5, no win rate for this entry | No test found |
| 20 | 5.0 (3.3) | [Gao, Han, Li, Zhou 2018](https://econpapers.repec.org/RePEc:eee:jfinec:v:129:y:2018:i:2:p:394-414) [S]: the first half hour predicts the last one, weakly | Dead since 2021-22 in our scout's check (`strategies.md`). Also [did not repeat](https://github.com/talalmalikllc-debug/market-anomaly-replications) elsewhere [R] |
| 21 | as often as the bots | My own idea | Not tested |


---

## 4. What the evidence says

### 4.1 In one paragraph

Order flow explains the present and fails at the future. Every study I read agrees that hurried buying and selling moves price in the same moment. Almost all of them find that the forecast is gone after seconds, at best after a few minutes. You trade in minutes, you pay about 1 NQ point per round trip, and Lucid [forbids accounts](https://support.lucidtrading.com/en/articles/11404742-prohibited-microscalping) that make more than half their profit from trades of 5 seconds or less. **So the part that works is out of your reach, and the part within your reach does not work.**

### 4.2 Our own test, with real buy and sell volume

**How it works.** Every rule in 3A has a price part and an order-flow part. We took every moment where the price part was true and made two piles:
- **Yes pile:** order flow confirmed the trade.
- **No pile:** order flow did not confirm it.

If order flow is worth anything, the yes pile must do better. Data: Bitcoin and Ether futures on Binance, which report for every minute how much was bought and sold in a hurry. 1,804 weekdays, January 2020 to November 2026, New York hours. The three footprint rules use every single Bitcoin trade of 28 months (February, May, August and November of each year).

Average result per trade, before costs. Number of trades in brackets [O]:

| Rule | Bitcoin yes | Bitcoin no | Ether yes | Ether no | Did order flow help? |
|---|---|---|---|---|---|
| 1 Absorption at a level | -0.04R (171) | -0.12R | 0.00R (160) | -0.03R | Not proven (z +0.7, +0.2) |
| 2 Delta divergence | -0.02R (2,817) | 0.00R | -0.02R (2,770) | -0.04R | No (-0.5, +0.5) |
| 3 CVD divergence | -0.03R (1,071) | -0.07R | -0.04R (1,006) | -0.06R | Not proven (+0.8, +0.4), and loses anyway |
| 4 Exhaustion, three pushes | +0.04R (198) | -0.15R | 0.00R (170) | +0.17R | Opposite answers (+1.7, -1.4) |
| 6 Trapped traders | **-0.10R (1,135)** | -0.06R | **-0.11R (1,035)** | +0.03R | **Made it worse on both (-0.7, -2.4)** |
| 7 Opening-range break | +0.08R (1,385) | +0.09R | +0.09R (1,322) | +0.02R | Opposite answers (-0.2, +1.3) |
| 8 First-hour acceptance | +0.09R (626) | +0.06R | +0.01R (615) | +0.16R | Opposite answers (+0.5, -2.5) |
| 9 Delta surge | +0.08R (1,699) | +0.13R | +0.09R (1,601) | +0.01R | Opposite answers (-0.9, +1.5) |
| 10 80% rule | +0.01R (196) | -0.10R | 0.00R (184) | +0.19R | Opposite answers (+0.5, -0.8) |
| 4F Exhaustion, footprint | -0.14R (205) | -0.01R | not tested | | No (-1.4) |
| 5a Stacked imbalance, follow | +0.06R (227) | +0.05R | not tested | | No difference (+0.1) |
| 5b Stacked imbalance, retest | -0.12R (218) | +0.03R | not tested | | No (-1.5) |

What this says, in plain words:
- **Nothing passes.** We had asked for z of 2.8 with the same sign on both coins. No rule came near it in the good direction.
- When a filter helps on one coin and hurts on the other, that is what luck looks like.
- *Added on 23 December, after two TikTok videos:* the same trap at the edge of the overnight value area. Bitcoin -0.13R with trapped traders (672), +0.01R without (494). Ether -0.13R (532) and -0.01R (468). Worse again with order flow.
- **Stacked imbalances are mostly just big candles.** They show up in 1.2% of the rising bars above VWAP, and those bars are more than twice as big as the others. Compared with other big candles the gap is small and could easily be luck (+0.16R against +0.10R, z 0.5).
- The three breakout rules (7, 8, 9) earn a little before costs, with or without order flow. The reversal rules (1, 2, 3, 6) do not.
- Trading the coins themselves costs about 10 bp per round trip. At that price **every** rule loses.

**The same price patterns on Nasdaq and S&P 500, without order flow** [O]

The long MNQ and ES files are a broker's index prices moved to the futures level, not CME data (Scout's check, see `strategies.md`). Inside one day the prices match very well. The volume does not count. So I show only the rules whose price part needs no volume. Before costs:

| Price part of rule | Nasdaq, 3,000 days since Nov 2014 | S&P 500, 2,781 days |
|---|---|---|
| 2 Fade a new 20-bar extreme | -0.02R (11,532) | -0.04R (11,138) |
| 3 Fade a new low after a confirmation candle | -0.05R (5,715) | -0.04R (5,422) |
| 6 Fade the sweep of a known level | +0.01R (3,884) | -0.03R (3,648) |
| 7 Break of the 30-minute opening range | +0.01R (2,831) | -0.02R (2,684) |
| **8 First-hour break with acceptance** | **+0.08R (2,111), t 3.5** | +0.03R (2,072), t 1.3 |

**Keep rule 8 in proportion.** The team lead tested nearly the same rule on more markets *after costs*. Nasdaq made +0.06R per trade (2,134 trades, PF 1.13, t 2.4). Everything else lost: S&P -0.03R, Dow -0.01R, Russell -0.03R, gold -0.04R, silver -0.13R, oil -0.15R. So it is a habit of Nasdaq and the coins, not a law of nature. And it is weaker than what you already have: in the same test the noise band made +0.16R and the volatility breakout about +0.1R.

**Would order flow get you a payout from a 25K Flex?** The lead also sent the order-flow rules through the Lucid rules: coin price moves, MNQ costs and size, one evaluation, two months, and always the best possible bet size, worked out afterwards. A real plan will do worse than this. Share of all starts that reached a first payout [O]:

| What was traded | Payout within 2 months |
|---|---|
| Your two bots together | 26-28% |
| Delta surge (9), the best order-flow rule | 17-19% |
| Opening range with delta (7) | 9-12% |
| First-hour acceptance with delta (8) | 4-8% |
| Reversal rules (1, 2, 3, 4, 6) | 0-14% |
| 80% rule with delta (10) | 0% |
| **Pure luck:** direction by coin toss, at the same moments and with the same stops as your two bots | **about 12-15%** |

So eight of these nine rules did no better than luck, and the best one only a little better. (Rule 5 was not in this simulation, because it needs footprints.) Compare roughly: your bots and the coin toss ran on Nasdaq since 2015, the order-flow rules on Bitcoin and Ether since 2020. The final numbers for your plan are in `TRADING_PLAN.md`.

### 4.3 How fast the forecast dies

Your cost to beat: 0.4 bp on MNQ.

| How far ahead | What they found | Who |
|---|---|---|
| The same 10 seconds | Order flow including the order book explains 65% of the price change, plain delta 32% (50 US stocks) | [Cont, Kukanov, Stoikov](https://arxiv.org/abs/1011.6402) [R] |
| 1 second | S&P 500 futures, 1,490 days: a shock is "almost entirely" gone within a second. A surprise of 1,000 contracts is worth 1.4 bp | [Takahashi](https://arxiv.org/abs/2508.06788) [R] |
| 15 seconds | Bitcoin, trading with the imbalance of the *waiting* orders, 18,927 trades: about +1 bp before fees, -2 bp after | [Albers and others](https://arxiv.org/abs/2502.18625) [R] |
| 1 minute | 100 large US stocks: the forecasts were less accurate than simply guessing the average. A paper strategy still made money *before* costs, but the effect "decays quickly" | [Cont, Cucuringu, Zhang](https://arxiv.org/abs/2112.13213) [R] |
| Up to 2 minutes | Chinese index futures: some value, "concentrated below 2 minutes". Costs not counted | [Hu, Zhang](https://arxiv.org/abs/2505.17388) [R] |
| 5 to 30 minutes | Bitcoin and Ether: a link of -0.01 to -0.03, where 0 is none and 1 is perfect. Worth 0.1 to 1 bp. Delta adds almost nothing to what price already shows | Our test, 3.6 million Bitcoin minutes [O] |
| 15 minutes | 183 crypto pairs: adding order flow to a forecast made from price alone "adds nothing". It is "informationally redundant" | [Kitron, Wengrowicz](https://arxiv.org/abs/2608.21888) [R] |
| 30 seconds to 24 hours | Six Binance contracts: normally "little" link at any distance. One odd exception: the first 10 seconds of each quarter hour point the wrong way for half an hour, and the right way 4 to 12 hours later | [Kim, Hansen](https://arxiv.org/abs/2607.09426) [R] |
| Then and now | 150 New York stocks: the forecast lasted 30 minutes in 1996, 10 in 1999, 5 in 2002 | [Chordia, Roll, Subrahmanyam](https://escholarship.org/uc/item/8wb6140g) [S] |

The last line is the whole story: the window closed as computers got faster. **Our result on Bitcoin agrees with the published work.** The Kitron paper even finds what we found: after a move that market orders pushed, crypto tends to snap *back* a little.

One honest warning. The same paper finds this snapping back in 90% of the crypto pairs, but in under 3% of US stocks. So Bitcoin is a stand-in for Nasdaq, not a twin. That is why the real test in section 5 is still worth doing.

### 4.4 What other independent testers found

| Who and where | Data | Result |
|---|---|---|
| [trading-ict](https://github.com/sharifndlovu123/trading-ict) [R] | 94 million NQ trades, 2024 | Three order-flow ideas fixed in advance, none passed (z +1.4, -0.5, +0.2, needed 2.4). Trades with a delta divergence (20) or with absorption (26) did *worse* than the others, but that is too few to judge |
| [nq-prop-trading](https://github.com/stefandevelops/nq-prop-trading) [R] | NQ, Jul 2024 to Sep 2026, costs included. Absorption on three months of real ticks, the rest without order flow | Design period, then new data. Absorption -0.02R, then -0.29R. Failed auction -0.11R, then -0.06R. 80% rule +0.03R, then -0.10R. **First-hour acceptance +0.19R (232 trades), then +0.19R (117).** 15-minute opening range +0.14R (312), then +0.14R (64) |
| [nq-l2-scalping](https://github.com/robbyrobaz/nq-l2-scalping) [R] | NQ ticks, about 5 to 16 March 2026, before commission | Nine order-flow and profile strategies, 34 settings with 30 or more trades. **Not one above PF 1.0.** Best setting of each: failed auction 0.98, value-area rejection 0.97, LVN 0.94, absorption 0.82, CVD divergence 0.67, initiative bar 0.64 |
| [vertex-research](https://github.com/jeffscottward/vertex-research-public) [R] | SPY and QQQ, 2007 to 2026, 4,754 days, price levels only | Failed auction back to the POC: **wins 58% of the time and still loses** (PF 0.80, about zero before costs). Holding outside yesterday's value area: PF 0.76, then 0.73, a loss even before costs |
| [retail-futures-edge-study](https://github.com/gallicchiod/retail-futures-edge-study) [R] | Two crypto contracts and MNQ | Following big trades: at most +0.5 bp against about 10 bp of cost (a small test). Guessing MNQ from the waiting orders: right 50.1% of the time, needs 52.9% |
| [Mesfin](https://arxiv.org/abs/2605.04004) [R] | MNQ, 947 days | 14 families of 5-minute rules, none passed |
| [Taylor](https://arxiv.org/abs/2610.35887) [R] | NQ, 2022 to Jul 2026 | The popular "accumulation, manipulation, distribution" story: right 46.9% (up) and 39.9% (down) |
| This project, `ORDERFLOW_ABSORPTION_REPORT.md` [O] | MNQ, 2021 to 2026, volume without side | Absorption at levels, honestly timed: PF 1.00, then 1.01 |
| This project, liquidity sweeps [O] | MNQ, 72 versions, price only | Typical PF 0.83, then 0.73. Same message as rule 6 |

### 4.5 Grades

A = peer-reviewed and tested on new data. B = independent test with costs shown. C = claim of a teacher or seller. D = a story.

| Idea | Best evidence for it | Best evidence against it | Verdict |
|---|---|---|---|
| Order flow moves price *now* | A | none | True. You cannot trade it |
| Order flow predicts beyond a few minutes | weak | A and B, several | No |
| Absorption (1) | C | B: five tests, no edge in any | No edge |
| Delta and CVD divergence (2, 3) | C. One count on 48 days: bullish ones right 57% against 47% normally, bearish ones no better than normal ([Tradeify](https://tradeify.co/education/cumulative-delta)) [S] | B | No edge |
| Exhaustion (4, 4F) | C | B, small samples | No edge seen |
| Stacked imbalance (5a, 5b) | C | B, ours only | Just a big candle |
| Trapped traders, failed auction, delta flip (6) | C | B: five tests, no edge in any | Loses. Order flow did not save it |
| Opening range with delta, "IVB" (7) | C+: a [report](https://studylib.net/doc/28971368/fabio-ivb-model--the-institutional-protocol) with 823 trades, PF 1.28 after costs, buying only, 2021 to Apr 2026 [S] | B: ours, both directions, about zero on Nasdaq | Mixed. The delta filter adds nothing on the coins |
| First-hour acceptance (8) | B: ours, plus an outside test on new data | B: loses on S&P, gold, oil | Small edge on Nasdaq, from price alone |
| Delta surge, initiative breakout (9) | C | B: a plain big breakout candle did as well | No proof for delta |
| 80% rule (10) | C: "80%" | B: counts from 25% to 62% ([1](https://tradeify.co/education/volume-profile), [2](https://www.tradingview.com/script/obF1eDaW-80-Rule-by-EV/), [3](https://nexusfi.com/showthread.php?p=910061)) [S] | The name is wrong |
| Big prints, follow or fade (11, 12) | C | B, on small coins | No sign of an edge |
| Naked POC (13), LVN pullback (14) | C | B | No edge seen |
| Opening drive (15) | B: ours, price only | none found | Held up in both halves of our data, but rare. Delta can hardly add anything |
| OFI momentum (16) | A for the same moment | A and B beyond minutes | Dead at your speed |
| VPIN (17) | A | A | Experts disagree. Never a direction signal |
| Opening range 15 minutes (18) | B | B | Mixed. Delta untested on NQ |
| IVB pullback (19), delta filter on your bots (21) | C, none | none | Untested |
| Last half hour (20) | A, on old data | B since 2021 | Dead |

### 4.6 Where the sources disagree

- **Does flow add anything to price?** A study of [European index futures](https://arxiv.org/abs/2405.10654) says yes, a little. With order flow it can explain 1.6% of the *next* step (1.5% on new data) instead of 0.5%. Costs not counted [R]. The Chinese study says yes, below 2 minutes. The big crypto study and ours say no at 5 minutes and more. Both can be true: it depends on how far ahead you look.
- **VPIN.** [The inventors](https://www.stern.nyu.edu/sites/default/files/assets/documents/con_035928.pdf) say it warned of the 2010 flash crash. [Andersen and Bondarenko](https://ideas.repec.org/a/eee/finmar/v17y2014icp53-64.html) say that it does not, once you count properly. [The inventors answered back](https://escholarship.org/content/qt7r79r0fj/qt7r79r0fj.pdf) [all S].
- **Opening range breakouts.** Good in nq-prop-trading, close to zero after costs in [another NQ report](https://www.mql5.com/en/blogs/post/776235), failed in a [third](https://www.quantconnect.com/forum/discussion/21814/opening-range-breakout-on-nasdaq-100-futures-pre-registered-replicated-with-real-orders-failed-out-of-sample/) [S]. The exact rule and the years matter a lot. That is a warning sign by itself.
- **How often does a stacked imbalance win?** One teacher says 75-80%, another says 48% (section 3A). In our count it did no better than any other big candle.
- **What counts as an imbalance?** NinjaTrader starts at [1.5 to 1](https://ninjatrader.com/support/helpguides/nt8/order_flow_volumetric_bars.htm), most teachers say [3 to 1](https://tradeify.co/post/footprint-chart-trading-for-beginner-day-traders) [S]. Nobody shows a test for either number.

### 4.7 Six ways a backtest fooled somebody

These are worth more than any setup. Learn to spot them.

1. **It looked into the future.** Our own absorption test showed PF 1.31 in both halves of the data. Then we saw that the rule counted "3 levels held" with candles that came *after* the entry. Counted honestly: PF 1.00.
2. **It peeked by accident.** The first version of our own rule 5b (buy the retest of a stacked imbalance) made +0.235R per trade, t 12.8. It looked like the best strategy of the whole project. Then the lead ran it on a *random walk*: made-up prices without any pattern. It "worked" there too. The cause was the order in which the program checked things: an order that was never filled told the next order where price would go. Repaired, the same rule makes -0.12R. **If a rule earns money on random prices, the test is broken.** This check is now built into the project (`desk/test_desk.py`). When a video shows a perfect curve, ask whether anybody ran it on random prices.
3. **It was tested on what it had learned.** [Sokolovsky and Arnaboldi](https://arxiv.org/abs/2009.09993) first reported an "average Sharpe ratio of 6.32" for order flow at price extremes, which is out of this world. Two years later, tested properly, the same authors wrote that the pattern "does not warrant attention" [R].
4. **Too few trades.** nq-l2-scalping advertises PF 4.5 from 50 trades in 21 days. When the author added *worse* fills, the win rate went *up* from 36% to 48% and PF to 6.07 [R]. Worse fills cannot help you. **When costs make a test look better, the test is broken.**
5. **Half a year of luck.** The NQ study of 2024 compared trades taken *against* the last 30 minutes of order flow with trades taken *with* it. In the first half of the year: +0.27R against -0.16R. It looked like a discovery. The author wrote down a test and ran it once on the second half: -0.11R and -0.09R. Gone. His own words: it "was noise" [R].
6. **The delta was fake.** Many free tools guess buyers and sellers from the candle. [TradingView's footprint](https://tradingview.com/support/solutions/43000726164-volume-footprint-chart) works like that [S]. On Bitcoin, where we know the truth, such a guess gets the sign right only 70-79% of the time [O]. What it gets right is mostly the price move that you already see.

### 4.8 The number no video shows you

Researchers followed everybody who started day trading index futures in Brazil between 2013 and 2015. Of those who kept going for more than 300 days, **97% lost money**. About 1 in 100 earned more than the minimum wage. They did not get better with practice ([Chague, De-Losso, Giovannetti](https://ssrn.com/abstract=3423101)) [S].

That is not a reason to stop. It is the reason to test every idea before it costs you an evaluation.

---

## 5. Data and tools: what a real NQ test costs

### 5.1 The short version

| Step | What you get | Cost | What it can answer |
|---|---|---|---|
| 1 | About 60 MNQ days from NinjaTrader's Market Replay (late September to December 2026) | $0 | A first look. Only a very strong effect would show |
| 2 | NinjaTrader's own tick history, up to one year, with an indicator that records it | $0 | Every rule in section 3 on real NQ order flow |
| 3 | One *different* year from Databento, paid with the free $125 credit | $0 | Does the result of step 2 repeat? |
| 4 | More years | about $110 per year | Only if steps 2 and 3 both say yes |

**So the honest price of a real answer is $0 and a few evenings.** Do not pay for data before step 2 is done.

### 5.2 Step 1: the 60 days of real MNQ order flow. Result: no edge

**Both tests ran once on 23 December 2026, with the rules fixed before.** Their code is not part of this repository. [O]

| Test | Days | Result |
|---|---|---|
| Order-book walls (real, fake, held, broken), 7 rules | 33 | No edge. Six rules lose after costs in both halves (PF 0.52 to 0.99), the seventh never traded. Of 1,203 walls that price touched, 921 broke |
| Order flow at key levels | 64, from 23 September to 22 December | No edge. Best rule PF 1.09 and 1.11 in the two halves, needed was 1.3 |

- Do not change rules and run them again on these days. They are used up.
- A small edge can still hide: on made-up data 40 days find a strong edge in 3 of 5 runs and a modest one in none.
- Still open: the wall test counts 33 days with an order book, the order-flow test 28.

What was planned before the tests ran:

- NinjaTrader's Market Replay files hold every trade and the order book. The server keeps about [90 days](https://support.ninjatrader.com/s/article/How-Can-I-Learn-How-Long-NinjaTrader-s-Historical-Data-Goes-Back?language=en_US), and you fetch [one day at a time](https://forum.ninjatrader.com/forum/ninjatrader-8/platform-technical-support-aa/1336348-how-can-i-get-market-replay-data-from-3-months-ago) [S].
- **Expect little.** The lab was checked on made-up data: with 40 days it finds 3 of 5 strong edges and none of 5 modest ones. With 120 days it finds 5 of 5 and 2 of 5. So "nothing found" after 60 days proves nothing, and "something found" needs new days.

### 5.3 Step 2: up to a year of NQ order flow from NinjaTrader

- NinjaTrader's servers keep [up to one year of ticks](https://support.ninjatrader.com/s/article/How-Can-I-Learn-How-Long-NinjaTrader-s-Historical-Data-Goes-Back?language=en_US) for futures. Each stored trade [remembers the best buyer and seller of that moment](https://docs.ninjatrader.com/ninjascript/developing_for_tick_replay), so the hurried side can be worked out [S].
- **You need an indicator that records it:** for every minute the volume bought and sold in a hurry, the footprint (volume at each price), and every big trade. That covers all rules in section 3, also 4F, 5a, 5b, 11 and 12.
- **How:** Tools > Options > Market data > tick "Show Tick Replay". Open an NQ chart, 1 minute, load by days, tick "Tick Replay", add the indicator. Use NQ, not MNQ: same prices, more trades.
- Start with **30 days**. If that works, go further back. Old contracts have to be [loaded one by one](https://forum.ninjatrader.com/forum/ninjatrader-8/platform-technical-support-aa/1220879-downloading-historical-data-can-t-access-older-futures), each only for the months in which it was the main one [S]: NQ 03-27, 12-26, 09-26, 06-26, 03-26.
- It needs a lot of memory. Do it on a weekend.

**Three checks before you believe the file**
1. The column `quote_classified` divided by `trades` should be close to 100%. If not, the sides are guessed.
2. Delta should be positive in about half of all minutes. If nearly every trade counts as a sale, the history has no buyer and seller prices in it ([known problem](https://docs.ninjatrader.com/ninjascript/developing_for_tick_replay)) [S].
3. The volume per day must match NinjaTrader's own daily bars.

### 5.4 Step 3: Databento in numbers

Databento sells real exchange data, and every trade comes with its side.

| What you buy | Price somebody was quoted or paid | What $125 buys |
|---|---|---|
| **NQ, every trade** (`trades`) | about [$112 for all of 2024](https://github.com/sharifndlovu123/trading-ict), 94 million trades; about $110 for 2025 [R] | **about one year** |
| MNQ, every trade | about [$42 per quarter](https://arxiv.org/abs/2605.17724) [R] | about 9 months |
| NQ, every trade plus best buyer and seller (`tbbo`) | [$395 for 2024 and 2025](https://github.com/sharifndlovu123/trading-ict) [R] | 7 to 8 months |
| NQ, 1-minute bars, no order flow | [$2.58 for two years](https://github.com/stefandevelops/nq-prop-trading) [R] | all years, for about $10 |
| Full order book | from [$0.50 per GB](https://databento.com/datasets/GLBX.MDP3) [S], but hundreds of GB | not useful for you |

**The rules of the free credit** [S]
- $125 for new users, once per team, [gone after 6 months](https://databento.com/docs/faqs/usage-pricing-and-data-credits). So **do not sign up until step 2 is finished.**
- You must enter a [card](https://databento.com/blog/why-payment-information-required) to sign up. If you ask for more data than the credit covers, you pay. The monthly limit is **unlimited until you set one** ([billing page](https://databento.com/docs/portal/billing)). Set a low one before your first download, and keep your own running total. The page does not say how the limit counts the free credit.
- Asking for the price is free (`get_cost`). Always ask before you download.
- Their pages disagree on whether the credit also counts for a subscription. The subscription is [$199 a month](https://databento.com/pricing) and holds the last 12 months of trades. You do not need it.

All NQ trades from 2019 to 2026 would cost roughly $900 (my estimate: eight times $110). Not now, and probably never.

**What to buy:** NQ, not MNQ (cheaper and cleaner). A year that is *not* in the NinjaTrader file and had a different mood. 2022 was a falling market, so it is the best second opinion. The price can differ from 2024, so ask first.

### 5.5 What one year can prove, and what it cannot

- **Bar by bar, a year is enough.** One year has about 19,700 five-minute bars. That shows any link of 0.02 or more. To earn back its costs on MNQ, a five-minute signal needs a link of about 0.02 even if you trade only its strongest tenth [O]. So a year can find a useful five-minute signal if there is one. For 15 and 30 minutes a year is short: it only shows links above 0.035 and 0.05, and much smaller ones would already pay.
- **Setup by setup, a year is short.** Rule 8 fires about 175 times a year. To prove that "order flow says yes" beats "order flow says no", the gap must be around 0.35R to 0.5R per trade. Real filters rarely manage that.
- **So test in this order:** first, does the delta of the last 5, 15 and 30 minutes say anything about the next 5, 15 and 30, beyond what price already says? Then the rules, with the same code as for the coins (`desk/orderflow.py`). If the first answer is no, the second will hardly be yes.

### 5.6 Other places to get data

| Source | Cost | Real buy and sell side? | Comment |
|---|---|---|---|
| [Binance public files](https://github.com/binance/binance-public-data/) | $0 | Yes | Crypto only. This is what we used |
| [Alpaca](https://docs.alpaca.markets/us/docs/about-market-data-api) | $0 | No, must be worked out | US shares and funds since 2016, older than 15 minutes. QQQ could stand in for NQ [S] |
| [Sierra Chart](https://www.sierrachart.com/index.php?page=doc%2FSierraChartHistoricalData.php) | [$36 to $56 a month](https://www.sierrachart.com/index.php?page=doc%2FPackages.php) | Yes, CME ticks since 2011 | The cheapest long history. But you may [not export it](https://www.sierrachart.com/SupportBoard.php?ThreadID=107636), so every test must run inside their program [S] |
| [QuantConnect](https://www.quantconnect.com/pricing) | Paid plan for ticks, sources say $60 or $84 a month | Yes for futures ticks | Tests run in their cloud [S] |
| [IQFeed](https://www.dtn.com/financial-analytics/active-trading/dtn-iqfeed-free-trial) | Paid, 4-day trial | Yes | About 180 days of ticks [S] |
| [Portara](https://portaracqg.com/futures/day/enq) | $895 once | | Far too expensive for you [S] |

### 5.7 Platforms, and what works with Lucid

Lucid's help page lists NinjaTrader, Tradovate and TradingView, plus a second group: Sierra Chart, ATAS, Bookmap, Jigsaw, Quantower, MotiveWave, Tradesea. All of them work with all account types ([Lucid](https://support.lucidtrading.com/en/articles/11404614-lucid-trading-supported-platforms), read on 23 December) [R]. [Another site](https://proptradingvibes.com/blog/lucid-trading-platforms) says that Flex accounts cannot use all of them [S]. Ask Lucid's chat before you pay for anything in the second group.

| Platform | Real order flow? | Price in 2026 [S] | For you |
|---|---|---|---|
| **NinjaTrader** | Yes | Free for charts and the recorder. The order-flow add-on is [$59 a month](https://support.ninjatrader.com/s/article/How-Can-I-Add-NinjaTraders-Order-Flow-Features-to-My-Account). Since 7 December 2026 the [free plan](https://support.ninjatrader.com/s/article/How-Can-I-Upgrade-My-NinjaTrader-Account-Plan?language=en_US) includes it together with live CME prices, but only while real money is in the account, and without a real trade every 30 days that costs [$35](https://support.ninjatrader.com/s/article/Account-and-Exchange-Fees?language=en_US). Not for you. **With a prop account it is free:** NinjaTrader [lists it](https://support.ninjatrader.com/s/article/Prop-Firm-and-Evaluation-Inquiries) among the extras, together with live prices. Lucid's COO [says](https://x.com/LeoTheTiger/status/2006038657782747522) how: log in to NinjaTrader with the login of the prop account | You have it. As soon as you have a Lucid evaluation, you also have footprint, delta and volume profile for the real Nasdaq futures |
| Tradovate | Yes, as a [paid add-on](https://support.tradovate.com/s/article/Subscribing-to-the-Tradovate-Order-Flow-Add-On) | not found | Not needed |
| TradingView | [Guessed from price](https://tradingview.com/support/solutions/43000726164-volume-footprint-chart), needs the Premium plan | | Do not use it for order flow |
| ATAS | Yes | [Free "Start" plan](https://atas.net/pricing/): crypto live, futures 15 minutes late | Good for week 4 of the learning plan |
| Bookmap | Yes, strong on the order book | [Free "Digital" plan](https://bookmap.com/packages): crypto live, futures delayed | Same |
| Sierra Chart | Yes | from $36 a month, 21-day trial | Only if step 2 fails |
| Quantower | Not in the [free version](https://help.quantower.com/quantower/getting-started/account-and-licensing/license-comparison), but in "All in One", list price $70 a month | Lucid's [setup guide](https://lucidtrading.com/lucid-setup-guide/) hands out "All in One" in the dashboard for Rithmic accounts, two reviews say at no extra cost [S] | No, your bot needs the NinjaTrader version of the account |
| MotiveWave | Yes | from [$23 a month](https://thegodfunded.com/en/tools/motivewave/) | No |

**My advice: pay for none of them.** What you need for the test and for practice is free.

---

## 6. What to use, what to drop, what to bet on

### 6.1 Useful even without an edge

These habits do not find trades. They stop you from spoiling the trades you already have. All Nasdaq numbers come from our own MNQ prices, 3,000 days from November 2014 to December 2026, turned into points at today's price of about 28,000 [O].

**1. Read the auction: what kind of day is this?**

Think of a day as an auction. Price leaves an area to look for new business. If it finds some, it stays there ("accepted"). If not, it comes back ("rejected"). You only need three questions:
- Did we open inside or outside yesterday's range?
- Has the range of the first hour (09:30-10:30) been broken? On one side or on both?
- Is price staying outside, or falling back in?

| By 16:00 the first hour's range was broken on... | How often | Noise band, average result of a day with a trade | Volatility breakout, the same |
|---|---|---|---|
| one side only | 74% of days | **+0.52R** | **+0.20R** |
| both sides | 23% | -0.54R | -0.39R |
| no side | 4% | -1.07R | +0.11R |

- So your two bots live on one-sided days, and they pay for them on two-sided days. You only know at the close which kind it was. **A loss on a two-sided day does not mean that the bot is broken. Do not switch it off.**
- The first break alone tells you little: only 52% of days also *close* outside on that side.

**2. Do not chase.**

We took every trade of your two bots and entered late, with the same stop and the same exit. (Trades that were already over by then count as zero.)

| | On time | 5 minutes late | 15 minutes late |
|---|---|---|---|
| Noise band | +0.16R | +0.12R | +0.12R |
| Volatility breakout | +0.09R | +0.06R | +0.04R |

Five minutes cost a quarter of the profit. For the breakout, fifteen minutes cost half. A big delta is no excuse either: on Bitcoin, after the most one-sided bars, the next bar goes the same way only 47% of the time (section 1.5). Missed it? Let it go.

**3. Know where the stops sit.**

- Many traders put their stop just behind yesterday's high or low, the overnight high or low, or a round number. A [New York Fed study](https://www.newyorkfed.org/research/staff_reports/sr150) of currency trading found that stop orders bunch up just beyond round numbers, and that price speeds up when it gets there [S].
- We looked at 5,572 breaks on MNQ: the first time in a day that price trades through yesterday's, the overnight or the first hour's high or low. In **81%** of cases price was back on the old side within 15 minutes. "They hunted my stop!" No. We did the same with meaningless levels, picked at random, and there it was **84%**. Price wiggles like this everywhere.
- How far does it go before it comes back? Half of the time less than 9 points, three times out of four less than 19, nine times out of ten less than 39.
- So a stop one tick behind a famous level mostly buys you noise. The stops of your bots are about 70 points (noise band) and 154 points (breakout) away. **Do not pull them closer by hand.** If a stop costs too much money, trade smaller or skip the trade.

**4. Check the calendar and the order book before news.**

- On 1 day in 10 the 08:30 minute moves MNQ by 86 points or more. On 1 day in 50 it is 236 points. That is $472 on one contract, almost half of your $1,000 loss limit, in one minute. At 10:00 and 14:00 the 1-in-50 day has 131 and 101 points (2019 to 2026).
- Stops slip in these minutes. In a study of real NQ data from 2024 only 38 of 819 stop-outs fell into a news minute, but they caused most of the damage. The worst: a stop 18 points away was filled 41 points too late (GDP, 25 April 2024). Of all stops, 69% were filled exactly at their price and 85% within one tick ([NQ study](https://github.com/sharifndlovu123/trading-ict)) [R].
- Why: traders pull their waiting orders. A study of S&P 500 futures found that "price impact rises just before announcements as traders withdraw liquidity" ([Takahashi](https://arxiv.org/abs/2508.06788)) [R]. CME looked at one jobs report in October 2018 and saw [no notable change](https://cmegroup.com/newsletters/liquidity-insights/liquidity-insights-october-2018-employment.html) in trading costs beforehand [S]. So it is not the same every time.
- **The habit:** every morning, open a free calendar ([TradingView](https://www.tradingview.com/economic-calendar/), or the official one for [inflation](https://www.bls.gov/schedule/news_release/cpi.htm)) [S]. Write down what comes at 08:30, 10:00 and 14:00. No new order from two minutes before to two minutes after. If you can see the ladder, compare the waiting contracts on the first five prices with ten minutes earlier. Half or less? Stay out. (The two minutes and the half are my rules of thumb, not tested.)
- **This is for trades you make by hand. Leave the bots alone.** The noise band often enters at exactly 10:00, and its test includes those trades. Even if every one of those fills were 5 points worse, its average would only fall from +0.16R to +0.14R.
- Lucid [allows news trading](https://support.lucidtrading.com/en/articles/11404728-other-trading-activities) on the Flex account. So this is your choice, not their rule.

**5. Know what being in a hurry costs.**

- Every market order pays the gap between the best buyer and the best seller. On 5 March 2024 that gap on NQ was one tick 57-66% of the time during the day, but only 23-32% of the time in the night and early morning ([NQ study](https://github.com/sharifndlovu123/trading-ict)) [R]. So hurry costs more at night.
- In Taiwan, where researchers could see every account, "virtually all individual trading losses can be traced to their aggressive orders" ([Barber and others](https://ideas.repec.org/a/oup/rfinst/v22y2009i2p609-632.html), quoted in the [retail study](https://github.com/gallicchiod/retail-futures-edge-study)) [R]. Every market order needs a reason.

### 6.2 The claims that failed our test

How to read z: from +2.8 up I would believe the claim. Around 0 the signal makes no difference. Below 0 the trades *without* the signal did better. Full numbers in section 4.2 [O].

| What the videos say | What we found | z on Bitcoin / Ether |
|---|---|---|
| "Delta turns positive at the low, buyers are back" (2) | Same result with and without it | -0.5 / +0.5 |
| "New low in price, no new low in CVD, so it turns" (3) | A little less bad, still a loss | +0.8 / +0.4 |
| "Heavy selling is absorbed at the level" (1) | Not proven, and no profit | +0.7 / +0.2 |
| "The push is exhausted" (4) | Opposite answers on the two coins | +1.7 / -1.4 |
| "The footprint shows the exhaustion" (4F) | A little worse than without it, could be luck | -1.4 / not tested |
| "Trapped traders must get out, so price flies back" (6) | Did **worse** when order flow confirmed it, on both coins | -0.7 / -2.4 |
| "Stacked imbalances show strong hands" (5a) | Same as any other big candle | +0.1 / not tested |
| "Buy the retest of the stack" (5b) | Loses 0.12R per trade | -1.5 / not tested |
| "Only take the breakout if delta agrees" (7, 8, 9) | Opposite answers on the two coins. The price move does it alone | -0.2, +0.5, -0.9 / +1.3, -2.5, +1.5 |
| "80% of the time price crosses the value area" (10) | Delta did not help. Others count 25% to 62%, not 80% | +0.5 / -0.8 |

**Not tested by us:** big prints (11, 12), low-volume prices with real volume (14), the live order book, and everything on real NQ order flow.

### 6.3 Three things I would bet on

**1. On Nasdaq, the side that wins the first hour and holds it tends to keep going (rule 8, price alone).**
- Why: it earned money in our 12-year Nasdaq test, on both coins before costs, and in somebody else's test on data he had not touched before.
- How sure: fairly sure that it is real. Also sure that it is small: about +0.06R per trade after costs, and it lost on the S&P, gold and oil.
- Use: at most as a small extra next to your two bots, the noise band (NM) and the volatility breakout (VB). Alone it is far too slow for an evaluation. About 30 trades in two months at +0.06R make +1.8R. With $150 at risk per trade that is about $270, and you need $1,250.
- Its good and bad days are mostly not the good and bad days of your two bots (correlation 0.23, where 1 means always the same) [O]. That is the best thing about it.
- What would change my mind: two losing years in a row on new data. One is not enough. With an edge this small, about one year in four loses even if the edge is real [O].

**2. You can guess *when* a big move is likely. You cannot guess *which way*.**
- Why: in the largest study I read, "when" was right far more often than chance on new Nasdaq data (0.886, where 0.5 is a coin flip and 1 is perfect). Direction was no better than a coin. Nearly all of the "when" came from the clock and from recent volatility, not from order flow ([retail edge study](https://github.com/gallicchiod/retail-futures-edge-study)) [R].
- Use: to skip dead days or to trade smaller, for example with Scout's idea "trade breakouts only when a big move is likely" (`strategies.md`). Never as an entry.
- How sure: medium.

**3. If delta helps anywhere on NQ, then as a filter on trades that already make money (rule 21).**
- Why: everything that tried to use order flow as the *reason* for a trade failed. As a filter it failed on the coins too, but nobody has shown it for your two bots on real NQ data.
- How sure: not very. I would say 1 chance in 5. But the test costs $0, so it is worth doing once.

### 6.4 Five things I would bet against

1. **Reversals because of order flow:** absorption, delta divergence, trapped traders. The most taught, the most tested, and the most often failed.
2. **Stacked imbalances as an entry.** You are buying a big candle with a nicer picture. Waiting for the retest made it worse.
3. **The 80% rule.** It does not reach 80% in any count I found.
4. **Following big prints or "smart money".** You see the size. You do not see who it is or why.
5. **Any single number that promises direction** (VPIN, "imbalance score", "delta strength"), and any video strategy without a full list of trades and costs.

### 6.5 What would prove me wrong

One year of real NQ order flow (section 5, step 2) in which the "yes" pile beats the "no" pile with z of 2.8 or more, in both halves of the year, after costs. And then the same again on a different year (step 3). If that happens, I was wrong, and it would be the best news in this file.

### 6.6 What this means for you

- You wanted to learn order flow, test it, and trade it if it passes. **It did not pass.** Do not trade the 25K Flex on order-flow signals.
- Learn it anyway: about 20 hours, free. You will understand why price moves, you will read charts more calmly, and you will not buy a $500 course.
- For the evaluation, the money is where the tests are positive: your noise band, your volatility breakout, and the search for something that works on *different* days than they do. That is Scout's half of the work (`strategies.md`).
