#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepCustomerWiseSales

    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer

    Dim oCustomerGroupData As New Business.CustomerGroup
    Dim oCustomerGroupEnt As New Entities.CustomerGroup
    Dim dtbCustomerGroup As New DataTable


    Dim bolCompanyHelp As Boolean
    Dim bolCustomerHelp As Boolean
    Dim bolCustomerGroupHelp As Boolean

    Dim btyEntryType As Byte
    Dim bolFormLoad As Boolean = True
#End Region

#Region " Constants For Grid "

    Const GRID_COLUMN_SR_NO As Byte = 0
    Const GRID_COLUMN_CustomerName As Byte = 1
    Const GRID_COLUMN_MobileNo As Byte = 2
    Const GRID_COLUMN_CityName As Byte = 3
    Const GRID_COLUMN_NetAmount As Byte = 4

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()


            Call ResetControl()
            dtbCustomerGroup = oCustomerGroupData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

            Call LoadDataInGrid()

            bolFormLoad = False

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

            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""

            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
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

    '#Region " Print Button Click "

    '    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '        picWaiting.Visible = True
    '        StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
    '        Me.Refresh()

    '        Dim dtb As New DataTable
    '        Dim OReportData As New Business.GetRecordSet
    '        Dim strSQL As String

    '        Try

    '            strSQL = "SELECT    tranSalesHeader.CompanyCode, " & _
    '                     "          ISNULL(mstCompany.Name,'') As CompanyName,  " & _
    '                     "          transalesheader.DocumentNoPrefix +''+transalesheader.DocumentNo+''+transalesheader.DocumentNoSufix AS DocumentNo,  " & _
    '                     "          transalesheader.DocumentDate,  " & _
    '                     "          ISNULL(tranSalesHeader.CustomerName,'') As CustomerName,  " & _
    '                     "          ISNULL(tranSalesHeader.CityName,'') As CityName,  " & _
    '                     "          ISNULL(tranSalesHeader.SalesManCode,0) As SalesManCode, " & _
    '                     "          ISNULL(tranSalesHeader.GrossAmount,0) As GrossAmount, " & _
    '                     "          ISNULL(tranSalesHeader.DiscountAmount,0) As DiscountAmount, " & _
    '                     "          ISNULL(tranSalesHeader.NetAmount,0) As NetAmount, " & _
    '                     "          ISNULL(mstSalesMan.Name,'') As SalesManName,  " & _
    '                     "          tranSalesDetail.Pcs As Pcs,  " & _
    '                     "          tranSalesDetail.Quantity As Quantity,  " & _
    '                     "          tranSalesDetail.Rate As Rate,  " & _
    '                     "          tranSalesDetail.LessPercentage As LessPercentage,  " & _
    '                     "          tranSalesDetail.LessAmount As LessAmount,  " & _
    '                     "          tranSalesDetail.NetRate As NetRate,  " & _
    '                     "          tranSalesDetail.Amount As Amount,  " & _
    '                     "          tranSalesDetail.TagItemCode As TagItemCode, " & _
    '                     "          ISNULL(mstTagItem.Name,'') As TagItemName, " & _
    '                     "          ISNULL(mstTagItem.ShortName,'') As TagItemShortName, " & _
    '                     "          ISNULL(mstTagItem.ItemCode,0) As ItemCode, " & _
    '                     "          ISNULL(mstItem.Name,'') As ItemName, " & _
    '                     "          ISNULL(mstItem.ShortName,'') As ItemShortName, " & _
    '                     "          ISNULL(mstItem.ItemCategoryCode,0) As ItemCategoryCode, " & _
    '                     "          ISNULL(mstItemCategory.Name,'') As ItemCategoryName, " & _
    '                     "          ISNULL(mstUOM.Code,0) As UOMCode, " & _
    '                     "          ISNULL(mstUOM.Name,'') As UOMName, " & _
    '                     "          ISNULL(mstUOM.Symbol,'') As UOMSymbol, " & _
    '                     "          ISNULL(mstItem.DepartmentCode,0) As DepartmentCode, " & _
    '                     "          ISNULL(mstDepartment.Name,'') As DepartmentName, " & _
    '                     "          ISNULL(mstItem.BrandCode,0) as BrandCode, " & _
    '                     "          ISNULL(mstBrand.Name,'') As BrandName, " & _
    '                     "          ISNULL(mstItem.StyleCode,0) as StyleCode, " & _
    '                     "          ISNULL(mstStyle.Name,'') As StyleName, " & _
    '                     "          ISNULL(mstItem.PatternCode,0) As PatternCode, " & _
    '                     "          ISNULL(mstPattern.Name,'') As PatternName, " & _
    '                     "          ISNULL(mstTagItem.ColorCode,0) As ColorCode, " & _
    '                     "          ISNULL(mstColor.Name,'') As ColorName, " & _
    '                     "          ISNULL(mstTagItem.SizeCode,0) As SizeCode, " & _
    '                     "          ISNULL(mstSize.Name,'') As SizeName " & _
    '                     "FROM      tranSalesDetail " & _
    '                     "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = transalesheader.Code " & _
    '                     "          LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code  " & _
    '                     "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
    '                     "          LEFT JOIN mstCustomerGroup ON mstCustomer.CustomerGroupCode = mstCustomerGroup.Code  " & _
    '                     "          LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code  " & _
    '                     "          LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code " & _
    '                     "          LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
    '                     "          LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
    '                     "          LEFT JOIN mstUOM On mstItemCategory.UOMCode = mstUOM.Code " & _
    '                     "          LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code " & _
    '                     "          LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
    '                     "          LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
    '                     "          LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
    '                     "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
    '                     "          LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
    '                     "          LEFT JOIN mstSalesman ON tranSalesHeader.SalesManCode = mstSalesMan.Code " & _
    '                     "WHERE     tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' " & _
    '                     "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode

    '            If txtCompany.Tag <> 0 Then
    '                strSQL = strSQL & " AND tranSalesHeader.CompanyCode = " & txtCompany.Tag
    '            End If

    '            If txtCustomer.Tag <> 0 Then
    '                strSQL = strSQL & " AND tranSalesHeader.CustomerCode = " & txtCustomer.Tag
    '            End If

    '            If txtCustomerGroup.Tag <> 0 Then
    '                strSQL = strSQL & " AND mstCustomerGroup.Code = " & txtCustomerGroup.Tag
    '            End If

    '            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
    '                strSQL = strSQL & " UNION ALL " & _
    '                         "SELECT    tranSalesHeaderI.CompanyCode, " & _
    '                         "          ISNULL(mstCompany.Name,'') As CompanyName,  " & _
    '                         "          tranSalesHeaderI.DocumentNoPrefix +''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix AS DocumentNo,  " & _
    '                         "          tranSalesHeaderI.DocumentDate,  " & _
    '                         "          ISNULL(tranSalesHeaderI.CustomerName,'') As CustomerName,  " & _
    '                         "          ISNULL(tranSalesHeaderI.CityName,'') As CityName,  " & _
    '                         "          ISNULL(tranSalesHeaderI.SalesManCode,0) As SalesManCode, " & _
    '                         "          ISNULL(tranSalesHeaderI.GrossAmount,0) As GrossAmount, " & _
    '                         "          ISNULL(tranSalesHeaderI.DiscountAmount,0) As DiscountAmount, " & _
    '                         "          ISNULL(tranSalesHeaderI.NetAmount,0) As NetAmount, " & _
    '                         "          ISNULL(mstSalesMan.Name,'') As SalesManName,  " & _
    '                         "          tranSalesDetailI.Pcs As Pcs,  " & _
    '                         "          tranSalesDetailI.Quantity As Quantity,  " & _
    '                         "          tranSalesDetailI.Rate As Rate,  " & _
    '                         "          tranSalesDetailI.LessPercentage As LessPercentage,  " & _
    '                         "          tranSalesDetailI.LessAmount As LessAmount,  " & _
    '                         "          tranSalesDetailI.NetRate As NetRate,  " & _
    '                         "          tranSalesDetailI.Amount As Amount,  " & _
    '                         "          tranSalesDetailI.TagItemCode As TagItemCode, " & _
    '                         "          ISNULL(mstTagItem.Name,'') As TagItemName, " & _
    '                         "          ISNULL(mstTagItem.ShortName,'') As TagItemShortName, " & _
    '                         "          ISNULL(mstTagItem.ItemCode,0) As ItemCode, " & _
    '                         "          ISNULL(mstItem.Name,'') As ItemName, " & _
    '                         "          ISNULL(mstItem.ShortName,'') As ItemShortName, " & _
    '                         "          ISNULL(mstItem.ItemCategoryCode,0) As ItemCategoryCode, " & _
    '                         "          ISNULL(mstItemCategory.Name,'') As ItemCategoryName, " & _
    '                         "          ISNULL(mstUOM.Code,0) As UOMCode, " & _
    '                         "          ISNULL(mstUOM.Name,'') As UOMName, " & _
    '                         "          ISNULL(mstUOM.Symbol,'') As UOMSymbol, " & _
    '                         "          ISNULL(mstItem.DepartmentCode,0) As DepartmentCode, " & _
    '                         "          ISNULL(mstDepartment.Name,'') As DepartmentName, " & _
    '                         "          ISNULL(mstItem.BrandCode,0) as BrandCode, " & _
    '                         "          ISNULL(mstBrand.Name,'') As BrandName, " & _
    '                         "          ISNULL(mstItem.StyleCode,0) as StyleCode, " & _
    '                         "          ISNULL(mstStyle.Name,'') As StyleName, " & _
    '                         "          ISNULL(mstItem.PatternCode,0) As PatternCode, " & _
    '                         "          ISNULL(mstPattern.Name,'') As PatternName, " & _
    '                         "          ISNULL(mstTagItem.ColorCode,0) As ColorCode, " & _
    '                         "          ISNULL(mstColor.Name,'') As ColorName, " & _
    '                         "          ISNULL(mstTagItem.SizeCode,0) As SizeCode, " & _
    '                         "          ISNULL(mstSize.Name,'') As SizeName " & _
    '                         "FROM      tranSalesDetailI " & _
    '                         "          LEFT JOIN tranSalesHeaderI On tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code " & _
    '                         "          LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code  " & _
    '                         "          LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code  " & _
    '                         "          LEFT JOIN mstCustomerGroup ON mstCustomer.CustomerGroupCode = mstCustomerGroup.Code  " & _
    '                         "          LEFT JOIN mstTagItem ON tranSalesDetailI.TagItemCode = mstTagItem.Code  " & _
    '                         "          LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code " & _
    '                         "          LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
    '                         "          LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
    '                         "          LEFT JOIN mstUOM On mstItemCategory.UOMCode = mstUOM.Code " & _
    '                         "          LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code " & _
    '                         "          LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
    '                         "          LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
    '                         "          LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
    '                         "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
    '                         "          LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
    '                         "          LEFT JOIN mstSalesman ON tranSalesHeaderI.SalesManCode = mstSalesMan.Code " & _
    '                         "WHERE     tranSalesHeaderI.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' " & _
    '                         "          AND tranSalesHeaderI.YearCode = " & ObjInfoCtl.YearCode

    '                If txtCompany.Tag <> 0 Then
    '                    strSQL = strSQL & " AND tranSalesHeaderI.CompanyCode = " & txtCompany.Tag
    '                End If

    '                If txtCustomer.Tag <> 0 Then
    '                    strSQL = strSQL & " AND tranSalesHeaderI.CustomerCode = " & txtCustomer.Tag
    '                End If

    '                If txtCustomerGroup.Tag <> 0 Then
    '                    strSQL = strSQL & " AND mstCustomerGroup.Code = " & txtCustomer.Tag
    '                End If

    '            End If

    '            dtb = OReportData.OpenRecordSet(strSQL)

    '            If dtb IsNot Nothing Then

    '                If dtb.Rows.Count > 0 Then

    '                    Dim ShowViewer As New frmReportViewer

    '                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

    '                    If cmbReportType.SelectedIndex = CONST_REPORTTYPE_DETAIL Then
    '                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_CUSTOMERWISE_SALES.rdlc") Then
    '                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_CUSTOMERWISE_SALES.rdlc"
    '                        Else
    '                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_CUSTOMERWISE_SALES.rdlc"
    '                        End If

    '                    Else
    '                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_CUSTOMERWISE_SALES_SUMMARY.rdlc") Then
    '                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_CUSTOMERWISE_SALES_SUMMARY.rdlc"
    '                        Else
    '                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_CUSTOMERWISE_SALES_SUMMARY.rdlc"
    '                        End If

    '                    End If


    '                    Dim p As ReportParameter() = New ReportParameter(3) {}

    '                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
    '                    p(1) = New ReportParameter("ReportName", Me.Text)
    '                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))
    '                    p(3) = New ReportParameter("ReportType", cmbReportType.SelectedIndex)

    '                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_SALES_REPORTS", dtb))

    '                    ShowViewer.RViewer.LocalReport.SetParameters(p)
    '                    ShowViewer.Show()

    '                Else
    '                    Call MsgBox("No Data Found...!!!")
    '                End If

    '                picWaiting.Visible = False
    '                StatusLabelInstruction.Text = ""
    '                Me.Refresh()



    '            End If
    '        Catch ex As Exception
    '            Call MsgBox(ex.Message)
    '        End Try


    '    End Sub

    '#End Region

