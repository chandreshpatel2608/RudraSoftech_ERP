<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmShowReminder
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmShowReminder))
        Me.pnlHeader = New DividerPanel.DividerPanel
        Me.label1 = New System.Windows.Forms.Label
        Me.pnlFooter = New DividerPanel.DividerPanel
        Me.btnExit = New System.Windows.Forms.Button
        Me.btnAdd = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.RemiderDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.RemiderTime = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Subject = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Priority = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Statys = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.dtpUpToDate = New System.Windows.Forms.DateTimePicker
        Me.Label3 = New System.Windows.Forms.Label
        Me.pnlHeader.SuspendLayout()
        Me.pnlFooter.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.AllowDrop = True
        Me.pnlHeader.BackColor = System.Drawing.SystemColors.Window
        Me.pnlHeader.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.pnlHeader.Controls.Add(Me.label1)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "dividerPanel2"
        Me.pnlHeader.Size = New System.Drawing.Size(779, 32)
        Me.pnlHeader.TabIndex = 1
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label1.Location = New System.Drawing.Point(316, 6)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(147, 18)
        Me.label1.TabIndex = 0
        Me.label1.Text = "Show Reminder"
        '
        'pnlFooter
        '
        Me.pnlFooter.AllowDrop = True
        Me.pnlFooter.BackColor = System.Drawing.SystemColors.Window
        Me.pnlFooter.BorderSide = System.Windows.Forms.Border3DSide.Top
        Me.pnlFooter.Controls.Add(Me.btnExit)
        Me.pnlFooter.Controls.Add(Me.btnAdd)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFooter.Location = New System.Drawing.Point(0, 447)
        Me.pnlFooter.Name = "dividerPanel1"
        Me.pnlFooter.Size = New System.Drawing.Size(779, 30)
        Me.pnlFooter.TabIndex = 9
        '
        'btnExit
        '
        Me.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(390, 3)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(86, 24)
        Me.btnExit.TabIndex = 14
        Me.btnExit.Text = "E&xit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnAdd.BackColor = System.Drawing.SystemColors.Control
        Me.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(303, 3)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(86, 24)
        Me.btnAdd.TabIndex = 9
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'dgSearch
        '
        Me.dgSearch.AllowUserToAddRows = False
        Me.dgSearch.AllowUserToDeleteRows = False
        Me.dgSearch.AllowUserToResizeRows = False
        Me.dgSearch.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.RemiderDate, Me.RemiderTime, Me.Subject, Me.Priority, Me.Statys})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(1, 65)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(778, 380)
        Me.dgSearch.TabIndex = 10
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        Me.IneternalCode.Width = 80
        '
        'RemiderDate
        '
        DataGridViewCellStyle2.Format = "dd-MM-yy"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.RemiderDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.RemiderDate.HeaderText = "Date"
        Me.RemiderDate.Name = "RemiderDate"
        Me.RemiderDate.ReadOnly = True
        Me.RemiderDate.Width = 80
        '
        'RemiderTime
        '
        DataGridViewCellStyle3.Format = "t"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.RemiderTime.DefaultCellStyle = DataGridViewCellStyle3
        Me.RemiderTime.HeaderText = "Time"
        Me.RemiderTime.Name = "RemiderTime"
        Me.RemiderTime.ReadOnly = True
        '
        'Subject
        '
        Me.Subject.HeaderText = "Subject"
        Me.Subject.Name = "Subject"
        Me.Subject.ReadOnly = True
        Me.Subject.Width = 380
        '
        'Priority
        '
        Me.Priority.HeaderText = "Priority"
        Me.Priority.Name = "Priority"
        Me.Priority.ReadOnly = True
        Me.Priority.Width = 70
        '
        'Statys
        '
        Me.Statys.HeaderText = "Status"
        Me.Statys.Name = "Statys"
        Me.Statys.ReadOnly = True
        Me.Statys.Width = 70
        '
        'dtpUpToDate
        '
        Me.dtpUpToDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpUpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpUpToDate.Location = New System.Drawing.Point(92, 36)
        Me.dtpUpToDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpUpToDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpUpToDate.Name = "dtpUpToDate"
        Me.dtpUpToDate.Size = New System.Drawing.Size(112, 21)
        Me.dtpUpToDate.TabIndex = 13
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(9, 40)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 13)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "Up To Date"
        '
        'frmShowReminder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(779, 477)
        Me.Controls.Add(Me.dtpUpToDate)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.dgSearch)
        Me.Controls.Add(Me.pnlFooter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmShowReminder"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFooter.ResumeLayout(False)
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Private WithEvents pnlHeader As DividerPanel.DividerPanel
    Private WithEvents label1 As System.Windows.Forms.Label
    Private WithEvents pnlFooter As DividerPanel.DividerPanel
    Private WithEvents btnExit As System.Windows.Forms.Button
    Private WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RemiderDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RemiderTime As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Subject As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Priority As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Statys As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dtpUpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
End Class
