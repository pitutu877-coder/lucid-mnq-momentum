# Trading plan

Written 23 December 2026, last change 28 December. Tested from January 2015 to November 2026, all costs included. The prices are a broker's Nasdaq index, not the futures themselves. On 21 days where we also had the real futures, 30 of 34 trades were the same. A backtest shows what would have happened. It does not promise anything.

## The answer in one minute

1. **Order flow is not proven.** Real buyer and seller volume is free only for Bitcoin and Ether, so we tested twelve setups there. None did better than the price alone. Two small tests on 64 days of real Nasdaq futures found nothing either.
2. **Two simple Nasdaq setups did best:** the noise band and the morning breakout. With one micro contract, replayed at today's price, every year since 2015 made money. But they work only on the Nasdaq.
3. **On the Lucid 25K Flex (40%) they can pay, but not in two months and not safely.** With one evaluation ($53) expect a payout about 1 time in 5. With up to three, bought one after the other ($160), a little less than every second time, within six months. So the most likely end of a single evaluation is that the $53 is gone.
4. **The backtest itself looks better:** 35 and 71 out of 100. We do not plan with that. A strategy almost always earns less after it was found, so we count only half of its edge (what it earns beyond luck).
5. **The next step is practice,** for free. After that look at the news, because a monthly fee may be coming, and then decide. The steps are below, under "How to start".

## Common mistakes

- **"A payout two months after buying."** That needs luck: 11 to 18 times out of 100 with one evaluation. Nothing we tested gets there more than half the time, not even with bigger bets and several accounts. If you plan for two months, you will start betting too big in week seven and lose the account.
- **"A good pass rate means we go."** Passing is not the goal. Without any edge you still pass 1 evaluation in 3. And of those that pass, only about half ever reach a payout. The payout is what counts.
- **"Order flow will be the edge."** Nobody has shown that, and our own tests say no so far, also the two on 64 days of real Nasdaq order flow. Learn it for free to read the market better. Do not trade it yet.
- **"Profitable and sustainable."** With one 25K account this is a few hundred dollars in half a year if it goes well. It is a cheap school, not an income. Income only becomes a topic after several payouts, with money the market gave you.
- **"Two or three dead accounts mean the strategy has died."** Even when it works, the first two accounts bring nothing in 59 of 100 cases, the first three in 45. What really kills accounts is size. From 16 November to 18 December 2026 the setups made money, and still the old bot modes with $300 to $650 a trade lost 53 of 60 evaluations. The one-micro modes lost none of 30 on the same days, and over the whole of 2026 about 40 of 100 instead of 64. And do not stop because of a losing stretch: after one, our setups did not get worse.

## How to start

1. **Buy nothing yet.** Two weeks of practice cost nothing. And look at the first point under "What speaks against this plan" before you pay: a monthly fee may be coming.
2. **Install the bot** (four steps under "What we trade") in NinjaTrader 8.1 or newer. The free version is enough, bots run in every plan. Do not put real money into a NinjaTrader account: without a real trade it costs $35 a month. In Windows, switch off sleep mode and restarts in the evening, in every power plan.
3. **Practise on the account that starts with DEMO, not on Sim101.** DEMO lives on NinjaTrader's server, and a Lucid account is connected in the same way. Give it the size of the evaluation: NinjaTrader's website > Dashboard > Settings > Accounts > Modify Balance. You type in the difference, so -25000 if it shows $50,000. With any other balance than $25,000 the bot thinks the evaluation is already over and does not trade.
4. **Ten trading days** in the mode **OneMicroDriveEval** (the plan plus setup 3, the opening drive). NinjaTrader gives new users live prices for 14 days, so do not start them over holidays. Are they used up? Then prices come ten minutes late and you take Sim101, because it fills orders at the prices on your chart (Control Center > Accounts > right-click Sim101 > Edit Account > Initial cash 25000, then Reset). Do not buy live prices for it.
5. **Do not judge the profit, judge the machine.** Checks at the right times, a stop on every trade, never two positions, flat at 16:00. Once, during an open trade, pull the network plug of the PC. Look at DEMO in NinjaTrader's phone app: is the stop still there? Close the trade there. Then restart the PC and start the bot again. And watch for one opening drive: at 09:45 the bot opens one micro, the stop is visible, the breakout orders are gone, and at 16:00 it is out.
6. **Then decide.** You must be 18 or older: Lucid's terms demand it, and Lucid checks your ID before the first payout. An account in someone else's name is no way out, trading for others is forbidden there. Were the two weeks fine, and is there no news that simulated accounts have to pay for live prices? Then buy one evaluation. Only one. **Which mode?** OneMicroDriveEval if DEMO has shown at least one clean opening drive. OneMicroEval if none came, which happens about one time in three, or if something looked odd. After six months the odds are the same. Connect it as described in `ninjatrader/SETUP.md`. Ten days bring about eleven trades, and one time in four no breakout among them. Then watch the first breakout on the real account from start to finish.
7. **Learning order flow** can go on beside it, for free: the weekly path in `research/orderflow.md`. Only look, do not trade by hand in the bot's account.

