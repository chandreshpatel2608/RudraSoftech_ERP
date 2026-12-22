<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCustomizedSMS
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomizedSMS))
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator
        Me.btnSend = New System.Windows.Forms.ToolStripButton
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.tabCustomziedSMS = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.chkOnlyDND = New System.Windows.Forms.CheckBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.NumTo = New System.Windows.Forms.NumericUpDown
        Me.NumFrom = New System.Windows.Forms.NumericUpDown
        Me.txtCustomerGroup = New platinumTextbox.platinumTextBox
        Me.btnGruoupHelp = New System.Windows.Forms.Button
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtSearchCity = New System.Windows.Forms.TextBox
        Me.txtSearchMobileNo = New System.Windows.Forms.TextBox
        Me.txtSearchName = New System.Windows.Forms.TextBox
        Me.chkCheckAll = New System.Windows.Forms.CheckBox
        Me.dgAccountList = New System.Windows.Forms.DataGridView
        Me.SrNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SecreateCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PrintQty = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CustomerGroupCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.chkPrint = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.btnSetAsDefault = New System.Windows.Forms.Button
        Me.lblCharacter = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtSMSMessage = New System.Windows.Forms.TextBox
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.tabCustomziedSMS.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.NumTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgAccountList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnCancel, Me.ToolStripSeparator5, Me.btnSend})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.HeaderToolBar.Size = New System.Drawing.Size(645, 43)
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
        Me.btnCancel.Size = New System.Drawing.Size(36, 40)
        Me.btnCancel.Text = "E&xit"
        Me.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 43)
        '
        'btnSend
        '
        Me.btnSend.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSend.Image = Global.GUI.My.Resources.Resources.Upload
        Me.btnSend.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSend.Name = "btnSend"
        Me.btnSend.Size = New System.Drawing.Size(43, 40)
        Me.btnSend.Text = "&Send"
        Me.btnSend.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.tabCustomziedSMS)
        Me.TabControl1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(0, 45)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(645, 464)
        Me.TabControl1.TabIndex = 18
        '
        'tabCustomziedSMS
        '
        Me.tabCustomziedSMS.Controls.Add(Me.Panel1)
        Me.tabCustomziedSMS.Location = New System.Drawing.Point(4, 22)
        Me.tabCustomziedSMS.Name = "tabCustomziedSMS"
        Me.tabCustomziedSMS.Padding = New System.Windows.Forms.Padding(3)
        Me.tabCustomziedSMS.Size = New System.Drawing.Size(637, 438)
        Me.tabCustomziedSMS.TabIndex = 0
        Me.tabCustomziedSMS.Text = "Custome SMS"
        Me.tabCustomziedSMS.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.pnlHelpGrid)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(631, 432)
        Me.Panel1.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.chkOnlyDND)
        Me.Panel3.Controls.Add(Me.Label2)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Controls.Add(Me.NumTo)
        Me.Panel3.Controls.Add(Me.NumFrom)
        Me.Panel3.Controls.Add(Me.txtCustomerGroup)
        Me.Panel3.Controls.Add(Me.btnGruoupHelp)
        Me.Panel3.Controls.Add(Me.Label13)
        Me.Panel3.Controls.Add(Me.txtSearchCity)
        Me.Panel3.Controls.Add(Me.txtSearchMobileNo)
        Me.Panel3.Controls.Add(Me.txtSearchName)
        Me.Panel3.Controls.Add(Me.chkCheckAll)
        Me.Panel3.Controls.Add(Me.dgAccountList)
        Me.Panel3.Location = New System.Drawing.Point(1, 68)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(626, 361)
        Me.Panel3.TabIndex = 1
        '
        'chkOnlyDND
        '
        Me.chkOnlyDND.AutoSize = True
        Me.chkOnlyDND.Location = New System.Drawing.Point(337, 6)
        Me.chkOnlyDND.Name = "chkOnlyDND"
        Me.chkOnlyDND.Size = New System.Drawing.Size(86, 17)
        Me.chkOnlyDND.TabIndex = 52
        Me.chkOnlyDND.Text = "Only DND"
        Me.chkOnlyDND.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(524, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(23, 13)
        Me.Label2.TabIndex = 51
        Me.Label2.Text = "To"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(425, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 13)
        Me.Label1.TabIndex = 50
        Me.Label1.Text = "From"
        '
        'NumTo
        '
        Me.NumTo.ForeColor = System.Drawing.Color.Blue
        Me.NumTo.Location = New System.Drawing.Point(553, 3)
        Me.NumTo.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.NumTo.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumTo.Name = "NumTo"
        Me.NumTo.Size = New System.Drawing.Size(68, 21)
        Me.NumTo.TabIndex = 49
        Me.NumTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NumTo.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'NumFrom
        '
        Me.NumFrom.ForeColor = System.Drawing.Color.Blue
        Me.NumFrom.Location = New System.Drawing.Point(472, 3)
        Me.NumFrom.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.NumFrom.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumFrom.Name = "NumFrom"
        Me.NumFrom.Size = New System.Drawing.Size(46, 21)
        Me.NumFrom.TabIndex = 48
        Me.NumFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NumFrom.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'txtCustomerGroup
        '
        Me.txtCustomerGroup.BackColor = System.Drawing.Color.White
        Me.txtCustomerGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomerGroup.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustomerGroup.Location = New System.Drawing.Point(55, 4)
        Me.txtCustomerGroup.MaxLength = 50
        Me.txtCustomerGroup.Name = "txtCustomerGroup"
        Me.txtCustomerGroup.Required = False
        Me.txtCustomerGroup.ShowErrorIcon = True
        Me.txtCustomerGroup.Size = New System.Drawing.Size(245, 21)
        Me.txtCustomerGroup.TabIndex = 46
        Me.txtCustomerGroup.TabStop = False
        Me.txtCustomerGroup.TextBox = ""
        Me.txtCustomerGroup.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnGruoupHelp
        '
        Me.btnGruoupHelp.AutoSize = True
        Me.btnGruoupHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnGruoupHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnGruoupHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGruoupHelp.Location = New System.Drawing.Point(301, 2)
        Me.btnGruoupHelp.Name = "btnGruoupHelp"
        Me.btnGruoupHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnGruoupHelp.TabIndex = 47
        Me.btnGruoupHelp.UseVisualStyleBackColor = True
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(5, 8)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(46, 13)
        Me.Label13.TabIndex = 45
        Me.Label13.Text = "Group"
        '
        'txtSearchCity
        '
        Me.txtSearchCity.BackColor = System.Drawing.Color.White
        Me.txtSearchCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCity.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCity.Location = New System.Drawing.Point(422, 28)
        Me.txtSearchCity.MaxLength = 50
        Me.txtSearchCity.Name = "txtSearchCity"
        Me.txtSearchCity.Size = New System.Drawing.Size(123, 22)
        Me.txtSearchCity.TabIndex = 44
        Me.txtSearchCity.Tag = "0"
        '
        'txtSearchMobileNo
        '
        Me.txtSearchMobileNo.BackColor = System.Drawing.Color.White
        Me.txtSearchMobileNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchMobileNo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchMobileNo.Location = New System.Drawing.Point(301, 28)
        Me.txtSearchMobileNo.MaxLength = 50
        Me.txtSearchMobileNo.Name = "txtSearchMobileNo"
        Me.txtSearchMobileNo.Size = New System.Drawing.Size(119, 22)
        Me.txtSearchMobileNo.TabIndex = 43
        Me.txtSearchMobileNo.Tag = "0"
        '
        'txtSearchName
        '
        Me.txtSearchName.BackColor = System.Drawing.Color.White
        Me.txtSearchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchName.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchName.Location = New System.Drawing.Point(55, 28)
        Me.txtSearchName.MaxLength = 50
        Me.txtSearchName.Name = "txtSearchName"
        Me.txtSearchName.Size = New System.Drawing.Size(245, 22)
        Me.txtSearchName.TabIndex = 42
        Me.txtSearchName.Tag = "0"
        '
        'chkCheckAll
        '
        Me.chkCheckAll.AutoSize = True
        Me.chkCheckAll.Location = New System.Drawing.Point(565, 30)
        Me.chkCheckAll.Name = "chkCheckAll"
        Me.chkCheckAll.Size = New System.Drawing.Size(43, 17)
        Me.chkCheckAll.TabIndex = 41
        Me.chkCheckAll.Text = "All"
        Me.chkCheckAll.UseVisualStyleBackColor = True
        '
        'dgAccountList
        '
        Me.dgAccountList.AllowUserToAddRows = False
        Me.dgAccountList.AllowUserToDeleteRows = False
        Me.dgAccountList.AllowUserToResizeRows = False
        Me.dgAccountList.BackgroundColor = System.Drawing.Color.Gray
        Me.dgAccountList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgAccountList.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgAccountList.ColumnHeadersHeight = 25
        Me.dgAccountList.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SrNo, Me.SupplierName, Me.SecreateCode, Me.PrintQty, Me.CustomerGroupCode, Me.chkPrint})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgAccountList.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgAccountList.EnableHeadersVisualStyles = False
        Me.dgAccountList.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgAccountList.Location = New System.Drawing.Point(2, 54)
        Me.dgAccountList.MultiSelect = False
        Me.dgAccountList.Name = "dgAccountList"
        Me.dgAccountList.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White
        Me.dgAccountList.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgAccountList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgAccountList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgAccountList.Size = New System.Drawing.Size(621, 304)
        Me.dgAccountList.TabIndex = 33
        Me.dgAccountList.TabStop = False
        '
        'SrNo
        '
        Me.SrNo.HeaderText = "No"
        Me.SrNo.Name = "SrNo"
        Me.SrNo.ReadOnly = True
        Me.SrNo.Width = 50
        '
        'SupplierName
        '
        Me.SupplierName.HeaderText = "Name"
        Me.SupplierName.Name = "SupplierName"
        Me.SupplierName.Width = 250
        '
        'SecreateCode
        '
        Me.SecreateCode.HeaderText = "Mobile No"
        Me.SecreateCode.Name = "SecreateCode"
        Me.SecreateCode.Width = 120
        '
        'PrintQty
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.PrintQty.DefaultCellStyle = DataGridViewCellStyle2
        Me.PrintQty.HeaderText = "City"
        Me.PrintQty.Name = "PrintQty"
        Me.PrintQty.Width = 120
        '
        'CustomerGroupCode
        '
        Me.CustomerGroupCode.HeaderText = "CustomerGroupCode"
        Me.CustomerGroupCode.Name = "CustomerGroupCode"
        Me.CustomerGroupCode.Visible = False
        '
        'chkPrint
        '
        Me.chkPrint.HeaderText = ""
        Me.chkPrint.Name = "chkPrint"
        Me.chkPrint.Width = 40
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.btnSetAsDefault)
        Me.Panel2.Controls.Add(Me.lblCharacter)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.txtSMSMessage)
        Me.Panel2.Location = New System.Drawing.Point(1, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(626, 63)
        Me.Panel2.TabIndex = 0
        '
        'btnSetAsDefault
        '
        Me.btnSetAsDefault.AutoSize = True
        Me.btnSetAsDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSetAsDefault.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSetAsDefault.Location = New System.Drawing.Point(511, 3)
        Me.btnSetAsDefault.Name = "btnSetAsDefault"
        Me.btnSetAsDefault.Size = New System.Drawing.Size(109, 24)
        Me.btnSetAsDefault.TabIndex = 52
        Me.btnSetAsDefault.Text = "Set As Default"
        Me.btnSetAsDefault.UseVisualStyleBackColor = True
        '
        'lblCharacter
        '
        Me.lblCharacter.AutoSize = True
        Me.lblCharacter.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCharacter.ForeColor = System.Drawing.Color.Red
        Me.lblCharacter.Location = New System.Drawing.Point(522, 45)
        Me.lblCharacter.Name = "lblCharacter"
        Me.lblCharacter.Size = New System.Drawing.Size(30, 13)
        Me.lblCharacter.TabIndex = 51
        Me.lblCharacter.Text = "asd"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(8, 8)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(33, 13)
        Me.Label3.TabIndex = 44
        Me.Label3.Text = "SMS"
        '
        'txtSMSMessage
        '
        Me.txtSMSMessage.BackColor = System.Drawing.Color.White
        Me.txtSMSMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSMSMessage.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.txtSMSMessage.Location = New System.Drawing.Point(55, 3)
        Me.txtSMSMessage.MaxLength = 500
        Me.txtSMSMessage.Multiline = True
        Me.txtSMSMessage.Name = "txtSMSMessage"
        Me.txtSMSMessage.Size = New System.Drawing.Size(451, 55)
        Me.txtSMSMessage.TabIndex = 43
        Me.txtSMSMessage.Tag = "0"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightSteelBlue
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(1, 68)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(626, 362)
        Me.pnlHelpGrid.TabIndex = 42
        Me.pnlHelpGrid.Visible = False
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(589, 4)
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
        Me.lblHelpName.Location = New System.Drawing.Point(10, 9)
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
        Me.SearchControl.Location = New System.Drawing.Point(1, 32)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(621, 326)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'frmCustomizedSMS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(645, 509)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmCustomizedSMS"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Customized SMS"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.tabCustomziedSMS.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.NumTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgAccountList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnSend As System.Windows.Forms.ToolStripButton
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents tabCustomziedSMS As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents dgAccountList As System.Windows.Forms.DataGridView
    Friend WithEvents chkCheckAll As System.Windows.Forms.CheckBox
    Friend WithEvents txtSearchCity As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchMobileNo As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchName As System.Windows.Forms.TextBox
    Friend WithEvents txtSMSMessage As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtCustomerGroup As platinumTextbox.platinumTextBox
    Friend WithEvents btnGruoupHelp As System.Windows.Forms.Button
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents NumTo As System.Windows.Forms.NumericUpDown
    Friend WithEvents NumFrom As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblCharacter As System.Windows.Forms.Label
    Friend WithEvents SrNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SecreateCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PrintQty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerGroupCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkPrint As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents chkOnlyDND As System.Windows.Forms.CheckBox
    Friend WithEvents btnSetAsDefault As System.Windows.Forms.Button
End Class
