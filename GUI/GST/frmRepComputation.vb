#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Collections.Generic
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

#End Region

Public Class frmRepComputation

    Inherits frmParent
    Dim MyDClass As New MyDataClass
    Dim P_K As New ArrayList(5)
    Dim P_V As New ArrayList(5)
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

        Dim dtbSales As New DataTable
        Dim dtbsalesreturn As New DataTable
        Dim dtbpur As New DataTable
        Dim dtbpurreturn As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Try
            P_K.Clear()
            P_V.Clear()
            P_K.Add("@CompanyCode")
            P_V.Add(ObjInfoCtl.CompanyCode)
            P_K.Add("@YearCode")
            P_V.Add(ObjInfoCtl.YearCode)
            P_K.Add("@MonthCode")
            P_V.Add(cmbMonth.SelectedIndex + 1)
            dtbSales = MyDClass.Get_Result("Proc_Sales_Get_GSTData", P_K, P_V)

            P_K.Clear()
            P_V.Clear()
            P_K.Add("@CompanyCode")
            P_V.Add(ObjInfoCtl.CompanyCode)
            P_K.Add("@YearCode")
            P_V.Add(ObjInfoCtl.YearCode)
            P_K.Add("@MonthCode")
            P_V.Add(cmbMonth.SelectedIndex + 1)
            dtbsalesreturn = MyDClass.Get_Result("Proc_SalesReturn_Get_GSTData", P_K, P_V)
            P_K.Clear()
            P_V.Clear()
            P_K.Add("@CompanyCode")
            P_V.Add(ObjInfoCtl.CompanyCode)
            P_K.Add("@YearCode")
            P_V.Add(ObjInfoCtl.YearCode)
            P_K.Add("@MonthCode")
            P_V.Add(cmbMonth.SelectedIndex + 1)
            dtbpur = MyDClass.Get_Result("Proc_Purchase_Get_GSTData", P_K, P_V)

            P_K.Clear()
            P_V.Clear()
            P_K.Add("@CompanyCode")
            P_V.Add(ObjInfoCtl.CompanyCode)
            P_K.Add("@YearCode")
            P_V.Add(ObjInfoCtl.YearCode)
            P_K.Add("@MonthCode")
            P_V.Add(cmbMonth.SelectedIndex + 1)
            dtbpurreturn = MyDClass.Get_Result("Proc_PurchaseReturn_Get_GSTData", P_K, P_V)
            strSql = " SELECT sum(tranPurchaseHeader.GrossAmount) as GrossAmount,  sum(tranPurchaseHeader.VatAmount) as SGST,  sum(tranPurchaseHeader.AdditionalVatAmount) as CGST,  sum(tranPurchaseHeader.CSTAmount) AS IGST,  sum( tranPurchaseHeader.NetAmount) AS NetAmount " & _
                       " FROM tranPurchaseHeader  WHERE " & _
                    "          tranPurchaseHeader.YearCode = " & ObjInfoCtl.YearCode & "  AND " & _
                    "          tranPurchaseHeader.CompanyCode = " & txtCompany.Tag & "  AND " & _
                    "          DATENAME(MONTH,tranPurchaseHeader.DocumentDate)= '" & cmbMonth.Text & "'"
            Dim dtbDetail As New DataTable
            Dim dt As New DataTable
            dtbDetail = OReportData.OpenRecordSet(strSql)

            strSql = " SELECT sum(GrossAmount) as GrossAmount,sum(vatamount) as s,sum(additionalvat) as c,sum(cstamount) as i,sum(NetAmount) as net FROM transalesheader WHERE" & _
                   "          transalesheader.YearCode = " & ObjInfoCtl.YearCode & "  AND " & _
                   "          transalesheader.CompanyCode = " & txtCompany.Tag & "  AND " & _
                   "          DATENAME(MONTH,transalesheader.DocumentDate) = '" & cmbMonth.Text & "'"
            dt = OReportData.OpenRecordSet(strSql)
            If dtbSales IsNot Nothing Then

                If dtbSales.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_GST_MONTHLY_COMPUTATION.rdlc"


                    Dim p As ReportParameter() = New ReportParameter(12) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", "Monthly Computation Reports")
                    p(2) = New ReportParameter("ReportOptions", "Month : " & cmbMonth.Text & "")
                    p(3) = New ReportParameter("dblInwardTaxableAmount", dtbDetail.Rows(0)(0).ToString())
                    p(4) = New ReportParameter("dblInwardSGSTAmount", dtbDetail.Rows(0)(1).ToString())
                    p(5) = New ReportParameter("dblInwardIGSTAmount", dtbDetail.Rows(0)(3).ToString())
                    p(6) = New ReportParameter("dblInwardCGSTAmount", dtbDetail.Rows(0)(2).ToString())
                    p(7) = New ReportParameter("dblInwardNetAmount", dtbDetail.Rows(0)(4).ToString())
                    p(8) = New ReportParameter("dblOutWardTaxableAmount", dt.Rows(0)(0).ToString())
                    p(9) = New ReportParameter("dblOutWardSGSTAmount", dt.Rows(0)(1).ToString())
                    p(10) = New ReportParameter("dblOutWardCGSTAmount", dt.Rows(0)(2).ToString())
                    p(11) = New ReportParameter("dblOutWardIGSTAmount", dt.Rows(0)(3).ToString())
                    p(12) = New ReportParameter("dblOutwardNetAmount", dt.Rows(0)(4).ToString())


                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesReturn_Get_GSTData", dtbsalesreturn))
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_Sales_Get_GSTData", dtbSales))
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_Purchase_Get_GSTData", dtbpur))
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_PurchaseReturn_Get_GSTData", dtbpurreturn))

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
            Me.cmbMonth.SelectedIndex = DateTime.Now.Month.ToString() - 1
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me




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




        pnlHelpGrid.Visible = False

    End Sub
#End Region

End Class
