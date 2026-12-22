<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTaxSetup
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
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTaxSetup))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.chkIsDefault = New System.Windows.Forms.CheckBox
        Me.lblTaxName = New System.Windows.Forms.Label
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.txtTaxPercentage = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.dtpEffectiveDate = New System.Windows.Forms.DateTimePicker
        Me.Label2 = New System.Windows.Forms.Label
        Me.dgTaxDetail = New System.Windows.Forms.DataGridView
        Me.TaxDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailValue = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxDetailEffectiveDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IsDefault = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.dgTaxHeader = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TaxName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.dgTaxDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgTaxHeader, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HeaderToolBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(1, 53)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(533, 375)
        Me.TabControlMain.TabIndex = 0
        Me.TabControlMain.TabStop = False
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(525, 349)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.chkIsDefault)
        Me.Panel1.Controls.Add(Me.lblTaxName)
        Me.Panel1.Controls.Add(Me.btnDetailAdd)
        Me.Panel1.Controls.Add(Me.txtTaxPercentage)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.dtpEffectiveDate)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.dgTaxDetail)
        Me.Panel1.Controls.Add(Me.dgTaxHeader)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(519, 343)
        Me.Panel1.TabIndex = 1
        '
        'chkIsDefault
        '
        Me.chkIsDefault.AutoSize = True
        Me.chkIsDefault.Location = New System.Drawing.Point(397, 39)
        Me.chkIsDefault.Name = "chkIsDefault"
        Me.chkIsDefault.Size = New System.Drawing.Size(90, 17)
        Me.chkIsDefault.TabIndex = 35
        Me.chkIsDefault.Text = "Is Default"
        Me.chkIsDefault.UseVisualStyleBackColor = True
        '
        'lblTaxName
        '
        Me.lblTaxName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTaxName.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTaxName.Location = New System.Drawing.Point(213, 3)
        Me.lblTaxName.Name = "lblTaxName"
        Me.lblTaxName.Size = New System.Drawing.Size(301, 29)
        Me.lblTaxName.TabIndex = 34
        Me.lblTaxName.Text = "Tax Name"
        Me.lblTaxName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.AutoSize = True
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnDetailAdd.Location = New System.Drawing.Point(465, 63)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(49, 23)
        Me.btnDetailAdd.TabIndex = 33
        Me.btnDetailAdd.Text = "&Add"
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        '
        'txtTaxPercentage
        '
        Me.txtTaxPercentage.BackColor = System.Drawing.Color.White
        Me.txtTaxPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTaxPercentage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTaxPercentage.Location = New System.Drawing.Point(332, 38)
        Me.txtTaxPercentage.MaxLength = 10
        Me.txtTaxPercentage.Name = "txtTaxPercentage"
        Me.txtTaxPercentage.Required = False
        Me.txtTaxPercentage.ShowErrorIcon = True
        Me.txtTaxPercentage.Size = New System.Drawing.Size(56, 21)
        Me.txtTaxPercentage.TabIndex = 27
        Me.txtTaxPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTaxPercentage.TextBox = ""
        Me.txtTaxPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label13.Location = New System.Drawing.Point(220, 42)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(81, 13)
        Me.Label13.TabIndex = 26
        Me.Label13.Text = "Percentage"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'dtpEffectiveDate
        '
        Me.dtpEffectiveDate.Checked = False
        Me.dtpEffectiveDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpEffectiveDate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dtpEffectiveDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEffectiveDate.Location = New System.Drawing.Point(332, 65)
        Me.dtpEffectiveDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpEffectiveDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpEffectiveDate.Name = "dtpEffectiveDate"
        Me.dtpEffectiveDate.ShowUpDown = True
        Me.dtpEffectiveDate.Size = New System.Drawing.Size(131, 20)
        Me.dtpEffectiveDate.TabIndex = 15
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(220, 69)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(99, 13)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Effective Date"
        '
        'dgTaxDetail
        '
        Me.dgTaxDetail.AllowUserToAddRows = False
        Me.dgTaxDetail.AllowUserToDeleteRows = False
        Me.dgTaxDetail.AllowUserToResizeRows = False
        Me.dgTaxDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgTaxDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgTaxDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgTaxDetail.ColumnHeadersHeight = 25
        Me.dgTaxDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.TaxDetailCode, Me.TaxDetailHeaderCode, Me.TaxDetailValue, Me.TaxDetailEffectiveDate, Me.IsDefault})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgTaxDetail.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgTaxDetail.EnableHeadersVisualStyles = False
        Me.dgTaxDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgTaxDetail.Location = New System.Drawing.Point(213, 93)
        Me.dgTaxDetail.MultiSelect = False
        Me.dgTaxDetail.Name = "dgTaxDetail"
        Me.dgTaxDetail.ReadOnly = True
        Me.dgTaxDetail.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White
        Me.dgTaxDetail.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgTaxDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgTaxDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgTaxDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgTaxDetail.Size = New System.Drawing.Size(302, 246)
        Me.dgTaxDetail.TabIndex = 3
        '
        'TaxDetailCode
        '
        Me.TaxDetailCode.HeaderText = "Code"
        Me.TaxDetailCode.Name = "TaxDetailCode"
        Me.TaxDetailCode.ReadOnly = True
        Me.TaxDetailCode.Visible = False
        '
        'TaxDetailHeaderCode
        '
        Me.TaxDetailHeaderCode.HeaderText = "HeaderCode"
        Me.TaxDetailHeaderCode.Name = "TaxDetailHeaderCode"
        Me.TaxDetailHeaderCode.ReadOnly = True
        Me.TaxDetailHeaderCode.Visible = False
        '
        'TaxDetailValue
        '
        Me.TaxDetailValue.HeaderText = "Percentage"
        Me.TaxDetailValue.Name = "TaxDetailValue"
        Me.TaxDetailValue.ReadOnly = True
        '
        'TaxDetailEffectiveDate
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.Format = "dd-MM-yyyy"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.TaxDetailEffectiveDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.TaxDetailEffectiveDate.HeaderText = "Date"
        Me.TaxDetailEffectiveDate.Name = "TaxDetailEffectiveDate"
        Me.TaxDetailEffectiveDate.ReadOnly = True
        '
        'IsDefault
        '
        Me.IsDefault.HeaderText = "Default"
        Me.IsDefault.Name = "IsDefault"
        Me.IsDefault.ReadOnly = True
        Me.IsDefault.Width = 60
        '
        'dgTaxHeader
        '
        Me.dgTaxHeader.AllowUserToAddRows = False
        Me.dgTaxHeader.AllowUserToDeleteRows = False
        Me.dgTaxHeader.AllowUserToResizeRows = False
        Me.dgTaxHeader.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgTaxHeader.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgTaxHeader.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgTaxHeader.ColumnHeadersHeight = 25
        Me.dgTaxHeader.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.TaxName})
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgTaxHeader.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgTaxHeader.EnableHeadersVisualStyles = False
        Me.dgTaxHeader.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgTaxHeader.Location = New System.Drawing.Point(3, 3)
        Me.dgTaxHeader.MultiSelect = False
        Me.dgTaxHeader.Name = "dgTaxHeader"
        Me.dgTaxHeader.ReadOnly = True
        Me.dgTaxHeader.RowHeadersVisible = False
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White
        Me.dgTaxHeader.RowsDefaultCellStyle = DataGridViewCellStyle8
        Me.dgTaxHeader.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgTaxHeader.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgTaxHeader.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgTaxHeader.Size = New System.Drawing.Size(207, 336)
        Me.dgTaxHeader.TabIndex = 2
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'TaxName
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.TaxName.DefaultCellStyle = DataGridViewCellStyle6
        Me.TaxName.HeaderText = "Tax Name"
        Me.TaxName.Name = "TaxName"
        Me.TaxName.ReadOnly = True
        Me.TaxName.Width = 200
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnExit})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(535, 49)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 18
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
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
        Me.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'frmTaxSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(535, 427)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmTaxSetup"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tax Setup"
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgTaxDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgTaxHeader, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents dgTaxHeader As System.Windows.Forms.DataGridView
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgTaxDetail As System.Windows.Forms.DataGridView
    Friend WithEvents dtpEffectiveDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtTaxPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents lblTaxName As System.Windows.Forms.Label
    Friend WithEvents TaxDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailValue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxDetailEffectiveDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IsDefault As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents chkIsDefault As System.Windows.Forms.CheckBox
End Class
