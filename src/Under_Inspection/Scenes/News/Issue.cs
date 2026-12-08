namespace Under_Inspection.Scenes.News;

public readonly record struct Issue
{
    public NewspaperPage[] Pages { get; }



    public Issue(NewspaperPage[] pages)
    {
        Pages = pages;
    }
}
