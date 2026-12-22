<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBalanceSheetGroups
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBalanceSheetGroups))
        Me.pnlMain = New System.Windows.Forms.Panel
        Me.grpGroupLevel3 = New System.Windows.Forms.GroupBox
        Me.btnGroupLevel3Delete = New System.Windows.Forms.Button
        Me.btnGroupLevel3Add = New System.Windows.Forms.Button
        Me.txtGroupLevel3 = New System.Windows.Forms.TextBox
        Me.dgGroupLevel3 = New System.Windows.Forms.DataGridView
        Me.ScheduleCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ScheduleName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.grpGroupLevel2 = New System.Windows.Forms.GroupBox
        Me.btnGroupLevel2Delete = New System.Windows.Forms.Button
        Me.btnGroupLevel2Add = New System.Windows.Forms.Button
        Me.txtGroupLevel2 = New System.Windows.Forms.TextBox
        Me.dgGroupLevel2 = New System.Windows.Forms.DataGridView
        Me.SubGroupCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SubGroupName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.grpGroupLevel1 = New System.Windows.Forms.GroupBox
        Me.btnGroupLevel1Delete = New System.Windows.Forms.Button
        Me.btnGroupLevel1Add = New System.Windows.Forms.Button
        Me.txtGroupLevel1 = New System.Windows.Forms.TextBox
        Me.dgGroupLevel1 = New System.Windows.Forms.DataGridView
        Me.MainGroupCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.MainGroupName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlMain.SuspendLayout()
        Me.grpGroupLevel3.SuspendLayout()
        CType(Me.dgGroupLevel3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpGroupLevel2.SuspendLayout()
        CType(Me.dgGroupLevel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpGroupLevel1.SuspendLayout()
        CType(Me.dgGroupLevel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlMain
        '
        Me.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlMain.Controls.Add(Me.grpGroupLevel3)
        Me.pnlMain.Controls.Add(Me.grpGroupLevel2)
        Me.pnlMain.Controls.Add(Me.grpGroupLevel1)
        Me.pnlMain.Location = New System.Drawing.Point(2, 2)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Size = New System.Drawing.Size(872, 478)
        Me.pnlMain.TabIndex = 0
        '
        'grpGroupLevel3
        '
        Me.grpGroupLevel3.Controls.Add(Me.btnGroupLevel3Delete)
        Me.grpGroupLevel3.Controls.Add(Me.btnGroupLevel3Add)
        Me.grpGroupLevel3.Controls.Add(Me.txtGroupLevel3)
        Me.grpGroupLevel3.Controls.Add(Me.dgGroupLevel3)
        Me.grpGroupLevel3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.grpGroupLevel3.Location = New System.Drawing.Point(586, 5)
        Me.grpGroupLevel3.Name = "grpGroupLevel3"
        Me.grpGroupLevel3.Size = New System.Drawing.Size(281, 466)
        Me.grpGroupLevel3.TabIndex = 2
        Me.grpGroupLevel3.TabStop = False
        Me.grpGroupLevel3.Text = "Schedule"
        '
        'btnGroupLevel3Delete
        '
        Me.btnGroupLevel3Delete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGroupLevel3Delete.Location = New System.Drawing.Point(207, 437)
        Me.btnGroupLevel3Delete.Name = "btnGroupLevel3Delete"
        Me.btnGroupLevel3Delete.Size = New System.Drawing.Size(70, 25)
        Me.btnGroupLevel3Delete.TabIndex = 10
        Me.btnGroupLevel3Delete.Text = "&Delete"
        Me.btnGroupLevel3Delete.UseVisualStyleBackColor = True
        '
        'btnGroupLevel3Add
        '
        Me.btnGroupLevel3Add.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGroupLevel3Add.Location = New System.Drawing.Point(3, 437)
        Me.btnGroupLevel3Add.Name = "btnGroupLevel3Add"
        Me.btnGroupLevel3Add.Size = New System.Drawing.Size(70, 25)
        Me.btnGroupLevel3Add.TabIndex = 9
        Me.btnGroupLevel3Add.Text = "&Add"
        Me.btnGroupLevel3Add.UseVisualStyleBackColor = True
        '
        'txtGroupLevel3
        '
        Me.txtGroupLevel3.BackColor = System.Drawing.SystemColors.Window
        Me.txtGroupLevel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGroupLevel3.Location = New System.Drawing.Point(3, 415)
        Me.txtGroupLevel3.MaxLength = 100
        Me.txtGroupLevel3.Name = "txtGroupLevel3"
        Me.txtGroupLevel3.ReadOnly = True
        Me.txtGroupLevel3.Size = New System.Drawing.Size(274, 21)
        Me.txtGroupLevel3.TabIndex = 7
        Me.txtGroupLevel3.TabStop = False
        '
        'dgGroupLevel3
        '
        Me.dgGroupLevel3.AllowUserToAddRows = False
        Me.dgGroupLevel3.AllowUserToDeleteRows = False
        Me.dgGroupLevel3.AllowUserToResizeRows = False
        Me.dgGroupLevel3.BackgroundColor = System.Drawing.Color.Gray
        Me.dgGroupLevel3.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgGroupLevel3.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgGroupLevel3.ColumnHeadersHeight = 25
        Me.dgGroupLevel3.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ScheduleCode, Me.ScheduleName})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgGroupLevel3.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgGroupLevel3.EnableHeadersVisualStyles = False
        Me.dgGroupLevel3.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgGroupLevel3.Location = New System.Drawing.Point(3, 34)
        Me.dgGroupLevel3.MultiSelect = False
        Me.dgGroupLevel3.Name = "dgGroupLevel3"
        Me.dgGroupLevel3.ReadOnly = True
        Me.dgGroupLevel3.RowHeadersVisible = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White
        Me.dgGroupLevel3.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgGroupLevel3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgGroupLevel3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgGroupLevel3.Size = New System.Drawing.Size(274, 379)
        Me.dgGroupLevel3.TabIndex = 8
        '
        'ScheduleCode
        '
        Me.ScheduleCode.HeaderText = "Code"
        Me.ScheduleCode.Name = "ScheduleCode"
        Me.ScheduleCode.ReadOnly = True
        Me.ScheduleCode.Width = 50
        '
        'ScheduleName
        '
        Me.ScheduleName.HeaderText = "Name"
        Me.ScheduleName.Name = "ScheduleName"
        Me.ScheduleName.ReadOnly = True
        Me.ScheduleName.Width = 180
        '
        'grpGroupLevel2
        '
        Me.grpGroupLevel2.Controls.Add(Me.btnGroupLevel2Delete)
        Me.grpGroupLevel2.Controls.Add(Me.btnGroupLevel2Add)
        Me.grpGroupLevel2.Controls.Add(Me.txtGroupLevel2)
        Me.grpGroupLevel2.Controls.Add(Me.dgGroupLevel2)
        Me.grpGroupLevel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.grpGroupLevel2.Location = New System.Drawing.Point(295, 5)
        Me.grpGroupLevel2.Name = "grpGroupLevel2"
        Me.grpGroupLevel2.Size = New System.Drawing.Size(284, 466)
        Me.grpGroupLevel2.TabIndex = 4
        Me.grpGroupLevel2.TabStop = False
        Me.grpGroupLevel2.Text = "Sub Group"
        '
        'btnGroupLevel2Delete
        '
        Me.btnGroupLevel2Delete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGroupLevel2Delete.Location = New System.Drawing.Point(210, 437)
        Me.btnGroupLevel2Delete.Name = "btnGroupLevel2Delete"
        Me.btnGroupLevel2Delete.Size = New System.Drawing.Size(70, 25)
        Me.btnGroupLevel2Delete.TabIndex = 7
        Me.btnGroupLevel2Delete.Text = "&Delete"
        Me.btnGroupLevel2Delete.UseVisualStyleBackColor = True
        '
        'btnGroupLevel2Add
        '
        Me.btnGroupLevel2Add.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGroupLevel2Add.Location = New System.Drawing.Point(4, 437)
        Me.btnGroupLevel2Add.Name = "btnGroupLevel2Add"
        Me.btnGroupLevel2Add.Size = New System.Drawing.Size(70, 25)
        Me.btnGroupLevel2Add.TabIndex = 6
        Me.btnGroupLevel2Add.Text = "&Add"
        Me.btnGroupLevel2Add.UseVisualStyleBackColor = True
        '
        'txtGroupLevel2
        '
        Me.txtGroupLevel2.BackColor = System.Drawing.SystemColors.Window
        Me.txtGroupLevel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGroupLevel2.Location = New System.Drawing.Point(4, 415)
        Me.txtGroupLevel2.MaxLength = 100
        Me.txtGroupLevel2.Name = "txtGroupLevel2"
        Me.txtGroupLevel2.ReadOnly = True
        Me.txtGroupLevel2.Size = New System.Drawing.Size(276, 21)
        Me.txtGroupLevel2.TabIndex = 5
        Me.txtGroupLevel2.TabStop = False
        '
        'dgGroupLevel2
        '
        Me.dgGroupLevel2.AllowUserToAddRows = False
        Me.dgGroupLevel2.AllowUserToDeleteRows = False
        Me.dgGroupLevel2.AllowUserToResizeRows = False
        Me.dgGroupLevel2.BackgroundColor = System.Drawing.Color.Gray
        Me.dgGroupLevel2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgGroupLevel2.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgGroupLevel2.ColumnHeadersHeight = 25
        Me.dgGroupLevel2.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SubGroupCode, Me.SubGroupName})
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgGroupLevel2.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgGroupLevel2.EnableHeadersVisualStyles = False
        Me.dgGroupLevel2.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgGroupLevel2.Location = New System.Drawing.Point(4, 34)
        Me.dgGroupLevel2.MultiSelect = False
        Me.dgGroupLevel2.Name = "dgGroupLevel2"
        Me.dgGroupLevel2.ReadOnly = True
        Me.dgGroupLevel2.RowHeadersVisible = False
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White
        Me.dgGroupLevel2.RowsDefaultCellStyle = DataGridViewCellStyle6
        Me.dgGroupLevel2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgGroupLevel2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgGroupLevel2.Size = New System.Drawing.Size(276, 379)
        Me.dgGroupLevel2.TabIndex = 5
        '
        'SubGroupCode
        '
        Me.SubGroupCode.HeaderText = "Code"
        Me.SubGroupCode.Name = "SubGroupCode"
        Me.SubGroupCode.ReadOnly = True
        Me.SubGroupCode.Width = 50
        '
        'SubGroupName
        '
        Me.SubGroupName.HeaderText = "Name"
        Me.SubGroupName.Name = "SubGroupName"
        Me.SubGroupName.ReadOnly = True
        Me.SubGroupName.Width = 180
        '
        'grpGroupLevel1
        '
        Me.grpGroupLevel1.Controls.Add(Me.btnGroupLevel1Delete)
        Me.grpGroupLevel1.Controls.Add(Me.btnGroupLevel1Add)
        Me.grpGroupLevel1.Controls.Add(Me.txtGroupLevel1)
        Me.grpGroupLevel1.Controls.Add(Me.dgGroupLevel1)
        Me.grpGroupLevel1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpGroupLevel1.Location = New System.Drawing.Point(4, 5)
        Me.grpGroupLevel1.Name = "grpGroupLevel1"
        Me.grpGroupLevel1.Size = New System.Drawing.Size(284, 466)
        Me.grpGroupLevel1.TabIndex = 0
        Me.grpGroupLevel1.TabStop = False
        Me.grpGroupLevel1.Text = "Main Group"
        '
        'btnGroupLevel1Delete
        '
        Me.btnGroupLevel1Delete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGroupLevel1Delete.Location = New System.Drawing.Point(209, 437)
        Me.btnGroupLevel1Delete.Name = "btnGroupLevel1Delete"
        Me.btnGroupLevel1Delete.Size = New System.Drawing.Size(70, 25)
        Me.btnGroupLevel1Delete.TabIndex = 3
        Me.btnGroupLevel1Delete.Text = "&Delete"
        Me.btnGroupLevel1Delete.UseVisualStyleBackColor = True
        '
        'btnGroupLevel1Add
        '
        Me.btnGroupLevel1Add.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGroupLevel1Add.Location = New System.Drawing.Point(4, 437)
        Me.btnGroupLevel1Add.Name = "btnGroupLevel1Add"
        Me.btnGroupLevel1Add.Size = New System.Drawing.Size(70, 25)
        Me.btnGroupLevel1Add.TabIndex = 2
        Me.btnGroupLevel1Add.Text = "&Add"
        Me.btnGroupLevel1Add.UseVisualStyleBackColor = True
        '
        'txtGroupLevel1
        '
        Me.txtGroupLevel1.BackColor = System.Drawing.SystemColors.Window
        Me.txtGroupLevel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGroupLevel1.Location = New System.Drawing.Point(4, 415)
        Me.txtGroupLevel1.MaxLength = 100
        Me.txtGroupLevel1.Name = "txtGroupLevel1"
        Me.txtGroupLevel1.ReadOnly = True
        Me.txtGroupLevel1.Size = New System.Drawing.Size(275, 21)
        Me.txtGroupLevel1.TabIndex = 4
        Me.txtGroupLevel1.TabStop = False
        '
        'dgGroupLevel1
        '
        Me.dgGroupLevel1.AllowUserToAddRows = False
        Me.dgGroupLevel1.AllowUserToDeleteRows = False
        Me.dgGroupLevel1.AllowUserToResizeRows = False
        Me.dgGroupLevel1.BackgroundColor = System.Drawing.Color.Gray
        Me.dgGroupLevel1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgGroupLevel1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.dgGroupLevel1.ColumnHeadersHeight = 25
        Me.dgGroupLevel1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.MainGroupCode, Me.MainGroupName})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgGroupLevel1.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgGroupLevel1.EnableHeadersVisualStyles = False
        Me.dgGroupLevel1.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgGroupLevel1.Location = New System.Drawing.Point(4, 34)
        Me.dgGroupLevel1.MultiSelect = False
        Me.dgGroupLevel1.Name = "dgGroupLevel1"
        Me.dgGroupLevel1.ReadOnly = True
        Me.dgGroupLevel1.RowHeadersVisible = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White
        Me.dgGroupLevel1.RowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgGroupLevel1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgGroupLevel1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgGroupLevel1.Size = New System.Drawing.Size(275, 379)
        Me.dgGroupLevel1.TabIndex = 1
        '
        'MainGroupCode
        '
        Me.MainGroupCode.HeaderText = "Code"
        Me.MainGroupCode.Name = "MainGroupCode"
        Me.MainGroupCode.ReadOnly = True
        Me.MainGroupCode.Width = 50
        '
        'MainGroupName
        '
        Me.MainGroupName.HeaderText = "Name"
        Me.MainGroupName.Name = "MainGroupName"
        Me.MainGroupName.ReadOnly = True
        Me.MainGroupName.Width = 180
        '
        'frmBalanceSheetGroups
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(874, 481)
        Me.Controls.Add(Me.pnlMain)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmBalanceSheetGroups"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Balance Sheet Groups"
        Me.pnlMain.ResumeLayout(False)
        Me.grpGroupLevel3.ResumeLayout(False)
        Me.grpGroupLevel3.PerformLayout()
        CType(Me.dgGroupLevel3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpGroupLevel2.ResumeLayout(False)
        Me.grpGroupLevel2.PerformLayout()
        CType(Me.dgGroupLevel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpGroupLevel1.ResumeLayout(False)
        Me.grpGroupLevel1.PerformLayout()
        CType(Me.dgGroupLevel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlMain As System.Windows.Forms.Panel
    Friend WithEvents grpGroupLevel3 As System.Windows.Forms.GroupBox
    Friend WithEvents grpGroupLevel2 As System.Windows.Forms.GroupBox
    Friend WithEvents grpGroupLevel1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgGroupLevel1 As System.Windows.Forms.DataGridView
    Friend WithEvents dgGroupLevel3 As System.Windows.Forms.DataGridView
    Friend WithEvents dgGroupLevel2 As System.Windows.Forms.DataGridView
    Friend WithEvents txtGroupLevel1 As System.Windows.Forms.TextBox
    Friend WithEvents btnGroupLevel1Add As System.Windows.Forms.Button
    Friend WithEvents btnGroupLevel1Delete As System.Windows.Forms.Button
    Friend WithEvents txtGroupLevel2 As System.Windows.Forms.TextBox
    Friend WithEvents txtGroupLevel3 As System.Windows.Forms.TextBox
    Friend WithEvents btnGroupLevel2Delete As System.Windows.Forms.Button
    Friend WithEvents btnGroupLevel2Add As System.Windows.Forms.Button
    Friend WithEvents btnGroupLevel3Delete As System.Windows.Forms.Button
    Friend WithEvents btnGroupLevel3Add As System.Windows.Forms.Button
    Friend WithEvents ScheduleCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ScheduleName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SubGroupCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SubGroupName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MainGroupCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MainGroupName As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
