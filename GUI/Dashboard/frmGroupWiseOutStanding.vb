#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmGroupWiseOutStanding

    Inherits frmParent

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account

    Dim oLedgerGroupData As New Business.AccountGroup
    Dim oLedgerGroupEnt As New Entities.AccountGroup

    Dim oGetAccountLedgerData As New Business.GetRecordSet
    Dim bolCompanyHelp As Boolean = False
    Dim bolLedgerGroupHelp As Boolean = False

    Dim drAccountData As DataRow()

    Dim dtbAccount As New DataTable
    Dim dtbLedgerGroup As New DataTable
    Dim dtbCompany As New DataTable

    Dim btyEntryType As Byte
    Dim intSelectedAccountCode As Integer
    Dim myDataView As DataView

    Dim bolFormLoad As Boolean = True
    Dim dtbAccountLedgerData As DataTable

#Region " Constants For Grid "
    Const GRID_COLUMN_ACCOUNT_CODE As Byte = 0
    Const GRID_COLUMN_ACCOUNT_SRNO As Byte = 1
    Const GRID_COLUMN_ACCOUNT_NAME As Byte = 2
    Const GRID_COLUMN_ACCOUNT_CITY As Byte = 3
    Const GRID_COLUMN_ACCOUNT_MOBILENO As Byte = 4
    Const GRID_COLUMN_ACCOUNT_AMOUNT As Byte = 5
    Const GRID_COLUMN_ACCOUNT_PURELEDGER As Byte = 6
    Const GRID_COLUMN_ACCOUNT_DRCR As Byte = 7
#End Region

#Region " Constant For Ledger Detail Grid "

    Private Const Const_LedgerDetail_HeaderCode As Byte = 0
    Private Const Const_LedgerDetail_VoucherTypeCode As Byte = 1
    Private Const Const_LedgerDetail_Date As Byte = 2
    Private Const Const_LedgerDetail_VoucherType As Byte = 3
    Private Const Const_LedgerDetail_DocumentNo As Byte = 4
    Private Const Const_LedgerDetail_Debit As Byte = 5
    Private Const Const_LedgerDetail_Credit As Byte = 6
    Private Const Const_LedgerDetail_Balance As Byte = 7
    Private Const Const_LedgerDetail_DRCR As Byte = 8
    Private Const Const_LedgerDetail_NOTES As Byte = 9
#End Region

