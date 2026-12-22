<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrintEnvelope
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrintEnvelope))
        Me.ToolStrip2 = New System.Windows.Forms.ToolStrip
        Me.btnToolPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnToolExit = New System.Windows.Forms.ToolStripButton
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.btnCompanyHelp = New System.Windows.Forms.Button
        Me.txtCompany = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.btnCustomerHelp = New System.Windows.Forms.Button
        Me.txtCustomer = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.pnlNotesEnglish = New System.Windows.Forms.Panel
        Me.txtNotesEnglish = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.rdoOnBlankCover = New System.Windows.Forms.RadioButton
        Me.rdoOnPrintedCover = New System.Windows.Forms.RadioButton
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.grpPreview = New System.Windows.Forms.GroupBox
        Me.txtPrintMobileNo = New System.Windows.Forms.TextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtPrintPhoneNo = New System.Windows.Forms.TextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtPrintCountry = New System.Windows.Forms.TextBox
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtPrintState = New System.Windows.Forms.TextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtPrintPinCode = New System.Windows.Forms.TextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtPrintCity = New System.Windows.Forms.TextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtPrintAddress2 = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtPrintAddress1 = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtPrintName = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.ToolStrip2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlNotesEnglish.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.grpPreview.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolStrip2
        '
        Me.ToolStrip2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ToolStrip2.AutoSize = False
        Me.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnToolPrint, Me.ToolStripSeparator4, Me.btnToolExit})
        Me.ToolStrip2.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.ToolStrip2.Location = New System.Drawing.Point(1, 2)
        Me.ToolStrip2.Name = "ToolStrip2"
        Me.ToolStrip2.Size = New System.Drawing.Size(860, 43)
        Me.ToolStrip2.Stretch = True
        Me.ToolStrip2.TabIndex = 10
        Me.ToolStrip2.TabStop = True
        Me.ToolStrip2.Text = "ToolStrip2"
        '
        'btnToolPrint
        '
        Me.btnToolPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolPrint.Image = Global.GUI.My.Resources.Resources.search
        Me.btnToolPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolPrint.Name = "btnToolPrint"
        Me.btnToolPrint.Size = New System.Drawing.Size(41, 40)
        Me.btnToolPrint.Text = "&View"
        Me.btnToolPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 43)
        '
        'btnToolExit
        '
        Me.btnToolExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolExit.Image = CType(resources.GetObject("btnToolExit.Image"), System.Drawing.Image)
        Me.btnToolExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolExit.Name = "btnToolExit"
        Me.btnToolExit.Size = New System.Drawing.Size(36, 40)
        Me.btnToolExit.Text = "E&xit"
        Me.btnToolExit.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal
        Me.btnToolExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.btnCompanyHelp)
        Me.Panel1.Controls.Add(Me.txtCompany)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.btnCustomerHelp)
        Me.Panel1.Controls.Add(Me.txtCustomer)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(1, 48)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(428, 133)
        Me.Panel1.TabIndex = 0
        '
        'btnCompanyHelp
        '
        Me.btnCompanyHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCompanyHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCompanyHelp.Location = New System.Drawing.Point(387, 26)
        Me.btnCompanyHelp.Name = "btnCompanyHelp"
        Me.btnCompanyHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnCompanyHelp.TabIndex = 3
        Me.btnCompanyHelp.TabStop = False
        Me.btnCompanyHelp.UseVisualStyleBackColor = True
        '
        'txtCompany
        '
        Me.txtCompany.BackColor = System.Drawing.SystemColors.Window
        Me.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCompany.Location = New System.Drawing.Point(88, 27)
        Me.txtCompany.MaxLength = 100
        Me.txtCompany.Name = "txtCompany"
        Me.txtCompany.ReadOnly = True
        Me.txtCompany.Size = New System.Drawing.Size(299, 21)
        Me.txtCompany.TabIndex = 2
        Me.txtCompany.TabStop = False
        Me.txtCompany.Tag = "0"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(15, 31)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(67, 13)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Company"
        '
        'btnCustomerHelp
        '
        Me.btnCustomerHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCustomerHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCustomerHelp.Location = New System.Drawing.Point(387, 81)
        Me.btnCustomerHelp.Name = "btnCustomerHelp"
        Me.btnCustomerHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnCustomerHelp.TabIndex = 11
        Me.btnCustomerHelp.UseVisualStyleBackColor = True
        '
        'txtCustomer
        '
        Me.txtCustomer.BackColor = System.Drawing.SystemColors.Window
        Me.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomer.Location = New System.Drawing.Point(88, 82)
        Me.txtCustomer.MaxLength = 100
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.ReadOnly = True
        Me.txtCustomer.Size = New System.Drawing.Size(299, 21)
        Me.txtCustomer.TabIndex = 10
        Me.txtCustomer.TabStop = False
        Me.txtCustomer.Tag = "0"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(15, 86)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Account"
        '
        'pnlNotesEnglish
        '
        Me.pnlNotesEnglish.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlNotesEnglish.Controls.Add(Me.txtNotesEnglish)
        Me.pnlNotesEnglish.Controls.Add(Me.Label2)
        Me.pnlNotesEnglish.Location = New System.Drawing.Point(1, 218)
        Me.pnlNotesEnglish.Name = "pnlNotesEnglish"
        Me.pnlNotesEnglish.Size = New System.Drawing.Size(428, 84)
        Me.pnlNotesEnglish.TabIndex = 43
        '
        'txtNotesEnglish
        '
        Me.txtNotesEnglish.BackColor = System.Drawing.SystemColors.Window
        Me.txtNotesEnglish.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotesEnglish.Location = New System.Drawing.Point(88, 18)
        Me.txtNotesEnglish.MaxLength = 255
        Me.txtNotesEnglish.Multiline = True
        Me.txtNotesEnglish.Name = "txtNotesEnglish"
        Me.txtNotesEnglish.Size = New System.Drawing.Size(299, 49)
        Me.txtNotesEnglish.TabIndex = 9
        Me.txtNotesEnglish.TabStop = False
        Me.txtNotesEnglish.Tag = "0"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(15, 35)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Notes"
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.rdoOnBlankCover)
        Me.Panel4.Controls.Add(Me.rdoOnPrintedCover)
        Me.Panel4.Location = New System.Drawing.Point(2, 181)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(426, 37)
        Me.Panel4.TabIndex = 45
        '
        'rdoOnBlankCover
        '
        Me.rdoOnBlankCover.AutoSize = True
        Me.rdoOnBlankCover.Checked = True
        Me.rdoOnBlankCover.Location = New System.Drawing.Point(219, 9)
        Me.rdoOnBlankCover.Name = "rdoOnBlankCover"
        Me.rdoOnBlankCover.Size = New System.Drawing.Size(96, 17)
        Me.rdoOnBlankCover.TabIndex = 44
        Me.rdoOnBlankCover.TabStop = True
        Me.rdoOnBlankCover.Text = "Blank Cover"
        Me.rdoOnBlankCover.UseVisualStyleBackColor = True
        '
        'rdoOnPrintedCover
        '
        Me.rdoOnPrintedCover.AutoSize = True
        Me.rdoOnPrintedCover.Location = New System.Drawing.Point(109, 9)
        Me.rdoOnPrintedCover.Name = "rdoOnPrintedCover"
        Me.rdoOnPrintedCover.Size = New System.Drawing.Size(104, 17)
        Me.rdoOnPrintedCover.TabIndex = 43
        Me.rdoOnPrintedCover.Text = "Printed Cover"
        Me.rdoOnPrintedCover.UseVisualStyleBackColor = True
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(1, 48)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(428, 254)
        Me.pnlHelpGrid.TabIndex = 47
        Me.pnlHelpGrid.Visible = False
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(392, 10)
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
        Me.lblHelpName.Location = New System.Drawing.Point(10, 15)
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
        Me.SearchControl.Location = New System.Drawing.Point(1, 41)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(423, 209)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'grpPreview
        '
        Me.grpPreview.Controls.Add(Me.txtPrintMobileNo)
        Me.grpPreview.Controls.Add(Me.Label13)
        Me.grpPreview.Controls.Add(Me.txtPrintPhoneNo)
        Me.grpPreview.Controls.Add(Me.Label14)
        Me.grpPreview.Controls.Add(Me.txtPrintCountry)
        Me.grpPreview.Controls.Add(Me.Label12)
        Me.grpPreview.Controls.Add(Me.txtPrintState)
        Me.grpPreview.Controls.Add(Me.Label11)
        Me.grpPreview.Controls.Add(Me.txtPrintPinCode)
        Me.grpPreview.Controls.Add(Me.Label10)
        Me.grpPreview.Controls.Add(Me.txtPrintCity)
        Me.grpPreview.Controls.Add(Me.Label9)
        Me.grpPreview.Controls.Add(Me.txtPrintAddress2)
        Me.grpPreview.Controls.Add(Me.Label8)
        Me.grpPreview.Controls.Add(Me.txtPrintAddress1)
        Me.grpPreview.Controls.Add(Me.Label7)
        Me.grpPreview.Controls.Add(Me.txtPrintName)
        Me.grpPreview.Controls.Add(Me.Label4)
        Me.grpPreview.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPreview.Location = New System.Drawing.Point(433, 53)
        Me.grpPreview.Name = "grpPreview"
        Me.grpPreview.Size = New System.Drawing.Size(424, 248)
        Me.grpPreview.TabIndex = 48
        Me.grpPreview.TabStop = False
        Me.grpPreview.Text = "Preview"
        '
        'txtPrintMobileNo
        '
        Me.txtPrintMobileNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintMobileNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintMobileNo.Location = New System.Drawing.Point(286, 175)
        Me.txtPrintMobileNo.MaxLength = 100
        Me.txtPrintMobileNo.Name = "txtPrintMobileNo"
        Me.txtPrintMobileNo.Size = New System.Drawing.Size(128, 21)
        Me.txtPrintMobileNo.TabIndex = 28
        Me.txtPrintMobileNo.Tag = "0"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(221, 179)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(49, 13)
        Me.Label13.TabIndex = 27
        Me.Label13.Text = "Mobile"
        '
        'txtPrintPhoneNo
        '
        Me.txtPrintPhoneNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintPhoneNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintPhoneNo.Location = New System.Drawing.Point(89, 175)
        Me.txtPrintPhoneNo.MaxLength = 100
        Me.txtPrintPhoneNo.Name = "txtPrintPhoneNo"
        Me.txtPrintPhoneNo.Size = New System.Drawing.Size(128, 21)
        Me.txtPrintPhoneNo.TabIndex = 26
        Me.txtPrintPhoneNo.Tag = "0"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(11, 179)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(68, 13)
        Me.Label14.TabIndex = 25
        Me.Label14.Text = "Phone No"
        '
        'txtPrintCountry
        '
        Me.txtPrintCountry.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintCountry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintCountry.Location = New System.Drawing.Point(286, 151)
        Me.txtPrintCountry.MaxLength = 100
        Me.txtPrintCountry.Name = "txtPrintCountry"
        Me.txtPrintCountry.Size = New System.Drawing.Size(128, 21)
        Me.txtPrintCountry.TabIndex = 24
        Me.txtPrintCountry.Tag = "0"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(221, 155)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(58, 13)
        Me.Label12.TabIndex = 23
        Me.Label12.Text = "Country"
        '
        'txtPrintState
        '
        Me.txtPrintState.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintState.Location = New System.Drawing.Point(89, 151)
        Me.txtPrintState.MaxLength = 100
        Me.txtPrintState.Name = "txtPrintState"
        Me.txtPrintState.Size = New System.Drawing.Size(128, 21)
        Me.txtPrintState.TabIndex = 22
        Me.txtPrintState.Tag = "0"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(12, 155)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(41, 13)
        Me.Label11.TabIndex = 21
        Me.Label11.Text = "State"
        '
        'txtPrintPinCode
        '
        Me.txtPrintPinCode.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintPinCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintPinCode.Location = New System.Drawing.Point(286, 127)
        Me.txtPrintPinCode.MaxLength = 100
        Me.txtPrintPinCode.Name = "txtPrintPinCode"
        Me.txtPrintPinCode.Size = New System.Drawing.Size(128, 21)
        Me.txtPrintPinCode.TabIndex = 20
        Me.txtPrintPinCode.Tag = "0"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(221, 131)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(59, 13)
        Me.Label10.TabIndex = 19
        Me.Label10.Text = "PinCode"
        '
        'txtPrintCity
        '
        Me.txtPrintCity.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintCity.Location = New System.Drawing.Point(89, 127)
        Me.txtPrintCity.MaxLength = 100
        Me.txtPrintCity.Name = "txtPrintCity"
        Me.txtPrintCity.Size = New System.Drawing.Size(128, 21)
        Me.txtPrintCity.TabIndex = 18
        Me.txtPrintCity.Tag = "0"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(12, 131)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(32, 13)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "City"
        '
        'txtPrintAddress2
        '
        Me.txtPrintAddress2.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintAddress2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintAddress2.Location = New System.Drawing.Point(89, 103)
        Me.txtPrintAddress2.MaxLength = 100
        Me.txtPrintAddress2.Name = "txtPrintAddress2"
        Me.txtPrintAddress2.Size = New System.Drawing.Size(326, 21)
        Me.txtPrintAddress2.TabIndex = 16
        Me.txtPrintAddress2.Tag = "0"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(12, 107)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(72, 13)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Address 2"
        '
        'txtPrintAddress1
        '
        Me.txtPrintAddress1.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintAddress1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintAddress1.Location = New System.Drawing.Point(89, 79)
        Me.txtPrintAddress1.MaxLength = 100
        Me.txtPrintAddress1.Name = "txtPrintAddress1"
        Me.txtPrintAddress1.Size = New System.Drawing.Size(326, 21)
        Me.txtPrintAddress1.TabIndex = 14
        Me.txtPrintAddress1.Tag = "0"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(12, 83)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(72, 13)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Address 1"
        '
        'txtPrintName
        '
        Me.txtPrintName.BackColor = System.Drawing.SystemColors.Window
        Me.txtPrintName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrintName.Location = New System.Drawing.Point(89, 46)
        Me.txtPrintName.MaxLength = 100
        Me.txtPrintName.Name = "txtPrintName"
        Me.txtPrintName.Size = New System.Drawing.Size(326, 21)
        Me.txtPrintName.TabIndex = 12
        Me.txtPrintName.Tag = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 50)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(44, 13)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Name"
        '
        'frmPrintEnvelope
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(861, 304)
        Me.Controls.Add(Me.grpPreview)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ToolStrip2)
        Me.Controls.Add(Me.pnlNotesEnglish)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmPrintEnvelope"
        Me.Text = "Envelope Print"
        Me.ToolStrip2.ResumeLayout(False)
        Me.ToolStrip2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlNotesEnglish.ResumeLayout(False)
        Me.pnlNotesEnglish.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.grpPreview.ResumeLayout(False)
        Me.grpPreview.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolStrip2 As System.Windows.Forms.ToolStrip
    Friend WithEvents btnToolPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnToolExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCompanyHelp As System.Windows.Forms.Button
    Friend WithEvents txtCompany As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btnCustomerHelp As System.Windows.Forms.Button
    Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pnlNotesEnglish As System.Windows.Forms.Panel
    Friend WithEvents txtNotesEnglish As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents rdoOnPrintedCover As System.Windows.Forms.RadioButton
    Friend WithEvents rdoOnBlankCover As System.Windows.Forms.RadioButton
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents grpPreview As System.Windows.Forms.GroupBox
    Friend WithEvents txtPrintAddress2 As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtPrintAddress1 As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtPrintName As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPrintPinCode As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtPrintCity As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtPrintCountry As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtPrintState As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtPrintMobileNo As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtPrintPhoneNo As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
End Class
