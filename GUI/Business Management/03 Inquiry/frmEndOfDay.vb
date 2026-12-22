#Region " Imports "

Imports Business
Imports Entities
Imports System.IO
Imports System.ComponentModel
Imports Microsoft.Reporting.WinForms
'Imports Microsoft.Office.Interop.Outlook

#End Region

Public Class frmEndOfDay

    Inherits frmParent

#Region " Private Properties & Objects"

    Dim btyEntryType As Byte

    Dim oGetRecordSet As New Business.GetRecordSet
    Dim dtbCompany As DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company


    Dim dblRunningBalance As Double
    Dim dblOpeningBalance As Double
    Dim dblNetBalance As Double

    Dim dtbAccountLedgerData As New DataTable
    Dim dtbAccountOpeningLedgerData As New DataTable
    Dim strSql As String
    Dim intColCount As Integer

    Dim dtbSalesCashData As New DataTable
    Dim dtbCashTransaction As New DataTable
    Dim dtbBankBalance As New DataTable
    Dim dtbPurchase As New DataTable
    Dim dtbSalesManWiseSales As New DataTable

    Dim OAccountSetupData As New Business.AccountSetup

    Dim intCashAccount As Integer
    Dim strCompanyCode As String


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

    Private Sub frmEndOfDay_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

    End Sub

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            dtbCompany = oCompanyData.SelectAllRecord()
            Call ResetControl()

        Catch ex As System.Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            oCompanyEnt = oCompanyData.SelectSingleRecord(txtCompany.Tag)

            .txtSalesCard.Text = Format(0, "#0.00")
            .txtSalesCash.Text = Format(0, "#0.00")
            .txtSalesCredit.Text = Format(0, "#0.00")

            .txtPurchaseCash.Text = Format(0, "#0.00")
            .txtPurchaseCredit.Text = Format(0, "#0.00")

            .txtPurchaseReturnCash.Text = Format(0, "#0.00")
            .txtPurchaseReturnCredit.Text = Format(0, "#0.00")

            .txtNetPurchaseCash.Text = Format(0, "#0.00")
            .txtNetPurchaseCredit.Text = Format(0, "#0.00")

            .dtbEndOfDayDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .dgBankDetail.RowCount = 0
            .dgBankDetail.Rows.Clear()

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
            Call GetDetails()
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            Call GetDetails()
        End If
    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.pnlHeader.BackColor = Drawing.Color.LightGray
            Me.TabPage1.BackColor = Drawing.Color.LightGray
            Me.TabPage2.BackColor = Drawing.Color.LightGray
            Me.TabPage3.BackColor = Drawing.Color.LightGray
            Me.TabPage4.BackColor = Drawing.Color.LightGray


            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlHeader.BackColor = Drawing.Color.RosyBrown
            Me.TabPage1.BackColor = Drawing.Color.RosyBrown
            Me.TabPage2.BackColor = Drawing.Color.RosyBrown
            Me.TabPage3.BackColor = Drawing.Color.RosyBrown
            Me.TabPage4.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Get End Of Day Details Click "

    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click

        Call GetDetails()

    End Sub

#End Region

#Region " Get Details "

    Private Sub GetDetails()

        Try

            If txtCompany.Tag = 0 Then
                strCompanyCode = "Select Code From mstCompany"
            Else
                strCompanyCode = txtCompany.Tag
            End If


            Call FillSalesDetail()
            Call FillCashLedgerData()
            Call FillSalesManWiseSales()
            Call FillBankDetail()
            Call FillPurchaseDetail()


        Catch ex As System.Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Exit Button "
    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Help Close "


    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        txtCompany.Tag = 0
        txtCompany.Text = ""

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

        dtbEndOfDayDate.Focus()

        pnlHelpGrid.Visible = False

    End Sub
#End Region

#Region " Button Print "

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Call PrintEndOfDay()
    End Sub

#End Region

