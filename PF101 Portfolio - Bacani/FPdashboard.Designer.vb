<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FPdashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FPdashboard))
        btnKiosk = New FPdashboardMenuButton()
        btnInventory = New FPdashboardMenuButton()
        btnOrders = New FPdashboardMenuButton()
        btnReports = New FPdashboardMenuButton()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' btnKiosk
        ' 
        btnKiosk.BackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        btnKiosk.Cursor = Cursors.Hand
        btnKiosk.FlatAppearance.BorderColor = Color.Black
        btnKiosk.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(125), CByte(8), CByte(26))
        btnKiosk.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(210), CByte(18), CByte(45))
        btnKiosk.FlatStyle = FlatStyle.Flat
        btnKiosk.Font = New Font("Georgia", 12F, FontStyle.Bold)
        btnKiosk.ForeColor = Color.White
        btnKiosk.ImageAlign = ContentAlignment.MiddleLeft
        btnKiosk.Location = New Point(410, 144)
        btnKiosk.MenuSymbol = "▶"
        btnKiosk.Name = "btnKiosk"
        btnKiosk.Padding = New Padding(10, 0, 8, 0)
        btnKiosk.Size = New Size(443, 40)
        btnKiosk.TabIndex = 0
        btnKiosk.Text = "Start Order"
        btnKiosk.TextAlign = ContentAlignment.MiddleLeft
        btnKiosk.TextImageRelation = TextImageRelation.ImageBeforeText
        btnKiosk.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnInventory.Cursor = Cursors.Hand
        btnInventory.FlatAppearance.BorderColor = Color.White
        btnInventory.FlatAppearance.MouseDownBackColor = Color.Black
        btnInventory.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(55), CByte(55), CByte(62))
        btnInventory.FlatStyle = FlatStyle.Flat
        btnInventory.Font = New Font("Georgia", 12F, FontStyle.Bold)
        btnInventory.ForeColor = Color.White
        btnInventory.ImageAlign = ContentAlignment.MiddleLeft
        btnInventory.Location = New Point(470, 333)
        btnInventory.MenuSymbol = "▣"
        btnInventory.Name = "btnInventory"
        btnInventory.Padding = New Padding(10, 0, 8, 0)
        btnInventory.Size = New Size(404, 40)
        btnInventory.TabIndex = 2
        btnInventory.Text = "Manage Inventory"
        btnInventory.TextAlign = ContentAlignment.MiddleLeft
        btnInventory.TextImageRelation = TextImageRelation.ImageBeforeText
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' btnOrders
        ' 
        btnOrders.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnOrders.Cursor = Cursors.Hand
        btnOrders.FlatAppearance.BorderColor = Color.White
        btnOrders.FlatAppearance.MouseDownBackColor = Color.Black
        btnOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(55), CByte(55), CByte(62))
        btnOrders.FlatStyle = FlatStyle.Flat
        btnOrders.Font = New Font("Georgia", 12F, FontStyle.Bold)
        btnOrders.ForeColor = Color.White
        btnOrders.ImageAlign = ContentAlignment.MiddleLeft
        btnOrders.Location = New Point(410, 206)
        btnOrders.MenuSymbol = "☷"
        btnOrders.Name = "btnOrders"
        btnOrders.Padding = New Padding(10, 0, 8, 0)
        btnOrders.Size = New Size(443, 40)
        btnOrders.TabIndex = 1
        btnOrders.Text = "Order Queue"
        btnOrders.TextAlign = ContentAlignment.MiddleLeft
        btnOrders.TextImageRelation = TextImageRelation.ImageBeforeText
        btnOrders.UseVisualStyleBackColor = False
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnReports.Cursor = Cursors.Hand
        btnReports.FlatAppearance.BorderColor = Color.White
        btnReports.FlatAppearance.MouseDownBackColor = Color.Black
        btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(55), CByte(55), CByte(62))
        btnReports.FlatStyle = FlatStyle.Flat
        btnReports.Font = New Font("Georgia", 12F, FontStyle.Bold)
        btnReports.ForeColor = Color.White
        btnReports.ImageAlign = ContentAlignment.MiddleLeft
        btnReports.Location = New Point(470, 396)
        btnReports.MenuSymbol = "▥"
        btnReports.Name = "btnReports"
        btnReports.Padding = New Padding(10, 0, 8, 0)
        btnReports.Size = New Size(404, 40)
        btnReports.TabIndex = 3
        btnReports.Text = "Sales Reports"
        btnReports.TextAlign = ContentAlignment.MiddleLeft
        btnReports.TextImageRelation = TextImageRelation.ImageBeforeText
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        Button1.Cursor = Cursors.Hand
        Button1.FlatAppearance.BorderColor = Color.White
        Button1.FlatAppearance.BorderSize = 2
        Button1.FlatAppearance.MouseDownBackColor = Color.Black
        Button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(55), CByte(55), CByte(62))
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(12, 12)
        Button1.Name = "Button1"
        Button1.Size = New Size(72, 36)
        Button1.TabIndex = 16
        Button1.Text = "EXIT"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' FPdashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkGray
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(940, 500)
        Controls.Add(Button1)
        Controls.Add(btnReports)
        Controls.Add(btnOrders)
        Controls.Add(btnInventory)
        Controls.Add(btnKiosk)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        Name = "FPdashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FPdashboard"
        ResumeLayout(False)
    End Sub
    Friend WithEvents btnKiosk As FPdashboardMenuButton
    Friend WithEvents btnInventory As FPdashboardMenuButton
    Friend WithEvents btnOrders As FPdashboardMenuButton
    Friend WithEvents btnReports As FPdashboardMenuButton
    Friend WithEvents Button1 As Button
End Class
