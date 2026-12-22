<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCostEncryptMethod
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCostEncryptMethod))
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.txtNum0 = New platinumTextbox.platinumTextBox
        Me.txtNum9 = New platinumTextbox.platinumTextBox
        Me.txtNum8 = New platinumTextbox.platinumTextBox
        Me.txtNum7 = New platinumTextbox.platinumTextBox
        Me.txtNum6 = New platinumTextbox.platinumTextBox
        Me.txtNum5 = New platinumTextbox.platinumTextBox
        Me.txtNum4 = New platinumTextbox.platinumTextBox
        Me.txtNum3 = New platinumTextbox.platinumTextBox
        Me.txtNum2 = New platinumTextbox.platinumTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtNum1 = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.btnSaveSeparator, Me.btnExit})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(-1, 1)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(588, 55)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 12
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnSave
        '
        Me.btnSave.AutoSize = False
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(55, 50)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnSaveSeparator
        '
        Me.btnSaveSeparator.Name = "btnSaveSeparator"
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 55)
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
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(-3, 52)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(591, 144)
        Me.TabControlMain.TabIndex = 0
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(583, 118)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtNum0)
        Me.Panel1.Controls.Add(Me.txtNum9)
        Me.Panel1.Controls.Add(Me.txtNum8)
        Me.Panel1.Controls.Add(Me.txtNum7)
        Me.Panel1.Controls.Add(Me.txtNum6)
        Me.Panel1.Controls.Add(Me.txtNum5)
        Me.Panel1.Controls.Add(Me.txtNum4)
        Me.Panel1.Controls.Add(Me.txtNum3)
        Me.Panel1.Controls.Add(Me.txtNum2)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.txtNum1)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Location = New System.Drawing.Point(4, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(576, 111)
        Me.Panel1.TabIndex = 1
        '
        'txtNum0
        '
        Me.txtNum0.BackColor = System.Drawing.Color.White
        Me.txtNum0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum0.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum0.Location = New System.Drawing.Point(519, 47)
        Me.txtNum0.MaxLength = 1
        Me.txtNum0.Name = "txtNum0"
        Me.txtNum0.Required = False
        Me.txtNum0.ShowErrorIcon = True
        Me.txtNum0.Size = New System.Drawing.Size(40, 21)
        Me.txtNum0.TabIndex = 11
        Me.txtNum0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum0.TextBox = ""
        Me.txtNum0.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNum9
        '
        Me.txtNum9.BackColor = System.Drawing.Color.White
        Me.txtNum9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum9.Location = New System.Drawing.Point(462, 47)
        Me.txtNum9.MaxLength = 1
        Me.txtNum9.Name = "txtNum9"
        Me.txtNum9.Required = False
        Me.txtNum9.ShowErrorIcon = True
        Me.txtNum9.Size = New System.Drawing.Size(40, 21)
        Me.txtNum9.TabIndex = 10
        Me.txtNum9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum9.TextBox = ""
        Me.txtNum9.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNum8
        '
        Me.txtNum8.BackColor = System.Drawing.Color.White
        Me.txtNum8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum8.Location = New System.Drawing.Point(405, 47)
        Me.txtNum8.MaxLength = 1
        Me.txtNum8.Name = "txtNum8"
        Me.txtNum8.Required = False
        Me.txtNum8.ShowErrorIcon = True
        Me.txtNum8.Size = New System.Drawing.Size(40, 21)
        Me.txtNum8.TabIndex = 9
        Me.txtNum8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum8.TextBox = ""
        Me.txtNum8.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNum7
        '
        Me.txtNum7.BackColor = System.Drawing.Color.White
        Me.txtNum7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum7.Location = New System.Drawing.Point(348, 47)
        Me.txtNum7.MaxLength = 1
        Me.txtNum7.Name = "txtNum7"
        Me.txtNum7.Required = False
        Me.txtNum7.ShowErrorIcon = True
        Me.txtNum7.Size = New System.Drawing.Size(40, 21)
        Me.txtNum7.TabIndex = 8
        Me.txtNum7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum7.TextBox = ""
        Me.txtNum7.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNum6
        '
        Me.txtNum6.BackColor = System.Drawing.Color.White
        Me.txtNum6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum6.Location = New System.Drawing.Point(291, 47)
        Me.txtNum6.MaxLength = 1
        Me.txtNum6.Name = "txtNum6"
        Me.txtNum6.Required = False
        Me.txtNum6.ShowErrorIcon = True
        Me.txtNum6.Size = New System.Drawing.Size(40, 21)
        Me.txtNum6.TabIndex = 7
        Me.txtNum6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum6.TextBox = ""
        Me.txtNum6.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNum5
        '
        Me.txtNum5.BackColor = System.Drawing.Color.White
        Me.txtNum5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum5.Location = New System.Drawing.Point(234, 47)
        Me.txtNum5.MaxLength = 1
        Me.txtNum5.Name = "txtNum5"
        Me.txtNum5.Required = False
        Me.txtNum5.ShowErrorIcon = True
        Me.txtNum5.Size = New System.Drawing.Size(40, 21)
        Me.txtNum5.TabIndex = 6
        Me.txtNum5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum5.TextBox = ""
        Me.txtNum5.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNum4
        '
        Me.txtNum4.BackColor = System.Drawing.Color.White
        Me.txtNum4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum4.Location = New System.Drawing.Point(177, 47)
        Me.txtNum4.MaxLength = 1
        Me.txtNum4.Name = "txtNum4"
        Me.txtNum4.Required = False
        Me.txtNum4.ShowErrorIcon = True
        Me.txtNum4.Size = New System.Drawing.Size(40, 21)
        Me.txtNum4.TabIndex = 5
        Me.txtNum4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum4.TextBox = ""
        Me.txtNum4.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNum3
        '
        Me.txtNum3.BackColor = System.Drawing.Color.White
        Me.txtNum3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum3.Location = New System.Drawing.Point(120, 47)
        Me.txtNum3.MaxLength = 1
        Me.txtNum3.Name = "txtNum3"
        Me.txtNum3.Required = False
        Me.txtNum3.ShowErrorIcon = True
        Me.txtNum3.Size = New System.Drawing.Size(40, 21)
        Me.txtNum3.TabIndex = 4
        Me.txtNum3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum3.TextBox = ""
        Me.txtNum3.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNum2
        '
        Me.txtNum2.BackColor = System.Drawing.Color.White
        Me.txtNum2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum2.Location = New System.Drawing.Point(63, 47)
        Me.txtNum2.MaxLength = 1
        Me.txtNum2.Name = "txtNum2"
        Me.txtNum2.Required = False
        Me.txtNum2.ShowErrorIcon = True
        Me.txtNum2.Size = New System.Drawing.Size(40, 21)
        Me.txtNum2.TabIndex = 3
        Me.txtNum2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum2.TextBox = ""
        Me.txtNum2.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(532, 31)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(15, 13)
        Me.Label6.TabIndex = 70
        Me.Label6.Text = "0"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(475, 31)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(15, 13)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "9"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(418, 31)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(15, 13)
        Me.Label8.TabIndex = 68
        Me.Label8.Text = "8"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(361, 31)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(15, 13)
        Me.Label9.TabIndex = 67
        Me.Label9.Text = "7"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(304, 31)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(15, 13)
        Me.Label10.TabIndex = 66
        Me.Label10.Text = "6"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(247, 31)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(15, 13)
        Me.Label4.TabIndex = 65
        Me.Label4.Text = "5"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(190, 31)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(15, 13)
        Me.Label3.TabIndex = 64
        Me.Label3.Text = "4"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(133, 31)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(15, 13)
        Me.Label2.TabIndex = 63
        Me.Label2.Text = "3"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(76, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(15, 13)
        Me.Label1.TabIndex = 62
        Me.Label1.Text = "2"
        '
        'txtNum1
        '
        Me.txtNum1.BackColor = System.Drawing.Color.White
        Me.txtNum1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNum1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNum1.Location = New System.Drawing.Point(6, 47)
        Me.txtNum1.MaxLength = 1
        Me.txtNum1.Name = "txtNum1"
        Me.txtNum1.Required = False
        Me.txtNum1.ShowErrorIcon = True
        Me.txtNum1.Size = New System.Drawing.Size(40, 21)
        Me.txtNum1.TabIndex = 2
        Me.txtNum1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNum1.TextBox = ""
        Me.txtNum1.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(19, 31)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(15, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "1"
        '
        'frmCostEncryptMethod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(585, 196)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmCostEncryptMethod"
        Me.Text = "Cost Encrypt Method"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtNum1 As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtNum0 As platinumTextbox.platinumTextBox
    Friend WithEvents txtNum9 As platinumTextbox.platinumTextBox
    Friend WithEvents txtNum8 As platinumTextbox.platinumTextBox
    Friend WithEvents txtNum7 As platinumTextbox.platinumTextBox
    Friend WithEvents txtNum6 As platinumTextbox.platinumTextBox
    Friend WithEvents txtNum5 As platinumTextbox.platinumTextBox
    Friend WithEvents txtNum4 As platinumTextbox.platinumTextBox
    Friend WithEvents txtNum3 As platinumTextbox.platinumTextBox
    Friend WithEvents txtNum2 As platinumTextbox.platinumTextBox
End Class
