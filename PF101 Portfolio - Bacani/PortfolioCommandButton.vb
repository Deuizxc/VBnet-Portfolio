Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class PortfolioCommandButton
    Inherits Button

    Public Sub New()
        DoubleBuffered = True
    End Sub

    Private Function Outline() As Point()
        Dim rightEdge As Integer = ClientSize.Width - 1
        Dim bottom As Integer = ClientSize.Height - 1
        Dim cut As Integer = Math.Min(rightEdge \ 6, bottom \ 3)
        Return New Point() {New Point(cut, 0), New Point(rightEdge, 0),
                            New Point(rightEdge - cut, bottom), New Point(0, bottom)}
    End Function

    Protected Overrides Sub OnSizeChanged(e As EventArgs)
        MyBase.OnSizeChanged(e)
        If ClientSize.Width < 4 OrElse ClientSize.Height < 4 Then Return
        Using path As New GraphicsPath()
            path.AddPolygon(Outline())
            Region = New Region(path)
        End Using
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If ClientSize.Width < 4 OrElse ClientSize.Height < 4 Then Return
        Dim points As Point() = Outline()
        Using edge As New Pen(If(Focused AndAlso ShowFocusCues, Color.White, FlatAppearance.BorderColor), 2.0F)
            e.Graphics.DrawPolygon(edge, points)
        End Using
    End Sub
End Class
