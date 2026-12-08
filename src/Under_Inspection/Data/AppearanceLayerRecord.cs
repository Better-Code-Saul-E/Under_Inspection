namespace Under_Inspection.Data;

public class AppearanceLayerRecord
{
    public int EntrantId { get; set; }
    public EntrantRecord? Entrant { get; set; }

    public int DrawOrder { get; set; }
    public string AssetKey { get; set; }

    public int Red { get; set; }
    public int Green { get; set; }
    public int Blue { get; set; }
    public int Alpha { get; set; }
}