using System;
using System.Collections.Generic;
using RenderLabels.Zpl;

class Program
{
    static int Main()
    {
        var events = new List<string>();
        using var label = new ZplLabelBuilder();
        label.FieldAdding += (_, e) => { if (e.Payload.Contains("FORBIDDEN")) { events.Add("veto:field"); e.Cancel = true; } };
        label.FieldAdded += (_, kind) => events.Add($"field:{kind}");
        label.AfterRender += (_, bytes) => events.Add($"png:{bytes}");

        label.Dpi = 203;
        label.WidthDots = 600;
        label.HeightDots = 400;
        label.Darkness = 18;
        label.AddBox(16, 16, 568, 368, 3);
        label.AddText(40, 40, 36, 36, "SHIPPING LABEL 2026");
        label.AddBarcode128(40, 110, 90, "RL-2026-0001");
        label.AddQrCode(420, 220, 5, "https://renderlabels.com");
        if (label.AddText(40, 200, 24, 24, "FORBIDDEN") >= 0) return 1;

        string zpl = label.ToZpl();
        byte[] png = label.RenderPng();
        if (!zpl.Contains("^XA") || png.Length < 200 || !events.Contains("veto:field")) return 2;

        Console.WriteLine($"C# ZPL-Render OO SDK PASS (version={ZplLabelBuilder.EngineVersion}, events={events.Count}, png={png.Length}B)");
        return 0;
    }
}
