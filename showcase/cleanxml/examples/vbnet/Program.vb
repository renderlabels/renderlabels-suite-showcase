Imports System
Imports RenderLabels.CleanXml

Module Program
    Function Main() As Integer
        Dim ev As Integer = 0
        Using xml As New CleanXmlSession()
            AddHandler xml.AfterParse, Sub(s, j) ev += 1
            Dim res = xml.LoadXml("<doc><item>Hallo VB</item></doc>")
            If Not res.Contains("""ok"":true") OrElse ev < 1 Then Return 1
            Console.WriteLine($"VB.NET CleanXML OO SDK PASS (events={ev})")
        End Using
        Return 0
    End Function
End Module