## What we trade

One micro Nasdaq contract (MNQ). One position at a time. Never more, also not after a loss. All times are New York.

**Setup 1, noise band.** Every half hour from 10:00 to 15:30.
- The normal range: how far the price is usually away from its 09:30 open at this time of day, average of the last 14 days. Add it to the higher of today's open and yesterday's close. Subtract it from the lower one.
- Price above the range and above VWAP (the average price of the day, weighted by volume): buy. Below the range and below VWAP: sell.
- Stop 0.25% away, about $140. Out when a later half-hour check finds the price back inside or across VWAP, at the latest at 16:00.

**Setup 2, morning breakout.** 09:35 to 10:35.
- Take half of yesterday's range (09:30 to 16:00, high minus low). Buy stop that far above today's open, sell stop that far below.
- The first one that is hit is the trade. Stop back at the open, target the same distance further.
- No breakout trade when yesterday's range was more than 1% of the price. The stop would be too expensive.

**Setup 3, opening drive** (only in the modes with "Drive"). 09:45, about three times a month.
- From 09:30 to 09:44 the price never goes more than 0.05% against the open, and at 09:45 it is at least 0.15% away from it. Go with it.
- Stop just behind those 15 minutes, no trade if that costs more than $280. Out at 16:00.
- In these modes the breakout may trigger until 15:00 instead of 10:35.
- It makes the answer come sooner, not better. The numbers are under "The odds".

**Let the bot do it.** By hand you would sit at the screen from 09:30 to 16:00, and entering five minutes late already costs about a quarter of the profit.

1. Copy `ninjatrader/LucidFAST.cs` into `Documents\NinjaTrader 8\bin\Custom\Strategies` on your PC and replace the old file. You need version 4.7: it has the modes for this plan, and the old modes are locked.
2. In NinjaTrader: New > NinjaScript Editor, press F5. The list at the bottom must show no errors. If it does, do not use the bot.
3. New > Chart: **MNQ 03-27, 1 Minute**, trading hours "CME US Index Futures ETH", 60 days to load.
4. Right-click the chart > Strategies > LucidFAST > Add. Set three things (one of the two modes, account, start balance), leave everything else as it is, tick Enabled:

| Setting | Evaluation | Funded account |
|---|---|---|
| Mode with the opening drive | **OneMicroDriveEval** | **OneMicroDriveFunded** |
| Mode without it | **OneMicroEval** | **OneMicroFunded** |
| Account | your evaluation | your funded account |
| Account start balance | 25000 | 25000 |

In these modes the bot always trades one micro, risks at most $280 per trade and stops for the day at a loss of about $550.

**Look at the mode every time you add the bot.** The old modes (Eval, EvalHighPass, FundedSafe and so on) are still in the list, but locked: the bot then places no orders and writes that into New > NinjaScript Output. Leave "Unlock the old modes" unticked. They risk up to $600 on one trade, and your account has only $1,000 of room. If there is no such box, you still have an old version. Look at the bars too: NinjaTrader sometimes saves 5 minutes instead of 1, or only 5 days instead of 60, without telling you.

We ran this exact bot file on the prices of all twelve years (`desk/botcheck.py`). With the plan's settings about 95 of 100 trades are the same as in the backtest, and the payout odds come out the same. The two weeks of practice then test your PC, the live prices, the bot and, with DEMO, the kind of connection. They do not test the Lucid account itself. So watch the first three real trades yourself: right account, one micro, stop visible.