#Region " Load Data In Grid "

    Private Sub LoadDataInGrid()

        Dim dtb As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try
            strSQL = "SELECT FinalSource.CompanyName, " & _
                     "       FinalSource.CustomerName, " & _
                     "       FinalSource.MobileNo, " & _
                     "       FinalSource.CityName, " & _
                     "       SUM(FinalSource.NetAmount) As NetAmount " & _
                     "FROM   ("

            strSQL = strSQL & "SELECT    ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                              "          ISNULL(mstCustomer.Name,'') As CustomerName,  " & _
                              "          ISNULL(mstCustomer.MobileNo,'') As MobileNo,  " & _
                              "          ISNULL(mstCity.Name,'') As CityName, " & _
                              "          ISNULL(tranSalesHeader.NetAmount,0) As NetAmount " & _
                              "FROM      tranSalesHeader " & _
                              "          LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                              "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
                              "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code  " & _
                              "WHERE     tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                              "          AND tranSalesHeader.YearCode = '" & ObjInfoCtl.YearCode & " ' "

            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND tranSalesHeader.CompanyCode = " & txtCompany.Tag
            End If

            If txtCustomer.Tag <> 0 Then
                strSQL = strSQL & " AND tranSalesHeader.CustomerCode = " & txtCustomer.Tag
            End If


            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSQL = strSQL & " UNION ALL " & _
                         "SELECT    ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                         "          ISNULL(mstCustomer.Name,'') As CustomerName,  " & _
                         "          ISNULL(mstCustomer.MobileNo,'') As MobileNo,  " & _
                         "          ISNULL(mstCity.Name,'') As CityName, " & _
                         "          ISNULL(tranSalesHeaderI.NetAmount,0) As NetAmount " & _
                         "FROM      tranSalesHeaderI " & _
                         "          LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code " & _
                         "          LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code  " & _
                         "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code  " & _
                         "WHERE     tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                         "          AND tranSalesHeaderI.YearCode = '" & ObjInfoCtl.YearCode & " ' "

                If txtCompany.Tag <> 0 Then
                    strSQL = strSQL & " AND tranSalesHeaderI.CompanyCode = " & txtCompany.Tag
                End If

                If txtCustomer.Tag <> 0 Then
                    strSQL = strSQL & " AND tranSalesHeaderI.CustomerCode = " & txtCustomer.Tag
                End If

            End If

            strSQL = strSQL & " ) As FinalSource " & _
                              "Group by FinalSource.CustomerName, " & _
                              "       FinalSource.MobileNo, " & _
                              "       FinalSource.CityName, " & _
                              "       FinalSource.CompanyName"

            dtb = OReportData.OpenRecordSet(strSQL)

            dgData.RowCount = 0
            dgData.Rows.Clear()

            If dtb.Rows.Count > 0 Then
                dgData.Rows.Add(dtb.Rows.Count)

                For IntLoop As Integer = 0 To dgData.Rows.Count - 1
                    dgData.Item(GRID_COLUMN_SR_NO, IntLoop).Value = IntLoop + 1
                    dgData.Item(GRID_COLUMN_CustomerName, IntLoop).Value = dtb.Rows(IntLoop)("CustomerName")
                    dgData.Item(GRID_COLUMN_MobileNo, IntLoop).Value = dtb.Rows(IntLoop)("MobileNo")
                    dgData.Item(GRID_COLUMN_CityName, IntLoop).Value = dtb.Rows(IntLoop)("CityName")
                    dgData.Item(GRID_COLUMN_NetAmount, IntLoop).Value = dtb.Rows(IntLoop)("NetAmount")
                Next
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    'Private Sub btnShowData_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnShowData.Click
    '    Call LoadDataInGrid()
    'End Sub

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        If bolCustomerHelp Then
            txtCustomer.Tag = 0
            txtCustomer.Text = ""

            Call LoadDataInGrid()
        End If

        pnlHelpGrid.Visible = False
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then
            bolCompanyHelp = True
            bolCustomerHelp = False
            bolCustomerGroupHelp = False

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


    Private Sub btnCustomerHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCustomerHelp.Click


        bolCompanyHelp = False
        bolCustomerHelp = True
        bolCustomerGroupHelp = False

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl.dtTable = ObjInfoCtl.dtbCustomerHelp


        SearchControl.HelpField = "CustomerName"


        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Customer Help"


    End Sub

   

#End Region

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then
            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)
            btnCustomerHelp.Focus()
        ElseIf bolCustomerHelp Then
            txtCustomer.Text = r(1)
            txtCustomer.Tag = r(0)

            dtpFromDate.Focus()
        End If

        pnlHelpGrid.Visible = False

        Call LoadDataInGrid()



    End Sub
#End Region

#Region " Date Values Change "

    Private Sub dtpFromDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpFromDate.Validated
        If Not bolFormLoad Then
            Call LoadDataInGrid()
        End If
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpToDate.Validating
        If Not bolFormLoad Then
            Call LoadDataInGrid()
        End If
    End Sub

#End Region

End Class