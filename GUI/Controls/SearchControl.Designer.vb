<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SearchControl
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.txtSearch = New System.Windows.Forms.TextBox
        Me.SearchGridNew = New System.Windows.Forms.DataGridView
        Me.txtTotalRecords = New System.Windows.Forms.TextBox
        CType(Me.SearchGridNew, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.BackColor = System.Drawing.Color.Lavender
        Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearch.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(0, 0)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(596, 22)
        Me.txtSearch.TabIndex = 0
        '
        'SearchGridNew
        '
        Me.SearchGridNew.AllowUserToAddRows = False
        Me.SearchGridNew.AllowUserToDeleteRows = False
        Me.SearchGridNew.AllowUserToOrderColumns = True
        Me.SearchGridNew.AllowUserToResizeRows = False
        Me.SearchGridNew.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SearchGridNew.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.SearchGridNew.BackgroundColor = System.Drawing.Color.LightSlateGray
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SearchGridNew.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.SearchGridNew.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.SearchGridNew.GridColor = System.Drawing.SystemColors.ControlLight
        Me.SearchGridNew.Location = New System.Drawing.Point(0, 23)
        Me.SearchGridNew.MultiSelect = False
        Me.SearchGridNew.Name = "SearchGridNew"
        Me.SearchGridNew.ReadOnly = True
        Me.SearchGridNew.RowHeadersVisible = False
        Me.SearchGridNew.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.SearchGridNew.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.SearchGridNew.Size = New System.Drawing.Size(706, 224)
        Me.SearchGridNew.StandardTab = True
        Me.SearchGridNew.TabIndex = 3
        Me.SearchGridNew.VirtualMode = True
        '
        'txtTotalRecords
        '
        Me.txtTotalRecords.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTotalRecords.BackColor = System.Drawing.Color.Lavender
        Me.txtTotalRecords.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTotalRecords.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold)
        Me.txtTotalRecords.ForeColor = System.Drawing.Color.Red
        Me.txtTotalRecords.Location = New System.Drawing.Point(598, 3)
        Me.txtTotalRecords.Name = "txtTotalRecords"
        Me.txtTotalRecords.ReadOnly = True
        Me.txtTotalRecords.Size = New System.Drawing.Size(106, 17)
        Me.txtTotalRecords.TabIndex = 4
        Me.txtTotalRecords.TabStop = False
        '
        'SearchControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.txtTotalRecords)
        Me.Controls.Add(Me.SearchGridNew)
        Me.Controls.Add(Me.txtSearch)
        Me.Name = "SearchControl"
        Me.Size = New System.Drawing.Size(707, 247)
        CType(Me.SearchGridNew, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents SearchGridNew As System.Windows.Forms.DataGridView
    Friend WithEvents txtTotalRecords As System.Windows.Forms.TextBox

End Class
