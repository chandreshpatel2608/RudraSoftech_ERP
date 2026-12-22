<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOutStandingSMS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOutStandingSMS))
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator
        Me.btnSend = New System.Windows.Forms.ToolStripButton
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.tabCustomziedSMS = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.txtSearchMobileNo = New System.Windows.Forms.TextBox
        Me.txtSearchName = New System.Windows.Forms.TextBox
        Me.chkCheckAll = New System.Windows.Forms.CheckBox
        Me.dgAccountList = New System.Windows.Forms.DataGridView
        Me.SrNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SecreateCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.chkPrint = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtSMSMessage = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.NumTo = New System.Windows.Forms.NumericUpDown
        Me.NumFrom = New System.Windows.Forms.NumericUpDown
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.tabCustomziedSMS.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.dgAccountList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.NumTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumFrom, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.HeaderToolBar.Size = New System.Drawing.Size(645, 44)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 18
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
        'btnSend
        '
        Me.btnSend.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSend.Image = Global.GUI.My.Resources.Resources.Upload
        Me.btnSend.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSend.Name = "btnSend"
        Me.btnSend.Size = New System.Drawing.Size(43, 41)
        Me.btnSend.Text = "&Send"
        Me.btnSend.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.tabCustomziedSMS)
        Me.TabControl1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(-1, 45)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(646, 465)
        Me.TabControl1.TabIndex = 19
        '
        'tabCustomziedSMS
        '
        Me.tabCustomziedSMS.Controls.Add(Me.Panel1)
        Me.tabCustomziedSMS.Location = New System.Drawing.Point(4, 22)
        Me.tabCustomziedSMS.Name = "tabCustomziedSMS"
        Me.tabCustomziedSMS.Padding = New System.Windows.Forms.Padding(3)
        Me.tabCustomziedSMS.Size = New System.Drawing.Size(638, 439)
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
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(632, 433)
        Me.Panel1.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.txtSearchMobileNo)
        Me.Panel3.Controls.Add(Me.txtSearchName)
        Me.Panel3.Controls.Add(Me.chkCheckAll)
        Me.Panel3.Controls.Add(Me.dgAccountList)
        Me.Panel3.Location = New System.Drawing.Point(1, 59)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(627, 371)
        Me.Panel3.TabIndex = 1
        '
        'txtSearchMobileNo
        '
        Me.txtSearchMobileNo.BackColor = System.Drawing.Color.White
        Me.txtSearchMobileNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchMobileNo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchMobileNo.Location = New System.Drawing.Point(302, 5)
        Me.txtSearchMobileNo.MaxLength = 50
        Me.txtSearchMobileNo.Name = "txtSearchMobileNo"
        Me.txtSearchMobileNo.Size = New System.Drawing.Size(122, 22)
        Me.txtSearchMobileNo.TabIndex = 43
        Me.txtSearchMobileNo.Tag = "0"
        '
        'txtSearchName
        '
        Me.txtSearchName.BackColor = System.Drawing.Color.White
        Me.txtSearchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchName.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchName.Location = New System.Drawing.Point(55, 5)
        Me.txtSearchName.MaxLength = 50
        Me.txtSearchName.Name = "txtSearchName"
        Me.txtSearchName.Size = New System.Drawing.Size(246, 22)
        Me.txtSearchName.TabIndex = 42
        Me.txtSearchName.Tag = "0"
        '
        'chkCheckAll
        '
        Me.chkCheckAll.AutoSize = True
        Me.chkCheckAll.Location = New System.Drawing.Point(565, 7)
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
        Me.dgAccountList.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SrNo, Me.SupplierName, Me.SecreateCode, Me.Amount, Me.chkPrint})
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
        Me.dgAccountList.Location = New System.Drawing.Point(1, 31)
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
        Me.dgAccountList.Size = New System.Drawing.Size(623, 336)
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
        'Amount
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.Amount.DefaultCellStyle = DataGridViewCellStyle2
        Me.Amount.HeaderText = "Amount"
        Me.Amount.Name = "Amount"
        Me.Amount.Width = 120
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
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.txtSMSMessage)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.NumTo)
        Me.Panel2.Controls.Add(Me.NumFrom)
        Me.Panel2.Location = New System.Drawing.Point(1, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(626, 53)
        Me.Panel2.TabIndex = 0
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
        Me.txtSMSMessage.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSMSMessage.Location = New System.Drawing.Point(55, 3)
        Me.txtSMSMessage.MaxLength = 160
        Me.txtSMSMessage.Multiline = True
        Me.txtSMSMessage.Name = "txtSMSMessage"
        Me.txtSMSMessage.Size = New System.Drawing.Size(440, 44)
        Me.txtSMSMessage.TabIndex = 43
        Me.txtSMSMessage.Tag = "0"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(524, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(23, 13)
        Me.Label2.TabIndex = 21
        Me.Label2.Text = "To"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(506, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 13)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "From"
        '
        'NumTo
        '
        Me.NumTo.ForeColor = System.Drawing.Color.Blue
        Me.NumTo.Location = New System.Drawing.Point(553, 27)
        Me.NumTo.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.NumTo.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumTo.Name = "NumTo"
        Me.NumTo.Size = New System.Drawing.Size(68, 21)
        Me.NumTo.TabIndex = 19
        Me.NumTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NumTo.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'NumFrom
        '
        Me.NumFrom.ForeColor = System.Drawing.Color.Blue
        Me.NumFrom.Location = New System.Drawing.Point(553, 3)
        Me.NumFrom.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.NumFrom.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumFrom.Name = "NumFrom"
        Me.NumFrom.Size = New System.Drawing.Size(68, 21)
        Me.NumFrom.TabIndex = 18
        Me.NumFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NumFrom.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'frmOutStandingSMS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(645, 510)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmOutStandingSMS"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Customer OutStanding SMS"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.tabCustomziedSMS.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.dgAccountList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.NumTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumFrom, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents txtSearchMobileNo As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchName As System.Windows.Forms.TextBox
    Friend WithEvents chkCheckAll As System.Windows.Forms.CheckBox
    Friend WithEvents dgAccountList As System.Windows.Forms.DataGridView
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtSMSMessage As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents NumTo As System.Windows.Forms.NumericUpDown
    Friend WithEvents NumFrom As System.Windows.Forms.NumericUpDown
    Friend WithEvents SrNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SecreateCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Amount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkPrint As System.Windows.Forms.DataGridViewCheckBoxColumn
End Class
