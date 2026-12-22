#Region " Imports "

Imports Microsoft.Reporting.WinForms
Imports System.Text.RegularExpressions
Imports System.IO

#End Region
Public Class frmChequePrint

    Inherits frmParent


    Private Sub frmChequePrint_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Call ResetControl()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ResetControl()
        With Me
            .txtAccountName.Text = ""
            .cmbAccountPay.SelectedIndex = 1
            .dtpFromDate.Value = Date.Today
            .txtAmount.Text = Format(0, "#0.00")

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""
        End With
    End Sub

#Region " Print Cheque "

    Private Sub PrintCheque()

        Dim dtbReportData As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSql As String
        Dim strAmountInWord As String
        Dim btyAccountPay As Byte
        Dim strDate As String
        Dim Day1 As String = String.Empty
        Dim Day2 As String = String.Empty
        Dim Month1 As String = String.Empty
        Dim Month2 As String = String.Empty
        Dim Year1 As String = String.Empty
        Dim Year2 As String = String.Empty
        Dim Year3 As String = String.Empty
        Dim Year4 As String = String.Empty


        Try

            strSql = "SELECT '" & txtAccountName.Text & "' As AccountName, " & _
                     "       '' AS AccountNameGujarati, " & _
                     "       '' AS ChequeNo,  " & _
                     "       '" & dtpFromDate.Value & "' As CheqeDate, " & _
                     "       '' As Notes, " & _
                     "       '' As NotesGujarati, " & _
                     "       " & txtAmount.Text & " As ChequeAmount "

            dtbReportData = OReportData.OpenRecordSet(strSql)

            If dtbReportData IsNot Nothing Then

                picWaiting.Visible = True
                StatusLabelInstruction.Text = "Please Wait While Report Generating..."

                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_UTILITY_CHEQUE_PRINT_ENGLISH.rdlc"
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_UTILITY_CHEQUE_PRINT_ENGLISH.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_UTILITY_CHEQUE_PRINT_ENGLISH.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_UTILITY_CHEQUE_PRINT_ENGLISH.rdlc"
                End If


                Dim p As ReportParameter()
                p = New ReportParameter(9) {}

                btyAccountPay = cmbAccountPay.SelectedIndex
                p(0) = New ReportParameter("AccountPay", btyAccountPay)

                strAmountInWord = OReportData.AmtInWord(CDbl(txtAmount.Text))
                strAmountInWord = strAmountInWord.ToString.Replace("Rupees", "      ")

                p(1) = New ReportParameter("AmountInWord", strAmountInWord)

                strDate = Format(CDate(dtbReportData.Rows(0)("CheqeDate")), "ddMMyyyy")

                Dim substrings() As String = Regex.Split(strDate, "")

                For ctr As Integer = 0 To substrings.Length - 1
                    Select Case ctr
                        Case 0

                        Case 1
                            Day1 = substrings(ctr)

                        Case 2
                            Day2 = substrings(ctr)

                        Case 3
                            Month1 = substrings(ctr)

                        Case 4
                            Month2 = substrings(ctr)

                        Case 5
                            Year1 = substrings(ctr)

                        Case 6
                            Year2 = substrings(ctr)

                        Case 7
                            Year3 = substrings(ctr)
                        Case 8

                            Year4 = substrings(ctr)

                    End Select
                Next

                p(2) = New ReportParameter("Day1", Day1.ToString)
                p(3) = New ReportParameter("Day2", Day2.ToString)
                p(4) = New ReportParameter("Month1", Month1.ToString)
                p(5) = New ReportParameter("Month2", Month2.ToString)
                p(6) = New ReportParameter("Year1", Year1.ToString)
                p(7) = New ReportParameter("Year2", Year2.ToString)
                p(8) = New ReportParameter("Year3", Year3.ToString)
                p(9) = New ReportParameter("Year4", Year4.ToString)


                ShowViewer.RViewer.LocalReport.DataSources.Clear()
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_UTILITY_CHEQUE_PRINT", dtbReportData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)

                ShowViewer.Show()
                picWaiting.Visible = False
                StatusLabelInstruction.Text = ""

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub btnToolPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Call PrintCheque()
        Call ResetControl()
    End Sub

    Private Sub btnToolExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

End Class