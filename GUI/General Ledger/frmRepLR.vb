#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Collections.Generic
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

#End Region

Public Class frmRepLR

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

            strSQL = "SELECT  FinalSource.CompanyCode,FinalSource.VoucherTypeCode, FinalSource.VoucherTypeName,  " & _
        " FinalSource.CompanyName,FinalSource.CompanyAddress1,FinalSource.CompanyAddress2,FinalSource.CompanyCity, FinalSource.DocumentNo,FinalSource.DocumentDate,FinalSource.CustomerName,              FinalSource.CustomerGSTNo,FinalSource.SalesManCode,FinalSource.LRNo,FinalSource.LRDate,FinalSource.TransportCode,FinalSource.TransportName, " & _
        " FinalSource.SalesManName,FinalSource.CityName,FinalSource.UserName, FinalSource.Notes,'' As ItemName,SUM(FinalSource.Quantity) As Quantity, " & _
        " FinalSource.EntryTime As EntryTime,SUM(FinalSource.RoundOffAmount) As RoundOffAmount,SUM(FinalSource.GrossAmount) - SUM(FinalSource.SalesReturnAmount) As GrossAmount," & _
        " SUM(FinalSource.TaxableAmount) As TaxableAmount, SUM(FinalSource.DiscountAmount) As DiscountAmount, " & _
        " SUM(FinalSource.AdditionalCharges) As AdditionalCharges,SUM(FinalSource.ReceivedAmount) As ReceivedAmount, " & _
        " SUM(FinalSource.ReceivedAmountCard) As ReceivedAmountCard, SUM(FinalSource.OutStandingAmount) As OutStandingAmount,  " & _
        " ISNULL(SUM(FinalSource.VatAmount),0) As SGSTAmount, ISNULL(SUM(FinalSource.AdditionalVat),0) As CGSTAmount,     " & _
        " ISNULL(SUM(FinalSource.CSTAmount),0) As IGSTAmount,  ISNULL(SUM(FinalSource.CessAmount),0) As CessAmount,   " & _
        " SUM(FinalSource.NetAmount) NetAmount,(CASE WHEN ISNULL(SUM(FinalSource.ReceivedAmount),0) <> 0 THEN 'CASH' ELSE 'CREDIT' END) AS SalesType " & _
        " FROM   (  SELECT  tranSalesHeader.CompanyCode As CompanyCode, tranSalesHeader.VoucherTypeCode As VoucherTypeCode, " & _
        " ISNULL(stmVoucherType.Name,'') As VoucherTypeName, ISNULL(mstCompany.Name,'') As CompanyName,      " & _
        "  ISNULL(mstCompany.Address1,'') As CompanyAddress1,  ISNULL(mstCompany.Address2,'') As CompanyAddress2,      " & _
        " ISNULL(CompanyCity.Name,'') As CompanyCity, ISNULL(tranSalesHeader.LRNo,'') As LRNo,   " & _
        " ISNULL(tranSalesHeader.LRDate,'') As LRDate,  ISNULL(tranSalesHeader.TransportCode,'') As TransportCode,    " & _
        "  transalesheader.DocumentNoPrefix +''+transalesheader.DocumentNo+''+transalesheader.DocumentNoSufix AS DocumentNo, " & _
        " transalesheader.DocumentDate,transalesHeader.RoundOffAmount, tranSalesHeader.GrossAmount,tranSalesHeader.SalesReturnAmount,    " & _
        " tranSalesHeader.GrossAmount - tranSalesHeader.SalesReturnAmount + tranSalesHeader.AdditionalCharges - tranSalesHeader.DiscountAmount As TaxableAmount,     " & _
        " tranSalesHeader.DiscountAmount,  tranSalesHeader.AdditionalCharges, " & _
        " tranSalesHeader.ReceivedAmount,      tranSalesHeader.ReceivedAmountCard," & _
        " tranSalesHeader.OutStandingAmount,     tranSalesHeader.VatAmount,  tranSalesHeader.AdditionalVat," & _
        " tranSalesHeader.CSTAmount,      tranSalesHeader.CessAmount, " & _
        " tranSalesHeader.NetAmount,ISNULL(mstCustomer.Name, tranSalesHeader.CustomerName) As CustomerName," & _
        " ISNULL(mstCustomer.GSTNO, '') As CustomerGSTNo, ISNULL(mstCity.Name,'') As CityName," & _
        " ISNULL(mstSalesMan.SalesManCode,'') As SalesManCode," & _
        " ISNULL(mstTransport.Name,'') As TransportName,     ISNULL(mstSalesMan.Name,'') As SalesManName," & _
        " ISNULL(mstUser.Name,'') As UserName,  tranSalesHeader.EntryTime AS EntryTime, " & _
        " ISNULL((Select SUM((CASE WHEN IsReturnItem = 0 THEN Quantity ELSE Quantity * - 1 END))  From tranSalesDetail  Where HeaderCode = tranSalesHeader.Code " & _
        " ),0) As Quantity, tranSalesHeader.Notes  FROM    tranSalesHeader     " & _
        " LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
        " LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code   " & _
        " LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code  " & _
        " LEFT JOIN mstCity CompanyCity On mstCompany.CityCode = CompanyCity.Code  " & _
        " LEFT JOIN mstSalesMan ON tranSalesHeader.SalesManCode = mstSalesMan.Code  " & _
        " LEFT JOIN stmVoucherType On tranSalesHeader.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = tranSalesHeader.CompanyCode " & _
        " LEFT JOIN mstUser On tranSalesHeader.UserCode = mstUser.Code  " & _
        " LEFT JOIN mstTransport ON tranSalesHeader.TransportCode = mstTransport.Code " & _
        "  WHERE   tranSalesHeader.VoucherTypeCode in (104, 105, 106) And      " & _
        " tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "'  AND     " & _
        " ((" & ObjInfoCtl.CompanyCode & " = 0 And 1=1) OR (" & ObjInfoCtl.CompanyCode & " <> 0 and tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & "))   " & _
        " ) As FinalSource  GROUP BY  FinalSource.CompanyCode, FinalSource.VoucherTypeCode,   " & _
        " FinalSource.VoucherTypeName, FinalSource.CompanyName, FinalSource.CompanyAddress1,  FinalSource.CompanyAddress2, " & _
        " FinalSource.CompanyCity, FinalSource.LRNo, FinalSource.LRDate, FinalSource.TransportCode, " & _
        " FinalSource.TransportName, FinalSource.DocumentNo, FinalSource.DocumentDate, " & _
        " FinalSource.CustomerName, FinalSource.CustomerGSTNo, FinalSource.CityName, " & _
        " FinalSource.UserName, FinalSource.SalesManCode, FinalSource.SalesManName, " & _
        " FinalSource.EntryTime, FinalSource.Notes  ORDER BY FinalSource.DocumentDate, FinalSource.DocumentNo "





            dtbDetail = OReportData.OpenRecordSet(strSQL)

            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_LR.rdlc"


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", "LR Register")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_PROC_REG_SALES_SUMMARY", dtbDetail))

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
