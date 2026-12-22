<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCashPayment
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
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCashPayment))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.lblAccountBalance = New System.Windows.Forms.Label
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.dgPaymentDetail = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.VoucherTypeCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ParticularAMount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReturnAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SettleAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PeningAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.KasarAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip2 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.Label4 = New System.Windows.Forms.Label
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.dtpDocumentDate = New System.Windows.Forms.DateTimePicker
        Me.txtCashAccount = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.lblCashLedger = New System.Windows.Forms.Label
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtKasarAmount = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblAmountToWord = New System.Windows.Forms.Label
        Me.lblReceiptDay = New System.Windows.Forms.Label
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtAccount = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtAmount = New platinumTextbox.platinumTextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlGrid = New System.Windows.Forms.Panel
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.txtSearchCity = New platinumTextbox.platinumTextBox
        Me.txtSearchReceiptNo = New platinumTextbox.platinumTextBox
        Me.txtSearchAccountName = New platinumTextbox.platinumTextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReceiptNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.City = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn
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
        Me.btnJV = New System.Windows.Forms.ToolStripButton
        Me.btnJVSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstructions = New System.Windows.Forms.ToolStripLabel
        Me.lblHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNo = New System.Windows.Forms.ToolStripLabel
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.btnPrint = New System.Windows.Forms.ToolStripButton
        Me.btnPrintSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.dgPaymentDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HeaderToolBar.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(-1, 58)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(771, 475)
        Me.TabControlMain.TabIndex = 0
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(763, 449)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.lblAccountBalance)
        Me.pnlEntry.Controls.Add(Me.Panel3)
        Me.pnlEntry.Controls.Add(Me.Panel1)
        Me.pnlEntry.Controls.Add(Me.txtKasarAmount)
        Me.pnlEntry.Controls.Add(Me.Label2)
        Me.pnlEntry.Controls.Add(Me.lblAmountToWord)
        Me.pnlEntry.Controls.Add(Me.lblReceiptDay)
        Me.pnlEntry.Controls.Add(Me.txtNotes)
        Me.pnlEntry.Controls.Add(Me.Label8)
        Me.pnlEntry.Controls.Add(Me.txtAccount)
        Me.pnlEntry.Controls.Add(Me.Label1)
        Me.pnlEntry.Controls.Add(Me.txtAmount)
        Me.pnlEntry.Controls.Add(Me.Label10)
        Me.pnlEntry.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlEntry.Location = New System.Drawing.Point(3, 3)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(757, 443)
        Me.pnlEntry.TabIndex = 1
        '
        'lblAccountBalance
        '
        Me.lblAccountBalance.AutoSize = True
        Me.lblAccountBalance.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAccountBalance.Location = New System.Drawing.Point(500, 66)
        Me.lblAccountBalance.Name = "lblAccountBalance"
        Me.lblAccountBalance.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountBalance.TabIndex = 350
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightGray
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.dgPaymentDetail)
        Me.Panel3.Controls.Add(Me.ToolStrip2)
        Me.Panel3.Controls.Add(Me.Label4)
        Me.Panel3.Location = New System.Drawing.Point(3, 170)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(749, 269)
        Me.Panel3.TabIndex = 9
        '
        'dgPaymentDetail
        '
        Me.dgPaymentDetail.AllowUserToAddRows = False
        Me.dgPaymentDetail.AllowUserToDeleteRows = False
        Me.dgPaymentDetail.AllowUserToResizeRows = False
        Me.dgPaymentDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgPaymentDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgPaymentDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgPaymentDetail.ColumnHeadersHeight = 25
        Me.dgPaymentDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.TaxDetailCode, Me.TaxDetailHeaderCode, Me.VoucherTypeCode, Me.BillDate, Me.BillNo, Me.ParticularAMount, Me.ReturnAmount, Me.SettleAmount, Me.PeningAmount, Me.KasarAmount})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgPaymentDetail.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgPaymentDetail.EnableHeadersVisualStyles = False
        Me.dgPaymentDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgPaymentDetail.Location = New System.Drawing.Point(1, 27)
        Me.dgPaymentDetail.Name = "dgPaymentDetail"
        Me.dgPaymentDetail.RowHeadersVisible = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White
        Me.dgPaymentDetail.RowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgPaymentDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgPaymentDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgPaymentDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgPaymentDetail.Size = New System.Drawing.Size(745, 239)
        Me.dgPaymentDetail.TabIndex = 35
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
        'BillDate
        '
        DataGridViewCellStyle2.Format = "dd-MM-yyyy"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.BillDate.HeaderText = "Date"
        Me.BillDate.Name = "BillDate"
        Me.BillDate.ReadOnly = True
        '
        'BillNo
        '
        Me.BillNo.HeaderText = "Doc. No"
        Me.BillNo.Name = "BillNo"
        Me.BillNo.ReadOnly = True
        Me.BillNo.Width = 120
        '
        'ParticularAMount
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.ParticularAMount.DefaultCellStyle = DataGridViewCellStyle3
        Me.ParticularAMount.HeaderText = "Amount"
        Me.ParticularAMount.Name = "ParticularAMount"
        Me.ParticularAMount.ReadOnly = True
        '
        'ReturnAmount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.ReturnAmount.DefaultCellStyle = DataGridViewCellStyle4
        Me.ReturnAmount.HeaderText = "Return"
        Me.ReturnAmount.Name = "ReturnAmount"
        '
        'SettleAmount
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.SettleAmount.DefaultCellStyle = DataGridViewCellStyle5
        Me.SettleAmount.HeaderText = "Settle"
        Me.SettleAmount.Name = "SettleAmount"
        Me.SettleAmount.ReadOnly = True
        '
        'PeningAmount
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.PeningAmount.DefaultCellStyle = DataGridViewCellStyle6
        Me.PeningAmount.HeaderText = "To Pay"
        Me.PeningAmount.Name = "PeningAmount"
        '
        'KasarAmount
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = Nothing
        Me.KasarAmount.DefaultCellStyle = DataGridViewCellStyle7
        Me.KasarAmount.HeaderText = "Discount"
        Me.KasarAmount.Name = "KasarAmount"
        '
        'ToolStrip2
        '
        Me.ToolStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel1})
        Me.ToolStrip2.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip2.Name = "ToolStrip2"
        Me.ToolStrip2.Size = New System.Drawing.Size(747, 25)
        Me.ToolStrip2.TabIndex = 17
        Me.ToolStrip2.Text = "ToolStrip2"
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel1.ForeColor = System.Drawing.Color.Navy
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(181, 22)
        Me.ToolStripLabel1.Text = "Payment Against Vouchers"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(427, 18)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 13)
        Me.Label4.TabIndex = 16
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.dtpDocumentDate)
        Me.Panel1.Controls.Add(Me.txtCashAccount)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.lblCashLedger)
        Me.Panel1.Controls.Add(Me.cmbCompany)
        Me.Panel1.Controls.Add(Me.Label44)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Location = New System.Drawing.Point(4, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(747, 66)
        Me.Panel1.TabIndex = 2
        '
        'dtpDocumentDate
        '
        Me.dtpDocumentDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDocumentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDocumentDate.Location = New System.Drawing.Point(83, 5)
        Me.dtpDocumentDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpDocumentDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpDocumentDate.Name = "dtpDocumentDate"
        Me.dtpDocumentDate.ShowUpDown = True
        Me.dtpDocumentDate.Size = New System.Drawing.Size(108, 21)
        Me.dtpDocumentDate.TabIndex = 1
        '
        'txtCashAccount
        '
        Me.txtCashAccount.BackColor = System.Drawing.Color.White
        Me.txtCashAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCashAccount.Location = New System.Drawing.Point(83, 32)
        Me.txtCashAccount.MaxLength = 50
        Me.txtCashAccount.Name = "txtCashAccount"
        Me.txtCashAccount.Required = False
        Me.txtCashAccount.ShowErrorIcon = True
        Me.txtCashAccount.Size = New System.Drawing.Size(405, 21)
        Me.txtCashAccount.TabIndex = 5
        Me.txtCashAccount.TextBox = ""
        Me.txtCashAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(10, 36)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(66, 13)
        Me.Label5.TabIndex = 352
        Me.Label5.Text = "Cash A/c"
        '
        'lblCashLedger
        '
        Me.lblCashLedger.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCashLedger.ForeColor = System.Drawing.Color.Blue
        Me.lblCashLedger.Location = New System.Drawing.Point(494, 36)
        Me.lblCashLedger.Name = "lblCashLedger"
        Me.lblCashLedger.Size = New System.Drawing.Size(166, 15)
        Me.lblCashLedger.TabIndex = 351
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(484, 4)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(256, 22)
        Me.cmbCompany.TabIndex = 4
        Me.cmbCompany.TabStop = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label44.Location = New System.Drawing.Point(413, 9)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(67, 13)
        Me.Label44.TabIndex = 18
        Me.Label44.Text = "Company"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label3.Location = New System.Drawing.Point(11, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(37, 13)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Date"
        '
        'txtKasarAmount
        '
        Me.txtKasarAmount.BackColor = System.Drawing.Color.OldLace
        Me.txtKasarAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKasarAmount.Location = New System.Drawing.Point(386, 100)
        Me.txtKasarAmount.MaxLength = 50
        Me.txtKasarAmount.Name = "txtKasarAmount"
        Me.txtKasarAmount.Required = True
        Me.txtKasarAmount.ShowErrorIcon = True
        Me.txtKasarAmount.Size = New System.Drawing.Size(108, 21)
        Me.txtKasarAmount.TabIndex = 8
        Me.txtKasarAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtKasarAmount.TextBox = ""
        Me.txtKasarAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(317, 104)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 13)
        Me.Label2.TabIndex = 347
        Me.Label2.Text = "Discount"
        '
        'lblAmountToWord
        '
        Me.lblAmountToWord.AutoSize = True
        Me.lblAmountToWord.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmountToWord.ForeColor = System.Drawing.Color.Blue
        Me.lblAmountToWord.Location = New System.Drawing.Point(423, 178)
        Me.lblAmountToWord.Name = "lblAmountToWord"
        Me.lblAmountToWord.Size = New System.Drawing.Size(0, 13)
        Me.lblAmountToWord.TabIndex = 346
        '
        'lblReceiptDay
        '
        Me.lblReceiptDay.AutoSize = True
        Me.lblReceiptDay.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReceiptDay.ForeColor = System.Drawing.Color.Blue
        Me.lblReceiptDay.Location = New System.Drawing.Point(434, 146)
        Me.lblReceiptDay.Name = "lblReceiptDay"
        Me.lblReceiptDay.Size = New System.Drawing.Size(0, 13)
        Me.lblReceiptDay.TabIndex = 345
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Location = New System.Drawing.Point(90, 124)
        Me.txtNotes.MaxLength = 100
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(660, 42)
        Me.txtNotes.TabIndex = 9
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(16, 124)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(44, 13)
        Me.Label8.TabIndex = 24
        Me.Label8.Text = "Notes"
        '
        'txtAccount
        '
        Me.txtAccount.BackColor = System.Drawing.Color.White
        Me.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAccount.Location = New System.Drawing.Point(89, 75)
        Me.txtAccount.MaxLength = 50
        Me.txtAccount.Name = "txtAccount"
        Me.txtAccount.Required = False
        Me.txtAccount.ShowErrorIcon = True
        Me.txtAccount.Size = New System.Drawing.Size(405, 21)
        Me.txtAccount.TabIndex = 6
        Me.txtAccount.TextBox = ""
        Me.txtAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 79)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Account"
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.OldLace
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Location = New System.Drawing.Point(90, 99)
        Me.txtAmount.MaxLength = 50
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Required = True
        Me.txtAmount.ShowErrorIcon = True
        Me.txtAmount.Size = New System.Drawing.Size(113, 21)
        Me.txtAmount.TabIndex = 7
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmount.TextBox = ""
        Me.txtAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(16, 104)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(57, 13)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Amount"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.pnlGrid)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(763, 449)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlGrid
        '
        Me.pnlGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrid.Controls.Add(Me.txtSearchDate)
        Me.pnlGrid.Controls.Add(Me.txtSearchCity)
        Me.pnlGrid.Controls.Add(Me.txtSearchReceiptNo)
        Me.pnlGrid.Controls.Add(Me.txtSearchAccountName)
        Me.pnlGrid.Controls.Add(Me.btnSearch)
        Me.pnlGrid.Controls.Add(Me.dgSearch)
        Me.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrid.Location = New System.Drawing.Point(3, 3)
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Size = New System.Drawing.Size(757, 443)
        Me.pnlGrid.TabIndex = 1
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
        Me.txtSearchDate.TabIndex = 65
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchCity
        '
        Me.txtSearchCity.BackColor = System.Drawing.Color.White
        Me.txtSearchCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCity.Location = New System.Drawing.Point(436, 3)
        Me.txtSearchCity.MaxLength = 50
        Me.txtSearchCity.Name = "txtSearchCity"
        Me.txtSearchCity.Required = False
        Me.txtSearchCity.ShowErrorIcon = True
        Me.txtSearchCity.Size = New System.Drawing.Size(96, 21)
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
        Me.txtSearchReceiptNo.Size = New System.Drawing.Size(119, 21)
        Me.txtSearchReceiptNo.TabIndex = 60
        Me.txtSearchReceiptNo.TextBox = ""
        Me.txtSearchReceiptNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchAccountName
        '
        Me.txtSearchAccountName.BackColor = System.Drawing.Color.White
        Me.txtSearchAccountName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchAccountName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchAccountName.Location = New System.Drawing.Point(216, 3)
        Me.txtSearchAccountName.MaxLength = 50
        Me.txtSearchAccountName.Name = "txtSearchAccountName"
        Me.txtSearchAccountName.Required = False
        Me.txtSearchAccountName.ShowErrorIcon = True
        Me.txtSearchAccountName.Size = New System.Drawing.Size(219, 21)
        Me.txtSearchAccountName.TabIndex = 59
        Me.txtSearchAccountName.TextBox = ""
        Me.txtSearchAccountName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnSearch
        '
        Me.btnSearch.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearch.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSearch.Location = New System.Drawing.Point(641, 1)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(35, 21)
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
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.DocumentDate, Me.ReceiptNo, Me.ItemName, Me.City, Me.Amount})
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
        Me.dgSearch.Size = New System.Drawing.Size(750, 412)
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
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.Format = "d"
        DataGridViewCellStyle11.NullValue = Nothing
        Me.DocumentDate.DefaultCellStyle = DataGridViewCellStyle11
        Me.DocumentDate.HeaderText = "Date"
        Me.DocumentDate.Name = "DocumentDate"
        Me.DocumentDate.ReadOnly = True
        Me.DocumentDate.Width = 90
        '
        'ReceiptNo
        '
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReceiptNo.DefaultCellStyle = DataGridViewCellStyle12
        Me.ReceiptNo.HeaderText = "Document No"
        Me.ReceiptNo.Name = "ReceiptNo"
        Me.ReceiptNo.ReadOnly = True
        Me.ReceiptNo.Width = 120
        '
        'ItemName
        '
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle13
        Me.ItemName.HeaderText = "Account Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 220
        '
        'City
        '
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.City.DefaultCellStyle = DataGridViewCellStyle14
        Me.City.HeaderText = "City"
        Me.City.Name = "City"
        Me.City.ReadOnly = True
        '
        'Amount
        '
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.Format = "N2"
        DataGridViewCellStyle15.NullValue = Nothing
        Me.Amount.DefaultCellStyle = DataGridViewCellStyle15
        Me.Amount.HeaderText = "Amount"
        Me.Amount.Name = "Amount"
        Me.Amount.ReadOnly = True
        Me.Amount.Width = 90
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnPrintSeparator, Me.btnJV, Me.btnJVSeperator, Me.btnExit, Me.lblInstructions, Me.lblHeader, Me.lblDocumentNo})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(771, 55)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 10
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
        Me.btnAddSeparator.Size = New System.Drawing.Size(6, 55)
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
        Me.btnEditSeparator.Size = New System.Drawing.Size(6, 55)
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
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 55)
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
        Me.btnDeleteSeparator.Size = New System.Drawing.Size(6, 55)
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.GUI.My.Resources.Resources.cancel
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(54, 52)
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnCancelSeparator
        '
        Me.btnCancelSeparator.Name = "btnCancelSeparator"
        Me.btnCancelSeparator.Size = New System.Drawing.Size(6, 55)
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
        Me.btnJVSeperator.Size = New System.Drawing.Size(6, 55)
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
        Me.lblHeader.Size = New System.Drawing.Size(164, 23)
        Me.lblHeader.Text = "Cash Payment"
        '
        'lblDocumentNo
        '
        Me.lblDocumentNo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNo.Name = "lblDocumentNo"
        Me.lblDocumentNo.Size = New System.Drawing.Size(0, 0)
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(-1, 0)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(772, 532)
        Me.pnlHelpGrid.TabIndex = 40
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(687, 3)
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
        Me.btnHelpClose.Location = New System.Drawing.Point(719, 3)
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
        'SearchControl
        '
        Me.SearchControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl.dtTable = Nothing
        Me.SearchControl.HelpField = Nothing
        Me.SearchControl.LoadData = False
        Me.SearchControl.LoadDataTableData = False
        Me.SearchControl.Location = New System.Drawing.Point(1, 29)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(768, 501)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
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
        Me.btnPrintSeparator.Size = New System.Drawing.Size(6, 55)
        '
        'frmCashPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(771, 534)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmCashPayment"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cash Payment"
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.dgPaymentDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip2.ResumeLayout(False)
        Me.ToolStrip2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.tabSearch.ResumeLayout(False)
        Me.pnlGrid.ResumeLayout(False)
        Me.pnlGrid.PerformLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents pnlEntry As System.Windows.Forms.Panel
    Friend WithEvents lblAmountToWord As System.Windows.Forms.Label
    Friend WithEvents lblReceiptDay As System.Windows.Forms.Label
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtAccount As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents txtSearchCity As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchReceiptNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchAccountName As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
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
    Friend WithEvents lblInstructions As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblDocumentNo As System.Windows.Forms.ToolStripLabel
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents txtKasarAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents dgPaymentDetail As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip2 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents lblAccountBalance As System.Windows.Forms.Label
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReceiptNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents City As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Amount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VoucherTypeCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ParticularAMount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReturnAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SettleAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PeningAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KasarAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnJV As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnJVSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents lblCashLedger As System.Windows.Forms.Label
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents txtCashAccount As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents dtpDocumentDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnPrintSeparator As System.Windows.Forms.ToolStripSeparator
End Class
