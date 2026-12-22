<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrintAddressLabel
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrintAddressLabel))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator
        Me.btnPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.btnProcess = New System.Windows.Forms.ToolStripButton
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btnGroupHelp = New System.Windows.Forms.Button
        Me.txtGroup = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnCityHelp = New System.Windows.Forms.Button
        Me.txtCity = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.cmbAccountType = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.chkSelectAll = New System.Windows.Forms.CheckBox
        Me.dgAddressDetail = New System.Windows.Forms.DataGridView
        Me.InvoiceDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.City = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.MobileNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Address1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Address2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PinCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.State = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Country = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmailId = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.WebSite = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.chkPrint = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.NumOfFreeBarCode = New System.Windows.Forms.NumericUpDown
        Me.Label2 = New System.Windows.Forms.Label
        Me.PictureBox8 = New System.Windows.Forms.PictureBox
        Me.rdo8StickerNova = New System.Windows.Forms.RadioButton
        Me.PictureBox7 = New System.Windows.Forms.PictureBox
        Me.rdo12StickerNova = New System.Windows.Forms.RadioButton
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.rdo24StikerNova = New System.Windows.Forms.RadioButton
        Me.rdo30StikersNova = New System.Windows.Forms.RadioButton
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchControl1 = New GUI.SearchControl
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpExit = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgAddressDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumOfFreeBarCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnCancel, Me.ToolStripSeparator5, Me.btnPrint, Me.ToolStripSeparator2, Me.btnProcess})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.HeaderToolBar.Size = New System.Drawing.Size(806, 44)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 17
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(36, 41)
        Me.btnCancel.Text = "E&xit"
        Me.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 44)
        '
        'btnPrint
        '
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(41, 41)
        Me.btnPrint.Text = "&View"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 44)
        '
        'btnProcess
        '
        Me.btnProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProcess.Image = CType(resources.GetObject("btnProcess.Image"), System.Drawing.Image)
        Me.btnProcess.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(56, 41)
        Me.btnProcess.Text = "&Search"
        Me.btnProcess.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnGroupHelp)
        Me.GroupBox1.Controls.Add(Me.txtGroup)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.btnCityHelp)
        Me.GroupBox1.Controls.Add(Me.txtCity)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.cmbAccountType)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Location = New System.Drawing.Point(1, 47)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(805, 54)
        Me.GroupBox1.TabIndex = 18
        Me.GroupBox1.TabStop = False
        '
        'btnGroupHelp
        '
        Me.btnGroupHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnGroupHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnGroupHelp.Location = New System.Drawing.Point(768, 19)
        Me.btnGroupHelp.Name = "btnGroupHelp"
        Me.btnGroupHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnGroupHelp.TabIndex = 17
        Me.btnGroupHelp.UseVisualStyleBackColor = True
        '
        'txtGroup
        '
        Me.txtGroup.BackColor = System.Drawing.SystemColors.Window
        Me.txtGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGroup.Location = New System.Drawing.Point(538, 20)
        Me.txtGroup.MaxLength = 100
        Me.txtGroup.Name = "txtGroup"
        Me.txtGroup.ReadOnly = True
        Me.txtGroup.Size = New System.Drawing.Size(229, 21)
        Me.txtGroup.TabIndex = 16
        Me.txtGroup.TabStop = False
        Me.txtGroup.Tag = "0"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(487, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 13)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "Group"
        '
        'btnCityHelp
        '
        Me.btnCityHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCityHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCityHelp.Location = New System.Drawing.Point(450, 19)
        Me.btnCityHelp.Name = "btnCityHelp"
        Me.btnCityHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnCityHelp.TabIndex = 14
        Me.btnCityHelp.UseVisualStyleBackColor = True
        '
        'txtCity
        '
        Me.txtCity.BackColor = System.Drawing.SystemColors.Window
        Me.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCity.Location = New System.Drawing.Point(220, 20)
        Me.txtCity.MaxLength = 100
        Me.txtCity.Name = "txtCity"
        Me.txtCity.ReadOnly = True
        Me.txtCity.Size = New System.Drawing.Size(229, 21)
        Me.txtCity.TabIndex = 13
        Me.txtCity.TabStop = False
        Me.txtCity.Tag = "0"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(182, 24)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(32, 13)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "City"
        '
        'cmbAccountType
        '
        Me.cmbAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAccountType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAccountType.FormattingEnabled = True
        Me.cmbAccountType.Items.AddRange(New Object() {"", "Customer", "Supplier", "Agent", "Cash", "Bank"})
        Me.cmbAccountType.Location = New System.Drawing.Point(58, 20)
        Me.cmbAccountType.Name = "cmbAccountType"
        Me.cmbAccountType.Size = New System.Drawing.Size(113, 21)
        Me.cmbAccountType.TabIndex = 7
        Me.cmbAccountType.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(13, 24)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(39, 13)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Type"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkSelectAll)
        Me.GroupBox2.Controls.Add(Me.dgAddressDetail)
        Me.GroupBox2.Controls.Add(Me.NumOfFreeBarCode)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(1, 104)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(804, 394)
        Me.GroupBox2.TabIndex = 19
        Me.GroupBox2.TabStop = False
        '
        'chkSelectAll
        '
        Me.chkSelectAll.AutoSize = True
        Me.chkSelectAll.Location = New System.Drawing.Point(672, 19)
        Me.chkSelectAll.Name = "chkSelectAll"
        Me.chkSelectAll.Size = New System.Drawing.Size(87, 17)
        Me.chkSelectAll.TabIndex = 34
        Me.chkSelectAll.Text = "Select All"
        Me.chkSelectAll.UseVisualStyleBackColor = True
        '
        'dgAddressDetail
        '
        Me.dgAddressDetail.AllowUserToAddRows = False
        Me.dgAddressDetail.AllowUserToDeleteRows = False
        Me.dgAddressDetail.AllowUserToResizeRows = False
        Me.dgAddressDetail.BackgroundColor = System.Drawing.Color.Gray
        Me.dgAddressDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgAddressDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgAddressDetail.ColumnHeadersHeight = 25
        Me.dgAddressDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.InvoiceDetailCode, Me.City, Me.MobileNo, Me.Address1, Me.Address2, Me.PinCode, Me.State, Me.Country, Me.EmailId, Me.WebSite, Me.chkPrint})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgAddressDetail.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgAddressDetail.EnableHeadersVisualStyles = False
        Me.dgAddressDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgAddressDetail.Location = New System.Drawing.Point(4, 45)
        Me.dgAddressDetail.MultiSelect = False
        Me.dgAddressDetail.Name = "dgAddressDetail"
        Me.dgAddressDetail.RowHeadersVisible = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White
        Me.dgAddressDetail.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgAddressDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgAddressDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgAddressDetail.Size = New System.Drawing.Size(796, 346)
        Me.dgAddressDetail.TabIndex = 33
        Me.dgAddressDetail.TabStop = False
        '
        'InvoiceDetailCode
        '
        Me.InvoiceDetailCode.HeaderText = "Name"
        Me.InvoiceDetailCode.Name = "InvoiceDetailCode"
        Me.InvoiceDetailCode.Width = 300
        '
        'City
        '
        Me.City.HeaderText = "City"
        Me.City.Name = "City"
        Me.City.ReadOnly = True
        Me.City.Width = 200
        '
        'MobileNo
        '
        Me.MobileNo.HeaderText = "MobileNo"
        Me.MobileNo.Name = "MobileNo"
        Me.MobileNo.ReadOnly = True
        Me.MobileNo.Width = 150
        '
        'Address1
        '
        Me.Address1.HeaderText = "Address1"
        Me.Address1.Name = "Address1"
        Me.Address1.Visible = False
        '
        'Address2
        '
        Me.Address2.HeaderText = "Address2"
        Me.Address2.Name = "Address2"
        Me.Address2.Visible = False
        '
        'PinCode
        '
        Me.PinCode.HeaderText = "PinCode"
        Me.PinCode.Name = "PinCode"
        Me.PinCode.Visible = False
        '
        'State
        '
        Me.State.HeaderText = "State"
        Me.State.Name = "State"
        Me.State.Visible = False
        '
        'Country
        '
        Me.Country.HeaderText = "Country"
        Me.Country.Name = "Country"
        Me.Country.Visible = False
        '
        'EmailId
        '
        Me.EmailId.HeaderText = "EmailId"
        Me.EmailId.Name = "EmailId"
        Me.EmailId.Visible = False
        '
        'WebSite
        '
        Me.WebSite.HeaderText = "WebSite"
        Me.WebSite.Name = "WebSite"
        Me.WebSite.Visible = False
        '
        'chkPrint
        '
        Me.chkPrint.HeaderText = ""
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Width = 40
        '
        'NumOfFreeBarCode
        '
        Me.NumOfFreeBarCode.ForeColor = System.Drawing.Color.Red
        Me.NumOfFreeBarCode.Location = New System.Drawing.Point(157, 17)
        Me.NumOfFreeBarCode.Name = "NumOfFreeBarCode"
        Me.NumOfFreeBarCode.Size = New System.Drawing.Size(42, 21)
        Me.NumOfFreeBarCode.TabIndex = 19
        Me.NumOfFreeBarCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(13, 21)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(139, 13)
        Me.Label2.TabIndex = 18
        Me.Label2.Text = "No Of Blank Stickers"
        '
        'PictureBox8
        '
        Me.PictureBox8.BackgroundImage = Global.GUI.My.Resources.Resources.BarCode2_4
        Me.PictureBox8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox8.Location = New System.Drawing.Point(556, 528)
        Me.PictureBox8.Name = "PictureBox8"
        Me.PictureBox8.Size = New System.Drawing.Size(90, 61)
        Me.PictureBox8.TabIndex = 46
        Me.PictureBox8.TabStop = False
        '
        'rdo8StickerNova
        '
        Me.rdo8StickerNova.AutoSize = True
        Me.rdo8StickerNova.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdo8StickerNova.Location = New System.Drawing.Point(560, 507)
        Me.rdo8StickerNova.Name = "rdo8StickerNova"
        Me.rdo8StickerNova.Size = New System.Drawing.Size(82, 17)
        Me.rdo8StickerNova.TabIndex = 45
        Me.rdo8StickerNova.Text = "2 * 4 = 8"
        Me.rdo8StickerNova.UseVisualStyleBackColor = True
        '
        'PictureBox7
        '
        Me.PictureBox7.BackgroundImage = Global.GUI.My.Resources.Resources.BarCode2_6
        Me.PictureBox7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox7.Location = New System.Drawing.Point(424, 528)
        Me.PictureBox7.Name = "PictureBox7"
        Me.PictureBox7.Size = New System.Drawing.Size(90, 61)
        Me.PictureBox7.TabIndex = 44
        Me.PictureBox7.TabStop = False
        '
        'rdo12StickerNova
        '
        Me.rdo12StickerNova.AutoSize = True
        Me.rdo12StickerNova.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdo12StickerNova.Location = New System.Drawing.Point(424, 507)
        Me.rdo12StickerNova.Name = "rdo12StickerNova"
        Me.rdo12StickerNova.Size = New System.Drawing.Size(90, 17)
        Me.rdo12StickerNova.TabIndex = 43
        Me.rdo12StickerNova.Text = "2 * 6 = 12"
        Me.rdo12StickerNova.UseVisualStyleBackColor = True
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.GUI.My.Resources.Resources.Barcode5_6
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox2.Location = New System.Drawing.Point(160, 528)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(90, 61)
        Me.PictureBox2.TabIndex = 42
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.GUI.My.Resources.Resources.Barcode3_8
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(292, 528)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(90, 61)
        Me.PictureBox1.TabIndex = 41
        Me.PictureBox1.TabStop = False
        '
        'rdo24StikerNova
        '
        Me.rdo24StikerNova.AutoSize = True
        Me.rdo24StikerNova.Checked = True
        Me.rdo24StikerNova.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdo24StikerNova.Location = New System.Drawing.Point(292, 507)
        Me.rdo24StikerNova.Name = "rdo24StikerNova"
        Me.rdo24StikerNova.Size = New System.Drawing.Size(90, 17)
        Me.rdo24StikerNova.TabIndex = 40
        Me.rdo24StikerNova.TabStop = True
        Me.rdo24StikerNova.Text = "3 * 8 = 24"
        Me.rdo24StikerNova.UseVisualStyleBackColor = True
        '
        'rdo30StikersNova
        '
        Me.rdo30StikersNova.AutoSize = True
        Me.rdo30StikersNova.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdo30StikersNova.Location = New System.Drawing.Point(160, 507)
        Me.rdo30StikersNova.Name = "rdo30StikersNova"
        Me.rdo30StikersNova.Size = New System.Drawing.Size(90, 17)
        Me.rdo30StikersNova.TabIndex = 39
        Me.rdo30StikersNova.Text = "5 * 6 = 30"
        Me.rdo30StikersNova.UseVisualStyleBackColor = True
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl1)
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpExit)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(2, 111)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(803, 480)
        Me.pnlHelpGrid.TabIndex = 59
        Me.pnlHelpGrid.Visible = False
        '
        'SearchControl1
        '
        Me.SearchControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl1.dtTable = Nothing
        Me.SearchControl1.HelpField = Nothing
        Me.SearchControl1.LoadData = False
        Me.SearchControl1.LoadDataTableData = False
        Me.SearchControl1.Location = New System.Drawing.Point(1, 42)
        Me.SearchControl1.Name = "SearchControl1"
        Me.SearchControl1.Size = New System.Drawing.Size(798, 435)
        Me.SearchControl1.TabIndex = 0
        Me.SearchControl1.TableName = Nothing
        Me.SearchControl1.TableQuery = Nothing
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(711, 9)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(32, 23)
        Me.btnRefreshHelp.TabIndex = 37
        Me.btnRefreshHelp.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefreshHelp.UseVisualStyleBackColor = True
        '
        'btnHelpExit
        '
        Me.btnHelpExit.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpExit.Location = New System.Drawing.Point(743, 9)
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
        'frmPrintAddressLabel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(806, 592)
        Me.Controls.Add(Me.PictureBox8)
        Me.Controls.Add(Me.rdo8StickerNova)
        Me.Controls.Add(Me.PictureBox7)
        Me.Controls.Add(Me.rdo12StickerNova)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.rdo24StikerNova)
        Me.Controls.Add(Me.rdo30StikersNova)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmPrintAddressLabel"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Print Address Labels"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.dgAddressDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumOfFreeBarCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnProcess As System.Windows.Forms.ToolStripButton
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbAccountType As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btnGroupHelp As System.Windows.Forms.Button
    Friend WithEvents txtGroup As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnCityHelp As System.Windows.Forms.Button
    Friend WithEvents txtCity As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents NumOfFreeBarCode As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents dgAddressDetail As System.Windows.Forms.DataGridView
    Friend WithEvents InvoiceDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents City As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MobileNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Address1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Address2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PinCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents State As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Country As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmailId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents WebSite As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkPrint As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents chkSelectAll As System.Windows.Forms.CheckBox
    Friend WithEvents PictureBox8 As System.Windows.Forms.PictureBox
    Friend WithEvents rdo8StickerNova As System.Windows.Forms.RadioButton
    Friend WithEvents PictureBox7 As System.Windows.Forms.PictureBox
    Friend WithEvents rdo12StickerNova As System.Windows.Forms.RadioButton
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents rdo24StikerNova As System.Windows.Forms.RadioButton
    Friend WithEvents rdo30StikersNova As System.Windows.Forms.RadioButton
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchControl1 As GUI.SearchControl
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpExit As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
End Class
