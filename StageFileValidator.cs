using System.IO;
using DashAtlasEditor.Models;

namespace DashAtlasEditor.Services;

public sealed class ValidationResult
{
    public int Existing { get; init; }
    public int Missing { get; init; }
    public int Blank { get; init; }
    public int Total { get; init; }
    public List<string> Lines { get; init; } = [];
}

public static class StageFileValidator
{
    public static ValidationResult Validate(string stageFolder, IReadOnlyList<DashNode> nodes)
    {
        int existing = 0;
        int missing = 0;
        int blank = 0;
        var lines = new List<string>();

        foreach (var node in nodes.OrderBy(n => n.Id))
        {
            if (string.IsNullOrWhiteSpace(node.StageFile))
            {
                blank++;
                lines.Add($"Node {node.Id}: BLANK stage file, probably gate/non playable node");
                continue;
            }

            string fullPath = Path.Combine(stageFolder, node.StageFile);
            if (File.Exists(fullPath))
            {
                existing++;
                lines.Add($"Node {node.Id}: OK: {node.StageFile}");
            }
            else
            {
                missing++;
                lines.Add($"Node {node.Id}: MISSING: {node.StageFile}");
            }
        }

        return new ValidationResult
        {
            Existing = existing,
            Missing = missing,
            Blank = blank,
            Total = nodes.Count,
            Lines = lines
        };
    }
}
