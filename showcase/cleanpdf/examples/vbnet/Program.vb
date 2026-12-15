Imports System
Imports CleanPdf

Module Program
    Function Main() As Integer
        Dim ver As String = CleanPdfDocumentBuilder.EngineVersion
        If ver <> "1.0.0" Then Return 1

        Dim eventCount As Integer = 0
        Using b As New CleanPdfDocumentBuilder()
            AddHandler b.PageAdding, Sub(s, e)
                                         eventCount += 1
                                         If e.WidthPt > 2000 Then e.Cancel = True
                                     End Sub
            AddHandler b.PageAdded, Sub(s, idx) eventCount += 1
            AddHandler b.AfterBuild, Sub(s, e) eventCount += 1

            b.Title = "VB.NET PDF 2.0 Bericht"
            b.Author = "RenderLabels"
            Dim p0 = b.AddPage()
            b.DrawText(p0, "Helvetica-Bold", 16, 50, 780, 0.1, 0.2, 0.5, "Hallo aus VB.NET + CleanPDF!")
            If b.AddPage(5000, 5000) >= 0 Then Return 2

            Dim pdf = b.Build()
            If pdf.Length < 400 Then Return 3
            Console.WriteLine($"VB.NET CleanPDF OO SDK PASS (version={ver}, pages={b.PageCount}, events={eventCount}, pdf={pdf.Length}B)")
        End Using
        Return 0
    End Function
End Module
