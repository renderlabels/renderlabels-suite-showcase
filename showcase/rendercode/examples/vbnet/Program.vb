Imports System
Imports RenderLabels.RenderCode

Module Program
    Function Main() As Integer
        Dim events As Integer = 0
        Using enc As New RenderCodeEncoder()
            AddHandler enc.BeforeEncode, Sub(s, e)
                                             events += 1
                                             If e.Data = "BLOCKED" Then e.Cancel = True
                                         End Sub
            AddHandler enc.AfterEncode, Sub(s, b) events += 1
            enc.Symbology = "code128"
            enc.Data = "RL-VB-2026"
            enc.Scale = 4
            Dim svg = enc.RenderSvg()
            enc.Data = "BLOCKED"
            If enc.RenderSvg() <> "" OrElse Not svg.Contains("<svg") Then Return 1
            Console.WriteLine($"VB.NET RenderCode OO SDK PASS (events={events}, svg={svg.Length}B)")
        End Using
        Return 0
    End Function
End Module
