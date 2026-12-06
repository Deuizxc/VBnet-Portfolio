<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FPkiosk
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New PortfolioTitleBanner()
        pnlCategories = New FlowLayoutPanel()
        btnCatBurgers = New PortfolioCommandButton()
        btnCatDrinks = New PortfolioCommandButton()
        btnCatDesserts = New PortfolioCommandButton()
        flpMenuGrid = New KioskPhotoMenuGrid()
        pnlCartContainer = New Panel()
        lblCartHeader = New Label()
        flpCartItems = New FlowLayoutPanel()
        lblTaxLabel = New Label()
        lblTaxValue = New Label()
        lblTotalLabel = New Label()
        lblTotalValue = New Label()
        btnPay = New PortfolioCommandButton()
        btnBack = New PortfolioCommandButton()
        pnlCategories.SuspendLayout()
        pnlCartContainer.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = False
        lblTitle.Font = New Font("Arial", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblTitle.ForeColor = Color.WhiteSmoke
        lblTitle.Location = New Point(30, 15)
        lblTitle.BackColor = Color.FromArgb(20, 20, 23)
        lblTitle.Padding = New Padding(10, 0, 0, 0)
        lblTitle.UseMnemonic = False
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(520, 37)
        lblTitle.TabIndex = 0
        lblTitle.Text = "SELF-ORDER KIOSK POS"
        ' 
        ' pnlCategories
        ' 
        pnlCategories.BackColor = Color.FromArgb(39, 39, 44)
        pnlCategories.Controls.Add(btnCatBurgers)
        pnlCategories.Controls.Add(btnCatDrinks)
        pnlCategories.Controls.Add(btnCatDesserts)
        pnlCategories.Location = New Point(30, 60)
        pnlCategories.Name = "pnlCategories"
        pnlCategories.Size = New Size(540, 50)
        pnlCategories.TabIndex = 1
        ' 
        ' btnCatBurgers
        ' 
        btnCatBurgers.BackColor = Color.FromArgb(20, 20, 23)
        btnCatBurgers.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnCatBurgers.FlatAppearance.BorderSize = 0
        btnCatBurgers.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnCatBurgers.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnCatBurgers.FlatStyle = FlatStyle.Flat
        btnCatBurgers.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnCatBurgers.ForeColor = Color.WhiteSmoke
        btnCatBurgers.Location = New Point(8, 8)
        btnCatBurgers.Margin = New Padding(8)
        btnCatBurgers.Name = "btnCatBurgers"
        btnCatBurgers.Size = New Size(164, 35)
        btnCatBurgers.TabIndex = 0
        btnCatBurgers.Text = "MEALS"
        btnCatBurgers.UseVisualStyleBackColor = False
        ' 
        ' btnCatDrinks
        ' 
        btnCatDrinks.BackColor = Color.FromArgb(20, 20, 23)
        btnCatDrinks.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnCatDrinks.FlatAppearance.BorderSize = 0
        btnCatDrinks.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnCatDrinks.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnCatDrinks.FlatStyle = FlatStyle.Flat
        btnCatDrinks.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnCatDrinks.ForeColor = Color.WhiteSmoke
        btnCatDrinks.Location = New Point(188, 8)
        btnCatDrinks.Margin = New Padding(8)
        btnCatDrinks.Name = "btnCatDrinks"
        btnCatDrinks.Size = New Size(164, 35)
        btnCatDrinks.TabIndex = 1
        btnCatDrinks.Text = "DRINKS"
        btnCatDrinks.UseVisualStyleBackColor = False
        ' 
        ' btnCatDesserts
        ' 
        btnCatDesserts.BackColor = Color.FromArgb(20, 20, 23)
        btnCatDesserts.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnCatDesserts.FlatAppearance.BorderSize = 0
        btnCatDesserts.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnCatDesserts.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnCatDesserts.FlatStyle = FlatStyle.Flat
        btnCatDesserts.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnCatDesserts.ForeColor = Color.WhiteSmoke
        btnCatDesserts.Location = New Point(368, 8)
        btnCatDesserts.Margin = New Padding(8)
        btnCatDesserts.Name = "btnCatDesserts"
        btnCatDesserts.Size = New Size(164, 35)
        btnCatDesserts.TabIndex = 2
        btnCatDesserts.Text = "DESSERTS"
        btnCatDesserts.UseVisualStyleBackColor = False
        ' 
        ' flpMenuGrid
        ' 
        flpMenuGrid.AutoScroll = True
        flpMenuGrid.BackColor = Color.FromArgb(20, 20, 23)
        flpMenuGrid.BorderStyle = BorderStyle.FixedSingle
        flpMenuGrid.Location = New Point(30, 120)
        flpMenuGrid.Name = "flpMenuGrid"
        flpMenuGrid.Size = New Size(540, 305)
        flpMenuGrid.TabIndex = 2
        ' 
        ' pnlCartContainer
        ' 
        pnlCartContainer.BackColor = Color.FromArgb(39, 39, 44)
        pnlCartContainer.BorderStyle = BorderStyle.FixedSingle
        pnlCartContainer.Controls.Add(lblCartHeader)
        pnlCartContainer.Controls.Add(flpCartItems)
        pnlCartContainer.Controls.Add(lblTaxLabel)
        pnlCartContainer.Controls.Add(lblTaxValue)
        pnlCartContainer.Controls.Add(lblTotalLabel)
        pnlCartContainer.Controls.Add(lblTotalValue)
        pnlCartContainer.Controls.Add(btnPay)
        pnlCartContainer.Controls.Add(btnBack)
        pnlCartContainer.Location = New Point(585, 15)
        pnlCartContainer.Name = "pnlCartContainer"
        pnlCartContainer.Size = New Size(340, 410)
        pnlCartContainer.TabIndex = 3
        ' 
        ' lblCartHeader
        ' 
        lblCartHeader.AutoSize = True
        lblCartHeader.Font = New Font("Arial", 11.25F, FontStyle.Bold Or FontStyle.Italic)
        lblCartHeader.ForeColor = Color.WhiteSmoke
        lblCartHeader.Location = New Point(15, 12)
        lblCartHeader.Padding = New Padding(7, 0, 7, 0)
        lblCartHeader.BackColor = Color.FromArgb(184, 12, 36)
        lblCartHeader.Name = "lblCartHeader"
        lblCartHeader.Size = New Size(106, 20)
        lblCartHeader.TabIndex = 0
        lblCartHeader.Text = "Current Order"
        ' 
        ' flpCartItems
        ' 
        flpCartItems.AutoScroll = True
        flpCartItems.BackColor = Color.FromArgb(20, 20, 23)
        flpCartItems.Location = New Point(15, 45)
        flpCartItems.Name = "flpCartItems"
        flpCartItems.Size = New Size(308, 200)
        flpCartItems.TabIndex = 1
        ' 
        ' lblTaxLabel
        ' 
        lblTaxLabel.AutoSize = True
        lblTaxLabel.ForeColor = Color.WhiteSmoke
        lblTaxLabel.Location = New Point(15, 258)
        lblTaxLabel.Name = "lblTaxLabel"
        lblTaxLabel.Size = New Size(57, 15)
        lblTaxLabel.TabIndex = 2
        lblTaxLabel.Text = "Tax (12%)"
        ' 
        ' lblTaxValue
        ' 
        lblTaxValue.AutoSize = True
        lblTaxValue.ForeColor = Color.WhiteSmoke
        lblTaxValue.Location = New Point(255, 258)
        lblTaxValue.Name = "lblTaxValue"
        lblTaxValue.Size = New Size(35, 15)
        lblTaxValue.TabIndex = 3
        lblTaxValue.Text = "₱0.00"
        ' 
        ' lblTotalLabel
        ' 
        lblTotalLabel.AutoSize = True
        lblTotalLabel.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        lblTotalLabel.ForeColor = Color.WhiteSmoke
        lblTotalLabel.Location = New Point(15, 285)
        lblTotalLabel.Name = "lblTotalLabel"
        lblTotalLabel.Size = New Size(44, 20)
        lblTotalLabel.TabIndex = 4
        lblTotalLabel.Text = "Total"
        ' 
        ' lblTotalValue
        ' 
        lblTotalValue.AutoSize = True
        lblTotalValue.Font = New Font("Segoe UI", 12.25F, FontStyle.Bold)
        lblTotalValue.ForeColor = Color.WhiteSmoke
        lblTotalValue.Location = New Point(220, 283)
        lblTotalValue.Name = "lblTotalValue"
        lblTotalValue.Size = New Size(56, 23)
        lblTotalValue.TabIndex = 5
        lblTotalValue.Text = "₱0.00"
        ' 
        ' btnPay
        ' 
        btnPay.BackColor = Color.FromArgb(184, 12, 36)
        btnPay.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnPay.FlatAppearance.BorderSize = 0
        btnPay.FlatAppearance.MouseDownBackColor = Color.FromArgb(137, 9, 29)
        btnPay.FlatAppearance.MouseOverBackColor = Color.FromArgb(137, 9, 29)
        btnPay.FlatStyle = FlatStyle.Flat
        btnPay.Font = New Font("Arial", 10F, FontStyle.Bold Or FontStyle.Italic)
        btnPay.ForeColor = Color.WhiteSmoke
        btnPay.Location = New Point(15, 320)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(145, 38)
        btnPay.TabIndex = 6
        btnPay.Text = "CHECKOUT"
        btnPay.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(20, 20, 23)
        btnBack.FlatAppearance.BorderColor = Color.WhiteSmoke
        btnBack.FlatAppearance.BorderSize = 0
        btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Arial", 10F, FontStyle.Bold Or FontStyle.Italic)
        btnBack.ForeColor = Color.WhiteSmoke
        btnBack.Location = New Point(175, 320)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(145, 38)
        btnBack.TabIndex = 7
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' FPkiosk
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(20, 20, 23)
        ClientSize = New Size(940, 440)
        Controls.Add(pnlCartContainer)
        Controls.Add(flpMenuGrid)
        Controls.Add(pnlCategories)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.None
        Name = "FPkiosk"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FPkiosk"
        pnlCategories.ResumeLayout(False)
        pnlCartContainer.ResumeLayout(False)
        pnlCartContainer.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents pnlCategories As FlowLayoutPanel
    Friend WithEvents btnCatBurgers As Button
    Friend WithEvents btnCatDrinks As Button
    Friend WithEvents btnCatDesserts As Button
    Friend WithEvents flpMenuGrid As KioskPhotoMenuGrid
    Friend WithEvents pnlCartContainer As Panel
    Friend WithEvents lblCartHeader As Label
    Friend WithEvents flpCartItems As FlowLayoutPanel
    Friend WithEvents lblTaxLabel As Label
    Friend WithEvents lblTaxValue As Label
    Friend WithEvents lblTotalLabel As Label
    Friend WithEvents lblTotalValue As Label
    Friend WithEvents btnPay As Button
    Friend WithEvents btnBack As Button
End Class

' Frames product pictures created by the kiosk, including cards added after a category change.
Public Class KioskPhotoMenuGrid
    Inherits FlowLayoutPanel

    Private ReadOnly crops As New System.Runtime.CompilerServices.ConditionalWeakTable(Of Image, PhotoCrop)()

    Protected Overrides Sub OnControlAdded(e As ControlEventArgs)
        MyBase.OnControlAdded(e)
        Watch(e.Control)
    End Sub

    Private Sub Watch(child As Control)
        RemoveHandler child.ControlAdded, AddressOf ChildAdded
        AddHandler child.ControlAdded, AddressOf ChildAdded
        Dim photo = TryCast(child, PictureBox)
        If photo IsNot Nothing Then
            photo.BackColor = Color.White
            RemoveHandler photo.Paint, AddressOf FramePhoto
            AddHandler photo.Paint, AddressOf FramePhoto
        End If
        For Each nested As Control In child.Controls
            Watch(nested)
        Next
    End Sub

    Private Sub ChildAdded(sender As Object, e As ControlEventArgs)
        Watch(e.Control)
    End Sub

    Private Sub FramePhoto(sender As Object, e As PaintEventArgs)
        Dim photo = DirectCast(sender, PictureBox)
        Dim source As Image = If(photo.Image, photo.BackgroundImage)
        If source Is Nothing Then Return
        Dim w = photo.ClientSize.Width
        Dim h = photo.ClientSize.Height
        If w < 8 OrElse h < 8 Then Return

        Dim crop = crops.GetValue(source, Function(img) New PhotoCrop(img)).Bounds
        Dim margin = Math.Max(2, CInt(Math.Min(w, h) * 0.06))
        Dim scale = Math.Min((w - 2 * margin) / crop.Width, (h - 2 * margin) / crop.Height)
        Dim dw = CSng(crop.Width * scale)
        Dim dh = CSng(crop.Height * scale)
        Dim target As New RectangleF((w - dw) / 2.0F, (h - dh) / 2.0F, dw, dh)
        Dim state = e.Graphics.Save()
        Try
            e.Graphics.Clear(Color.White)
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic
            e.Graphics.DrawImage(source, target, crop, GraphicsUnit.Pixel)
            Dim corner = Math.Max(4, Math.Min(w, h) \ 8)
            Using accent As New SolidBrush(Color.FromArgb(184, 12, 36))
                e.Graphics.FillPolygon(accent, New Point() {New Point(w - corner, 0), New Point(w, 0), New Point(w, corner)})
            End Using
        Finally
            e.Graphics.Restore(state)
        End Try
    End Sub

    Private Class PhotoCrop
        Public ReadOnly Bounds As RectangleF

        Public Sub New(source As Image)
            Bounds = New RectangleF(0, 0, source.Width, source.Height)
            Const side As Integer = 96
            Using sample As New Bitmap(side, side)
                Using g = Graphics.FromImage(sample)
                    g.Clear(Color.White)
                    g.DrawImage(source, New Rectangle(0, 0, side, side))
                End Using
                Dim paper = sample.GetPixel(0, 0)
                If Math.Min(paper.R, Math.Min(paper.G, paper.B)) < 220 Then Return
                For Each pt As Point In {New Point(side - 1, 0), New Point(0, side - 1), New Point(side - 1, side - 1)}
                    If Diff(sample.GetPixel(pt.X, pt.Y), paper) > 12 Then Return
                Next
                Dim left = side, top = side, right = -1, bottom = -1
                For y As Integer = 0 To side - 1
                    For x As Integer = 0 To side - 1
                        If Diff(sample.GetPixel(x, y), paper) > 15 Then
                            left = Math.Min(left, x)
                            top = Math.Min(top, y)
                            right = Math.Max(right, x)
                            bottom = Math.Max(bottom, y)
                        End If
                    Next
                Next
                If right - left < 8 OrElse bottom - top < 8 Then Return
                left = Math.Max(0, left - 3)
                top = Math.Max(0, top - 3)
                right = Math.Min(side, right + 4)
                bottom = Math.Min(side, bottom + 4)
                Bounds = RectangleF.FromLTRB(left / CSng(side) * source.Width, top / CSng(side) * source.Height,
                                             right / CSng(side) * source.Width, bottom / CSng(side) * source.Height)
            End Using
        End Sub

        Private Shared Function Diff(a As Color, b As Color) As Integer
            Return Math.Max(Math.Abs(CInt(a.R) - b.R), Math.Max(Math.Abs(CInt(a.G) - b.G), Math.Abs(CInt(a.B) - b.B)))
        End Function
    End Class
End Class