#Region " Print End Of Day "

    Private Sub PrintEndOfDay()

        Dim ShowViewer As New frmReportViewer
        Dim dtbReportData As New DataTable

        Dim dblCashSales As Double
        Dim dblCardSales As Double
        Dim dblCreditSales As Double

        Dim dblCashOpening As Double
        Dim dblCashClosing As Double

        Try

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "EndOfDay.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "EndOfDay.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "EndOfDay.rdlc"
            End If
            'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "EndOfDay.rdlc"


            Dim p As ReportParameter()
            p = New ReportParameter(7) {}

            dblCashSales = CDbl(txtSalesCash.Text)
            dblCardSales = CDbl(txtSalesCard.Text)
            dblCreditSales = CDbl(txtSalesCredit.Text)

            dblCashOpening = dgOpeningBalance.Columns(Const_LedgerDetail_Balance).HeaderText
            dblCashClosing = dgNetBalance.Columns(Const_LedgerDetail_Balance).HeaderText

            p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
            p(1) = New ReportParameter("DocumentDate", Format(CDate(dtbEndOfDayDate.Text), "dd-MM-yyyy"))

            p(2) = New ReportParameter("CashOpeningBalance", Math.Abs(dblCashOpening))
            p(3) = New ReportParameter("CashCurrentBalance", Math.Abs(dblRunningBalance))
            p(4) = New ReportParameter("CashNetBalance", Math.Abs(dblCashClosing))

            p(5) = New ReportParameter("CashOpeningBalanceDrCr", dgOpeningBalance.Columns(Const_LedgerDetail_DRCR).HeaderText)
            p(6) = New ReportParameter("CashCurrentBalanceDrCr", dgCurrentBalance.Columns(Const_LedgerDetail_DRCR).HeaderText)
            p(7) = New ReportParameter("CashNetBalanceDrCr", dgNetBalance.Columns(Const_LedgerDetail_DRCR).HeaderText)

            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_END_OF_DAY_SALES", dtbSalesCashData))
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_END_OF_DAY_SALESMAN_WISE_SALES", dtbSalesManWiseSales))
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_END_OF_DAY_PURCHASE", dtbPurchase))
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_END_OF_DAY_CASH", dtbAccountLedgerData))
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_END_OF_DAY_BANK", dtbBankBalance))

            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.Show()

        Catch ex As System.Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub dtpEndOfDayDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtbEndOfDayDate.Validated
        Call GetDetails()
    End Sub

