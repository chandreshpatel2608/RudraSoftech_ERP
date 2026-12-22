#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmAccountInquiry

    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim drAccountData As DataRow()

    Dim oGetRecordSet As New Business.GetRecordSet

    Dim dtbAccount As New DataTable
    Dim dtbCompany As New DataTable

    Dim dtbMonthData As New DataTable
    Dim dtbAccountLedgerData As New DataTable

    Dim btyEntryType As Byte
    Dim intSelectedAccountCode As Integer

    Dim strFilter As String

    Dim oCustomerEnt As New Entities.Customer
    Dim oSupplierEnt As New Entities.Supplier
    Dim oCustomerData As New Business.Customer
    Dim oSupplierData As New Business.Supplier

    Dim bolFormLoad As Boolean = True

    Dim dblClosingBalance As Double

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
    Private Const Const_LedgerDetail_AgainstAccount As Byte = 10
#End Region

#Region " Form Load "
    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbCompany = oCompanyData.SelectAllRecord() 
            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            cmbAccountType.SelectedIndex = 0

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            dtpFromDate.Text = Format(ObjInfoCtl.datYearStartDate, "dd/MM/yyyy")
            dtpToDate.Text = Format(ObjInfoCtl.datYearEndDate, "dd/MM/yyyy")

            Call GetMasterData()

            txtAccountSearch.Focus()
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
            Call FillAccountLedgerData(intSelectedAccountCode)
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            Call FillAccountLedgerData(intSelectedAccountCode)
        End If

        If e.Modifiers = Keys.Alt And e.KeyCode = Keys.X Then
            Me.Close()
            Me.Dispose()
        End If

    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightSteelBlue
            btyEntryType = btyPassEntryType

        Else
            Me.BackColor = Drawing.Color.RosyBrown
            btyEntryType = btyPassEntryType

        End If
    End Sub
#End Region

