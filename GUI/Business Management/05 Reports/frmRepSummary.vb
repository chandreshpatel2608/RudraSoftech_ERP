#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSummary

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

            strSQL = "SELECT    tranSalesHeader.CompanyCode, " & _
                     "          ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                     "          transalesheader.DocumentNoPrefix +''+transalesheader.DocumentNo+''+transalesheader.DocumentNoSufix AS DocumentNo,  " & _
                     "          transalesheader.DocumentDate,  " & _
                     "          ISNULL(tranSalesHeader.CustomerName,'') As CustomerName,  " & _
                     "          ISNULL(tranSalesHeader.CityName,'') As CityName,  " & _
                     "          ISNULL(tranSalesHeader.SalesManCode,0) As SalesManCode, " & _
                     "          ISNULL(mstSalesMan.Name,'') As SalesManName,  " & _
                     "          tranSalesDetail.Pcs As Pcs,  " & _
                     "          (CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Quantity ELSE tranSalesDetail.Quantity * -1 END)  As Quantity,  " & _
                     "          tranSalesDetail.Rate As Rate,  " & _
                     "          tranSalesDetail.LessPercentage As LessPercentage,  " & _
                     "          tranSalesDetail.LessAmount As LessAmount,  " & _
                     "          tranSalesDetail.NetRate As NetRate,  " & _
                     "          ((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount * -1 END)  - Round((tranSalesDetail.Amount * tranSalesHeader.DiscountPercentage * 0.01),0)) As Amount,  " & _
                     "          tranSalesDetail.TagItemCode As TagItemCode, " & _
                     "          ISNULL(mstTagItem.Name,'') As TagItemName, " & _
                     "          ISNULL(mstTagItem.ShortName,'') As TagItemShortName, " & _
                     "          ISNULL(mstTagItem.ItemCode,0) As ItemCode, " & _
                     "          ISNULL(mstItem.Name,'') As ItemName, " & _
                     "          ISNULL(mstItem.ShortName,'') As ItemShortName, " & _
                     "          ISNULL(mstItem.ItemCategoryCode,0) As ItemCategoryCode, " & _
                     "          ISNULL(mstItemCategory.Name,'') As ItemCategoryName, " & _
                     "          ISNULL(mstUOM.Code,0) As UOMCode, " & _
                     "          ISNULL(mstUOM.Name,'') As UOMName, " & _
                     "          ISNULL(mstUOM.Symbol,'') As UOMSymbol, " & _
                     "          ISNULL(mstItem.DepartmentCode,0) As DepartmentCode, " & _
                     "          ISNULL(mstDepartment.Name,'') As DepartmentName, " & _
                     "          ISNULL(mstItem.BrandCode,0) as BrandCode, " & _
                     "          ISNULL(mstBrand.Name,'') As BrandName, " & _
                     "          ISNULL(mstItem.StyleCode,0) as StyleCode, " & _
                     "          ISNULL(mstStyle.Name,'') As StyleName, " & _
                     "          ISNULL(mstItem.PatternCode,0) As PatternCode, " & _
                     "          ISNULL(mstPattern.Name,'') As PatternName, " & _
                     "          ISNULL(mstTagItem.ColorCode,0) As ColorCode, " & _
                     "          ISNULL(mstColor.Name,'') As ColorName, " & _
                     "          ISNULL(mstTagItem.SizeCode,0) As SizeCode, " & _
                     "          ISNULL(mstSize.Name,'') As SizeName, " & _
                     "          ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                     "          ISNULL(mstLotNo.Name,'') As LotNo " & _
                     "FROM      tranSalesDetail " & _
                     "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = transalesheader.Code " & _
                     "          LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code  " & _
                     "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
                     "          LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code  " & _
                     "          LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code " & _
                     "          LEFT JOIN mstItem ON tranSalesDetail.ItemCode = mstItem.Code " & _
                     "          LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                     "          LEFT JOIN mstUOM On mstItemCategory.UOMCode = mstUOM.Code " & _
                     "          LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code " & _
                     "          LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
                     "          LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
                     "          LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
                     "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                     "          LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                     "          LEFT JOIN mstSalesman ON tranSalesHeader.SalesManCode = mstSalesMan.Code " & _
                     "          LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                     "          LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code " & _
                     "WHERE     tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode

            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND tranSalesHeader.CompanyCode = " & txtCompany.Tag
            End If

            dtbDetail = OReportData.OpenRecordSet(strSQL)

            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_PURCHASEWISE_CST.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_PURCHASEWISE_CST.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_PURCHASEWISE_CST.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_BUSINESS_PURCHASEWISE_CST", dtbDetail))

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