#Region " Fill Sales Detail "
    Private Sub FillSalesDetail()

        Try

            'Get Sales Data
            strSql = "SELECT FinalSource.Code, FinalSource.DocumentDate, " & _
                     "       FinalSource.DocumentNo, " & _
                     "       FinalSource.CustomerName, " & _
                     "       SUM(FinalSource.GrossAmount) - SUM(FinalSource.SalesReturnAmount) As GrossAmount, " & _
                     "       SUM(FinalSource.DiscountAmount) As DiscountAmount, " & _
                     "       SUM(FinalSource.NetAmount) As NetAmount, " & _
                     "       SUM(FinalSource.CashSalesAmount) As CashSalesAmount, " & _
                     "       SUM(FinalSource.CardSalesAmount) As CardSalesAmount, " & _
                     "       SUM(FinalSource.CreditSalesAmount) As CreditSalesAmount " & _
                     "FROM   ("

            strSql = strSql & "SELECT tranSalesHeader.Code, tranSalesHeader.DocumentDate, " & _
                             "       tranSalesHeader.DocumentNo, " & _
                             "       tranSalesHeader.CustomerName, " & _
                             "       tranSalesHeader.GrossAmount, " & _
                             "       tranSalesHeader.SalesReturnAmount, " & _
                             "       tranSalesHeader.DiscountAmount, " & _
                             "       tranSalesHeader.ReceivedAmount As CashSalesAmount, " & _
                             "       tranSalesHeader.ReceivedAmountCard As CardSalesAmount, " & _
                             "       tranSalesHeader.OutStandingAmount As CreditSalesAmount, " & _
                             "       tranSalesHeader.NetAmount As NetAmount " & _
                             "FROM   tranSalesHeader " & _
                             "WHERE  tranSalesHeader.CompanyCode IN ( " & strCompanyCode & ") AND " & _
                             "       tranSalesHeader.YearCode =  " & ObjInfoCtl.YearCode & " AND " & _
                             "       tranSalesHeader.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' "

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSql = strSql & " UNION ALL " & _
                                  "SELECT tranSalesHeaderI.Code, tranSalesHeaderI.DocumentDate, " & _
                                  "       tranSalesHeaderI.DocumentNo, " & _
                                  "       tranSalesHeaderI.CustomerName, " & _
                                  "       tranSalesHeaderI.GrossAmount, " & _
                                  "       tranSalesHeaderI.SalesReturnAmount, " & _
                                  "       tranSalesHeaderI.DiscountAmount, " & _
                                  "       tranSalesHeaderI.ReceivedAmount As CashSalesAmount, " & _
                                  "       tranSalesHeaderI.ReceivedAmountCard As CardSalesAmount, " & _
                                  "       tranSalesHeaderI.OutStandingAmount As CreditSalesAmount, " & _
                                  "       tranSalesHeaderI.NetAmount As NetAmount " & _
                                  "FROM   tranSalesHeaderI " & _
                                  "WHERE  tranSalesHeaderI.CompanyCode IN ( " & strCompanyCode & ") AND " & _
                                  "       tranSalesHeaderI.YearCode =  " & ObjInfoCtl.YearCode & " AND " & _
                                  "       tranSalesHeaderI.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' "

            End If

            strSql = strSql & " ) As FinalSource " & _
                              "GROUP BY FinalSource.Code, FinalSource.DocumentDate, " & _
                              "       FinalSource.DocumentNo, " & _
                              "       FinalSource.CustomerName " & _
                              "ORDER BY FinalSource.DocumentNo"

            dtbSalesCashData = oGetRecordSet.OpenRecordSet(strSql)

            If dtbSalesCashData IsNot Nothing Then

                If dtbSalesCashData.Rows.Count > 0 Then

                    intColCount = 0
                    For Each column As DataColumn In dtbSalesCashData.Columns
                        dgSalesDetail.Columns(intColCount).DataPropertyName = dtbSalesCashData.Columns(intColCount).ToString
                        intColCount += 1
                    Next

                    dgSalesDetail.DataSource = dtbSalesCashData.DefaultView

                    dgSalesDetail.Rows(0).Selected = False


                    txtSalesCash.Text = Format((From p As DataRow In dtbSalesCashData.Rows _
                                                    Select CType(p("CashSalesAmount"), Double)).Sum(), "#0.00")

                    txtSalesCard.Text = Format((From p As DataRow In dtbSalesCashData.Rows _
                                                   Select CType(p("CardSalesAmount"), Double)).Sum(), "#0.00")

                    txtSalesCredit.Text = Format((From p As DataRow In dtbSalesCashData.Rows _
                                                   Select CType(p("CreditSalesAmount"), Double)).Sum(), "#0.00")

                    txtSaleNet.Text = Format((From p As DataRow In dtbSalesCashData.Rows _
                                                   Select CType(p("NetAmount"), Double)).Sum(), "#0.00")

                    txtSalesGross.Text = Format((From p As DataRow In dtbSalesCashData.Rows _
                                                   Select CType(p("GrossAmount"), Double)).Sum(), "#0.00")

                    txtSaleDiscount.Text = Format((From p As DataRow In dtbSalesCashData.Rows _
                                                   Select CType(p("DiscountAmount"), Double)).Sum(), "#0.00")


                Else
                    txtSalesCash.Text = Format(0, "#0.00")
                    txtSalesCard.Text = Format(0, "#0.00")
                    txtSalesCredit.Text = Format(0, "#0.00")
                    txtSaleNet.Text = Format(0, "#0.00")
                    txtSalesGross.Text = Format(0, "#0.00")
                    txtSaleDiscount.Text = Format(0, "#0.00")

                End If
            Else
                txtSalesCash.Text = Format(0, "#0.00")
                txtSalesCard.Text = Format(0, "#0.00")
                txtSalesCredit.Text = Format(0, "#0.00")
                txtSaleNet.Text = Format(0, "#0.00")
                txtSalesGross.Text = Format(0, "#0.00")
                txtSaleDiscount.Text = Format(0, "#0.00")
            End If

        Catch ex As System.Exception
            Call MsgBox("Fill Sales Detail " & ex.Message)
        End Try
    End Sub
#End Region

