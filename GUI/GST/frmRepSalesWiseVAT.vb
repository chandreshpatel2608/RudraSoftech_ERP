#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports Newtonsoft.Json.Linq
Imports Microsoft.Office.Interop
Imports System.Reflection
Imports System.Runtime.InteropServices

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

            If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
                strSQL = "SELECT FinalSource.SequenceNo,FinalSource.Code, FinalSource.VoucherTypeCode, FinalSource.DocumentDate, FinalSource.DocumentNo, FinalSource.CustomerName,FinalSource.Name, FinalSource.GSTNo,FinalSource.GrossAmount, FinalSource.DiscountPercentage, FinalSource.VATAmount, FinalSource.AddVATAmount,FinalSource.IGSTAmount, FinalSource.NetAmount,FinalSource.State FROM ( "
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

            ElseIf intParaValue = 7 Then
                strSQL = "SELECT FinalSource.SequenceNo,FinalSource.Code, FinalSource.VoucherTypeCode, FinalSource.DocumentDate, FinalSource.DocumentNo, FinalSource.CustomerName,FinalSource.Name, FinalSource.GSTNo,FinalSource.GrossAmount, FinalSource.DiscountPercentage, FinalSource.VATAmount, FinalSource.AddVATAmount,FinalSource.IGSTAmount, FinalSource.NetAmount,FinalSource.State,FinalSource.Qty,FinalSource.SaleType FROM ( "
                strSQL = strSQL & " SELECT 0 As SequenceNo,tranSalesHeader.Code, " & _
                      "          tranSalesHeader.VoucherTypeCode As VoucherTypeCode, " & _
                      "          tranSalesHeader.DocumentDate As DocumentDate,CASE   WHEN  tranSalesHeader.salesType =2 then 'Card' WHEN tranSalesHeader.salesType =1 then 'Credit' else 'Cash' end as SaleType ," & _
                      "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                      "          ISNULL(mstCustomer.Name,'') As CustomerName,mstCity.Name ,ISNULL(mstCustomer.GSTNo,'') As GSTNo, " & _
                      "          ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN SUM(tranSalesDetail.Amount)  Else SUM(tranSalesDetail.Amount) * - 1 END) ,0) As GrossAmount, " & _
                      "          tranSalesDetail.Rate as DiscountPercentage, " & _
                      "          tranSalesHeader.VatAmount As VATAmount, " & _
                     "          tranSalesHeader.AdditionalVAT As AddVATAmount, " & _
                     "          ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN SUM(tranSalesDetail.CSTAmount) Else SUM(tranSalesDetail.CSTAmount) * - 1 END),0) As IGSTAmount, " & _
                      "          tranSalesHeader.NetAmount ,mstitem.ShortName as State ,(select sum(quantity) from tranSalesdetail where headercode =tranSalesHeader.code) as Qty " & _
                      " FROM      tranSalesDetail " & _
                      "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                      "          LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                      "          LEFT JOIN mstcity On mstCustomer.CityCode = mstcity.Code " & _
                      "        LEFT JOIN mstitem  On tranSalesDetail.ItemCode  = mstitem.Code  " & _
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
                                  "            tranSalesDetail.Rate, tranSalesHeader.VatAmount ,tranSalesHeader.AdditionalVAT , " & _
                                  "             tranSalesHeader.NetAmount,tranSalesDetail.IsReturnItem,mstitem.ShortName, tranSalesHeader.SalesType ) As FinalSource Order By FinalSource.DocumentDate, FinalSource.DocumentNo"


            Else
                strSQL = "SELECT FinalSource.SequenceNo,FinalSource.Code, FinalSource.VoucherTypeCode,FinalSource.AdditionalCharges, FinalSource.DocumentDate, FinalSource.DocumentNo, FinalSource.CustomerName,FinalSource.Name, FinalSource.GSTNo,FinalSource.GrossAmount, FinalSource.DiscountPercentage, FinalSource.VATAmount, FinalSource.AddVATAmount,FinalSource.IGSTAmount, FinalSource.NetAmount,FinalSource.State,FinalSource.Qty FROM ( "
                strSQL = strSQL & " SELECT    0 As SequenceNo,tranSalesHeader.Code, tranSalesHeader.AdditionalCharges ," & _
               "          tranSalesHeader.VoucherTypeCode As VoucherTypeCode, " & _
               "          tranSalesHeader.DocumentDate As DocumentDate, " & _
               "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
               "          ISNULL(mstCustomer.Name,'') As CustomerName,mstCity.Name ,ISNULL(mstCustomer.GSTNo,'') As GSTNo, " & _
               "          (tranSalesHeader.GrossAmount -tranSalesHeader.DiscountAmount ) As GrossAmount, " & _
               "          (case when tranSalesHeader.VATPercentage=0 then tranSalesHeader.CSTPercentage/2 else tranSalesHeader.VATPercentage end) as DiscountPercentage, " & _
               "          tranSalesHeader.VatAmount As VATAmount, " & _
               "          tranSalesHeader.AdditionalVAT As AddVATAmount, " & _
               "          tranSalesHeader.CSTAmount As IGSTAmount, " & _
               "          tranSalesHeader.NetAmount ,convert(varchar, states.StateCode ) +' - ' +  states.Name as State ,(select sum(quantity) from tranSalesdetail where headercode =tranSalesHeader.code) as Qty " & _
               "FROM      tranSalesHeader " & _
               "          LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
               "          LEFT JOIN mstcity On mstCustomer.CityCode = mstcity.Code " & _
                "        LEFT JOIN mstState states On mstcity.StateCode  = states.Code  " & _
               "WHERE     tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
               "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
               "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & "," & CONST_VOUCHERTYPE_SALES_TAX & ") " & _
               "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and tranSalesHeader.CompanyCode =" & ObjInfoCtl.CompanyCode & "  " & _
                " GROUP BY    tranSalesHeader.Code, " & _
                                  "             tranSalesHeader.VoucherTypeCode, tranSalesHeader.AdditionalCharges , " & _
                                  "             tranSalesHeader.DocumentDate, " & _
                                  "             mstCustomer.Name,mstCustomer.GSTNo,mstCity.Name, " & _
                                  "             tranSalesHeader.DocumentNoPrefix, " & _
                                  "             tranSalesHeader.DocumentNoSufix, " & _
                                  "             tranSalesHeader.DocumentNo, tranSalesHeader.GrossAmount, " & _
                                  "             tranSalesHeader.VATPercentage, " & _
                                  "             tranSalesHeader.NetAmount ,tranSalesHeader.VatAmount,tranSalesHeader.AdditionalVAT,tranSalesHeader.CSTPercentage,tranSalesHeader.CSTAmount,tranSalesHeader.DiscountAmount,states.StateCode,states.Name " & _
                      "UNION ALL " & _
                " SELECT  	TOP 100 PERCENT 1 As SequenceNo,transalesReturnHeader.Code, 0 as AdditionalCharges , " & _
                "          transalesReturnHeader.VoucherTypeCode As VoucherTypeCode, " & _
                "          transalesReturnHeader.DocumentDate As DocumentDate, " & _
                "         transalesReturnHeader.DocumentNo As DocumentNo, " & _
                "          ISNULL(mstCustomer.Name,'') As CustomerName,mstCity.Name ,ISNULL(mstCustomer.GSTNo,'') As GSTNo, " & _
                "          (transalesReturnHeader.GrossAmount -transalesReturnHeader.DiscountAmount ) As GrossAmount, " & _
                "          5 as DiscountPercentage, " & _
                "          transalesReturnHeader.TotalVatAmount As VATAmount, " & _
                "          transalesReturnHeader.TOTALAddVATAmount As AddVATAmount, " & _
                "          0 As IGSTAmount, " & _
                "          transalesReturnHeader.NetAmount  ,convert(varchar, states.StateCode ) +' - ' +  states.Name as State ,0 as Qty " & _
                "           FROM      transalesReturnHeader " & _
                "          LEFT JOIN mstCustomer On transalesReturnHeader.CustomerCode = mstCustomer.Code " & _
                "          LEFT JOIN mstcity On mstCustomer.CityCode = mstcity.Code " & _
                "        LEFT JOIN mstState states On mstcity.StateCode  = states.Code  " & _
                "          WHERE     transalesReturnHeader.CompanyCode = " & txtCompany.Tag & " AND mstcustomer.gstNo <>'' " & _
                "          AND transalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                "          AND transalesReturnHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & ") " & _
                "          AND transalesReturnHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "'" & _
                 " GROUP BY    transalesReturnHeader.Code, " & _
                                  "             transalesReturnHeader.VoucherTypeCode, " & _
                                  "             transalesReturnHeader.DocumentDate, " & _
                                  "             mstCustomer.Name,mstCustomer.GSTNo,mstCity.Name, " & _
                                  "             transalesReturnHeader.DocumentNoPrefix, " & _
                                  "             transalesReturnHeader.DocumentNoSufix, " & _
                                  "             transalesReturnHeader.DocumentNo, transalesReturnHeader.GrossAmount, " & _
                                  "             transalesReturnHeader.NetAmount ,transalesReturnHeader.TotalVatAmount,transalesReturnHeader.TOTALAddVATAmount,transalesReturnHeader.DiscountAmount,states.StateCode,states.Name) As FinalSource Order By FinalSource.DocumentDate, FinalSource.DocumentNo"

            End If





            dtbDetail = OReportData.OpenRecordSet(strSQL)
            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If intParaValue = CONST_BUSINESSTYPE_BARCODE Then
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SALESBILLWISE_GST.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SALESBILLWISE_VAT.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Sales Bill Wise GST")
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

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        JSONReport()
    End Sub
    Private Sub JSONReport()
        Dim dtb As New DataTable
        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Dim json As String = "{'gstin':"

        Try
            strSQL = "SELECT distinct ISNULL(mstCompany.STNo,'') As gstin,ISNULL(mstCustomer.GSTNo,'') As ctin,customercode FROM tranSalesHeader " & _
                      " LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code   " & _
                     " LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                     " WHERE    tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                   "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                   "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                   "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and mstCustomer.GSTNo <> '' "



            dtbDetail = OReportData.OpenRecordSet(strSQL)

            If dtbDetail IsNot Nothing Then
                If dtbDetail.Rows.Count > 0 Then
                    json = json & "'" & dtbDetail.Rows(0)("gstin").ToString() & "'" & ",'fp':" & "'" & Format(dtpFromDate.Value, "MMyyyy") & "'" & ",'gt':0,'cur_gt':0,'version':'GST2.2.4','hash':'hash','b2b':["
                    B2B(dtbDetail, json)
                    b2cs(json)
                    '   cdnr(json)
                    json = json & "}"
                    Dim read1 = JObject.Parse(json)
                    Dim SaveFileDialog1 As New SaveFileDialog
                    SaveFileDialog1.Filter = "JSON Files (*.json*)|*.json"
                    If SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
                        My.Computer.FileSystem.WriteAllText _
                        (SaveFileDialog1.FileName, read1.ToString(), True)
                    End If
                End If
            Else
                Call MsgBox("No Data Found...!!!")

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub b2cs(ByRef json As String)
        Dim str As String
        Dim dtb As New DataTable
        Dim dtbDetail As New DataTable
        Dim i, j As Integer
        Dim OReportData As New Business.GetRecordSet
        json = json & ",'b2cs':["
       


        If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then

            str = "SELECT  tranSalesHeader.DocumentNo AS inum, tranSalesHeader.DocumentDate AS idt,SUM(tranSalesHeader.GrossAmount) As val,isnull(mststate.statecode,24) As pos, " & _
                    "  ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount  Else tranSalesDetail.Amount * - 1 END) ,0)  As txval,(tranSalesDetail.VATPercentage *2) as rt,ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.VATAmount Else tranSalesDetail.VATAmount * - 1 END),0) As samt, ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.AddVatAmount Else tranSalesDetail.AddVatAmount * - 1 END),0)  as camt,  " & _
                    " ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.CSTAmount Else tranSalesDetail.CSTAmount * - 1 END),0)  as iamt,0 AS csamt FROM tranSalesDetail LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
                   " left join mstcity on mstCustomer.CityCode  = mstcity.code  left join mststate on mstcity.Statecode =mststate.code " & _
                   " WHERE    tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                   "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                   "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                   "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and tranSalesHeader.customercode = " & dtbDetail.Rows(i)("customercode") & " " & _
                " group by tranSalesHeader.DocumentNo,tranSalesHeader.DocumentDate ,mststate.STATECODE,tranSalesDetail.IsReturnItem,tranSalesDetail.Amount,tranSalesDetail.VATPercentage,tranSalesDetail.VATAmount,tranSalesDetail.AddVatAmount,tranSalesDetail.CSTAmount "

        Else
            str = "SELECT   sum(tranSalesHeader.GrossAmount) As val,isnull(mststate.statecode,24) As pos,5 as rt,sum( tranSalesHeader.VatAmount) As samt, sum(tranSalesHeader.AdditionalVAT) as camt,sum(tranSalesHeader.CSTAmount) as iamt,0 AS csamt FROM tranSalesHeader  LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code    LEFT JOIN mstCompany ON  tranSalesHeader.CompanyCode = mstCompany.Code  left join mstcity on mstCustomer.CityCode  = mstcity.code  left join mststate on mstcity.Statecode =mststate.code   " & _
            " WHERE    tranSalesHeader.CompanyCode = " & txtCompany.Tag & "    AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & "           AND tranSalesHeader.VoucherTypeCode IN (105)           AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "'  " & _
            " AND mstCustomer.GSTNo = '' group by mststate.statecode"
        End If


        dtb = OReportData.OpenRecordSet(str)
        If dtb.Rows.Count > 0 Then
            For j = 0 To dtb.Rows.Count - 1
                If dtb.Rows(j)("camt").ToString() = "0" Then
                    json = json & "{'sply_ty':'INTER','pos':" & "'" & dtb.Rows(j)("pos").ToString() & "'" & ",'typ':'OE','txval' :" & "'" & dtb.Rows(j)("val") & "'" & ",'rt':" & "'" & dtb.Rows(j)("rt") & "','iamt':" & "'" & dtb.Rows(j)("iamt").ToString() & "'" & ",'camt':0,'samt':0,'csamt':0}"
                Else
                    json = json & "{'sply_ty':'INTRA','pos':" & "'" & dtb.Rows(j)("pos").ToString() & "'" & ",'typ':'OE','txval' :" & "'" & dtb.Rows(j)("val") & "'" & ",'rt':" & "'" & dtb.Rows(j)("rt") & "','iamt':0,'camt':" & "'" & dtb.Rows(j)("camt").ToString() & "'" & ",'samt' :" & "'" & dtb.Rows(j)("samt") & "'" & ",'csamt':0}"
                End If
                json = json & ","
            Next
        End If

        json = json.Substring(0, json.Length - 1)
        json = json & "]"
    End Sub
    Private Sub cdnr(ByRef json As String)
        Dim str As String
        Dim dtb As New DataTable
        Dim dtbDetail As New DataTable
        Dim i, j As Integer
        Dim OReportData As New Business.GetRecordSet
        json = json & ",'cdnr':["
        str = "SELECT distinct customercode,ISNULL(mstCustomer.GSTNo,'') As ctin  FROM transalesReturnHeader " & _
                   " LEFT JOIN mstCustomer ON transalesReturnHeader.CustomerCode = mstCustomer.Code   " & _
                  " WHERE    transalesReturnHeader.CompanyCode = " & txtCompany.Tag & " " & _
                "          AND transalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                "          AND transalesReturnHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & ") " & _
                "          AND transalesReturnHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and mstCustomer.GSTNo <> '' "

        dtbDetail = OReportData.OpenRecordSet(str)
        For i = 0 To dtbDetail.Rows.Count - 1
            json = json & "{'ctin':" & "'" & dtbDetail.Rows(i)("ctin").ToString() & "'" & ",'nt':["

            str = "SELECT transalesReturnHeader.DocumentNo as nt_num, isnull(tranSalesHEADER.DocumentNo,transalesReturnHeader.DocumentNo) AS inum,transalesReturnHeader.DocumentDate AS nt_dt,isnull(tranSalesHEADER.documentdate,transalesReturnHeader.DocumentDate) AS idt,transalesReturnHeader.GrossAmount As val,isnull(mststate.statecode,24) As pos, " & _
                       " transalesReturnHeader.GrossAmount As txval, 5 as rt, transalesReturnHeader.TotalVatAmount As samt, transalesReturnHeader.TotalAddVatAmount as camt,  " & _
                       " 0 as iamt,0 AS csamt FROM transalesReturnHeader  LEFT JOIN mstCustomer ON transalesReturnHeader.CustomerCode = mstCustomer.Code    LEFT JOIN mstCompany ON " & _
                       " transalesReturnHeader.CompanyCode = mstCompany.Code  left join mstcity on mstCustomer.CityCode  = mstcity.code  left join mststate on mstcity.Statecode =mststate.code " & _
                       " left join tranSalesHEADER on tranSalesHEADER.documentno=transalesReturnHeader.DocumentNoPrefix and transalesReturnHeader.CustomerCode=tranSalesHEADER.CustomerCode " & _
                       " WHERE    transalesReturnHeader.CompanyCode = " & txtCompany.Tag & " " & _
                       "          AND transalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                       "          AND transalesReturnHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & ") " & _
                       "          AND transalesReturnHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and transalesReturnHeader.customercode = " & dtbDetail.Rows(i)("customercode")

            dtb = OReportData.OpenRecordSet(str)
            If dtb.Rows.Count > 0 Then
                For j = 0 To dtb.Rows.Count - 1
                    json = json & "{'nt_num':" & "'" & dtb.Rows(j)("nt_num").ToString() & "'" & ",'nt_dt':" & "'" & Format(dtb.Rows(j)("nt_dt"), "dd-MM-yyyy") & "'" & ",'ntty':'C','val':" & "'" & dtb.Rows(j)("val").ToString() & "'" & ",'inum':" & "'" & dtb.Rows(j)("inum").ToString() & "'" & ",'idt':" & "'" & Format(dtb.Rows(j)("idt"), "dd-MM-yyyy") & "'" & ",'p_gst':'N',"
                    json = json & "'itms':[{'num':1,'itm_det':{'txval' :" & "'" & dtb.Rows(j)("val") & "'" & ",'rt':" & "'" & dtb.Rows(j)("rt") & "'"
                    If dtb.Rows(j)("camt").ToString() = "0" Then
                        json = json & ",'iamt':" & "'" & dtb.Rows(j)("iamt").ToString() & "'" & ",'csamt':0}}"
                    Else
                        json = json & ",'camt':" & "'" & dtb.Rows(j)("camt").ToString() & "'" & ",'samt' :" & "'" & dtb.Rows(j)("samt") & "'" & ",'csamt':0}}"
                    End If

                    json = json & "]},"
                Next
                json = json & "]} ,"
            End If
        Next
        json = json.Substring(0, json.Length - 1)
        json = json & "]"
    End Sub
    Private Sub B2B(ByVal dtbDetail As DataTable, ByRef json As String)
        Dim str As String
        Dim j As Integer
        Dim i As Integer
        Dim dtb As New DataTable
        Dim OReportData As New Business.GetRecordSet
        For i = 0 To dtbDetail.Rows.Count - 1
            json = json & "{'ctin':" & "'" & dtbDetail.Rows(i)("ctin").ToString() & "'" & ",'inv':["
            If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then

                str = "SELECT  tranSalesHeader.DocumentNo AS inum, tranSalesHeader.DocumentDate AS idt,SUM(tranSalesHeader.GrossAmount) As val,isnull(mststate.statecode,24) As pos, " & _
                        "  ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount  Else tranSalesDetail.Amount * - 1 END) ,0)  As txval,(tranSalesDetail.VATPercentage *2) as rt,ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.VATAmount Else tranSalesDetail.VATAmount * - 1 END),0) As samt, ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.AddVatAmount Else tranSalesDetail.AddVatAmount * - 1 END),0)  as camt,  " & _
                        " ISNULL((Case When tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.CSTAmount Else tranSalesDetail.CSTAmount * - 1 END),0)  as iamt,0 AS csamt FROM tranSalesDetail LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
                       " left join mstcity on mstCustomer.CityCode  = mstcity.code  left join mststate on mstcity.Statecode =mststate.code " & _
                       " WHERE    tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                       "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                       "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                       "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and tranSalesHeader.customercode = " & dtbDetail.Rows(i)("customercode") & " " & _
                    " group by tranSalesHeader.DocumentNo,tranSalesHeader.DocumentDate ,mststate.STATECODE,tranSalesDetail.IsReturnItem,tranSalesDetail.Amount,tranSalesDetail.VATPercentage,tranSalesDetail.VATAmount,tranSalesDetail.AddVatAmount,tranSalesDetail.CSTAmount "

            Else
                str = "SELECT  tranSalesHeader.DocumentNo AS inum, tranSalesHeader.DocumentDate AS idt,tranSalesHeader.GrossAmount As val,isnull(mststate.statecode,24) As pos, " & _
                        " tranSalesHeader.GrossAmount As txval,(tranSalesHeader.VATPercentage *2) as rt, tranSalesHeader.VatAmount As samt,    tranSalesHeader.AdditionalVAT as camt,  " & _
                        " tranSalesHeader.CSTAmount as iamt,0 AS csamt FROM tranSalesHeader  LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code    LEFT JOIN mstCompany ON " & _
                        " tranSalesHeader.CompanyCode = mstCompany.Code  left join mstcity on mstCustomer.CityCode  = mstcity.code  left join mststate on mstcity.Statecode =mststate.code " & _
                        " WHERE    tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                        "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                        "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                        "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and tranSalesHeader.customercode = " & dtbDetail.Rows(i)("customercode")
            End If

            dtb = OReportData.OpenRecordSet(str)
            If dtb.Rows.Count > 0 Then
                For j = 0 To dtb.Rows.Count - 1
                    json = json & "{'inum':" & "'" & dtb.Rows(j)("inum").ToString() & "'" & ",'idt':" & "'" & Format(dtb.Rows(j)("idt"), "dd-MM-yyyy") & "'" & ",'val':" & dtb.Rows(j)("val").ToString()
                    json = json & ",'pos':" & "'" & dtb.Rows(j)("pos").ToString() & "'" & ",'rchrg':'N','inv_typ':'R','itms':[{'num':1,'itm_det':{'txval' :" & "'" & dtb.Rows(j)("val") & "'" & ",'rt':" & "'" & dtb.Rows(j)("rt") & "'"
                    If dtb.Rows(j)("camt").ToString() = "0" Then
                        json = json & ",'iamt':" & "'" & dtb.Rows(j)("iamt").ToString() & "'" & ",'csamt':0}}"
                    Else
                        json = json & ",'camt':" & "'" & dtb.Rows(j)("camt").ToString() & "'" & ",'samt' :" & "'" & dtb.Rows(j)("samt") & "'" & ",'csamt':0}}"
                    End If

                    json = json & "]},"
                Next
                json = json & "]} ,"
            End If
        Next
        json = json.Substring(0, json.Length - 1)
        json = json & "]"
    End Sub
    Dim objExcel As Excel.Application
    Dim objWorkbook As Excel.Workbook
    Dim objSheet As Excel.Worksheet
    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        Call OpenExcelFile(Configuration.ConfigurationManager.AppSettings("Path").ToString() & "\GSTR1.xlsx", 2)

    End Sub
    Sub OpenExcelFile(ByVal FileNameToOpen As String, ByVal WorkSheetIndexToOpen As Integer)
        objExcel = New Excel.Application
        objWorkbook = objExcel.Workbooks.Open(FileNameToOpen)
        objSheet = CType(objWorkbook.Worksheets(WorkSheetIndexToOpen), Excel.Worksheet)
        Dim dtbDetail As New DataTable
        Dim ds As New DataSet
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String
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
           "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and tranSalesHeader.CompanyCode =" & ObjInfoCtl.CompanyCode & "" & _
            " GROUP BY    tranSalesHeader.Code, " & _
                              "             tranSalesHeader.VoucherTypeCode, " & _
                              "             tranSalesHeader.DocumentDate, " & _
                              "             mstCustomer.Name,mstCustomer.GSTNo,mstCity.Name, " & _
                              "             tranSalesHeader.DocumentNoPrefix, " & _
                              "             tranSalesHeader.DocumentNoSufix, " & _
                              "             tranSalesHeader.DocumentNo, tranSalesHeader.GrossAmount, " & _
                              "             tranSalesHeader.VATPercentage, " & _
                              "             tranSalesHeader.NetAmount ,tranSalesHeader.VatAmount,tranSalesHeader.AdditionalVAT,tranSalesHeader.CSTPercentage,tranSalesHeader.CSTAmount,tranSalesHeader.DiscountAmount,states.StateCode,states.Name " & _
                  "UNION ALL " & _
            " SELECT  	TOP 100 PERCENT 1 As SequenceNo,transalesReturnHeader.Code, " & _
            "          transalesReturnHeader.VoucherTypeCode As VoucherTypeCode, " & _
            "          transalesReturnHeader.DocumentDate As DocumentDate, " & _
            "          transalesReturnHeader.DocumentNoPrefix+''+transalesReturnHeader.DocumentNo+''+transalesReturnHeader.DocumentNoSufix As DocumentNo, " & _
            "          ISNULL(mstCustomer.Name,'') As CustomerName,mstCity.Name ,ISNULL(mstCustomer.GSTNo,'') As GSTNo, " & _
            "          (transalesReturnHeader.GrossAmount -transalesReturnHeader.DiscountAmount ) As GrossAmount, " & _
            "          5 as DiscountPercentage, " & _
            "          transalesReturnHeader.TotalVatAmount As VATAmount, " & _
            "          transalesReturnHeader.TOTALAddVATAmount As AddVATAmount, " & _
            "          0 As IGSTAmount, " & _
            "          transalesReturnHeader.NetAmount  ,convert(varchar, states.StateCode ) +' - ' +  states.Name as State " & _
            "           FROM      transalesReturnHeader " & _
            "          LEFT JOIN mstCustomer On transalesReturnHeader.CustomerCode = mstCustomer.Code " & _
            "          LEFT JOIN mstcity On mstCustomer.CityCode = mstcity.Code " & _
            "        LEFT JOIN mstState states On mstcity.StateCode  = states.Code  " & _
            "          WHERE     transalesReturnHeader.CompanyCode = " & txtCompany.Tag & " " & _
            "          AND transalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
            "          AND transalesReturnHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & ") " & _
            "          AND transalesReturnHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "'" & _
             " GROUP BY    transalesReturnHeader.Code, " & _
                              "             transalesReturnHeader.VoucherTypeCode, " & _
                              "             transalesReturnHeader.DocumentDate, " & _
                              "             mstCustomer.Name,mstCustomer.GSTNo,mstCity.Name, " & _
                              "             transalesReturnHeader.DocumentNoPrefix, " & _
                              "             transalesReturnHeader.DocumentNoSufix, " & _
                              "             transalesReturnHeader.DocumentNo, transalesReturnHeader.GrossAmount, " & _
                              "             transalesReturnHeader.NetAmount ,transalesReturnHeader.TotalVatAmount,transalesReturnHeader.TOTALAddVATAmount,transalesReturnHeader.DiscountAmount,states.StateCode,states.Name) As FinalSource Order By FinalSource.DocumentDate, FinalSource.DocumentNo"

        End If





        dtbDetail = OReportData.OpenRecordSet(strSQL)
        Dim i, j As Integer
        Dim gstno As String
        Dim docNo As String
        Dim docdate As Date
        Dim grossAmt As Double
        Dim state As String
        Dim disc As Double
        i = 5
        For j = 1 To dtbDetail.Rows.Count - 1

            gstno = dtbDetail.Rows(j)("GSTNo").ToString()
            docNo = dtbDetail.Rows(j)("DocumentNo").ToString()
            docdate = Format(CDate(dtbDetail.Rows(i)("DocumentDate")), "dd-MMM-yy")
            grossAmt = dtbDetail.Rows(j)("GrossAmount").ToString()
            state = dtbDetail.Rows(j)("State").ToString()
            disc = Convert.ToInt32(dtbDetail.Rows(j)("DiscountPercentage")) * 2
            objSheet.Cells(i, 1).value = gstno
            objSheet.Cells(i, 2).value = docNo
            objSheet.Cells(i, 3).value = docdate
            objSheet.Cells(i, 4).value = grossAmt
            objSheet.Cells(i, 5).value = state
            objSheet.Cells(i, 6).value = "N"
            objSheet.Cells(i, 7).value = "Regular"
            objSheet.Cells(i, 9).value = disc
            objSheet.Cells(i, 10).value = grossAmt
            i = i + 1
        Next



        'Dim k As Integer = 1
        'Dim col, row As Integer
        'For col = 0 To dtbDetail.Columns.Count - 1
        '    i = 5
        '    For row = 0 To dtbDetail.Rows.Count - 1
        '        objExcel.Cells(i, k).Value = dtbDetail.Rows(row).ItemArray(col)
        '        i += 1
        '    Next
        '    k += 1
        'Next
        objExcel.AlertBeforeOverwriting = False
        objExcel.SaveWorkspace()
        objExcel.Application.Quit()
        '   ds.Tables.AddRange(dtbDetail)
        '  dtbDetail.Fill(ds)




    End Sub
    ''' <summary>
    ''' Write Excel file as given file name with given data.
    ''' </summary>
    ''' <param name="a_sFilename">full file name for create excel file.</param>
    ''' <param name="a_sData">data in dataset to be fill in excel shhet.</param>
    ''' <param name="a_sFileTitle">Title of Excel file.</param>
    ''' <param name="a_sErrorMessage">output parameter contains error message if error occurrs.</param>
    ''' <returns>bool</returns>
    Public Function ExportToExcel(ByVal a_sFilename As String, ByVal a_sData As DataTable, ByVal a_sFileTitle As String, ByRef a_sErrorMessage As String) As Boolean
        a_sErrorMessage = String.Empty
        Dim bRetVal As Boolean = False
        Dim dsDataSet As DataTable = Nothing
        Dim i, j As Integer
        Try
            dsDataSet = a_sData

            Dim xlObject As Excel.Application = Nothing
            Dim xlWB As Excel.Workbook = Nothing
            Dim xlSh As Excel.Worksheet = Nothing
            Dim rg As Excel.Range = Nothing
            Try
                xlObject = New Excel.Application()
                xlObject.AlertBeforeOverwriting = False
                xlObject.DisplayAlerts = False

                ''This Adds a new woorkbook, you could open the workbook from file also
                xlWB = xlObject.Workbooks.Add(Type.Missing)
                xlWB.SaveAs(a_sFilename, 56, Missing.Value, Missing.Value, Missing.Value, Missing.Value, _
                Excel.XlSaveAsAccessMode.xlNoChange, Missing.Value, Missing.Value, Missing.Value, Missing.Value)

                xlSh = DirectCast(xlObject.ActiveWorkbook.ActiveSheet, Excel.Worksheet)

                'Dim sUpperRange As String = "A1"
                'Dim sLastCol As String = "AQ"
                'Dim sLowerRange As String = sLastCol + (dsDataSet.Rows.Count + 1).ToString()

                For j = 0 To dsDataSet.Columns.Count - 1
                    xlSh.Cells(1, j + 1) = _
                        dsDataSet.Columns(j).ToString()
                    xlSh.Cells(1, j + 1).Font.Bold = True
                Next

                For i = 1 To dsDataSet.Rows.Count
                    For j = 0 To dsDataSet.Columns.Count - 1
                        xlSh.Cells(i + 1, j + 1) = _
                            dsDataSet.Rows(i - 1)(j).ToString()
                    Next
                Next
                xlSh.Columns.AutoFit()
                'rg = xlSh.Range(sUpperRange, sLowerRange)
                'rg.Value2 = GetData(dsDataSet.Tables(0))

                'xlSh.Range("A1", sLastCol & "1").Font.Bold = True
                'xlSh.Range("A1", sLastCol & "1").HorizontalAlignment = XlHAlign.xlHAlignCenter
                'xlSh.Range(sUpperRange, sLowerRange).EntireColumn.AutoFit()

                If String.IsNullOrEmpty(a_sFileTitle) Then
                    xlObject.Caption = "untitled"
                Else
                    xlObject.Caption = a_sFileTitle
                End If

                xlWB.Save()
                bRetVal = True
            Catch ex As System.Runtime.InteropServices.COMException
                If ex.ErrorCode = -2147221164 Then
                    a_sErrorMessage = "Error in export: Please install Microsoft Office (Excel) to use the Export to Excel feature."
                ElseIf ex.ErrorCode = -2146827284 Then
                    a_sErrorMessage = "Error in export: Excel allows only 65,536 maximum rows in a sheet."
                Else
                    a_sErrorMessage = (("Error in export: " & ex.Message) + Environment.NewLine & " Error: ") + ex.ErrorCode
                End If
            Catch ex As Exception
                a_sErrorMessage = "Error in export: " & ex.Message
            Finally
                Try
                    If xlWB IsNot Nothing Then
                        xlWB.Close(Nothing, Nothing, Nothing)
                    End If
                    xlObject.Workbooks.Close()
                    xlObject.Quit()
                    If rg IsNot Nothing Then
                        Marshal.ReleaseComObject(rg)
                    End If
                    If xlSh IsNot Nothing Then
                        Marshal.ReleaseComObject(xlSh)
                    End If
                    If xlWB IsNot Nothing Then
                        Marshal.ReleaseComObject(xlWB)
                    End If
                    If xlObject IsNot Nothing Then
                        Marshal.ReleaseComObject(xlObject)
                    End If

                Catch
                End Try
                xlSh = Nothing
                xlWB = Nothing
                xlObject = Nothing
                ' force final cleanup!
                GC.Collect()
                GC.WaitForPendingFinalizers()
            End Try
        Catch ex As Exception
            a_sErrorMessage = "Error in export: " & ex.Message
        End Try

        Return bRetVal
    End Function
End Class