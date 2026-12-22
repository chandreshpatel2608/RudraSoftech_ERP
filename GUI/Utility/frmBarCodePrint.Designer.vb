<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBarcodePrint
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBarcodePrint))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator
        Me.btnPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.btnProcess = New System.Windows.Forms.ToolStripButton
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.pnlGrid = New System.Windows.Forms.Panel
        Me.lblSelectedQuantity = New System.Windows.Forms.Label
        Me.chkCheckAll = New System.Windows.Forms.CheckBox
        Me.txtSearchReferenceNo = New System.Windows.Forms.TextBox
        Me.txtSearchMRP = New System.Windows.Forms.TextBox
        Me.txtSearchSize = New System.Windows.Forms.TextBox
        Me.txtSearchColor = New System.Windows.Forms.TextBox
        Me.txtSearchName = New System.Windows.Forms.TextBox
        Me.txtSearchShortName = New System.Windows.Forms.TextBox
        Me.txtSearchBarCode = New System.Windows.Forms.TextBox
        Me.dgTagItem = New System.Windows.Forms.DataGridView
        Me.InvoiceDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PurchaseDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCategory = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Department = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Brand = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemColor = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Pattern = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ShortItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TagItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Color = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SizeName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TagPrice = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReferenceNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SecreateCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PrintQty = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.chkPrint = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.CostPrice = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SellRate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlHeader = New System.Windows.Forms.Panel
        Me.chkOnlyNew = New System.Windows.Forms.CheckBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.NumTo = New System.Windows.Forms.NumericUpDown
        Me.NumFrom = New System.Windows.Forms.NumericUpDown
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.rdoAllStock = New System.Windows.Forms.RadioButton
        Me.rdoOpeningStock = New System.Windows.Forms.RadioButton
        Me.rdoSalesReturn = New System.Windows.Forms.RadioButton
        Me.rdoPurchaseStock = New System.Windows.Forms.RadioButton
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.Label4 = New System.Windows.Forms.Label
        Me.NumOfFreeBarCode = New System.Windows.Forms.NumericUpDown
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnItemHelp = New System.Windows.Forms.Button
        Me.txtItem = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.btnSupplierHelp = New System.Windows.Forms.Button
        Me.txtSupplierName = New System.Windows.Forms.TextBox
        Me.Label25 = New System.Windows.Forms.Label
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchControl1 = New GUI.SearchControl
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpExit = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.rdoBarcodePrinter = New System.Windows.Forms.RadioButton
        Me.rdo2StickerNova = New System.Windows.Forms.RadioButton
        Me.rdo1StickerNova = New System.Windows.Forms.RadioButton
        Me.PictureBox9 = New System.Windows.Forms.PictureBox
        Me.rdo16StickerNova = New System.Windows.Forms.RadioButton
        Me.PictureBox8 = New System.Windows.Forms.PictureBox
        Me.rdo8StickerNova = New System.Windows.Forms.RadioButton
        Me.PictureBox7 = New System.Windows.Forms.PictureBox
        Me.rdo12StickerNova = New System.Windows.Forms.RadioButton
        Me.rdo84Stikers = New System.Windows.Forms.RadioButton
        Me.rdo65Stikers = New System.Windows.Forms.RadioButton
        Me.PictureBox6 = New System.Windows.Forms.PictureBox
        Me.PictureBox5 = New System.Windows.Forms.PictureBox
        Me.PictureBox4 = New System.Windows.Forms.PictureBox
        Me.PictureBox3 = New System.Windows.Forms.PictureBox
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.rdo24StikerNova = New System.Windows.Forms.RadioButton
        Me.rdo48Stikers = New System.Windows.Forms.RadioButton
        Me.rdo30StikersNova = New System.Windows.Forms.RadioButton
        Me.rdo40Stickers = New System.Windows.Forms.RadioButton
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        CType(Me.dgTagItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        CType(Me.NumTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.NumOfFreeBarCode, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnCancel, Me.ToolStripSeparator5, Me.btnPrint, Me.ToolStripSeparator2, Me.btnProcess})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.HeaderToolBar.Size = New System.Drawing.Size(952, 44)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 16
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(36, 41)
        Me.btnCancel.Text = "E&xit"
        Me.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 44)
        '
        'btnPrint
        '
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(42, 41)
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 44)
        '
        'btnProcess
        '
        Me.btnProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProcess.Image = CType(resources.GetObject("btnProcess.Image"), System.Drawing.Image)
        Me.btnProcess.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(56, 41)
        Me.btnProcess.Text = "&Search"
        Me.btnProcess.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(0, 49)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(953, 433)
        Me.TabControl1.TabIndex = 57
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.Panel1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(945, 407)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Print Barcode"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.pnlGrid)
        Me.Panel1.Controls.Add(Me.pnlHeader)
        Me.Panel1.Location = New System.Drawing.Point(3, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(938, 401)
        Me.Panel1.TabIndex = 0
        '
        'pnlGrid
        '
        Me.pnlGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrid.Controls.Add(Me.lblSelectedQuantity)
        Me.pnlGrid.Controls.Add(Me.chkCheckAll)
        Me.pnlGrid.Controls.Add(Me.txtSearchReferenceNo)
        Me.pnlGrid.Controls.Add(Me.txtSearchMRP)
        Me.pnlGrid.Controls.Add(Me.txtSearchSize)
        Me.pnlGrid.Controls.Add(Me.txtSearchColor)
        Me.pnlGrid.Controls.Add(Me.txtSearchName)
        Me.pnlGrid.Controls.Add(Me.txtSearchShortName)
        Me.pnlGrid.Controls.Add(Me.txtSearchBarCode)
        Me.pnlGrid.Controls.Add(Me.dgTagItem)
        Me.pnlGrid.Location = New System.Drawing.Point(2, 90)
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Size = New System.Drawing.Size(932, 307)
        Me.pnlGrid.TabIndex = 18
        '
        'lblSelectedQuantity
        '
        Me.lblSelectedQuantity.AutoSize = True
        Me.lblSelectedQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSelectedQuantity.ForeColor = System.Drawing.Color.Red
        Me.lblSelectedQuantity.Location = New System.Drawing.Point(773, 7)
        Me.lblSelectedQuantity.Name = "lblSelectedQuantity"
        Me.lblSelectedQuantity.Size = New System.Drawing.Size(0, 13)
        Me.lblSelectedQuantity.TabIndex = 41
        '
        'chkCheckAll
        '
        Me.chkCheckAll.AutoSize = True
        Me.chkCheckAll.Location = New System.Drawing.Point(876, 6)
        Me.chkCheckAll.Name = "chkCheckAll"
        Me.chkCheckAll.Size = New System.Drawing.Size(43, 17)
        Me.chkCheckAll.TabIndex = 40
        Me.chkCheckAll.Text = "All"
        Me.chkCheckAll.UseVisualStyleBackColor = True
        '
        'txtSearchReferenceNo
        '
        Me.txtSearchReferenceNo.BackColor = System.Drawing.Color.White
        Me.txtSearchReferenceNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchReferenceNo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchReferenceNo.Location = New System.Drawing.Point(652, 3)
        Me.txtSearchReferenceNo.MaxLength = 50
        Me.txtSearchReferenceNo.Name = "txtSearchReferenceNo"
        Me.txtSearchReferenceNo.Size = New System.Drawing.Size(98, 22)
        Me.txtSearchReferenceNo.TabIndex = 39
        Me.txtSearchReferenceNo.Tag = "0"
        '
        'txtSearchMRP
        '
        Me.txtSearchMRP.BackColor = System.Drawing.Color.White
        Me.txtSearchMRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchMRP.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchMRP.Location = New System.Drawing.Point(594, 3)
        Me.txtSearchMRP.MaxLength = 50
        Me.txtSearchMRP.Name = "txtSearchMRP"
        Me.txtSearchMRP.Size = New System.Drawing.Size(57, 22)
        Me.txtSearchMRP.TabIndex = 38
        Me.txtSearchMRP.Tag = "0"
        '
        'txtSearchSize
        '
        Me.txtSearchSize.BackColor = System.Drawing.Color.White
        Me.txtSearchSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchSize.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchSize.Location = New System.Drawing.Point(537, 3)
        Me.txtSearchSize.MaxLength = 50
        Me.txtSearchSize.Name = "txtSearchSize"
        Me.txtSearchSize.Size = New System.Drawing.Size(56, 22)
        Me.txtSearchSize.TabIndex = 37
        Me.txtSearchSize.Tag = "0"
        '
        'txtSearchColor
        '
        Me.txtSearchColor.BackColor = System.Drawing.Color.White
        Me.txtSearchColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchColor.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchColor.Location = New System.Drawing.Point(482, 3)
        Me.txtSearchColor.MaxLength = 50
        Me.txtSearchColor.Name = "txtSearchColor"
        Me.txtSearchColor.Size = New System.Drawing.Size(54, 22)
        Me.txtSearchColor.TabIndex = 36
        Me.txtSearchColor.Tag = "0"
        '
        'txtSearchName
        '
        Me.txtSearchName.BackColor = System.Drawing.Color.White
        Me.txtSearchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchName.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchName.Location = New System.Drawing.Point(264, 3)
        Me.txtSearchName.MaxLength = 50
        Me.txtSearchName.Name = "txtSearchName"
        Me.txtSearchName.Size = New System.Drawing.Size(217, 22)
        Me.txtSearchName.TabIndex = 35
        Me.txtSearchName.Tag = "0"
        '
        'txtSearchShortName
        '
        Me.txtSearchShortName.BackColor = System.Drawing.Color.White
        Me.txtSearchShortName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchShortName.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchShortName.Location = New System.Drawing.Point(185, 3)
        Me.txtSearchShortName.MaxLength = 50
        Me.txtSearchShortName.Name = "txtSearchShortName"
        Me.txtSearchShortName.Size = New System.Drawing.Size(78, 22)
        Me.txtSearchShortName.TabIndex = 34
        Me.txtSearchShortName.Tag = "0"
        '
        'txtSearchBarCode
        '
        Me.txtSearchBarCode.BackColor = System.Drawing.Color.White
        Me.txtSearchBarCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchBarCode.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchBarCode.Location = New System.Drawing.Point(80, 3)
        Me.txtSearchBarCode.MaxLength = 50
        Me.txtSearchBarCode.Name = "txtSearchBarCode"
        Me.txtSearchBarCode.Size = New System.Drawing.Size(104, 22)
        Me.txtSearchBarCode.TabIndex = 33
        Me.txtSearchBarCode.Tag = "0"
        '
        'dgTagItem
        '
        Me.dgTagItem.AllowUserToAddRows = False
        Me.dgTagItem.AllowUserToDeleteRows = False
        Me.dgTagItem.AllowUserToResizeRows = False
        Me.dgTagItem.BackgroundColor = System.Drawing.Color.Gray
        Me.dgTagItem.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgTagItem.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgTagItem.ColumnHeadersHeight = 25
        Me.dgTagItem.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.InvoiceDetailCode, Me.PurchaseDate, Me.SupplierName, Me.SupplierCode, Me.HeaderCode, Me.ItemCategory, Me.Department, Me.Brand, Me.ItemColor, Me.Pattern, Me.ShortItemName, Me.TagItemName, Me.Color, Me.SizeName, Me.TagPrice, Me.ReferenceNo, Me.Quantity, Me.SecreateCode, Me.PrintQty, Me.chkPrint, Me.CostPrice, Me.SellRate})
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgTagItem.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgTagItem.EnableHeadersVisualStyles = False
        Me.dgTagItem.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgTagItem.Location = New System.Drawing.Point(1, 28)
        Me.dgTagItem.MultiSelect = False
        Me.dgTagItem.Name = "dgTagItem"
        Me.dgTagItem.RowHeadersVisible = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        Me.dgTagItem.RowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgTagItem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgTagItem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgTagItem.Size = New System.Drawing.Size(927, 275)
        Me.dgTagItem.TabIndex = 32
        Me.dgTagItem.TabStop = False
        '
        'InvoiceDetailCode
        '
        Me.InvoiceDetailCode.HeaderText = "Code"
        Me.InvoiceDetailCode.Name = "InvoiceDetailCode"
        Me.InvoiceDetailCode.Visible = False
        '
        'PurchaseDate
        '
        DataGridViewCellStyle2.Format = "d"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.PurchaseDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.PurchaseDate.HeaderText = "Date"
        Me.PurchaseDate.Name = "PurchaseDate"
        Me.PurchaseDate.ReadOnly = True
        Me.PurchaseDate.Width = 80
        '
        'SupplierName
        '
        Me.SupplierName.HeaderText = "SupplierName"
        Me.SupplierName.Name = "SupplierName"
        Me.SupplierName.Visible = False
        '
        'SupplierCode
        '
        Me.SupplierCode.HeaderText = "SupplierCode"
        Me.SupplierCode.Name = "SupplierCode"
        Me.SupplierCode.Visible = False
        '
        'HeaderCode
        '
        Me.HeaderCode.HeaderText = "BarCode"
        Me.HeaderCode.Name = "HeaderCode"
        Me.HeaderCode.ReadOnly = True
        '
        'ItemCategory
        '
        Me.ItemCategory.HeaderText = "ItemCategory"
        Me.ItemCategory.Name = "ItemCategory"
        Me.ItemCategory.Visible = False
        '
        'Department
        '
        Me.Department.HeaderText = "Department"
        Me.Department.Name = "Department"
        Me.Department.Visible = False
        '
        'Brand
        '
        Me.Brand.HeaderText = "Brand"
        Me.Brand.Name = "Brand"
        Me.Brand.Visible = False
        '
        'ItemColor
        '
        Me.ItemColor.HeaderText = "Style"
        Me.ItemColor.Name = "ItemColor"
        Me.ItemColor.ReadOnly = True
        Me.ItemColor.Visible = False
        Me.ItemColor.Width = 130
        '
        'Pattern
        '
        Me.Pattern.HeaderText = "Pattern"
        Me.Pattern.Name = "Pattern"
        Me.Pattern.ReadOnly = True
        Me.Pattern.Visible = False
        Me.Pattern.Width = 130
        '
        'ShortItemName
        '
        Me.ShortItemName.HeaderText = "Short"
        Me.ShortItemName.Name = "ShortItemName"
        Me.ShortItemName.Width = 80
        '
        'TagItemName
        '
        Me.TagItemName.HeaderText = "Name"
        Me.TagItemName.Name = "TagItemName"
        Me.TagItemName.ReadOnly = True
        Me.TagItemName.Width = 220
        '
        'Color
        '
        Me.Color.HeaderText = "Color"
        Me.Color.Name = "Color"
        Me.Color.Width = 55
        '
        'SizeName
        '
        Me.SizeName.HeaderText = "Size"
        Me.SizeName.Name = "SizeName"
        Me.SizeName.Width = 55
        '
        'TagPrice
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.TagPrice.DefaultCellStyle = DataGridViewCellStyle3
        Me.TagPrice.HeaderText = "M.R.P."
        Me.TagPrice.Name = "TagPrice"
        Me.TagPrice.ReadOnly = True
        Me.TagPrice.Width = 60
        '
        'ReferenceNo
        '
        Me.ReferenceNo.HeaderText = "Design No"
        Me.ReferenceNo.Name = "ReferenceNo"
        '
        'Quantity
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle4
        Me.Quantity.HeaderText = "Qty"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.ReadOnly = True
        Me.Quantity.Width = 60
        '
        'SecreateCode
        '
        Me.SecreateCode.HeaderText = "SecreateCode"
        Me.SecreateCode.Name = "SecreateCode"
        Me.SecreateCode.Visible = False
        '
        'PrintQty
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.PrintQty.DefaultCellStyle = DataGridViewCellStyle5
        Me.PrintQty.HeaderText = "Print"
        Me.PrintQty.Name = "PrintQty"
        Me.PrintQty.Width = 50
        '
        'chkPrint
        '
        Me.chkPrint.HeaderText = ""
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Width = 40
        '
        'CostPrice
        '
        Me.CostPrice.HeaderText = "CostPrice"
        Me.CostPrice.Name = "CostPrice"
        Me.CostPrice.Visible = False
        '
        'SellRate
        '
        Me.SellRate.HeaderText = "SellRate"
        Me.SellRate.Name = "SellRate"
        Me.SellRate.Visible = False
        '
        'pnlHeader
        '
        Me.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHeader.Controls.Add(Me.chkOnlyNew)
        Me.pnlHeader.Controls.Add(Me.Label6)
        Me.pnlHeader.Controls.Add(Me.Label5)
        Me.pnlHeader.Controls.Add(Me.NumTo)
        Me.pnlHeader.Controls.Add(Me.NumFrom)
        Me.pnlHeader.Controls.Add(Me.Panel3)
        Me.pnlHeader.Controls.Add(Me.dtpToDate)
        Me.pnlHeader.Controls.Add(Me.Label4)
        Me.pnlHeader.Controls.Add(Me.NumOfFreeBarCode)
        Me.pnlHeader.Controls.Add(Me.Label2)
        Me.pnlHeader.Controls.Add(Me.btnItemHelp)
        Me.pnlHeader.Controls.Add(Me.txtItem)
        Me.pnlHeader.Controls.Add(Me.Label3)
        Me.pnlHeader.Controls.Add(Me.btnSupplierHelp)
        Me.pnlHeader.Controls.Add(Me.txtSupplierName)
        Me.pnlHeader.Controls.Add(Me.Label25)
        Me.pnlHeader.Controls.Add(Me.dtpFromDate)
        Me.pnlHeader.Controls.Add(Me.Label1)
        Me.pnlHeader.Location = New System.Drawing.Point(2, 1)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(932, 86)
        Me.pnlHeader.TabIndex = 1
        '
        'chkOnlyNew
        '
        Me.chkOnlyNew.AutoSize = True
        Me.chkOnlyNew.Location = New System.Drawing.Point(738, 32)
        Me.chkOnlyNew.Name = "chkOnlyNew"
        Me.chkOnlyNew.Size = New System.Drawing.Size(86, 17)
        Me.chkOnlyNew.TabIndex = 54
        Me.chkOnlyNew.Text = "Only New"
        Me.chkOnlyNew.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(854, 64)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 13)
        Me.Label6.TabIndex = 53
        Me.Label6.Text = "To"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(836, 35)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(41, 13)
        Me.Label5.TabIndex = 52
        Me.Label5.Text = "From"
        '
        'NumTo
        '
        Me.NumTo.ForeColor = System.Drawing.Color.Blue
        Me.NumTo.Location = New System.Drawing.Point(881, 60)
        Me.NumTo.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.NumTo.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumTo.Name = "NumTo"
        Me.NumTo.Size = New System.Drawing.Size(42, 21)
        Me.NumTo.TabIndex = 51
        Me.NumTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NumTo.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'NumFrom
        '
        Me.NumFrom.ForeColor = System.Drawing.Color.Blue
        Me.NumFrom.Location = New System.Drawing.Point(881, 33)
        Me.NumFrom.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.NumFrom.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumFrom.Name = "NumFrom"
        Me.NumFrom.Size = New System.Drawing.Size(42, 21)
        Me.NumFrom.TabIndex = 50
        Me.NumFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NumFrom.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.rdoAllStock)
        Me.Panel3.Controls.Add(Me.rdoOpeningStock)
        Me.Panel3.Controls.Add(Me.rdoSalesReturn)
        Me.Panel3.Controls.Add(Me.rdoPurchaseStock)
        Me.Panel3.Location = New System.Drawing.Point(3, 2)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(159, 79)
        Me.Panel3.TabIndex = 20
        '
        'rdoAllStock
        '
        Me.rdoAllStock.AutoSize = True
        Me.rdoAllStock.Checked = True
        Me.rdoAllStock.Location = New System.Drawing.Point(9, 2)
        Me.rdoAllStock.Name = "rdoAllStock"
        Me.rdoAllStock.Size = New System.Drawing.Size(48, 17)
        Me.rdoAllStock.TabIndex = 3
        Me.rdoAllStock.TabStop = True
        Me.rdoAllStock.Text = "ALL"
        Me.rdoAllStock.UseVisualStyleBackColor = True
        '
        'rdoOpeningStock
        '
        Me.rdoOpeningStock.AutoSize = True
        Me.rdoOpeningStock.Location = New System.Drawing.Point(9, 21)
        Me.rdoOpeningStock.Name = "rdoOpeningStock"
        Me.rdoOpeningStock.Size = New System.Drawing.Size(118, 17)
        Me.rdoOpeningStock.TabIndex = 2
        Me.rdoOpeningStock.Text = "Opening Stock"
        Me.rdoOpeningStock.UseVisualStyleBackColor = True
        '
        'rdoSalesReturn
        '
        Me.rdoSalesReturn.AutoSize = True
        Me.rdoSalesReturn.Location = New System.Drawing.Point(9, 60)
        Me.rdoSalesReturn.Name = "rdoSalesReturn"
        Me.rdoSalesReturn.Size = New System.Drawing.Size(107, 17)
        Me.rdoSalesReturn.TabIndex = 1
        Me.rdoSalesReturn.Text = "Sales Return"
        Me.rdoSalesReturn.UseVisualStyleBackColor = True
        '
        'rdoPurchaseStock
        '
        Me.rdoPurchaseStock.AutoSize = True
        Me.rdoPurchaseStock.Location = New System.Drawing.Point(9, 41)
        Me.rdoPurchaseStock.Name = "rdoPurchaseStock"
        Me.rdoPurchaseStock.Size = New System.Drawing.Size(85, 17)
        Me.rdoPurchaseStock.TabIndex = 0
        Me.rdoPurchaseStock.Text = "Purchase"
        Me.rdoPurchaseStock.UseVisualStyleBackColor = True
        '
        'dtpToDate
        '
        Me.dtpToDate.CalendarFont = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpToDate.Checked = False
        Me.dtpToDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(249, 31)
        Me.dtpToDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpToDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(123, 21)
        Me.dtpToDate.TabIndex = 19
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(168, 35)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 13)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "To Date"
        '
        'NumOfFreeBarCode
        '
        Me.NumOfFreeBarCode.ForeColor = System.Drawing.Color.Red
        Me.NumOfFreeBarCode.Location = New System.Drawing.Point(881, 4)
        Me.NumOfFreeBarCode.Name = "NumOfFreeBarCode"
        Me.NumOfFreeBarCode.Size = New System.Drawing.Size(42, 21)
        Me.NumOfFreeBarCode.TabIndex = 17
        Me.NumOfFreeBarCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(738, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(139, 13)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "No Of Blank Barcode"
        '
        'btnItemHelp
        '
        Me.btnItemHelp.AutoSize = True
        Me.btnItemHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnItemHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemHelp.Location = New System.Drawing.Point(684, 29)
        Me.btnItemHelp.Name = "btnItemHelp"
        Me.btnItemHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnItemHelp.TabIndex = 15
        Me.btnItemHelp.UseVisualStyleBackColor = True
        '
        'txtItem
        '
        Me.txtItem.BackColor = System.Drawing.Color.White
        Me.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItem.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItem.Location = New System.Drawing.Point(462, 30)
        Me.txtItem.MaxLength = 50
        Me.txtItem.Name = "txtItem"
        Me.txtItem.ReadOnly = True
        Me.txtItem.Size = New System.Drawing.Size(222, 22)
        Me.txtItem.TabIndex = 14
        Me.txtItem.TabStop = False
        Me.txtItem.Tag = "0"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(397, 35)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 13)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Item"
        '
        'btnSupplierHelp
        '
        Me.btnSupplierHelp.AutoSize = True
        Me.btnSupplierHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSupplierHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSupplierHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSupplierHelp.Location = New System.Drawing.Point(684, 4)
        Me.btnSupplierHelp.Name = "btnSupplierHelp"
        Me.btnSupplierHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnSupplierHelp.TabIndex = 12
        Me.btnSupplierHelp.UseVisualStyleBackColor = True
        '
        'txtSupplierName
        '
        Me.txtSupplierName.BackColor = System.Drawing.Color.White
        Me.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplierName.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplierName.Location = New System.Drawing.Point(462, 5)
        Me.txtSupplierName.MaxLength = 50
        Me.txtSupplierName.Name = "txtSupplierName"
        Me.txtSupplierName.ReadOnly = True
        Me.txtSupplierName.Size = New System.Drawing.Size(222, 22)
        Me.txtSupplierName.TabIndex = 11
        Me.txtSupplierName.TabStop = False
        Me.txtSupplierName.Tag = "0"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(397, 10)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(61, 13)
        Me.Label25.TabIndex = 10
        Me.Label25.Text = "Supplier"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.CalendarFont = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFromDate.Checked = False
        Me.dtpFromDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromDate.Location = New System.Drawing.Point(249, 6)
        Me.dtpFromDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpFromDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(123, 21)
        Me.dtpFromDate.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(168, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "From Date"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl1)
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpExit)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(7, 75)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(903, 400)
        Me.pnlHelpGrid.TabIndex = 58
        Me.pnlHelpGrid.Visible = False
        '
        'SearchControl1
        '
        Me.SearchControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl1.dtTable = Nothing
        Me.SearchControl1.HelpField = Nothing
        Me.SearchControl1.LoadData = False
        Me.SearchControl1.LoadDataTableData = False
        Me.SearchControl1.Location = New System.Drawing.Point(1, 42)
        Me.SearchControl1.Name = "SearchControl1"
        Me.SearchControl1.Size = New System.Drawing.Size(879, 355)
        Me.SearchControl1.TabIndex = 0
        Me.SearchControl1.TableName = Nothing
        Me.SearchControl1.TableQuery = Nothing
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(810, 9)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(32, 23)
        Me.btnRefreshHelp.TabIndex = 37
        Me.btnRefreshHelp.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefreshHelp.UseVisualStyleBackColor = True
        '
        'btnHelpExit
        '
        Me.btnHelpExit.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpExit.Location = New System.Drawing.Point(842, 9)
        Me.btnHelpExit.Name = "btnHelpExit"
        Me.btnHelpExit.Size = New System.Drawing.Size(32, 23)
        Me.btnHelpExit.TabIndex = 26
        Me.btnHelpExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnHelpExit.UseVisualStyleBackColor = True
        '
        'lblHelpName
        '
        Me.lblHelpName.AutoSize = True
        Me.lblHelpName.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHelpName.Location = New System.Drawing.Point(10, 10)
        Me.lblHelpName.Name = "lblHelpName"
        Me.lblHelpName.Size = New System.Drawing.Size(77, 13)
        Me.lblHelpName.TabIndex = 25
        Me.lblHelpName.Text = "Help Name"
        '
        'Panel2
        '
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.rdoBarcodePrinter)
        Me.Panel2.Controls.Add(Me.rdo2StickerNova)
        Me.Panel2.Controls.Add(Me.rdo1StickerNova)
        Me.Panel2.Controls.Add(Me.PictureBox9)
        Me.Panel2.Controls.Add(Me.rdo16StickerNova)
        Me.Panel2.Controls.Add(Me.PictureBox8)
        Me.Panel2.Controls.Add(Me.rdo8StickerNova)
        Me.Panel2.Controls.Add(Me.PictureBox7)
        Me.Panel2.Controls.Add(Me.rdo12StickerNova)
        Me.Panel2.Controls.Add(Me.rdo84Stikers)
        Me.Panel2.Controls.Add(Me.rdo65Stikers)
        Me.Panel2.Controls.Add(Me.PictureBox6)
        Me.Panel2.Controls.Add(Me.PictureBox5)
        Me.Panel2.Controls.Add(Me.PictureBox4)
        Me.Panel2.Controls.Add(Me.PictureBox3)
        Me.Panel2.Controls.Add(Me.PictureBox2)
        Me.Panel2.Controls.Add(Me.PictureBox1)
        Me.Panel2.Controls.Add(Me.rdo24StikerNova)
        Me.Panel2.Controls.Add(Me.rdo48Stikers)
        Me.Panel2.Controls.Add(Me.rdo30StikersNova)
        Me.Panel2.Controls.Add(Me.rdo40Stickers)
        Me.Panel2.Location = New System.Drawing.Point(2, 486)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(948, 108)
        Me.Panel2.TabIndex = 60
        '
        'rdoBarcodePrinter
        '
        Me.rdoBarcodePrinter.AutoSize = True
        Me.rdoBarcodePrinter.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdoBarcodePrinter.Location = New System.Drawing.Point(832, 81)
        Me.rdoBarcodePrinter.Name = "rdoBarcodePrinter"
        Me.rdoBarcodePrinter.Size = New System.Drawing.Size(114, 16)
        Me.rdoBarcodePrinter.TabIndex = 43
        Me.rdoBarcodePrinter.Text = "BarCode Printer"
        Me.rdoBarcodePrinter.UseVisualStyleBackColor = True
        '
        'rdo2StickerNova
        '
        Me.rdo2StickerNova.AutoSize = True
        Me.rdo2StickerNova.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo2StickerNova.Location = New System.Drawing.Point(892, 10)
        Me.rdo2StickerNova.Name = "rdo2StickerNova"
        Me.rdo2StickerNova.Size = New System.Drawing.Size(50, 16)
        Me.rdo2StickerNova.TabIndex = 42
        Me.rdo2StickerNova.Text = "2 * 2"
        Me.rdo2StickerNova.UseVisualStyleBackColor = True
        '
        'rdo1StickerNova
        '
        Me.rdo1StickerNova.AutoSize = True
        Me.rdo1StickerNova.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo1StickerNova.Location = New System.Drawing.Point(834, 10)
        Me.rdo1StickerNova.Name = "rdo1StickerNova"
        Me.rdo1StickerNova.Size = New System.Drawing.Size(50, 16)
        Me.rdo1StickerNova.TabIndex = 41
        Me.rdo1StickerNova.Text = "1 * 1"
        Me.rdo1StickerNova.UseVisualStyleBackColor = True
        '
        'PictureBox9
        '
        Me.PictureBox9.BackgroundImage = Global.GUI.My.Resources.Resources.BarCode2_4
        Me.PictureBox9.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox9.Location = New System.Drawing.Point(556, 29)
        Me.PictureBox9.Name = "PictureBox9"
        Me.PictureBox9.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox9.TabIndex = 40
        Me.PictureBox9.TabStop = False
        '
        'rdo16StickerNova
        '
        Me.rdo16StickerNova.AutoSize = True
        Me.rdo16StickerNova.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo16StickerNova.Location = New System.Drawing.Point(562, 10)
        Me.rdo16StickerNova.Name = "rdo16StickerNova"
        Me.rdo16StickerNova.Size = New System.Drawing.Size(79, 16)
        Me.rdo16StickerNova.TabIndex = 39
        Me.rdo16StickerNova.Text = "2 * 8 = 16"
        Me.rdo16StickerNova.UseVisualStyleBackColor = True
        '
        'PictureBox8
        '
        Me.PictureBox8.BackgroundImage = Global.GUI.My.Resources.Resources.BarCode2_4
        Me.PictureBox8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox8.Location = New System.Drawing.Point(739, 29)
        Me.PictureBox8.Name = "PictureBox8"
        Me.PictureBox8.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox8.TabIndex = 38
        Me.PictureBox8.TabStop = False
        '
        'rdo8StickerNova
        '
        Me.rdo8StickerNova.AutoSize = True
        Me.rdo8StickerNova.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo8StickerNova.Location = New System.Drawing.Point(748, 10)
        Me.rdo8StickerNova.Name = "rdo8StickerNova"
        Me.rdo8StickerNova.Size = New System.Drawing.Size(72, 16)
        Me.rdo8StickerNova.TabIndex = 37
        Me.rdo8StickerNova.Text = "2 * 4 = 8"
        Me.rdo8StickerNova.UseVisualStyleBackColor = True
        '
        'PictureBox7
        '
        Me.PictureBox7.BackgroundImage = Global.GUI.My.Resources.Resources.BarCode2_6
        Me.PictureBox7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox7.Location = New System.Drawing.Point(648, 29)
        Me.PictureBox7.Name = "PictureBox7"
        Me.PictureBox7.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox7.TabIndex = 36
        Me.PictureBox7.TabStop = False
        '
        'rdo12StickerNova
        '
        Me.rdo12StickerNova.AutoSize = True
        Me.rdo12StickerNova.Checked = True
        Me.rdo12StickerNova.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo12StickerNova.Location = New System.Drawing.Point(654, 10)
        Me.rdo12StickerNova.Name = "rdo12StickerNova"
        Me.rdo12StickerNova.Size = New System.Drawing.Size(79, 16)
        Me.rdo12StickerNova.TabIndex = 35
        Me.rdo12StickerNova.TabStop = True
        Me.rdo12StickerNova.Text = "2 * 6 = 12"
        Me.rdo12StickerNova.UseVisualStyleBackColor = True
        '
        'rdo84Stikers
        '
        Me.rdo84Stikers.AutoSize = True
        Me.rdo84Stikers.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo84Stikers.Location = New System.Drawing.Point(7, 10)
        Me.rdo84Stikers.Name = "rdo84Stikers"
        Me.rdo84Stikers.Size = New System.Drawing.Size(86, 16)
        Me.rdo84Stikers.TabIndex = 34
        Me.rdo84Stikers.Text = "4 * 21 = 84"
        Me.rdo84Stikers.UseVisualStyleBackColor = True
        '
        'rdo65Stikers
        '
        Me.rdo65Stikers.AutoSize = True
        Me.rdo65Stikers.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo65Stikers.Location = New System.Drawing.Point(99, 10)
        Me.rdo65Stikers.Name = "rdo65Stikers"
        Me.rdo65Stikers.Size = New System.Drawing.Size(86, 16)
        Me.rdo65Stikers.TabIndex = 33
        Me.rdo65Stikers.Text = "5 * 13 = 65"
        Me.rdo65Stikers.UseVisualStyleBackColor = True
        '
        'PictureBox6
        '
        Me.PictureBox6.BackgroundImage = Global.GUI.My.Resources.Resources._8
        Me.PictureBox6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox6.Location = New System.Drawing.Point(5, 29)
        Me.PictureBox6.Name = "PictureBox6"
        Me.PictureBox6.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox6.TabIndex = 32
        Me.PictureBox6.TabStop = False
        '
        'PictureBox5
        '
        Me.PictureBox5.BackgroundImage = Global.GUI.My.Resources.Resources.BarCode5_13
        Me.PictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox5.Location = New System.Drawing.Point(97, 29)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox5.TabIndex = 31
        Me.PictureBox5.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.BackgroundImage = Global.GUI.My.Resources.Resources.Barcode5_8
        Me.PictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox4.Location = New System.Drawing.Point(189, 29)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox4.TabIndex = 30
        Me.PictureBox4.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackgroundImage = Global.GUI.My.Resources.Resources.Barcode5_8
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox3.Location = New System.Drawing.Point(281, 29)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox3.TabIndex = 29
        Me.PictureBox3.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.GUI.My.Resources.Resources.Barcode5_6
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox2.Location = New System.Drawing.Point(373, 29)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox2.TabIndex = 28
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.GUI.My.Resources.Resources.Barcode3_8
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(465, 29)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(90, 71)
        Me.PictureBox1.TabIndex = 27
        Me.PictureBox1.TabStop = False
        '
        'rdo24StikerNova
        '
        Me.rdo24StikerNova.AutoSize = True
        Me.rdo24StikerNova.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo24StikerNova.Location = New System.Drawing.Point(471, 10)
        Me.rdo24StikerNova.Name = "rdo24StikerNova"
        Me.rdo24StikerNova.Size = New System.Drawing.Size(79, 16)
        Me.rdo24StikerNova.TabIndex = 26
        Me.rdo24StikerNova.Text = "3 * 8 = 24"
        Me.rdo24StikerNova.UseVisualStyleBackColor = True
        '
        'rdo48Stikers
        '
        Me.rdo48Stikers.AutoSize = True
        Me.rdo48Stikers.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo48Stikers.Location = New System.Drawing.Point(191, 10)
        Me.rdo48Stikers.Name = "rdo48Stikers"
        Me.rdo48Stikers.Size = New System.Drawing.Size(86, 16)
        Me.rdo48Stikers.TabIndex = 22
        Me.rdo48Stikers.Text = "4 * 12 = 48"
        Me.rdo48Stikers.UseVisualStyleBackColor = True
        '
        'rdo30StikersNova
        '
        Me.rdo30StikersNova.AutoSize = True
        Me.rdo30StikersNova.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo30StikersNova.Location = New System.Drawing.Point(379, 10)
        Me.rdo30StikersNova.Name = "rdo30StikersNova"
        Me.rdo30StikersNova.Size = New System.Drawing.Size(79, 16)
        Me.rdo30StikersNova.TabIndex = 24
        Me.rdo30StikersNova.Text = "5 * 6 = 30"
        Me.rdo30StikersNova.UseVisualStyleBackColor = True
        '
        'rdo40Stickers
        '
        Me.rdo40Stickers.AutoSize = True
        Me.rdo40Stickers.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.rdo40Stickers.Location = New System.Drawing.Point(287, 10)
        Me.rdo40Stickers.Name = "rdo40Stickers"
        Me.rdo40Stickers.Size = New System.Drawing.Size(79, 16)
        Me.rdo40Stickers.TabIndex = 23
        Me.rdo40Stickers.Text = "5 * 8 = 40"
        Me.rdo40Stickers.UseVisualStyleBackColor = True
        '
        'frmBarcodePrint
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(952, 596)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmBarcodePrint"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Barcode Print"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.pnlGrid.ResumeLayout(False)
        Me.pnlGrid.PerformLayout()
        CType(Me.dgTagItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.NumTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumFrom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.NumOfFreeBarCode, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnProcess As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnSupplierHelp As System.Windows.Forms.Button
    Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnHelpExit As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl1 As GUI.SearchControl
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents rdo40Stickers As System.Windows.Forms.RadioButton
    Friend WithEvents rdo24StikerNova As System.Windows.Forms.RadioButton
    Friend WithEvents rdo48Stikers As System.Windows.Forms.RadioButton
    Friend WithEvents rdo30StikersNova As System.Windows.Forms.RadioButton
    Friend WithEvents btnItemHelp As System.Windows.Forms.Button
    Friend WithEvents txtItem As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox4 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox6 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox5 As System.Windows.Forms.PictureBox
    Friend WithEvents rdo84Stikers As System.Windows.Forms.RadioButton
    Friend WithEvents rdo65Stikers As System.Windows.Forms.RadioButton
    Friend WithEvents dgTagItem As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents NumOfFreeBarCode As System.Windows.Forms.NumericUpDown
    Friend WithEvents PictureBox7 As System.Windows.Forms.PictureBox
    Friend WithEvents rdo12StickerNova As System.Windows.Forms.RadioButton
    Friend WithEvents PictureBox8 As System.Windows.Forms.PictureBox
    Friend WithEvents rdo8StickerNova As System.Windows.Forms.RadioButton
    Friend WithEvents PictureBox9 As System.Windows.Forms.PictureBox
    Friend WithEvents rdo16StickerNova As System.Windows.Forms.RadioButton
    Friend WithEvents txtSearchName As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchShortName As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchBarCode As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchColor As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchReferenceNo As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchMRP As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchSize As System.Windows.Forms.TextBox
    Friend WithEvents chkCheckAll As System.Windows.Forms.CheckBox
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents rdoPurchaseStock As System.Windows.Forms.RadioButton
    Friend WithEvents rdoSalesReturn As System.Windows.Forms.RadioButton
    Friend WithEvents lblSelectedQuantity As System.Windows.Forms.Label
    Friend WithEvents NumTo As System.Windows.Forms.NumericUpDown
    Friend WithEvents NumFrom As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents rdoOpeningStock As System.Windows.Forms.RadioButton
    Friend WithEvents chkOnlyNew As System.Windows.Forms.CheckBox
    Friend WithEvents rdo2StickerNova As System.Windows.Forms.RadioButton
    Friend WithEvents rdo1StickerNova As System.Windows.Forms.RadioButton
    Friend WithEvents rdoBarcodePrinter As System.Windows.Forms.RadioButton
    Friend WithEvents InvoiceDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PurchaseDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents HeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCategory As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Department As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Brand As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemColor As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Pattern As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ShortItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TagItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Color As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TagPrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReferenceNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SecreateCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PrintQty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkPrint As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents CostPrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SellRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents rdoAllStock As System.Windows.Forms.RadioButton
End Class
