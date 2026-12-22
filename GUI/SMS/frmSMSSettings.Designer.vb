<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSMSSettings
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSMSSettings))
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabDefaultSMS = New System.Windows.Forms.TabPage
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.rdoInternet = New System.Windows.Forms.RadioButton
        Me.rdoBySIM = New System.Windows.Forms.RadioButton
        Me.grpSMSByInternet = New System.Windows.Forms.GroupBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Label37 = New System.Windows.Forms.Label
        Me.btnCheckInternetBalance = New System.Windows.Forms.Button
        Me.txtInternetSMSBalance = New System.Windows.Forms.TextBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label38 = New System.Windows.Forms.Label
        Me.txtTestMessage = New System.Windows.Forms.TextBox
        Me.Label36 = New System.Windows.Forms.Label
        Me.btnInternetSMSCheck = New System.Windows.Forms.Button
        Me.txtInternetSMSCheck = New System.Windows.Forms.TextBox
        Me.txtSMSSenderID = New platinumTextbox.platinumTextBox
        Me.txtSMSPassword = New platinumTextbox.platinumTextBox
        Me.txtSMSUserId = New platinumTextbox.platinumTextBox
        Me.txtSMSURL = New platinumTextbox.platinumTextBox
        Me.Label35 = New System.Windows.Forms.Label
        Me.Label34 = New System.Windows.Forms.Label
        Me.Label33 = New System.Windows.Forms.Label
        Me.Label32 = New System.Windows.Forms.Label
        Me.grpSMSBySIM = New System.Windows.Forms.GroupBox
        Me.grpCheckSMSPort = New System.Windows.Forms.GroupBox
        Me.Label30 = New System.Windows.Forms.Label
        Me.Label29 = New System.Windows.Forms.Label
        Me.cmbPort = New System.Windows.Forms.ComboBox
        Me.btnSMSCheck = New System.Windows.Forms.Button
        Me.txtMobileNo = New System.Windows.Forms.TextBox
        Me.txtPortName = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.tabSettings = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.txtItemDeliverySMS = New System.Windows.Forms.TextBox
        Me.Label39 = New System.Windows.Forms.Label
        Me.txtBirthDaySMS = New System.Windows.Forms.TextBox
        Me.Label31 = New System.Windows.Forms.Label
        Me.Label27 = New System.Windows.Forms.Label
        Me.Label28 = New System.Windows.Forms.Label
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label26 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label24 = New System.Windows.Forms.Label
        Me.txtWholeSalesBill = New System.Windows.Forms.TextBox
        Me.chkWholeSalesSMSEnable = New System.Windows.Forms.CheckBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.txtDeliveryDateSMS = New System.Windows.Forms.TextBox
        Me.Label19 = New System.Windows.Forms.Label
        Me.txtTrialDateSMS = New System.Windows.Forms.TextBox
        Me.Label18 = New System.Windows.Forms.Label
        Me.txtCustomizedSMS = New System.Windows.Forms.TextBox
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtOutStandingSms = New System.Windows.Forms.TextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtSalesBillOwnerSMS = New System.Windows.Forms.TextBox
        Me.txtSalesBill = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.chkSalesBillOwnerSMS = New System.Windows.Forms.CheckBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.chkSalesBillSMSEnable = New System.Windows.Forms.CheckBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabDefaultSMS.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.grpSMSByInternet.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.grpSMSBySIM.SuspendLayout()
        Me.grpCheckSMSPort.SuspendLayout()
        Me.tabSettings.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.btnSaveSeparator, Me.btnExit})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(923, 41)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 17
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
        Me.btnSave.Size = New System.Drawing.Size(55, 50)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnSaveSeparator
        '
        Me.btnSaveSeparator.Name = "btnSaveSeparator"
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 41)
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
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabDefaultSMS)
        Me.TabControlMain.Controls.Add(Me.tabSettings)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(1, 43)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(921, 456)
        Me.TabControlMain.TabIndex = 18
        '
        'tabDefaultSMS
        '
        Me.tabDefaultSMS.Controls.Add(Me.Panel2)
        Me.tabDefaultSMS.Location = New System.Drawing.Point(4, 22)
        Me.tabDefaultSMS.Name = "tabDefaultSMS"
        Me.tabDefaultSMS.Size = New System.Drawing.Size(913, 430)
        Me.tabDefaultSMS.TabIndex = 1
        Me.tabDefaultSMS.Text = "SMS Settings"
        Me.tabDefaultSMS.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightGray
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.GroupBox3)
        Me.Panel2.Controls.Add(Me.grpSMSByInternet)
        Me.Panel2.Controls.Add(Me.grpSMSBySIM)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(913, 430)
        Me.Panel2.TabIndex = 1
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.rdoInternet)
        Me.GroupBox3.Controls.Add(Me.rdoBySIM)
        Me.GroupBox3.Location = New System.Drawing.Point(6, -4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(899, 51)
        Me.GroupBox3.TabIndex = 101
        Me.GroupBox3.TabStop = False
        '
        'rdoInternet
        '
        Me.rdoInternet.AutoSize = True
        Me.rdoInternet.Location = New System.Drawing.Point(451, 22)
        Me.rdoInternet.Name = "rdoInternet"
        Me.rdoInternet.Size = New System.Drawing.Size(129, 17)
        Me.rdoInternet.TabIndex = 1
        Me.rdoInternet.Text = "SMS By Internet"
        Me.rdoInternet.UseVisualStyleBackColor = True
        '
        'rdoBySIM
        '
        Me.rdoBySIM.AutoSize = True
        Me.rdoBySIM.Checked = True
        Me.rdoBySIM.Location = New System.Drawing.Point(346, 22)
        Me.rdoBySIM.Name = "rdoBySIM"
        Me.rdoBySIM.Size = New System.Drawing.Size(99, 17)
        Me.rdoBySIM.TabIndex = 0
        Me.rdoBySIM.TabStop = True
        Me.rdoBySIM.Text = "SMS By SIM"
        Me.rdoBySIM.UseVisualStyleBackColor = True
        '
        'grpSMSByInternet
        '
        Me.grpSMSByInternet.Controls.Add(Me.GroupBox2)
        Me.grpSMSByInternet.Controls.Add(Me.GroupBox1)
        Me.grpSMSByInternet.Controls.Add(Me.txtSMSSenderID)
        Me.grpSMSByInternet.Controls.Add(Me.txtSMSPassword)
        Me.grpSMSByInternet.Controls.Add(Me.txtSMSUserId)
        Me.grpSMSByInternet.Controls.Add(Me.txtSMSURL)
        Me.grpSMSByInternet.Controls.Add(Me.Label35)
        Me.grpSMSByInternet.Controls.Add(Me.Label34)
        Me.grpSMSByInternet.Controls.Add(Me.Label33)
        Me.grpSMSByInternet.Controls.Add(Me.Label32)
        Me.grpSMSByInternet.Location = New System.Drawing.Point(327, 54)
        Me.grpSMSByInternet.Name = "grpSMSByInternet"
        Me.grpSMSByInternet.Size = New System.Drawing.Size(582, 368)
        Me.grpSMSByInternet.TabIndex = 100
        Me.grpSMSByInternet.TabStop = False
        Me.grpSMSByInternet.Text = "SMS By Internet"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label37)
        Me.GroupBox2.Controls.Add(Me.btnCheckInternetBalance)
        Me.GroupBox2.Controls.Add(Me.txtInternetSMSBalance)
        Me.GroupBox2.Location = New System.Drawing.Point(301, 176)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(272, 159)
        Me.GroupBox2.TabIndex = 102
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "View Balance"
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.Location = New System.Drawing.Point(13, 32)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(123, 13)
        Me.Label37.TabIndex = 86
        Me.Label37.Text = "Available Balance"
        '
        'btnCheckInternetBalance
        '
        Me.btnCheckInternetBalance.Location = New System.Drawing.Point(77, 76)
        Me.btnCheckInternetBalance.Name = "btnCheckInternetBalance"
        Me.btnCheckInternetBalance.Size = New System.Drawing.Size(118, 27)
        Me.btnCheckInternetBalance.TabIndex = 2
        Me.btnCheckInternetBalance.Text = "Check Balance"
        Me.btnCheckInternetBalance.UseVisualStyleBackColor = True
        '
        'txtInternetSMSBalance
        '
        Me.txtInternetSMSBalance.Location = New System.Drawing.Point(16, 53)
        Me.txtInternetSMSBalance.Name = "txtInternetSMSBalance"
        Me.txtInternetSMSBalance.ReadOnly = True
        Me.txtInternetSMSBalance.Size = New System.Drawing.Size(242, 21)
        Me.txtInternetSMSBalance.TabIndex = 1
        Me.txtInternetSMSBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label38)
        Me.GroupBox1.Controls.Add(Me.txtTestMessage)
        Me.GroupBox1.Controls.Add(Me.Label36)
        Me.GroupBox1.Controls.Add(Me.btnInternetSMSCheck)
        Me.GroupBox1.Controls.Add(Me.txtInternetSMSCheck)
        Me.GroupBox1.Location = New System.Drawing.Point(20, 177)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(272, 158)
        Me.GroupBox1.TabIndex = 101
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Check SMS"
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.Location = New System.Drawing.Point(21, 52)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(63, 13)
        Me.Label38.TabIndex = 88
        Me.Label38.Text = "Message"
        '
        'txtTestMessage
        '
        Me.txtTestMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTestMessage.Location = New System.Drawing.Point(97, 49)
        Me.txtTestMessage.MaxLength = 160
        Me.txtTestMessage.Multiline = True
        Me.txtTestMessage.Name = "txtTestMessage"
        Me.txtTestMessage.Size = New System.Drawing.Size(156, 70)
        Me.txtTestMessage.TabIndex = 87
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.Location = New System.Drawing.Point(21, 26)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(70, 13)
        Me.Label36.TabIndex = 86
        Me.Label36.Text = "Mobile No"
        '
        'btnInternetSMSCheck
        '
        Me.btnInternetSMSCheck.Location = New System.Drawing.Point(97, 125)
        Me.btnInternetSMSCheck.Name = "btnInternetSMSCheck"
        Me.btnInternetSMSCheck.Size = New System.Drawing.Size(115, 27)
        Me.btnInternetSMSCheck.TabIndex = 2
        Me.btnInternetSMSCheck.Text = "Check SMS"
        Me.btnInternetSMSCheck.UseVisualStyleBackColor = True
        '
        'txtInternetSMSCheck
        '
        Me.txtInternetSMSCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtInternetSMSCheck.Location = New System.Drawing.Point(97, 22)
        Me.txtInternetSMSCheck.Name = "txtInternetSMSCheck"
        Me.txtInternetSMSCheck.Size = New System.Drawing.Size(156, 21)
        Me.txtInternetSMSCheck.TabIndex = 1
        '
        'txtSMSSenderID
        '
        Me.txtSMSSenderID.BackColor = System.Drawing.Color.White
        Me.txtSMSSenderID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSMSSenderID.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSMSSenderID.Location = New System.Drawing.Point(89, 135)
        Me.txtSMSSenderID.MaxLength = 50
        Me.txtSMSSenderID.Name = "txtSMSSenderID"
        Me.txtSMSSenderID.Required = False
        Me.txtSMSSenderID.ShowErrorIcon = True
        Me.txtSMSSenderID.Size = New System.Drawing.Size(99, 21)
        Me.txtSMSSenderID.TabIndex = 84
        Me.txtSMSSenderID.TextBox = ""
        Me.txtSMSSenderID.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSMSPassword
        '
        Me.txtSMSPassword.BackColor = System.Drawing.Color.White
        Me.txtSMSPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSMSPassword.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSMSPassword.Location = New System.Drawing.Point(89, 102)
        Me.txtSMSPassword.MaxLength = 50
        Me.txtSMSPassword.Name = "txtSMSPassword"
        Me.txtSMSPassword.Required = False
        Me.txtSMSPassword.ShowErrorIcon = True
        Me.txtSMSPassword.Size = New System.Drawing.Size(99, 21)
        Me.txtSMSPassword.TabIndex = 83
        Me.txtSMSPassword.TextBox = ""
        Me.txtSMSPassword.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSMSUserId
        '
        Me.txtSMSUserId.BackColor = System.Drawing.Color.White
        Me.txtSMSUserId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSMSUserId.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSMSUserId.Location = New System.Drawing.Point(89, 69)
        Me.txtSMSUserId.MaxLength = 50
        Me.txtSMSUserId.Name = "txtSMSUserId"
        Me.txtSMSUserId.Required = False
        Me.txtSMSUserId.ShowErrorIcon = True
        Me.txtSMSUserId.Size = New System.Drawing.Size(99, 21)
        Me.txtSMSUserId.TabIndex = 82
        Me.txtSMSUserId.TextBox = ""
        Me.txtSMSUserId.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSMSURL
        '
        Me.txtSMSURL.BackColor = System.Drawing.Color.White
        Me.txtSMSURL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSMSURL.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSMSURL.Location = New System.Drawing.Point(89, 36)
        Me.txtSMSURL.MaxLength = 1000
        Me.txtSMSURL.Name = "txtSMSURL"
        Me.txtSMSURL.Required = False
        Me.txtSMSURL.ShowErrorIcon = True
        Me.txtSMSURL.Size = New System.Drawing.Size(487, 21)
        Me.txtSMSURL.TabIndex = 81
        Me.txtSMSURL.TextBox = ""
        Me.txtSMSURL.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.Location = New System.Drawing.Point(14, 139)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(72, 13)
        Me.Label35.TabIndex = 80
        Me.Label35.Text = "Sender ID"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.Location = New System.Drawing.Point(14, 106)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(69, 13)
        Me.Label34.TabIndex = 79
        Me.Label34.Text = "Password"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.Location = New System.Drawing.Point(14, 73)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(55, 13)
        Me.Label33.TabIndex = 78
        Me.Label33.Text = "User Id"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.Location = New System.Drawing.Point(14, 40)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(31, 13)
        Me.Label32.TabIndex = 77
        Me.Label32.Text = "URL"
        Me.Label32.Visible = False
        '
        'grpSMSBySIM
        '
        Me.grpSMSBySIM.Controls.Add(Me.grpCheckSMSPort)
        Me.grpSMSBySIM.Controls.Add(Me.txtPortName)
        Me.grpSMSBySIM.Controls.Add(Me.Label13)
        Me.grpSMSBySIM.Location = New System.Drawing.Point(3, 54)
        Me.grpSMSBySIM.Name = "grpSMSBySIM"
        Me.grpSMSBySIM.Size = New System.Drawing.Size(318, 369)
        Me.grpSMSBySIM.TabIndex = 99
        Me.grpSMSBySIM.TabStop = False
        Me.grpSMSBySIM.Text = "SMS By SIM"
        '
        'grpCheckSMSPort
        '
        Me.grpCheckSMSPort.Controls.Add(Me.Label30)
        Me.grpCheckSMSPort.Controls.Add(Me.Label29)
        Me.grpCheckSMSPort.Controls.Add(Me.cmbPort)
        Me.grpCheckSMSPort.Controls.Add(Me.btnSMSCheck)
        Me.grpCheckSMSPort.Controls.Add(Me.txtMobileNo)
        Me.grpCheckSMSPort.Location = New System.Drawing.Point(19, 116)
        Me.grpCheckSMSPort.Name = "grpCheckSMSPort"
        Me.grpCheckSMSPort.Size = New System.Drawing.Size(272, 111)
        Me.grpCheckSMSPort.TabIndex = 100
        Me.grpCheckSMSPort.TabStop = False
        Me.grpCheckSMSPort.Text = "Check SMS Port"
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.Location = New System.Drawing.Point(21, 53)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(70, 13)
        Me.Label30.TabIndex = 86
        Me.Label30.Text = "Mobile No"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.Location = New System.Drawing.Point(21, 29)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(34, 13)
        Me.Label29.TabIndex = 85
        Me.Label29.Text = "Port"
        '
        'cmbPort
        '
        Me.cmbPort.FormattingEnabled = True
        Me.cmbPort.Location = New System.Drawing.Point(97, 25)
        Me.cmbPort.Name = "cmbPort"
        Me.cmbPort.Size = New System.Drawing.Size(116, 21)
        Me.cmbPort.TabIndex = 0
        '
        'btnSMSCheck
        '
        Me.btnSMSCheck.Location = New System.Drawing.Point(97, 76)
        Me.btnSMSCheck.Name = "btnSMSCheck"
        Me.btnSMSCheck.Size = New System.Drawing.Size(87, 27)
        Me.btnSMSCheck.TabIndex = 2
        Me.btnSMSCheck.Text = "Check SMS"
        Me.btnSMSCheck.UseVisualStyleBackColor = True
        '
        'txtMobileNo
        '
        Me.txtMobileNo.Location = New System.Drawing.Point(97, 50)
        Me.txtMobileNo.Name = "txtMobileNo"
        Me.txtMobileNo.Size = New System.Drawing.Size(156, 21)
        Me.txtMobileNo.TabIndex = 1
        '
        'txtPortName
        '
        Me.txtPortName.BackColor = System.Drawing.Color.White
        Me.txtPortName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPortName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPortName.Location = New System.Drawing.Point(151, 38)
        Me.txtPortName.MaxLength = 50
        Me.txtPortName.Name = "txtPortName"
        Me.txtPortName.Required = False
        Me.txtPortName.ShowErrorIcon = True
        Me.txtPortName.Size = New System.Drawing.Size(99, 21)
        Me.txtPortName.TabIndex = 77
        Me.txtPortName.TextBox = ""
        Me.txtPortName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(22, 42)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(85, 13)
        Me.Label13.TabIndex = 76
        Me.Label13.Text = "SMS Port No"
        '
        'tabSettings
        '
        Me.tabSettings.Controls.Add(Me.Panel1)
        Me.tabSettings.Location = New System.Drawing.Point(4, 22)
        Me.tabSettings.Name = "tabSettings"
        Me.tabSettings.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSettings.Size = New System.Drawing.Size(913, 430)
        Me.tabSettings.TabIndex = 0
        Me.tabSettings.Text = "SMS Text"
        Me.tabSettings.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtItemDeliverySMS)
        Me.Panel1.Controls.Add(Me.Label39)
        Me.Panel1.Controls.Add(Me.txtBirthDaySMS)
        Me.Panel1.Controls.Add(Me.Label31)
        Me.Panel1.Controls.Add(Me.Label27)
        Me.Panel1.Controls.Add(Me.Label28)
        Me.Panel1.Controls.Add(Me.Label25)
        Me.Panel1.Controls.Add(Me.Label26)
        Me.Panel1.Controls.Add(Me.Label23)
        Me.Panel1.Controls.Add(Me.Label24)
        Me.Panel1.Controls.Add(Me.txtWholeSalesBill)
        Me.Panel1.Controls.Add(Me.chkWholeSalesSMSEnable)
        Me.Panel1.Controls.Add(Me.Label22)
        Me.Panel1.Controls.Add(Me.Label20)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.txtDeliveryDateSMS)
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Controls.Add(Me.txtTrialDateSMS)
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.Controls.Add(Me.txtCustomizedSMS)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.txtOutStandingSms)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.txtSalesBillOwnerSMS)
        Me.Panel1.Controls.Add(Me.txtSalesBill)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.chkSalesBillOwnerSMS)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.chkSalesBillSMSEnable)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(907, 424)
        Me.Panel1.TabIndex = 0
        '
        'txtItemDeliverySMS
        '
        Me.txtItemDeliverySMS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemDeliverySMS.Location = New System.Drawing.Point(590, 371)
        Me.txtItemDeliverySMS.MaxLength = 500
        Me.txtItemDeliverySMS.Multiline = True
        Me.txtItemDeliverySMS.Name = "txtItemDeliverySMS"
        Me.txtItemDeliverySMS.Size = New System.Drawing.Size(302, 47)
        Me.txtItemDeliverySMS.TabIndex = 103
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.Location = New System.Drawing.Point(461, 388)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(127, 13)
        Me.Label39.TabIndex = 102
        Me.Label39.Text = "Item Delivery SMS"
        '
        'txtBirthDaySMS
        '
        Me.txtBirthDaySMS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBirthDaySMS.Location = New System.Drawing.Point(142, 373)
        Me.txtBirthDaySMS.MaxLength = 500
        Me.txtBirthDaySMS.Multiline = True
        Me.txtBirthDaySMS.Name = "txtBirthDaySMS"
        Me.txtBirthDaySMS.Size = New System.Drawing.Size(302, 47)
        Me.txtBirthDaySMS.TabIndex = 101
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.Location = New System.Drawing.Point(13, 390)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(93, 13)
        Me.Label31.TabIndex = 100
        Me.Label31.Text = "BirthDay SMS"
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(734, 263)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(59, 13)
        Me.Label27.TabIndex = 98
        Me.Label27.Text = " : L R No"
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(614, 263)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(57, 13)
        Me.Label28.TabIndex = 97
        Me.Label28.Text = "<LRNo>"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(734, 242)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(124, 13)
        Me.Label25.TabIndex = 96
        Me.Label25.Text = " : Transport Name"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(614, 242)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(126, 13)
        Me.Label26.TabIndex = 95
        Me.Label26.Text = "<TransportName>"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(734, 220)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(94, 13)
        Me.Label23.TabIndex = 94
        Me.Label23.Text = " : AgentName"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(614, 220)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(100, 13)
        Me.Label24.TabIndex = 93
        Me.Label24.Text = "<AgentName>"
        '
        'txtWholeSalesBill
        '
        Me.txtWholeSalesBill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSalesBill.Location = New System.Drawing.Point(142, 79)
        Me.txtWholeSalesBill.MaxLength = 500
        Me.txtWholeSalesBill.Multiline = True
        Me.txtWholeSalesBill.Name = "txtWholeSalesBill"
        Me.txtWholeSalesBill.Size = New System.Drawing.Size(302, 47)
        Me.txtWholeSalesBill.TabIndex = 92
        '
        'chkWholeSalesSMSEnable
        '
        Me.chkWholeSalesSMSEnable.AutoSize = True
        Me.chkWholeSalesSMSEnable.Location = New System.Drawing.Point(123, 95)
        Me.chkWholeSalesSMSEnable.Name = "chkWholeSalesSMSEnable"
        Me.chkWholeSalesSMSEnable.Size = New System.Drawing.Size(15, 14)
        Me.chkWholeSalesSMSEnable.TabIndex = 91
        Me.chkWholeSalesSMSEnable.UseVisualStyleBackColor = True
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(13, 96)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(74, 13)
        Me.Label22.TabIndex = 90
        Me.Label22.Text = "Wholesale"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(734, 197)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(122, 13)
        Me.Label20.TabIndex = 89
        Me.Label20.Text = " : Customer Name"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(614, 197)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(124, 13)
        Me.Label21.TabIndex = 88
        Me.Label21.Text = "<CustomerName>"
        '
        'txtDeliveryDateSMS
        '
        Me.txtDeliveryDateSMS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDeliveryDateSMS.Location = New System.Drawing.Point(142, 324)
        Me.txtDeliveryDateSMS.MaxLength = 500
        Me.txtDeliveryDateSMS.Multiline = True
        Me.txtDeliveryDateSMS.Name = "txtDeliveryDateSMS"
        Me.txtDeliveryDateSMS.Size = New System.Drawing.Size(302, 47)
        Me.txtDeliveryDateSMS.TabIndex = 87
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(13, 344)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(126, 13)
        Me.Label19.TabIndex = 86
        Me.Label19.Text = "Delivery Date SMS"
        '
        'txtTrialDateSMS
        '
        Me.txtTrialDateSMS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTrialDateSMS.Location = New System.Drawing.Point(142, 275)
        Me.txtTrialDateSMS.MaxLength = 500
        Me.txtTrialDateSMS.Multiline = True
        Me.txtTrialDateSMS.Name = "txtTrialDateSMS"
        Me.txtTrialDateSMS.Size = New System.Drawing.Size(302, 47)
        Me.txtTrialDateSMS.TabIndex = 85
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(13, 292)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(101, 13)
        Me.Label18.TabIndex = 84
        Me.Label18.Text = "Trial Date SMS"
        '
        'txtCustomizedSMS
        '
        Me.txtCustomizedSMS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomizedSMS.Location = New System.Drawing.Point(142, 177)
        Me.txtCustomizedSMS.MaxLength = 500
        Me.txtCustomizedSMS.Multiline = True
        Me.txtCustomizedSMS.Name = "txtCustomizedSMS"
        Me.txtCustomizedSMS.Size = New System.Drawing.Size(302, 47)
        Me.txtCustomizedSMS.TabIndex = 83
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(13, 194)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(112, 13)
        Me.Label17.TabIndex = 82
        Me.Label17.Text = "Customized SMS"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(734, 37)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(120, 13)
        Me.Label15.TabIndex = 81
        Me.Label15.Text = " : Company Name"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(614, 37)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(122, 13)
        Me.Label16.TabIndex = 80
        Me.Label16.Text = "<CompanyName>"
        '
        'txtOutStandingSms
        '
        Me.txtOutStandingSms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutStandingSms.Location = New System.Drawing.Point(142, 226)
        Me.txtOutStandingSms.MaxLength = 500
        Me.txtOutStandingSms.Multiline = True
        Me.txtOutStandingSms.Name = "txtOutStandingSms"
        Me.txtOutStandingSms.Size = New System.Drawing.Size(302, 47)
        Me.txtOutStandingSms.TabIndex = 79
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(13, 243)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(115, 13)
        Me.Label14.TabIndex = 78
        Me.Label14.Text = "Outstanding SMS"
        '
        'txtSalesBillOwnerSMS
        '
        Me.txtSalesBillOwnerSMS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesBillOwnerSMS.Location = New System.Drawing.Point(142, 128)
        Me.txtSalesBillOwnerSMS.MaxLength = 500
        Me.txtSalesBillOwnerSMS.Multiline = True
        Me.txtSalesBillOwnerSMS.Name = "txtSalesBillOwnerSMS"
        Me.txtSalesBillOwnerSMS.Size = New System.Drawing.Size(302, 47)
        Me.txtSalesBillOwnerSMS.TabIndex = 77
        '
        'txtSalesBill
        '
        Me.txtSalesBill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesBill.Location = New System.Drawing.Point(142, 30)
        Me.txtSalesBill.MaxLength = 500
        Me.txtSalesBill.Multiline = True
        Me.txtSalesBill.Name = "txtSalesBill"
        Me.txtSalesBill.Size = New System.Drawing.Size(302, 47)
        Me.txtSalesBill.TabIndex = 76
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(734, 129)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(158, 13)
        Me.Label8.TabIndex = 24
        Me.Label8.Text = " : Bill Status (Add/Edit)"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(734, 106)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(169, 13)
        Me.Label9.TabIndex = 23
        Me.Label9.Text = " : Bill Type (Cash/Credit)"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(734, 60)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(73, 13)
        Me.Label10.TabIndex = 22
        Me.Label10.Text = " : Bill Date"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(734, 83)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(94, 13)
        Me.Label11.TabIndex = 21
        Me.Label11.Text = " : Bill Number"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(734, 152)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(119, 13)
        Me.Label12.TabIndex = 20
        Me.Label12.Text = " : Net Bill Amount"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(614, 129)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(66, 13)
        Me.Label7.TabIndex = 19
        Me.Label7.Text = "<Status>"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(614, 106)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(77, 13)
        Me.Label6.TabIndex = 18
        Me.Label6.Text = "<BillType>"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(614, 60)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 13)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "<BillDate>"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(614, 83)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "<BillNo>"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(614, 152)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(97, 13)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "<NetAmount>"
        '
        'chkSalesBillOwnerSMS
        '
        Me.chkSalesBillOwnerSMS.AutoSize = True
        Me.chkSalesBillOwnerSMS.Location = New System.Drawing.Point(123, 144)
        Me.chkSalesBillOwnerSMS.Name = "chkSalesBillOwnerSMS"
        Me.chkSalesBillOwnerSMS.Size = New System.Drawing.Size(15, 14)
        Me.chkSalesBillOwnerSMS.TabIndex = 14
        Me.chkSalesBillOwnerSMS.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(13, 145)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 13)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Owner SMS"
        '
        'chkSalesBillSMSEnable
        '
        Me.chkSalesBillSMSEnable.AutoSize = True
        Me.chkSalesBillSMSEnable.Location = New System.Drawing.Point(123, 46)
        Me.chkSalesBillSMSEnable.Name = "chkSalesBillSMSEnable"
        Me.chkSalesBillSMSEnable.Size = New System.Drawing.Size(15, 14)
        Me.chkSalesBillSMSEnable.TabIndex = 11
        Me.chkSalesBillSMSEnable.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(13, 47)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(76, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Retail Sale"
        '
        'frmSMSSettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(923, 499)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmSMSSettings"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SMS Settings"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabDefaultSMS.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.grpSMSByInternet.ResumeLayout(False)
        Me.grpSMSByInternet.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.grpSMSBySIM.ResumeLayout(False)
        Me.grpSMSBySIM.PerformLayout()
        Me.grpCheckSMSPort.ResumeLayout(False)
        Me.grpCheckSMSPort.PerformLayout()
        Me.tabSettings.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabSettings As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents chkSalesBillSMSEnable As System.Windows.Forms.CheckBox
    Friend WithEvents chkSalesBillOwnerSMS As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtSalesBill As System.Windows.Forms.TextBox
    Friend WithEvents txtSalesBillOwnerSMS As System.Windows.Forms.TextBox
    Friend WithEvents txtOutStandingSms As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtCustomizedSMS As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtDeliveryDateSMS As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtTrialDateSMS As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtWholeSalesBill As System.Windows.Forms.TextBox
    Friend WithEvents chkWholeSalesSMSEnable As System.Windows.Forms.CheckBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents txtBirthDaySMS As System.Windows.Forms.TextBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents tabDefaultSMS As System.Windows.Forms.TabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents grpSMSByInternet As System.Windows.Forms.GroupBox
    Friend WithEvents grpSMSBySIM As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents rdoInternet As System.Windows.Forms.RadioButton
    Friend WithEvents rdoBySIM As System.Windows.Forms.RadioButton
    Friend WithEvents txtPortName As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents grpCheckSMSPort As System.Windows.Forms.GroupBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents cmbPort As System.Windows.Forms.ComboBox
    Friend WithEvents btnSMSCheck As System.Windows.Forms.Button
    Friend WithEvents txtMobileNo As System.Windows.Forms.TextBox
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents txtSMSSenderID As platinumTextbox.platinumTextBox
    Friend WithEvents txtSMSPassword As platinumTextbox.platinumTextBox
    Friend WithEvents txtSMSUserId As platinumTextbox.platinumTextBox
    Friend WithEvents txtSMSURL As platinumTextbox.platinumTextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents btnInternetSMSCheck As System.Windows.Forms.Button
    Friend WithEvents txtInternetSMSCheck As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents btnCheckInternetBalance As System.Windows.Forms.Button
    Friend WithEvents txtInternetSMSBalance As System.Windows.Forms.TextBox
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents txtTestMessage As System.Windows.Forms.TextBox
    Friend WithEvents txtItemDeliverySMS As System.Windows.Forms.TextBox
    Friend WithEvents Label39 As System.Windows.Forms.Label
End Class
