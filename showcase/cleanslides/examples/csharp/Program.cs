using System;
using System.Collections.Generic;
using CleanSlides;

class Program
{
    static int Main()
    {
        string ver = CleanSlidesPresentation.EngineVersion;
        if (ver != "1.0.0") return 1;

        var events = new List<string>();
        using var pres = new CleanSlidesPresentation();

        pres.PresentationPropertyChanged += (_, e) => events.Add($"prop:{e.Scope}.{e.Key}={e.NewValue}");
        pres.SlideAdding += (_, e) => { if (e.Title == "FORBIDDEN") { events.Add("veto:slide"); e.Cancel = true; } };
        pres.SlideAdded += (s, e) => events.Add($"slide:{e.SlideIndex}@{((CleanSlidesPresentation)s!).Title}");
        pres.ShapeAdded += (_, id) => events.Add($"shape:{id}");
        pres.AfterSave += (_, e) => events.Add($"save:{e.Format}:{e.ByteCount}");
        pres.AfterRender += (_, bytes) => events.Add($"pdf:{bytes}");

        pres.Title = "Q4 Executive Deck";
        pres.Author = "RenderLabels";
        pres.Company = "RenderLabels";
        pres.AspectRatio = "16:9";
        pres.CustomProperties["Quarter"] = "Q4-2026";
        if (pres.Title != "Q4 Executive Deck" || pres.CustomProperties["Quarter"] != "Q4-2026") return 2;

        var s1 = pres.Slides.Add("Welcome {{Client}}")!;
        s1.Notes = "Introduce roadmap and KPIs";
        s1.AddTextBox("Revenue grew 42% YoY", bold: true);
        s1.AddTable(new[] { new[] { "Region", "Growth" }, new[] { "DACH", "+48%" } });

        if (pres.Slides.Add("FORBIDDEN") is not null) return 3; // vetoed!
        var s2 = pres.Slides.Add("Appendix")!;
        s2.Hidden = true;

        pres.MergeTemplate(new Dictionary<string, string> { ["Client"] = "Acme AG" });
        if (!s1.PlainText.Contains("Acme AG")) return 4;

        byte[] pptx = pres.Save("pptx");
        byte[] pdf = pres.ToPdf(SlidePdfProfile.PdfUa1Tagged, SlidePdfMode.Slides);
        string svg = s1.RenderSvg();
        if (pptx.Length < 500 || pdf.Length < 500 || !svg.Contains("<svg")) return 5;

        using var reopened = CleanSlidesPresentation.Open(pptx);
        if (reopened.Title != "Q4 Executive Deck" || reopened.Slides.Count != 2) return 6;
        if (!events.Contains("veto:slide")) return 7;

        Console.WriteLine($"CSHARP_OK version={ver} slides={reopened.Slides.Count} events={events.Count} pptx={pptx.Length}B pdf={pdf.Length}B");
        return 0;
    }
}
