<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSalesReturnRegister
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesReturnRegister))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmbReportType = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.btnCompanyHelp = New System.Windows.Forms.Button
        Me.txtCompany = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnToolPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnToolExit = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.picWaiting = New System.Windows.Forms.PictureBox
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.StatusLabelInstruction = New System.Windows.Forms.ToolStripStatusLabel
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.rdoGujaratiSearch = New System.Windows.Forms.RadioButton
        Me.rdoEnglishSearch = New System.Windows.Forms.RadioButton
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.dtpFromDate = New Platinum.platinumDateTextBox(Me.components)
        Me.dtpToDate = New Platinum.platinumDateTextBox(Me.components)
        Me.Panel1.SuspendLayout()
        Me.HeaderToolBar.SuspendLayout()
        CType(Me.picWaiting, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.dtpToDate)
        Me.Panel1.Controls.Add(Me.dtpFromDate)
        Me.Panel1.Controls.Add(Me.cmbReportType)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.btnCompanyHelp)
        Me.Panel1.Controls.Add(Me.txtCompany)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Location = New System.Drawing.Point(2, 47)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(528, 196)
        Me.Panel1.TabIndex = 15
        '
        'cmbReportType
        '
        Me.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbReportType.Enabled = False
        Me.cmbReportType.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbReportType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbReportType.FormattingEnabled = True
        Me.cmbReportType.Items.AddRange(New Object() {"Detail", "Summary"})
        Me.cmbReportType.Location = New System.Drawing.Point(153, 128)
        Me.cmbReportType.Name = "cmbReportType"
        Me.cmbReportType.Size = New System.Drawing.Size(101, 21)
        Me.cmbReportType.TabIndex = 13
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(46, 131)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(86, 13)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Report Type"
        '
        'btnCompanyHelp
        '
        Me.btnCompanyHelp.AutoSize = True
        Me.btnCompanyHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCompanyHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCompanyHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCompanyHelp.Location = New System.Drawing.Point(451, 45)
        Me.btnCompanyHelp.Name = "btnCompanyHelp"
        Me.btnCompanyHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCompanyHelp.TabIndex = 3
        Me.btnCompanyHelp.UseVisualStyleBackColor = True
        '
        'txtCompany
        '
        Me.txtCompany.BackColor = System.Drawing.SystemColors.Window
        Me.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCompany.Location = New System.Drawing.Point(153, 46)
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
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(46, 50)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 13)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Company"
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(46, 104)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "To Date"
        '
        'Label9
        '
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(46, 77)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(77, 13)
        Me.Label9.TabIndex = 4
        Me.Label9.Text = "From Date"
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnToolPrint, Me.ToolStripSeparator4, Me.btnToolExit, Me.ToolStripSeparator1, Me.ToolStripLabel2})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(1, 2)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(531, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 16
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
        'picWaiting
        '
        Me.picWaiting.BackColor = System.Drawing.Color.Transparent
        Me.picWaiting.Image = Global.GUI.My.Resources.Resources.Wait_Wheel_16X16
        Me.picWaiting.Location = New System.Drawing.Point(514, 249)
        Me.picWaiting.Name = "picWaiting"
        Me.picWaiting.Size = New System.Drawing.Size(16, 16)
        Me.picWaiting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picWaiting.TabIndex = 47
        Me.picWaiting.TabStop = False
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.Color.Lavender
        Me.StatusStrip1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabelInstruction})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 246)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode
        Me.StatusStrip1.Size = New System.Drawing.Size(532, 22)
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.TabIndex = 46
        Me.StatusStrip1.Text = "BottomStatusStrip"
        '
        'StatusLabelInstruction
        '
        Me.StatusLabelInstruction.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusLabelInstruction.ForeColor = System.Drawing.Color.Navy
        Me.StatusLabelInstruction.Name = "StatusLabelInstruction"
        Me.StatusLabelInstruction.Size = New System.Drawing.Size(86, 17)
        Me.StatusLabelInstruction.Text = "Instructions"
        Me.StatusLabelInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.rdoGujaratiSearch)
        Me.pnlHelpGrid.Controls.Add(Me.rdoEnglishSearch)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(2, 47)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(528, 196)
        Me.pnlHelpGrid.TabIndex = 48
        Me.pnlHelpGrid.Visible = False
        '
        'rdoGujaratiSearch
        '
        Me.rdoGujaratiSearch.AutoSize = True
        Me.rdoGujaratiSearch.Font = New System.Drawing.Font("Tansen Gujarati 2", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoGujaratiSearch.Location = New System.Drawing.Point(270, 9)
        Me.rdoGujaratiSearch.Name = "rdoGujaratiSearch"
        Me.rdoGujaratiSearch.Size = New System.Drawing.Size(69, 23)
        Me.rdoGujaratiSearch.TabIndex = 38
        Me.rdoGujaratiSearch.Text = "gaujratI"
        Me.rdoGujaratiSearch.UseVisualStyleBackColor = True
        '
        'rdoEnglishSearch
        '
        Me.rdoEnglishSearch.AutoSize = True
        Me.rdoEnglishSearch.Checked = True
        Me.rdoEnglishSearch.Location = New System.Drawing.Point(187, 12)
        Me.rdoEnglishSearch.Name = "rdoEnglishSearch"
        Me.rdoEnglishSearch.Size = New System.Drawing.Size(65, 17)
        Me.rdoEnglishSearch.TabIndex = 37
        Me.rdoEnglishSearch.TabStop = True
        Me.rdoEnglishSearch.Text = "English"
        Me.rdoEnglishSearch.UseVisualStyleBackColor = True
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
        Me.SearchControl.Size = New System.Drawing.Size(523, 152)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'dtpFromDate
        '
        Me.dtpFromDate.AllowBlank = False
        Me.dtpFromDate.AllowForwardDate = True
        Me.dtpFromDate.AllowPreious = True
        Me.dtpFromDate.BackColor = System.Drawing.Color.White
        Me.dtpFromDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpFromDate.CheckAcPeriod = True
        Me.dtpFromDate.CheckLockMonth = False
        Me.dtpFromDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFromDate.ForeColor = System.Drawing.Color.Black
        Me.dtpFromDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite
        Me.dtpFromDate.IsReadOnly = False
        Me.dtpFromDate.IsSendKey = True
        Me.dtpFromDate.Location = New System.Drawing.Point(153, 73)
        Me.dtpFromDate.Mask = "00/00/0000"
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(98, 21)
        Me.dtpFromDate.TabIndex = 5
        '
        'dtpToDate
        '
        Me.dtpToDate.AllowBlank = False
        Me.dtpToDate.AllowForwardDate = True
        Me.dtpToDate.AllowPreious = True
        Me.dtpToDate.BackColor = System.Drawing.Color.White
        Me.dtpToDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpToDate.CheckAcPeriod = True
        Me.dtpToDate.CheckLockMonth = False
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpToDate.ForeColor = System.Drawing.Color.Black
        Me.dtpToDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite
        Me.dtpToDate.IsReadOnly = False
        Me.dtpToDate.IsSendKey = True
        Me.dtpToDate.Location = New System.Drawing.Point(153, 100)
        Me.dtpToDate.Mask = "00/00/0000"
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(98, 21)
        Me.dtpToDate.TabIndex = 7
        '
        'frmSalesReturnRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(532, 268)
        Me.Controls.Add(Me.picWaiting)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.Name = "frmSalesReturnRegister"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sales Return Register"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        CType(Me.picWaiting, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents cmbReportType As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btnCompanyHelp As System.Windows.Forms.Button
    Friend WithEvents txtCompany As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnToolPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnToolExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents picWaiting As System.Windows.Forms.PictureBox
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabelInstruction As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents rdoGujaratiSearch As System.Windows.Forms.RadioButton
    Friend WithEvents rdoEnglishSearch As System.Windows.Forms.RadioButton
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents dtpFromDate As Platinum.platinumDateTextBox
    Friend WithEvents dtpToDate As Platinum.platinumDateTextBox
End Class
