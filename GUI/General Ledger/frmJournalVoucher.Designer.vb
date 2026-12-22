<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmJournalVoucher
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmJournalVoucher))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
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
        Me.lblInstructions = New System.Windows.Forms.ToolStripLabel
        Me.lblHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNo = New System.Windows.Forms.ToolStripLabel
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.pnlDebitEntry = New System.Windows.Forms.Panel
        Me.btnDebitAdd = New System.Windows.Forms.Button
        Me.ToolStrip4 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel4 = New System.Windows.Forms.ToolStripLabel
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtDebitTotal = New platinumTextbox.platinumTextBox
        Me.txtDebitAmount = New platinumTextbox.platinumTextBox
        Me.txtDebitAccount = New platinumTextbox.platinumTextBox
        Me.dgDebitEntries = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DebitNTType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.Label1 = New System.Windows.Forms.Label
        Me.pnlCreditEntry = New System.Windows.Forms.Panel
        Me.btnCreditAdd = New System.Windows.Forms.Button
        Me.ToolStrip3 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCreditTotal = New platinumTextbox.platinumTextBox
        Me.txtCreditAmount = New platinumTextbox.platinumTextBox
        Me.txtCreditAccount = New platinumTextbox.platinumTextBox
        Me.dgCreditEntries = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AccountCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AccountName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DebitAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CreditNTTYpe = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip2 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.Label5 = New System.Windows.Forms.Label
        Me.pnlFooter = New System.Windows.Forms.Panel
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.pnlHeader = New System.Windows.Forms.Panel
        Me.dtpDocumentDate = New Platinum.platinumDateTextBox(Me.components)
        Me.Label4 = New System.Windows.Forms.Label
        Me.lblBankBalace = New System.Windows.Forms.Label
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlGrid = New System.Windows.Forms.Panel
        Me.txtSearchNotes = New platinumTextbox.platinumTextBox
        Me.txtSearchAmount = New platinumTextbox.platinumTextBox
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.txtSearchNTType = New platinumTextbox.platinumTextBox
        Me.txtSearchDocumentNo = New platinumTextbox.platinumTextBox
        Me.txtSearchAccountName = New platinumTextbox.platinumTextBox
        Me.btnSearchRefresh = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SearchAccountName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SearchNTType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SearchAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SearchNotes = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchControl = New GUI.SearchControl
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.pnlDebitEntry.SuspendLayout()
        Me.ToolStrip4.SuspendLayout()
        CType(Me.dgDebitEntries, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.pnlCreditEntry.SuspendLayout()
        Me.ToolStrip3.SuspendLayout()
        CType(Me.dgCreditEntries, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip2.SuspendLayout()
        Me.pnlFooter.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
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
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnPrintSeparator, Me.btnJV, Me.btnJVSeperator, Me.btnExit, Me.lblInstructions, Me.lblHeader, Me.lblDocumentNo})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(813, 55)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 15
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
        Me.lblHeader.Size = New System.Drawing.Size(155, 52)
        Me.lblHeader.Text = "Journal Entry"
        '
        'lblDocumentNo
        '
        Me.lblDocumentNo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNo.Name = "lblDocumentNo"
        Me.lblDocumentNo.Size = New System.Drawing.Size(0, 52)
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(-1, 57)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(815, 441)
        Me.TabControlMain.TabIndex = 0
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(807, 415)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.pnlDebitEntry)
        Me.pnlEntry.Controls.Add(Me.pnlCreditEntry)
        Me.pnlEntry.Controls.Add(Me.pnlFooter)
        Me.pnlEntry.Controls.Add(Me.pnlHeader)
        Me.pnlEntry.Location = New System.Drawing.Point(4, 4)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(799, 408)
        Me.pnlEntry.TabIndex = 1
        '
        'pnlDebitEntry
        '
        Me.pnlDebitEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlDebitEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDebitEntry.Controls.Add(Me.btnDebitAdd)
        Me.pnlDebitEntry.Controls.Add(Me.ToolStrip4)
        Me.pnlDebitEntry.Controls.Add(Me.Label3)
        Me.pnlDebitEntry.Controls.Add(Me.txtDebitTotal)
        Me.pnlDebitEntry.Controls.Add(Me.txtDebitAmount)
        Me.pnlDebitEntry.Controls.Add(Me.txtDebitAccount)
        Me.pnlDebitEntry.Controls.Add(Me.dgDebitEntries)
        Me.pnlDebitEntry.Controls.Add(Me.ToolStrip1)
        Me.pnlDebitEntry.Controls.Add(Me.Label1)
        Me.pnlDebitEntry.Location = New System.Drawing.Point(399, 40)
        Me.pnlDebitEntry.Name = "pnlDebitEntry"
        Me.pnlDebitEntry.Size = New System.Drawing.Size(395, 302)
        Me.pnlDebitEntry.TabIndex = 9
        Me.pnlDebitEntry.TabStop = True
        '
        'btnDebitAdd
        '
        Me.btnDebitAdd.AutoSize = True
        Me.btnDebitAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnDebitAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDebitAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDebitAdd.Location = New System.Drawing.Point(362, 27)
        Me.btnDebitAdd.Name = "btnDebitAdd"
        Me.btnDebitAdd.Size = New System.Drawing.Size(30, 22)
        Me.btnDebitAdd.TabIndex = 12
        Me.btnDebitAdd.UseVisualStyleBackColor = True
        '
        'ToolStrip4
        '
        Me.ToolStrip4.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel4})
        Me.ToolStrip4.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip4.Name = "ToolStrip4"
        Me.ToolStrip4.Size = New System.Drawing.Size(393, 25)
        Me.ToolStrip4.TabIndex = 41
        Me.ToolStrip4.Text = "ToolStrip4"
        '
        'ToolStripLabel4
        '
        Me.ToolStripLabel4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel4.ForeColor = System.Drawing.Color.Navy
        Me.ToolStripLabel4.Name = "ToolStripLabel4"
        Me.ToolStripLabel4.Size = New System.Drawing.Size(91, 22)
        Me.ToolStripLabel4.Text = "Debit Entries"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(202, 280)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 13)
        Me.Label3.TabIndex = 40
        Me.Label3.Text = "Total :"
        '
        'txtDebitTotal
        '
        Me.txtDebitTotal.BackColor = System.Drawing.Color.White
        Me.txtDebitTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDebitTotal.Location = New System.Drawing.Point(254, 276)
        Me.txtDebitTotal.MaxLength = 50
        Me.txtDebitTotal.Name = "txtDebitTotal"
        Me.txtDebitTotal.ReadOnly = True
        Me.txtDebitTotal.Required = False
        Me.txtDebitTotal.ShowErrorIcon = True
        Me.txtDebitTotal.Size = New System.Drawing.Size(99, 21)
        Me.txtDebitTotal.TabIndex = 39
        Me.txtDebitTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDebitTotal.TextBox = ""
        Me.txtDebitTotal.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtDebitAmount
        '
        Me.txtDebitAmount.BackColor = System.Drawing.Color.White
        Me.txtDebitAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDebitAmount.Location = New System.Drawing.Point(254, 27)
        Me.txtDebitAmount.MaxLength = 50
        Me.txtDebitAmount.Name = "txtDebitAmount"
        Me.txtDebitAmount.Required = False
        Me.txtDebitAmount.ShowErrorIcon = True
        Me.txtDebitAmount.Size = New System.Drawing.Size(99, 21)
        Me.txtDebitAmount.TabIndex = 11
        Me.txtDebitAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDebitAmount.TextBox = ""
        Me.txtDebitAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtDebitAccount
        '
        Me.txtDebitAccount.BackColor = System.Drawing.Color.White
        Me.txtDebitAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDebitAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDebitAccount.Location = New System.Drawing.Point(1, 27)
        Me.txtDebitAccount.MaxLength = 50
        Me.txtDebitAccount.Name = "txtDebitAccount"
        Me.txtDebitAccount.Required = False
        Me.txtDebitAccount.ShowErrorIcon = True
        Me.txtDebitAccount.Size = New System.Drawing.Size(252, 21)
        Me.txtDebitAccount.TabIndex = 10
        Me.txtDebitAccount.TextBox = ""
        Me.txtDebitAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgDebitEntries
        '
        Me.dgDebitEntries.AllowUserToAddRows = False
        Me.dgDebitEntries.AllowUserToDeleteRows = False
        Me.dgDebitEntries.AllowUserToResizeRows = False
        Me.dgDebitEntries.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgDebitEntries.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgDebitEntries.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgDebitEntries.ColumnHeadersHeight = 25
        Me.dgDebitEntries.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DebitNTType})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgDebitEntries.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgDebitEntries.EnableHeadersVisualStyles = False
        Me.dgDebitEntries.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgDebitEntries.Location = New System.Drawing.Point(1, 49)
        Me.dgDebitEntries.Name = "dgDebitEntries"
        Me.dgDebitEntries.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White
        Me.dgDebitEntries.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgDebitEntries.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgDebitEntries.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgDebitEntries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDebitEntries.Size = New System.Drawing.Size(391, 223)
        Me.dgDebitEntries.TabIndex = 35
        Me.dgDebitEntries.TabStop = False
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
        Me.DataGridViewTextBoxColumn4.HeaderText = "AccountCode"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Visible = False
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.HeaderText = "Account Name"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 250
        '
        'DataGridViewTextBoxColumn6
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.DataGridViewTextBoxColumn6.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn6.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DebitNTType
        '
        Me.DebitNTType.HeaderText = "NTType"
        Me.DebitNTType.Name = "DebitNTType"
        Me.DebitNTType.Visible = False
        '
        'ToolStrip1
        '
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel2})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(393, 25)
        Me.ToolStrip1.TabIndex = 17
        Me.ToolStrip1.Text = "ToolStrip1"
        Me.ToolStrip1.Visible = False
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel2.ForeColor = System.Drawing.Color.Navy
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(96, 22)
        Me.ToolStripLabel2.Text = "Credit Entries"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(427, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(0, 13)
        Me.Label1.TabIndex = 16
        '
        'pnlCreditEntry
        '
        Me.pnlCreditEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlCreditEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCreditEntry.Controls.Add(Me.btnCreditAdd)
        Me.pnlCreditEntry.Controls.Add(Me.ToolStrip3)
        Me.pnlCreditEntry.Controls.Add(Me.Label2)
        Me.pnlCreditEntry.Controls.Add(Me.txtCreditTotal)
        Me.pnlCreditEntry.Controls.Add(Me.txtCreditAmount)
        Me.pnlCreditEntry.Controls.Add(Me.txtCreditAccount)
        Me.pnlCreditEntry.Controls.Add(Me.dgCreditEntries)
        Me.pnlCreditEntry.Controls.Add(Me.ToolStrip2)
        Me.pnlCreditEntry.Controls.Add(Me.Label5)
        Me.pnlCreditEntry.Location = New System.Drawing.Point(3, 40)
        Me.pnlCreditEntry.Name = "pnlCreditEntry"
        Me.pnlCreditEntry.Size = New System.Drawing.Size(395, 303)
        Me.pnlCreditEntry.TabIndex = 5
        '
        'btnCreditAdd
        '
        Me.btnCreditAdd.AutoSize = True
        Me.btnCreditAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnCreditAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCreditAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditAdd.Location = New System.Drawing.Point(362, 26)
        Me.btnCreditAdd.Name = "btnCreditAdd"
        Me.btnCreditAdd.Size = New System.Drawing.Size(30, 22)
        Me.btnCreditAdd.TabIndex = 8
        Me.btnCreditAdd.UseVisualStyleBackColor = True
        '
        'ToolStrip3
        '
        Me.ToolStrip3.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel3})
        Me.ToolStrip3.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip3.Name = "ToolStrip3"
        Me.ToolStrip3.Size = New System.Drawing.Size(393, 25)
        Me.ToolStrip3.TabIndex = 40
        Me.ToolStrip3.Text = "ToolStrip3"
        '
        'ToolStripLabel3
        '
        Me.ToolStripLabel3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel3.ForeColor = System.Drawing.Color.Navy
        Me.ToolStripLabel3.Name = "ToolStripLabel3"
        Me.ToolStripLabel3.Size = New System.Drawing.Size(96, 22)
        Me.ToolStripLabel3.Text = "Credit Entries"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(203, 281)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 13)
        Me.Label2.TabIndex = 39
        Me.Label2.Text = "Total :"
        '
        'txtCreditTotal
        '
        Me.txtCreditTotal.BackColor = System.Drawing.Color.White
        Me.txtCreditTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCreditTotal.Location = New System.Drawing.Point(255, 277)
        Me.txtCreditTotal.MaxLength = 50
        Me.txtCreditTotal.Name = "txtCreditTotal"
        Me.txtCreditTotal.ReadOnly = True
        Me.txtCreditTotal.Required = False
        Me.txtCreditTotal.ShowErrorIcon = True
        Me.txtCreditTotal.Size = New System.Drawing.Size(99, 21)
        Me.txtCreditTotal.TabIndex = 38
        Me.txtCreditTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCreditTotal.TextBox = ""
        Me.txtCreditTotal.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCreditAmount
        '
        Me.txtCreditAmount.BackColor = System.Drawing.Color.White
        Me.txtCreditAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCreditAmount.Location = New System.Drawing.Point(255, 27)
        Me.txtCreditAmount.MaxLength = 50
        Me.txtCreditAmount.Name = "txtCreditAmount"
        Me.txtCreditAmount.Required = False
        Me.txtCreditAmount.ShowErrorIcon = True
        Me.txtCreditAmount.Size = New System.Drawing.Size(99, 21)
        Me.txtCreditAmount.TabIndex = 7
        Me.txtCreditAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCreditAmount.TextBox = ""
        Me.txtCreditAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCreditAccount
        '
        Me.txtCreditAccount.BackColor = System.Drawing.Color.White
        Me.txtCreditAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCreditAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCreditAccount.Location = New System.Drawing.Point(1, 27)
        Me.txtCreditAccount.MaxLength = 50
        Me.txtCreditAccount.Name = "txtCreditAccount"
        Me.txtCreditAccount.Required = False
        Me.txtCreditAccount.ShowErrorIcon = True
        Me.txtCreditAccount.Size = New System.Drawing.Size(253, 21)
        Me.txtCreditAccount.TabIndex = 6
        Me.txtCreditAccount.TextBox = ""
        Me.txtCreditAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgCreditEntries
        '
        Me.dgCreditEntries.AllowUserToAddRows = False
        Me.dgCreditEntries.AllowUserToDeleteRows = False
        Me.dgCreditEntries.AllowUserToResizeRows = False
        Me.dgCreditEntries.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgCreditEntries.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgCreditEntries.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgCreditEntries.ColumnHeadersHeight = 25
        Me.dgCreditEntries.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.TaxDetailCode, Me.TaxDetailHeaderCode, Me.AccountCode, Me.AccountName, Me.DebitAmount, Me.CreditNTTYpe})
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgCreditEntries.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgCreditEntries.EnableHeadersVisualStyles = False
        Me.dgCreditEntries.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgCreditEntries.Location = New System.Drawing.Point(1, 49)
        Me.dgCreditEntries.Name = "dgCreditEntries"
        Me.dgCreditEntries.RowHeadersVisible = False
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White
        Me.dgCreditEntries.RowsDefaultCellStyle = DataGridViewCellStyle8
        Me.dgCreditEntries.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgCreditEntries.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgCreditEntries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgCreditEntries.Size = New System.Drawing.Size(391, 224)
        Me.dgCreditEntries.TabIndex = 35
        Me.dgCreditEntries.TabStop = False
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
        Me.AccountName.Width = 250
        '
        'DebitAmount
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.DebitAmount.DefaultCellStyle = DataGridViewCellStyle6
        Me.DebitAmount.HeaderText = "Amount"
        Me.DebitAmount.Name = "DebitAmount"
        Me.DebitAmount.ReadOnly = True
        '
        'CreditNTTYpe
        '
        Me.CreditNTTYpe.HeaderText = "NTType"
        Me.CreditNTTYpe.Name = "CreditNTTYpe"
        Me.CreditNTTYpe.Visible = False
        '
        'ToolStrip2
        '
        Me.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel1})
        Me.ToolStrip2.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip2.Name = "ToolStrip2"
        Me.ToolStrip2.Size = New System.Drawing.Size(393, 25)
        Me.ToolStrip2.TabIndex = 17
        Me.ToolStrip2.Text = "ToolStrip2"
        Me.ToolStrip2.Visible = False
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel1.ForeColor = System.Drawing.Color.Navy
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(91, 22)
        Me.ToolStripLabel1.Text = "Debit Entries"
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
        'pnlFooter
        '
        Me.pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlFooter.Controls.Add(Me.txtNotes)
        Me.pnlFooter.Controls.Add(Me.Label8)
        Me.pnlFooter.Location = New System.Drawing.Point(3, 346)
        Me.pnlFooter.Name = "pnlFooter"
        Me.pnlFooter.Size = New System.Drawing.Size(791, 58)
        Me.pnlFooter.TabIndex = 13
        Me.pnlFooter.TabStop = True
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Location = New System.Drawing.Point(85, 4)
        Me.txtNotes.MaxLength = 255
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(700, 47)
        Me.txtNotes.TabIndex = 14
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(7, 4)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(69, 13)
        Me.Label8.TabIndex = 30
        Me.Label8.Text = "Narration"
        '
        'pnlHeader
        '
        Me.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHeader.Controls.Add(Me.dtpDocumentDate)
        Me.pnlHeader.Controls.Add(Me.Label4)
        Me.pnlHeader.Controls.Add(Me.lblBankBalace)
        Me.pnlHeader.Controls.Add(Me.cmbCompany)
        Me.pnlHeader.Controls.Add(Me.Label44)
        Me.pnlHeader.Location = New System.Drawing.Point(3, 3)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(790, 35)
        Me.pnlHeader.TabIndex = 2
        '
        'dtpDocumentDate
        '
        Me.dtpDocumentDate.AllowBlank = False
        Me.dtpDocumentDate.AllowForwardDate = True
        Me.dtpDocumentDate.AllowPreious = True
        Me.dtpDocumentDate.BackColor = System.Drawing.Color.White
        Me.dtpDocumentDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpDocumentDate.CheckAcPeriod = True
        Me.dtpDocumentDate.CheckLockMonth = False
        Me.dtpDocumentDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDocumentDate.ForeColor = System.Drawing.Color.Black
        Me.dtpDocumentDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite
        Me.dtpDocumentDate.IsReadOnly = False
        Me.dtpDocumentDate.IsSendKey = True
        Me.dtpDocumentDate.Location = New System.Drawing.Point(122, 4)
        Me.dtpDocumentDate.Mask = "00/00/0000"
        Me.dtpDocumentDate.Name = "dtpDocumentDate"
        Me.dtpDocumentDate.Size = New System.Drawing.Size(108, 21)
        Me.dtpDocumentDate.TabIndex = 2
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
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(465, 3)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(318, 22)
        Me.cmbCompany.TabIndex = 4
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label44.Location = New System.Drawing.Point(393, 8)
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
        Me.tabSearch.Size = New System.Drawing.Size(807, 415)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlGrid
        '
        Me.pnlGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrid.Controls.Add(Me.txtSearchNotes)
        Me.pnlGrid.Controls.Add(Me.txtSearchAmount)
        Me.pnlGrid.Controls.Add(Me.txtSearchDate)
        Me.pnlGrid.Controls.Add(Me.txtSearchNTType)
        Me.pnlGrid.Controls.Add(Me.txtSearchDocumentNo)
        Me.pnlGrid.Controls.Add(Me.txtSearchAccountName)
        Me.pnlGrid.Controls.Add(Me.btnSearchRefresh)
        Me.pnlGrid.Controls.Add(Me.dgSearch)
        Me.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrid.Location = New System.Drawing.Point(3, 3)
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Size = New System.Drawing.Size(801, 409)
        Me.pnlGrid.TabIndex = 1
        '
        'txtSearchNotes
        '
        Me.txtSearchNotes.BackColor = System.Drawing.Color.White
        Me.txtSearchNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNotes.Location = New System.Drawing.Point(524, 3)
        Me.txtSearchNotes.MaxLength = 50
        Me.txtSearchNotes.Name = "txtSearchNotes"
        Me.txtSearchNotes.Required = False
        Me.txtSearchNotes.ShowErrorIcon = True
        Me.txtSearchNotes.Size = New System.Drawing.Size(242, 21)
        Me.txtSearchNotes.TabIndex = 68
        Me.txtSearchNotes.TextBox = ""
        Me.txtSearchNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchAmount
        '
        Me.txtSearchAmount.BackColor = System.Drawing.Color.White
        Me.txtSearchAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchAmount.Location = New System.Drawing.Point(426, 3)
        Me.txtSearchAmount.MaxLength = 50
        Me.txtSearchAmount.Name = "txtSearchAmount"
        Me.txtSearchAmount.Required = False
        Me.txtSearchAmount.ShowErrorIcon = True
        Me.txtSearchAmount.Size = New System.Drawing.Size(97, 21)
        Me.txtSearchAmount.TabIndex = 67
        Me.txtSearchAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSearchAmount.TextBox = ""
        Me.txtSearchAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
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
        Me.txtSearchDate.Size = New System.Drawing.Size(98, 21)
        Me.txtSearchDate.TabIndex = 64
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchNTType
        '
        Me.txtSearchNTType.BackColor = System.Drawing.Color.White
        Me.txtSearchNTType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNTType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNTType.Location = New System.Drawing.Point(356, 3)
        Me.txtSearchNTType.MaxLength = 50
        Me.txtSearchNTType.Name = "txtSearchNTType"
        Me.txtSearchNTType.Required = False
        Me.txtSearchNTType.ShowErrorIcon = True
        Me.txtSearchNTType.Size = New System.Drawing.Size(69, 21)
        Me.txtSearchNTType.TabIndex = 62
        Me.txtSearchNTType.TextBox = ""
        Me.txtSearchNTType.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchDocumentNo
        '
        Me.txtSearchDocumentNo.BackColor = System.Drawing.Color.White
        Me.txtSearchDocumentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchDocumentNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchDocumentNo.Location = New System.Drawing.Point(102, 3)
        Me.txtSearchDocumentNo.MaxLength = 50
        Me.txtSearchDocumentNo.Name = "txtSearchDocumentNo"
        Me.txtSearchDocumentNo.Required = False
        Me.txtSearchDocumentNo.ShowErrorIcon = True
        Me.txtSearchDocumentNo.Size = New System.Drawing.Size(101, 21)
        Me.txtSearchDocumentNo.TabIndex = 60
        Me.txtSearchDocumentNo.TextBox = ""
        Me.txtSearchDocumentNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchAccountName
        '
        Me.txtSearchAccountName.BackColor = System.Drawing.Color.White
        Me.txtSearchAccountName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchAccountName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchAccountName.Location = New System.Drawing.Point(204, 3)
        Me.txtSearchAccountName.MaxLength = 50
        Me.txtSearchAccountName.Name = "txtSearchAccountName"
        Me.txtSearchAccountName.Required = False
        Me.txtSearchAccountName.ShowErrorIcon = True
        Me.txtSearchAccountName.Size = New System.Drawing.Size(151, 21)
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
        Me.btnSearchRefresh.Location = New System.Drawing.Point(766, 1)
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
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.DetailCode, Me.DocumentDate, Me.DocumentNo, Me.SearchAccountName, Me.SearchNTType, Me.SearchAmount, Me.SearchNotes})
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle10
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(2, 26)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle11
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(796, 379)
        Me.dgSearch.TabIndex = 1
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'DetailCode
        '
        Me.DetailCode.HeaderText = "DetailCode"
        Me.DetailCode.Name = "DetailCode"
        Me.DetailCode.ReadOnly = True
        Me.DetailCode.Visible = False
        '
        'DocumentDate
        '
        Me.DocumentDate.HeaderText = "Date"
        Me.DocumentDate.Name = "DocumentDate"
        Me.DocumentDate.ReadOnly = True
        '
        'DocumentNo
        '
        Me.DocumentNo.HeaderText = "Document No"
        Me.DocumentNo.Name = "DocumentNo"
        Me.DocumentNo.ReadOnly = True
        '
        'SearchAccountName
        '
        Me.SearchAccountName.HeaderText = "Account Name"
        Me.SearchAccountName.Name = "SearchAccountName"
        Me.SearchAccountName.ReadOnly = True
        Me.SearchAccountName.Width = 150
        '
        'SearchNTType
        '
        Me.SearchNTType.HeaderText = "NTType"
        Me.SearchNTType.Name = "SearchNTType"
        Me.SearchNTType.ReadOnly = True
        Me.SearchNTType.Width = 70
        '
        'SearchAmount
        '
        Me.SearchAmount.HeaderText = "Amount"
        Me.SearchAmount.Name = "SearchAmount"
        Me.SearchAmount.ReadOnly = True
        '
        'SearchNotes
        '
        Me.SearchNotes.HeaderText = "Notes"
        Me.SearchNotes.Name = "SearchNotes"
        Me.SearchNotes.ReadOnly = True
        Me.SearchNotes.Width = 245
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(-1, 0)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(813, 500)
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
        Me.SearchControl.Location = New System.Drawing.Point(0, 33)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(809, 465)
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
        'frmJournalVoucher
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(813, 501)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmJournalVoucher"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Journal Voucher"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlDebitEntry.ResumeLayout(False)
        Me.pnlDebitEntry.PerformLayout()
        Me.ToolStrip4.ResumeLayout(False)
        Me.ToolStrip4.PerformLayout()
        CType(Me.dgDebitEntries, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.pnlCreditEntry.ResumeLayout(False)
        Me.pnlCreditEntry.PerformLayout()
        Me.ToolStrip3.ResumeLayout(False)
        Me.ToolStrip3.PerformLayout()
        CType(Me.dgCreditEntries, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip2.ResumeLayout(False)
        Me.ToolStrip2.PerformLayout()
        Me.pnlFooter.ResumeLayout(False)
        Me.pnlFooter.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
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
    Friend WithEvents btnCancelSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents lblInstructions As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblDocumentNo As System.Windows.Forms.ToolStripLabel
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents pnlEntry As System.Windows.Forms.Panel
    Friend WithEvents pnlCreditEntry As System.Windows.Forms.Panel
    Friend WithEvents dgCreditEntries As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip2 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents pnlFooter As System.Windows.Forms.Panel
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents lblBankBalace As System.Windows.Forms.Label
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents txtSearchNotes As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDocumentNo As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearchRefresh As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents txtCreditAccount As platinumTextbox.platinumTextBox
    Friend WithEvents txtCreditAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtCreditTotal As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents pnlDebitEntry As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtDebitTotal As platinumTextbox.platinumTextBox
    Friend WithEvents txtDebitAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtDebitAccount As platinumTextbox.platinumTextBox
    Friend WithEvents dgDebitEntries As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSearchAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchNTType As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchAccountName As platinumTextbox.platinumTextBox
    Friend WithEvents ToolStrip4 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel4 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStrip3 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel3 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DebitNTType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DebitAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CreditNTTYpe As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnCreditAdd As System.Windows.Forms.Button
    Friend WithEvents btnDebitAdd As System.Windows.Forms.Button
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SearchAccountName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SearchNTType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SearchAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SearchNotes As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnJV As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnJVSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents dtpDocumentDate As Platinum.platinumDateTextBox
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnPrintSeparator As System.Windows.Forms.ToolStripSeparator
End Class
