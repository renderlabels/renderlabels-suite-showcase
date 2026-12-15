using System;
using System.Collections.Generic;
using CleanPdf;

class Program
{
    static int Main()
    {
        string ver = CleanPdfDocumentBuilder.EngineVersion;
        if (ver != "1.0.0") return 1;

        var events = new List<string>();
        using var builder = new CleanPdfDocumentBuilder();

        builder.PdfPropertyChanged += (_, e) => events.Add($"prop:{e.Key}={e.NewValue}");
        builder.PageAdding += (_, e) => { if (e.WidthPt > 2000) { events.Add("veto:page"); e.Cancel = true; } };
        builder.PageAdded += (_, idx) => events.Add($"page:{idx}");
        builder.AfterBuild += (_, e) => events.Add($"built:{e.PageCount}p:{e.ByteCount}B");

        builder.Title = "CleanPDF 2.0 Enterprise Invoice";
        builder.Author = "RenderLabels";
        builder.Subject = "ISO 32000-2";
        builder.CustomProperties["InvoiceNo"] = "INV-2026-001";
        if (builder.Title != "CleanPDF 2.0 Enterprise Invoice") return 2;

        int p0 = builder.AddPage();
        builder.FillRect(p0, 40, 760, 515, 42, 0.08, 0.22, 0.50);
        builder.DrawText(p0, "Helvetica-Bold", 18, 52, 774, 1, 1, 1, "CleanPDF 2.0 Enterprise SDK");
        builder.DrawText(p0, "Helvetica", 11, 52, 720, 0.1, 0.1, 0.1, "Generated via C# OO SDK with native properties & events.");
        builder.AddTextField(p0, "CustomerName", 52, 660, 280, 684, "Acme GmbH", 11);
        builder.AddCheckbox(p0, "Accepted", 52, 625, 68, 641, true);
        builder.AddOutline(p0, "Cover Page");

        // Veto oversized page
        if (builder.AddPage(5000, 5000) >= 0) return 3;
        if (builder.PageCount != 1) return 4;

        byte[] pdf = builder.Build(compressedXref: true);
        if (pdf.Length < 500) return 5;

        using var doc = CleanPdfDocument.Open(pdf);
        if (doc.PageCount != 1) return 6;
        if (!events.Contains("veto:page")) return 7;

        Console.WriteLine($"C# CleanPDF OO SDK PASS (version={ver}, pages={doc.PageCount}, events={events.Count}, pdf={pdf.Length}B)");
        return 0;
    }
}
