using System;
using System.Linq;
using Core2D.Scenes;
using Under_Inspection.Data;
using Under_Inspection.Models;
using Under_Inspection.Models.Shifts;
using Under_Inspection.Scenes.Briefing;
using Under_Inspection.Scenes.Budget;
using Under_Inspection.Scenes.Ending;
using Under_Inspection.Scenes.Inspection;
using Under_Inspection.Scenes.News;
using Under_Inspection.Scenes.Summary;
using Under_Inspection.Scenes.Title;

namespace Under_Inspection.Scenes;

public class Screens
{
    private readonly SceneResources _resources;
    private readonly SaveDatabase _saveDatabase;
    private GameSession? _session;

    private GameSession Session => _session ??
        throw new InvalidOperationException("Start or continue a game first.");



    public Screens(SceneResources resources, SaveDatabase saveDatabase)
    {
        _resources = resources;
        _saveDatabase = saveDatabase;
    }



    public Scene NewGame()
    {
        var session = new GameSession(
            new DateOnly(2041, 6, 1),
            entrantCount: 100,
            durationSeconds: 180f);

        _saveDatabase.SaveCheckpoint(session.CaptureCheckpoint(), newGame: true);
        _session = session;
        return Newspaper(session);
    }

    public bool HasContinueSave()
    {
        return _saveDatabase.LoadCheckpoint() is not null;
    }

    public Scene ContinueGame()
    {
        SaveCheckpoint checkpoint = _saveDatabase.LoadCheckpoint()
            ?? throw new InvalidOperationException("No playable save is available.");

        var session = new GameSession(checkpoint);
        _session = session;

        return Newspaper(session);
    }

    public Scene Title()
    {
        return new TitleScene(_resources, this);
    }

    public Scene Briefing(Shift shift)
    {
        return new BriefingScene(shift, _resources, this);
    }

    public Scene Inspection(Shift shift)
    {
        return new InspectionScene(shift, _resources, this);
    }

    public Scene Summary(ShiftResult result)
    {
        GameSession session = Session;
        session.ApplyPaycheck();

        if (session.Ending is not null)
        {
            _saveDatabase.SaveCheckpoint(session.CaptureCheckpoint(), completedShift: session.CurrentShift);
        }

        return new SummaryScene(result, session.Balance, _resources, this);
    }

    public Scene Budget()
    {
        GameSession session = Session;
        return session.Ending is not null
            ? new EndingScene(session, _resources, this)
            : new BudgetScene(session, _resources, this);
    }

    public Scene CloseBudget()
    {
        GameSession session = Session;
        Shift completedShift = session.CurrentShift;
        var resolvedBills = session.Bills.ToArray();

        if (!session.TryCloseBudget())
        {
            throw new InvalidOperationException("Resolve all bills before closing the budget.");
        }

        _saveDatabase.SaveCheckpoint(
            session.CaptureCheckpoint(), completedShift: completedShift, resolvedBills: resolvedBills);
        return session.Ending is not null
            ? new EndingScene(session, _resources, this)
            : Newspaper(session);
    }

    private Scene Newspaper(GameSession session)
    {
        return new NewspaperScene(session, _resources, this);
    }
}