#Region " Fill Cash Ledger Data "
    Private Sub FillCashLedgerData()

        Try

            intCashAccount = OAccountSetupData.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, ObjInfoCtl.CompanyCode)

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
                     "          AND stmLedger.DocumentDate BETWEEN  '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode = " & intCashAccount & " " & _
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
                     "          AND stmLedgerDuplicate.DocumentDate BETWEEN  '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedgerDuplicate.AccountCode =  " & intCashAccount & " " & _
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
                     "          '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' As [DocumentDate],  " & _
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
                     "          AND stmLedger.AccountCode = " & intCashAccount & " " & _
                     " UNION ALL " & _
                      "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' As [DocumentDate],  " & _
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
                     "          AND stmLedger.DocumentDate < '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedger.AccountCode = " & intCashAccount & " " & _
                     "UNION ALL " & _
                     "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' As [DocumentDate],  " & _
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
                     "          AND stmLedgerDuplicate.AccountCode =  " & intCashAccount & " " & _
                     " UNION ALL " & _
                     "SELECT    0 As [HeaderCode],  " & _
                     "          0 As [VoucherTypeCode],  " & _
                     "          '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' As [DocumentDate],  " & _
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
                     "          AND stmLedgerDuplicate.DocumentDate < '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND stmLedgerDuplicate.AccountCode =  " & intCashAccount & " " & _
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


            Call FillCashLedgerDetail()

        Catch ex As System.Exception
            Call MsgBox("Fill Cash Ledger Data " & ex.Message)
        End Try

    End Sub
#End Region

#Region " Fill Cash Ledger Detail "

    Private Sub FillCashLedgerDetail()

        Dim intLoop As Integer
        dblRunningBalance = 0
        Dim dblCreditBalance As Double
        Dim dblDebitBalance As Double
        Dim dcRunningBalance As DataColumn = New DataColumn("RunningBalance", GetType(Double))
        Dim dcDrCr As DataColumn = New DataColumn("DrCr", GetType(String))

        Try
            dgTransactionDetail.RowCount = 0
            dgTransactionDetail.Rows.Clear()


            If dtbAccountLedgerData.Rows.Count > 0 Then

                dtbAccountLedgerData.Columns.Add(dcRunningBalance)
                dtbAccountLedgerData.Columns.Add(dcDrCr)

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
                    dblCreditBalance += dtbAccountLedgerData.Rows(intLoop)("Credit")
                    dblDebitBalance += dtbAccountLedgerData.Rows(intLoop)("Debit")
                    dblRunningBalance += dtbAccountLedgerData.Rows(intLoop)("Credit") - dtbAccountLedgerData.Rows(intLoop)("Debit")

                    dgTransactionDetail.Item(Const_LedgerDetail_Balance, intLoop).Value = Format(Math.Abs(dblRunningBalance), "#0.00")
                    dgTransactionDetail.Item(Const_LedgerDetail_DRCR, intLoop).Value = IIf(dblRunningBalance > 0, "Cr.", "Dr.")
                    dgTransactionDetail.Item(Const_LedgerDetail_NOTES, intLoop).Value = dtbAccountLedgerData.Rows(intLoop)("Notes")

                    dgTransactionDetail.Rows(intLoop).Selected = False

                    dtbAccountLedgerData.Rows(intLoop)("RunningBalance") = dblRunningBalance
                    dtbAccountLedgerData.Rows(intLoop)("DrCr") = IIf(dblRunningBalance > 0, "Cr.", "Dr.")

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


        Catch ex As System.Exception
            Call MsgBox("Fill Cash Ledger Detail " & ex.Message)
        End Try

    End Sub

#End Region

