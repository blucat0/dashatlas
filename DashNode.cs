namespace DashAtlasEditor.Models;

public sealed class DashNode
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "";
    public string StageFile { get; set; } = "";
    public int World { get; set; }
    public int Level { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public string UnlockType { get; set; } = "normal";
    public int RequiredStarCoins { get; set; }
    public string NodeType { get; set; } = "playable";
}
