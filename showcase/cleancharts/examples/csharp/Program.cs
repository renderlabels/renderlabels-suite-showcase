using System;
using System.Collections.Generic;
using RenderLabels.CleanCharts;

class Program
{
    static int Main()
    {
        var events = new List<string>();
        using var chart = new CleanChart();
        chart.ChartPropertyChanged += (_, e) => events.Add($"prop:{e.Key}");
        chart.SeriesAdding += (_, e) => { if (e.Name == "BLOCKED") { events.Add("veto:series"); e.Cancel = true; } };
        chart.SeriesAdded += (_, name) => events.Add($"series:{name}");
        chart.AfterRender += (_, bytes) => events.Add($"svg:{bytes}");

        chart.ChartType = "bar";
        chart.Title = "Q4 Revenue by Region";
        chart.Theme = "light";
        chart.SetCategories("Q1", "Q2", "Q3", "Q4");
        chart.AddSeries("Actual", 120, 145, 168, 210);
        if (chart.AddSeries("BLOCKED", 1, 2, 3, 4) >= 0) return 1;
        if (chart.SeriesCount != 1) return 2;

        string svg = chart.RenderSvg();
        string audit = chart.AuditJson();
        if (!svg.Contains("<svg") || string.IsNullOrEmpty(audit)) return 3;
        if (!events.Contains("veto:series")) return 4;

        Console.WriteLine($"C# CleanCharts OO SDK PASS (version={CleanChart.EngineVersion}, events={events.Count}, svg={svg.Length}B)");
        return 0;
    }
}
