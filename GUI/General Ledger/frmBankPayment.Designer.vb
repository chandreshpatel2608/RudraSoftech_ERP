<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBankPayment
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
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle36 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBankPayment))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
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
        Me.Label3 = New System.Windows.Forms.Label
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.pnlPaymentDetail = New System.Windows.Forms.Panel
        Me.txtKasarAmount = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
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
        Me.Button2 = New System.Windows.Forms.Button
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
        Me.txtSearchDocumentNo = New platinumTextbox.platinumTextBox
        Me.txtSearchAccountName = New platinumTextbox.platinumTextBox
        Me.btnSearchRefresh = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReceiptNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.City = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ChequeNo = New System.Windows.Forms.DataGridViewTextBoxColumn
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
        Me.btnPrintVoucher = New System.Windows.Forms.ToolStripMenuItem
        Me.btnPrintCheque = New System.Windows.Forms.ToolStripMenuItem
        Me.btnJVSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnJV = New System.Windows.Forms.ToolStripButton
        Me.btnPrintSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lblHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNo = New System.Windows.Forms.ToolStripLabel
        Me.Button1 = New System.Windows.Forms.Button
        Me.WebSysTextBox1 = New platinumTextbox.platinumTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker
        Me.Label9 = New System.Windows.Forms.Label
        Me.WebSysTextBox2 = New platinumTextbox.platinumTextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.pnlChequePrint = New System.Windows.Forms.Panel
        Me.lblChequePrintAccountName = New System.Windows.Forms.Label
        Me.RViewerChequePrint = New Microsoft.Reporting.WinForms.ReportViewer
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.cmbToolAccountPay = New System.Windows.Forms.ToolStripComboBox
        Me.btnToolClose = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.dgPaymentDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.pnlPaymentDetail.SuspendLayout()
        Me.pnlBankPaymentDetail.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HeaderToolBar.SuspendLayout()
        Me.pnlChequePrint.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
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
        Me.TabControlMain.Size = New System.Drawing.Size(815, 473)
        Me.TabControlMain.TabIndex = 0
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(807, 447)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.Panel3)
        Me.pnlEntry.Controls.Add(Me.Panel4)
        Me.pnlEntry.Controls.Add(Me.pnlPaymentDetail)
        Me.pnlEntry.Controls.Add(Me.Panel2)
        Me.pnlEntry.Controls.Add(Me.Panel1)
        Me.pnlEntry.Location = New System.Drawing.Point(4, 4)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(799, 439)
        Me.pnlEntry.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.dgPaymentDetail)
        Me.Panel3.Controls.Add(Me.ToolStrip2)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Location = New System.Drawing.Point(3, 213)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(790, 181)
        Me.Panel3.TabIndex = 16
        '
        'dgPaymentDetail
        '
        Me.dgPaymentDetail.AllowUserToAddRows = False
        Me.dgPaymentDetail.AllowUserToDeleteRows = False
        Me.dgPaymentDetail.AllowUserToResizeRows = False
        Me.dgPaymentDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgPaymentDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle19.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle19.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgPaymentDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle19
        Me.dgPaymentDetail.ColumnHeadersHeight = 25
        Me.dgPaymentDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.TaxDetailCode, Me.TaxDetailHeaderCode, Me.VoucherTypeCode, Me.BillDate, Me.BillNo, Me.ParticularAMount, Me.ReturnAmount, Me.SettleAmount, Me.PeningAmount, Me.KasarAmount})
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle26.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle26.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle26.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle26.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle26.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle26.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgPaymentDetail.DefaultCellStyle = DataGridViewCellStyle26
        Me.dgPaymentDetail.EnableHeadersVisualStyles = False
        Me.dgPaymentDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgPaymentDetail.Location = New System.Drawing.Point(1, 27)
        Me.dgPaymentDetail.Name = "dgPaymentDetail"
        Me.dgPaymentDetail.RowHeadersVisible = False
        DataGridViewCellStyle27.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle27.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle27.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle27.SelectionForeColor = System.Drawing.Color.White
        Me.dgPaymentDetail.RowsDefaultCellStyle = DataGridViewCellStyle27
        Me.dgPaymentDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgPaymentDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgPaymentDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgPaymentDetail.Size = New System.Drawing.Size(786, 150)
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
        DataGridViewCellStyle20.Format = "dd-MM-yyyy"
        DataGridViewCellStyle20.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle20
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
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle21.Format = "N2"
        DataGridViewCellStyle21.NullValue = Nothing
        Me.ParticularAMount.DefaultCellStyle = DataGridViewCellStyle21
        Me.ParticularAMount.HeaderText = "Amount"
        Me.ParticularAMount.Name = "ParticularAMount"
        Me.ParticularAMount.ReadOnly = True
        '
        'ReturnAmount
        '
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle22.Format = "N2"
        DataGridViewCellStyle22.NullValue = Nothing
        Me.ReturnAmount.DefaultCellStyle = DataGridViewCellStyle22
        Me.ReturnAmount.HeaderText = "Return Amt."
        Me.ReturnAmount.Name = "ReturnAmount"
        '
        'SettleAmount
        '
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle23.Format = "N2"
        DataGridViewCellStyle23.NullValue = Nothing
        Me.SettleAmount.DefaultCellStyle = DataGridViewCellStyle23
        Me.SettleAmount.HeaderText = "Settle"
        Me.SettleAmount.Name = "SettleAmount"
        Me.SettleAmount.ReadOnly = True
        '
        'PeningAmount
        '
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle24.Format = "N2"
        DataGridViewCellStyle24.NullValue = Nothing
        Me.PeningAmount.DefaultCellStyle = DataGridViewCellStyle24
        Me.PeningAmount.HeaderText = "To Pay"
        Me.PeningAmount.Name = "PeningAmount"
        '
        'KasarAmount
        '
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle25.Format = "N2"
        DataGridViewCellStyle25.NullValue = Nothing
        Me.KasarAmount.DefaultCellStyle = DataGridViewCellStyle25
        Me.KasarAmount.HeaderText = "Discount"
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
        Me.ToolStripLabel1.Size = New System.Drawing.Size(181, 22)
        Me.ToolStripLabel1.Text = "Payment Against Vouchers"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(427, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(0, 13)
        Me.Label3.TabIndex = 16
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.txtNotes)
        Me.Panel4.Controls.Add(Me.Label8)
        Me.Panel4.Location = New System.Drawing.Point(3, 397)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(791, 37)
        Me.Panel4.TabIndex = 17
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Location = New System.Drawing.Point(127, 6)
        Me.txtNotes.MaxLength = 100
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(638, 21)
        Me.txtNotes.TabIndex = 18
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(22, 8)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(44, 13)
        Me.Label8.TabIndex = 30
        Me.Label8.Text = "Notes"
        '
        'pnlPaymentDetail
        '
        Me.pnlPaymentDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlPaymentDetail.Controls.Add(Me.txtKasarAmount)
        Me.pnlPaymentDetail.Controls.Add(Me.Label5)
        Me.pnlPaymentDetail.Controls.Add(Me.pnlBankPaymentDetail)
        Me.pnlPaymentDetail.Controls.Add(Me.txtBankCharges)
        Me.pnlPaymentDetail.Controls.Add(Me.Label14)
        Me.pnlPaymentDetail.Controls.Add(Me.cmbPaymentMode)
        Me.pnlPaymentDetail.Controls.Add(Me.Label13)
        Me.pnlPaymentDetail.Controls.Add(Me.txtAmount)
        Me.pnlPaymentDetail.Controls.Add(Me.Label10)
        Me.pnlPaymentDetail.Location = New System.Drawing.Point(3, 138)
        Me.pnlPaymentDetail.Name = "pnlPaymentDetail"
        Me.pnlPaymentDetail.Size = New System.Drawing.Size(790, 72)
        Me.pnlPaymentDetail.TabIndex = 8
        '
        'txtKasarAmount
        '
        Me.txtKasarAmount.BackColor = System.Drawing.Color.White
        Me.txtKasarAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKasarAmount.Location = New System.Drawing.Point(407, 39)
        Me.txtKasarAmount.MaxLength = 50
        Me.txtKasarAmount.Name = "txtKasarAmount"
        Me.txtKasarAmount.Required = False
        Me.txtKasarAmount.ShowErrorIcon = True
        Me.txtKasarAmount.Size = New System.Drawing.Size(103, 21)
        Me.txtKasarAmount.TabIndex = 14
        Me.txtKasarAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtKasarAmount.TextBox = ""
        Me.txtKasarAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(299, 43)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(98, 13)
        Me.Label5.TabIndex = 29
        Me.Label5.Text = "Kasar Amount"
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
        Me.pnlBankPaymentDetail.TabIndex = 10
        '
        'dtpChequeDate
        '
        Me.dtpChequeDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpChequeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpChequeDate.Location = New System.Drawing.Point(351, 4)
        Me.dtpChequeDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpChequeDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpChequeDate.Name = "dtpChequeDate"
        Me.dtpChequeDate.ShowUpDown = True
        Me.dtpChequeDate.Size = New System.Drawing.Size(108, 21)
        Me.dtpChequeDate.TabIndex = 12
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
        Me.txtChequeNo.Size = New System.Drawing.Size(140, 21)
        Me.txtChequeNo.TabIndex = 11
        Me.txtChequeNo.TextBox = ""
        Me.txtChequeNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'lblPaymentMode
        '
        Me.lblPaymentMode.AutoSize = True
        Me.lblPaymentMode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPaymentMode.Location = New System.Drawing.Point(19, 10)
        Me.lblPaymentMode.Name = "lblPaymentMode"
        Me.lblPaymentMode.Size = New System.Drawing.Size(76, 13)
        Me.lblPaymentMode.TabIndex = 20
        Me.lblPaymentMode.Text = "Cheque No"
        '
        'lblPaymentDate
        '
        Me.lblPaymentDate.AutoSize = True
        Me.lblPaymentDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblPaymentDate.Location = New System.Drawing.Point(260, 8)
        Me.lblPaymentDate.Name = "lblPaymentDate"
        Me.lblPaymentDate.Size = New System.Drawing.Size(89, 13)
        Me.lblPaymentDate.TabIndex = 23
        Me.lblPaymentDate.Text = "Cheque Date"
        '
        'txtBankCharges
        '
        Me.txtBankCharges.BackColor = System.Drawing.Color.White
        Me.txtBankCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankCharges.Location = New System.Drawing.Point(658, 39)
        Me.txtBankCharges.MaxLength = 50
        Me.txtBankCharges.Name = "txtBankCharges"
        Me.txtBankCharges.Required = False
        Me.txtBankCharges.ShowErrorIcon = True
        Me.txtBankCharges.Size = New System.Drawing.Size(103, 21)
        Me.txtBankCharges.TabIndex = 15
        Me.txtBankCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBankCharges.TextBox = ""
        Me.txtBankCharges.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(558, 43)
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
        Me.cmbPaymentMode.TabIndex = 9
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
        Me.txtAmount.Location = New System.Drawing.Point(128, 39)
        Me.txtAmount.MaxLength = 50
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Required = False
        Me.txtAmount.ShowErrorIcon = True
        Me.txtAmount.Size = New System.Drawing.Size(88, 21)
        Me.txtAmount.TabIndex = 13
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmount.TextBox = ""
        Me.txtAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(10, 43)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(57, 13)
        Me.Label10.TabIndex = 25
        Me.Label10.Text = "Amount"
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Button2)
        Me.Panel2.Controls.Add(Me.lblAccountBalance)
        Me.Panel2.Controls.Add(Me.txtAccount)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(3, 84)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(792, 51)
        Me.Panel2.TabIndex = 6
        '
        'Button2
        '
        Me.Button2.AutoSize = True
        Me.Button2.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(398, 12)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(30, 24)
        Me.Button2.TabIndex = 350
        Me.Button2.UseVisualStyleBackColor = True
        '
        'lblAccountBalance
        '
        Me.lblAccountBalance.AutoSize = True
        Me.lblAccountBalance.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAccountBalance.Location = New System.Drawing.Point(428, 18)
        Me.lblAccountBalance.Name = "lblAccountBalance"
        Me.lblAccountBalance.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountBalance.TabIndex = 16
        '
        'txtAccount
        '
        Me.txtAccount.BackColor = System.Drawing.Color.White
        Me.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAccount.Location = New System.Drawing.Point(128, 14)
        Me.txtAccount.MaxLength = 50
        Me.txtAccount.Name = "txtAccount"
        Me.txtAccount.Required = False
        Me.txtAccount.ShowErrorIcon = True
        Me.txtAccount.Size = New System.Drawing.Size(263, 21)
        Me.txtAccount.TabIndex = 7
        Me.txtAccount.TextBox = ""
        Me.txtAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(10, 18)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Account "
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
        Me.Panel1.Size = New System.Drawing.Size(792, 78)
        Me.Panel1.TabIndex = 0
        '
        'btnItemCat
        '
        Me.btnItemCat.AutoSize = True
        Me.btnItemCat.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnItemCat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemCat.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemCat.Location = New System.Drawing.Point(397, 41)
        Me.btnItemCat.Name = "btnItemCat"
        Me.btnItemCat.Size = New System.Drawing.Size(30, 24)
        Me.btnItemCat.TabIndex = 350
        Me.btnItemCat.UseVisualStyleBackColor = True
        '
        'dtpDocumentDate
        '
        Me.dtpDocumentDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDocumentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDocumentDate.Location = New System.Drawing.Point(127, 16)
        Me.dtpDocumentDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpDocumentDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpDocumentDate.Name = "dtpDocumentDate"
        Me.dtpDocumentDate.ShowUpDown = True
        Me.dtpDocumentDate.Size = New System.Drawing.Size(108, 21)
        Me.dtpDocumentDate.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label4.Location = New System.Drawing.Point(10, 19)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(106, 13)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Document Date"
        '
        'lblBankBalace
        '
        Me.lblBankBalace.AutoSize = True
        Me.lblBankBalace.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBankBalace.Location = New System.Drawing.Point(423, 46)
        Me.lblBankBalace.Name = "lblBankBalace"
        Me.lblBankBalace.Size = New System.Drawing.Size(0, 13)
        Me.lblBankBalace.TabIndex = 36
        '
        'txtBankAccount
        '
        Me.txtBankAccount.BackColor = System.Drawing.Color.White
        Me.txtBankAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBankAccount.Location = New System.Drawing.Point(128, 43)
        Me.txtBankAccount.MaxLength = 50
        Me.txtBankAccount.Name = "txtBankAccount"
        Me.txtBankAccount.Required = False
        Me.txtBankAccount.ShowErrorIcon = True
        Me.txtBankAccount.Size = New System.Drawing.Size(263, 21)
        Me.txtBankAccount.TabIndex = 5
        Me.txtBankAccount.TextBox = ""
        Me.txtBankAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(10, 47)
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
        Me.cmbCompany.Location = New System.Drawing.Point(492, 10)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(280, 22)
        Me.cmbCompany.TabIndex = 4
        Me.cmbCompany.TabStop = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label44.Location = New System.Drawing.Point(420, 15)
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
        Me.tabSearch.Size = New System.Drawing.Size(807, 447)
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
        Me.pnlGrid.Controls.Add(Me.txtSearchDocumentNo)
        Me.pnlGrid.Controls.Add(Me.txtSearchAccountName)
        Me.pnlGrid.Controls.Add(Me.btnSearchRefresh)
        Me.pnlGrid.Controls.Add(Me.dgSearch)
        Me.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrid.Location = New System.Drawing.Point(3, 3)
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Size = New System.Drawing.Size(801, 441)
        Me.pnlGrid.TabIndex = 1
        '
        'txtSearchChequeNo
        '
        Me.txtSearchChequeNo.BackColor = System.Drawing.Color.White
        Me.txtSearchChequeNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchChequeNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchChequeNo.Location = New System.Drawing.Point(674, 4)
        Me.txtSearchChequeNo.MaxLength = 50
        Me.txtSearchChequeNo.Name = "txtSearchChequeNo"
        Me.txtSearchChequeNo.Required = False
        Me.txtSearchChequeNo.ShowErrorIcon = True
        Me.txtSearchChequeNo.Size = New System.Drawing.Size(95, 21)
        Me.txtSearchChequeNo.TabIndex = 66
        Me.txtSearchChequeNo.TextBox = ""
        Me.txtSearchChequeNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchNetAmount
        '
        Me.txtSearchNetAmount.BackColor = System.Drawing.Color.White
        Me.txtSearchNetAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNetAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNetAmount.Location = New System.Drawing.Point(583, 4)
        Me.txtSearchNetAmount.MaxLength = 50
        Me.txtSearchNetAmount.Name = "txtSearchNetAmount"
        Me.txtSearchNetAmount.Required = False
        Me.txtSearchNetAmount.ShowErrorIcon = True
        Me.txtSearchNetAmount.Size = New System.Drawing.Size(90, 21)
        Me.txtSearchNetAmount.TabIndex = 65
        Me.txtSearchNetAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSearchNetAmount.TextBox = ""
        Me.txtSearchNetAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSearchDate
        '
        Me.txtSearchDate.BackColor = System.Drawing.Color.White
        Me.txtSearchDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchDate.Location = New System.Drawing.Point(2, 4)
        Me.txtSearchDate.MaxLength = 50
        Me.txtSearchDate.Name = "txtSearchDate"
        Me.txtSearchDate.Required = False
        Me.txtSearchDate.ShowErrorIcon = True
        Me.txtSearchDate.Size = New System.Drawing.Size(89, 21)
        Me.txtSearchDate.TabIndex = 63
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchCity
        '
        Me.txtSearchCity.BackColor = System.Drawing.Color.White
        Me.txtSearchCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCity.Location = New System.Drawing.Point(433, 4)
        Me.txtSearchCity.MaxLength = 50
        Me.txtSearchCity.Name = "txtSearchCity"
        Me.txtSearchCity.Required = False
        Me.txtSearchCity.ShowErrorIcon = True
        Me.txtSearchCity.Size = New System.Drawing.Size(149, 21)
        Me.txtSearchCity.TabIndex = 62
        Me.txtSearchCity.TextBox = ""
        Me.txtSearchCity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchDocumentNo
        '
        Me.txtSearchDocumentNo.BackColor = System.Drawing.Color.White
        Me.txtSearchDocumentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchDocumentNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchDocumentNo.Location = New System.Drawing.Point(92, 4)
        Me.txtSearchDocumentNo.MaxLength = 50
        Me.txtSearchDocumentNo.Name = "txtSearchDocumentNo"
        Me.txtSearchDocumentNo.Required = False
        Me.txtSearchDocumentNo.ShowErrorIcon = True
        Me.txtSearchDocumentNo.Size = New System.Drawing.Size(120, 21)
        Me.txtSearchDocumentNo.TabIndex = 60
        Me.txtSearchDocumentNo.TextBox = ""
        Me.txtSearchDocumentNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchAccountName
        '
        Me.txtSearchAccountName.BackColor = System.Drawing.Color.White
        Me.txtSearchAccountName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchAccountName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchAccountName.Location = New System.Drawing.Point(213, 4)
        Me.txtSearchAccountName.MaxLength = 50
        Me.txtSearchAccountName.Name = "txtSearchAccountName"
        Me.txtSearchAccountName.Required = False
        Me.txtSearchAccountName.ShowErrorIcon = True
        Me.txtSearchAccountName.Size = New System.Drawing.Size(219, 21)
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
        Me.btnSearchRefresh.Location = New System.Drawing.Point(769, 4)
        Me.btnSearchRefresh.Name = "btnSearchRefresh"
        Me.btnSearchRefresh.Size = New System.Drawing.Size(28, 22)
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
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle28.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle28.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle28.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle28.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle28.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle28.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle28
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.DocumentDate, Me.ReceiptNo, Me.ItemName, Me.City, Me.Amount, Me.ChequeNo})
        DataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle35.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle35.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle35.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle35.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle35.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle35.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle35
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(1, 27)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle36.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle36.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle36.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle36.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle36
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(797, 411)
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
        DataGridViewCellStyle29.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle29.Format = "d"
        DataGridViewCellStyle29.NullValue = Nothing
        Me.DocumentDate.DefaultCellStyle = DataGridViewCellStyle29
        Me.DocumentDate.HeaderText = "Date"
        Me.DocumentDate.Name = "DocumentDate"
        Me.DocumentDate.ReadOnly = True
        Me.DocumentDate.Width = 90
        '
        'ReceiptNo
        '
        DataGridViewCellStyle30.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReceiptNo.DefaultCellStyle = DataGridViewCellStyle30
        Me.ReceiptNo.HeaderText = "Document No"
        Me.ReceiptNo.Name = "ReceiptNo"
        Me.ReceiptNo.ReadOnly = True
        Me.ReceiptNo.Width = 120
        '
        'ItemName
        '
        DataGridViewCellStyle31.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle31
        Me.ItemName.HeaderText = "Account Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 220
        '
        'City
        '
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.City.DefaultCellStyle = DataGridViewCellStyle32
        Me.City.HeaderText = "City"
        Me.City.Name = "City"
        Me.City.ReadOnly = True
        Me.City.Width = 150
        '
        'Amount
        '
        DataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle33.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle33.Format = "N2"
        DataGridViewCellStyle33.NullValue = Nothing
        Me.Amount.DefaultCellStyle = DataGridViewCellStyle33
        Me.Amount.HeaderText = "Amount"
        Me.Amount.Name = "Amount"
        Me.Amount.ReadOnly = True
        Me.Amount.Width = 90
        '
        'ChequeNo
        '
        DataGridViewCellStyle34.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChequeNo.DefaultCellStyle = DataGridViewCellStyle34
        Me.ChequeNo.HeaderText = "ChequeNo"
        Me.ChequeNo.Name = "ChequeNo"
        Me.ChequeNo.ReadOnly = True
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnJVSeperator, Me.btnJV, Me.btnPrintSeperator, Me.btnExit, Me.lblInstruction, Me.lblHeader, Me.lblDocumentNo})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(-1, 1)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(815, 55)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 19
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
        'btnPrint
        '
        Me.btnPrint.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnPrintVoucher, Me.btnPrintCheque})
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = Global.GUI.My.Resources.Resources.print
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(51, 52)
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnPrintVoucher
        '
        Me.btnPrintVoucher.Name = "btnPrintVoucher"
        Me.btnPrintVoucher.Size = New System.Drawing.Size(127, 22)
        Me.btnPrintVoucher.Text = "&Voucher"
        '
        'btnPrintCheque
        '
        Me.btnPrintCheque.Name = "btnPrintCheque"
        Me.btnPrintCheque.Size = New System.Drawing.Size(127, 22)
        Me.btnPrintCheque.Text = "&Cheque"
        '
        'btnJVSeperator
        '
        Me.btnJVSeperator.Name = "btnJVSeperator"
        Me.btnJVSeperator.Size = New System.Drawing.Size(6, 55)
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
        'btnPrintSeperator
        '
        Me.btnPrintSeperator.Name = "btnPrintSeperator"
        Me.btnPrintSeperator.Size = New System.Drawing.Size(6, 55)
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
        Me.lblInstruction.Size = New System.Drawing.Size(0, 52)
        '
        'lblHeader
        '
        Me.lblHeader.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeader.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(166, 52)
        Me.lblHeader.Text = "Bank Payment"
        '
        'lblDocumentNo
        '
        Me.lblDocumentNo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNo.Name = "lblDocumentNo"
        Me.lblDocumentNo.Size = New System.Drawing.Size(0, 52)
        '
        'Button1
        '
        Me.Button1.AutoSize = True
        Me.Button1.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(243, 10)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(30, 24)
        Me.Button1.TabIndex = 20
        Me.Button1.UseVisualStyleBackColor = True
        '
        'WebSysTextBox1
        '
        Me.WebSysTextBox1.BackColor = System.Drawing.Color.White
        Me.WebSysTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox1.Enabled = False
        Me.WebSysTextBox1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WebSysTextBox1.Location = New System.Drawing.Point(130, 12)
        Me.WebSysTextBox1.MaxLength = 50
        Me.WebSysTextBox1.Name = "WebSysTextBox1"
        Me.WebSysTextBox1.Required = False
        Me.WebSysTextBox1.ShowErrorIcon = True
        Me.WebSysTextBox1.Size = New System.Drawing.Size(113, 21)
        Me.WebSysTextBox1.TabIndex = 19
        Me.WebSysTextBox1.TabStop = False
        Me.WebSysTextBox1.TextBox = ""
        Me.WebSysTextBox1.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(23, 16)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(76, 13)
        Me.Label7.TabIndex = 18
        Me.Label7.Text = "Cheque No"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CustomFormat = "dd/MM/yyyy"
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker1.Location = New System.Drawing.Point(397, 12)
        Me.DateTimePicker1.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.DateTimePicker1.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(130, 20)
        Me.DateTimePicker1.TabIndex = 22
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label9.Location = New System.Drawing.Point(302, 16)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(89, 13)
        Me.Label9.TabIndex = 21
        Me.Label9.Text = "Cheque Date"
        '
        'WebSysTextBox2
        '
        Me.WebSysTextBox2.BackColor = System.Drawing.Color.OldLace
        Me.WebSysTextBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox2.Location = New System.Drawing.Point(653, 12)
        Me.WebSysTextBox2.MaxLength = 50
        Me.WebSysTextBox2.Name = "WebSysTextBox2"
        Me.WebSysTextBox2.Required = True
        Me.WebSysTextBox2.ShowErrorIcon = True
        Me.WebSysTextBox2.Size = New System.Drawing.Size(113, 20)
        Me.WebSysTextBox2.TabIndex = 24
        Me.WebSysTextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.WebSysTextBox2.TextBox = ""
        Me.WebSysTextBox2.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(591, 16)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(57, 13)
        Me.Label11.TabIndex = 23
        Me.Label11.Text = "Amount"
        '
        'pnlChequePrint
        '
        Me.pnlChequePrint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlChequePrint.Controls.Add(Me.lblChequePrintAccountName)
        Me.pnlChequePrint.Controls.Add(Me.RViewerChequePrint)
        Me.pnlChequePrint.Controls.Add(Me.ToolStrip1)
        Me.pnlChequePrint.Location = New System.Drawing.Point(0, 57)
        Me.pnlChequePrint.Name = "pnlChequePrint"
        Me.pnlChequePrint.Size = New System.Drawing.Size(813, 473)
        Me.pnlChequePrint.TabIndex = 20
        Me.pnlChequePrint.Visible = False
        '
        'lblChequePrintAccountName
        '
        Me.lblChequePrintAccountName.AutoSize = True
        Me.lblChequePrintAccountName.ForeColor = System.Drawing.Color.Red
        Me.lblChequePrintAccountName.Location = New System.Drawing.Point(7, 35)
        Me.lblChequePrintAccountName.Name = "lblChequePrintAccountName"
        Me.lblChequePrintAccountName.Size = New System.Drawing.Size(89, 13)
        Me.lblChequePrintAccountName.TabIndex = 3
        Me.lblChequePrintAccountName.Text = "Account Name"
        '
        'RViewerChequePrint
        '
        Me.RViewerChequePrint.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RViewerChequePrint.BackColor = System.Drawing.Color.WhiteSmoke
        Me.RViewerChequePrint.Location = New System.Drawing.Point(1, 57)
        Me.RViewerChequePrint.Name = "RViewerChequePrint"
        Me.RViewerChequePrint.ShowBackButton = False
        Me.RViewerChequePrint.ShowContextMenu = False
        Me.RViewerChequePrint.ShowCredentialPrompts = False
        Me.RViewerChequePrint.ShowDocumentMapButton = False
        Me.RViewerChequePrint.ShowExportButton = False
        Me.RViewerChequePrint.ShowFindControls = False
        Me.RViewerChequePrint.ShowPageNavigationControls = False
        Me.RViewerChequePrint.ShowParameterPrompts = False
        Me.RViewerChequePrint.ShowPromptAreaButton = False
        Me.RViewerChequePrint.ShowStopButton = False
        Me.RViewerChequePrint.Size = New System.Drawing.Size(810, 414)
        Me.RViewerChequePrint.TabIndex = 2
        Me.RViewerChequePrint.TabStop = False
        Me.RViewerChequePrint.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.FullPage
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel2, Me.cmbToolAccountPay, Me.btnToolClose, Me.ToolStripButton1})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(811, 25)
        Me.ToolStrip1.TabIndex = 0
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(59, 22)
        Me.ToolStripLabel2.Text = "A/c Pay"
        '
        'cmbToolAccountPay
        '
        Me.cmbToolAccountPay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbToolAccountPay.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.cmbToolAccountPay.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbToolAccountPay.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbToolAccountPay.Name = "cmbToolAccountPay"
        Me.cmbToolAccountPay.Size = New System.Drawing.Size(121, 25)
        '
        'btnToolClose
        '
        Me.btnToolClose.Name = "btnToolClose"
        Me.btnToolClose.Size = New System.Drawing.Size(28, 22)
        Me.btnToolClose.Text = "       "
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButton1.Image = Global.GUI.My.Resources.Resources.Delete3
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButton1.Text = "ToolStripButton1"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightSteelBlue
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(-1, -1)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(814, 529)
        Me.pnlHelpGrid.TabIndex = 40
        Me.pnlHelpGrid.Visible = False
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
        'SearchControl
        '
        Me.SearchControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl.dtTable = Nothing
        Me.SearchControl.HelpField = Nothing
        Me.SearchControl.LoadData = False
        Me.SearchControl.LoadDataTableData = False
        Me.SearchControl.Location = New System.Drawing.Point(0, 33)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(810, 495)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'frmBankPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(813, 530)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlChequePrint)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmBankPayment"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Bank Payment"
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.dgPaymentDetail, System.ComponentModel.ISupportInitialize).EndInit()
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
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.pnlChequePrint.ResumeLayout(False)
        Me.pnlChequePrint.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents pnlEntry As System.Windows.Forms.Panel
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents txtSearchCity As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDocumentNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchAccountName As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearchRefresh As System.Windows.Forms.Button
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
    Friend WithEvents lblInstruction As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblDocumentNo As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents lblBankBalace As System.Windows.Forms.Label
    Friend WithEvents txtBankAccount As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblAccountBalance As System.Windows.Forms.Label
    Friend WithEvents txtAccount As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents pnlPaymentDetail As System.Windows.Forms.Panel
    Friend WithEvents txtAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents WebSysTextBox1 As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents WebSysTextBox2 As platinumTextbox.platinumTextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents cmbPaymentMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtBankCharges As platinumTextbox.platinumTextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents pnlBankPaymentDetail As System.Windows.Forms.Panel
    Friend WithEvents txtChequeNo As platinumTextbox.platinumTextBox
    Friend WithEvents lblPaymentMode As System.Windows.Forms.Label
    Friend WithEvents lblPaymentDate As System.Windows.Forms.Label
    Friend WithEvents txtKasarAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents dgPaymentDetail As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip2 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchNetAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchChequeNo As platinumTextbox.platinumTextBox
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReceiptNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents City As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Amount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ChequeNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents btnPrintSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnPrintVoucher As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btnPrintCheque As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents pnlChequePrint As System.Windows.Forms.Panel
    Friend WithEvents lblChequePrintAccountName As System.Windows.Forms.Label
    Friend WithEvents RViewerChequePrint As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents cmbToolAccountPay As System.Windows.Forms.ToolStripComboBox
    Friend WithEvents btnToolClose As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripButton1 As System.Windows.Forms.ToolStripButton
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
    Friend WithEvents btnJVSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnJV As System.Windows.Forms.ToolStripButton
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents dtpDocumentDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents btnItemCat As System.Windows.Forms.Button
    Friend WithEvents dtpChequeDate As System.Windows.Forms.DateTimePicker
End Class
