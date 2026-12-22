<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBirthdaySMS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBirthdaySMS))
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator
        Me.btnSend = New System.Windows.Forms.ToolStripButton
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.tabCustomziedSMS = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.dtpBirthDate = New System.Windows.Forms.DateTimePicker
        Me.Label4 = New System.Windows.Forms.Label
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
        Me.lblCharacter = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtSMSMessage = New System.Windows.Forms.TextBox
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.Label5 = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.tabCustomziedSMS.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.dgAccountList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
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
        Me.TabControl1.Location = New System.Drawing.Point(0, 46)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(645, 464)
        Me.TabControl1.TabIndex = 19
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
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(631, 432)
        Me.Panel1.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.dtpToDate)
        Me.Panel3.Controls.Add(Me.Label5)
        Me.Panel3.Controls.Add(Me.dtpBirthDate)
        Me.Panel3.Controls.Add(Me.Label4)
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
        'dtpBirthDate
        '
        Me.dtpBirthDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBirthDate.Location = New System.Drawing.Point(134, 3)
        Me.dtpBirthDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpBirthDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpBirthDate.Name = "dtpBirthDate"
        Me.dtpBirthDate.ShowUpDown = True
        Me.dtpBirthDate.Size = New System.Drawing.Size(108, 21)
        Me.dtpBirthDate.TabIndex = 52
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(55, 7)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 13)
        Me.Label4.TabIndex = 53
        Me.Label4.Text = "Birth Date"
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
        Me.Panel2.Controls.Add(Me.lblCharacter)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.txtSMSMessage)
        Me.Panel2.Location = New System.Drawing.Point(1, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(626, 63)
        Me.Panel2.TabIndex = 0
        '
        'lblCharacter
        '
        Me.lblCharacter.AutoSize = True
        Me.lblCharacter.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCharacter.ForeColor = System.Drawing.Color.Red
        Me.lblCharacter.Location = New System.Drawing.Point(524, 24)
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
        Me.txtSMSMessage.MaxLength = 160
        Me.txtSMSMessage.Multiline = True
        Me.txtSMSMessage.Name = "txtSMSMessage"
        Me.txtSMSMessage.Size = New System.Drawing.Size(461, 55)
        Me.txtSMSMessage.TabIndex = 43
        Me.txtSMSMessage.Tag = "0"
        '
        'dtpToDate
        '
        Me.dtpToDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(279, 3)
        Me.dtpToDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpToDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.ShowUpDown = True
        Me.dtpToDate.Size = New System.Drawing.Size(108, 21)
        Me.dtpToDate.TabIndex = 54
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(250, 7)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(23, 13)
        Me.Label5.TabIndex = 55
        Me.Label5.Text = "To"
        '
        'frmBirthdaySMS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(645, 509)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmBirthdaySMS"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Birthday SMS"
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
    Friend WithEvents txtSearchCity As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchMobileNo As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchName As System.Windows.Forms.TextBox
    Friend WithEvents chkCheckAll As System.Windows.Forms.CheckBox
    Friend WithEvents dgAccountList As System.Windows.Forms.DataGridView
    Friend WithEvents SrNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SecreateCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PrintQty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerGroupCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkPrint As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblCharacter As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtSMSMessage As System.Windows.Forms.TextBox
    Friend WithEvents dtpBirthDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
