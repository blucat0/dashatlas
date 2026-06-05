using DashAtlasEditor.Models;

namespace DashAtlasEditor.Services;

public static class AutoGenerateService
{
    public static List<DashNode> GenerateDash200Nodes()
    {
        var vanillaStageFiles = new List<string>();
        var worldLevels = new Dictionary<int, int[]>
        {
            [1] = [1,2,3,4,5,6,20,22,24,26,27,28,29,33,34,35,36,40,41,42],
            [2] = [1,2,3,4,5,6,20,22,24,26,27,28,33,34,35,36],
            [3] = [1,2,3,4,5,20,21,22,24,26,27,28,29,33,34,35,36],
            [4] = [1,2,3,4,5,20,21,22,24,26,27,28,29,33,34,35,36,38],
            [5] = [1,2,3,4,5,20,21,22,24,26,27,28,29,33,34,35,36],
            [6] = [1,2,3,4,5,6,22,24,26,27,28,33,34,35,36,38],
            [7] = [1,2,3,4,5,6,21,22,24,26,27,28,29,33,34,35],
            [8] = [1,2,3,4,5,6,7,22,24,26,27,28,33,34,35,38],
            [9] = [1,2,3,4,5,6,7,8,26,27,28]
        };

        foreach (var pair in worldLevels)
        {
            foreach (var level in pair.Value)
            {
                vanillaStageFiles.Add($"{pair.Key:00}-{level:00}.arc");
            }
        }

        var nodes = new List<DashNode>();
        for (int i = 1; i <= 184; i++)
        {
            var stage = vanillaStageFiles[(i - 1) % vanillaStageFiles.Count];
            var parts = stage[..^4].Split('-');
            nodes.Add(new DashNode
            {
                Id = i,
                DisplayName = i.ToString(),
                StageFile = stage,
                World = int.Parse(parts[0]),
                Level = int.Parse(parts[1]),
                X = (i - 1) * 120,
                Y = 0,
                UnlockType = "normal",
                RequiredStarCoins = 0,
                NodeType = "playable"
            });
        }

        nodes.Add(new DashNode
        {
            Id = 185,
            DisplayName = "FINAL GATE",
            X = 184 * 120,
            Y = 0,
            UnlockType = "all_star_coins",
            RequiredStarCoins = 555,
            NodeType = "gate"
        });

        for (int i = 1; i <= 15; i++)
        {
            int nodeId = 185 + i;
            string stage = i <= 8 ? $"09-{i:00}.arc" : $"09-{25 + i - 8:00}.arc";
            nodes.Add(new DashNode
            {
                Id = nodeId,
                DisplayName = $"F{i}",
                StageFile = stage,
                World = 9,
                Level = i,
                X = (nodeId - 1) * 120,
                Y = 0,
                UnlockType = "all_star_coins",
                RequiredStarCoins = 555,
                NodeType = "playable_final"
            });
        }

        return nodes;
    }
}
