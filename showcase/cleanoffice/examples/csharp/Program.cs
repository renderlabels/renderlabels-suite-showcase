using System;
using System.Collections.Generic;
using CleanOffice;

class Program
{
    static int Main()
    {
        string ver = CleanOfficeDocument.EngineVersion;
        if (ver != "1.0.0") return 1;

        var events = new List<string>();
        using var doc = new CleanOfficeDocument();

        doc.DocumentPropertyChanged += (_, e) => events.Add($"prop:{e.Key}={e.NewValue}");
        doc.BlockAdding += (_, e) => { if (e.Text == "FORBIDDEN") { events.Add("veto:block"); e.Cancel = true; } };
        doc.BlockAdded += (s, e) => events.Add($"added:{e.Kind}@{((CleanOfficeDocument)s!).Title}");
        doc.ParagraphChanging += (_, e) => { if (e.NewText == "VETO") { events.Add("veto:para"); e.Cancel = true; } };
        doc.ParagraphChanged += (_, e) => events.Add($"para_changed:{e.Index}");
        doc.MergeFieldResolving += (_, e) => events.Add($"merge:{e.FieldName}");
        doc.AfterSave += (_, e) => events.Add($"save:{e.Format}:{e.ByteCount}");
        doc.AfterRender += (_, bytes) => events.Add($"pdf:{bytes}");

        doc.Title = "Enterprise Contract 2026";
        doc.Author = "RenderLabels";
        doc.Language = "de-DE";
        doc.CustomProperties["ContractId"] = "CTR-2026-01";
        doc.Section.HeaderText = "RenderLabels Confidential";
        doc.Section.FooterText = "Page 1";

        if (doc.Title != "Enterprise Contract 2026" || doc.CustomProperties["ContractId"] != "CTR-2026-01") return 2;

        doc.AddHeading(1, "Service Agreement for {{Customer}}");
        int pIdx = doc.AddParagraph("Contract value: {{Amount}} EUR", new ParagraphStyleOptions { Bold = true, FontSize = 12, Color = "1E3A8A" });
        doc.AddParagraph("FORBIDDEN"); // vetoed!
        if (doc.BlockCount != 2) return 3;

        if (doc.SetParagraphText(pIdx, "VETO")) return 4; // vetoed!
        doc.AddTable(new[] { new[] { "Item", "Price" }, new[] { "CleanOffice SDK", "1990 EUR" } }, hasHeader: true);

        int merged = doc.MailMerge(new Dictionary<string, string> { ["Customer"] = "Acme GmbH", ["Amount"] = "1990" });
        if (merged < 2) return 5;
        if (!doc.PlainText.Contains("Acme GmbH")) return 6;

        byte[] docx = doc.Save("docx");
        byte[] pdf = doc.ToPdf(PdfExportProfile.PdfUa1Tagged);
        if (docx.Length < 500 || pdf.Length < 500) return 7;

        using var reopened = CleanOfficeDocument.Open(docx);
        if (reopened.Title != "Enterprise Contract 2026") return 8;
        if (!events.Contains("veto:block") || !events.Contains("veto:para")) return 9;

        Console.WriteLine($"C# CleanOffice OO SDK PASS (version={ver}, blocks={doc.BlockCount}, events={events.Count}, docx={docx.Length}B, pdf_ua={pdf.Length}B)");
        return 0;
    }
}
