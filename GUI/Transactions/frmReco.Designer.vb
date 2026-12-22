<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReco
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
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReco))
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.dgTestDetail = New Skin.GroupByGrid
        Me.Code = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.chequeNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Chequedt = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ClearDt = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.lblTagName = New System.Windows.Forms.Label
        Me.cmbMode = New System.Windows.Forms.ComboBox
        Me.Button1 = New System.Windows.Forms.Button
        Me.cmbMonth = New System.Windows.Forms.ComboBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Button2 = New System.Windows.Forms.Button
        Me.Panel3.SuspendLayout()
        CType(Me.dgTestDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel3.Controls.Add(Me.dgTestDetail)
        Me.Panel3.Controls.Add(Me.lblTagName)
        Me.Panel3.Location = New System.Drawing.Point(8, 39)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(612, 439)
        Me.Panel3.TabIndex = 1
        '
        'dgTestDetail
        '
        Me.dgTestDetail.AllowUserToAddRows = False
        Me.dgTestDetail.AllowUserToDeleteRows = False
        Me.dgTestDetail.AllowUserToResizeRows = False
        Me.dgTestDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgTestDetail.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgTestDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.dgTestDetail.ColumnHeadersHeight = 25
        Me.dgTestDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Code, Me.chequeNo, Me.Chequedt, Me.ClearDt})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgTestDetail.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgTestDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgTestDetail.Location = New System.Drawing.Point(3, 3)
        Me.dgTestDetail.MultiSelect = False
        Me.dgTestDetail.Name = "dgTestDetail"
        Me.dgTestDetail.RowHeadersVisible = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 8.25!)
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White
        Me.dgTestDetail.RowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgTestDetail.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.SystemColors.Control
        Me.dgTestDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgTestDetail.Size = New System.Drawing.Size(606, 432)
        Me.dgTestDetail.TabIndex = 62
        '
        'Code
        '
        Me.Code.HeaderText = "Code"
        Me.Code.Name = "Code"
        Me.Code.ReadOnly = True
        Me.Code.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Code.Visible = False
        '
        'chequeNo
        '
        Me.chequeNo.HeaderText = "Cheque No"
        Me.chequeNo.Name = "chequeNo"
        Me.chequeNo.ReadOnly = True
        Me.chequeNo.Width = 200
        '
        'Chequedt
        '
        Me.Chequedt.HeaderText = "Cheque Dt"
        Me.Chequedt.Name = "Chequedt"
        Me.Chequedt.Width = 150
        '
        'ClearDt
        '
        Me.ClearDt.HeaderText = "Clear Dt"
        Me.ClearDt.Name = "ClearDt"
        Me.ClearDt.Width = 150
        '
        'lblTagName
        '
        Me.lblTagName.AutoSize = True
        Me.lblTagName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTagName.Location = New System.Drawing.Point(240, 38)
        Me.lblTagName.Name = "lblTagName"
        Me.lblTagName.Size = New System.Drawing.Size(0, 13)
        Me.lblTagName.TabIndex = 61
        '
        'cmbMode
        '
        Me.cmbMode.FormattingEnabled = True
        Me.cmbMode.Items.AddRange(New Object() {"Payment", "Receipt"})
        Me.cmbMode.Location = New System.Drawing.Point(284, 15)
        Me.cmbMode.Name = "cmbMode"
        Me.cmbMode.Size = New System.Drawing.Size(121, 21)
        Me.cmbMode.TabIndex = 63
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(425, 13)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 64
        Me.Button1.Text = "GO"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'cmbMonth
        '
        Me.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMonth.FormattingEnabled = True
        Me.cmbMonth.Items.AddRange(New Object() {"January", "February", "March", "April", "May", "June", "July", "Auguest", "September", "October", "November", "December"})
        Me.cmbMonth.Location = New System.Drawing.Point(64, 13)
        Me.cmbMonth.Name = "cmbMonth"
        Me.cmbMonth.Size = New System.Drawing.Size(155, 21)
        Me.cmbMonth.TabIndex = 66
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(12, 16)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(46, 13)
        Me.Label9.TabIndex = 65
        Me.Label9.Text = "Month"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(232, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 13)
        Me.Label1.TabIndex = 67
        Me.Label1.Text = "Mode"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(506, 13)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 68
        Me.Button2.Text = "&Save"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'frmReco
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(628, 495)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbMonth)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.cmbMode)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Panel3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmReco"
        Me.Text = "RECONCILATION"
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.dgTestDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents dgTestDetail As Skin.GroupByGrid
    Friend WithEvents lblTagName As System.Windows.Forms.Label
    Friend WithEvents cmbMode As System.Windows.Forms.ComboBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents cmbMonth As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Code As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chequeNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Chequedt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ClearDt As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
