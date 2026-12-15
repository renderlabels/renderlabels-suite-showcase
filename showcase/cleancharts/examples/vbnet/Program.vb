Imports System
Imports RenderLabels.CleanCharts

Module Program
    Function Main() As Integer
        Dim events As Integer = 0
        Using chart As New CleanChart()
            AddHandler chart.SeriesAdding, Sub(s, e)
                                               events += 1
                                               If e.Name = "BLOCKED" Then e.Cancel = True
                                           End Sub
            AddHandler chart.AfterRender, Sub(s, b) events += 1
            chart.ChartType = "line"
            chart.Title = "VB.NET Umsatzverlauf"
            chart.SetCategories("Jan", "Feb", "Mar")
            chart.AddSeries("2026", 100, 130, 175)
            If chart.AddSeries("BLOCKED", 1, 2, 3) >= 0 Then Return 1
            Dim svg = chart.RenderSvg()
            If Not svg.Contains("<svg") OrElse events < 2 Then Return 2
            Console.WriteLine($"VB.NET CleanCharts OO SDK PASS (events={events}, svg={svg.Length}B)")
        End Using
        Return 0
    End Function
End Module