#Region " Form Load "
    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbLedgerGroup = oLedgerGroupData.SelectAllRecord()

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            txtGroup.Tag = AccountGroup.Sundry_Debtors
            txtGroup.Text = "Sundry Debtors"

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            dtpToDate.Text = ObjInfoCtl.datYearEndDate

            Call FillAccountLedgerData()

            bolFormLoad = False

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
            Call FillAccountLedgerData()
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            Call FillAccountLedgerData()
        End If
    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.pnlAccountList.BackColor = Drawing.Color.LightGray
            btyEntryType = btyPassEntryType
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlAccountList.BackColor = Drawing.Color.RosyBrown
            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Fill Account Ledger Data "
    Private Sub FillAccountLedgerData()
        Dim strSql As String
        Try
            If txtGroup.Tag = "28" Then
                strSql = "SELECT    FinalSource.Code, " & _
                     "          Rank() OVER(ORDER BY FinalSource.Name ASC) As Srno, " & _
                     "          FinalSource.Name, " & _
                     "          FinalSource.City, " & _
                     "          FinalSource.MobileNo, " & _
                     "          Convert(Decimal(10,2), ABS(SUM(FinalSource.Amount))) As Amount, " & _
                     "          Convert(Decimal(10,2), SUM(FinalSource.Amount)) As PureLedger, " & _
                     "          (CASE WHEN SUM(FinalSource.Amount) > 0 THEN 'Cr.' ELSE 'Dr.' END) As DrCr " & _
                     "FROM      ( " & _
                     "          SELECT      mstAccount.Code, " & _
                     "                      mstAccount.Name, " & _
                     "                      ISNULL(mstCustomer.MobileNo,ISNULL(mstSupplier.MobileNo,ISNULL(mstGeneralAccount.MobileNo,''))) As MobileNo, " & _
                     "                      ISNULL(mstCity.Name,'') As City, " & _
                     "                      SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount*-1 END)) As Amount " & _
                     "          FROM        stmLedger " & _
                     "                      LEFT JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code  " & _
                     "                      LEFT JOIN mstCity on mstAccount.Citycode = mstCity.Code " & _
                     "                      LEFT JOIN mstcustomer on mstAccount.code = mstCustomer.Code " & _
                     "                      LEFT JOIN mstSupplier on mstAccount.code = mstSupplier.Code " & _
                     "                      LEFT JOIN mstGeneralAccount on mstAccount.code = mstGeneralAccount.Code " & _
                     "                      LEFT JOIN mstWorker on mstAccount.code = mstWorker.Code " & _
                     "          WHERE       mstAccount.ScheduleCode = " & txtGroup.Tag & " AND stmLedger.Yearcode = " & ObjInfoCtl.YearCode & " "

            Else
                strSql = "SELECT    FinalSource.Code, " & _
                     "          Rank() OVER(ORDER BY FinalSource.Name ASC) As Srno, " & _
                     "          FinalSource.Name, " & _
                     "          FinalSource.City, " & _
                     "          FinalSource.MobileNo, " & _
                     "          Convert(Decimal(10,2), ABS(SUM(FinalSource.Amount))) As Amount, " & _
                     "          Convert(Decimal(10,2), SUM(FinalSource.Amount)) As PureLedger, " & _
                     "          (CASE WHEN SUM(FinalSource.Amount) > 0 THEN 'Cr.' ELSE 'Dr.' END) As DrCr " & _
                     "FROM      ( " & _
                     "          SELECT      mstAccount.Code, " & _
                     "                      mstAccount.Name, " & _
                     "                      ISNULL(mstCustomer.MobileNo,ISNULL(mstSupplier.MobileNo,ISNULL(mstGeneralAccount.MobileNo,''))) As MobileNo, " & _
                     "                      ISNULL(mstCity.Name,'') As City, " & _
                     "                      SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount*-1 END)) As Amount " & _
                     "          FROM        stmLedger " & _
                     "                      LEFT JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code  " & _
                     "                      LEFT JOIN mstCity on mstAccount.Citycode = mstCity.Code " & _
                     "                      LEFT JOIN mstcustomer on mstAccount.code = mstCustomer.Code " & _
                     "                      LEFT JOIN mstSupplier on mstAccount.code = mstSupplier.Code " & _
                     "                      LEFT JOIN mstGeneralAccount on mstAccount.code = mstGeneralAccount.Code " & _
                     "                      LEFT JOIN mstWorker on mstAccount.code = mstWorker.Code " & _
                     "          WHERE       mstAccount.ScheduleCode = " & txtGroup.Tag & " AND stmLedger.Yearcode = " & ObjInfoCtl.YearCode & "  AND stmLedger.ReferenceNo <> '1' "

            End If

            If txtCompany.Tag <> 0 Then
                strSql = strSql & "  AND stmLedger.CompanyCode = " & txtCompany.Tag & " "
            End If

            strSql = strSql & "                      AND stmLedger.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                             "          GROUP BY    mstAccount.Code, mstAccount.Name, mstCity.Name, mstCustomer.MobileNo, mstSupplier.MobileNo, mstGeneralAccount.MobileNo " & _
                             "          UNION ALL " & _
                             "          SELECT      mstAccount.Code, " & _
                             "                      mstAccount.Name, " & _
                             "                      ISNULL(mstCustomer.MobileNo,ISNULL(mstSupplier.MobileNo,ISNULL(mstGeneralAccount.MobileNo,''))) As MobileNo, " & _
                             "                      ISNULL(mstCity.Name,'') As City, " & _
                             "                      SUM((CASE WHEN stmLedgerDuplicate.NTType = 1 THEN stmLedgerDuplicate.Amount ELSE stmLedgerDuplicate.Amount*-1 END)) As Amount " & _
                             "          FROM        stmLedgerDuplicate " & _
                             "                      LEFT JOIN mstAccount On stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                             "                      LEFT JOIN mstCity on mstAccount.Citycode = mstCity.Code " & _
                             "                      LEFT JOIN mstcustomer on mstAccount.code = mstCustomer.Code " & _
                             "                      LEFT JOIN mstSupplier on mstAccount.code = mstSupplier.Code " & _
                             "                      LEFT JOIN mstGeneralAccount on mstAccount.code = mstGeneralAccount.Code " & _
                             "                      LEFT JOIN mstWorker on mstAccount.code = mstWorker.Code " & _
                             "          WHERE       mstAccount.ScheduleCode = " & txtGroup.Tag & " AND 1 = " & btyEntryType & "  "

            If txtCompany.Tag <> 0 Then
                strSql = strSql & "  AND stmLedgerDuplicate.CompanyCode = " & txtCompany.Tag & " "
            End If

            strSql = strSql & "                      AND stmLedgerDuplicate.Yearcode = " & ObjInfoCtl.YearCode & " " & _
                              "                      AND stmLedgerDuplicate.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                              "          GROUP BY    mstAccount.Code, mstAccount.Name, mstCity.Name, mstCustomer.MobileNo, mstSupplier.MobileNo, mstGeneralAccount.MobileNo " & _
                              "          ) As FinalSource " & _
                              "GROUP BY FinalSource.Code, FinalSource.Name, FinalSource.City, FinalSource.MobileNo " & _
                              "HAVING   SUM(FinalSource.Amount) <> 0 " & _
                              "ORDER BY FinalSource.Name ASC"

            dtbAccount = oGetAccountLedgerData.OpenRecordSet(strSql)

            myDataView = New DataView(dtbAccount)

            dgAccount.Columns(GRID_COLUMN_ACCOUNT_CODE).DataPropertyName = dtbAccount.Columns("Code").ToString
            dgAccount.Columns(GRID_COLUMN_ACCOUNT_SRNO).DataPropertyName = dtbAccount.Columns("SrNo").ToString
            dgAccount.Columns(GRID_COLUMN_ACCOUNT_NAME).DataPropertyName = dtbAccount.Columns("Name").ToString
            dgAccount.Columns(GRID_COLUMN_ACCOUNT_MOBILENO).DataPropertyName = dtbAccount.Columns("MobileNo").ToString
            dgAccount.Columns(GRID_COLUMN_ACCOUNT_CITY).DataPropertyName = dtbAccount.Columns("City").ToString
            dgAccount.Columns(GRID_COLUMN_ACCOUNT_AMOUNT).DataPropertyName = dtbAccount.Columns("Amount").ToString
            dgAccount.Columns(GRID_COLUMN_ACCOUNT_PURELEDGER).DataPropertyName = dtbAccount.Columns("PureLedger").ToString
            dgAccount.Columns(GRID_COLUMN_ACCOUNT_DRCR).DataPropertyName = dtbAccount.Columns("DrCr").ToString

            dgAccount.DataSource = myDataView
            Dim dblNetLedger As Double

            If dtbAccount.Rows.Count > 0 Then
                dblNetLedger = Format((From p As DataRow In dtbAccount.Rows Select CType(p("PureLedger"), Double)).Sum(), "#0.00")

                dgAccountSummary.Columns(GRID_COLUMN_ACCOUNT_AMOUNT).HeaderText = Format(Math.Abs(dblNetLedger), "#0.00")
                dgAccountSummary.Columns(GRID_COLUMN_ACCOUNT_DRCR).HeaderText = IIf(dblNetLedger > 0, "Cr.", "Dr.")

            Else
                dgAccountSummary.Columns(GRID_COLUMN_ACCOUNT_AMOUNT).HeaderText = Format(0, "#0.00")
                dgAccountSummary.Columns(GRID_COLUMN_ACCOUNT_DRCR).HeaderText = ""
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Search TextBox Text Change "
    Private Sub txtAccountSearch_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountSearch.TextChanged
        Call FilterAccountData()
    End Sub
    Private Sub txtAccountCitySearch_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountCitySearch.TextChanged
        Call FilterAccountData()
    End Sub
    Private Sub txtAccountMobileNoSearch_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountMobileNoSearch.TextChanged
        Call FilterAccountData()
    End Sub
