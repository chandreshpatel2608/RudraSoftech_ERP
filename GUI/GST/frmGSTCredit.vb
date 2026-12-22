#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Collections.Generic
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

#End Region

Public Class frmGSTCredit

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

            strSQL = " SELECT   transalesReturnHeader.Code, " & _
                "          transalesReturnHeader.VoucherTypeCode As VoucherTypeCode, " & _
                "          transalesReturnHeader.DocumentDate As DocumentDate, " & _
                "            transalesReturnHeader.DocumentNoPrefix As InvoNo,tranSalesHEADER.DocumentDate as InvDate, transalesReturnHeader.DocumentNo As DocumentNo,  " & _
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
                "  left join tranSalesHEADER on tranSalesHEADER.documentno=transalesReturnHeader.DocumentNoPrefix and tranSalesHEADER.CompanyCode = " & txtCompany.Tag & "  " & _
                "          WHERE     transalesReturnHeader.CompanyCode = " & txtCompany.Tag & " " & _
                "          AND transalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                "          AND transalesReturnHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & ") " & _
                "          AND transalesReturnHeader.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' AND mstCustomer.GSTNO <> '' " & _
                 " GROUP BY    transalesReturnHeader.Code, " & _
                                  "             transalesReturnHeader.VoucherTypeCode, " & _
                                  "             transalesReturnHeader.DocumentDate, " & _
                                  "             mstCustomer.Name,mstCustomer.GSTNo,mstCity.Name, " & _
                                  "             transalesReturnHeader.DocumentNoPrefix, " & _
                                  "             transalesReturnHeader.DocumentNoSufix, " & _
                                  "             transalesReturnHeader.DocumentNo, transalesReturnHeader.GrossAmount, " & _
                                  "             transalesReturnHeader.NetAmount ,transalesReturnHeader.TotalVatAmount,transalesReturnHeader.TOTALAddVATAmount,transalesReturnHeader.DiscountAmount,states.StateCode,states.Name ,tranSalesHEADER.DocumentDate"


            dtbDetail = OReportData.OpenRecordSet(strSQL)

            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SALESRETURN_GST.rdlc"


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", "GST SALES RETURN REPORT")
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
            .dtpFromDate.Value = DateTime.Now.AddMonths(-1)
            .dtpToDate.Value = DateTime.Now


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
