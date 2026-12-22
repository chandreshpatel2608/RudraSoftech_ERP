<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLedgerRebuild
    Inherits System.Windows.Forms.Form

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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLedgerRebuild))
        Me.pnlHeader = New DividerPanel.DividerPanel
        Me.lblInstructions = New System.Windows.Forms.Label
        Me.lblHeading = New System.Windows.Forms.Label
        Me.pnlFooter = New DividerPanel.DividerPanel
        Me.btnExit = New System.Windows.Forms.Button
        Me.btnProcess = New System.Windows.Forms.Button
        Me.grpMain = New System.Windows.Forms.GroupBox
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgVoucher = New System.Windows.Forms.DataGridView
        Me.SalesHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.VoucherType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TotalRecords = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Status = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.lblVoucherType = New System.Windows.Forms.Label
        Me.lblRecords = New System.Windows.Forms.Label
        Me.pnlHeader.SuspendLayout()
        Me.pnlFooter.SuspendLayout()
        Me.grpMain.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgVoucher, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.AllowDrop = True
        Me.pnlHeader.BackColor = System.Drawing.SystemColors.Window
        Me.pnlHeader.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.pnlHeader.Controls.Add(Me.lblInstructions)
        Me.pnlHeader.Controls.Add(Me.lblHeading)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "dividerPanel2"
        Me.pnlHeader.Size = New System.Drawing.Size(766, 32)
        Me.pnlHeader.TabIndex = 11
        '
        'lblInstructions
        '
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstructions.Location = New System.Drawing.Point(413, 11)
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(364, 13)
        Me.lblInstructions.TabIndex = 1
        Me.lblInstructions.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(3, 6)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(140, 18)
        Me.lblHeading.TabIndex = 0
        Me.lblHeading.Text = "Ledger Rebuild"
        '
        'pnlFooter
        '
        Me.pnlFooter.AllowDrop = True
        Me.pnlFooter.BackColor = System.Drawing.SystemColors.Window
        Me.pnlFooter.BorderSide = System.Windows.Forms.Border3DSide.Top
        Me.pnlFooter.Controls.Add(Me.lblRecords)
        Me.pnlFooter.Controls.Add(Me.lblVoucherType)
        Me.pnlFooter.Controls.Add(Me.btnExit)
        Me.pnlFooter.Controls.Add(Me.btnProcess)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFooter.Location = New System.Drawing.Point(0, 568)
        Me.pnlFooter.Name = "dividerPanel1"
        Me.pnlFooter.Size = New System.Drawing.Size(766, 29)
        Me.pnlFooter.TabIndex = 12
        '
        'btnExit
        '
        Me.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(388, 3)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 24)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "E&xit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnProcess
        '
        Me.btnProcess.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnProcess.BackColor = System.Drawing.SystemColors.Control
        Me.btnProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProcess.Location = New System.Drawing.Point(313, 3)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(75, 24)
        Me.btnProcess.TabIndex = 3
        Me.btnProcess.Text = "&Process"
        Me.btnProcess.UseVisualStyleBackColor = False
        '
        'grpMain
        '
        Me.grpMain.Controls.Add(Me.cmbCompany)
        Me.grpMain.Controls.Add(Me.dtpToDate)
        Me.grpMain.Controls.Add(Me.Label1)
        Me.grpMain.Controls.Add(Me.dtpFromDate)
        Me.grpMain.Controls.Add(Me.Label9)
        Me.grpMain.Controls.Add(Me.Label2)
        Me.grpMain.Location = New System.Drawing.Point(1, 28)
        Me.grpMain.Name = "grpMain"
        Me.grpMain.Size = New System.Drawing.Size(764, 45)
        Me.grpMain.TabIndex = 34
        Me.grpMain.TabStop = False
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(80, 15)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(298, 22)
        Me.cmbCompany.TabIndex = 203
        '
        'dtpToDate
        '
        Me.dtpToDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(642, 16)
        Me.dtpToDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpToDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(102, 21)
        Me.dtpToDate.TabIndex = 16
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(581, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 13)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "To Date"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFromDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromDate.Location = New System.Drawing.Point(473, 16)
        Me.dtpFromDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpFromDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(103, 21)
        Me.dtpFromDate.TabIndex = 14
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(393, 20)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(75, 13)
        Me.Label9.TabIndex = 13
        Me.Label9.Text = "From Date"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(9, 20)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Company"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgVoucher)
        Me.GroupBox1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(1, 69)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(764, 497)
        Me.GroupBox1.TabIndex = 35
        Me.GroupBox1.TabStop = False
        '
        'dgVoucher
        '
        Me.dgVoucher.AllowUserToAddRows = False
        Me.dgVoucher.AllowUserToDeleteRows = False
        Me.dgVoucher.AllowUserToResizeRows = False
        Me.dgVoucher.BackgroundColor = System.Drawing.Color.LightGray
        Me.dgVoucher.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgVoucher.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgVoucher.ColumnHeadersHeight = 25
        Me.dgVoucher.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SalesHeaderCode, Me.VoucherType, Me.TotalRecords, Me.Status})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgVoucher.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgVoucher.EnableHeadersVisualStyles = False
        Me.dgVoucher.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgVoucher.Location = New System.Drawing.Point(5, 12)
        Me.dgVoucher.MultiSelect = False
        Me.dgVoucher.Name = "dgVoucher"
        Me.dgVoucher.RowHeadersVisible = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White
        Me.dgVoucher.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgVoucher.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgVoucher.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgVoucher.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgVoucher.Size = New System.Drawing.Size(755, 482)
        Me.dgVoucher.TabIndex = 5
        '
        'SalesHeaderCode
        '
        Me.SalesHeaderCode.HeaderText = "Code"
        Me.SalesHeaderCode.Name = "SalesHeaderCode"
        Me.SalesHeaderCode.Visible = False
        '
        'VoucherType
        '
        Me.VoucherType.HeaderText = "Voucher Type"
        Me.VoucherType.Name = "VoucherType"
        Me.VoucherType.ReadOnly = True
        Me.VoucherType.Width = 500
        '
        'TotalRecords
        '
        Me.TotalRecords.HeaderText = "Total Records"
        Me.TotalRecords.Name = "TotalRecords"
        Me.TotalRecords.ReadOnly = True
        Me.TotalRecords.Width = 150
        '
        'Status
        '
        Me.Status.HeaderText = "Status"
        Me.Status.Name = "Status"
        Me.Status.ReadOnly = True
        Me.Status.Width = 70
        '
        'lblVoucherType
        '
        Me.lblVoucherType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVoucherType.ForeColor = System.Drawing.Color.Blue
        Me.lblVoucherType.Location = New System.Drawing.Point(4, 7)
        Me.lblVoucherType.Name = "lblVoucherType"
        Me.lblVoucherType.Size = New System.Drawing.Size(221, 15)
        Me.lblVoucherType.TabIndex = 11
        Me.lblVoucherType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblRecords
        '
        Me.lblRecords.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecords.ForeColor = System.Drawing.Color.Red
        Me.lblRecords.Location = New System.Drawing.Point(226, 7)
        Me.lblRecords.Name = "lblRecords"
        Me.lblRecords.Size = New System.Drawing.Size(85, 15)
        Me.lblRecords.TabIndex = 12
        Me.lblRecords.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'frmLedgerRebuild
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(766, 597)
        Me.Controls.Add(Me.pnlFooter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.grpMain)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmLedgerRebuild"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFooter.ResumeLayout(False)
        Me.grpMain.ResumeLayout(False)
        Me.grpMain.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgVoucher, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents pnlHeader As DividerPanel.DividerPanel
    Private WithEvents lblInstructions As System.Windows.Forms.Label
    Private WithEvents lblHeading As System.Windows.Forms.Label
    Private WithEvents pnlFooter As DividerPanel.DividerPanel
    Friend WithEvents grpMain As System.Windows.Forms.GroupBox
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Private WithEvents btnExit As System.Windows.Forms.Button
    Private WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgVoucher As System.Windows.Forms.DataGridView
    Friend WithEvents SalesHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VoucherType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TotalRecords As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Status As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents lblRecords As System.Windows.Forms.Label
    Friend WithEvents lblVoucherType As System.Windows.Forms.Label
End Class
