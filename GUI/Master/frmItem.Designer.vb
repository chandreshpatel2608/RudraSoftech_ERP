<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmItem
    Inherits GUI.frmParent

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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmItem))
        Me.pnlHeader = New DividerPanel.DividerPanel
        Me.lblInstructions = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.pnlFooter = New DividerPanel.DividerPanel
        Me.btnImport = New System.Windows.Forms.Button
        Me.btnExit = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnEdit = New System.Windows.Forms.Button
        Me.btnAdd = New System.Windows.Forms.Button
        Me.btnDelete = New System.Windows.Forms.Button
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.Label18 = New System.Windows.Forms.Label
        Me.picBillImage = New System.Windows.Forms.PictureBox
        Me.btnSelectImage = New System.Windows.Forms.Button
        Me.btnClearImage = New System.Windows.Forms.Button
        Me.btnEnlargeBillImage = New System.Windows.Forms.Button
        Me.txtNameGujarati = New platinumTextbox.platinumTextBox
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label44 = New System.Windows.Forms.Label
        Me.txtMinSellQty = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtPurchaseMRP = New platinumTextbox.platinumTextBox
        Me.btnItemCat = New System.Windows.Forms.Button
        Me.chkItemCategory = New System.Windows.Forms.CheckBox
        Me.txtItemCategory = New platinumTextbox.platinumTextBox
        Me.btnItemCategoryHelp = New System.Windows.Forms.Button
        Me.txtName = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtDiscountPercentage = New platinumTextbox.platinumTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtDefaultMRP = New platinumTextbox.platinumTextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtShortName = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.grpViewEnlarge = New System.Windows.Forms.GroupBox
        Me.picViewLargeImage = New System.Windows.Forms.PictureBox
        Me.btnCloseLargeImage = New System.Windows.Forms.Button
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.txtSearchCat = New platinumTextbox.platinumTextBox
        Me.txtSearchCode = New System.Windows.Forms.TextBox
        Me.txtSearchItem = New platinumTextbox.platinumTextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCat = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Category = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Department = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Brand = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Style = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Pattern = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlImport = New System.Windows.Forms.Panel
        Me.btnImportClose = New System.Windows.Forms.Button
        Me.btnImportProcess = New System.Windows.Forms.Button
        Me.btnOpenPath = New System.Windows.Forms.Button
        Me.txtFilePath = New platinumTextbox.platinumTextBox
        Me.Label12 = New System.Windows.Forms.Label
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.dlgOpenFile = New System.Windows.Forms.OpenFileDialog
        Me.pnlHeader.SuspendLayout()
        Me.pnlFooter.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.picBillImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.grpViewEnlarge.SuspendLayout()
        CType(Me.picViewLargeImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabSearch.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlImport.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.AllowDrop = True
        Me.pnlHeader.BackColor = System.Drawing.SystemColors.Window
        Me.pnlHeader.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.pnlHeader.Controls.Add(Me.lblInstructions)
        Me.pnlHeader.Controls.Add(Me.Label11)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "dividerPanel2"
        Me.pnlHeader.Size = New System.Drawing.Size(721, 32)
        Me.pnlHeader.TabIndex = 3
        '
        'lblInstructions
        '
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstructions.Location = New System.Drawing.Point(345, 9)
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(364, 13)
        Me.lblInstructions.TabIndex = 1
        Me.lblInstructions.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.Location = New System.Drawing.Point(3, 6)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(50, 18)
        Me.Label11.TabIndex = 0
        Me.Label11.Text = "Item"
        '
        'pnlFooter
        '
        Me.pnlFooter.AllowDrop = True
        Me.pnlFooter.BackColor = System.Drawing.SystemColors.Window
        Me.pnlFooter.BorderSide = System.Windows.Forms.Border3DSide.Top
        Me.pnlFooter.Controls.Add(Me.btnImport)
        Me.pnlFooter.Controls.Add(Me.btnExit)
        Me.pnlFooter.Controls.Add(Me.btnCancel)
        Me.pnlFooter.Controls.Add(Me.btnSave)
        Me.pnlFooter.Controls.Add(Me.btnEdit)
        Me.pnlFooter.Controls.Add(Me.btnAdd)
        Me.pnlFooter.Controls.Add(Me.btnDelete)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFooter.Location = New System.Drawing.Point(0, 464)
        Me.pnlFooter.Name = "dividerPanel1"
        Me.pnlFooter.Size = New System.Drawing.Size(721, 30)
        Me.pnlFooter.TabIndex = 8
        '
        'btnImport
        '
        Me.btnImport.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnImport.BackColor = System.Drawing.SystemColors.Control
        Me.btnImport.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImport.Location = New System.Drawing.Point(377, 3)
        Me.btnImport.Name = "btnImport"
        Me.btnImport.Size = New System.Drawing.Size(75, 24)
        Me.btnImport.TabIndex = 6
        Me.btnImport.Text = "&Import"
        Me.btnImport.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(527, 3)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 24)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "E&xit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnCancel.BackColor = System.Drawing.SystemColors.Control
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(452, 3)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 24)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnSave.BackColor = System.Drawing.SystemColors.Control
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(227, 3)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(75, 24)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnEdit.BackColor = System.Drawing.SystemColors.Control
        Me.btnEdit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Location = New System.Drawing.Point(152, 3)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(75, 24)
        Me.btnEdit.TabIndex = 2
        Me.btnEdit.Text = "&Edit"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnAdd.BackColor = System.Drawing.SystemColors.Control
        Me.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(77, 3)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(76, 24)
        Me.btnAdd.TabIndex = 1
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnDelete.BackColor = System.Drawing.SystemColors.Control
        Me.btnDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Location = New System.Drawing.Point(302, 3)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 24)
        Me.btnDelete.TabIndex = 0
        Me.btnDelete.Text = "&Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(0, 31)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(721, 436)
        Me.TabControlMain.TabIndex = 0
        Me.TabControlMain.TabStop = False
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Controls.Add(Me.grpViewEnlarge)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(713, 410)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.GroupBox3)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(707, 404)
        Me.Panel1.TabIndex = 0
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.GroupBox5)
        Me.GroupBox3.Controls.Add(Me.txtNameGujarati)
        Me.GroupBox3.Controls.Add(Me.cmbCompany)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Label44)
        Me.GroupBox3.Controls.Add(Me.txtMinSellQty)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 178)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(687, 221)
        Me.GroupBox3.TabIndex = 10
        Me.GroupBox3.TabStop = False
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.Color.LightGray
        Me.GroupBox5.Controls.Add(Me.Label18)
        Me.GroupBox5.Controls.Add(Me.picBillImage)
        Me.GroupBox5.Controls.Add(Me.btnSelectImage)
        Me.GroupBox5.Controls.Add(Me.btnClearImage)
        Me.GroupBox5.Controls.Add(Me.btnEnlargeBillImage)
        Me.GroupBox5.Location = New System.Drawing.Point(14, 80)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(266, 104)
        Me.GroupBox5.TabIndex = 182
        Me.GroupBox5.TabStop = False
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label18.Location = New System.Drawing.Point(185, 16)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(49, 13)
        Me.Label18.TabIndex = 182
        Me.Label18.Text = "Image"
        '
        'picBillImage
        '
        Me.picBillImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.picBillImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.picBillImage.Location = New System.Drawing.Point(5, 36)
        Me.picBillImage.Name = "picBillImage"
        Me.picBillImage.Size = New System.Drawing.Size(256, 62)
        Me.picBillImage.TabIndex = 36
        Me.picBillImage.TabStop = False
        '
        'btnSelectImage
        '
        Me.btnSelectImage.AutoSize = True
        Me.btnSelectImage.BackgroundImage = Global.GUI.My.Resources.Resources.open
        Me.btnSelectImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSelectImage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectImage.Location = New System.Drawing.Point(6, 11)
        Me.btnSelectImage.Name = "btnSelectImage"
        Me.btnSelectImage.Size = New System.Drawing.Size(30, 24)
        Me.btnSelectImage.TabIndex = 34
        Me.btnSelectImage.TabStop = False
        Me.btnSelectImage.UseVisualStyleBackColor = True
        '
        'btnClearImage
        '
        Me.btnClearImage.AutoSize = True
        Me.btnClearImage.BackgroundImage = Global.GUI.My.Resources.Resources._exit
        Me.btnClearImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnClearImage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClearImage.Location = New System.Drawing.Point(66, 11)
        Me.btnClearImage.Name = "btnClearImage"
        Me.btnClearImage.Size = New System.Drawing.Size(30, 24)
        Me.btnClearImage.TabIndex = 33
        Me.btnClearImage.TabStop = False
        Me.btnClearImage.UseVisualStyleBackColor = True
        '
        'btnEnlargeBillImage
        '
        Me.btnEnlargeBillImage.AutoSize = True
        Me.btnEnlargeBillImage.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnEnlargeBillImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnEnlargeBillImage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEnlargeBillImage.Location = New System.Drawing.Point(36, 11)
        Me.btnEnlargeBillImage.Name = "btnEnlargeBillImage"
        Me.btnEnlargeBillImage.Size = New System.Drawing.Size(30, 24)
        Me.btnEnlargeBillImage.TabIndex = 32
        Me.btnEnlargeBillImage.TabStop = False
        Me.btnEnlargeBillImage.UseVisualStyleBackColor = True
        '
        'txtNameGujarati
        '
        Me.txtNameGujarati.BackColor = System.Drawing.Color.White
        Me.txtNameGujarati.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNameGujarati.Font = New System.Drawing.Font("Tansen Gujarati Regular", 14.0!)
        Me.txtNameGujarati.Location = New System.Drawing.Point(296, 13)
        Me.txtNameGujarati.MaxLength = 100
        Me.txtNameGujarati.Name = "txtNameGujarati"
        Me.txtNameGujarati.Required = False
        Me.txtNameGujarati.ShowErrorIcon = True
        Me.txtNameGujarati.Size = New System.Drawing.Size(373, 29)
        Me.txtNameGujarati.TabIndex = 12
        Me.txtNameGujarati.TextBox = ""
        Me.txtNameGujarati.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(295, 47)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(374, 22)
        Me.cmbCompany.TabIndex = 48
        Me.cmbCompany.TabStop = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(195, 21)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(101, 13)
        Me.Label9.TabIndex = 24
        Me.Label9.Text = "Name Gujarati"
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label44.Location = New System.Drawing.Point(209, 47)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(67, 13)
        Me.Label44.TabIndex = 47
        Me.Label44.Text = "Company"
        '
        'txtMinSellQty
        '
        Me.txtMinSellQty.BackColor = System.Drawing.Color.White
        Me.txtMinSellQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMinSellQty.Location = New System.Drawing.Point(117, 19)
        Me.txtMinSellQty.MaxLength = 6
        Me.txtMinSellQty.Name = "txtMinSellQty"
        Me.txtMinSellQty.Required = False
        Me.txtMinSellQty.ShowErrorIcon = True
        Me.txtMinSellQty.Size = New System.Drawing.Size(72, 21)
        Me.txtMinSellQty.TabIndex = 12
        Me.txtMinSellQty.TextBox = ""
        Me.txtMinSellQty.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(10, 23)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 13)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "Min. Sell Qty"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtPurchaseMRP)
        Me.GroupBox2.Controls.Add(Me.btnItemCat)
        Me.GroupBox2.Controls.Add(Me.chkItemCategory)
        Me.GroupBox2.Controls.Add(Me.txtItemCategory)
        Me.GroupBox2.Controls.Add(Me.btnItemCategoryHelp)
        Me.GroupBox2.Controls.Add(Me.txtName)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.txtDiscountPercentage)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.txtDefaultMRP)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.txtShortName)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 3)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(690, 169)
        Me.GroupBox2.TabIndex = 6
        Me.GroupBox2.TabStop = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(458, 76)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(104, 13)
        Me.Label5.TabIndex = 147
        Me.Label5.Text = "Purchase Price"
        '
        'txtPurchaseMRP
        '
        Me.txtPurchaseMRP.BackColor = System.Drawing.Color.White
        Me.txtPurchaseMRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseMRP.Location = New System.Drawing.Point(568, 72)
        Me.txtPurchaseMRP.MaxLength = 6
        Me.txtPurchaseMRP.Name = "txtPurchaseMRP"
        Me.txtPurchaseMRP.Required = False
        Me.txtPurchaseMRP.ShowErrorIcon = True
        Me.txtPurchaseMRP.Size = New System.Drawing.Size(83, 21)
        Me.txtPurchaseMRP.TabIndex = 5
        Me.txtPurchaseMRP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPurchaseMRP.TextBox = ""
        Me.txtPurchaseMRP.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'btnItemCat
        '
        Me.btnItemCat.AutoSize = True
        Me.btnItemCat.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnItemCat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemCat.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemCat.Location = New System.Drawing.Point(621, 18)
        Me.btnItemCat.Name = "btnItemCat"
        Me.btnItemCat.Size = New System.Drawing.Size(30, 24)
        Me.btnItemCat.TabIndex = 145
        Me.btnItemCat.UseVisualStyleBackColor = True
        '
        'chkItemCategory
        '
        Me.chkItemCategory.AutoSize = True
        Me.chkItemCategory.Checked = True
        Me.chkItemCategory.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkItemCategory.Location = New System.Drawing.Point(657, 23)
        Me.chkItemCategory.Name = "chkItemCategory"
        Me.chkItemCategory.Size = New System.Drawing.Size(15, 14)
        Me.chkItemCategory.TabIndex = 20
        Me.chkItemCategory.TabStop = False
        Me.chkItemCategory.UseVisualStyleBackColor = True
        '
        'txtItemCategory
        '
        Me.txtItemCategory.BackColor = System.Drawing.Color.White
        Me.txtItemCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemCategory.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemCategory.Location = New System.Drawing.Point(119, 20)
        Me.txtItemCategory.MaxLength = 100
        Me.txtItemCategory.Name = "txtItemCategory"
        Me.txtItemCategory.Required = False
        Me.txtItemCategory.ShowErrorIcon = True
        Me.txtItemCategory.Size = New System.Drawing.Size(496, 21)
        Me.txtItemCategory.TabIndex = 1
        Me.txtItemCategory.TextBox = ""
        Me.txtItemCategory.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnItemCategoryHelp
        '
        Me.btnItemCategoryHelp.AutoSize = True
        Me.btnItemCategoryHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnItemCategoryHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemCategoryHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemCategoryHelp.Location = New System.Drawing.Point(652, 18)
        Me.btnItemCategoryHelp.Name = "btnItemCategoryHelp"
        Me.btnItemCategoryHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnItemCategoryHelp.TabIndex = 1
        Me.btnItemCategoryHelp.TabStop = False
        Me.btnItemCategoryHelp.UseVisualStyleBackColor = True
        Me.btnItemCategoryHelp.Visible = False
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.Color.White
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Location = New System.Drawing.Point(119, 48)
        Me.txtName.MaxLength = 100
        Me.txtName.Name = "txtName"
        Me.txtName.Required = False
        Me.txtName.ShowErrorIcon = True
        Me.txtName.Size = New System.Drawing.Size(532, 21)
        Me.txtName.TabIndex = 2
        Me.txtName.TextBox = ""
        Me.txtName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(30, 101)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 13)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Case In Qty"
        '
        'txtDiscountPercentage
        '
        Me.txtDiscountPercentage.BackColor = System.Drawing.Color.White
        Me.txtDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountPercentage.Location = New System.Drawing.Point(119, 99)
        Me.txtDiscountPercentage.MaxLength = 6
        Me.txtDiscountPercentage.Name = "txtDiscountPercentage"
        Me.txtDiscountPercentage.Required = False
        Me.txtDiscountPercentage.ShowErrorIcon = True
        Me.txtDiscountPercentage.Size = New System.Drawing.Size(72, 21)
        Me.txtDiscountPercentage.TabIndex = 6
        Me.txtDiscountPercentage.TextBox = ""
        Me.txtDiscountPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(11, 24)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(101, 13)
        Me.Label6.TabIndex = 19
        Me.Label6.Text = "Item Category"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(261, 76)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 13)
        Me.Label4.TabIndex = 25
        Me.Label4.Text = "Sales Price"
        '
        'txtDefaultMRP
        '
        Me.txtDefaultMRP.BackColor = System.Drawing.Color.White
        Me.txtDefaultMRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDefaultMRP.Location = New System.Drawing.Point(348, 74)
        Me.txtDefaultMRP.MaxLength = 6
        Me.txtDefaultMRP.Name = "txtDefaultMRP"
        Me.txtDefaultMRP.Required = False
        Me.txtDefaultMRP.ShowErrorIcon = True
        Me.txtDefaultMRP.Size = New System.Drawing.Size(90, 21)
        Me.txtDefaultMRP.TabIndex = 4
        Me.txtDefaultMRP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDefaultMRP.TextBox = ""
        Me.txtDefaultMRP.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(33, 52)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(79, 13)
        Me.Label10.TabIndex = 22
        Me.Label10.Text = "Item Name"
        '
        'txtShortName
        '
        Me.txtShortName.BackColor = System.Drawing.Color.White
        Me.txtShortName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtShortName.Font = New System.Drawing.Font("Verdana", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtShortName.Location = New System.Drawing.Point(119, 72)
        Me.txtShortName.MaxLength = 15
        Me.txtShortName.Name = "txtShortName"
        Me.txtShortName.Required = False
        Me.txtShortName.ShowErrorIcon = True
        Me.txtShortName.Size = New System.Drawing.Size(130, 21)
        Me.txtShortName.TabIndex = 3
        Me.txtShortName.TextBox = ""
        Me.txtShortName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(79, 76)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 13)
        Me.Label2.TabIndex = 21
        Me.Label2.Text = "HSN"
        '
        'grpViewEnlarge
        '
        Me.grpViewEnlarge.BackColor = System.Drawing.Color.LightGray
        Me.grpViewEnlarge.Controls.Add(Me.picViewLargeImage)
        Me.grpViewEnlarge.Controls.Add(Me.btnCloseLargeImage)
        Me.grpViewEnlarge.Location = New System.Drawing.Point(8, 5)
        Me.grpViewEnlarge.Name = "grpViewEnlarge"
        Me.grpViewEnlarge.Size = New System.Drawing.Size(690, 449)
        Me.grpViewEnlarge.TabIndex = 199
        Me.grpViewEnlarge.TabStop = False
        Me.grpViewEnlarge.Text = "Bill Image"
        Me.grpViewEnlarge.Visible = False
        '
        'picViewLargeImage
        '
        Me.picViewLargeImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.picViewLargeImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.picViewLargeImage.Location = New System.Drawing.Point(5, 14)
        Me.picViewLargeImage.Name = "picViewLargeImage"
        Me.picViewLargeImage.Size = New System.Drawing.Size(681, 429)
        Me.picViewLargeImage.TabIndex = 36
        Me.picViewLargeImage.TabStop = False
        '
        'btnCloseLargeImage
        '
        Me.btnCloseLargeImage.AutoSize = True
        Me.btnCloseLargeImage.BackgroundImage = Global.GUI.My.Resources.Resources._exit
        Me.btnCloseLargeImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCloseLargeImage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCloseLargeImage.Location = New System.Drawing.Point(926, 14)
        Me.btnCloseLargeImage.Name = "btnCloseLargeImage"
        Me.btnCloseLargeImage.Size = New System.Drawing.Size(30, 24)
        Me.btnCloseLargeImage.TabIndex = 33
        Me.btnCloseLargeImage.TabStop = False
        Me.btnCloseLargeImage.UseVisualStyleBackColor = True
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.Panel2)
        Me.tabSearch.Controls.Add(Me.pnlImport)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(713, 410)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightGray
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtSearchCat)
        Me.Panel2.Controls.Add(Me.txtSearchCode)
        Me.Panel2.Controls.Add(Me.txtSearchItem)
        Me.Panel2.Controls.Add(Me.btnSearch)
        Me.Panel2.Controls.Add(Me.dgSearch)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(3, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(707, 404)
        Me.Panel2.TabIndex = 1
        '
        'txtSearchCat
        '
        Me.txtSearchCat.BackColor = System.Drawing.Color.White
        Me.txtSearchCat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCat.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCat.Location = New System.Drawing.Point(3, 6)
        Me.txtSearchCat.MaxLength = 50
        Me.txtSearchCat.Name = "txtSearchCat"
        Me.txtSearchCat.Required = False
        Me.txtSearchCat.ShowErrorIcon = True
        Me.txtSearchCat.Size = New System.Drawing.Size(194, 21)
        Me.txtSearchCat.TabIndex = 184
        Me.txtSearchCat.TextBox = ""
        Me.txtSearchCat.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchCode
        '
        Me.txtSearchCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCode.Location = New System.Drawing.Point(551, 6)
        Me.txtSearchCode.Name = "txtSearchCode"
        Me.txtSearchCode.Size = New System.Drawing.Size(91, 21)
        Me.txtSearchCode.TabIndex = 183
        '
        'txtSearchItem
        '
        Me.txtSearchItem.BackColor = System.Drawing.Color.White
        Me.txtSearchItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchItem.Location = New System.Drawing.Point(203, 6)
        Me.txtSearchItem.MaxLength = 50
        Me.txtSearchItem.Name = "txtSearchItem"
        Me.txtSearchItem.Required = False
        Me.txtSearchItem.ShowErrorIcon = True
        Me.txtSearchItem.Size = New System.Drawing.Size(342, 21)
        Me.txtSearchItem.TabIndex = 59
        Me.txtSearchItem.TextBox = ""
        Me.txtSearchItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnSearch
        '
        Me.btnSearch.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearch.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSearch.Location = New System.Drawing.Point(666, 2)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(32, 25)
        Me.btnSearch.TabIndex = 56
        Me.btnSearch.TabStop = False
        Me.btnSearch.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'dgSearch
        '
        Me.dgSearch.AllowUserToAddRows = False
        Me.dgSearch.AllowUserToDeleteRows = False
        Me.dgSearch.AllowUserToResizeRows = False
        Me.dgSearch.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.ItemCat, Me.ItemName, Me.Category, Me.Department, Me.Brand, Me.Style, Me.Pattern})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(1, 28)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(705, 371)
        Me.dgSearch.TabIndex = 1
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'ItemCat
        '
        Me.ItemCat.HeaderText = "Item Category"
        Me.ItemCat.Name = "ItemCat"
        Me.ItemCat.ReadOnly = True
        Me.ItemCat.Width = 200
        '
        'ItemName
        '
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle2
        Me.ItemName.HeaderText = "Item"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 350
        '
        'Category
        '
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Category.DefaultCellStyle = DataGridViewCellStyle3
        Me.Category.HeaderText = "Code"
        Me.Category.Name = "Category"
        Me.Category.ReadOnly = True
        Me.Category.Width = 90
        '
        'Department
        '
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Department.DefaultCellStyle = DataGridViewCellStyle4
        Me.Department.HeaderText = "Department"
        Me.Department.Name = "Department"
        Me.Department.ReadOnly = True
        Me.Department.Visible = False
        Me.Department.Width = 90
        '
        'Brand
        '
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Brand.DefaultCellStyle = DataGridViewCellStyle5
        Me.Brand.HeaderText = "Brand"
        Me.Brand.Name = "Brand"
        Me.Brand.ReadOnly = True
        Me.Brand.Visible = False
        Me.Brand.Width = 90
        '
        'Style
        '
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Style.DefaultCellStyle = DataGridViewCellStyle6
        Me.Style.HeaderText = "Style"
        Me.Style.Name = "Style"
        Me.Style.ReadOnly = True
        Me.Style.Visible = False
        Me.Style.Width = 90
        '
        'Pattern
        '
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pattern.DefaultCellStyle = DataGridViewCellStyle7
        Me.Pattern.HeaderText = "Pattern"
        Me.Pattern.Name = "Pattern"
        Me.Pattern.ReadOnly = True
        Me.Pattern.Visible = False
        Me.Pattern.Width = 90
        '
        'pnlImport
        '
        Me.pnlImport.Controls.Add(Me.btnImportClose)
        Me.pnlImport.Controls.Add(Me.btnImportProcess)
        Me.pnlImport.Controls.Add(Me.btnOpenPath)
        Me.pnlImport.Controls.Add(Me.txtFilePath)
        Me.pnlImport.Controls.Add(Me.Label12)
        Me.pnlImport.Location = New System.Drawing.Point(2, 3)
        Me.pnlImport.Name = "pnlImport"
        Me.pnlImport.Size = New System.Drawing.Size(708, 349)
        Me.pnlImport.TabIndex = 60
        Me.pnlImport.Visible = False
        '
        'btnImportClose
        '
        Me.btnImportClose.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnImportClose.BackColor = System.Drawing.SystemColors.Control
        Me.btnImportClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImportClose.Location = New System.Drawing.Point(354, 93)
        Me.btnImportClose.Name = "btnImportClose"
        Me.btnImportClose.Size = New System.Drawing.Size(75, 24)
        Me.btnImportClose.TabIndex = 180
        Me.btnImportClose.Text = "C&lose"
        Me.btnImportClose.UseVisualStyleBackColor = False
        '
        'btnImportProcess
        '
        Me.btnImportProcess.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnImportProcess.BackColor = System.Drawing.SystemColors.Control
        Me.btnImportProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImportProcess.Location = New System.Drawing.Point(280, 93)
        Me.btnImportProcess.Name = "btnImportProcess"
        Me.btnImportProcess.Size = New System.Drawing.Size(75, 24)
        Me.btnImportProcess.TabIndex = 179
        Me.btnImportProcess.Text = "P&rocess"
        Me.btnImportProcess.UseVisualStyleBackColor = False
        '
        'btnOpenPath
        '
        Me.btnOpenPath.AutoSize = True
        Me.btnOpenPath.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnOpenPath.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOpenPath.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpenPath.Location = New System.Drawing.Point(645, 50)
        Me.btnOpenPath.Name = "btnOpenPath"
        Me.btnOpenPath.Size = New System.Drawing.Size(32, 25)
        Me.btnOpenPath.TabIndex = 178
        Me.btnOpenPath.UseVisualStyleBackColor = True
        '
        'txtFilePath
        '
        Me.txtFilePath.BackColor = System.Drawing.Color.White
        Me.txtFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFilePath.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFilePath.Location = New System.Drawing.Point(121, 52)
        Me.txtFilePath.MaxLength = 100
        Me.txtFilePath.Name = "txtFilePath"
        Me.txtFilePath.ReadOnly = True
        Me.txtFilePath.Required = False
        Me.txtFilePath.ShowErrorIcon = True
        Me.txtFilePath.Size = New System.Drawing.Size(523, 21)
        Me.txtFilePath.TabIndex = 176
        Me.txtFilePath.TextBox = ""
        Me.txtFilePath.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(52, 56)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(64, 13)
        Me.Label12.TabIndex = 177
        Me.Label12.Text = "File Path"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(0, 0)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(721, 579)
        Me.pnlHelpGrid.TabIndex = 40
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(651, 2)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(32, 23)
        Me.btnRefreshHelp.TabIndex = 28
        Me.btnRefreshHelp.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefreshHelp.UseVisualStyleBackColor = True
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(683, 2)
        Me.btnHelpClose.Name = "btnHelpClose"
        Me.btnHelpClose.Size = New System.Drawing.Size(32, 23)
        Me.btnHelpClose.TabIndex = 26
        Me.btnHelpClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnHelpClose.UseVisualStyleBackColor = True
        '
        'lblHelpName
        '
        Me.lblHelpName.AutoSize = True
        Me.lblHelpName.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHelpName.Location = New System.Drawing.Point(10, 7)
        Me.lblHelpName.Name = "lblHelpName"
        Me.lblHelpName.Size = New System.Drawing.Size(77, 13)
        Me.lblHelpName.TabIndex = 25
        Me.lblHelpName.Text = "Help Name"
        '
        'SearchControl
        '
        Me.SearchControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl.dtTable = Nothing
        Me.SearchControl.HelpField = Nothing
        Me.SearchControl.LoadData = False
        Me.SearchControl.LoadDataTableData = False
        Me.SearchControl.Location = New System.Drawing.Point(1, 27)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(716, 676)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'dlgOpenFile
        '
        Me.dlgOpenFile.FileName = "OpenFileDialog1"
        '
        'frmItem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(721, 494)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.pnlFooter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmItem"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFooter.ResumeLayout(False)
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.picBillImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.grpViewEnlarge.ResumeLayout(False)
        Me.grpViewEnlarge.PerformLayout()
        CType(Me.picViewLargeImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabSearch.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlImport.ResumeLayout(False)
        Me.pnlImport.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents pnlHeader As DividerPanel.DividerPanel
    Private WithEvents lblInstructions As System.Windows.Forms.Label
    Private WithEvents Label11 As System.Windows.Forms.Label
    Private WithEvents pnlFooter As DividerPanel.DividerPanel
    Private WithEvents btnExit As System.Windows.Forms.Button
    Private WithEvents btnCancel As System.Windows.Forms.Button
    Private WithEvents btnSave As System.Windows.Forms.Button
    Private WithEvents btnEdit As System.Windows.Forms.Button
    Private WithEvents btnAdd As System.Windows.Forms.Button
    Private WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtSearchItem As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents txtDefaultMRP As platinumTextbox.platinumTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtMinSellQty As platinumTextbox.platinumTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtDiscountPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtNameGujarati As platinumTextbox.platinumTextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtName As platinumTextbox.platinumTextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtShortName As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtItemCategory As platinumTextbox.platinumTextBox
    Friend WithEvents btnItemCategoryHelp As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents chkItemCategory As System.Windows.Forms.CheckBox
    Private WithEvents btnImport As System.Windows.Forms.Button
    Friend WithEvents pnlImport As System.Windows.Forms.Panel
    Friend WithEvents btnOpenPath As System.Windows.Forms.Button
    Friend WithEvents txtFilePath As platinumTextbox.platinumTextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Private WithEvents btnImportClose As System.Windows.Forms.Button
    Private WithEvents btnImportProcess As System.Windows.Forms.Button
    Friend WithEvents dlgOpenFile As System.Windows.Forms.OpenFileDialog
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents txtSearchCode As System.Windows.Forms.TextBox
    Friend WithEvents btnItemCat As System.Windows.Forms.Button
    Friend WithEvents txtSearchCat As platinumTextbox.platinumTextBox
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCat As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Category As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Department As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Brand As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Style As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Pattern As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents picBillImage As System.Windows.Forms.PictureBox
    Friend WithEvents btnSelectImage As System.Windows.Forms.Button
    Friend WithEvents btnClearImage As System.Windows.Forms.Button
    Friend WithEvents btnEnlargeBillImage As System.Windows.Forms.Button
    Friend WithEvents grpViewEnlarge As System.Windows.Forms.GroupBox
    Friend WithEvents picViewLargeImage As System.Windows.Forms.PictureBox
    Friend WithEvents btnCloseLargeImage As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtPurchaseMRP As platinumTextbox.platinumTextBox
End Class
