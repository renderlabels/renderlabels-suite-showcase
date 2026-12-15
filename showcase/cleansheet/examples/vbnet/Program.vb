Imports System
Imports CleanSheet

Module Program
    Function Main() As Integer
        Dim ver As String = CleanSheetWorkbook.EngineVersion
        If ver <> "1.0.0" Then Return 1

        Dim eventCount As Integer = 0
        Using wb As New CleanSheetWorkbook()
            AddHandler wb.CellChanging, Sub(sender, e)
                                            eventCount += 1
                                            If e.Address = "Z99" Then e.Cancel = True
                                        End Sub
            AddHandler wb.CellChanged, Sub(sender, e)
                                           eventCount += 1
                                       End Sub
            AddHandler wb.AfterRecalculate, Sub(sender, e)
                                                eventCount += 1
                                            End Sub

            wb.Title = "VB.NET Finance Workbook"
            wb.Author = "RenderLabels"
            wb.CustomProperties("Language") = "VB.NET"
            If wb.Title <> "VB.NET Finance Workbook" Then Return 2

            Dim ws = wb.Worksheets(0)
            ws.Name = "Umsatz"
            ws.TabColor = "0F766E"
            ws.FreezePanes(1, 0)

            ws("A1").Value = 200.0
            ws("A2").Formula = "=A1*1.19"
            ws("A2").ApplyStyle(New CellStyle With {.Bold = True, .NumberFormat = "#,##0.00"})
            ws("Z99").Value = "BLOCKED"
            If ws("Z99").Text <> "" Then Return 3

            wb.Recalculate()
            If ws("A2").Text <> "238" Then Return 4

            Dim xlsx As Byte() = wb.Save("xlsx")
            If xlsx.Length < 400 Then Return 5

            Console.WriteLine($"VB.NET OO SDK PASS (version={ver}, A2={ws("A2").Text}, events={eventCount}, xlsx={xlsx.Length}B)")
        End Using
        Return 0
    End Function
End Module
