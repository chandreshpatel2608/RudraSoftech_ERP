#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmCostEncryptMethod

    Inherits frmParent


#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.CostEncryptMethod
    Dim oEnt As New Entities.CostEncryptMethod
    'Dim dtbVoucherType As DataTable

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            oEnt = oData.SelectAllRecord()

            If oEnt IsNot Nothing Then
                With Me
                    .txtNum0.Text = oEnt.Num0
                    .txtNum1.Text = oEnt.Num1
                    .txtNum2.Text = oEnt.Num2
                    .txtNum3.Text = oEnt.Num3
                    .txtNum4.Text = oEnt.Num4
                    .txtNum5.Text = oEnt.Num5
                    .txtNum6.Text = oEnt.Num6
                    .txtNum7.Text = oEnt.Num7
                    .txtNum8.Text = oEnt.Num8
                    .txtNum9.Text = oEnt.Num9

                End With

            End If
          


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try


    End Sub

#End Region

#Region "Methods"

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            With oEnt
                .Num0 = txtNum0.Text
                .Num1 = txtNum1.Text
                .Num2 = txtNum2.Text
                .Num3 = txtNum3.Text
                .Num4 = txtNum4.Text
                .Num5 = txtNum5.Text
                .Num6 = txtNum6.Text
                .Num7 = txtNum7.Text
                .Num8 = txtNum8.Text
                .Num9 = txtNum9.Text
            End With

            objDBError = oData.UpdateRecord(oEnt.Num0, _
                                            oEnt.Num1, _
                                            oEnt.Num2, _
                                            oEnt.Num3, _
                                            oEnt.Num4, _
                                            oEnt.Num5, _
                                            oEnt.Num6, _
                                            oEnt.Num7, _
                                            oEnt.Num8, _
                                            oEnt.Num9)

            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            Call MsgBox("Cost Encrypt Method Updates Successfully...!!", MsgBoxStyle.Information, Me.Text)
            Me.Close()
            Me.Dispose()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function

#End Region

#Region "Toolbar Button Events"

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If platinumTextbox.platinumTextBox.requiredFieldsCheck(Me) = True Then
            Call SaveData()
        Else
            MsgBox("There are required fields in the Form!", MsgBoxStyle.Exclamation, Me.Text)
        End If

    End Sub
#End Region

#End Region

End Class