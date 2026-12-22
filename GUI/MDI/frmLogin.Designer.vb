<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        Me.FormSkin1 = New Skin.FormSkin
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.btnCancel = New System.Windows.Forms.Button
        Me.txtPassword = New System.Windows.Forms.TextBox
        Me.txtUserName = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.picUserNameOk = New System.Windows.Forms.PictureBox
        Me.picPasswordOk = New System.Windows.Forms.PictureBox
        Me.picPasswordWrong = New System.Windows.Forms.PictureBox
        Me.picUserNameWrong = New System.Windows.Forms.PictureBox
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picUserNameOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picPasswordOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picPasswordWrong, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picUserNameWrong, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FormSkin1
        '
        Me.FormSkin1.BackColor = System.Drawing.Color.FromArgb(CType(CType(121, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(121, Byte), Integer))
        Me.FormSkin1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FormSkin1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(171, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.FormSkin1.Location = New System.Drawing.Point(0, 0)
        Me.FormSkin1.Name = "FormSkin1"
        Me.FormSkin1.Size = New System.Drawing.Size(380, 227)
        Me.FormSkin1.TabIndex = 0
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.PictureBox1.Image = Global.GUI.My.Resources.Resources.user
        Me.PictureBox1.Location = New System.Drawing.Point(28, 99)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(48, 48)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 19
        Me.PictureBox1.TabStop = False
        '
        'btnCancel
        '
        Me.btnCancel.BackgroundImage = Global.GUI.My.Resources.Resources._exit
        Me.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(336, 40)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(32, 29)
        Me.btnCancel.TabIndex = 18
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'txtPassword
        '
        Me.txtPassword.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPassword.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.ForeColor = System.Drawing.Color.Black
        Me.txtPassword.Location = New System.Drawing.Point(166, 121)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(144, 24)
        Me.txtPassword.TabIndex = 16
        Me.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtUserName
        '
        Me.txtUserName.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUserName.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserName.ForeColor = System.Drawing.Color.Black
        Me.txtUserName.Location = New System.Drawing.Point(166, 94)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Size = New System.Drawing.Size(144, 24)
        Me.txtUserName.TabIndex = 14
        Me.txtUserName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(82, 126)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 14)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Password"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(82, 99)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 14)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "User Name"
        '
        'picUserNameOk
        '
        Me.picUserNameOk.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.picUserNameOk.BackgroundImage = Global.GUI.My.Resources.Resources.Correct
        Me.picUserNameOk.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picUserNameOk.Location = New System.Drawing.Point(316, 94)
        Me.picUserNameOk.Name = "picUserNameOk"
        Me.picUserNameOk.Size = New System.Drawing.Size(26, 24)
        Me.picUserNameOk.TabIndex = 20
        Me.picUserNameOk.TabStop = False
        Me.picUserNameOk.Visible = False
        '
        'picPasswordOk
        '
        Me.picPasswordOk.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.picPasswordOk.BackgroundImage = Global.GUI.My.Resources.Resources.Correct
        Me.picPasswordOk.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picPasswordOk.Location = New System.Drawing.Point(316, 121)
        Me.picPasswordOk.Name = "picPasswordOk"
        Me.picPasswordOk.Size = New System.Drawing.Size(26, 24)
        Me.picPasswordOk.TabIndex = 21
        Me.picPasswordOk.TabStop = False
        Me.picPasswordOk.Visible = False
        '
        'picPasswordWrong
        '
        Me.picPasswordWrong.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.picPasswordWrong.BackgroundImage = Global.GUI.My.Resources.Resources.Delete3
        Me.picPasswordWrong.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picPasswordWrong.Location = New System.Drawing.Point(315, 121)
        Me.picPasswordWrong.Name = "picPasswordWrong"
        Me.picPasswordWrong.Size = New System.Drawing.Size(26, 24)
        Me.picPasswordWrong.TabIndex = 23
        Me.picPasswordWrong.TabStop = False
        Me.picPasswordWrong.Visible = False
        '
        'picUserNameWrong
        '
        Me.picUserNameWrong.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.picUserNameWrong.BackgroundImage = Global.GUI.My.Resources.Resources.Delete3
        Me.picUserNameWrong.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picUserNameWrong.Location = New System.Drawing.Point(316, 94)
        Me.picUserNameWrong.Name = "picUserNameWrong"
        Me.picUserNameWrong.Size = New System.Drawing.Size(26, 24)
        Me.picUserNameWrong.TabIndex = 22
        Me.picUserNameWrong.TabStop = False
        Me.picUserNameWrong.Visible = False
        '
        'frmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(380, 227)
        Me.Controls.Add(Me.picPasswordWrong)
        Me.Controls.Add(Me.picUserNameWrong)
        Me.Controls.Add(Me.picPasswordOk)
        Me.Controls.Add(Me.picUserNameOk)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.txtUserName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.FormSkin1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmLogin"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login..."
        Me.TopMost = True
        Me.TransparencyKey = System.Drawing.Color.FromArgb(CType(CType(121, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(121, Byte), Integer))
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picUserNameOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picPasswordOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picPasswordWrong, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picUserNameWrong, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents FormSkin1 As Skin.FormSkin
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents txtUserName As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents picUserNameOk As System.Windows.Forms.PictureBox
    Friend WithEvents picPasswordOk As System.Windows.Forms.PictureBox
    Friend WithEvents picPasswordWrong As System.Windows.Forms.PictureBox
    Friend WithEvents picUserNameWrong As System.Windows.Forms.PictureBox
End Class
