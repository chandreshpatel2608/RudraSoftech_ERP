<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCashReceiptPaymentEntry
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCashReceiptPaymentEntry))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lbjHeader = New System.Windows.Forms.ToolStripLabel
        Me.grpHeader = New System.Windows.Forms.GroupBox
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtCompany = New platinumTextbox.platinumTextBox
        Me.grpDetail = New System.Windows.Forms.GroupBox
        Me.lblTotalPayment = New System.Windows.Forms.Label
        Me.lblTotalReceipt = New System.Windows.Forms.Label
        Me.cmbType = New System.Windows.Forms.ComboBox
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.txtKasar = New platinumTextbox.platinumTextBox
        Me.dgDetail = New System.Windows.Forms.DataGridView
        Me.VoucherTypeCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReceiptPaymentType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AccountCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AccountName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.KasarAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Notes = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.txtAmount = New platinumTextbox.platinumTextBox
        Me.txtAccount = New platinumTextbox.platinumTextBox
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.SearchControl = New GUI.SearchControl
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.dtpDocumentDate = New System.Windows.Forms.DateTimePicker
        Me.HeaderToolBar.SuspendLayout()
        Me.grpHeader.SuspendLayout()
        Me.grpDetail.SuspendLayout()
        CType(Me.dgDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.btnSaveSeparator, Me.btnExit, Me.lblInstruction, Me.lbjHeader})
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(998, 39)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 16
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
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
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 39)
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
        Me.lblInstruction.Size = New System.Drawing.Size(300, 40)
        '
        'lbjHeader
        '
        Me.lbjHeader.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbjHeader.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lbjHeader.Name = "lbjHeader"
        Me.lbjHeader.Size = New System.Drawing.Size(316, 36)
        Me.lbjHeader.Text = "Cash Receipt Payment Entry"
        '
        'grpHeader
        '
        Me.grpHeader.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpHeader.Controls.Add(Me.dtpDocumentDate)
        Me.grpHeader.Controls.Add(Me.Label20)
        Me.grpHeader.Controls.Add(Me.Label1)
        Me.grpHeader.Controls.Add(Me.txtCompany)
        Me.grpHeader.Location = New System.Drawing.Point(1, 34)
        Me.grpHeader.Name = "grpHeader"
        Me.grpHeader.Size = New System.Drawing.Size(996, 46)
        Me.grpHeader.TabIndex = 0
        Me.grpHeader.TabStop = False
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(169, 19)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(67, 13)
        Me.Label20.TabIndex = 34
        Me.Label20.Text = "Company"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(13, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Date"
        '
        'txtCompany
        '
        Me.txtCompany.BackColor = System.Drawing.Color.White
        Me.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCompany.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCompany.Location = New System.Drawing.Point(240, 15)
        Me.txtCompany.MaxLength = 50
        Me.txtCompany.Name = "txtCompany"
        Me.txtCompany.Required = False
        Me.txtCompany.ShowErrorIcon = True
        Me.txtCompany.Size = New System.Drawing.Size(406, 21)
        Me.txtCompany.TabIndex = 2
        Me.txtCompany.TextBox = ""
        Me.txtCompany.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'grpDetail
        '
        Me.grpDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpDetail.Controls.Add(Me.lblTotalPayment)
        Me.grpDetail.Controls.Add(Me.lblTotalReceipt)
        Me.grpDetail.Controls.Add(Me.cmbType)
        Me.grpDetail.Controls.Add(Me.txtNotes)
        Me.grpDetail.Controls.Add(Me.txtKasar)
        Me.grpDetail.Controls.Add(Me.dgDetail)
        Me.grpDetail.Controls.Add(Me.btnDetailAdd)
        Me.grpDetail.Controls.Add(Me.txtAmount)
        Me.grpDetail.Controls.Add(Me.txtAccount)
        Me.grpDetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpDetail.Location = New System.Drawing.Point(1, 76)
        Me.grpDetail.Name = "grpDetail"
        Me.grpDetail.Size = New System.Drawing.Size(996, 465)
        Me.grpDetail.TabIndex = 3
        Me.grpDetail.TabStop = False
        '
        'lblTotalPayment
        '
        Me.lblTotalPayment.AutoSize = True
        Me.lblTotalPayment.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPayment.Location = New System.Drawing.Point(794, 441)
        Me.lblTotalPayment.Name = "lblTotalPayment"
        Me.lblTotalPayment.Size = New System.Drawing.Size(109, 13)
        Me.lblTotalPayment.TabIndex = 56
        Me.lblTotalPayment.Text = "Total Payment :"
        '
        'lblTotalReceipt
        '
        Me.lblTotalReceipt.AutoSize = True
        Me.lblTotalReceipt.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalReceipt.Location = New System.Drawing.Point(6, 441)
        Me.lblTotalReceipt.Name = "lblTotalReceipt"
        Me.lblTotalReceipt.Size = New System.Drawing.Size(100, 13)
        Me.lblTotalReceipt.TabIndex = 55
        Me.lblTotalReceipt.Text = "Total Receipt :"
        '
        'cmbType
        '
        Me.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbType.FormattingEnabled = True
        Me.cmbType.Items.AddRange(New Object() {"Receipt", "Payment"})
        Me.cmbType.Location = New System.Drawing.Point(5, 14)
        Me.cmbType.Name = "cmbType"
        Me.cmbType.Size = New System.Drawing.Size(100, 21)
        Me.cmbType.TabIndex = 3
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotes.Location = New System.Drawing.Point(606, 14)
        Me.txtNotes.MaxLength = 255
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(342, 21)
        Me.txtNotes.TabIndex = 7
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtKasar
        '
        Me.txtKasar.BackColor = System.Drawing.Color.White
        Me.txtKasar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKasar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtKasar.Location = New System.Drawing.Point(505, 14)
        Me.txtKasar.MaxLength = 50
        Me.txtKasar.Name = "txtKasar"
        Me.txtKasar.Required = False
        Me.txtKasar.ShowErrorIcon = True
        Me.txtKasar.Size = New System.Drawing.Size(100, 21)
        Me.txtKasar.TabIndex = 6
        Me.txtKasar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtKasar.TextBox = ""
        Me.txtKasar.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgDetail
        '
        Me.dgDetail.AllowUserToAddRows = False
        Me.dgDetail.AllowUserToDeleteRows = False
        Me.dgDetail.AllowUserToResizeRows = False
        Me.dgDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgDetail.ColumnHeadersHeight = 25
        Me.dgDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.VoucherTypeCode, Me.ReceiptPaymentType, Me.AccountCode, Me.AccountName, Me.Amount, Me.KasarAmount, Me.Notes})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgDetail.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgDetail.EnableHeadersVisualStyles = False
        Me.dgDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgDetail.Location = New System.Drawing.Point(4, 38)
        Me.dgDetail.Name = "dgDetail"
        Me.dgDetail.RowHeadersVisible = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        Me.dgDetail.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgDetail.Size = New System.Drawing.Size(988, 393)
        Me.dgDetail.TabIndex = 51
        '
        'VoucherTypeCode
        '
        Me.VoucherTypeCode.HeaderText = "VoucherTypeCode"
        Me.VoucherTypeCode.Name = "VoucherTypeCode"
        Me.VoucherTypeCode.Visible = False
        '
        'ReceiptPaymentType
        '
        Me.ReceiptPaymentType.HeaderText = "Type"
        Me.ReceiptPaymentType.Name = "ReceiptPaymentType"
        '
        'AccountCode
        '
        Me.AccountCode.HeaderText = "AccountCode"
        Me.AccountCode.Name = "AccountCode"
        Me.AccountCode.Visible = False
        '
        'AccountName
        '
        Me.AccountName.HeaderText = "Account Name"
        Me.AccountName.Name = "AccountName"
        Me.AccountName.ReadOnly = True
        Me.AccountName.Width = 300
        '
        'Amount
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.Amount.DefaultCellStyle = DataGridViewCellStyle2
        Me.Amount.HeaderText = "Amount"
        Me.Amount.Name = "Amount"
        Me.Amount.ReadOnly = True
        '
        'KasarAmount
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.KasarAmount.DefaultCellStyle = DataGridViewCellStyle3
        Me.KasarAmount.HeaderText = "Kasar"
        Me.KasarAmount.Name = "KasarAmount"
        '
        'Notes
        '
        Me.Notes.HeaderText = "Notes"
        Me.Notes.Name = "Notes"
        Me.Notes.Width = 350
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.AutoSize = True
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.Location = New System.Drawing.Point(948, 13)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(44, 23)
        Me.btnDetailAdd.TabIndex = 8
        Me.btnDetailAdd.Text = "&ADD"
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.White
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmount.Location = New System.Drawing.Point(406, 14)
        Me.txtAmount.MaxLength = 50
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Required = False
        Me.txtAmount.ShowErrorIcon = True
        Me.txtAmount.Size = New System.Drawing.Size(98, 21)
        Me.txtAmount.TabIndex = 5
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmount.TextBox = ""
        Me.txtAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtAccount
        '
        Me.txtAccount.BackColor = System.Drawing.Color.White
        Me.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAccount.Location = New System.Drawing.Point(106, 14)
        Me.txtAccount.MaxLength = 100
        Me.txtAccount.Name = "txtAccount"
        Me.txtAccount.Required = False
        Me.txtAccount.ShowErrorIcon = True
        Me.txtAccount.Size = New System.Drawing.Size(299, 21)
        Me.txtAccount.TabIndex = 4
        Me.txtAccount.TextBox = ""
        Me.txtAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(1, 1)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(996, 540)
        Me.pnlHelpGrid.TabIndex = 508
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(915, 2)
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
        Me.SearchControl.Location = New System.Drawing.Point(1, 29)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(992, 507)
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
        Me.btnHelpClose.Location = New System.Drawing.Point(948, 2)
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
        Me.lblHelpName.Location = New System.Drawing.Point(8, 7)
        Me.lblHelpName.Name = "lblHelpName"
        Me.lblHelpName.Size = New System.Drawing.Size(77, 13)
        Me.lblHelpName.TabIndex = 25
        Me.lblHelpName.Text = "Help Name"
        '
        'dtpDocumentDate
        '
        Me.dtpDocumentDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDocumentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDocumentDate.Location = New System.Drawing.Point(60, 15)
        Me.dtpDocumentDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpDocumentDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpDocumentDate.Name = "dtpDocumentDate"
        Me.dtpDocumentDate.ShowUpDown = True
        Me.dtpDocumentDate.Size = New System.Drawing.Size(103, 21)
        Me.dtpDocumentDate.TabIndex = 35
        '
        'frmCashReceiptPaymentEntry
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(998, 542)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.grpHeader)
        Me.Controls.Add(Me.grpDetail)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmCashReceiptPaymentEntry"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cash Receipt Payment Entry"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.grpHeader.ResumeLayout(False)
        Me.grpHeader.PerformLayout()
        Me.grpDetail.ResumeLayout(False)
        Me.grpDetail.PerformLayout()
        CType(Me.dgDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents lblInstruction As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lbjHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents grpHeader As System.Windows.Forms.GroupBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCompany As platinumTextbox.platinumTextBox
    Friend WithEvents grpDetail As System.Windows.Forms.GroupBox
    Friend WithEvents txtKasar As platinumTextbox.platinumTextBox
    Friend WithEvents dgDetail As System.Windows.Forms.DataGridView
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents txtAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtAccount As platinumTextbox.platinumTextBox
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents cmbType As System.Windows.Forms.ComboBox
    Friend WithEvents lblTotalPayment As System.Windows.Forms.Label
    Friend WithEvents lblTotalReceipt As System.Windows.Forms.Label
    Friend WithEvents VoucherTypeCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReceiptPaymentType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Amount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KasarAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Notes As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dtpDocumentDate As System.Windows.Forms.DateTimePicker
End Class
