<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCoupons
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCoupons))
        Me.pnlHeader = New DividerPanel.DividerPanel
        Me.lblInstructions = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.pnlFooter = New DividerPanel.DividerPanel
        Me.btnExit = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnEdit = New System.Windows.Forms.Button
        Me.btnAdd = New System.Windows.Forms.Button
        Me.btnDelete = New System.Windows.Forms.Button
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.txtCouponAmount = New platinumTextbox.platinumTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.dgCouponDetail = New System.Windows.Forms.DataGridView
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.txtToCouponNo = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtFromCouponNo = New platinumTextbox.platinumTextBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.dtpDocumentDate = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtDocumentNo = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.txtSearchName = New platinumTextbox.platinumTextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.Code = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FromCouponNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToCouponNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ChequeInternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FromChequeNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlHeader.SuspendLayout()
        Me.pnlFooter.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.dgCouponDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabSearch.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.AllowDrop = True
        Me.pnlHeader.BackColor = System.Drawing.SystemColors.Window
        Me.pnlHeader.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.pnlHeader.Controls.Add(Me.lblInstructions)
        Me.pnlHeader.Controls.Add(Me.Label9)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "dividerPanel2"
        Me.pnlHeader.Size = New System.Drawing.Size(635, 32)
        Me.pnlHeader.TabIndex = 23
        '
        'lblInstructions
        '
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstructions.Location = New System.Drawing.Point(260, 9)
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(364, 13)
        Me.lblInstructions.TabIndex = 1
        Me.lblInstructions.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label9.Location = New System.Drawing.Point(3, 6)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(75, 18)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Coupon"
        '
        'pnlFooter
        '
        Me.pnlFooter.AllowDrop = True
        Me.pnlFooter.BackColor = System.Drawing.SystemColors.Window
        Me.pnlFooter.BorderSide = System.Windows.Forms.Border3DSide.Top
        Me.pnlFooter.Controls.Add(Me.btnExit)
        Me.pnlFooter.Controls.Add(Me.btnCancel)
        Me.pnlFooter.Controls.Add(Me.btnSave)
        Me.pnlFooter.Controls.Add(Me.btnEdit)
        Me.pnlFooter.Controls.Add(Me.btnAdd)
        Me.pnlFooter.Controls.Add(Me.btnDelete)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFooter.Location = New System.Drawing.Point(0, 496)
        Me.pnlFooter.Name = "dividerPanel1"
        Me.pnlFooter.Size = New System.Drawing.Size(635, 30)
        Me.pnlFooter.TabIndex = 24
        '
        'btnExit
        '
        Me.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(472, 3)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 24)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "E&xit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnCancel.BackColor = System.Drawing.SystemColors.Control
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(397, 3)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 24)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnSave.BackColor = System.Drawing.SystemColors.Control
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(247, 3)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(75, 24)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnEdit.BackColor = System.Drawing.SystemColors.Control
        Me.btnEdit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Location = New System.Drawing.Point(172, 3)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(75, 24)
        Me.btnEdit.TabIndex = 2
        Me.btnEdit.Text = "&Edit"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnAdd.BackColor = System.Drawing.SystemColors.Control
        Me.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(97, 3)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(76, 24)
        Me.btnAdd.TabIndex = 1
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnDelete.BackColor = System.Drawing.SystemColors.Control
        Me.btnDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Location = New System.Drawing.Point(322, 3)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 24)
        Me.btnDelete.TabIndex = 0
        Me.btnDelete.Text = "&Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(0, 34)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(635, 461)
        Me.TabControlMain.TabIndex = 25
        Me.TabControlMain.TabStop = False
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(627, 435)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtCouponAmount)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.dgCouponDetail)
        Me.Panel1.Controls.Add(Me.btnDetailAdd)
        Me.Panel1.Controls.Add(Me.txtToCouponNo)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtFromCouponNo)
        Me.Panel1.Controls.Add(Me.Label22)
        Me.Panel1.Controls.Add(Me.dtpDocumentDate)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.txtDocumentNo)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(621, 429)
        Me.Panel1.TabIndex = 0
        '
        'txtCouponAmount
        '
        Me.txtCouponAmount.BackColor = System.Drawing.Color.OldLace
        Me.txtCouponAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCouponAmount.Location = New System.Drawing.Point(462, 72)
        Me.txtCouponAmount.MaxLength = 4
        Me.txtCouponAmount.Name = "txtCouponAmount"
        Me.txtCouponAmount.Required = True
        Me.txtCouponAmount.ShowErrorIcon = True
        Me.txtCouponAmount.Size = New System.Drawing.Size(99, 21)
        Me.txtCouponAmount.TabIndex = 4
        Me.txtCouponAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCouponAmount.TextBox = ""
        Me.txtCouponAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(461, 54)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(109, 13)
        Me.Label4.TabIndex = 63
        Me.Label4.Text = "Coupon Amount"
        '
        'dgCouponDetail
        '
        Me.dgCouponDetail.AllowUserToAddRows = False
        Me.dgCouponDetail.AllowUserToDeleteRows = False
        Me.dgCouponDetail.AllowUserToResizeRows = False
        Me.dgCouponDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgCouponDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgCouponDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgCouponDetail.ColumnHeadersHeight = 25
        Me.dgCouponDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ChequeInternalCode, Me.FromChequeNo, Me.Amount})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgCouponDetail.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgCouponDetail.EnableHeadersVisualStyles = False
        Me.dgCouponDetail.GridColor = System.Drawing.Color.LightSlateGray
        Me.dgCouponDetail.Location = New System.Drawing.Point(1, 101)
        Me.dgCouponDetail.MultiSelect = False
        Me.dgCouponDetail.Name = "dgCouponDetail"
        Me.dgCouponDetail.ReadOnly = True
        Me.dgCouponDetail.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White
        Me.dgCouponDetail.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgCouponDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgCouponDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgCouponDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgCouponDetail.Size = New System.Drawing.Size(616, 325)
        Me.dgCouponDetail.TabIndex = 62
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnDetailAdd.Location = New System.Drawing.Point(564, 72)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(51, 21)
        Me.btnDetailAdd.TabIndex = 5
        Me.btnDetailAdd.Text = "Add"
        Me.btnDetailAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        '
        'txtToCouponNo
        '
        Me.txtToCouponNo.BackColor = System.Drawing.Color.OldLace
        Me.txtToCouponNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtToCouponNo.Location = New System.Drawing.Point(342, 72)
        Me.txtToCouponNo.MaxLength = 4
        Me.txtToCouponNo.Name = "txtToCouponNo"
        Me.txtToCouponNo.Required = True
        Me.txtToCouponNo.ShowErrorIcon = True
        Me.txtToCouponNo.Size = New System.Drawing.Size(114, 21)
        Me.txtToCouponNo.TabIndex = 3
        Me.txtToCouponNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtToCouponNo.TextBox = ""
        Me.txtToCouponNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(242, 76)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(96, 13)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "To Coupon No"
        '
        'txtFromCouponNo
        '
        Me.txtFromCouponNo.BackColor = System.Drawing.Color.OldLace
        Me.txtFromCouponNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFromCouponNo.Location = New System.Drawing.Point(120, 72)
        Me.txtFromCouponNo.MaxLength = 4
        Me.txtFromCouponNo.Name = "txtFromCouponNo"
        Me.txtFromCouponNo.Required = True
        Me.txtFromCouponNo.ShowErrorIcon = True
        Me.txtFromCouponNo.Size = New System.Drawing.Size(114, 21)
        Me.txtFromCouponNo.TabIndex = 2
        Me.txtFromCouponNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtFromCouponNo.TextBox = ""
        Me.txtFromCouponNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(5, 76)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(114, 13)
        Me.Label22.TabIndex = 13
        Me.Label22.Text = "From Coupon No"
        '
        'dtpDocumentDate
        '
        Me.dtpDocumentDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDocumentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDocumentDate.Location = New System.Drawing.Point(120, 10)
        Me.dtpDocumentDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpDocumentDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpDocumentDate.Name = "dtpDocumentDate"
        Me.dtpDocumentDate.ShowUpDown = True
        Me.dtpDocumentDate.Size = New System.Drawing.Size(114, 21)
        Me.dtpDocumentDate.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(5, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(106, 13)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Document Date"
        '
        'txtDocumentNo
        '
        Me.txtDocumentNo.BackColor = System.Drawing.Color.White
        Me.txtDocumentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDocumentNo.Location = New System.Drawing.Point(342, 10)
        Me.txtDocumentNo.MaxLength = 15
        Me.txtDocumentNo.Name = "txtDocumentNo"
        Me.txtDocumentNo.ReadOnly = True
        Me.txtDocumentNo.Required = False
        Me.txtDocumentNo.ShowErrorIcon = True
        Me.txtDocumentNo.Size = New System.Drawing.Size(114, 21)
        Me.txtDocumentNo.TabIndex = 1
        Me.txtDocumentNo.TabStop = False
        Me.txtDocumentNo.TextBox = ""
        Me.txtDocumentNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(242, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(93, 13)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Document No"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.Panel2)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(627, 435)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightGray
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtSearchName)
        Me.Panel2.Controls.Add(Me.btnSearch)
        Me.Panel2.Controls.Add(Me.dgSearch)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(3, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(621, 429)
        Me.Panel2.TabIndex = 1
        '
        'txtSearchName
        '
        Me.txtSearchName.BackColor = System.Drawing.Color.White
        Me.txtSearchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchName.Location = New System.Drawing.Point(1, 7)
        Me.txtSearchName.MaxLength = 50
        Me.txtSearchName.Name = "txtSearchName"
        Me.txtSearchName.Required = False
        Me.txtSearchName.ShowErrorIcon = True
        Me.txtSearchName.Size = New System.Drawing.Size(441, 21)
        Me.txtSearchName.TabIndex = 61
        Me.txtSearchName.TextBox = ""
        Me.txtSearchName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnSearch
        '
        Me.btnSearch.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearch.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSearch.Location = New System.Drawing.Point(488, 1)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(32, 27)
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
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Code, Me.DocumentDate, Me.DocumentNo, Me.FromCouponNo, Me.ToCouponNo})
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(1, 29)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(616, 399)
        Me.dgSearch.TabIndex = 1
        '
        'Code
        '
        Me.Code.HeaderText = "Code"
        Me.Code.Name = "Code"
        Me.Code.ReadOnly = True
        Me.Code.Visible = False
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
        'FromCouponNo
        '
        Me.FromCouponNo.HeaderText = "From"
        Me.FromCouponNo.Name = "FromCouponNo"
        Me.FromCouponNo.ReadOnly = True
        '
        'ToCouponNo
        '
        Me.ToCouponNo.HeaderText = "To"
        Me.ToCouponNo.Name = "ToCouponNo"
        Me.ToCouponNo.ReadOnly = True
        '
        'ChequeInternalCode
        '
        Me.ChequeInternalCode.HeaderText = "Code"
        Me.ChequeInternalCode.Name = "ChequeInternalCode"
        Me.ChequeInternalCode.ReadOnly = True
        Me.ChequeInternalCode.Visible = False
        '
        'FromChequeNo
        '
        Me.FromChequeNo.HeaderText = "Coupon No"
        Me.FromChequeNo.Name = "FromChequeNo"
        Me.FromChequeNo.ReadOnly = True
        Me.FromChequeNo.Width = 150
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
        'frmCoupons
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(635, 526)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.pnlFooter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmCoupons"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFooter.ResumeLayout(False)
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgCouponDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabSearch.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents pnlHeader As DividerPanel.DividerPanel
    Private WithEvents lblInstructions As System.Windows.Forms.Label
    Private WithEvents Label9 As System.Windows.Forms.Label
    Private WithEvents pnlFooter As DividerPanel.DividerPanel
    Private WithEvents btnExit As System.Windows.Forms.Button
    Private WithEvents btnCancel As System.Windows.Forms.Button
    Private WithEvents btnSave As System.Windows.Forms.Button
    Private WithEvents btnEdit As System.Windows.Forms.Button
    Private WithEvents btnAdd As System.Windows.Forms.Button
    Private WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtDocumentNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtSearchName As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents dtpDocumentDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents txtToCouponNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtFromCouponNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents txtCouponAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents dgCouponDetail As System.Windows.Forms.DataGridView
    Friend WithEvents Code As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FromCouponNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ToCouponNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ChequeInternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FromChequeNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Amount As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
