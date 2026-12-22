#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSupplierWiseSales

    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim oSupplierData As New Business.Supplier
    Dim oSupplierEnt As New Entities.Supplier
    Dim dtbSupplier As New DataTable

    Dim bolCompanyHelp As Boolean
    Dim bolSupplierHelp As Boolean

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbSupplier = oSupplierData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControl()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""

            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

        End With
    End Sub

#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
        End If
    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.Panel1.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region


#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        picWaiting.Visible = True
        StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
        Me.Refresh()

        Dim dtb As New DataTable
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
                     "          tranSalesDetail.Quantity As Quantity,  " & _
                     "          tranSalesDetail.Rate As Rate,  " & _
                     "          tranSalesDetail.LessPercentage As LessPercentage,  " & _
                     "          tranSalesDetail.LessAmount As LessAmount,  " & _
                     "          tranSalesDetail.NetRate As NetRate,  " & _
                     "          tranSalesDetail.Amount As Amount,  " & _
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
                     "          ISNULL(mstTagItem.SupplierCode,0) As SupplierCode, " & _
                     "          ISNULL(mstSupplier.Name,'') As SupplierName " & _
                     "FROM      tranSalesDetail " & _
                     "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = transalesheader.Code " & _
                     "          LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code  " & _
                     "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
                     "          LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code  " & _
                     "          LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code " & _
                     "          LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
                     "          LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                     "          LEFT JOIN mstUOM On mstItemCategory.UOMCode = mstUOM.Code " & _
                     "          LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code " & _
                     "          LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
                     "          LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
                     "          LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
                     "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                     "          LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                     "          LEFT JOIN mstSalesman ON tranSalesHeader.SalesManCode = mstSalesMan.Code " & _
                     "WHERE     tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode

            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND tranSalesHeader.CompanyCode = " & txtCompany.Tag
            End If

            If txtSupplier.Tag <> 0 Then
                strSQL = strSQL & " AND mstTagItem.SupplierCode = " & txtSupplier.Tag
            End If

            'Abhishek
            'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            '    strSQL = strSQL & " AND tranSalesHeader.VoucherTypeCode <> " & CONST_VOUCHERTYPE_SALES_CHALLAN
            'Else
            '    strSQL = strSQL & " AND tranSalesHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_SALES_CHALLAN
            'End If

            strSQL = strSQL & " ORDER BY tranSalesHeader.DocumentNo, tranSalesHeader.DocumentDate"

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then
                If dtb.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_SUPPLIERWISE_SALES.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SUPPLIERWISE_SALES.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SUPPLIERWISE_SALES.rdlc"
                    End If



                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_SALES_REPORTS", dtb))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False
                StatusLabelInstruction.Text = ""
                Me.Refresh()

                Call ResetControl()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try


    End Sub

#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region


#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        pnlHelpGrid.Visible = False
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then
            bolCompanyHelp = True
            bolSupplierHelp = False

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


    Private Sub btnCustomerHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSupplierHelp.Click

        If dtbSupplier.Rows.Count > 0 Then
            bolCompanyHelp = False
            bolSupplierHelp = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbSupplier


            SearchControl.HelpField = "SupplierName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"

        Else
            Call MsgBox("No Records Found for Supplier...!!!")
            Exit Sub
        End If

    End Sub

#End Region


#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then
            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)

            btnSupplierHelp.Focus()
        ElseIf bolSupplierHelp Then
            txtSupplier.Text = r(1)
            txtSupplier.Tag = r(0)

            dtpFromDate.Focus()
        End If

        pnlHelpGrid.Visible = False

    End Sub
#End Region



End Class