#End Region

#Region " Filter Account Data "
    Private Sub FilterAccountData()
        Dim strSearchText As String = ""
        Try
            If txtAccountSearch.Text <> "" Then
                strSearchText = " AND Name Like '%" & txtAccountSearch.Text & "%'"
            End If

            If txtAccountCitySearch.Text <> "" Then
                strSearchText = strSearchText & " AND City Like '%" & txtAccountCitySearch.Text & "%'"
            End If

            If txtAccountMobileNoSearch.Text <> "" Then
                strSearchText = strSearchText & " AND MobileNo Like '%" & txtAccountMobileNoSearch.Text & "%'"
            End If

            If strSearchText.Length > 4 Then
                strSearchText = strSearchText.Remove(0, 4)
            End If

            myDataView.RowFilter = strSearchText
            dtbAccount.DefaultView.RowFilter = strSearchText
            dgAccount.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Help Button Click "

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
        bolCompanyHelp = True
        bolLedgerGroupHelp = False
        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Company Help"

    End Sub

    Private Sub btnGroupHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGroupHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCompanyHelp = False
        bolLedgerGroupHelp = True
        SearchControl.dtTable = dtbLedgerGroup
        SearchControl.HelpField = "AccountGroupName"

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Account Group Help"

    End Sub

#End Region

