#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports Newtonsoft.Json.Linq
Imports Microsoft.Office.Interop
Imports System.Reflection
Imports System.Runtime.InteropServices

#End Region

Public Class frmUnregGST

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
            strSQL = "SELECT FinalSource.SequenceNo,FinalSource.Code, FinalSource.VoucherTypeCode, FinalSource.DocumentDate, FinalSource.DocumentNo, FinalSource.CustomerName,FinalSource.Name, FinalSource.GSTNo,FinalSource.GrossAmount, FinalSource.DiscountPercentage, FinalSource.VATAmount, FinalSource.AddVATAmount,FinalSource.IGSTAmount, FinalSource.NetAmount,FinalSource.State FROM ( "
            If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
                strSQL = strSQL & " SELECT 0 As SequenceNo,tranSalesHeader.Code, " & _
                      "          tranSalesHeader.VoucherTypeCode As VoucherTypeCode, " & _
                      "          tranSalesHeader.DocumentDate As DocumentDate, " & _
                      "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                      "          ISNULL(mstCustomer.Name,'') As CustomerName,mstCity.Name ,ISNULL(mstCustomer.GSTNo,'') As GSTNo, " & _
                      "          ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN SUM(tranSalesDetail.Amount)  Else SUM(tranSalesDetail.Amount) * - 1 END) ,0) As GrossAmount, " & _
                      "          (case when tranSalesDetail.VATPercentage=0 then tranSalesDetail.CSTPercentage/2 else tranSalesDetail.VATPercentage end) as DiscountPercentage, " & _
                      "          ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN SUM(tranSalesDetail.VATAmount) Else SUM(tranSalesDetail.VATAmount) * - 1 END),0) As VATAmount, " & _
                     "          ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN SUM(tranSalesDetail.AddVatAmount) Else SUM(tranSalesDetail.AddVatAmount) * - 1 END),0) As AddVATAmount, " & _
                     "          ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN SUM(tranSalesDetail.CSTAmount) Else SUM(tranSalesDetail.CSTAmount) * - 1 END),0) As IGSTAmount, " & _
                      "          tranSalesHeader.NetAmount ,convert(varchar, states.StateCode ) +' - ' +  states.Name as State " & _
                      " FROM      tranSalesDetail " & _
                      "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                      "          LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                      "          LEFT JOIN mstcity On mstCustomer.CityCode = mstcity.Code " & _
                      "        LEFT JOIN mstState states On mstcity.StateCode  = states.Code  " & _
                      " WHERE     tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                      "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                      "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                      "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and tranSalesHeader.CompanyCode =" & ObjInfoCtl.CompanyCode & " "

                strSQL = strSQL & " GROUP BY    tranSalesHeader.Code, " & _
                                  "             tranSalesHeader.VoucherTypeCode, " & _
                                  "             tranSalesHeader.DocumentDate, " & _
                                  "             mstCustomer.Name,mstCity.Name,mstCustomer.GSTNo, " & _
                                  "             tranSalesHeader.DocumentNoPrefix, " & _
                                  "             tranSalesHeader.DocumentNoSufix, " & _
                                  "             tranSalesHeader.DocumentNo, " & _
                                  "             tranSalesDetail.VATPercentage,tranSalesDetail.CSTPercentage , " & _
                                  "             tranSalesHeader.NetAmount,tranSalesDetail.IsReturnItem,states.StateCode,states.Name ) As FinalSource Order By FinalSource.DocumentDate, FinalSource.DocumentNo"


            Else
                strSQL = strSQL & " SELECT    0 As SequenceNo,tranSalesHeader.Code, " & _
               "          tranSalesHeader.VoucherTypeCode As VoucherTypeCode, " & _
               "          tranSalesHeader.DocumentDate As DocumentDate, " & _
               "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
               "          ISNULL(mstCustomer.Name,'') As CustomerName,mstCity.Name ,ISNULL(mstCustomer.GSTNo,'') As GSTNo, " & _
               "          (tranSalesHeader.GrossAmount -tranSalesHeader.DiscountAmount ) As GrossAmount, " & _
               "          (case when tranSalesHeader.VATPercentage=0 then tranSalesHeader.CSTPercentage/2 else tranSalesHeader.VATPercentage end) as DiscountPercentage, " & _
               "          tranSalesHeader.VatAmount As VATAmount, " & _
               "          tranSalesHeader.AdditionalVAT As AddVATAmount, " & _
               "          tranSalesHeader.CSTAmount As IGSTAmount, " & _
               "          tranSalesHeader.NetAmount ,convert(varchar, states.StateCode ) +' - ' +  states.Name as State " & _
               "FROM      tranSalesHeader " & _
               "          LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
               "          LEFT JOIN mstcity On mstCustomer.CityCode = mstcity.Code " & _
                "        LEFT JOIN mstState states On mstcity.StateCode  = states.Code  " & _
               "WHERE     tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
               "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
               "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & "," & CONST_VOUCHERTYPE_SALES_TAX & ") " & _
               "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and mstCustomer.GSTNo = ''and tranSalesHeader.CompanyCode =" & ObjInfoCtl.CompanyCode & "" & _
                " GROUP BY    tranSalesHeader.Code, " & _
                                  "             tranSalesHeader.VoucherTypeCode, " & _
                                  "             tranSalesHeader.DocumentDate, " & _
                                  "             mstCustomer.Name,mstCustomer.GSTNo,mstCity.Name, " & _
                                  "             tranSalesHeader.DocumentNoPrefix, " & _
                                  "             tranSalesHeader.DocumentNoSufix, " & _
                                  "             tranSalesHeader.DocumentNo, tranSalesHeader.GrossAmount, " & _
                                  "             tranSalesHeader.VATPercentage, " & _
                                  "             tranSalesHeader.NetAmount ,tranSalesHeader.VatAmount,tranSalesHeader.AdditionalVAT,tranSalesHeader.CSTPercentage,tranSalesHeader.CSTAmount,tranSalesHeader.DiscountAmount,states.StateCode,states.Name ) As FinalSource Order By  FinalSource.State,FinalSource.DocumentDate, FinalSource.DocumentNo"

            End If





            dtbDetail = OReportData.OpenRecordSet(strSQL)
            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If intParaValue = CONST_BUSINESSTYPE_BARCODE Then
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SALESBILLWISE_GST.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "B2CS.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Sales B2CS Unregistered")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_BUSINESS_SALESWISE_VAT", dtbDetail))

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


        Try

            dtbCompany = oCompanyData.SelectAllRecord()

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

            Call ResetControl()
            btnCompanyHelp.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .dtpFromDate.Value = ObjInfoCtl.datYearStartDate
            .dtpToDate.Value = ObjInfoCtl.datYearEndDate

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

        End With
    End Sub

#End Region

#End Region

#Region " Help Button Click "


    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbCompany
            SearchControl.HelpField = "CompanyName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Company Help"

        Else
            Call MsgBox("No Records Found for Company...!!!")
            Exit Sub
        End If

    End Sub

#End Region

#Region " Help Close Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        SearchControl.Visible = False
    End Sub

#End Region

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtCompany.Text = r(1)
        txtCompany.Tag = r(0)


        dtpFromDate.Focus()

        pnlHelpGrid.Visible = False

    End Sub
#End Region

   
End Class