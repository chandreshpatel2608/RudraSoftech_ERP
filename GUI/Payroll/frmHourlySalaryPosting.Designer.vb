<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHourlySalaryPosting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmHourlySalaryPosting))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnToolSave = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnToolPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.btnImport = New System.Windows.Forms.ToolStripButton
        Me.btnToolExit = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.grpMain = New System.Windows.Forms.GroupBox
        Me.dtpDocumentDate = New System.Windows.Forms.DateTimePicker
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnProcess = New System.Windows.Forms.Button
        Me.pnlReportData = New System.Windows.Forms.Panel
        Me.dgPayrollData = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Code = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Name = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Hour = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HourlyRate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Total = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ESI = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UPAD = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LOAN = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NetAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.pnlImport = New System.Windows.Forms.Panel
        Me.btnImportClose = New System.Windows.Forms.Button
        Me.btnImportProcess = New System.Windows.Forms.Button
        Me.btnOpenPath = New System.Windows.Forms.Button
        Me.txtFilePath = New platinumTextbox.platinumTextBox
        Me.Label12 = New System.Windows.Forms.Label
        Me.dlgOpenFile = New System.Windows.Forms.OpenFileDialog
        Me.HeaderToolBar.SuspendLayout()
        Me.grpMain.SuspendLayout()
        Me.pnlReportData.SuspendLayout()
        CType(Me.dgPayrollData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.pnlImport.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnToolSave, Me.ToolStripSeparator4, Me.btnToolPrint, Me.ToolStripSeparator1, Me.btnImport, Me.btnToolExit, Me.ToolStripLabel1})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(998, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 5
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnToolSave
        '
        Me.btnToolSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolSave.Image = Global.GUI.My.Resources.Resources.Save
        Me.btnToolSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolSave.Name = "btnToolSave"
        Me.btnToolSave.Size = New System.Drawing.Size(43, 40)
        Me.btnToolSave.Text = "&Save"
        Me.btnToolSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 43)
        '
        'btnToolPrint
        '
        Me.btnToolPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolPrint.Image = CType(resources.GetObject("btnToolPrint.Image"), System.Drawing.Image)
        Me.btnToolPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolPrint.Name = "btnToolPrint"
        Me.btnToolPrint.Size = New System.Drawing.Size(42, 40)
        Me.btnToolPrint.Text = "&Print"
        Me.btnToolPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 43)
        '
        'btnImport
        '
        Me.btnImport.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImport.Image = CType(resources.GetObject("btnImport.Image"), System.Drawing.Image)
        Me.btnImport.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnImport.Name = "btnImport"
        Me.btnImport.Size = New System.Drawing.Size(126, 40)
        Me.btnImport.Text = "&Import Attedance"
        Me.btnImport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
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
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.AutoSize = False
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(130, 40)
        '
        'grpMain
        '
        Me.grpMain.Controls.Add(Me.dtpDocumentDate)
        Me.grpMain.Controls.Add(Me.Label3)
        Me.grpMain.Controls.Add(Me.txtNotes)
        Me.grpMain.Controls.Add(Me.Label2)
        Me.grpMain.Controls.Add(Me.btnProcess)
        Me.grpMain.Location = New System.Drawing.Point(2, 40)
        Me.grpMain.Name = "grpMain"
        Me.grpMain.Size = New System.Drawing.Size(995, 86)
        Me.grpMain.TabIndex = 0
        Me.grpMain.TabStop = False
        '
        'dtpDocumentDate
        '
        Me.dtpDocumentDate.CustomFormat = "MMMM/yy"
        Me.dtpDocumentDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDocumentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDocumentDate.Location = New System.Drawing.Point(115, 27)
        Me.dtpDocumentDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpDocumentDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpDocumentDate.Name = "dtpDocumentDate"
        Me.dtpDocumentDate.Size = New System.Drawing.Size(135, 21)
        Me.dtpDocumentDate.TabIndex = 177
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(7, 31)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(106, 13)
        Me.Label3.TabIndex = 178
        Me.Label3.Text = "Document Date"
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotes.Location = New System.Drawing.Point(115, 54)
        Me.txtNotes.MaxLength = 255
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(623, 21)
        Me.txtNotes.TabIndex = 175
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(7, 58)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 176
        Me.Label2.Text = "Notes"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnProcess
        '
        Me.btnProcess.AutoSize = True
        Me.btnProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProcess.Location = New System.Drawing.Point(650, 20)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(88, 28)
        Me.btnProcess.TabIndex = 4
        Me.btnProcess.Text = "&Process"
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'pnlReportData
        '
        Me.pnlReportData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlReportData.Controls.Add(Me.dgPayrollData)
        Me.pnlReportData.Controls.Add(Me.ToolStrip1)
        Me.pnlReportData.Controls.Add(Me.pnlImport)
        Me.pnlReportData.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlReportData.Location = New System.Drawing.Point(2, 131)
        Me.pnlReportData.Name = "pnlReportData"
        Me.pnlReportData.Size = New System.Drawing.Size(995, 450)
        Me.pnlReportData.TabIndex = 9
        '
        'dgPayrollData
        '
        Me.dgPayrollData.AllowUserToAddRows = False
        Me.dgPayrollData.AllowUserToDeleteRows = False
        Me.dgPayrollData.AllowUserToResizeRows = False
        Me.dgPayrollData.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgPayrollData.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgPayrollData.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgPayrollData.ColumnHeadersHeight = 25
        Me.dgPayrollData.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.Code, Me.Name, Me.Hour, Me.HourlyRate, Me.Total, Me.ESI, Me.UPAD, Me.LOAN, Me.NetAmount})
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgPayrollData.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgPayrollData.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgPayrollData.Location = New System.Drawing.Point(2, 26)
        Me.dgPayrollData.MultiSelect = False
        Me.dgPayrollData.Name = "dgPayrollData"
        Me.dgPayrollData.RowHeadersVisible = False
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White
        Me.dgPayrollData.RowsDefaultCellStyle = DataGridViewCellStyle6
        Me.dgPayrollData.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgPayrollData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgPayrollData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgPayrollData.Size = New System.Drawing.Size(988, 419)
        Me.dgPayrollData.TabIndex = 143
        Me.dgPayrollData.TabStop = False
        '
        'RowStatus
        '
        Me.RowStatus.HeaderText = "RowStatus"
        Me.RowStatus.Name = "RowStatus"
        Me.RowStatus.Visible = False
        '
        'Code
        '
        Me.Code.HeaderText = "Code"
        Me.Code.Name = "Code"
        Me.Code.Visible = False
        '
        'Name
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        Me.Name.DefaultCellStyle = DataGridViewCellStyle2
        Me.Name.HeaderText = "Name"
        Me.Name.Name = "Name"
        Me.Name.ReadOnly = True
        Me.Name.Width = 300
        '
        'Hour
        '
        Me.Hour.HeaderText = "Hour"
        Me.Hour.Name = "Hour"
        Me.Hour.Width = 80
        '
        'HourlyRate
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.HourlyRate.DefaultCellStyle = DataGridViewCellStyle3
        Me.HourlyRate.HeaderText = "Salary"
        Me.HourlyRate.Name = "HourlyRate"
        Me.HourlyRate.ReadOnly = True
        Me.HourlyRate.Width = 80
        '
        'Total
        '
        Me.Total.HeaderText = "Total"
        Me.Total.Name = "Total"
        Me.Total.ReadOnly = True
        Me.Total.Width = 80
        '
        'ESI
        '
        Me.ESI.HeaderText = "E.S.I"
        Me.ESI.Name = "ESI"
        Me.ESI.Width = 80
        '
        'UPAD
        '
        Me.UPAD.HeaderText = "UPAD"
        Me.UPAD.Name = "UPAD"
        Me.UPAD.Width = 80
        '
        'LOAN
        '
        Me.LOAN.HeaderText = "LOAN"
        Me.LOAN.Name = "LOAN"
        Me.LOAN.Width = 80
        '
        'NetAmount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.NetAmount.DefaultCellStyle = DataGridViewCellStyle4
        Me.NetAmount.HeaderText = "Net Salary"
        Me.NetAmount.Name = "NetAmount"
        Me.NetAmount.Width = 120
        '
        'ToolStrip1
        '
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton1, Me.ToolStripLabel2})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(993, 25)
        Me.ToolStrip1.TabIndex = 1
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButton1.Image = Global.GUI.My.Resources.Resources.sales
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButton1.Text = "ToolStripButton1"
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel2.ForeColor = System.Drawing.Color.Blue
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(99, 22)
        Me.ToolStripLabel2.Text = "Payroll Data..."
        '
        'pnlImport
        '
        Me.pnlImport.Controls.Add(Me.btnImportClose)
        Me.pnlImport.Controls.Add(Me.btnImportProcess)
        Me.pnlImport.Controls.Add(Me.btnOpenPath)
        Me.pnlImport.Controls.Add(Me.txtFilePath)
        Me.pnlImport.Controls.Add(Me.Label12)
        Me.pnlImport.Location = New System.Drawing.Point(0, 28)
        Me.pnlImport.Name = "pnlImport"
        Me.pnlImport.Size = New System.Drawing.Size(708, 349)
        Me.pnlImport.TabIndex = 144
        Me.pnlImport.Visible = False
        '
        'btnImportClose
        '
        Me.btnImportClose.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnImportClose.BackColor = System.Drawing.SystemColors.Control
        Me.btnImportClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImportClose.Location = New System.Drawing.Point(354, 93)
        Me.btnImportClose.Name = "btnImportClose"
        Me.btnImportClose.Size = New System.Drawing.Size(75, 24)
        Me.btnImportClose.TabIndex = 180
        Me.btnImportClose.Text = "C&lose"
        Me.btnImportClose.UseVisualStyleBackColor = False
        '
        'btnImportProcess
        '
        Me.btnImportProcess.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnImportProcess.BackColor = System.Drawing.SystemColors.Control
        Me.btnImportProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImportProcess.Location = New System.Drawing.Point(280, 93)
        Me.btnImportProcess.Name = "btnImportProcess"
        Me.btnImportProcess.Size = New System.Drawing.Size(75, 24)
        Me.btnImportProcess.TabIndex = 179
        Me.btnImportProcess.Text = "P&rocess"
        Me.btnImportProcess.UseVisualStyleBackColor = False
        '
        'btnOpenPath
        '
        Me.btnOpenPath.AutoSize = True
        Me.btnOpenPath.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnOpenPath.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOpenPath.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpenPath.Location = New System.Drawing.Point(645, 50)
        Me.btnOpenPath.Name = "btnOpenPath"
        Me.btnOpenPath.Size = New System.Drawing.Size(32, 25)
        Me.btnOpenPath.TabIndex = 178
        Me.btnOpenPath.UseVisualStyleBackColor = True
        '
        'txtFilePath
        '
        Me.txtFilePath.BackColor = System.Drawing.Color.White
        Me.txtFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFilePath.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFilePath.Location = New System.Drawing.Point(121, 52)
        Me.txtFilePath.MaxLength = 100
        Me.txtFilePath.Name = "txtFilePath"
        Me.txtFilePath.ReadOnly = True
        Me.txtFilePath.Required = False
        Me.txtFilePath.ShowErrorIcon = True
        Me.txtFilePath.Size = New System.Drawing.Size(523, 21)
        Me.txtFilePath.TabIndex = 176
        Me.txtFilePath.TextBox = ""
        Me.txtFilePath.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(52, 56)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(64, 13)
        Me.Label12.TabIndex = 177
        Me.Label12.Text = "File Path"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dlgOpenFile
        '
        Me.dlgOpenFile.FileName = "OpenFileDialog1"
        '
        'frmHourlySalaryPosting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(998, 583)
        Me.Controls.Add(Me.pnlReportData)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.grpMain)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Salary Posting (Hourly)"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.grpMain.ResumeLayout(False)
        Me.grpMain.PerformLayout()
        Me.pnlReportData.ResumeLayout(False)
        Me.pnlReportData.PerformLayout()
        CType(Me.dgPayrollData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.pnlImport.ResumeLayout(False)
        Me.pnlImport.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnToolSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnToolExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents grpMain As System.Windows.Forms.GroupBox
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents pnlReportData As System.Windows.Forms.Panel
    Friend WithEvents dgPayrollData As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripButton1 As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents dtpDocumentDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Code As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Name As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Hour As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents HourlyRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Total As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ESI As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UPAD As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LOAN As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NetAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnToolPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnImport As System.Windows.Forms.ToolStripButton
    Friend WithEvents pnlImport As System.Windows.Forms.Panel
    Private WithEvents btnImportClose As System.Windows.Forms.Button
    Private WithEvents btnImportProcess As System.Windows.Forms.Button
    Friend WithEvents btnOpenPath As System.Windows.Forms.Button
    Friend WithEvents txtFilePath As platinumTextbox.platinumTextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents dlgOpenFile As System.Windows.Forms.OpenFileDialog
End Class
