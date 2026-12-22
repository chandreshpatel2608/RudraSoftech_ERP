<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAgentbill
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAgentbill))
        Dim DataGridViewCellStyle46 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle52 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle53 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle47 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle48 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle49 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle50 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle51 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle54 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle59 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle60 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle55 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle56 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle57 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle58 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle41 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle44 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle45 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle42 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle43 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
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
        Me.btnPrint = New System.Windows.Forms.ToolStripDropDownButton
        Me.btnPrintInvoice = New System.Windows.Forms.ToolStripMenuItem
        Me.btnPrintInvoiceOrigional = New System.Windows.Forms.ToolStripMenuItem
        Me.btnPrintInvoiceDuplicate = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem
        Me.WithoutGSTToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem
        Me.OriginalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.DuplicateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.TriToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.btnPrintChallan = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.btnJVSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnJV = New System.Windows.Forms.ToolStripButton
        Me.btnPrintSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lbjHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNoHeader = New System.Windows.Forms.ToolStripLabel
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.grpBillSummary = New System.Windows.Forms.GroupBox
        Me.txtSalesReturnAmount = New platinumTextbox.platinumTextBox
        Me.cmbSalesType = New System.Windows.Forms.ComboBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.cmbInvoiceType = New System.Windows.Forms.ComboBox
        Me.Label43 = New System.Windows.Forms.Label
        Me.pnlServiceTax = New System.Windows.Forms.Panel
        Me.Label44 = New System.Windows.Forms.Label
        Me.Label45 = New System.Windows.Forms.Label
        Me.txtHigherCessPercentage = New platinumTextbox.platinumTextBox
        Me.txtHigherCessAmount = New platinumTextbox.platinumTextBox
        Me.Label40 = New System.Windows.Forms.Label
        Me.Label42 = New System.Windows.Forms.Label
        Me.txtCessPercentage = New platinumTextbox.platinumTextBox
        Me.txtCessAmount = New platinumTextbox.platinumTextBox
        Me.Label38 = New System.Windows.Forms.Label
        Me.Label39 = New System.Windows.Forms.Label
        Me.txtServiceTaxPercentage = New platinumTextbox.platinumTextBox
        Me.txtServiceTaxAmount = New platinumTextbox.platinumTextBox
        Me.Label37 = New System.Windows.Forms.Label
        Me.Label36 = New System.Windows.Forms.Label
        Me.txtOutStandingAmount = New platinumTextbox.platinumTextBox
        Me.Label34 = New System.Windows.Forms.Label
        Me.txtReceivedAmount = New platinumTextbox.platinumTextBox
        Me.Label35 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label29 = New System.Windows.Forms.Label
        Me.txtNetBillAmount = New System.Windows.Forms.TextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtAdditionalAmount = New platinumTextbox.platinumTextBox
        Me.Label24 = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label19 = New System.Windows.Forms.Label
        Me.txtFreightPercentage = New platinumTextbox.platinumTextBox
        Me.txtFreightAmount = New platinumTextbox.platinumTextBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.txtCSTPercentage = New platinumTextbox.platinumTextBox
        Me.txtCSTAmount = New platinumTextbox.platinumTextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtAddVATPercentage = New platinumTextbox.platinumTextBox
        Me.txtAddVATAmount = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtVATPercentage = New platinumTextbox.platinumTextBox
        Me.txtVATAmount = New platinumTextbox.platinumTextBox
        Me.Label20 = New System.Windows.Forms.Label
        Me.txtRoundOffAmount = New platinumTextbox.platinumTextBox
        Me.Label30 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.txtFinalDiscountPercentage = New platinumTextbox.platinumTextBox
        Me.txtFinalDiscount = New platinumTextbox.platinumTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtGrossAmount = New platinumTextbox.platinumTextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.grpBillDetail = New System.Windows.Forms.GroupBox
        Me.txtNo = New platinumTextbox.platinumTextBox
        Me.dtpBillDate = New System.Windows.Forms.DateTimePicker
        Me.Label33 = New System.Windows.Forms.Label
        Me.txtJobOrderNo = New platinumTextbox.platinumTextBox
        Me.Label31 = New System.Windows.Forms.Label
        Me.txtDocumentNo = New platinumTextbox.platinumTextBox
        Me.txtEstimate = New platinumTextbox.platinumTextBox
        Me.Label27 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.grpCustomer = New System.Windows.Forms.GroupBox
        Me.btnsupp = New System.Windows.Forms.Button
        Me.txtSupplier = New platinumTextbox.platinumTextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.btnShowAddress = New System.Windows.Forms.Button
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.lblCustomerBalance = New System.Windows.Forms.Label
        Me.txtCustomer = New platinumTextbox.platinumTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.grpItemDetail = New System.Windows.Forms.GroupBox
        Me.Button3 = New System.Windows.Forms.Button
        Me.dgItemSummary = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewButtonColumn2 = New System.Windows.Forms.DataGridViewButtonColumn
        Me.DataGridViewTextBoxColumn35 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.txtItemNotes = New platinumTextbox.platinumTextBox
        Me.chkReturnItem = New System.Windows.Forms.CheckBox
        Me.lblStockQuantity = New System.Windows.Forms.Label
        Me.cmbItemSearchBy = New System.Windows.Forms.ComboBox
        Me.txtAmount = New platinumTextbox.platinumTextBox
        Me.txtRate = New platinumTextbox.platinumTextBox
        Me.txtQuantity = New platinumTextbox.platinumTextBox
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.grpNormalCalculator = New System.Windows.Forms.GroupBox
        Me.btnNumCalOk = New System.Windows.Forms.Button
        Me.btnNumCalClose = New System.Windows.Forms.Button
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.btnNumCalRefresh = New System.Windows.Forms.Button
        Me.txtCalculatorValue = New platinumTextbox.platinumTextBox
        Me.btnNumDecimal = New System.Windows.Forms.Button
        Me.btnNum0 = New System.Windows.Forms.Button
        Me.btnNum9 = New System.Windows.Forms.Button
        Me.btnNum8 = New System.Windows.Forms.Button
        Me.btnNum7 = New System.Windows.Forms.Button
        Me.btnNum6 = New System.Windows.Forms.Button
        Me.btnNum5 = New System.Windows.Forms.Button
        Me.btnNum4 = New System.Windows.Forms.Button
        Me.btnNum3 = New System.Windows.Forms.Button
        Me.btnNum2 = New System.Windows.Forms.Button
        Me.btnNum1 = New System.Windows.Forms.Button
        Me.dgSales = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SequenceNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.InvoiceDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TagItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UOM = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Rate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TotalAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesDelete = New System.Windows.Forms.DataGridViewButtonColumn
        Me.IsReturnItem = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnDetailDelete = New System.Windows.Forms.Button
        Me.txtItem = New platinumTextbox.platinumTextBox
        Me.btnItemHelp = New System.Windows.Forms.Button
        Me.btnWithoutStockItemHelp = New System.Windows.Forms.Button
        Me.grpItemImage = New System.Windows.Forms.GroupBox
        Me.btnImageClose = New System.Windows.Forms.Button
        Me.picItemImage = New System.Windows.Forms.PictureBox
        Me.grpAdditionalDetail = New System.Windows.Forms.GroupBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtParcel = New platinumTextbox.platinumTextBox
        Me.dtpLRDate = New System.Windows.Forms.DateTimePicker
        Me.dtpDueDate = New System.Windows.Forms.DateTimePicker
        Me.Label5 = New System.Windows.Forms.Label
        Me.Button2 = New System.Windows.Forms.Button
        Me.txtAgent = New platinumTextbox.platinumTextBox
        Me.Button1 = New System.Windows.Forms.Button
        Me.Label28 = New System.Windows.Forms.Label
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label25 = New System.Windows.Forms.Label
        Me.txtLRNo = New platinumTextbox.platinumTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtTransport = New platinumTextbox.platinumTextBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchGrid = New GUI.SearchControl
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpExit = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlSearch = New System.Windows.Forms.Panel
        Me.PlatinumTextBox2 = New platinumTextbox.platinumTextBox
        Me.txtSearchSup = New platinumTextbox.platinumTextBox
        Me.txtSearchNetAmount = New platinumTextbox.platinumTextBox
        Me.txtSearchCustomer = New platinumTextbox.platinumTextBox
        Me.txtSearchBillNo = New platinumTextbox.platinumTextBox
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.VoucherNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Supplier = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.grpBillSummary.SuspendLayout()
        Me.pnlServiceTax.SuspendLayout()
        Me.grpBillDetail.SuspendLayout()
        Me.grpCustomer.SuspendLayout()
        Me.grpItemDetail.SuspendLayout()
        CType(Me.dgItemSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpNormalCalculator.SuspendLayout()
        CType(Me.dgSales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpItemImage.SuspendLayout()
        CType(Me.picItemImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpAdditionalDetail.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.pnlSearch.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnJVSeperator, Me.btnJV, Me.btnPrintSeparator, Me.btnExit, Me.lblInstruction, Me.lbjHeader, Me.lblDocumentNoHeader})
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(892, 44)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 44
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
        Me.btnAddSeparator.Size = New System.Drawing.Size(6, 44)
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
        Me.btnEditSeparator.Size = New System.Drawing.Size(6, 44)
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
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 44)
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
        Me.btnDeleteSeparator.Size = New System.Drawing.Size(6, 44)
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
        Me.btnCancelSeparator.Size = New System.Drawing.Size(6, 44)
        '
        'btnPrint
        '
        Me.btnPrint.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnPrintInvoice, Me.ToolStripMenuItem1, Me.btnPrintChallan, Me.ToolStripSeparator1})
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = Global.GUI.My.Resources.Resources.print
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(51, 41)
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnPrintInvoice
        '
        Me.btnPrintInvoice.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnPrintInvoiceOrigional, Me.btnPrintInvoiceDuplicate, Me.ToolStripMenuItem2, Me.WithoutGSTToolStripMenuItem})
        Me.btnPrintInvoice.Name = "btnPrintInvoice"
        Me.btnPrintInvoice.Size = New System.Drawing.Size(146, 22)
        Me.btnPrintInvoice.Text = "&Invoice"
        '
        'btnPrintInvoiceOrigional
        '
        Me.btnPrintInvoiceOrigional.Name = "btnPrintInvoiceOrigional"
        Me.btnPrintInvoiceOrigional.Size = New System.Drawing.Size(153, 22)
        Me.btnPrintInvoiceOrigional.Text = "&Original"
        '
        'btnPrintInvoiceDuplicate
        '
        Me.btnPrintInvoiceDuplicate.Name = "btnPrintInvoiceDuplicate"
        Me.btnPrintInvoiceDuplicate.Size = New System.Drawing.Size(153, 22)
        Me.btnPrintInvoiceDuplicate.Text = "&Duplicate"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(153, 22)
        Me.ToolStripMenuItem2.Text = "&Triplicate"
        '
        'WithoutGSTToolStripMenuItem
        '
        Me.WithoutGSTToolStripMenuItem.Name = "WithoutGSTToolStripMenuItem"
        Me.WithoutGSTToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.WithoutGSTToolStripMenuItem.Text = "Without GST"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OriginalToolStripMenuItem, Me.DuplicateToolStripMenuItem, Me.TriToolStripMenuItem})
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(146, 22)
        Me.ToolStripMenuItem1.Text = "&Blank Page"
        '
        'OriginalToolStripMenuItem
        '
        Me.OriginalToolStripMenuItem.Name = "OriginalToolStripMenuItem"
        Me.OriginalToolStripMenuItem.Size = New System.Drawing.Size(136, 22)
        Me.OriginalToolStripMenuItem.Text = "&Original"
        '
        'DuplicateToolStripMenuItem
        '
        Me.DuplicateToolStripMenuItem.Name = "DuplicateToolStripMenuItem"
        Me.DuplicateToolStripMenuItem.Size = New System.Drawing.Size(136, 22)
        Me.DuplicateToolStripMenuItem.Text = "&Duplicate"
        '
        'TriToolStripMenuItem
        '
        Me.TriToolStripMenuItem.Name = "TriToolStripMenuItem"
        Me.TriToolStripMenuItem.Size = New System.Drawing.Size(136, 22)
        Me.TriToolStripMenuItem.Text = "&Triplicate"
        '
        'btnPrintChallan
        '
        Me.btnPrintChallan.Name = "btnPrintChallan"
        Me.btnPrintChallan.Size = New System.Drawing.Size(146, 22)
        Me.btnPrintChallan.Text = "&Challan"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(143, 6)
        '
        'btnJVSeperator
        '
        Me.btnJVSeperator.Name = "btnJVSeperator"
        Me.btnJVSeperator.Size = New System.Drawing.Size(6, 44)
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
        Me.btnPrintSeparator.AccessibleDescription = " "
        Me.btnPrintSeparator.Name = "btnPrintSeparator"
        Me.btnPrintSeparator.Size = New System.Drawing.Size(6, 44)
        '
        'btnExit
        '
        Me.btnExit.AutoSize = False
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(36, 42)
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
        Me.lbjHeader.Size = New System.Drawing.Size(99, 41)
        Me.lbjHeader.Text = "BILLING"
        '
        'lblDocumentNoHeader
        '
        Me.lblDocumentNoHeader.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDocumentNoHeader.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNoHeader.Name = "lblDocumentNoHeader"
        Me.lblDocumentNoHeader.Size = New System.Drawing.Size(0, 41)
        Me.lblDocumentNoHeader.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TabControlMain
        '
        Me.TabControlMain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(-1, 46)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(893, 597)
        Me.TabControlMain.TabIndex = 0
        Me.TabControlMain.TabStop = False
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Controls.Add(Me.pnlHelpGrid)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(885, 571)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.grpBillSummary)
        Me.pnlEntry.Controls.Add(Me.grpBillDetail)
        Me.pnlEntry.Controls.Add(Me.grpCustomer)
        Me.pnlEntry.Controls.Add(Me.grpItemDetail)
        Me.pnlEntry.Controls.Add(Me.grpItemImage)
        Me.pnlEntry.Controls.Add(Me.grpAdditionalDetail)
        Me.pnlEntry.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlEntry.Location = New System.Drawing.Point(3, 3)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(879, 565)
        Me.pnlEntry.TabIndex = 0
        '
        'grpBillSummary
        '
        Me.grpBillSummary.BackColor = System.Drawing.Color.LightGray
        Me.grpBillSummary.Controls.Add(Me.txtSalesReturnAmount)
        Me.grpBillSummary.Controls.Add(Me.cmbSalesType)
        Me.grpBillSummary.Controls.Add(Me.Label22)
        Me.grpBillSummary.Controls.Add(Me.cmbInvoiceType)
        Me.grpBillSummary.Controls.Add(Me.Label43)
        Me.grpBillSummary.Controls.Add(Me.pnlServiceTax)
        Me.grpBillSummary.Controls.Add(Me.Label37)
        Me.grpBillSummary.Controls.Add(Me.Label36)
        Me.grpBillSummary.Controls.Add(Me.txtOutStandingAmount)
        Me.grpBillSummary.Controls.Add(Me.Label34)
        Me.grpBillSummary.Controls.Add(Me.txtReceivedAmount)
        Me.grpBillSummary.Controls.Add(Me.Label35)
        Me.grpBillSummary.Controls.Add(Me.Label12)
        Me.grpBillSummary.Controls.Add(Me.Label29)
        Me.grpBillSummary.Controls.Add(Me.txtNetBillAmount)
        Me.grpBillSummary.Controls.Add(Me.Label9)
        Me.grpBillSummary.Controls.Add(Me.txtAdditionalAmount)
        Me.grpBillSummary.Controls.Add(Me.Label24)
        Me.grpBillSummary.Controls.Add(Me.Label18)
        Me.grpBillSummary.Controls.Add(Me.Label19)
        Me.grpBillSummary.Controls.Add(Me.txtFreightPercentage)
        Me.grpBillSummary.Controls.Add(Me.txtFreightAmount)
        Me.grpBillSummary.Controls.Add(Me.Label16)
        Me.grpBillSummary.Controls.Add(Me.Label17)
        Me.grpBillSummary.Controls.Add(Me.txtCSTPercentage)
        Me.grpBillSummary.Controls.Add(Me.txtCSTAmount)
        Me.grpBillSummary.Controls.Add(Me.Label14)
        Me.grpBillSummary.Controls.Add(Me.Label15)
        Me.grpBillSummary.Controls.Add(Me.txtAddVATPercentage)
        Me.grpBillSummary.Controls.Add(Me.txtAddVATAmount)
        Me.grpBillSummary.Controls.Add(Me.Label2)
        Me.grpBillSummary.Controls.Add(Me.Label3)
        Me.grpBillSummary.Controls.Add(Me.txtVATPercentage)
        Me.grpBillSummary.Controls.Add(Me.txtVATAmount)
        Me.grpBillSummary.Controls.Add(Me.Label20)
        Me.grpBillSummary.Controls.Add(Me.txtRoundOffAmount)
        Me.grpBillSummary.Controls.Add(Me.Label30)
        Me.grpBillSummary.Controls.Add(Me.Label13)
        Me.grpBillSummary.Controls.Add(Me.Label23)
        Me.grpBillSummary.Controls.Add(Me.txtFinalDiscountPercentage)
        Me.grpBillSummary.Controls.Add(Me.txtFinalDiscount)
        Me.grpBillSummary.Controls.Add(Me.Label4)
        Me.grpBillSummary.Controls.Add(Me.txtGrossAmount)
        Me.grpBillSummary.Controls.Add(Me.Label10)
        Me.grpBillSummary.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpBillSummary.Location = New System.Drawing.Point(373, 378)
        Me.grpBillSummary.Name = "grpBillSummary"
        Me.grpBillSummary.Size = New System.Drawing.Size(472, 159)
        Me.grpBillSummary.TabIndex = 25
        Me.grpBillSummary.TabStop = False
        Me.grpBillSummary.Text = "Summary"
        '
        'txtSalesReturnAmount
        '
        Me.txtSalesReturnAmount.BackColor = System.Drawing.Color.White
        Me.txtSalesReturnAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesReturnAmount.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesReturnAmount.ForeColor = System.Drawing.Color.Black
        Me.txtSalesReturnAmount.Location = New System.Drawing.Point(213, 13)
        Me.txtSalesReturnAmount.MaxLength = 15
        Me.txtSalesReturnAmount.Name = "txtSalesReturnAmount"
        Me.txtSalesReturnAmount.Required = False
        Me.txtSalesReturnAmount.ShowErrorIcon = True
        Me.txtSalesReturnAmount.Size = New System.Drawing.Size(66, 20)
        Me.txtSalesReturnAmount.TabIndex = 243
        Me.txtSalesReturnAmount.TabStop = False
        Me.txtSalesReturnAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSalesReturnAmount.TextBox = ""
        Me.txtSalesReturnAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        Me.txtSalesReturnAmount.Visible = False
        '
        'cmbSalesType
        '
        Me.cmbSalesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSalesType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSalesType.FormattingEnabled = True
        Me.cmbSalesType.Items.AddRange(New Object() {"Cash", "Credit", "Card"})
        Me.cmbSalesType.Location = New System.Drawing.Point(339, 128)
        Me.cmbSalesType.Name = "cmbSalesType"
        Me.cmbSalesType.Size = New System.Drawing.Size(94, 21)
        Me.cmbSalesType.TabIndex = 241
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label22.Location = New System.Drawing.Point(240, 132)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(78, 13)
        Me.Label22.TabIndex = 242
        Me.Label22.Text = "Sales Type"
        '
        'cmbInvoiceType
        '
        Me.cmbInvoiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbInvoiceType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbInvoiceType.FormattingEnabled = True
        Me.cmbInvoiceType.Items.AddRange(New Object() {"Retail", "Tax", "Service"})
        Me.cmbInvoiceType.Location = New System.Drawing.Point(339, 105)
        Me.cmbInvoiceType.Name = "cmbInvoiceType"
        Me.cmbInvoiceType.Size = New System.Drawing.Size(95, 21)
        Me.cmbInvoiceType.TabIndex = 239
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label43.Location = New System.Drawing.Point(226, 109)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(92, 13)
        Me.Label43.TabIndex = 240
        Me.Label43.Text = "Invoice Type"
        '
        'pnlServiceTax
        '
        Me.pnlServiceTax.Controls.Add(Me.Label44)
        Me.pnlServiceTax.Controls.Add(Me.Label45)
        Me.pnlServiceTax.Controls.Add(Me.txtHigherCessPercentage)
        Me.pnlServiceTax.Controls.Add(Me.txtHigherCessAmount)
        Me.pnlServiceTax.Controls.Add(Me.Label40)
        Me.pnlServiceTax.Controls.Add(Me.Label42)
        Me.pnlServiceTax.Controls.Add(Me.txtCessPercentage)
        Me.pnlServiceTax.Controls.Add(Me.txtCessAmount)
        Me.pnlServiceTax.Controls.Add(Me.Label38)
        Me.pnlServiceTax.Controls.Add(Me.Label39)
        Me.pnlServiceTax.Controls.Add(Me.txtServiceTaxPercentage)
        Me.pnlServiceTax.Controls.Add(Me.txtServiceTaxAmount)
        Me.pnlServiceTax.Location = New System.Drawing.Point(450, 74)
        Me.pnlServiceTax.Name = "pnlServiceTax"
        Me.pnlServiceTax.Size = New System.Drawing.Size(224, 66)
        Me.pnlServiceTax.TabIndex = 229
        Me.pnlServiceTax.Visible = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label44.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label44.Location = New System.Drawing.Point(109, 45)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(14, 17)
        Me.Label44.TabIndex = 177
        Me.Label44.Text = "`"
        Me.Label44.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label45.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label45.Location = New System.Drawing.Point(22, 47)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(84, 13)
        Me.Label45.TabIndex = 176
        Me.Label45.Text = "Higher Cess"
        '
        'txtHigherCessPercentage
        '
        Me.txtHigherCessPercentage.BackColor = System.Drawing.Color.White
        Me.txtHigherCessPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHigherCessPercentage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtHigherCessPercentage.ForeColor = System.Drawing.Color.Black
        Me.txtHigherCessPercentage.Location = New System.Drawing.Point(129, 44)
        Me.txtHigherCessPercentage.MaxLength = 15
        Me.txtHigherCessPercentage.Name = "txtHigherCessPercentage"
        Me.txtHigherCessPercentage.Required = False
        Me.txtHigherCessPercentage.ShowErrorIcon = False
        Me.txtHigherCessPercentage.Size = New System.Drawing.Size(33, 19)
        Me.txtHigherCessPercentage.TabIndex = 174
        Me.txtHigherCessPercentage.TabStop = False
        Me.txtHigherCessPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtHigherCessPercentage.TextBox = ""
        Me.txtHigherCessPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtHigherCessAmount
        '
        Me.txtHigherCessAmount.BackColor = System.Drawing.Color.White
        Me.txtHigherCessAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHigherCessAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtHigherCessAmount.ForeColor = System.Drawing.Color.Black
        Me.txtHigherCessAmount.Location = New System.Drawing.Point(164, 44)
        Me.txtHigherCessAmount.MaxLength = 15
        Me.txtHigherCessAmount.Name = "txtHigherCessAmount"
        Me.txtHigherCessAmount.ReadOnly = True
        Me.txtHigherCessAmount.Required = False
        Me.txtHigherCessAmount.ShowErrorIcon = True
        Me.txtHigherCessAmount.Size = New System.Drawing.Size(79, 19)
        Me.txtHigherCessAmount.TabIndex = 175
        Me.txtHigherCessAmount.TabStop = False
        Me.txtHigherCessAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtHigherCessAmount.TextBox = ""
        Me.txtHigherCessAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label40.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label40.Location = New System.Drawing.Point(109, 24)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(14, 17)
        Me.Label40.TabIndex = 173
        Me.Label40.Text = "`"
        Me.Label40.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label42.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label42.Location = New System.Drawing.Point(37, 26)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(69, 13)
        Me.Label42.TabIndex = 172
        Me.Label42.Text = "Edu. Cess"
        '
        'txtCessPercentage
        '
        Me.txtCessPercentage.BackColor = System.Drawing.Color.White
        Me.txtCessPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCessPercentage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtCessPercentage.ForeColor = System.Drawing.Color.Black
        Me.txtCessPercentage.Location = New System.Drawing.Point(129, 23)
        Me.txtCessPercentage.MaxLength = 15
        Me.txtCessPercentage.Name = "txtCessPercentage"
        Me.txtCessPercentage.Required = False
        Me.txtCessPercentage.ShowErrorIcon = False
        Me.txtCessPercentage.Size = New System.Drawing.Size(33, 19)
        Me.txtCessPercentage.TabIndex = 170
        Me.txtCessPercentage.TabStop = False
        Me.txtCessPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCessPercentage.TextBox = ""
        Me.txtCessPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCessAmount
        '
        Me.txtCessAmount.BackColor = System.Drawing.Color.White
        Me.txtCessAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCessAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtCessAmount.ForeColor = System.Drawing.Color.Black
        Me.txtCessAmount.Location = New System.Drawing.Point(164, 23)
        Me.txtCessAmount.MaxLength = 15
        Me.txtCessAmount.Name = "txtCessAmount"
        Me.txtCessAmount.ReadOnly = True
        Me.txtCessAmount.Required = False
        Me.txtCessAmount.ShowErrorIcon = True
        Me.txtCessAmount.Size = New System.Drawing.Size(79, 19)
        Me.txtCessAmount.TabIndex = 171
        Me.txtCessAmount.TabStop = False
        Me.txtCessAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCessAmount.TextBox = ""
        Me.txtCessAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label38.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label38.Location = New System.Drawing.Point(109, 4)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(14, 17)
        Me.Label38.TabIndex = 169
        Me.Label38.Text = "`"
        Me.Label38.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label39.Location = New System.Drawing.Point(22, 6)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(84, 13)
        Me.Label39.TabIndex = 168
        Me.Label39.Text = "Service Tax"
        '
        'txtServiceTaxPercentage
        '
        Me.txtServiceTaxPercentage.BackColor = System.Drawing.Color.White
        Me.txtServiceTaxPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtServiceTaxPercentage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtServiceTaxPercentage.ForeColor = System.Drawing.Color.Black
        Me.txtServiceTaxPercentage.Location = New System.Drawing.Point(129, 3)
        Me.txtServiceTaxPercentage.MaxLength = 15
        Me.txtServiceTaxPercentage.Name = "txtServiceTaxPercentage"
        Me.txtServiceTaxPercentage.Required = False
        Me.txtServiceTaxPercentage.ShowErrorIcon = False
        Me.txtServiceTaxPercentage.Size = New System.Drawing.Size(33, 19)
        Me.txtServiceTaxPercentage.TabIndex = 166
        Me.txtServiceTaxPercentage.TabStop = False
        Me.txtServiceTaxPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtServiceTaxPercentage.TextBox = ""
        Me.txtServiceTaxPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtServiceTaxAmount
        '
        Me.txtServiceTaxAmount.BackColor = System.Drawing.Color.White
        Me.txtServiceTaxAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtServiceTaxAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtServiceTaxAmount.ForeColor = System.Drawing.Color.Black
        Me.txtServiceTaxAmount.Location = New System.Drawing.Point(164, 3)
        Me.txtServiceTaxAmount.MaxLength = 15
        Me.txtServiceTaxAmount.Name = "txtServiceTaxAmount"
        Me.txtServiceTaxAmount.ReadOnly = True
        Me.txtServiceTaxAmount.Required = False
        Me.txtServiceTaxAmount.ShowErrorIcon = True
        Me.txtServiceTaxAmount.Size = New System.Drawing.Size(79, 19)
        Me.txtServiceTaxAmount.TabIndex = 167
        Me.txtServiceTaxAmount.TabStop = False
        Me.txtServiceTaxAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtServiceTaxAmount.TextBox = ""
        Me.txtServiceTaxAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label37.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label37.Location = New System.Drawing.Point(321, 60)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(14, 17)
        Me.Label37.TabIndex = 222
        Me.Label37.Text = "`"
        Me.Label37.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label36.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label36.Location = New System.Drawing.Point(321, 37)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(14, 17)
        Me.Label36.TabIndex = 221
        Me.Label36.Text = "`"
        Me.Label36.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtOutStandingAmount
        '
        Me.txtOutStandingAmount.BackColor = System.Drawing.Color.White
        Me.txtOutStandingAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutStandingAmount.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.txtOutStandingAmount.ForeColor = System.Drawing.Color.Black
        Me.txtOutStandingAmount.Location = New System.Drawing.Point(341, 57)
        Me.txtOutStandingAmount.MaxLength = 15
        Me.txtOutStandingAmount.Name = "txtOutStandingAmount"
        Me.txtOutStandingAmount.Required = False
        Me.txtOutStandingAmount.ShowErrorIcon = True
        Me.txtOutStandingAmount.Size = New System.Drawing.Size(93, 22)
        Me.txtOutStandingAmount.TabIndex = 219
        Me.txtOutStandingAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtOutStandingAmount.TextBox = ""
        Me.txtOutStandingAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label34.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label34.Location = New System.Drawing.Point(230, 62)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(90, 13)
        Me.Label34.TabIndex = 220
        Me.Label34.Text = "Out Standing"
        '
        'txtReceivedAmount
        '
        Me.txtReceivedAmount.BackColor = System.Drawing.Color.White
        Me.txtReceivedAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReceivedAmount.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.txtReceivedAmount.ForeColor = System.Drawing.Color.Black
        Me.txtReceivedAmount.Location = New System.Drawing.Point(341, 34)
        Me.txtReceivedAmount.MaxLength = 15
        Me.txtReceivedAmount.Name = "txtReceivedAmount"
        Me.txtReceivedAmount.Required = False
        Me.txtReceivedAmount.ShowErrorIcon = True
        Me.txtReceivedAmount.Size = New System.Drawing.Size(93, 22)
        Me.txtReceivedAmount.TabIndex = 217
        Me.txtReceivedAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtReceivedAmount.TextBox = ""
        Me.txtReceivedAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label35.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label35.Location = New System.Drawing.Point(254, 39)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(66, 13)
        Me.Label35.TabIndex = 218
        Me.Label35.Text = "Received"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(321, 14)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(14, 17)
        Me.Label12.TabIndex = 216
        Me.Label12.Text = "`"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label29.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label29.Location = New System.Drawing.Point(291, 16)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(29, 13)
        Me.Label29.TabIndex = 215
        Me.Label29.Text = "Net"
        '
        'txtNetBillAmount
        '
        Me.txtNetBillAmount.BackColor = System.Drawing.Color.Black
        Me.txtNetBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNetBillAmount.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.txtNetBillAmount.ForeColor = System.Drawing.Color.Yellow
        Me.txtNetBillAmount.Location = New System.Drawing.Point(341, 11)
        Me.txtNetBillAmount.MaxLength = 15
        Me.txtNetBillAmount.Name = "txtNetBillAmount"
        Me.txtNetBillAmount.ReadOnly = True
        Me.txtNetBillAmount.Size = New System.Drawing.Size(93, 22)
        Me.txtNetBillAmount.TabIndex = 214
        Me.txtNetBillAmount.TabStop = False
        Me.txtNetBillAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(94, 141)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(16, 16)
        Me.Label9.TabIndex = 153
        Me.Label9.Text = "`"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtAdditionalAmount
        '
        Me.txtAdditionalAmount.BackColor = System.Drawing.Color.White
        Me.txtAdditionalAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdditionalAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtAdditionalAmount.ForeColor = System.Drawing.Color.Black
        Me.txtAdditionalAmount.Location = New System.Drawing.Point(115, 140)
        Me.txtAdditionalAmount.MaxLength = 15
        Me.txtAdditionalAmount.Name = "txtAdditionalAmount"
        Me.txtAdditionalAmount.Required = False
        Me.txtAdditionalAmount.ShowErrorIcon = True
        Me.txtAdditionalAmount.Size = New System.Drawing.Size(74, 19)
        Me.txtAdditionalAmount.TabIndex = 41
        Me.txtAdditionalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAdditionalAmount.TextBox = ""
        Me.txtAdditionalAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label24.Location = New System.Drawing.Point(18, 143)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(73, 13)
        Me.Label24.TabIndex = 152
        Me.Label24.Text = "Additional"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label18.Location = New System.Drawing.Point(94, 120)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(14, 17)
        Me.Label18.TabIndex = 150
        Me.Label18.Text = "`"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label19.Location = New System.Drawing.Point(37, 122)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(54, 13)
        Me.Label19.TabIndex = 149
        Me.Label19.Text = "Freight"
        '
        'txtFreightPercentage
        '
        Me.txtFreightPercentage.BackColor = System.Drawing.Color.White
        Me.txtFreightPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFreightPercentage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtFreightPercentage.ForeColor = System.Drawing.Color.Black
        Me.txtFreightPercentage.Location = New System.Drawing.Point(115, 119)
        Me.txtFreightPercentage.MaxLength = 15
        Me.txtFreightPercentage.Name = "txtFreightPercentage"
        Me.txtFreightPercentage.Required = False
        Me.txtFreightPercentage.ShowErrorIcon = True
        Me.txtFreightPercentage.Size = New System.Drawing.Size(33, 19)
        Me.txtFreightPercentage.TabIndex = 39
        Me.txtFreightPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtFreightPercentage.TextBox = ""
        Me.txtFreightPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtFreightAmount
        '
        Me.txtFreightAmount.BackColor = System.Drawing.Color.White
        Me.txtFreightAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFreightAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtFreightAmount.ForeColor = System.Drawing.Color.Black
        Me.txtFreightAmount.Location = New System.Drawing.Point(153, 119)
        Me.txtFreightAmount.MaxLength = 15
        Me.txtFreightAmount.Name = "txtFreightAmount"
        Me.txtFreightAmount.Required = False
        Me.txtFreightAmount.ShowErrorIcon = True
        Me.txtFreightAmount.Size = New System.Drawing.Size(70, 19)
        Me.txtFreightAmount.TabIndex = 40
        Me.txtFreightAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtFreightAmount.TextBox = ""
        Me.txtFreightAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label16.Location = New System.Drawing.Point(94, 99)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(14, 17)
        Me.Label16.TabIndex = 146
        Me.Label16.Text = "`"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label17.Location = New System.Drawing.Point(47, 101)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(38, 13)
        Me.Label17.TabIndex = 145
        Me.Label17.Text = "IGST"
        '
        'txtCSTPercentage
        '
        Me.txtCSTPercentage.BackColor = System.Drawing.Color.White
        Me.txtCSTPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCSTPercentage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtCSTPercentage.ForeColor = System.Drawing.Color.Black
        Me.txtCSTPercentage.Location = New System.Drawing.Point(115, 98)
        Me.txtCSTPercentage.MaxLength = 15
        Me.txtCSTPercentage.Name = "txtCSTPercentage"
        Me.txtCSTPercentage.Required = False
        Me.txtCSTPercentage.ShowErrorIcon = False
        Me.txtCSTPercentage.Size = New System.Drawing.Size(33, 19)
        Me.txtCSTPercentage.TabIndex = 37
        Me.txtCSTPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCSTPercentage.TextBox = ""
        Me.txtCSTPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCSTAmount
        '
        Me.txtCSTAmount.BackColor = System.Drawing.Color.White
        Me.txtCSTAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCSTAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtCSTAmount.ForeColor = System.Drawing.Color.Black
        Me.txtCSTAmount.Location = New System.Drawing.Point(153, 98)
        Me.txtCSTAmount.MaxLength = 15
        Me.txtCSTAmount.Name = "txtCSTAmount"
        Me.txtCSTAmount.Required = False
        Me.txtCSTAmount.ShowErrorIcon = True
        Me.txtCSTAmount.Size = New System.Drawing.Size(70, 19)
        Me.txtCSTAmount.TabIndex = 38
        Me.txtCSTAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCSTAmount.TextBox = ""
        Me.txtCSTAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(94, 78)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(14, 17)
        Me.Label14.TabIndex = 142
        Me.Label14.Text = "`"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(47, 80)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(40, 13)
        Me.Label15.TabIndex = 141
        Me.Label15.Text = "CGST"
        '
        'txtAddVATPercentage
        '
        Me.txtAddVATPercentage.BackColor = System.Drawing.Color.White
        Me.txtAddVATPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddVATPercentage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtAddVATPercentage.ForeColor = System.Drawing.Color.Black
        Me.txtAddVATPercentage.Location = New System.Drawing.Point(115, 77)
        Me.txtAddVATPercentage.MaxLength = 15
        Me.txtAddVATPercentage.Name = "txtAddVATPercentage"
        Me.txtAddVATPercentage.Required = False
        Me.txtAddVATPercentage.ShowErrorIcon = False
        Me.txtAddVATPercentage.Size = New System.Drawing.Size(33, 19)
        Me.txtAddVATPercentage.TabIndex = 35
        Me.txtAddVATPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddVATPercentage.TextBox = ""
        Me.txtAddVATPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtAddVATAmount
        '
        Me.txtAddVATAmount.BackColor = System.Drawing.Color.White
        Me.txtAddVATAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddVATAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtAddVATAmount.ForeColor = System.Drawing.Color.Black
        Me.txtAddVATAmount.Location = New System.Drawing.Point(153, 77)
        Me.txtAddVATAmount.MaxLength = 15
        Me.txtAddVATAmount.Name = "txtAddVATAmount"
        Me.txtAddVATAmount.Required = False
        Me.txtAddVATAmount.ShowErrorIcon = True
        Me.txtAddVATAmount.Size = New System.Drawing.Size(70, 19)
        Me.txtAddVATAmount.TabIndex = 36
        Me.txtAddVATAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddVATAmount.TextBox = ""
        Me.txtAddVATAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(94, 57)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(14, 17)
        Me.Label2.TabIndex = 138
        Me.Label2.Text = "`"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(47, 59)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 13)
        Me.Label3.TabIndex = 137
        Me.Label3.Text = "SGST"
        '
        'txtVATPercentage
        '
        Me.txtVATPercentage.BackColor = System.Drawing.Color.White
        Me.txtVATPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVATPercentage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtVATPercentage.ForeColor = System.Drawing.Color.Black
        Me.txtVATPercentage.Location = New System.Drawing.Point(115, 56)
        Me.txtVATPercentage.MaxLength = 15
        Me.txtVATPercentage.Name = "txtVATPercentage"
        Me.txtVATPercentage.Required = False
        Me.txtVATPercentage.ShowErrorIcon = False
        Me.txtVATPercentage.Size = New System.Drawing.Size(33, 19)
        Me.txtVATPercentage.TabIndex = 33
        Me.txtVATPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVATPercentage.TextBox = ""
        Me.txtVATPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtVATAmount
        '
        Me.txtVATAmount.BackColor = System.Drawing.Color.White
        Me.txtVATAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVATAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtVATAmount.ForeColor = System.Drawing.Color.Black
        Me.txtVATAmount.Location = New System.Drawing.Point(153, 56)
        Me.txtVATAmount.MaxLength = 15
        Me.txtVATAmount.Name = "txtVATAmount"
        Me.txtVATAmount.Required = False
        Me.txtVATAmount.ShowErrorIcon = True
        Me.txtVATAmount.Size = New System.Drawing.Size(70, 19)
        Me.txtVATAmount.TabIndex = 34
        Me.txtVATAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVATAmount.TextBox = ""
        Me.txtVATAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label20.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label20.Location = New System.Drawing.Point(340, 83)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(14, 17)
        Me.Label20.TabIndex = 130
        Me.Label20.Text = "`"
        Me.Label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtRoundOffAmount
        '
        Me.txtRoundOffAmount.BackColor = System.Drawing.Color.White
        Me.txtRoundOffAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRoundOffAmount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtRoundOffAmount.ForeColor = System.Drawing.Color.Black
        Me.txtRoundOffAmount.Location = New System.Drawing.Point(360, 82)
        Me.txtRoundOffAmount.MaxLength = 15
        Me.txtRoundOffAmount.Name = "txtRoundOffAmount"
        Me.txtRoundOffAmount.ReadOnly = True
        Me.txtRoundOffAmount.Required = False
        Me.txtRoundOffAmount.ShowErrorIcon = True
        Me.txtRoundOffAmount.Size = New System.Drawing.Size(74, 19)
        Me.txtRoundOffAmount.TabIndex = 42
        Me.txtRoundOffAmount.TabStop = False
        Me.txtRoundOffAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRoundOffAmount.TextBox = ""
        Me.txtRoundOffAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label30.Location = New System.Drawing.Point(230, 85)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(109, 13)
        Me.Label30.TabIndex = 128
        Me.Label30.Text = "Round Off (+/-)"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(94, 36)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(14, 17)
        Me.Label13.TabIndex = 124
        Me.Label13.Text = "`"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label23.Location = New System.Drawing.Point(28, 38)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(63, 13)
        Me.Label23.TabIndex = 120
        Me.Label23.Text = "Discount"
        '
        'txtFinalDiscountPercentage
        '
        Me.txtFinalDiscountPercentage.BackColor = System.Drawing.Color.White
        Me.txtFinalDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFinalDiscountPercentage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtFinalDiscountPercentage.ForeColor = System.Drawing.Color.Black
        Me.txtFinalDiscountPercentage.Location = New System.Drawing.Point(115, 35)
        Me.txtFinalDiscountPercentage.MaxLength = 15
        Me.txtFinalDiscountPercentage.Name = "txtFinalDiscountPercentage"
        Me.txtFinalDiscountPercentage.Required = False
        Me.txtFinalDiscountPercentage.ShowErrorIcon = True
        Me.txtFinalDiscountPercentage.Size = New System.Drawing.Size(33, 19)
        Me.txtFinalDiscountPercentage.TabIndex = 31
        Me.txtFinalDiscountPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtFinalDiscountPercentage.TextBox = ""
        Me.txtFinalDiscountPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtFinalDiscount
        '
        Me.txtFinalDiscount.BackColor = System.Drawing.Color.White
        Me.txtFinalDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFinalDiscount.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtFinalDiscount.ForeColor = System.Drawing.Color.Black
        Me.txtFinalDiscount.Location = New System.Drawing.Point(153, 35)
        Me.txtFinalDiscount.MaxLength = 15
        Me.txtFinalDiscount.Name = "txtFinalDiscount"
        Me.txtFinalDiscount.Required = False
        Me.txtFinalDiscount.ShowErrorIcon = True
        Me.txtFinalDiscount.Size = New System.Drawing.Size(70, 19)
        Me.txtFinalDiscount.TabIndex = 32
        Me.txtFinalDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtFinalDiscount.TextBox = ""
        Me.txtFinalDiscount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(94, 15)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(16, 16)
        Me.Label4.TabIndex = 117
        Me.Label4.Text = "`"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtGrossAmount
        '
        Me.txtGrossAmount.BackColor = System.Drawing.Color.White
        Me.txtGrossAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGrossAmount.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtGrossAmount.ForeColor = System.Drawing.Color.Black
        Me.txtGrossAmount.Location = New System.Drawing.Point(115, 13)
        Me.txtGrossAmount.MaxLength = 15
        Me.txtGrossAmount.Name = "txtGrossAmount"
        Me.txtGrossAmount.Required = False
        Me.txtGrossAmount.ShowErrorIcon = True
        Me.txtGrossAmount.Size = New System.Drawing.Size(92, 20)
        Me.txtGrossAmount.TabIndex = 30
        Me.txtGrossAmount.TabStop = False
        Me.txtGrossAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtGrossAmount.TextBox = ""
        Me.txtGrossAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(47, 17)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(44, 13)
        Me.Label10.TabIndex = 115
        Me.Label10.Text = "Gross"
        '
        'grpBillDetail
        '
        Me.grpBillDetail.BackColor = System.Drawing.Color.LightGray
        Me.grpBillDetail.Controls.Add(Me.txtNo)
        Me.grpBillDetail.Controls.Add(Me.dtpBillDate)
        Me.grpBillDetail.Controls.Add(Me.Label33)
        Me.grpBillDetail.Controls.Add(Me.txtJobOrderNo)
        Me.grpBillDetail.Controls.Add(Me.Label31)
        Me.grpBillDetail.Controls.Add(Me.txtDocumentNo)
        Me.grpBillDetail.Controls.Add(Me.txtEstimate)
        Me.grpBillDetail.Controls.Add(Me.Label27)
        Me.grpBillDetail.Controls.Add(Me.Label1)
        Me.grpBillDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpBillDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpBillDetail.Location = New System.Drawing.Point(385, -5)
        Me.grpBillDetail.Margin = New System.Windows.Forms.Padding(0)
        Me.grpBillDetail.Name = "grpBillDetail"
        Me.grpBillDetail.Padding = New System.Windows.Forms.Padding(0)
        Me.grpBillDetail.Size = New System.Drawing.Size(491, 64)
        Me.grpBillDetail.TabIndex = 3
        Me.grpBillDetail.TabStop = False
        '
        'txtNo
        '
        Me.txtNo.BackColor = System.Drawing.Color.White
        Me.txtNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.txtNo.ForeColor = System.Drawing.Color.Red
        Me.txtNo.Location = New System.Drawing.Point(83, 35)
        Me.txtNo.MaxLength = 15
        Me.txtNo.Name = "txtNo"
        Me.txtNo.Required = False
        Me.txtNo.ShowErrorIcon = True
        Me.txtNo.Size = New System.Drawing.Size(85, 22)
        Me.txtNo.TabIndex = 8
        Me.txtNo.TextBox = ""
        Me.txtNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dtpBillDate
        '
        Me.dtpBillDate.Location = New System.Drawing.Point(83, 10)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.Size = New System.Drawing.Size(134, 21)
        Me.dtpBillDate.TabIndex = 7
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label33.Location = New System.Drawing.Point(8, 42)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(65, 13)
        Me.Label33.TabIndex = 209
        Me.Label33.Text = "Order No"
        '
        'txtJobOrderNo
        '
        Me.txtJobOrderNo.BackColor = System.Drawing.Color.White
        Me.txtJobOrderNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobOrderNo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobOrderNo.ForeColor = System.Drawing.Color.Red
        Me.txtJobOrderNo.Location = New System.Drawing.Point(171, 35)
        Me.txtJobOrderNo.MaxLength = 15
        Me.txtJobOrderNo.Name = "txtJobOrderNo"
        Me.txtJobOrderNo.Required = False
        Me.txtJobOrderNo.ShowErrorIcon = True
        Me.txtJobOrderNo.Size = New System.Drawing.Size(38, 22)
        Me.txtJobOrderNo.TabIndex = 10
        Me.txtJobOrderNo.TextBox = ""
        Me.txtJobOrderNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        Me.txtJobOrderNo.Visible = False
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label31.Location = New System.Drawing.Point(242, 17)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(48, 13)
        Me.Label31.TabIndex = 203
        Me.Label31.Text = "Bill No"
        '
        'txtDocumentNo
        '
        Me.txtDocumentNo.BackColor = System.Drawing.Color.White
        Me.txtDocumentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDocumentNo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.txtDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.txtDocumentNo.Location = New System.Drawing.Point(305, 12)
        Me.txtDocumentNo.MaxLength = 15
        Me.txtDocumentNo.Name = "txtDocumentNo"
        Me.txtDocumentNo.Required = False
        Me.txtDocumentNo.ShowErrorIcon = True
        Me.txtDocumentNo.Size = New System.Drawing.Size(80, 22)
        Me.txtDocumentNo.TabIndex = 81
        Me.txtDocumentNo.TabStop = False
        Me.txtDocumentNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtDocumentNo.TextBox = ""
        Me.txtDocumentNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtEstimate
        '
        Me.txtEstimate.BackColor = System.Drawing.Color.White
        Me.txtEstimate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEstimate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEstimate.Location = New System.Drawing.Point(305, 38)
        Me.txtEstimate.MaxLength = 50
        Me.txtEstimate.Name = "txtEstimate"
        Me.txtEstimate.Required = False
        Me.txtEstimate.ShowErrorIcon = True
        Me.txtEstimate.Size = New System.Drawing.Size(80, 21)
        Me.txtEstimate.TabIndex = 9
        Me.txtEstimate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtEstimate.TextBox = ""
        Me.txtEstimate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(218, 41)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(81, 13)
        Me.Label27.TabIndex = 199
        Me.Label27.Text = "Voucher No"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(8, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 13)
        Me.Label1.TabIndex = 187
        Me.Label1.Text = "Bill Date"
        '
        'grpCustomer
        '
        Me.grpCustomer.Controls.Add(Me.btnsupp)
        Me.grpCustomer.Controls.Add(Me.txtSupplier)
        Me.grpCustomer.Controls.Add(Me.Label11)
        Me.grpCustomer.Controls.Add(Me.btnShowAddress)
        Me.grpCustomer.Controls.Add(Me.cmbCompany)
        Me.grpCustomer.Controls.Add(Me.lblCustomerBalance)
        Me.grpCustomer.Controls.Add(Me.txtCustomer)
        Me.grpCustomer.Controls.Add(Me.Label7)
        Me.grpCustomer.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpCustomer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpCustomer.Location = New System.Drawing.Point(2, -5)
        Me.grpCustomer.Margin = New System.Windows.Forms.Padding(0)
        Me.grpCustomer.Name = "grpCustomer"
        Me.grpCustomer.Padding = New System.Windows.Forms.Padding(0)
        Me.grpCustomer.Size = New System.Drawing.Size(378, 83)
        Me.grpCustomer.TabIndex = 1
        Me.grpCustomer.TabStop = False
        '
        'btnsupp
        '
        Me.btnsupp.AutoSize = True
        Me.btnsupp.BackgroundImage = Global.GUI.My.Resources.Resources.Address
        Me.btnsupp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnsupp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsupp.Location = New System.Drawing.Point(345, 58)
        Me.btnsupp.Name = "btnsupp"
        Me.btnsupp.Size = New System.Drawing.Size(26, 23)
        Me.btnsupp.TabIndex = 206
        Me.btnsupp.UseVisualStyleBackColor = True
        '
        'txtSupplier
        '
        Me.txtSupplier.BackColor = System.Drawing.Color.White
        Me.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplier.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplier.Location = New System.Drawing.Point(80, 59)
        Me.txtSupplier.MaxLength = 50
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Required = False
        Me.txtSupplier.ShowErrorIcon = True
        Me.txtSupplier.Size = New System.Drawing.Size(266, 21)
        Me.txtSupplier.TabIndex = 6
        Me.txtSupplier.TextBox = ""
        Me.txtSupplier.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(5, 63)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(61, 13)
        Me.Label11.TabIndex = 205
        Me.Label11.Text = "Supplier"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnShowAddress
        '
        Me.btnShowAddress.AutoSize = True
        Me.btnShowAddress.BackgroundImage = Global.GUI.My.Resources.Resources.Address
        Me.btnShowAddress.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnShowAddress.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowAddress.Location = New System.Drawing.Point(345, 12)
        Me.btnShowAddress.Name = "btnShowAddress"
        Me.btnShowAddress.Size = New System.Drawing.Size(26, 23)
        Me.btnShowAddress.TabIndex = 203
        Me.btnShowAddress.UseVisualStyleBackColor = True
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(80, 35)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(291, 22)
        Me.cmbCompany.TabIndex = 202
        '
        'lblCustomerBalance
        '
        Me.lblCustomerBalance.AutoSize = True
        Me.lblCustomerBalance.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblCustomerBalance.ForeColor = System.Drawing.Color.Red
        Me.lblCustomerBalance.Location = New System.Drawing.Point(5, 39)
        Me.lblCustomerBalance.Name = "lblCustomerBalance"
        Me.lblCustomerBalance.Size = New System.Drawing.Size(48, 12)
        Me.lblCustomerBalance.TabIndex = 169
        Me.lblCustomerBalance.Text = "A/c Bal"
        Me.lblCustomerBalance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtCustomer
        '
        Me.txtCustomer.BackColor = System.Drawing.Color.White
        Me.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomer.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustomer.Location = New System.Drawing.Point(80, 13)
        Me.txtCustomer.MaxLength = 50
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Required = False
        Me.txtCustomer.ShowErrorIcon = True
        Me.txtCustomer.Size = New System.Drawing.Size(266, 21)
        Me.txtCustomer.TabIndex = 5
        Me.txtCustomer.TextBox = ""
        Me.txtCustomer.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(5, 17)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(69, 13)
        Me.Label7.TabIndex = 167
        Me.Label7.Text = "Customer"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'grpItemDetail
        '
        Me.grpItemDetail.BackColor = System.Drawing.Color.LightGray
        Me.grpItemDetail.Controls.Add(Me.Button3)
        Me.grpItemDetail.Controls.Add(Me.dgItemSummary)
        Me.grpItemDetail.Controls.Add(Me.txtItemNotes)
        Me.grpItemDetail.Controls.Add(Me.chkReturnItem)
        Me.grpItemDetail.Controls.Add(Me.lblStockQuantity)
        Me.grpItemDetail.Controls.Add(Me.cmbItemSearchBy)
        Me.grpItemDetail.Controls.Add(Me.txtAmount)
        Me.grpItemDetail.Controls.Add(Me.txtRate)
        Me.grpItemDetail.Controls.Add(Me.txtQuantity)
        Me.grpItemDetail.Controls.Add(Me.btnDetailAdd)
        Me.grpItemDetail.Controls.Add(Me.grpNormalCalculator)
        Me.grpItemDetail.Controls.Add(Me.dgSales)
        Me.grpItemDetail.Controls.Add(Me.btnDetailDelete)
        Me.grpItemDetail.Controls.Add(Me.txtItem)
        Me.grpItemDetail.Controls.Add(Me.btnItemHelp)
        Me.grpItemDetail.Controls.Add(Me.btnWithoutStockItemHelp)
        Me.grpItemDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpItemDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpItemDetail.Location = New System.Drawing.Point(2, 73)
        Me.grpItemDetail.Margin = New System.Windows.Forms.Padding(0)
        Me.grpItemDetail.Name = "grpItemDetail"
        Me.grpItemDetail.Size = New System.Drawing.Size(978, 313)
        Me.grpItemDetail.TabIndex = 12
        Me.grpItemDetail.TabStop = False
        '
        'Button3
        '
        Me.Button3.AutoSize = True
        Me.Button3.BackgroundImage = Global.GUI.My.Resources.Resources.Address
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Location = New System.Drawing.Point(320, 31)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(26, 23)
        Me.Button3.TabIndex = 206
        Me.Button3.UseVisualStyleBackColor = True
        '
        'dgItemSummary
        '
        Me.dgItemSummary.AllowUserToAddRows = False
        Me.dgItemSummary.AllowUserToDeleteRows = False
        Me.dgItemSummary.AllowUserToResizeRows = False
        Me.dgItemSummary.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgItemSummary.BackgroundColor = System.Drawing.Color.LightGray
        Me.dgItemSummary.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle46.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle46.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle46.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle46.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle46.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle46.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle46.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgItemSummary.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle46
        Me.dgItemSummary.ColumnHeadersHeight = 20
        Me.dgItemSummary.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn28, Me.DataGridViewButtonColumn2, Me.DataGridViewTextBoxColumn35})
        DataGridViewCellStyle52.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle52.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle52.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle52.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle52.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle52.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle52.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgItemSummary.DefaultCellStyle = DataGridViewCellStyle52
        Me.dgItemSummary.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgItemSummary.Location = New System.Drawing.Point(4, 276)
        Me.dgItemSummary.MultiSelect = False
        Me.dgItemSummary.Name = "dgItemSummary"
        Me.dgItemSummary.RowHeadersVisible = False
        DataGridViewCellStyle53.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle53.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle53.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle53.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle53.SelectionForeColor = System.Drawing.Color.White
        Me.dgItemSummary.RowsDefaultCellStyle = DataGridViewCellStyle53
        Me.dgItemSummary.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgItemSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgItemSummary.Size = New System.Drawing.Size(843, 22)
        Me.dgItemSummary.TabIndex = 205
        Me.dgItemSummary.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "RowStatus"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "No."
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 40
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "Code"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Visible = False
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = "HeaderCode"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Visible = False
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.HeaderText = ""
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Visible = False
        Me.DataGridViewTextBoxColumn5.Width = 10
        '
        'DataGridViewTextBoxColumn17
        '
        DataGridViewCellStyle47.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle47.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle47.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle47.Format = "N2"
        DataGridViewCellStyle47.NullValue = Nothing
        Me.DataGridViewTextBoxColumn17.DefaultCellStyle = DataGridViewCellStyle47
        Me.DataGridViewTextBoxColumn17.HeaderText = ""
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        Me.DataGridViewTextBoxColumn17.Width = 300
        '
        'DataGridViewTextBoxColumn21
        '
        DataGridViewCellStyle48.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle48.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle48.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle48.Format = "N2"
        DataGridViewCellStyle48.NullValue = Nothing
        Me.DataGridViewTextBoxColumn21.DefaultCellStyle = DataGridViewCellStyle48
        Me.DataGridViewTextBoxColumn21.HeaderText = ""
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        Me.DataGridViewTextBoxColumn21.Visible = False
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.HeaderText = ""
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'DataGridViewTextBoxColumn22
        '
        DataGridViewCellStyle49.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle49.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle49.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridViewTextBoxColumn22.DefaultCellStyle = DataGridViewCellStyle49
        Me.DataGridViewTextBoxColumn22.HeaderText = "rate"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.ReadOnly = True
        Me.DataGridViewTextBoxColumn22.Width = 140
        '
        'DataGridViewTextBoxColumn23
        '
        DataGridViewCellStyle50.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle50.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle50.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle50.Format = "N2"
        DataGridViewCellStyle50.NullValue = Nothing
        Me.DataGridViewTextBoxColumn23.DefaultCellStyle = DataGridViewCellStyle50
        Me.DataGridViewTextBoxColumn23.HeaderText = "amt"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        Me.DataGridViewTextBoxColumn23.Width = 150
        '
        'DataGridViewTextBoxColumn28
        '
        DataGridViewCellStyle51.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle51.Format = "N2"
        DataGridViewCellStyle51.NullValue = Nothing
        Me.DataGridViewTextBoxColumn28.DefaultCellStyle = DataGridViewCellStyle51
        Me.DataGridViewTextBoxColumn28.HeaderText = ""
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        Me.DataGridViewTextBoxColumn28.Visible = False
        Me.DataGridViewTextBoxColumn28.Width = 70
        '
        'DataGridViewButtonColumn2
        '
        Me.DataGridViewButtonColumn2.HeaderText = ""
        Me.DataGridViewButtonColumn2.Name = "DataGridViewButtonColumn2"
        Me.DataGridViewButtonColumn2.Text = "D"
        Me.DataGridViewButtonColumn2.ToolTipText = "Press To Delete Record"
        Me.DataGridViewButtonColumn2.UseColumnTextForButtonValue = True
        Me.DataGridViewButtonColumn2.Width = 20
        '
        'DataGridViewTextBoxColumn35
        '
        Me.DataGridViewTextBoxColumn35.HeaderText = "IsReturnItem"
        Me.DataGridViewTextBoxColumn35.Name = "DataGridViewTextBoxColumn35"
        Me.DataGridViewTextBoxColumn35.Visible = False
        '
        'txtItemNotes
        '
        Me.txtItemNotes.BackColor = System.Drawing.Color.White
        Me.txtItemNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemNotes.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtItemNotes.Location = New System.Drawing.Point(295, 9)
        Me.txtItemNotes.MaxLength = 100
        Me.txtItemNotes.Name = "txtItemNotes"
        Me.txtItemNotes.Required = False
        Me.txtItemNotes.ShowErrorIcon = True
        Me.txtItemNotes.Size = New System.Drawing.Size(288, 20)
        Me.txtItemNotes.TabIndex = 203
        Me.txtItemNotes.TabStop = False
        Me.txtItemNotes.TextBox = ""
        Me.txtItemNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        Me.txtItemNotes.Visible = False
        '
        'chkReturnItem
        '
        Me.chkReturnItem.AutoSize = True
        Me.chkReturnItem.ForeColor = System.Drawing.Color.Blue
        Me.chkReturnItem.Location = New System.Drawing.Point(185, 11)
        Me.chkReturnItem.Name = "chkReturnItem"
        Me.chkReturnItem.Size = New System.Drawing.Size(104, 17)
        Me.chkReturnItem.TabIndex = 197
        Me.chkReturnItem.TabStop = False
        Me.chkReturnItem.Text = "&Return Item"
        Me.chkReturnItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.chkReturnItem.UseVisualStyleBackColor = True
        '
        'lblStockQuantity
        '
        Me.lblStockQuantity.AutoSize = True
        Me.lblStockQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStockQuantity.ForeColor = System.Drawing.Color.Red
        Me.lblStockQuantity.Location = New System.Drawing.Point(443, 16)
        Me.lblStockQuantity.Name = "lblStockQuantity"
        Me.lblStockQuantity.Size = New System.Drawing.Size(0, 13)
        Me.lblStockQuantity.TabIndex = 196
        '
        'cmbItemSearchBy
        '
        Me.cmbItemSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbItemSearchBy.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbItemSearchBy.FormattingEnabled = True
        Me.cmbItemSearchBy.Items.AddRange(New Object() {"None", "Barcode", "Item Name", "Design No", "Lot No"})
        Me.cmbItemSearchBy.Location = New System.Drawing.Point(4, 9)
        Me.cmbItemSearchBy.Name = "cmbItemSearchBy"
        Me.cmbItemSearchBy.Size = New System.Drawing.Size(180, 21)
        Me.cmbItemSearchBy.TabIndex = 195
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.OldLace
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtAmount.ForeColor = System.Drawing.Color.Blue
        Me.txtAmount.Location = New System.Drawing.Point(605, 30)
        Me.txtAmount.MaxLength = 50
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Required = True
        Me.txtAmount.ShowErrorIcon = True
        Me.txtAmount.Size = New System.Drawing.Size(113, 20)
        Me.txtAmount.TabIndex = 24
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmount.TextBox = ""
        Me.txtAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtRate
        '
        Me.txtRate.BackColor = System.Drawing.Color.White
        Me.txtRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtRate.ForeColor = System.Drawing.Color.Blue
        Me.txtRate.Location = New System.Drawing.Point(485, 31)
        Me.txtRate.MaxLength = 50
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Required = False
        Me.txtRate.ShowErrorIcon = True
        Me.txtRate.Size = New System.Drawing.Size(118, 20)
        Me.txtRate.TabIndex = 20
        Me.txtRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRate.TextBox = ""
        Me.txtRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtQuantity
        '
        Me.txtQuantity.BackColor = System.Drawing.Color.White
        Me.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtQuantity.ForeColor = System.Drawing.Color.Blue
        Me.txtQuantity.Location = New System.Drawing.Point(347, 32)
        Me.txtQuantity.MaxLength = 50
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Required = False
        Me.txtQuantity.ShowErrorIcon = True
        Me.txtQuantity.Size = New System.Drawing.Size(103, 20)
        Me.txtQuantity.TabIndex = 18
        Me.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtQuantity.TextBox = ""
        Me.txtQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.AutoSize = True
        Me.btnDetailAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.Location = New System.Drawing.Point(722, 30)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(34, 22)
        Me.btnDetailAdd.TabIndex = 25
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        '
        'grpNormalCalculator
        '
        Me.grpNormalCalculator.Controls.Add(Me.btnNumCalOk)
        Me.grpNormalCalculator.Controls.Add(Me.btnNumCalClose)
        Me.grpNormalCalculator.Controls.Add(Me.Panel1)
        Me.grpNormalCalculator.Controls.Add(Me.btnNumCalRefresh)
        Me.grpNormalCalculator.Controls.Add(Me.txtCalculatorValue)
        Me.grpNormalCalculator.Controls.Add(Me.btnNumDecimal)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum0)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum9)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum8)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum7)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum6)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum5)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum4)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum3)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum2)
        Me.grpNormalCalculator.Controls.Add(Me.btnNum1)
        Me.grpNormalCalculator.Location = New System.Drawing.Point(383, 109)
        Me.grpNormalCalculator.Name = "grpNormalCalculator"
        Me.grpNormalCalculator.Size = New System.Drawing.Size(202, 163)
        Me.grpNormalCalculator.TabIndex = 148
        Me.grpNormalCalculator.TabStop = False
        Me.grpNormalCalculator.Text = "Calculator"
        Me.grpNormalCalculator.Visible = False
        '
        'btnNumCalOk
        '
        Me.btnNumCalOk.AutoSize = True
        Me.btnNumCalOk.BackgroundImage = Global.GUI.My.Resources.Resources.Correct
        Me.btnNumCalOk.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNumCalOk.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNumCalOk.Location = New System.Drawing.Point(155, 20)
        Me.btnNumCalOk.Name = "btnNumCalOk"
        Me.btnNumCalOk.Size = New System.Drawing.Size(40, 30)
        Me.btnNumCalOk.TabIndex = 45
        Me.btnNumCalOk.TabStop = False
        Me.btnNumCalOk.UseVisualStyleBackColor = True
        '
        'btnNumCalClose
        '
        Me.btnNumCalClose.AutoSize = True
        Me.btnNumCalClose.BackgroundImage = Global.GUI.My.Resources.Resources._exit
        Me.btnNumCalClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNumCalClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNumCalClose.Location = New System.Drawing.Point(155, 127)
        Me.btnNumCalClose.Name = "btnNumCalClose"
        Me.btnNumCalClose.Size = New System.Drawing.Size(40, 30)
        Me.btnNumCalClose.TabIndex = 44
        Me.btnNumCalClose.TabStop = False
        Me.btnNumCalClose.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Location = New System.Drawing.Point(147, 24)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1, 131)
        Me.Panel1.TabIndex = 22
        '
        'btnNumCalRefresh
        '
        Me.btnNumCalRefresh.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnNumCalRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNumCalRefresh.Font = New System.Drawing.Font("Verdana", 8.0!)
        Me.btnNumCalRefresh.Location = New System.Drawing.Point(155, 55)
        Me.btnNumCalRefresh.Name = "btnNumCalRefresh"
        Me.btnNumCalRefresh.Size = New System.Drawing.Size(40, 30)
        Me.btnNumCalRefresh.TabIndex = 21
        Me.btnNumCalRefresh.TabStop = False
        Me.btnNumCalRefresh.UseVisualStyleBackColor = True
        '
        'txtCalculatorValue
        '
        Me.txtCalculatorValue.BackColor = System.Drawing.Color.White
        Me.txtCalculatorValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCalculatorValue.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold)
        Me.txtCalculatorValue.ForeColor = System.Drawing.Color.Blue
        Me.txtCalculatorValue.HideSelection = False
        Me.txtCalculatorValue.Location = New System.Drawing.Point(7, 17)
        Me.txtCalculatorValue.MaxLength = 50
        Me.txtCalculatorValue.Name = "txtCalculatorValue"
        Me.txtCalculatorValue.Required = False
        Me.txtCalculatorValue.ShowErrorIcon = True
        Me.txtCalculatorValue.Size = New System.Drawing.Size(134, 24)
        Me.txtCalculatorValue.TabIndex = 20
        Me.txtCalculatorValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCalculatorValue.TextBox = ""
        Me.txtCalculatorValue.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnNumDecimal
        '
        Me.btnNumDecimal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNumDecimal.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNumDecimal.Location = New System.Drawing.Point(96, 130)
        Me.btnNumDecimal.Name = "btnNumDecimal"
        Me.btnNumDecimal.Size = New System.Drawing.Size(41, 30)
        Me.btnNumDecimal.TabIndex = 19
        Me.btnNumDecimal.TabStop = False
        Me.btnNumDecimal.Text = "."
        Me.btnNumDecimal.UseVisualStyleBackColor = True
        '
        'btnNum0
        '
        Me.btnNum0.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum0.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum0.Location = New System.Drawing.Point(54, 130)
        Me.btnNum0.Name = "btnNum0"
        Me.btnNum0.Size = New System.Drawing.Size(41, 30)
        Me.btnNum0.TabIndex = 18
        Me.btnNum0.TabStop = False
        Me.btnNum0.Text = "0"
        Me.btnNum0.UseVisualStyleBackColor = True
        '
        'btnNum9
        '
        Me.btnNum9.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum9.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum9.Location = New System.Drawing.Point(96, 100)
        Me.btnNum9.Name = "btnNum9"
        Me.btnNum9.Size = New System.Drawing.Size(41, 30)
        Me.btnNum9.TabIndex = 17
        Me.btnNum9.TabStop = False
        Me.btnNum9.Text = "9"
        Me.btnNum9.UseVisualStyleBackColor = True
        '
        'btnNum8
        '
        Me.btnNum8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum8.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum8.Location = New System.Drawing.Point(54, 100)
        Me.btnNum8.Name = "btnNum8"
        Me.btnNum8.Size = New System.Drawing.Size(41, 30)
        Me.btnNum8.TabIndex = 16
        Me.btnNum8.TabStop = False
        Me.btnNum8.Text = "8"
        Me.btnNum8.UseVisualStyleBackColor = True
        '
        'btnNum7
        '
        Me.btnNum7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum7.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum7.Location = New System.Drawing.Point(12, 100)
        Me.btnNum7.Name = "btnNum7"
        Me.btnNum7.Size = New System.Drawing.Size(41, 30)
        Me.btnNum7.TabIndex = 15
        Me.btnNum7.TabStop = False
        Me.btnNum7.Text = "7"
        Me.btnNum7.UseVisualStyleBackColor = True
        '
        'btnNum6
        '
        Me.btnNum6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum6.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum6.Location = New System.Drawing.Point(96, 71)
        Me.btnNum6.Name = "btnNum6"
        Me.btnNum6.Size = New System.Drawing.Size(41, 30)
        Me.btnNum6.TabIndex = 14
        Me.btnNum6.TabStop = False
        Me.btnNum6.Text = "6"
        Me.btnNum6.UseVisualStyleBackColor = True
        '
        'btnNum5
        '
        Me.btnNum5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum5.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum5.Location = New System.Drawing.Point(54, 71)
        Me.btnNum5.Name = "btnNum5"
        Me.btnNum5.Size = New System.Drawing.Size(41, 30)
        Me.btnNum5.TabIndex = 13
        Me.btnNum5.TabStop = False
        Me.btnNum5.Text = "5"
        Me.btnNum5.UseVisualStyleBackColor = True
        '
        'btnNum4
        '
        Me.btnNum4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum4.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum4.Location = New System.Drawing.Point(12, 71)
        Me.btnNum4.Name = "btnNum4"
        Me.btnNum4.Size = New System.Drawing.Size(41, 30)
        Me.btnNum4.TabIndex = 12
        Me.btnNum4.TabStop = False
        Me.btnNum4.Text = "4"
        Me.btnNum4.UseVisualStyleBackColor = True
        '
        'btnNum3
        '
        Me.btnNum3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum3.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum3.Location = New System.Drawing.Point(96, 42)
        Me.btnNum3.Name = "btnNum3"
        Me.btnNum3.Size = New System.Drawing.Size(41, 30)
        Me.btnNum3.TabIndex = 11
        Me.btnNum3.TabStop = False
        Me.btnNum3.Text = "3"
        Me.btnNum3.UseVisualStyleBackColor = True
        '
        'btnNum2
        '
        Me.btnNum2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum2.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum2.Location = New System.Drawing.Point(54, 42)
        Me.btnNum2.Name = "btnNum2"
        Me.btnNum2.Size = New System.Drawing.Size(41, 30)
        Me.btnNum2.TabIndex = 10
        Me.btnNum2.TabStop = False
        Me.btnNum2.Text = "2"
        Me.btnNum2.UseVisualStyleBackColor = True
        '
        'btnNum1
        '
        Me.btnNum1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnNum1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNum1.Location = New System.Drawing.Point(12, 42)
        Me.btnNum1.Name = "btnNum1"
        Me.btnNum1.Size = New System.Drawing.Size(41, 30)
        Me.btnNum1.TabIndex = 9
        Me.btnNum1.TabStop = False
        Me.btnNum1.Text = "1"
        Me.btnNum1.UseVisualStyleBackColor = True
        '
        'dgSales
        '
        Me.dgSales.AllowUserToAddRows = False
        Me.dgSales.AllowUserToDeleteRows = False
        Me.dgSales.AllowUserToResizeRows = False
        Me.dgSales.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgSales.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSales.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle54.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle54.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle54.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle54.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle54.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle54.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle54.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSales.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle54
        Me.dgSales.ColumnHeadersHeight = 22
        Me.dgSales.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.SequenceNo, Me.InvoiceDetailCode, Me.HeaderCode, Me.ItemCode, Me.TagItemCode, Me.ItemName, Me.Quantity, Me.UOM, Me.Rate, Me.TotalAmount, Me.SalesDelete, Me.IsReturnItem})
        DataGridViewCellStyle59.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle59.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle59.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle59.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle59.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle59.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle59.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSales.DefaultCellStyle = DataGridViewCellStyle59
        Me.dgSales.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSales.Location = New System.Drawing.Point(4, 55)
        Me.dgSales.MultiSelect = False
        Me.dgSales.Name = "dgSales"
        Me.dgSales.RowHeadersVisible = False
        DataGridViewCellStyle60.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle60.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle60.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle60.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle60.SelectionForeColor = System.Drawing.Color.White
        Me.dgSales.RowsDefaultCellStyle = DataGridViewCellStyle60
        Me.dgSales.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgSales.Size = New System.Drawing.Size(843, 221)
        Me.dgSales.TabIndex = 149
        Me.dgSales.TabStop = False
        '
        'RowStatus
        '
        Me.RowStatus.HeaderText = "RowStatus"
        Me.RowStatus.Name = "RowStatus"
        Me.RowStatus.Visible = False
        '
        'SequenceNo
        '
        Me.SequenceNo.HeaderText = "No."
        Me.SequenceNo.Name = "SequenceNo"
        Me.SequenceNo.Width = 40
        '
        'InvoiceDetailCode
        '
        Me.InvoiceDetailCode.HeaderText = "Code"
        Me.InvoiceDetailCode.Name = "InvoiceDetailCode"
        Me.InvoiceDetailCode.ReadOnly = True
        Me.InvoiceDetailCode.Visible = False
        '
        'HeaderCode
        '
        Me.HeaderCode.HeaderText = "HeaderCode"
        Me.HeaderCode.Name = "HeaderCode"
        Me.HeaderCode.ReadOnly = True
        Me.HeaderCode.Visible = False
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
        'ItemName
        '
        DataGridViewCellStyle55.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle55
        Me.ItemName.HeaderText = "ItemName"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 300
        '
        'Quantity
        '
        DataGridViewCellStyle56.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle56.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle56.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle56.Format = "N2"
        DataGridViewCellStyle56.NullValue = Nothing
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle56
        Me.Quantity.HeaderText = "Qty"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.ReadOnly = True
        '
        'UOM
        '
        Me.UOM.HeaderText = ""
        Me.UOM.Name = "UOM"
        Me.UOM.ReadOnly = True
        Me.UOM.Width = 40
        '
        'Rate
        '
        DataGridViewCellStyle57.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle57.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle57.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle57.Format = "N2"
        DataGridViewCellStyle57.NullValue = Nothing
        Me.Rate.DefaultCellStyle = DataGridViewCellStyle57
        Me.Rate.HeaderText = "Rate"
        Me.Rate.Name = "Rate"
        Me.Rate.ReadOnly = True
        '
        'TotalAmount
        '
        DataGridViewCellStyle58.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle58.Format = "N2"
        DataGridViewCellStyle58.NullValue = Nothing
        Me.TotalAmount.DefaultCellStyle = DataGridViewCellStyle58
        Me.TotalAmount.HeaderText = "Amount"
        Me.TotalAmount.Name = "TotalAmount"
        Me.TotalAmount.ReadOnly = True
        Me.TotalAmount.Width = 150
        '
        'SalesDelete
        '
        Me.SalesDelete.HeaderText = ""
        Me.SalesDelete.Name = "SalesDelete"
        Me.SalesDelete.Text = "D"
        Me.SalesDelete.ToolTipText = "Press To Delete Record"
        Me.SalesDelete.UseColumnTextForButtonValue = True
        Me.SalesDelete.Visible = False
        Me.SalesDelete.Width = 20
        '
        'IsReturnItem
        '
        Me.IsReturnItem.HeaderText = "IsReturnItem"
        Me.IsReturnItem.Name = "IsReturnItem"
        Me.IsReturnItem.Visible = False
        '
        'btnDetailDelete
        '
        Me.btnDetailDelete.AutoSize = True
        Me.btnDetailDelete.BackgroundImage = Global.GUI.My.Resources.Resources.Delete3
        Me.btnDetailDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDetailDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailDelete.Location = New System.Drawing.Point(724, 10)
        Me.btnDetailDelete.Name = "btnDetailDelete"
        Me.btnDetailDelete.Size = New System.Drawing.Size(32, 22)
        Me.btnDetailDelete.TabIndex = 147
        Me.btnDetailDelete.TabStop = False
        Me.btnDetailDelete.UseVisualStyleBackColor = True
        Me.btnDetailDelete.Visible = False
        '
        'txtItem
        '
        Me.txtItem.BackColor = System.Drawing.Color.White
        Me.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItem.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtItem.ForeColor = System.Drawing.Color.Blue
        Me.txtItem.Location = New System.Drawing.Point(4, 32)
        Me.txtItem.MaxLength = 50
        Me.txtItem.Name = "txtItem"
        Me.txtItem.Required = False
        Me.txtItem.ShowErrorIcon = True
        Me.txtItem.Size = New System.Drawing.Size(316, 20)
        Me.txtItem.TabIndex = 13
        Me.txtItem.TextBox = ""
        Me.txtItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnItemHelp
        '
        Me.btnItemHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnItemHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemHelp.Location = New System.Drawing.Point(151, 35)
        Me.btnItemHelp.Name = "btnItemHelp"
        Me.btnItemHelp.Size = New System.Drawing.Size(33, 20)
        Me.btnItemHelp.TabIndex = 145
        Me.btnItemHelp.TabStop = False
        Me.btnItemHelp.UseVisualStyleBackColor = True
        Me.btnItemHelp.Visible = False
        '
        'btnWithoutStockItemHelp
        '
        Me.btnWithoutStockItemHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnWithoutStockItemHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnWithoutStockItemHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWithoutStockItemHelp.Location = New System.Drawing.Point(120, 35)
        Me.btnWithoutStockItemHelp.Name = "btnWithoutStockItemHelp"
        Me.btnWithoutStockItemHelp.Size = New System.Drawing.Size(29, 20)
        Me.btnWithoutStockItemHelp.TabIndex = 150
        Me.btnWithoutStockItemHelp.TabStop = False
        Me.btnWithoutStockItemHelp.UseVisualStyleBackColor = True
        Me.btnWithoutStockItemHelp.Visible = False
        '
        'grpItemImage
        '
        Me.grpItemImage.Controls.Add(Me.btnImageClose)
        Me.grpItemImage.Controls.Add(Me.picItemImage)
        Me.grpItemImage.Location = New System.Drawing.Point(2, 80)
        Me.grpItemImage.Name = "grpItemImage"
        Me.grpItemImage.Size = New System.Drawing.Size(976, 257)
        Me.grpItemImage.TabIndex = 140
        Me.grpItemImage.TabStop = False
        Me.grpItemImage.Visible = False
        '
        'btnImageClose
        '
        Me.btnImageClose.AutoSize = True
        Me.btnImageClose.BackgroundImage = Global.GUI.My.Resources.Resources.Delete3
        Me.btnImageClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnImageClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImageClose.Location = New System.Drawing.Point(939, 12)
        Me.btnImageClose.Name = "btnImageClose"
        Me.btnImageClose.Size = New System.Drawing.Size(27, 22)
        Me.btnImageClose.TabIndex = 44
        Me.btnImageClose.TabStop = False
        Me.btnImageClose.UseVisualStyleBackColor = True
        '
        'picItemImage
        '
        Me.picItemImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picItemImage.Location = New System.Drawing.Point(5, 34)
        Me.picItemImage.Name = "picItemImage"
        Me.picItemImage.Size = New System.Drawing.Size(966, 220)
        Me.picItemImage.TabIndex = 0
        Me.picItemImage.TabStop = False
        '
        'grpAdditionalDetail
        '
        Me.grpAdditionalDetail.BackColor = System.Drawing.Color.LightGray
        Me.grpAdditionalDetail.Controls.Add(Me.Label8)
        Me.grpAdditionalDetail.Controls.Add(Me.txtParcel)
        Me.grpAdditionalDetail.Controls.Add(Me.dtpLRDate)
        Me.grpAdditionalDetail.Controls.Add(Me.dtpDueDate)
        Me.grpAdditionalDetail.Controls.Add(Me.Label5)
        Me.grpAdditionalDetail.Controls.Add(Me.Button2)
        Me.grpAdditionalDetail.Controls.Add(Me.txtAgent)
        Me.grpAdditionalDetail.Controls.Add(Me.Button1)
        Me.grpAdditionalDetail.Controls.Add(Me.Label28)
        Me.grpAdditionalDetail.Controls.Add(Me.txtNotes)
        Me.grpAdditionalDetail.Controls.Add(Me.Label25)
        Me.grpAdditionalDetail.Controls.Add(Me.txtLRNo)
        Me.grpAdditionalDetail.Controls.Add(Me.Label6)
        Me.grpAdditionalDetail.Controls.Add(Me.txtTransport)
        Me.grpAdditionalDetail.Controls.Add(Me.Label21)
        Me.grpAdditionalDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpAdditionalDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpAdditionalDetail.Location = New System.Drawing.Point(2, 373)
        Me.grpAdditionalDetail.Name = "grpAdditionalDetail"
        Me.grpAdditionalDetail.Size = New System.Drawing.Size(365, 161)
        Me.grpAdditionalDetail.TabIndex = 24
        Me.grpAdditionalDetail.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label8.Location = New System.Drawing.Point(210, 67)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(48, 13)
        Me.Label8.TabIndex = 241
        Me.Label8.Text = "Parcel"
        '
        'txtParcel
        '
        Me.txtParcel.BackColor = System.Drawing.Color.White
        Me.txtParcel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtParcel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtParcel.Location = New System.Drawing.Point(268, 65)
        Me.txtParcel.MaxLength = 50
        Me.txtParcel.Name = "txtParcel"
        Me.txtParcel.Required = False
        Me.txtParcel.ShowErrorIcon = True
        Me.txtParcel.Size = New System.Drawing.Size(47, 21)
        Me.txtParcel.TabIndex = 16
        Me.txtParcel.TextBox = ""
        Me.txtParcel.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dtpLRDate
        '
        Me.dtpLRDate.Location = New System.Drawing.Point(175, 40)
        Me.dtpLRDate.Name = "dtpLRDate"
        Me.dtpLRDate.Size = New System.Drawing.Size(140, 21)
        Me.dtpLRDate.TabIndex = 28
        '
        'dtpDueDate
        '
        Me.dtpDueDate.Location = New System.Drawing.Point(85, 64)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(119, 21)
        Me.dtpDueDate.TabIndex = 238
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(8, 92)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 13)
        Me.Label5.TabIndex = 237
        Me.Label5.Text = "Agent"
        '
        'Button2
        '
        Me.Button2.AutoSize = True
        Me.Button2.BackgroundImage = Global.GUI.My.Resources.Resources.Address
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(289, 89)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(26, 23)
        Me.Button2.TabIndex = 236
        Me.Button2.UseVisualStyleBackColor = True
        '
        'txtAgent
        '
        Me.txtAgent.BackColor = System.Drawing.Color.White
        Me.txtAgent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAgent.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAgent.Location = New System.Drawing.Point(85, 90)
        Me.txtAgent.MaxLength = 50
        Me.txtAgent.Name = "txtAgent"
        Me.txtAgent.Required = False
        Me.txtAgent.ShowErrorIcon = True
        Me.txtAgent.Size = New System.Drawing.Size(204, 21)
        Me.txtAgent.TabIndex = 29
        Me.txtAgent.TextBox = ""
        Me.txtAgent.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Button1
        '
        Me.Button1.AutoSize = True
        Me.Button1.BackgroundImage = Global.GUI.My.Resources.Resources.Address
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(289, 16)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(26, 23)
        Me.Button1.TabIndex = 234
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label28.Location = New System.Drawing.Point(8, 67)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(66, 13)
        Me.Label28.TabIndex = 233
        Me.Label28.Text = "Due Date"
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotes.Location = New System.Drawing.Point(85, 115)
        Me.txtNotes.MaxLength = 255
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(235, 36)
        Me.txtNotes.TabIndex = 30
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(8, 116)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(44, 13)
        Me.Label25.TabIndex = 192
        Me.Label25.Text = "Notes"
        '
        'txtLRNo
        '
        Me.txtLRNo.BackColor = System.Drawing.Color.White
        Me.txtLRNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLRNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLRNo.Location = New System.Drawing.Point(85, 40)
        Me.txtLRNo.MaxLength = 50
        Me.txtLRNo.Name = "txtLRNo"
        Me.txtLRNo.Required = False
        Me.txtLRNo.ShowErrorIcon = True
        Me.txtLRNo.Size = New System.Drawing.Size(74, 21)
        Me.txtLRNo.TabIndex = 27
        Me.txtLRNo.TextBox = ""
        Me.txtLRNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(7, 44)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(51, 13)
        Me.Label6.TabIndex = 186
        Me.Label6.Text = "L.R. No"
        '
        'txtTransport
        '
        Me.txtTransport.BackColor = System.Drawing.Color.White
        Me.txtTransport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTransport.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTransport.Location = New System.Drawing.Point(85, 17)
        Me.txtTransport.MaxLength = 50
        Me.txtTransport.Name = "txtTransport"
        Me.txtTransport.Required = False
        Me.txtTransport.ShowErrorIcon = True
        Me.txtTransport.Size = New System.Drawing.Size(204, 21)
        Me.txtTransport.TabIndex = 26
        Me.txtTransport.TextBox = ""
        Me.txtTransport.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(7, 21)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(71, 13)
        Me.Label21.TabIndex = 184
        Me.Label21.Text = "Transport"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchGrid)
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpExit)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(3, 3)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(769, 565)
        Me.pnlHelpGrid.TabIndex = 84
        Me.pnlHelpGrid.Visible = False
        '
        'SearchGrid
        '
        Me.SearchGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchGrid.dtTable = Nothing
        Me.SearchGrid.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SearchGrid.HelpField = Nothing
        Me.SearchGrid.LoadData = False
        Me.SearchGrid.LoadDataTableData = False
        Me.SearchGrid.Location = New System.Drawing.Point(1, 31)
        Me.SearchGrid.Name = "SearchGrid"
        Me.SearchGrid.Size = New System.Drawing.Size(757, 474)
        Me.SearchGrid.TabIndex = 0
        Me.SearchGrid.TableName = Nothing
        Me.SearchGrid.TableQuery = Nothing
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(912, 3)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(34, 24)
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
        Me.btnHelpExit.Location = New System.Drawing.Point(700, 3)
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
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.pnlSearch)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(885, 571)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlSearch
        '
        Me.pnlSearch.BackColor = System.Drawing.Color.LightGray
        Me.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearch.Controls.Add(Me.PlatinumTextBox2)
        Me.pnlSearch.Controls.Add(Me.txtSearchSup)
        Me.pnlSearch.Controls.Add(Me.txtSearchNetAmount)
        Me.pnlSearch.Controls.Add(Me.txtSearchCustomer)
        Me.pnlSearch.Controls.Add(Me.txtSearchBillNo)
        Me.pnlSearch.Controls.Add(Me.txtSearchDate)
        Me.pnlSearch.Controls.Add(Me.btnSearch)
        Me.pnlSearch.Controls.Add(Me.dgSearch)
        Me.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSearch.Location = New System.Drawing.Point(3, 3)
        Me.pnlSearch.Name = "pnlSearch"
        Me.pnlSearch.Size = New System.Drawing.Size(879, 565)
        Me.pnlSearch.TabIndex = 1
        '
        'PlatinumTextBox2
        '
        Me.PlatinumTextBox2.BackColor = System.Drawing.Color.White
        Me.PlatinumTextBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PlatinumTextBox2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PlatinumTextBox2.Location = New System.Drawing.Point(165, 4)
        Me.PlatinumTextBox2.MaxLength = 50
        Me.PlatinumTextBox2.Name = "PlatinumTextBox2"
        Me.PlatinumTextBox2.Required = False
        Me.PlatinumTextBox2.ShowErrorIcon = True
        Me.PlatinumTextBox2.Size = New System.Drawing.Size(97, 21)
        Me.PlatinumTextBox2.TabIndex = 66
        Me.PlatinumTextBox2.TextBox = ""
        Me.PlatinumTextBox2.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchSup
        '
        Me.txtSearchSup.BackColor = System.Drawing.Color.White
        Me.txtSearchSup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchSup.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchSup.Location = New System.Drawing.Point(264, 3)
        Me.txtSearchSup.MaxLength = 50
        Me.txtSearchSup.Name = "txtSearchSup"
        Me.txtSearchSup.Required = False
        Me.txtSearchSup.ShowErrorIcon = True
        Me.txtSearchSup.Size = New System.Drawing.Size(195, 21)
        Me.txtSearchSup.TabIndex = 65
        Me.txtSearchSup.TextBox = ""
        Me.txtSearchSup.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchNetAmount
        '
        Me.txtSearchNetAmount.BackColor = System.Drawing.Color.White
        Me.txtSearchNetAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNetAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNetAmount.Location = New System.Drawing.Point(744, 3)
        Me.txtSearchNetAmount.MaxLength = 50
        Me.txtSearchNetAmount.Name = "txtSearchNetAmount"
        Me.txtSearchNetAmount.Required = False
        Me.txtSearchNetAmount.ShowErrorIcon = True
        Me.txtSearchNetAmount.Size = New System.Drawing.Size(106, 21)
        Me.txtSearchNetAmount.TabIndex = 64
        Me.txtSearchNetAmount.TextBox = ""
        Me.txtSearchNetAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSearchCustomer
        '
        Me.txtSearchCustomer.BackColor = System.Drawing.Color.White
        Me.txtSearchCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCustomer.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCustomer.Location = New System.Drawing.Point(465, 4)
        Me.txtSearchCustomer.MaxLength = 50
        Me.txtSearchCustomer.Name = "txtSearchCustomer"
        Me.txtSearchCustomer.Required = False
        Me.txtSearchCustomer.ShowErrorIcon = True
        Me.txtSearchCustomer.Size = New System.Drawing.Size(276, 21)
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
        Me.txtSearchBillNo.Location = New System.Drawing.Point(86, 4)
        Me.txtSearchBillNo.MaxLength = 50
        Me.txtSearchBillNo.Name = "txtSearchBillNo"
        Me.txtSearchBillNo.Required = False
        Me.txtSearchBillNo.ShowErrorIcon = True
        Me.txtSearchBillNo.Size = New System.Drawing.Size(77, 21)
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
        Me.txtSearchDate.Location = New System.Drawing.Point(3, 4)
        Me.txtSearchDate.MaxLength = 50
        Me.txtSearchDate.Name = "txtSearchDate"
        Me.txtSearchDate.Required = False
        Me.txtSearchDate.ShowErrorIcon = True
        Me.txtSearchDate.Size = New System.Drawing.Size(82, 21)
        Me.txtSearchDate.TabIndex = 60
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnSearch
        '
        Me.btnSearch.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearch.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSearch.Location = New System.Drawing.Point(953, 3)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(31, 23)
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
        DataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle41.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle41.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle41.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle41.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle41.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle41.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle41
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BillDate, Me.BillNo, Me.VoucherNo, Me.Supplier, Me.SupplierName, Me.BillAmount})
        DataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle44.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle44.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle44.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle44.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle44.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle44.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle44
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(2, 27)
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle45.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle45.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle45.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle45.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle45
        Me.dgSearch.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(866, 533)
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
        DataGridViewCellStyle42.Format = "dd-MM-yyyy"
        DataGridViewCellStyle42.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle42
        Me.BillDate.HeaderText = "Bill Date"
        Me.BillDate.Name = "BillDate"
        Me.BillDate.ReadOnly = True
        Me.BillDate.Width = 80
        '
        'BillNo
        '
        Me.BillNo.HeaderText = "BillNo"
        Me.BillNo.Name = "BillNo"
        Me.BillNo.ReadOnly = True
        Me.BillNo.Width = 80
        '
        'VoucherNo
        '
        Me.VoucherNo.HeaderText = "VoucherNo"
        Me.VoucherNo.Name = "VoucherNo"
        Me.VoucherNo.ReadOnly = True
        '
        'Supplier
        '
        Me.Supplier.HeaderText = "Supplier"
        Me.Supplier.Name = "Supplier"
        Me.Supplier.ReadOnly = True
        Me.Supplier.Width = 200
        '
        'SupplierName
        '
        Me.SupplierName.HeaderText = "Customer Name"
        Me.SupplierName.Name = "SupplierName"
        Me.SupplierName.ReadOnly = True
        Me.SupplierName.Width = 280
        '
        'BillAmount
        '
        DataGridViewCellStyle43.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle43.Format = "N2"
        DataGridViewCellStyle43.NullValue = Nothing
        Me.BillAmount.DefaultCellStyle = DataGridViewCellStyle43
        Me.BillAmount.HeaderText = "Net Amount"
        Me.BillAmount.Name = "BillAmount"
        Me.BillAmount.ReadOnly = True
        '
        'frmAgentbill
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(892, 649)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmAgentbill"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BILLING"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.grpBillSummary.ResumeLayout(False)
        Me.grpBillSummary.PerformLayout()
        Me.pnlServiceTax.ResumeLayout(False)
        Me.pnlServiceTax.PerformLayout()
        Me.grpBillDetail.ResumeLayout(False)
        Me.grpBillDetail.PerformLayout()
        Me.grpCustomer.ResumeLayout(False)
        Me.grpCustomer.PerformLayout()
        Me.grpItemDetail.ResumeLayout(False)
        Me.grpItemDetail.PerformLayout()
        CType(Me.dgItemSummary, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpNormalCalculator.ResumeLayout(False)
        Me.grpNormalCalculator.PerformLayout()
        CType(Me.dgSales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpItemImage.ResumeLayout(False)
        Me.grpItemImage.PerformLayout()
        CType(Me.picItemImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpAdditionalDetail.ResumeLayout(False)
        Me.grpAdditionalDetail.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.tabSearch.ResumeLayout(False)
        Me.pnlSearch.ResumeLayout(False)
        Me.pnlSearch.PerformLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents btnPrintSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents lblInstruction As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lbjHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblDocumentNoHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents pnlEntry As System.Windows.Forms.Panel
    Friend WithEvents grpBillSummary As System.Windows.Forms.GroupBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents txtFinalDiscountPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtFinalDiscount As platinumTextbox.platinumTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtGrossAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents grpAdditionalDetail As System.Windows.Forms.GroupBox
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchGrid As GUI.SearchControl
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpExit As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlSearch As System.Windows.Forms.Panel
    Friend WithEvents txtSearchNetAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchCustomer As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtFreightPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtFreightAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtCSTPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtCSTAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtAddVATPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtAddVATAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtVATPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtVATAmount As platinumTextbox.platinumTextBox
    Friend WithEvents grpItemDetail As System.Windows.Forms.GroupBox
    Friend WithEvents btnWithoutStockItemHelp As System.Windows.Forms.Button
    Friend WithEvents grpNormalCalculator As System.Windows.Forms.GroupBox
    Friend WithEvents btnNumCalOk As System.Windows.Forms.Button
    Friend WithEvents btnNumCalClose As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnNumCalRefresh As System.Windows.Forms.Button
    Friend WithEvents txtCalculatorValue As platinumTextbox.platinumTextBox
    Friend WithEvents btnNumDecimal As System.Windows.Forms.Button
    Friend WithEvents btnNum0 As System.Windows.Forms.Button
    Friend WithEvents btnNum9 As System.Windows.Forms.Button
    Friend WithEvents btnNum8 As System.Windows.Forms.Button
    Friend WithEvents btnNum7 As System.Windows.Forms.Button
    Friend WithEvents btnNum6 As System.Windows.Forms.Button
    Friend WithEvents btnNum5 As System.Windows.Forms.Button
    Friend WithEvents btnNum4 As System.Windows.Forms.Button
    Friend WithEvents btnNum3 As System.Windows.Forms.Button
    Friend WithEvents btnNum2 As System.Windows.Forms.Button
    Friend WithEvents btnNum1 As System.Windows.Forms.Button
    Friend WithEvents dgSales As System.Windows.Forms.DataGridView
    Friend WithEvents btnDetailDelete As System.Windows.Forms.Button
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents txtItem As platinumTextbox.platinumTextBox
    Friend WithEvents btnItemHelp As System.Windows.Forms.Button
    Friend WithEvents grpBillDetail As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents grpCustomer As System.Windows.Forms.GroupBox
    Friend WithEvents lblCustomerBalance As System.Windows.Forms.Label
    Friend WithEvents txtCustomer As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtTransport As platinumTextbox.platinumTextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtLRNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtAdditionalAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents txtRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents txtAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtEstimate As platinumTextbox.platinumTextBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents txtDocumentNo As platinumTextbox.platinumTextBox
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents grpItemImage As System.Windows.Forms.GroupBox
    Friend WithEvents btnImageClose As System.Windows.Forms.Button
    Friend WithEvents picItemImage As System.Windows.Forms.PictureBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtRoundOffAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents cmbItemSearchBy As System.Windows.Forms.ComboBox
    Friend WithEvents lblStockQuantity As System.Windows.Forms.Label
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents btnPrintInvoice As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btnPrintChallan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnPrintInvoiceOrigional As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btnPrintInvoiceDuplicate As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btnShowAddress As System.Windows.Forms.Button
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents txtJobOrderNo As platinumTextbox.platinumTextBox
    Friend WithEvents btnJVSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnJV As System.Windows.Forms.ToolStripButton
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents txtOutStandingAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents txtReceivedAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents txtNetBillAmount As System.Windows.Forms.TextBox
    Friend WithEvents pnlServiceTax As System.Windows.Forms.Panel
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents txtHigherCessPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtHigherCessAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents txtCessPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtCessAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents txtServiceTaxPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtServiceTaxAmount As platinumTextbox.platinumTextBox
    Friend WithEvents chkReturnItem As System.Windows.Forms.CheckBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents txtItemNotes As platinumTextbox.platinumTextBox
    Friend WithEvents cmbInvoiceType As System.Windows.Forms.ComboBox
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents cmbSalesType As System.Windows.Forms.ComboBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents txtSalesReturnAmount As platinumTextbox.platinumTextBox
    Friend WithEvents dgItemSummary As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents dtpBillDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents WithoutGSTToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OriginalToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DuplicateToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents TriToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SequenceNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoiceDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents HeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TagItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UOM As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Rate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TotalAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDelete As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents IsReturnItem As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewButtonColumn2 As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents DataGridViewTextBoxColumn35 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents txtAgent As platinumTextbox.platinumTextBox
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents txtNo As platinumTextbox.platinumTextBox
    Friend WithEvents dtpDueDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpLRDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtParcel As platinumTextbox.platinumTextBox
    Friend WithEvents btnsupp As System.Windows.Forms.Button
    Friend WithEvents txtSupplier As platinumTextbox.platinumTextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents PlatinumTextBox2 As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchSup As platinumTextbox.platinumTextBox
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VoucherNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Supplier As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillAmount As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