#Region " Fill SalesMan Wise Sales "

    Private Sub FillSalesManWiseSales()

        Try

            'strSql = "SELECT ISNULL(mstSalesMan.Code,0) As Code," & _
            '         "       ISNULL(mstSalesMan.SalesManCode,'') As SalesManCode, " & _
            '         "       ISNULL(mstSalesMan.Name,'')As SalesManName, " & _
            '         "       SUM((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount * -1 END) - ((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount * -1 END) * ISNULL(tranSalesHeader.DiscountPercentage,0) * 0.01)) As NetAmount, " & _
            '         "      (CASE WHEN mstSalesMan.CommissionOn = 0 THEN Round(tranSalesHeader.TotalProfitAmount * mstSalesMan.Commission * 0.01,0)ELSE Round(tranSalesHeader.NetAmount * mstSalesMan.Commission * 0.01,0)END) As CommissionAmount, " & _
            '         "      ISNULL((SELECT SUM((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Quantity * mstTagItem.SalesManCommission ELSE tranSalesDetail.Quantity*-1* mstTagItem.SalesManCommission END)) " & _
            '         "              FROM   tranSalesDetail " & _
            '         "                      LEFT JOIN mstTagItem On tranSalesDetail.TagITemCode = mstTagItem.Code " & _
            '         "              WHERE  tranSalesDetail.HeaderCode = tranSalesHeader.Code And tranSalesDetail.SalesManCode= mstSalesMan.Code),0) As ItemCommission " & _
            '         "FROM  tranSalesDetail " & _
            '         "      Left Join tranSalesHeader on tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
            '         "      Left Join mstSalesMan on tranSalesDetail.SalesManCode= mstSalesMan.Code " & _
            '         "WHERE tranSalesHeader.DocumentDate = '" & Format(dtpEndOfDayDate.Value, "yyyy-MM-dd") & "' " & _
            '         "GROUP BY mstSalesMan.Code, mstSalesMan.SalesManCode, mstSalesMan.Name,mstSalesMan.CommissionOn,tranSalesHeader.TotalProfitAmount,mstSalesMan.Commission,tranSalesHeader.NetAmount,tranSalesHeader.Code "

            'If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then

            '    strSql = strSql & " UNION ALL " & _
            '                      "SELECT ISNULL(mstSalesMan.Code,0) As Code," & _
            '                     "       ISNULL(mstSalesMan.SalesManCode,'') As SalesManCode, " & _
            '                     "       ISNULL(mstSalesMan.Name,'')As SalesManName, " & _
            '                     "       SUM((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Amount ELSE tranSalesDetailI.Amount * -1 END) - ((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Amount ELSE tranSalesDetailI.Amount * -1 END) * ISNULL(tranSalesHeaderI.DiscountPercentage,0) * 0.01)) As NetAmount, " & _
            '                     "      (CASE WHEN mstSalesMan.CommissionOn = 0 THEN Round(tranSalesHeaderI.TotalProfitAmount * mstSalesMan.Commission * 0.01,0)ELSE Round(tranSalesHeaderI.NetAmount * mstSalesMan.Commission * 0.01,0)END) As CommissionAmount, " & _
            '                     "      ISNULL((SELECT SUM((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Quantity * mstTagItem.SalesManCommission ELSE tranSalesDetailI.Quantity*-1* mstTagItem.SalesManCommission END)) " & _
            '                     "              FROM   tranSalesDetailI " & _
            '                     "              LEFT JOIN mstTagItem On tranSalesDetailI.TagITemCode = mstTagItem.Code " & _
            '                     "              WHERE  tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code And tranSalesDetailI.SalesManCode= mstSalesMan.Code),0) As ItemCommission " & _
            '                     "FROM  tranSalesDetailI " & _
            '                     "      Left Join tranSalesHeaderI on tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code " & _
            '                     "      Left Join mstSalesMan on tranSalesDetailI.SalesManCode= mstSalesMan.Code " & _
            '                     "WHERE tranSalesHeaderI.DocumentDate = '" & Format(dtpEndOfDayDate.Value, "yyyy-MM-dd") & "' " & _
            '                     "GROUP BY mstSalesMan.Code, mstSalesman.SalesManCode, mstSalesMan.Name,mstSalesMan.CommissionOn,tranSalesHeaderI.TotalProfitAmount,mstSalesMan.Commission,tranSalesHeaderI.NetAmount,tranSalesHeaderI.Code "
            'End If


            strSql = "SELECT    FINALSOURCE.SalesManCode, " & _
                     "          FINALSOURCE.SalesManShortName, " & _
                     "          FINALSOURCE.SalesManName, " & _
                     "          SUM(Round(Round(FINALSOURCE.Amount - (FINALSOURCE.Amount * FINALSOURCE.DiscountPercentage * 0.01),2),0)) AS Amount, " & _
                     "          SUM(Round(Round(FINALSOURCE.CommissionAmount - (FINALSOURCE.CommissionAmount * FINALSOURCE.DiscountPercentage * 0.01) ,2),2)) As CommissionAmount, " & _
                     "          SUM(Round(ROUND(FINALSOURCE.ItemCommission - (FINALSOURCE.ItemCommission * FINALSOURCE.DiscountPercentage * 0.01),2),2)) As ItemCommission " & _
                     "FROM      ( " & _
                     "          SELECT	tranSalesHeader.Code, " & _
                     "                  tranSalesHeader.DocumentDate, " & _
                     "                  tranSalesHeader.DocumentNo, " & _
                     "                  tranSalesDetail.SalesManCode, " & _
                     "                  ISNULL(mstSalesMan.SalesManCode,'') As SalesManShortName, " & _
                     "                  ISNULL(mstSalesMan.Name,'') As SalesManName, " & _
                     "                  ISNULL(mstSalesMan.Commission,0) AS CommissionPercentage, " & _
                     "                  (CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount*-1 END) As Amount, " & _
                     "                  ISNULL((CASE WHEN mstSalesMan.CommissionOn = 0 THEN  " & _
                     "                                  Round((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.ProfitAmount ELSE tranSalesDetail.ProfitAmount * -1 END) * mstSalesMan.Commission * 0.01,2)  " & _
                     "                              ELSE  " & _
                     "                                  Round((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount * -1 END) * mstSalesMan.Commission * 0.01,2)  " & _
                     "                  END),0) As CommissionAmount, " & _
                     "                  ISNULL((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN  " & _
                     "                                      tranSalesDetail.Quantity * ISNULL(mstTagItem.SalesManCommission,0)  " & _
                     "                               ELSE tranSalesDetail.Quantity*-1* ISNULL(mstTagItem.SalesManCommission,0)  " & _
                     "                          End) " & _
                     "                  ,0) As ItemCommission, " & _
                     "                  tranSalesHeader.DiscountPercentage " & _
                     "          FROM    tranSalesDetail " & _
                     "                  LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                     "                  LEFT JOIN mstSalesMan On tranSalesDetail.SalesManCode = mstSalesMan.Code " & _
                     "                  LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                     "                  LEFT JOIN mstTagItem On tranSalesDetail.TagItemCode = mstTagitem.Code " & _
                     "                  LEFT JOIN mstItem On tranSalesDetail.ItemCode = mstItem.Code " & _
                     "          WHERE   tranSalesHeader.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' AND " & _
                     "                  tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                     " UNION  ALL " & _
                     "          SELECT	tranSalesHeaderI.Code, " & _
                     "                  tranSalesHeaderI.DocumentDate, " & _
                     "                  tranSalesHeaderI.DocumentNo, " & _
                     "                  tranSalesDetailI.SalesManCode, " & _
                     "                  ISNULL(mstSalesMan.SalesManCode,'') As SalesManShortName,  " & _
                     "                  ISNULL(mstSalesMan.Name,'') As SalesManName, " & _
                     "                  ISNULL(mstSalesMan.Commission,0) AS CommissionPercentage, " & _
                     "                  (CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Amount ELSE tranSalesDetailI.Amount*-1 END) As Amount, " & _
                     "                  ISNULL((CASE WHEN mstSalesMan.CommissionOn = 0 THEN  " & _
                     "                  Round((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.ProfitAmount ELSE tranSalesDetailI.ProfitAmount * -1 END) * mstSalesMan.Commission * 0.01,2)  " & _
                     "                          ELSE   " & _
                     "                              Round((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Amount ELSE tranSalesDetailI.Amount * -1 END) * mstSalesMan.Commission * 0.01,2)  " & _
                     "                  END),0) As CommissionAmount, " & _
                     "                  ISNULL((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN  " & _
                     "                                      tranSalesDetailI.Quantity * ISNULL(mstTagItem.SalesManCommission, 0) " & _
                     "                              ELSE tranSalesDetailI.Quantity*-1* ISNULL(mstTagItem.SalesManCommission,0)  " & _
                     "                  End),0) As ItemCommission, " & _
                     "                  tranSalesHeaderI.DiscountPercentage " & _
                     "          FROM	tranSalesDetailI  " & _
                     "                  LEFT JOIN tranSalesHeaderI On tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code  " & _
                     "                  LEFT JOIN mstSalesMan On tranSalesDetailI.SalesManCode = mstSalesMan.Code " & _
                     "                  LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                     "                  LEFT JOIN mstTagItem On tranSalesDetailI.TagItemCode = mstTagitem.Code " & _
                     "                  LEFT JOIN mstItem On tranSalesDetailI.ItemCode = mstItem.Code " & _
                     "          WHERE   1 = " & btyEntryType & " AND " & _
                     "                  tranSalesHeaderI.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' AND  " & _
                     "                  tranSalesHeaderI.CompanyCode = " & txtCompany.Tag & " " & _
                     "          ) As FINALSOURCE " & _
                     "GROUP BY  FINALSOURCE.SalesManCode, " & _
                     "          FINALSOURCE.SalesManShortName, " & _
                     "          FINALSOURCE.SalesManName " & _
                     "ORDER BY  FINALSOURCE.SalesManShortName"

            dtbSalesManWiseSales = oGetRecordSet.OpenRecordSet(strSql)

            If dtbSalesManWiseSales.Rows.Count > 0 Then
                intColCount = 0
                For Each column As DataColumn In dtbSalesManWiseSales.Columns
                    dgSalesManWiseSales.Columns(intColCount).DataPropertyName = dtbSalesManWiseSales.Columns(intColCount).ToString
                    intColCount += 1
                Next

                dgSalesManWiseSales.DataSource = dtbSalesManWiseSales.DefaultView

            End If
        Catch ex As System.Exception
            Call MsgBox("Fill Sales man Wise sales " & ex.Message)
        End Try
    End Sub

