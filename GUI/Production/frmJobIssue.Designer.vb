<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmJobIssue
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmJobIssue))
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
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
        Me.btnPrintSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lbjHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNo = New System.Windows.Forms.ToolStripLabel
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.tabControlDetail = New System.Windows.Forms.TabControl
        Me.tabNewProductionItem = New System.Windows.Forms.TabPage
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.chkCalculateAverage = New System.Windows.Forms.CheckBox
        Me.txtIssueColor = New platinumTextbox.platinumTextBox
        Me.txtIssueSize = New platinumTextbox.platinumTextBox
        Me.txtIssueDesignNo = New platinumTextbox.platinumTextBox
        Me.ToolStrip4 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel4 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel6 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.lblIssueTotalQuantity = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.lblIssueTotalPcs = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.lblIssueTotalAmount = New System.Windows.Forms.ToolStripLabel
        Me.btnIssueAdd = New System.Windows.Forms.Button
        Me.txtIssueAmount = New platinumTextbox.platinumTextBox
        Me.txtIssueRate = New platinumTextbox.platinumTextBox
        Me.txtIssueQuantity = New platinumTextbox.platinumTextBox
        Me.txtItemIssue = New platinumTextbox.platinumTextBox
        Me.dgItemIssueDetail = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TagItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IssueDesignCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IssueDesignNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IssueSizeCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IssueSizeName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IssueColorCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IssueColorName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Pcs = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CostRate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CalculateForAverage = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.tabReturnItemDetail = New System.Windows.Forms.TabPage
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.txtProductionLotNo = New platinumTextbox.platinumTextBox
        Me.txtProductionDesignNo = New platinumTextbox.platinumTextBox
        Me.ToolStrip5 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel5 = New System.Windows.Forms.ToolStripLabel
        Me.lblReceivedTotalQuantity = New System.Windows.Forms.ToolStripLabel
        Me.txtProductionColor = New platinumTextbox.platinumTextBox
        Me.txtLabourPerQuantity = New platinumTextbox.platinumTextBox
        Me.txtProductionSize = New platinumTextbox.platinumTextBox
        Me.btnReceivedAdd = New System.Windows.Forms.Button
        Me.txtReceivedQuantity = New platinumTextbox.platinumTextBox
        Me.txtItemReceived = New platinumTextbox.platinumTextBox
        Me.dgItemReceivedDetail = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DesignNoCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DesignNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LotNoCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LotNoName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SizeCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SizeName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ColorCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ColorName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ProductQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LabourPerQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.JobOrderDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlHeader = New System.Windows.Forms.Panel
        Me.btnJobOrderHelp = New System.Windows.Forms.Button
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtJobOrder = New platinumTextbox.platinumTextBox
        Me.btnHelpJobReceived = New System.Windows.Forms.Button
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtPendingJobRecievedEntry = New platinumTextbox.platinumTextBox
        Me.txtReferenceNo = New platinumTextbox.platinumTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.btnPurchaseBillHelp = New System.Windows.Forms.Button
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtPurchaseBillNo = New platinumTextbox.platinumTextBox
        Me.cmbStatus = New System.Windows.Forms.ComboBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtProcess = New platinumTextbox.platinumTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtWorker = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlSearch = New System.Windows.Forms.Panel
        Me.txtSearchReferenceNo = New platinumTextbox.platinumTextBox
        Me.txtSearchStatus = New platinumTextbox.platinumTextBox
        Me.txtSearchProcess = New platinumTextbox.platinumTextBox
        Me.txtSearchWorker = New platinumTextbox.platinumTextBox
        Me.txtSearchBillNo = New platinumTextbox.platinumTextBox
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Worker = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Process = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReferenecNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Status = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchGrid = New GUI.SearchControl
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpExit = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.dtpBillDate = New System.Windows.Forms.DateTimePicker
        Me.dtpDeliveryDate = New System.Windows.Forms.DateTimePicker
        Me.dtpDocumentDate = New System.Windows.Forms.DateTimePicker
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.tabControlDetail.SuspendLayout()
        Me.tabNewProductionItem.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.ToolStrip4.SuspendLayout()
        CType(Me.dgItemIssueDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabReturnItemDetail.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.ToolStrip5.SuspendLayout()
        CType(Me.dgItemReceivedDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.pnlSearch.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnPrintSeparator, Me.btnExit, Me.lblInstruction, Me.lbjHeader, Me.lblDocumentNo})
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(998, 45)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 20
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
        Me.btnAddSeparator.Size = New System.Drawing.Size(6, 45)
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
        Me.btnEditSeparator.Size = New System.Drawing.Size(6, 45)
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
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 45)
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
        Me.btnDeleteSeparator.Size = New System.Drawing.Size(6, 45)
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
        Me.btnCancelSeparator.Size = New System.Drawing.Size(6, 45)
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
        'btnPrintSeparator
        '
        Me.btnPrintSeparator.Name = "btnPrintSeparator"
        Me.btnPrintSeparator.Size = New System.Drawing.Size(6, 45)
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
        Me.lblInstruction.Size = New System.Drawing.Size(240, 40)
        '
        'lbjHeader
        '
        Me.lbjHeader.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbjHeader.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lbjHeader.Name = "lbjHeader"
        Me.lbjHeader.Size = New System.Drawing.Size(176, 42)
        Me.lbjHeader.Text = "Job Work Issue"
        '
        'lblDocumentNo
        '
        Me.lblDocumentNo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNo.Name = "lblDocumentNo"
        Me.lblDocumentNo.Size = New System.Drawing.Size(0, 42)
        Me.lblDocumentNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TabControlMain
        '
        Me.TabControlMain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(-1, 47)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(1000, 556)
        Me.TabControlMain.TabIndex = 0
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(2)
        Me.tabEntry.Size = New System.Drawing.Size(992, 530)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.tabControlDetail)
        Me.pnlEntry.Controls.Add(Me.pnlHeader)
        Me.pnlEntry.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlEntry.Location = New System.Drawing.Point(2, 2)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(988, 526)
        Me.pnlEntry.TabIndex = 1
        '
        'tabControlDetail
        '
        Me.tabControlDetail.Controls.Add(Me.tabNewProductionItem)
        Me.tabControlDetail.Controls.Add(Me.tabReturnItemDetail)
        Me.tabControlDetail.Location = New System.Drawing.Point(1, 144)
        Me.tabControlDetail.Name = "tabControlDetail"
        Me.tabControlDetail.SelectedIndex = 0
        Me.tabControlDetail.Size = New System.Drawing.Size(983, 378)
        Me.tabControlDetail.TabIndex = 9
        '
        'tabNewProductionItem
        '
        Me.tabNewProductionItem.Controls.Add(Me.Panel3)
        Me.tabNewProductionItem.Location = New System.Drawing.Point(4, 22)
        Me.tabNewProductionItem.Name = "tabNewProductionItem"
        Me.tabNewProductionItem.Padding = New System.Windows.Forms.Padding(3)
        Me.tabNewProductionItem.Size = New System.Drawing.Size(975, 352)
        Me.tabNewProductionItem.TabIndex = 0
        Me.tabNewProductionItem.Text = "Item Issue Detail"
        Me.tabNewProductionItem.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightGray
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.chkCalculateAverage)
        Me.Panel3.Controls.Add(Me.txtIssueColor)
        Me.Panel3.Controls.Add(Me.txtIssueSize)
        Me.Panel3.Controls.Add(Me.txtIssueDesignNo)
        Me.Panel3.Controls.Add(Me.ToolStrip4)
        Me.Panel3.Controls.Add(Me.btnIssueAdd)
        Me.Panel3.Controls.Add(Me.txtIssueAmount)
        Me.Panel3.Controls.Add(Me.txtIssueRate)
        Me.Panel3.Controls.Add(Me.txtIssueQuantity)
        Me.Panel3.Controls.Add(Me.txtItemIssue)
        Me.Panel3.Controls.Add(Me.dgItemIssueDetail)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(3, 3)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(969, 346)
        Me.Panel3.TabIndex = 10
        '
        'chkCalculateAverage
        '
        Me.chkCalculateAverage.AutoSize = True
        Me.chkCalculateAverage.Checked = True
        Me.chkCalculateAverage.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkCalculateAverage.Location = New System.Drawing.Point(845, 4)
        Me.chkCalculateAverage.Name = "chkCalculateAverage"
        Me.chkCalculateAverage.Size = New System.Drawing.Size(87, 17)
        Me.chkCalculateAverage.TabIndex = 207
        Me.chkCalculateAverage.Text = "Select All"
        Me.chkCalculateAverage.UseVisualStyleBackColor = True
        '
        'txtIssueColor
        '
        Me.txtIssueColor.BackColor = System.Drawing.Color.White
        Me.txtIssueColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIssueColor.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIssueColor.ForeColor = System.Drawing.Color.Blue
        Me.txtIssueColor.Location = New System.Drawing.Point(435, 3)
        Me.txtIssueColor.MaxLength = 50
        Me.txtIssueColor.Name = "txtIssueColor"
        Me.txtIssueColor.Required = False
        Me.txtIssueColor.ShowErrorIcon = True
        Me.txtIssueColor.Size = New System.Drawing.Size(98, 20)
        Me.txtIssueColor.TabIndex = 14
        Me.txtIssueColor.TextBox = ""
        Me.txtIssueColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtIssueSize
        '
        Me.txtIssueSize.BackColor = System.Drawing.Color.White
        Me.txtIssueSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIssueSize.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIssueSize.ForeColor = System.Drawing.Color.Blue
        Me.txtIssueSize.Location = New System.Drawing.Point(336, 3)
        Me.txtIssueSize.MaxLength = 50
        Me.txtIssueSize.Name = "txtIssueSize"
        Me.txtIssueSize.Required = False
        Me.txtIssueSize.ShowErrorIcon = True
        Me.txtIssueSize.Size = New System.Drawing.Size(98, 20)
        Me.txtIssueSize.TabIndex = 13
        Me.txtIssueSize.TextBox = ""
        Me.txtIssueSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtIssueDesignNo
        '
        Me.txtIssueDesignNo.BackColor = System.Drawing.Color.White
        Me.txtIssueDesignNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIssueDesignNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIssueDesignNo.ForeColor = System.Drawing.Color.Blue
        Me.txtIssueDesignNo.Location = New System.Drawing.Point(234, 3)
        Me.txtIssueDesignNo.MaxLength = 50
        Me.txtIssueDesignNo.Name = "txtIssueDesignNo"
        Me.txtIssueDesignNo.Required = False
        Me.txtIssueDesignNo.ShowErrorIcon = True
        Me.txtIssueDesignNo.Size = New System.Drawing.Size(101, 20)
        Me.txtIssueDesignNo.TabIndex = 12
        Me.txtIssueDesignNo.TextBox = ""
        Me.txtIssueDesignNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'ToolStrip4
        '
        Me.ToolStrip4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip4.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.ToolStrip4.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip4.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel4, Me.ToolStripLabel6, Me.ToolStripLabel3, Me.ToolStripLabel2, Me.lblIssueTotalQuantity, Me.ToolStripSeparator1, Me.lblIssueTotalPcs, Me.ToolStripSeparator2, Me.lblIssueTotalAmount})
        Me.ToolStrip4.Location = New System.Drawing.Point(0, 319)
        Me.ToolStrip4.Name = "ToolStrip4"
        Me.ToolStrip4.Size = New System.Drawing.Size(967, 25)
        Me.ToolStrip4.TabIndex = 206
        Me.ToolStrip4.Text = "ToolStrip4"
        '
        'ToolStripLabel4
        '
        Me.ToolStripLabel4.AutoSize = False
        Me.ToolStripLabel4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripLabel4.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.ToolStripLabel4.ForeColor = System.Drawing.Color.Navy
        Me.ToolStripLabel4.Name = "ToolStripLabel4"
        Me.ToolStripLabel4.Size = New System.Drawing.Size(230, 22)
        Me.ToolStripLabel4.Text = "Total : "
        Me.ToolStripLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripLabel6
        '
        Me.ToolStripLabel6.AutoSize = False
        Me.ToolStripLabel6.Name = "ToolStripLabel6"
        Me.ToolStripLabel6.Size = New System.Drawing.Size(100, 22)
        '
        'ToolStripLabel3
        '
        Me.ToolStripLabel3.AutoSize = False
        Me.ToolStripLabel3.Name = "ToolStripLabel3"
        Me.ToolStripLabel3.Size = New System.Drawing.Size(100, 22)
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.AutoSize = False
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(100, 22)
        '
        'lblIssueTotalQuantity
        '
        Me.lblIssueTotalQuantity.AutoSize = False
        Me.lblIssueTotalQuantity.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.lblIssueTotalQuantity.ForeColor = System.Drawing.Color.Red
        Me.lblIssueTotalQuantity.Name = "lblIssueTotalQuantity"
        Me.lblIssueTotalQuantity.Size = New System.Drawing.Size(70, 22)
        Me.lblIssueTotalQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'lblIssueTotalPcs
        '
        Me.lblIssueTotalPcs.AutoSize = False
        Me.lblIssueTotalPcs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.lblIssueTotalPcs.ForeColor = System.Drawing.Color.Red
        Me.lblIssueTotalPcs.Name = "lblIssueTotalPcs"
        Me.lblIssueTotalPcs.Size = New System.Drawing.Size(70, 22)
        Me.lblIssueTotalPcs.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'lblIssueTotalAmount
        '
        Me.lblIssueTotalAmount.AutoSize = False
        Me.lblIssueTotalAmount.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.lblIssueTotalAmount.ForeColor = System.Drawing.Color.Red
        Me.lblIssueTotalAmount.Name = "lblIssueTotalAmount"
        Me.lblIssueTotalAmount.Size = New System.Drawing.Size(80, 22)
        Me.lblIssueTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnIssueAdd
        '
        Me.btnIssueAdd.AutoSize = True
        Me.btnIssueAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnIssueAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnIssueAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnIssueAdd.Location = New System.Drawing.Point(774, 1)
        Me.btnIssueAdd.Name = "btnIssueAdd"
        Me.btnIssueAdd.Size = New System.Drawing.Size(34, 24)
        Me.btnIssueAdd.TabIndex = 18
        Me.btnIssueAdd.UseVisualStyleBackColor = True
        '
        'txtIssueAmount
        '
        Me.txtIssueAmount.BackColor = System.Drawing.Color.White
        Me.txtIssueAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIssueAmount.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIssueAmount.ForeColor = System.Drawing.Color.Blue
        Me.txtIssueAmount.Location = New System.Drawing.Point(673, 3)
        Me.txtIssueAmount.MaxLength = 50
        Me.txtIssueAmount.Name = "txtIssueAmount"
        Me.txtIssueAmount.ReadOnly = True
        Me.txtIssueAmount.Required = False
        Me.txtIssueAmount.ShowErrorIcon = True
        Me.txtIssueAmount.Size = New System.Drawing.Size(101, 20)
        Me.txtIssueAmount.TabIndex = 17
        Me.txtIssueAmount.TabStop = False
        Me.txtIssueAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtIssueAmount.TextBox = ""
        Me.txtIssueAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtIssueRate
        '
        Me.txtIssueRate.BackColor = System.Drawing.Color.White
        Me.txtIssueRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIssueRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIssueRate.ForeColor = System.Drawing.Color.Blue
        Me.txtIssueRate.Location = New System.Drawing.Point(604, 3)
        Me.txtIssueRate.MaxLength = 50
        Me.txtIssueRate.Name = "txtIssueRate"
        Me.txtIssueRate.Required = False
        Me.txtIssueRate.ShowErrorIcon = True
        Me.txtIssueRate.Size = New System.Drawing.Size(68, 20)
        Me.txtIssueRate.TabIndex = 16
        Me.txtIssueRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtIssueRate.TextBox = ""
        Me.txtIssueRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtIssueQuantity
        '
        Me.txtIssueQuantity.BackColor = System.Drawing.Color.White
        Me.txtIssueQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIssueQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIssueQuantity.ForeColor = System.Drawing.Color.Blue
        Me.txtIssueQuantity.Location = New System.Drawing.Point(534, 3)
        Me.txtIssueQuantity.MaxLength = 50
        Me.txtIssueQuantity.Name = "txtIssueQuantity"
        Me.txtIssueQuantity.Required = False
        Me.txtIssueQuantity.ShowErrorIcon = True
        Me.txtIssueQuantity.Size = New System.Drawing.Size(69, 20)
        Me.txtIssueQuantity.TabIndex = 15
        Me.txtIssueQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtIssueQuantity.TextBox = ""
        Me.txtIssueQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtItemIssue
        '
        Me.txtItemIssue.BackColor = System.Drawing.Color.White
        Me.txtItemIssue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemIssue.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtItemIssue.ForeColor = System.Drawing.Color.Blue
        Me.txtItemIssue.Location = New System.Drawing.Point(2, 3)
        Me.txtItemIssue.MaxLength = 50
        Me.txtItemIssue.Name = "txtItemIssue"
        Me.txtItemIssue.Required = False
        Me.txtItemIssue.ShowErrorIcon = True
        Me.txtItemIssue.Size = New System.Drawing.Size(231, 20)
        Me.txtItemIssue.TabIndex = 11
        Me.txtItemIssue.TextBox = ""
        Me.txtItemIssue.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgItemIssueDetail
        '
        Me.dgItemIssueDetail.AllowUserToAddRows = False
        Me.dgItemIssueDetail.AllowUserToDeleteRows = False
        Me.dgItemIssueDetail.AllowUserToResizeRows = False
        Me.dgItemIssueDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgItemIssueDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgItemIssueDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle17
        Me.dgItemIssueDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.TaxDetailCode, Me.TaxDetailHeaderCode, Me.ItemCode, Me.TagItemCode, Me.ItemName, Me.IssueDesignCode, Me.IssueDesignNo, Me.IssueSizeCode, Me.IssueSizeName, Me.IssueColorCode, Me.IssueColorName, Me.Quantity, Me.Pcs, Me.CostRate, Me.Amount, Me.CalculateForAverage})
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle22.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgItemIssueDetail.DefaultCellStyle = DataGridViewCellStyle22
        Me.dgItemIssueDetail.EnableHeadersVisualStyles = False
        Me.dgItemIssueDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgItemIssueDetail.Location = New System.Drawing.Point(1, 26)
        Me.dgItemIssueDetail.Name = "dgItemIssueDetail"
        Me.dgItemIssueDetail.RowHeadersVisible = False
        DataGridViewCellStyle23.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle23.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle23.SelectionForeColor = System.Drawing.Color.White
        Me.dgItemIssueDetail.RowsDefaultCellStyle = DataGridViewCellStyle23
        Me.dgItemIssueDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgItemIssueDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgItemIssueDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgItemIssueDetail.Size = New System.Drawing.Size(965, 291)
        Me.dgItemIssueDetail.TabIndex = 200
        Me.dgItemIssueDetail.TabStop = False
        '
        'RowStatus
        '
        Me.RowStatus.HeaderText = "RowStatus"
        Me.RowStatus.Name = "RowStatus"
        Me.RowStatus.Visible = False
        '
        'TaxDetailCode
        '
        Me.TaxDetailCode.HeaderText = "Code"
        Me.TaxDetailCode.Name = "TaxDetailCode"
        Me.TaxDetailCode.Visible = False
        '
        'TaxDetailHeaderCode
        '
        Me.TaxDetailHeaderCode.HeaderText = "HeaderCode"
        Me.TaxDetailHeaderCode.Name = "TaxDetailHeaderCode"
        Me.TaxDetailHeaderCode.Visible = False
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
        Me.ItemName.HeaderText = "Item Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 230
        '
        'IssueDesignCode
        '
        Me.IssueDesignCode.HeaderText = "DesignCode"
        Me.IssueDesignCode.Name = "IssueDesignCode"
        Me.IssueDesignCode.Visible = False
        '
        'IssueDesignNo
        '
        Me.IssueDesignNo.HeaderText = "Design No"
        Me.IssueDesignNo.Name = "IssueDesignNo"
        Me.IssueDesignNo.ReadOnly = True
        '
        'IssueSizeCode
        '
        Me.IssueSizeCode.HeaderText = "SizeCode"
        Me.IssueSizeCode.Name = "IssueSizeCode"
        Me.IssueSizeCode.Visible = False
        '
        'IssueSizeName
        '
        Me.IssueSizeName.HeaderText = "Size"
        Me.IssueSizeName.Name = "IssueSizeName"
        Me.IssueSizeName.ReadOnly = True
        '
        'IssueColorCode
        '
        Me.IssueColorCode.HeaderText = "ColorCode"
        Me.IssueColorCode.Name = "IssueColorCode"
        Me.IssueColorCode.Visible = False
        '
        'IssueColorName
        '
        Me.IssueColorName.HeaderText = "Color"
        Me.IssueColorName.Name = "IssueColorName"
        Me.IssueColorName.ReadOnly = True
        '
        'Quantity
        '
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle18.Format = "N2"
        DataGridViewCellStyle18.NullValue = Nothing
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle18
        Me.Quantity.HeaderText = "Quantity"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.ReadOnly = True
        Me.Quantity.Width = 70
        '
        'Pcs
        '
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle19.Format = "N2"
        DataGridViewCellStyle19.NullValue = Nothing
        Me.Pcs.DefaultCellStyle = DataGridViewCellStyle19
        Me.Pcs.HeaderText = "Pcs"
        Me.Pcs.Name = "Pcs"
        Me.Pcs.ReadOnly = True
        Me.Pcs.Visible = False
        Me.Pcs.Width = 62
        '
        'CostRate
        '
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle20.Format = "N2"
        DataGridViewCellStyle20.NullValue = Nothing
        Me.CostRate.DefaultCellStyle = DataGridViewCellStyle20
        Me.CostRate.HeaderText = "Rate"
        Me.CostRate.Name = "CostRate"
        Me.CostRate.ReadOnly = True
        Me.CostRate.Width = 70
        '
        'Amount
        '
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle21.Format = "N2"
        DataGridViewCellStyle21.NullValue = Nothing
        Me.Amount.DefaultCellStyle = DataGridViewCellStyle21
        Me.Amount.HeaderText = "Amount"
        Me.Amount.Name = "Amount"
        Me.Amount.ReadOnly = True
        '
        'CalculateForAverage
        '
        Me.CalculateForAverage.HeaderText = "Calculate For Average"
        Me.CalculateForAverage.Name = "CalculateForAverage"
        Me.CalculateForAverage.Width = 170
        '
        'tabReturnItemDetail
        '
        Me.tabReturnItemDetail.Controls.Add(Me.Panel4)
        Me.tabReturnItemDetail.Location = New System.Drawing.Point(4, 22)
        Me.tabReturnItemDetail.Name = "tabReturnItemDetail"
        Me.tabReturnItemDetail.Padding = New System.Windows.Forms.Padding(3)
        Me.tabReturnItemDetail.Size = New System.Drawing.Size(975, 352)
        Me.tabReturnItemDetail.TabIndex = 1
        Me.tabReturnItemDetail.Text = "Production Item Detail"
        Me.tabReturnItemDetail.UseVisualStyleBackColor = True
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.LightGray
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.txtProductionLotNo)
        Me.Panel4.Controls.Add(Me.txtProductionDesignNo)
        Me.Panel4.Controls.Add(Me.ToolStrip5)
        Me.Panel4.Controls.Add(Me.txtProductionColor)
        Me.Panel4.Controls.Add(Me.txtLabourPerQuantity)
        Me.Panel4.Controls.Add(Me.txtProductionSize)
        Me.Panel4.Controls.Add(Me.btnReceivedAdd)
        Me.Panel4.Controls.Add(Me.txtReceivedQuantity)
        Me.Panel4.Controls.Add(Me.txtItemReceived)
        Me.Panel4.Controls.Add(Me.dgItemReceivedDetail)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(3, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(969, 346)
        Me.Panel4.TabIndex = 20
        '
        'txtProductionLotNo
        '
        Me.txtProductionLotNo.BackColor = System.Drawing.Color.White
        Me.txtProductionLotNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProductionLotNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtProductionLotNo.ForeColor = System.Drawing.Color.Blue
        Me.txtProductionLotNo.Location = New System.Drawing.Point(373, 4)
        Me.txtProductionLotNo.MaxLength = 50
        Me.txtProductionLotNo.Name = "txtProductionLotNo"
        Me.txtProductionLotNo.Required = False
        Me.txtProductionLotNo.ShowErrorIcon = True
        Me.txtProductionLotNo.Size = New System.Drawing.Size(99, 20)
        Me.txtProductionLotNo.TabIndex = 23
        Me.txtProductionLotNo.TextBox = ""
        Me.txtProductionLotNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtProductionDesignNo
        '
        Me.txtProductionDesignNo.BackColor = System.Drawing.Color.White
        Me.txtProductionDesignNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProductionDesignNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtProductionDesignNo.ForeColor = System.Drawing.Color.Blue
        Me.txtProductionDesignNo.Location = New System.Drawing.Point(272, 4)
        Me.txtProductionDesignNo.MaxLength = 50
        Me.txtProductionDesignNo.Name = "txtProductionDesignNo"
        Me.txtProductionDesignNo.Required = False
        Me.txtProductionDesignNo.ShowErrorIcon = True
        Me.txtProductionDesignNo.Size = New System.Drawing.Size(100, 20)
        Me.txtProductionDesignNo.TabIndex = 22
        Me.txtProductionDesignNo.TextBox = ""
        Me.txtProductionDesignNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'ToolStrip5
        '
        Me.ToolStrip5.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip5.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip5.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel5, Me.lblReceivedTotalQuantity})
        Me.ToolStrip5.Location = New System.Drawing.Point(0, 319)
        Me.ToolStrip5.Name = "ToolStrip5"
        Me.ToolStrip5.Size = New System.Drawing.Size(967, 25)
        Me.ToolStrip5.TabIndex = 222
        Me.ToolStrip5.Text = "ToolStrip5"
        '
        'ToolStripLabel5
        '
        Me.ToolStripLabel5.AutoSize = False
        Me.ToolStripLabel5.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.ToolStripLabel5.ForeColor = System.Drawing.Color.Navy
        Me.ToolStripLabel5.Name = "ToolStripLabel5"
        Me.ToolStripLabel5.Size = New System.Drawing.Size(400, 22)
        Me.ToolStripLabel5.Text = "Total : "
        Me.ToolStripLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblReceivedTotalQuantity
        '
        Me.lblReceivedTotalQuantity.ForeColor = System.Drawing.Color.Red
        Me.lblReceivedTotalQuantity.Name = "lblReceivedTotalQuantity"
        Me.lblReceivedTotalQuantity.Size = New System.Drawing.Size(0, 22)
        Me.lblReceivedTotalQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtProductionColor
        '
        Me.txtProductionColor.BackColor = System.Drawing.Color.White
        Me.txtProductionColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProductionColor.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtProductionColor.ForeColor = System.Drawing.Color.Blue
        Me.txtProductionColor.Location = New System.Drawing.Point(572, 4)
        Me.txtProductionColor.MaxLength = 50
        Me.txtProductionColor.Name = "txtProductionColor"
        Me.txtProductionColor.Required = False
        Me.txtProductionColor.ShowErrorIcon = True
        Me.txtProductionColor.Size = New System.Drawing.Size(101, 20)
        Me.txtProductionColor.TabIndex = 25
        Me.txtProductionColor.TextBox = ""
        Me.txtProductionColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtLabourPerQuantity
        '
        Me.txtLabourPerQuantity.BackColor = System.Drawing.Color.White
        Me.txtLabourPerQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLabourPerQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtLabourPerQuantity.ForeColor = System.Drawing.Color.Blue
        Me.txtLabourPerQuantity.Location = New System.Drawing.Point(771, 4)
        Me.txtLabourPerQuantity.MaxLength = 50
        Me.txtLabourPerQuantity.Name = "txtLabourPerQuantity"
        Me.txtLabourPerQuantity.Required = False
        Me.txtLabourPerQuantity.ShowErrorIcon = True
        Me.txtLabourPerQuantity.Size = New System.Drawing.Size(81, 20)
        Me.txtLabourPerQuantity.TabIndex = 27
        Me.txtLabourPerQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtLabourPerQuantity.TextBox = ""
        Me.txtLabourPerQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtProductionSize
        '
        Me.txtProductionSize.BackColor = System.Drawing.Color.White
        Me.txtProductionSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProductionSize.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtProductionSize.ForeColor = System.Drawing.Color.Blue
        Me.txtProductionSize.Location = New System.Drawing.Point(473, 4)
        Me.txtProductionSize.MaxLength = 50
        Me.txtProductionSize.Name = "txtProductionSize"
        Me.txtProductionSize.Required = False
        Me.txtProductionSize.ShowErrorIcon = True
        Me.txtProductionSize.Size = New System.Drawing.Size(98, 20)
        Me.txtProductionSize.TabIndex = 24
        Me.txtProductionSize.TextBox = ""
        Me.txtProductionSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnReceivedAdd
        '
        Me.btnReceivedAdd.AutoSize = True
        Me.btnReceivedAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnReceivedAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnReceivedAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReceivedAdd.Location = New System.Drawing.Point(853, 3)
        Me.btnReceivedAdd.Name = "btnReceivedAdd"
        Me.btnReceivedAdd.Size = New System.Drawing.Size(34, 20)
        Me.btnReceivedAdd.TabIndex = 28
        Me.btnReceivedAdd.UseVisualStyleBackColor = True
        '
        'txtReceivedQuantity
        '
        Me.txtReceivedQuantity.BackColor = System.Drawing.Color.White
        Me.txtReceivedQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReceivedQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtReceivedQuantity.ForeColor = System.Drawing.Color.Blue
        Me.txtReceivedQuantity.Location = New System.Drawing.Point(674, 4)
        Me.txtReceivedQuantity.MaxLength = 50
        Me.txtReceivedQuantity.Name = "txtReceivedQuantity"
        Me.txtReceivedQuantity.Required = False
        Me.txtReceivedQuantity.ShowErrorIcon = True
        Me.txtReceivedQuantity.Size = New System.Drawing.Size(96, 20)
        Me.txtReceivedQuantity.TabIndex = 26
        Me.txtReceivedQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtReceivedQuantity.TextBox = ""
        Me.txtReceivedQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtItemReceived
        '
        Me.txtItemReceived.BackColor = System.Drawing.Color.White
        Me.txtItemReceived.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemReceived.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtItemReceived.ForeColor = System.Drawing.Color.Blue
        Me.txtItemReceived.Location = New System.Drawing.Point(1, 4)
        Me.txtItemReceived.MaxLength = 50
        Me.txtItemReceived.Name = "txtItemReceived"
        Me.txtItemReceived.Required = False
        Me.txtItemReceived.ShowErrorIcon = True
        Me.txtItemReceived.Size = New System.Drawing.Size(270, 20)
        Me.txtItemReceived.TabIndex = 21
        Me.txtItemReceived.TextBox = ""
        Me.txtItemReceived.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgItemReceivedDetail
        '
        Me.dgItemReceivedDetail.AllowUserToAddRows = False
        Me.dgItemReceivedDetail.AllowUserToDeleteRows = False
        Me.dgItemReceivedDetail.AllowUserToResizeRows = False
        Me.dgItemReceivedDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgItemReceivedDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle24.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle24.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle24.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle24.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle24.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgItemReceivedDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle24
        Me.dgItemReceivedDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn6, Me.DesignNoCode, Me.DesignNo, Me.LotNoCode, Me.LotNoName, Me.SizeCode, Me.SizeName, Me.ColorCode, Me.ColorName, Me.ProductQuantity, Me.LabourPerQuantity, Me.JobOrderDetailCode})
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle27.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle27.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle27.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle27.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle27.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgItemReceivedDetail.DefaultCellStyle = DataGridViewCellStyle27
        Me.dgItemReceivedDetail.EnableHeadersVisualStyles = False
        Me.dgItemReceivedDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgItemReceivedDetail.Location = New System.Drawing.Point(1, 26)
        Me.dgItemReceivedDetail.Name = "dgItemReceivedDetail"
        Me.dgItemReceivedDetail.RowHeadersVisible = False
        DataGridViewCellStyle28.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle28.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle28.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle28.SelectionForeColor = System.Drawing.Color.White
        Me.dgItemReceivedDetail.RowsDefaultCellStyle = DataGridViewCellStyle28
        Me.dgItemReceivedDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgItemReceivedDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgItemReceivedDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgItemReceivedDetail.Size = New System.Drawing.Size(965, 291)
        Me.dgItemReceivedDetail.TabIndex = 215
        Me.dgItemReceivedDetail.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "RowStatus"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "Code"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "HeaderCode"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Visible = False
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = "ItemCode"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Visible = False
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.HeaderText = "Item Name"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Width = 270
        '
        'DesignNoCode
        '
        Me.DesignNoCode.HeaderText = "DesignNoCode"
        Me.DesignNoCode.Name = "DesignNoCode"
        Me.DesignNoCode.Visible = False
        '
        'DesignNo
        '
        Me.DesignNo.HeaderText = "DesignNo"
        Me.DesignNo.Name = "DesignNo"
        '
        'LotNoCode
        '
        Me.LotNoCode.HeaderText = "LotNoCode"
        Me.LotNoCode.Name = "LotNoCode"
        Me.LotNoCode.Visible = False
        '
        'LotNoName
        '
        Me.LotNoName.HeaderText = "Lot No"
        Me.LotNoName.Name = "LotNoName"
        '
        'SizeCode
        '
        Me.SizeCode.HeaderText = "SizeCode"
        Me.SizeCode.Name = "SizeCode"
        Me.SizeCode.Visible = False
        '
        'SizeName
        '
        Me.SizeName.HeaderText = "Size"
        Me.SizeName.Name = "SizeName"
        '
        'ColorCode
        '
        Me.ColorCode.HeaderText = "ColorCode"
        Me.ColorCode.Name = "ColorCode"
        Me.ColorCode.Visible = False
        '
        'ColorName
        '
        Me.ColorName.HeaderText = "Color"
        Me.ColorName.Name = "ColorName"
        '
        'ProductQuantity
        '
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle25.Format = "N2"
        DataGridViewCellStyle25.NullValue = Nothing
        Me.ProductQuantity.DefaultCellStyle = DataGridViewCellStyle25
        Me.ProductQuantity.HeaderText = "Quantity"
        Me.ProductQuantity.Name = "ProductQuantity"
        '
        'LabourPerQuantity
        '
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle26.Format = "N2"
        DataGridViewCellStyle26.NullValue = Nothing
        Me.LabourPerQuantity.DefaultCellStyle = DataGridViewCellStyle26
        Me.LabourPerQuantity.HeaderText = "Labour"
        Me.LabourPerQuantity.Name = "LabourPerQuantity"
        Me.LabourPerQuantity.Width = 80
        '
        'JobOrderDetailCode
        '
        Me.JobOrderDetailCode.HeaderText = "JobOrderDetailCode"
        Me.JobOrderDetailCode.Name = "JobOrderDetailCode"
        Me.JobOrderDetailCode.Visible = False
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.LightGray
        Me.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHeader.Controls.Add(Me.dtpDocumentDate)
        Me.pnlHeader.Controls.Add(Me.dtpDeliveryDate)
        Me.pnlHeader.Controls.Add(Me.dtpBillDate)
        Me.pnlHeader.Controls.Add(Me.btnJobOrderHelp)
        Me.pnlHeader.Controls.Add(Me.Label3)
        Me.pnlHeader.Controls.Add(Me.txtJobOrder)
        Me.pnlHeader.Controls.Add(Me.btnHelpJobReceived)
        Me.pnlHeader.Controls.Add(Me.Label8)
        Me.pnlHeader.Controls.Add(Me.txtPendingJobRecievedEntry)
        Me.pnlHeader.Controls.Add(Me.txtReferenceNo)
        Me.pnlHeader.Controls.Add(Me.Label6)
        Me.pnlHeader.Controls.Add(Me.btnPurchaseBillHelp)
        Me.pnlHeader.Controls.Add(Me.Label5)
        Me.pnlHeader.Controls.Add(Me.txtPurchaseBillNo)
        Me.pnlHeader.Controls.Add(Me.cmbStatus)
        Me.pnlHeader.Controls.Add(Me.Label22)
        Me.pnlHeader.Controls.Add(Me.txtNotes)
        Me.pnlHeader.Controls.Add(Me.Label25)
        Me.pnlHeader.Controls.Add(Me.Label4)
        Me.pnlHeader.Controls.Add(Me.Label2)
        Me.pnlHeader.Controls.Add(Me.txtProcess)
        Me.pnlHeader.Controls.Add(Me.Label7)
        Me.pnlHeader.Controls.Add(Me.txtWorker)
        Me.pnlHeader.Controls.Add(Me.Label1)
        Me.pnlHeader.Location = New System.Drawing.Point(1, 1)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(984, 141)
        Me.pnlHeader.TabIndex = 1
        '
        'btnJobOrderHelp
        '
        Me.btnJobOrderHelp.AutoSize = True
        Me.btnJobOrderHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnJobOrderHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnJobOrderHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnJobOrderHelp.Location = New System.Drawing.Point(461, 52)
        Me.btnJobOrderHelp.Name = "btnJobOrderHelp"
        Me.btnJobOrderHelp.Size = New System.Drawing.Size(34, 22)
        Me.btnJobOrderHelp.TabIndex = 207
        Me.btnJobOrderHelp.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(201, 57)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 13)
        Me.Label3.TabIndex = 209
        Me.Label3.Text = "From Job Order"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtJobOrder
        '
        Me.txtJobOrder.BackColor = System.Drawing.Color.White
        Me.txtJobOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobOrder.Enabled = False
        Me.txtJobOrder.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobOrder.ForeColor = System.Drawing.Color.Blue
        Me.txtJobOrder.Location = New System.Drawing.Point(333, 53)
        Me.txtJobOrder.MaxLength = 50
        Me.txtJobOrder.Name = "txtJobOrder"
        Me.txtJobOrder.Required = False
        Me.txtJobOrder.ShowErrorIcon = True
        Me.txtJobOrder.Size = New System.Drawing.Size(127, 20)
        Me.txtJobOrder.TabIndex = 208
        Me.txtJobOrder.TextBox = ""
        Me.txtJobOrder.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnHelpJobReceived
        '
        Me.btnHelpJobReceived.AutoSize = True
        Me.btnHelpJobReceived.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnHelpJobReceived.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnHelpJobReceived.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpJobReceived.Location = New System.Drawing.Point(461, 28)
        Me.btnHelpJobReceived.Name = "btnHelpJobReceived"
        Me.btnHelpJobReceived.Size = New System.Drawing.Size(34, 22)
        Me.btnHelpJobReceived.TabIndex = 4
        Me.btnHelpJobReceived.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(201, 33)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(130, 13)
        Me.Label8.TabIndex = 206
        Me.Label8.Text = "From Job Received"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtPendingJobRecievedEntry
        '
        Me.txtPendingJobRecievedEntry.BackColor = System.Drawing.Color.White
        Me.txtPendingJobRecievedEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPendingJobRecievedEntry.Enabled = False
        Me.txtPendingJobRecievedEntry.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtPendingJobRecievedEntry.ForeColor = System.Drawing.Color.Blue
        Me.txtPendingJobRecievedEntry.Location = New System.Drawing.Point(333, 29)
        Me.txtPendingJobRecievedEntry.MaxLength = 50
        Me.txtPendingJobRecievedEntry.Name = "txtPendingJobRecievedEntry"
        Me.txtPendingJobRecievedEntry.Required = False
        Me.txtPendingJobRecievedEntry.ShowErrorIcon = True
        Me.txtPendingJobRecievedEntry.Size = New System.Drawing.Size(127, 20)
        Me.txtPendingJobRecievedEntry.TabIndex = 205
        Me.txtPendingJobRecievedEntry.TextBox = ""
        Me.txtPendingJobRecievedEntry.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtReferenceNo
        '
        Me.txtReferenceNo.BackColor = System.Drawing.Color.White
        Me.txtReferenceNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReferenceNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReferenceNo.Location = New System.Drawing.Point(619, 29)
        Me.txtReferenceNo.MaxLength = 255
        Me.txtReferenceNo.Multiline = True
        Me.txtReferenceNo.Name = "txtReferenceNo"
        Me.txtReferenceNo.Required = False
        Me.txtReferenceNo.ShowErrorIcon = True
        Me.txtReferenceNo.Size = New System.Drawing.Size(245, 20)
        Me.txtReferenceNo.TabIndex = 8
        Me.txtReferenceNo.TextBox = ""
        Me.txtReferenceNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(518, 33)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(94, 13)
        Me.Label6.TabIndex = 203
        Me.Label6.Text = "Reference No"
        '
        'btnPurchaseBillHelp
        '
        Me.btnPurchaseBillHelp.AutoSize = True
        Me.btnPurchaseBillHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnPurchaseBillHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnPurchaseBillHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchaseBillHelp.Location = New System.Drawing.Point(461, 5)
        Me.btnPurchaseBillHelp.Name = "btnPurchaseBillHelp"
        Me.btnPurchaseBillHelp.Size = New System.Drawing.Size(34, 22)
        Me.btnPurchaseBillHelp.TabIndex = 3
        Me.btnPurchaseBillHelp.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(201, 10)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(112, 13)
        Me.Label5.TabIndex = 201
        Me.Label5.Text = "Purchase Bill No"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtPurchaseBillNo
        '
        Me.txtPurchaseBillNo.BackColor = System.Drawing.Color.White
        Me.txtPurchaseBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseBillNo.Enabled = False
        Me.txtPurchaseBillNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtPurchaseBillNo.ForeColor = System.Drawing.Color.Blue
        Me.txtPurchaseBillNo.Location = New System.Drawing.Point(333, 6)
        Me.txtPurchaseBillNo.MaxLength = 50
        Me.txtPurchaseBillNo.Name = "txtPurchaseBillNo"
        Me.txtPurchaseBillNo.Required = False
        Me.txtPurchaseBillNo.ShowErrorIcon = True
        Me.txtPurchaseBillNo.Size = New System.Drawing.Size(127, 20)
        Me.txtPurchaseBillNo.TabIndex = 200
        Me.txtPurchaseBillNo.TextBox = ""
        Me.txtPurchaseBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.Enabled = False
        Me.cmbStatus.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Pending", "Finish"})
        Me.cmbStatus.Location = New System.Drawing.Point(868, 6)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(104, 21)
        Me.cmbStatus.TabIndex = 198
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label22.Location = New System.Drawing.Point(816, 10)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(48, 13)
        Me.Label22.TabIndex = 199
        Me.Label22.Text = "Status"
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotes.Location = New System.Drawing.Point(619, 77)
        Me.txtNotes.MaxLength = 255
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(353, 42)
        Me.txtNotes.TabIndex = 9
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(518, 77)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(44, 13)
        Me.Label25.TabIndex = 197
        Me.Label25.Text = "Notes"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.Location = New System.Drawing.Point(518, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(96, 13)
        Me.Label4.TabIndex = 195
        Me.Label4.Text = "Delivery Date"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(9, 103)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 13)
        Me.Label2.TabIndex = 193
        Me.Label2.Text = "Process"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtProcess
        '
        Me.txtProcess.BackColor = System.Drawing.Color.White
        Me.txtProcess.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProcess.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtProcess.ForeColor = System.Drawing.Color.Blue
        Me.txtProcess.Location = New System.Drawing.Point(90, 99)
        Me.txtProcess.MaxLength = 50
        Me.txtProcess.Name = "txtProcess"
        Me.txtProcess.Required = False
        Me.txtProcess.ShowErrorIcon = True
        Me.txtProcess.Size = New System.Drawing.Size(405, 20)
        Me.txtProcess.TabIndex = 6
        Me.txtProcess.TextBox = ""
        Me.txtProcess.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(9, 77)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(55, 13)
        Me.Label7.TabIndex = 191
        Me.Label7.Text = "Worker"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtWorker
        '
        Me.txtWorker.BackColor = System.Drawing.Color.White
        Me.txtWorker.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWorker.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWorker.ForeColor = System.Drawing.Color.Blue
        Me.txtWorker.Location = New System.Drawing.Point(90, 77)
        Me.txtWorker.MaxLength = 50
        Me.txtWorker.Name = "txtWorker"
        Me.txtWorker.Required = False
        Me.txtWorker.ShowErrorIcon = True
        Me.txtWorker.Size = New System.Drawing.Size(405, 20)
        Me.txtWorker.TabIndex = 5
        Me.txtWorker.TextBox = ""
        Me.txtWorker.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(9, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 13)
        Me.Label1.TabIndex = 189
        Me.Label1.Text = "Issue Date"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.pnlSearch)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(2)
        Me.tabSearch.Size = New System.Drawing.Size(992, 530)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlSearch
        '
        Me.pnlSearch.BackColor = System.Drawing.Color.LightGray
        Me.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearch.Controls.Add(Me.txtSearchReferenceNo)
        Me.pnlSearch.Controls.Add(Me.txtSearchStatus)
        Me.pnlSearch.Controls.Add(Me.txtSearchProcess)
        Me.pnlSearch.Controls.Add(Me.txtSearchWorker)
        Me.pnlSearch.Controls.Add(Me.txtSearchBillNo)
        Me.pnlSearch.Controls.Add(Me.txtSearchDate)
        Me.pnlSearch.Controls.Add(Me.btnSearch)
        Me.pnlSearch.Controls.Add(Me.dgSearch)
        Me.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSearch.Location = New System.Drawing.Point(2, 2)
        Me.pnlSearch.Name = "pnlSearch"
        Me.pnlSearch.Size = New System.Drawing.Size(988, 526)
        Me.pnlSearch.TabIndex = 1
        '
        'txtSearchReferenceNo
        '
        Me.txtSearchReferenceNo.BackColor = System.Drawing.Color.White
        Me.txtSearchReferenceNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchReferenceNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchReferenceNo.Location = New System.Drawing.Point(573, 4)
        Me.txtSearchReferenceNo.MaxLength = 50
        Me.txtSearchReferenceNo.Name = "txtSearchReferenceNo"
        Me.txtSearchReferenceNo.Required = False
        Me.txtSearchReferenceNo.ShowErrorIcon = True
        Me.txtSearchReferenceNo.Size = New System.Drawing.Size(150, 21)
        Me.txtSearchReferenceNo.TabIndex = 110
        Me.txtSearchReferenceNo.TextBox = ""
        Me.txtSearchReferenceNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchStatus
        '
        Me.txtSearchStatus.BackColor = System.Drawing.Color.White
        Me.txtSearchStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchStatus.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchStatus.Location = New System.Drawing.Point(724, 4)
        Me.txtSearchStatus.MaxLength = 50
        Me.txtSearchStatus.Name = "txtSearchStatus"
        Me.txtSearchStatus.Required = False
        Me.txtSearchStatus.ShowErrorIcon = True
        Me.txtSearchStatus.Size = New System.Drawing.Size(90, 21)
        Me.txtSearchStatus.TabIndex = 109
        Me.txtSearchStatus.TextBox = ""
        Me.txtSearchStatus.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchProcess
        '
        Me.txtSearchProcess.BackColor = System.Drawing.Color.White
        Me.txtSearchProcess.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchProcess.Location = New System.Drawing.Point(424, 4)
        Me.txtSearchProcess.MaxLength = 50
        Me.txtSearchProcess.Name = "txtSearchProcess"
        Me.txtSearchProcess.Required = False
        Me.txtSearchProcess.ShowErrorIcon = True
        Me.txtSearchProcess.Size = New System.Drawing.Size(148, 21)
        Me.txtSearchProcess.TabIndex = 108
        Me.txtSearchProcess.TextBox = ""
        Me.txtSearchProcess.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchWorker
        '
        Me.txtSearchWorker.BackColor = System.Drawing.Color.White
        Me.txtSearchWorker.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchWorker.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchWorker.Location = New System.Drawing.Point(225, 4)
        Me.txtSearchWorker.MaxLength = 50
        Me.txtSearchWorker.Name = "txtSearchWorker"
        Me.txtSearchWorker.Required = False
        Me.txtSearchWorker.ShowErrorIcon = True
        Me.txtSearchWorker.Size = New System.Drawing.Size(198, 21)
        Me.txtSearchWorker.TabIndex = 62
        Me.txtSearchWorker.TextBox = ""
        Me.txtSearchWorker.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchBillNo
        '
        Me.txtSearchBillNo.BackColor = System.Drawing.Color.White
        Me.txtSearchBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchBillNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchBillNo.Location = New System.Drawing.Point(105, 4)
        Me.txtSearchBillNo.MaxLength = 50
        Me.txtSearchBillNo.Name = "txtSearchBillNo"
        Me.txtSearchBillNo.Required = False
        Me.txtSearchBillNo.ShowErrorIcon = True
        Me.txtSearchBillNo.Size = New System.Drawing.Size(119, 21)
        Me.txtSearchBillNo.TabIndex = 61
        Me.txtSearchBillNo.TextBox = ""
        Me.txtSearchBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchDate
        '
        Me.txtSearchDate.BackColor = System.Drawing.Color.White
        Me.txtSearchDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchDate.Location = New System.Drawing.Point(3, 4)
        Me.txtSearchDate.MaxLength = 50
        Me.txtSearchDate.Name = "txtSearchDate"
        Me.txtSearchDate.Required = False
        Me.txtSearchDate.ShowErrorIcon = True
        Me.txtSearchDate.Size = New System.Drawing.Size(101, 21)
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
        Me.btnSearch.Location = New System.Drawing.Point(953, 4)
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
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle29.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle29.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle29.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle29.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle29.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle29.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle29
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BillDate, Me.DocumentNo, Me.Worker, Me.Process, Me.ReferenecNo, Me.Status})
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle31.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle31.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle31.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle31.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle31.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle31
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(2, 27)
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle32.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle32.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle32.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle32
        Me.dgSearch.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(982, 495)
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
        DataGridViewCellStyle30.Format = "dd-MM-yyyy"
        DataGridViewCellStyle30.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle30
        Me.BillDate.HeaderText = "Date"
        Me.BillDate.Name = "BillDate"
        Me.BillDate.ReadOnly = True
        '
        'DocumentNo
        '
        Me.DocumentNo.HeaderText = "Document No"
        Me.DocumentNo.Name = "DocumentNo"
        Me.DocumentNo.ReadOnly = True
        Me.DocumentNo.Width = 120
        '
        'Worker
        '
        Me.Worker.HeaderText = "Worker"
        Me.Worker.Name = "Worker"
        Me.Worker.ReadOnly = True
        Me.Worker.Width = 200
        '
        'Process
        '
        Me.Process.HeaderText = "Process"
        Me.Process.Name = "Process"
        Me.Process.ReadOnly = True
        Me.Process.Width = 150
        '
        'ReferenecNo
        '
        Me.ReferenecNo.HeaderText = "Reference No"
        Me.ReferenecNo.Name = "ReferenecNo"
        Me.ReferenecNo.ReadOnly = True
        Me.ReferenecNo.Width = 150
        '
        'Status
        '
        Me.Status.HeaderText = "Status"
        Me.Status.Name = "Status"
        Me.Status.ReadOnly = True
        Me.Status.Width = 90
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
        Me.pnlHelpGrid.Location = New System.Drawing.Point(0, 0)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(999, 599)
        Me.pnlHelpGrid.TabIndex = 85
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
        Me.SearchGrid.Size = New System.Drawing.Size(996, 566)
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
        'dtpBillDate
        '
        Me.dtpBillDate.Location = New System.Drawing.Point(619, 51)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.Size = New System.Drawing.Size(134, 21)
        Me.dtpBillDate.TabIndex = 210
        '
        'dtpDeliveryDate
        '
        Me.dtpDeliveryDate.Location = New System.Drawing.Point(619, 4)
        Me.dtpDeliveryDate.Name = "dtpDeliveryDate"
        Me.dtpDeliveryDate.Size = New System.Drawing.Size(134, 21)
        Me.dtpDeliveryDate.TabIndex = 7
        '
        'dtpDocumentDate
        '
        Me.dtpDocumentDate.Location = New System.Drawing.Point(86, 6)
        Me.dtpDocumentDate.Name = "dtpDocumentDate"
        Me.dtpDocumentDate.Size = New System.Drawing.Size(112, 21)
        Me.dtpDocumentDate.TabIndex = 2
        '
        'frmJobIssue
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(998, 601)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmJobIssue"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Job Work Issue"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.tabControlDetail.ResumeLayout(False)
        Me.tabNewProductionItem.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ToolStrip4.ResumeLayout(False)
        Me.ToolStrip4.PerformLayout()
        CType(Me.dgItemIssueDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabReturnItemDetail.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.ToolStrip5.ResumeLayout(False)
        Me.ToolStrip5.PerformLayout()
        CType(Me.dgItemReceivedDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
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
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlSearch As System.Windows.Forms.Panel
    Friend WithEvents txtSearchStatus As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchProcess As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchWorker As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtProcess As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtWorker As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtPurchaseBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents btnPurchaseBillHelp As System.Windows.Forms.Button
    Friend WithEvents txtReferenceNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents tabControlDetail As System.Windows.Forms.TabControl
    Friend WithEvents tabNewProductionItem As System.Windows.Forms.TabPage
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents tabReturnItemDetail As System.Windows.Forms.TabPage
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents btnIssueAdd As System.Windows.Forms.Button
    Friend WithEvents txtIssueAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtIssueRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtIssueQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents txtItemIssue As platinumTextbox.platinumTextBox
    Friend WithEvents dgItemIssueDetail As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip4 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel4 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblIssueTotalQuantity As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents lblIssueTotalPcs As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents lblIssueTotalAmount As System.Windows.Forms.ToolStripLabel
    Friend WithEvents dgItemReceivedDetail As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip5 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel5 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblReceivedTotalQuantity As System.Windows.Forms.ToolStripLabel
    Friend WithEvents txtProductionColor As platinumTextbox.platinumTextBox
    Friend WithEvents txtLabourPerQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents txtProductionSize As platinumTextbox.platinumTextBox
    Friend WithEvents btnReceivedAdd As System.Windows.Forms.Button
    Friend WithEvents txtReceivedQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents txtItemReceived As platinumTextbox.platinumTextBox
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel6 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel3 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents txtIssueColor As platinumTextbox.platinumTextBox
    Friend WithEvents txtIssueSize As platinumTextbox.platinumTextBox
    Friend WithEvents txtIssueDesignNo As platinumTextbox.platinumTextBox
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Worker As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Process As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReferenecNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Status As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtSearchReferenceNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtProductionLotNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtProductionDesignNo As platinumTextbox.platinumTextBox
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TagItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IssueDesignCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IssueDesignNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IssueSizeCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IssueSizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IssueColorCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IssueColorName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Pcs As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CostRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Amount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CalculateForAverage As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents chkCalculateAverage As System.Windows.Forms.CheckBox
    Friend WithEvents btnHelpJobReceived As System.Windows.Forms.Button
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtPendingJobRecievedEntry As platinumTextbox.platinumTextBox
    Friend WithEvents btnJobOrderHelp As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtJobOrder As platinumTextbox.platinumTextBox
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DesignNoCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DesignNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LotNoCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LotNoName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ColorCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ColorName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LabourPerQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents JobOrderDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchGrid As GUI.SearchControl
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpExit As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents dtpDeliveryDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpBillDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpDocumentDate As System.Windows.Forms.DateTimePicker
End Class
