# Lucid Flex rules, checked 2026-12-23

**How this was checked, and its limit.** On 23 December 2026 we opened 28 pages of Lucid's help centre (`support.lucidtrading.com`) and compared this file with them. All numbers in our simulator are confirmed there. Every quote from the help centre stands there word for word; where a row also quotes another site, it names that site. Lucid's main site (`lucidtrading.com`: price, FAQ, terms, setup guide) turns automated visits away. Quotes with that link are copies from a search index, some more than half a year old, and the price comes from other sites. Look at the price and the terms once in your browser before you pay.

| Status | Meaning |
|---|---|
| CONFIRMED | Lucid's own text says so |
| CHANGED | Lucid has changed this in the last months |
| NOT FOUND | no text from Lucid; best third-party source or the inference is named |

## 1. Easy to get wrong

1. **Daily loss limit:** no longer a fixed part of Flex. Since October 2026 it is switched on or off at checkout. ON is cheaper. It is a pause until the next session, not a lost account.
2. **Price:** about **$53.20** (list $76, 30% code) instead of $45.50. Third-party sources only; Lucid's Flex price was not readable.
3. **A payout request moves the max-loss line to $25,100 at once.** After a first $500 payout only **$400** of room is left.
4. **Going live** can happen after the *first* payout, at Lucid's discretion. Five payouts is the maximum, not a promise.
5. **Account limits count per household**, not per person.
6. An account is deleted after 30 days without a trade, a lost evaluation 30 days after the loss unless it is reset; minimum 3 trading days (40%) or 2 (50%); no time limit; missing the 4:45 PM cutoff is not a failed account.
7. **Asking for a payout stops trading** on that account until the end of the trading day (18:00 to 17:00 New York), when the request comes during the session. The money leaves the account within minutes after approval. A request cannot be cancelled.
8. **Live prices are free only for private users.** Professional users pay $112 per exchange and month. From 1 March 2027 this could hit everyone with a profit split. Lucid's COO says nothing is changing. (Sections 10 and 11.)

## 2. LucidFlex 25K: evaluation