#End Region

#Region " Fill Bank Detail "
    Private Sub FillBankDetail()
        Try
            'Bank Balance
            strSql = "SELECT ISNULL(mstAccount.Name,'') As Bank, " & _
                     "       ISNULL(mstBank.AccountNo,'') As AccountNo, " & _
                     "       SUM((Case When stmLedger.NTType = 1 Then stmLedger.Amount Else stmLedger.Amount * -1 End)) As Balance " & _
                     "FROM   stmLedger " & _
                     "       INNER JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code And mstAccount.MasterTypeCode = " & AccountType.Bank & " " & _
                     "       INNER JOIN mstBank On mstAccount.Code = mstBank.Code " & _
                     "WHERE  stmLedger.YearCode = " & ObjInfoCtl.YearCode & _
                     "       AND stmLedger.DocumentDate <= '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                     "       AND stmLedger.CompanyCode IN (" & strCompanyCode & ") " & _
                     "GROUP BY mstAccount.Name, mstBank.AccountNo "

            dtbBankBalance = oGetRecordSet.OpenRecordSet(strSql)

            dgBankDetail.RowCount = 0
            dgBankDetail.Rows.Clear()

            For intLoop As Integer = 0 To dtbBankBalance.Rows.Count - 1
                dgBankDetail.Rows.Add(dtbBankBalance.Rows(intLoop)("Bank"), _
                   dtbBankBalance.Rows(intLoop)("AccountNo"), _
                   Format(Math.Abs(dtbBankBalance.Rows(intLoop)("Balance")), "#0.00"), _
                   IIf(dtbBankBalance.Rows(intLoop)("Balance") > 0, "Cr.", "Dr.") _
                   )
            Next

        Catch ex As System.Exception
            Call MsgBox("Fill Bank Detail" & ex.Message)
        End Try
    End Sub
