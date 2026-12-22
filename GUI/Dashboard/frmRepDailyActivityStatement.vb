
#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepDailyActivityStatement

    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()

            Call ResetControl()

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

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

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName
            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .chkGroupByVoucher.Checked = False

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

        Dim dtbCashLedger As New DataTable
        Dim dblCashOpeningBalance As Double
        Dim dblCashClosingBalance As Double

        Try

            strSQL = "SELECT ISNULL((SELECT SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount*-1 END)) " & _
                     "               FROM   stmLedger " & _
                     "               WHERE  stmLedger.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "                      stmLedger.AccountCode = mstCash.Code AND " & _
                     "                      stmLedger.CompanyCode = " & txtCompany.Tag & " AND " & _
                     "                      stmLedger.DocumentDate < '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' " & _
                     "              ),0) As OpeningBalance, " & _
                     "              ISNULL((SELECT SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount*-1 END)) " & _
                     "              FROM   stmLedger " & _
                     "              WHERE  stmLedger.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "                     stmLedger.AccountCode = mstCash.Code AND " & _
                     "                     stmLedger.CompanyCode = " & txtCompany.Tag & " AND " & _
                     "                     stmLedger.DocumentDate <= '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' " & _
                     "              ),0) As ClosingBalance " & _
                     "FROM   mstCash "

            dtbCashLedger = OReportData.OpenRecordSet(strSQL)

            dblCashOpeningBalance = dtbCashLedger.Rows(0)("OpeningBalance")
            dblCashClosingBalance = dtbCashLedger.Rows(0)("ClosingBalance")

            strSQL = "SELECT	stmLedger.DocumentDate, " & _
                     "          stmLedger.DocumentNo, " & _
                     "          stmLedger.CompanyCode As CompanyCode, " & _
                     "          ISNULL(mstCompany.Name,'') as CompanyName, " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherType, " & _
                     "          stmLedger.AccountCode As AccountCode, " & _
                     "          ISNULL(mstAccount.Name,'') As AccountName, " & _
                     "          (Case when stmLedger.NTType = 0 Then stmLedger.Amount Else 0 End) As DebitAmount, " & _
                     "          (Case when stmLedger.NTType = 1 Then stmLedger.Amount Else 0 End) As CreditAmount " & _
                     "FROM      stmLedger " & _
                     "          LEFT JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                     "          LEFT JOIN stmVoucherType ON stmLedger.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = stmLedger.CompanyCode " & _
                     "          LEFT JOIN mstCompany ON stmLedger.CompanyCode = mstCompany.Code " & _
                     "WHERE     stmLedger.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          (mstAccount.IsInternalAccount = 0 Or mstAccount.MasterTypeCode In (4,5)) AND " & _
                     "          stmLedger.Amount <> 0 AND " & _
                     "          stmLedger.DocumentDate = '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' "

            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND stmLedger.CompanyCode = " & txtCompany.Tag
            End If

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then

                strSQL = strSQL & " UNION ALL " & _
                                   "SELECT	stmLedgerDuplicate.DocumentDate, " & _
                                   "          stmLedgerDuplicate.DocumentNo, " & _
                                   "          stmLedgerDuplicate.CompanyCode As CompanyCode, " & _
                                   "          ISNULL(mstCompany.Name,'') as CompanyName, " & _
                                   "          ISNULL(stmVoucherType.Name,'') As VoucherType, " & _
                                   "          stmLedgerDuplicate.AccountCode As AccountCode, " & _
                                   "          ISNULL(mstAccount.Name,'') As AccountName, " & _
                                   "          (Case when stmLedgerDuplicate.NTType = 0 Then stmLedgerDuplicate.Amount Else 0 End) As DebitAmount, " & _
                                   "          (Case when stmLedgerDuplicate.NTType = 1 Then stmLedgerDuplicate.Amount Else 0 End) As CreditAmount " & _
                                   "FROM      stmLedgerDuplicate " & _
                                   "          LEFT JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                                   "          LEFT JOIN stmVoucherType ON stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = stmLedgerDuplicate.CompanyCode " & _
                                   "          LEFT JOIN mstCompany ON stmLedgerDuplicate.CompanyCode = mstCompany.Code " & _
                                   "WHERE     stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                                   "          (mstAccount.IsInternalAccount = 0 Or mstAccount.MasterTypeCode In (4,5)) AND " & _
                                   "          stmLedgerDuplicate.Amount <> 0 AND " & _
                                   "          stmLedgerDuplicate.DocumentDate = '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' "

                If txtCompany.Tag <> 0 Then
                    strSQL = strSQL & " AND stmLedgerDuplicate.CompanyCode = " & txtCompany.Tag
                End If

            End If

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then

                If dtb.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_DAILY_ACTIVITY_STATEMENT.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_DAILY_ACTIVITY_STATEMENT.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_DAILY_ACTIVITY_STATEMENT.rdlc"
                    End If

                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_DAILY_ACTIVITY_STATEMENT.rdlc"

                    Dim p As ReportParameter() = New ReportParameter(5) {}
                    Dim btyGruping As Byte
                    btyGruping = IIf(chkGroupByVoucher.Checked, "1", "0")

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy"))
                    p(3) = New ReportParameter("VoucherGrouping", btyGruping)
                    p(4) = New ReportParameter("CashOpeningBalance", dblCashOpeningBalance)
                    p(5) = New ReportParameter("CashClosingBalance", dblCashClosingBalance)

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_DAILYACTIVITY_STATEMENT", dtb))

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

        dtpFromDate.Focus()

        pnlHelpGrid.Visible = False

    End Sub
#End Region

End Class