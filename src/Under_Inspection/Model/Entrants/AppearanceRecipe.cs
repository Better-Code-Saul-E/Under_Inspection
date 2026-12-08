using System.Collections.Generic;

namespace Under_Inspection.Models.Entrants;

public class AppearanceRecipe
{
    public IReadOnlyList<AppearanceLayer> Layers { get; }



    public AppearanceRecipe(IEnumerable<AppearanceLayer> layers)
    {
        Layers = new List<AppearanceLayer>(layers).AsReadOnly();
    }
}