#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepCashBook
    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim oCashData As New Business.CashMaster
    Dim oCashEnt As New Entities.CashMaster
    Dim dtbCash As New DataTable

    Dim dtbAccountLedgerData As DataTable
    Dim dtbAccountOpeningLedgerData As DataTable

    Dim btyEntryType As Byte

    Dim bolCompanyHelp As Boolean = False
    Dim bolCashHelp As Boolean = False
    Dim bolFormLoad As Boolean = True

    Dim dblRunningBalance As Double
    Dim dblOpeningBalance As Double
    Dim dblNetBalance As Double

#End Region

#Region " Constant For Ledger Detail Grid "

    Private Const Const_LedgerDetail_HeaderCode As Byte = 0
    Private Const Const_LedgerDetail_VoucherTypeCode As Byte = 1
    Private Const Const_LedgerDetail_Date As Byte = 2
    Private Const Const_LedgerDetail_VoucherType As Byte = 3
    Private Const Const_LedgerDetail_DocumentNo As Byte = 4
    Private Const Const_LedgerDetail_AgainstAccountName As Byte = 5
    Private Const Const_LedgerDetail_Debit As Byte = 6
    Private Const Const_LedgerDetail_Credit As Byte = 7
    Private Const Const_LedgerDetail_Balance As Byte = 8
    Private Const Const_LedgerDetail_DRCR As Byte = 9
    Private Const Const_LedgerDetail_NOTES As Byte = 10
