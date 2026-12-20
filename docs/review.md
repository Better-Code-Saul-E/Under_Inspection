## Win, Lose, Restart

- **Win or finish** — The campaign can end early through a faction route, including the ideal **Atlantic Dawn** ending. Completing the 25th shift reaches the default ending if no faction ending has triggered.
- **Lose** — The campaign ends in budget failure if the player’s balance is below zero when they close the budget for the third month in a row.
- **Restart** — On the last page of an ending, select **Return to Title**, then **New Game** to start at the first shift.

## Replay

I’d replay to see a different faction ending and to get better at checking documents under the time limit. A new campaign gives you different travelers and document errors. Making faster, more accurate calls also gives you a better chance of paying your bills on time.

## Separation of Concerns

The game separates the interface, rules, and database well... `InspectionScene` handles button clicks and updates the display. `Shift` manages the timer and inspection decisions. `InspectionRules` determines which decision is correct. `SaveDatabase` handles SQLite. `Screens` coordinates scene changes.

## Single Responsibility Principle

Most classes have clear. `EndingResolver` chooses the campaign ending and `ShiftHistory` turns a completed shift into database records. 
`GameSession` handles several responsibilities, including scheduling shifts, applying pay, and tracking bills and factions. Class names make it somewhat easy to follow.

## Game Components and Dependency Management

The game targets .NET 10. It uses MonoGame DesktopGL for graphics, input, and audio, and EF Core with SQLite for saves and inspection history. 

`Game1` calls Core2D’s `SceneManager` in the MonoGame update and draw loop. Scenes reuse `UIRoot`, `UIButton`, and `Panel` for controls and receive shared resources through their constructors. Core2D keeps that input and UI code in one place for the game’s screens.
