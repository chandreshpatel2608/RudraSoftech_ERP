<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDocumentAllocation
    Inherits System.Windows.Forms.Form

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
        Me.components = New System.ComponentModel.Container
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
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDocumentAllocation))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.txtReverseDocumentNo = New platinumTextbox.platinumTextBox
        Me.btnDocumentNoHelp = New System.Windows.Forms.Button
        Me.lblReverseNo = New System.Windows.Forms.Label
        Me.btnReverseSettlement = New System.Windows.Forms.Button
        Me.pnlSettlementEntry = New System.Windows.Forms.Panel
        Me.dgDebitEntry = New System.Windows.Forms.DataGridView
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
        Me.dgCreditEntryNew = New platinumTextbox.platinumGridView(Me.components)
        Me.NewCreditCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewCreditVoucherType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewCreditEntryCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewCreditDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewCreditDocumentNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewCreditNetAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewCreditPending = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewCreditSettle = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlTotalEntry = New System.Windows.Forms.Panel
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtRemainingAmount = New platinumTextbox.platinumTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtBadDebts = New platinumTextbox.platinumTextBox
        Me.txtTotalCreditAmount = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtTotalDebitAmount = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnOffReverseSettlement = New System.Windows.Forms.Button
        Me.lblReverseSettlementMode = New System.Windows.Forms.Label
        Me.SettlementLabelToolBar = New System.Windows.Forms.ToolStrip
        Me.SettlementLabel = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel5 = New System.Windows.Forms.ToolStripLabel
        Me.txtAccount = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.lblKasarAmount = New System.Windows.Forms.Label
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lblInstructions = New System.Windows.Forms.ToolStripLabel
        Me.lblHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNo = New System.Windows.Forms.ToolStripLabel
        Me.FlashTimer = New System.Windows.Forms.Timer(Me.components)
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.pnlSettlementEntry.SuspendLayout()
        CType(Me.dgDebitEntry, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgCreditEntryNew, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTotalEntry.SuspendLayout()
        Me.SettlementLabelToolBar.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.HeaderToolBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(-1, 57)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(1070, 470)
        Me.TabControlMain.TabIndex = 30
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Controls.Add(Me.pnlHelpGrid)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(1062, 444)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.txtReverseDocumentNo)
        Me.pnlEntry.Controls.Add(Me.btnDocumentNoHelp)
        Me.pnlEntry.Controls.Add(Me.lblReverseNo)
        Me.pnlEntry.Controls.Add(Me.btnReverseSettlement)
        Me.pnlEntry.Controls.Add(Me.pnlSettlementEntry)
        Me.pnlEntry.Controls.Add(Me.txtAccount)
        Me.pnlEntry.Controls.Add(Me.Label1)
        Me.pnlEntry.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlEntry.Location = New System.Drawing.Point(3, 3)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(1056, 438)
        Me.pnlEntry.TabIndex = 1
        '
        'txtReverseDocumentNo
        '
        Me.txtReverseDocumentNo.BackColor = System.Drawing.Color.White
        Me.txtReverseDocumentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReverseDocumentNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReverseDocumentNo.Location = New System.Drawing.Point(633, 5)
        Me.txtReverseDocumentNo.MaxLength = 50
        Me.txtReverseDocumentNo.Name = "txtReverseDocumentNo"
        Me.txtReverseDocumentNo.Required = False
        Me.txtReverseDocumentNo.ShowErrorIcon = True
        Me.txtReverseDocumentNo.Size = New System.Drawing.Size(221, 21)
        Me.txtReverseDocumentNo.TabIndex = 11
        Me.txtReverseDocumentNo.TabStop = False
        Me.txtReverseDocumentNo.TextBox = ""
        Me.txtReverseDocumentNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        Me.txtReverseDocumentNo.Visible = False
        '
        'btnDocumentNoHelp
        '
        Me.btnDocumentNoHelp.AutoSize = True
        Me.btnDocumentNoHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnDocumentNoHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDocumentNoHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDocumentNoHelp.Location = New System.Drawing.Point(854, 4)
        Me.btnDocumentNoHelp.Name = "btnDocumentNoHelp"
        Me.btnDocumentNoHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnDocumentNoHelp.TabIndex = 12
        Me.btnDocumentNoHelp.UseVisualStyleBackColor = True
        Me.btnDocumentNoHelp.Visible = False
        '
        'lblReverseNo
        '
        Me.lblReverseNo.AutoSize = True
        Me.lblReverseNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReverseNo.Location = New System.Drawing.Point(533, 9)
        Me.lblReverseNo.Name = "lblReverseNo"
        Me.lblReverseNo.Size = New System.Drawing.Size(93, 13)
        Me.lblReverseNo.TabIndex = 10
        Me.lblReverseNo.Text = "Document No"
        Me.lblReverseNo.Visible = False
        '
        'btnReverseSettlement
        '
        Me.btnReverseSettlement.AutoSize = True
        Me.btnReverseSettlement.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnReverseSettlement.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReverseSettlement.Location = New System.Drawing.Point(903, 3)
        Me.btnReverseSettlement.Name = "btnReverseSettlement"
        Me.btnReverseSettlement.Size = New System.Drawing.Size(147, 24)
        Me.btnReverseSettlement.TabIndex = 9
        Me.btnReverseSettlement.Text = "Reverse Settlement"
        Me.btnReverseSettlement.UseVisualStyleBackColor = True
        '
        'pnlSettlementEntry
        '
        Me.pnlSettlementEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSettlementEntry.Controls.Add(Me.dgDebitEntry)
        Me.pnlSettlementEntry.Controls.Add(Me.dgCreditEntryNew)
        Me.pnlSettlementEntry.Controls.Add(Me.pnlTotalEntry)
        Me.pnlSettlementEntry.Controls.Add(Me.btnOffReverseSettlement)
        Me.pnlSettlementEntry.Controls.Add(Me.lblReverseSettlementMode)
        Me.pnlSettlementEntry.Controls.Add(Me.SettlementLabelToolBar)
        Me.pnlSettlementEntry.Location = New System.Drawing.Point(1, 36)
        Me.pnlSettlementEntry.Name = "pnlSettlementEntry"
        Me.pnlSettlementEntry.Size = New System.Drawing.Size(1051, 398)
        Me.pnlSettlementEntry.TabIndex = 8
        '
        'dgDebitEntry
        '
        Me.dgDebitEntry.AllowUserToAddRows = False
        Me.dgDebitEntry.AllowUserToDeleteRows = False
        Me.dgDebitEntry.AllowUserToResizeRows = False
        Me.dgDebitEntry.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgDebitEntry.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgDebitEntry.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgDebitEntry.ColumnHeadersHeight = 25
        Me.dgDebitEntry.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.TaxDetailCode, Me.TaxDetailHeaderCode, Me.VoucherTypeCode, Me.BillNo, Me.BillDate, Me.ParticularAMount, Me.ReturnAmount, Me.SettleAmount, Me.PeningAmount, Me.KasarAmount})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgDebitEntry.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgDebitEntry.EnableHeadersVisualStyles = False
        Me.dgDebitEntry.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgDebitEntry.Location = New System.Drawing.Point(451, 28)
        Me.dgDebitEntry.Name = "dgDebitEntry"
        Me.dgDebitEntry.RowHeadersVisible = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White
        Me.dgDebitEntry.RowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgDebitEntry.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgDebitEntry.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgDebitEntry.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDebitEntry.Size = New System.Drawing.Size(595, 312)
        Me.dgDebitEntry.TabIndex = 149
        Me.dgDebitEntry.TabStop = False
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
        Me.BillNo.Width = 70
        '
        'BillDate
        '
        DataGridViewCellStyle2.Format = "dd-MM-yyyy"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.BillDate.HeaderText = "Date"
        Me.BillDate.Name = "BillDate"
        Me.BillDate.ReadOnly = True
        Me.BillDate.Width = 80
        '
        'ParticularAMount
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.ParticularAMount.DefaultCellStyle = DataGridViewCellStyle3
        Me.ParticularAMount.HeaderText = "Bill Amt"
        Me.ParticularAMount.Name = "ParticularAMount"
        Me.ParticularAMount.ReadOnly = True
        Me.ParticularAMount.Width = 80
        '
        'ReturnAmount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.ReturnAmount.DefaultCellStyle = DataGridViewCellStyle4
        Me.ReturnAmount.HeaderText = "Ret. "
        Me.ReturnAmount.Name = "ReturnAmount"
        Me.ReturnAmount.Width = 80
        '
        'SettleAmount
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.SettleAmount.DefaultCellStyle = DataGridViewCellStyle5
        Me.SettleAmount.HeaderText = "Paid"
        Me.SettleAmount.Name = "SettleAmount"
        Me.SettleAmount.ReadOnly = True
        Me.SettleAmount.Width = 80
        '
        'PeningAmount
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.PeningAmount.DefaultCellStyle = DataGridViewCellStyle6
        Me.PeningAmount.HeaderText = "Pending"
        Me.PeningAmount.Name = "PeningAmount"
        Me.PeningAmount.Width = 80
        '
        'KasarAmount
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = Nothing
        Me.KasarAmount.DefaultCellStyle = DataGridViewCellStyle7
        Me.KasarAmount.HeaderText = "Disc"
        Me.KasarAmount.Name = "KasarAmount"
        Me.KasarAmount.Width = 80
        '
        'dgCreditEntryNew
        '
        Me.dgCreditEntryNew.AllowUserToAddRows = False
        Me.dgCreditEntryNew.AllowUserToDeleteRows = False
        Me.dgCreditEntryNew.AllowUserToResizeRows = False
        Me.dgCreditEntryNew.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgCreditEntryNew.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgCreditEntryNew.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.dgCreditEntryNew.ColumnHeadersHeight = 25
        Me.dgCreditEntryNew.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.NewCreditCode, Me.NewCreditVoucherType, Me.NewCreditEntryCode, Me.NewCreditDate, Me.NewCreditDocumentNo, Me.NewCreditNetAmount, Me.NewCreditPending, Me.NewCreditSettle})
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgCreditEntryNew.DefaultCellStyle = DataGridViewCellStyle15
        Me.dgCreditEntryNew.EnableHeadersVisualStyles = False
        Me.dgCreditEntryNew.GridColor = System.Drawing.Color.LightSlateGray
        Me.dgCreditEntryNew.Location = New System.Drawing.Point(1, 26)
        Me.dgCreditEntryNew.MultiSelect = False
        Me.dgCreditEntryNew.Name = "dgCreditEntryNew"
        Me.dgCreditEntryNew.RowHeadersVisible = False
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle16.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White
        Me.dgCreditEntryNew.RowsDefaultCellStyle = DataGridViewCellStyle16
        Me.dgCreditEntryNew.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgCreditEntryNew.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgCreditEntryNew.Size = New System.Drawing.Size(448, 314)
        Me.dgCreditEntryNew.TabIndex = 148
        Me.dgCreditEntryNew.TabStop = False
        '
        'NewCreditCode
        '
        Me.NewCreditCode.HeaderText = "Code"
        Me.NewCreditCode.Name = "NewCreditCode"
        Me.NewCreditCode.Visible = False
        '
        'NewCreditVoucherType
        '
        Me.NewCreditVoucherType.HeaderText = "VoucherTypeCode"
        Me.NewCreditVoucherType.Name = "NewCreditVoucherType"
        Me.NewCreditVoucherType.Visible = False
        '
        'NewCreditEntryCode
        '
        Me.NewCreditEntryCode.HeaderText = "CreditCode"
        Me.NewCreditEntryCode.Name = "NewCreditEntryCode"
        Me.NewCreditEntryCode.Visible = False
        '
        'NewCreditDate
        '
        DataGridViewCellStyle11.Format = "dd-MM-yyyy"
        DataGridViewCellStyle11.NullValue = Nothing
        Me.NewCreditDate.DefaultCellStyle = DataGridViewCellStyle11
        Me.NewCreditDate.HeaderText = "Date"
        Me.NewCreditDate.Name = "NewCreditDate"
        Me.NewCreditDate.ReadOnly = True
        Me.NewCreditDate.Width = 80
        '
        'NewCreditDocumentNo
        '
        Me.NewCreditDocumentNo.HeaderText = "Doc.No"
        Me.NewCreditDocumentNo.Name = "NewCreditDocumentNo"
        Me.NewCreditDocumentNo.ReadOnly = True
        '
        'NewCreditNetAmount
        '
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle12.Format = "N2"
        DataGridViewCellStyle12.NullValue = Nothing
        Me.NewCreditNetAmount.DefaultCellStyle = DataGridViewCellStyle12
        Me.NewCreditNetAmount.HeaderText = "Net"
        Me.NewCreditNetAmount.Name = "NewCreditNetAmount"
        Me.NewCreditNetAmount.ReadOnly = True
        Me.NewCreditNetAmount.Width = 80
        '
        'NewCreditPending
        '
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle13.Format = "N2"
        DataGridViewCellStyle13.NullValue = Nothing
        Me.NewCreditPending.DefaultCellStyle = DataGridViewCellStyle13
        Me.NewCreditPending.HeaderText = "Pending"
        Me.NewCreditPending.Name = "NewCreditPending"
        Me.NewCreditPending.Width = 80
        '
        'NewCreditSettle
        '
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle14.Format = "N2"
        DataGridViewCellStyle14.NullValue = Nothing
        Me.NewCreditSettle.DefaultCellStyle = DataGridViewCellStyle14
        Me.NewCreditSettle.HeaderText = "Settle"
        Me.NewCreditSettle.Name = "NewCreditSettle"
        Me.NewCreditSettle.ReadOnly = True
        Me.NewCreditSettle.Width = 80
        '
        'pnlTotalEntry
        '
        Me.pnlTotalEntry.Controls.Add(Me.Label7)
        Me.pnlTotalEntry.Controls.Add(Me.txtRemainingAmount)
        Me.pnlTotalEntry.Controls.Add(Me.Label4)
        Me.pnlTotalEntry.Controls.Add(Me.txtBadDebts)
        Me.pnlTotalEntry.Controls.Add(Me.txtTotalCreditAmount)
        Me.pnlTotalEntry.Controls.Add(Me.Label3)
        Me.pnlTotalEntry.Controls.Add(Me.txtTotalDebitAmount)
        Me.pnlTotalEntry.Controls.Add(Me.Label2)
        Me.pnlTotalEntry.Location = New System.Drawing.Point(221, 343)
        Me.pnlTotalEntry.Name = "pnlTotalEntry"
        Me.pnlTotalEntry.Size = New System.Drawing.Size(596, 51)
        Me.pnlTotalEntry.TabIndex = 147
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(454, 31)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(129, 13)
        Me.Label7.TabIndex = 153
        Me.Label7.Text = "Remaining Amount"
        '
        'txtRemainingAmount
        '
        Me.txtRemainingAmount.BackColor = System.Drawing.Color.White
        Me.txtRemainingAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemainingAmount.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemainingAmount.ForeColor = System.Drawing.Color.Yellow
        Me.txtRemainingAmount.Location = New System.Drawing.Point(304, 27)
        Me.txtRemainingAmount.MaxLength = 50
        Me.txtRemainingAmount.Name = "txtRemainingAmount"
        Me.txtRemainingAmount.ReadOnly = True
        Me.txtRemainingAmount.Required = False
        Me.txtRemainingAmount.ShowErrorIcon = True
        Me.txtRemainingAmount.Size = New System.Drawing.Size(145, 23)
        Me.txtRemainingAmount.TabIndex = 152
        Me.txtRemainingAmount.TabStop = False
        Me.txtRemainingAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtRemainingAmount.TextBox = ""
        Me.txtRemainingAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(30, 31)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(117, 13)
        Me.Label4.TabIndex = 150
        Me.Label4.Text = "Discount Amount"
        '
        'txtBadDebts
        '
        Me.txtBadDebts.BackColor = System.Drawing.Color.White
        Me.txtBadDebts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBadDebts.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBadDebts.Location = New System.Drawing.Point(157, 27)
        Me.txtBadDebts.MaxLength = 50
        Me.txtBadDebts.Name = "txtBadDebts"
        Me.txtBadDebts.Required = False
        Me.txtBadDebts.ShowErrorIcon = True
        Me.txtBadDebts.Size = New System.Drawing.Size(145, 21)
        Me.txtBadDebts.TabIndex = 149
        Me.txtBadDebts.TabStop = False
        Me.txtBadDebts.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBadDebts.TextBox = ""
        Me.txtBadDebts.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtTotalCreditAmount
        '
        Me.txtTotalCreditAmount.BackColor = System.Drawing.Color.White
        Me.txtTotalCreditAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalCreditAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalCreditAmount.Location = New System.Drawing.Point(157, 3)
        Me.txtTotalCreditAmount.MaxLength = 50
        Me.txtTotalCreditAmount.Name = "txtTotalCreditAmount"
        Me.txtTotalCreditAmount.ReadOnly = True
        Me.txtTotalCreditAmount.Required = False
        Me.txtTotalCreditAmount.ShowErrorIcon = True
        Me.txtTotalCreditAmount.Size = New System.Drawing.Size(145, 21)
        Me.txtTotalCreditAmount.TabIndex = 148
        Me.txtTotalCreditAmount.TabStop = False
        Me.txtTotalCreditAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTotalCreditAmount.TextBox = ""
        Me.txtTotalCreditAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(10, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(137, 13)
        Me.Label3.TabIndex = 147
        Me.Label3.Text = "Total Credit Amount"
        '
        'txtTotalDebitAmount
        '
        Me.txtTotalDebitAmount.BackColor = System.Drawing.Color.White
        Me.txtTotalDebitAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalDebitAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalDebitAmount.Location = New System.Drawing.Point(304, 3)
        Me.txtTotalDebitAmount.MaxLength = 50
        Me.txtTotalDebitAmount.Name = "txtTotalDebitAmount"
        Me.txtTotalDebitAmount.ReadOnly = True
        Me.txtTotalDebitAmount.Required = False
        Me.txtTotalDebitAmount.ShowErrorIcon = True
        Me.txtTotalDebitAmount.Size = New System.Drawing.Size(145, 21)
        Me.txtTotalDebitAmount.TabIndex = 146
        Me.txtTotalDebitAmount.TabStop = False
        Me.txtTotalDebitAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTotalDebitAmount.TextBox = ""
        Me.txtTotalDebitAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(454, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(132, 13)
        Me.Label2.TabIndex = 145
        Me.Label2.Text = "Total Debit Amount"
        '
        'btnOffReverseSettlement
        '
        Me.btnOffReverseSettlement.AutoSize = True
        Me.btnOffReverseSettlement.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOffReverseSettlement.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOffReverseSettlement.Location = New System.Drawing.Point(865, 355)
        Me.btnOffReverseSettlement.Name = "btnOffReverseSettlement"
        Me.btnOffReverseSettlement.Size = New System.Drawing.Size(181, 24)
        Me.btnOffReverseSettlement.TabIndex = 146
        Me.btnOffReverseSettlement.Text = "Off Reverse Settlement"
        Me.btnOffReverseSettlement.UseVisualStyleBackColor = True
        Me.btnOffReverseSettlement.Visible = False
        '
        'lblReverseSettlementMode
        '
        Me.lblReverseSettlementMode.AutoSize = True
        Me.lblReverseSettlementMode.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReverseSettlementMode.ForeColor = System.Drawing.Color.Red
        Me.lblReverseSettlementMode.Location = New System.Drawing.Point(8, 356)
        Me.lblReverseSettlementMode.Name = "lblReverseSettlementMode"
        Me.lblReverseSettlementMode.Size = New System.Drawing.Size(205, 17)
        Me.lblReverseSettlementMode.TabIndex = 145
        Me.lblReverseSettlementMode.Text = "Reverse Settlement Mode"
        Me.lblReverseSettlementMode.Visible = False
        '
        'SettlementLabelToolBar
        '
        Me.SettlementLabelToolBar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SettlementLabelToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.SettlementLabelToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SettlementLabel, Me.ToolStripLabel2, Me.ToolStripLabel3, Me.ToolStripLabel5})
        Me.SettlementLabelToolBar.Location = New System.Drawing.Point(0, 0)
        Me.SettlementLabelToolBar.Name = "SettlementLabelToolBar"
        Me.SettlementLabelToolBar.Size = New System.Drawing.Size(1049, 25)
        Me.SettlementLabelToolBar.TabIndex = 0
        '
        'SettlementLabel
        '
        Me.SettlementLabel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SettlementLabel.Name = "SettlementLabel"
        Me.SettlementLabel.Size = New System.Drawing.Size(85, 22)
        Me.SettlementLabel.Text = "Credit Entry"
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.AutoSize = False
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(445, 22)
        '
        'ToolStripLabel3
        '
        Me.ToolStripLabel3.AutoSize = False
        Me.ToolStripLabel3.Name = "ToolStripLabel3"
        Me.ToolStripLabel3.Size = New System.Drawing.Size(0, 22)
        '
        'ToolStripLabel5
        '
        Me.ToolStripLabel5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel5.Name = "ToolStripLabel5"
        Me.ToolStripLabel5.Size = New System.Drawing.Size(80, 22)
        Me.ToolStripLabel5.Text = "Debit Entry"
        '
        'txtAccount
        '
        Me.txtAccount.BackColor = System.Drawing.Color.White
        Me.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAccount.Location = New System.Drawing.Point(116, 8)
        Me.txtAccount.MaxLength = 100
        Me.txtAccount.Name = "txtAccount"
        Me.txtAccount.Required = False
        Me.txtAccount.ShowErrorIcon = True
        Me.txtAccount.Size = New System.Drawing.Size(378, 21)
        Me.txtAccount.TabIndex = 6
        Me.txtAccount.TextBox = ""
        Me.txtAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(9, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Account Name"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(4, 5)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(1055, 430)
        Me.pnlHelpGrid.TabIndex = 39
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(986, 5)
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
        Me.btnHelpClose.Location = New System.Drawing.Point(1018, 5)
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
        Me.SearchControl.Location = New System.Drawing.Point(2, 33)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(1049, 395)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'lblKasarAmount
        '
        Me.lblKasarAmount.AutoSize = True
        Me.lblKasarAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKasarAmount.ForeColor = System.Drawing.Color.Blue
        Me.lblKasarAmount.Location = New System.Drawing.Point(620, 103)
        Me.lblKasarAmount.Name = "lblKasarAmount"
        Me.lblKasarAmount.Size = New System.Drawing.Size(0, 13)
        Me.lblKasarAmount.TabIndex = 132
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.ToolStripSeparator1, Me.btnExit, Me.lblInstruction, Me.lblInstructions, Me.lblHeader, Me.lblDocumentNo})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 1)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(1069, 55)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 31
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnSave
        '
        Me.btnSave.AutoSize = False
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = Global.GUI.My.Resources.Resources.Save
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(55, 50)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 55)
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
        'lblInstructions
        '
        Me.lblInstructions.AutoSize = False
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.lblInstructions.ForeColor = System.Drawing.Color.Red
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(500, 40)
        '
        'lblHeader
        '
        Me.lblHeader.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeader.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(236, 52)
        Me.lblHeader.Text = "Document Allocation"
        '
        'lblDocumentNo
        '
        Me.lblDocumentNo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNo.Name = "lblDocumentNo"
        Me.lblDocumentNo.Size = New System.Drawing.Size(0, 52)
        '
        'FlashTimer
        '
        Me.FlashTimer.Interval = 500
        '
        'frmDocumentAllocation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1069, 527)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmDocumentAllocation"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Debtors Document Allocation"
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        Me.pnlSettlementEntry.ResumeLayout(False)
        Me.pnlSettlementEntry.PerformLayout()
        CType(Me.dgDebitEntry, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgCreditEntryNew, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTotalEntry.ResumeLayout(False)
        Me.pnlTotalEntry.PerformLayout()
        Me.SettlementLabelToolBar.ResumeLayout(False)
        Me.SettlementLabelToolBar.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents pnlEntry As System.Windows.Forms.Panel
    Friend WithEvents pnlSettlementEntry As System.Windows.Forms.Panel
    Friend WithEvents lblKasarAmount As System.Windows.Forms.Label
    Friend WithEvents SettlementLabelToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents SettlementLabel As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel3 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel5 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents txtAccount As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents lblInstruction As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblInstructions As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblDocumentNo As System.Windows.Forms.ToolStripLabel
    'Friend WithEvents MasterTemplate As Telerik.WinControls.UI.RadGridView
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnReverseSettlement As System.Windows.Forms.Button
    Friend WithEvents txtReverseDocumentNo As platinumTextbox.platinumTextBox
    Friend WithEvents btnDocumentNoHelp As System.Windows.Forms.Button
    Friend WithEvents lblReverseNo As System.Windows.Forms.Label
    Friend WithEvents lblReverseSettlementMode As System.Windows.Forms.Label
    Friend WithEvents FlashTimer As System.Windows.Forms.Timer
    Friend WithEvents btnOffReverseSettlement As System.Windows.Forms.Button
    Friend WithEvents pnlTotalEntry As System.Windows.Forms.Panel
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtRemainingAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtBadDebts As platinumTextbox.platinumTextBox
    Friend WithEvents txtTotalCreditAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtTotalDebitAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents dgCreditEntryNew As platinumTextbox.platinumGridView
    Friend WithEvents dgDebitEntry As System.Windows.Forms.DataGridView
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
    Friend WithEvents NewCreditCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewCreditVoucherType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewCreditEntryCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewCreditDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewCreditDocumentNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewCreditNetAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewCreditPending As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewCreditSettle As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
