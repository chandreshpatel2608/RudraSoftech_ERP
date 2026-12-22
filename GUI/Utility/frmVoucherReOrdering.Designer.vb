<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVoucherReOrdering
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmVoucherReOrdering))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmbVoucherType = New System.Windows.Forms.ComboBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.btnProcess = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.dgVoucher = New System.Windows.Forms.DataGridView
        Me.SalesHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NetAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewVoucherNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.StatusLabelInstruction = New System.Windows.Forms.ToolStripStatusLabel
        Me.picWaiting = New System.Windows.Forms.PictureBox
        Me.HeaderToolBar.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgVoucher, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.picWaiting, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.btnSaveSeparator, Me.btnExit})
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(801, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 19
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(43, 40)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnSaveSeparator
        '
        Me.btnSaveSeparator.Name = "btnSaveSeparator"
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 43)
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(36, 40)
        Me.btnExit.Text = "E&xit"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.cmbVoucherType)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.btnProcess)
        Me.Panel1.Location = New System.Drawing.Point(2, 45)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(799, 40)
        Me.Panel1.TabIndex = 0
        '
        'cmbVoucherType
        '
        Me.cmbVoucherType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbVoucherType.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbVoucherType.FormattingEnabled = True
        Me.cmbVoucherType.Items.AddRange(New Object() {"Cash Receipt", "Cash Payment", "Bank Receipt", "Bank Payment", "Credit Note", "Debit Note", "Journal Voucher", "Expence Entry", "Income Entry"})
        Me.cmbVoucherType.Location = New System.Drawing.Point(58, 8)
        Me.cmbVoucherType.Name = "cmbVoucherType"
        Me.cmbVoucherType.Size = New System.Drawing.Size(169, 22)
        Me.cmbVoucherType.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label3.Location = New System.Drawing.Point(8, 13)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(39, 13)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "Type"
        '
        'btnProcess
        '
        Me.btnProcess.AutoSize = True
        Me.btnProcess.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnProcess.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProcess.Location = New System.Drawing.Point(702, 7)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(92, 24)
        Me.btnProcess.TabIndex = 2
        Me.btnProcess.Text = "Generate"
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.dgVoucher)
        Me.Panel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(2, 87)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(799, 412)
        Me.Panel2.TabIndex = 21
        '
        'dgVoucher
        '
        Me.dgVoucher.AllowUserToAddRows = False
        Me.dgVoucher.AllowUserToDeleteRows = False
        Me.dgVoucher.AllowUserToResizeRows = False
        Me.dgVoucher.BackgroundColor = System.Drawing.Color.LightSlateGray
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
        Me.dgVoucher.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SalesHeaderCode, Me.DocumentDate, Me.DocumentNo, Me.NetAmount, Me.NewVoucherNo})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgVoucher.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgVoucher.EnableHeadersVisualStyles = False
        Me.dgVoucher.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgVoucher.Location = New System.Drawing.Point(2, 1)
        Me.dgVoucher.MultiSelect = False
        Me.dgVoucher.Name = "dgVoucher"
        Me.dgVoucher.RowHeadersVisible = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        Me.dgVoucher.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgVoucher.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgVoucher.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgVoucher.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgVoucher.Size = New System.Drawing.Size(793, 407)
        Me.dgVoucher.TabIndex = 4
        '
        'SalesHeaderCode
        '
        Me.SalesHeaderCode.HeaderText = "Code"
        Me.SalesHeaderCode.Name = "SalesHeaderCode"
        Me.SalesHeaderCode.Visible = False
        '
        'DocumentDate
        '
        Me.DocumentDate.HeaderText = "Date"
        Me.DocumentDate.Name = "DocumentDate"
        Me.DocumentDate.ReadOnly = True
        '
        'DocumentNo
        '
        Me.DocumentNo.HeaderText = "Document No"
        Me.DocumentNo.Name = "DocumentNo"
        Me.DocumentNo.ReadOnly = True
        Me.DocumentNo.Width = 150
        '
        'NetAmount
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.NetAmount.DefaultCellStyle = DataGridViewCellStyle2
        Me.NetAmount.HeaderText = "NetAmount"
        Me.NetAmount.Name = "NetAmount"
        Me.NetAmount.ReadOnly = True
        Me.NetAmount.Width = 150
        '
        'NewVoucherNo
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.NewVoucherNo.DefaultCellStyle = DataGridViewCellStyle3
        Me.NewVoucherNo.HeaderText = "New Document No"
        Me.NewVoucherNo.Name = "NewVoucherNo"
        Me.NewVoucherNo.ReadOnly = True
        Me.NewVoucherNo.Width = 150
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.Color.Lavender
        Me.StatusStrip1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabelInstruction})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 501)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode
        Me.StatusStrip1.Size = New System.Drawing.Size(801, 22)
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.TabIndex = 45
        Me.StatusStrip1.Text = "BottomStatusStrip"
        '
        'StatusLabelInstruction
        '
        Me.StatusLabelInstruction.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusLabelInstruction.ForeColor = System.Drawing.Color.Navy
        Me.StatusLabelInstruction.Name = "StatusLabelInstruction"
        Me.StatusLabelInstruction.Size = New System.Drawing.Size(198, 17)
        Me.StatusLabelInstruction.Text = "Instructions are going here..."
        Me.StatusLabelInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'picWaiting
        '
        Me.picWaiting.BackColor = System.Drawing.Color.Transparent
        Me.picWaiting.Image = Global.GUI.My.Resources.Resources.Wait_Wheel_16X16
        Me.picWaiting.Location = New System.Drawing.Point(780, 504)
        Me.picWaiting.Name = "picWaiting"
        Me.picWaiting.Size = New System.Drawing.Size(16, 16)
        Me.picWaiting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picWaiting.TabIndex = 46
        Me.picWaiting.TabStop = False
        '
        'frmVoucherReOrdering
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(801, 523)
        Me.Controls.Add(Me.picWaiting)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmVoucherReOrdering"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Voucher Re-Ordering"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        CType(Me.dgVoucher, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.picWaiting, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents cmbVoucherType As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabelInstruction As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents picWaiting As System.Windows.Forms.PictureBox
    Friend WithEvents dgVoucher As System.Windows.Forms.DataGridView
    Friend WithEvents SalesHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NetAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewVoucherNo As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
