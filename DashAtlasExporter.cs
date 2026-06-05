using System.Globalization;
using System.IO;
using System.Text;
using DashAtlasEditor.Models;

namespace DashAtlasEditor.Services;

public static class DashAtlasExporter
{
    public static void Export(string folder, IReadOnlyList<DashNode> nodes)
    {
        Directory.CreateDirectory(folder);
        WriteNodes(Path.Combine(folder, "nodes.csv"), nodes);
        WritePaths(Path.Combine(folder, "paths.csv"), nodes);
        WriteWorld(Path.Combine(folder, "world.csv"));
        WriteUnlocks(Path.Combine(folder, "unlocks.csv"));
    }

    private static void WriteNodes(string path, IReadOnlyList<DashNode> nodes)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);
        writer.WriteLine("id,display_name,stage_file,world,level,x,y,unlock_type,required_star_coins,node_type");
        foreach (var n in nodes.OrderBy(n => n.Id))
        {
            writer.WriteLine(string.Join(',',
                n.Id.ToString(CultureInfo.InvariantCulture),
                Escape(n.DisplayName),
                Escape(n.StageFile),
                n.World.ToString(CultureInfo.InvariantCulture),
                n.Level.ToString(CultureInfo.InvariantCulture),
                n.X.ToString(CultureInfo.InvariantCulture),
                n.Y.ToString(CultureInfo.InvariantCulture),
                Escape(n.UnlockType),
                n.RequiredStarCoins.ToString(CultureInfo.InvariantCulture),
                Escape(n.NodeType)));
        }
    }

    private static void WritePaths(string path, IReadOnlyList<DashNode> nodes)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);
        writer.WriteLine("from_node,to_node,type");
        var ordered = nodes.OrderBy(n => n.Id).ToList();
        for (int i = 0; i < ordered.Count - 1; i++)
        {
            string type = ordered[i].Id == 184 ? "final_gate" : "normal";
            writer.WriteLine($"{ordered[i].Id},{ordered[i + 1].Id},{type}");
        }
    }

    private static void WriteWorld(string path)
    {
        File.WriteAllText(path,
            "world_id,name,theme,background,music,standard_level_count,final_gate_node,final_level_count,required_star_coins\n" +
            "1,Super Mario Bros. Dash,rainbow_flatland,galaxy,dash_rainbow_placeholder,184,185,15,555\n",
            Encoding.UTF8);
    }

    private static void WriteUnlocks(string path)
    {
        File.WriteAllText(path,
            "rule_id,name,applies_to_from,applies_to_to,required_star_coins,message_locked,message_unlocked\n" +
            "1,Final 15 unlock,186,200,555,\"You need to collect all the star coins in levels 1-184 to unlock these courses.\",\"You have unlocked the final 15 courses in Super Mario Bros. Dash!\"\n",
            Encoding.UTF8);
    }

    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        return value;
    }
}
