<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStockAnalysis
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStockAnalysis))
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnToolPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnToolExit = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.pnlSelection = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.cmbReportType = New System.Windows.Forms.ComboBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.cmbGroup3 = New System.Windows.Forms.ComboBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.cmbGroup2 = New System.Windows.Forms.ComboBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.cmbGroup1 = New System.Windows.Forms.ComboBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.btnItemHelp = New System.Windows.Forms.Button
        Me.txtItem = New System.Windows.Forms.TextBox
        Me.Label12 = New System.Windows.Forms.Label
        Me.btnLotNoHelp = New System.Windows.Forms.Button
        Me.txtLotNo = New System.Windows.Forms.TextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.btnDesignNoHelp = New System.Windows.Forms.Button
        Me.txtDesignNo = New System.Windows.Forms.TextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.btnPurchaseBillNoHelp = New System.Windows.Forms.Button
        Me.txtPurchaseBillNo = New System.Windows.Forms.TextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.btnSupplierHelp = New System.Windows.Forms.Button
        Me.txtSupplier = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.btnColorHelp = New System.Windows.Forms.Button
        Me.txtColor = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.btnSizeHelp = New System.Windows.Forms.Button
        Me.txtSize = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.btnPatternHelp = New System.Windows.Forms.Button
        Me.txtPattern = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.btnStyleHelp = New System.Windows.Forms.Button
        Me.txtStyle = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnDepartmentHelp = New System.Windows.Forms.Button
        Me.txtDepartment = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.btnBrandHelp = New System.Windows.Forms.Button
        Me.txtBrand = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnItemCategoryHelp = New System.Windows.Forms.Button
        Me.txtItemCategory = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.StatusLabelInstruction = New System.Windows.Forms.ToolStripStatusLabel
        Me.picWaiting = New System.Windows.Forms.PictureBox
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchControl = New GUI.SearchControl
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.pnlSelection.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.picWaiting, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.HeaderToolBar.Size = New System.Drawing.Size(809, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 30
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
        Me.pnlSelection.Controls.Add(Me.GroupBox1)
        Me.pnlSelection.Controls.Add(Me.btnItemHelp)
        Me.pnlSelection.Controls.Add(Me.txtItem)
        Me.pnlSelection.Controls.Add(Me.Label12)
        Me.pnlSelection.Controls.Add(Me.btnLotNoHelp)
        Me.pnlSelection.Controls.Add(Me.txtLotNo)
        Me.pnlSelection.Controls.Add(Me.Label11)
        Me.pnlSelection.Controls.Add(Me.btnDesignNoHelp)
        Me.pnlSelection.Controls.Add(Me.txtDesignNo)
        Me.pnlSelection.Controls.Add(Me.Label10)
        Me.pnlSelection.Controls.Add(Me.btnPurchaseBillNoHelp)
        Me.pnlSelection.Controls.Add(Me.txtPurchaseBillNo)
        Me.pnlSelection.Controls.Add(Me.Label9)
        Me.pnlSelection.Controls.Add(Me.btnSupplierHelp)
        Me.pnlSelection.Controls.Add(Me.txtSupplier)
        Me.pnlSelection.Controls.Add(Me.Label8)
        Me.pnlSelection.Controls.Add(Me.btnColorHelp)
        Me.pnlSelection.Controls.Add(Me.txtColor)
        Me.pnlSelection.Controls.Add(Me.Label7)
        Me.pnlSelection.Controls.Add(Me.btnSizeHelp)
        Me.pnlSelection.Controls.Add(Me.txtSize)
        Me.pnlSelection.Controls.Add(Me.Label6)
        Me.pnlSelection.Controls.Add(Me.btnPatternHelp)
        Me.pnlSelection.Controls.Add(Me.txtPattern)
        Me.pnlSelection.Controls.Add(Me.Label3)
        Me.pnlSelection.Controls.Add(Me.btnStyleHelp)
        Me.pnlSelection.Controls.Add(Me.txtStyle)
        Me.pnlSelection.Controls.Add(Me.Label2)
        Me.pnlSelection.Controls.Add(Me.btnDepartmentHelp)
        Me.pnlSelection.Controls.Add(Me.txtDepartment)
        Me.pnlSelection.Controls.Add(Me.Label4)
        Me.pnlSelection.Controls.Add(Me.btnBrandHelp)
        Me.pnlSelection.Controls.Add(Me.txtBrand)
        Me.pnlSelection.Controls.Add(Me.Label1)
        Me.pnlSelection.Controls.Add(Me.btnItemCategoryHelp)
        Me.pnlSelection.Controls.Add(Me.txtItemCategory)
        Me.pnlSelection.Controls.Add(Me.Label5)
        Me.pnlSelection.Location = New System.Drawing.Point(0, 45)
        Me.pnlSelection.Name = "pnlSelection"
        Me.pnlSelection.Size = New System.Drawing.Size(809, 340)
        Me.pnlSelection.TabIndex = 0
        Me.pnlSelection.TabStop = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmbReportType)
        Me.GroupBox1.Controls.Add(Me.Label16)
        Me.GroupBox1.Controls.Add(Me.cmbGroup3)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.cmbGroup2)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.cmbGroup1)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(453, 34)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(350, 272)
        Me.GroupBox1.TabIndex = 42
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Group By"
        '
        'cmbReportType
        '
        Me.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbReportType.FormattingEnabled = True
        Me.cmbReportType.Items.AddRange(New Object() {"Detail", "Summary"})
        Me.cmbReportType.Location = New System.Drawing.Point(116, 165)
        Me.cmbReportType.Name = "cmbReportType"
        Me.cmbReportType.Size = New System.Drawing.Size(218, 21)
        Me.cmbReportType.TabIndex = 10
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(24, 169)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(86, 13)
        Me.Label16.TabIndex = 9
        Me.Label16.Text = "Report Type"
        '
        'cmbGroup3
        '
        Me.cmbGroup3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGroup3.FormattingEnabled = True
        Me.cmbGroup3.Items.AddRange(New Object() {"None", "Item Category", "Brand", "Department", "Style", "Pattern", "Size", "Color", "Design No", "Lot No", "Supplier", "Item"})
        Me.cmbGroup3.Location = New System.Drawing.Point(116, 104)
        Me.cmbGroup3.Name = "cmbGroup3"
        Me.cmbGroup3.Size = New System.Drawing.Size(216, 21)
        Me.cmbGroup3.TabIndex = 8
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(24, 108)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(58, 13)
        Me.Label15.TabIndex = 7
        Me.Label15.Text = "Group 3"
        '
        'cmbGroup2
        '
        Me.cmbGroup2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGroup2.FormattingEnabled = True
        Me.cmbGroup2.Items.AddRange(New Object() {"None", "Item Category", "Brand", "Department", "Style", "Pattern", "Size", "Color", "Design No", "Lot No", "Supplier", "Item"})
        Me.cmbGroup2.Location = New System.Drawing.Point(116, 77)
        Me.cmbGroup2.Name = "cmbGroup2"
        Me.cmbGroup2.Size = New System.Drawing.Size(216, 21)
        Me.cmbGroup2.TabIndex = 6
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(24, 81)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(58, 13)
        Me.Label14.TabIndex = 5
        Me.Label14.Text = "Group 2"
        '
        'cmbGroup1
        '
        Me.cmbGroup1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGroup1.FormattingEnabled = True
        Me.cmbGroup1.Items.AddRange(New Object() {"None", "Item Category", "Brand", "Department", "Style", "Pattern", "Size", "Color", "Design No", "Lot No", "Supplier", "Item"})
        Me.cmbGroup1.Location = New System.Drawing.Point(116, 50)
        Me.cmbGroup1.Name = "cmbGroup1"
        Me.cmbGroup1.Size = New System.Drawing.Size(216, 21)
        Me.cmbGroup1.TabIndex = 4
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(24, 54)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(58, 13)
        Me.Label13.TabIndex = 3
        Me.Label13.Text = "Group 1"
        '
        'btnItemHelp
        '
        Me.btnItemHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnItemHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemHelp.Location = New System.Drawing.Point(420, 285)
        Me.btnItemHelp.Name = "btnItemHelp"
        Me.btnItemHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnItemHelp.TabIndex = 41
        Me.btnItemHelp.UseVisualStyleBackColor = True
        '
        'txtItem
        '
        Me.txtItem.BackColor = System.Drawing.SystemColors.Window
        Me.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItem.Location = New System.Drawing.Point(145, 286)
        Me.txtItem.MaxLength = 100
        Me.txtItem.Name = "txtItem"
        Me.txtItem.ReadOnly = True
        Me.txtItem.Size = New System.Drawing.Size(275, 21)
        Me.txtItem.TabIndex = 40
        Me.txtItem.TabStop = False
        Me.txtItem.Tag = "0"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(28, 290)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(42, 13)
        Me.Label12.TabIndex = 39
        Me.Label12.Text = "Item "
        '
        'btnLotNoHelp
        '
        Me.btnLotNoHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnLotNoHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnLotNoHelp.Location = New System.Drawing.Point(420, 217)
        Me.btnLotNoHelp.Name = "btnLotNoHelp"
        Me.btnLotNoHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnLotNoHelp.TabIndex = 35
        Me.btnLotNoHelp.UseVisualStyleBackColor = True
        '
        'txtLotNo
        '
        Me.txtLotNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtLotNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLotNo.Location = New System.Drawing.Point(145, 218)
        Me.txtLotNo.MaxLength = 100
        Me.txtLotNo.Name = "txtLotNo"
        Me.txtLotNo.ReadOnly = True
        Me.txtLotNo.Size = New System.Drawing.Size(275, 21)
        Me.txtLotNo.TabIndex = 34
        Me.txtLotNo.TabStop = False
        Me.txtLotNo.Tag = "0"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(27, 222)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(48, 13)
        Me.Label11.TabIndex = 33
        Me.Label11.Text = "Lot No"
        '
        'btnDesignNoHelp
        '
        Me.btnDesignNoHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnDesignNoHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDesignNoHelp.Location = New System.Drawing.Point(420, 194)
        Me.btnDesignNoHelp.Name = "btnDesignNoHelp"
        Me.btnDesignNoHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnDesignNoHelp.TabIndex = 32
        Me.btnDesignNoHelp.UseVisualStyleBackColor = True
        '
        'txtDesignNo
        '
        Me.txtDesignNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtDesignNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDesignNo.Location = New System.Drawing.Point(145, 195)
        Me.txtDesignNo.MaxLength = 100
        Me.txtDesignNo.Name = "txtDesignNo"
        Me.txtDesignNo.ReadOnly = True
        Me.txtDesignNo.Size = New System.Drawing.Size(275, 21)
        Me.txtDesignNo.TabIndex = 31
        Me.txtDesignNo.TabStop = False
        Me.txtDesignNo.Tag = "0"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(27, 199)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(72, 13)
        Me.Label10.TabIndex = 30
        Me.Label10.Text = "Design No"
        '
        'btnPurchaseBillNoHelp
        '
        Me.btnPurchaseBillNoHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnPurchaseBillNoHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchaseBillNoHelp.Location = New System.Drawing.Point(420, 263)
        Me.btnPurchaseBillNoHelp.Name = "btnPurchaseBillNoHelp"
        Me.btnPurchaseBillNoHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnPurchaseBillNoHelp.TabIndex = 28
        Me.btnPurchaseBillNoHelp.UseVisualStyleBackColor = True
        '
        'txtPurchaseBillNo
        '
        Me.txtPurchaseBillNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtPurchaseBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseBillNo.Location = New System.Drawing.Point(145, 264)
        Me.txtPurchaseBillNo.MaxLength = 100
        Me.txtPurchaseBillNo.Name = "txtPurchaseBillNo"
        Me.txtPurchaseBillNo.ReadOnly = True
        Me.txtPurchaseBillNo.Size = New System.Drawing.Size(275, 21)
        Me.txtPurchaseBillNo.TabIndex = 29
        Me.txtPurchaseBillNo.TabStop = False
        Me.txtPurchaseBillNo.Tag = "0"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(27, 268)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(112, 13)
        Me.Label9.TabIndex = 28
        Me.Label9.Text = "Purchase Bill No"
        '
        'btnSupplierHelp
        '
        Me.btnSupplierHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSupplierHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSupplierHelp.Location = New System.Drawing.Point(420, 240)
        Me.btnSupplierHelp.Name = "btnSupplierHelp"
        Me.btnSupplierHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnSupplierHelp.TabIndex = 27
        Me.btnSupplierHelp.UseVisualStyleBackColor = True
        '
        'txtSupplier
        '
        Me.txtSupplier.BackColor = System.Drawing.SystemColors.Window
        Me.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplier.Location = New System.Drawing.Point(145, 241)
        Me.txtSupplier.MaxLength = 100
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.ReadOnly = True
        Me.txtSupplier.Size = New System.Drawing.Size(275, 21)
        Me.txtSupplier.TabIndex = 26
        Me.txtSupplier.TabStop = False
        Me.txtSupplier.Tag = "0"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(27, 245)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(61, 13)
        Me.Label8.TabIndex = 25
        Me.Label8.Text = "Supplier"
        '
        'btnColorHelp
        '
        Me.btnColorHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnColorHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnColorHelp.Location = New System.Drawing.Point(420, 171)
        Me.btnColorHelp.Name = "btnColorHelp"
        Me.btnColorHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnColorHelp.TabIndex = 21
        Me.btnColorHelp.UseVisualStyleBackColor = True
        '
        'txtColor
        '
        Me.txtColor.BackColor = System.Drawing.SystemColors.Window
        Me.txtColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtColor.Location = New System.Drawing.Point(145, 172)
        Me.txtColor.MaxLength = 100
        Me.txtColor.Name = "txtColor"
        Me.txtColor.ReadOnly = True
        Me.txtColor.Size = New System.Drawing.Size(275, 21)
        Me.txtColor.TabIndex = 20
        Me.txtColor.TabStop = False
        Me.txtColor.Tag = "0"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(28, 176)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(41, 13)
        Me.Label7.TabIndex = 19
        Me.Label7.Text = "Color"
        '
        'btnSizeHelp
        '
        Me.btnSizeHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSizeHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSizeHelp.Location = New System.Drawing.Point(420, 148)
        Me.btnSizeHelp.Name = "btnSizeHelp"
        Me.btnSizeHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnSizeHelp.TabIndex = 18
        Me.btnSizeHelp.UseVisualStyleBackColor = True
        '
        'txtSize
        '
        Me.txtSize.BackColor = System.Drawing.SystemColors.Window
        Me.txtSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSize.Location = New System.Drawing.Point(145, 149)
        Me.txtSize.MaxLength = 100
        Me.txtSize.Name = "txtSize"
        Me.txtSize.ReadOnly = True
        Me.txtSize.Size = New System.Drawing.Size(275, 21)
        Me.txtSize.TabIndex = 17
        Me.txtSize.TabStop = False
        Me.txtSize.Tag = "0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(28, 153)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(34, 13)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "Size"
        '
        'btnPatternHelp
        '
        Me.btnPatternHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnPatternHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPatternHelp.Location = New System.Drawing.Point(420, 125)
        Me.btnPatternHelp.Name = "btnPatternHelp"
        Me.btnPatternHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnPatternHelp.TabIndex = 15
        Me.btnPatternHelp.UseVisualStyleBackColor = True
        '
        'txtPattern
        '
        Me.txtPattern.BackColor = System.Drawing.SystemColors.Window
        Me.txtPattern.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPattern.Location = New System.Drawing.Point(145, 126)
        Me.txtPattern.MaxLength = 100
        Me.txtPattern.Name = "txtPattern"
        Me.txtPattern.ReadOnly = True
        Me.txtPattern.Size = New System.Drawing.Size(275, 21)
        Me.txtPattern.TabIndex = 14
        Me.txtPattern.TabStop = False
        Me.txtPattern.Tag = "0"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(28, 130)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 13)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Pattern"
        '
        'btnStyleHelp
        '
        Me.btnStyleHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnStyleHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnStyleHelp.Location = New System.Drawing.Point(420, 102)
        Me.btnStyleHelp.Name = "btnStyleHelp"
        Me.btnStyleHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnStyleHelp.TabIndex = 12
        Me.btnStyleHelp.UseVisualStyleBackColor = True
        '
        'txtStyle
        '
        Me.txtStyle.BackColor = System.Drawing.SystemColors.Window
        Me.txtStyle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStyle.Location = New System.Drawing.Point(145, 103)
        Me.txtStyle.MaxLength = 100
        Me.txtStyle.Name = "txtStyle"
        Me.txtStyle.ReadOnly = True
        Me.txtStyle.Size = New System.Drawing.Size(275, 21)
        Me.txtStyle.TabIndex = 11
        Me.txtStyle.TabStop = False
        Me.txtStyle.Tag = "0"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(28, 107)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(40, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Style"
        '
        'btnDepartmentHelp
        '
        Me.btnDepartmentHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnDepartmentHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDepartmentHelp.Location = New System.Drawing.Point(420, 79)
        Me.btnDepartmentHelp.Name = "btnDepartmentHelp"
        Me.btnDepartmentHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnDepartmentHelp.TabIndex = 9
        Me.btnDepartmentHelp.UseVisualStyleBackColor = True
        '
        'txtDepartment
        '
        Me.txtDepartment.BackColor = System.Drawing.SystemColors.Window
        Me.txtDepartment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDepartment.Location = New System.Drawing.Point(145, 80)
        Me.txtDepartment.MaxLength = 100
        Me.txtDepartment.Name = "txtDepartment"
        Me.txtDepartment.ReadOnly = True
        Me.txtDepartment.Size = New System.Drawing.Size(275, 21)
        Me.txtDepartment.TabIndex = 8
        Me.txtDepartment.TabStop = False
        Me.txtDepartment.Tag = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(28, 84)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(84, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Department"
        '
        'btnBrandHelp
        '
        Me.btnBrandHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnBrandHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBrandHelp.Location = New System.Drawing.Point(420, 56)
        Me.btnBrandHelp.Name = "btnBrandHelp"
        Me.btnBrandHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnBrandHelp.TabIndex = 6
        Me.btnBrandHelp.UseVisualStyleBackColor = True
        '
        'txtBrand
        '
        Me.txtBrand.BackColor = System.Drawing.SystemColors.Window
        Me.txtBrand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrand.Location = New System.Drawing.Point(145, 57)
        Me.txtBrand.MaxLength = 100
        Me.txtBrand.Name = "txtBrand"
        Me.txtBrand.ReadOnly = True
        Me.txtBrand.Size = New System.Drawing.Size(275, 21)
        Me.txtBrand.TabIndex = 5
        Me.txtBrand.TabStop = False
        Me.txtBrand.Tag = "0"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(28, 61)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Brand"
        '
        'btnItemCategoryHelp
        '
        Me.btnItemCategoryHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnItemCategoryHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemCategoryHelp.Location = New System.Drawing.Point(420, 33)
        Me.btnItemCategoryHelp.Name = "btnItemCategoryHelp"
        Me.btnItemCategoryHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnItemCategoryHelp.TabIndex = 3
        Me.btnItemCategoryHelp.UseVisualStyleBackColor = True
        '
        'txtItemCategory
        '
        Me.txtItemCategory.BackColor = System.Drawing.SystemColors.Window
        Me.txtItemCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemCategory.Location = New System.Drawing.Point(145, 34)
        Me.txtItemCategory.MaxLength = 100
        Me.txtItemCategory.Name = "txtItemCategory"
        Me.txtItemCategory.ReadOnly = True
        Me.txtItemCategory.Size = New System.Drawing.Size(275, 21)
        Me.txtItemCategory.TabIndex = 2
        Me.txtItemCategory.TabStop = False
        Me.txtItemCategory.Tag = "0"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(28, 38)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(101, 13)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Item Category"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.Color.Lavender
        Me.StatusStrip1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabelInstruction})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 386)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode
        Me.StatusStrip1.Size = New System.Drawing.Size(809, 22)
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.TabIndex = 51
        Me.StatusStrip1.Text = "BottomStatusStrip"
        '
        'StatusLabelInstruction
        '
        Me.StatusLabelInstruction.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusLabelInstruction.ForeColor = System.Drawing.Color.Navy
        Me.StatusLabelInstruction.Name = "StatusLabelInstruction"
        Me.StatusLabelInstruction.Size = New System.Drawing.Size(113, 17)
        Me.StatusLabelInstruction.Text = "asldkfjlasdjfkad"
        Me.StatusLabelInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'picWaiting
        '
        Me.picWaiting.BackColor = System.Drawing.Color.Transparent
        Me.picWaiting.Image = Global.GUI.My.Resources.Resources.Wait_Wheel_16X16
        Me.picWaiting.Location = New System.Drawing.Point(477, 391)
        Me.picWaiting.Name = "picWaiting"
        Me.picWaiting.Size = New System.Drawing.Size(16, 16)
        Me.picWaiting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picWaiting.TabIndex = 52
        Me.picWaiting.TabStop = False
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(0, 45)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(809, 340)
        Me.pnlHelpGrid.TabIndex = 53
        Me.pnlHelpGrid.Visible = False
        '
        'SearchControl
        '
        Me.SearchControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl.dtTable = Nothing
        Me.SearchControl.HelpField = Nothing
        Me.SearchControl.LoadData = False
        Me.SearchControl.LoadDataTableData = False
        Me.SearchControl.Location = New System.Drawing.Point(1, 26)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(807, 310)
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
        Me.btnHelpClose.Location = New System.Drawing.Point(772, 0)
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
        Me.lblHelpName.Location = New System.Drawing.Point(4, 5)
        Me.lblHelpName.Name = "lblHelpName"
        Me.lblHelpName.Size = New System.Drawing.Size(77, 13)
        Me.lblHelpName.TabIndex = 25
        Me.lblHelpName.Text = "Help Name"
        '
        'frmStockAnalysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(809, 408)
        Me.Controls.Add(Me.picWaiting)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.pnlSelection)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MinimizeBox = False
        Me.Name = "frmStockAnalysis"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Stock Analysis"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.pnlSelection.ResumeLayout(False)
        Me.pnlSelection.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.picWaiting, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnToolPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnToolExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents pnlSelection As System.Windows.Forms.Panel
    Friend WithEvents btnItemCategoryHelp As System.Windows.Forms.Button
    Friend WithEvents txtItemCategory As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabelInstruction As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents picWaiting As System.Windows.Forms.PictureBox
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents btnColorHelp As System.Windows.Forms.Button
    Friend WithEvents txtColor As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents btnSizeHelp As System.Windows.Forms.Button
    Friend WithEvents txtSize As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btnPatternHelp As System.Windows.Forms.Button
    Friend WithEvents txtPattern As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnStyleHelp As System.Windows.Forms.Button
    Friend WithEvents txtStyle As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnDepartmentHelp As System.Windows.Forms.Button
    Friend WithEvents txtDepartment As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnBrandHelp As System.Windows.Forms.Button
    Friend WithEvents txtBrand As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnSupplierHelp As System.Windows.Forms.Button
    Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents btnPurchaseBillNoHelp As System.Windows.Forms.Button
    Friend WithEvents txtPurchaseBillNo As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents btnDesignNoHelp As System.Windows.Forms.Button
    Friend WithEvents txtDesignNo As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents btnLotNoHelp As System.Windows.Forms.Button
    Friend WithEvents txtLotNo As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents btnItemHelp As System.Windows.Forms.Button
    Friend WithEvents txtItem As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbGroup3 As System.Windows.Forms.ComboBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents cmbGroup2 As System.Windows.Forms.ComboBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents cmbGroup1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents cmbReportType As System.Windows.Forms.ComboBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
End Class
