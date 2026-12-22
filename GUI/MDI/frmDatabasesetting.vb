Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions  
Imports DatabaseConfiguration.Configurations
Imports System.Collections.Generic

Public Class frmDatabasesetting
    Dim cng As New Configuration
    Dim objDB As New DbConnections
    Public IsConfigured As Boolean = False
    Public IsLoadedFromStartup As Boolean = False
    Public Enum DBConfigType
        None
        NewDatabase
        Configure
    End Enum
    Public Enum DBAuthentication
        Windows
        SQL
    End Enum
#Region "Properties"

    Public Config As DBConfigType
    Public DatabaseName As String
    Public ServerName As String
    Public Authentication As DBAuthentication
    Public UName As String
    Public Password As String
#End Region
    Private Function IsDatabaseExists(ByVal cn As SqlConnection) As Boolean
        Dim adp As New SqlDataAdapter("select * from sys.Databases where name = N'" + txtDatabase.Text + "' Order By Name", cn)
        Dim dt As New DataTable
        adp.Fill(dt)
        If (dt.Rows.Count > 0) Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub btnConfigure_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfigure.Click

        If rbtnAttach.Checked = True Then
            btnConfigure.Enabled = False
            btnCancel.Enabled = False
            Dim isAuthenticated As Boolean
            If cmbdatabase.Text <> String.Empty Then
                Dim strConn As String = String.Empty
                Dim strConnTest As String = String.Empty

                If CmbAuthentication.Text = "Windows Authentication" Then
                    strConn = "Authentication:windows#Server:" + txtServer.Text + "#Database:" + cmbdatabase.Text
                    strConnTest = "Server=" + txtServer.Text + ";Database=" + cmbdatabase.Text + ";integrated security=true;"
                Else

                    strConn = "Authentication:server#Server:" + txtServer.Text + "#Database:" + cmbdatabase.Text + "#UserID:" + TxtUserID.Text + "#Password:" + TxtPassword.Text
                    strConnTest = "Server=" + txtServer.Text + ";Database=" + cmbdatabase.Text + ";UID=" + TxtUserID.Text.Trim() + ";Password=" + TxtPassword.Text + ";"
                End If
                strConn = strConn + "#Provider:System.Data.SqlClient"
                Try
                    Dim cnTemp As New SqlConnection(strConnTest)
                    cnTemp.Open()
                    cnTemp.Close()
                Catch ex As Exception
                    isAuthenticated = False
                End Try
                If isAuthenticated Then
                    Dim dbs As New DatabaseConfiguration.Configurations.DatabaseSecurity
                    Dim FilePath As String = Application.StartupPath + System.IO.Path.DirectorySeparatorChar + "ERP.exe.config"
                    dbs.EncryptStringtoFile(strConn, FilePath)
                    MessageBox.Show("Database Settings are saved successfully.\r\nPlease re-run application now..", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.Close()
                Else
                    lblMsgBar.Text = "Database Settings are not Authenticated. Please verify the database information provided."
                End If
            Else
                lblMsgBar.Text = "Please select Database."
                '    IsDBSelected = True
                btnConfigure.Enabled = True
                btnCancel.Enabled = True
                ''this.EnableCloseButton = True
            End If
        Else
            Try
                If Not txtDatabase.Text.Contains("'") And Not txtDatabase.Text.Contains("/") And Not txtDatabase.Text.Contains("\\") And Not txtDatabase.Text.Contains("*") Then
                    Dim conStr As String = String.Empty

                    If CmbAuthentication.Text = "Windows Authentication" Then
                        conStr = "packet size=4096;integrated security=SSPI;data source=" + txtServer.Text + ";persist security info=False;initial catalog=master;"

                        Authentication = DBAuthentication.Windows
                    Else
                        conStr = "packet size=4096;" + "integrated security=SSPI;" & "data source=" & txtServer.Text & ";persist security info=False;" + "initial catalog=master;user id=" + TxtUserID.Text + ";pwd=" + TxtPassword.Text
                        Authentication = DBAuthentication.SQL
                    End If

                    ServerName = txtServer.Text
                    UName = TxtUserID.Text
                    Password = TxtPassword.Text

                    If Not String.IsNullOrEmpty(txtDatabase.Text.Trim()) Then
                        If Not IsDatabaseExists(New SqlConnection(conStr)) Then
                            Config = DBConfigType.NewDatabase
                            DatabaseName = txtDatabase.Text
                        Else
                            ' Fix Start
                            lblMsgBar.Text = "Database Already Exists."
                            txtDatabase.Text = Nothing
                            txtDatabase.Focus()
                            Return
                            ' Fix End
                        End If
                    Else
                        lblMsgBar.Text = "Enter Database Name."
                        Return
                    End If

                    If DatabaseName <> String.Empty Then

                        Dim strConn As String = ""

                        If Authentication.ToString() = "Windows" Then
                            strConn = "Authentication:windows#Server:" + ServerName + "#Database:" + DatabaseName
                        Else
                            strConn = "Authentication:server#Server:" + ServerName + "#Database:" + DatabaseName + "#UserID:" + UName + "#Password:" + Password
                        End If

                        strConn = strConn + "#Provider:System.Data.SqlClient"

                        Dim dbs As New DatabaseConfiguration.Configurations.DatabaseSecurity()
                        Dim FilePath As String = Application.StartupPath + System.IO.Path.DirectorySeparatorChar + "DBConfig.QuickERP"

                        dbs.EncryptStringtoFile(strConn, FilePath)
                        Dim sqlCon As SqlConnection = New SqlConnection(conStr)
                        sqlCon.Open()
                        Application.DoEvents()
                        ExecuteSql(sqlCon, DatabaseName)
                        Me.Cursor = Cursors.Default

                        If sqlCon.State <> ConnectionState.Closed Then
                            sqlCon.Close()
                        End If

                        lblMsgBar.Text = "Created New DataBase : " + txtDatabase.Text

                        If IsLoadedFromStartup Then
                            IsConfigured = True
                            dbs.EncryptStringtoFile(strConn, FilePath)
                            MessageBox.Show("Database created successfully.\r\nPlease re-run application now..", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.Close()
                        Else
                            If MessageBox.Show("Do You want to Open New Database?", "ERP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                                Dim ID As Integer = 0
                                objDB.Name = txtDatabase.Text
                                objDB.ServerName = txtServer.Text
                                objDB.Authentication = CmbAuthentication.Text
                                objDB.UserID = TxtUserID.Text
                                objDB.Password = TxtPassword.Text
                                objDB.DatabaseName = txtDatabase.Text
                                objDB.ID = ID

                                ''BeanHelper.DBConnectionsBean.objDBConn = objDB
                                ''BeanHelper.DBConnectionsBean.ExecuteData(QuickERP.CommonEnums.InvoiceOperations.I)

                                Dim obj As frmDBConnections = New frmDBConnections()
                                obj.Show()
                            End If
                        End If
                    Else
                        lblMsgBar.Text = "Database Name is Invalid."
                    End If
                End If
            Catch ex As Exception
                Me.Cursor = Cursors.Default
                lblMsgBar.Text = ex.Message
            End Try
        End If
    End Sub

    Private Sub cmbdatabase_Enter(ByVal sender As Object, ByVal e As EventArgs)
        Try
            cmbdatabase.DataSource = New List(Of DatabaseConfiguration.Entities.Database)

            If CmbAuthentication.Text = "Windows Authentication" Then
                DatabaseConfiguration.Common.Authentication = DatabaseConfiguration.DatabaseAuthentication.WindowsAuthentication
                DatabaseConfiguration.Common.ServerName = txtServer.Text

                Dim lst As List(Of DatabaseConfiguration.Entities.Database)

                lst = cng.GetDatabases()
                cmbdatabase.DataSource = lst
                cmbdatabase.DisplayMember = "DatabaseName"
                cmbdatabase.ValueMember = "DatabaseIndex"
            Else

                DatabaseConfiguration.Common.Authentication = DatabaseConfiguration.DatabaseAuthentication.SQLServerAuthentication

                DatabaseConfiguration.Common.ServerName = txtServer.Text
                DatabaseConfiguration.Common.UserName = TxtUserID.Text
                DatabaseConfiguration.Common.Password = TxtPassword.Text

                Dim lst As List(Of DatabaseConfiguration.Entities.Database)

                lst = cng.GetDatabases()
                cmbdatabase.DataSource = lst
                cmbdatabase.DisplayMember = "DatabaseName"
                cmbdatabase.ValueMember = "DatabaseIndex"

                TxtPassword.Enabled = True
                TxtUserID.Enabled = True
                LblUserId.Enabled = True
                LblPassword.Enabled = True

                'grpServerAuth.Enabled = true;
                TxtPassword.Enabled = True
                TxtUserID.Enabled = True
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Sub ExecuteSql(ByVal sqlCon As SqlConnection, ByVal DBName As String)
        Try
            Dim SqlLine() As String
            Dim regex As Regex = New Regex("^GO", RegexOptions.IgnoreCase Or RegexOptions.Multiline)

            Dim txtSQL As String = GetScript("install.txt")
            Dim sb As StringBuilder = New StringBuilder()

            sb.Append(txtSQL)
            sb.Replace("<<DBName>>", DBName)
            SqlLine = regex.Split(sb.ToString())

            Dim cmd As SqlCommand = sqlCon.CreateCommand()
            cmd.Connection = sqlCon

            Dim line As String
            For Each line In SqlLine
                If line.Length > 0 Then
                    cmd.CommandText = line
                    cmd.CommandType = CommandType.Text
                    cmd.CommandTimeout = 0
                    Try
                        cmd.ExecuteNonQuery()
                    Catch s As SqlException
                        MessageBox.Show(s.Message)
                        ExecuteDrop(sqlCon)
                        Exit For
                    End Try
                End If
            Next
        Catch Ex As Exception
            MessageBox.Show(Ex.Message)
        End Try
    End Sub
    Private Shared Sub ExecuteDrop(ByVal sqlCon As SqlConnection)
        If sqlCon.State <> ConnectionState.Closed Then
            sqlCon.Close()
        End If
        sqlCon.Open()
        Dim cmd As SqlCommand = sqlCon.CreateCommand()
        cmd.Connection = sqlCon
        cmd.CommandText = GetScript("uninstall.txt")
        cmd.CommandType = CommandType.Text
        cmd.CommandTimeout = 0
        cmd.ExecuteNonQuery()
        sqlCon.Close()
    End Sub
    Private Shared Function GetScript(ByVal name As String) As String
        'Assembly asm =  Assembly.GetExecutingAssembly();
        Dim str As Stream = File.Open(Application.StartupPath + "\\install.txt", FileMode.Open)
        Dim reader As StreamReader = New StreamReader(str)
        Return reader.ReadToEnd()
    End Function

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
    Public Sub New(ByVal _Startup As Boolean)

        ' This call is required by the designer.
        InitializeComponent()
        IsConfigured = False
        IsLoadedFromStartup = _Startup
        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call. 
    End Sub

    Private Sub frmDatabasesetting_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim frmDialog As New Form
        frmDialog.ControlBox = False
        frmDialog.WindowState = FormWindowState.Normal
        frmDialog.ShowInTaskbar = False
        frmDialog.ShowIcon = False
        frmDialog.StartPosition = FormStartPosition.CenterScreen
        frmDialog.Size = New Size(250, 80)
        frmDialog.TopMost = True

        Dim lblProgressLabel As New Label()
        lblProgressLabel.AutoSize = False
        lblProgressLabel.Dock = DockStyle.Fill
        lblProgressLabel.TextAlign = ContentAlignment.MiddleCenter
        lblProgressLabel.ForeColor = Color.Blue
        lblProgressLabel.Text = "Getting SQL Server(s) from Network."
        frmDialog.Controls.Add(lblProgressLabel)

        frmDialog.Show()
        Application.DoEvents()

        'Dim Conn_Drg As String = String.Empty
        'Dim dbSecurity As New DatabaseConfiguration.Configurations.DatabaseSecurity
        'dbSecurity.DecryptFiletoString()

        'txtServer.Text = dbSecurity.ServerName
        'CmbAuthentication.Text = dbSecurity.Authentication + " " + "Authentication"
        'TxtUserID.Text = dbSecurity.UserName
        'TxtPassword.Text = dbSecurity.Password

        'cmbdatabase_Enter(Nothing, Nothing)
        'cmbdatabase.Text = dbSecurity.DatabaseName
        frmDialog.Close()
    End Sub


    Private Sub rbtnAttach_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtnAttach.CheckedChanged
        If rbtnAttach.Checked Then
            cmbdatabase.Enabled = True
            txtDatabase.Enabled = False
            cmbdatabase_Enter(sender, e)
            btnConfigure.Text = "&Configure"
        End If
    End Sub

    Private Sub rbtnCreateDatabase_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtnCreateDatabase.CheckedChanged
        btnConfigure.Text = "&Create"
        txtDatabase.Enabled = True
        cmbdatabase.Enabled = False
    End Sub

    Private Sub tmrClear_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmrClear.Tick
        lblMsgBar.Text = String.Empty
    End Sub

    Private Sub TxtPassword_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtPassword.Leave
        cmbdatabase_Enter(sender, e)
    End Sub

    Private Sub CmbAuthentication_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbAuthentication.SelectedIndexChanged
        If (CmbAuthentication.Text = "Windows Authentication") Then
            TxtPassword.Enabled = False
            TxtUserID.Enabled = False
        Else
            TxtPassword.Enabled = True
            TxtUserID.Enabled = True
        End If
    End Sub
End Class