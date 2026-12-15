Imports System
Imports RenderLabels.Zpl

Module Program
    Function Main() As Integer
        Dim events As Integer = 0
        Using lbl As New ZplLabelBuilder()
            AddHandler lbl.FieldAdding, Sub(s, e)
                                            events += 1
                                            If e.Payload.Contains("BLOCKED") Then e.Cancel = True
                                        End Sub
            AddHandler lbl.AfterRender, Sub(s, b) events += 1
            lbl.Dpi = 203
            lbl.WidthDots = 500
            lbl.HeightDots = 300
            lbl.AddText(30, 30, 32, 32, "VB.NET Versandetikett")
            lbl.AddBarcode128(30, 90, 80, "DE-998877")
            If lbl.AddText(30, 200, 24, 24, "BLOCKED") >= 0 Then Return 1
            Dim png = lbl.RenderPng()
            If png.Length < 200 OrElse events < 3 Then Return 2
            Console.WriteLine($"VB.NET ZPL-Render OO SDK PASS (events={events}, png={png.Length}B)")
        End Using
        Return 0
    End Function
End Module
