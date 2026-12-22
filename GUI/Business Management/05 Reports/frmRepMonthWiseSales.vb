#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepMonthWiseSales
    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim dtbCompany As New DataTable

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()

            cmbMonth.SelectedIndex = 0

            Call ResetControl()

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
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

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            cmbMonth.SelectedIndex = Month(Date.Today)

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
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

            strSQL = "SELECT FinalSource.Code, FinalSource.MonthCode, FinalSource.MonthName, SUM(FinalSource.NetSales) As NetSales FROM ( "

            strSQL = strSQL & "SELECT    MonthView.Code, " & _
                              "          MonthView.MonthCode, " & _
                              "          MonthView.MonthName," & _
                              "          ((ISNULL(SUM(tranSalesHeader.GrossAmount),0) - sum(tranSalesHeader.DiscountAmount))+ ISNULL(SUM(tranSalesHeader.VatAmount),0)+ISNULL(SUM(tranSalesHeader.AdditionalVAT),0)+ISNULL(SUM(tranSalesHeader.CSTAmount),0)) As NetSales " & _
                              "FROM      Monthview " & _
                              "          LEFT JOIN tranSalesHeader ON MonthView.MonthCode = Month(tranSalesHeader.DocumentDate) AND tranSalesHeader.DocumentDate Between '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' AND '" & Format(ObjInfoCtl.datYearEndDate, "yyyy-MM-dd") & "' " & _
                              "WHERE     tranSalesHeader.CompanyCode = " & txtCompany.Tag




            If cmbMonth.SelectedIndex > 0 Then
                strSQL = strSQL & " AND Month(tranSalesHeader.DocumentDate) =  " & cmbMonth.SelectedIndex & " "
            End If

            strSQL = strSQL & "Group By  MonthView.Code, " & _
                              "          MonthView.MonthCode, " & _
                              "          MonthView.MonthName "
            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSQL = strSQL & " UNION ALL " & _
                                  " SELECT   MonthView.Code, " & _
                                  "          MonthView.MonthCode, " & _
                                  "          MonthView.MonthName," & _
                                  "          ISNULL(SUM(tranSalesHeaderI.NetAmount),0) As NetSales " & _
                                  "FROM      Monthview " & _
                                  "          LEFT JOIN tranSalesHeaderI ON MonthView.MonthCode = Month(tranSalesHeaderI.DocumentDate) AND tranSalesHeaderI.DocumentDate Between '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' AND '" & Format(ObjInfoCtl.datYearEndDate, "yyyy-MM-dd") & "' " & _
                                  "WHERE     tranSalesHeaderI.CompanyCode = " & txtCompany.Tag

                If cmbMonth.SelectedIndex > 0 Then
                    strSQL = strSQL & " AND Month(tranSalesHeaderI.DocumentDate) =  " & cmbMonth.SelectedIndex & " "
                End If

                strSQL = strSQL & "Group By  MonthView.Code, " & _
                                  "          MonthView.MonthCode, " & _
                                  "          MonthView.MonthName "
            End If

            strSQL = strSQL & " ) As  FinalSource Group By FinalSource.Code, FinalSource.MonthCode, FinalSource.MonthName ORDER BY FinalSource.Code"

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then

                If dtb.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_MONTHWISE_SALES.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MONTHWISE_SALES.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_MONTHWISE_SALES.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "Month : " & cmbMonth.Text)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_MONTHWISE_SALES", dtb))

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

#Region " Help Button Click "
    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        btnCompanyHelp.Focus()
    End Sub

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

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtCompany.Text = r(1)
        txtCompany.Tag = r(0)

        cmbMonth.Focus()

        pnlHelpGrid.Visible = False

    End Sub
#End Region

    Private Sub picWaiting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picWaiting.Click

    End Sub
End Class