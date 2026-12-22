<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPurchaseReturn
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPurchaseReturn))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnAdd = New System.Windows.Forms.ToolStripButton
        Me.btnAddSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnEdit = New System.Windows.Forms.ToolStripButton
        Me.btnEditSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnDelete = New System.Windows.Forms.ToolStripButton
        Me.btnDeleteSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.btnCancelSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnPrint = New System.Windows.Forms.ToolStripButton
        Me.btnJVSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnJV = New System.Windows.Forms.ToolStripButton
        Me.btnPrintSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lbjHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNo = New System.Windows.Forms.ToolStripLabel
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.txtReferenceNo = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.lblAccountLedger = New System.Windows.Forms.Label
        Me.txtPurchaseBillNo = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.pnlDetailEntry = New System.Windows.Forms.Panel
        Me.lblTagPrice = New System.Windows.Forms.Label
        Me.txtBarCode = New platinumTextbox.platinumTextBox
        Me.txtColor = New platinumTextbox.platinumTextBox
        Me.txtSize = New platinumTextbox.platinumTextBox
        Me.txtDesignNo = New platinumTextbox.platinumTextBox
        Me.txtAmount = New platinumTextbox.platinumTextBox
        Me.txtRate = New platinumTextbox.platinumTextBox
        Me.txtQuantity = New platinumTextbox.platinumTextBox
        Me.txtItemName = New platinumTextbox.platinumTextBox
        Me.dgItemDetail = New System.Windows.Forms.DataGridView
        Me.RawStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SrNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.InvoiceDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PurchaseHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PurchaseDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TagItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Barcode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReferenceNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Size = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Color = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Rate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TotalAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.MRP = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.lblBillDay = New System.Windows.Forms.Label
        Me.txtAuthorizedBy = New platinumTextbox.platinumTextBox
        Me.txtCalculatedBy = New platinumTextbox.platinumTextBox
        Me.txtSupplier = New platinumTextbox.platinumTextBox
        Me.Label31 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label27 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.tabBillSummary = New System.Windows.Forms.TabControl
        Me.tabTotal = New System.Windows.Forms.TabPage
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCSTPercentage = New platinumTextbox.platinumTextBox
        Me.txtCSTAmount = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtAddVATPercentage = New platinumTextbox.platinumTextBox
        Me.txtVATPercentage = New platinumTextbox.platinumTextBox
        Me.txtDiscountPercentage = New platinumTextbox.platinumTextBox
        Me.Label32 = New System.Windows.Forms.Label
        Me.txtDiscountAmount = New platinumTextbox.platinumTextBox
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtTotalPcs = New platinumTextbox.platinumTextBox
        Me.Label42 = New System.Windows.Forms.Label
        Me.lblTransportCharges = New System.Windows.Forms.Label
        Me.txtRoundOffAmount = New platinumTextbox.platinumTextBox
        Me.txtAdditionalVATAmount = New platinumTextbox.platinumTextBox
        Me.txtVATAmount = New platinumTextbox.platinumTextBox
        Me.txtGrossAmount = New platinumTextbox.platinumTextBox
        Me.Label30 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtNetBillAmount = New System.Windows.Forms.TextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlSearch = New System.Windows.Forms.Panel
        Me.cmbSearchCompany = New System.Windows.Forms.ComboBox
        Me.Label45 = New System.Windows.Forms.Label
        Me.txtSearchNetAmount = New platinumTextbox.platinumTextBox
        Me.txtSearchCity = New platinumTextbox.platinumTextBox
        Me.txtSearchCustomer = New platinumTextbox.platinumTextBox
        Me.txtSearchBillNo = New platinumTextbox.platinumTextBox
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierCity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UserName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpExit = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchGrid = New GUI.SearchControl
        Me.dtpBillDate = New System.Windows.Forms.DateTimePicker
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.pnlDetailEntry.SuspendLayout()
        CType(Me.dgItemDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabBillSummary.SuspendLayout()
        Me.tabTotal.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.pnlSearch.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnJVSeperator, Me.btnJV, Me.btnPrintSeparator, Me.btnExit, Me.lblInstruction, Me.lbjHeader, Me.lblDocumentNo})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 1)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(1028, 49)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 64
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
        Me.btnAdd.Size = New System.Drawing.Size(55, 40)
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnAddSeparator
        '
        Me.btnAddSeparator.Name = "btnAddSeparator"
        Me.btnAddSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnEdit
        '
        Me.btnEdit.AutoSize = False
        Me.btnEdit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(55, 40)
        Me.btnEdit.Text = "&Edit"
        Me.btnEdit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnEditSeparator
        '
        Me.btnEditSeparator.Name = "btnEditSeparator"
        Me.btnEditSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnSave
        '
        Me.btnSave.AutoSize = False
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(55, 40)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnSaveSeparator
        '
        Me.btnSaveSeparator.Name = "btnSaveSeparator"
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnDelete
        '
        Me.btnDelete.AutoSize = False
        Me.btnDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = Global.GUI.My.Resources.Resources.delete
        Me.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(55, 40)
        Me.btnDelete.Text = "&Delete"
        Me.btnDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnDeleteSeparator
        '
        Me.btnDeleteSeparator.Name = "btnDeleteSeparator"
        Me.btnDeleteSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnCancel
        '
        Me.btnCancel.AutoSize = False
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.GUI.My.Resources.Resources.cancel
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(55, 40)
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnCancelSeparator
        '
        Me.btnCancelSeparator.Name = "btnCancelSeparator"
        Me.btnCancelSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnPrint
        '
        Me.btnPrint.AutoSize = False
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = Global.GUI.My.Resources.Resources.print
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(55, 40)
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnJVSeperator
        '
        Me.btnJVSeperator.Name = "btnJVSeperator"
        Me.btnJVSeperator.Size = New System.Drawing.Size(6, 49)
        '
        'btnJV
        '
        Me.btnJV.AutoSize = False
        Me.btnJV.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnJV.Image = Global.GUI.My.Resources.Resources.Settlement
        Me.btnJV.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnJV.Name = "btnJV"
        Me.btnJV.Size = New System.Drawing.Size(36, 42)
        Me.btnJV.Text = "&J.V"
        Me.btnJV.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnPrintSeparator
        '
        Me.btnPrintSeparator.Name = "btnPrintSeparator"
        Me.btnPrintSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnExit
        '
        Me.btnExit.AutoSize = False
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(55, 40)
        Me.btnExit.Text = "E&xit"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'lblInstruction
        '
        Me.lblInstruction.AutoSize = False
        Me.lblInstruction.Font = New System.Drawing.Font("Verdana", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstruction.ForeColor = System.Drawing.Color.Red
        Me.lblInstruction.Name = "lblInstruction"
        Me.lblInstruction.Size = New System.Drawing.Size(200, 40)
        '
        'lbjHeader
        '
        Me.lbjHeader.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbjHeader.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lbjHeader.Name = "lbjHeader"
        Me.lbjHeader.Size = New System.Drawing.Size(254, 46)
        Me.lbjHeader.Text = "Purchase Return Entry"
        '
        'lblDocumentNo
        '
        Me.lblDocumentNo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNo.Name = "lblDocumentNo"
        Me.lblDocumentNo.Size = New System.Drawing.Size(0, 46)
        Me.lblDocumentNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(0, 51)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(1029, 527)
        Me.TabControlMain.TabIndex = 65
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(1021, 501)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.dtpBillDate)
        Me.pnlEntry.Controls.Add(Me.txtReferenceNo)
        Me.pnlEntry.Controls.Add(Me.Label13)
        Me.pnlEntry.Controls.Add(Me.lblAccountLedger)
        Me.pnlEntry.Controls.Add(Me.txtPurchaseBillNo)
        Me.pnlEntry.Controls.Add(Me.Label5)
        Me.pnlEntry.Controls.Add(Me.cmbCompany)
        Me.pnlEntry.Controls.Add(Me.Label44)
        Me.pnlEntry.Controls.Add(Me.pnlDetailEntry)
        Me.pnlEntry.Controls.Add(Me.lblBillDay)
        Me.pnlEntry.Controls.Add(Me.txtAuthorizedBy)
        Me.pnlEntry.Controls.Add(Me.txtCalculatedBy)
        Me.pnlEntry.Controls.Add(Me.txtSupplier)
        Me.pnlEntry.Controls.Add(Me.Label31)
        Me.pnlEntry.Controls.Add(Me.Label15)
        Me.pnlEntry.Controls.Add(Me.txtNotes)
        Me.pnlEntry.Controls.Add(Me.Label27)
        Me.pnlEntry.Controls.Add(Me.Label4)
        Me.pnlEntry.Controls.Add(Me.Label1)
        Me.pnlEntry.Controls.Add(Me.tabBillSummary)
        Me.pnlEntry.Location = New System.Drawing.Point(4, 4)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(1013, 494)
        Me.pnlEntry.TabIndex = 1
        '
        'txtReferenceNo
        '
        Me.txtReferenceNo.BackColor = System.Drawing.Color.White
        Me.txtReferenceNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReferenceNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReferenceNo.Location = New System.Drawing.Point(425, 31)
        Me.txtReferenceNo.MaxLength = 50
        Me.txtReferenceNo.Name = "txtReferenceNo"
        Me.txtReferenceNo.Required = False
        Me.txtReferenceNo.ShowErrorIcon = True
        Me.txtReferenceNo.Size = New System.Drawing.Size(112, 21)
        Me.txtReferenceNo.TabIndex = 102
        Me.txtReferenceNo.TabStop = False
        Me.txtReferenceNo.TextBox = ""
        Me.txtReferenceNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(370, 35)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(53, 13)
        Me.Label13.TabIndex = 101
        Me.Label13.Text = "Ref. No"
        '
        'lblAccountLedger
        '
        Me.lblAccountLedger.AutoSize = True
        Me.lblAccountLedger.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAccountLedger.ForeColor = System.Drawing.Color.Blue
        Me.lblAccountLedger.Location = New System.Drawing.Point(362, 34)
        Me.lblAccountLedger.Name = "lblAccountLedger"
        Me.lblAccountLedger.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountLedger.TabIndex = 98
        '
        'txtPurchaseBillNo
        '
        Me.txtPurchaseBillNo.BackColor = System.Drawing.Color.White
        Me.txtPurchaseBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseBillNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPurchaseBillNo.Location = New System.Drawing.Point(598, 31)
        Me.txtPurchaseBillNo.MaxLength = 50
        Me.txtPurchaseBillNo.Name = "txtPurchaseBillNo"
        Me.txtPurchaseBillNo.Required = False
        Me.txtPurchaseBillNo.ShowErrorIcon = True
        Me.txtPurchaseBillNo.Size = New System.Drawing.Size(127, 21)
        Me.txtPurchaseBillNo.TabIndex = 96
        Me.txtPurchaseBillNo.TextBox = ""
        Me.txtPurchaseBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(543, 35)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(48, 13)
        Me.Label5.TabIndex = 95
        Me.Label5.Text = "Bill No"
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(79, 6)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(280, 21)
        Me.cmbCompany.TabIndex = 3
        Me.cmbCompany.TabStop = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label44.Location = New System.Drawing.Point(9, 10)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(67, 13)
        Me.Label44.TabIndex = 2
        Me.Label44.Text = "Company"
        '
        'pnlDetailEntry
        '
        Me.pnlDetailEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDetailEntry.Controls.Add(Me.lblTagPrice)
        Me.pnlDetailEntry.Controls.Add(Me.txtBarCode)
        Me.pnlDetailEntry.Controls.Add(Me.txtColor)
        Me.pnlDetailEntry.Controls.Add(Me.txtSize)
        Me.pnlDetailEntry.Controls.Add(Me.txtDesignNo)
        Me.pnlDetailEntry.Controls.Add(Me.txtAmount)
        Me.pnlDetailEntry.Controls.Add(Me.txtRate)
        Me.pnlDetailEntry.Controls.Add(Me.txtQuantity)
        Me.pnlDetailEntry.Controls.Add(Me.txtItemName)
        Me.pnlDetailEntry.Controls.Add(Me.dgItemDetail)
        Me.pnlDetailEntry.Controls.Add(Me.btnDetailAdd)
        Me.pnlDetailEntry.Location = New System.Drawing.Point(2, 59)
        Me.pnlDetailEntry.Name = "pnlDetailEntry"
        Me.pnlDetailEntry.Size = New System.Drawing.Size(768, 374)
        Me.pnlDetailEntry.TabIndex = 12
        '
        'lblTagPrice
        '
        Me.lblTagPrice.AutoSize = True
        Me.lblTagPrice.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTagPrice.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblTagPrice.Location = New System.Drawing.Point(697, 9)
        Me.lblTagPrice.Name = "lblTagPrice"
        Me.lblTagPrice.Size = New System.Drawing.Size(0, 13)
        Me.lblTagPrice.TabIndex = 62
        '
        'txtBarCode
        '
        Me.txtBarCode.BackColor = System.Drawing.Color.White
        Me.txtBarCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarCode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarCode.Location = New System.Drawing.Point(43, 4)
        Me.txtBarCode.MaxLength = 100
        Me.txtBarCode.Name = "txtBarCode"
        Me.txtBarCode.Required = False
        Me.txtBarCode.ShowErrorIcon = True
        Me.txtBarCode.Size = New System.Drawing.Size(109, 21)
        Me.txtBarCode.TabIndex = 49
        Me.txtBarCode.TextBox = ""
        Me.txtBarCode.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtColor
        '
        Me.txtColor.BackColor = System.Drawing.Color.White
        Me.txtColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtColor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtColor.Location = New System.Drawing.Point(424, 4)
        Me.txtColor.MaxLength = 100
        Me.txtColor.Name = "txtColor"
        Me.txtColor.Required = False
        Me.txtColor.ShowErrorIcon = True
        Me.txtColor.Size = New System.Drawing.Size(45, 21)
        Me.txtColor.TabIndex = 48
        Me.txtColor.TextBox = ""
        Me.txtColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSize
        '
        Me.txtSize.BackColor = System.Drawing.Color.White
        Me.txtSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSize.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSize.Location = New System.Drawing.Point(374, 4)
        Me.txtSize.MaxLength = 100
        Me.txtSize.Name = "txtSize"
        Me.txtSize.Required = False
        Me.txtSize.ShowErrorIcon = True
        Me.txtSize.Size = New System.Drawing.Size(49, 21)
        Me.txtSize.TabIndex = 47
        Me.txtSize.TextBox = ""
        Me.txtSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtDesignNo
        '
        Me.txtDesignNo.BackColor = System.Drawing.Color.White
        Me.txtDesignNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDesignNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDesignNo.Location = New System.Drawing.Point(294, 4)
        Me.txtDesignNo.MaxLength = 100
        Me.txtDesignNo.Name = "txtDesignNo"
        Me.txtDesignNo.Required = False
        Me.txtDesignNo.ShowErrorIcon = True
        Me.txtDesignNo.Size = New System.Drawing.Size(79, 21)
        Me.txtDesignNo.TabIndex = 46
        Me.txtDesignNo.TextBox = ""
        Me.txtDesignNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.White
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmount.Location = New System.Drawing.Point(606, 4)
        Me.txtAmount.MaxLength = 15
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.ReadOnly = True
        Me.txtAmount.Required = False
        Me.txtAmount.ShowErrorIcon = True
        Me.txtAmount.Size = New System.Drawing.Size(87, 21)
        Me.txtAmount.TabIndex = 27
        Me.txtAmount.TabStop = False
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmount.TextBox = ""
        Me.txtAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtRate
        '
        Me.txtRate.BackColor = System.Drawing.Color.White
        Me.txtRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRate.Location = New System.Drawing.Point(539, 4)
        Me.txtRate.MaxLength = 10
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Required = False
        Me.txtRate.ShowErrorIcon = True
        Me.txtRate.Size = New System.Drawing.Size(66, 21)
        Me.txtRate.TabIndex = 25
        Me.txtRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRate.TextBox = ""
        Me.txtRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtQuantity
        '
        Me.txtQuantity.BackColor = System.Drawing.Color.White
        Me.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQuantity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQuantity.Location = New System.Drawing.Point(470, 4)
        Me.txtQuantity.MaxLength = 10
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Required = False
        Me.txtQuantity.ShowErrorIcon = True
        Me.txtQuantity.Size = New System.Drawing.Size(68, 21)
        Me.txtQuantity.TabIndex = 20
        Me.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtQuantity.TextBox = ""
        Me.txtQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtItemName
        '
        Me.txtItemName.BackColor = System.Drawing.Color.White
        Me.txtItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemName.Location = New System.Drawing.Point(153, 4)
        Me.txtItemName.MaxLength = 100
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.Required = False
        Me.txtItemName.ShowErrorIcon = True
        Me.txtItemName.Size = New System.Drawing.Size(140, 21)
        Me.txtItemName.TabIndex = 17
        Me.txtItemName.TextBox = ""
        Me.txtItemName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgItemDetail
        '
        Me.dgItemDetail.AllowUserToAddRows = False
        Me.dgItemDetail.AllowUserToDeleteRows = False
        Me.dgItemDetail.AllowUserToResizeRows = False
        Me.dgItemDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgItemDetail.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgItemDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgItemDetail.ColumnHeadersHeight = 25
        Me.dgItemDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RawStatus, Me.SrNo, Me.InvoiceDetailCode, Me.HeaderCode, Me.PurchaseHeaderCode, Me.PurchaseDetailCode, Me.ItemCode, Me.TagItemCode, Me.Barcode, Me.ItemName, Me.ReferenceNo, Me.Size, Me.Color, Me.Quantity, Me.Rate, Me.TotalAmount, Me.MRP})
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgItemDetail.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgItemDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgItemDetail.Location = New System.Drawing.Point(1, 28)
        Me.dgItemDetail.MultiSelect = False
        Me.dgItemDetail.Name = "dgItemDetail"
        Me.dgItemDetail.RowHeadersVisible = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        Me.dgItemDetail.RowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgItemDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgItemDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgItemDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgItemDetail.Size = New System.Drawing.Size(764, 341)
        Me.dgItemDetail.TabIndex = 45
        Me.dgItemDetail.TabStop = False
        '
        'RawStatus
        '
        Me.RawStatus.HeaderText = "RawStatus"
        Me.RawStatus.Name = "RawStatus"
        Me.RawStatus.Visible = False
        '
        'SrNo
        '
        Me.SrNo.HeaderText = "No."
        Me.SrNo.Name = "SrNo"
        Me.SrNo.Width = 40
        '
        'InvoiceDetailCode
        '
        Me.InvoiceDetailCode.HeaderText = "Code"
        Me.InvoiceDetailCode.Name = "InvoiceDetailCode"
        Me.InvoiceDetailCode.Visible = False
        '
        'HeaderCode
        '
        Me.HeaderCode.HeaderText = "HeaderCode"
        Me.HeaderCode.Name = "HeaderCode"
        Me.HeaderCode.Visible = False
        '
        'PurchaseHeaderCode
        '
        Me.PurchaseHeaderCode.HeaderText = "PurchaseHeaderCode"
        Me.PurchaseHeaderCode.Name = "PurchaseHeaderCode"
        Me.PurchaseHeaderCode.Visible = False
        '
        'PurchaseDetailCode
        '
        Me.PurchaseDetailCode.HeaderText = "PurchaseDetailCode"
        Me.PurchaseDetailCode.Name = "PurchaseDetailCode"
        Me.PurchaseDetailCode.Visible = False
        '
        'ItemCode
        '
        Me.ItemCode.HeaderText = "ItemCode"
        Me.ItemCode.Name = "ItemCode"
        Me.ItemCode.Visible = False
        '
        'TagItemCode
        '
        Me.TagItemCode.HeaderText = "TagItemCode"
        Me.TagItemCode.Name = "TagItemCode"
        Me.TagItemCode.Visible = False
        '
        'Barcode
        '
        Me.Barcode.HeaderText = "Barcode"
        Me.Barcode.Name = "Barcode"
        Me.Barcode.ReadOnly = True
        Me.Barcode.Width = 110
        '
        'ItemName
        '
        Me.ItemName.HeaderText = "ItemName"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.Width = 140
        '
        'ReferenceNo
        '
        Me.ReferenceNo.HeaderText = "Design No"
        Me.ReferenceNo.Name = "ReferenceNo"
        Me.ReferenceNo.ReadOnly = True
        Me.ReferenceNo.Width = 80
        '
        'Size
        '
        Me.Size.HeaderText = "Size"
        Me.Size.Name = "Size"
        Me.Size.ReadOnly = True
        Me.Size.Width = 50
        '
        'Color
        '
        Me.Color.HeaderText = "Color"
        Me.Color.Name = "Color"
        Me.Color.ReadOnly = True
        Me.Color.Width = 50
        '
        'Quantity
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle2
        Me.Quantity.HeaderText = "Quantity"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.Width = 65
        '
        'Rate
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.Rate.DefaultCellStyle = DataGridViewCellStyle3
        Me.Rate.HeaderText = "Rate"
        Me.Rate.Name = "Rate"
        Me.Rate.Width = 70
        '
        'TotalAmount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.TotalAmount.DefaultCellStyle = DataGridViewCellStyle4
        Me.TotalAmount.HeaderText = "Amount"
        Me.TotalAmount.Name = "TotalAmount"
        Me.TotalAmount.ReadOnly = True
        Me.TotalAmount.Width = 80
        '
        'MRP
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.MRP.DefaultCellStyle = DataGridViewCellStyle5
        Me.MRP.HeaderText = "MPR"
        Me.MRP.Name = "MRP"
        Me.MRP.ReadOnly = True
        Me.MRP.Width = 75
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.AutoSize = True
        Me.btnDetailAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.Location = New System.Drawing.Point(730, 3)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(33, 21)
        Me.btnDetailAdd.TabIndex = 28
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        '
        'lblBillDay
        '
        Me.lblBillDay.AutoSize = True
        Me.lblBillDay.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBillDay.ForeColor = System.Drawing.Color.Black
        Me.lblBillDay.Location = New System.Drawing.Point(587, 63)
        Me.lblBillDay.Name = "lblBillDay"
        Me.lblBillDay.Size = New System.Drawing.Size(0, 13)
        Me.lblBillDay.TabIndex = 94
        Me.lblBillDay.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtAuthorizedBy
        '
        Me.txtAuthorizedBy.BackColor = System.Drawing.Color.White
        Me.txtAuthorizedBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAuthorizedBy.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAuthorizedBy.Location = New System.Drawing.Point(109, 464)
        Me.txtAuthorizedBy.MaxLength = 50
        Me.txtAuthorizedBy.Name = "txtAuthorizedBy"
        Me.txtAuthorizedBy.Required = False
        Me.txtAuthorizedBy.ShowErrorIcon = True
        Me.txtAuthorizedBy.Size = New System.Drawing.Size(177, 21)
        Me.txtAuthorizedBy.TabIndex = 33
        Me.txtAuthorizedBy.TextBox = ""
        Me.txtAuthorizedBy.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCalculatedBy
        '
        Me.txtCalculatedBy.BackColor = System.Drawing.Color.White
        Me.txtCalculatedBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCalculatedBy.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCalculatedBy.Location = New System.Drawing.Point(109, 439)
        Me.txtCalculatedBy.MaxLength = 50
        Me.txtCalculatedBy.Name = "txtCalculatedBy"
        Me.txtCalculatedBy.Required = False
        Me.txtCalculatedBy.ShowErrorIcon = True
        Me.txtCalculatedBy.Size = New System.Drawing.Size(177, 21)
        Me.txtCalculatedBy.TabIndex = 30
        Me.txtCalculatedBy.TextBox = ""
        Me.txtCalculatedBy.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSupplier
        '
        Me.txtSupplier.BackColor = System.Drawing.Color.White
        Me.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplier.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplier.ForeColor = System.Drawing.Color.Blue
        Me.txtSupplier.Location = New System.Drawing.Point(79, 31)
        Me.txtSupplier.MaxLength = 50
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Required = False
        Me.txtSupplier.ShowErrorIcon = True
        Me.txtSupplier.Size = New System.Drawing.Size(280, 21)
        Me.txtSupplier.TabIndex = 10
        Me.txtSupplier.TextBox = ""
        Me.txtSupplier.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.Location = New System.Drawing.Point(7, 467)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(98, 13)
        Me.Label31.TabIndex = 32
        Me.Label31.Text = "Authorized By"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(7, 442)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(95, 13)
        Me.Label15.TabIndex = 29
        Me.Label15.Text = "Calculated By"
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotes.Location = New System.Drawing.Point(401, 439)
        Me.txtNotes.MaxLength = 255
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(368, 46)
        Me.txtNotes.TabIndex = 36
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(352, 441)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(44, 13)
        Me.Label27.TabIndex = 35
        Me.Label27.Text = "Notes"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(9, 35)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(61, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Supplier"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(543, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Date"
        '
        'tabBillSummary
        '
        Me.tabBillSummary.Controls.Add(Me.tabTotal)
        Me.tabBillSummary.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tabBillSummary.HotTrack = True
        Me.tabBillSummary.Location = New System.Drawing.Point(771, 3)
        Me.tabBillSummary.Name = "tabBillSummary"
        Me.tabBillSummary.SelectedIndex = 0
        Me.tabBillSummary.Size = New System.Drawing.Size(237, 484)
        Me.tabBillSummary.TabIndex = 39
        Me.tabBillSummary.TabStop = False
        '
        'tabTotal
        '
        Me.tabTotal.BackColor = System.Drawing.Color.LightGray
        Me.tabTotal.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.tabTotal.Controls.Add(Me.Label2)
        Me.tabTotal.Controls.Add(Me.txtCSTPercentage)
        Me.tabTotal.Controls.Add(Me.txtCSTAmount)
        Me.tabTotal.Controls.Add(Me.Label8)
        Me.tabTotal.Controls.Add(Me.Label7)
        Me.tabTotal.Controls.Add(Me.Label6)
        Me.tabTotal.Controls.Add(Me.Label16)
        Me.tabTotal.Controls.Add(Me.Label11)
        Me.tabTotal.Controls.Add(Me.txtAddVATPercentage)
        Me.tabTotal.Controls.Add(Me.txtVATPercentage)
        Me.tabTotal.Controls.Add(Me.txtDiscountPercentage)
        Me.tabTotal.Controls.Add(Me.Label32)
        Me.tabTotal.Controls.Add(Me.txtDiscountAmount)
        Me.tabTotal.Controls.Add(Me.Label23)
        Me.tabTotal.Controls.Add(Me.Label3)
        Me.tabTotal.Controls.Add(Me.txtTotalPcs)
        Me.tabTotal.Controls.Add(Me.Label42)
        Me.tabTotal.Controls.Add(Me.lblTransportCharges)
        Me.tabTotal.Controls.Add(Me.txtRoundOffAmount)
        Me.tabTotal.Controls.Add(Me.txtAdditionalVATAmount)
        Me.tabTotal.Controls.Add(Me.txtVATAmount)
        Me.tabTotal.Controls.Add(Me.txtGrossAmount)
        Me.tabTotal.Controls.Add(Me.Label30)
        Me.tabTotal.Controls.Add(Me.Label9)
        Me.tabTotal.Controls.Add(Me.Label20)
        Me.tabTotal.Controls.Add(Me.Label12)
        Me.tabTotal.Controls.Add(Me.txtNetBillAmount)
        Me.tabTotal.Controls.Add(Me.Label10)
        Me.tabTotal.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tabTotal.Location = New System.Drawing.Point(4, 22)
        Me.tabTotal.Name = "tabTotal"
        Me.tabTotal.Padding = New System.Windows.Forms.Padding(3)
        Me.tabTotal.Size = New System.Drawing.Size(229, 458)
        Me.tabTotal.TabIndex = 0
        Me.tabTotal.Text = "Bill Summary"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(102, 178)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(21, 13)
        Me.Label2.TabIndex = 143
        Me.Label2.Text = "%"
        '
        'txtCSTPercentage
        '
        Me.txtCSTPercentage.BackColor = System.Drawing.Color.White
        Me.txtCSTPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCSTPercentage.Location = New System.Drawing.Point(126, 174)
        Me.txtCSTPercentage.MaxLength = 15
        Me.txtCSTPercentage.Name = "txtCSTPercentage"
        Me.txtCSTPercentage.Required = False
        Me.txtCSTPercentage.ShowErrorIcon = True
        Me.txtCSTPercentage.Size = New System.Drawing.Size(38, 21)
        Me.txtCSTPercentage.TabIndex = 142
        Me.txtCSTPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCSTPercentage.TextBox = ""
        Me.txtCSTPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCSTAmount
        '
        Me.txtCSTAmount.BackColor = System.Drawing.Color.White
        Me.txtCSTAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCSTAmount.Location = New System.Drawing.Point(166, 174)
        Me.txtCSTAmount.MaxLength = 15
        Me.txtCSTAmount.Name = "txtCSTAmount"
        Me.txtCSTAmount.Required = False
        Me.txtCSTAmount.ShowErrorIcon = True
        Me.txtCSTAmount.Size = New System.Drawing.Size(57, 21)
        Me.txtCSTAmount.TabIndex = 141
        Me.txtCSTAmount.TabStop = False
        Me.txtCSTAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCSTAmount.TextBox = ""
        Me.txtCSTAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(6, 178)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(38, 13)
        Me.Label8.TabIndex = 140
        Me.Label8.Text = "IGST"
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(109, 424)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(18, 19)
        Me.Label7.TabIndex = 139
        Me.Label7.Text = "`"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(109, 395)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(18, 19)
        Me.Label6.TabIndex = 138
        Me.Label6.Text = "`"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(102, 139)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(21, 13)
        Me.Label16.TabIndex = 137
        Me.Label16.Text = "%"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(102, 116)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(21, 13)
        Me.Label11.TabIndex = 136
        Me.Label11.Text = "%"
        '
        'txtAddVATPercentage
        '
        Me.txtAddVATPercentage.BackColor = System.Drawing.Color.White
        Me.txtAddVATPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddVATPercentage.Location = New System.Drawing.Point(126, 135)
        Me.txtAddVATPercentage.MaxLength = 15
        Me.txtAddVATPercentage.Name = "txtAddVATPercentage"
        Me.txtAddVATPercentage.Required = False
        Me.txtAddVATPercentage.ShowErrorIcon = True
        Me.txtAddVATPercentage.Size = New System.Drawing.Size(38, 21)
        Me.txtAddVATPercentage.TabIndex = 135
        Me.txtAddVATPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtAddVATPercentage.TextBox = ""
        Me.txtAddVATPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtVATPercentage
        '
        Me.txtVATPercentage.BackColor = System.Drawing.Color.White
        Me.txtVATPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVATPercentage.Location = New System.Drawing.Point(126, 112)
        Me.txtVATPercentage.MaxLength = 15
        Me.txtVATPercentage.Name = "txtVATPercentage"
        Me.txtVATPercentage.Required = False
        Me.txtVATPercentage.ShowErrorIcon = True
        Me.txtVATPercentage.Size = New System.Drawing.Size(38, 21)
        Me.txtVATPercentage.TabIndex = 134
        Me.txtVATPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtVATPercentage.TextBox = ""
        Me.txtVATPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtDiscountPercentage
        '
        Me.txtDiscountPercentage.BackColor = System.Drawing.Color.White
        Me.txtDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountPercentage.Location = New System.Drawing.Point(126, 65)
        Me.txtDiscountPercentage.MaxLength = 15
        Me.txtDiscountPercentage.Name = "txtDiscountPercentage"
        Me.txtDiscountPercentage.Required = False
        Me.txtDiscountPercentage.ShowErrorIcon = True
        Me.txtDiscountPercentage.Size = New System.Drawing.Size(38, 21)
        Me.txtDiscountPercentage.TabIndex = 130
        Me.txtDiscountPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtDiscountPercentage.TextBox = ""
        Me.txtDiscountPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label32
        '
        Me.Label32.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label32.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label32.Location = New System.Drawing.Point(102, 66)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(18, 19)
        Me.Label32.TabIndex = 133
        Me.Label32.Text = "`"
        Me.Label32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtDiscountAmount
        '
        Me.txtDiscountAmount.BackColor = System.Drawing.Color.White
        Me.txtDiscountAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountAmount.Location = New System.Drawing.Point(166, 65)
        Me.txtDiscountAmount.MaxLength = 15
        Me.txtDiscountAmount.Name = "txtDiscountAmount"
        Me.txtDiscountAmount.Required = False
        Me.txtDiscountAmount.ShowErrorIcon = True
        Me.txtDiscountAmount.Size = New System.Drawing.Size(57, 21)
        Me.txtDiscountAmount.TabIndex = 131
        Me.txtDiscountAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountAmount.TextBox = ""
        Me.txtDiscountAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(4, 69)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(81, 13)
        Me.Label23.TabIndex = 132
        Me.Label23.Text = "Discount %"
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(102, 43)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(18, 19)
        Me.Label3.TabIndex = 129
        Me.Label3.Text = "`"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtTotalPcs
        '
        Me.txtTotalPcs.BackColor = System.Drawing.Color.White
        Me.txtTotalPcs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalPcs.Location = New System.Drawing.Point(126, 7)
        Me.txtTotalPcs.MaxLength = 15
        Me.txtTotalPcs.Name = "txtTotalPcs"
        Me.txtTotalPcs.ReadOnly = True
        Me.txtTotalPcs.Required = False
        Me.txtTotalPcs.ShowErrorIcon = True
        Me.txtTotalPcs.Size = New System.Drawing.Size(96, 21)
        Me.txtTotalPcs.TabIndex = 98
        Me.txtTotalPcs.TabStop = False
        Me.txtTotalPcs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTotalPcs.TextBox = ""
        Me.txtTotalPcs.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label42.Location = New System.Drawing.Point(3, 11)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(66, 13)
        Me.Label42.TabIndex = 97
        Me.Label42.Text = "Total Pcs"
        '
        'lblTransportCharges
        '
        Me.lblTransportCharges.AutoSize = True
        Me.lblTransportCharges.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTransportCharges.Location = New System.Drawing.Point(135, 302)
        Me.lblTransportCharges.Name = "lblTransportCharges"
        Me.lblTransportCharges.Size = New System.Drawing.Size(0, 13)
        Me.lblTransportCharges.TabIndex = 92
        '
        'txtRoundOffAmount
        '
        Me.txtRoundOffAmount.BackColor = System.Drawing.Color.White
        Me.txtRoundOffAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRoundOffAmount.Location = New System.Drawing.Point(130, 394)
        Me.txtRoundOffAmount.MaxLength = 15
        Me.txtRoundOffAmount.Name = "txtRoundOffAmount"
        Me.txtRoundOffAmount.Required = False
        Me.txtRoundOffAmount.ShowErrorIcon = True
        Me.txtRoundOffAmount.Size = New System.Drawing.Size(93, 21)
        Me.txtRoundOffAmount.TabIndex = 60
        Me.txtRoundOffAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRoundOffAmount.TextBox = ""
        Me.txtRoundOffAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtAdditionalVATAmount
        '
        Me.txtAdditionalVATAmount.BackColor = System.Drawing.Color.White
        Me.txtAdditionalVATAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdditionalVATAmount.Location = New System.Drawing.Point(166, 135)
        Me.txtAdditionalVATAmount.MaxLength = 15
        Me.txtAdditionalVATAmount.Name = "txtAdditionalVATAmount"
        Me.txtAdditionalVATAmount.Required = False
        Me.txtAdditionalVATAmount.ShowErrorIcon = True
        Me.txtAdditionalVATAmount.Size = New System.Drawing.Size(57, 21)
        Me.txtAdditionalVATAmount.TabIndex = 42
        Me.txtAdditionalVATAmount.TabStop = False
        Me.txtAdditionalVATAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAdditionalVATAmount.TextBox = ""
        Me.txtAdditionalVATAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtVATAmount
        '
        Me.txtVATAmount.BackColor = System.Drawing.Color.White
        Me.txtVATAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVATAmount.Location = New System.Drawing.Point(166, 112)
        Me.txtVATAmount.MaxLength = 15
        Me.txtVATAmount.Name = "txtVATAmount"
        Me.txtVATAmount.Required = False
        Me.txtVATAmount.ShowErrorIcon = True
        Me.txtVATAmount.Size = New System.Drawing.Size(57, 21)
        Me.txtVATAmount.TabIndex = 40
        Me.txtVATAmount.TabStop = False
        Me.txtVATAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVATAmount.TextBox = ""
        Me.txtVATAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtGrossAmount
        '
        Me.txtGrossAmount.BackColor = System.Drawing.Color.White
        Me.txtGrossAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGrossAmount.Location = New System.Drawing.Point(126, 42)
        Me.txtGrossAmount.MaxLength = 15
        Me.txtGrossAmount.Name = "txtGrossAmount"
        Me.txtGrossAmount.Required = False
        Me.txtGrossAmount.ShowErrorIcon = True
        Me.txtGrossAmount.Size = New System.Drawing.Size(97, 21)
        Me.txtGrossAmount.TabIndex = 38
        Me.txtGrossAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtGrossAmount.TextBox = ""
        Me.txtGrossAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.Location = New System.Drawing.Point(5, 398)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(109, 13)
        Me.Label30.TabIndex = 59
        Me.Label30.Text = "Round Off (+/-)"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(5, 139)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(40, 13)
        Me.Label9.TabIndex = 41
        Me.Label9.Text = "CGST"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(7, 116)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(40, 13)
        Me.Label20.TabIndex = 39
        Me.Label20.Text = "SGST"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label12.Location = New System.Drawing.Point(6, 427)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(83, 13)
        Me.Label12.TabIndex = 61
        Me.Label12.Text = "Net Amount"
        '
        'txtNetBillAmount
        '
        Me.txtNetBillAmount.BackColor = System.Drawing.Color.RoyalBlue
        Me.txtNetBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNetBillAmount.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNetBillAmount.ForeColor = System.Drawing.Color.White
        Me.txtNetBillAmount.Location = New System.Drawing.Point(131, 421)
        Me.txtNetBillAmount.MaxLength = 15
        Me.txtNetBillAmount.Name = "txtNetBillAmount"
        Me.txtNetBillAmount.ReadOnly = True
        Me.txtNetBillAmount.Size = New System.Drawing.Size(92, 24)
        Me.txtNetBillAmount.TabIndex = 62
        Me.txtNetBillAmount.TabStop = False
        Me.txtNetBillAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(4, 46)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(98, 13)
        Me.Label10.TabIndex = 37
        Me.Label10.Text = "Gross Amount"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.pnlSearch)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(1021, 501)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlSearch
        '
        Me.pnlSearch.BackColor = System.Drawing.Color.LightGray
        Me.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearch.Controls.Add(Me.cmbSearchCompany)
        Me.pnlSearch.Controls.Add(Me.Label45)
        Me.pnlSearch.Controls.Add(Me.txtSearchNetAmount)
        Me.pnlSearch.Controls.Add(Me.txtSearchCity)
        Me.pnlSearch.Controls.Add(Me.txtSearchCustomer)
        Me.pnlSearch.Controls.Add(Me.txtSearchBillNo)
        Me.pnlSearch.Controls.Add(Me.txtSearchDate)
        Me.pnlSearch.Controls.Add(Me.btnSearch)
        Me.pnlSearch.Controls.Add(Me.dgSearch)
        Me.pnlSearch.Location = New System.Drawing.Point(3, 4)
        Me.pnlSearch.Name = "pnlSearch"
        Me.pnlSearch.Size = New System.Drawing.Size(1015, 496)
        Me.pnlSearch.TabIndex = 1
        '
        'cmbSearchCompany
        '
        Me.cmbSearchCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSearchCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSearchCompany.FormattingEnabled = True
        Me.cmbSearchCompany.Location = New System.Drawing.Point(718, 5)
        Me.cmbSearchCompany.Name = "cmbSearchCompany"
        Me.cmbSearchCompany.Size = New System.Drawing.Size(253, 22)
        Me.cmbSearchCompany.TabIndex = 101
        Me.cmbSearchCompany.TabStop = False
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label45.Location = New System.Drawing.Point(646, 9)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(66, 14)
        Me.Label45.TabIndex = 100
        Me.Label45.Text = "Company"
        '
        'txtSearchNetAmount
        '
        Me.txtSearchNetAmount.BackColor = System.Drawing.Color.White
        Me.txtSearchNetAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNetAmount.Enabled = False
        Me.txtSearchNetAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNetAmount.Location = New System.Drawing.Point(695, 32)
        Me.txtSearchNetAmount.MaxLength = 50
        Me.txtSearchNetAmount.Name = "txtSearchNetAmount"
        Me.txtSearchNetAmount.Required = False
        Me.txtSearchNetAmount.ShowErrorIcon = True
        Me.txtSearchNetAmount.Size = New System.Drawing.Size(95, 21)
        Me.txtSearchNetAmount.TabIndex = 64
        Me.txtSearchNetAmount.TextBox = ""
        Me.txtSearchNetAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSearchCity
        '
        Me.txtSearchCity.BackColor = System.Drawing.Color.White
        Me.txtSearchCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCity.Enabled = False
        Me.txtSearchCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCity.Location = New System.Drawing.Point(546, 32)
        Me.txtSearchCity.MaxLength = 50
        Me.txtSearchCity.Name = "txtSearchCity"
        Me.txtSearchCity.Required = False
        Me.txtSearchCity.ShowErrorIcon = True
        Me.txtSearchCity.Size = New System.Drawing.Size(146, 21)
        Me.txtSearchCity.TabIndex = 63
        Me.txtSearchCity.TextBox = ""
        Me.txtSearchCity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchCustomer
        '
        Me.txtSearchCustomer.BackColor = System.Drawing.Color.White
        Me.txtSearchCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCustomer.Enabled = False
        Me.txtSearchCustomer.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCustomer.Location = New System.Drawing.Point(257, 32)
        Me.txtSearchCustomer.MaxLength = 50
        Me.txtSearchCustomer.Name = "txtSearchCustomer"
        Me.txtSearchCustomer.Required = False
        Me.txtSearchCustomer.ShowErrorIcon = True
        Me.txtSearchCustomer.Size = New System.Drawing.Size(281, 21)
        Me.txtSearchCustomer.TabIndex = 62
        Me.txtSearchCustomer.TextBox = ""
        Me.txtSearchCustomer.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchBillNo
        '
        Me.txtSearchBillNo.BackColor = System.Drawing.Color.White
        Me.txtSearchBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchBillNo.Enabled = False
        Me.txtSearchBillNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchBillNo.Location = New System.Drawing.Point(108, 32)
        Me.txtSearchBillNo.MaxLength = 50
        Me.txtSearchBillNo.Name = "txtSearchBillNo"
        Me.txtSearchBillNo.Required = False
        Me.txtSearchBillNo.ShowErrorIcon = True
        Me.txtSearchBillNo.Size = New System.Drawing.Size(145, 21)
        Me.txtSearchBillNo.TabIndex = 61
        Me.txtSearchBillNo.TextBox = ""
        Me.txtSearchBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchDate
        '
        Me.txtSearchDate.BackColor = System.Drawing.Color.White
        Me.txtSearchDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchDate.Enabled = False
        Me.txtSearchDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchDate.Location = New System.Drawing.Point(3, 32)
        Me.txtSearchDate.MaxLength = 50
        Me.txtSearchDate.Name = "txtSearchDate"
        Me.txtSearchDate.Required = False
        Me.txtSearchDate.ShowErrorIcon = True
        Me.txtSearchDate.Size = New System.Drawing.Size(102, 21)
        Me.txtSearchDate.TabIndex = 60
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnSearch
        '
        Me.btnSearch.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearch.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSearch.Location = New System.Drawing.Point(977, 1)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(32, 28)
        Me.btnSearch.TabIndex = 56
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
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BillDate, Me.BillNo, Me.SupplierName, Me.SupplierCity, Me.BillAmount, Me.UserName})
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle11
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(3, 59)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle12
        Me.dgSearch.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(1009, 431)
        Me.dgSearch.TabIndex = 1
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'BillDate
        '
        DataGridViewCellStyle9.Format = "dd-MM-yyyy"
        DataGridViewCellStyle9.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle9
        Me.BillDate.HeaderText = "Bill Date"
        Me.BillDate.Name = "BillDate"
        Me.BillDate.ReadOnly = True
        '
        'BillNo
        '
        Me.BillNo.HeaderText = "BillNo"
        Me.BillNo.Name = "BillNo"
        Me.BillNo.ReadOnly = True
        Me.BillNo.Width = 150
        '
        'SupplierName
        '
        Me.SupplierName.HeaderText = "Supplier Name"
        Me.SupplierName.Name = "SupplierName"
        Me.SupplierName.ReadOnly = True
        Me.SupplierName.Width = 290
        '
        'SupplierCity
        '
        Me.SupplierCity.HeaderText = "City"
        Me.SupplierCity.Name = "SupplierCity"
        Me.SupplierCity.ReadOnly = True
        Me.SupplierCity.Width = 150
        '
        'BillAmount
        '
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle10.Format = "N2"
        DataGridViewCellStyle10.NullValue = Nothing
        Me.BillAmount.DefaultCellStyle = DataGridViewCellStyle10
        Me.BillAmount.HeaderText = "Net Amount"
        Me.BillAmount.Name = "BillAmount"
        Me.BillAmount.ReadOnly = True
        '
        'UserName
        '
        Me.UserName.HeaderText = "User"
        Me.UserName.Name = "UserName"
        Me.UserName.ReadOnly = True
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpExit)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchGrid)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(-2, 1)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(1031, 576)
        Me.pnlHelpGrid.TabIndex = 85
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(942, 4)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(32, 23)
        Me.btnRefreshHelp.TabIndex = 41
        Me.btnRefreshHelp.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefreshHelp.UseVisualStyleBackColor = True
        '
        'btnHelpExit
        '
        Me.btnHelpExit.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpExit.Location = New System.Drawing.Point(975, 4)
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
        'SearchGrid
        '
        Me.SearchGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchGrid.dtTable = Nothing
        Me.SearchGrid.HelpField = Nothing
        Me.SearchGrid.LoadData = False
        Me.SearchGrid.LoadDataTableData = False
        Me.SearchGrid.Location = New System.Drawing.Point(1, 43)
        Me.SearchGrid.Name = "SearchGrid"
        Me.SearchGrid.Size = New System.Drawing.Size(1027, 531)
        Me.SearchGrid.TabIndex = 0
        Me.SearchGrid.TableName = Nothing
        Me.SearchGrid.TableQuery = Nothing
        '
        'dtpBillDate
        '
        Me.dtpBillDate.Location = New System.Drawing.Point(598, 4)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.Size = New System.Drawing.Size(134, 21)
        Me.dtpBillDate.TabIndex = 5
        '
        'frmPurchaseReturn
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1028, 578)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmPurchaseReturn"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Purchase Return"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        Me.pnlDetailEntry.ResumeLayout(False)
        Me.pnlDetailEntry.PerformLayout()
        CType(Me.dgItemDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabBillSummary.ResumeLayout(False)
        Me.tabTotal.ResumeLayout(False)
        Me.tabTotal.PerformLayout()
        Me.tabSearch.ResumeLayout(False)
        Me.pnlSearch.ResumeLayout(False)
        Me.pnlSearch.PerformLayout()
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
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnPrintSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents lblInstruction As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lbjHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblDocumentNo As System.Windows.Forms.ToolStripLabel
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents pnlEntry As System.Windows.Forms.Panel
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents pnlDetailEntry As System.Windows.Forms.Panel
    Friend WithEvents txtAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents txtItemName As platinumTextbox.platinumTextBox
    Friend WithEvents dgItemDetail As System.Windows.Forms.DataGridView
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents lblBillDay As System.Windows.Forms.Label
    Friend WithEvents txtAuthorizedBy As platinumTextbox.platinumTextBox
    Friend WithEvents txtCalculatedBy As platinumTextbox.platinumTextBox
    Friend WithEvents txtSupplier As platinumTextbox.platinumTextBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents tabBillSummary As System.Windows.Forms.TabControl
    Friend WithEvents tabTotal As System.Windows.Forms.TabPage
    Friend WithEvents txtTotalPcs As platinumTextbox.platinumTextBox
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents lblTransportCharges As System.Windows.Forms.Label
    Friend WithEvents txtRoundOffAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtAdditionalVATAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtVATAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtGrossAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtNetBillAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlSearch As System.Windows.Forms.Panel
    Friend WithEvents cmbSearchCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents txtSearchNetAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchCity As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchCustomer As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierCity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UserName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtPurchaseBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtDiscountPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents txtDiscountAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtAddVATPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtVATPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents lblAccountLedger As System.Windows.Forms.Label
    Friend WithEvents txtDesignNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSize As platinumTextbox.platinumTextBox
    Friend WithEvents txtColor As platinumTextbox.platinumTextBox
    Friend WithEvents txtBarCode As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCSTPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtCSTAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtReferenceNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents lblTagPrice As System.Windows.Forms.Label
    Friend WithEvents btnJVSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnJV As System.Windows.Forms.ToolStripButton
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpExit As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchGrid As GUI.SearchControl
    Friend WithEvents RawStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SrNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoiceDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents HeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PurchaseHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PurchaseDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TagItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Barcode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReferenceNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Size As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Color As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Rate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TotalAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MRP As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dtpBillDate As System.Windows.Forms.DateTimePicker
End Class
