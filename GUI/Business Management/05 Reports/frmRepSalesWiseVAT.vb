#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSalesWiseVAT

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

            strSQL = "SELECT FinalSource.Code, FinalSource.VoucherTypeCode, FinalSource.DocumentDate, FinalSource.DocumentNo, FinalSource.CustomerName, FinalSource.GrossAmount, FinalSource.DiscountPercentage, FinalSource.VATAmount, FinalSource.AddVATAmount, FinalSource.NetAmount FROM ( "

            strSQL = strSQL & "SELECT    tranSalesHeader.Code, " & _
                     "          tranSalesHeader.VoucherTypeCode As VoucherTypeCode, " & _
                     "          tranSalesHeader.DocumentDate As DocumentDate, " & _
                     "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                     "          ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                     "          ISNULL(SUM((Case When tranSalesDetail.IsReturnItem = 0 THEN ((tranSalesDetail.Amount / (100+tranSalesDetail.VATPercentage+tranSalesDetail.AddVatPercentage)) * 100)  Else ((tranSalesDetail.Amount / (100+tranSalesDetail.VATPercentage+tranSalesDetail.AddVatPercentage)) * 100) * - 1 END)) ,0) As GrossAmount, " & _
                     "          tranSalesHeader.DiscountPercentage, " & _
                     "          ISNULL(SUM((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.VATAmount Else tranSalesDetail.VATAmount * - 1 END)),0) As VATAmount, " & _
                     "          ISNULL(SUM((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.AddVatAmount Else tranSalesDetail.AddVatAmount * - 1 END)),0) As AddVATAmount, " & _
                     "          tranSalesHeader.NetAmount " & _
                     "FROM      tranSalesDetail " & _
                     "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                     "          LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                     "WHERE     tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                     "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_SALES_RETAIL & ", " & CONST_VOUCHERTYPE_SALES_TAX & " , " & CONST_VOUCHERTYPE_ESTIMATE & ") " & _
                     "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' "

            If txtVATPercentage.Text <> "" Then
                strSQL = strSQL & " AND tranSalesDetail.VATPercentage + tranSalesDetail.AddVatPercentage = " & txtVATPercentage.Text
            End If

            strSQL = strSQL & " GROUP BY    tranSalesHeader.Code, " & _
                              "             tranSalesHeader.VoucherTypeCode, " & _
                              "             tranSalesHeader.DocumentDate, " & _
                              "             mstCustomer.Name, " & _
                              "             tranSalesHeader.DocumentNoPrefix, " & _
                              "             tranSalesHeader.DocumentNoSufix, " & _
                              "             tranSalesHeader.DocumentNo, " & _
                              "             tranSalesHeader.DiscountPercentage, " & _
                              "             tranSalesHeader.NetAmount "


            strSQL = strSQL & " UNION ALL " & _
                    "SELECT    tranSalesHeader.Code, " & _
                  "          tranSalesHeader.VoucherTypeCode As VoucherTypeCode, " & _
                  "          tranSalesHeader.DocumentDate As DocumentDate, " & _
                  "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                  "          ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                  "          ISNULL(SUM((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount  Else tranSalesDetail.Amount * - 1 END)) ,0) As GrossAmount, " & _
                  "          tranSalesHeader.DiscountPercentage, " & _
                  "          tranSalesHeader.VatAmount As VATAmount, " & _
                  "          tranSalesHeader.AdditionalVAT As AddVATAmount, " & _
                  "          tranSalesHeader.NetAmount " & _
                  "FROM      tranSalesDetail " & _
                  "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                  "          LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                  "WHERE     tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                  "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                  "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_RETAIL & ", " & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                  "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' "

            If txtVATPercentage.Text <> "" Then
                strSQL = strSQL & " AND tranSalesDetail.VATPercentage + tranSalesDetail.AddVatPercentage = " & txtVATPercentage.Text
            End If

            strSQL = strSQL & " GROUP BY    tranSalesHeader.Code, " & _
                              "             tranSalesHeader.VoucherTypeCode, " & _
                              "             tranSalesHeader.DocumentDate, " & _
                              "             mstCustomer.Name, " & _
                              "             tranSalesHeader.DocumentNoPrefix, " & _
                              "             tranSalesHeader.DocumentNoSufix, " & _
                              "             tranSalesHeader.DocumentNo, " & _
                              "             tranSalesHeader.DiscountPercentage, " & _
                              "             tranSalesHeader.NetAmount ,tranSalesHeader.VatAmount,tranSalesHeader.AdditionalVAT) As FinalSource Order By FinalSource.DocumentDate, FinalSource.DocumentNo"






            dtbDetail = OReportData.OpenRecordSet(strSQL)
            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_SALESBILLWISE_VAT.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SALESBILLWISE_VAT.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SALESBILLWISE_VAT.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Sales Bill Wise SGST & CGST")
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