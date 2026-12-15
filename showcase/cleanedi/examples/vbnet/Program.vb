Imports System
Imports RenderLabels.CleanEdi

Module Program
    Function Main() As Integer
        Dim ev As Integer = 0
        Using edi As New CleanEdiSession()
            AddHandler edi.SegmentAdding, Sub(s, e)
                                              ev += 1
                                              If e.Segment.StartsWith("BAD") Then e.Cancel = True
                                          End Sub
            edi.SenderId = "VB_SENDER"
            edi.AddSegment("BGM+380+VB01+9")
            If edi.AddSegment("BAD+X") >= 0 Then Return 1
            Dim msg = edi.ToEdifact()
            If Not msg.Contains("VB_SENDER") OrElse ev < 2 Then Return 2
            Console.WriteLine($"VB.NET CleanEDI OO SDK PASS (events={ev}, len={msg.Length}B)")
        End Using
        Return 0
    End Function
End Module
