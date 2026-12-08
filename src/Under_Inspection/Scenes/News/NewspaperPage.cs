namespace Under_Inspection.Scenes.News;

public readonly record struct NewspaperPage
{
    public string Headline { get; }
    public string Body { get; }



    public NewspaperPage(string headling, string body)
    {
        Headline = headling;
        Body = body;
    }
}
