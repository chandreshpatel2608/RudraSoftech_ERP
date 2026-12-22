<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmService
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmService))
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle39 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle40 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle36 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle37 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle38 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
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
        Me.btnPrintChallan = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.btnJVSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnJV = New System.Windows.Forms.ToolStripButton
        Me.btnPrintSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnPrev = New System.Windows.Forms.ToolStripButton
        Me.btnNext = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lbjHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNoHeader = New System.Windows.Forms.ToolStripLabel
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.grpBillSummary = New System.Windows.Forms.GroupBox
        Me.txtCharges = New platinumTextbox.platinumTextBox
        Me.Label28 = New System.Windows.Forms.Label
        Me.Label37 = New System.Windows.Forms.Label
        Me.Label36 = New System.Windows.Forms.Label
        Me.txtOutStandingAmount = New platinumTextbox.platinumTextBox
        Me.Label34 = New System.Windows.Forms.Label
        Me.txtReceivedAmount = New platinumTextbox.platinumTextBox
        Me.Label35 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label29 = New System.Windows.Forms.Label
        Me.txtNetBillAmount = New System.Windows.Forms.TextBox
        Me.grpBillDetail = New System.Windows.Forms.GroupBox
        Me.dtpBillDate = New System.Windows.Forms.DateTimePicker
        Me.cmbInvoiceType = New System.Windows.Forms.ComboBox
        Me.Label43 = New System.Windows.Forms.Label
        Me.Label31 = New System.Windows.Forms.Label
        Me.txtDocumentNo = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.grpCustomer = New System.Windows.Forms.GroupBox
        Me.btnShowAddress = New System.Windows.Forms.Button
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.lblCustomerBalance = New System.Windows.Forms.Label
        Me.txtCustomer = New platinumTextbox.platinumTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.grpItemDetail = New System.Windows.Forms.GroupBox
        Me.lblStockQuantity = New System.Windows.Forms.Label
        Me.btnItem = New System.Windows.Forms.Button
        Me.txtSrNo = New platinumTextbox.platinumTextBox
        Me.dgItemSummary = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.amount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewButtonColumn2 = New System.Windows.Forms.DataGridViewButtonColumn
        Me.DataGridViewTextBoxColumn35 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.txtAmount = New platinumTextbox.platinumTextBox
        Me.txtRate = New platinumTextbox.platinumTextBox
        Me.txtQuantity = New platinumTextbox.platinumTextBox
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.dgSales = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SequenceNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.InvoiceDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemTagCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SrNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UOM = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Rate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TotalAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesDelete = New System.Windows.Forms.DataGridViewButtonColumn
        Me.IsReturnItem = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnDetailDelete = New System.Windows.Forms.Button
        Me.txtItem = New platinumTextbox.platinumTextBox
        Me.grpAdditionalDetail = New System.Windows.Forms.GroupBox
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label25 = New System.Windows.Forms.Label
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchGrid = New GUI.SearchControl
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpExit = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlSearch = New System.Windows.Forms.Panel
        Me.txtSearchBillNo = New platinumTextbox.platinumTextBox
        Me.txtSearchInvoiceType = New platinumTextbox.platinumTextBox
        Me.txtSearchSalesType = New platinumTextbox.platinumTextBox
        Me.txtSearchNetAmount = New platinumTextbox.platinumTextBox
        Me.txtSearchCustomer = New platinumTextbox.platinumTextBox
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.InvoiceType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.dlgOpenFile = New System.Windows.Forms.OpenFileDialog
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.grpBillSummary.SuspendLayout()
        Me.grpBillDetail.SuspendLayout()
        Me.grpCustomer.SuspendLayout()
        Me.grpItemDetail.SuspendLayout()
        CType(Me.dgItemSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgSales, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnJVSeperator, Me.btnJV, Me.btnPrintSeparator, Me.btnPrev, Me.btnNext, Me.ToolStripSeparator2, Me.btnExit, Me.lblInstruction, Me.lbjHeader, Me.lblDocumentNoHeader})
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(998, 44)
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
        Me.btnDelete.Image = GUI.My.Resources.delete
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
        Me.btnCancel.Image = Global.GUI.My.Resources.cancel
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
        Me.btnPrint.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnPrintInvoice, Me.btnPrintChallan, Me.ToolStripSeparator1})
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = Global.GUI.My.Resources.print
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(51, 41)
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnPrintInvoice
        '
        Me.btnPrintInvoice.Name = "btnPrintInvoice"
        Me.btnPrintInvoice.Size = New System.Drawing.Size(123, 22)
        Me.btnPrintInvoice.Text = "&Invoice"
        '
        'btnPrintChallan
        '
        Me.btnPrintChallan.Name = "btnPrintChallan"
        Me.btnPrintChallan.Size = New System.Drawing.Size(123, 22)
        Me.btnPrintChallan.Text = "&Challan"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(120, 6)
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
        Me.btnJV.Image = Global.GUI.My.Resources.Settlement
        Me.btnJV.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnJV.Name = "btnJV"
        Me.btnJV.Size = New System.Drawing.Size(55, 42)
        Me.btnJV.Text = "&Import"
        Me.btnJV.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnPrintSeparator
        '
        Me.btnPrintSeparator.AccessibleDescription = " "
        Me.btnPrintSeparator.Name = "btnPrintSeparator"
        Me.btnPrintSeparator.Size = New System.Drawing.Size(6, 44)
        '
        'btnPrev
        '
        Me.btnPrev.AutoSize = False
        Me.btnPrev.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrev.Image = Global.GUI.My.Resources.refresh
        Me.btnPrev.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrev.Name = "btnPrev"
        Me.btnPrev.Size = New System.Drawing.Size(50, 42)
        Me.btnPrev.Text = "&Prev"
        Me.btnPrev.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnNext
        '
        Me.btnNext.AutoSize = False
        Me.btnNext.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNext.Image = Global.GUI.My.Resources._Next
        Me.btnNext.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(50, 42)
        Me.btnNext.Text = "&Next"
        Me.btnNext.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.AccessibleDescription = " "
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 44)
        '
        'btnExit
        '
        Me.btnExit.AutoSize = False
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = Global.GUI.My.Resources._exit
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
        Me.lbjHeader.Size = New System.Drawing.Size(78, 41)
        Me.lbjHeader.Text = "SALES"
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
        Me.TabControlMain.Size = New System.Drawing.Size(1000, 594)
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
        Me.tabEntry.Size = New System.Drawing.Size(992, 568)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.Pink
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.grpBillSummary)
        Me.pnlEntry.Controls.Add(Me.grpBillDetail)
        Me.pnlEntry.Controls.Add(Me.grpCustomer)
        Me.pnlEntry.Controls.Add(Me.grpItemDetail)
        Me.pnlEntry.Controls.Add(Me.grpAdditionalDetail)
        Me.pnlEntry.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlEntry.Location = New System.Drawing.Point(3, 3)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(986, 562)
        Me.pnlEntry.TabIndex = 0
        '
        'grpBillSummary
        '
        Me.grpBillSummary.BackColor = System.Drawing.Color.Pink
        Me.grpBillSummary.Controls.Add(Me.txtCharges)
        Me.grpBillSummary.Controls.Add(Me.Label28)
        Me.grpBillSummary.Controls.Add(Me.Label37)
        Me.grpBillSummary.Controls.Add(Me.Label36)
        Me.grpBillSummary.Controls.Add(Me.txtOutStandingAmount)
        Me.grpBillSummary.Controls.Add(Me.Label34)
        Me.grpBillSummary.Controls.Add(Me.txtReceivedAmount)
        Me.grpBillSummary.Controls.Add(Me.Label35)
        Me.grpBillSummary.Controls.Add(Me.Label12)
        Me.grpBillSummary.Controls.Add(Me.Label29)
        Me.grpBillSummary.Controls.Add(Me.txtNetBillAmount)
        Me.grpBillSummary.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpBillSummary.Location = New System.Drawing.Point(474, 403)
        Me.grpBillSummary.Name = "grpBillSummary"
        Me.grpBillSummary.Size = New System.Drawing.Size(509, 136)
        Me.grpBillSummary.TabIndex = 25
        Me.grpBillSummary.TabStop = False
        Me.grpBillSummary.Text = "Summary"
        '
        'txtCharges
        '
        Me.txtCharges.BackColor = System.Drawing.Color.White
        Me.txtCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCharges.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCharges.Location = New System.Drawing.Point(388, 13)
        Me.txtCharges.MaxLength = 50
        Me.txtCharges.Name = "txtCharges"
        Me.txtCharges.Required = False
        Me.txtCharges.ShowErrorIcon = True
        Me.txtCharges.Size = New System.Drawing.Size(114, 21)
        Me.txtCharges.TabIndex = 18
        Me.txtCharges.TextBox = ""
        Me.txtCharges.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label28.Location = New System.Drawing.Point(256, 17)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(128, 13)
        Me.Label28.TabIndex = 245
        Me.Label28.Text = "Transport Charges"
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label37.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label37.Location = New System.Drawing.Point(368, 87)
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
        Me.Label36.Location = New System.Drawing.Point(368, 64)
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
        Me.txtOutStandingAmount.Location = New System.Drawing.Point(388, 84)
        Me.txtOutStandingAmount.MaxLength = 15
        Me.txtOutStandingAmount.Name = "txtOutStandingAmount"
        Me.txtOutStandingAmount.Required = False
        Me.txtOutStandingAmount.ShowErrorIcon = True
        Me.txtOutStandingAmount.Size = New System.Drawing.Size(114, 22)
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
        Me.Label34.Location = New System.Drawing.Point(277, 89)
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
        Me.txtReceivedAmount.Location = New System.Drawing.Point(388, 61)
        Me.txtReceivedAmount.MaxLength = 15
        Me.txtReceivedAmount.Name = "txtReceivedAmount"
        Me.txtReceivedAmount.Required = False
        Me.txtReceivedAmount.ShowErrorIcon = True
        Me.txtReceivedAmount.Size = New System.Drawing.Size(114, 22)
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
        Me.Label35.Location = New System.Drawing.Point(301, 66)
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
        Me.Label12.Location = New System.Drawing.Point(368, 41)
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
        Me.Label29.Location = New System.Drawing.Point(338, 43)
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
        Me.txtNetBillAmount.Location = New System.Drawing.Point(388, 38)
        Me.txtNetBillAmount.MaxLength = 15
        Me.txtNetBillAmount.Name = "txtNetBillAmount"
        Me.txtNetBillAmount.ReadOnly = True
        Me.txtNetBillAmount.Size = New System.Drawing.Size(114, 22)
        Me.txtNetBillAmount.TabIndex = 214
        Me.txtNetBillAmount.TabStop = False
        Me.txtNetBillAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'grpBillDetail
        '
        Me.grpBillDetail.Controls.Add(Me.dtpBillDate)
        Me.grpBillDetail.Controls.Add(Me.cmbInvoiceType)
        Me.grpBillDetail.Controls.Add(Me.Label43)
        Me.grpBillDetail.Controls.Add(Me.Label31)
        Me.grpBillDetail.Controls.Add(Me.txtDocumentNo)
        Me.grpBillDetail.Controls.Add(Me.Label1)
        Me.grpBillDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpBillDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpBillDetail.Location = New System.Drawing.Point(385, -5)
        Me.grpBillDetail.Margin = New System.Windows.Forms.Padding(0)
        Me.grpBillDetail.Name = "grpBillDetail"
        Me.grpBillDetail.Padding = New System.Windows.Forms.Padding(0)
        Me.grpBillDetail.Size = New System.Drawing.Size(595, 64)
        Me.grpBillDetail.TabIndex = 3
        Me.grpBillDetail.TabStop = False
        '
        'dtpBillDate
        '
        Me.dtpBillDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBillDate.Location = New System.Drawing.Point(106, 11)
        Me.dtpBillDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpBillDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.ShowUpDown = True
        Me.dtpBillDate.Size = New System.Drawing.Size(108, 21)
        Me.dtpBillDate.TabIndex = 2
        '
        'cmbInvoiceType
        '
        Me.cmbInvoiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbInvoiceType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbInvoiceType.FormattingEnabled = True
        Me.cmbInvoiceType.Items.AddRange(New Object() {"Retail", "Tax", "Labour", "OGS Against C", "Without C Form"})
        Me.cmbInvoiceType.Location = New System.Drawing.Point(106, 36)
        Me.cmbInvoiceType.Name = "cmbInvoiceType"
        Me.cmbInvoiceType.Size = New System.Drawing.Size(108, 21)
        Me.cmbInvoiceType.TabIndex = 5
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label43.Location = New System.Drawing.Point(8, 40)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(92, 13)
        Me.Label43.TabIndex = 246
        Me.Label43.Text = "Service Type"
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label31.Location = New System.Drawing.Point(225, 12)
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
        Me.txtDocumentNo.Location = New System.Drawing.Point(292, 8)
        Me.txtDocumentNo.MaxLength = 15
        Me.txtDocumentNo.Name = "txtDocumentNo"
        Me.txtDocumentNo.Required = False
        Me.txtDocumentNo.ShowErrorIcon = True
        Me.txtDocumentNo.Size = New System.Drawing.Size(95, 22)
        Me.txtDocumentNo.TabIndex = 3
        Me.txtDocumentNo.TabStop = False
        Me.txtDocumentNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtDocumentNo.TextBox = ""
        Me.txtDocumentNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(10, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 13)
        Me.Label1.TabIndex = 187
        Me.Label1.Text = "Bill Date"
        '
        'grpCustomer
        '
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
        Me.grpCustomer.Size = New System.Drawing.Size(378, 64)
        Me.grpCustomer.TabIndex = 1
        Me.grpCustomer.TabStop = False
        '
        'btnShowAddress
        '
        Me.btnShowAddress.AutoSize = True
        Me.btnShowAddress.BackgroundImage = Global.GUI.My.Resources.Address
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
        Me.txtCustomer.TabIndex = 1
        Me.txtCustomer.TextBox = ""
        Me.txtCustomer.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(5, 17)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(58, 13)
        Me.Label7.TabIndex = 167
        Me.Label7.Text = "Debtors"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'grpItemDetail
        '
        Me.grpItemDetail.Controls.Add(Me.lblStockQuantity)
        Me.grpItemDetail.Controls.Add(Me.btnItem)
        Me.grpItemDetail.Controls.Add(Me.txtSrNo)
        Me.grpItemDetail.Controls.Add(Me.dgItemSummary)
        Me.grpItemDetail.Controls.Add(Me.txtAmount)
        Me.grpItemDetail.Controls.Add(Me.txtRate)
        Me.grpItemDetail.Controls.Add(Me.txtQuantity)
        Me.grpItemDetail.Controls.Add(Me.btnDetailAdd)
        Me.grpItemDetail.Controls.Add(Me.dgSales)
        Me.grpItemDetail.Controls.Add(Me.btnDetailDelete)
        Me.grpItemDetail.Controls.Add(Me.txtItem)
        Me.grpItemDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpItemDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpItemDetail.Location = New System.Drawing.Point(2, 56)
        Me.grpItemDetail.Margin = New System.Windows.Forms.Padding(0)
        Me.grpItemDetail.Name = "grpItemDetail"
        Me.grpItemDetail.Size = New System.Drawing.Size(978, 347)
        Me.grpItemDetail.TabIndex = 12
        Me.grpItemDetail.TabStop = False
        '
        'lblStockQuantity
        '
        Me.lblStockQuantity.AutoSize = True
        Me.lblStockQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStockQuantity.ForeColor = System.Drawing.Color.Red
        Me.lblStockQuantity.Location = New System.Drawing.Point(421, 17)
        Me.lblStockQuantity.Name = "lblStockQuantity"
        Me.lblStockQuantity.Size = New System.Drawing.Size(19, 13)
        Me.lblStockQuantity.TabIndex = 248
        Me.lblStockQuantity.Text = "--"
        '
        'btnItem
        '
        Me.btnItem.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnItem.BackColor = System.Drawing.SystemColors.Control
        Me.btnItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItem.Location = New System.Drawing.Point(3, 11)
        Me.btnItem.Name = "btnItem"
        Me.btnItem.Size = New System.Drawing.Size(52, 24)
        Me.btnItem.TabIndex = 198
        Me.btnItem.Text = "ITEM"
        Me.btnItem.UseVisualStyleBackColor = False
        '
        'txtSrNo
        '
        Me.txtSrNo.BackColor = System.Drawing.Color.White
        Me.txtSrNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSrNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSrNo.ForeColor = System.Drawing.Color.Blue
        Me.txtSrNo.Location = New System.Drawing.Point(445, 14)
        Me.txtSrNo.MaxLength = 500
        Me.txtSrNo.Name = "txtSrNo"
        Me.txtSrNo.Required = False
        Me.txtSrNo.ShowErrorIcon = True
        Me.txtSrNo.Size = New System.Drawing.Size(246, 20)
        Me.txtSrNo.TabIndex = 8
        Me.txtSrNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSrNo.TextBox = ""
        Me.txtSrNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgItemSummary
        '
        Me.dgItemSummary.AllowUserToAddRows = False
        Me.dgItemSummary.AllowUserToDeleteRows = False
        Me.dgItemSummary.AllowUserToResizeRows = False
        Me.dgItemSummary.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgItemSummary.BackgroundColor = System.Drawing.Color.Pink
        Me.dgItemSummary.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle31.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle31.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle31.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle31.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle31.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgItemSummary.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle31
        Me.dgItemSummary.ColumnHeadersHeight = 20
        Me.dgItemSummary.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.Column1, Me.Column3, Me.Column4, Me.amount, Me.DataGridViewButtonColumn2, Me.DataGridViewTextBoxColumn35})
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle32.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle32.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle32.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle32.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgItemSummary.DefaultCellStyle = DataGridViewCellStyle32
        Me.dgItemSummary.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgItemSummary.Location = New System.Drawing.Point(4, 320)
        Me.dgItemSummary.MultiSelect = False
        Me.dgItemSummary.Name = "dgItemSummary"
        Me.dgItemSummary.RowHeadersVisible = False
        DataGridViewCellStyle33.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle33.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle33.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle33.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle33.SelectionForeColor = System.Drawing.Color.White
        Me.dgItemSummary.RowsDefaultCellStyle = DataGridViewCellStyle33
        Me.dgItemSummary.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgItemSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgItemSummary.Size = New System.Drawing.Size(970, 22)
        Me.dgItemSummary.TabIndex = 194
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
        'Column1
        '
        Me.Column1.HeaderText = ""
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 650
        '
        'Column3
        '
        Me.Column3.HeaderText = "5"
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 85
        '
        'Column4
        '
        Me.Column4.HeaderText = "7"
        Me.Column4.Name = "Column4"
        '
        'amount
        '
        Me.amount.HeaderText = "8"
        Me.amount.Name = "amount"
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
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.White
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtAmount.ForeColor = System.Drawing.Color.Blue
        Me.txtAmount.Location = New System.Drawing.Point(848, 14)
        Me.txtAmount.MaxLength = 50
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.ReadOnly = True
        Me.txtAmount.Required = False
        Me.txtAmount.ShowErrorIcon = True
        Me.txtAmount.Size = New System.Drawing.Size(90, 20)
        Me.txtAmount.TabIndex = 11
        Me.txtAmount.TabStop = False
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmount.TextBox = ""
        Me.txtAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtRate
        '
        Me.txtRate.BackColor = System.Drawing.Color.White
        Me.txtRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtRate.ForeColor = System.Drawing.Color.Blue
        Me.txtRate.Location = New System.Drawing.Point(776, 14)
        Me.txtRate.MaxLength = 50
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Required = False
        Me.txtRate.ShowErrorIcon = True
        Me.txtRate.Size = New System.Drawing.Size(66, 20)
        Me.txtRate.TabIndex = 10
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
        Me.txtQuantity.Location = New System.Drawing.Point(697, 14)
        Me.txtQuantity.MaxLength = 50
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Required = False
        Me.txtQuantity.ShowErrorIcon = True
        Me.txtQuantity.Size = New System.Drawing.Size(72, 20)
        Me.txtQuantity.TabIndex = 9
        Me.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtQuantity.TextBox = ""
        Me.txtQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.AutoSize = True
        Me.btnDetailAdd.BackgroundImage = Global.GUI.My.Resources.Add
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.Location = New System.Drawing.Point(939, 14)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(34, 22)
        Me.btnDetailAdd.TabIndex = 12
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        '
        'dgSales
        '
        Me.dgSales.AllowUserToAddRows = False
        Me.dgSales.AllowUserToDeleteRows = False
        Me.dgSales.AllowUserToResizeRows = False
        Me.dgSales.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgSales.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSales.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle34.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle34.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle34.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle34.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle34.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle34.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSales.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle34
        Me.dgSales.ColumnHeadersHeight = 22
        Me.dgSales.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.SequenceNo, Me.InvoiceDetailCode, Me.HeaderCode, Me.ItemCode, Me.ItemTagCode, Me.ItemName, Me.SrNo, Me.Quantity, Me.UOM, Me.Rate, Me.TotalAmount, Me.SalesDelete, Me.IsReturnItem})
        DataGridViewCellStyle39.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle39.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle39.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle39.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle39.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle39.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle39.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSales.DefaultCellStyle = DataGridViewCellStyle39
        Me.dgSales.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSales.Location = New System.Drawing.Point(4, 38)
        Me.dgSales.MultiSelect = False
        Me.dgSales.Name = "dgSales"
        Me.dgSales.RowHeadersVisible = False
        DataGridViewCellStyle40.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle40.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle40.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle40.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle40.SelectionForeColor = System.Drawing.Color.White
        Me.dgSales.RowsDefaultCellStyle = DataGridViewCellStyle40
        Me.dgSales.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgSales.Size = New System.Drawing.Size(970, 276)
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
        Me.InvoiceDetailCode.Width = 5
        '
        'HeaderCode
        '
        Me.HeaderCode.HeaderText = "Code"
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
        'ItemTagCode
        '
        Me.ItemTagCode.HeaderText = "ItemTagCode"
        Me.ItemTagCode.Name = "ItemTagCode"
        Me.ItemTagCode.Visible = False
        Me.ItemTagCode.Width = 50
        '
        'ItemName
        '
        DataGridViewCellStyle35.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle35
        Me.ItemName.HeaderText = "ItemName"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.Width = 400
        '
        'SrNo
        '
        Me.SrNo.HeaderText = "SerialNo"
        Me.SrNo.Name = "SrNo"
        Me.SrNo.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.SrNo.Width = 250
        '
        'Quantity
        '
        DataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle36.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle36.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle36.Format = "N2"
        DataGridViewCellStyle36.NullValue = Nothing
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle36
        Me.Quantity.HeaderText = "Qty"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.Width = 80
        '
        'UOM
        '
        Me.UOM.HeaderText = ""
        Me.UOM.Name = "UOM"
        Me.UOM.ReadOnly = True
        Me.UOM.Visible = False
        Me.UOM.Width = 40
        '
        'Rate
        '
        DataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle37.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle37.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle37.Format = "N2"
        DataGridViewCellStyle37.NullValue = Nothing
        Me.Rate.DefaultCellStyle = DataGridViewCellStyle37
        Me.Rate.HeaderText = "Rate"
        Me.Rate.Name = "Rate"
        Me.Rate.Width = 80
        '
        'TotalAmount
        '
        DataGridViewCellStyle38.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle38.Format = "N2"
        DataGridViewCellStyle38.NullValue = Nothing
        Me.TotalAmount.DefaultCellStyle = DataGridViewCellStyle38
        Me.TotalAmount.HeaderText = "Amount"
        Me.TotalAmount.Name = "TotalAmount"
        Me.TotalAmount.ReadOnly = True
        Me.TotalAmount.Width = 115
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
        Me.btnDetailDelete.BackgroundImage = Global.GUI.My.Resources.Delete3
        Me.btnDetailDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDetailDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailDelete.Location = New System.Drawing.Point(943, 14)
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
        Me.txtItem.Location = New System.Drawing.Point(60, 14)
        Me.txtItem.MaxLength = 50
        Me.txtItem.Name = "txtItem"
        Me.txtItem.Required = False
        Me.txtItem.ShowErrorIcon = True
        Me.txtItem.Size = New System.Drawing.Size(358, 20)
        Me.txtItem.TabIndex = 7
        Me.txtItem.TextBox = ""
        Me.txtItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'grpAdditionalDetail
        '
        Me.grpAdditionalDetail.Controls.Add(Me.txtNotes)
        Me.grpAdditionalDetail.Controls.Add(Me.Label25)
        Me.grpAdditionalDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpAdditionalDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpAdditionalDetail.Location = New System.Drawing.Point(6, 406)
        Me.grpAdditionalDetail.Name = "grpAdditionalDetail"
        Me.grpAdditionalDetail.Size = New System.Drawing.Size(462, 138)
        Me.grpAdditionalDetail.TabIndex = 24
        Me.grpAdditionalDetail.TabStop = False
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotes.Location = New System.Drawing.Point(62, 20)
        Me.txtNotes.MaxLength = 255
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(374, 28)
        Me.txtNotes.TabIndex = 17
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(11, 22)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(44, 13)
        Me.Label25.TabIndex = 192
        Me.Label25.Text = "Notes"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightSteelBlue
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchGrid)
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpExit)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(3, 3)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(986, 562)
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
        Me.SearchGrid.Size = New System.Drawing.Size(982, 474)
        Me.SearchGrid.TabIndex = 0
        Me.SearchGrid.TableName = Nothing
        Me.SearchGrid.TableQuery = Nothing
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.refresh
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
        Me.btnHelpExit.BackgroundImage = Global.GUI.My.Resources.delete
        Me.btnHelpExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpExit.Location = New System.Drawing.Point(947, 3)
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
        Me.tabSearch.Size = New System.Drawing.Size(992, 568)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlSearch
        '
        Me.pnlSearch.BackColor = System.Drawing.Color.Pink
        Me.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearch.Controls.Add(Me.txtSearchBillNo)
        Me.pnlSearch.Controls.Add(Me.txtSearchInvoiceType)
        Me.pnlSearch.Controls.Add(Me.txtSearchSalesType)
        Me.pnlSearch.Controls.Add(Me.txtSearchNetAmount)
        Me.pnlSearch.Controls.Add(Me.txtSearchCustomer)
        Me.pnlSearch.Controls.Add(Me.txtSearchDate)
        Me.pnlSearch.Controls.Add(Me.btnSearch)
        Me.pnlSearch.Controls.Add(Me.dgSearch)
        Me.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSearch.Location = New System.Drawing.Point(3, 3)
        Me.pnlSearch.Name = "pnlSearch"
        Me.pnlSearch.Size = New System.Drawing.Size(986, 562)
        Me.pnlSearch.TabIndex = 1
        '
        'txtSearchBillNo
        '
        Me.txtSearchBillNo.BackColor = System.Drawing.Color.White
        Me.txtSearchBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchBillNo.Enabled = False
        Me.txtSearchBillNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchBillNo.Location = New System.Drawing.Point(113, 5)
        Me.txtSearchBillNo.MaxLength = 50
        Me.txtSearchBillNo.Name = "txtSearchBillNo"
        Me.txtSearchBillNo.Required = False
        Me.txtSearchBillNo.ShowErrorIcon = True
        Me.txtSearchBillNo.Size = New System.Drawing.Size(129, 21)
        Me.txtSearchBillNo.TabIndex = 111
        Me.txtSearchBillNo.TextBox = ""
        Me.txtSearchBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchInvoiceType
        '
        Me.txtSearchInvoiceType.BackColor = System.Drawing.Color.White
        Me.txtSearchInvoiceType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchInvoiceType.Enabled = False
        Me.txtSearchInvoiceType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchInvoiceType.Location = New System.Drawing.Point(646, 4)
        Me.txtSearchInvoiceType.MaxLength = 50
        Me.txtSearchInvoiceType.Name = "txtSearchInvoiceType"
        Me.txtSearchInvoiceType.Required = False
        Me.txtSearchInvoiceType.ShowErrorIcon = True
        Me.txtSearchInvoiceType.Size = New System.Drawing.Size(93, 21)
        Me.txtSearchInvoiceType.TabIndex = 110
        Me.txtSearchInvoiceType.TextBox = ""
        Me.txtSearchInvoiceType.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchSalesType
        '
        Me.txtSearchSalesType.BackColor = System.Drawing.Color.White
        Me.txtSearchSalesType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchSalesType.Enabled = False
        Me.txtSearchSalesType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchSalesType.Location = New System.Drawing.Point(548, 4)
        Me.txtSearchSalesType.MaxLength = 50
        Me.txtSearchSalesType.Name = "txtSearchSalesType"
        Me.txtSearchSalesType.Required = False
        Me.txtSearchSalesType.ShowErrorIcon = True
        Me.txtSearchSalesType.Size = New System.Drawing.Size(92, 21)
        Me.txtSearchSalesType.TabIndex = 109
        Me.txtSearchSalesType.TextBox = ""
        Me.txtSearchSalesType.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchNetAmount
        '
        Me.txtSearchNetAmount.BackColor = System.Drawing.Color.White
        Me.txtSearchNetAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNetAmount.Enabled = False
        Me.txtSearchNetAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNetAmount.Location = New System.Drawing.Point(745, 3)
        Me.txtSearchNetAmount.MaxLength = 50
        Me.txtSearchNetAmount.Name = "txtSearchNetAmount"
        Me.txtSearchNetAmount.Required = False
        Me.txtSearchNetAmount.ShowErrorIcon = True
        Me.txtSearchNetAmount.Size = New System.Drawing.Size(151, 21)
        Me.txtSearchNetAmount.TabIndex = 64
        Me.txtSearchNetAmount.TextBox = ""
        Me.txtSearchNetAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSearchCustomer
        '
        Me.txtSearchCustomer.BackColor = System.Drawing.Color.White
        Me.txtSearchCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCustomer.Enabled = False
        Me.txtSearchCustomer.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCustomer.Location = New System.Drawing.Point(246, 4)
        Me.txtSearchCustomer.MaxLength = 50
        Me.txtSearchCustomer.Name = "txtSearchCustomer"
        Me.txtSearchCustomer.Required = False
        Me.txtSearchCustomer.ShowErrorIcon = True
        Me.txtSearchCustomer.Size = New System.Drawing.Size(297, 21)
        Me.txtSearchCustomer.TabIndex = 62
        Me.txtSearchCustomer.TextBox = ""
        Me.txtSearchCustomer.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        Me.txtSearchDate.Size = New System.Drawing.Size(104, 21)
        Me.txtSearchDate.TabIndex = 60
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnSearch
        '
        Me.btnSearch.BackgroundImage = Global.GUI.My.Resources.refresh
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
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BillDate, Me.BillNo, Me.SupplierName, Me.SalesType, Me.InvoiceType, Me.BillAmount})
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
        Me.dgSearch.Size = New System.Drawing.Size(982, 530)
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
        Me.BillDate.Width = 110
        '
        'BillNo
        '
        Me.BillNo.HeaderText = "BillNo"
        Me.BillNo.Name = "BillNo"
        Me.BillNo.ReadOnly = True
        Me.BillNo.Width = 130
        '
        'SupplierName
        '
        Me.SupplierName.HeaderText = "Customer Name"
        Me.SupplierName.Name = "SupplierName"
        Me.SupplierName.ReadOnly = True
        Me.SupplierName.Width = 300
        '
        'SalesType
        '
        Me.SalesType.HeaderText = "Type"
        Me.SalesType.Name = "SalesType"
        Me.SalesType.ReadOnly = True
        '
        'InvoiceType
        '
        Me.InvoiceType.HeaderText = "Invoice"
        Me.InvoiceType.Name = "InvoiceType"
        Me.InvoiceType.ReadOnly = True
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
        Me.BillAmount.Width = 150
        '
        'dlgOpenFile
        '
        Me.dlgOpenFile.FileName = "import\BIllHeader.xls"
        '
        'frmService
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Pink
        Me.ClientSize = New System.Drawing.Size(998, 641)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "frmService"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SERVICES"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.grpBillSummary.ResumeLayout(False)
        Me.grpBillSummary.PerformLayout()
        Me.grpBillDetail.ResumeLayout(False)
        Me.grpBillDetail.PerformLayout()
        Me.grpCustomer.ResumeLayout(False)
        Me.grpCustomer.PerformLayout()
        Me.grpItemDetail.ResumeLayout(False)
        Me.grpItemDetail.PerformLayout()
        CType(Me.dgItemSummary, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgSales, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents grpAdditionalDetail As System.Windows.Forms.GroupBox
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchGrid As GUI.SearchControl
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpExit As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlSearch As System.Windows.Forms.Panel
    Friend WithEvents txtSearchInvoiceType As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchSalesType As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchNetAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchCustomer As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents grpItemDetail As System.Windows.Forms.GroupBox
    Friend WithEvents dgSales As System.Windows.Forms.DataGridView
    Friend WithEvents btnDetailDelete As System.Windows.Forms.Button
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents txtItem As platinumTextbox.platinumTextBox
    Friend WithEvents grpBillDetail As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents grpCustomer As System.Windows.Forms.GroupBox
    Friend WithEvents lblCustomerBalance As System.Windows.Forms.Label
    Friend WithEvents txtCustomer As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents txtAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents txtDocumentNo As platinumTextbox.platinumTextBox
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents dgItemSummary As System.Windows.Forms.DataGridView
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents btnPrintInvoice As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btnPrintChallan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnShowAddress As System.Windows.Forms.Button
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
    Friend WithEvents dlgOpenFile As System.Windows.Forms.OpenFileDialog
    Friend WithEvents btnPrev As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnNext As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents txtSrNo As platinumTextbox.platinumTextBox
    Private WithEvents btnItem As System.Windows.Forms.Button
    Friend WithEvents txtCharges As platinumTextbox.platinumTextBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents cmbInvoiceType As System.Windows.Forms.ComboBox
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents dtpBillDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblStockQuantity As System.Windows.Forms.Label
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SequenceNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoiceDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents HeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemTagCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SrNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UOM As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Rate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TotalAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDelete As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents IsReturnItem As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents amount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewButtonColumn2 As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents DataGridViewTextBoxColumn35 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoiceType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtSearchBillNo As platinumTextbox.platinumTextBox
End Class
