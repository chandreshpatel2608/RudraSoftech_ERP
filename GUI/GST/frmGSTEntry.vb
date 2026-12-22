#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports Newtonsoft.Json.Linq

#End Region

Public Class frmGSTEntry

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
            strSQL = "Select	tranExpenceEntry.DocumentDate, " & _
                     "           tranExpenceEntry.DocumentNo As DocumentNo,   tranExpenceEntry.DocumentNoSufix as TAX, tranExpenceEntry.DocumentNoPrefix AS Per, " & _
                     "          ISNULL(mstAccount.Name,'') As AccountName, " & _
                     "          mstAccount.Address1 As Address1,  mstAccount.Address2 ,  " & _
                     "          ISNULL(mstCity.Name,'') As CityName, " & _
                     "          ISNULL(mstCity.PinCode,'') As PinCode, " & _
                     "          tranExpenceEntry.Amount, " & _
                     "          tranExpenceEntry.Notes, " & _
                     "          ISNULL(mstCompany.Name,'') As CompanyName " & _
                     "FROM      tranExpenceEntry " & _
                     "          LEFT JOIN mstAccount ON tranExpenceEntry.AccountCode = mstAccount.Code " & _
                     "          LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstCompany ON tranExpenceEntry.CompanyCode = mstCompany.Code " & _
                    "WHERE     tranExpenceEntry.CompanyCode = " & txtCompany.Tag & " " & _
                      "          AND tranExpenceEntry.YearCode = " & ObjInfoCtl.YearCode & " " & _
                      "          AND tranExpenceEntry.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "'"




            dtbDetail = OReportData.OpenRecordSet(strSQL)
            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_Entry_GST.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_Entry_GST.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_Entry_GST.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Sales Bill Wise GST")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_Expense", dtbDetail))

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

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        JSONReport()
    End Sub
    Private Sub JSONReport()
        Dim dtb As New DataTable
        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String
        Dim str As String
        Dim j As Integer
        Dim json As String = "{'gstin':"
        Dim i As Integer
        Try
            strSQL = "SELECT distinct ISNULL(mstCompany.STNo,'') As gstin,ISNULL(mstCustomer.GSTNo,'') As ctin,customercode FROM tranSalesHeader " & _
                      " LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code   " & _
                     " LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                     " WHERE    tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                   "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                   "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                   "          AND tranSalesHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' "



            dtbDetail = OReportData.OpenRecordSet(strSQL)

            If dtbDetail IsNot Nothing Then
                If dtbDetail.Rows.Count > 0 Then
                    json = json & "'" & dtbDetail.Rows(0)("gstin").ToString() & "'" & ",'fp':" & "'" & Format(dtpFromDate.Value, "MMyyyy") & "'" & ",'gt':0,'cur_gt':0,'version':'GST2.2','hash':'hash','b2b':["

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