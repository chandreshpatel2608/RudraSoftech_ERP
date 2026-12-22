#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepStatement

    Inherits frmParent

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Call DetailReport()
        Call ResetControl()
    End Sub

#End Region

#Region " Detail Report "
    Private Sub DetailReport()

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try
            If cmbCust.SelectedValue <> 0 Then 
                strSQL = " SELECT       dbo.tranEstimateHeader.DocumentNoPrefix + ' ' + dbo.tranEstimateHeader.DocumentNo AS DocumentNo, dbo.tranEstimateHeader.DocumentDate,  " & _
                            " dbo.tranEstimateHeader.GrossAmount, dbo.tranEstimateHeader.NetAmount,isnull( dbo.tranEstimateHeader.Notes,' ') AS Note, dbo.tranEstimateHeader.CustomerName,  " & _
                            "         dbo.tranEstimateHeader.CityName,dbo.tranEstimateDetail.Quantity as Quantity, dbo.tranEstimateDetail.Rate  as Rate, dbo.tranEstimateDetail.Amount, dbo.mstItem.Name as Item " & _
                            " FROM         dbo.tranEstimateHeader INNER JOIN dbo.tranEstimateDetail ON dbo.tranEstimateHeader.Code = dbo.tranEstimateDetail.HeaderCode INNER JOIN  " & _
                            " dbo.mstItem ON dbo.tranEstimateDetail.TagItemCode = dbo.mstItem.Code " & _
                            " WHERE     tranEstimateHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                        "   AND tranEstimateHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND dbo.tranEstimateHeader.CustomerCode =" & cmbCust.SelectedValue & " AND tranEstimateHeader.YearCode = " & ObjInfoCtl.YearCode
            Else
                strSQL = " SELECT       dbo.tranEstimateHeader.DocumentNoPrefix + ' ' + dbo.tranEstimateHeader.DocumentNo AS DocumentNo, dbo.tranEstimateHeader.DocumentDate,  " & _
                          " dbo.tranEstimateHeader.GrossAmount, dbo.tranEstimateHeader.NetAmount,isnull( dbo.tranEstimateHeader.Notes,' ') AS Note, dbo.tranEstimateHeader.CustomerName,  " & _
                          "         dbo.tranEstimateHeader.CityName, dbo.tranEstimateDetail.Quantity as Quantity, dbo.tranEstimateDetail.Rate  as Rate, dbo.tranEstimateDetail.Amount, dbo.mstItem.Name as Item " & _
                          " FROM         dbo.tranEstimateHeader INNER JOIN dbo.tranEstimateDetail ON dbo.tranEstimateHeader.Code = dbo.tranEstimateDetail.HeaderCode INNER JOIN  " & _
                          " dbo.mstItem ON dbo.tranEstimateDetail.TagItemCode = dbo.mstItem.Code " & _
                          " WHERE     tranEstimateHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                         "  AND tranEstimateHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & "  AND tranEstimateHeader.YearCode = " & ObjInfoCtl.YearCode
            End If



            dtbDetail = OReportData.OpenRecordSet(strSQL)

            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_Statement.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_Statement.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_Statement.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}
                    Dim c As Integer = cmbCust.SelectedValue
                    p(0) = New ReportParameter("ReportName", " Monthly Statement " + ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))
                    p(2) = New ReportParameter("Code", c)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_Statement", dtbDetail))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()

                Else
                    Call MsgBox("No Data Found...!!!")
                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Private Variables And Constants "

    Dim oCompanyData As New Business.Company

    Dim dtbCompany As New DataTable

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim dt As New DataTable
        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dt = StartUp.get_Datatable("select 0 as code,'All' as Name from mstcustomer union select code,Name from mstcustomer")

            With Me.cmbCust
                .DataSource = dt
                .DisplayMember = "Name"
                .ValueMember = "code"
            End With
            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

            Call ResetControl()
            Dim fyStart As New Date(Date.Today.AddMonths(-3).Year, 4, 1)

            dtpFromDate.Value = fyStart
            dtpToDate.Value = fyStart.AddYears(1).AddDays(-1)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .dtpFromDate.Value = ObjInfoCtl.datYearStartDate
            .dtpToDate.Value = ObjInfoCtl.datYearEndDate

        End With
    End Sub

#End Region

#End Region




End Class