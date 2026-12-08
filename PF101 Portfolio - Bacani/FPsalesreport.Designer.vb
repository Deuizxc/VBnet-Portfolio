<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FPsalesreport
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FPsalesreport))
        lblTitle = New PortfolioTitleBanner()
        btnBack = New PortfolioCommandButton()
        pnlCard1 = New Panel()
        lblTotalRevenue = New Label()
        lblRevTitle = New Label()
        pnlCard2 = New Panel()
        lblTotalTxn = New Label()
        lblTxnTitle = New Label()
        pnlCard3 = New Panel()
        lblAvgTicket = New Label()
        lblAvgTitle = New Label()
        btnExport = New PortfolioCommandButton()
        dgvSales = New DataGridView()
        txtSearch = New TextBox()
        lblSearch = New Label()
        lblGridHeader = New Label()
        pnlCard1.SuspendLayout()
        pnlCard2.SuspendLayout()
        pnlCard3.SuspendLayout()
        CType(dgvSales, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        lblTitle.Font = New Font("Arial", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblTitle.ForeColor = Color.WhiteSmoke
        lblTitle.Location = New Point(25, 24)
        lblTitle.Name = "lblTitle"
        lblTitle.Padding = New Padding(10, 0, 0, 0)
        lblTitle.Size = New Size(625, 37)
        lblTitle.TabIndex = 0
        lblTitle.Text = "SALES REPORTS & ANALYTICS"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        lblTitle.UseMnemonic = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnBack.FlatAppearance.BorderColor = Color.WhiteSmoke
        btnBack.FlatAppearance.BorderSize = 0
        btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(54), CByte(61))
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Arial", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnBack.ForeColor = Color.WhiteSmoke
        btnBack.Location = New Point(795, 39)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(120, 34)
        btnBack.TabIndex = 1
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' pnlCard1
        ' 
        pnlCard1.BackColor = Color.FromArgb(CByte(39), CByte(39), CByte(44))
        pnlCard1.BorderStyle = BorderStyle.FixedSingle
        pnlCard1.Controls.Add(lblTotalRevenue)
        pnlCard1.Controls.Add(lblRevTitle)
        pnlCard1.Location = New Point(25, 79)
        pnlCard1.Name = "pnlCard1"
        pnlCard1.Size = New Size(285, 75)
        pnlCard1.TabIndex = 2
        ' 
        ' lblTotalRevenue
        ' 
        lblTotalRevenue.AutoSize = True
        lblTotalRevenue.Font = New Font("Arial", 14F, FontStyle.Bold Or FontStyle.Italic)
        lblTotalRevenue.ForeColor = Color.WhiteSmoke
        lblTotalRevenue.Location = New Point(12, 32)
        lblTotalRevenue.Name = "lblTotalRevenue"
        lblTotalRevenue.Size = New Size(61, 23)
        lblTotalRevenue.TabIndex = 1
        lblTotalRevenue.Text = "₱0.00"
        ' 
        ' lblRevTitle
        ' 
        lblRevTitle.AutoSize = True
        lblRevTitle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblRevTitle.ForeColor = Color.WhiteSmoke
        lblRevTitle.Location = New Point(12, 12)
        lblRevTitle.Name = "lblRevTitle"
        lblRevTitle.Size = New Size(98, 15)
        lblRevTitle.TabIndex = 0
        lblRevTitle.Text = "TOTAL REVENUE"
        ' 
        ' pnlCard2
        ' 
        pnlCard2.BackColor = Color.FromArgb(CByte(39), CByte(39), CByte(44))
        pnlCard2.BorderStyle = BorderStyle.FixedSingle
        pnlCard2.Controls.Add(lblTotalTxn)
        pnlCard2.Controls.Add(lblTxnTitle)
        pnlCard2.Location = New Point(328, 79)
        pnlCard2.Name = "pnlCard2"
        pnlCard2.Size = New Size(285, 75)
        pnlCard2.TabIndex = 3
        ' 
        ' lblTotalTxn
        ' 
        lblTotalTxn.AutoSize = True
        lblTotalTxn.Font = New Font("Arial", 14F, FontStyle.Bold Or FontStyle.Italic)
        lblTotalTxn.ForeColor = Color.WhiteSmoke
        lblTotalTxn.Location = New Point(12, 32)
        lblTotalTxn.Name = "lblTotalTxn"
        lblTotalTxn.Size = New Size(21, 23)
        lblTotalTxn.TabIndex = 1
        lblTotalTxn.Text = "0"
        ' 
        ' lblTxnTitle
        ' 
        lblTxnTitle.AutoSize = True
        lblTxnTitle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblTxnTitle.ForeColor = Color.WhiteSmoke
        lblTxnTitle.Location = New Point(12, 12)
        lblTxnTitle.Name = "lblTxnTitle"
        lblTxnTitle.Size = New Size(136, 15)
        lblTxnTitle.TabIndex = 0
        lblTxnTitle.Text = "TOTAL TRANSACTIONS"
        ' 
        ' pnlCard3
        ' 
        pnlCard3.BackColor = Color.FromArgb(CByte(39), CByte(39), CByte(44))
        pnlCard3.BorderStyle = BorderStyle.FixedSingle
        pnlCard3.Controls.Add(lblAvgTicket)
        pnlCard3.Controls.Add(lblAvgTitle)
        pnlCard3.Location = New Point(630, 79)
        pnlCard3.Name = "pnlCard3"
        pnlCard3.Size = New Size(285, 75)
        pnlCard3.TabIndex = 4
        ' 
        ' lblAvgTicket
        ' 
        lblAvgTicket.AutoSize = True
        lblAvgTicket.Font = New Font("Arial", 14F, FontStyle.Bold Or FontStyle.Italic)
        lblAvgTicket.ForeColor = Color.WhiteSmoke
        lblAvgTicket.Location = New Point(12, 32)
        lblAvgTicket.Name = "lblAvgTicket"
        lblAvgTicket.Size = New Size(61, 23)
        lblAvgTicket.TabIndex = 1
        lblAvgTicket.Text = "₱0.00"
        ' 
        ' lblAvgTitle
        ' 
        lblAvgTitle.AutoSize = True
        lblAvgTitle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblAvgTitle.ForeColor = Color.WhiteSmoke
        lblAvgTitle.Location = New Point(12, 12)
        lblAvgTitle.Name = "lblAvgTitle"
        lblAvgTitle.Size = New Size(129, 15)
        lblAvgTitle.TabIndex = 0
        lblAvgTitle.Text = "AVERAGE ORDER SIZE"
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        btnExport.FlatAppearance.BorderColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        btnExport.FlatAppearance.BorderSize = 0
        btnExport.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(137), CByte(9), CByte(29))
        btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(137), CByte(9), CByte(29))
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnExport.ForeColor = Color.WhiteSmoke
        btnExport.Location = New Point(399, 433)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(180, 25)
        btnExport.TabIndex = 4
        btnExport.Text = "EXPORT REPORT (CSV)"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' dgvSales
        ' 
        dgvSales.AllowUserToAddRows = False
        dgvSales.AllowUserToDeleteRows = False
        dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvSales.BackgroundColor = Color.FromArgb(CByte(39), CByte(39), CByte(44))
        dgvSales.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        DataGridViewCellStyle1.ForeColor = Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        DataGridViewCellStyle1.SelectionForeColor = Color.White
        dgvSales.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvSales.ColumnHeadersHeight = 32
        dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.WhiteSmoke
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvSales.DefaultCellStyle = DataGridViewCellStyle2
        dgvSales.EnableHeadersVisualStyles = False
        dgvSales.GridColor = Color.LightGray
        dgvSales.Location = New Point(38, 238)
        dgvSales.MultiSelect = False
        dgvSales.Name = "dgvSales"
        dgvSales.ReadOnly = True
        dgvSales.RowHeadersVisible = False
        dgvSales.RowTemplate.Height = 35
        dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSales.Size = New Size(862, 178)
        dgvSales.TabIndex = 3
        ' 
        ' txtSearch
        ' 
        txtSearch.BackColor = Color.WhiteSmoke
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.Font = New Font("Segoe UI", 9F)
        txtSearch.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        txtSearch.Location = New Point(685, 201)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(215, 23)
        txtSearch.TabIndex = 2
        ' 
        ' lblSearch
        ' 
        lblSearch.AutoSize = True
        lblSearch.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblSearch.ForeColor = Color.WhiteSmoke
        lblSearch.Location = New Point(616, 203)
        lblSearch.Name = "lblSearch"
        lblSearch.Size = New Size(48, 15)
        lblSearch.TabIndex = 1
        lblSearch.Text = "Search:"
        ' 
        ' lblGridHeader
        ' 
        lblGridHeader.AutoSize = True
        lblGridHeader.BackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        lblGridHeader.Font = New Font("Arial", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblGridHeader.ForeColor = Color.WhiteSmoke
        lblGridHeader.Location = New Point(38, 201)
        lblGridHeader.Name = "lblGridHeader"
        lblGridHeader.Padding = New Padding(7, 0, 7, 0)
        lblGridHeader.Size = New Size(178, 17)
        lblGridHeader.TabIndex = 0
        lblGridHeader.Text = "TRANSACTION LOGS"
        ' 
        ' FPsalesreport
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(940, 500)
        Controls.Add(dgvSales)
        Controls.Add(txtSearch)
        Controls.Add(lblSearch)
        Controls.Add(lblGridHeader)
        Controls.Add(btnExport)
        Controls.Add(pnlCard3)
        Controls.Add(pnlCard2)
        Controls.Add(pnlCard1)
        Controls.Add(btnBack)
        Controls.Add(lblTitle)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        Name = "FPsalesreport"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FPsalesreport"
        pnlCard1.ResumeLayout(False)
        pnlCard1.PerformLayout()
        pnlCard2.ResumeLayout(False)
        pnlCard2.PerformLayout()
        pnlCard3.ResumeLayout(False)
        pnlCard3.PerformLayout()
        CType(dgvSales, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents pnlCard1 As Panel
    Friend WithEvents lblRevTitle As Label
    Friend WithEvents lblTotalRevenue As Label
    Friend WithEvents pnlCard2 As Panel
    Friend WithEvents lblTxnTitle As Label
    Friend WithEvents lblTotalTxn As Label
    Friend WithEvents pnlCard3 As Panel
    Friend WithEvents lblAvgTitle As Label
    Friend WithEvents lblAvgTicket As Label
    Friend WithEvents lblGridHeader As Label
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents dgvSales As DataGridView
    Friend WithEvents lblTitle As PortfolioTitleBanner
    Friend WithEvents btnBack As PortfolioCommandButton
    Friend WithEvents btnExport As PortfolioCommandButton
End Class