using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using DashAtlasEditor.Models;
using DashAtlasEditor.Services;

namespace DashAtlasEditor;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<DashNode> _nodes = [];

    public MainWindow()
    {
        InitializeComponent();
        NodesGrid.ItemsSource = _nodes;
        DolphinDashPathBox.Text = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Dolphin Emulator", "Load", "Dash");
        GenerateNodes();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        GenerateNodes();
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            string dashFolder = DolphinDashPathBox.Text.Trim();
            string exportFolder = Path.Combine(dashFolder, "DashAtlas");
            DashAtlasExporter.Export(exportFolder, _nodes.ToList());
            Log($"Export complete: {exportFolder}");
            Log("Exported nodes.csv, paths.csv, world.csv, unlocks.csv");
        }
        catch (Exception ex)
        {
            Log("EXPORT ERROR: " + ex.Message);
        }
    }

    private void ValidateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            string dashFolder = DolphinDashPathBox.Text.Trim();
            string stageFolder = Path.Combine(dashFolder, "Stage");
            var result = StageFileValidator.Validate(stageFolder, _nodes.ToList());
            Log($"Validation complete. Existing: {result.Existing}, Missing: {result.Missing}, Blank: {result.Blank}, Total Nodes: {result.Total}");
            foreach (var line in result.Lines.Take(80))
            {
                Log(line);
            }
            if (result.Lines.Count > 80)
            {
                Log($"... {result.Lines.Count - 80} more lines hidden in log preview");
            }
        }
        catch (Exception ex)
        {
            Log("VALIDATION ERROR: " + ex.Message);
        }
    }

    private void GenerateNodes()
    {
        _nodes.Clear();
        foreach (var node in AutoGenerateService.GenerateDash200Nodes())
        {
            _nodes.Add(node);
        }
        Log("Generated Dash map: 184 standard levels, node 185 final gate, F1-F15 on nodes 186-200.");
        Log("Required star coins for final unlock: 555.");
    }

    private void Log(string message)
    {
        LogBox.AppendText(message + Environment.NewLine);
        LogBox.ScrollToEnd();
    }
}
