namespace DashAtlasEditor.Models;

public sealed class DashWorld
{
    public int WorldId { get; set; } = 1;
    public string Name { get; set; } = "Super Mario Bros. Dash";
    public string Theme { get; set; } = "rainbow_flatland";
    public string Background { get; set; } = "galaxy";
    public string Music { get; set; } = "dash_rainbow_placeholder";
    public int StandardLevelCount { get; set; } = 184;
    public int FinalGateNode { get; set; } = 185;
    public int FinalLevelCount { get; set; } = 15;
    public int RequiredStarCoins { get; set; } = 552;
}
