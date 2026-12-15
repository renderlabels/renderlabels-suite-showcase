Imports System
Imports RenderLabels.CleanLayout

Module Program
    Function Main() As Integer
        Dim events As Integer = 0
        Dim graph = "{""schemaVersion"":""1.0"",""options"":{""direction"":""LR""},""nodes"":[{""id"":""a"",""label"":""Ingest"",""width"":120,""height"":60},{""id"":""b"",""label"":""Render"",""width"":120,""height"":60}],""edges"":[{""id"":""e1"",""source"":{""node"":""a""},""target"":{""node"":""b""}}]}"
        Using session As New CleanLayoutSession(graph)
            AddHandler session.OnEvent, Sub(code, json) events += 1
            session.SetProperty("node", "a", "label", "Kafka Ingest")
            If session.GetProperty("node", "a", "label") <> "Kafka Ingest" Then Return 1
            session.MoveNode("a", 80.0, 40.0)
            Dim svg = session.RenderSvg()
            If Not svg.Contains("<svg") OrElse events < 2 Then Return 2
            Console.WriteLine($"VB.NET CleanLayout OO SDK PASS (rev={session.Revision}, events={events}, svg={svg.Length}B)")
        End Using
        Return 0
    End Function
End Module
