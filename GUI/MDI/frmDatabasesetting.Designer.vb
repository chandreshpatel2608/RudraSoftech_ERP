<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDatabasesetting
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
        Me.components = New System.ComponentModel.Container()
        Me.panel2 = New System.Windows.Forms.Panel()
        Me.txtServer = New System.Windows.Forms.TextBox()
        Me.TxtUserID = New System.Windows.Forms.TextBox()
        Me.LblPassword = New System.Windows.Forms.Label()
        Me.TxtPassword = New System.Windows.Forms.TextBox()
        Me.LblDataSource = New System.Windows.Forms.Label()
        Me.LblUserId = New System.Windows.Forms.Label()
        Me.lblAuthentication = New System.Windows.Forms.Label()
        Me.CmbAuthentication = New System.Windows.Forms.ComboBox()
        Me.panel1 = New System.Windows.Forms.Panel()
        Me.cmbdatabase = New System.Windows.Forms.ComboBox()
        Me.rbtnAttach = New System.Windows.Forms.RadioButton()
        Me.txtDatabase = New System.Windows.Forms.TextBox()
        Me.rbtnCreateDatabase = New System.Windows.Forms.RadioButton()
        Me.panel3 = New System.Windows.Forms.Panel()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnConfigure = New System.Windows.Forms.Button()
        Me.ssBar = New System.Windows.Forms.StatusStrip()
        Me.tmrClear = New System.Windows.Forms.Timer(Me.components)
        Me.lblMsgBar = New System.Windows.Forms.Label()
        Me.panel2.SuspendLayout()
        Me.panel1.SuspendLayout()
        Me.panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'panel2
        '
        Me.panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.panel2.Controls.Add(Me.txtServer)
        Me.panel2.Controls.Add(Me.TxtUserID)
        Me.panel2.Controls.Add(Me.LblPassword)
        Me.panel2.Controls.Add(Me.TxtPassword)
        Me.panel2.Controls.Add(Me.LblDataSource)
        Me.panel2.Controls.Add(Me.LblUserId)
        Me.panel2.Controls.Add(Me.lblAuthentication)
        Me.panel2.Controls.Add(Me.CmbAuthentication)
        Me.panel2.Location = New System.Drawing.Point(12, 12)
        Me.panel2.Name = "panel2"
        Me.panel2.Size = New System.Drawing.Size(388, 131)
        Me.panel2.TabIndex = 1
        '
        'txtServer
        '
        Me.txtServer.BackColor = System.Drawing.Color.White
        Me.txtServer.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtServer.Location = New System.Drawing.Point(128, 14)
        Me.txtServer.Name = "txtServer"
        Me.txtServer.Size = New System.Drawing.Size(250, 21)
        Me.txtServer.TabIndex = 0
        '
        'TxtUserID
        '
        Me.TxtUserID.Enabled = False
        Me.TxtUserID.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtUserID.Location = New System.Drawing.Point(128, 68)
        Me.TxtUserID.Name = "TxtUserID"
        Me.TxtUserID.Size = New System.Drawing.Size(250, 21)
        Me.TxtUserID.TabIndex = 2
        '
        'LblPassword
        '
        Me.LblPassword.AutoSize = True
        Me.LblPassword.BackColor = System.Drawing.Color.Transparent
        Me.LblPassword.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPassword.Location = New System.Drawing.Point(69, 99)
        Me.LblPassword.Name = "LblPassword"
        Me.LblPassword.Size = New System.Drawing.Size(53, 13)
        Me.LblPassword.TabIndex = 6
        Me.LblPassword.Text = "Password"
        '
        'TxtPassword
        '
        Me.TxtPassword.Enabled = False
        Me.TxtPassword.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPassword.Location = New System.Drawing.Point(128, 95)
        Me.TxtPassword.Name = "TxtPassword"
        Me.TxtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TxtPassword.Size = New System.Drawing.Size(250, 21)
        Me.TxtPassword.TabIndex = 3
        Me.TxtPassword.UseSystemPasswordChar = True
        '
        'LblDataSource
        '
        Me.LblDataSource.AutoSize = True
        Me.LblDataSource.BackColor = System.Drawing.Color.Transparent
        Me.LblDataSource.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDataSource.Location = New System.Drawing.Point(83, 18)
        Me.LblDataSource.Name = "LblDataSource"
        Me.LblDataSource.Size = New System.Drawing.Size(39, 13)
        Me.LblDataSource.TabIndex = 0
        Me.LblDataSource.Text = "Server"
        '
        'LblUserId
        '
        Me.LblUserId.AutoSize = True
        Me.LblUserId.BackColor = System.Drawing.Color.Transparent
        Me.LblUserId.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblUserId.Location = New System.Drawing.Point(76, 72)
        Me.LblUserId.Name = "LblUserId"
        Me.LblUserId.Size = New System.Drawing.Size(46, 13)
        Me.LblUserId.TabIndex = 4
        Me.LblUserId.Text = "Login ID"
        '
        'lblAuthentication
        '
        Me.lblAuthentication.AutoSize = True
        Me.lblAuthentication.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAuthentication.ForeColor = System.Drawing.Color.Black
        Me.lblAuthentication.Location = New System.Drawing.Point(45, 45)
        Me.lblAuthentication.Name = "lblAuthentication"
        Me.lblAuthentication.Size = New System.Drawing.Size(77, 13)
        Me.lblAuthentication.TabIndex = 2
        Me.lblAuthentication.Text = "&Authentication"
        '
        'CmbAuthentication
        '
        Me.CmbAuthentication.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CmbAuthentication.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.CmbAuthentication.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbAuthentication.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CmbAuthentication.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbAuthentication.FormattingEnabled = True
        Me.CmbAuthentication.Items.AddRange(New Object() {"SQL Server Authentication", "Windows Authentication"})
        Me.CmbAuthentication.Location = New System.Drawing.Point(128, 41)
        Me.CmbAuthentication.Name = "CmbAuthentication"
        Me.CmbAuthentication.Size = New System.Drawing.Size(250, 21)
        Me.CmbAuthentication.Sorted = True
        Me.CmbAuthentication.TabIndex = 1
        '
        'panel1
        '
        Me.panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.panel1.Controls.Add(Me.cmbdatabase)
        Me.panel1.Controls.Add(Me.rbtnAttach)
        Me.panel1.Controls.Add(Me.txtDatabase)
        Me.panel1.Controls.Add(Me.rbtnCreateDatabase)
        Me.panel1.Location = New System.Drawing.Point(12, 149)
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New System.Drawing.Size(388, 63)
        Me.panel1.TabIndex = 2
        '
        'cmbdatabase
        '
        Me.cmbdatabase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbdatabase.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbdatabase.FormattingEnabled = True
        Me.cmbdatabase.Location = New System.Drawing.Point(128, 34)
        Me.cmbdatabase.Name = "cmbdatabase"
        Me.cmbdatabase.Size = New System.Drawing.Size(250, 21)
        Me.cmbdatabase.TabIndex = 3
        '
        'rbtnAttach
        '
        Me.rbtnAttach.AutoSize = True
        Me.rbtnAttach.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.rbtnAttach.Checked = True
        Me.rbtnAttach.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnAttach.Location = New System.Drawing.Point(11, 36)
        Me.rbtnAttach.Name = "rbtnAttach"
        Me.rbtnAttach.Size = New System.Drawing.Size(111, 17)
        Me.rbtnAttach.TabIndex = 1
        Me.rbtnAttach.TabStop = True
        Me.rbtnAttach.Text = "Existing Database"
        Me.rbtnAttach.UseVisualStyleBackColor = True
        '
        'txtDatabase
        '
        Me.txtDatabase.Enabled = False
        Me.txtDatabase.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDatabase.Location = New System.Drawing.Point(128, 7)
        Me.txtDatabase.Name = "txtDatabase"
        Me.txtDatabase.Size = New System.Drawing.Size(250, 21)
        Me.txtDatabase.TabIndex = 2
        '
        'rbtnCreateDatabase
        '
        Me.rbtnCreateDatabase.AutoSize = True
        Me.rbtnCreateDatabase.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.rbtnCreateDatabase.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnCreateDatabase.Location = New System.Drawing.Point(27, 9)
        Me.rbtnCreateDatabase.Name = "rbtnCreateDatabase"
        Me.rbtnCreateDatabase.Size = New System.Drawing.Size(95, 17)
        Me.rbtnCreateDatabase.TabIndex = 0
        Me.rbtnCreateDatabase.Text = "New Database"
        Me.rbtnCreateDatabase.UseVisualStyleBackColor = True
        '
        'panel3
        '
        Me.panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.panel3.Controls.Add(Me.btnCancel)
        Me.panel3.Controls.Add(Me.btnConfigure)
        Me.panel3.Location = New System.Drawing.Point(12, 218)
        Me.panel3.Name = "panel3"
        Me.panel3.Size = New System.Drawing.Size(388, 40)
        Me.panel3.TabIndex = 3
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(303, 8)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 25)
        Me.btnCancel.TabIndex = 1
        Me.btnCancel.Text = "C&ancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnConfigure
        '
        Me.btnConfigure.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConfigure.Location = New System.Drawing.Point(222, 8)
        Me.btnConfigure.Name = "btnConfigure"
        Me.btnConfigure.Size = New System.Drawing.Size(75, 25)
        Me.btnConfigure.TabIndex = 0
        Me.btnConfigure.Text = "&Configure"
        Me.btnConfigure.UseVisualStyleBackColor = True
        '
        'ssBar
        '
        Me.ssBar.Location = New System.Drawing.Point(0, 259)
        Me.ssBar.Name = "ssBar"
        Me.ssBar.Size = New System.Drawing.Size(408, 22)
        Me.ssBar.TabIndex = 15
        Me.ssBar.Text = "statusStrip1"
        '
        'tmrClear
        '
        Me.tmrClear.Enabled = True
        Me.tmrClear.Interval = 5000
        '
        'lblMsgBar
        '
        Me.lblMsgBar.AutoSize = True
        Me.lblMsgBar.BackColor = System.Drawing.Color.DarkGray
        Me.lblMsgBar.Location = New System.Drawing.Point(95, 261)
        Me.lblMsgBar.Name = "lblMsgBar"
        Me.lblMsgBar.Size = New System.Drawing.Size(39, 13)
        Me.lblMsgBar.TabIndex = 2
        Me.lblMsgBar.Text = "Label1"
        '
        'frmDatabasesetting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(408, 281)
        Me.Controls.Add(Me.lblMsgBar)
        Me.Controls.Add(Me.ssBar)
        Me.Controls.Add(Me.panel3)
        Me.Controls.Add(Me.panel1)
        Me.Controls.Add(Me.panel2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDatabasesetting"
        Me.Text = "Database setting"
        Me.panel2.ResumeLayout(False)
        Me.panel2.PerformLayout()
        Me.panel1.ResumeLayout(False)
        Me.panel1.PerformLayout()
        Me.panel3.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Private WithEvents panel2 As System.Windows.Forms.Panel
    Private WithEvents txtServer As System.Windows.Forms.TextBox
    Private WithEvents TxtUserID As System.Windows.Forms.TextBox
    Private WithEvents LblPassword As System.Windows.Forms.Label
    Private WithEvents TxtPassword As System.Windows.Forms.TextBox
    Private WithEvents LblDataSource As System.Windows.Forms.Label
    Private WithEvents LblUserId As System.Windows.Forms.Label
    Private WithEvents lblAuthentication As System.Windows.Forms.Label
    Private WithEvents CmbAuthentication As System.Windows.Forms.ComboBox
    Private WithEvents panel1 As System.Windows.Forms.Panel
    Private WithEvents cmbdatabase As System.Windows.Forms.ComboBox
    Private WithEvents rbtnAttach As System.Windows.Forms.RadioButton
    Private WithEvents txtDatabase As System.Windows.Forms.TextBox
    Private WithEvents rbtnCreateDatabase As System.Windows.Forms.RadioButton
    Private WithEvents panel3 As System.Windows.Forms.Panel
    Private WithEvents btnCancel As System.Windows.Forms.Button
    Private WithEvents btnConfigure As System.Windows.Forms.Button
    Private WithEvents ssBar As System.Windows.Forms.StatusStrip
    Private WithEvents tmrClear As System.Windows.Forms.Timer
    Friend WithEvents lblMsgBar As System.Windows.Forms.Label
End Class
