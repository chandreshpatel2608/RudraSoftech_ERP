#Region " Imports "

Imports Business

#End Region

Public Class frmMonthlyView
    Inherits frmParent

    Dim oGetRecordSet As New Business.GetRecordSet
    Dim dtbMonthData As New DataTable
    Dim btyEntryType As Byte
    Dim _drillDownCode As Integer

    Public Sub New(ByVal drillDownCode As Integer, ByVal intPassEntryType As Byte)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        _drillDownCode = drillDownCode
        btyEntryType = intPassEntryType
        ' Add any initialization after the InitializeComponent() call.
    End Sub

#Region " Form Load "
    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim strSql As String
        Dim oAccountEnt As New Entities.Account
        Dim oAccountData As New Business.Account

        Try

            oAccountEnt = oAccountData.SelectSingleRecord(_drillDownCode)
            If oAccountEnt IsNot Nothing Then
                lblLedgerName.Text = oAccountEnt.Name
            End If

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

            Call FillAccountLedgerData(_drillDownCode)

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
            Call FillAccountLedgerData(_drillDownCode)
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            Call FillAccountLedgerData(_drillDownCode)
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
            Me.BackColor = Drawing.Color.LightGray
            btyEntryType = btyPassEntryType

        Else
            Me.BackColor = Drawing.Color.RosyBrown
            btyEntryType = btyPassEntryType

        End If
    End Sub
#End Region

#Region " Fill Account Ledger Data "
    Private Sub FillAccountLedgerData(ByVal intPassAccountCode As String)

        Dim strSql As String

        Dim dblClosingBalance As Double
        Dim dblTotalCredit As Double
        Dim dblTotalDebit As Double

        Dim intX As Integer

        Dim drAccountLedgerData As DataRow()

        Dim dblDebit As Double
        Dim dblCredit As Double
        Dim intLoopMonth As Integer
        Dim intRow As Integer

        Dim dtbAccountLedgerData As DataTable
        Dim strFilter As String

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
                     "          '' AS Notes " & _
                     "FROM      stmLedger " & _
                     "          LEFT JOIN stmVoucherType ON stmLedger.VoucherTypeCode = stmVoucherType.Code And stmLedger.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                     "WHERE     stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & "  " & _
                     "          AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "          AND stmLedger.Amount <> 0 " & _
                     "          AND stmLedger.CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
                     "          AND stmLedger.DocumentDate BETWEEN  '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' AND '" & Format(ObjInfoCtl.datYearEndDate, "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode =  " & intPassAccountCode & " " & _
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
                     "          '' AS Notes " & _
                     "FROM      stmLedger " & _
                     "          LEFT JOIN stmVoucherType ON stmLedger.VoucherTypeCode = stmVoucherType.Code And stmLedger.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                     "WHERE     stmLedger.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                     "          AND stmLedger.CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
                     "          AND stmLedger.Amount <> 0 " & _
                     "          AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "          AND stmLedger.DocumentDate = '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode =  " & intPassAccountCode & " " & _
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
                     "          '' AS Notes " & _
                     "FROM      stmLedgerDuplicate " & _
                     "          LEFT JOIN stmVoucherType ON stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmLedgerDuplicate.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                     "WHERE     1 = " & btyEntryType & " " & _
                     "          AND stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & "  " & _
                     "          AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "          AND stmLedgerDuplicate.Amount <> 0 " & _
                     "          AND stmLedgerDuplicate.CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
                     "          AND stmLedgerDuplicate.DocumentDate BETWEEN  '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' AND '" & Format(ObjInfoCtl.datYearEndDate, "yyyy-MM-dd") & "' " & _
                     "          AND stmLedgerDuplicate.AccountCode =  " & intPassAccountCode & " " & _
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
                     "          '' AS Notes " & _
                     "FROM      stmLedgerDuplicate " & _
                     "          LEFT JOIN stmVoucherType ON stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmLedgerDuplicate.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                     "WHERE     1 = " & btyEntryType & " " & _
                     "          AND stmLedgerDuplicate.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                     "          AND stmLedgerDuplicate.CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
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

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

End Class