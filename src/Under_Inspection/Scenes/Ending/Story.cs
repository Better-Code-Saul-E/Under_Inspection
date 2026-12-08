namespace Under_Inspection.Scenes.Ending;

public readonly record struct Story
{
    public string Title { get; }
    public string Outcome { get; }
    public string FirstPage { get; }
    public string SecondPage { get; }



    public Story(string title, string outcome, string firstPage, string secondPage)
    {
        Title = title;
        Outcome = outcome;
        FirstPage = firstPage;
        SecondPage = secondPage;
    }
}
