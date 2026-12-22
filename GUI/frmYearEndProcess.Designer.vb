<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmYearEndProcess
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
        Me.pnlYearCreate = New System.Windows.Forms.Panel
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.btnYearCancel = New System.Windows.Forms.Button
        Me.btnYearCreate = New System.Windows.Forms.Button
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel
        Me.Label2 = New System.Windows.Forms.Label
        Me.dtpEndDate = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtYearShortName = New platinumTextbox.platinumTextBox
        Me.Label34 = New System.Windows.Forms.Label
        Me.dtpStartDate = New System.Windows.Forms.DateTimePicker
        Me.Label38 = New System.Windows.Forms.Label
        Me.txtYearName = New platinumTextbox.platinumTextBox
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.pgBar = New System.Windows.Forms.ProgressBar
        Me.btnProcess = New System.Windows.Forms.Button
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.pnlYearCreate.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlYearCreate
        '
        Me.pnlYearCreate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlYearCreate.Controls.Add(Me.Label5)
        Me.pnlYearCreate.Controls.Add(Me.Label4)
        Me.pnlYearCreate.Controls.Add(Me.btnYearCancel)
        Me.pnlYearCreate.Controls.Add(Me.btnYearCreate)
        Me.pnlYearCreate.Controls.Add(Me.StatusStrip1)
        Me.pnlYearCreate.Controls.Add(Me.Label2)
        Me.pnlYearCreate.Controls.Add(Me.dtpEndDate)
        Me.pnlYearCreate.Controls.Add(Me.Label1)
        Me.pnlYearCreate.Controls.Add(Me.txtYearShortName)
        Me.pnlYearCreate.Controls.Add(Me.Label34)
        Me.pnlYearCreate.Controls.Add(Me.dtpStartDate)
        Me.pnlYearCreate.Controls.Add(Me.Label38)
        Me.pnlYearCreate.Controls.Add(Me.txtYearName)
        Me.pnlYearCreate.Location = New System.Drawing.Point(1, 2)
        Me.pnlYearCreate.Name = "pnlYearCreate"
        Me.pnlYearCreate.Size = New System.Drawing.Size(485, 208)
        Me.pnlYearCreate.TabIndex = 4
        Me.pnlYearCreate.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.Blue
        Me.Label5.Location = New System.Drawing.Point(294, 73)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(113, 13)
        Me.Label5.TabIndex = 106
        Me.Label5.Text = "i.e. (2012-2013)"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.Blue
        Me.Label4.Location = New System.Drawing.Point(294, 46)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(81, 13)
        Me.Label4.TabIndex = 105
        Me.Label4.Text = "i.e. (12-13)"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnYearCancel
        '
        Me.btnYearCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnYearCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnYearCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnYearCancel.Location = New System.Drawing.Point(232, 159)
        Me.btnYearCancel.Name = "btnYearCancel"
        Me.btnYearCancel.Size = New System.Drawing.Size(74, 33)
        Me.btnYearCancel.TabIndex = 104
        Me.btnYearCancel.Text = "C&ancel"
        Me.btnYearCancel.UseVisualStyleBackColor = True
        '
        'btnYearCreate
        '
        Me.btnYearCreate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnYearCreate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnYearCreate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnYearCreate.Location = New System.Drawing.Point(157, 159)
        Me.btnYearCreate.Name = "btnYearCreate"
        Me.btnYearCreate.Size = New System.Drawing.Size(74, 33)
        Me.btnYearCreate.TabIndex = 5
        Me.btnYearCreate.Text = "&Create"
        Me.btnYearCreate.UseVisualStyleBackColor = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Dock = System.Windows.Forms.DockStyle.Top
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 0)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.StatusStrip1.Size = New System.Drawing.Size(483, 22)
        Me.StatusStrip1.TabIndex = 46
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(115, 17)
        Me.ToolStripStatusLabel1.Text = "Create New Year"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(75, 126)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 13)
        Me.Label2.TabIndex = 44
        Me.Label2.Text = "End Date"
        '
        'dtpEndDate
        '
        Me.dtpEndDate.Checked = False
        Me.dtpEndDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpEndDate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEndDate.Location = New System.Drawing.Point(165, 122)
        Me.dtpEndDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpEndDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.ShowUpDown = True
        Me.dtpEndDate.Size = New System.Drawing.Size(123, 20)
        Me.dtpEndDate.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(75, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 13)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Short Name"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtYearShortName
        '
        Me.txtYearShortName.BackColor = System.Drawing.Color.White
        Me.txtYearShortName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYearShortName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYearShortName.Location = New System.Drawing.Point(165, 42)
        Me.txtYearShortName.MaxLength = 15
        Me.txtYearShortName.Name = "txtYearShortName"
        Me.txtYearShortName.Required = False
        Me.txtYearShortName.ShowErrorIcon = True
        Me.txtYearShortName.Size = New System.Drawing.Size(123, 21)
        Me.txtYearShortName.TabIndex = 1
        Me.txtYearShortName.TextBox = ""
        Me.txtYearShortName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label34.Location = New System.Drawing.Point(75, 101)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(73, 13)
        Me.Label34.TabIndex = 40
        Me.Label34.Text = "Start Date"
        '
        'dtpStartDate
        '
        Me.dtpStartDate.Checked = False
        Me.dtpStartDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpStartDate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpStartDate.Location = New System.Drawing.Point(166, 96)
        Me.dtpStartDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpStartDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.ShowUpDown = True
        Me.dtpStartDate.Size = New System.Drawing.Size(122, 20)
        Me.dtpStartDate.TabIndex = 3
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label38.Location = New System.Drawing.Point(75, 73)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(44, 13)
        Me.Label38.TabIndex = 38
        Me.Label38.Text = "Name"
        Me.Label38.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtYearName
        '
        Me.txtYearName.BackColor = System.Drawing.Color.White
        Me.txtYearName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYearName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYearName.Location = New System.Drawing.Point(165, 69)
        Me.txtYearName.MaxLength = 50
        Me.txtYearName.Name = "txtYearName"
        Me.txtYearName.Required = False
        Me.txtYearName.ShowErrorIcon = True
        Me.txtYearName.Size = New System.Drawing.Size(123, 21)
        Me.txtYearName.TabIndex = 2
        Me.txtYearName.TextBox = ""
        Me.txtYearName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.pgBar)
        Me.Panel1.Controls.Add(Me.btnProcess)
        Me.Panel1.Controls.Add(Me.cmbCompany)
        Me.Panel1.Controls.Add(Me.Label44)
        Me.Panel1.Location = New System.Drawing.Point(1, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(484, 206)
        Me.Panel1.TabIndex = 5
        '
        'pgBar
        '
        Me.pgBar.Location = New System.Drawing.Point(6, 167)
        Me.pgBar.Name = "pgBar"
        Me.pgBar.Size = New System.Drawing.Size(472, 31)
        Me.pgBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pgBar.TabIndex = 7
        Me.pgBar.Visible = False
        '
        'btnProcess
        '
        Me.btnProcess.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProcess.Image = Global.GUI.My.Resources.Resources.Correct
        Me.btnProcess.Location = New System.Drawing.Point(187, 98)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(108, 44)
        Me.btnProcess.TabIndex = 6
        Me.btnProcess.Text = "&Process"
        Me.btnProcess.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(149, 16)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(258, 22)
        Me.cmbCompany.TabIndex = 2
        Me.cmbCompany.TabStop = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label44.Location = New System.Drawing.Point(76, 20)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(67, 13)
        Me.Label44.TabIndex = 1
        Me.Label44.Text = "Company"
        '
        'frmYearEndProcess
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(486, 212)
        Me.Controls.Add(Me.pnlYearCreate)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.MinimizeBox = False
        Me.Name = "frmYearEndProcess"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Year End Process"
        Me.pnlYearCreate.ResumeLayout(False)
        Me.pnlYearCreate.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlYearCreate As System.Windows.Forms.Panel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnYearCancel As System.Windows.Forms.Button
    Friend WithEvents btnYearCreate As System.Windows.Forms.Button
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents dtpEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtYearShortName As platinumTextbox.platinumTextBox
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents dtpStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents txtYearName As platinumTextbox.platinumTextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pgBar As System.Windows.Forms.ProgressBar
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
End Class
