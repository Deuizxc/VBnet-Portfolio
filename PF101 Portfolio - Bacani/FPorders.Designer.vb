Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FPorders
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FPorders))
        lblTitle = New PortfolioTitleBanner()
        btnBack = New PortfolioCommandButton()
        pnlQueue = New Panel()
        lblQueue = New Label()
        cmbOrderView = New ComboBox()
        btnArchiveCompleted = New PortfolioCommandButton()
        dgvOrders = New DataGridView()
        colOrderNumber = New DataGridViewTextBoxColumn()
        colPlacedAt = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colPayment = New DataGridViewTextBoxColumn()
        colTotal = New DataGridViewTextBoxColumn()
        lblOrderNumber = New Label()
        lblOrderStatus = New Label()
        lblPayment = New Label()
        lblDiningOption = New Label()
        dgvOrderItems = New DataGridView()
        colProduct = New DataGridViewTextBoxColumn()
        colQty = New DataGridViewTextBoxColumn()
        colLineTotal = New DataGridViewTextBoxColumn()
        lblOrderTotal = New Label()
        btnMarkPaid = New PortfolioCommandButton()
        btnCancelOrder = New PortfolioCommandButton()
        btnAdvance = New PortfolioCommandButton()
        pnlQueue.SuspendLayout()
        CType(dgvOrders, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvOrderItems, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        lblTitle.Font = New Font("Arial", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblTitle.ForeColor = Color.WhiteSmoke
        lblTitle.Location = New Point(25, 14)
        lblTitle.Name = "lblTitle"
        lblTitle.Padding = New Padding(10, 0, 0, 0)
        lblTitle.Size = New Size(625, 24)
        lblTitle.TabIndex = 0
        lblTitle.Text = "ORDERS"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        lblTitle.UseMnemonic = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnBack.Cursor = Cursors.Hand
        btnBack.FlatAppearance.BorderColor = Color.WhiteSmoke
        btnBack.FlatAppearance.BorderSize = 0
        btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(54), CByte(61))
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Arial", 10F, FontStyle.Bold Or FontStyle.Italic)
        btnBack.ForeColor = Color.WhiteSmoke
        btnBack.Location = New Point(795, 14)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(120, 24)
        btnBack.TabIndex = 4
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' pnlQueue
        ' 
        pnlQueue.BackColor = Color.FromArgb(CByte(39), CByte(39), CByte(44))
        pnlQueue.Controls.Add(lblQueue)
        pnlQueue.Controls.Add(cmbOrderView)
        pnlQueue.Controls.Add(btnArchiveCompleted)
        pnlQueue.Controls.Add(dgvOrders)
        pnlQueue.Location = New Point(25, 60)
        pnlQueue.Name = "pnlQueue"
        pnlQueue.Size = New Size(500, 420)
        pnlQueue.TabIndex = 0
        ' 
        ' lblQueue
        ' 
        lblQueue.BackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        lblQueue.Font = New Font("Arial", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblQueue.ForeColor = Color.WhiteSmoke
        lblQueue.Location = New Point(15, 10)
        lblQueue.Name = "lblQueue"
        lblQueue.Padding = New Padding(7, 0, 7, 0)
        lblQueue.Size = New Size(470, 24)
        lblQueue.TabIndex = 0
        lblQueue.Text = "ORDER QUEUE"
        lblQueue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbOrderView
        ' 
        cmbOrderView.AccessibleName = "Order view"
        cmbOrderView.BackColor = Color.WhiteSmoke
        cmbOrderView.DropDownStyle = ComboBoxStyle.DropDownList
        cmbOrderView.FlatStyle = FlatStyle.Flat
        cmbOrderView.Font = New Font("Segoe UI", 11F)
        cmbOrderView.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        cmbOrderView.Items.AddRange(New Object() {"Active", "History", "Archived"})
        cmbOrderView.Location = New Point(15, 45)
        cmbOrderView.Name = "cmbOrderView"
        cmbOrderView.Size = New Size(215, 28)
        cmbOrderView.TabIndex = 0
        ' 
        ' btnArchiveCompleted
        ' 
        btnArchiveCompleted.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnArchiveCompleted.Cursor = Cursors.Hand
        btnArchiveCompleted.Enabled = False
        btnArchiveCompleted.FlatAppearance.BorderColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        btnArchiveCompleted.FlatAppearance.BorderSize = 0
        btnArchiveCompleted.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnArchiveCompleted.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(54), CByte(61))
        btnArchiveCompleted.FlatStyle = FlatStyle.Flat
        btnArchiveCompleted.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnArchiveCompleted.ForeColor = Color.WhiteSmoke
        btnArchiveCompleted.Location = New Point(255, 44)
        btnArchiveCompleted.Name = "btnArchiveCompleted"
        btnArchiveCompleted.Size = New Size(230, 29)
        btnArchiveCompleted.TabIndex = 1
        btnArchiveCompleted.Text = "ARCHIVE COMPLETED"
        btnArchiveCompleted.UseVisualStyleBackColor = False
        btnArchiveCompleted.Visible = False
        ' 
        ' dgvOrders
        ' 
        dgvOrders.AllowUserToAddRows = False
        dgvOrders.AllowUserToDeleteRows = False
        dgvOrders.AllowUserToResizeRows = False
        dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvOrders.BackgroundColor = Color.FromArgb(CByte(39), CByte(39), CByte(44))
        dgvOrders.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        DataGridViewCellStyle1.ForeColor = Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        DataGridViewCellStyle1.SelectionForeColor = Color.White
        dgvOrders.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvOrders.ColumnHeadersHeight = 32
        dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvOrders.Columns.AddRange(New DataGridViewColumn() {colOrderNumber, colPlacedAt, colStatus, colPayment, colTotal})
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.WhiteSmoke
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        DataGridViewCellStyle3.Padding = New Padding(3, 0, 3, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        DataGridViewCellStyle3.SelectionForeColor = Color.White
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvOrders.DefaultCellStyle = DataGridViewCellStyle3
        dgvOrders.EnableHeadersVisualStyles = False
        dgvOrders.GridColor = Color.LightGray
        dgvOrders.Location = New Point(15, 79)
        dgvOrders.MultiSelect = False
        dgvOrders.Name = "dgvOrders"
        dgvOrders.ReadOnly = True
        dgvOrders.RowHeadersVisible = False
        dgvOrders.RowTemplate.Height = 32
        dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvOrders.Size = New Size(470, 326)
        dgvOrders.TabIndex = 2
        ' 
        ' colOrderNumber
        ' 
        colOrderNumber.FillWeight = 22F
        colOrderNumber.HeaderText = "Order No."
        colOrderNumber.Name = "colOrderNumber"
        colOrderNumber.ReadOnly = True
        colOrderNumber.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colPlacedAt
        ' 
        colPlacedAt.FillWeight = 16F
        colPlacedAt.HeaderText = "Time"
        colPlacedAt.Name = "colPlacedAt"
        colPlacedAt.ReadOnly = True
        colPlacedAt.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colStatus
        ' 
        colStatus.FillWeight = 21F
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colPayment
        ' 
        colPayment.FillWeight = 22F
        colPayment.HeaderText = "Payment"
        colPayment.Name = "colPayment"
        colPayment.ReadOnly = True
        colPayment.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colTotal
        ' 
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "₱#,##0.00"
        colTotal.DefaultCellStyle = DataGridViewCellStyle2
        colTotal.FillWeight = 19F
        colTotal.HeaderText = "Total"
        colTotal.Name = "colTotal"
        colTotal.ReadOnly = True
        colTotal.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' lblOrderNumber
        ' 
        lblOrderNumber.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblOrderNumber.ForeColor = Color.WhiteSmoke
        lblOrderNumber.Location = New Point(560, 60)
        lblOrderNumber.Name = "lblOrderNumber"
        lblOrderNumber.Size = New Size(345, 27)
        lblOrderNumber.TabIndex = 0
        lblOrderNumber.Text = "Select an order"
        lblOrderNumber.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblOrderStatus
        ' 
        lblOrderStatus.Font = New Font("Segoe UI", 9F)
        lblOrderStatus.ForeColor = Color.WhiteSmoke
        lblOrderStatus.Location = New Point(560, 97)
        lblOrderStatus.Name = "lblOrderStatus"
        lblOrderStatus.Size = New Size(345, 22)
        lblOrderStatus.TabIndex = 1
        lblOrderStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPayment
        ' 
        lblPayment.Font = New Font("Segoe UI", 9F)
        lblPayment.ForeColor = Color.WhiteSmoke
        lblPayment.Location = New Point(560, 119)
        lblPayment.Name = "lblPayment"
        lblPayment.Size = New Size(345, 20)
        lblPayment.TabIndex = 2
        lblPayment.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDiningOption
        ' 
        lblDiningOption.Font = New Font("Segoe UI", 9F)
        lblDiningOption.ForeColor = Color.WhiteSmoke
        lblDiningOption.Location = New Point(560, 139)
        lblDiningOption.Name = "lblDiningOption"
        lblDiningOption.Size = New Size(345, 20)
        lblDiningOption.TabIndex = 3
        lblDiningOption.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' dgvOrderItems
        ' 
        dgvOrderItems.AllowUserToAddRows = False
        dgvOrderItems.AllowUserToDeleteRows = False
        dgvOrderItems.AllowUserToResizeRows = False
        dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvOrderItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
        dgvOrderItems.BackgroundColor = Color.FromArgb(CByte(39), CByte(39), CByte(44))
        dgvOrderItems.BorderStyle = BorderStyle.None
        dgvOrderItems.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvOrderItems.ColumnHeadersHeight = 32
        dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvOrderItems.Columns.AddRange(New DataGridViewColumn() {colProduct, colQty, colLineTotal})
        DataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = Color.WhiteSmoke
        DataGridViewCellStyle7.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle7.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        DataGridViewCellStyle7.Padding = New Padding(3, 0, 3, 0)
        DataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        DataGridViewCellStyle7.SelectionForeColor = Color.White
        DataGridViewCellStyle7.WrapMode = DataGridViewTriState.False
        dgvOrderItems.DefaultCellStyle = DataGridViewCellStyle7
        dgvOrderItems.EnableHeadersVisualStyles = False
        dgvOrderItems.GridColor = Color.LightGray
        dgvOrderItems.Location = New Point(560, 172)
        dgvOrderItems.MultiSelect = False
        dgvOrderItems.Name = "dgvOrderItems"
        dgvOrderItems.ReadOnly = True
        dgvOrderItems.RowHeadersVisible = False
        dgvOrderItems.RowTemplate.Height = 32
        dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvOrderItems.Size = New Size(345, 158)
        dgvOrderItems.TabIndex = 0
        ' 
        ' colProduct
        ' 
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.True
        colProduct.DefaultCellStyle = DataGridViewCellStyle4
        colProduct.FillWeight = 58F
        colProduct.HeaderText = "Item"
        colProduct.Name = "colProduct"
        colProduct.ReadOnly = True
        colProduct.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colQty
        ' 
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        colQty.DefaultCellStyle = DataGridViewCellStyle5
        colQty.FillWeight = 14F
        colQty.HeaderText = "Qty"
        colQty.Name = "colQty"
        colQty.ReadOnly = True
        colQty.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colLineTotal
        ' 
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "₱#,##0.00"
        colLineTotal.DefaultCellStyle = DataGridViewCellStyle6
        colLineTotal.FillWeight = 28F
        colLineTotal.HeaderText = "Amount"
        colLineTotal.Name = "colLineTotal"
        colLineTotal.ReadOnly = True
        colLineTotal.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' lblOrderTotal
        ' 
        lblOrderTotal.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblOrderTotal.ForeColor = Color.WhiteSmoke
        lblOrderTotal.Location = New Point(560, 339)
        lblOrderTotal.Name = "lblOrderTotal"
        lblOrderTotal.Size = New Size(345, 31)
        lblOrderTotal.TabIndex = 4
        lblOrderTotal.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnMarkPaid
        ' 
        btnMarkPaid.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnMarkPaid.Cursor = Cursors.Hand
        btnMarkPaid.Enabled = False
        btnMarkPaid.FlatAppearance.BorderColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        btnMarkPaid.FlatAppearance.BorderSize = 0
        btnMarkPaid.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnMarkPaid.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(54), CByte(61))
        btnMarkPaid.FlatStyle = FlatStyle.Flat
        btnMarkPaid.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnMarkPaid.ForeColor = Color.WhiteSmoke
        btnMarkPaid.Location = New Point(560, 379)
        btnMarkPaid.Name = "btnMarkPaid"
        btnMarkPaid.Size = New Size(168, 40)
        btnMarkPaid.TabIndex = 1
        btnMarkPaid.Text = "MARK AS PAID"
        btnMarkPaid.UseVisualStyleBackColor = False
        ' 
        ' btnCancelOrder
        ' 
        btnCancelOrder.BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnCancelOrder.Cursor = Cursors.Hand
        btnCancelOrder.Enabled = False
        btnCancelOrder.FlatAppearance.BorderColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        btnCancelOrder.FlatAppearance.BorderSize = 0
        btnCancelOrder.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        btnCancelOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(54), CByte(61))
        btnCancelOrder.FlatStyle = FlatStyle.Flat
        btnCancelOrder.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnCancelOrder.ForeColor = Color.WhiteSmoke
        btnCancelOrder.Location = New Point(747, 379)
        btnCancelOrder.Name = "btnCancelOrder"
        btnCancelOrder.Size = New Size(158, 40)
        btnCancelOrder.TabIndex = 2
        btnCancelOrder.Text = "CANCEL ORDER"
        btnCancelOrder.UseVisualStyleBackColor = False
        ' 
        ' btnAdvance
        ' 
        btnAdvance.BackColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        btnAdvance.Cursor = Cursors.Hand
        btnAdvance.Enabled = False
        btnAdvance.FlatAppearance.BorderColor = Color.FromArgb(CByte(184), CByte(12), CByte(36))
        btnAdvance.FlatAppearance.BorderSize = 0
        btnAdvance.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(137), CByte(9), CByte(29))
        btnAdvance.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(137), CByte(9), CByte(29))
        btnAdvance.FlatStyle = FlatStyle.Flat
        btnAdvance.Font = New Font("Arial", 10F, FontStyle.Bold Or FontStyle.Italic)
        btnAdvance.ForeColor = Color.WhiteSmoke
        btnAdvance.Location = New Point(560, 425)
        btnAdvance.Name = "btnAdvance"
        btnAdvance.Size = New Size(345, 28)
        btnAdvance.TabIndex = 3
        btnAdvance.Text = "UPDATE STATUS"
        btnAdvance.UseVisualStyleBackColor = False
        ' 
        ' FPorders
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(20), CByte(20), CByte(23))
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(940, 500)
        Controls.Add(lblOrderTotal)
        Controls.Add(dgvOrderItems)
        Controls.Add(btnAdvance)
        Controls.Add(btnCancelOrder)
        Controls.Add(btnMarkPaid)
        Controls.Add(lblDiningOption)
        Controls.Add(lblPayment)
        Controls.Add(lblOrderStatus)
        Controls.Add(lblOrderNumber)
        Controls.Add(lblTitle)
        Controls.Add(btnBack)
        Controls.Add(pnlQueue)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        Name = "FPorders"
        StartPosition = FormStartPosition.CenterParent
        Text = "Orders"
        pnlQueue.ResumeLayout(False)
        CType(dgvOrders, System.ComponentModel.ISupportInitialize).EndInit()
        CType(dgvOrderItems, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents pnlQueue As Panel
    Friend WithEvents lblQueue As Label
    Friend WithEvents cmbOrderView As ComboBox
    Friend WithEvents dgvOrders As DataGridView
    Friend WithEvents colOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents colPlacedAt As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTotal As DataGridViewTextBoxColumn
    Friend WithEvents lblOrderNumber As Label
    Friend WithEvents lblOrderStatus As Label
    Friend WithEvents dgvOrderItems As DataGridView
    Friend WithEvents colProduct As DataGridViewTextBoxColumn
    Friend WithEvents colQty As DataGridViewTextBoxColumn
    Friend WithEvents colLineTotal As DataGridViewTextBoxColumn
    Friend WithEvents lblOrderTotal As Label
    Friend WithEvents colPayment As DataGridViewTextBoxColumn
    Friend WithEvents lblPayment As Label
    Friend WithEvents lblDiningOption As Label
    Friend WithEvents lblTitle As PortfolioTitleBanner
    Friend WithEvents btnBack As PortfolioCommandButton
    Friend WithEvents btnArchiveCompleted As PortfolioCommandButton
    Friend WithEvents btnMarkPaid As PortfolioCommandButton
    Friend WithEvents btnCancelOrder As PortfolioCommandButton
    Friend WithEvents btnAdvance As PortfolioCommandButton
End Class
