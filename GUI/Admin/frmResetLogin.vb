#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmResetLogin

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oData As New Business.User
    Dim oEnt As New Entities.User
    Dim dtbUserData As DataTable

#End Region

#Region " Constants "
    Const GRID_COLUMN_USERCODE_CODE As Byte = 0
    Const GRID_COLUMN_USER_NAME As Byte = 1
    Const GRID_COLUMN_LOGIN_ACTIVE As Byte = 2
#End Region

#Region " Form_Load "

    Private Sub frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Call GetActiveUsers()
    End Sub

#End Region

#Region " Get Active Users "

    Private Sub GetActiveUsers()
        Dim intI As Integer
        Try

        
            dtbUserData = oData.SelectAllActiveUser()

            If dtbUserData.Rows.Count > 0 Then
                dgActiveUser.Rows.Clear()

                dgActiveUser.Columns(GRID_COLUMN_USERCODE_CODE).DataPropertyName = dtbUserData.Columns("UserCode").ToString
                dgActiveUser.Columns(GRID_COLUMN_USER_NAME).DataPropertyName = dtbUserData.Columns("UserName").ToString
                dgActiveUser.Columns(GRID_COLUMN_USERCODE_CODE).DataPropertyName = dtbUserData.Columns("LoginOpen").ToString

                For intI = 0 To dtbUserData.Rows.Count - 1
                    dgActiveUser.Rows.Add(dtbUserData.Rows(intI)("UserCode"), _
                                          dtbUserData.Rows(intI)("UserName"), _
                                          dtbUserData.Rows(intI)("LoginOpen"))
                Next

            Else
                dgActiveUser.Rows.Clear()
                dgActiveUser.RowCount = 0

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Button Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim intI As Integer
        Dim objDBError As New DBError

        For intI = 0 To dgActiveUser.RowCount - 1
            If dgActiveUser.Item(GRID_COLUMN_LOGIN_ACTIVE, intI).Value Then
                objDBError = oData.SetUserLoginOff(dgActiveUser.Item(GRID_COLUMN_USERCODE_CODE, intI).Value)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Set Login Off", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If
        Next

        Call MsgBox("User(s) Unlock Successfully...!!", MsgBoxStyle.Information, Me.Text)
        Call Me.Close()
        Call Me.Dispose()

    End Sub
#End Region

End Class