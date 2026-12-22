#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports Newtonsoft.Json.Linq

#End Region

Public Class frmHSN

    Inherits frmParent
    Private Selectedid As Integer
#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        If Selectedid = 0 Then
            Call DetailReport()
        Else
            Call DetailPurchaseReport()
        End If
        Call ResetControl()
    End Sub

#End Region

#Region " Detail Report "
    Private Sub DetailPurchaseReport()

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try

            strSQL = "Select i.ShortName as HSN,i.Name as ItemName,sum(sd.Quantity) as Quantity,sum(sd.PurchaseRate) as Rate,sum(sd.TotalAmount) as Amount,case when sum(sd.VatAmount)=0 then sum(s.VatAmount) else sum(sd.VatAmount) end AS SGST,  " & _
                    " case when sum(sd.VatAmount)=0 then sum(s.AdditionalVatAmount) else sum(sd.AddVatAmount) end AS CGST, " & _
                    " case when sum(sd.VatAmount)=0 then sum(s.CSTAmount) else sum(sd.CSTAmount) end as IGST  " & _
                    " from tranpurchaseheader s inner join tranpurchasedetail sd on sd.headercode=s.code  " & _
                    " inner join mstitem i on i.code=sd.itemcode left JOIN mstCompany ON s.CompanyCode = mstCompany.Code  " & _
                    "WHERE     s.CompanyCode = " & txtCompany.Tag & " " & _
                      "          AND s.YearCode = " & ObjInfoCtl.YearCode & " " & _
                      "          AND s.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "'" & _
                    " GROUP by i.ShortName,i.Name  "



            dtbDetail = OReportData.OpenRecordSet(strSQL)
            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_HSNPurchase.rdlc"
                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Purchase Bill Wise GST")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_HSNPurchase", dtbDetail))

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
    Private Sub DetailReport()

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try

            strSQL = "Select i.ShortName as HSN,sd.itemName as ItemName,sum(sd.Quantity) as Quantity,sum(sd.Rate) as Rate,sum(sd.Amount) as Amount,case when sum(sd.VatAmount)=0 then sum(s.VatAmount) else sum(sd.VatAmount) end AS SGST, " & _
                " case when sum(sd.VatAmount)=0 then sum(s.AdditionalVat) else sum(sd.AddVatAmount) end AS CGST," & _
                " case when sum(sd.VatAmount)=0 then sum(s.CSTAmount) else sum(sd.CSTAmount) end as IGST " & _
                " from transalesheader s inner join transalesdetail sd on sd.headercode=s.code " & _
                " inner join mstitem i on i.code=sd.itemcode left JOIN mstCompany ON s.CompanyCode = mstCompany.Code " & _
                    "WHERE     s.CompanyCode = " & txtCompany.Tag & " " & _
                      "          AND s.YearCode = " & ObjInfoCtl.YearCode & " " & _
                      "          AND s.DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "'" & _
            " GROUP by i.ShortName,sd.itemName "



            dtbDetail = OReportData.OpenRecordSet(strSQL)
            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local


                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_HSNSales.rdlc"

                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Sales Bill Wise GST")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_HSNSales", dtbDetail))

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


    Public Sub New(Optional ByVal id As Integer = 0)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        Selectedid = id
        ' Add any initialization after the InitializeComponent() call.

    End Sub
End Class