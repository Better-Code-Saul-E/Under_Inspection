# Under Inspection developer log

## Design decisions

| Decision | Rationale |
| --- | --- |
| Use tabs and two decision buttons | The pitch called for click-based inspection. Tabs keep the statement in view while the player clicks between documents. This kept the work focused on reading the documents and making a decision. It also provided a smaller UI to test. |
| Give shifts a time limit and introduce new rules in stages | The player starts with the boarding ticket and passport rules. State IDs, licenses, Social Security cards, and Civic Registry Cards enter in later levels. The shift timer gets shorter across the campaign. The rulebook pauses it so the player has time to read the current rules. The variety of documents give the player a challenge. |
| Put mistakes on the paycheck and give the player a budget | Each correct call earns 10 credits and each incorrect call costs 6. The budget lack of funds make you decide about which bills the player can pay and which to extend. A balance below zero at three consecutive budget closes triggers a loss. Originally it wsa 5 credits for a correct call and 8 for an incorrect call. The game became more enjoyable to play. |
| Tie faction outcomes to decisions at the booth | The document notes and newspaper provide story context. A faction’s entrants can appear early in the roster during its active levels, so a timed shift gives the player a chance to encounter them. Their approvals count toward alternate endings. |
| Generate travelers and compose portraits from parts | A different campaign seed changes the rosters. Each month has a seed derived from the campaign seed, so a checkpoint can rebuild that shift’s roster. A portrait is an ordered list of asset keys and tint values that the renderer combines at runtime. The database saves those values while the image files stay in game content. |
| Build an object-oriented Core2D library alongside the game | The MonoGame host passes input and time to reusable scenes and UI components. That gives the game one place for common responsibilities such as button hit testing, scene transitions, and viewport scaling, and gives future MonoGame projects a library they can reference. |
| Add SQLite after merging the two finals | I originally planned a standalone PROG-310 game. Combining it with PROG-260 gave the database a purpose. You don't have to sit an play the game in one go. |
| Save at shift boundaries | The save captures campaign progress, money, and faction counts. The current round can be regenerated from the seed. Writing at the budget close keeps the summary, roster, decisions, and bill outcomes together in SQLite. An interrupted shift starts over from the checkpoint. During my test trials an unexpected exit would corrupt the database when I used to save per entrant. |

## Open design questions

- Should a review show the exact missed rule immediately, or should the player get a list of mistakes on the shift summary? The database already stores the detailed violations. Showing the player their mistakes makes sense, but defeats the theme of the game.
- Is unlimited time in the rulebook the right balance for later levels? It makes instructions easier to read, and players can use it to pause between rapid decisions (if they suck).
- Should the final paycheck go through a final budget before choosing an ending? The campaign resolves story endings after the paycheck and checks insolvency when a budget closes. 

## Technical debt

| Area | Debt? | Resolution? |
| --- | --- | --- |
| Rules and generation | `DocumentProgression` shares unlock and eligibility checks, but the generator, evaluator, and rulebook still have separate policy and copy. Adding a document can also affect the UI tabs and saved history. | Give each rule a definition that provides its identifier, and rulebook text. |
| Campaign | `GameSession` handles the calendar, budget, paycheck, faction ledger, and ending flow. | Extracting the budget policy and moving faction state into a EF model. |
| UI and gameplay feedback | `InspectionScreen` combines fixed layouts and text. A wrong decision prompts a generic message. On screen feedback omits the specific violation recorded in SQLite. | Display the mistake on the summary and separate document formatting from layout. |
| Cleanup and tests | The build has many nullable reference warnings, some unused code, and NO tests. | Retire dead code, address the warnings, and add tests for main features like inspection loop and character generation|
