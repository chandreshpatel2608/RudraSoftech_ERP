#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmPartyLedgerSummary

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim strAccountCode As String
    Dim strCompanyCode As String

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account

    Dim dtbCompany As DataTable
    Dim dtbCity As DataTable
    Dim dtbAccount As DataTable

    Dim bolCompanyHelp As Boolean = False
    Dim bolCityHelp As Boolean = False
    Dim bolAccountHelp As Boolean = False


    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbCity = oCityData.SelectAllCityHelp()


            Call ResetControl()

        Catch ex As Exception
            Call MsgBox(ex.Message)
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

#Region " Reset Controls "

    Private Sub ResetControl()
        With Me
            .dtpAsOnDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            .cmbAccountType.SelectedIndex = 0
            .cmbReportType.SelectedIndex = 1
            .cmbLedgerType.SelectedIndex = 0

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.pnlSelection.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlSelection.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Get Party Ledger Summary "

    Private Sub GetPartyLedgerSummary()

        Try

            strSQL = New System.Text.StringBuilder

            If txtAccount.Tag = 0 Then
                strAccountCode = "Select Code From mstAccount Where MasterTypeCode IN " & IIf(cmbAccountType.SelectedIndex = 0, "(1,2,3)", "(" & cmbAccountType.SelectedIndex & ")")
            Else
                strAccountCode = txtAccount.Tag
            End If

            If txtCompany.Tag = 0 Then
                strCompanyCode = " Select Code From mstCompany "
            Else
                strCompanyCode = txtCompany.Tag
            End If

            If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then

                strSQL.Append("SELECT	FinalSource.AccountName, " & _
                              "         FinalSource.MobileNo, " & _
                              "         FinalSource.CityName, " & _
                              "         FinalSource.MasterTypeCode, " & _
                              "         SUM(FinalSource.NetLedger) As NetLedger " & _
                              "FROM     " & _
                              "         ( " & _
                              "         Select	stmLedger.AccountCode, " & _
                              "                 ISNULL(mstAccount.Name,'') As AccountName, " & _
                              "                 ISNULL(mstCustomer.MobileNo,'') + '' + ISNULL(mstSupplier.MobileNo,'') +'' + ISNULL(mstGeneralAccount.MobileNo,'') As MobileNo, " & _
                              "                 ISNULL(mstAccount.MasterTypeCode,0) As MasterTypeCode, " & _
                              "                 ISNULL(mstCity.Name,'') As CityName, " & _
                              "                 ISNULL(SUM((case when NTType = " & CONST_CREDIT & " then Amount else Amount * -1 end)),0) As NetLedger " & _
                              "         FROM    stmLedger " & _
                              "                 INNER JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                              "                 LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code " & _
                              "                 LEFT JOIN mstSupplier ON mstAccount.Code = mstSupplier.Code " & _
                              "                 LEFT JOIN mstCustomer ON mstAccount.Code = mstCustomer.Code " & _
                              "                 LEFT JOIN mstGeneralAccount ON mstAccount.Code = mstGeneralAccount.Code " & _
                              "         WHERE   stmLedger.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' AND " & _
                              "                 stmLedger.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                              "                 stmLedger.CompanyCode IN (" & strCompanyCode & ") AND " & _
                              "                 mstAccount.Code IN (" & strAccountCode & ") " & _
                              "         GROUP BY stmLedger.AccountCode, " & _
                              "                  mstAccount.MasterTypeCode, " & _
                              "                  mstAccount.Name, " & _
                              "                  mstCustomer.MobileNo, " & _
                              "                  mstSupplier.MobileNo, " & _
                              "                  mstGeneralAccount.MobileNo, " & _
                              "                  mstCity.Name, " & _
                              "                  mstAccount.MasterTypeCode " & _
                              "         UNION ALL " & _
                              "         Select	stmLedgerDuplicate.AccountCode, " & _
                              "                 ISNULL(mstAccount.Name,'') As AccountName, " & _
                              "                 ISNULL(mstCustomer.MobileNo,'') + '' + ISNULL(mstSupplier.MobileNo,'') +'' + ISNULL(mstGeneralAccount.MobileNo,'') As MobileNo, " & _
                              "                 ISNULL(mstAccount.MasterTypeCode,0) As MasterTypeCode, " & _
                              "                 ISNULL(mstCity.Name,'') As CityName, " & _
                              "                 ISNULL(SUM((case when NTType = " & CONST_CREDIT & " then Amount else Amount * -1 end)),0) As NetLedger " & _
                              "         FROM    stmLedgerDuplicate " & _
                              "                 INNER JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                              "                 LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code " & _
                              "                 LEFT JOIN mstSupplier ON mstAccount.Code = mstSupplier.Code " & _
                              "                 LEFT JOIN mstCustomer ON mstAccount.Code = mstCustomer.Code " & _
                              "                 LEFT JOIN mstGeneralAccount ON mstAccount.Code = mstGeneralAccount.Code " & _
                              "         WHERE   1 = " & btyEntryType & " AND stmLedgerDuplicate.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' AND " & _
                              "                 stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                              "                 stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ") AND " & _
                              "                 mstAccount.Code IN (" & strAccountCode & ") " & _
                              "         GROUP BY stmLedgerDuplicate.AccountCode, " & _
                              "                  mstAccount.MasterTypeCode, " & _
                              "                  mstAccount.Name, " & _
                              "                  mstCustomer.MobileNo, " & _
                              "                  mstSupplier.MobileNo, " & _
                              "                  mstGeneralAccount.MobileNo, " & _
                              "                  mstCity.Name, " & _
                              "                  mstAccount.MasterTypeCode " & _
                              "         ) As FinalSource " & _
                              "         LEFT JOIN mstCustomer ON FinalSource.AccountCode = mstCustomer.Code " & _
                              "         LEFT JOIN mstSupplier ON FinalSource.AccountCode = mstSupplier.Code " & _
                              "         LEFT JOIN mstGeneralAccount ON FinalSource.AccountCode = mstGeneralAccount.Code")


                strSQL.Append(" GROUP BY FinalSource.AccountName, " & _
                              "         FinalSource.MasterTypeCode, " & _
                              "         FinalSource.MobileNo , " & _
                              "         FinalSource.CityName")

                If cmbLedgerType.SelectedIndex = 1 Then
                    strSQL.Append(" HAVING SUM(FinalSource.NetLedger) < 0 ")
                ElseIf cmbLedgerType.SelectedIndex = 2 Then
                    strSQL.Append(" HAVING SUM(FinalSource.NetLedger) > 0 ")
                End If

                strSQL.Append(" ORDER BY FinalSource.CityName, FinalSource.AccountName ")

                dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            Else

                strSQL.Append("SELECT   FinalSource.AccountCode, " & _
                              "         FinalSource.DocumentDate, " & _
                              "         FinalSource.DocumentNo, " & _
                              "         FinalSource.VoucherType, " & _
                              "         FinalSource.AccountName, " & _
                              "         FinalSource.MobileNo, " & _
                              "         FinalSource.CityName, " & _
                              "         FinalSource.MasterTypeCode, " & _
                              "         ISNULL(SUM(FinalSource.Debit),0) As Debit, " & _
                              "         ISNULL(SUM(FinalSource.Credit),0) As Credit " & _
                              "FROM ( " & _
                              "SELECT   stmLedger.AccountCode, " & _
                              "         stmLedger.DocumentDate, " & _
                              "         stmLedger.DocumentNo, " & _
                              "         ISNULL(stmVoucherTYpe.Name,'') As VoucherType, " & _
                              "         ISNULL(mstAccount.Name,'') As AccountName,   " & _
                              "         (CASE WHEN mstAccount.MasterTypeCode = 1 THEN ISNULL(mstCustomer.MobileNo,'') WHEN mstAccount.MasterTypeCode = 2 THEN ISNULL(mstSupplier.MobileNo,'') ELSE ISNULL(mstGeneralAccount.MobileNo,'') END) As MobileNo, " & _
                              "         ISNULL(mstCity.Name,'') As CityName,   " & _
                              "         mstAccount.MasterTypeCode,  " & _
                              "         (case when NTType = " & CONST_CREDIT & " then Amount else 0 end) As Credit, " & _
                              "         (case when NTType = " & CONST_DEBIT & " then Amount else 0 end) As Debit " & _
                              "from     stmLedger " & _
                              "         INNER JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                              "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code   " & _
                              "         INNER JOIN stmVoucherType on stmLedger.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = stmLedger.CompanyCode " & _
                              "         LEFT JOIN mstCustomer ON mstAccount.Code = mstCustomer.Code " & _
                              "         LEFT JOIN mstSupplier ON mstAccount.Code = mstSupplier.Code " & _
                              "         LEFT JOIN mstGeneralAccount ON mstAccount.Code = mstGeneralAccount.Code " & _
                              "WHERE   stmLedger.Amount <> 0 AND " & _
                              "        stmLedger.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' AND " & _
                              "        stmLedger.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                              "        stmLedger.CompanyCode IN (" & strCompanyCode & ") AND " & _
                              "        mstAccount.Code IN (" & strAccountCode & ") " & _
                              " UNION ALL " & _
                              "SELECT   stmLedgerDuplicate.AccountCode, " & _
                              "         stmLedgerDuplicate.DocumentDate, " & _
                              "         stmLedgerDuplicate.DocumentNo, " & _
                              "         ISNULL(stmVoucherTYpe.Name,'') As VoucherType, " & _
                              "         ISNULL(mstAccount.Name,'') As AccountName,   " & _
                              "         (CASE WHEN mstAccount.MasterTypeCode = 1 THEN ISNULL(mstCustomer.MobileNo,'') WHEN mstAccount.MasterTypeCode = 2 THEN ISNULL(mstSupplier.MobileNo,'') ELSE ISNULL(mstGeneralAccount.MobileNo,'') END) As MobileNo, " & _
                              "         ISNULL(mstCity.Name,'') As CityName,   " & _
                              "         mstAccount.MasterTypeCode,  " & _
                              "         (case when NTType = " & CONST_CREDIT & " then Amount else 0 end) As Credit, " & _
                              "         (case when NTType = " & CONST_DEBIT & " then Amount else 0 end) As Debit " & _
                              "FROM     stmLedgerDuplicate " & _
                              "         INNER JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                              "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code   " & _
                              "         INNER JOIN stmVoucherType on stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = stmLedgerDuplicate.CompanyCode " & _
                              "         LEFT JOIN mstCustomer ON mstAccount.Code = mstCustomer.Code " & _
                              "         LEFT JOIN mstSupplier ON mstAccount.Code = mstSupplier.Code " & _
                              "         LEFT JOIN mstGeneralAccount ON mstAccount.Code = mstGeneralAccount.Code " & _
                              "WHERE    1 = " & btyEntryType & " AND stmLedgerDuplicate.Amount <> 0 AND " & _
                              "        stmLedgerDuplicate.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' AND " & _
                              "        stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                              "        stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ") AND " & _
                              "        mstAccount.Code IN (" & strAccountCode & ") " & _
                              " ) AS FinalSource  " & _
                              "GROUP BY FinalSource.AccountCode, " & _
                              "         FinalSource.DocumentDate, " & _
                              "         FinalSource.DocumentNo, " & _
                              "         FinalSource.VoucherType, " & _
                              "         FinalSource.AccountName, " & _
                              "         FinalSource.MobileNo, " & _
                              "         FinalSource.CityName, " & _
                              "         FinalSource.MasterTypeCode ")

                If cmbLedgerType.SelectedIndex = 1 Then
                    strSQL.Append(" HAVING SUM(FinalSource.Debit) - SUM(FinalSource.Credit) > 0 ")
                ElseIf cmbLedgerType.SelectedIndex = 2 Then
                    strSQL.Append(" HAVING SUM(FinalSource.Credit) - SUM(FinalSource.Debit) > 0 ")
                End If

                strSQL.Append(" ORDER BY FinalSource.CityName, FinalSource.AccountName")

                dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        Try

            picWaiting.Visible = True
            StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
            Me.Refresh()

            Call GetPartyLedgerSummary()

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_PARTY_LEDGER_SUMMARY.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_PARTY_LEDGER_SUMMARY.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_PARTY_LEDGER_SUMMARY.rdlc"
                        End If
                        'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_PARTY_LEDGER_SUMMARY.rdlc"
                    Else
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_PARTY_LEDGER_DETAIL.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_PARTY_LEDGER_DETAIL.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_PARTY_LEDGER_DETAIL.rdlc"
                        End If

                    End If

                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "Party Ledger : " & cmbReportType.Text)
                    p(2) = New ReportParameter("ReportOptions", "As On Date : " & Format(CDate(dtpAsOnDate.Text), "dd-MM-yyyy"))

                    If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
                        ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PARTY_LEDGER_SUMMARY", dtbReportData))
                    Else
                        ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PARTY_LEDGER_DETAIL", dtbReportData))
                    End If

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()

                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False
                StatusLabelInstruction.Text = ""
                Me.Refresh()

            Else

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

    Private Sub btnAccountHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAccountHelp.Click

        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCityHelp = False
            bolAccountHelp = True
            bolCompanyHelp = False

            SearchControl.dtTable = dtbAccount

            SearchControl.HelpField = "AccountName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnCityHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        If dtbCity.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCityHelp = True
            bolAccountHelp = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbCity
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"

        Else
            Call MsgBox("No Records Found for City...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolAccountHelp Then
            txtAccount.Tag = 0
            txtAccount.Text = ""
            btnAccountHelp.Focus()
        End If
        If bolCompanyHelp Then
            txtCompany.Tag = 0
            txtCompany.Text = ""
            btnCompanyHelp.Focus()
        End If


    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolAccountHelp = False
            bolCompanyHelp = True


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

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then

            txtCompany.Tag = r(0)
            txtCompany.Text = r(1)

            cmbAccountType.Focus()

        ElseIf bolAccountHelp Then

            txtAccount.Tag = r(0)
            txtAccount.Text = r(1)

            cmbLedgerType.Focus()

        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


    End Sub

#End Region

    Private Sub cmbAccountType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbAccountType.SelectedIndexChanged

        dtbAccount = New DataTable
        dtbAccount = oAccountData.SelectMasterTypeWiseRecord(cmbAccountType.SelectedIndex)

    End Sub

End Class