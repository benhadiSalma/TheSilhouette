using System.Text.Json.Serialization;
namespace TheSilhouette.Models.ViewModels;

public sealed class LensDetection
{
    public string Name { get; set; } = "";
    public string Color { get; set; } = "";
    public string Cut { get; set; } = "";
    public string SearchQuery { get; set; } = "";
    public int[] Box { get; set; } = [];
}
public sealed class LensAnalysis
{
    public List<LensDetection> Items { get; set; } = [];
}
