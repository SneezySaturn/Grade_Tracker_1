using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microcharts;
using Microcharts.Maui;
using SkiaSharp;

namespace Grade_Tracker_1;

public partial class GradeVisualization : ContentPage
{
	public GradeVisualization()
	{
		InitializeComponent();
	}

    // =========================
    // ON APPEARING
    // =========================
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        string filepath = Path.Combine(FileSystem.AppDataDirectory, "grades1.csv");

        var assignments = await ReadGradesAsync(filepath);

        BuildCharts(assignments);
    }

    // =========================
    // MODEL
    // =========================
    public class Assignment
    {
        public string Course { get; set; }
        public string Name { get; set; }
        public double PointsEarned { get; set; }
        public double MaxPoints { get; set; }
        public string Category { get; set; }
    }

    // =========================
    // READ CSV
    // =========================
    public static async Task<List<Assignment>> ReadGradesAsync(string filepath)
    {
        var list = new List<Assignment>();

        if (!File.Exists(filepath))
            return list;

        var lines = await File.ReadAllLinesAsync(filepath);

        foreach (var line in lines)
        {
            var parts = line.Split(',');

            if (parts.Length < 5) // course,name,points,maxpoints,category
                continue;

            if (!double.TryParse(parts[2], out double pointsEarned))
                continue;
            if (!double.TryParse(parts[3], out double maxPoints))
                continue;

            list.Add(new Assignment
            {
                Course = parts[0],
                Name = parts[1],
                PointsEarned = pointsEarned,
                MaxPoints = maxPoints,
                Category = parts[4]
            });
        }

        return list;
    }

    // =========================
    // BUILD CHARTS
    // =========================
    void BuildCharts(List<Assignment> allAssignments)
    {
        // Group by course
        var grouped = allAssignments
            .GroupBy(a => a.Course)
            .ToList();

        // Clear UI
        ChartContainer.Children.Clear();

        foreach (var group in grouped)
        {
            string courseName = group.Key;
            var assignments = group.ToList();

            // Equal slices for now (can later scale by PointsEarned/MaxPoints)
            var entries = assignments.Select(a => new ChartEntry(1)
            {
                Label = a.Name,
                ValueLabel = "1",
                Color = RandomColor()
            }).ToList();

            var chart = new PieChart
            {
                Entries = entries,
                LabelTextSize = 30
            };

            // Add course title
            ChartContainer.Children.Add(new Label
            {
                Text = courseName,
                FontSize = 20,
                HorizontalOptions = LayoutOptions.Center
            });

            // Add chart
            ChartContainer.Children.Add(new ChartView
            {
                Chart = chart,
                HeightRequest = 250
            });
        }
    }

    // =========================
    // RANDOM COLOR HELPER
    // =========================
    static SKColor RandomColor()
    {
        var rand = new Random();
        return new SKColor(
            (byte)rand.Next(0, 255),
            (byte)rand.Next(0, 255),
            (byte)rand.Next(0, 255)
        );
    }
}