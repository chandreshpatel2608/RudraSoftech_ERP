<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDBConnections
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
        Me.pnlMain = New System.Windows.Forms.Panel()
        Me.grd = New System.Windows.Forms.DataGridView()
        Me.colID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colServerName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAuthentication = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUserID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPassword = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDatabaseName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlButton = New System.Windows.Forms.Panel()
        Me.btnConnect = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.pnlMain.SuspendLayout()
        CType(Me.grd, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlButton.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlMain
        '
        Me.pnlMain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlMain.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlMain.Controls.Add(Me.grd)
        Me.pnlMain.Location = New System.Drawing.Point(3, 12)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Size = New System.Drawing.Size(480, 335)
        Me.pnlMain.TabIndex = 2
        '
        'grd
        '
        Me.grd.AllowUserToAddRows = False
        Me.grd.AllowUserToDeleteRows = False
        Me.grd.AllowUserToResizeRows = False
        Me.grd.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colID, Me.colName, Me.colServerName, Me.colAuthentication, Me.colUserID, Me.colPassword, Me.colDatabaseName})
        Me.grd.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grd.Location = New System.Drawing.Point(0, 0)
        Me.grd.MinimumSize = New System.Drawing.Size(480, 335)
        Me.grd.MultiSelect = False
        Me.grd.Name = "grd"
        Me.grd.ReadOnly = True
        Me.grd.RowHeadersVisible = False
        Me.grd.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grd.Size = New System.Drawing.Size(480, 335)
        Me.grd.TabIndex = 0
        '
        'colID
        '
        Me.colID.DataPropertyName = "ID"
        Me.colID.HeaderText = "ID"
        Me.colID.Name = "colID"
        Me.colID.ReadOnly = True
        Me.colID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colID.Visible = False
        '
        'colName
        '
        Me.colName.DataPropertyName = "Name"
        Me.colName.HeaderText = "Name"
        Me.colName.Name = "colName"
        Me.colName.ReadOnly = True
        Me.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colServerName
        '
        Me.colServerName.DataPropertyName = "ServerName"
        Me.colServerName.HeaderText = "Server Name"
        Me.colServerName.Name = "colServerName"
        Me.colServerName.ReadOnly = True
        Me.colServerName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colAuthentication
        '
        Me.colAuthentication.DataPropertyName = "Authentication"
        Me.colAuthentication.HeaderText = "Authentication"
        Me.colAuthentication.Name = "colAuthentication"
        Me.colAuthentication.ReadOnly = True
        Me.colAuthentication.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colAuthentication.Visible = False
        '
        'colUserID
        '
        Me.colUserID.DataPropertyName = "UserID"
        Me.colUserID.HeaderText = "UserID"
        Me.colUserID.Name = "colUserID"
        Me.colUserID.ReadOnly = True
        Me.colUserID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colUserID.Visible = False
        '
        'colPassword
        '
        Me.colPassword.DataPropertyName = "Password"
        Me.colPassword.HeaderText = "Password"
        Me.colPassword.Name = "colPassword"
        Me.colPassword.ReadOnly = True
        Me.colPassword.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colPassword.Visible = False
        '
        'colDatabaseName
        '
        Me.colDatabaseName.DataPropertyName = "DatabaseName"
        Me.colDatabaseName.HeaderText = "Database Name"
        Me.colDatabaseName.Name = "colDatabaseName"
        Me.colDatabaseName.ReadOnly = True
        Me.colDatabaseName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'pnlButton
        '
        Me.pnlButton.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlButton.Controls.Add(Me.btnConnect)
        Me.pnlButton.Controls.Add(Me.btnCancel)
        Me.pnlButton.Location = New System.Drawing.Point(3, 353)
        Me.pnlButton.Name = "pnlButton"
        Me.pnlButton.Size = New System.Drawing.Size(480, 50)
        Me.pnlButton.TabIndex = 3
        '
        'btnConnect
        '
        Me.btnConnect.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConnect.Location = New System.Drawing.Point(314, 13)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New System.Drawing.Size(75, 25)
        Me.btnConnect.TabIndex = 0
        Me.btnConnect.Text = "Co&nnect"
        Me.btnConnect.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(395, 13)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 25)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'frmDBConnections
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(486, 408)
        Me.Controls.Add(Me.pnlButton)
        Me.Controls.Add(Me.pnlMain)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDBConnections"
        Me.Text = "Database Connections"
        Me.pnlMain.ResumeLayout(False)
        CType(Me.grd, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlButton.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents pnlMain As System.Windows.Forms.Panel
    Private WithEvents grd As System.Windows.Forms.DataGridView
    Private WithEvents colID As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents colName As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents colServerName As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents colAuthentication As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents colUserID As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents colPassword As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents colDatabaseName As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents pnlButton As System.Windows.Forms.Panel
    Private WithEvents btnConnect As System.Windows.Forms.Button
    Private WithEvents btnCancel As System.Windows.Forms.Button
End Class