## The account, step by step

**Buy:** LucidFlex 25K, 40% consistency, daily loss limit ON, about $53 with Lucid's own code. Take the version **TDV/NT** (Tradovate and NinjaTrader), not Rithmic: your bot runs in NinjaTrader, and a change afterwards goes only through Lucid's support. The 50% version costs $5 more and changes the odds by about one point, so it is not worth it. Do not pay for "limit OFF" either. Look at Lucid's list of blocked countries first (`research/lucid_rules.md`, section 11). We read Lucid's rules on its own help pages on 23 December, only the price comes from other sites.

**You set nothing from day to day.** At 09:30 the bot reads your balance and decides at which profit the day ends. This is what it does, so that you can check it:

| Phase | Balance in the morning | The day ends at |
|---|---|---|
| Evaluation | up to $25,750 | +$500 |
| Evaluation | above $25,750 | what is missing to $26,250, rounded up to the next $50 |
| Funded | below $25,400 | no limit |
| Funded | $25,400 or more | +$150 |

- **Why +$500:** no day may be more than 40% of the profit. $500 is exactly 40% of $1,250.
- **Passed:** the bot stops by itself. Never trade a passed evaluation. When the funded account is there, add the bot to it with OneMicroDriveFunded or OneMicroFunded, the same kind as before.
- **Payout:** the bot stops when the balance is $26,000 or more and you have five days of $100 or more. Then ask for the payout on Lucid's page, after 16:05 or the next morning, never while a trade is open. Lucid stops the account for the rest of the trading day in which you ask, and you cannot take the request back. The first payout is about $500, and $450 of it is yours, usually within two business days. When the money has left the account, the bot goes on by itself after a day of rest.
- **Lucid counts the days, not the bot.** If Lucid shows fewer good days than the bot, the bot would wait forever. Then switch it off, delete the file with your account's name in `Documents\NinjaTrader 8\LucidFAST_state`, and switch it on again.
- **After a payout** the loss line jumps to $25,100. Only about $400 of room is left. That is normal, just keep going with the same size. What to do with the money: see "After a payout" below.
- **Moved to live:** Lucid does this after the fifth payout from one account, or earlier if it wants to. Every account with a payout then becomes a live account with $0 and $1,000 of room, and all your other accounts are closed. You have 24 hours to choose between live and a cash-out. By Lucid's own text the cash-out is half of a balance that starts at $0, so take live. First ask Lucid whether live prices then cost you a monthly fee. The bot has no mode for live accounts.
- **Never** hold opposite positions in two accounts, also not in different index futures. Lucid sets both accounts back to the day before, and closes them if it happens again. On a live account it is a permanent ban.
- **No trades by hand** in the account the bot runs on. They spend the same $1,000 of room, and closing by hand can confuse the bot. If you want to trade by hand, do it on the simulation account, with two micros at most.

**After a payout: up to three more tries, still one after the other.** When the money is in your bank, put $160 of it into a pot for new evaluations. There is never more than $160 in the pot, the rest is yours. Use up your own three evaluations first, then the pot. Buy only when the running account is lost, and only if no rule under "When to stop" forbids it. This does not bring the first payout sooner. It is no better bet, only more tries. Of 100 first years, with the opening drive and half of our edge:

| | nothing paid, $160 lost | paid | average year | typical year with a payout |
|---|---|---|---|---|
| Every payout is yours | 45 | 55 | +$560 | +$860 |
| Every payout fills the pot | 45 | 55 | **+$810** | **+$1,500** |

The pot makes 26 of these years better. It makes 23 worse, by $160 at most. With pure luck 66 instead of 45 years end with the $160 lost.

**Never two accounts at the same time.** The same bot makes the same trades in both. That is one bet with double the money, not two chances. And do not buy one in advance: Lucid deletes an account after 30 days without a trade.

**Your day, ten minutes in total:**
- **09:15:** PC on, NinjaTrader connected, bot enabled in the Strategies tab. After a rejected order NinjaTrader switches the bot off. Find out why before you switch it on again.
- **09:31:** read the line the bot writes (New > NinjaScript Output): right balance, "one micro", the profit at which the day ends. On US holidays it says HOLIDAY and stays out.
- **Until 16:00:** hands off. The PC stays on, sleep mode is off.
- **16:05:** no open position? Write down the balance and the trades.

