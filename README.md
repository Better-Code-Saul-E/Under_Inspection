# Under Inspection

Inspect travel documents, decide, and GET PAID

**Genre:** Puzzle, Simulation
**Platform:** Desktop, built in C# with MonoGame DesktopGL

## Who and Why

I pitched a click-based document-inspection game similar to `papers please` for PROG-310 (GAME Programming I). The original game proposal had no database. I added SQLite with Entity Framework when I combined that final project with PROG-260 (Database Design), where I needed to design a relation database. The project uses similar inspections for gameplay and for storing records for each shift.

## What you need

To run this project you need the .NET 10 SDK and a device that supports DesktopGL.

## How to run 

From the project root, run

```sh
cd src/Under_Inspection
dotnet tool restore
dotnet run 
```

## Playing the Game

| Action | How to do it |
| --- | --- |
| Start or resume | Click **New Game** or **Continue**. Starting over with an active save requires clicking **Replace Save**. |
| Start a shift | Click **Start the shift** on the newspaper, then **Begin Shift**. The first shift starts at four minutes. |
| Inspect a traveler | Read their statement and click the **Ticket** and available document tabs. The **Rulebook** pauses the countdown until you close it. |
| Submit a decision | Click **Allow** or **Deny**, then click **Next** to call the following traveler. |
| Close the budget | Click **Pay** or **Extend** for each bill, then click **Next Shift**. An extended bill comes out of the next paycheck. |
| Start over after an ending | Page through the ending to **Campaign Results**, click **Return to Title**, then **New Game**. |
| Exit | Close the window or press **P**. |

## Saving the Game

When the game runs the terminal prints the exact path to `under_inspection.db`.

**Continue** resumes the next saved shift from its beginning. Complete the budget with **Next Shift** to save a regular shift and advance. Campaign endings also save automatically. If you leave from the summary before closing a regular budget, **Continue** takes you back to that shift’s starting checkpoint.

## Project documentation

- Full game description and submission details. [about.md](docs/about.md)
- Asset and development credits. [CREDITS.md](docs/CREDITS.md)
- Gameplay states, replay value, and code review. [review.md](docs/review.md)
- Dependencies, class UML, maintainability, and how the project matched the proposal. [Postmortem.md](docs/Postmortem.md)
- Design decisions, open questions, and technical debt. [DEVELOPER_LOG.md](docs/DEVLOG.md)
