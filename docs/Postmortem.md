# Under Inspection postmortem

## Dependencies and how I handled them

| Dependency | Role and how it is managed |
| --- | --- |
| Core2D | The game references the sibling `Core2D.csproj`. `Game1` creates the scene manager, resources, and database, and scenes receive the properties they need through constructors. |
| Content pipeline | `Content.mgcb` compiles the font, audio, and portrait layers into MonoGame content. The local tool manifest pins MGCB 3.8.5.1. `ContentManager` loads shared assets, and `PortraitRenderer` disposes the grayscale textures it creates. |

## How the class and component design worked out

I would keep the scene lifecycle and the screen to screen flow. It made it easier to add the newspaper, budget, and campaign endings around the inspection loop. The database also gives the project a history you can query. But If I had more time I wouldve added a way to view your inspection results in game.

If I had enough time, I would put budget and rulbook rules in their own models. I would also add save and brach feature, so players can yeild different endings, from different saved slots. 

## How maintainable is the code?

Maintainability is moderate. New names, destinations, or newspaper pages can be added to arrays in code.  A new identity document would take more work because it can affect generation, and validation. 

## Did I finish the game?

Yes. Based off what I pitched. With the help of AI I completed a playable game with a timed inspection loop, pay and expenses, campaign endings, and SQLite saves.

### Scope compared with the proposal and allotted time

The original shift length target was one to ten minutes. The campaign runs shifts from four minutes at the start to one minute at the end. It expands the pitch with a newspaper, faction outcomes, generated portraits, and a full inspection history. I added the database after combining the PROG-310 game final with the PROG-260 database final. 

Within the time for the two finals, I prioritized getting the inspection, budget, and save loop working. The campaign grew to 25 shifts, which also increased the time needed to test balance and progression. 

| Proposal item | Delivered or deferred |
| --- | --- |
| Compare documents and approve or deny | Clickable document tabs and **Allow** and **Deny**. Manual field flagging from the proposal was deferred. |
| Keep up with expenses and restart after losing | Through monthly pay, deferred bills, the budget failure ending, and a new campaign from the title. My proposed hard limit on wrong calls was replaced by pay penalties. |
| Travelers, portraits, boarding passes, and inspection records | Tickets carry the flight details the game uses, and SQLite stores the ticket with its entrant. A separate flight schedule and visa or travel permit gameplay remained out of scope. |

