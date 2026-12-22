<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAgentReceipt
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAgentReceipt))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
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
        Me.btnJV = New System.Windows.Forms.ToolStripButton
        Me.btnJVSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lblInstructions = New System.Windows.Forms.ToolStripLabel
        Me.lblHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNo = New System.Windows.Forms.ToolStripLabel
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.pnlPendingBillDetail = New System.Windows.Forms.Panel
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.txtDiscountAmount = New platinumTextbox.platinumTextBox
        Me.txtPendingAmount = New platinumTextbox.platinumTextBox
        Me.txtPaidAmount = New platinumTextbox.platinumTextBox
        Me.txtReturnAmount = New platinumTextbox.platinumTextBox
        Me.txtBillAmount = New platinumTextbox.platinumTextBox
        Me.dtpBillDate = New System.Windows.Forms.DateTimePicker
        Me.txtBillNo = New platinumTextbox.platinumTextBox
        Me.dgReceiptDetail = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.VoucherTypeCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ParticularAMount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReturnAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SettleAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PeningAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.KasarAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip2 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.Label5 = New System.Windows.Forms.Label
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.pnlPaymentDetail = New System.Windows.Forms.Panel
        Me.txtTotalDiscountAmount = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.pnlBankPaymentDetail = New System.Windows.Forms.Panel
        Me.dtpChequeDate = New System.Windows.Forms.DateTimePicker
        Me.txtChequeNo = New platinumTextbox.platinumTextBox
        Me.lblPaymentMode = New System.Windows.Forms.Label
        Me.lblPaymentDate = New System.Windows.Forms.Label
        Me.txtBankCharges = New platinumTextbox.platinumTextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.cmbPaymentMode = New System.Windows.Forms.ComboBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtAmount = New platinumTextbox.platinumTextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.txtFrom = New platinumTextbox.platinumTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Button1 = New System.Windows.Forms.Button
        Me.lblAccountBalance = New System.Windows.Forms.Label
        Me.txtAccount = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.btnItemCat = New System.Windows.Forms.Button
        Me.dtpDocumentDate = New System.Windows.Forms.DateTimePicker
        Me.Label4 = New System.Windows.Forms.Label
        Me.lblBankBalace = New System.Windows.Forms.Label
        Me.txtBankAccount = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlGrid = New System.Windows.Forms.Panel
        Me.txtSearchChequeNo = New platinumTextbox.platinumTextBox
        Me.txtSearchNetAmount = New platinumTextbox.platinumTextBox
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.txtSearchCity = New platinumTextbox.platinumTextBox
        Me.txtSearchReceiptNo = New platinumTextbox.platinumTextBox
        Me.txtSearchAccountName = New platinumTextbox.platinumTextBox
        Me.btnSearchRefresh = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReceiptNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.City = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SettlementAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchControl = New GUI.SearchControl
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.pnlPendingBillDetail.SuspendLayout()
        CType(Me.dgReceiptDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.pnlPaymentDetail.SuspendLayout()
        Me.pnlBankPaymentDetail.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnPrintSeparator, Me.btnJV, Me.btnJVSeperator, Me.btnExit, Me.lblInstruction, Me.lblInstructions, Me.lblHeader, Me.lblDocumentNo})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(813, 45)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 14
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
        Me.btnAddSeparator.Size = New System.Drawing.Size(6, 45)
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
        Me.btnEditSeparator.Size = New System.Drawing.Size(6, 45)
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
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 45)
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
        'btnDeleteSeparator
        '
        Me.btnDeleteSeparator.Name = "btnDeleteSeparator"
        Me.btnDeleteSeparator.Size = New System.Drawing.Size(6, 45)
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.GUI.My.Resources.Resources.cancel
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(54, 42)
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
        'btnJVSeperator
        '
        Me.btnJVSeperator.Name = "btnJVSeperator"
        Me.btnJVSeperator.Size = New System.Drawing.Size(6, 45)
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
        Me.lblInstruction.Size = New System.Drawing.Size(0, 42)
        '
        'lblInstructions
        '
        Me.lblInstructions.AutoSize = False
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.lblInstructions.ForeColor = System.Drawing.Color.Red
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(150, 40)
        '
        'lblHeader
        '
        Me.lblHeader.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeader.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(196, 42)
        Me.lblHeader.Text = "Vourcher Receipt"
        '
        'lblDocumentNo
        '
        Me.lblDocumentNo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNo.Name = "lblDocumentNo"
        Me.lblDocumentNo.Size = New System.Drawing.Size(0, 42)
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(-1, 49)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(815, 468)
        Me.TabControlMain.TabIndex = 0
        Me.TabControlMain.TabStop = False
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(807, 442)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.pnlPendingBillDetail)
        Me.pnlEntry.Controls.Add(Me.Panel4)
        Me.pnlEntry.Controls.Add(Me.pnlPaymentDetail)
        Me.pnlEntry.Controls.Add(Me.Panel2)
        Me.pnlEntry.Controls.Add(Me.Panel1)
        Me.pnlEntry.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlEntry.Location = New System.Drawing.Point(3, 3)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(801, 436)
        Me.pnlEntry.TabIndex = 0
        '
        'pnlPendingBillDetail
        '
        Me.pnlPendingBillDetail.BackColor = System.Drawing.Color.LightSteelBlue
        Me.pnlPendingBillDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlPendingBillDetail.Controls.Add(Me.btnDetailAdd)
        Me.pnlPendingBillDetail.Controls.Add(Me.txtDiscountAmount)
        Me.pnlPendingBillDetail.Controls.Add(Me.txtPendingAmount)
        Me.pnlPendingBillDetail.Controls.Add(Me.txtPaidAmount)
        Me.pnlPendingBillDetail.Controls.Add(Me.txtReturnAmount)
        Me.pnlPendingBillDetail.Controls.Add(Me.txtBillAmount)
        Me.pnlPendingBillDetail.Controls.Add(Me.dtpBillDate)
        Me.pnlPendingBillDetail.Controls.Add(Me.txtBillNo)
        Me.pnlPendingBillDetail.Controls.Add(Me.dgReceiptDetail)
        Me.pnlPendingBillDetail.Controls.Add(Me.ToolStrip2)
        Me.pnlPendingBillDetail.Controls.Add(Me.Label5)
        Me.pnlPendingBillDetail.Location = New System.Drawing.Point(3, 98)
        Me.pnlPendingBillDetail.Name = "pnlPendingBillDetail"
        Me.pnlPendingBillDetail.Size = New System.Drawing.Size(790, 203)
        Me.pnlPendingBillDetail.TabIndex = 17
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.AutoSize = True
        Me.btnDetailAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.Location = New System.Drawing.Point(749, 26)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(30, 24)
        Me.btnDetailAdd.TabIndex = 25
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        '
        'txtDiscountAmount
        '
        Me.txtDiscountAmount.BackColor = System.Drawing.Color.White
        Me.txtDiscountAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountAmount.Location = New System.Drawing.Point(643, 28)
        Me.txtDiscountAmount.MaxLength = 50
        Me.txtDiscountAmount.Name = "txtDiscountAmount"
        Me.txtDiscountAmount.Required = False
        Me.txtDiscountAmount.ShowErrorIcon = True
        Me.txtDiscountAmount.Size = New System.Drawing.Size(100, 21)
        Me.txtDiscountAmount.TabIndex = 24
        Me.txtDiscountAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountAmount.TextBox = ""
        Me.txtDiscountAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtPendingAmount
        '
        Me.txtPendingAmount.BackColor = System.Drawing.Color.White
        Me.txtPendingAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPendingAmount.Location = New System.Drawing.Point(524, 28)
        Me.txtPendingAmount.MaxLength = 50
        Me.txtPendingAmount.Name = "txtPendingAmount"
        Me.txtPendingAmount.Required = False
        Me.txtPendingAmount.ShowErrorIcon = True
        Me.txtPendingAmount.Size = New System.Drawing.Size(118, 21)
        Me.txtPendingAmount.TabIndex = 23
        Me.txtPendingAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPendingAmount.TextBox = ""
        Me.txtPendingAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtPaidAmount
        '
        Me.txtPaidAmount.BackColor = System.Drawing.Color.White
        Me.txtPaidAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPaidAmount.Enabled = False
        Me.txtPaidAmount.Location = New System.Drawing.Point(424, 28)
        Me.txtPaidAmount.MaxLength = 50
        Me.txtPaidAmount.Name = "txtPaidAmount"
        Me.txtPaidAmount.Required = False
        Me.txtPaidAmount.ShowErrorIcon = True
        Me.txtPaidAmount.Size = New System.Drawing.Size(99, 21)
        Me.txtPaidAmount.TabIndex = 22
        Me.txtPaidAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtPaidAmount.TextBox = ""
        Me.txtPaidAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtReturnAmount
        '
        Me.txtReturnAmount.BackColor = System.Drawing.Color.White
        Me.txtReturnAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReturnAmount.Location = New System.Drawing.Point(324, 28)
        Me.txtReturnAmount.MaxLength = 50
        Me.txtReturnAmount.Name = "txtReturnAmount"
        Me.txtReturnAmount.Required = False
        Me.txtReturnAmount.ShowErrorIcon = True
        Me.txtReturnAmount.Size = New System.Drawing.Size(99, 21)
        Me.txtReturnAmount.TabIndex = 21
        Me.txtReturnAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtReturnAmount.TextBox = ""
        Me.txtReturnAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtBillAmount
        '
        Me.txtBillAmount.BackColor = System.Drawing.Color.White
        Me.txtBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBillAmount.Enabled = False
        Me.txtBillAmount.Location = New System.Drawing.Point(223, 28)
        Me.txtBillAmount.MaxLength = 50
        Me.txtBillAmount.Name = "txtBillAmount"
        Me.txtBillAmount.Required = False
        Me.txtBillAmount.ShowErrorIcon = True
        Me.txtBillAmount.Size = New System.Drawing.Size(100, 21)
        Me.txtBillAmount.TabIndex = 20
        Me.txtBillAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillAmount.TextBox = ""
        Me.txtBillAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dtpBillDate
        '
        Me.dtpBillDate.CalendarFont = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.dtpBillDate.CustomFormat = "dd/MM/yy"
        Me.dtpBillDate.Enabled = False
        Me.dtpBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBillDate.Location = New System.Drawing.Point(126, 28)
        Me.dtpBillDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpBillDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.ShowUpDown = True
        Me.dtpBillDate.Size = New System.Drawing.Size(96, 21)
        Me.dtpBillDate.TabIndex = 19
        '
        'txtBillNo
        '
        Me.txtBillNo.BackColor = System.Drawing.Color.White
        Me.txtBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBillNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBillNo.Location = New System.Drawing.Point(1, 28)
        Me.txtBillNo.MaxLength = 50
        Me.txtBillNo.Name = "txtBillNo"
        Me.txtBillNo.Required = False
        Me.txtBillNo.ShowErrorIcon = True
        Me.txtBillNo.Size = New System.Drawing.Size(123, 21)
        Me.txtBillNo.TabIndex = 18
        Me.txtBillNo.TabStop = False
        Me.txtBillNo.TextBox = ""
        Me.txtBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgReceiptDetail
        '
        Me.dgReceiptDetail.AllowUserToAddRows = False
        Me.dgReceiptDetail.AllowUserToDeleteRows = False
        Me.dgReceiptDetail.AllowUserToResizeRows = False
        Me.dgReceiptDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgReceiptDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgReceiptDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgReceiptDetail.ColumnHeadersHeight = 25
        Me.dgReceiptDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.TaxDetailCode, Me.TaxDetailHeaderCode, Me.VoucherTypeCode, Me.BillNo, Me.BillDate, Me.ParticularAMount, Me.ReturnAmount, Me.SettleAmount, Me.PeningAmount, Me.KasarAmount})
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgReceiptDetail.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgReceiptDetail.EnableHeadersVisualStyles = False
        Me.dgReceiptDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgReceiptDetail.Location = New System.Drawing.Point(1, 53)
        Me.dgReceiptDetail.Name = "dgReceiptDetail"
        Me.dgReceiptDetail.RowHeadersVisible = False
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White
        Me.dgReceiptDetail.RowsDefaultCellStyle = DataGridViewCellStyle8
        Me.dgReceiptDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgReceiptDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgReceiptDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgReceiptDetail.Size = New System.Drawing.Size(786, 147)
        Me.dgReceiptDetail.TabIndex = 35
        Me.dgReceiptDetail.TabStop = False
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
        'VoucherTypeCode
        '
        Me.VoucherTypeCode.HeaderText = "VoucherTypeCode"
        Me.VoucherTypeCode.Name = "VoucherTypeCode"
        Me.VoucherTypeCode.Visible = False
        '
        'BillNo
        '
        Me.BillNo.HeaderText = "Bill No"
        Me.BillNo.Name = "BillNo"
        Me.BillNo.ReadOnly = True
        Me.BillNo.Width = 120
        '
        'BillDate
        '
        DataGridViewCellStyle2.Format = "dd-MM-yyyy"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.BillDate.HeaderText = "Date"
        Me.BillDate.Name = "BillDate"
        Me.BillDate.ReadOnly = True
        '
        'ParticularAMount
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.ParticularAMount.DefaultCellStyle = DataGridViewCellStyle3
        Me.ParticularAMount.HeaderText = "Bill Amount"
        Me.ParticularAMount.Name = "ParticularAMount"
        Me.ParticularAMount.ReadOnly = True
        '
        'ReturnAmount
        '
        Me.ReturnAmount.HeaderText = "RD. Amount"
        Me.ReturnAmount.Name = "ReturnAmount"
        '
        'SettleAmount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.SettleAmount.DefaultCellStyle = DataGridViewCellStyle4
        Me.SettleAmount.HeaderText = "Paid Amount"
        Me.SettleAmount.Name = "SettleAmount"
        Me.SettleAmount.ReadOnly = True
        '
        'PeningAmount
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.PeningAmount.DefaultCellStyle = DataGridViewCellStyle5
        Me.PeningAmount.HeaderText = "Pending Amount"
        Me.PeningAmount.Name = "PeningAmount"
        Me.PeningAmount.Width = 120
        '
        'KasarAmount
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.KasarAmount.DefaultCellStyle = DataGridViewCellStyle6
        Me.KasarAmount.HeaderText = "Less Amount"
        Me.KasarAmount.Name = "KasarAmount"
        '
        'ToolStrip2
        '
        Me.ToolStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel1})
        Me.ToolStrip2.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip2.Name = "ToolStrip2"
        Me.ToolStrip2.Size = New System.Drawing.Size(788, 25)
        Me.ToolStrip2.TabIndex = 17
        Me.ToolStrip2.Text = "ToolStrip2"
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel1.ForeColor = System.Drawing.Color.Navy
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(172, 22)
        Me.ToolStripLabel1.Text = "Receipt Against Vouchers"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(427, 18)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(0, 13)
        Me.Label5.TabIndex = 16
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.txtNotes)
        Me.Panel4.Controls.Add(Me.Label8)
        Me.Panel4.Location = New System.Drawing.Point(3, 374)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(791, 58)
        Me.Panel4.TabIndex = 12
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Location = New System.Drawing.Point(128, 4)
        Me.txtNotes.MaxLength = 100
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(638, 47)
        Me.txtNotes.TabIndex = 13
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(10, 4)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(69, 13)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Narration"
        '
        'pnlPaymentDetail
        '
        Me.pnlPaymentDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlPaymentDetail.Controls.Add(Me.txtTotalDiscountAmount)
        Me.pnlPaymentDetail.Controls.Add(Me.Label3)
        Me.pnlPaymentDetail.Controls.Add(Me.pnlBankPaymentDetail)
        Me.pnlPaymentDetail.Controls.Add(Me.txtBankCharges)
        Me.pnlPaymentDetail.Controls.Add(Me.Label14)
        Me.pnlPaymentDetail.Controls.Add(Me.cmbPaymentMode)
        Me.pnlPaymentDetail.Controls.Add(Me.Label13)
        Me.pnlPaymentDetail.Controls.Add(Me.txtAmount)
        Me.pnlPaymentDetail.Controls.Add(Me.Label10)
        Me.pnlPaymentDetail.Location = New System.Drawing.Point(3, 304)
        Me.pnlPaymentDetail.Name = "pnlPaymentDetail"
        Me.pnlPaymentDetail.Size = New System.Drawing.Size(791, 66)
        Me.pnlPaymentDetail.TabIndex = 4
        '
        'txtTotalDiscountAmount
        '
        Me.txtTotalDiscountAmount.BackColor = System.Drawing.Color.White
        Me.txtTotalDiscountAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalDiscountAmount.Location = New System.Drawing.Point(656, 37)
        Me.txtTotalDiscountAmount.MaxLength = 50
        Me.txtTotalDiscountAmount.Name = "txtTotalDiscountAmount"
        Me.txtTotalDiscountAmount.Required = False
        Me.txtTotalDiscountAmount.ShowErrorIcon = True
        Me.txtTotalDiscountAmount.Size = New System.Drawing.Size(103, 21)
        Me.txtTotalDiscountAmount.TabIndex = 11
        Me.txtTotalDiscountAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTotalDiscountAmount.TextBox = ""
        Me.txtTotalDiscountAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(528, 41)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(117, 13)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "Discount Amount"
        '
        'pnlBankPaymentDetail
        '
        Me.pnlBankPaymentDetail.Controls.Add(Me.dtpChequeDate)
        Me.pnlBankPaymentDetail.Controls.Add(Me.txtChequeNo)
        Me.pnlBankPaymentDetail.Controls.Add(Me.lblPaymentMode)
        Me.pnlBankPaymentDetail.Controls.Add(Me.lblPaymentDate)
        Me.pnlBankPaymentDetail.Location = New System.Drawing.Point(302, 1)
        Me.pnlBankPaymentDetail.Name = "pnlBankPaymentDetail"
        Me.pnlBankPaymentDetail.Size = New System.Drawing.Size(464, 32)
        Me.pnlBankPaymentDetail.TabIndex = 6
        '
        'dtpChequeDate
        '
        Me.dtpChequeDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpChequeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpChequeDate.Location = New System.Drawing.Point(326, 4)
        Me.dtpChequeDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpChequeDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpChequeDate.Name = "dtpChequeDate"
        Me.dtpChequeDate.ShowUpDown = True
        Me.dtpChequeDate.Size = New System.Drawing.Size(115, 21)
        Me.dtpChequeDate.TabIndex = 8
        '
        'txtChequeNo
        '
        Me.txtChequeNo.BackColor = System.Drawing.Color.White
        Me.txtChequeNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtChequeNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChequeNo.Location = New System.Drawing.Point(105, 6)
        Me.txtChequeNo.MaxLength = 50
        Me.txtChequeNo.Name = "txtChequeNo"
        Me.txtChequeNo.Required = False
        Me.txtChequeNo.ShowErrorIcon = True
        Me.txtChequeNo.Size = New System.Drawing.Size(103, 21)
        Me.txtChequeNo.TabIndex = 7
        Me.txtChequeNo.TextBox = ""
        Me.txtChequeNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'lblPaymentMode
        '
        Me.lblPaymentMode.AutoSize = True
        Me.lblPaymentMode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPaymentMode.Location = New System.Drawing.Point(6, 10)
        Me.lblPaymentMode.Name = "lblPaymentMode"
        Me.lblPaymentMode.Size = New System.Drawing.Size(76, 13)
        Me.lblPaymentMode.TabIndex = 20
        Me.lblPaymentMode.Text = "Cheque No"
        '
        'lblPaymentDate
        '
        Me.lblPaymentDate.AutoSize = True
        Me.lblPaymentDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblPaymentDate.Location = New System.Drawing.Point(219, 8)
        Me.lblPaymentDate.Name = "lblPaymentDate"
        Me.lblPaymentDate.Size = New System.Drawing.Size(89, 13)
        Me.lblPaymentDate.TabIndex = 23
        Me.lblPaymentDate.Text = "Cheque Date"
        '
        'txtBankCharges
        '
        Me.txtBankCharges.BackColor = System.Drawing.Color.White
        Me.txtBankCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankCharges.Location = New System.Drawing.Point(407, 37)
        Me.txtBankCharges.MaxLength = 50
        Me.txtBankCharges.Name = "txtBankCharges"
        Me.txtBankCharges.Required = False
        Me.txtBankCharges.ShowErrorIcon = True
        Me.txtBankCharges.Size = New System.Drawing.Size(103, 21)
        Me.txtBankCharges.TabIndex = 10
        Me.txtBankCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBankCharges.TextBox = ""
        Me.txtBankCharges.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(307, 41)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(96, 13)
        Me.Label14.TabIndex = 27
        Me.Label14.Text = "Bank Charges"
        '
        'cmbPaymentMode
        '
        Me.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPaymentMode.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbPaymentMode.FormattingEnabled = True
        Me.cmbPaymentMode.Items.AddRange(New Object() {"Cash", "Cheque", "DD", "NEFT", "RTGS", "Card", "Other"})
        Me.cmbPaymentMode.Location = New System.Drawing.Point(128, 7)
        Me.cmbPaymentMode.Name = "cmbPaymentMode"
        Me.cmbPaymentMode.Size = New System.Drawing.Size(145, 22)
        Me.cmbPaymentMode.TabIndex = 5
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(10, 11)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(102, 13)
        Me.Label13.TabIndex = 17
        Me.Label13.Text = "Payment Mode"
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.White
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Location = New System.Drawing.Point(128, 35)
        Me.txtAmount.MaxLength = 50
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Required = False
        Me.txtAmount.ShowErrorIcon = True
        Me.txtAmount.Size = New System.Drawing.Size(146, 21)
        Me.txtAmount.TabIndex = 9
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmount.TextBox = ""
        Me.txtAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(10, 39)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(57, 13)
        Me.Label10.TabIndex = 25
        Me.Label10.Text = "Amount"
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtFrom)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.Button1)
        Me.Panel2.Controls.Add(Me.lblAccountBalance)
        Me.Panel2.Controls.Add(Me.txtAccount)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(3, 63)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(790, 32)
        Me.Panel2.TabIndex = 2
        '
        'txtFrom
        '
        Me.txtFrom.BackColor = System.Drawing.Color.White
        Me.txtFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFrom.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFrom.Location = New System.Drawing.Point(94, 4)
        Me.txtFrom.MaxLength = 50
        Me.txtFrom.Name = "txtFrom"
        Me.txtFrom.Required = False
        Me.txtFrom.ShowErrorIcon = True
        Me.txtFrom.Size = New System.Drawing.Size(256, 21)
        Me.txtFrom.TabIndex = 4
        Me.txtFrom.TextBox = ""
        Me.txtFrom.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(54, 8)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 13)
        Me.Label6.TabIndex = 353
        Me.Label6.Text = "To"
        '
        'Button1
        '
        Me.Button1.AutoSize = True
        Me.Button1.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(677, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(30, 24)
        Me.Button1.TabIndex = 351
        Me.Button1.UseVisualStyleBackColor = True
        '
        'lblAccountBalance
        '
        Me.lblAccountBalance.AutoSize = True
        Me.lblAccountBalance.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAccountBalance.Location = New System.Drawing.Point(737, 6)
        Me.lblAccountBalance.Name = "lblAccountBalance"
        Me.lblAccountBalance.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountBalance.TabIndex = 16
        '
        'txtAccount
        '
        Me.txtAccount.BackColor = System.Drawing.Color.White
        Me.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAccount.Location = New System.Drawing.Point(413, 4)
        Me.txtAccount.MaxLength = 50
        Me.txtAccount.Name = "txtAccount"
        Me.txtAccount.Required = False
        Me.txtAccount.ShowErrorIcon = True
        Me.txtAccount.Size = New System.Drawing.Size(242, 21)
        Me.txtAccount.TabIndex = 3
        Me.txtAccount.TextBox = ""
        Me.txtAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(366, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(41, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "From"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.btnItemCat)
        Me.Panel1.Controls.Add(Me.dtpDocumentDate)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.lblBankBalace)
        Me.Panel1.Controls.Add(Me.txtBankAccount)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.cmbCompany)
        Me.Panel1.Controls.Add(Me.Label44)
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(790, 57)
        Me.Panel1.TabIndex = 0
        Me.Panel1.TabStop = True
        '
        'btnItemCat
        '
        Me.btnItemCat.AutoSize = True
        Me.btnItemCat.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnItemCat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemCat.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemCat.Location = New System.Drawing.Point(441, 27)
        Me.btnItemCat.Name = "btnItemCat"
        Me.btnItemCat.Size = New System.Drawing.Size(30, 24)
        Me.btnItemCat.TabIndex = 351
        Me.btnItemCat.UseVisualStyleBackColor = True
        '
        'dtpDocumentDate
        '
        Me.dtpDocumentDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDocumentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDocumentDate.Location = New System.Drawing.Point(128, 4)
        Me.dtpDocumentDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpDocumentDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpDocumentDate.Name = "dtpDocumentDate"
        Me.dtpDocumentDate.ShowUpDown = True
        Me.dtpDocumentDate.Size = New System.Drawing.Size(115, 21)
        Me.dtpDocumentDate.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label4.Location = New System.Drawing.Point(10, 8)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(106, 13)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Document Date"
        '
        'lblBankBalace
        '
        Me.lblBankBalace.AutoSize = True
        Me.lblBankBalace.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBankBalace.Location = New System.Drawing.Point(470, 35)
        Me.lblBankBalace.Name = "lblBankBalace"
        Me.lblBankBalace.Size = New System.Drawing.Size(0, 13)
        Me.lblBankBalace.TabIndex = 36
        '
        'txtBankAccount
        '
        Me.txtBankAccount.BackColor = System.Drawing.Color.White
        Me.txtBankAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBankAccount.Location = New System.Drawing.Point(128, 29)
        Me.txtBankAccount.MaxLength = 50
        Me.txtBankAccount.Name = "txtBankAccount"
        Me.txtBankAccount.Required = False
        Me.txtBankAccount.ShowErrorIcon = True
        Me.txtBankAccount.Size = New System.Drawing.Size(307, 21)
        Me.txtBankAccount.TabIndex = 2
        Me.txtBankAccount.TextBox = ""
        Me.txtBankAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(10, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Bank A/c"
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(543, 3)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(240, 22)
        Me.cmbCompany.TabIndex = 4
        Me.cmbCompany.TabStop = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label44.Location = New System.Drawing.Point(466, 8)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(67, 13)
        Me.Label44.TabIndex = 4
        Me.Label44.Text = "Company"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.pnlGrid)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(807, 442)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlGrid
        '
        Me.pnlGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrid.Controls.Add(Me.txtSearchChequeNo)
        Me.pnlGrid.Controls.Add(Me.txtSearchNetAmount)
        Me.pnlGrid.Controls.Add(Me.txtSearchDate)
        Me.pnlGrid.Controls.Add(Me.txtSearchCity)
        Me.pnlGrid.Controls.Add(Me.txtSearchReceiptNo)
        Me.pnlGrid.Controls.Add(Me.txtSearchAccountName)
        Me.pnlGrid.Controls.Add(Me.btnSearchRefresh)
        Me.pnlGrid.Controls.Add(Me.dgSearch)
        Me.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrid.Location = New System.Drawing.Point(3, 3)
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Size = New System.Drawing.Size(801, 436)
        Me.pnlGrid.TabIndex = 1
        '
        'txtSearchChequeNo
        '
        Me.txtSearchChequeNo.BackColor = System.Drawing.Color.White
        Me.txtSearchChequeNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchChequeNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchChequeNo.Location = New System.Drawing.Point(656, 3)
        Me.txtSearchChequeNo.MaxLength = 50
        Me.txtSearchChequeNo.Name = "txtSearchChequeNo"
        Me.txtSearchChequeNo.Required = False
        Me.txtSearchChequeNo.ShowErrorIcon = True
        Me.txtSearchChequeNo.Size = New System.Drawing.Size(90, 21)
        Me.txtSearchChequeNo.TabIndex = 68
        Me.txtSearchChequeNo.TextBox = ""
        Me.txtSearchChequeNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchNetAmount
        '
        Me.txtSearchNetAmount.BackColor = System.Drawing.Color.White
        Me.txtSearchNetAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNetAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNetAmount.Location = New System.Drawing.Point(565, 3)
        Me.txtSearchNetAmount.MaxLength = 50
        Me.txtSearchNetAmount.Name = "txtSearchNetAmount"
        Me.txtSearchNetAmount.Required = False
        Me.txtSearchNetAmount.ShowErrorIcon = True
        Me.txtSearchNetAmount.Size = New System.Drawing.Size(90, 21)
        Me.txtSearchNetAmount.TabIndex = 67
        Me.txtSearchNetAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSearchNetAmount.TextBox = ""
        Me.txtSearchNetAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSearchDate
        '
        Me.txtSearchDate.BackColor = System.Drawing.Color.White
        Me.txtSearchDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchDate.Location = New System.Drawing.Point(3, 3)
        Me.txtSearchDate.MaxLength = 50
        Me.txtSearchDate.Name = "txtSearchDate"
        Me.txtSearchDate.Required = False
        Me.txtSearchDate.ShowErrorIcon = True
        Me.txtSearchDate.Size = New System.Drawing.Size(91, 21)
        Me.txtSearchDate.TabIndex = 64
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchCity
        '
        Me.txtSearchCity.BackColor = System.Drawing.Color.White
        Me.txtSearchCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCity.Location = New System.Drawing.Point(416, 3)
        Me.txtSearchCity.MaxLength = 50
        Me.txtSearchCity.Name = "txtSearchCity"
        Me.txtSearchCity.Required = False
        Me.txtSearchCity.ShowErrorIcon = True
        Me.txtSearchCity.Size = New System.Drawing.Size(148, 21)
        Me.txtSearchCity.TabIndex = 62
        Me.txtSearchCity.TextBox = ""
        Me.txtSearchCity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchReceiptNo
        '
        Me.txtSearchReceiptNo.BackColor = System.Drawing.Color.White
        Me.txtSearchReceiptNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchReceiptNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchReceiptNo.Location = New System.Drawing.Point(95, 3)
        Me.txtSearchReceiptNo.MaxLength = 50
        Me.txtSearchReceiptNo.Name = "txtSearchReceiptNo"
        Me.txtSearchReceiptNo.Required = False
        Me.txtSearchReceiptNo.ShowErrorIcon = True
        Me.txtSearchReceiptNo.Size = New System.Drawing.Size(99, 21)
        Me.txtSearchReceiptNo.TabIndex = 60
        Me.txtSearchReceiptNo.TextBox = ""
        Me.txtSearchReceiptNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchAccountName
        '
        Me.txtSearchAccountName.BackColor = System.Drawing.Color.White
        Me.txtSearchAccountName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchAccountName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchAccountName.Location = New System.Drawing.Point(195, 3)
        Me.txtSearchAccountName.MaxLength = 50
        Me.txtSearchAccountName.Name = "txtSearchAccountName"
        Me.txtSearchAccountName.Required = False
        Me.txtSearchAccountName.ShowErrorIcon = True
        Me.txtSearchAccountName.Size = New System.Drawing.Size(220, 21)
        Me.txtSearchAccountName.TabIndex = 59
        Me.txtSearchAccountName.TextBox = ""
        Me.txtSearchAccountName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnSearchRefresh
        '
        Me.btnSearchRefresh.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnSearchRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearchRefresh.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearchRefresh.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSearchRefresh.Location = New System.Drawing.Point(764, 1)
        Me.btnSearchRefresh.Name = "btnSearchRefresh"
        Me.btnSearchRefresh.Size = New System.Drawing.Size(32, 24)
        Me.btnSearchRefresh.TabIndex = 56
        Me.btnSearchRefresh.TabStop = False
        Me.btnSearchRefresh.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSearchRefresh.UseVisualStyleBackColor = True
        '
        'dgSearch
        '
        Me.dgSearch.AllowUserToAddRows = False
        Me.dgSearch.AllowUserToDeleteRows = False
        Me.dgSearch.AllowUserToResizeRows = False
        Me.dgSearch.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.DocumentDate, Me.ReceiptNo, Me.ItemName, Me.City, Me.Amount, Me.SettlementAmount})
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle16
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(2, 28)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle17
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(796, 405)
        Me.dgSearch.TabIndex = 1
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'DocumentDate
        '
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.Format = "d"
        DataGridViewCellStyle10.NullValue = Nothing
        Me.DocumentDate.DefaultCellStyle = DataGridViewCellStyle10
        Me.DocumentDate.HeaderText = "Date"
        Me.DocumentDate.Name = "DocumentDate"
        Me.DocumentDate.ReadOnly = True
        Me.DocumentDate.Width = 90
        '
        'ReceiptNo
        '
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReceiptNo.DefaultCellStyle = DataGridViewCellStyle11
        Me.ReceiptNo.HeaderText = "Document No"
        Me.ReceiptNo.Name = "ReceiptNo"
        Me.ReceiptNo.ReadOnly = True
        '
        'ItemName
        '
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle12
        Me.ItemName.HeaderText = "Account Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 220
        '
        'City
        '
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.City.DefaultCellStyle = DataGridViewCellStyle13
        Me.City.HeaderText = "City"
        Me.City.Name = "City"
        Me.City.ReadOnly = True
        Me.City.Width = 150
        '
        'Amount
        '
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.Format = "N2"
        DataGridViewCellStyle14.NullValue = Nothing
        Me.Amount.DefaultCellStyle = DataGridViewCellStyle14
        Me.Amount.HeaderText = "Amount"
        Me.Amount.Name = "Amount"
        Me.Amount.ReadOnly = True
        Me.Amount.Width = 90
        '
        'SettlementAmount
        '
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.NullValue = Nothing
        Me.SettlementAmount.DefaultCellStyle = DataGridViewCellStyle15
        Me.SettlementAmount.HeaderText = "Cheque No"
        Me.SettlementAmount.Name = "SettlementAmount"
        Me.SettlementAmount.ReadOnly = True
        Me.SettlementAmount.Width = 90
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightSteelBlue
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(-1, 0)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(814, 514)
        Me.pnlHelpGrid.TabIndex = 40
        Me.pnlHelpGrid.Visible = False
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
        Me.SearchControl.Size = New System.Drawing.Size(811, 478)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(730, 4)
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
        Me.btnHelpClose.Location = New System.Drawing.Point(762, 4)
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
        'frmAgentReceipt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(813, 516)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmAgentReceipt"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Vourcher Receipt"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlPendingBillDetail.ResumeLayout(False)
        Me.pnlPendingBillDetail.PerformLayout()
        CType(Me.dgReceiptDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip2.ResumeLayout(False)
        Me.ToolStrip2.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.pnlPaymentDetail.ResumeLayout(False)
        Me.pnlPaymentDetail.PerformLayout()
        Me.pnlBankPaymentDetail.ResumeLayout(False)
        Me.pnlBankPaymentDetail.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.tabSearch.ResumeLayout(False)
        Me.pnlGrid.ResumeLayout(False)
        Me.pnlGrid.PerformLayout()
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
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents lblInstruction As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblInstructions As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblDocumentNo As System.Windows.Forms.ToolStripLabel
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents pnlEntry As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents pnlPaymentDetail As System.Windows.Forms.Panel
    Friend WithEvents pnlBankPaymentDetail As System.Windows.Forms.Panel
    Friend WithEvents txtChequeNo As platinumTextbox.platinumTextBox
    Friend WithEvents lblPaymentMode As System.Windows.Forms.Label
    Friend WithEvents lblPaymentDate As System.Windows.Forms.Label
    Friend WithEvents txtBankCharges As platinumTextbox.platinumTextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents cmbPaymentMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblAccountBalance As System.Windows.Forms.Label
    Friend WithEvents txtAccount As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents lblBankBalace As System.Windows.Forms.Label
    Friend WithEvents txtBankAccount As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents txtSearchCity As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchReceiptNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchAccountName As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearchRefresh As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReceiptNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents City As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Amount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SettlementAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchChequeNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchNetAmount As platinumTextbox.platinumTextBox
    Friend WithEvents pnlPendingBillDetail As System.Windows.Forms.Panel
    Friend WithEvents dgReceiptDetail As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip2 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtTotalDiscountAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtBillAmount As platinumTextbox.platinumTextBox
    Friend WithEvents dtpBillDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtDiscountAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtPendingAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtPaidAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtReturnAmount As platinumTextbox.platinumTextBox
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents btnCancelSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnJV As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnJVSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents dtpDocumentDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents btnItemCat As System.Windows.Forms.Button
    Friend WithEvents dtpChequeDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnPrintSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents txtFrom As platinumTextbox.platinumTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VoucherTypeCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ParticularAMount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReturnAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SettleAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PeningAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KasarAmount As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
