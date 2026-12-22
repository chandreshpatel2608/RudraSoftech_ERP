<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManualLabelPrint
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmManualLabelPrint))
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator
        Me.btnPrint = New System.Windows.Forms.ToolStripButton
        Me.grpBarcodePrint = New System.Windows.Forms.GroupBox
        Me.cmbBarCodeSize = New System.Windows.Forms.ComboBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtLineNo5 = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtLineNo4 = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtLineNo3 = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtLineNo2 = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtLineNo1 = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.NumOfFreeLabel = New System.Windows.Forms.NumericUpDown
        Me.Label6 = New System.Windows.Forms.Label
        Me.numOfTotalLabel = New System.Windows.Forms.NumericUpDown
        Me.Label7 = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.grpBarcodePrint.SuspendLayout()
        CType(Me.NumOfFreeLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numOfTotalLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripSeparator1, Me.btnCancel, Me.ToolStripSeparator5, Me.btnPrint})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.HeaderToolBar.Size = New System.Drawing.Size(656, 44)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 17
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 44)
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
        'btnPrint
        '
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(41, 41)
        Me.btnPrint.Text = "&View"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'grpBarcodePrint
        '
        Me.grpBarcodePrint.Controls.Add(Me.cmbBarCodeSize)
        Me.grpBarcodePrint.Controls.Add(Me.Label8)
        Me.grpBarcodePrint.Controls.Add(Me.txtLineNo5)
        Me.grpBarcodePrint.Controls.Add(Me.Label5)
        Me.grpBarcodePrint.Controls.Add(Me.txtLineNo4)
        Me.grpBarcodePrint.Controls.Add(Me.Label4)
        Me.grpBarcodePrint.Controls.Add(Me.txtLineNo3)
        Me.grpBarcodePrint.Controls.Add(Me.Label3)
        Me.grpBarcodePrint.Controls.Add(Me.txtLineNo2)
        Me.grpBarcodePrint.Controls.Add(Me.Label2)
        Me.grpBarcodePrint.Controls.Add(Me.txtLineNo1)
        Me.grpBarcodePrint.Controls.Add(Me.Label1)
        Me.grpBarcodePrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpBarcodePrint.Location = New System.Drawing.Point(4, 46)
        Me.grpBarcodePrint.Name = "grpBarcodePrint"
        Me.grpBarcodePrint.Size = New System.Drawing.Size(360, 259)
        Me.grpBarcodePrint.TabIndex = 18
        Me.grpBarcodePrint.TabStop = False
        Me.grpBarcodePrint.Text = "Manual Label Detail"
        '
        'cmbBarCodeSize
        '
        Me.cmbBarCodeSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBarCodeSize.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbBarCodeSize.FormattingEnabled = True
        Me.cmbBarCodeSize.Items.AddRange(New Object() {"", "8 Stickers", "12 Stickers", "16 Stickers", "24 Stickers", "30 Stickers", "40 Stickers", "48 Stickers", "65 Stickers", "84 Stickers"})
        Me.cmbBarCodeSize.Location = New System.Drawing.Point(110, 184)
        Me.cmbBarCodeSize.Name = "cmbBarCodeSize"
        Me.cmbBarCodeSize.Size = New System.Drawing.Size(222, 21)
        Me.cmbBarCodeSize.TabIndex = 67
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(26, 188)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(73, 13)
        Me.Label8.TabIndex = 66
        Me.Label8.Text = "Label Size"
        '
        'txtLineNo5
        '
        Me.txtLineNo5.BackColor = System.Drawing.Color.White
        Me.txtLineNo5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLineNo5.Font = New System.Drawing.Font("Verdana", 8.0!)
        Me.txtLineNo5.Location = New System.Drawing.Point(110, 139)
        Me.txtLineNo5.MaxLength = 50
        Me.txtLineNo5.Name = "txtLineNo5"
        Me.txtLineNo5.Size = New System.Drawing.Size(222, 20)
        Me.txtLineNo5.TabIndex = 23
        Me.txtLineNo5.Tag = "0"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(26, 143)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 13)
        Me.Label5.TabIndex = 22
        Me.Label5.Text = "Line No 5 : "
        '
        'txtLineNo4
        '
        Me.txtLineNo4.BackColor = System.Drawing.Color.White
        Me.txtLineNo4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLineNo4.Font = New System.Drawing.Font("Verdana", 8.0!)
        Me.txtLineNo4.Location = New System.Drawing.Point(110, 113)
        Me.txtLineNo4.MaxLength = 50
        Me.txtLineNo4.Name = "txtLineNo4"
        Me.txtLineNo4.Size = New System.Drawing.Size(222, 20)
        Me.txtLineNo4.TabIndex = 21
        Me.txtLineNo4.Tag = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(27, 117)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 13)
        Me.Label4.TabIndex = 20
        Me.Label4.Text = "Line No 4 : "
        '
        'txtLineNo3
        '
        Me.txtLineNo3.BackColor = System.Drawing.Color.White
        Me.txtLineNo3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLineNo3.Font = New System.Drawing.Font("Verdana", 8.0!)
        Me.txtLineNo3.Location = New System.Drawing.Point(110, 87)
        Me.txtLineNo3.MaxLength = 50
        Me.txtLineNo3.Name = "txtLineNo3"
        Me.txtLineNo3.Size = New System.Drawing.Size(222, 20)
        Me.txtLineNo3.TabIndex = 19
        Me.txtLineNo3.Tag = "0"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(27, 91)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 13)
        Me.Label3.TabIndex = 18
        Me.Label3.Text = "Line No 3 : "
        '
        'txtLineNo2
        '
        Me.txtLineNo2.BackColor = System.Drawing.Color.White
        Me.txtLineNo2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLineNo2.Font = New System.Drawing.Font("Verdana", 8.0!)
        Me.txtLineNo2.Location = New System.Drawing.Point(110, 61)
        Me.txtLineNo2.MaxLength = 50
        Me.txtLineNo2.Name = "txtLineNo2"
        Me.txtLineNo2.Size = New System.Drawing.Size(222, 20)
        Me.txtLineNo2.TabIndex = 17
        Me.txtLineNo2.Tag = "0"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(27, 65)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 13)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "Line No 2 : "
        '
        'txtLineNo1
        '
        Me.txtLineNo1.BackColor = System.Drawing.Color.White
        Me.txtLineNo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLineNo1.Font = New System.Drawing.Font("Verdana", 8.0!)
        Me.txtLineNo1.Location = New System.Drawing.Point(110, 35)
        Me.txtLineNo1.MaxLength = 50
        Me.txtLineNo1.Name = "txtLineNo1"
        Me.txtLineNo1.Size = New System.Drawing.Size(222, 20)
        Me.txtLineNo1.TabIndex = 15
        Me.txtLineNo1.Tag = "0"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(27, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 13)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Line No 1 : "
        '
        'NumOfFreeLabel
        '
        Me.NumOfFreeLabel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumOfFreeLabel.ForeColor = System.Drawing.Color.Red
        Me.NumOfFreeLabel.Location = New System.Drawing.Point(559, 132)
        Me.NumOfFreeLabel.Name = "NumOfFreeLabel"
        Me.NumOfFreeLabel.Size = New System.Drawing.Size(42, 21)
        Me.NumOfFreeLabel.TabIndex = 20
        Me.NumOfFreeLabel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(416, 136)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(121, 13)
        Me.Label6.TabIndex = 19
        Me.Label6.Text = "No Of Blank Label"
        '
        'numOfTotalLabel
        '
        Me.numOfTotalLabel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.numOfTotalLabel.ForeColor = System.Drawing.Color.Red
        Me.numOfTotalLabel.Location = New System.Drawing.Point(559, 166)
        Me.numOfTotalLabel.Name = "numOfTotalLabel"
        Me.numOfTotalLabel.Size = New System.Drawing.Size(42, 21)
        Me.numOfTotalLabel.TabIndex = 22
        Me.numOfTotalLabel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(416, 170)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(118, 13)
        Me.Label7.TabIndex = 21
        Me.Label7.Text = "Total No Of Lable"
        '
        'frmManualLabelPrint
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(656, 309)
        Me.Controls.Add(Me.numOfTotalLabel)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.NumOfFreeLabel)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.grpBarcodePrint)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmManualLabelPrint"
        Me.Text = "Manual Label Print"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.grpBarcodePrint.ResumeLayout(False)
        Me.grpBarcodePrint.PerformLayout()
        CType(Me.NumOfFreeLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numOfTotalLabel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents grpBarcodePrint As System.Windows.Forms.GroupBox
    Friend WithEvents txtLineNo4 As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtLineNo3 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtLineNo2 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtLineNo1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtLineNo5 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cmbBarCodeSize As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents NumOfFreeLabel As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents numOfTotalLabel As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label7 As System.Windows.Forms.Label
End Class
