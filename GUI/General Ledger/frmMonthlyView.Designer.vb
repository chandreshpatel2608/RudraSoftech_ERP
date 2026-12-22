<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMonthlyView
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
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMonthlyView))
        Me.DividerPanel1 = New DividerPanel.DividerPanel
        Me.lblLedgerName = New System.Windows.Forms.Label
        Me.label1 = New System.Windows.Forms.Label
        Me.dgLedgerSummary = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DebitAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CreditAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BalanceAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DrCr = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DividerPanel1.SuspendLayout()
        CType(Me.dgLedgerSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DividerPanel1
        '
        Me.DividerPanel1.AllowDrop = True
        Me.DividerPanel1.BackColor = System.Drawing.SystemColors.Window
        Me.DividerPanel1.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.DividerPanel1.Controls.Add(Me.lblLedgerName)
        Me.DividerPanel1.Controls.Add(Me.label1)
        Me.DividerPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.DividerPanel1.Location = New System.Drawing.Point(0, 0)
        Me.DividerPanel1.Name = "DividerPanel1"
        Me.DividerPanel1.Size = New System.Drawing.Size(1011, 35)
        Me.DividerPanel1.TabIndex = 0
        '
        'lblLedgerName
        '
        Me.lblLedgerName.AutoSize = True
        Me.lblLedgerName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLedgerName.ForeColor = System.Drawing.Color.Black
        Me.lblLedgerName.Location = New System.Drawing.Point(136, 9)
        Me.lblLedgerName.Name = "lblLedgerName"
        Me.lblLedgerName.Size = New System.Drawing.Size(0, 13)
        Me.lblLedgerName.TabIndex = 2
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.Location = New System.Drawing.Point(14, 9)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(101, 13)
        Me.label1.TabIndex = 1
        Me.label1.Text = "Ledger Name :"
        '
        'dgLedgerSummary
        '
        Me.dgLedgerSummary.AllowUserToAddRows = False
        Me.dgLedgerSummary.AllowUserToDeleteRows = False
        Me.dgLedgerSummary.AllowUserToResizeRows = False
        Me.dgLedgerSummary.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgLedgerSummary.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgLedgerSummary.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgLedgerSummary.ColumnHeadersHeight = 25
        Me.dgLedgerSummary.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DebitAmount, Me.CreditAmount, Me.BalanceAmount, Me.DrCr})
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgLedgerSummary.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgLedgerSummary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgLedgerSummary.EnableHeadersVisualStyles = False
        Me.dgLedgerSummary.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgLedgerSummary.Location = New System.Drawing.Point(0, 35)
        Me.dgLedgerSummary.MultiSelect = False
        Me.dgLedgerSummary.Name = "dgLedgerSummary"
        Me.dgLedgerSummary.ReadOnly = True
        Me.dgLedgerSummary.RowHeadersVisible = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        Me.dgLedgerSummary.RowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgLedgerSummary.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgLedgerSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgLedgerSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgLedgerSummary.Size = New System.Drawing.Size(1011, 561)
        Me.dgLedgerSummary.TabIndex = 15
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "MonthCode"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridViewTextBoxColumn2.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn2.HeaderText = "Month"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 500
        '
        'DebitAmount
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "C2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.DebitAmount.DefaultCellStyle = DataGridViewCellStyle3
        Me.DebitAmount.HeaderText = "Debit"
        Me.DebitAmount.Name = "DebitAmount"
        Me.DebitAmount.ReadOnly = True
        Me.DebitAmount.Width = 150
        '
        'CreditAmount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "C2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.CreditAmount.DefaultCellStyle = DataGridViewCellStyle4
        Me.CreditAmount.HeaderText = "Credit"
        Me.CreditAmount.Name = "CreditAmount"
        Me.CreditAmount.ReadOnly = True
        Me.CreditAmount.Width = 150
        '
        'BalanceAmount
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "C2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.BalanceAmount.DefaultCellStyle = DataGridViewCellStyle5
        Me.BalanceAmount.HeaderText = "Balance"
        Me.BalanceAmount.Name = "BalanceAmount"
        Me.BalanceAmount.ReadOnly = True
        Me.BalanceAmount.Width = 150
        '
        'DrCr
        '
        Me.DrCr.HeaderText = ""
        Me.DrCr.Name = "DrCr"
        Me.DrCr.ReadOnly = True
        Me.DrCr.Width = 50
        '
        'frmMonthlyView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1011, 596)
        Me.Controls.Add(Me.dgLedgerSummary)
        Me.Controls.Add(Me.DividerPanel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmMonthlyView"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Monthly Summary"
        Me.DividerPanel1.ResumeLayout(False)
        Me.DividerPanel1.PerformLayout()
        CType(Me.dgLedgerSummary, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DividerPanel1 As DividerPanel.DividerPanel
    Private WithEvents lblLedgerName As System.Windows.Forms.Label
    Private WithEvents label1 As System.Windows.Forms.Label
    Friend WithEvents dgLedgerSummary As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DebitAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CreditAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BalanceAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrCr As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