#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            dtbCash = oCashData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

            Call ResetControl()

            If txtCompany.Tag <> 0 Then
                Call FillAccountLedgerData(txtCashAc.Tag)
            End If


            bolFormLoad = False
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
            Me.pnlHeader.BackColor = Drawing.Color.LightGray
            Me.pnlTransactionDetail.BackColor = Drawing.Color.LightGray


            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlHeader.BackColor = Drawing.Color.RosyBrown
            Me.pnlTransactionDetail.BackColor = Drawing.Color.RosyBrown


            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
          

            .txtFromDate.Text = Format(ObjInfoCtl.datYearStartDate, "dd/MM/yyyy")
            .txtToDate.Text = Format(ObjInfoCtl.datYearEndDate, "dd/MM/yyyy")
            If dtbCash.Rows.Count > 0 Then
                .txtCashAc.Tag = dtbCash.Rows(0)("CashCode")
                .txtCashAc.Text = dtbCash.Rows(0)("CashName")
            End If

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Fill Account Ledger Data "
    Private Sub FillAccountLedgerData(ByVal intPassCode As Integer)

        Dim strSql As String

        Dim strCompanyCode As String

        If txtCompany.Tag > 0 Then
            strCompanyCode = txtCompany.Tag
        Else
            strCompanyCode = " Select Code From mstCompany "
        End If


        Dim dtbMonthData As New DataTable

        Dim oGetRecordSet As New Business.GetRecordSet

        Try

            strSql = "SELECT    FinalSource.HeaderCode, " & _
                     "          FinalSource.VoucherTypeCode, " & _
                     "          FinalSource.DocumentDate, " & _
                     "          FinalSource.DocumentNo, " & _
                     "          FinalSource.AgainstAccountName, " & _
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
                     "          ISNULL(mstAccount.Name,'') as [AgainstAccountName], " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "          Month(stmLedger.DocumentDate) as [Month], " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 0 THEN stmLedger.Amount Else 0 End), 2), 0) As [Debit], " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 1 THEN stmLedger.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedger.Notes AS Notes " & _
                     "FROM      stmLedger " & _
                     "          LEFT JOIN stmVoucherType ON stmLedger.VoucherTypeCode = stmVoucherType.Code And stmLedger.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedger.AgainstAccountCode = mstAccount.Code " & _
                     "WHERE     stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & "  " & _
                     "          AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "          AND stmLedger.Amount <> 0 " & _
                     "          AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedger.DocumentDate BETWEEN  '" & Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(txtToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode = " & intPassCode & " " & _
                     "UNION ALL " & _
                     "SELECT    stmLedgerDuplicate.Headercode as [HeaderCode], " & _
                     "          stmLedgerDuplicate.VoucherTypeCode as [VoucherTypeCode], " & _
                     "          stmLedgerDuplicate.documentdate As [DocumentDate], " & _
                     "          stmLedgerDuplicate.DocumentNo as [DocumentNo], " & _
                     "          ISNULL(mstAccount.Name,'') as [AgainstAccountName], " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "          Month(stmLedgerDuplicate.DocumentDate) as [Month], " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 0 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Debit], " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 1 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedgerDuplicate.Notes AS Notes " & _
                     "FROM      stmLedgerDuplicate " & _
                     "          LEFT JOIN stmVoucherType ON stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmLedgerDuplicate.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedgerDuplicate.AgainstAccountCode = mstAccount.Code " & _
                     "WHERE     1 = " & btyEntryType & " " & _
                     "          AND stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & "  " & _
                     "          AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "          AND stmLedgerDuplicate.Amount <> 0 " & _
                     "          AND stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedgerDuplicate.DocumentDate BETWEEN  '" & Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(txtToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedgerDuplicate.AccountCode =  " & intPassCode & " " & _
                     " ) As FinalSource " & _
                     " GROUP BY FinalSource.HeaderCode, " & _
                     "          FinalSource.VoucherTypeCode, " & _
                     "          FinalSource.DocumentDate, " & _
                     "          FinalSource.DocumentNo, " & _
                     "          FinalSource.AgainstAccountName, " & _
                     "          FinalSource.VoucherTypeName, " & _
                     "          FinalSource.Month, " & _
                     "          FinalSource.Notes " & _
                     "ORDER BY FinalSource.DocumentDate, FinalSource.HeaderCode"

            dtbAccountLedgerData = oGetRecordSet.OpenRecordSet(strSql)

            strSql = "SELECT    ISNULL(SUM(FinalSource.Debit),0) As Debit, " & _
                     "          ISNULL(SUM(FinalSource.Credit),0) As Credit " & _
                     "FROM      ( " & _
                     "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & "' As [DocumentDate],  " & _
                     "          Upper('OPBAL ') As [DocumentNo],  " & _
                     "          ISNULL(mstAccount.Name,'') As AgainstAccountName, " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "          0 as [Month],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 0 THEN stmLedger.Amount Else 0 End), 2), 0) As [Debit],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 1 THEN stmLedger.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedger.Notes AS Notes " & _
                     "FROM      stmLedger " & _
                     "          LEFT JOIN stmVoucherType ON stmLedger.VoucherTypeCode = stmVoucherType.Code And stmLedger.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedger.AgainstAccountCode = mstAccount.Code " & _
                     "WHERE     stmLedger.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                     "          AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedger.Amount <> 0 " & _
                     "          AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "          AND stmLedger.DocumentDate = '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode = " & intPassCode & " " & _
                     " UNION ALL " & _
                      "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & "' As [DocumentDate],  " & _
                     "          Upper('OPBAL ') As [DocumentNo],  " & _
                     "          ISNULL(mstAccount.Name,'') As AgainstAccountName, " & _
                     "          'OPENING BALANCE' As VoucherTypeName, " & _
                     "          0 as [Month],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 0 THEN stmLedger.Amount Else 0 End), 2), 0) As [Debit],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedger.NTType = 1 THEN stmLedger.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedger.Notes AS Notes " & _
                     "FROM      stmLedger " & _
                     "          LEFT JOIN mstAccount ON stmLedger.AgainstAccountCode = mstAccount.Code " & _
                     "WHERE     stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                     "          AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedger.Amount <> 0 " & _
                     "          AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "          AND stmLedger.DocumentDate < '" & Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode = " & intPassCode & " " & _
                     "UNION ALL " & _
                     "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & "' As [DocumentDate],  " & _
                     "          Upper('OPBAL ') As [DocumentNo],  " & _
                     "          ISNULL(mstAccount.Name,'') As AgainstAccountName, " & _
                     "          ISNULL(stmVoucherType.Name,'') As VoucherTypeName, " & _
                     "          0 as [Month],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 0 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Debit],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 1 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedgerDuplicate.Notes AS Notes " & _
                     "FROM      stmLedgerDuplicate " & _
                     "          LEFT JOIN stmVoucherType ON stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmLedgerDuplicate.CompanyCode = stmVoucherType.CompanyCode " & _
                     "          LEFT JOIN mstAccount ON stmLedgerDuplicate.AgainstAccountCode = mstAccount.Code " & _
                     "WHERE     1 = " & btyEntryType & " " & _
                     "          AND stmLedgerDuplicate.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                     "          AND stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedgerDuplicate.Amount <> 0 " & _
                     "          AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "          AND stmLedgerDuplicate.DocumentDate = '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' " & _
                     "          AND stmLedgerDuplicate.AccountCode =  " & intPassCode & " " & _
                     " UNION ALL " & _
                     "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & "' As [DocumentDate],  " & _
                     "          Upper('OPBAL ') As [DocumentNo],  " & _
                     "          ISNULL(mstAccount.Name,'') As AgainstAccountName, " & _
                     "          'OPENING BALANCE' As VoucherTypeName, " & _
                     "          0 as [Month],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 0 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Debit],  " & _
                     "          ISNULL(ROUND((CASE WHEN stmLedgerDuplicate.NTType = 1 THEN stmLedgerDuplicate.Amount Else 0 End), 2), 0) As [Credit],  " & _
                     "          stmLedgerDuplicate.Notes AS Notes " & _
                     "FROM      stmLedgerDuplicate " & _
                     "          LEFT JOIN mstAccount ON stmLedgerDuplicate.AgainstAccountCode = mstAccount.Code " & _
                     "WHERE     1 = " & btyEntryType & " " & _
                     "          AND stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                     "          AND stmLedgerDuplicate.CompanyCode IN (" & strCompanyCode & ") " & _
                     "          AND stmLedgerDuplicate.Amount <> 0 " & _
                     "          AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "          AND stmLedgerDuplicate.DocumentDate < '" & Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedgerDuplicate.AccountCode =  " & intPassCode & " " & _
                      " ) As FinalSource "

            dtbAccountOpeningLedgerData = oGetRecordSet.OpenRecordSet(strSql)

            If dtbAccountOpeningLedgerData.Rows.Count > 0 Then
                If dtbAccountOpeningLedgerData.Rows(0)("Debit") > dtbAccountOpeningLedgerData.Rows(0)("Credit") Then

                    dgOpeningBalance.Columns(Const_LedgerDetail_Balance).HeaderText = Format(dtbAccountOpeningLedgerData.Rows(0)("Debit") - dtbAccountOpeningLedgerData.Rows(0)("Credit"), "#0.00")
                    dgOpeningBalance.Columns(Const_LedgerDetail_DRCR).HeaderText = "Dr."

                Else
                    dgOpeningBalance.Columns(Const_LedgerDetail_Balance).HeaderText = Format(dtbAccountOpeningLedgerData.Rows(0)("Credit") - dtbAccountOpeningLedgerData.Rows(0)("Debit"), "#0.00")
                    dgOpeningBalance.Columns(Const_LedgerDetail_DRCR).HeaderText = "Cr."
                End If
            Else
                dgOpeningBalance.Columns(Const_LedgerDetail_Balance).HeaderText = Format(0, "#0.00")
                dgOpeningBalance.Columns(Const_LedgerDetail_DRCR).HeaderText = ""
            End If

            Call FillAccountLedgerDetail()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Fill Account Ledger Detail "

    Private Sub FillAccountLedgerDetail()

        Dim intLoop As Integer
        dblRunningBalance = 0

        Try
            dgTransactionDetail.RowCount = 0
            dgTransactionDetail.Rows.Clear()


            If dtbAccountLedgerData.Rows.Count > 0 Then

                dgTransactionDetail.Rows.Add(dtbAccountLedgerData.Rows.Count)

                For intLoop = 0 To dtbAccountLedgerData.Rows.Count - 1

                    dgTransactionDetail.Item(Const_LedgerDetail_HeaderCode, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("HeaderCode")
                    dgTransactionDetail.Item(Const_LedgerDetail_VoucherTypeCode, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("VoucherTypeCode")
                    dgTransactionDetail.Item(Const_LedgerDetail_Date, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("DocumentDate")
                    dgTransactionDetail.Item(Const_LedgerDetail_VoucherType, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("VoucherTypeName")
                    dgTransactionDetail.Item(Const_LedgerDetail_DocumentNo, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("DocumentNo")
                    dgTransactionDetail.Item(Const_LedgerDetail_AgainstAccountName, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("AgainstAccountName")
                    dgTransactionDetail.Item(Const_LedgerDetail_Debit, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Debit")
                    dgTransactionDetail.Item(Const_LedgerDetail_Credit, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Credit")

                    dblRunningBalance += dtbAccountLedgerData.Rows(intLoop)("Credit") - dtbAccountLedgerData.Rows(intLoop)("Debit")

                    dgTransactionDetail.Item(Const_LedgerDetail_Balance, intLoop).Value = Format(Math.Abs(dblRunningBalance), "#0.00")
                    dgTransactionDetail.Item(Const_LedgerDetail_DRCR, intLoop).Value = IIf(dblRunningBalance > 0, "Cr.", "Dr.")
                    dgTransactionDetail.Item(Const_LedgerDetail_NOTES, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Notes")

                    dgTransactionDetail.Rows(intLoop).Selected = False

                Next

            End If

            dgCurrentBalance.Columns(Const_LedgerDetail_Balance).HeaderText = Format(Math.Abs(dblRunningBalance), "#0.00")
            dgCurrentBalance.Columns(Const_LedgerDetail_DRCR).HeaderText = IIf(dblRunningBalance > 0, "Cr.", "Dr.")



            If dgOpeningBalance.Columns(Const_LedgerDetail_DRCR).HeaderText = "Dr." Then
                dblOpeningBalance = CDbl(dgOpeningBalance.Columns(Const_LedgerDetail_Balance).HeaderText) * -1
            Else
                dblOpeningBalance = CDbl(dgOpeningBalance.Columns(Const_LedgerDetail_Balance).HeaderText)
            End If

            dblNetBalance = dblOpeningBalance + dblRunningBalance
            dgNetBalance.Columns(Const_LedgerDetail_Balance).HeaderText = Format(Math.Abs(dblNetBalance), "#0.00")
            dgNetBalance.Columns(Const_LedgerDetail_DRCR).HeaderText = IIf(dblNetBalance > 0, "Cr.", "Dr.")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Date Values  Change "

    Private Sub txtFromDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFromDate.Validated
        If Not bolFormLoad Then
            Call FillAccountLedgerData(txtCashAc.Tag)
        End If
    End Sub

    Private Sub txtToDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtToDate.Validated
        If Not bolFormLoad Then
            Call FillAccountLedgerData(txtCashAc.Tag)
        End If
    End Sub

#End Region

#Region " Help Button Click "

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
        bolCompanyHelp = True
        bolCashHelp = False
        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Company Help"

    End Sub

    Private Sub btnCashHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCashHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCompanyHelp = False
        bolCashHelp = True
        SearchControl.dtTable = dtbCash
        SearchControl.HelpField = "CashName"

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Cash Help"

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
        If bolCashHelp Then
            txtCashAc.Tag = dtbCash.Rows(0)("CashCode")
            txtCashAc.Text = dtbCash.Rows(0)("CashName")
        End If

    End Sub
#End Region

#Region " Search Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then
            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)
        End If

        If bolCashHelp Then
            txtCashAc.Tag = r(0)
            txtCashAc.Text = r(1)
        End If

        Call FillAccountLedgerData(txtCashAc.Tag)

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Button Print "

    Private Sub btnPrintDetail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintDetail.Click
        Call PrintDetail()
    End Sub

    Private Sub PrintDetail()
        Try


            If dtbAccountLedgerData IsNot Nothing Then

                If dtbAccountLedgerData.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_LEDGER_CASH_BOOKS.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_LEDGER_CASH_BOOKS.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_LEDGER_CASH_BOOKS.rdlc"
                    End If

                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_LEDGER_CASH_BOOKS.rdlc"

                    Dim p As ReportParameter() = New ReportParameter(5) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(txtFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(txtToDate.Text), "dd-MM-yyyy"))
                    p(3) = New ReportParameter("CurrentBalance", CStr(dgCurrentBalance.Columns(Const_LedgerDetail_Balance).HeaderText) & " " & CStr(dgCurrentBalance.Columns(Const_LedgerDetail_DRCR).HeaderText))
                    p(4) = New ReportParameter("OpeningBalance", CStr(dgOpeningBalance.Columns(Const_LedgerDetail_Balance).HeaderText) & " " & CStr(dgOpeningBalance.Columns(Const_LedgerDetail_DRCR).HeaderText))
                    p(5) = New ReportParameter("NetBalance", CStr(dgNetBalance.Columns(Const_LedgerDetail_Balance).HeaderText) & " " & CStr(dgNetBalance.Columns(Const_LedgerDetail_DRCR).HeaderText))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_LEDGER_CASH_BOOK", dtbAccountLedgerData))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                Me.Refresh()

                Call ResetControl()


            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region



#Region " Drill Down Voucher "

    Private Sub dgTransactionDetail_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgTransactionDetail.CellDoubleClick

        Dim intSelectedTransactionCode As Integer
        Dim intSelectedVoucherTypeCode As Integer

        Try


            intSelectedTransactionCode = dgTransactionDetail.Item(Const_LedgerDetail_HeaderCode, dgTransactionDetail.CurrentRow.Index).Value
            intSelectedVoucherTypeCode = dgTransactionDetail.Item(Const_LedgerDetail_VoucherTypeCode, dgTransactionDetail.CurrentRow.Index).Value

            Select Case intSelectedVoucherTypeCode

                Case CONST_VOUCHERTYPE_PURCHASE
                    Dim frm As New frmNewPurchase(intSelectedTransactionCode)
                    frm.Show()


                Case CONST_VOUCHERTYPE_PURCHASE_ILLEGAL
                    Dim frm As New frmNewPurchase(intSelectedTransactionCode)
                    frm.Show()

                    'Case CONST_VOUCHERTYPE_SALES_RETAIL

                    '    Dim frm As New frmSales(intSelectedTransactionCode, btyEntryType)
                    '    frm.Show()

                    'Case CONST_VOUCHERTYPE_ESTIMATE

                    '    Dim frm As New frmSales(intSelectedTransactionCode, btyEntryType)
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
                    Dim frm As New frmBankReceipt(intSelectedTransactionCode)
                    frm.Show()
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