**When something goes wrong:**
- **PC or internet dead during a trade.** The stop stays in the market, but nobody closes the trade in time. Open the Tradovate app and use "Exit at Mkt & Cxl" (on the phone it may be called "Cancel & Exit All"): it closes the position **and** deletes the stop. A forgotten stop opens a new trade when the price gets there. Start the bot again only when you see no position and no orders. Log in to the app once before your first real trade and find the button.
- **New contract four times a year.** On Monday 15 March 2027, before 16:00 and without an open position, change the chart from MNQ 03-27 to MNQ 06-27. Then again on the Monday before the third Friday of June, September and December.
- **Clock change.** For two weeks in March and one week around 1 November Europe is one hour closer to New York. The bot follows New York by itself.

**Do not help the bot.** This is what it costs, in payouts within six months out of 100, in the backtest:

| | one evaluation | up to three |
|---|---|---|
| The bot alone | 35 | 71 |
| You miss every fifth trade | 32 | 61 |
| You move the stop to the entry price once a trade is $70 in profit | 33 | 47 |
| You stop for the day after one losing trade | 30 | 46 |
| You take the profit at $200 | 23 | 45 |

## The odds

| | passed | first payout within 2 months | 3 months | 4 months | 6 months | average after 6 months |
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

"Passed" for two or three means that at least one passed.

These are the friendliest numbers for half of our edge. The red team rebuilt everything on its own and got 20 and 45 instead of 23 and 50. Nobody knows the edge exactly: with one evaluation anything from 8 to 30 out of 100 is possible, with three anything from 22 to 63.

**With the opening drive: sooner, not better.** Half of our edge, out of 100:

| | paid within 2 months | 3 months | 6 months | all money lost within 3 months |
|---|---|---|---|---|
| 1 evaluation | 11 | 19 | 23 | 73 |
| 1 evaluation, with the drive | **15** | **21** | 23 | 75 |
| up to 3 | 13 | 27 | 50 | 15 |
| up to 3, with the drive | **19** | **35** | 53 | 21 |

It trades more often, so both the payout and the end come sooner. About half of that speed, or more, would also come from a coin toss at 09:45. In 2015 to 2020, years nobody had used to find it, it added almost nothing. The red team counts it at 40% of its edge and gets 18, 32 and 49 for three evaluations. So use it for the speed, not for the hope.

**In money, with half of our edge:**
- One evaluation: 77 times out of 100 the $53 is gone. Up to three: about every second time you get nothing and are down as much as $160.
- If a payout comes, it stays at one in half of the cases, about $485 for you. $900 or more happens 11 times out of 100 with one evaluation and 28 times with three.
- The averages in the table look good only because a few accounts get paid several times. Counting the first payout alone they are +$64 with one evaluation and +$132 with three. The middle case is a loss: -$53 with one, about -$106 with three.

**One payout does not prove that you can trade.** Look at the last two rows: luck gets paid too.

## What speaks against this plan

You should know this before you pay anything.

- **A monthly fee may be coming.** Today live prices cost you nothing at Lucid, because you count as a private user. Professional users pay $112 a month for the exchange we need. From 1 March 2027 that exchange, the CME, counts everyone who shares profits with a firm as professional. It has not said whether that includes simulated accounts like yours. Lucid's COO says nothing is changing, and another firm, Top One Futures, promises to keep its simulated accounts free. Both earn money with evaluations, so this is a good sign, not a promise. If you buy in mid-January and have to stop on 1 March, your chance of a payout falls from 23 to 4 out of 100. If the fee comes only in July or not at all, nothing changes. Hurrying does not help: bought today, it would be 12 out of 100 in the bad case. Changing the firm does not help either: at Top One Futures our trades would reach 17 out of 100 at best, for up to $188.
- **It only works on the Nasdaq.** The same two setups earn nothing on the S&P 500 and lose money on the Dow and the Russell. We have no good reason for that. It may be luck that lasted twelve years.
- **It is getting weaker.** The noise band makes four of five trades. Before it was published in mid-2024 it earned $27 a trade, since then $15, and without its best day $5. The breakout did better lately, $42 instead of $13, but that is only 119 trades. Of the single evaluations started in 2025, only 17 of 100 would have been paid. That is why we plan with half.
- **A few good times carried it.** 2018 alone made almost a quarter of twelve years' profit. At the prices of that time 2016 and 2017 lost a little.
- **We tried a lot.** This round alone had about 900 single tests and a map of 8,578 half hours, and an older project had tested 100 strategies before. With so many tries something always looks good by luck.
- **Real people do worse than our table.** Of 100 who start with a prop firm, about 6 to 17 ever see a payout. In our replay pure luck passes 34 of 100 evaluations, but only 17 of 100 at Topstep passed in 2025. So expect less than the table says, not more. Sources: `research/strategies.md`, section 7.

