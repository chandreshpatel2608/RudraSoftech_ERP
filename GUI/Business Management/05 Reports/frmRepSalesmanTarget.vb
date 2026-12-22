#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSalesmanTarget
    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oSalesManData As New Business.SalesMan
    Dim oSalesManEnt As New Entities.Salesman

    Dim dtbCompany As New DataTable
    Dim dtbSalesMan As New DataTable

    Dim bolSalesManHelp As Boolean = False
    Dim bolCompanyHelp As Boolean = False

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbSalesMan = oSalesManData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)


            cmbMonth.SelectedIndex = Month(Date.Today) + 1

            Call ResetControl()

            picWaiting.Visible = False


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
            Me.pnlDetail.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlDetail.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
            .lblInstructions.Text = ""
           

            cmbMonth.SelectedIndex = Month(Date.Today)

            txtSalesman.Tag = 0
            txtSalesman.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

            txtSalesman.Focus()

        End With
    End Sub

#End Region


#Region " Exit Button Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region


#Region " View Button Click "

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click

        picWaiting.Visible = True
        lblInstructions.Text = "Please Wait Report Is Generated..."
        Me.Refresh()

        Dim dtb As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Dim dtbMonthDetail As New DataTable
        Dim strFirstDate As String
        Dim btyTotalDays As Byte
        Try

            strSQL = "Select * from dbo.getFullmonth(GetDate(), " & cmbMonth.SelectedIndex & " ) "
            dtbMonthDetail = OReportData.OpenRecordSet(strSQL)

            strFirstDate = dtbMonthDetail.Rows(0)("Date")

            btyTotalDays = dtbMonthDetail.Rows.Count

            strSQL = "SELECT    FinalSource.Date AS Date, " & _
                     "          ISNULL(FinalSource.Name,0) As SalesManName, " & _
                     "          ISNULL(FinalSource.DateSales,0) As DateSales, " & _
                     "          ISNULL(FinalSource.NetSales,0) As NetSales,  " & _
                     "          ISNULL(Round(FinalSource.ExpectedSales * Rank() OVER(ORDER BY FinalSource.Date Asc),0),0) As ExpectedSales, " & _
                     "          ISNULL(FinalSource.NetSales,0)  - ISNULL(Round(FinalSource.ExpectedSales * Rank() OVER(ORDER BY FinalSource.Date Asc),0),0) As NetDifference " & _
                     "FROM      ( " & _
                     "          SELECT	MonthView.Date,	 " & _
                     "                  mstSalesMan.Name, " & _
                     "                  Round(mstSalesman.MonthlyTarget / " & btyTotalDays & ",2) As ExpectedSales, " & _
                     "                  ISNULL((SELECT	SUM(NetAmount)  " & _
                     "                          From    tranSalesHeader " & _
                     "                          Where   tranSalesHeader.DocumentDate = MonthView.Date " & _
                     "                                  And tranSalesHeader.SalesManCode = " & txtSalesman.Tag & "),0) + " & _
                     "                  ISNULL((SELECT	SUM(NetAmount)  " & _
                     "                          From    tranSalesHeaderI " & _
                     "                          Where   1 = " & btyEntryType & " " & _
                     "                                  AND tranSalesHeaderI.DocumentDate = MonthView.Date " & _
                     "                                  And tranSalesHeaderI.SalesManCode = " & txtSalesman.Tag & "),0) as DateSales, " & _
                     "                  ISNULL((SELECT	SUM(NetAmount)  " & _
                     "                          From    tranSalesHeader " & _
                     "                          Where   tranSalesHeader.DocumentDate <= MonthView.Date " & _
                     "                                  And tranSalesHeader.DocumentDate >= '" & Format(CDate(strFirstDate), "yyyy-MM-dd") & "' " & _
                     "                                  And tranSalesHeader.SalesmanCode = " & txtSalesman.Tag & "),0) + " & _
                     "                  ISNULL((SELECT	SUM(NetAmount)  " & _
                     "                          From    tranSalesHeaderI " & _
                     "                          Where   1 = " & btyEntryType & " AND " & _
                     "                                  tranSalesHeaderI.DocumentDate <= MonthView.Date " & _
                     "                                  And tranSalesHeaderI.DocumentDate >= '" & Format(CDate(strFirstDate), "yyyy-MM-dd") & "' " & _
                     "                                  And tranSalesHeaderI.SalesmanCode = " & txtSalesman.Tag & "),0) as NetSales " & _
                     "          FROM	dbo.getFullmonth(GetDate(), " & cmbMonth.SelectedIndex & ")  As MonthView " & _
                     "          LEFT JOIN mstSalesMan On mstSalesman.Code = " & txtSalesman.Tag & " " & _
                     ") AS FinalSource"

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then

                If dtb.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_SALESMANWISE_TARGET.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SALESMANWISE_TARGET.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SALESMANWISE_TARGET.rdlc"
                    End If

                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SALESMANWISE_TARGET.rdlc"

                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", lblFormHeading.Text)
                    p(2) = New ReportParameter("ReportOptions", "Month : " & cmbMonth.Text)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_SALESMANWISE_TARGET", dtb))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False
                lblInstructions.Text = ""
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
    End Sub

    Private Sub txtCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCompany.KeyUp
        If e.KeyCode <> Keys.Tab Then
            If txtCompany.Text <> "" Then
                bolCompanyHelp = True
                bolSalesManHelp = False


                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                SearchControl.dtTable = dtbCompany
                SearchControl.HelpField = "CompanyName"
                SearchControl.LoadDataTableData = True

                SearchControl.SearchGridNew.Columns(0).Visible = False
                SearchControl.txtSearch.Text = txtCompany.Text
                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "Sales Man Help"

            End If
        End If
    End Sub
    Private Sub txtSalesman_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSalesman.KeyUp

        If e.KeyCode <> Keys.Tab Then
            If txtSalesman.Text <> "" Then
                bolCompanyHelp = False
                bolSalesManHelp = True


                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                SearchControl.dtTable = dtbSalesMan
                SearchControl.HelpField = "SalesManName"
                SearchControl.LoadDataTableData = True

                SearchControl.SearchGridNew.Columns(0).Visible = False
                SearchControl.txtSearch.Text = txtSalesman.Text
                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "Sales Man Help"

            End If
        End If
    End Sub


#End Region

#Region " Search Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolCompanyHelp Then
            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)
            bolCompanyHelp = False
            txtSalesman.Focus()
        ElseIf bolSalesManHelp Then
            txtSalesman.Text = r(1)
            txtSalesman.Tag = r(0)
            bolSalesManHelp = False
            cmbMonth.Focus()
        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region

End Class