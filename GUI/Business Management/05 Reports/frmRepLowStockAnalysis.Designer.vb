<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRepLowStockAnalysis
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRepLowStockAnalysis))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnToolPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnToolExit = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.pnlSelection = New System.Windows.Forms.Panel
        Me.txtSupplier = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtGroupBy = New System.Windows.Forms.TextBox
        Me.cmbGroupBy = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtQuantity = New System.Windows.Forms.TextBox
        Me.cmbQuantityCheck = New System.Windows.Forms.ComboBox
        Me.grpMain = New System.Windows.Forms.GroupBox
        Me.txtItem = New platinumTextbox.platinumTextBox
        Me.txtPattern = New platinumTextbox.platinumTextBox
        Me.txtStyle = New platinumTextbox.platinumTextBox
        Me.txtDepartment = New platinumTextbox.platinumTextBox
        Me.txtBrand = New platinumTextbox.platinumTextBox
        Me.txtItemCategory = New platinumTextbox.platinumTextBox
        Me.rdoItem = New System.Windows.Forms.RadioButton
        Me.rdoPattern = New System.Windows.Forms.RadioButton
        Me.rdoStyle = New System.Windows.Forms.RadioButton
        Me.rdoDepartment = New System.Windows.Forms.RadioButton
        Me.rdoBrand = New System.Windows.Forms.RadioButton
        Me.rdoItemCategory = New System.Windows.Forms.RadioButton
        Me.Label3 = New System.Windows.Forms.Label
        Me.btnShowData = New System.Windows.Forms.Button
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.dgStockData = New System.Windows.Forms.DataGridView
        Me.ReportItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReportSizeName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReportPurchase = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReportSales = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReportClosing = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AveragePurchase = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AverageSell = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AvgCostRate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchControl = New GUI.SearchControl
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.pnlSelection.SuspendLayout()
        Me.grpMain.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.dgStockData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnToolPrint, Me.ToolStripSeparator4, Me.btnToolExit, Me.ToolStripLabel1})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(998, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 31
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnToolPrint
        '
        Me.btnToolPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolPrint.Image = Global.GUI.My.Resources.Resources.search
        Me.btnToolPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolPrint.Name = "btnToolPrint"
        Me.btnToolPrint.Size = New System.Drawing.Size(41, 40)
        Me.btnToolPrint.Text = "&View"
        Me.btnToolPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 43)
        '
        'btnToolExit
        '
        Me.btnToolExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolExit.Image = CType(resources.GetObject("btnToolExit.Image"), System.Drawing.Image)
        Me.btnToolExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolExit.Name = "btnToolExit"
        Me.btnToolExit.Size = New System.Drawing.Size(36, 40)
        Me.btnToolExit.Text = "E&xit"
        Me.btnToolExit.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal
        Me.btnToolExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.AutoSize = False
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(130, 40)
        '
        'pnlSelection
        '
        Me.pnlSelection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSelection.Controls.Add(Me.txtSupplier)
        Me.pnlSelection.Controls.Add(Me.Label2)
        Me.pnlSelection.Controls.Add(Me.txtGroupBy)
        Me.pnlSelection.Controls.Add(Me.cmbGroupBy)
        Me.pnlSelection.Controls.Add(Me.Label1)
        Me.pnlSelection.Controls.Add(Me.txtQuantity)
        Me.pnlSelection.Controls.Add(Me.cmbQuantityCheck)
        Me.pnlSelection.Controls.Add(Me.grpMain)
        Me.pnlSelection.Controls.Add(Me.Label3)
        Me.pnlSelection.Controls.Add(Me.btnShowData)
        Me.pnlSelection.Location = New System.Drawing.Point(3, 46)
        Me.pnlSelection.Name = "pnlSelection"
        Me.pnlSelection.Size = New System.Drawing.Size(995, 124)
        Me.pnlSelection.TabIndex = 2
        Me.pnlSelection.TabStop = True
        '
        'txtSupplier
        '
        Me.txtSupplier.BackColor = System.Drawing.Color.White
        Me.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplier.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplier.Location = New System.Drawing.Point(490, 92)
        Me.txtSupplier.MaxLength = 100
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Required = False
        Me.txtSupplier.ShowErrorIcon = True
        Me.txtSupplier.Size = New System.Drawing.Size(259, 21)
        Me.txtSupplier.TabIndex = 47
        Me.txtSupplier.TextBox = ""
        Me.txtSupplier.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(416, 96)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 46
        Me.Label2.Text = "&Supplier"
        '
        'txtGroupBy
        '
        Me.txtGroupBy.BackColor = System.Drawing.SystemColors.Window
        Me.txtGroupBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGroupBy.Location = New System.Drawing.Point(248, 94)
        Me.txtGroupBy.MaxLength = 100
        Me.txtGroupBy.Name = "txtGroupBy"
        Me.txtGroupBy.Size = New System.Drawing.Size(146, 21)
        Me.txtGroupBy.TabIndex = 45
        Me.txtGroupBy.Tag = "0"
        '
        'cmbGroupBy
        '
        Me.cmbGroupBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGroupBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbGroupBy.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbGroupBy.FormattingEnabled = True
        Me.cmbGroupBy.Items.AddRange(New Object() {"None", "Size", "Color", "DesignNo", "LotNo"})
        Me.cmbGroupBy.Location = New System.Drawing.Point(134, 94)
        Me.cmbGroupBy.Name = "cmbGroupBy"
        Me.cmbGroupBy.Size = New System.Drawing.Size(111, 21)
        Me.cmbGroupBy.TabIndex = 43
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(63, 98)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 13)
        Me.Label1.TabIndex = 44
        Me.Label1.Text = "Group By"
        '
        'txtQuantity
        '
        Me.txtQuantity.BackColor = System.Drawing.SystemColors.Window
        Me.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQuantity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQuantity.Location = New System.Drawing.Point(904, 62)
        Me.txtQuantity.MaxLength = 100
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(85, 21)
        Me.txtQuantity.TabIndex = 0
        Me.txtQuantity.Tag = "0"
        Me.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'cmbQuantityCheck
        '
        Me.cmbQuantityCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbQuantityCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbQuantityCheck.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbQuantityCheck.FormattingEnabled = True
        Me.cmbQuantityCheck.Items.AddRange(New Object() {"Less Than", "Equal To", "Greater Than"})
        Me.cmbQuantityCheck.Location = New System.Drawing.Point(767, 62)
        Me.cmbQuantityCheck.Name = "cmbQuantityCheck"
        Me.cmbQuantityCheck.Size = New System.Drawing.Size(133, 21)
        Me.cmbQuantityCheck.TabIndex = 16
        '
        'grpMain
        '
        Me.grpMain.Controls.Add(Me.txtItem)
        Me.grpMain.Controls.Add(Me.txtPattern)
        Me.grpMain.Controls.Add(Me.txtStyle)
        Me.grpMain.Controls.Add(Me.txtDepartment)
        Me.grpMain.Controls.Add(Me.txtBrand)
        Me.grpMain.Controls.Add(Me.txtItemCategory)
        Me.grpMain.Controls.Add(Me.rdoItem)
        Me.grpMain.Controls.Add(Me.rdoPattern)
        Me.grpMain.Controls.Add(Me.rdoStyle)
        Me.grpMain.Controls.Add(Me.rdoDepartment)
        Me.grpMain.Controls.Add(Me.rdoBrand)
        Me.grpMain.Controls.Add(Me.rdoItemCategory)
        Me.grpMain.Location = New System.Drawing.Point(3, -4)
        Me.grpMain.Name = "grpMain"
        Me.grpMain.Size = New System.Drawing.Size(758, 90)
        Me.grpMain.TabIndex = 3
        Me.grpMain.TabStop = False
        '
        'txtItem
        '
        Me.txtItem.BackColor = System.Drawing.Color.White
        Me.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItem.Location = New System.Drawing.Point(487, 59)
        Me.txtItem.MaxLength = 100
        Me.txtItem.Name = "txtItem"
        Me.txtItem.Required = False
        Me.txtItem.ShowErrorIcon = True
        Me.txtItem.Size = New System.Drawing.Size(259, 21)
        Me.txtItem.TabIndex = 21
        Me.txtItem.TextBox = ""
        Me.txtItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtPattern
        '
        Me.txtPattern.BackColor = System.Drawing.Color.White
        Me.txtPattern.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPattern.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPattern.Location = New System.Drawing.Point(487, 36)
        Me.txtPattern.MaxLength = 100
        Me.txtPattern.Name = "txtPattern"
        Me.txtPattern.Required = False
        Me.txtPattern.ShowErrorIcon = True
        Me.txtPattern.Size = New System.Drawing.Size(259, 21)
        Me.txtPattern.TabIndex = 20
        Me.txtPattern.TextBox = ""
        Me.txtPattern.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtStyle
        '
        Me.txtStyle.BackColor = System.Drawing.Color.White
        Me.txtStyle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStyle.Location = New System.Drawing.Point(487, 13)
        Me.txtStyle.MaxLength = 100
        Me.txtStyle.Name = "txtStyle"
        Me.txtStyle.Required = False
        Me.txtStyle.ShowErrorIcon = True
        Me.txtStyle.Size = New System.Drawing.Size(259, 21)
        Me.txtStyle.TabIndex = 19
        Me.txtStyle.TextBox = ""
        Me.txtStyle.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtDepartment
        '
        Me.txtDepartment.BackColor = System.Drawing.Color.White
        Me.txtDepartment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDepartment.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDepartment.Location = New System.Drawing.Point(131, 61)
        Me.txtDepartment.MaxLength = 100
        Me.txtDepartment.Name = "txtDepartment"
        Me.txtDepartment.Required = False
        Me.txtDepartment.ShowErrorIcon = True
        Me.txtDepartment.Size = New System.Drawing.Size(259, 21)
        Me.txtDepartment.TabIndex = 18
        Me.txtDepartment.TextBox = ""
        Me.txtDepartment.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtBrand
        '
        Me.txtBrand.BackColor = System.Drawing.Color.White
        Me.txtBrand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrand.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrand.Location = New System.Drawing.Point(131, 38)
        Me.txtBrand.MaxLength = 100
        Me.txtBrand.Name = "txtBrand"
        Me.txtBrand.Required = False
        Me.txtBrand.ShowErrorIcon = True
        Me.txtBrand.Size = New System.Drawing.Size(259, 21)
        Me.txtBrand.TabIndex = 17
        Me.txtBrand.TextBox = ""
        Me.txtBrand.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtItemCategory
        '
        Me.txtItemCategory.BackColor = System.Drawing.Color.White
        Me.txtItemCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemCategory.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemCategory.Location = New System.Drawing.Point(131, 15)
        Me.txtItemCategory.MaxLength = 100
        Me.txtItemCategory.Name = "txtItemCategory"
        Me.txtItemCategory.Required = False
        Me.txtItemCategory.ShowErrorIcon = True
        Me.txtItemCategory.Size = New System.Drawing.Size(259, 21)
        Me.txtItemCategory.TabIndex = 16
        Me.txtItemCategory.TextBox = ""
        Me.txtItemCategory.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'rdoItem
        '
        Me.rdoItem.AutoSize = True
        Me.rdoItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoItem.Location = New System.Drawing.Point(426, 61)
        Me.rdoItem.Name = "rdoItem"
        Me.rdoItem.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.rdoItem.Size = New System.Drawing.Size(56, 17)
        Me.rdoItem.TabIndex = 14
        Me.rdoItem.TabStop = True
        Me.rdoItem.Text = "&Item"
        Me.rdoItem.UseVisualStyleBackColor = True
        '
        'rdoPattern
        '
        Me.rdoPattern.AutoSize = True
        Me.rdoPattern.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoPattern.Location = New System.Drawing.Point(409, 38)
        Me.rdoPattern.Name = "rdoPattern"
        Me.rdoPattern.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.rdoPattern.Size = New System.Drawing.Size(73, 17)
        Me.rdoPattern.TabIndex = 12
        Me.rdoPattern.TabStop = True
        Me.rdoPattern.Text = "&Pattern"
        Me.rdoPattern.UseVisualStyleBackColor = True
        '
        'rdoStyle
        '
        Me.rdoStyle.AutoSize = True
        Me.rdoStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoStyle.Location = New System.Drawing.Point(424, 15)
        Me.rdoStyle.Name = "rdoStyle"
        Me.rdoStyle.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.rdoStyle.Size = New System.Drawing.Size(58, 17)
        Me.rdoStyle.TabIndex = 10
        Me.rdoStyle.TabStop = True
        Me.rdoStyle.Text = "S&tyle"
        Me.rdoStyle.UseVisualStyleBackColor = True
        '
        'rdoDepartment
        '
        Me.rdoDepartment.AutoSize = True
        Me.rdoDepartment.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoDepartment.Location = New System.Drawing.Point(24, 63)
        Me.rdoDepartment.Name = "rdoDepartment"
        Me.rdoDepartment.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.rdoDepartment.Size = New System.Drawing.Size(102, 17)
        Me.rdoDepartment.TabIndex = 8
        Me.rdoDepartment.TabStop = True
        Me.rdoDepartment.Text = "&Department"
        Me.rdoDepartment.UseVisualStyleBackColor = True
        '
        'rdoBrand
        '
        Me.rdoBrand.AutoSize = True
        Me.rdoBrand.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoBrand.Location = New System.Drawing.Point(63, 40)
        Me.rdoBrand.Name = "rdoBrand"
        Me.rdoBrand.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.rdoBrand.Size = New System.Drawing.Size(63, 17)
        Me.rdoBrand.TabIndex = 6
        Me.rdoBrand.TabStop = True
        Me.rdoBrand.Text = "&Brand"
        Me.rdoBrand.UseVisualStyleBackColor = True
        '
        'rdoItemCategory
        '
        Me.rdoItemCategory.AutoSize = True
        Me.rdoItemCategory.Checked = True
        Me.rdoItemCategory.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoItemCategory.Location = New System.Drawing.Point(7, 17)
        Me.rdoItemCategory.Name = "rdoItemCategory"
        Me.rdoItemCategory.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.rdoItemCategory.Size = New System.Drawing.Size(119, 17)
        Me.rdoItemCategory.TabIndex = 4
        Me.rdoItemCategory.TabStop = True
        Me.rdoItemCategory.Text = "Item &Category"
        Me.rdoItemCategory.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(767, 44)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 42
        Me.Label3.Text = "&Quantity"
        '
        'btnShowData
        '
        Me.btnShowData.AutoSize = True
        Me.btnShowData.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowData.Location = New System.Drawing.Point(770, 88)
        Me.btnShowData.Name = "btnShowData"
        Me.btnShowData.Size = New System.Drawing.Size(220, 28)
        Me.btnShowData.TabIndex = 1
        Me.btnShowData.Text = "Sho&w Data"
        Me.btnShowData.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.dgStockData)
        Me.Panel1.Controls.Add(Me.ToolStrip1)
        Me.Panel1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel1.Location = New System.Drawing.Point(2, 174)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(995, 412)
        Me.Panel1.TabIndex = 55
        Me.Panel1.TabStop = True
        '
        'dgStockData
        '
        Me.dgStockData.AllowUserToAddRows = False
        Me.dgStockData.AllowUserToDeleteRows = False
        Me.dgStockData.AllowUserToResizeRows = False
        Me.dgStockData.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgStockData.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgStockData.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgStockData.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgStockData.ColumnHeadersHeight = 25
        Me.dgStockData.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ReportItemName, Me.ReportSizeName, Me.ReportPurchase, Me.ReportSales, Me.ReportClosing, Me.AveragePurchase, Me.AverageSell, Me.AvgCostRate})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgStockData.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgStockData.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgStockData.Location = New System.Drawing.Point(2, 28)
        Me.dgStockData.MultiSelect = False
        Me.dgStockData.Name = "dgStockData"
        Me.dgStockData.RowHeadersVisible = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White
        Me.dgStockData.RowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgStockData.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgStockData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgStockData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgStockData.Size = New System.Drawing.Size(988, 380)
        Me.dgStockData.TabIndex = 143
        Me.dgStockData.TabStop = False
        '
        'ReportItemName
        '
        Me.ReportItemName.HeaderText = "Name"
        Me.ReportItemName.Name = "ReportItemName"
        Me.ReportItemName.ReadOnly = True
        Me.ReportItemName.Width = 200
        '
        'ReportSizeName
        '
        Me.ReportSizeName.HeaderText = ""
        Me.ReportSizeName.Name = "ReportSizeName"
        Me.ReportSizeName.ReadOnly = True
        '
        'ReportPurchase
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N0"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.ReportPurchase.DefaultCellStyle = DataGridViewCellStyle2
        Me.ReportPurchase.HeaderText = "Inward"
        Me.ReportPurchase.Name = "ReportPurchase"
        Me.ReportPurchase.ReadOnly = True
        '
        'ReportSales
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N0"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.ReportSales.DefaultCellStyle = DataGridViewCellStyle3
        Me.ReportSales.HeaderText = "Outward"
        Me.ReportSales.Name = "ReportSales"
        Me.ReportSales.ReadOnly = True
        '
        'ReportClosing
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N0"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.ReportClosing.DefaultCellStyle = DataGridViewCellStyle4
        Me.ReportClosing.HeaderText = "Current Stock"
        Me.ReportClosing.Name = "ReportClosing"
        Me.ReportClosing.ReadOnly = True
        Me.ReportClosing.Width = 120
        '
        'AveragePurchase
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.AveragePurchase.DefaultCellStyle = DataGridViewCellStyle5
        Me.AveragePurchase.HeaderText = "Avg. Cost"
        Me.AveragePurchase.Name = "AveragePurchase"
        Me.AveragePurchase.ReadOnly = True
        '
        'AverageSell
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.AverageSell.DefaultCellStyle = DataGridViewCellStyle6
        Me.AverageSell.HeaderText = "Avg. Sell"
        Me.AverageSell.Name = "AverageSell"
        Me.AverageSell.ReadOnly = True
        '
        'AvgCostRate
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = Nothing
        Me.AvgCostRate.DefaultCellStyle = DataGridViewCellStyle7
        Me.AvgCostRate.HeaderText = "Cost Amount"
        Me.AvgCostRate.Name = "AvgCostRate"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton1, Me.ToolStripLabel2})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(993, 25)
        Me.ToolStrip1.TabIndex = 1
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButton1.Image = Global.GUI.My.Resources.Resources.sales
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButton1.Text = "ToolStripButton1"
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel2.ForeColor = System.Drawing.Color.Blue
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(96, 22)
        Me.ToolStripLabel2.Text = "Report Data..."
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(3, 174)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(994, 412)
        Me.pnlHelpGrid.TabIndex = 56
        Me.pnlHelpGrid.Visible = False
        '
        'SearchControl
        '
        Me.SearchControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl.dtTable = Nothing
        Me.SearchControl.HelpField = Nothing
        Me.SearchControl.LoadData = False
        Me.SearchControl.LoadDataTableData = False
        Me.SearchControl.Location = New System.Drawing.Point(2, 29)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(989, 379)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(730, 3)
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
        Me.lblHelpName.Location = New System.Drawing.Point(10, 8)
        Me.lblHelpName.Name = "lblHelpName"
        Me.lblHelpName.Size = New System.Drawing.Size(77, 13)
        Me.lblHelpName.TabIndex = 25
        Me.lblHelpName.Text = "Help Name"
        '
        'frmRepLowStockAnalysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(998, 586)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlSelection)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmRepLowStockAnalysis"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Low Stock Analysis"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.pnlSelection.ResumeLayout(False)
        Me.pnlSelection.PerformLayout()
        Me.grpMain.ResumeLayout(False)
        Me.grpMain.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgStockData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnToolPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnToolExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents pnlSelection As System.Windows.Forms.Panel
    Friend WithEvents btnShowData As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripButton1 As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents grpMain As System.Windows.Forms.GroupBox
    Friend WithEvents rdoItem As System.Windows.Forms.RadioButton
    Friend WithEvents rdoPattern As System.Windows.Forms.RadioButton
    Friend WithEvents rdoStyle As System.Windows.Forms.RadioButton
    Friend WithEvents rdoDepartment As System.Windows.Forms.RadioButton
    Friend WithEvents rdoBrand As System.Windows.Forms.RadioButton
    Friend WithEvents rdoItemCategory As System.Windows.Forms.RadioButton
    Friend WithEvents cmbQuantityCheck As System.Windows.Forms.ComboBox
    Friend WithEvents txtQuantity As System.Windows.Forms.TextBox
    Friend WithEvents dgStockData As System.Windows.Forms.DataGridView
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ClosingQty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents cmbGroupBy As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtGroupBy As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtItemCategory As platinumTextbox.platinumTextBox
    Friend WithEvents txtBrand As platinumTextbox.platinumTextBox
    Friend WithEvents txtDepartment As platinumTextbox.platinumTextBox
    Friend WithEvents txtStyle As platinumTextbox.platinumTextBox
    Friend WithEvents txtPattern As platinumTextbox.platinumTextBox
    Friend WithEvents txtItem As platinumTextbox.platinumTextBox
    Friend WithEvents txtSupplier As platinumTextbox.platinumTextBox
    Friend WithEvents ReportItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReportSizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReportPurchase As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReportSales As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReportClosing As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AveragePurchase As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AverageSell As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AvgCostRate As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
