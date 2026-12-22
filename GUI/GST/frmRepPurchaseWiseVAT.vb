#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Collections.Generic
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

#End Region

Public Class frmRepPurchaseWiseVAT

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
                strSQL = "select	0 As SequenceNo, " & _
                    "          '' As DocumentNoPrefix, " & _
                    "          '' As DocumentNo , " & _
                    "          '' As DocumentNoSufix,  " & _
                    "          ISNULL(mstCompany.STNo,'') As CompanySTNO,  " & _
                    "          tranPurchaseHeader.DocumentDate, " & _
                    "          tranPurchaseHeader.DocumentDate As ChallanDate, " & _
                    "          tranPurchaseHeader.BillNo As ChallanNo, " & _
                    "          ISNULL(mstSupplier.Name,'') As SupplierName,  " & _
                    "          '' As SupplierAddress1,  " & _
                    "          '' As SupplierAddress2,  " & _
                    "          ISNULL(mstSupplier.STNo,'') As TinNo,  " & _
                    "          ISNULL(mstCity.Name,'') As CityName,  " & _
                    "          SUM(tranpurchaseDetail.TotalAmount) As GrossAmount, " & _
                    "          tranpurchaseDetail.VatPercentage As DiscountAmount, " & _
                    "          SUM(tranpurchaseDetail.VatAmount) As VATAmount, " & _
                    "          SUM(tranpurchaseDetail.AddVatAmount) as AdditionalVATAmount, " & _
                   "          SUM(tranpurchaseDetail.CSTAmount) as IGSTAmount, " & _
                    "          tranPurchaseHeader.EducationCessAmount as CessAmount, " & _
                    "          tranPurchaseHeader.HigherEducationCessAmount as SPCessAmount, " & _
                    "          SUM(tranPurchaseHeader.NetAmount) as NetAmount " & _
                    "FROM      tranpurchaseDetail  LEFT JOIN tranPurchaseHeader On tranpurchaseDetail.HeaderCode = tranPurchaseHeader.Code " & _
                    "          LEFT JOIN mstSupplier ON tranPurchaseHeader.SupplierCode = mstSupplier.Code  " & _
                    "          LEFT JOIN mstCity ON mstSupplier.CityCode = mstCity.Code " & _
                    "          LEFT JOIN mstCompany ON tranPurchaseHeader.CompanyCode = mstCompany.Code " & _
                    "WHERE     tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & " AND " & _
                    "          tranPurchaseHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' " & _
                    "GROUP BY " & _
                    "          tranPurchaseHeader.DocumentDate, " & _
                    "          tranPurchaseHeader.BillNo,tranpurchaseDetail.VatPercentage,tranPurchaseHeader.EducationCessAmount,tranPurchaseHeader.HigherEducationCessAmount,    " & _
                    "          mstSupplier.Name, mstSupplier.STNo, mstCompany.STNo,  mstCity.Name "
            Else
                strSQL = "select	0 As SequenceNo, " & _
                    "          '' As DocumentNoPrefix, " & _
                    "          '' As DocumentNo , " & _
                    "          '' As DocumentNoSufix,  " & _
                    "          ISNULL(mstCompany.STNo,'') As CompanySTNO,  " & _
                    "          tranPurchaseHeader.DocumentDate, " & _
                    "          tranPurchaseHeader.DocumentDate As ChallanDate, " & _
                    "          tranPurchaseHeader.BillNo As ChallanNo, " & _
                    "          ISNULL(mstSupplier.Name,'') As SupplierName,  " & _
                    "          '' As SupplierAddress1,  " & _
                    "          '' As SupplierAddress2,  " & _
                    "          ISNULL(mstSupplier.STNo,'') As TinNo,  " & _
                    "          ISNULL(mstCity.Name,'') As CityName,  " & _
                    "          (SUM(tranPurchaseHeader.GrossAmount)) As GrossAmount, " & _
                    "          SUM(tranPurchaseHeader.Discount) As DiscountAmount, " & _
                    "          SUM(tranPurchaseHeader.VATAmount) As VATAmount, " & _
                    "          SUM(tranPurchaseHeader.AdditionalVATAmount) as AdditionalVATAmount, " & _
                   "          SUM(tranPurchaseHeader.CSTAmount) as IGSTAmount, " & _
                    "          SUM(tranPurchaseHeader.NetAmount) as NetAmount " & _
                    "FROM      tranPurchaseHeader " & _
                    "          LEFT JOIN mstSupplier ON tranPurchaseHeader.SupplierCode = mstSupplier.Code  " & _
                    "          LEFT JOIN mstCity ON mstSupplier.CityCode = mstCity.Code " & _
                    "          LEFT JOIN mstCompany ON tranPurchaseHeader.CompanyCode = mstCompany.Code " & _
                    "WHERE     tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & " AND " & _
                    "          tranPurchaseHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and tranPurchaseHeader.CompanyCode =" & ObjInfoCtl.CompanyCode & " " & _
                    "GROUP BY  mstCompany.STNo, " & _
                    "          tranPurchaseHeader.DocumentDate, " & _
                    "          tranPurchaseHeader.BillNo, " & _
                    "          mstSupplier.Name, mstSupplier.STNo, mstCity.Name " & _
                    "UNION ALL " & _
                    "SELECT	TOP 100 PERCENT 1 As SequenceNo, " & _
                    "          tranPurchaseReturnHeader.DocumentNoPrefix, " & _
                    "          tranPurchaseReturnHeader.DocumentNo , " & _
                    "          tranPurchaseReturnHeader.DocumentNoSufix,  " & _
                    "          ISNULL(mstCompany.STNo,'') As CompanySTNO,  " & _
                    "          tranPurchaseReturnHeader.DocumentDate, " & _
                    "          tranPurchaseReturnHeader.DocumentDate As ChallanDate, " & _
                    "          '' As ChallanNo, " & _
                    "          ISNULL(mstSupplier.Name,'') As SupplierName,  " & _
                    "          ISNULL(mstSupplier.Address1,'') As SupplierAddress1,  " & _
                    "          ISNULL(mstSupplier.Address2,'') As SupplierAddress2,  " & _
                    "          ISNULL(mstSupplier.STNo,'') As TinNo,  " & _
                    "          ISNULL(mstCity.Name,'') As CityName,  " & _
                    "          (tranPurchaseReturnHeader.GrossAmount) as GrossAmount , " & _
                    "          tranPurchaseReturnHeader.DiscountAmount As DiscountAmount, " & _
                    "          tranPurchaseReturnHeader.TotalVATAmount As VATAmount, " & _
                    "          tranPurchaseReturnHeader.TotalAddVATAmount AS AdditionalVATAmount, " & _
                    "          tranPurchaseReturnHeader.TotalCSTAmount as IGSTAmount, " & _
                    "          tranPurchaseReturnHeader.NetAmount " & _
                    "FROM      tranPurchaseReturnHeader " & _
                    "          LEFT JOIN mstSupplier ON tranPurchaseReturnHeader.SupplierCode = mstSupplier.Code  " & _
                    "          LEFT JOIN mstCity ON mstSupplier.CityCode = mstCity.Code " & _
                    "          LEFT JOIN mstCompany ON tranPurchaseReturnHeader.CompanyCode = mstCompany.Code " & _
                    "WHERE     tranPurchaseReturnHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_RETURN & "  AND " & _
                    "          tranPurchaseReturnHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' and tranPurchaseReturnHeader.CompanyCode =" & ObjInfoCtl.CompanyCode & " " & _
                    "ORDER BY tranPurchaseHeader.DocumentDate"
            End If



            dtbDetail = OReportData.OpenRecordSet(strSQL)

            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_PURCHASEWISE_VAT.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_PURCHASEWISE_VAT.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_PURCHASEWISE_VAT.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_BUSINESS_PURCHASEWISE_VAT", dtbDetail))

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

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String
        Dim json As String = "{'gstin':"
        Dim i As Integer
        Try
            If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
                strSQL = "SELECT ISNULL(mstCompany.STNo,'') As gstin,ISNULL(mstSupplier.STNo,'') As ctin,tranPurchaseHeader.BillNo AS inum, " & _
                       " tranPurchaseHeader.DocumentDate AS idt,SUM(tranPurchaseHeader.GrossAmount) As val,isnull(mststate.statecode,24) As pos, SUM(tranPurchaseHeader.GrossAmount) As txval,(tranPurchaseHeader.VATPercentage *2) as rt,SUM(tranPurchaseHeader.VATAmount) As samt,SUM(tranPurchaseHeader.AdditionalVATAmount) as camt,SUM(tranPurchaseHeader.CSTAmount) as iamt,0 AS csamt FROM     " & _
                       "  tranPurchaseHeader LEFT JOIN mstSupplier ON tranPurchaseHeader.SupplierCode = mstSupplier.Code   " & _
                       " LEFT JOIN mstCompany ON tranPurchaseHeader.CompanyCode = mstCompany.Code left join mstcity on mstSupplier.CityCode  = mstcity.code left join mststate on mstcity.Statecode =mststate.code " & _
                    "WHERE     tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & " AND " & _
                    "          tranPurchaseHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' " & _
                    "GROUP BY  mstCompany.STNo, tranPurchaseHeader.DocumentDate,tranPurchaseHeader.BillNo,mstSupplier.STNo,mstSupplier.CityCode,mststate.statecode,tranPurchaseHeader.VATPercentage "


            Else
                strSQL = "SELECT ISNULL(mstCompany.STNo,'') As gstin,ISNULL(mstSupplier.STNo,'') As ctin,tranPurchaseHeader.BillNo AS inum, " & _
                       " tranPurchaseHeader.DocumentDate AS idt,SUM(tranPurchaseHeader.GrossAmount) As val,isnull(mststate.statecode,24) As pos, SUM(tranPurchaseHeader.GrossAmount) As txval,(tranPurchaseHeader.VATPercentage *2) as rt,SUM(tranPurchaseHeader.VATAmount) As samt,SUM(tranPurchaseHeader.AdditionalVATAmount) as camt,SUM(tranPurchaseHeader.CSTAmount) as iamt,0 AS csamt FROM     " & _
                       "  tranPurchaseHeader LEFT JOIN mstSupplier ON tranPurchaseHeader.SupplierCode = mstSupplier.Code   " & _
                       " LEFT JOIN mstCompany ON tranPurchaseHeader.CompanyCode = mstCompany.Code left join mstcity on mstSupplier.CityCode  = mstcity.code left join mststate on mstcity.Statecode =mststate.code " & _
                    "WHERE     tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & " AND " & _
                    "          tranPurchaseHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' " & _
                    "GROUP BY  mstCompany.STNo, tranPurchaseHeader.DocumentDate,tranPurchaseHeader.BillNo,mstSupplier.STNo,mstSupplier.CityCode,mststate.statecode,tranPurchaseHeader.VATPercentage "


            End If
           
            dtbDetail = OReportData.OpenRecordSet(strSQL)

            If dtbDetail IsNot Nothing Then 
                If dtbDetail.Rows.Count > 0 Then
                    json = json & "'" & dtbDetail.Rows(0)("gstin").ToString() & "'" & ",'fp':" & "'" & Format(dtpFromDate.Value, "MMyyyy") & "'" & ",'version':'GST2.0','hash':'hash','b2b':["
                    For i = 0 To dtbDetail.Rows.Count - 1
                        json = json & "{'ctin':" & "'" & dtbDetail.Rows(i)("ctin").ToString() & "'" & ",'inv':[{'inum':" & "'" & dtbDetail.Rows(i)("inum").ToString() & "'" & ",'idt':" & "'" & Format(dtbDetail.Rows(i)("idt"), "dd-MM-yyyy") & "'" & ",'val':" & dtbDetail.Rows(i)("val").ToString()
                        json = json & ",'pos':" & "'" & dtbDetail.Rows(i)("pos").ToString() & "'" & ",'rchrg':'N','inv_typ':'R','items':{'num':1,'itm_det':{'txval' :" & "'" & dtbDetail.Rows(i)("val") & "'" & ",'rt':" & "'" & dtbDetail.Rows(i)("rt") & "'"
                        If dtbDetail.Rows(i)("camt").ToString() = "0" Then
                            json = json & ",'iamt':" & "'" & dtbDetail.Rows(i)("iamt").ToString() & "'" & ",'csamt':0},'itc':{'elg':'ip','tx_i':" & "'" & dtbDetail.Rows(i)("iamt").ToString() & "'" & ",'tx_cs':0 }}"
                        Else
                            json = json & ",'camt':" & "'" & dtbDetail.Rows(i)("camt").ToString() & "'" & ",'samt' :" & "'" & dtbDetail.Rows(i)("samt") & "'" & ",'csamt':0},'itc':{'elg':'ip','tx_c':" & "'" & dtbDetail.Rows(i)("camt").ToString() & "'" & ",'tx_s' :" & "'" & dtbDetail.Rows(i)("samt") & "'" & ",'tx_cs':0 }}"
                        End If 
                        json = json & "}]} ,"
                    Next
                    json = json.Substring(0, json.Length - 1)
                    json = json & "]}"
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
End Class
 