| # | Item | Value | Status | Exact quote | URL |
|---|---|---|---|---|---|
| 1 | Profit target | $1,250 | CONFIRMED | table row of the 25K: $25,000, $1,250, $1,000, "40% (50% with add-on)", "2 mini or 20 micros" | [Evaluation](https://support.lucidtrading.com/en/articles/12945790-lucidflex-evaluation-account) |
| 2a | Max loss | $1,000, trails the highest end-of-day balance | CONFIRMED | "LucidFlex evaluation and funded accounts use an End-of-Day Drawdown (EOD Drawdown) system to calculate the Max Loss Limit (MLL)." | [Drawdown](https://support.lucidtrading.com/en/articles/12945815-lucidflex-drawdown) |
| 2b | Trail ends, line locks | trail ends at $26,100, line stays at $25,100 | CONFIRMED | "Once your account exceeds the Initial Trail Balance, the MLL locks and no longer moves." | [Drawdown](https://support.lucidtrading.com/en/articles/12945815-lucidflex-drawdown) |
| 2c | Touching the line | account lost | CONFIRMED | "if your account balance reached the MLL, your account will be breached" | [Drawdown](https://support.lucidtrading.com/en/articles/12945815-lucidflex-drawdown) |
| 2d | Do open losses during the day count? | assume **yes** | **NOT FOUND** for Flex | The Flex page only says "account balance" (2c), which could also mean closed trades. LucidDaily page: "Reaching the MLL at that point will result in a hard breach" (during the session). Third party on Flex: "EOD describes when the floor moves; it does not create an intraday recovery window after the floor is reached." One site says the opposite: "Intraday unrealized swings do not breach". | [LucidDaily limit](https://support.lucidtrading.com/en/articles/16085900-luciddaily-daily-loss-limit), proptradingvibes.com, fundedwiki.com |
| 3a | Daily loss limit | optional, chosen at checkout, for evaluation and funded, cannot be changed later | **CHANGED** (was: $600 for all) | "Once selected, these settings cannot be changed for an active account." / "choose Daily Loss Limit OFF if you want more flexibility and don't mind paying a premium for it" | [Customization](https://support.lucidtrading.com/en/articles/16226050-lucidflex-customization) |
| 3b | What a hit does | locked out until the next session, account survives | CONFIRMED | "the DLL is a soft breach, so if you hit it you will simply be locked out until the next trading session" | [Customization](https://support.lucidtrading.com/en/articles/16226050-lucidflex-customization) |
| 3c | Amount on 25K Flex | $600 | NOT FOUND on a Flex page | The Flex pages say only "Optional". Third party (bestprops, 11 December): $600, fixed. Lucid's own page shows $600 for LucidDaily 25K. | [bestprops](https://bestprops.com/lucidflex-rules-payouts/), [LucidDaily limit](https://support.lucidtrading.com/en/articles/16085900-luciddaily-daily-loss-limit) |
| 3d | Do open losses count, are positions closed? | assume **yes** to both | **NOT FOUND** | Lucid only says: "you will be restricted from placing additional trades until the next trading session, provided your account has not been liquidated" | [LucidDaily limit](https://support.lucidtrading.com/en/articles/16085900-luciddaily-daily-loss-limit) |
| 3e | Does it still apply above $26,100? | assume **yes** | **NOT FOUND** | The help centre is silent on Flex. bestprops reports the label "Below Initial Trail" on Lucid's pricing card, which could mean that it ends there. On LucidPro it changes: "Once the account closes above the Initial Trail Balance, the Fixed DLL is replaced by the LucidScale DLL." | [LucidPro limit](https://support.lucidtrading.com/en/articles/12890122-lucidpro-daily-loss-limit), [bestprops](https://bestprops.com/luciddaily-rules-payouts/) |
| 4a | Consistency formula | best day / total profit, at most 40% (50% with add-on) | CONFIRMED | "Largest Single Day Profit / Account Profit = Consistency Percentage" / "your Consistency Percentage must be 40% or less to be eligible to upgrade to a LucidFlex funded account" | [Consistency](https://support.lucidtrading.com/en/articles/12945805-lucidflex-consistency-percentage) |
| 4b | Target reached but above 40% | keep trading until it fits | CONFIRMED | "you would keep trading until your largest day is back within it" | [Consistency](https://support.lucidtrading.com/en/articles/12945805-lucidflex-consistency-percentage) |
| 4c | Rounding | none stated for 40%. For 50% only, a table shows a cushion up to 52% ($650 instead of $625) | NOT FOUND for 40% | "This is merely an example table based on hitting exactly 50% of your profit target." | [Consistency](https://support.lucidtrading.com/en/articles/12945805-lucidflex-consistency-percentage) |
| 5a | Minimum days | 3 (40%), 2 (50%) | CONFIRMED | "pass in as few as 3 days with 40% consistency, or 2 days with the 50% consistency add-on" | [Evaluation](https://support.lucidtrading.com/en/articles/12945790-lucidflex-evaluation-account) |
| 5b | Time limit | none | CONFIRMED | "one-time fee, no monthly rebilling, take as long as you need to pass" | [Evaluation](https://support.lucidtrading.com/en/articles/12945790-lucidflex-evaluation-account) |
| 5c | Inactivity | 30 calendar days without $1 of profit or loss = deleted | CONFIRMED | "Accounts that have not been traded resulting in at least a net profit or loss of 1$ within 30 calendar days will be deemed abandoned" / "All breached accounts will be automatically deleted after 30 days if not reset." | [Inactivity](https://support.lucidtrading.com/en/articles/11404632-inactivity-policy) |
| 6 | Max size | 2 minis or 20 micros, no scaling | CONFIRMED | "There is no scaling plan in the LucidFlex evaluation phase." | [Scaling](https://support.lucidtrading.com/en/articles/12945808-lucidflex-scaling-plan) |
| 7a | Price today | limit ON: **$53.20** (40%), $58.10 (50%). OFF: $67.90 (40%), $77.70 (50%). List $76 | **CHANGED** (was $45.50 / $50.40) | No Flex price on a readable Lucid page. Checkout test of 14 December: $76.00 to $53.20. | [bestprops](https://bestprops.com/lucidflex-rules-payouts/), [propfirmtrader](https://propfirmtrader.com/offers/lucid-trading) |
| 7b | Coupon | Lucid's own code, about 30% off | CONFIRMED | "FOR THE BEST DEAL USE CODE : VAULT" | [Homepage](https://lucidtrading.com/) |
| 7c | Reset | about $53 (same settings), bought in the dashboard, back to the starting values. Codes do not lower it | how it works: CONFIRMED; price: third party | "A reset returns the account to its original starting conditions, including balance and risk parameters." / "Resets are not automatic or free." | [Fees](https://support.lucidtrading.com/en/articles/11404620-simulated-account-fees), [bestprops](https://bestprops.com/lucidflex-rules-payouts/) |
| 7d | Activation fee, subscription | none, one payment | CONFIRMED | "No activation fees to upgrade to funded account" / "all of our accounts are a one-time fee, we do not have monthly subscriptions for trading accounts" | [Evaluation](https://support.lucidtrading.com/en/articles/12945790-lucidflex-evaluation-account), [FAQ](https://lucidtrading.com/general-faq/) |
| 7e | Fee for live prices | none for private users ("non-professional"), with Tradovate/NinjaTrader and with Rithmic. Professional users: $112 per exchange and month, we need one exchange (CME). The order book (Level 2) costs extra, a review saw $13 for CME and $39 for all in the shop ([bestprops](https://bestprops.com/best-prop-firms-for-order-flow-traders/)). Option flow is not part of any feed there | CONFIRMED, search copy about 10 weeks old | "Traders with a non-professional status do not pay for the exchange data feed." | [Setup guide](https://lucidtrading.com/lucid-setup-guide/) |

## 3. Products, hours, commissions, behaviour (evaluation and funded)

| # | Item | Value | Status | Exact quote | URL |
|---|---|---|---|---|---|
| 8a | Allowed from your list | MES, MNQ, M2K, MYM, MGC, SIL, MCL, 6J, NKD | CONFIRMED | all in the table "Approved Products and Commissions" | [Products](https://support.lucidtrading.com/en/articles/11508978-approved-products-and-commissions) |
| 8b | Not seen in the list | M6E and other micro currencies, ZN and other treasuries, MNG, MHG | not in Lucid's table, so **not allowed** | read in full on 23 December | same page |
| 8c | Crypto futures (MBT, MET) | not allowed | CONFIRMED | "Lucid does not offer crypto products and does not accept crypto as a payment method." | [FAQ](https://lucidtrading.com/general-faq/) |
| 8d | Limit per product | none published for simulated accounts; only the total (10 micros = 1 mini) | NOT FOUND | | |
| 8e | Hours, flat time | 6:00 PM to 4:45 PM New York, flat every day by 4:45 PM | CONFIRMED | "all positions must be closed by 4:45 PM EST, Monday through Friday" / "Trading resumes at 6:00 PM EST, Sunday through Thursday" | [Hours](https://support.lucidtrading.com/en/articles/11404729-allowed-trading-times) |
| 8f | Late position | closed by Lucid, account survives | CONFIRMED | "Holding a position past this time does not result in a failed account" | [Hours](https://support.lucidtrading.com/en/articles/11404729-allowed-trading-times) |
| 8g | Holidays | flat before the early close | CONFIRMED | "On market holidays with altered closing times, all positions must be closed before the market closes, regardless of the usual 4:45 PM cutoff." | [Hours](https://support.lucidtrading.com/en/articles/11404729-allowed-trading-times) |
| 8h | 6 PM through the night to the next afternoon | allowed by the hours page, but see section 7 | conflict | FAQ: "Overnight holding is not permitted on sim accounts (Pro/Flex/Direct) due to the daily maintenance window" | [FAQ](https://lucidtrading.com/general-faq/) |
| 8i | Weekend | never | CONFIRMED | follows from 8e | [Hours](https://support.lucidtrading.com/en/articles/11404729-allowed-trading-times) |
| 8j | News trading | allowed on Flex (on LucidDaily it costs the account) | CONFIRMED | listed as allowed for Flex, Pro and Direct | [Other activities](https://support.lucidtrading.com/en/articles/11404728-other-trading-activities) |
| 9 | Commission **per side** | MES MNQ M2K MYM MCL **$0.50**, MGC $0.80, SIL $1.60, QG $1.30, ES NQ RTY YM NKD $1.75, CL NG QM $2.00, GC SI HG PL $2.30, 6A 6B 6C 6E 6J 6S 6N $2.40, ZC ZS ZW ZM ZL HE LE $2.80. One table for all platforms | CONFIRMED | column "Commission (Per Side)" | [Products](https://support.lucidtrading.com/en/articles/11508978-approved-products-and-commissions) |
| 10a | Hedging | forbidden across your accounts, across people, across firms, also in related products | CONFIRMED | "you cannot go long ES in one account and short NQ in a separate account" | [Hedging](https://support.lucidtrading.com/en/articles/11404734-prohibited-hedging) |
| 10b | Penalty | balance set back one day, loss room not given back, no more payouts during the session. Repeated: accounts closed. Live: permanent ban | CONFIRMED | "After repeated offenses all involved accounts will be breached and you may be permanently restricted" / "the associated accounts will be reset to prior days balance. Despite the balance reset, this does not reset the total remaining drawdown on these accounts." | [Hedging](https://support.lucidtrading.com/en/articles/11404734-prohibited-hedging) |
| 10c | Microscalping | over half the profit from trades of 5 seconds or less | CONFIRMED | "more than 50% of your profits are generated from trades held for 5 seconds or less" | [Microscalping](https://support.lucidtrading.com/en/articles/11404742-prohibited-microscalping) |
| 10d | Bots, copiers | allowed, you carry every software error | CONFIRMED | "all automated activity must comply with Lucid Trading rules" / "Traders are fully responsible for any software errors, malfunctions, or unintended outcomes" | [Other activities](https://support.lucidtrading.com/en/articles/11404728-other-trading-activities) |
| 10e | "Gambling" or all-in clause | none found. Martingale is "strongly discouraged", not forbidden | NOT FOUND | An older LucidDirect contract (May 2025) forbids "uncommercial activity, an inviable trading strategy" | [LucidDirect PDF](https://lucidtrading.com/wp-content/uploads/2025/05/LucidDirect-Account-Agreement-5-19.pdf) |
| 10f | Number of accounts | 5 funded, 10 in total, **per household** | CONFIRMED, "household" is new | "Up to 5 active funded accounts per household or family." / "Traders may hold a maximum of 10 accounts in total across evaluation accounts and funded accounts." | [Max accounts](https://support.lucidtrading.com/en/articles/11404617-maximum-number-of-accounts) |
| 10g | Someone else trading for you | forbidden | CONFIRMED | "Trade on behalf of others or allow others to trade on your behalf." (list of prohibited uses) | [Terms](https://lucidtrading.com/terms-of-use/) |
| 10h | Platforms | NinjaTrader, Tradovate, TradingView (listed as "CQG supported platforms"). Rithmic group: Quantower, Tradesea, MotiveWave, Sierra Chart, Jigsaw, Bookmap, ATAS, MultiCharts | CONFIRMED | "All listed platforms work with all Lucid account types." The shop sells each account in two versions, [TDV/NT](https://www.lucidtrading.com/product/lucidflex-25k-nt_tdv/) and [Rithmic](https://sb1.lucidtrading.com/product/lucidflex-25k-rithmic/) (search copies). **Our bot needs TDV/NT.** Changing it later goes only through support ([wayofthetrader](https://wayofthetrader.com/education/prop-trading/rithmic-vs-tradovate-prop-firm-data-feed), third party) | [Platforms](https://support.lucidtrading.com/en/articles/11404614-lucid-trading-supported-platforms) |
| 10i | Connecting NinjaTrader | first log in once at trader.tradovate.com with the login from Lucid's dashboard and sign the market data agreement, then NinjaTrader's connection called **NinjaTrader** (not the old entry Tradovate), account type Simulation. No licence key: NinjaTrader's staff wrote in May 2024 that automated trading runs in every plan from version 8.1 on ([forum](https://forum.ninjatrader.com/forum/ninjatrader-8/platform-technical-support-aa/1303102-current-nt-subscription-options)) | third party, four guides agree | Lucid's own setup guide (search copy) also starts with the Tradovate login | [affordableindicators](https://affordableindicators.com/ninjatrader-help/connect-lucid-trading-to-ninjatrader-tradovate/), [wayofthetrader](https://wayofthetrader.com/education/tools/ninjatrader-8-lucid-tradovate-setup), [damnpropfirms](https://damnpropfirms.com/trading-guides/ninjatrader-8-setup-prop-firms/), [crosstrade](https://crosstrade.io/docs/getting-started/prop-firm-connection-guide), [Lucid setup guide](https://lucidtrading.com/lucid-setup-guide/) |
| 10j | High-frequency trading | forbidden. Our bot places a few orders a day | CONFIRMED | "submitting and executing a high volume of trades within extremely short time frames" | [HFT](https://support.lucidtrading.com/en/articles/11404736-prohibited-high-frequency-trading) |

## 4. LucidFlex 25K: funded

| # | Item | Value | Status | Exact quote | URL |
|---|---|---|---|---|---|
| 11a | Start, max loss, lock | new start at $25,000, same $1,000 line, same lock at $25,100 | CONFIRMED (the start balance itself is inferred from the table) | same quotes as 2a and 2b | [Drawdown](https://support.lucidtrading.com/en/articles/12945815-lucidflex-drawdown) |
| 11b | Daily loss limit, consistency, buffer | limit as bought; no consistency rule; no buffer | CONFIRMED | "LucidFlex funded accounts have an optional Daily Loss Limit, no consistency rule and no payout buffer." | [Funded](https://support.lucidtrading.com/en/articles/12945795-lucidflex-funded-account) |
| 11c | Max size | profit $0 to $999: 1 mini or 10 micros. From $1,000: 2 minis or 20 micros | CONFIRMED | "The scaling plan updates at the end of each session, so your limits will not update in real-time throughout the day." / "Since payouts reduce your simulated balance, your scaling tier may adjust downward to reflect the updated profit level." | [Scaling](https://support.lucidtrading.com/en/articles/12945808-lucidflex-scaling-plan) |
| 12a | Payout days | 5 separate days of $100 or more, not said to be in a row, start again after each payout | CONFIRMED | "Traders must earn at least the minimum required profit on 5 separate days during the payout cycle." / "The minimum profit on trading days reset and must be earned again after every approved payout." | [Payouts](https://support.lucidtrading.com/en/articles/12945796-lucidflex-payouts) |
| 12b | Profit in the cycle | above zero | CONFIRMED | "Traders must have positive net profit (even just $1) during each payout cycle in order to request a payout." | [Payouts](https://support.lucidtrading.com/en/articles/12945796-lucidflex-payouts) |
| 12c | Size of a payout | 50% of the profit, minimum $500, maximum $1,000, the same for payouts 1 to 5. So the first needs +$1,000 | CONFIRMED | "50% of Profit up to $1,000" / "Minimum payout request: $500" / "the maximums here do not scale up with more payouts" | [Payouts](https://support.lucidtrading.com/en/articles/12945796-lucidflex-payouts) |
| 12d | Split | 90 / 10 | CONFIRMED | "All LucidFlex funded account payouts are split 90% to the trader and 10% to Lucid Trading." | [Payouts](https://support.lucidtrading.com/en/articles/12945796-lucidflex-payouts) |
| 12e | Line after a request | jumps to $25,100 | **CONFIRMED** | "Once you request a payout from LucidFlex, your MLL automatically adjusts to the Locked MLL Balance." | [Drawdown](https://support.lucidtrading.com/en/articles/12945815-lucidflex-drawdown) |
| 12f | Trading while a request is open | risky | CONFIRMED | "If you take a trade before your payout is processed that drops your balance below the required amount, your request may be denied." | [Payouts](https://support.lucidtrading.com/en/articles/12945796-lucidflex-payouts) |
| 12g | Payouts during the session | only with the limit ON, and then **no more trading that day** | CONFIRMED | "After requesting an intraday payout, trading on your funded LucidFlex account is paused until the end of the trading day." / "Keep the Daily Loss Limit On and your funded account can request payouts during the trading session, from profit made that session (6:00 PM to 3:45 PM ET)." | [Customization](https://support.lucidtrading.com/en/articles/16226050-lucidflex-customization) |
| 12h | Until live | at most 5 payouts, earlier at Lucid's discretion after at least one | **CHANGED** (was: after 5) | "Traders may take up to 5 payouts from each LucidFlex account after which they will be moved live." / "All live transitions occur at the discretion of the Lucid risk team." Earlier for: "being paid out a significant amount of capital lifetime" (all accounts together, no number given), "exceptional performance in sim funded", or if "previously been moved live" (read again on 26 December) | [Payouts](https://support.lucidtrading.com/en/articles/12945796-lucidflex-payouts), [Live](https://support.lucidtrading.com/en/articles/16558826-new-live-structure) |
| 12i | What live means | starts at $0 with $1,000 of room (25K), no daily limit, locks at +$100, 90 / 10. All accounts with a payout move together, **all other simulated accounts are closed** | CONFIRMED | "Traders receive one live account per eligible funded account" / "Each funded account must have received at least one payout to qualify" / "All simulated prop accounts are closed when a trader is moved live, or opts out of trading live via cash-out." A funded account without a payout gets its price back if at least half of the room is left. "If you are not comfortable with evaluations being closed, do not keep evaluations in reserve." New evaluations two weeks after the live account is lost | [Live](https://support.lucidtrading.com/en/articles/16558826-new-live-structure) |
| 12j | Cash-out instead of live | "50% of a traders live starting balance", 90 / 10, decide within 24 hours | CONFIRMED | "If no choice to cashout is made within 24 hours of receiving the move to live email, your accounts will automatically move to Live." | [Live](https://support.lucidtrading.com/en/articles/16558826-new-live-structure) |
| 12k | Live and your household | nobody else at home may then trade simulated accounts | CONFIRMED | "If one household member is trading live, others may not trade simulated accounts." | [Live](https://support.lucidtrading.com/en/articles/16558826-new-live-structure) |
| 13a | Payout speed | gone from the account within minutes after approval, with you after up to 2 business days. A request is final | CONFIRMED | "Funds will be deducted from your account within a few minutes." / "disbursed to your payment method within 2 business days" / "Payout requests are final once submitted, they cannot be edited or canceled." | [Payouts](https://support.lucidtrading.com/en/articles/12945796-lucidflex-payouts) |
| 13b | Methods | outside the US: WorkMarket (bank transfer or PayPal), Echlon (instant, being introduced step by step). US: also Plaid | CONFIRMED | "Available for both U.S. and international traders". Fees: NOT FOUND | [Methods](https://support.lucidtrading.com/en/articles/12890325-payout-methods) |
| 13c | Identity check, age | needed before the first payout, 18+ | CONFIRMED | "before we issue a payout or open a live trading account, you must complete identity verification" | [Terms](https://lucidtrading.com/terms-of-use/) |
| 13d | Blocked countries | citizens **or** residents, long list, see section 11. | CONFIRMED | "not eligible to use Lucid Trading services" | [Countries](https://support.lucidtrading.com/en/articles/11404636-restricted-countries) |
| 14a | Evaluation profit | does not carry over | NOT FOUND (inferred from the new start) | | |
| 14b | Time from pass to funded | 5 to 30 minutes | CONFIRMED | "Real-time activation, upgrade to funded account within 5-30 minutes of hitting profit target" | [Evaluation](https://support.lucidtrading.com/en/articles/12945790-lucidflex-evaluation-account) |
| 15 | Several at once | yes: up to 10 evaluations, up to 5 funded, 10 together. Passed ones above 5 wait | CONFIRMED | "Up to 10 active evaluation accounts per household or family." | [Max accounts](https://support.lucidtrading.com/en/articles/11404617-maximum-number-of-accounts) |

## 5. Traps that kill accounts

Most likely first, for a small account with several bots.

1. **The day after the first payout.** The line jumps to $25,100. A $500 request at $26,000 leaves $25,500, so $400 of room and 10 micros. Waiting for +$2,000 leaves $900, but on pure luck it cuts the chance of a first payout within 2 months from 8-9% to 2-5%. Test both with real trades.
2. **The line is probably watched live.** "End of day" describes when the line moves. A trade that touches it at 11:00 and recovers by 16:00 should be counted as a lost account.
3. **A big first day makes the target bigger.** Needed profit = best day / 0.40. A $500 day fits $1,250. A $600 day needs $1,500, an $800 day needs $2,000.
4. **Two bots in opposite directions.** Long MNQ in one account and short MES in another is hedging, also with a family member or at another firm.
5. **Half the size after passing.** 20 micros in the evaluation, 10 in funded until +$1,000 at a session end. A payout can bring the limit back down to 10.
6. **More than $600 of loss in a day** (limit ON) ends the day, probably with open losses counted.
7. **Going live earlier than planned.** After one payout Lucid may move you. Evaluations and funded accounts without a payout are then closed: "do not keep evaluations in reserve". The evaluation price is refunded for a funded account without a payout if at least half its room is left.
8. **Shared home, computer, internet line or VPN.** Limits count per household, and the terms allow payouts to be held for "suspected linked accounts". This is the most common complaint (section 10).
9. **30 days without a trade** deletes the account. One micro trade a month avoids it.
10. **Losing trades between payout request and payout** can cancel the request.
11. **Country and identity check come at the end, the money is gone at the start.** Purchases are not refundable once traded.
12. **Holidays.** Flat before the early close. 24 December is an early-close day at CME; check the exact time.

## 6. Values for the simulator

Profit is measured from the $25,000 start. Times are the New York clock. The keys match `desk/lucid.py`.

```python
EVAL = dict(target=1250,    # profit needed
            mll=1000,       # line starts at -1000 and follows the highest END-OF-DAY balance; it never falls
            lock=100,       # line stops at +100 (end-of-day profit of 1100 or more)
            cons=.40,       # best day <= .40 x total profit; .50 for the add-on version, ignore the .52 cushion
            min_days=3,     # 2 for the 50% version
            max_micros=20,  # all open micros together, 1 mini = 10 micros, no scaling
            dll=600,        # only with the limit ON (= the $53.20 version); pause, not a breach
            price=53.20, reset=53.00)      # limit ON. 50%: 58.10 / 58. OFF: 67.90 / 68 (40%), 77.70 / 78 (50%)
FUND = dict(mll=1000, lock=100, dll=600,   # fresh start at $25,000
            max_micros=((0, 10), (1000, 20)),   # by profit at the PREVIOUS session end; goes down again after losses or payouts
            days=5, day_min=100,           # days with >= +100, not in a row; back to 0 after each payout
            cycle_min=1,                   # net profit since the last payout must be > 0
            share=.5, pay_min=500, pay_max=1000, split=.9,   # first payout therefore needs profit >= 1000
            line_after_request=100,        # the line jumps to +100 at the request
            max_payouts=5, pay_wait_days=2)
FEE_PER_SIDE = dict(MES=.50, MNQ=.50, M2K=.50, MYM=.50, MCL=.50, MGC=.80, SIL=1.60, QG=1.30, ES=1.75, NQ=1.75, RTY=1.75, YM=1.75,
                    NKD=1.75, CL=2.00, NG=2.00, QM=2.00, GC=2.30, SI=2.30, HG=2.30, PL=2.30, FX_6x=2.40, GRAINS=2.80, LIVESTOCK=2.80)
SESSION = ('18:00', '16:45')               # flat at 16:45, on early-close days before that close; nothing over the weekend
INACTIVE_DAYS = 30                         # calendar days without +-$1
```

Order of checks for one session:

```
equity = balance + open profit - commissions
at any moment  equity <= line                         -> account lost                       (A1)
at any moment  equity - session start <= -600         -> close all, no more trades today    (A2, A3; only with the limit ON)
16:45          close everything
session end    top = max(top, balance);  line = max(line, min(top - 1000, +100))
evaluation     pass if balance >= 1250 and best_day <= .40 * balance and days_traded >= 3; funded from the next session
funded         day >= +100 -> good_days += 1
               if good_days >= 5 and cycle_profit > 0 and balance >= 1000:
                   gross = min(.5 * balance, 1000);  balance -= gross;  cash += .9 * gross
                   line = +100;  good_days = 0;  cycle_profit = 0;  payouts += 1;  no trades for 2 days (Lucid: at most the rest of that trading day)
```

Cost of a round trip with 1 tick of slippage per side: MNQ $2.00 (1.00 point), MES $3.50 (0.70), MGC **$3.60 (0.36)**, M2K $2.00 (0.40), MYM $2.00 (4.0), MCL $3.00 (0.03), SIL $13.20 (0.0132).

### Open questions and the conservative reading

| | Question | Conservative reading (use this) | Weight |
|---|---|---|---|
| A1 | Does an open loss that touches the line end the account? Lucid's Flex pages do not say it, other sites contradict each other (read on 23 December) | yes, at once | medium: with a fair coin the answer moves passes by 3 to 4 points and first payouts by 1 to 3 |
| A2 | Does the $600 limit count open losses, and are positions closed? | yes to both. **Do not use it to cap a loss in the test**: give every plan its own day stop of at most $550 including costs, then the answer does not matter | medium |
| A3 | Does the $600 limit end above $26,100, or after a payout? | no, it always applies | low with an own stop of $550 |
| A4 | Best day and $100 day: before or after commissions? Session or calendar day? | after commissions, session from 18:00 to 16:45 | low |
| A5 | 50% of the *profit* or of the *balance*? The payout page says both: "50% of Profit up to $1,000" and "may request 50% of their account balance up to a maximum dollar amount" | of the profit | high if read wrongly |
| A6 | May a trade run from 6 PM through the night? | the hours page allows it, the FAQ sentence can be read against it. Test such ideas separately and ask Lucid before trading one | high for overnight ideas |
| A7 | Are payouts 2 to 5 certain? | no. Judge a plan by the first payout; show later ones as a bonus | medium |
| A8 | Real price at checkout | $53.20, seen by others between $50 and $55 | low |

### Yardstick: what pure luck achieves

I ran `desk/lucid.py` with a fair coin: no edge, no costs, day stop $550, day cap $500, typical daily swing $250 to $400. On the 25K with 40% it passes about **30%** of evaluations and reaches a first payout within 42 trading days in about **8 to 9%** (about 10% without a time limit). That is $41 to $57 paid out per account on average, about the price of one.

**With an optimised bet size (`desk/plan.py`) luck alone does better:** 35% pass and 17% are paid without costs. With costs of 3 to 6% of the risk it is 30 to 32% passed, **13 to 15% paid**, $58 to $69 per account. That already covers the $53.20, so a small profit per account in an optimised backtest is no proof of an edge. Compare each result with the line that fits how it was sized.

## 7. Where Lucid's own pages disagree

| Topic | Page A | Page B |
|---|---|---|
| Daily limit on Flex 25K | product page, about 4.5 months old: "Daily Loss Limit: None" ([link](https://www.lucidtrading.com/product/lucidflex-25k-nt_tdv/)) | customization page, 2 months old: on or off by choice ([link](https://support.lucidtrading.com/en/articles/16226050-lucidflex-customization)). Newer, use this |
| Payout share | "50% of Profit up to $1,000" | "50% of their account balance up to a maximum dollar amount" (same [page](https://support.lucidtrading.com/en/articles/12945796-lucidflex-payouts)) |
| Overnight | FAQ, 6.5 months old: "Overnight holding is not permitted on sim accounts" ([link](https://lucidtrading.com/general-faq/)) | hours page, 4 months old: open from 6:00 PM, flat by 4:45 PM ([link](https://support.lucidtrading.com/en/articles/11404729-allowed-trading-times)). bestprops reads it as: opened Tuesday 8 PM is fine if closed Wednesday by 4:45 PM |
| Holding overnight when live | FAQ: allowed | live page, 1 week old: no swing trading. Newer, use this |
| LucidPro 25K daily limit | limit article: none | funded article and price card: $600 |
| Bots | current page: allowed | LucidDirect contract of May 2025: written approval first (other product, older) |

## 8. LucidFlex 50K and Lucid's other 25K accounts

| LucidFlex 50K | Value |
|---|---|
| Target, max loss, lock | $3,000, $2,000 end of day, trail ends at $52,100, line locks at $50,100 (CONFIRMED, same pages) |
| Daily limit | optional; $1,200 (third party for Flex; Lucid's own text for LucidDaily and LucidPro 50K) |
| Size | evaluation 4 minis or 40 micros. Funded 2 minis below $1,000, 3 from $1,000, 4 from $2,000 (start and maximum: Lucid; steps: third party) |
| Payout | 5 days of $150, 50% up to $2,000, minimum $500, 90 / 10, at most 5 |
| Price with 30% code | limit ON $88.90 (40%), $96.60 (50%); OFF $123.90, $138.60; resets $88, $96, $123, $138 (bestprops, 11 December) |

| Other 25K product | Price with code | Main difference |
|---|---|---|
| LucidPro | about $82 | no consistency rule in the evaluation (one-day pass), but 40% in funded and a buffer up to $26,100 before payouts |
| LucidDaily | about $50 to $60 | daily payouts; funded line follows **open** profit unless you pay for end of day; trading red news loses the account; consistency 50% on one page, 40% standard on another |
| LucidDirect | about $230 | no evaluation; 20% consistency; first goal $1,500 |
| LucidBlack, LucidMaxx | | old product; by invitation only |

## 9. Cheaper or better elsewhere?

Short comparison, prices of December 2026.

| Account | Price | Target / max loss | Payout | Pass rate by pure luck |
|---|---|---|---|---|
| **Lucid Flex 25K** | $53 once | $1,250 / $1,000 end of day, 40% | 5 days of $100, +$1,000, minimum $500, 90% | 30% |
| [Tradeify Growth Gauntlet 25K](https://help.tradeify.co/en/articles/19080820-growth-gauntlet-faq) | $62 once, no reset | $1,500 / $1,000 end of day, no consistency rule, no minimum days | every 3 days, needs +$1,500, minimum $250, 90%, 40% consistency in funded, closes after 5 payouts | 26% |
| [FundedNext Flex 50K](https://fundednext.com/futures/flex) | $75, later $85 | $2,500 / $1,500 end of day, no daily limit, 40% | 5 days of $200 and +$500, minimum $250, up to $1,500, **95%** | 23% |
| [Topstep 50K](https://help.topstep.com/en/articles/14289835-topstep-pricing-and-payment-questions) | $49 a month + $149 on passing | $3,000 / $2,000 end of day | 5 days of $150, minimum $125, 90% | not run |

Lucid 25K stays the cheapest and the easiest to pass. FundedNext Flex 50K is the only one worth a run with our own trades: it pays from +$500 instead of +$1,000 and has no daily limit. On pure luck it is not better (7 to 8% paid within 2 months, Lucid 8 to 9%).

## 10. Trust check

**Facts**
- Lucid pays out at scale: an outside tracker counted 56,058 payouts from 16 November to 15 December 2026, median $1,286, and 31 complaints in November ([pipback](https://pipback.com/firms/lucid-trading/)). Lucid's own figure of $700 million is self-reported.
- Trustpilot 4.5 of 5 from 9,404 reviews, 10% one star ([link](https://www.trustpilot.com/review/lucidtrading.com)). BBB: not accredited, 14 complaints, all in the last 12 months ([link](https://www.bbb.org/us/de/dover/profile/trade-exchange/lucid-trading-group-llc-0251-92035558)).
- Rules change often: 188 dated changes from March to December 2026 ([propfirm.compare](https://propfirm.compare/propfirm/lucid-trading/rules)). The big ones: payouts per account cut from 6 to 5 (27 February), split 90 / 10 (March), 40% standard and optional daily limit (18 to 19 October), new terms (November), higher prices (13 to 20 November).
- The terms let Lucid hold or refuse payouts for "suspected violations, suspected linked accounts, or pending payment disputes", and end access "without compensation or refund".

**Complaints (not verifiable)**
- 250 of the newest 1 and 2 star reviews (August to October 2026): 73% about closed or banned accounts, 28% about refused payouts or removed profit, none answered by Lucid in public (trader-review.io). Typical reasons given by Lucid: shared device, shared home network, hedging with other users. Amounts from $900 to $10,000.
- Nobody publishes a refusal rate. Reddit could not be searched from here.

**Regulation**
- **CME, notice of 1 December 2026:** from **1 March 2027** only people who trade their own money and share no profit count as private users ([CME](https://www.cmegroup.com/market-data/files/market-data-license-agreement-updates-december-1-2026.pdf)). For existing customers the data sellers have until **1 July 2027** ([investinglive](https://investinglive.com/education/cme-s-new-market-data-rules-and-prop-traders-what-we-know-and-what-we-don-t-yet/)). Professional live prices then cost $139.20 per exchange and month instead of $1.60 ([proptraderz](https://www.proptraderz.com/cme-non-professional-rule-2027-prop-firms/)).
- CME does not mention prop firms, and simulated accounts have so far counted as private. Two signs that it stays like this: Lucid's COO wrote on 13 December "Nothing is changing, it never was/is" under his own post "Online Prop is cooked" ([X](https://x.com/LeoTheTiger/status/2132215650508800067)), and Top One Futures promises that its evaluations and simulated accounts stay private and that it pays the fee ([eltraderfinanciado](https://www.eltraderfinanciado.com/en/news/sector/cme-non-professional-data-2027-prop-firms)). Both sell evaluations, and we know both texts only from search results. No official statement from CME, NinjaTrader or Lucid found by 23 December.
- **Another firm instead?** Top One Futures, Elite Access 25K: $39 and $149 more after passing, +$1,500 within 30 days, $1,000 line watched live, funded 5 days of $200 ([help page](https://help.toponefutures.com/en/articles/14595016-elite-access-accounts-overview)). With half of our edge 10 out of 100 get paid with one micro and 17 with two or three, and that is counted in its favour. Lucid: 22. So no.
- **What it means for us** (half of our edge, chance of a first payout before the fee starts):

| Bought on | fee from 1 March | fee from 1 July |
|---|---|---|
| 24 December | 12% | 23% |
| 19 January | **4%** | **23%** |
| 1 February | 1% | 22% |

  With up to three evaluations from 19 January: 4% or 47%. Paying the fee makes no sense: it is about a third of a first payout every month.
- No binding rule for futures prop firms found. Blogs mention a CFTC consultation; not confirmed in official records.

## 11. Before paying

**The question of the monthly fee.** Asked on 23 December, Lucid's chat bot answered twice: "there is no required monthly market data fee to trade with our accounts", and for March 2027 "there is no confirmed date yet for when or if that might change". That means: not decided. A person has not answered. Asking the bot again brings nothing new.

| Before you buy | What to do |
|---|---|
| nothing new, or Lucid says it stays free | buy one evaluation |
| CME, NinjaTrader or Lucid say that simulated accounts pay from March | do not buy |
| they say it starts on 1 July | buy one evaluation, but not later than January |
| a fee is asked later | do not pay, stop |

Should a person answer after all, this is the question: "If I buy a LucidFlex 25K in January 2027, will I have to pay for market data at any time, in the evaluation or in the funded account?"

**No longer needed:** the licence (row 10i). The loss line during the day and the daily limit (A1, A2): the plan already assumes the worst answer. A position from 6 PM to 4:45 PM the next day: only for ideas that hold through the night. Commissions: the bot counts after commissions, the stricter way.

**Check your country.** Blocked are citizens and residents of (list of 8 October 2026): Afghanistan, Albania, Algeria, Angola, Bahamas, Barbados, Belarus, Belize, Bosnia and Herzegovina, Botswana, Bulgaria, Burkina Faso, Burundi, Cambodia, Central African Republic, both Congos, Côte d'Ivoire, Cuba, Ecuador, Ethiopia, Ghana, Guinea, Haiti, Iceland, Indonesia, Iran, Iraq, Jamaica, Kazakhstan, Kenya, Kosovo, Kyrgyzstan, Laos, Lebanon, Liberia, Libya, Lithuania, Mali, Mauritius, Mongolia, Montenegro, Morocco, Mozambique, Myanmar, Namibia, Nicaragua, Nigeria, North Korea, North Macedonia, Pakistan, Panama, Papua New Guinea, Philippines, Russia, Senegal, Serbia, Seychelles, Slovenia, Somalia, South Africa, South Sudan, Sri Lanka, Sudan, Syria, Tajikistan, Tanzania, Trinidad and Tobago, Tunisia, Turkey, Uganda, Ukraine (and Crimea, Donetsk, Kherson, Luhansk, Sevastopol), Uzbekistan, Venezuela, Vietnam, Yemen, Zimbabwe. [Current list](https://support.lucidtrading.com/en/articles/11404636-restricted-countries).

**What to buy, if the backtest supports it:** daily limit ON with 40% consistency. It is the cheapest version, it allows payouts during the session, and with an own day stop of $550 the limit never matters.
