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
        Dim headerStyle As New DataGridViewCellStyle()
        Dim rowStyle As New DataGridViewCellStyle()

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
        pnlDetails = New Panel()
        lblOrderNumber = New Label()
        lblOrderStatus = New Label()
        dgvOrderItems = New DataGridView()
        colProduct = New DataGridViewTextBoxColumn()
        colQty = New DataGridViewTextBoxColumn()
        colLineTotal = New DataGridViewTextBoxColumn()
        lblOrderTotal = New Label()
        lblPayment = New Label()
        lblDiningOption = New Label()
        btnMarkPaid = New PortfolioCommandButton()
        btnCancelOrder = New PortfolioCommandButton()
        btnAdvance = New PortfolioCommandButton()
        pnlQueue.SuspendLayout()
        pnlDetails.SuspendLayout()
        CType(dgvOrders, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvOrderItems, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()

        headerStyle.BackColor = Color.FromArgb(184, 12, 36)
        headerStyle.ForeColor = Color.WhiteSmoke
        headerStyle.SelectionBackColor = Color.FromArgb(184, 12, 36)
        headerStyle.SelectionForeColor = Color.White
        headerStyle.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        rowStyle.BackColor = Color.WhiteSmoke
        rowStyle.ForeColor = Color.FromArgb(20, 20, 23)
        rowStyle.SelectionBackColor = Color.FromArgb(184, 12, 36)
        rowStyle.SelectionForeColor = Color.White
        rowStyle.Font = New Font("Segoe UI", 9F)
        rowStyle.Padding = New Padding(3, 0, 3, 0)

        lblTitle.Location = New Point(25, 12)
        lblTitle.BackColor = Color.FromArgb(20, 20, 23)
        lblTitle.Padding = New Padding(10, 0, 0, 0)
        lblTitle.UseMnemonic = False
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(625, 37)
        lblTitle.Text = "ORDERS"
        lblTitle.Font = New Font("Arial", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblTitle.ForeColor = Color.WhiteSmoke
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        btnBack.Location = New Point(795, 14)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(120, 34)
        btnBack.Text = "BACK"
        btnBack.TabIndex = 4
        btnBack.Font = New Font("Arial", 10F, FontStyle.Bold Or FontStyle.Italic)
        btnBack.ForeColor = Color.WhiteSmoke
        btnBack.BackColor = Color.FromArgb(20, 20, 23)
        btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Cursor = Cursors.Hand
        btnBack.UseVisualStyleBackColor = False
        btnBack.FlatAppearance.BorderColor = Color.WhiteSmoke
        btnBack.FlatAppearance.BorderSize = 0
        btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)

        pnlQueue.Location = New Point(25, 60)
        pnlQueue.Name = "pnlQueue"
        pnlQueue.Size = New Size(500, 420)
        pnlQueue.BackColor = Color.FromArgb(39, 39, 44)
        pnlQueue.TabIndex = 0
        pnlQueue.Controls.AddRange(New Control() {lblQueue, cmbOrderView, btnArchiveCompleted, dgvOrders})
        lblQueue.Location = New Point(15, 10)
        lblQueue.Padding = New Padding(7, 0, 7, 0)
        lblQueue.BackColor = Color.FromArgb(184, 12, 36)
        lblQueue.Name = "lblQueue"
        lblQueue.Size = New Size(470, 24)
        lblQueue.Text = "ORDER QUEUE"
        lblQueue.Font = New Font("Arial", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblQueue.ForeColor = Color.WhiteSmoke
        lblQueue.TextAlign = ContentAlignment.MiddleLeft
        cmbOrderView.Location = New Point(15, 39)
        cmbOrderView.Name = "cmbOrderView"
        cmbOrderView.Size = New Size(215, 28)
        cmbOrderView.TabIndex = 0
        cmbOrderView.AccessibleName = "Order view"
        cmbOrderView.DropDownStyle = ComboBoxStyle.DropDownList
        cmbOrderView.FlatStyle = FlatStyle.Flat
        cmbOrderView.Font = New Font("Segoe UI", 11F)
        cmbOrderView.BackColor = Color.WhiteSmoke
        cmbOrderView.ForeColor = Color.FromArgb(20, 20, 23)
        cmbOrderView.Items.AddRange(New Object() {"Active", "History", "Archived"})

        btnArchiveCompleted.Location = New Point(255, 37)
        btnArchiveCompleted.Name = "btnArchiveCompleted"
        btnArchiveCompleted.Size = New Size(230, 31)
        btnArchiveCompleted.Text = "ARCHIVE COMPLETED"
        btnArchiveCompleted.TabIndex = 1
        btnArchiveCompleted.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnArchiveCompleted.ForeColor = Color.WhiteSmoke
        btnArchiveCompleted.BackColor = Color.FromArgb(20, 20, 23)
        btnArchiveCompleted.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnArchiveCompleted.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnArchiveCompleted.FlatStyle = FlatStyle.Flat
        btnArchiveCompleted.Cursor = Cursors.Hand
        btnArchiveCompleted.UseVisualStyleBackColor = False
        btnArchiveCompleted.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnArchiveCompleted.FlatAppearance.BorderSize = 0
        btnArchiveCompleted.Visible = False
        btnArchiveCompleted.Enabled = False

        dgvOrders.Location = New Point(15, 79)
        dgvOrders.Name = "dgvOrders"
        dgvOrders.Size = New Size(470, 326)
        dgvOrders.TabIndex = 2
        dgvOrders.AllowUserToAddRows = False
        dgvOrders.AllowUserToDeleteRows = False
        dgvOrders.AllowUserToResizeRows = False
        dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvOrders.BackgroundColor = Color.FromArgb(39, 39, 44)
        dgvOrders.BorderStyle = BorderStyle.None
        dgvOrders.ColumnHeadersHeight = 32
        dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvOrders.EnableHeadersVisualStyles = False
        dgvOrders.GridColor = Color.LightGray
        dgvOrders.MultiSelect = False
        dgvOrders.ReadOnly = True
        dgvOrders.RowHeadersVisible = False
        dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvOrders.RowTemplate.Height = 32
        dgvOrders.ColumnHeadersDefaultCellStyle = headerStyle
        dgvOrders.DefaultCellStyle = rowStyle
        dgvOrders.Columns.AddRange(New DataGridViewColumn() {colOrderNumber, colPlacedAt, colStatus, colPayment, colTotal})
        colOrderNumber.Name = "colOrderNumber"
        colOrderNumber.HeaderText = "Order No."
        colOrderNumber.FillWeight = 22
        colOrderNumber.SortMode = DataGridViewColumnSortMode.NotSortable
        colPlacedAt.Name = "colPlacedAt"
        colPlacedAt.HeaderText = "Time"
        colPlacedAt.FillWeight = 16
        colPlacedAt.SortMode = DataGridViewColumnSortMode.NotSortable
        colStatus.Name = "colStatus"
        colStatus.HeaderText = "Status"
        colStatus.FillWeight = 21
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        colPayment.Name = "colPayment"
        colPayment.HeaderText = "Payment"
        colPayment.FillWeight = 22
        colPayment.SortMode = DataGridViewColumnSortMode.NotSortable
        colTotal.Name = "colTotal"
        colTotal.HeaderText = "Total"
        colTotal.FillWeight = 19
        colTotal.SortMode = DataGridViewColumnSortMode.NotSortable
        colTotal.DefaultCellStyle.Format = "₱#,##0.00"
        colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        pnlDetails.Location = New Point(540, 60)
        pnlDetails.Name = "pnlDetails"
        pnlDetails.Size = New Size(375, 420)
        pnlDetails.BackColor = Color.FromArgb(39, 39, 44)
        pnlDetails.TabIndex = 1
        pnlDetails.Controls.AddRange(New Control() {lblOrderNumber, lblOrderStatus, lblPayment, lblDiningOption, dgvOrderItems, lblOrderTotal, btnMarkPaid, btnCancelOrder, btnAdvance})
        lblOrderNumber.Location = New Point(15, 9)
        lblOrderNumber.Name = "lblOrderNumber"
        lblOrderNumber.Size = New Size(345, 27)
        lblOrderNumber.Text = "Select an order"
        lblOrderNumber.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblOrderNumber.ForeColor = Color.WhiteSmoke
        lblOrderNumber.TextAlign = ContentAlignment.MiddleLeft
        lblOrderStatus.Location = New Point(15, 39)
        lblOrderStatus.Name = "lblOrderStatus"
        lblOrderStatus.Size = New Size(345, 22)
        lblOrderStatus.Text = ""
        lblOrderStatus.Font = New Font("Segoe UI", 9F, FontStyle.Regular)
        lblOrderStatus.ForeColor = Color.WhiteSmoke
        lblOrderStatus.TextAlign = ContentAlignment.MiddleLeft
        lblOrderStatus.ForeColor = Color.WhiteSmoke
        dgvOrderItems.Location = New Point(15, 111)
        dgvOrderItems.Name = "dgvOrderItems"
        dgvOrderItems.Size = New Size(345, 149)
        dgvOrderItems.TabIndex = 0
        dgvOrderItems.AllowUserToAddRows = False
        dgvOrderItems.AllowUserToDeleteRows = False
        dgvOrderItems.AllowUserToResizeRows = False
        dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvOrderItems.BackgroundColor = Color.FromArgb(39, 39, 44)
        dgvOrderItems.BorderStyle = BorderStyle.None
        dgvOrderItems.ColumnHeadersHeight = 32
        dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvOrderItems.EnableHeadersVisualStyles = False
        dgvOrderItems.GridColor = Color.LightGray
        dgvOrderItems.MultiSelect = False
        dgvOrderItems.ReadOnly = True
        dgvOrderItems.RowHeadersVisible = False
        dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvOrderItems.RowTemplate.Height = 32
        dgvOrderItems.ColumnHeadersDefaultCellStyle = headerStyle
        dgvOrderItems.DefaultCellStyle = rowStyle
        dgvOrderItems.Columns.AddRange(New DataGridViewColumn() {colProduct, colQty, colLineTotal})
        colProduct.Name = "colProduct"
        colProduct.HeaderText = "Item"
        colProduct.FillWeight = 58
        colProduct.SortMode = DataGridViewColumnSortMode.NotSortable
        colProduct.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvOrderItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
        colQty.Name = "colQty"
        colQty.HeaderText = "Qty"
        colQty.FillWeight = 14
        colQty.SortMode = DataGridViewColumnSortMode.NotSortable
        colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colLineTotal.Name = "colLineTotal"
        colLineTotal.HeaderText = "Amount"
        colLineTotal.FillWeight = 28
        colLineTotal.SortMode = DataGridViewColumnSortMode.NotSortable
        colLineTotal.DefaultCellStyle.Format = "₱#,##0.00"
        colLineTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        lblPayment.Name = "lblPayment"
        lblPayment.Location = New Point(15, 63)
        lblPayment.Size = New Size(345, 20)
        lblPayment.Font = New Font("Segoe UI", 9F, FontStyle.Regular)
        lblPayment.ForeColor = Color.WhiteSmoke
        lblPayment.TextAlign = ContentAlignment.MiddleLeft
        lblDiningOption.Name = "lblDiningOption"
        lblDiningOption.Location = New Point(15, 84)
        lblDiningOption.Size = New Size(345, 20)
        lblDiningOption.Font = New Font("Segoe UI", 9F, FontStyle.Regular)
        lblDiningOption.ForeColor = Color.WhiteSmoke
        lblDiningOption.TextAlign = ContentAlignment.MiddleLeft
        btnMarkPaid.Name = "btnMarkPaid"
        btnMarkPaid.Location = New Point(15, 308)
        btnMarkPaid.Size = New Size(168, 40)
        btnMarkPaid.Text = "MARK AS PAID"
        btnMarkPaid.TabIndex = 1
        btnMarkPaid.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnMarkPaid.ForeColor = Color.WhiteSmoke
        btnMarkPaid.BackColor = Color.FromArgb(20, 20, 23)
        btnMarkPaid.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnMarkPaid.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnMarkPaid.FlatStyle = FlatStyle.Flat
        btnMarkPaid.Cursor = Cursors.Hand
        btnMarkPaid.UseVisualStyleBackColor = False
        btnMarkPaid.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnMarkPaid.FlatAppearance.BorderSize = 0
        btnMarkPaid.Enabled = False
        btnCancelOrder.Name = "btnCancelOrder"
        btnCancelOrder.Location = New Point(192, 308)
        btnCancelOrder.Size = New Size(168, 40)
        btnCancelOrder.Text = "CANCEL ORDER"
        btnCancelOrder.TabIndex = 2
        btnCancelOrder.Font = New Font("Arial", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnCancelOrder.ForeColor = Color.WhiteSmoke
        btnCancelOrder.BackColor = Color.FromArgb(20, 20, 23)
        btnCancelOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnCancelOrder.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnCancelOrder.FlatStyle = FlatStyle.Flat
        btnCancelOrder.Cursor = Cursors.Hand
        btnCancelOrder.UseVisualStyleBackColor = False
        btnCancelOrder.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnCancelOrder.FlatAppearance.BorderSize = 0
        btnCancelOrder.Enabled = False
        lblOrderTotal.Location = New Point(15, 265)
        lblOrderTotal.Name = "lblOrderTotal"
        lblOrderTotal.Size = New Size(345, 32)
        lblOrderTotal.Text = ""
        lblOrderTotal.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblOrderTotal.ForeColor = Color.WhiteSmoke
        lblOrderTotal.TextAlign = ContentAlignment.MiddleLeft
        btnAdvance.Location = New Point(15, 358)
        btnAdvance.Name = "btnAdvance"
        btnAdvance.Size = New Size(345, 43)
        btnAdvance.Text = "UPDATE STATUS"
        btnAdvance.TabIndex = 3
        btnAdvance.Font = New Font("Arial", 10F, FontStyle.Bold Or FontStyle.Italic)
        btnAdvance.ForeColor = Color.WhiteSmoke
        btnAdvance.BackColor = Color.FromArgb(184, 12, 36)
        btnAdvance.FlatAppearance.MouseDownBackColor = Color.FromArgb(137, 9, 29)
        btnAdvance.FlatStyle = FlatStyle.Flat
        btnAdvance.Cursor = Cursors.Hand
        btnAdvance.UseVisualStyleBackColor = False
        btnAdvance.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnAdvance.FlatAppearance.BorderSize = 0
        btnAdvance.FlatAppearance.MouseOverBackColor = Color.FromArgb(137, 9, 29)
        btnAdvance.Enabled = False

        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(20, 20, 23)
        ClientSize = New Size(940, 500)
        Controls.AddRange(New Control() {lblTitle, btnBack, pnlQueue, pnlDetails})
        FormBorderStyle = FormBorderStyle.None
        Name = "FPorders"
        StartPosition = FormStartPosition.CenterParent
        Text = "Orders"
        CType(dgvOrders, System.ComponentModel.ISupportInitialize).EndInit()
        CType(dgvOrderItems, System.ComponentModel.ISupportInitialize).EndInit()
        pnlQueue.ResumeLayout(False)
        pnlDetails.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents btnBack As Button
    Friend WithEvents pnlQueue As Panel
    Friend WithEvents lblQueue As Label
    Friend WithEvents cmbOrderView As ComboBox
    Friend WithEvents btnArchiveCompleted As Button
    Friend WithEvents dgvOrders As DataGridView
    Friend WithEvents colOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents colPlacedAt As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTotal As DataGridViewTextBoxColumn
    Friend WithEvents pnlDetails As Panel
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
    Friend WithEvents btnMarkPaid As Button
    Friend WithEvents btnCancelOrder As Button
    Friend WithEvents btnAdvance As Button
End Class
