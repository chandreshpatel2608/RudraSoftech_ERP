<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStock))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnAdd = New System.Windows.Forms.ToolStripButton
        Me.btnAddSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnEdit = New System.Windows.Forms.ToolStripButton
        Me.btnEditSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnDelete = New System.Windows.Forms.ToolStripButton
        Me.btnPrintSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnPrint = New System.Windows.Forms.ToolStripButton
        Me.btnDeleteSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.btnCancelSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.tabControlDetail = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.pnlGeneralTab = New System.Windows.Forms.Panel
        Me.grpQuantityCalculator = New System.Windows.Forms.GroupBox
        Me.lblCalculatorFactor = New System.Windows.Forms.Label
        Me.Label43 = New System.Windows.Forms.Label
        Me.lblQtyPcs = New System.Windows.Forms.Label
        Me.txtCalculatorPcs = New platinumTextbox.platinumTextBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.btnCalculatorClose = New System.Windows.Forms.Button
        Me.txtCalculatorWidth = New platinumTextbox.platinumTextBox
        Me.txtCalculatorHeight = New platinumTextbox.platinumTextBox
        Me.lblParameterY = New System.Windows.Forms.Label
        Me.lblParameterX = New System.Windows.Forms.Label
        Me.GroupBox9 = New System.Windows.Forms.GroupBox
        Me.txtWholeSalesRate = New platinumTextbox.platinumTextBox
        Me.Label25 = New System.Windows.Forms.Label
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.btnClearImage = New System.Windows.Forms.Button
        Me.btnBrowseItemImage = New System.Windows.Forms.Button
        Me.picItemImage = New System.Windows.Forms.PictureBox
        Me.txtPurchaseReturnQuantity = New platinumTextbox.platinumTextBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.txtSalesReturnQuantity = New platinumTextbox.platinumTextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtProductionQuantity = New platinumTextbox.platinumTextBox
        Me.lblProduction = New System.Windows.Forms.Label
        Me.txtPcs = New platinumTextbox.platinumTextBox
        Me.lblPCs = New System.Windows.Forms.Label
        Me.btnCalculator = New System.Windows.Forms.Button
        Me.txtSalesManCommission = New platinumTextbox.platinumTextBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.txtProfitPercentage = New platinumTextbox.platinumTextBox
        Me.txtCompany = New platinumTextbox.platinumTextBox
        Me.Label20 = New System.Windows.Forms.Label
        Me.txtDiscountPercentage = New platinumTextbox.platinumTextBox
        Me.Label17 = New System.Windows.Forms.Label
        Me.txtSellRate = New platinumTextbox.platinumTextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtMRP = New platinumTextbox.platinumTextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtProfitAmount = New platinumTextbox.platinumTextBox
        Me.lblMarkUP = New System.Windows.Forms.Label
        Me.txtRemainingStock = New platinumTextbox.platinumTextBox
        Me.lblRemainingQuantity = New System.Windows.Forms.Label
        Me.txtSaleQuantity = New platinumTextbox.platinumTextBox
        Me.lblSaleQuantity = New System.Windows.Forms.Label
        Me.txtQuantity = New platinumTextbox.platinumTextBox
        Me.Label12 = New System.Windows.Forms.Label
        Me.lblCostEncryptCharacter = New System.Windows.Forms.Label
        Me.txtCostPrice = New platinumTextbox.platinumTextBox
        Me.lblCostPrice = New System.Windows.Forms.Label
        Me.txtAdditionalCharges = New platinumTextbox.platinumTextBox
        Me.lblAddCharges = New System.Windows.Forms.Label
        Me.txtPurchaseRate = New platinumTextbox.platinumTextBox
        Me.lblPurchaseRate = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.txtBarcode = New platinumTextbox.platinumTextBox
        Me.Label23 = New System.Windows.Forms.Label
        Me.txtName = New platinumTextbox.platinumTextBox
        Me.txtShortName = New platinumTextbox.platinumTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.txtLotNo = New platinumTextbox.platinumTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtDesignNo = New platinumTextbox.platinumTextBox
        Me.Label24 = New System.Windows.Forms.Label
        Me.txtSize = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtColor = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtItem = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dtpBillDate = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtReferenceNo = New platinumTextbox.platinumTextBox
        Me.Label18 = New System.Windows.Forms.Label
        Me.txtSupplier = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.TabPage4 = New System.Windows.Forms.TabPage
        Me.pnlAdditionalDetailTab = New System.Windows.Forms.Panel
        Me.GroupBox10 = New System.Windows.Forms.GroupBox
        Me.GroupBox12 = New System.Windows.Forms.GroupBox
        Me.txtMinimumReorderQuantity = New platinumTextbox.platinumTextBox
        Me.Label19 = New System.Windows.Forms.Label
        Me.txtReOrderQuantityLevel = New platinumTextbox.platinumTextBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.GroupBox11 = New System.Windows.Forms.GroupBox
        Me.txtMaximumQuantity = New platinumTextbox.platinumTextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtMinimumQuantity = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.chkAllowToSellAsFree = New System.Windows.Forms.CheckBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label28 = New System.Windows.Forms.Label
        Me.txtWeight = New platinumTextbox.platinumTextBox
        Me.Label27 = New System.Windows.Forms.Label
        Me.chkIsWeightable = New System.Windows.Forms.CheckBox
        Me.Label26 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlSeach = New System.Windows.Forms.Panel
        Me.txtSearchSupplierGroup = New platinumTextbox.platinumTextBox
        Me.txtSearchCompany = New platinumTextbox.platinumTextBox
        Me.txtSearchItem = New platinumTextbox.platinumTextBox
        Me.dgSummary = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.txtSearchColor = New platinumTextbox.platinumTextBox
        Me.txtSearchSize = New platinumTextbox.platinumTextBox
        Me.txtSearchQuantity = New platinumTextbox.platinumTextBox
        Me.txtSearchShortName = New platinumTextbox.platinumTextBox
        Me.txtSearchBarCode = New platinumTextbox.platinumTextBox
        Me.txtSearchReferenceNo = New platinumTextbox.platinumTextBox
        Me.txtSearchMRP = New platinumTextbox.platinumTextBox
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BarCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ShortName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.MRP = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UserName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReferenceNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Stocksize = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CostPrice = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TagCompanyName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.dlgOpenFile = New System.Windows.Forms.OpenFileDialog
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.SearchControl = New GUI.SearchControl
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.tabControlDetail.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.pnlGeneralTab.SuspendLayout()
        Me.grpQuantityCalculator.SuspendLayout()
        Me.GroupBox9.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.picItemImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.pnlAdditionalDetailTab.SuspendLayout()
        Me.GroupBox10.SuspendLayout()
        Me.GroupBox12.SuspendLayout()
        Me.GroupBox11.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.pnlSeach.SuspendLayout()
        CType(Me.dgSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnPrintSeperator, Me.btnPrint, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnExit, Me.lblInstruction})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(998, 44)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 57
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.AutoSize = False
        Me.btnAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), System.Drawing.Image)
        Me.btnAdd.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(55, 50)
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnAddSeparator
        '
        Me.btnAddSeparator.Name = "btnAddSeparator"
        Me.btnAddSeparator.Size = New System.Drawing.Size(6, 44)
        '
        'btnEdit
        '
        Me.btnEdit.AutoSize = False
        Me.btnEdit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(55, 50)
        Me.btnEdit.Text = "&Edit"
        Me.btnEdit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnEditSeparator
        '
        Me.btnEditSeparator.Name = "btnEditSeparator"
        Me.btnEditSeparator.Size = New System.Drawing.Size(6, 44)
        '
        'btnSave
        '
        Me.btnSave.AutoSize = False
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(55, 50)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnSaveSeparator
        '
        Me.btnSaveSeparator.Name = "btnSaveSeparator"
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 44)
        '
        'btnDelete
        '
        Me.btnDelete.AutoSize = False
        Me.btnDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = Global.GUI.My.Resources.Resources.delete
        Me.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(55, 50)
        Me.btnDelete.Text = "&Delete"
        Me.btnDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnPrintSeperator
        '
        Me.btnPrintSeperator.Name = "btnPrintSeperator"
        Me.btnPrintSeperator.Size = New System.Drawing.Size(6, 44)
        '
        'btnPrint
        '
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = Global.GUI.My.Resources.Resources.print
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(42, 41)
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnDeleteSeparator
        '
        Me.btnDeleteSeparator.Name = "btnDeleteSeparator"
        Me.btnDeleteSeparator.Size = New System.Drawing.Size(6, 44)
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.GUI.My.Resources.Resources.cancel
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(54, 41)
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnCancelSeparator
        '
        Me.btnCancelSeparator.Name = "btnCancelSeparator"
        Me.btnCancelSeparator.Size = New System.Drawing.Size(6, 44)
        '
        'btnExit
        '
        Me.btnExit.AutoSize = False
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(55, 50)
        Me.btnExit.Text = "E&xit"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'lblInstruction
        '
        Me.lblInstruction.Font = New System.Drawing.Font("Verdana", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstruction.ForeColor = System.Drawing.Color.Red
        Me.lblInstruction.Name = "lblInstruction"
        Me.lblInstruction.Size = New System.Drawing.Size(0, 41)
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(0, 46)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(998, 710)
        Me.TabControlMain.TabIndex = 0
        '
        'tabEntry
        '
        Me.tabEntry.BackColor = System.Drawing.Color.LightGray
        Me.tabEntry.Controls.Add(Me.tabControlDetail)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(990, 684)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        '
        'tabControlDetail
        '
        Me.tabControlDetail.Controls.Add(Me.TabPage1)
        Me.tabControlDetail.Controls.Add(Me.TabPage4)
        Me.tabControlDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tabControlDetail.Location = New System.Drawing.Point(2, 2)
        Me.tabControlDetail.Name = "tabControlDetail"
        Me.tabControlDetail.SelectedIndex = 0
        Me.tabControlDetail.Size = New System.Drawing.Size(983, 676)
        Me.tabControlDetail.TabIndex = 1
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.Color.LightGray
        Me.TabPage1.Controls.Add(Me.pnlGeneralTab)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(975, 650)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "General"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'pnlGeneralTab
        '
        Me.pnlGeneralTab.BackColor = System.Drawing.Color.LightGray
        Me.pnlGeneralTab.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGeneralTab.Controls.Add(Me.grpQuantityCalculator)
        Me.pnlGeneralTab.Controls.Add(Me.GroupBox9)
        Me.pnlGeneralTab.Controls.Add(Me.GroupBox3)
        Me.pnlGeneralTab.Controls.Add(Me.GroupBox2)
        Me.pnlGeneralTab.Controls.Add(Me.GroupBox1)
        Me.pnlGeneralTab.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGeneralTab.Location = New System.Drawing.Point(3, 3)
        Me.pnlGeneralTab.Name = "pnlGeneralTab"
        Me.pnlGeneralTab.Size = New System.Drawing.Size(969, 644)
        Me.pnlGeneralTab.TabIndex = 2
        '
        'grpQuantityCalculator
        '
        Me.grpQuantityCalculator.Controls.Add(Me.lblCalculatorFactor)
        Me.grpQuantityCalculator.Controls.Add(Me.Label43)
        Me.grpQuantityCalculator.Controls.Add(Me.lblQtyPcs)
        Me.grpQuantityCalculator.Controls.Add(Me.txtCalculatorPcs)
        Me.grpQuantityCalculator.Controls.Add(Me.Label44)
        Me.grpQuantityCalculator.Controls.Add(Me.btnCalculatorClose)
        Me.grpQuantityCalculator.Controls.Add(Me.txtCalculatorWidth)
        Me.grpQuantityCalculator.Controls.Add(Me.txtCalculatorHeight)
        Me.grpQuantityCalculator.Controls.Add(Me.lblParameterY)
        Me.grpQuantityCalculator.Controls.Add(Me.lblParameterX)
        Me.grpQuantityCalculator.Location = New System.Drawing.Point(740, 86)
        Me.grpQuantityCalculator.Name = "grpQuantityCalculator"
        Me.grpQuantityCalculator.Size = New System.Drawing.Size(214, 111)
        Me.grpQuantityCalculator.TabIndex = 195
        Me.grpQuantityCalculator.TabStop = False
        Me.grpQuantityCalculator.Text = "Quantity Calculator"
        Me.grpQuantityCalculator.Visible = False
        '
        'lblCalculatorFactor
        '
        Me.lblCalculatorFactor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCalculatorFactor.Location = New System.Drawing.Point(12, 78)
        Me.lblCalculatorFactor.Name = "lblCalculatorFactor"
        Me.lblCalculatorFactor.Size = New System.Drawing.Size(110, 15)
        Me.lblCalculatorFactor.TabIndex = 53
        Me.lblCalculatorFactor.Text = "Factor"
        Me.lblCalculatorFactor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label43
        '
        Me.Label43.Font = New System.Drawing.Font("Verdana", 5.0!, System.Drawing.FontStyle.Bold)
        Me.Label43.Location = New System.Drawing.Point(10, 67)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(116, 14)
        Me.Label43.TabIndex = 52
        Me.Label43.Text = "_____________________"
        Me.Label43.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblQtyPcs
        '
        Me.lblQtyPcs.AutoSize = True
        Me.lblQtyPcs.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblQtyPcs.Location = New System.Drawing.Point(132, 24)
        Me.lblQtyPcs.Name = "lblQtyPcs"
        Me.lblQtyPcs.Size = New System.Drawing.Size(29, 13)
        Me.lblQtyPcs.TabIndex = 51
        Me.lblQtyPcs.Text = "Pcs"
        Me.lblQtyPcs.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblQtyPcs.Visible = False
        '
        'txtCalculatorPcs
        '
        Me.txtCalculatorPcs.BackColor = System.Drawing.Color.White
        Me.txtCalculatorPcs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCalculatorPcs.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCalculatorPcs.Location = New System.Drawing.Point(124, 44)
        Me.txtCalculatorPcs.MaxLength = 10
        Me.txtCalculatorPcs.Name = "txtCalculatorPcs"
        Me.txtCalculatorPcs.Required = False
        Me.txtCalculatorPcs.ShowErrorIcon = False
        Me.txtCalculatorPcs.Size = New System.Drawing.Size(44, 21)
        Me.txtCalculatorPcs.TabIndex = 32
        Me.txtCalculatorPcs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCalculatorPcs.TextBox = ""
        Me.txtCalculatorPcs.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label44.Location = New System.Drawing.Point(59, 47)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(16, 14)
        Me.Label44.TabIndex = 49
        Me.Label44.Text = "X"
        Me.Label44.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnCalculatorClose
        '
        Me.btnCalculatorClose.AutoSize = True
        Me.btnCalculatorClose.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnCalculatorClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCalculatorClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculatorClose.Location = New System.Drawing.Point(169, 43)
        Me.btnCalculatorClose.Name = "btnCalculatorClose"
        Me.btnCalculatorClose.Size = New System.Drawing.Size(30, 24)
        Me.btnCalculatorClose.TabIndex = 33
        Me.btnCalculatorClose.UseVisualStyleBackColor = True
        '
        'txtCalculatorWidth
        '
        Me.txtCalculatorWidth.BackColor = System.Drawing.Color.White
        Me.txtCalculatorWidth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCalculatorWidth.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCalculatorWidth.Location = New System.Drawing.Point(78, 44)
        Me.txtCalculatorWidth.MaxLength = 10
        Me.txtCalculatorWidth.Name = "txtCalculatorWidth"
        Me.txtCalculatorWidth.Required = False
        Me.txtCalculatorWidth.ShowErrorIcon = False
        Me.txtCalculatorWidth.Size = New System.Drawing.Size(44, 21)
        Me.txtCalculatorWidth.TabIndex = 31
        Me.txtCalculatorWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCalculatorWidth.TextBox = ""
        Me.txtCalculatorWidth.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCalculatorHeight
        '
        Me.txtCalculatorHeight.BackColor = System.Drawing.Color.White
        Me.txtCalculatorHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCalculatorHeight.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCalculatorHeight.Location = New System.Drawing.Point(10, 44)
        Me.txtCalculatorHeight.MaxLength = 10
        Me.txtCalculatorHeight.Name = "txtCalculatorHeight"
        Me.txtCalculatorHeight.Required = False
        Me.txtCalculatorHeight.ShowErrorIcon = False
        Me.txtCalculatorHeight.Size = New System.Drawing.Size(44, 21)
        Me.txtCalculatorHeight.TabIndex = 30
        Me.txtCalculatorHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCalculatorHeight.TextBox = ""
        Me.txtCalculatorHeight.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblParameterY
        '
        Me.lblParameterY.AutoSize = True
        Me.lblParameterY.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblParameterY.Location = New System.Drawing.Point(90, 24)
        Me.lblParameterY.Name = "lblParameterY"
        Me.lblParameterY.Size = New System.Drawing.Size(19, 13)
        Me.lblParameterY.TabIndex = 29
        Me.lblParameterY.Text = "W"
        Me.lblParameterY.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblParameterX
        '
        Me.lblParameterX.AutoSize = True
        Me.lblParameterX.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblParameterX.Location = New System.Drawing.Point(24, 24)
        Me.lblParameterX.Name = "lblParameterX"
        Me.lblParameterX.Size = New System.Drawing.Size(16, 13)
        Me.lblParameterX.TabIndex = 28
        Me.lblParameterX.Text = "H"
        Me.lblParameterX.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.txtWholeSalesRate)
        Me.GroupBox9.Controls.Add(Me.Label25)
        Me.GroupBox9.Controls.Add(Me.GroupBox5)
        Me.GroupBox9.Controls.Add(Me.txtPurchaseReturnQuantity)
        Me.GroupBox9.Controls.Add(Me.Label22)
        Me.GroupBox9.Controls.Add(Me.txtSalesReturnQuantity)
        Me.GroupBox9.Controls.Add(Me.Label9)
        Me.GroupBox9.Controls.Add(Me.txtProductionQuantity)
        Me.GroupBox9.Controls.Add(Me.lblProduction)
        Me.GroupBox9.Controls.Add(Me.txtPcs)
        Me.GroupBox9.Controls.Add(Me.lblPCs)
        Me.GroupBox9.Controls.Add(Me.btnCalculator)
        Me.GroupBox9.Controls.Add(Me.txtSalesManCommission)
        Me.GroupBox9.Controls.Add(Me.Label21)
        Me.GroupBox9.Controls.Add(Me.txtProfitPercentage)
        Me.GroupBox9.Controls.Add(Me.txtCompany)
        Me.GroupBox9.Controls.Add(Me.Label20)
        Me.GroupBox9.Controls.Add(Me.txtDiscountPercentage)
        Me.GroupBox9.Controls.Add(Me.Label17)
        Me.GroupBox9.Controls.Add(Me.txtSellRate)
        Me.GroupBox9.Controls.Add(Me.Label14)
        Me.GroupBox9.Controls.Add(Me.txtMRP)
        Me.GroupBox9.Controls.Add(Me.Label11)
        Me.GroupBox9.Controls.Add(Me.txtProfitAmount)
        Me.GroupBox9.Controls.Add(Me.lblMarkUP)
        Me.GroupBox9.Controls.Add(Me.txtRemainingStock)
        Me.GroupBox9.Controls.Add(Me.lblRemainingQuantity)
        Me.GroupBox9.Controls.Add(Me.txtSaleQuantity)
        Me.GroupBox9.Controls.Add(Me.lblSaleQuantity)
        Me.GroupBox9.Controls.Add(Me.txtQuantity)
        Me.GroupBox9.Controls.Add(Me.Label12)
        Me.GroupBox9.Controls.Add(Me.lblCostEncryptCharacter)
        Me.GroupBox9.Controls.Add(Me.txtCostPrice)
        Me.GroupBox9.Controls.Add(Me.lblCostPrice)
        Me.GroupBox9.Controls.Add(Me.txtAdditionalCharges)
        Me.GroupBox9.Controls.Add(Me.lblAddCharges)
        Me.GroupBox9.Controls.Add(Me.txtPurchaseRate)
        Me.GroupBox9.Controls.Add(Me.lblPurchaseRate)
        Me.GroupBox9.Location = New System.Drawing.Point(505, 5)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(457, 602)
        Me.GroupBox9.TabIndex = 30
        Me.GroupBox9.TabStop = False
        Me.GroupBox9.Text = "Price && Stock Detail"
        '
        'txtWholeSalesRate
        '
        Me.txtWholeSalesRate.BackColor = System.Drawing.Color.White
        Me.txtWholeSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSalesRate.Location = New System.Drawing.Point(122, 206)
        Me.txtWholeSalesRate.MaxLength = 15
        Me.txtWholeSalesRate.Name = "txtWholeSalesRate"
        Me.txtWholeSalesRate.Required = False
        Me.txtWholeSalesRate.ShowErrorIcon = True
        Me.txtWholeSalesRate.Size = New System.Drawing.Size(100, 21)
        Me.txtWholeSalesRate.TabIndex = 46
        Me.txtWholeSalesRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtWholeSalesRate.TextBox = ""
        Me.txtWholeSalesRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(12, 209)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(106, 14)
        Me.Label25.TabIndex = 47
        Me.Label25.Text = "Wholesale Rate"
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.btnClearImage)
        Me.GroupBox5.Controls.Add(Me.btnBrowseItemImage)
        Me.GroupBox5.Controls.Add(Me.picItemImage)
        Me.GroupBox5.Location = New System.Drawing.Point(11, 240)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(214, 116)
        Me.GroupBox5.TabIndex = 45
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Item Image"
        '
        'btnClearImage
        '
        Me.btnClearImage.AutoSize = True
        Me.btnClearImage.BackgroundImage = Global.GUI.My.Resources.Resources._exit
        Me.btnClearImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnClearImage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClearImage.Location = New System.Drawing.Point(179, 86)
        Me.btnClearImage.Name = "btnClearImage"
        Me.btnClearImage.Size = New System.Drawing.Size(30, 24)
        Me.btnClearImage.TabIndex = 31
        Me.btnClearImage.TabStop = False
        Me.btnClearImage.UseVisualStyleBackColor = True
        '
        'btnBrowseItemImage
        '
        Me.btnBrowseItemImage.AutoSize = True
        Me.btnBrowseItemImage.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnBrowseItemImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBrowseItemImage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowseItemImage.Location = New System.Drawing.Point(179, 20)
        Me.btnBrowseItemImage.Name = "btnBrowseItemImage"
        Me.btnBrowseItemImage.Size = New System.Drawing.Size(30, 24)
        Me.btnBrowseItemImage.TabIndex = 30
        Me.btnBrowseItemImage.UseVisualStyleBackColor = True
        '
        'picItemImage
        '
        Me.picItemImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.picItemImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.picItemImage.Location = New System.Drawing.Point(6, 18)
        Me.picItemImage.Name = "picItemImage"
        Me.picItemImage.Size = New System.Drawing.Size(167, 91)
        Me.picItemImage.TabIndex = 35
        Me.picItemImage.TabStop = False
        '
        'txtPurchaseReturnQuantity
        '
        Me.txtPurchaseReturnQuantity.BackColor = System.Drawing.Color.White
        Me.txtPurchaseReturnQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseReturnQuantity.Enabled = False
        Me.txtPurchaseReturnQuantity.Location = New System.Drawing.Point(344, 254)
        Me.txtPurchaseReturnQuantity.MaxLength = 15
        Me.txtPurchaseReturnQuantity.Name = "txtPurchaseReturnQuantity"
        Me.txtPurchaseReturnQuantity.ReadOnly = True
        Me.txtPurchaseReturnQuantity.Required = False
        Me.txtPurchaseReturnQuantity.ShowErrorIcon = True
        Me.txtPurchaseReturnQuantity.Size = New System.Drawing.Size(105, 21)
        Me.txtPurchaseReturnQuantity.TabIndex = 44
        Me.txtPurchaseReturnQuantity.TabStop = False
        Me.txtPurchaseReturnQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPurchaseReturnQuantity.TextBox = ""
        Me.txtPurchaseReturnQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(231, 260)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(111, 14)
        Me.Label22.TabIndex = 43
        Me.Label22.Text = "Purchase Return"
        '
        'txtSalesReturnQuantity
        '
        Me.txtSalesReturnQuantity.BackColor = System.Drawing.Color.White
        Me.txtSalesReturnQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesReturnQuantity.Enabled = False
        Me.txtSalesReturnQuantity.Location = New System.Drawing.Point(344, 228)
        Me.txtSalesReturnQuantity.MaxLength = 15
        Me.txtSalesReturnQuantity.Name = "txtSalesReturnQuantity"
        Me.txtSalesReturnQuantity.ReadOnly = True
        Me.txtSalesReturnQuantity.Required = False
        Me.txtSalesReturnQuantity.ShowErrorIcon = True
        Me.txtSalesReturnQuantity.Size = New System.Drawing.Size(105, 21)
        Me.txtSalesReturnQuantity.TabIndex = 42
        Me.txtSalesReturnQuantity.TabStop = False
        Me.txtSalesReturnQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSalesReturnQuantity.TextBox = ""
        Me.txtSalesReturnQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(231, 233)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(87, 14)
        Me.Label9.TabIndex = 41
        Me.Label9.Text = "Sales Return"
        '
        'txtProductionQuantity
        '
        Me.txtProductionQuantity.BackColor = System.Drawing.Color.White
        Me.txtProductionQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProductionQuantity.Enabled = False
        Me.txtProductionQuantity.Location = New System.Drawing.Point(344, 280)
        Me.txtProductionQuantity.MaxLength = 15
        Me.txtProductionQuantity.Name = "txtProductionQuantity"
        Me.txtProductionQuantity.ReadOnly = True
        Me.txtProductionQuantity.Required = False
        Me.txtProductionQuantity.ShowErrorIcon = True
        Me.txtProductionQuantity.Size = New System.Drawing.Size(105, 21)
        Me.txtProductionQuantity.TabIndex = 40
        Me.txtProductionQuantity.TabStop = False
        Me.txtProductionQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtProductionQuantity.TextBox = ""
        Me.txtProductionQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblProduction
        '
        Me.lblProduction.AutoSize = True
        Me.lblProduction.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProduction.Location = New System.Drawing.Point(231, 284)
        Me.lblProduction.Name = "lblProduction"
        Me.lblProduction.Size = New System.Drawing.Size(74, 14)
        Me.lblProduction.TabIndex = 39
        Me.lblProduction.Text = "Production"
        '
        'txtPcs
        '
        Me.txtPcs.BackColor = System.Drawing.Color.White
        Me.txtPcs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPcs.Location = New System.Drawing.Point(344, 81)
        Me.txtPcs.MaxLength = 15
        Me.txtPcs.Name = "txtPcs"
        Me.txtPcs.Required = False
        Me.txtPcs.ShowErrorIcon = True
        Me.txtPcs.Size = New System.Drawing.Size(74, 21)
        Me.txtPcs.TabIndex = 20
        Me.txtPcs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPcs.TextBox = ""
        Me.txtPcs.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblPCs
        '
        Me.lblPCs.AutoSize = True
        Me.lblPCs.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPCs.Location = New System.Drawing.Point(231, 84)
        Me.lblPCs.Name = "lblPCs"
        Me.lblPCs.Size = New System.Drawing.Size(28, 14)
        Me.lblPCs.TabIndex = 38
        Me.lblPCs.Text = "Pcs"
        '
        'btnCalculator
        '
        Me.btnCalculator.AutoSize = True
        Me.btnCalculator.BackgroundImage = Global.GUI.My.Resources.Resources.Calculator
        Me.btnCalculator.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCalculator.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculator.Location = New System.Drawing.Point(419, 57)
        Me.btnCalculator.Name = "btnCalculator"
        Me.btnCalculator.Size = New System.Drawing.Size(30, 22)
        Me.btnCalculator.TabIndex = 37
        Me.btnCalculator.TabStop = False
        Me.btnCalculator.UseVisualStyleBackColor = True
        '
        'txtSalesManCommission
        '
        Me.txtSalesManCommission.BackColor = System.Drawing.Color.White
        Me.txtSalesManCommission.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesManCommission.Location = New System.Drawing.Point(344, 152)
        Me.txtSalesManCommission.MaxLength = 15
        Me.txtSalesManCommission.Name = "txtSalesManCommission"
        Me.txtSalesManCommission.Required = False
        Me.txtSalesManCommission.ShowErrorIcon = True
        Me.txtSalesManCommission.Size = New System.Drawing.Size(105, 21)
        Me.txtSalesManCommission.TabIndex = 25
        Me.txtSalesManCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSalesManCommission.TextBox = ""
        Me.txtSalesManCommission.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(231, 155)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(82, 14)
        Me.Label21.TabIndex = 36
        Me.Label21.Text = "Commission"
        '
        'txtProfitPercentage
        '
        Me.txtProfitPercentage.BackColor = System.Drawing.Color.White
        Me.txtProfitPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProfitPercentage.Location = New System.Drawing.Point(122, 130)
        Me.txtProfitPercentage.MaxLength = 15
        Me.txtProfitPercentage.Name = "txtProfitPercentage"
        Me.txtProfitPercentage.Required = False
        Me.txtProfitPercentage.ShowErrorIcon = True
        Me.txtProfitPercentage.Size = New System.Drawing.Size(37, 21)
        Me.txtProfitPercentage.TabIndex = 21
        Me.txtProfitPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtProfitPercentage.TextBox = ""
        Me.txtProfitPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCompany
        '
        Me.txtCompany.BackColor = System.Drawing.Color.White
        Me.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCompany.Location = New System.Drawing.Point(122, 20)
        Me.txtCompany.MaxLength = 50
        Me.txtCompany.Name = "txtCompany"
        Me.txtCompany.Required = False
        Me.txtCompany.ShowErrorIcon = True
        Me.txtCompany.Size = New System.Drawing.Size(325, 21)
        Me.txtCompany.TabIndex = 33
        Me.txtCompany.TextBox = ""
        Me.txtCompany.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(12, 23)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(66, 14)
        Me.Label20.TabIndex = 32
        Me.Label20.Text = "Company"
        '
        'txtDiscountPercentage
        '
        Me.txtDiscountPercentage.BackColor = System.Drawing.Color.White
        Me.txtDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountPercentage.Location = New System.Drawing.Point(344, 105)
        Me.txtDiscountPercentage.MaxLength = 15
        Me.txtDiscountPercentage.Name = "txtDiscountPercentage"
        Me.txtDiscountPercentage.Required = False
        Me.txtDiscountPercentage.ShowErrorIcon = True
        Me.txtDiscountPercentage.Size = New System.Drawing.Size(105, 21)
        Me.txtDiscountPercentage.TabIndex = 26
        Me.txtDiscountPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountPercentage.TextBox = ""
        Me.txtDiscountPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(231, 108)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(88, 14)
        Me.Label17.TabIndex = 30
        Me.Label17.Text = "Discount (%)"
        '
        'txtSellRate
        '
        Me.txtSellRate.BackColor = System.Drawing.Color.White
        Me.txtSellRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSellRate.Location = New System.Drawing.Point(122, 180)
        Me.txtSellRate.MaxLength = 15
        Me.txtSellRate.Name = "txtSellRate"
        Me.txtSellRate.Required = False
        Me.txtSellRate.ShowErrorIcon = True
        Me.txtSellRate.Size = New System.Drawing.Size(100, 21)
        Me.txtSellRate.TabIndex = 24
        Me.txtSellRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSellRate.TextBox = ""
        Me.txtSellRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(12, 183)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(75, 14)
        Me.Label14.TabIndex = 28
        Me.Label14.Text = "Retail Rate"
        '
        'txtMRP
        '
        Me.txtMRP.BackColor = System.Drawing.Color.White
        Me.txtMRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMRP.Location = New System.Drawing.Point(122, 155)
        Me.txtMRP.MaxLength = 15
        Me.txtMRP.Name = "txtMRP"
        Me.txtMRP.Required = False
        Me.txtMRP.ShowErrorIcon = True
        Me.txtMRP.Size = New System.Drawing.Size(100, 21)
        Me.txtMRP.TabIndex = 23
        Me.txtMRP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtMRP.TextBox = ""
        Me.txtMRP.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(12, 160)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(41, 14)
        Me.Label11.TabIndex = 26
        Me.Label11.Text = "M.R.P"
        '
        'txtProfitAmount
        '
        Me.txtProfitAmount.BackColor = System.Drawing.Color.White
        Me.txtProfitAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProfitAmount.Location = New System.Drawing.Point(160, 130)
        Me.txtProfitAmount.MaxLength = 15
        Me.txtProfitAmount.Name = "txtProfitAmount"
        Me.txtProfitAmount.Required = False
        Me.txtProfitAmount.ShowErrorIcon = True
        Me.txtProfitAmount.Size = New System.Drawing.Size(62, 21)
        Me.txtProfitAmount.TabIndex = 22
        Me.txtProfitAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtProfitAmount.TextBox = ""
        Me.txtProfitAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblMarkUP
        '
        Me.lblMarkUP.AutoSize = True
        Me.lblMarkUP.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMarkUP.Location = New System.Drawing.Point(12, 133)
        Me.lblMarkUP.Name = "lblMarkUP"
        Me.lblMarkUP.Size = New System.Drawing.Size(57, 14)
        Me.lblMarkUP.TabIndex = 24
        Me.lblMarkUP.Text = "Profit %"
        '
        'txtRemainingStock
        '
        Me.txtRemainingStock.BackColor = System.Drawing.Color.White
        Me.txtRemainingStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemainingStock.Enabled = False
        Me.txtRemainingStock.Location = New System.Drawing.Point(344, 330)
        Me.txtRemainingStock.MaxLength = 15
        Me.txtRemainingStock.Name = "txtRemainingStock"
        Me.txtRemainingStock.ReadOnly = True
        Me.txtRemainingStock.Required = False
        Me.txtRemainingStock.ShowErrorIcon = True
        Me.txtRemainingStock.Size = New System.Drawing.Size(105, 21)
        Me.txtRemainingStock.TabIndex = 23
        Me.txtRemainingStock.TabStop = False
        Me.txtRemainingStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRemainingStock.TextBox = ""
        Me.txtRemainingStock.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblRemainingQuantity
        '
        Me.lblRemainingQuantity.AutoSize = True
        Me.lblRemainingQuantity.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemainingQuantity.Location = New System.Drawing.Point(231, 333)
        Me.lblRemainingQuantity.Name = "lblRemainingQuantity"
        Me.lblRemainingQuantity.Size = New System.Drawing.Size(72, 14)
        Me.lblRemainingQuantity.TabIndex = 22
        Me.lblRemainingQuantity.Text = "Remaining"
        '
        'txtSaleQuantity
        '
        Me.txtSaleQuantity.BackColor = System.Drawing.Color.White
        Me.txtSaleQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSaleQuantity.Enabled = False
        Me.txtSaleQuantity.Location = New System.Drawing.Point(344, 202)
        Me.txtSaleQuantity.MaxLength = 15
        Me.txtSaleQuantity.Name = "txtSaleQuantity"
        Me.txtSaleQuantity.ReadOnly = True
        Me.txtSaleQuantity.Required = False
        Me.txtSaleQuantity.ShowErrorIcon = True
        Me.txtSaleQuantity.Size = New System.Drawing.Size(105, 21)
        Me.txtSaleQuantity.TabIndex = 21
        Me.txtSaleQuantity.TabStop = False
        Me.txtSaleQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSaleQuantity.TextBox = ""
        Me.txtSaleQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblSaleQuantity
        '
        Me.lblSaleQuantity.AutoSize = True
        Me.lblSaleQuantity.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSaleQuantity.Location = New System.Drawing.Point(231, 205)
        Me.lblSaleQuantity.Name = "lblSaleQuantity"
        Me.lblSaleQuantity.Size = New System.Drawing.Size(41, 14)
        Me.lblSaleQuantity.TabIndex = 20
        Me.lblSaleQuantity.Text = "Sales"
        '
        'txtQuantity
        '
        Me.txtQuantity.BackColor = System.Drawing.Color.White
        Me.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQuantity.Location = New System.Drawing.Point(344, 57)
        Me.txtQuantity.MaxLength = 15
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Required = False
        Me.txtQuantity.ShowErrorIcon = True
        Me.txtQuantity.Size = New System.Drawing.Size(74, 21)
        Me.txtQuantity.TabIndex = 19
        Me.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtQuantity.TextBox = ""
        Me.txtQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(231, 60)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(61, 14)
        Me.Label12.TabIndex = 18
        Me.Label12.Text = "Quantity"
        '
        'lblCostEncryptCharacter
        '
        Me.lblCostEncryptCharacter.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblCostEncryptCharacter.ForeColor = System.Drawing.Color.Red
        Me.lblCostEncryptCharacter.Location = New System.Drawing.Point(83, 108)
        Me.lblCostEncryptCharacter.Name = "lblCostEncryptCharacter"
        Me.lblCostEncryptCharacter.Size = New System.Drawing.Size(37, 14)
        Me.lblCostEncryptCharacter.TabIndex = 17
        '
        'txtCostPrice
        '
        Me.txtCostPrice.BackColor = System.Drawing.Color.White
        Me.txtCostPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCostPrice.Location = New System.Drawing.Point(122, 105)
        Me.txtCostPrice.MaxLength = 15
        Me.txtCostPrice.Name = "txtCostPrice"
        Me.txtCostPrice.Required = False
        Me.txtCostPrice.ShowErrorIcon = True
        Me.txtCostPrice.Size = New System.Drawing.Size(100, 21)
        Me.txtCostPrice.TabIndex = 11
        Me.txtCostPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCostPrice.TextBox = ""
        Me.txtCostPrice.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblCostPrice
        '
        Me.lblCostPrice.AutoSize = True
        Me.lblCostPrice.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostPrice.Location = New System.Drawing.Point(12, 108)
        Me.lblCostPrice.Name = "lblCostPrice"
        Me.lblCostPrice.Size = New System.Drawing.Size(70, 14)
        Me.lblCostPrice.TabIndex = 10
        Me.lblCostPrice.Text = "Cost Price"
        '
        'txtAdditionalCharges
        '
        Me.txtAdditionalCharges.BackColor = System.Drawing.Color.White
        Me.txtAdditionalCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdditionalCharges.Location = New System.Drawing.Point(122, 81)
        Me.txtAdditionalCharges.MaxLength = 15
        Me.txtAdditionalCharges.Name = "txtAdditionalCharges"
        Me.txtAdditionalCharges.Required = False
        Me.txtAdditionalCharges.ShowErrorIcon = True
        Me.txtAdditionalCharges.Size = New System.Drawing.Size(100, 21)
        Me.txtAdditionalCharges.TabIndex = 9
        Me.txtAdditionalCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAdditionalCharges.TextBox = ""
        Me.txtAdditionalCharges.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblAddCharges
        '
        Me.lblAddCharges.AutoSize = True
        Me.lblAddCharges.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddCharges.Location = New System.Drawing.Point(12, 84)
        Me.lblAddCharges.Name = "lblAddCharges"
        Me.lblAddCharges.Size = New System.Drawing.Size(92, 14)
        Me.lblAddCharges.TabIndex = 8
        Me.lblAddCharges.Text = "Add. Charges"
        '
        'txtPurchaseRate
        '
        Me.txtPurchaseRate.BackColor = System.Drawing.Color.White
        Me.txtPurchaseRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseRate.Location = New System.Drawing.Point(122, 57)
        Me.txtPurchaseRate.MaxLength = 15
        Me.txtPurchaseRate.Name = "txtPurchaseRate"
        Me.txtPurchaseRate.Required = False
        Me.txtPurchaseRate.ShowErrorIcon = True
        Me.txtPurchaseRate.Size = New System.Drawing.Size(100, 21)
        Me.txtPurchaseRate.TabIndex = 7
        Me.txtPurchaseRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPurchaseRate.TextBox = ""
        Me.txtPurchaseRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblPurchaseRate
        '
        Me.lblPurchaseRate.AutoSize = True
        Me.lblPurchaseRate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPurchaseRate.Location = New System.Drawing.Point(12, 60)
        Me.lblPurchaseRate.Name = "lblPurchaseRate"
        Me.lblPurchaseRate.Size = New System.Drawing.Size(98, 14)
        Me.lblPurchaseRate.TabIndex = 6
        Me.lblPurchaseRate.Text = "Purchase Rate"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtBarcode)
        Me.GroupBox3.Controls.Add(Me.Label23)
        Me.GroupBox3.Controls.Add(Me.txtName)
        Me.GroupBox3.Controls.Add(Me.txtShortName)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Location = New System.Drawing.Point(5, 248)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(495, 359)
        Me.GroupBox3.TabIndex = 24
        Me.GroupBox3.TabStop = False
        '
        'txtBarcode
        '
        Me.txtBarcode.BackColor = System.Drawing.Color.White
        Me.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarcode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBarcode.Location = New System.Drawing.Point(128, 86)
        Me.txtBarcode.MaxLength = 25
        Me.txtBarcode.Name = "txtBarcode"
        Me.txtBarcode.Required = False
        Me.txtBarcode.ShowErrorIcon = True
        Me.txtBarcode.Size = New System.Drawing.Size(190, 21)
        Me.txtBarcode.TabIndex = 30
        Me.txtBarcode.TextBox = ""
        Me.txtBarcode.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(9, 89)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(58, 14)
        Me.Label23.TabIndex = 29
        Me.Label23.Text = "Barcode"
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.Color.White
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtName.Location = New System.Drawing.Point(128, 59)
        Me.txtName.MaxLength = 100
        Me.txtName.Name = "txtName"
        Me.txtName.Required = False
        Me.txtName.ShowErrorIcon = True
        Me.txtName.Size = New System.Drawing.Size(354, 21)
        Me.txtName.TabIndex = 28
        Me.txtName.TextBox = ""
        Me.txtName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtShortName
        '
        Me.txtShortName.BackColor = System.Drawing.Color.White
        Me.txtShortName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtShortName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtShortName.Location = New System.Drawing.Point(128, 33)
        Me.txtShortName.MaxLength = 15
        Me.txtShortName.Name = "txtShortName"
        Me.txtShortName.Required = False
        Me.txtShortName.ShowErrorIcon = True
        Me.txtShortName.Size = New System.Drawing.Size(190, 21)
        Me.txtShortName.TabIndex = 26
        Me.txtShortName.TextBox = ""
        Me.txtShortName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(9, 62)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(43, 14)
        Me.Label7.TabIndex = 27
        Me.Label7.Text = "Name"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(9, 36)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(81, 14)
        Me.Label4.TabIndex = 25
        Me.Label4.Text = "Short Name"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtLotNo)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.txtDesignNo)
        Me.GroupBox2.Controls.Add(Me.Label24)
        Me.GroupBox2.Controls.Add(Me.txtSize)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.txtColor)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtItem)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Location = New System.Drawing.Point(5, 84)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(495, 158)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = False
        '
        'txtLotNo
        '
        Me.txtLotNo.BackColor = System.Drawing.Color.White
        Me.txtLotNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLotNo.Location = New System.Drawing.Point(128, 119)
        Me.txtLotNo.MaxLength = 50
        Me.txtLotNo.Name = "txtLotNo"
        Me.txtLotNo.Required = False
        Me.txtLotNo.ShowErrorIcon = True
        Me.txtLotNo.Size = New System.Drawing.Size(354, 21)
        Me.txtLotNo.TabIndex = 28
        Me.txtLotNo.TextBox = ""
        Me.txtLotNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(9, 122)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 14)
        Me.Label6.TabIndex = 26
        Me.Label6.Text = "Lot No"
        '
        'txtDesignNo
        '
        Me.txtDesignNo.BackColor = System.Drawing.Color.White
        Me.txtDesignNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDesignNo.Location = New System.Drawing.Point(128, 93)
        Me.txtDesignNo.MaxLength = 50
        Me.txtDesignNo.Name = "txtDesignNo"
        Me.txtDesignNo.Required = False
        Me.txtDesignNo.ShowErrorIcon = True
        Me.txtDesignNo.Size = New System.Drawing.Size(354, 21)
        Me.txtDesignNo.TabIndex = 25
        Me.txtDesignNo.TextBox = ""
        Me.txtDesignNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(9, 96)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(71, 14)
        Me.Label24.TabIndex = 24
        Me.Label24.Text = "Design No"
        '
        'txtSize
        '
        Me.txtSize.BackColor = System.Drawing.Color.White
        Me.txtSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSize.Location = New System.Drawing.Point(128, 68)
        Me.txtSize.MaxLength = 50
        Me.txtSize.Name = "txtSize"
        Me.txtSize.Required = False
        Me.txtSize.ShowErrorIcon = True
        Me.txtSize.Size = New System.Drawing.Size(354, 21)
        Me.txtSize.TabIndex = 22
        Me.txtSize.TextBox = ""
        Me.txtSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(9, 71)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 14)
        Me.Label2.TabIndex = 21
        Me.Label2.Text = "Size"
        '
        'txtColor
        '
        Me.txtColor.BackColor = System.Drawing.Color.White
        Me.txtColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtColor.Location = New System.Drawing.Point(128, 43)
        Me.txtColor.MaxLength = 50
        Me.txtColor.Name = "txtColor"
        Me.txtColor.Required = False
        Me.txtColor.ShowErrorIcon = True
        Me.txtColor.Size = New System.Drawing.Size(354, 21)
        Me.txtColor.TabIndex = 19
        Me.txtColor.TextBox = ""
        Me.txtColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(9, 46)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(40, 14)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "Color"
        '
        'txtItem
        '
        Me.txtItem.BackColor = System.Drawing.Color.White
        Me.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItem.Location = New System.Drawing.Point(128, 18)
        Me.txtItem.MaxLength = 50
        Me.txtItem.Name = "txtItem"
        Me.txtItem.Required = False
        Me.txtItem.ShowErrorIcon = True
        Me.txtItem.Size = New System.Drawing.Size(354, 21)
        Me.txtItem.TabIndex = 16
        Me.txtItem.TextBox = ""
        Me.txtItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(9, 21)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(76, 14)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Item Name"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtpBillDate)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtReferenceNo)
        Me.GroupBox1.Controls.Add(Me.Label18)
        Me.GroupBox1.Controls.Add(Me.txtSupplier)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(494, 79)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        '
        'dtpBillDate
        '
        Me.dtpBillDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpBillDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBillDate.Location = New System.Drawing.Point(348, 46)
        Me.dtpBillDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpBillDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.Size = New System.Drawing.Size(133, 21)
        Me.dtpBillDate.TabIndex = 14
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(305, 49)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 14)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Date"
        '
        'txtReferenceNo
        '
        Me.txtReferenceNo.BackColor = System.Drawing.Color.White
        Me.txtReferenceNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReferenceNo.Location = New System.Drawing.Point(127, 46)
        Me.txtReferenceNo.MaxLength = 50
        Me.txtReferenceNo.Name = "txtReferenceNo"
        Me.txtReferenceNo.Required = False
        Me.txtReferenceNo.ShowErrorIcon = True
        Me.txtReferenceNo.Size = New System.Drawing.Size(155, 21)
        Me.txtReferenceNo.TabIndex = 11
        Me.txtReferenceNo.TextBox = ""
        Me.txtReferenceNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(9, 49)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(111, 14)
        Me.Label18.TabIndex = 10
        Me.Label18.Text = "Ref. No / ECN No"
        '
        'txtSupplier
        '
        Me.txtSupplier.BackColor = System.Drawing.Color.White
        Me.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplier.Location = New System.Drawing.Point(127, 20)
        Me.txtSupplier.MaxLength = 50
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Required = False
        Me.txtSupplier.ShowErrorIcon = True
        Me.txtSupplier.Size = New System.Drawing.Size(354, 21)
        Me.txtSupplier.TabIndex = 8
        Me.txtSupplier.TextBox = ""
        Me.txtSupplier.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(9, 23)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 14)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Supplier"
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.pnlAdditionalDetailTab)
        Me.TabPage4.Location = New System.Drawing.Point(4, 22)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Size = New System.Drawing.Size(975, 650)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Additional Detail"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'pnlAdditionalDetailTab
        '
        Me.pnlAdditionalDetailTab.BackColor = System.Drawing.Color.LightGray
        Me.pnlAdditionalDetailTab.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdditionalDetailTab.Controls.Add(Me.GroupBox10)
        Me.pnlAdditionalDetailTab.Location = New System.Drawing.Point(4, 3)
        Me.pnlAdditionalDetailTab.Name = "pnlAdditionalDetailTab"
        Me.pnlAdditionalDetailTab.Size = New System.Drawing.Size(949, 372)
        Me.pnlAdditionalDetailTab.TabIndex = 4
        '
        'GroupBox10
        '
        Me.GroupBox10.Controls.Add(Me.GroupBox12)
        Me.GroupBox10.Controls.Add(Me.GroupBox11)
        Me.GroupBox10.Controls.Add(Me.chkAllowToSellAsFree)
        Me.GroupBox10.Controls.Add(Me.Label10)
        Me.GroupBox10.Controls.Add(Me.Label28)
        Me.GroupBox10.Controls.Add(Me.txtWeight)
        Me.GroupBox10.Controls.Add(Me.Label27)
        Me.GroupBox10.Controls.Add(Me.chkIsWeightable)
        Me.GroupBox10.Controls.Add(Me.Label26)
        Me.GroupBox10.Location = New System.Drawing.Point(5, 5)
        Me.GroupBox10.Name = "GroupBox10"
        Me.GroupBox10.Size = New System.Drawing.Size(936, 360)
        Me.GroupBox10.TabIndex = 3
        Me.GroupBox10.TabStop = False
        '
        'GroupBox12
        '
        Me.GroupBox12.Controls.Add(Me.txtMinimumReorderQuantity)
        Me.GroupBox12.Controls.Add(Me.Label19)
        Me.GroupBox12.Controls.Add(Me.txtReOrderQuantityLevel)
        Me.GroupBox12.Controls.Add(Me.Label16)
        Me.GroupBox12.Location = New System.Drawing.Point(444, 106)
        Me.GroupBox12.Name = "GroupBox12"
        Me.GroupBox12.Size = New System.Drawing.Size(417, 105)
        Me.GroupBox12.TabIndex = 78
        Me.GroupBox12.TabStop = False
        Me.GroupBox12.Text = "Quantity Level For Re Order"
        '
        'txtMinimumReorderQuantity
        '
        Me.txtMinimumReorderQuantity.BackColor = System.Drawing.Color.White
        Me.txtMinimumReorderQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMinimumReorderQuantity.Location = New System.Drawing.Point(283, 56)
        Me.txtMinimumReorderQuantity.MaxLength = 15
        Me.txtMinimumReorderQuantity.Name = "txtMinimumReorderQuantity"
        Me.txtMinimumReorderQuantity.Required = False
        Me.txtMinimumReorderQuantity.ShowErrorIcon = True
        Me.txtMinimumReorderQuantity.Size = New System.Drawing.Size(100, 21)
        Me.txtMinimumReorderQuantity.TabIndex = 80
        Me.txtMinimumReorderQuantity.TextBox = ""
        Me.txtMinimumReorderQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(34, 59)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(245, 14)
        Me.Label19.TabIndex = 79
        Me.Label19.Text = "Minimum Quantity For Purchase Order"
        '
        'txtReOrderQuantityLevel
        '
        Me.txtReOrderQuantityLevel.BackColor = System.Drawing.Color.White
        Me.txtReOrderQuantityLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReOrderQuantityLevel.Location = New System.Drawing.Point(283, 28)
        Me.txtReOrderQuantityLevel.MaxLength = 15
        Me.txtReOrderQuantityLevel.Name = "txtReOrderQuantityLevel"
        Me.txtReOrderQuantityLevel.Required = False
        Me.txtReOrderQuantityLevel.ShowErrorIcon = True
        Me.txtReOrderQuantityLevel.Size = New System.Drawing.Size(100, 21)
        Me.txtReOrderQuantityLevel.TabIndex = 78
        Me.txtReOrderQuantityLevel.TextBox = ""
        Me.txtReOrderQuantityLevel.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(34, 31)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(241, 14)
        Me.Label16.TabIndex = 77
        Me.Label16.Text = "Re Order When Quantity Reaches To "
        '
        'GroupBox11
        '
        Me.GroupBox11.Controls.Add(Me.txtMaximumQuantity)
        Me.GroupBox11.Controls.Add(Me.Label15)
        Me.GroupBox11.Controls.Add(Me.txtMinimumQuantity)
        Me.GroupBox11.Controls.Add(Me.Label13)
        Me.GroupBox11.Location = New System.Drawing.Point(76, 106)
        Me.GroupBox11.Name = "GroupBox11"
        Me.GroupBox11.Size = New System.Drawing.Size(344, 105)
        Me.GroupBox11.TabIndex = 77
        Me.GroupBox11.TabStop = False
        Me.GroupBox11.Text = "Quantity Level For Reporting"
        '
        'txtMaximumQuantity
        '
        Me.txtMaximumQuantity.BackColor = System.Drawing.Color.White
        Me.txtMaximumQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMaximumQuantity.Location = New System.Drawing.Point(186, 56)
        Me.txtMaximumQuantity.MaxLength = 15
        Me.txtMaximumQuantity.Name = "txtMaximumQuantity"
        Me.txtMaximumQuantity.Required = False
        Me.txtMaximumQuantity.ShowErrorIcon = True
        Me.txtMaximumQuantity.Size = New System.Drawing.Size(100, 21)
        Me.txtMaximumQuantity.TabIndex = 76
        Me.txtMaximumQuantity.TextBox = ""
        Me.txtMaximumQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(59, 59)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(123, 14)
        Me.Label15.TabIndex = 75
        Me.Label15.Text = "Maximum Quantity"
        '
        'txtMinimumQuantity
        '
        Me.txtMinimumQuantity.BackColor = System.Drawing.Color.White
        Me.txtMinimumQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMinimumQuantity.Location = New System.Drawing.Point(186, 28)
        Me.txtMinimumQuantity.MaxLength = 15
        Me.txtMinimumQuantity.Name = "txtMinimumQuantity"
        Me.txtMinimumQuantity.Required = False
        Me.txtMinimumQuantity.ShowErrorIcon = True
        Me.txtMinimumQuantity.Size = New System.Drawing.Size(100, 21)
        Me.txtMinimumQuantity.TabIndex = 74
        Me.txtMinimumQuantity.TextBox = ""
        Me.txtMinimumQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(63, 31)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(119, 14)
        Me.Label13.TabIndex = 73
        Me.Label13.Text = "Minimum Quantity"
        '
        'chkAllowToSellAsFree
        '
        Me.chkAllowToSellAsFree.AutoSize = True
        Me.chkAllowToSellAsFree.Location = New System.Drawing.Point(205, 62)
        Me.chkAllowToSellAsFree.Name = "chkAllowToSellAsFree"
        Me.chkAllowToSellAsFree.Size = New System.Drawing.Size(15, 14)
        Me.chkAllowToSellAsFree.TabIndex = 68
        Me.chkAllowToSellAsFree.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.Label10.Location = New System.Drawing.Point(65, 62)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(135, 14)
        Me.Label10.TabIndex = 67
        Me.Label10.Text = "Allow To Sell As Free"
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(377, 24)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(26, 13)
        Me.Label28.TabIndex = 66
        Me.Label28.Text = "Kg."
        '
        'txtWeight
        '
        Me.txtWeight.BackColor = System.Drawing.Color.White
        Me.txtWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWeight.Enabled = False
        Me.txtWeight.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtWeight.Location = New System.Drawing.Point(297, 20)
        Me.txtWeight.MaxLength = 15
        Me.txtWeight.Name = "txtWeight"
        Me.txtWeight.Required = False
        Me.txtWeight.ShowErrorIcon = True
        Me.txtWeight.Size = New System.Drawing.Size(77, 21)
        Me.txtWeight.TabIndex = 65
        Me.txtWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtWeight.TextBox = ""
        Me.txtWeight.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(241, 23)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(51, 14)
        Me.Label27.TabIndex = 64
        Me.Label27.Text = "Weight"
        '
        'chkIsWeightable
        '
        Me.chkIsWeightable.AutoSize = True
        Me.chkIsWeightable.Location = New System.Drawing.Point(205, 23)
        Me.chkIsWeightable.Name = "chkIsWeightable"
        Me.chkIsWeightable.Size = New System.Drawing.Size(15, 14)
        Me.chkIsWeightable.TabIndex = 63
        Me.chkIsWeightable.UseVisualStyleBackColor = True
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.Label26.Location = New System.Drawing.Point(106, 22)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(94, 14)
        Me.Label26.TabIndex = 62
        Me.Label26.Text = "Is Weightable"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.pnlSeach)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(990, 684)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlSeach
        '
        Me.pnlSeach.BackColor = System.Drawing.Color.LightGray
        Me.pnlSeach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSeach.Controls.Add(Me.txtSearchSupplierGroup)
        Me.pnlSeach.Controls.Add(Me.txtSearchCompany)
        Me.pnlSeach.Controls.Add(Me.txtSearchItem)
        Me.pnlSeach.Controls.Add(Me.dgSummary)
        Me.pnlSeach.Controls.Add(Me.txtSearchColor)
        Me.pnlSeach.Controls.Add(Me.txtSearchSize)
        Me.pnlSeach.Controls.Add(Me.txtSearchQuantity)
        Me.pnlSeach.Controls.Add(Me.txtSearchShortName)
        Me.pnlSeach.Controls.Add(Me.txtSearchBarCode)
        Me.pnlSeach.Controls.Add(Me.txtSearchReferenceNo)
        Me.pnlSeach.Controls.Add(Me.txtSearchMRP)
        Me.pnlSeach.Controls.Add(Me.dgSearch)
        Me.pnlSeach.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSeach.Location = New System.Drawing.Point(3, 3)
        Me.pnlSeach.Name = "pnlSeach"
        Me.pnlSeach.Size = New System.Drawing.Size(984, 678)
        Me.pnlSeach.TabIndex = 1
        '
        'txtSearchSupplierGroup
        '
        Me.txtSearchSupplierGroup.BackColor = System.Drawing.Color.White
        Me.txtSearchSupplierGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchSupplierGroup.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchSupplierGroup.Location = New System.Drawing.Point(522, 3)
        Me.txtSearchSupplierGroup.MaxLength = 50
        Me.txtSearchSupplierGroup.Name = "txtSearchSupplierGroup"
        Me.txtSearchSupplierGroup.Required = False
        Me.txtSearchSupplierGroup.ShowErrorIcon = True
        Me.txtSearchSupplierGroup.Size = New System.Drawing.Size(241, 21)
        Me.txtSearchSupplierGroup.TabIndex = 65
        Me.txtSearchSupplierGroup.TextBox = ""
        Me.txtSearchSupplierGroup.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchCompany
        '
        Me.txtSearchCompany.BackColor = System.Drawing.Color.White
        Me.txtSearchCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCompany.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCompany.Location = New System.Drawing.Point(769, 2)
        Me.txtSearchCompany.MaxLength = 50
        Me.txtSearchCompany.Name = "txtSearchCompany"
        Me.txtSearchCompany.Required = False
        Me.txtSearchCompany.ShowErrorIcon = True
        Me.txtSearchCompany.Size = New System.Drawing.Size(203, 21)
        Me.txtSearchCompany.TabIndex = 68
        Me.txtSearchCompany.TextBox = ""
        Me.txtSearchCompany.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchItem
        '
        Me.txtSearchItem.BackColor = System.Drawing.Color.White
        Me.txtSearchItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchItem.Location = New System.Drawing.Point(5, 2)
        Me.txtSearchItem.MaxLength = 50
        Me.txtSearchItem.Name = "txtSearchItem"
        Me.txtSearchItem.Required = False
        Me.txtSearchItem.ShowErrorIcon = True
        Me.txtSearchItem.Size = New System.Drawing.Size(359, 21)
        Me.txtSearchItem.TabIndex = 61
        Me.txtSearchItem.TextBox = ""
        Me.txtSearchItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgSummary
        '
        Me.dgSummary.AllowUserToAddRows = False
        Me.dgSummary.AllowUserToDeleteRows = False
        Me.dgSummary.AllowUserToResizeRows = False
        Me.dgSummary.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSummary.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSummary.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgSummary.ColumnHeadersHeight = 25
        Me.dgSummary.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11})
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSummary.DefaultCellStyle = DataGridViewCellStyle12
        Me.dgSummary.EnableHeadersVisualStyles = False
        Me.dgSummary.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSummary.Location = New System.Drawing.Point(-1, 649)
        Me.dgSummary.Name = "dgSummary"
        Me.dgSummary.ReadOnly = True
        Me.dgSummary.RowHeadersVisible = False
        DataGridViewCellStyle13.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle13.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.White
        Me.dgSummary.RowsDefaultCellStyle = DataGridViewCellStyle13
        Me.dgSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSummary.Size = New System.Drawing.Size(979, 28)
        Me.dgSummary.TabIndex = 72
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "Code"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridViewTextBoxColumn2.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn2.HeaderText = ""
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 110
        '
        'DataGridViewTextBoxColumn3
        '
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn3.HeaderText = ""
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridViewTextBoxColumn4.DefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridViewTextBoxColumn4.HeaderText = ""
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 150
        '
        'DataGridViewTextBoxColumn5
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.DataGridViewTextBoxColumn5.DefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridViewTextBoxColumn5.HeaderText = "M.R.P"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 70
        '
        'DataGridViewTextBoxColumn6
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.DataGridViewTextBoxColumn6.DefaultCellStyle = DataGridViewCellStyle6
        Me.DataGridViewTextBoxColumn6.HeaderText = "Quantity"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.Width = 70
        '
        'DataGridViewTextBoxColumn7
        '
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!)
        Me.DataGridViewTextBoxColumn7.DefaultCellStyle = DataGridViewCellStyle7
        Me.DataGridViewTextBoxColumn7.HeaderText = ""
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Width = 120
        '
        'DataGridViewTextBoxColumn8
        '
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridViewTextBoxColumn8.DefaultCellStyle = DataGridViewCellStyle8
        Me.DataGridViewTextBoxColumn8.HeaderText = ""
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Width = 80
        '
        'DataGridViewTextBoxColumn9
        '
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 8.25!)
        Me.DataGridViewTextBoxColumn9.DefaultCellStyle = DataGridViewCellStyle9
        Me.DataGridViewTextBoxColumn9.HeaderText = ""
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        Me.DataGridViewTextBoxColumn9.Width = 60
        '
        'DataGridViewTextBoxColumn10
        '
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.Format = "N2"
        DataGridViewCellStyle10.NullValue = Nothing
        Me.DataGridViewTextBoxColumn10.DefaultCellStyle = DataGridViewCellStyle10
        Me.DataGridViewTextBoxColumn10.HeaderText = ""
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Width = 70
        '
        'DataGridViewTextBoxColumn11
        '
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridViewTextBoxColumn11.DefaultCellStyle = DataGridViewCellStyle11
        Me.DataGridViewTextBoxColumn11.HeaderText = ""
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'txtSearchColor
        '
        Me.txtSearchColor.BackColor = System.Drawing.Color.White
        Me.txtSearchColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchColor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchColor.Location = New System.Drawing.Point(764, 2)
        Me.txtSearchColor.MaxLength = 50
        Me.txtSearchColor.Name = "txtSearchColor"
        Me.txtSearchColor.Required = False
        Me.txtSearchColor.ShowErrorIcon = True
        Me.txtSearchColor.Size = New System.Drawing.Size(66, 21)
        Me.txtSearchColor.TabIndex = 71
        Me.txtSearchColor.TextBox = ""
        Me.txtSearchColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        Me.txtSearchColor.Visible = False
        '
        'txtSearchSize
        '
        Me.txtSearchSize.BackColor = System.Drawing.Color.White
        Me.txtSearchSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchSize.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchSize.Location = New System.Drawing.Point(705, 2)
        Me.txtSearchSize.MaxLength = 50
        Me.txtSearchSize.Name = "txtSearchSize"
        Me.txtSearchSize.Required = False
        Me.txtSearchSize.ShowErrorIcon = True
        Me.txtSearchSize.Size = New System.Drawing.Size(58, 21)
        Me.txtSearchSize.TabIndex = 70
        Me.txtSearchSize.TextBox = ""
        Me.txtSearchSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        Me.txtSearchSize.Visible = False
        '
        'txtSearchQuantity
        '
        Me.txtSearchQuantity.BackColor = System.Drawing.Color.White
        Me.txtSearchQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchQuantity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchQuantity.Location = New System.Drawing.Point(435, 2)
        Me.txtSearchQuantity.MaxLength = 50
        Me.txtSearchQuantity.Name = "txtSearchQuantity"
        Me.txtSearchQuantity.Required = False
        Me.txtSearchQuantity.ShowErrorIcon = True
        Me.txtSearchQuantity.Size = New System.Drawing.Size(81, 21)
        Me.txtSearchQuantity.TabIndex = 69
        Me.txtSearchQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSearchQuantity.TextBox = ""
        Me.txtSearchQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchShortName
        '
        Me.txtSearchShortName.BackColor = System.Drawing.Color.White
        Me.txtSearchShortName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchShortName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchShortName.Location = New System.Drawing.Point(19, 3)
        Me.txtSearchShortName.MaxLength = 50
        Me.txtSearchShortName.Name = "txtSearchShortName"
        Me.txtSearchShortName.Required = False
        Me.txtSearchShortName.ShowErrorIcon = True
        Me.txtSearchShortName.Size = New System.Drawing.Size(10, 21)
        Me.txtSearchShortName.TabIndex = 67
        Me.txtSearchShortName.TextBox = ""
        Me.txtSearchShortName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchBarCode
        '
        Me.txtSearchBarCode.BackColor = System.Drawing.Color.White
        Me.txtSearchBarCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchBarCode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchBarCode.Location = New System.Drawing.Point(3, 2)
        Me.txtSearchBarCode.MaxLength = 50
        Me.txtSearchBarCode.Name = "txtSearchBarCode"
        Me.txtSearchBarCode.Required = False
        Me.txtSearchBarCode.ShowErrorIcon = True
        Me.txtSearchBarCode.Size = New System.Drawing.Size(10, 21)
        Me.txtSearchBarCode.TabIndex = 66
        Me.txtSearchBarCode.TextBox = ""
        Me.txtSearchBarCode.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchReferenceNo
        '
        Me.txtSearchReferenceNo.BackColor = System.Drawing.Color.White
        Me.txtSearchReferenceNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchReferenceNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchReferenceNo.Location = New System.Drawing.Point(624, 2)
        Me.txtSearchReferenceNo.MaxLength = 50
        Me.txtSearchReferenceNo.Name = "txtSearchReferenceNo"
        Me.txtSearchReferenceNo.Required = False
        Me.txtSearchReferenceNo.ShowErrorIcon = True
        Me.txtSearchReferenceNo.Size = New System.Drawing.Size(80, 21)
        Me.txtSearchReferenceNo.TabIndex = 64
        Me.txtSearchReferenceNo.TextBox = ""
        Me.txtSearchReferenceNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        Me.txtSearchReferenceNo.Visible = False
        '
        'txtSearchMRP
        '
        Me.txtSearchMRP.BackColor = System.Drawing.Color.White
        Me.txtSearchMRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchMRP.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchMRP.Location = New System.Drawing.Point(365, 2)
        Me.txtSearchMRP.MaxLength = 50
        Me.txtSearchMRP.Name = "txtSearchMRP"
        Me.txtSearchMRP.Required = False
        Me.txtSearchMRP.ShowErrorIcon = True
        Me.txtSearchMRP.Size = New System.Drawing.Size(69, 21)
        Me.txtSearchMRP.TabIndex = 63
        Me.txtSearchMRP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSearchMRP.TextBox = ""
        Me.txtSearchMRP.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgSearch
        '
        Me.dgSearch.AllowUserToAddRows = False
        Me.dgSearch.AllowUserToDeleteRows = False
        Me.dgSearch.AllowUserToResizeRows = False
        Me.dgSearch.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle14
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BarCode, Me.ShortName, Me.ItemName, Me.MRP, Me.UserName, Me.SupplierName, Me.ReferenceNo, Me.Stocksize, Me.CostPrice, Me.TagCompanyName})
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle25.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle25.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle25.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle25.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle25.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle25
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(1, 25)
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle26.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle26.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle26.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle26.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle26
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(979, 626)
        Me.dgSearch.TabIndex = 1
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'BarCode
        '
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BarCode.DefaultCellStyle = DataGridViewCellStyle15
        Me.BarCode.HeaderText = "BarCode"
        Me.BarCode.Name = "BarCode"
        Me.BarCode.ReadOnly = True
        Me.BarCode.Visible = False
        Me.BarCode.Width = 110
        '
        'ShortName
        '
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ShortName.DefaultCellStyle = DataGridViewCellStyle16
        Me.ShortName.HeaderText = "Lot No"
        Me.ShortName.Name = "ShortName"
        Me.ShortName.ReadOnly = True
        Me.ShortName.Visible = False
        '
        'ItemName
        '
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle17
        Me.ItemName.HeaderText = "Item Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 350
        '
        'MRP
        '
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle18.Format = "N2"
        DataGridViewCellStyle18.NullValue = Nothing
        Me.MRP.DefaultCellStyle = DataGridViewCellStyle18
        Me.MRP.HeaderText = "M.R.P"
        Me.MRP.Name = "MRP"
        Me.MRP.ReadOnly = True
        Me.MRP.Width = 70
        '
        'UserName
        '
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle19.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle19.Format = "N2"
        DataGridViewCellStyle19.NullValue = Nothing
        Me.UserName.DefaultCellStyle = DataGridViewCellStyle19
        Me.UserName.HeaderText = "Quantity"
        Me.UserName.Name = "UserName"
        Me.UserName.ReadOnly = True
        '
        'SupplierName
        '
        DataGridViewCellStyle20.Font = New System.Drawing.Font("Verdana", 8.25!)
        Me.SupplierName.DefaultCellStyle = DataGridViewCellStyle20
        Me.SupplierName.HeaderText = "Supplier"
        Me.SupplierName.Name = "SupplierName"
        Me.SupplierName.ReadOnly = True
        Me.SupplierName.Width = 250
        '
        'ReferenceNo
        '
        DataGridViewCellStyle21.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReferenceNo.DefaultCellStyle = DataGridViewCellStyle21
        Me.ReferenceNo.HeaderText = "DesignNo"
        Me.ReferenceNo.Name = "ReferenceNo"
        Me.ReferenceNo.ReadOnly = True
        Me.ReferenceNo.Visible = False
        Me.ReferenceNo.Width = 80
        '
        'Stocksize
        '
        DataGridViewCellStyle22.Font = New System.Drawing.Font("Verdana", 8.25!)
        Me.Stocksize.DefaultCellStyle = DataGridViewCellStyle22
        Me.Stocksize.HeaderText = "Size"
        Me.Stocksize.Name = "Stocksize"
        Me.Stocksize.ReadOnly = True
        Me.Stocksize.Visible = False
        Me.Stocksize.Width = 60
        '
        'CostPrice
        '
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle23.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle23.Format = "N2"
        DataGridViewCellStyle23.NullValue = Nothing
        Me.CostPrice.DefaultCellStyle = DataGridViewCellStyle23
        Me.CostPrice.HeaderText = "Color"
        Me.CostPrice.Name = "CostPrice"
        Me.CostPrice.ReadOnly = True
        Me.CostPrice.Visible = False
        Me.CostPrice.Width = 70
        '
        'TagCompanyName
        '
        DataGridViewCellStyle24.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TagCompanyName.DefaultCellStyle = DataGridViewCellStyle24
        Me.TagCompanyName.HeaderText = "Company"
        Me.TagCompanyName.Name = "TagCompanyName"
        Me.TagCompanyName.ReadOnly = True
        Me.TagCompanyName.Width = 200
        '
        'dlgOpenFile
        '
        Me.dlgOpenFile.FileName = "OpenFileDialog1"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(-1, 0)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(999, 479)
        Me.pnlHelpGrid.TabIndex = 61
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(915, 4)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(32, 23)
        Me.btnRefreshHelp.TabIndex = 27
        Me.btnRefreshHelp.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefreshHelp.UseVisualStyleBackColor = True
        '
        'SearchControl
        '
        Me.SearchControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl.dtTable = Nothing
        Me.SearchControl.HelpField = Nothing
        Me.SearchControl.LoadData = False
        Me.SearchControl.LoadDataTableData = False
        Me.SearchControl.Location = New System.Drawing.Point(1, 33)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(996, 444)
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
        Me.btnHelpClose.Location = New System.Drawing.Point(948, 4)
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
        Me.lblHelpName.Location = New System.Drawing.Point(10, 10)
        Me.lblHelpName.Name = "lblHelpName"
        Me.lblHelpName.Size = New System.Drawing.Size(77, 13)
        Me.lblHelpName.TabIndex = 25
        Me.lblHelpName.Text = "Help Name"
        '
        'frmStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(998, 749)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "frmStock"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Stock"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.tabControlDetail.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.pnlGeneralTab.ResumeLayout(False)
        Me.grpQuantityCalculator.ResumeLayout(False)
        Me.grpQuantityCalculator.PerformLayout()
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.picItemImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.pnlAdditionalDetailTab.ResumeLayout(False)
        Me.GroupBox10.ResumeLayout(False)
        Me.GroupBox10.PerformLayout()
        Me.GroupBox12.ResumeLayout(False)
        Me.GroupBox12.PerformLayout()
        Me.GroupBox11.ResumeLayout(False)
        Me.GroupBox11.PerformLayout()
        Me.tabSearch.ResumeLayout(False)
        Me.pnlSeach.ResumeLayout(False)
        Me.pnlSeach.PerformLayout()
        CType(Me.dgSummary, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnAdd As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnAddSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnEdit As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnEditSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnDeleteSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnCancelSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents lblInstruction As System.Windows.Forms.ToolStripLabel
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlSeach As System.Windows.Forms.Panel
    Friend WithEvents txtSearchSupplierGroup As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchReferenceNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchMRP As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchItem As platinumTextbox.platinumTextBox
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents tabControlDetail As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents pnlGeneralTab As System.Windows.Forms.Panel
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents txtName As platinumTextbox.platinumTextBox
    Friend WithEvents txtShortName As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtSize As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtColor As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtItem As platinumTextbox.platinumTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dtpBillDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtReferenceNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents txtSupplier As platinumTextbox.platinumTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents pnlAdditionalDetailTab As System.Windows.Forms.Panel
    Friend WithEvents GroupBox10 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox12 As System.Windows.Forms.GroupBox
    Friend WithEvents txtMinimumReorderQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtReOrderQuantityLevel As platinumTextbox.platinumTextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents GroupBox11 As System.Windows.Forms.GroupBox
    Friend WithEvents txtMaximumQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtMinimumQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents chkAllowToSellAsFree As System.Windows.Forms.CheckBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents txtWeight As platinumTextbox.platinumTextBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents chkIsWeightable As System.Windows.Forms.CheckBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents dlgOpenFile As System.Windows.Forms.OpenFileDialog
    Friend WithEvents txtSearchShortName As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchBarCode As platinumTextbox.platinumTextBox
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents txtPurchaseRate As platinumTextbox.platinumTextBox
    Friend WithEvents lblPurchaseRate As System.Windows.Forms.Label
    Friend WithEvents txtAdditionalCharges As platinumTextbox.platinumTextBox
    Friend WithEvents lblAddCharges As System.Windows.Forms.Label
    Friend WithEvents txtCostPrice As platinumTextbox.platinumTextBox
    Friend WithEvents lblCostPrice As System.Windows.Forms.Label
    Friend WithEvents lblCostEncryptCharacter As System.Windows.Forms.Label
    Friend WithEvents txtRemainingStock As platinumTextbox.platinumTextBox
    Friend WithEvents lblRemainingQuantity As System.Windows.Forms.Label
    Friend WithEvents txtSaleQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents lblSaleQuantity As System.Windows.Forms.Label
    Friend WithEvents txtQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtMRP As platinumTextbox.platinumTextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtProfitAmount As platinumTextbox.platinumTextBox
    Friend WithEvents lblMarkUP As System.Windows.Forms.Label
    Friend WithEvents txtSellRate As platinumTextbox.platinumTextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtDiscountPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtCompany As platinumTextbox.platinumTextBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtSearchCompany As platinumTextbox.platinumTextBox
    Friend WithEvents txtProfitPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchSize As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchColor As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesManCommission As platinumTextbox.platinumTextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents btnCalculator As System.Windows.Forms.Button
    Friend WithEvents grpQuantityCalculator As System.Windows.Forms.GroupBox
    Friend WithEvents lblCalculatorFactor As System.Windows.Forms.Label
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents lblQtyPcs As System.Windows.Forms.Label
    Friend WithEvents txtCalculatorPcs As platinumTextbox.platinumTextBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents btnCalculatorClose As System.Windows.Forms.Button
    Friend WithEvents txtCalculatorWidth As platinumTextbox.platinumTextBox
    Friend WithEvents txtCalculatorHeight As platinumTextbox.platinumTextBox
    Friend WithEvents lblParameterY As System.Windows.Forms.Label
    Friend WithEvents lblParameterX As System.Windows.Forms.Label
    Friend WithEvents txtPcs As platinumTextbox.platinumTextBox
    Friend WithEvents lblPCs As System.Windows.Forms.Label
    Friend WithEvents txtDesignNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents txtProductionQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents lblProduction As System.Windows.Forms.Label
    Friend WithEvents txtLotNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtSalesReturnQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtPurchaseReturnQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClearImage As System.Windows.Forms.Button
    Friend WithEvents btnBrowseItemImage As System.Windows.Forms.Button
    Friend WithEvents picItemImage As System.Windows.Forms.PictureBox
    Friend WithEvents dgSummary As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnPrintSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents txtBarcode As platinumTextbox.platinumTextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents txtWholeSalesRate As platinumTextbox.platinumTextBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BarCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ShortName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MRP As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UserName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReferenceNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Stocksize As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CostPrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TagCompanyName As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
