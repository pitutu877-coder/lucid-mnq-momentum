# Connect a Lucid account to NinjaTrader

Installing the bot itself: four steps in [TRADING_PLAN.md](../TRADING_PLAN.md), under "What we trade".
Four current guides describe it this way. If Lucid's dashboard says something else, follow Lucid.
1. **First in the browser on your PC** (not on the phone): log in at trader.tradovate.com with the **Tradovate username and password from your Lucid dashboard** (not your Lucid website login). Sign the market data agreement there and answer truthfully. Whether you are "Non-Professional" can be chosen only once. Your Lucid account number must be visible.
2. NinjaTrader (version 8.1 or newer): Control Center -> Tools -> Settings -> General: tick **Multi-provider**, then restart NinjaTrader.
3. Control Center -> Connections -> Configure -> add **NinjaTrader** (leave the old entry "Tradovate" alone). Same username and password as in step 1. Account type: **Simulation**, for the evaluation and for the funded account.
4. Connections -> connect it. Control Center -> **Accounts** tab: your Lucid account number must appear. Trade that one, not Sim101.
5. "Data is delayed"? Then the agreement from step 1 is missing or not active yet (up to four hours). Restart NinjaTrader. Do not buy market data for it.