## What it will feel like

- 6 of 10 trades lose. An average win is $256, an average loss $121. **Our whole edge is that 38 of 100 trades win instead of 32.** You cannot feel that from week to week.
- Eight losses in a row happen about twice a year. The longest streak in 12 years was 25.
- One month in three is red.
- A few big days make most of the profit. On 9 April 2025 one trade made $5,851 with one micro. Without that day the last two years were only half as good. An evaluation would have kept $500 of it, because the day ends there. If you skip a day because you are annoyed, it may be that one.
- The worst fall was $4,381 with one micro ($4,595 with the opening drive, which otherwise feels the same). The account allows $1,000. So losing an evaluation is part of the plan, not a mistake you made.

## When to stop

Write every trade down, simulated or real.

1. **Budget: three evaluations, $160. Then it is over.** With half of our edge all three are gone without a payout about 4 times out of 10. After that only from the pot, so only with money that Lucid has paid you ("After a payout"). Do not talk yourself into it with a few good months: to tell half of our edge from luck you need about 2,000 trades, seven years.
2. **After every 100 trades** (about four months): if the total is below zero, no new purchase until it is above zero again, also not from the pot. With our full edge that happens 16 times out of 100, with half of it 33 times, with none 56 times. The first three evaluations are usually bought before that. Only the budget protects you there.
3. **A fall of more than $4,400 from the highest point** of the total ($4,600 with the opening drive): the plan is over, and what is in the pot is yours. That has not happened in 12 years. A dead strategy gets there within a year about every second time.
4. **You changed the size, skipped trades or closed early** more than twice in a month: back to simulation for two weeks, and no purchase in that time. Then the backtest no longer describes what you do.
5. **Lucid wants a monthly fee for live prices from you:** do not pay it. Then the plan is over, also in the middle of an account.

Only money you can lose. No rent, no loans, no family money.

**Where does an account stand?** This prints the odds from any balance, also with bigger bets, so that you see what they would do:

```bash
python3 desk/odds.py eval 24310 top=25250
```

24310 is the balance now, 25250 the highest balance at the end of any day. The loss line it prints must be the one Lucid shows.

## On the bench

- **Early dip:** Nasdaq below yesterday's 16:00 close at 06:30, buy, sell at 07:30. Strong for eleven years, but it has lost money since April 2026. Simulation only. It comes in when its last 60 signals made money.
- **Two accounts side by side:** a little more on average (+$900 instead of +$810 after a year), but it is the same bet twice. Not before two payouts, and only when Lucid has told you at which total of payouts it moves you to live. Then at most one new account a month, and every trade counts once in the stop rules.
- **Two contracts in the evaluation:** faster, 29 instead of 19 of 100 are paid within two months. But 45 instead of 20 have lost all three evaluations within three months, and after a year 49 instead of 54 are paid. Not with your first $160.

## What did not work

About 40 other ideas in this round, one setting each, same data: VWAP fades, gap plays, value area, opening ranges on gold, crude and the S&P, last half hour, news minutes, RSI, zones for the day's high and low, moving averages, squeezes, currencies, overnight drift. The list with numbers and sources is in `research/strategies.md`.

## Check it yourself

```bash
python3 desk/get_data.py
```

```bash
python3 desk/run.py
```

The first line downloads the free price history, the second prints the numbers of this plan. With `year` at the end it prints the table under "After a payout".
