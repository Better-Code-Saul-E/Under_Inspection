namespace Under_Inspection.Scenes.Ending;

public readonly record struct Page
{
    public string Heading { get; }
    public string Body { get; }



    public Page(string heading, string body)
    {
        Heading = heading;
        Body = body;
    }
}
