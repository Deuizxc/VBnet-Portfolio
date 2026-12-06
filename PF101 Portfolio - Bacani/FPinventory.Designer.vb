<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FPinventory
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
        lblTitle = New PortfolioTitleBanner()
        pnlEditor = New Panel()
        btnDelete = New PortfolioCommandButton()
        btnUpdate = New PortfolioCommandButton()
        btnAdd = New PortfolioCommandButton()
        txtStock = New TextBox()
        lblStock = New Label()
        txtPrice = New TextBox()
        lblPrice = New Label()
        cmbCategory = New ComboBox()
        lblCategory = New Label()
        txtItemName = New TextBox()
        lblItem = New Label()
        btnClearImage = New PortfolioCommandButton()
        btnBrowseImage = New PortfolioCommandButton()
        picPreview = New PictureBox()
        lblEditorHeader = New Label()
        pnlGridContainer = New Panel()
        dgvInventory = New DataGridView()
        chkLowStockOnly = New CheckBox()
        lblStockAlert = New Label()
        txtSearch = New TextBox()
        lblSearch = New Label()
        lblGridHeader = New Label()
        btnBack = New PortfolioCommandButton()
        pnlEditor.SuspendLayout()
        CType(picPreview, ComponentModel.ISupportInitialize).BeginInit()
        pnlGridContainer.SuspendLayout()
        CType(dgvInventory, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = False
        lblTitle.Font = New Font("Arial", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblTitle.ForeColor = Color.WhiteSmoke
        lblTitle.Location = New Point(25, 15)
        lblTitle.BackColor = Color.FromArgb(20, 20, 23)
        lblTitle.Padding = New Padding(10, 0, 0, 0)
        lblTitle.UseMnemonic = False
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(625, 37)
        lblTitle.TabIndex = 0
        lblTitle.Text = "INVENTORY & MENU MANAGER"
        ' 
        ' pnlEditor
        ' 
        pnlEditor.BackColor = Color.FromArgb(39, 39, 44)
        pnlEditor.BorderStyle = BorderStyle.FixedSingle
        pnlEditor.Controls.Add(btnDelete)
        pnlEditor.Controls.Add(btnUpdate)
        pnlEditor.Controls.Add(btnAdd)
        pnlEditor.Controls.Add(txtStock)
        pnlEditor.Controls.Add(lblStock)
        pnlEditor.Controls.Add(txtPrice)
        pnlEditor.Controls.Add(lblPrice)
        pnlEditor.Controls.Add(cmbCategory)
        pnlEditor.Controls.Add(lblCategory)
        pnlEditor.Controls.Add(txtItemName)
        pnlEditor.Controls.Add(lblItem)
        pnlEditor.Controls.Add(btnClearImage)
        pnlEditor.Controls.Add(btnBrowseImage)
        pnlEditor.Controls.Add(picPreview)
        pnlEditor.Controls.Add(lblEditorHeader)
        pnlEditor.Location = New Point(25, 60)
        pnlEditor.Name = "pnlEditor"
        pnlEditor.Size = New Size(330, 420)
        pnlEditor.TabIndex = 2
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.FromArgb(20, 20, 23)
        btnDelete.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnDelete.FlatAppearance.BorderSize = 0
        btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.Font = New Font("Arial", 9.0F, FontStyle.Bold Or FontStyle.Italic)
        btnDelete.ForeColor = Color.WhiteSmoke
        btnDelete.Location = New Point(168, 374)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(142, 34)
        btnDelete.TabIndex = 14
        btnDelete.Text = "DELETE"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.FromArgb(20, 20, 23)
        btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnUpdate.FlatAppearance.BorderSize = 0
        btnUpdate.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnUpdate.FlatStyle = FlatStyle.Flat
        btnUpdate.Font = New Font("Arial", 9.0F, FontStyle.Bold Or FontStyle.Italic)
        btnUpdate.ForeColor = Color.WhiteSmoke
        btnUpdate.Location = New Point(15, 374)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(142, 34)
        btnUpdate.TabIndex = 13
        btnUpdate.Text = "UPDATE"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.FromArgb(184, 12, 36)
        btnAdd.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnAdd.FlatAppearance.BorderSize = 0
        btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(137, 9, 29)
        btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(137, 9, 29)
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Arial", 9.0F, FontStyle.Bold Or FontStyle.Italic)
        btnAdd.ForeColor = Color.WhiteSmoke
        btnAdd.Location = New Point(15, 332)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(295, 34)
        btnAdd.TabIndex = 12
        btnAdd.Text = "+ ADD NEW PRODUCT"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' txtStock
        ' 
        txtStock.BackColor = Color.WhiteSmoke
        txtStock.BorderStyle = BorderStyle.FixedSingle
        txtStock.Font = New Font("Segoe UI", 9.5F)
        txtStock.ForeColor = Color.FromArgb(20, 20, 23)
        txtStock.Location = New Point(172, 288)
        txtStock.Name = "txtStock"
        txtStock.Size = New Size(138, 24)
        txtStock.TabIndex = 11
        ' 
        ' lblStock
        ' 
        lblStock.AutoSize = True
        lblStock.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblStock.ForeColor = Color.WhiteSmoke
        lblStock.Location = New Point(172, 268)
        lblStock.Name = "lblStock"
        lblStock.Size = New Size(72, 15)
        lblStock.TabIndex = 10
        lblStock.Text = "Stock Level"
        ' 
        ' txtPrice
        ' 
        txtPrice.BackColor = Color.WhiteSmoke
        txtPrice.BorderStyle = BorderStyle.FixedSingle
        txtPrice.Font = New Font("Segoe UI", 9.5F)
        txtPrice.ForeColor = Color.FromArgb(20, 20, 23)
        txtPrice.Location = New Point(15, 288)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(138, 24)
        txtPrice.TabIndex = 9
        ' 
        ' lblPrice
        ' 
        lblPrice.AutoSize = True
        lblPrice.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblPrice.ForeColor = Color.WhiteSmoke
        lblPrice.Location = New Point(15, 268)
        lblPrice.Name = "lblPrice"
        lblPrice.Size = New Size(54, 15)
        lblPrice.TabIndex = 8
        lblPrice.Text = "Price (₱)"
        ' 
        ' cmbCategory
        ' 
        cmbCategory.BackColor = Color.WhiteSmoke
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCategory.FlatStyle = FlatStyle.Flat
        cmbCategory.Font = New Font("Segoe UI", 9.5F)
        cmbCategory.ForeColor = Color.FromArgb(20, 20, 23)
        cmbCategory.FormattingEnabled = True
        cmbCategory.Items.AddRange(New Object() {"Meals", "Drinks", "Desserts"})
        cmbCategory.Location = New Point(15, 234)
        cmbCategory.Name = "cmbCategory"
        cmbCategory.Size = New Size(295, 25)
        cmbCategory.TabIndex = 7
        ' 
        ' lblCategory
        ' 
        lblCategory.AutoSize = True
        lblCategory.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCategory.ForeColor = Color.WhiteSmoke
        lblCategory.Location = New Point(15, 214)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(57, 15)
        lblCategory.TabIndex = 6
        lblCategory.Text = "Category"
        ' 
        ' txtItemName
        ' 
        txtItemName.BackColor = Color.WhiteSmoke
        txtItemName.BorderStyle = BorderStyle.FixedSingle
        txtItemName.Font = New Font("Segoe UI", 9.5F)
        txtItemName.ForeColor = Color.FromArgb(20, 20, 23)
        txtItemName.Location = New Point(15, 180)
        txtItemName.Name = "txtItemName"
        txtItemName.Size = New Size(295, 24)
        txtItemName.TabIndex = 5
        ' 
        ' lblItem
        ' 
        lblItem.AutoSize = True
        lblItem.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblItem.ForeColor = Color.WhiteSmoke
        lblItem.Location = New Point(15, 160)
        lblItem.Name = "lblItem"
        lblItem.Size = New Size(87, 15)
        lblItem.TabIndex = 4
        lblItem.Text = "Product Name"
        ' 
        ' btnClearImage
        ' 
        btnClearImage.BackColor = Color.FromArgb(20, 20, 23)
        btnClearImage.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnClearImage.FlatAppearance.BorderSize = 0
        btnClearImage.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnClearImage.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnClearImage.FlatStyle = FlatStyle.Flat
        btnClearImage.Font = New Font("Arial", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        btnClearImage.ForeColor = Color.WhiteSmoke
        btnClearImage.Location = New Point(150, 98)
        btnClearImage.Name = "btnClearImage"
        btnClearImage.Size = New Size(160, 34)
        btnClearImage.TabIndex = 3
        btnClearImage.Text = "CLEAR PHOTO"
        btnClearImage.UseVisualStyleBackColor = False
        ' 
        ' btnBrowseImage
        ' 
        btnBrowseImage.BackColor = Color.FromArgb(20, 20, 23)
        btnBrowseImage.FlatAppearance.BorderColor = Color.FromArgb(184, 12, 36)
        btnBrowseImage.FlatAppearance.BorderSize = 0
        btnBrowseImage.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnBrowseImage.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnBrowseImage.FlatStyle = FlatStyle.Flat
        btnBrowseImage.Font = New Font("Arial", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        btnBrowseImage.ForeColor = Color.WhiteSmoke
        btnBrowseImage.Location = New Point(150, 52)
        btnBrowseImage.Name = "btnBrowseImage"
        btnBrowseImage.Size = New Size(160, 34)
        btnBrowseImage.TabIndex = 2
        btnBrowseImage.Text = "BROWSE PHOTO"
        btnBrowseImage.UseVisualStyleBackColor = False
        ' 
        ' picPreview
        ' 
        picPreview.BackColor = Color.FromArgb(20, 20, 23)
        picPreview.BorderStyle = BorderStyle.FixedSingle
        picPreview.Location = New Point(15, 42)
        picPreview.Name = "picPreview"
        picPreview.Size = New Size(120, 105)
        picPreview.SizeMode = PictureBoxSizeMode.Zoom
        picPreview.TabIndex = 1
        picPreview.TabStop = False
        ' 
        ' lblEditorHeader
        ' 
        lblEditorHeader.AutoSize = True
        lblEditorHeader.Font = New Font("Arial", 11.0F, FontStyle.Bold Or FontStyle.Italic)
        lblEditorHeader.ForeColor = Color.WhiteSmoke
        lblEditorHeader.Location = New Point(15, 12)
        lblEditorHeader.Padding = New Padding(7, 0, 7, 0)
        lblEditorHeader.BackColor = Color.FromArgb(184, 12, 36)
        lblEditorHeader.Name = "lblEditorHeader"
        lblEditorHeader.Size = New Size(142, 20)
        lblEditorHeader.TabIndex = 0
        lblEditorHeader.Text = "PRODUCT DETAILS"
        ' 
        ' pnlGridContainer
        ' 
        pnlGridContainer.BackColor = Color.FromArgb(39, 39, 44)
        pnlGridContainer.BorderStyle = BorderStyle.FixedSingle
        pnlGridContainer.Controls.Add(dgvInventory)
        pnlGridContainer.Controls.Add(chkLowStockOnly)
        pnlGridContainer.Controls.Add(lblStockAlert)
        pnlGridContainer.Controls.Add(txtSearch)
        pnlGridContainer.Controls.Add(lblSearch)
        pnlGridContainer.Controls.Add(lblGridHeader)
        pnlGridContainer.Location = New Point(370, 60)
        pnlGridContainer.Name = "pnlGridContainer"
        pnlGridContainer.Size = New Size(545, 420)
        pnlGridContainer.TabIndex = 3
        ' 
        ' chkLowStockOnly
        '
        chkLowStockOnly.AutoSize = True
        chkLowStockOnly.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        chkLowStockOnly.ForeColor = Color.WhiteSmoke
        chkLowStockOnly.Location = New Point(15, 43)
        chkLowStockOnly.Name = "chkLowStockOnly"
        chkLowStockOnly.TabIndex = 3
        chkLowStockOnly.Text = "Low Stock Only"
        chkLowStockOnly.UseVisualStyleBackColor = True
        '
        ' lblStockAlert
        '
        lblStockAlert.Font = New Font("Segoe UI", 9.0F)
        lblStockAlert.ForeColor = Color.WhiteSmoke
        lblStockAlert.Location = New Point(245, 41)
        lblStockAlert.Name = "lblStockAlert"
        lblStockAlert.Size = New Size(283, 22)
        lblStockAlert.TextAlign = ContentAlignment.MiddleRight
        '
        ' dgvInventory
        '
        dgvInventory.AllowUserToAddRows = False
        dgvInventory.AllowUserToDeleteRows = False
        dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvInventory.BackgroundColor = Color.FromArgb(39, 39, 44)
        dgvInventory.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(184, 12, 36)
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        DataGridViewCellStyle1.ForeColor = Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(184, 12, 36)
        DataGridViewCellStyle1.SelectionForeColor = Color.White
        dgvInventory.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvInventory.ColumnHeadersHeight = 32
        dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.WhiteSmoke
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(20, 20, 23)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(184, 12, 36)
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvInventory.DefaultCellStyle = DataGridViewCellStyle2
        dgvInventory.EnableHeadersVisualStyles = False
        dgvInventory.GridColor = Color.LightGray
        dgvInventory.Location = New Point(15, 73)
        dgvInventory.MultiSelect = False
        dgvInventory.Name = "dgvInventory"
        dgvInventory.ReadOnly = True
        dgvInventory.RowHeadersVisible = False
        dgvInventory.RowTemplate.Height = 48
        dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvInventory.Size = New Size(513, 332)
        dgvInventory.TabIndex = 4
        ' 
        ' txtSearch
        ' 
        txtSearch.BackColor = Color.WhiteSmoke
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.Font = New Font("Segoe UI", 9.0F)
        txtSearch.ForeColor = Color.FromArgb(20, 20, 23)
        txtSearch.Location = New Point(318, 11)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(210, 23)
        txtSearch.TabIndex = 2
        ' 
        ' lblSearch
        ' 
        lblSearch.AutoSize = True
        lblSearch.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSearch.ForeColor = Color.WhiteSmoke
        lblSearch.Location = New Point(265, 14)
        lblSearch.Name = "lblSearch"
        lblSearch.Size = New Size(48, 15)
        lblSearch.TabIndex = 1
        lblSearch.Text = "Search:"
        ' 
        ' lblGridHeader
        ' 
        lblGridHeader.AutoSize = True
        lblGridHeader.Font = New Font("Arial", 11.0F, FontStyle.Bold Or FontStyle.Italic)
        lblGridHeader.ForeColor = Color.WhiteSmoke
        lblGridHeader.Location = New Point(15, 12)
        lblGridHeader.Padding = New Padding(7, 0, 7, 0)
        lblGridHeader.BackColor = Color.FromArgb(184, 12, 36)
        lblGridHeader.Name = "lblGridHeader"
        lblGridHeader.Size = New Size(150, 20)
        lblGridHeader.TabIndex = 0
        lblGridHeader.Text = "CURRENT CATALOG"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(20, 20, 23)
        btnBack.FlatAppearance.BorderColor = Color.WhiteSmoke
        btnBack.FlatAppearance.BorderSize = 0
        btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 23)
        btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 54, 61)
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Arial", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnBack.ForeColor = Color.WhiteSmoke
        btnBack.Location = New Point(795, 14)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(120, 34)
        btnBack.TabIndex = 1
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' FPinventory
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(20, 20, 23)
        ClientSize = New Size(940, 500)
        Controls.Add(pnlGridContainer)
        Controls.Add(pnlEditor)
        Controls.Add(btnBack)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.None
        Name = "FPinventory"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FPinventory"
        pnlEditor.ResumeLayout(False)
        pnlEditor.PerformLayout()
        CType(picPreview, ComponentModel.ISupportInitialize).EndInit()
        pnlGridContainer.ResumeLayout(False)
        pnlGridContainer.PerformLayout()
        CType(dgvInventory, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents btnBack As Button
    Friend WithEvents pnlEditor As Panel
    Friend WithEvents lblEditorHeader As Label
    Friend WithEvents picPreview As PictureBox
    Friend WithEvents btnBrowseImage As Button
    Friend WithEvents btnClearImage As Button
    Friend WithEvents lblItem As Label
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents lblCategory As Label
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents lblPrice As Label
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents lblStock As Label
    Friend WithEvents txtStock As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents pnlGridContainer As Panel
    Friend WithEvents lblGridHeader As Label
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents dgvInventory As DataGridView
    Friend WithEvents chkLowStockOnly As CheckBox
    Friend WithEvents lblStockAlert As Label
End Class
