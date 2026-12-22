<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRepCustomerWiseOutStanding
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRepCustomerWiseOutStanding))
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnToolPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnToolExit = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.dtpAsOnDate = New Platinum.platinumDateTextBox(Me.components)
        Me.txtCity = New platinumTextbox.platinumTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.btnAgentHelp = New System.Windows.Forms.Button
        Me.txtAgent = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.cmbReportType = New System.Windows.Forms.ComboBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.btnCustomerHelp = New System.Windows.Forms.Button
        Me.txtCustomer = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnCompanyHelp = New System.Windows.Forms.Button
        Me.txtCompany = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.StatusLabelInstruction = New System.Windows.Forms.ToolStripStatusLabel
        Me.picWaiting = New System.Windows.Forms.PictureBox
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.txtCustomerGroup = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.picWaiting, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnToolPrint, Me.ToolStripSeparator4, Me.btnToolExit, Me.ToolStripSeparator1, Me.ToolStripLabel2})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(529, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 15
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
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
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 43)
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.AutoSize = False
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(200, 40)
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtCustomerGroup)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.dtpAsOnDate)
        Me.Panel1.Controls.Add(Me.txtCity)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.btnAgentHelp)
        Me.Panel1.Controls.Add(Me.txtAgent)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.cmbReportType)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.btnCustomerHelp)
        Me.Panel1.Controls.Add(Me.txtCustomer)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.btnCompanyHelp)
        Me.Panel1.Controls.Add(Me.txtCompany)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Location = New System.Drawing.Point(1, 46)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(526, 241)
        Me.Panel1.TabIndex = 0
        '
        'dtpAsOnDate
        '
        Me.dtpAsOnDate.AllowBlank = False
        Me.dtpAsOnDate.AllowForwardDate = True
        Me.dtpAsOnDate.AllowPreious = True
        Me.dtpAsOnDate.BackColor = System.Drawing.Color.White
        Me.dtpAsOnDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpAsOnDate.CheckAcPeriod = True
        Me.dtpAsOnDate.CheckLockMonth = False
        Me.dtpAsOnDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpAsOnDate.ForeColor = System.Drawing.Color.Black
        Me.dtpAsOnDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite
        Me.dtpAsOnDate.IsReadOnly = False
        Me.dtpAsOnDate.IsSendKey = True
        Me.dtpAsOnDate.Location = New System.Drawing.Point(167, 44)
        Me.dtpAsOnDate.Mask = "00/00/0000"
        Me.dtpAsOnDate.Name = "dtpAsOnDate"
        Me.dtpAsOnDate.Size = New System.Drawing.Size(98, 21)
        Me.dtpAsOnDate.TabIndex = 5
        '
        'txtCity
        '
        Me.txtCity.BackColor = System.Drawing.Color.White
        Me.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCity.Location = New System.Drawing.Point(167, 72)
        Me.txtCity.MaxLength = 50
        Me.txtCity.Name = "txtCity"
        Me.txtCity.Required = False
        Me.txtCity.ShowErrorIcon = True
        Me.txtCity.Size = New System.Drawing.Size(299, 21)
        Me.txtCity.TabIndex = 6
        Me.txtCity.TextBox = ""
        Me.txtCity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(52, 76)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(32, 13)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "City"
        '
        'btnAgentHelp
        '
        Me.btnAgentHelp.AutoSize = True
        Me.btnAgentHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnAgentHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnAgentHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAgentHelp.Location = New System.Drawing.Point(466, 154)
        Me.btnAgentHelp.Name = "btnAgentHelp"
        Me.btnAgentHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnAgentHelp.TabIndex = 8
        Me.btnAgentHelp.UseVisualStyleBackColor = True
        '
        'txtAgent
        '
        Me.txtAgent.BackColor = System.Drawing.SystemColors.Window
        Me.txtAgent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAgent.Enabled = False
        Me.txtAgent.Location = New System.Drawing.Point(167, 156)
        Me.txtAgent.MaxLength = 100
        Me.txtAgent.Name = "txtAgent"
        Me.txtAgent.ReadOnly = True
        Me.txtAgent.Size = New System.Drawing.Size(299, 21)
        Me.txtAgent.TabIndex = 17
        Me.txtAgent.TabStop = False
        Me.txtAgent.Tag = "0"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(52, 160)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Agent"
        '
        'cmbReportType
        '
        Me.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbReportType.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbReportType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbReportType.FormattingEnabled = True
        Me.cmbReportType.Items.AddRange(New Object() {"Detail", "Summary"})
        Me.cmbReportType.Location = New System.Drawing.Point(167, 184)
        Me.cmbReportType.Name = "cmbReportType"
        Me.cmbReportType.Size = New System.Drawing.Size(101, 21)
        Me.cmbReportType.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(52, 188)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 13)
        Me.Label5.TabIndex = 14
        Me.Label5.Text = "Report Type"
        '
        'btnCustomerHelp
        '
        Me.btnCustomerHelp.AutoSize = True
        Me.btnCustomerHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCustomerHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCustomerHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCustomerHelp.Location = New System.Drawing.Point(466, 126)
        Me.btnCustomerHelp.Name = "btnCustomerHelp"
        Me.btnCustomerHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCustomerHelp.TabIndex = 7
        Me.btnCustomerHelp.UseVisualStyleBackColor = True
        '
        'txtCustomer
        '
        Me.txtCustomer.BackColor = System.Drawing.SystemColors.Window
        Me.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomer.Enabled = False
        Me.txtCustomer.Location = New System.Drawing.Point(167, 128)
        Me.txtCustomer.MaxLength = 100
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.ReadOnly = True
        Me.txtCustomer.Size = New System.Drawing.Size(299, 21)
        Me.txtCustomer.TabIndex = 9
        Me.txtCustomer.TabStop = False
        Me.txtCustomer.Tag = "0"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 132)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Customer"
        '
        'btnCompanyHelp
        '
        Me.btnCompanyHelp.AutoSize = True
        Me.btnCompanyHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCompanyHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCompanyHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCompanyHelp.Location = New System.Drawing.Point(466, 14)
        Me.btnCompanyHelp.Name = "btnCompanyHelp"
        Me.btnCompanyHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCompanyHelp.TabIndex = 3
        Me.btnCompanyHelp.UseVisualStyleBackColor = True
        '
        'txtCompany
        '
        Me.txtCompany.BackColor = System.Drawing.SystemColors.Window
        Me.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCompany.Enabled = False
        Me.txtCompany.Location = New System.Drawing.Point(167, 16)
        Me.txtCompany.MaxLength = 100
        Me.txtCompany.Name = "txtCompany"
        Me.txtCompany.ReadOnly = True
        Me.txtCompany.Size = New System.Drawing.Size(299, 21)
        Me.txtCompany.TabIndex = 2
        Me.txtCompany.TabStop = False
        Me.txtCompany.Tag = "0"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(52, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Company"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(52, 48)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(78, 13)
        Me.Label9.TabIndex = 4
        Me.Label9.Text = "As On Date"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.Color.Lavender
        Me.StatusStrip1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabelInstruction})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 290)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode
        Me.StatusStrip1.Size = New System.Drawing.Size(529, 22)
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.TabIndex = 46
        Me.StatusStrip1.Text = "BottomStatusStrip"
        '
        'StatusLabelInstruction
        '
        Me.StatusLabelInstruction.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusLabelInstruction.ForeColor = System.Drawing.Color.Navy
        Me.StatusLabelInstruction.Name = "StatusLabelInstruction"
        Me.StatusLabelInstruction.Size = New System.Drawing.Size(198, 17)
        Me.StatusLabelInstruction.Text = "Instructions are going here..."
        Me.StatusLabelInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'picWaiting
        '
        Me.picWaiting.BackColor = System.Drawing.Color.Transparent
        Me.picWaiting.Image = Global.GUI.My.Resources.Resources.Wait_Wheel_16X16
        Me.picWaiting.Location = New System.Drawing.Point(508, 292)
        Me.picWaiting.Name = "picWaiting"
        Me.picWaiting.Size = New System.Drawing.Size(16, 16)
        Me.picWaiting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picWaiting.TabIndex = 47
        Me.picWaiting.TabStop = False
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(1, 46)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(527, 241)
        Me.pnlHelpGrid.TabIndex = 48
        Me.pnlHelpGrid.Visible = False
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(489, 9)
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
        Me.lblHelpName.Location = New System.Drawing.Point(10, 14)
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
        Me.SearchControl.Size = New System.Drawing.Size(523, 196)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'txtCustomerGroup
        '
        Me.txtCustomerGroup.BackColor = System.Drawing.SystemColors.Window
        Me.txtCustomerGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomerGroup.Enabled = False
        Me.txtCustomerGroup.Location = New System.Drawing.Point(167, 100)
        Me.txtCustomerGroup.MaxLength = 100
        Me.txtCustomerGroup.Name = "txtCustomerGroup"
        Me.txtCustomerGroup.ReadOnly = True
        Me.txtCustomerGroup.Size = New System.Drawing.Size(299, 21)
        Me.txtCustomerGroup.TabIndex = 22
        Me.txtCustomerGroup.TabStop = False
        Me.txtCustomerGroup.Tag = "0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(52, 104)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(112, 13)
        Me.Label6.TabIndex = 21
        Me.Label6.Text = "Customer Group"
        '
        'frmRepCustomerWiseOutStanding
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(529, 312)
        Me.Controls.Add(Me.picWaiting)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmRepCustomerWiseOutStanding"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CustomerWise OutStanding"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.picWaiting, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnToolPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnToolExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCompanyHelp As System.Windows.Forms.Button
    Friend WithEvents txtCompany As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabelInstruction As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents picWaiting As System.Windows.Forms.PictureBox
    Friend WithEvents btnCustomerHelp As System.Windows.Forms.Button
    Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents cmbReportType As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtAgent As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnAgentHelp As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtCity As platinumTextbox.platinumTextBox
    Friend WithEvents dtpAsOnDate As Platinum.platinumDateTextBox
    Friend WithEvents txtCustomerGroup As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
End Class
