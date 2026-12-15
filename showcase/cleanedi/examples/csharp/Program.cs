using System;
using RenderLabels.CleanEdi;

class Program
{
    static int Main()
    {
        int events = 0;
        using var edi = new CleanEdiSession();
        edi.SegmentAdding += (_, e) => { events++; if (e.Segment.StartsWith("BAD")) e.Cancel = true; };
        edi.SegmentAdded += (_, _) => events++;

        edi.SenderId = "DE123456";
        edi.ReceiverId = "DE987654";
        edi.AddSegment("BGM+380+INV2026+9");
        edi.AddSegment("DTM+137:20261215:102");
        if (edi.AddSegment("BAD+SEGMENT") >= 0) return 1;

        string msg = edi.ToEdifact();
        if (!msg.Contains("DE123456") || !msg.Contains("BGM+380") || events < 5) return 2;
        Console.WriteLine($"C# CleanEDI OO SDK PASS (version={CleanEdiSession.EngineVersion}, events={events}, len={msg.Length}B)");
        return 0;
    }
}
