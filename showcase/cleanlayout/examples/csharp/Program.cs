using System;
using System.Collections.Generic;
using RenderLabels.CleanLayout;

class Program
{
    static int Main()
    {
        var events = new List<uint>();
        string graph = "{\"schemaVersion\":\"1.0\",\"options\":{\"direction\":\"LR\"},\"nodes\":[{\"id\":\"n1\",\"label\":\"Start\",\"width\":120,\"height\":60},{\"id\":\"n2\",\"label\":\"End\",\"width\":120,\"height\":60}],\"edges\":[{\"id\":\"e1\",\"source\":{\"node\":\"n1\"},\"target\":{\"node\":\"n2\"}}]}";
        using var session = new CleanLayoutSession(graph);
        session.OnEvent += (code, _) => events.Add(code);

        session.SetProperty("node", "n1", "label", "API Gateway");
        if (session.GetProperty("node", "n1", "label") != "API Gateway") return 1;
        session.MoveNode("n1", 120.0, 80.0);
        if (!session.Undo()) return 2;
        if (!session.Redo()) return 3;

        string svg = session.RenderSvg();
        string dot = session.ExportDot();
        if (!svg.Contains("<svg") || !dot.Contains("digraph")) return 4;
        if (events.Count < 3) return 5;

        Console.WriteLine($"C# CleanLayout OO SDK PASS (rev={session.Revision}, events={events.Count}, svg={svg.Length}B)");
        return 0;
    }
}
