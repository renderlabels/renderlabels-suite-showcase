using System;
using System.Collections.Generic;
using CleanSheet;

class Program
{
    static int Main()
    {
        string ver = CleanSheetWorkbook.EngineVersion;
        if (ver != "1.0.0") return 1;

        var events = new List<string>();
        using var wb = new CleanSheetWorkbook();

        // 1. Subscribe to native-backed C# events (including cancelable veto & validation!)
        wb.WorkbookPropertyChanged += (_, e) => events.Add($"prop:{e.Scope}.{e.PropertyName}={e.NewValue}");
        wb.SheetAdded += (_, e) => events.Add($"sheet_added:{e.Name}");
        wb.SheetRenamed += (_, e) => events.Add($"sheet_renamed:{e.OldName}->{e.NewName}");
        wb.StyleChanged += (_, e) => events.Add($"style:{e.Range}({e.CellsStyled})");
        wb.AfterRecalculate += (_, e) => events.Add($"recalc:{e.EvaluatedCells}");
        wb.AfterSave += (_, e) => events.Add($"save:{e.Format}:{e.ByteCount}");

        // Cancelable CellChanging veto test (blocks writes to Z99)
        wb.CellChanging += (_, e) =>
        {
            if (e.Address == "Z99")
            {
                events.Add("veto:Z99");
                e.Cancel = true;
            }
        };

        // Reentrant CellChanged handler (reads workbook property from inside native callback -> zero deadlock!)
        wb.CellChanged += (sender, e) =>
        {
            var title = ((CleanSheetWorkbook)sender!).Title;
            events.Add($"cell:{e.Address}={e.NewValue}@{title}");
        };

        // ValidationFailed event handler that rejects out-of-range values
        wb.ValidationFailed += (_, e) =>
        {
            events.Add($"validation_failed:{e.Address}={e.AttemptedValue}");
            e.Cancel = true;
        };

        // 2. Workbook properties (Core + Extended + Custom)
        wb.Title = "Q4 Revenue Report";
        wb.Author = "RenderLabels SDK";
        wb.Company = "RenderLabels";
        wb.CalcMode = CalcMode.Automatic;
        wb.CustomProperties["Department"] = "Finance";
        if (wb.Title != "Q4 Revenue Report" || wb.CustomProperties["Department"] != "Finance") return 2;

        // 3. Worksheet properties, styling, formulas, freeze panes, page setup
        var ws = wb.Worksheets[0];
        ws.Name = "Revenue";
        ws.TabColor = "1D4ED8";
        ws.ZoomPercent = 115;
        ws.FreezePanes(1, 0);
        ws.ShowGridlines = true;
        ws.PageSetup.Orientation = PageOrientation.Landscape;
        ws.PageSetup.Header = "Confidential - Q4";

        ws["A1"].Value = "Item";
        ws["B1"].Value = "Net";
        ws["C1"].Value = "Gross";
        ws.Range("A1:C1").ApplyStyle(new CellStyle
        {
            FontName = "Segoe UI",
            FontSize = 12,
            Bold = true,
            FontColor = "FFFFFF",
            FillColor = "1E3A8A",
            BorderAll = "thin",
            BorderColor = "0F172A",
            Horizontal = "center"
        });

        ws["A2"].Value = "License";
        ws["B2"].Value = 1000.0;
        ws["C2"].Formula = "=B2*1.19";
        ws["B2"].ApplyStyle(new CellStyle { NumberFormat = "#,##0.00" });
        ws["C2"].ApplyStyle(new CellStyle { NumberFormat = "#,##0.00", Bold = true });
        ws["C2"].Comment = "Includes 19% VAT";
        ws["A2"].SetHyperlink("https://renderlabels.com", "RenderLabels");

        // Test cancelable CellChanging veto
        ws["Z99"].Value = "BLOCKED";
        if (ws["Z99"].Text != "") return 3;

        // Test DataValidation + ValidationFailed event rejection
        ws.AddDataValidation("B2:B10", "decimal", "0", "100000", false, "Range Error", "Must be 0..100000");
        ws["B3"].Value = -50.0; // rejected by ValidationFailed handler!
        if (ws["B3"].Text != "") return 4;
        ws["B3"].Value = 2500.0;
        if (ws["B3"].Text != "2500") return 5;

        // Conditional formatting, Table, Defined Name, Second sheet
        ws.AddConditionalFormat("C2:C10", "expression", "C2>1000", "DCFCE7", 1, true);
        ws.AddTable("RevenueTable", "A1:C3", headerRow: true, totalsRow: false);
        wb.DefineName("VatRate", "0.19");
        var summary = wb.Worksheets.Add("Summary");
        summary["A1"].Value = "Total Gross";
        summary["B1"].Formula = "=Revenue!C2";

        // Recalculate & verify
        var recalc = wb.Recalculate();
        if (ws["C2"].Text != "1190") return 6;
        if (summary["B1"].Text != "1190") return 7;

        // Dependency tracing
        var precs = ws["C2"].TracePrecedents();
        if (precs.Count == 0) return 8;

        // Undo / Redo test (via InsertRows checkpoint)
        ws.InsertRows(1, 1);
        if (!wb.Undo()) return 9;
        if (!wb.Redo()) return 10;
        if (!wb.Undo()) return 11;

        // Save XLSX + validate roundtrip + live PDF & SVG
        byte[] xlsx = wb.Save("xlsx");
        if (xlsx.Length < 500) return 12;
        using var reopened = CleanSheetWorkbook.Open(xlsx);
        if (reopened.Title != "Q4 Revenue Report") return 13;
        if (reopened.Company != "RenderLabels") return 14;
        if (reopened.CustomProperties["Department"] != "Finance") return 15;
        if (reopened.Worksheets.Count != 2) return 16;

        byte[] pdf = wb.ToPdf();
        if (pdf.Length < 200) return 17;
        string svg = ws.RenderSvg();
        if (!svg.Contains("<svg")) return 18;

        // Verify events actually fired!
        if (!events.Contains("veto:Z99")) return 19;
        if (!events.Contains("validation_failed:B3=-50")) return 20;
        if (!events.Exists(e => e.StartsWith("recalc:"))) return 21;
        if (!events.Exists(e => e.StartsWith("save:xlsx:"))) return 22;

        Console.WriteLine($"C# OO SDK PASS (version={ver}, C2={ws["C2"].Text}, sheets={reopened.Worksheets.Count}, events={events.Count}, xlsx={xlsx.Length}B, pdf={pdf.Length}B)");
        return 0;
    }
}
