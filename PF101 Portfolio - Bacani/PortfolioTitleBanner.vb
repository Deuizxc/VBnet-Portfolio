Imports System.Drawing
Imports System.Windows.Forms

Public Class PortfolioTitleBanner
    Inherits Label

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        MyBase.OnPaintBackground(e)
        Dim w As Integer = ClientSize.Width
        Dim h As Integer = ClientSize.Height
        If h < 1 OrElse w < 1 Then Return
        Dim unit As Integer = Math.Max(1, h \ 6)
        Using redInk As New SolidBrush(Color.FromArgb(190, 12, 36))
            e.Graphics.FillPolygon(redInk, New Point() {
                New Point(0, 0), New Point(w - 6 * unit, 0),
                New Point(w - 10 * unit, h), New Point(0, h)})
        End Using
        For offset As Integer = 2 To 4 Step 2
            Dim x As Integer = w - offset * unit
            e.Graphics.FillPolygon(Brushes.White, New Point() {
                New Point(x, 0), New Point(x + unit, 0),
                New Point(x - 3 * unit, h), New Point(x - 4 * unit, h)})
        Next
    End Sub
End Class