#End Region

#Region " Fill Purchase Detail "

    Private Sub FillPurchaseDetail()
        Try
            'Cash Purchase

            strSql = "SELECT ISNULL(Sum(NetAmount),0) AS NetAmount " & _
                     "FROM   tranPurchaseHeader " & _
                     "WHERE  tranPurchaseHeader.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                     "       AND tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & " " & _
                     "       AND tranPurchaseHeader.PurchaseType = " & CONST_SALESTYPE_CASH
            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSql = strSql & " UNION ALL " & _
                                  "SELECT ISNULL(Sum(NetAmount),0) AS NetAmount " & _
                                  "FROM   tranPurchaseHeader " & _
                                  "WHERE  tranPurchaseHeader.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                                  "       AND tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_ILLEGAL & "  " & _
                                  "       AND tranPurchaseHeader.PurchaseType = " & CONST_SALESTYPE_CASH
            End If


            dtbPurchase = oGetRecordSet.OpenRecordSet(strSql)

            txtPurchaseCash.Text = Format(dtbPurchase.Rows(0)("NetAmount"), "#0.00")

            'Credit Purchase
            strSql = "SELECT ISNULL(Sum(NetAmount),0) AS NetAmount " & _
                     "FROM   tranPurchaseHeader " & _
                     "WHERE  tranPurchaseHeader.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                     "       AND tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & "  " & _
                     "       AND tranPurchaseHeader.PurchaseType = " & CONST_SALESTYPE_CREDIT
            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSql = strSql & " UNION ALL " & _
                                  "SELECT ISNULL(Sum(NetAmount),0) AS NetAmount " & _
                                  "FROM   tranPurchaseHeader " & _
                                  "WHERE  tranPurchaseHeader.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                                  "       AND tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_ILLEGAL & "  " & _
                                  "       AND tranPurchaseHeader.PurchaseType = " & CONST_SALESTYPE_CREDIT
            End If

            dtbPurchase = oGetRecordSet.OpenRecordSet(strSql)

            txtPurchaseCredit.Text = Format(dtbPurchase.Rows(0)("NetAmount"), "#0.00")

            '******* Purchase Return
            'CREDIT Purchase
            Dim dtbPurchaseReturn As New DataTable
            strSql = "SELECT ISNULL(Sum(NetAmount),0) AS NetAmount " & _
                     "FROM   tranPurchaseReturnHeader " & _
                     "WHERE  tranPurchaseReturnHeader.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                     "       AND tranPurchaseReturnHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_RETURN

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSql = strSql & " UNION ALL " & _
                                  "SELECT ISNULL(Sum(NetAmount),0) AS NetAmount " & _
                                  "FROM   tranPurchaseReturnHeader " & _
                                  "WHERE  tranPurchaseReturnHeader.DocumentDate = '" & Format(CDate(dtbEndOfDayDate.Text), "yyyy-MM-dd") & "' " & _
                                  "       AND tranPurchaseReturnHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_ILLEGAL
            End If


            dtbPurchaseReturn = oGetRecordSet.OpenRecordSet(strSql)

            txtPurchaseReturnCredit.Text = Format(dtbPurchaseReturn.Rows(0)("NetAmount"), "#0.00")

            txtNetPurchaseCash.Text = Format(CDbl(txtPurchaseCash.Text) - CDbl(txtPurchaseReturnCash.Text), "#0.00")
            txtNetPurchaseCredit.Text = Format(CDbl(txtPurchaseCredit.Text) - CDbl(txtPurchaseReturnCredit.Text), "#0.00")

        Catch ex As System.Exception
            Call MsgBox("Fill Purchase Detail" & ex.Message)
        End Try
    End Sub
