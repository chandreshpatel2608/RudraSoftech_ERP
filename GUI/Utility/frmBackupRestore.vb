Imports Business

Public Class frmBackupRestore

    Inherits frmParent


    Dim strDatabaseName As String = Nothing
    Dim strBackupPath As String = Nothing
    Dim myDataView As New DataView

    Private Sub frmMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        myDataView = New DataView(ObjInfoCtl.dtbAppParameter)
        myDataView.RowFilter = "Code = " & ParameterSetup.DatabaseName
        strDatabaseName = myDataView(0)("Value")

        myDataView.RowFilter = "Code = " & ParameterSetup.BackupPath
        strBackupPath = myDataView(0)("Value")


    End Sub

    Private Sub btnBackup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBackup.Click

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Dim strCmd As String

        picProgress.Visible = True

        strCmd = "BACKUP DATABASE " & strDatabaseName & " TO DISK='" & strBackupPath & "\" & strDatabaseName.ToString & Format(DateTime.Now(), "ddMMyyHHmmss") & ".bak' WITH INIT"

        Try

            txtStatus.AppendText(Format(DateTime.Now, "mm:ss.ff") & "   Database " & strDatabaseName.ToString & " backup in progress" & vbCrLf & vbCrLf)
            objDBError = objSQLDal.ExecuteNonQuery(strCmd, CommandType.Text, False)

        Catch ex As ApplicationException

            picProgress.Visible = False

            txtStatus.AppendText("Database " & strDatabaseName.ToString & " backup failed" & vbCrLf & vbCrLf)
            
            Return
        Catch ex As AccessViolationException

            picProgress.Visible = False

            txtStatus.AppendText("Database " & strDatabaseName.ToString & " backup failed" & vbCrLf & vbCrLf)

            Return
        Catch ex As Exception
            picProgress.Visible = False

            txtStatus.AppendText("Database " & strDatabaseName.ToString & " backup failed" & vbCrLf & vbCrLf)
            Return
        End Try

        picProgress.Visible = False

        txtStatus.AppendText(Format(DateTime.Now, "mm:ss.ff") & "   Database " & strDatabaseName & " Backup Sucessfull.." & vbCrLf & vbCrLf)
        txtStatus.AppendText("Backup Path : " & strBackupPath & "\" & vbCrLf & vbCrLf)
        txtStatus.AppendText("You Can Close Form.....!" & vbCrLf & vbCrLf)

        picProgress.Visible = False
    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub


End Class