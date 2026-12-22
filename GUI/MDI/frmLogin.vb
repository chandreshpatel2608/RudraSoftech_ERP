Imports Business
Imports System.IO

Public Class frmLogin

    Dim oData As New Business.User
    Dim oEnt As New Entities.User

    Dim dtbUserData As New DataTable
    Dim myDataView As DataView

    Dim strSql As String
    Dim OGetRecordDetail As New Business.GetRecordSet

    Dim strFilter As String
    Dim intUserCode As Integer

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.Close()
        Application.Exit()
    End Sub

    Private Sub frmLogin_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        If Not IsNothing(oData) Then
            oData = Nothing
        End If
        If Not IsNothing(oEnt) Then
            oEnt = Nothing
        End If
    End Sub

    Private Sub frmLogin_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        strSql = "SELECT Code, LoginId, Password From mstUser Where LoginActive = 1 Order By LoginId"
        dtbUserData = OGetRecordDetail.OpenRecordSet(strSql)
        myDataView = New DataView(dtbUserData)

        txtUserName.Focus()

        If ObjInfoCtl.UserCode <> 0 Then
            txtUserName.Text = ObjInfoCtl.strLoginID
            txtUserName.Enabled = False
        End If

    End Sub

    Private Sub txtUserName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtUserName.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtPassword_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtUserName_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUserName.Validated
        myDataView.RowFilter = "LoginId Like '" & txtUserName.Text & "'"

        If myDataView.Count > 0 Then
            picUserNameOk.Visible = True
            picUserNameWrong.Visible = False

            intUserCode = myDataView(0)("Code")
        Else
            picUserNameOk.Visible = False
            picUserNameWrong.Visible = True

            txtUserName.Text = ""
            txtUserName.Focus()
        End If

    End Sub

    Private Sub txtPassword_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPassword.Validated

        If intUserCode = "1" Then ' Super User
            ' If txtPassword.Text = "1" Then
            If txtPassword.Text = "Cbuterfly1" Then
                myDataView.RowFilter = "Code=1"
            Else
                myDataView.RowFilter = "0=1"
            End If

        Else

            If File.Exists("C:\Windows\setuprudrasoftech.txt") = False Then
                If File.Exists(Application.StartupPath & "\setuprudrasoftech.txt") = False Then
                    Call MsgBox("You Are Not Authorized To Use This Application...!", MsgBoxStyle.Critical, "Rudra Softech...")
                    Me.Close()
                    Me.Dispose()
                    End
                End If
            End If

            myDataView.RowFilter = "LoginId Like '" & txtUserName.Text & "' And Password = '" & txtPassword.Text & "'"

        End If


        If myDataView.Count > 0 Then
            picPasswordOk.Visible = True
            picPasswordWrong.Visible = False

            ObjInfoCtl.UserCode = myDataView.Item(0)(0)
            DialogResult = Windows.Forms.DialogResult.OK

            Me.Close()
            Me.Dispose()


        Else
            picPasswordOk.Visible = False
            picPasswordWrong.Visible = True

            txtPassword.Text = ""
            txtPassword.Focus()
        End If
    End Sub

End Class