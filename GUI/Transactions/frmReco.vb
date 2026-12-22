Imports Business

Public Class frmReco
    Dim MyDClass As New MyDataClass
    Dim P_K As New ArrayList(5)
    Dim P_V As New ArrayList(5)
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim intLoop As Integer
        For intLoop = 0 To dgTestDetail.RowCount - 1
            If dgTestDetail.Item(3, intLoop).Value <> "" Then
                P_K.Clear()
                P_V.Clear()
                P_K.Add("@Code")
                P_V.Add(dgTestDetail.Item(0, intLoop).Value)
                P_K.Add("@Prefix")
                P_V.Add("BP/")
                P_K.Add("@Yearcode")
                P_V.Add(ObjInfoCtl.YearCode + 1)
                P_K.Add("@Date")
                P_V.Add(CDate(dgTestDetail.Item(3, intLoop).Value))
                MyDClass.SPExecute("Reco_Update", P_K, P_V)
            End If
        Next
        MsgBox("BANK UPDATED SUCESSFULLY !!", MsgBoxStyle.Information)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If cmbMonth.SelectedIndex > 0 Then
            FillGrid()
        End If
    End Sub
    Public Sub ResetControls()
        dgTestDetail.Rows.Clear()
    End Sub
    Private Sub cmbMonth_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbMonth.SelectedIndexChanged
        If cmbMonth.SelectedIndex > 0 Then
            FillGrid()
        End If
    End Sub
    Public Sub FillGrid()
        Dim intI As Integer
        Dim dt As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim str As String
        Try
            With Me
                If cmbMode.SelectedIndex = 0 Then
                    str = "select Code,ChequeNo,ChequeDate,'' as ClearDt from tranBankEntry where documentNoPrefix='BP/' AND " & _
                       "         YearCode = " & ObjInfoCtl.YearCode & "  AND " & _
                     "          CompanyCode = " & ObjInfoCtl.CompanyCode & "  AND " & _
                     "          DATENAME(MONTH,DocumentDate)= '" & cmbMonth.Text & "'"
                Else
                    str = "select  Code,ChequeNo,ChequeDate,'' as ClearDt from tranBankEntry where documentNoPrefix='BR/' AND " & _
                      "         YearCode = " & ObjInfoCtl.YearCode & "  AND " & _
                    "          CompanyCode = " & ObjInfoCtl.CompanyCode & "  AND " & _
                    "          DATENAME(MONTH,DocumentDate)= '" & cmbMonth.Text & "'"
                End If
                dt = OReportData.OpenRecordSet(str)

                If dt.Rows.Count > 0 Then
                    dgTestDetail.Rows.Clear()

                    dgTestDetail.Rows.Add(dt.Rows.Count)
                    For intI = 0 To dt.Rows.Count - 1
                        dgTestDetail.Item(0, intI).Value = dt.Rows(intI)("Code")
                        dgTestDetail.Item(1, intI).Value = dt.Rows(intI)("ChequeNo")
                        dgTestDetail.Item(2, intI).Value = dt.Rows(intI)("ChequeDate")
                        dgTestDetail.Item(3, intI).Value = dt.Rows(intI)("ClearDt")
                    Next
                Else
                    dgTestDetail.RowCount = 0
                    dgTestDetail.Rows.Clear()
                End If

            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub frmReco_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cmbMonth.SelectedIndex = System.DateTime.Now.Month.ToString()
        cmbMode.SelectedIndex = 0
        cmbMonth_SelectedIndexChanged(Nothing, Nothing)
    End Sub

    Private Sub cmbMode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbMode.SelectedIndexChanged
        If cmbMode.SelectedIndex > 0 Then
            FillGrid()
        End If
    End Sub
End Class