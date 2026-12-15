using System;
using System.Collections.Generic;
using RenderLabels.RenderCode;

class Program
{
    static int Main()
    {
        var events = new List<string>();
        using var enc = new RenderCodeEncoder();
        enc.BeforeEncode += (_, e) => { if (e.Data == "VETO") { events.Add("veto:encode"); e.Cancel = true; } };
        enc.AfterEncode += (_, bytes) => events.Add($"encoded:{bytes}");

        enc.Symbology = "qr";
        enc.Data = "https://renderlabels.com";
        enc.ErrorCorrection = "high";
        enc.Scale = 6;
        string svg = enc.RenderSvg();
        byte[] png = enc.RenderPng();
        if (!svg.Contains("<svg") || png.Length < 100) return 1;

        enc.Data = "VETO";
        if (enc.RenderSvg() != "") return 2;
        if (!events.Contains("veto:encode")) return 3;

        Console.WriteLine($"C# RenderCode OO SDK PASS (events={events.Count}, svg={svg.Length}B, png={png.Length}B)");
        return 0;
    }
}