#Region " Get Master Data "
    Private Sub GetMasterData()
        Dim strSql As String
        Dim intLoop As Integer
        Try

            'Month View Data
            strSql = "SELECT MonthView.Code, " & _
                     "       MonthView.MonthCode, " & _
                     "       MonthView.MonthName " & _
                     "FROM   Monthview " & _
                     "UNION ALL " & _
                     "SELECT 0 as [Code], " & _
                     "       0 As [MonthCode], " & _
                     "       'OPENING BALANCE' AS [MonthName] " & _
                     "Order By [Code] "

            dtbMonthData = oGetRecordSet.OpenRecordSet(strSql)

            'Account List
            If chkShowAll.Checked Then
                dtbAccount = oAccountData.SelectAllARAPAccounts(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            Else
                dtbAccount = oAccountData.SelectAccountsWithNetLedgerForAccountInquiry(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            End If

            If dtbAccount.Rows.Count > 0 Then
                dgAccount.Rows.Add(dtbAccount.Rows.Count)
                For intLoop = 0 To dtbAccount.Rows.Count - 1
                    dgAccount.Item(0, intLoop).Value = dtbAccount.Rows(intLoop)("AccountCode")
                    dgAccount.Item(1, intLoop).Value = dtbAccount.Rows(intLoop)("AccountName")
                Next
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Fill Account Ledger Data "
    Private Sub FillAccountLedgerData(ByVal strPassAccountCode As String)

        Dim strSql As New System.Text.StringBuilder


        Dim dblTotalCredit As Double
        Dim dblTotalDebit As Double

        Dim intX As Integer

        Dim drAccountLedgerData As DataRow()

        Dim dblDebit As Double
        Dim dblCredit As Double
        Dim intLoopMonth As Integer
        Dim intRow As Integer
        Dim strCompanyCode As String

        If txtCompany.Tag > 0 Then
            strCompanyCode = txtCompany.Tag
        Else
            strCompanyCode = " Select Code From mstCompany "
        End If

        Try

            strSql.Append("SELECT FinalSource.Sequence, " & _
                     "       FinalSource.AccountCode, " & _
                     "       FinalSource.HeaderCode, " & _
                     "       FinalSource.VoucherTypeCode, " & _
                     "       FinalSource.CityName, " & _
                     "       FinalSource.AccountName, " & _
                     "       FinalSource.DocumentDate, " & _
                     "       Month(FinalSource.DocumentDate) As Month, " & _
                     "       FinalSource.DocumentNo, " & _
                     "       FinalSource.VoucherType, " & _
                     "       ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "       FinalSource.CompanyCode, " & _
                     "       FinalSource.CompanyName, " & _
                     "       FinalSource.Notes, " & _
                     "       SUM(FinalSource.Debit) As Debit, " & _
                     "       SUM(FinalSource.Credit) As Credit, " & _
                     "       FinalSource.AgainstAccountName " & _
                     "FROM   ( ")

            strSql.Append("Select   1 As Sequence, " & _
                          "         stmLedger.AccountCode, " & _
                          "         0 As HeaderCode, " & _
                          "         " & CONST_VOUCHERTYPE_OPENINGBALANCE & " As VoucherTypeCode, " & _
                          "         ISNULL(mstCity.Name,'') As CityName,  " & _
                          "         mstAccount.Name As AccountName, " & _
                          "         '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' aS DocumentDate, " & _
                          "         'OP' As DocumentNo, " & _
                          "         'Opening Balance' As VoucherType, " & _
                          "         SUM((Case When stmLedger.NTType = 0 Then stmLedger.Amount Else 0 End)) As Debit, " & _
                          "         SUM((Case When stmLedger.NTType = 1 Then stmLedger.Amount Else 0 End)) As Credit, " & _
                          "         stmLedger.CompanyCode,  " & _
                          "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "         '' As Notes, " & _
                          "         0 As AgainstAccountCode, " & _
                          "         '' As AgainstAccountName " & _
                          "FROM     stmLedger " & _
                          "         INNER JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code " & _
                          "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                          "         INNER JOIN mstCompany ON stmLedger.CompanyCode = mstCompany.Code " & _
                          "         INNER JOIN mstYear ON stmLedger.YearCode = mstYear.Code " & _
                          "WHERE    stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "         AND stmLedger.Amount <> 0 " & _
                          "         AND stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "         AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                          "         AND stmLedger.AccountCode IN (" & strPassAccountCode & ") " & _
                          "         AND stmLedger.DocumentDate < '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "'  " & _
                          "GROUP BY stmLedger.AccountCode,  " & _
                          "         mstCity.Name,  " & _
                          "         mstAccount.Name,  " & _
                          "         stmLedger.CompanyCode, " & _
                          "         mstCompany.Name, " & _
                          "         stmLedger.Notes " & _
                          "UNION ALL " & _
                          "Select   1 As Sequence, " & _
                          "         stmLedger.AccountCode, " & _
                          "         0 As HeaderCode, " & _
                          "         " & CONST_VOUCHERTYPE_OPENINGBALANCE & " As VoucherTypeCode, " & _
                          "         ISNULL(mstCity.Name,'') As CityName,  " & _
                          "         mstAccount.Name As AccountName, " & _
                          "         '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' aS DocumentDate, " & _
                          "         'OP' As DocumentNo, " & _
                          "         'Opening Balance' As VoucherType, " & _
                          "         SUM((Case When stmLedger.NTType = 0 Then stmLedger.Amount Else 0 End)) As Debit, " & _
                          "         SUM((Case When stmLedger.NTType = 1 Then stmLedger.Amount Else 0 End)) As Credit, " & _
                          "         stmLedger.CompanyCode,  " & _
                          "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "         '' As Notes,  " & _
                          "         0 As AgainstAccountCode, " & _
                          "         '' As AgainstAccountName " & _
                          "FROM     stmLedger " & _
                          "         INNER JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code " & _
                          "         INNER JOIN mstYear ON stmLedger.YearCode = mstYear.Code " & _
                          "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                          "         INNER JOIN mstCompany ON stmLedger.CompanyCode = mstCompany.Code " & _
                          "WHERE    stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "         AND stmLedger.Amount <> 0 " & _
                          "         AND stmLedger.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "         AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                          "         AND stmLedger.AccountCode IN (" & strPassAccountCode & ") " & _
                          "GROUP BY stmLedger.AccountCode,  " & _
                          "         mstCity.Name,  " & _
                          "         mstAccount.Name,  " & _
                          "         stmLedger.CompanyCode, " & _
                          "         mstCompany.Name, " & _
                          "         stmLedger.Notes " & _
                          "UNION ALL " & _
                          "Select   2 As Sequence,  " & _
                          "         stmLedger.AccountCode,  " & _
                          "         stmLedger.HeaderCode,  " & _
                          "         stmLedger.VoucherTypeCode,  " & _
                          "         ISNULL(mstCity.Name,'') As CityName,  " & _
                          "         mstAccount.Name As AccountName,  " & _
                          "         stmLedger.DocumentDate,  " & _
                          "         (CASE stmLedger.VoucherTypeCode WHEN " & CONST_VOUCHERTYPE_PURCHASE & " THEN stmLedger.ReferenceNo WHEN " & CONST_VOUCHERTYPE_JOB_ORDER_IN & " THEN stmLedger.ReferenceNo ELSE stmLedger.DocumentNo END) As DocumentNo,  " & _
                          "         ISNULL(stmVoucherType.Name,'') As VoucherType,  " & _
                          "         (Case When stmLedger.NTType = 0 Then stmLedger.Amount Else 0 End) As Debit,  " & _
                          "         (Case When stmLedger.NTType = 1 Then stmLedger.Amount Else 0 End) As Credit,  " & _
                          "         stmLedger.CompanyCode,  " & _
                          "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "         stmLedger.Notes,  " & _
                          "         stmLedger.AgainstAccountCode,  " & _
                          "         ISNULL(AgainstAccount.Name,'') As AgainstAccountName " & _
                          "FROM     stmLedger  " & _
                          "         INNER JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code  " & _
                          "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                          "         INNER JOIN mstCompany ON stmLedger.CompanyCode = mstCompany.Code " & _
                          "         LEFT JOIN stmVoucherType On stmLedger.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = stmLedger.CompanyCode " & _
                          "         INNER JOIN mstAccount AgainstAccount On stmLedger.AgainstAccountCode = AgainstAccount.Code " & _
                          "WHERE    stmLedger.YearCode = " & ObjInfoCtl.YearCode & "   " & _
                          "         AND stmLedger.Amount <> 0 " & _
                          "         AND stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "         AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                          "         AND stmLedger.AccountCode IN (" & strPassAccountCode & ") " & _
                          "         AND stmLedger.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' ")

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then

                strSql.Append(" UNION ALL Select   1 As Sequence, " & _
                              "         stmLedgerDuplicate.AccountCode, " & _
                              "         0 As HeaderCode, " & _
                              "         " & CONST_VOUCHERTYPE_OPENINGBALANCE & " As VoucherTypeCode, " & _
                              "         ISNULL(mstCity.Name,'') As CityName,  " & _
                              "         mstAccount.Name As AccountName, " & _
                              "         '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' As DocumentDate, " & _
                              "         'OP' As DocumentNo, " & _
                              "         'Opening Balance' As VoucherType, " & _
                              "         SUM((Case When stmLedgerDuplicate.NTType = 0 Then stmLedgerDuplicate.Amount Else 0 End)) As Debit, " & _
                              "         SUM((Case When stmLedgerDuplicate.NTType = 1 Then stmLedgerDuplicate.Amount Else 0 End)) As Credit, " & _
                              "         stmLedgerDuplicate.CompanyCode,  " & _
                              "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                              "         '' As Notes,  " & _
                              "         0 AS AgainstAccountCode, " & _
                              "         '' As AgainstAccountName " & _
                              "FROM     stmLedgerDuplicate " & _
                              "         INNER JOIN mstAccount On stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                              "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                              "         INNER JOIN mstCompany ON stmLedgerDuplicate.CompanyCode = mstCompany.Code " & _
                              "         INNER JOIN mstYear ON stmLedgerDuplicate.YearCode = mstYear.Code " & _
                              "WHERE    stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                              "         AND stmLedgerDuplicate.Amount <> 0 " & _
                              "         AND stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                              "         AND stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ")" & _
                              "         AND stmLedgerDuplicate.AccountCode IN (" & strPassAccountCode & ") " & _
                              "         AND stmLedgerDuplicate.DocumentDate < '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "'  " & _
                              "GROUP BY stmLedgerDuplicate.AccountCode,  " & _
                              "         mstCity.Name,  " & _
                              "         mstAccount.Name,  " & _
                              "         stmLedgerDuplicate.CompanyCode, " & _
                              "         mstCompany.Name, " & _
                              "         stmLedgerDuplicate.Notes, stmLedgerDuplicate.AgainstAccountCode " & _
                              " UNION ALL Select   1 As Sequence, " & _
                              "         stmLedgerDuplicate.AccountCode, " & _
                              "         0 As HeaderCode, " & _
                              "         " & CONST_VOUCHERTYPE_OPENINGBALANCE & " As VoucherTypeCode, " & _
                              "         ISNULL(mstCity.Name,'') As CityName,  " & _
                              "         mstAccount.Name As AccountName, " & _
                              "         '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' aS DocumentDate, " & _
                              "         'OP' As DocumentNo, " & _
                              "         'Opening Balance' As VoucherType, " & _
                              "         SUM((Case When stmLedgerDuplicate.NTType = 0 Then stmLedgerDuplicate.Amount Else 0 End)) As Debit, " & _
                              "         SUM((Case When stmLedgerDuplicate.NTType = 1 Then stmLedgerDuplicate.Amount Else 0 End)) As Credit, " & _
                              "         stmLedgerDuplicate.CompanyCode,  " & _
                              "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                              "         '' As Notes,  " & _
                              "         stmLedgerDuplicate.AgainstAccountCode, " & _
                              "         '' As AgainstAccountName " & _
                              "FROM     stmLedgerDuplicate " & _
                              "         INNER JOIN mstAccount On stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                              "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                              "         INNER JOIN mstCompany ON stmLedgerDuplicate.CompanyCode = mstCompany.Code " & _
                              "         INNER JOIN mstYear ON stmLedgerDuplicate.YearCode = mstYear.Code " & _
                              "WHERE    stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                              "         AND stmLedgerDuplicate.Amount <> 0 " & _
                              "         AND stmLedgerDuplicate.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                              "         AND stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ")" & _
                              "         AND stmLedgerDuplicate.AccountCode IN (" & strPassAccountCode & ") " & _
                              "GROUP BY stmLedgerDuplicate.AccountCode,  " & _
                              "         mstCity.Name,  " & _
                              "         mstAccount.Name,  " & _
                              "         stmLedgerDuplicate.CompanyCode, " & _
                              "         mstCompany.Name, " & _
                              "         stmLedgerDuplicate.Notes, stmLedgerDuplicate.AgainstAccountCode " & _
                              "UNION ALL " & _
                              "Select   2 As Sequence,  " & _
                              "         stmLedgerDuplicate.AccountCode,  " & _
                              "         stmLedgerDuplicate.HeaderCode,  " & _
                              "         stmLedgerDuplicate.VoucherTypeCode,  " & _
                              "         ISNULL(mstCity.Name,'') As CityName,  " & _
                              "         mstAccount.Name As AccountName,  " & _
                              "         stmLedgerDuplicate.DocumentDate,  " & _
                              "         stmLedgerDuplicate.DocumentNo,  " & _
                              "         ISNULL(stmVoucherType.Name,'') As VoucherType,  " & _
                              "         (Case When stmLedgerDuplicate.NTType = 0 Then stmLedgerDuplicate.Amount Else 0 End) As Debit,  " & _
                              "         (Case When stmLedgerDuplicate.NTType = 1 Then stmLedgerDuplicate.Amount Else 0 End) As Credit,  " & _
                              "         stmLedgerDuplicate.CompanyCode,  " & _
                              "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                              "         stmLedgerDuplicate.Notes,  " & _
                              "         stmLedgerDuplicate.AgainstAccountCode, " & _
                              "         ISNULL(AgainstAccount.Name,'') As AgainstAccountName " & _
                              "FROM     stmLedgerDuplicate  " & _
                              "         INNER JOIN mstAccount On stmLedgerDuplicate.AccountCode = mstAccount.Code  " & _
                              "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                              "         INNER JOIN mstCompany ON stmLedgerDuplicate.CompanyCode = mstCompany.Code " & _
                              "         LEFT JOIN stmVoucherType On stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = stmLedgerDuplicate.CompanyCode " & _
                              "         INNER JOIN mstAccount AgainstAccount On stmLedgerDuplicate.AgainstAccountCode = AgainstAccount.Code " & _
                              "WHERE    stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & "   " & _
                              "         AND stmLedgerDuplicate.Amount <> 0 " & _
                              "         AND stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                              "         AND stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ") " & _
                              "         AND stmLedgerDuplicate.AccountCode IN (" & strPassAccountCode & ") " & _
                              "         AND stmLedgerDuplicate.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' ")
            End If

            strSql.Append(") As FinalSource " & _
                          " INNER JOIN stmVoucherType On FinalSource.VoucherTypeCode = stmVoucherType.Code AND FinalSource.CompanyCode = stmVoucherType.CompanyCode " & _
                          " Group By FinalSource.Sequence, " & _
                          "          FinalSource.AccountCode, " & _
                          "          FinalSource.HeaderCode, " & _
                          "          FinalSource.VoucherTypeCode, " & _
                          "          FinalSource.CityName, " & _
                          "          FinalSource.AccountName, " & _
                          "          FinalSource.DocumentDate, " & _
                          "          FinalSource.DocumentNo," & _
                          "          FinalSource.VoucherType, " & _
                          "          stmVoucherType.Name, " & _
                          "          FinalSource.CompanyCode, " & _
                          "          FinalSource.Notes, " & _
                          "          FinalSource.AgainstAccountCode, " & _
                          "          FinalSource.AgainstAccountName, " & _
                          "          FinalSource.CompanyName " & _
                          "Order by  FinalSource.DocumentDate ")

            dtbAccountLedgerData = oGetRecordSet.OpenRecordSet(strSql.ToString)

            dgLedgerSummary.RowCount = 0
            dgLedgerSummary.Rows.Clear()

            For intX = 0 To dtbMonthData.Rows.Count - 1
                strFilter = "[Month] = " & dtbMonthData.Rows(intX)("MonthCode")
                drAccountLedgerData = dtbAccountLedgerData.Select(strFilter)

                dblDebit = 0
                dblCredit = 0

                If UBound(drAccountLedgerData) >= 0 Then
                    For intLoopMonth = 0 To (drAccountLedgerData.Length - 1)
                        dblDebit += drAccountLedgerData(intLoopMonth)("Debit")
                        dblCredit += drAccountLedgerData(intLoopMonth)("Credit")
                    Next
                    dblTotalDebit += dblDebit
                    dblTotalCredit += dblCredit

                End If

                intRow += 1

                dgLedgerSummary.Rows.Add(1)

                dgLedgerSummary.Item(0, intRow - 1).Value = dtbMonthData.Rows(intX)("MonthCode")
                dgLedgerSummary.Item(1, intRow - 1).Value = dtbMonthData.Rows(intX)("MonthName")
                dgLedgerSummary.Item(2, intRow - 1).Value = Format(dblDebit, "#00.00")
                dgLedgerSummary.Item(3, intRow - 1).Value = Format(dblCredit, "#00.00")
                dgLedgerSummary.Item(4, intRow - 1).Value = Format(System.Math.Abs(dblTotalDebit - dblTotalCredit), "#00.00")
                dgLedgerSummary.Item(5, intRow - 1).Value = IIf(dblTotalDebit - dblTotalCredit < 0, "Cr", IIf(dblTotalDebit - dblTotalCredit > 0, "Dr", ""))

            Next

            dblClosingBalance = dblTotalDebit - dblTotalCredit

            Call FillAccountLedgerDetail()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Get Selected Account "

    Private Function GetSelectedAccount() As Long
        Dim strAccountName As String
        Dim strMobileName As String = String.Empty

        Try
            intSelectedAccountCode = dgAccount.Item(0, dgAccount.CurrentRow.Index).Value

            oAccountEnt = oAccountData.SelectSingleRecord(intSelectedAccountCode)
            If oAccountEnt IsNot Nothing Then
                strAccountName = oAccountEnt.Name
                If oAccountEnt.MasterTypeCode = AccountType.Customer Then
                    oCustomerEnt = oCustomerData.SelectSingleRecord(intSelectedAccountCode)
                    If oCustomerEnt IsNot Nothing Then
                        strMobileName = oCustomerEnt.MobileNo
                    End If
                ElseIf oAccountEnt.MasterTypeCode = AccountType.Supplier Then
                    oSupplierEnt = oSupplierData.SelectSingleRecord(intSelectedAccountCode)
                    If oSupplierEnt IsNot Nothing Then
                        strMobileName = oSupplierEnt.MobileNo
                    End If
                Else
                    strMobileName = String.Empty
                End If
            Else
                strAccountName = ""
            End If


            lblAccountSummary.Text = " " & oAccountEnt.Name & IIf(strMobileName <> String.Empty, " | Mobile No : " & strMobileName, "")
            lblAccountDetail.Text = " " & oAccountEnt.Name & IIf(strMobileName <> String.Empty, "  | Mobile No : " & strMobileName, "")

        Catch objEx As Exception
            Throw objEx
        End Try
    End Function

#End Region

    Private Sub dgAccount_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgAccount.CellDoubleClick
        Call GetSelectedAccount()
        Call FillAccountLedgerData(intSelectedAccountCode)
    End Sub

    Private Sub dgAccount_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgAccount.KeyDown
        If e.KeyCode = Keys.Enter Then
            pnlAccountDetail.Visible = True
            pnlAccountDetail.BringToFront()

            Call GetSelectedAccount()
            Call FillAccountLedgerData(intSelectedAccountCode)

        End If

    End Sub

#Region " Fill Account Ledger Detail "

    Private Sub FillAccountLedgerDetail()

        Dim intLoop As Integer
        Dim dblRunningBalance As Double

        Dim dblDebitTotal As Double
        Dim dblCreditTotal As Double
        Dim strCrDr As String = String.Empty
        Try
            dgAccountDetail.RowCount = 0
            dgAccountDetail.Rows.Clear()


            If dtbAccountLedgerData.Rows.Count > 0 Then
                Dim dcRunningBalance As DataColumn
                dcRunningBalance = New DataColumn("RunnigBalance", GetType(Int32))
                dtbAccountLedgerData.Columns.Add(dcRunningBalance)

                dgAccountDetail.Rows.Add(dtbAccountLedgerData.Rows.Count)

                For intLoop = 0 To dtbAccountLedgerData.Rows.Count - 1

                    dgAccountDetail.Item(Const_LedgerDetail_HeaderCode, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("HeaderCode")
                    dgAccountDetail.Item(Const_LedgerDetail_VoucherTypeCode, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("VoucherTypeCode")
                    dgAccountDetail.Item(Const_LedgerDetail_Date, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("DocumentDate")
                    dgAccountDetail.Item(Const_LedgerDetail_VoucherType, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("VoucherTypeName")
                    dgAccountDetail.Item(Const_LedgerDetail_DocumentNo, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("DocumentNo")
                    dgAccountDetail.Item(Const_LedgerDetail_Debit, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Debit")
                    dgAccountDetail.Item(Const_LedgerDetail_Credit, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Credit")
                    dgAccountDetail.Item(Const_LedgerDetail_AgainstAccount, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("AgainstAccountName")

                    dblDebitTotal += dtbAccountLedgerData.Rows(intLoop)("Debit")
                    dblCreditTotal += dtbAccountLedgerData.Rows(intLoop)("Credit")

                    dblRunningBalance += dtbAccountLedgerData.Rows(intLoop)("Credit") - dtbAccountLedgerData.Rows(intLoop)("Debit")

                    dgAccountDetail.Item(Const_LedgerDetail_Balance, intLoop).Value = Format(Math.Abs(dblRunningBalance), "#0.00")

                    strCrDr = IIf(dblRunningBalance > 0, "Cr.", "Dr.")
                    dgAccountDetail.Item(Const_LedgerDetail_DRCR, intLoop).Value = strCrDr
                    dgAccountDetail.Item(Const_LedgerDetail_NOTES, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Notes")

                    dgAccountDetail.Rows(intLoop).Selected = False

                    dtbAccountLedgerData.Rows(intLoop).Item("RunnigBalance") = dblRunningBalance

                Next

            End If

            'Account Summary
            dgAccountSummary.Columns(Const_LedgerDetail_Debit - 2).HeaderText = FormatNumber(Math.Abs(dblDebitTotal), 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault)
            dgAccountSummary.Columns(Const_LedgerDetail_Credit - 2).HeaderText = FormatNumber(Math.Abs(dblCreditTotal), 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault)
            dgAccountSummary.Columns(Const_LedgerDetail_Balance - 2).HeaderText = FormatNumber(Math.Abs(dblRunningBalance), 2, TriState.UseDefault, TriState.UseDefault, TriState.UseDefault)
            dgAccountSummary.Columns(Const_LedgerDetail_DRCR - 2).HeaderText = strCrDr

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

    Private Sub cmbAccountType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbAccountType.SelectedIndexChanged
        Dim intLoop As Integer

        Try

            Select Case cmbAccountType.SelectedIndex
                Case AccountType.Customer
                    strFilter = "MasterTypeCode = " & cmbAccountType.SelectedIndex
                Case AccountType.Supplier
                    strFilter = "MasterTypeCode = " & cmbAccountType.SelectedIndex
                Case AccountType.GeneralAccount
                    strFilter = "MasterTypeCode = " & cmbAccountType.SelectedIndex
                Case AccountType.Bank
                    strFilter = "MasterTypeCode = " & cmbAccountType.SelectedIndex
                Case AccountType.Cash
                    strFilter = "MasterTypeCode = " & cmbAccountType.SelectedIndex
                Case Else
                    strFilter = "1=1"

            End Select

            drAccountData = dtbAccount.Select(strFilter)

            If UBound(drAccountData) >= 0 Then
                dgAccount.RowCount = 0
                dgAccount.Rows.Clear()

                dgAccount.Rows.Add(UBound(drAccountData) + 1)
                For intLoop = 0 To (drAccountData.Length - 1)

                    dgAccount.Item(0, intLoop).Value = drAccountData(intLoop)("AccountCode")
                    dgAccount.Item(1, intLoop).Value = drAccountData(intLoop)("AccountName")

                Next

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtAccountSearch_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountSearch.TextChanged

        Dim strSearchText As String = ""
        Dim intLoop As Integer

        If txtAccountSearch.Text <> "" Then
            strSearchText = txtAccountSearch.Text.ToString.Trim

            strFilter = "AccountName Like '%" & strSearchText & "%'"

            drAccountData = dtbAccount.Select(strFilter)

            If UBound(drAccountData) >= 0 Then
                dgAccount.RowCount = 0
                dgAccount.Rows.Clear()

                dgAccount.Rows.Add(UBound(drAccountData) + 1)
                For intLoop = 0 To (drAccountData.Length - 1)

                    dgAccount.Item(0, intLoop).Value = drAccountData(intLoop)("AccountCode")
                    dgAccount.Item(1, intLoop).Value = drAccountData(intLoop)("AccountName")

                Next

            End If

        Else
            strFilter = "1 = 1"
            drAccountData = dtbAccount.Select(strFilter)

            If UBound(drAccountData) >= 0 Then
                dgAccount.RowCount = 0
                dgAccount.Rows.Clear()

                dgAccount.Rows.Add(UBound(drAccountData) + 1)
                For intLoop = 0 To (drAccountData.Length - 1)

                    dgAccount.Item(0, intLoop).Value = drAccountData(intLoop)("AccountCode")
                    dgAccount.Item(1, intLoop).Value = drAccountData(intLoop)("AccountName")

                Next

            End If

        End If
    End Sub


#Region " Help Button Click "

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Company Help"

    End Sub

#End Region

#Region " Search Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtCompany.Text = r(1)
        txtCompany.Tag = r(0)

        Call FillAccountLedgerData(intSelectedAccountCode)

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        pnlHelpGrid.Visible = False

        txtCompany.Tag = 0
        txtCompany.Text = ""

        Call FillAccountLedgerData(intSelectedAccountCode)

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

                'Case CONST_VOUCHERTYPE_PURCHASE
                '    Dim frm As New frmNewPurchase(intSelectedTransactionCode)
                '    frm.Show()


                'Case CONST_VOUCHERTYPE_PURCHASE_ILLEGAL
                '    Dim frm As New frmPurchase(intSelectedTransactionCode)
                '    frm.Show()

                'Case CONST_VOUCHERTYPE_SALES_RETAIL

                '    Dim frm As New frmWholeSales(intSelectedTransactionCode, btyEntryType)
                '    frm.Show()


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
                Case CONST_VOUCHERTYPE_SALES_TAX
                    Dim frm As New frmSalesBarcode(intSelectedTransactionCode, CONST_ENTRYTYPE_LEGAL)
                    frm.Show()
                Case CONST_VOUCHERTYPE_WHOLESALES_RETAIL
                    If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
                        Dim frm As New frmTax(intSelectedTransactionCode)
                        frm.Show()
                    ElseIf intParaValue = CONST_BUSINESSTYPE_OTHER Then
                        Dim frm As New frmSmallbill(intSelectedTransactionCode)
                        frm.Show() 
                    Else
                        Dim frm As New frmWholeSales(intSelectedTransactionCode)
                        frm.Show()
                    End If

                Case CONST_VOUCHERTYPE_WHOLESALES_TAX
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
                        Dim frm As New frmWholeSales(intSelectedTransactionCode)
                        frm.Show()
                    End If
                   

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

    Private Sub btnPrintDetail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintDetail.Click
        Call PrintAccountStatement()
    End Sub

#Region " Print Account Statement "

    Private Sub PrintAccountStatement()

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

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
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

    Private Sub dgAccountDetail_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgAccountDetail.SelectionChanged
        'lblInstructions.Text = dgAccountDetail.Item(Const_LedgerDetail_NOTES, dgAccountDetail.CurrentRow.Index).Value
        'If dgAccountDetail.CurrentRow.Index > 0 Then
        dgAccountSummary.Columns(Const_LedgerDetail_Date).HeaderText = dgAccountDetail.Item(Const_LedgerDetail_NOTES, dgAccountDetail.CurrentRow.Index).Value
        'End If

    End Sub

    Private Sub chkShowAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkShowAll.CheckedChanged
        If Not bolFormLoad Then


            If chkShowAll.Checked Then
                dtbAccount = oAccountData.SelectAllARAPAccounts(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            Else
                dtbAccount = oAccountData.SelectAccountsWithNetLedgerForAccountInquiry(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            End If

            If dgAccount.Rows.Count > 0 Then
                dgAccount.RowCount = 0
                dgAccount.Rows.Clear()
            End If


            If dtbAccount.Rows.Count > 0 Then
                dgAccount.Rows.Add(dtbAccount.Rows.Count)
                For intLoop As Integer = 0 To dtbAccount.Rows.Count - 1
                    dgAccount.Item(0, intLoop).Value = dtbAccount.Rows(intLoop)("AccountCode")
                    dgAccount.Item(1, intLoop).Value = dtbAccount.Rows(intLoop)("AccountName")
                Next
            End If
        End If
    End Sub

    'Private Sub dtpFromDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    '    If Not bolFormLoad Then
    '        Call FillAccountLedgerData(intSelectedAccountCode)
    '    End If
    'End Sub

    'Private Sub dtpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    '    If Not bolFormLoad Then
    '        Call FillAccountLedgerData(intSelectedAccountCode)
    '    End If
    'End Sub

    Private Sub btnPrintDebitCreditNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintDebitCreditNote.Click
        Dim strSql As String
        Dim dtbDrCrNote As New DataTable
        Dim oGetData As New Business.GetRecordSet
        Dim strAmountInWord As String

        Try
            strSql = "Select mstCompany.Name as CompanyName, " & _
                     "       mstCompany.Address1 As CompanyAddress1, " & _
                     "       mstCompany.Address2 As CompanyAddress2, " & _
                     "       ISNULL(CompanyCity.Name,'') As CompanyCity, " & _
                     "       mstCompany.PinCode As CompanyPinCode, " & _
                     "       mstCompany.PhoneNo As CompanyPhoneNo, " & _
                     "       mstCompany.MobileNo As CompanyMobileNo, " & _
                     "       mstCompany.EmailID As CompanyEmailID, " & _
                     "       mstCompany.WebSite As CompanyWebSite, " & _
                     "       mstAccount.Name As AccountName, " & _
                     "       mstAccount.Address1 As AccountAddress1, " & _
                     "       mstAccount.Address2 As AccountAddress2, " & _
                     "       ISNULL(AccountCity.Name,'') As AccountCity, " & _
                     "       mstAccount.PhoneNo As AccountPhoneNo, " & _
                     "       mstAccount.MobileNo As AccountMobileNo, " & _
                     "       CONVERT(Decimal(15, 2), " & dblClosingBalance & ") As NetLedger " & _
                     "FROM   mstCompany " & _
                     "       LEFT JOIN mstAccount On mstAccount.Code = " & intSelectedAccountCode & " " & _
                     "       LEFT JOIN mstCity CompanyCity On mstCompany.CityCode = CompanyCity.Code " & _
                     "       LEFT JOIN mstCity AccountCity On mstAccount.CityCode = AccountCity.Code " & _
                     "WHERE  mstCompany.Code = " & ObjInfoCtl.CompanyCode

            dtbDrCrNote = oGetData.OpenRecordSet(strSql)

            Dim ShowViewer As New frmReportViewer

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "VOUCHER_PRINT_DRCR_NOTE.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_PRINT_DRCR_NOTE.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "VOUCHER_PRINT_DRCR_NOTE.rdlc"
            End If

            'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_PRINT_DRCR_NOTE.rdlc"

            strAmountInWord = oGetData.AmtInWord(dtbDrCrNote.Rows(0)("NetLedger"))

            Dim p As ReportParameter() = New ReportParameter(0) {}
            p(0) = New ReportParameter("AmountInWord", strAmountInWord)

            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_VOUCHER_PRINT_DRCR_NOTE", dtbDrCrNote))
            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.Show()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub dtpFromDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpFromDate.Validated
        If Not bolFormLoad Then
            Call FillAccountLedgerData(intSelectedAccountCode)
        End If
    End Sub

    Private Sub dtpToDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpToDate.Validated
        If Not bolFormLoad Then
            Call FillAccountLedgerData(intSelectedAccountCode)
        End If
    End Sub

End Class