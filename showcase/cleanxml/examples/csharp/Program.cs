using System;
using RenderLabels.CleanXml;

class Program
{
    static int Main()
    {
        int events = 0;
        using var xml = new CleanXmlSession();
        xml.BeforeParse += (_, _) => events++;
        xml.AfterParse += (_, _) => events++;
        xml.Pretty = true;
        xml.ValidateDtd = false;

        string parsed = xml.LoadXml("<order id='42'><total>199.90</total></order>");
        string xp = xml.QueryXPath("/order/total");
        if (!parsed.Contains("\"ok\":true") || !xp.Contains("199.90") || events < 2) return 1;
        Console.WriteLine($"C# CleanXML OO SDK PASS (version={CleanXmlSession.EngineVersion}, events={events})");
        return 0;
    }
}