#Region " Help Close "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolCompanyHelp Then
            txtCompany.Tag = 0
            txtCompany.Text = ""
        End If

        'If bolLedgerGroupHelp Then
        '    txtGroup.Tag = 0
        '    txtGroup.Text = ""
        'End If

        Call FillAccountLedgerData()
    End Sub
#End Region

#Region " Search Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then
            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)
        End If

        If bolLedgerGroupHelp Then
            txtGroup.Tag = r(0)
            txtGroup.Text = r(1)
        End If

        Call FillAccountLedgerData()

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Date Values  Change "

    Private Sub dtpFromDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpFromDate.Validated
        If Not bolFormLoad Then
            Call FillAccountLedgerData()
        End If
    End Sub
    Private Sub dtpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpToDate.Validated
        If Not bolFormLoad Then
            Call FillAccountLedgerData()
        End If
    End Sub

#End Region

    Private Sub dgAccount_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgAccount.CellDoubleClick
        Try

            pnlAccountDetail.Visible = True
            pnlAccountDetail.BringToFront()

            Call FillAccountLedgerDetail(dgAccount.Item(GRID_COLUMN_ACCOUNT_CODE, e.RowIndex).Value)
            lblAccountDetail.Text = dgAccount.Item(GRID_COLUMN_ACCOUNT_NAME, e.RowIndex).Value
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dgAccount_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgAccount.KeyDown


        Try
            If e.KeyCode = Keys.Enter Then
                pnlAccountDetail.Visible = True
                pnlAccountDetail.BringToFront()

                Call FillAccountLedgerDetail(dgAccount.Item(GRID_COLUMN_ACCOUNT_CODE, dgAccount.CurrentRow.Index).Value)
                lblAccountDetail.Text = dgAccount.Item(GRID_COLUMN_ACCOUNT_NAME, dgAccount.CurrentRow.Index).Value
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub dgAccountDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgAccountDetail.KeyDown
        If e.KeyCode = Keys.Escape Or e.KeyCode = Keys.Back Then
            pnlAccountDetail.Visible = False
            pnlAccountDetail.SendToBack()
            dgAccount.Focus()
        End If
    End Sub

    Private Sub btnAccountDetailClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccountDetailClose.Click
        pnlAccountDetail.Visible = False
        pnlAccountDetail.SendToBack()
        dgAccount.Focus()
    End Sub