#End Region


    'Private Sub EmailReport()
    '    Try
    '        'Me.SendToBack()
    '        ' Export the report and get the file name.
    '        Dim reportFilename As String = ExportReport()

    '        ' Create an Outlook application object. 
    '        Dim outlookApp As New ApplicationClass()

    '        ' Create a new MailItem.
    '        Dim mailItem As MailItem = DirectCast(outlookApp.CreateItem(OlItemType.olMailItem), MailItem)

    '        ' Add attachment.
    '        mailItem.Attachments.Add(reportFilename, CInt(OlAttachmentType.olByValue), 1, reportFilename)

    '        mailItem.Send()

    '        ' Display the window.
    '        mailItem.Display(False)
    '    Catch ex As System.Exception
    '        MessageBox.Show(ex.Message, "Send email", MessageBoxButtons.OK, MessageBoxIcon.[Error])
    '    End Try
    'End Sub


    'Private Function ExportReport() As String
    '    Dim warnings As Warning()
    '    Dim streamids As String()
    '    Dim mimeType As String
    '    Dim encoding As String
    '    Dim filenameExtension As String
    '    Dim ShowViewer As New frmReportViewer

    '    Dim bytes As Byte() = ShowViewer.RViewer.LocalReport.Render("PDF", Nothing, mimeType, encoding, filenameExtension, streamids, warnings)

    '    Dim filename As String = Path.Combine(Path.GetTempPath(), Me.Text & ".pdf")
    '    Using fs As New FileStream(filename, FileMode.Create)
    '        fs.Write(bytes, 0, bytes.Length)
    '    End Using

    '    Return filename
    'End Function

End Class