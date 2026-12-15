Imports System
Imports System.Collections.Generic
Imports CleanOffice

Module Program
    Function Main() As Integer
        Dim ver As String = CleanOfficeDocument.EngineVersion
        If ver <> "1.0.0" Then Return 1

        Dim eventCount As Integer = 0
        Using doc As New CleanOfficeDocument()
            AddHandler doc.BlockAdding, Sub(s, e)
                                            eventCount += 1
                                            If e.Text = "BLOCKED" Then e.Cancel = True
                                        End Sub
            AddHandler doc.BlockAdded, Sub(s, e) eventCount += 1
            AddHandler doc.AfterSave, Sub(s, e) eventCount += 1

            doc.Title = "VB.NET Vertrag 2026"
            doc.Author = "RenderLabels"
            doc.AddHeading(1, "Hallo {{Kunde}}")
            doc.AddParagraph("BLOCKED")
            If doc.BlockCount <> 1 Then Return 2

            doc.MailMerge(New Dictionary(Of String, String) From {{"Kunde", "Musterfirma"}})
            If Not doc.PlainText.Contains("Musterfirma") Then Return 3

            Dim docx = doc.Save("docx")
            If docx.Length < 400 Then Return 4
            Console.WriteLine($"VB.NET CleanOffice OO SDK PASS (version={ver}, events={eventCount}, docx={docx.Length}B)")
        End Using
        Return 0
    End Function
End Module
