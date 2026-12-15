using System;
using RenderLabels.CleanInvoice;

class Program
{
    static int Main()
    {
        int events = 0;
        using var inv = new CleanInvoiceBuilder();
        inv.LineAdding += (_, e) => { events++; if (e.Description == "BLOCKED") e.Cancel = true; };
        inv.TotalsRecalculated += (_, _) => events++;
        inv.AfterExport += (_, _) => events++;

        inv.InvoiceNumber = "XR-2026-100";
        inv.SellerName = "RenderLabels GmbH";
        inv.BuyerName = "Acme AG";
        inv.AddLineItem("CleanInvoice Enterprise", 1, 1490.0, 19.0);
        if (inv.AddLineItem("BLOCKED", 1, 10, 19) >= 0) return 1;

        string json = inv.ExportJson();
        if (!json.Contains("1773.10") || events < 4) return 2;
        Console.WriteLine($"C# CleanInvoice OO SDK PASS (version={CleanInvoiceBuilder.EngineVersion}, events={events}, json={json.Length}B)");
        return 0;
    }
}