#Region " Fill Account Ledger Data "

    Private Sub FillAccountLedgerDetail(ByVal intPassAccountCode As Integer)

        Dim oGetRecordSet As New Business.GetRecordSet
        Dim dblRunningBalance As Double

        Dim strSql As String
        Dim strCompanyCode As String

        If txtCompany.Tag > 0 Then
            strCompanyCode = txtCompany.Tag
        Else
            strCompanyCode = " Select Code From mstCompany "
        End If


        Try


            strSql = "SELECT    FinalSource.HeaderCode, " & _
                     "          FinalSource.VoucherTypeCode, " & _
                     "          FinalSource.DocumentDate, " & _
                     "          FinalSource.DocumentNo, " & _
                     "          FinalSource.AccountCode, " & _
                     "          FinalSource.MasterTypeCode, " & _
                     "          FinalSource.VoucherTypeName, " & _
                     "          FinalSource.Month, " & _
                     "          FinalSource.Notes, " & _
                     "          ISNULL(SUM(FinalSource.Debit),0) As Debit, " & _
                     "          ISNULL(SUM(FinalSource.Credit),0) As Credit " & _
                     "FROM      ( " & _
                     "SELECT    stmLedger.Headercode as [HeaderCode], " & _
                     "          stmLedger.VoucherTypeCode as [VoucherTypeCode], " & _
                     "          stmLedger.documentdate As [DocumentDate], " & _
                     "          stmLedger.DocumentNo as [DocumentNo], " & _
                     "          stmLedger.AccountCode as [AccountCode], " & _
                     "          mstAccount.MasterTypeCode, " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "          Month(stmLedger.DocumentDate) as [Month], " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 0 THEN stmLedger.Amount Else 0 End), 2), 0) As [Debit], " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 1 THEN stmLedger.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedger.Notes AS Notes " & _
                     "FROM      stmLedger " & _
                     "          LEFT JOIN stmVoucherType ON stmLedger.VoucherTypeCode = stmVoucherType.Code And stmLedger.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                     "WHERE     stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & "  " & _
                     "          AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "          AND stmLedger.Amount <> 0 " & _
                     "          AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedger.DocumentDate BETWEEN  '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode IN ( " & intPassAccountCode & ") " & _
                     "UNION ALL " & _
                     "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' As [DocumentDate],  " & _
                     "          Upper('OPBAL ') As [DocumentNo],  " & _
                     "          stmLedger.AccountCode as [AccountCode],  " & _
                     "          mstAccount.MasterTypeCode, " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "          0 as [Month],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 0 THEN stmLedger.Amount Else 0 End), 2), 0) As [Debit],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 1 THEN stmLedger.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedger.Notes AS Notes " & _
                     "FROM      stmLedger " & _
                     "          LEFT JOIN stmVoucherType ON stmLedger.VoucherTypeCode = stmVoucherType.Code And stmLedger.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                     "WHERE     stmLedger.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                     "          AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedger.Amount <> 0 " & _
                     "          AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "          AND stmLedger.DocumentDate = '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode IN ( " & intPassAccountCode & ") " & _
                     "UNION ALL " & _
                     "SELECT    stmLedgerDuplicate.Headercode as [HeaderCode], " & _
                     "          stmLedgerDuplicate.VoucherTypeCode as [VoucherTypeCode], " & _
                     "          stmLedgerDuplicate.documentdate As [DocumentDate], " & _
                     "          stmLedgerDuplicate.DocumentNo as [DocumentNo], " & _
                     "          stmLedgerDuplicate.AccountCode as [AccountCode], " & _
                     "          mstAccount.MasterTypeCode, " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "          Month(stmLedgerDuplicate.DocumentDate) as [Month], " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 0 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Debit], " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 1 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedgerDuplicate.Notes AS Notes " & _
                     "FROM      stmLedgerDuplicate " & _
                     "          LEFT JOIN stmVoucherType ON stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmLedgerDuplicate.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                     "WHERE     1 = " & btyEntryType & " " & _
                     "          AND stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & "  " & _
                     "          AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "          AND stmLedgerDuplicate.Amount <> 0 " & _
                     "          AND stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedgerDuplicate.DocumentDate BETWEEN  '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedgerDuplicate.AccountCode IN ( " & intPassAccountCode & ") " & _
                     "UNION ALL " & _
                     "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' As [DocumentDate],  " & _
                     "          Upper('OPBAL ') As [DocumentNo],  " & _
                     "          stmLedgerDuplicate.AccountCode as [AccountCode],  " & _
                     "          mstAccount.MasterTypeCode, " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "          0 as [Month],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 0 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Debit],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 1 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedgerDuplicate.Notes AS Notes " & _
                     "FROM      stmLedgerDuplicate " & _
                     "          LEFT JOIN stmVoucherType ON stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmLedgerDuplicate.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                     "WHERE     1 = " & btyEntryType & " " & _
                     "          AND stmLedgerDuplicate.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                     "          AND stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedgerDuplicate.Amount <> 0 " & _
                     "          AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "          AND stmLedgerDuplicate.DocumentDate = '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' " & _
                     "          AND stmLedgerDuplicate.AccountCode IN ( " & intPassAccountCode & ") " & _
                     " ) As FinalSource " & _
                     " GROUP BY FinalSource.HeaderCode, " & _
                     "          FinalSource.VoucherTypeCode, " & _
                     "          FinalSource.DocumentDate, " & _
                     "          FinalSource.DocumentNo, " & _
                     "          FinalSource.AccountCode, " & _
                     "          FinalSource.MasterTypeCode, " & _
                     "          FinalSource.VoucherTypeName, " & _
                     "          FinalSource.Month, " & _
                     "          FinalSource.Notes " & _
                     "ORDER BY FinalSource.DocumentDate, FinalSource.HeaderCode"


            dtbAccountLedgerData = oGetRecordSet.OpenRecordSet(strSql)

            dgAccountDetail.RowCount = 0
            dgAccountDetail.Rows.Clear()


            If dtbAccountLedgerData.Rows.Count > 0 Then

                dgAccountDetail.Rows.Add(dtbAccountLedgerData.Rows.Count)

                For intLoop As Integer = 0 To dtbAccountLedgerData.Rows.Count - 1

                    dgAccountDetail.Item(Const_LedgerDetail_HeaderCode, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("HeaderCode")
                    dgAccountDetail.Item(Const_LedgerDetail_VoucherTypeCode, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("VoucherTypeCode")
                    dgAccountDetail.Item(Const_LedgerDetail_Date, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("DocumentDate")
                    dgAccountDetail.Item(Const_LedgerDetail_VoucherType, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("VoucherTypeName")
                    dgAccountDetail.Item(Const_LedgerDetail_DocumentNo, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("DocumentNo")
                    dgAccountDetail.Item(Const_LedgerDetail_Debit, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Debit")
                    dgAccountDetail.Item(Const_LedgerDetail_Credit, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Credit")

                    dblRunningBalance += dtbAccountLedgerData.Rows(intLoop)("Credit") - dtbAccountLedgerData.Rows(intLoop)("Debit")

                    dgAccountDetail.Item(Const_LedgerDetail_Balance, intLoop).Value = Format(Math.Abs(dblRunningBalance), "#0.00")
                    dgAccountDetail.Item(Const_LedgerDetail_DRCR, intLoop).Value = IIf(dblRunningBalance > 0, "Cr.", "Dr.")
                    dgAccountDetail.Item(Const_LedgerDetail_NOTES, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Notes")

                    dgAccountDetail.Rows(intLoop).Selected = False

                Next

            End If

            dgAccountDetail.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

    Private Sub btnPrintSummary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintSummary.Click
        Call PrintSummary()
    End Sub

    Private Sub PrintSummary()
        If dtbAccount.Rows.Count > 0 Then

            FilterAccountData()

            Dim ShowViewer As New frmReportViewer

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_ACCOUNT_OUTSTANDING.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_ACCOUNT_OUTSTANDING.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_ACCOUNT_OUTSTANDING.rdlc"
            End If


            Dim p As ReportParameter() = New ReportParameter(2) {}

            p(0) = New ReportParameter("CompanyName", txtCompany.Text)
            p(1) = New ReportParameter("ReportName", Me.Text)
            p(2) = New ReportParameter("ReportOptions", "Group Name : " & txtGroup.Text & " As On Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_ACCOUNT_OUTSTANDING", dtbAccount.DefaultView.ToTable))

            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.Show()
        End If
    End Sub

#Region " Print Account Statement "
    Private Sub btnPrintDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrintDetail.Click

        Try

            If dtbAccountLedgerData IsNot Nothing Then

                If dtbAccountLedgerData.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_ACCOUNTSTATEMENT.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_ACCOUNTSTATEMENT.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_ACCOUNTSTATEMENT.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "Account Statement")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_ACCOUNT_LEDGER", dtbAccountLedgerData))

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

#Region " Drill Down Voucher "

    Private Sub dgAccountDetail_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgAccountDetail.CellDoubleClick
        Dim intSelectedTransactionCode As Integer
        Dim intSelectedVoucherTypeCode As Integer

        Try


            intSelectedTransactionCode = dgAccountDetail.Item(Const_LedgerDetail_HeaderCode, dgAccountDetail.CurrentRow.Index).Value
            intSelectedVoucherTypeCode = dgAccountDetail.Item(Const_LedgerDetail_VoucherTypeCode, dgAccountDetail.CurrentRow.Index).Value

            Select Case intSelectedVoucherTypeCode

                Case CONST_VOUCHERTYPE_PURCHASE
                    Dim frm As New frmNewPurchase(intSelectedTransactionCode)
                    frm.Show()


                Case CONST_VOUCHERTYPE_PURCHASE_ILLEGAL
                    Dim frm As New frmNewPurchase(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_WHOLESALES_OTHER, CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE, CONST_VOUCHERTYPE_WHOLESALES_TAX, CONST_VOUCHERTYPE_WHOLESALES_RETAIL

                    If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
                        Dim frm As New frmTax(intSelectedTransactionCode)
                        frm.Show()
                    ElseIf intParaValue = CONST_BUSINESSTYPE_OTHER Then
                        Dim frm As New frmSmallbill(intSelectedTransactionCode)
                        frm.Show()
                    ElseIf intParaValue = CONST_BUSINESSTYPE_AGENT Then
                        Dim frm As New frmAgentbill(intSelectedTransactionCode)
                        frm.Show()
                    ElseIf intParaValue = CONST_BUSINESSTYPE_BARCODE Then
                        Dim frm As New frmSalesBarcode(intSelectedTransactionCode, CONST_ENTRYTYPE_LEGAL)
                        frm.Show()
                    Else
                        Dim frm2 As New frmWholeSales(intSelectedTransactionCode)
                        frm2.Show()
                    End If

                   

                Case CONST_VOUCHERTYPE_SALES_RETURN_CASH

                    Dim frm As New frmSalesReturn(intSelectedTransactionCode)
                    frm.Show()


                Case CONST_VOUCHERTYPE_SALES_RETURN_CREDIT

                    Dim frm As New frmSalesReturn(intSelectedTransactionCode)
                    frm.Show()


                Case CONST_VOUCHERTYPE_SALES_RETAIL_OTHER

                    Dim frm As New frmSalesReturn(intSelectedTransactionCode)
                    frm.Show()


                Case CONST_VOUCHERTYPE_PURCHASE_RETURN

                    Dim frm As New frmPurchaseReturn(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_PURCHASE_RETURN_ILLEGAL

                    Dim frm As New frmPurchaseReturn(intSelectedTransactionCode)
                    frm.Show()


                Case CONST_VOUCHERTYPE_WHOLESALES_RETAIL
                    Dim frm As New frmWholeSales(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_WHOLESALES_TAX
                    Dim frm As New frmWholeSales(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_WHOLESALES_OTHER
                    Dim frm As New frmWholeSales(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_CASH_RECEIPT
                    Dim frm As New frmCashReceipt(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL
                    Dim frm As New frmCashReceipt(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_CASH_PAYMENT
                    Dim frm As New frmCashPayment(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_CASH_PAYMENT_ILLEGAL
                    Dim frm As New frmCashPayment(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_BANK_RECEIPT
                    If intParaValue = CONST_BUSINESSTYPE_AGENT Then
                        Dim frm As New frmAgentReceipt(intSelectedTransactionCode)
                        frm.Show()
                    Else
                        Dim frm As New frmBankReceipt(intSelectedTransactionCode)
                        frm.Show()
                    End If 
                Case CONST_VOUCHERTYPE_BANK_PAYMENT
                    Dim frm As New frmBankPayment(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_CREDITNOTE_LEGAL
                    Dim frm As New frmCreditNote(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_CREDITNOTE_OTHER
                    Dim frm As New frmCreditNote(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_DEBITNOTE_LEGAL
                    Dim frm As New frmDebitNote(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_DEBITNOTE_OTHER
                    Dim frm As New frmDebitNote(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL
                    Dim frm As New frmGeneralExpence(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL
                    Dim frm As New frmGeneralExpence(intSelectedTransactionCode)
                    frm.Show()

                Case CONST_VOUCHERTYPE_INCOME_LEGAL
                    Dim frm As New frmIncomeEntry(intSelectedTransactionCode)
                    frm.Show()
                Case CONST_VOUCHERTYPE_INCOME_OTHER
                    Dim frm As New frmIncomeEntry(intSelectedTransactionCode)
                    frm.Show()


                Case CONST_VOUCHERTYPE_JV_LEGAL
                    Dim frm As New frmJournalVoucher(intSelectedTransactionCode)
                    frm.Show()
                Case CONST_VOUCHERTYPE_JV_OTHER
                    Dim frm As New frmJournalVoucher(intSelectedTransactionCode)
                    frm.Show()

            End Select


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

End Class