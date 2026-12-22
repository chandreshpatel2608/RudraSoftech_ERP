<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBank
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBank))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.tabDetailAddress = New System.Windows.Forms.TabPage
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.txtCardSwapPercentage = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtCity = New platinumTextbox.platinumTextBox
        Me.txtWebSite = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtBranch = New platinumTextbox.platinumTextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtEmailID = New platinumTextbox.platinumTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtMobileNo = New platinumTextbox.platinumTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtPhoneNo = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtPinCode = New platinumTextbox.platinumTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtAddress2 = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtAddress1 = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.lblCity = New System.Windows.Forms.Label
        Me.tabDetailCheque = New System.Windows.Forms.TabPage
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.Label14 = New System.Windows.Forms.Label
        Me.dtpChequeIssueDate = New System.Windows.Forms.DateTimePicker
        Me.dgChequeDetail = New System.Windows.Forms.DataGridView
        Me.ChequeInternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ChequeIssueDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FromChequeNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToChequeNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NoOfCheques = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnChequeSave = New System.Windows.Forms.Button
        Me.txtToChequeNo = New platinumTextbox.platinumTextBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtNoOfCheques = New platinumTextbox.platinumTextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtFromChequeNo = New platinumTextbox.platinumTextBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.cmbAccountType = New System.Windows.Forms.ComboBox
        Me.txtAccountNo = New platinumTextbox.platinumTextBox
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtName = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BankName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AccountNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Branch = New System.Windows.Forms.DataGridViewTextBoxColumn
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
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SeachGrid = New GUI.SearchControl
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.tabDetailAddress.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.tabDetailCheque.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.dgChequeDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabSearch.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFooter.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(0, 32)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(714, 477)
        Me.TabControlMain.TabIndex = 0
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(706, 451)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.cmbCompany)
        Me.Panel1.Controls.Add(Me.Label44)
        Me.Panel1.Controls.Add(Me.TabControl1)
        Me.Panel1.Controls.Add(Me.cmbAccountType)
        Me.Panel1.Controls.Add(Me.txtAccountNo)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.txtName)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Location = New System.Drawing.Point(5, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(700, 449)
        Me.Panel1.TabIndex = 0
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(424, 39)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(271, 22)
        Me.cmbCompany.TabIndex = 33
        Me.cmbCompany.TabStop = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label44.Location = New System.Drawing.Point(352, 44)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(67, 13)
        Me.Label44.TabIndex = 32
        Me.Label44.Text = "Company"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.tabDetailAddress)
        Me.TabControl1.Controls.Add(Me.tabDetailCheque)
        Me.TabControl1.Location = New System.Drawing.Point(2, 79)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(696, 367)
        Me.TabControl1.TabIndex = 31
        '
        'tabDetailAddress
        '
        Me.tabDetailAddress.Controls.Add(Me.Panel3)
        Me.tabDetailAddress.Location = New System.Drawing.Point(4, 22)
        Me.tabDetailAddress.Name = "tabDetailAddress"
        Me.tabDetailAddress.Padding = New System.Windows.Forms.Padding(3)
        Me.tabDetailAddress.Size = New System.Drawing.Size(688, 341)
        Me.tabDetailAddress.TabIndex = 0
        Me.tabDetailAddress.Text = "Address Detail"
        Me.tabDetailAddress.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightGray
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.txtCardSwapPercentage)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.txtCity)
        Me.Panel3.Controls.Add(Me.txtWebSite)
        Me.Panel3.Controls.Add(Me.Label13)
        Me.Panel3.Controls.Add(Me.txtBranch)
        Me.Panel3.Controls.Add(Me.Label11)
        Me.Panel3.Controls.Add(Me.txtEmailID)
        Me.Panel3.Controls.Add(Me.Label7)
        Me.Panel3.Controls.Add(Me.txtMobileNo)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.txtPhoneNo)
        Me.Panel3.Controls.Add(Me.Label5)
        Me.Panel3.Controls.Add(Me.txtPinCode)
        Me.Panel3.Controls.Add(Me.Label4)
        Me.Panel3.Controls.Add(Me.txtAddress2)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.txtAddress1)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Controls.Add(Me.lblCity)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(3, 3)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(682, 335)
        Me.Panel3.TabIndex = 0
        '
        'txtCardSwapPercentage
        '
        Me.txtCardSwapPercentage.BackColor = System.Drawing.Color.White
        Me.txtCardSwapPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCardSwapPercentage.Location = New System.Drawing.Point(276, 243)
        Me.txtCardSwapPercentage.MaxLength = 3
        Me.txtCardSwapPercentage.Name = "txtCardSwapPercentage"
        Me.txtCardSwapPercentage.Required = False
        Me.txtCardSwapPercentage.ShowErrorIcon = True
        Me.txtCardSwapPercentage.Size = New System.Drawing.Size(54, 21)
        Me.txtCardSwapPercentage.TabIndex = 31
        Me.txtCardSwapPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCardSwapPercentage.TextBox = ""
        Me.txtCardSwapPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(112, 247)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(153, 13)
        Me.Label8.TabIndex = 31
        Me.Label8.Text = "Card Swap Percentage"
        '
        'txtCity
        '
        Me.txtCity.BackColor = System.Drawing.Color.White
        Me.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCity.Location = New System.Drawing.Point(112, 139)
        Me.txtCity.MaxLength = 50
        Me.txtCity.Name = "txtCity"
        Me.txtCity.Required = False
        Me.txtCity.ShowErrorIcon = True
        Me.txtCity.Size = New System.Drawing.Size(218, 21)
        Me.txtCity.TabIndex = 19
        Me.txtCity.TextBox = ""
        Me.txtCity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtWebSite
        '
        Me.txtWebSite.BackColor = System.Drawing.Color.White
        Me.txtWebSite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWebSite.Location = New System.Drawing.Point(436, 187)
        Me.txtWebSite.MaxLength = 100
        Me.txtWebSite.Name = "txtWebSite"
        Me.txtWebSite.Required = False
        Me.txtWebSite.ShowErrorIcon = True
        Me.txtWebSite.Size = New System.Drawing.Size(208, 21)
        Me.txtWebSite.TabIndex = 30
        Me.txtWebSite.TextBox = ""
        Me.txtWebSite.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(371, 191)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(60, 13)
        Me.Label13.TabIndex = 29
        Me.Label13.Text = "WebSite"
        '
        'txtBranch
        '
        Me.txtBranch.BackColor = System.Drawing.Color.White
        Me.txtBranch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBranch.Location = New System.Drawing.Point(112, 100)
        Me.txtBranch.MaxLength = 100
        Me.txtBranch.Name = "txtBranch"
        Me.txtBranch.Required = False
        Me.txtBranch.ShowErrorIcon = True
        Me.txtBranch.Size = New System.Drawing.Size(532, 21)
        Me.txtBranch.TabIndex = 12
        Me.txtBranch.TextBox = ""
        Me.txtBranch.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(32, 104)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(52, 13)
        Me.Label11.TabIndex = 11
        Me.Label11.Text = "Branch"
        '
        'txtEmailID
        '
        Me.txtEmailID.BackColor = System.Drawing.Color.White
        Me.txtEmailID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmailID.Location = New System.Drawing.Point(112, 187)
        Me.txtEmailID.MaxLength = 100
        Me.txtEmailID.Name = "txtEmailID"
        Me.txtEmailID.Required = False
        Me.txtEmailID.ShowErrorIcon = True
        Me.txtEmailID.Size = New System.Drawing.Size(218, 21)
        Me.txtEmailID.TabIndex = 28
        Me.txtEmailID.TextBox = ""
        Me.txtEmailID.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(32, 191)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(62, 13)
        Me.Label7.TabIndex = 27
        Me.Label7.Text = "Email ID"
        '
        'txtMobileNo
        '
        Me.txtMobileNo.BackColor = System.Drawing.Color.White
        Me.txtMobileNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMobileNo.Location = New System.Drawing.Point(436, 163)
        Me.txtMobileNo.MaxLength = 50
        Me.txtMobileNo.Name = "txtMobileNo"
        Me.txtMobileNo.Required = False
        Me.txtMobileNo.ShowErrorIcon = True
        Me.txtMobileNo.Size = New System.Drawing.Size(208, 21)
        Me.txtMobileNo.TabIndex = 26
        Me.txtMobileNo.TextBox = ""
        Me.txtMobileNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(371, 167)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(49, 13)
        Me.Label6.TabIndex = 25
        Me.Label6.Text = "Mobile"
        '
        'txtPhoneNo
        '
        Me.txtPhoneNo.BackColor = System.Drawing.Color.White
        Me.txtPhoneNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhoneNo.Location = New System.Drawing.Point(112, 163)
        Me.txtPhoneNo.MaxLength = 50
        Me.txtPhoneNo.Name = "txtPhoneNo"
        Me.txtPhoneNo.Required = False
        Me.txtPhoneNo.ShowErrorIcon = True
        Me.txtPhoneNo.Size = New System.Drawing.Size(218, 21)
        Me.txtPhoneNo.TabIndex = 24
        Me.txtPhoneNo.TextBox = ""
        Me.txtPhoneNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(32, 167)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(68, 13)
        Me.Label5.TabIndex = 23
        Me.Label5.Text = "Phone No"
        '
        'txtPinCode
        '
        Me.txtPinCode.BackColor = System.Drawing.Color.White
        Me.txtPinCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPinCode.Location = New System.Drawing.Point(436, 139)
        Me.txtPinCode.MaxLength = 10
        Me.txtPinCode.Name = "txtPinCode"
        Me.txtPinCode.Required = False
        Me.txtPinCode.ShowErrorIcon = True
        Me.txtPinCode.Size = New System.Drawing.Size(208, 21)
        Me.txtPinCode.TabIndex = 22
        Me.txtPinCode.TextBox = ""
        Me.txtPinCode.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(371, 143)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 13)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "PinCode"
        '
        'txtAddress2
        '
        Me.txtAddress2.BackColor = System.Drawing.Color.White
        Me.txtAddress2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress2.Location = New System.Drawing.Point(112, 46)
        Me.txtAddress2.MaxLength = 100
        Me.txtAddress2.Name = "txtAddress2"
        Me.txtAddress2.Required = False
        Me.txtAddress2.ShowErrorIcon = True
        Me.txtAddress2.Size = New System.Drawing.Size(532, 21)
        Me.txtAddress2.TabIndex = 10
        Me.txtAddress2.TextBox = ""
        Me.txtAddress2.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(32, 56)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(68, 13)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Address2"
        '
        'txtAddress1
        '
        Me.txtAddress1.BackColor = System.Drawing.Color.White
        Me.txtAddress1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress1.Location = New System.Drawing.Point(112, 12)
        Me.txtAddress1.MaxLength = 100
        Me.txtAddress1.Name = "txtAddress1"
        Me.txtAddress1.Required = False
        Me.txtAddress1.ShowErrorIcon = True
        Me.txtAddress1.Size = New System.Drawing.Size(532, 21)
        Me.txtAddress1.TabIndex = 8
        Me.txtAddress1.TextBox = ""
        Me.txtAddress1.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(32, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(68, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Address1"
        '
        'lblCity
        '
        Me.lblCity.AutoSize = True
        Me.lblCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCity.Location = New System.Drawing.Point(32, 143)
        Me.lblCity.Name = "lblCity"
        Me.lblCity.Size = New System.Drawing.Size(32, 13)
        Me.lblCity.TabIndex = 19
        Me.lblCity.Text = "City"
        '
        'tabDetailCheque
        '
        Me.tabDetailCheque.Controls.Add(Me.Panel4)
        Me.tabDetailCheque.Location = New System.Drawing.Point(4, 22)
        Me.tabDetailCheque.Name = "tabDetailCheque"
        Me.tabDetailCheque.Padding = New System.Windows.Forms.Padding(3)
        Me.tabDetailCheque.Size = New System.Drawing.Size(688, 341)
        Me.tabDetailCheque.TabIndex = 1
        Me.tabDetailCheque.Text = "Cheque Detail"
        Me.tabDetailCheque.UseVisualStyleBackColor = True
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.LightGray
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.Label14)
        Me.Panel4.Controls.Add(Me.dtpChequeIssueDate)
        Me.Panel4.Controls.Add(Me.dgChequeDetail)
        Me.Panel4.Controls.Add(Me.btnChequeSave)
        Me.Panel4.Controls.Add(Me.txtToChequeNo)
        Me.Panel4.Controls.Add(Me.Label16)
        Me.Panel4.Controls.Add(Me.txtNoOfCheques)
        Me.Panel4.Controls.Add(Me.Label15)
        Me.Panel4.Controls.Add(Me.txtFromChequeNo)
        Me.Panel4.Controls.Add(Me.Label22)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(3, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(682, 335)
        Me.Panel4.TabIndex = 1
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(15, 19)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(77, 13)
        Me.Label14.TabIndex = 32
        Me.Label14.Text = "Issue Date"
        '
        'dtpChequeIssueDate
        '
        Me.dtpChequeIssueDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpChequeIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpChequeIssueDate.Location = New System.Drawing.Point(15, 38)
        Me.dtpChequeIssueDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpChequeIssueDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpChequeIssueDate.Name = "dtpChequeIssueDate"
        Me.dtpChequeIssueDate.Size = New System.Drawing.Size(110, 21)
        Me.dtpChequeIssueDate.TabIndex = 33
        '
        'dgChequeDetail
        '
        Me.dgChequeDetail.AllowUserToAddRows = False
        Me.dgChequeDetail.AllowUserToDeleteRows = False
        Me.dgChequeDetail.AllowUserToResizeRows = False
        Me.dgChequeDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgChequeDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgChequeDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgChequeDetail.ColumnHeadersHeight = 25
        Me.dgChequeDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ChequeInternalCode, Me.ChequeIssueDate, Me.FromChequeNo, Me.ToChequeNo, Me.NoOfCheques})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgChequeDetail.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgChequeDetail.EnableHeadersVisualStyles = False
        Me.dgChequeDetail.GridColor = System.Drawing.Color.LightSlateGray
        Me.dgChequeDetail.Location = New System.Drawing.Point(2, 75)
        Me.dgChequeDetail.MultiSelect = False
        Me.dgChequeDetail.Name = "dgChequeDetail"
        Me.dgChequeDetail.ReadOnly = True
        Me.dgChequeDetail.RowHeadersVisible = False
        Me.dgChequeDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgChequeDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgChequeDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgChequeDetail.Size = New System.Drawing.Size(675, 266)
        Me.dgChequeDetail.TabIndex = 60
        '
        'ChequeInternalCode
        '
        Me.ChequeInternalCode.HeaderText = "Code"
        Me.ChequeInternalCode.Name = "ChequeInternalCode"
        Me.ChequeInternalCode.ReadOnly = True
        Me.ChequeInternalCode.Visible = False
        '
        'ChequeIssueDate
        '
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChequeIssueDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.ChequeIssueDate.HeaderText = "Issue Date"
        Me.ChequeIssueDate.Name = "ChequeIssueDate"
        Me.ChequeIssueDate.ReadOnly = True
        '
        'FromChequeNo
        '
        Me.FromChequeNo.HeaderText = "From Cheque No"
        Me.FromChequeNo.Name = "FromChequeNo"
        Me.FromChequeNo.ReadOnly = True
        Me.FromChequeNo.Width = 150
        '
        'ToChequeNo
        '
        Me.ToChequeNo.HeaderText = "To Cheque No"
        Me.ToChequeNo.Name = "ToChequeNo"
        Me.ToChequeNo.ReadOnly = True
        Me.ToChequeNo.Width = 150
        '
        'NoOfCheques
        '
        Me.NoOfCheques.HeaderText = "Total Cheques"
        Me.NoOfCheques.Name = "NoOfCheques"
        Me.NoOfCheques.ReadOnly = True
        Me.NoOfCheques.Width = 150
        '
        'btnChequeSave
        '
        Me.btnChequeSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnChequeSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChequeSave.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnChequeSave.Location = New System.Drawing.Point(552, 19)
        Me.btnChequeSave.Name = "btnChequeSave"
        Me.btnChequeSave.Size = New System.Drawing.Size(103, 40)
        Me.btnChequeSave.TabIndex = 40
        Me.btnChequeSave.Text = "Save"
        Me.btnChequeSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnChequeSave.UseVisualStyleBackColor = True
        '
        'txtToChequeNo
        '
        Me.txtToChequeNo.BackColor = System.Drawing.Color.OldLace
        Me.txtToChequeNo.Location = New System.Drawing.Point(399, 38)
        Me.txtToChequeNo.MaxLength = 6
        Me.txtToChequeNo.Name = "txtToChequeNo"
        Me.txtToChequeNo.Required = True
        Me.txtToChequeNo.ShowErrorIcon = True
        Me.txtToChequeNo.Size = New System.Drawing.Size(128, 21)
        Me.txtToChequeNo.TabIndex = 39
        Me.txtToChequeNo.TabStop = False
        Me.txtToChequeNo.TextBox = ""
        Me.txtToChequeNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(399, 19)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(96, 13)
        Me.Label16.TabIndex = 38
        Me.Label16.Text = "To Cheque No"
        '
        'txtNoOfCheques
        '
        Me.txtNoOfCheques.BackColor = System.Drawing.Color.OldLace
        Me.txtNoOfCheques.Location = New System.Drawing.Point(266, 38)
        Me.txtNoOfCheques.MaxLength = 3
        Me.txtNoOfCheques.Name = "txtNoOfCheques"
        Me.txtNoOfCheques.Required = True
        Me.txtNoOfCheques.ShowErrorIcon = True
        Me.txtNoOfCheques.Size = New System.Drawing.Size(128, 21)
        Me.txtNoOfCheques.TabIndex = 37
        Me.txtNoOfCheques.TextBox = ""
        Me.txtNoOfCheques.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(266, 19)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(105, 13)
        Me.Label15.TabIndex = 36
        Me.Label15.Text = "No. Of Cheques"
        '
        'txtFromChequeNo
        '
        Me.txtFromChequeNo.BackColor = System.Drawing.Color.OldLace
        Me.txtFromChequeNo.Location = New System.Drawing.Point(133, 38)
        Me.txtFromChequeNo.MaxLength = 6
        Me.txtFromChequeNo.Name = "txtFromChequeNo"
        Me.txtFromChequeNo.Required = True
        Me.txtFromChequeNo.ShowErrorIcon = True
        Me.txtFromChequeNo.Size = New System.Drawing.Size(128, 21)
        Me.txtFromChequeNo.TabIndex = 35
        Me.txtFromChequeNo.TextBox = ""
        Me.txtFromChequeNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(133, 19)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(114, 13)
        Me.Label22.TabIndex = 34
        Me.Label22.Text = "From Cheque No"
        '
        'cmbAccountType
        '
        Me.cmbAccountType.BackColor = System.Drawing.SystemColors.Window
        Me.cmbAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAccountType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAccountType.ForeColor = System.Drawing.Color.Black
        Me.cmbAccountType.FormattingEnabled = True
        Me.cmbAccountType.Items.AddRange(New Object() {"Current A/c", "Saving A/c", "CC A/c", "Loan A/c"})
        Me.cmbAccountType.Location = New System.Drawing.Point(239, 41)
        Me.cmbAccountType.Name = "cmbAccountType"
        Me.cmbAccountType.Size = New System.Drawing.Size(102, 21)
        Me.cmbAccountType.TabIndex = 6
        '
        'txtAccountNo
        '
        Me.txtAccountNo.BackColor = System.Drawing.Color.White
        Me.txtAccountNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccountNo.Location = New System.Drawing.Point(81, 41)
        Me.txtAccountNo.MaxLength = 16
        Me.txtAccountNo.Name = "txtAccountNo"
        Me.txtAccountNo.Required = False
        Me.txtAccountNo.ShowErrorIcon = True
        Me.txtAccountNo.Size = New System.Drawing.Size(157, 21)
        Me.txtAccountNo.TabIndex = 5
        Me.txtAccountNo.TextBox = ""
        Me.txtAccountNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(16, 44)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(52, 13)
        Me.Label12.TabIndex = 4
        Me.Label12.Text = "A/c No"
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.Color.White
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Location = New System.Drawing.Point(81, 12)
        Me.txtName.MaxLength = 50
        Me.txtName.Name = "txtName"
        Me.txtName.Required = False
        Me.txtName.ShowErrorIcon = True
        Me.txtName.Size = New System.Drawing.Size(614, 21)
        Me.txtName.TabIndex = 1
        Me.txtName.TextBox = ""
        Me.txtName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(16, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Name"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.Panel2)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(706, 451)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightGray
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.btnSearch)
        Me.Panel2.Controls.Add(Me.dgSearch)
        Me.Panel2.Location = New System.Drawing.Point(3, 6)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(702, 449)
        Me.Panel2.TabIndex = 1
        '
        'btnSearch
        '
        Me.btnSearch.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearch.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSearch.Location = New System.Drawing.Point(660, 3)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(35, 30)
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
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BankName, Me.AccountNo, Me.Branch})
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
        Me.dgSearch.Location = New System.Drawing.Point(2, 37)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgSearch.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(696, 407)
        Me.dgSearch.TabIndex = 1
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'BankName
        '
        Me.BankName.HeaderText = "Bank Name"
        Me.BankName.Name = "BankName"
        Me.BankName.ReadOnly = True
        Me.BankName.Width = 250
        '
        'AccountNo
        '
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AccountNo.DefaultCellStyle = DataGridViewCellStyle5
        Me.AccountNo.HeaderText = "A/c No"
        Me.AccountNo.Name = "AccountNo"
        Me.AccountNo.ReadOnly = True
        Me.AccountNo.Width = 150
        '
        'Branch
        '
        Me.Branch.HeaderText = "Branch"
        Me.Branch.Name = "Branch"
        Me.Branch.ReadOnly = True
        Me.Branch.Width = 200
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
        Me.pnlHeader.Size = New System.Drawing.Size(715, 32)
        Me.pnlHeader.TabIndex = 10
        '
        'lblInstructions
        '
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstructions.Location = New System.Drawing.Point(335, 9)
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
        Me.Label9.Size = New System.Drawing.Size(52, 18)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Bank"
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
        Me.pnlFooter.Location = New System.Drawing.Point(0, 508)
        Me.pnlFooter.Name = "dividerPanel1"
        Me.pnlFooter.Size = New System.Drawing.Size(715, 30)
        Me.pnlFooter.TabIndex = 11
        '
        'btnExit
        '
        Me.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(512, 3)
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
        Me.btnCancel.Location = New System.Drawing.Point(437, 3)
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
        Me.btnSave.Location = New System.Drawing.Point(287, 3)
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
        Me.btnEdit.Location = New System.Drawing.Point(212, 3)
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
        Me.btnAdd.Location = New System.Drawing.Point(137, 3)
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
        Me.btnDelete.Location = New System.Drawing.Point(362, 3)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 24)
        Me.btnDelete.TabIndex = 0
        Me.btnDelete.Text = "&Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SeachGrid)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(-1, 0)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(716, 538)
        Me.pnlHelpGrid.TabIndex = 39
        Me.pnlHelpGrid.Visible = False
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(635, 4)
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
        'SeachGrid
        '
        Me.SeachGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SeachGrid.dtTable = Nothing
        Me.SeachGrid.HelpField = Nothing
        Me.SeachGrid.LoadData = False
        Me.SeachGrid.LoadDataTableData = False
        Me.SeachGrid.Location = New System.Drawing.Point(1, 41)
        Me.SeachGrid.Name = "SeachGrid"
        Me.SeachGrid.Size = New System.Drawing.Size(713, 495)
        Me.SeachGrid.TabIndex = 0
        Me.SeachGrid.TableName = Nothing
        Me.SeachGrid.TableQuery = Nothing
        '
        'frmBank
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(715, 538)
        Me.Controls.Add(Me.pnlFooter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmBank"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.tabDetailAddress.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.tabDetailCheque.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.dgChequeDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabSearch.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFooter.ResumeLayout(False)
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtName As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents cmbAccountType As System.Windows.Forms.ComboBox
    Friend WithEvents txtAccountNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents tabDetailAddress As System.Windows.Forms.TabPage
    Friend WithEvents tabDetailCheque As System.Windows.Forms.TabPage
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents txtWebSite As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtBranch As platinumTextbox.platinumTextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtEmailID As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtMobileNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtPhoneNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtPinCode As platinumTextbox.platinumTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtAddress2 As platinumTextbox.platinumTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtAddress1 As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblCity As System.Windows.Forms.Label
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents txtFromChequeNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents txtToChequeNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtNoOfCheques As platinumTextbox.platinumTextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents btnChequeSave As System.Windows.Forms.Button
    Friend WithEvents dgChequeDetail As System.Windows.Forms.DataGridView
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents dtpChequeIssueDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BankName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Branch As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ChequeInternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ChequeIssueDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FromChequeNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ToChequeNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NoOfCheques As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtCity As platinumTextbox.platinumTextBox
    Friend WithEvents txtCardSwapPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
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
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SeachGrid As GUI.SearchControl
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
End Class
