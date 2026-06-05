namespace DashAtlasEditor.Models;

public sealed class DashPath
{
    public int FromNode { get; set; }
    public int ToNode { get; set; }
    public string Type { get; set; } = "normal";
}
