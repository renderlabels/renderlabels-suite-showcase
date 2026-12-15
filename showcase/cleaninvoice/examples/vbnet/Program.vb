Imports System
Imports RenderLabels.CleanInvoice

Module Program
    Function Main() As Integer
        Dim ev As Integer = 0
        Using inv As New CleanInvoiceBuilder()
            AddHandler inv.LineAdding, Sub(s, e)
                                           ev += 1
                                           If e.Description = "BLOCKED" Then e.Cancel = True
                                       End Sub
            AddHandler inv.TotalsRecalculated, Sub(s, j) ev += 1
            inv.InvoiceNumber = "VB-2026-01"
            inv.AddLineItem("Beratung", 2, 500.0, 19.0)
            If inv.AddLineItem("BLOCKED", 1, 1, 19) >= 0 Then Return 1
            Dim js = inv.ExportJson()
            If Not js.Contains("1190.00") OrElse ev < 3 Then Return 2
            Console.WriteLine($"VB.NET CleanInvoice OO SDK PASS (events={ev}, json={js.Length}B)")
        End Using
        Return 0
    End Function
End Module
