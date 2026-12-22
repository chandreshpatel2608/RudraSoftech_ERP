Imports Business
Public Class FrmChangePassword

    Inherits frmParent

    Dim oData As New Business.User
    Dim oEnt As New Entities.User

    Private Sub frmLogin_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        oEnt = oData.SelectSingleRecord(ObjInfoCtl.UserCode)

        With Me
            .txtUserName.Text = oEnt.LoginID
            .txtOldPassword.Focus()
        End With
    End Sub


    Private Sub txtOldPassword_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOldPassword.Validated

        If String.Compare(txtOldPassword.Text, oEnt.Password, False) <> 0 Then
            Call MsgBox("Old Password Mismatch.....", MsgBoxStyle.Critical, Me.Text)
            txtOldPassword.Text = ""
            txtOldPassword.Focus()
        Else
            txtNewPassword.Focus()
        End If

    End Sub

    Private Sub txtConfirmNewPassword_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtConfirmPassword.Validated

        If txtConfirmPassword.Text <> "" Then


            If String.Compare(txtConfirmPassword.Text, txtNewPassword.Text, False) <> 0 Then
                Call MsgBox("Confirm Password Mismatch.....", MsgBoxStyle.Critical, Me.Text)
                txtConfirmPassword.Text = ""
                txtConfirmPassword.Focus()

            Else

                With oEnt
                    oEnt.Password = txtNewPassword.Text
                End With

                btnChange.Focus()
            End If

        End If

    End Sub

    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

    Private Sub btnChange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnChange.Click
        Dim objDBError As New Business.DBError
        Try
            objDBError = oData.UpdateRecord(oEnt)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("Change Password failed" & vbNewLine & _
                                  "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                  "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                Call MsgBox("Password Changed Successfully..!", MsgBoxStyle.Information, Me.Text)
                Me.Close()
                Me.Dispose()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtNewPassword_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNewPassword.Validated
        If txtNewPassword.Text = "" Then
            Call MsgBox("Please Enter New Password...!", MsgBoxStyle.Information, Me.Text)
            txtNewPassword.Focus()
        End If
    End Sub
End Class