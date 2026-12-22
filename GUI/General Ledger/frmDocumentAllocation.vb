#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmDocumentAllocation

#Region " Constant For Debit Settlement Grid "

    'Const GRID_COLUMN_DEBIT_SETTLEMENT_CODE As Byte = 0
    'Const GRID_COLUMN_DEBIT_SETTLEMENT_VOUCHERTYPE As Byte = 1
    'Const GRID_COLUMN_DEBIT_SETTLEMENT_ENTRYCODE As Byte = 2
    'Const GRID_COLUMN_DEBIT_SETTLEMENT_DATE As Byte = 3
    'Const GRID_COLUMN_DEBIT_SETTLEMENT_RECEIPTNO As Byte = 4
    'Const GRID_COLUMN_DEBIT_SETTLEMENT_NETAMOUNT As Byte = 5
    'Const GRID_COLUMN_DEBIT_SETTLEMENT_SETTLEAMOUNT As Byte = 6
    'Const GRID_COLUMN_DEBIT_SETTLEMENT_PENDING As Byte = 7

    Const GRID_DEBIT_ROW_STATUS As Byte = 0
    Const GRID_DEBIT_CODE As Byte = 1
    Const GRID_DEBIT_HEADERCODE As Byte = 2
    Const GRID_DEBIT_VOUCHERTYPECODE As Byte = 3
    Const GRID_DEBIT_DOCUMENTNO As Byte = 4
    Const GRID_DEBIT_DATE As Byte = 5
    Const GRID_DEBIT_NET_AMOUNT As Byte = 6
    Const GRID_DEBIT_RETURN_AMOUNT As Byte = 7
    Const GRID_DEBIT_SETTLE_AMOUNT As Byte = 8
    Const GRID_DEBIT_PENDING_AMOUNT As Byte = 9
    Const GRID_DEBIT_KASAR_AMOUNT As Byte = 10

#End Region

#Region " Constant For Credit Settlement Grid "

    Const GRID_COLUMN_CREDIT_SETTLEMENT_CODE As Byte = 0
    Const GRID_COLUMN_CREDIT_SETTLEMENT_VOUCHERTYPE As Byte = 1
    Const GRID_COLUMN_CREDIT_SETTLEMENT_ENTRYCODE As Byte = 2
    Const GRID_COLUMN_CREDIT_SETTLEMENT_DATE As Byte = 3
    Const GRID_COLUMN_CREDIT_SETTLEMENT_RECEIPTNO As Byte = 4
    Const GRID_COLUMN_CREDIT_SETTLEMENT_NETAMOUNT As Byte = 5
    Const GRID_COLUMN_CREDIT_SETTLEMENT_SETTLEAMOUNT As Byte = 7
    Const GRID_COLUMN_CREDIT_SETTLEMENT_PENDING As Byte = 6

  


#End Region

#Region " Private Properties & Methods "

    Dim bBlink As Boolean

    Dim bolReverseSettlementMode As Boolean = False

    Dim oSettlementData As New Business.SettlementAllocationDetail
    Dim oSettlementEnt As New Entities.SettlementAllocationDetail

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account

    Dim oAccountSetup As New Business.AccountSetup
    Dim oSalesData As New Business.SalesHeader
    Dim oOpeningBalance As New Business.OpeningBalance

    Dim oGetRecordSet As New Business.GetRecordSet

    Dim dtbCustomer As New DataTable
    Dim dtbSettlementData As New DataTable
    Dim dtbCreditDataForReverseSettlement As New DataTable

    Dim oReverseSettlementData As New DataTable

    Dim myDataView As DataView
    Dim bolFormLoad As Boolean = True


    Dim btyEntryType As Byte

    'Settlement Detail
    Dim intDebitVoucherTypeCode As Integer
    Dim intDebitEntryCode As Integer

    Dim dblDebitTotalAmount As Double
    Dim dblDebitSettleAmount As Double
    Dim dblDebitPendingAmount As Double

    Dim dblCreditTotalAmount As Double
    Dim dblCreditSettleAmount As Double
    Dim dblCreditPendingAmount As Double

    Dim dblSettleAmount As Double

    Dim intCreditVoucherTypeCode As Integer
    Dim intCreditEntryCode As Integer

    Dim btyFullySettle As Byte

    Dim intKasarAccountCode As Integer
    Dim btyKasarPosted As Integer
    Dim dblKasarAmount As Double

    'Help Boolean

    Dim bolCustomerHelp As Boolean = False
    Dim bolReverseSettlementHelp As Boolean = False

    Dim datCreditBillDate As DateTime
    Dim datDebitBillDate As DateTime


#End Region

#Region " Form Events "

    Private Sub frmCashReceipt_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        Dim objDBError As New Business.DBError
        Try

            'oSettlementData.DeleteAllTempSettleBill(ObjInfoCtl.UserCode)
            'If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
            '    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Record Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    Exit Sub
            'End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            intKasarAccountCode = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.BadDebtsAccount, ObjInfoCtl.CompanyCode)

            Call ResetHeaderControl()

            bolFormLoad = False

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
       (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
            btyEntryType = CONST_ENTRYTYPE_ILLEGAL


            txtBadDebts.Text = Format(0, "#0.00")
            txtTotalCreditAmount.Text = Format(0, "#0.00")
            txtTotalDebitAmount.Text = Format(0, "#0.00")

            Call FillCreditBillEntries()
            Call FillDebitBillEntries()


        ElseIf e.KeyCode = Keys.F9 Then

            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            btyEntryType = CONST_ENTRYTYPE_LEGAL

            txtBadDebts.Text = Format(0, "#0.00")
            txtTotalCreditAmount.Text = Format(0, "#0.00")
            txtTotalDebitAmount.Text = Format(0, "#0.00")

            Call FillCreditBillEntries()
            Call FillDebitBillEntries()

        End If

    End Sub

#End Region

#Region " Reset Control "

    Private Sub ResetHeaderControl()
        With Me

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            .dgCreditEntryNew.Rows.Clear()
            .dgCreditEntryNew.RowCount = 0

            .dgDebitEntry.Rows.Clear()
            .dgDebitEntry.RowCount = 0


            txtTotalDebitAmount.Text = Format(0, "#0.00")
            txtTotalCreditAmount.Text = Format(0, "#0.00")
            txtBadDebts.Text = Format(0, "#0.00")
            txtRemainingAmount.Text = Format(0, "#0.00")

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.tabEntry.BackColor = Drawing.Color.LightGray
            Me.pnlEntry.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.pnlEntry.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType

        End If

    End Sub

#End Region

#Region " Company Selected Value Change "

    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not bolFormLoad Then

            intKasarAccountCode = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.BadDebtsAccount, ObjInfoCtl.CompanyCode)

            Call FillCreditBillEntries()
            Call FillDebitBillEntries()

        End If


    End Sub
#End Region

#Region "Toolbar Button Events"
    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Help Button Click "

    Private Sub btnDocumentNoHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDocumentNoHelp.Click

        Call GetReverseSettlementData()

        If dtbSettlementData.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCustomerHelp = False
            bolReverseSettlementHelp = True

            SearchControl.txtSearch.Text = ""
            SearchControl.dtTable = dtbSettlementData
            SearchControl.HelpField = "DocumentNo"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(1).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Reverse Settlement Help"

        Else
            Call MsgBox("No Records Found ...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click

    End Sub

#End Region

#Region " Get Reverse Settlement Data "
    Private Sub GetReverseSettlementData()
        Dim strSql As String
        Dim strVoucherTypeCode As String

        Try
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strVoucherTypeCode = CONST_VOUCHERTYPE_SALES_RETAIL & "," & CONST_VOUCHERTYPE_WHOLESALES_RETAIL & "," & CONST_VOUCHERTYPE_OPENINGBALANCE
            Else
                strVoucherTypeCode = CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL
            End If

            strSql = "SELECT    A.Code, " & _
                     "          A.VoucherTypeCode, " & _
                     "          A.DocumentDate, " & _
                     "          A.DocumentNo, " & _
                     "          Convert(Decimal(15,2), A.NetAmount) As NetAmount, " & _
                     "          Convert(Decimal(15,2), A.SettledAmount ) As SettledAmount, " & _
                     "          Convert(Decimal(15,2), (A.NetAmount - A.SettledAmount)) As PendingAmount  " & _
                     "FROM      " & _
                     "          (SELECT tranSalesHeader.Code,  " & _
                     "                  tranSalesHeader.VoucherTypeCode,  " & _
                     "                  tranSalesHeader.DocumentDate, " & _
                     "                  tranSalesHeader.DocumentNoPrefix + '' + tranSalesHeader.DocumentNo + ''+ tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                     "                  tranSalesHeader.NetAmount As NetAmount, " & _
                     "                  (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0) " & _
                     "                   FROM   mstSettlementAllocationDetail " & _
                     "                   WHERE  mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranSalesHeader.VoucherTypeCode And " & _
                     "                          mstSettlementAllocationDetail.AgainstCode = tranSalesHeader.Code " & _
                     "                  ) As [SettledAmount] " & _
                     "          FROM    tranSalesHeader " & _
                     "          WHERE   tranSalesHeader.IsSettle = 1 And " & _
                     "                  tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "                  tranSalesHeader.CustomerCOde = " & txtAccount.Tag & " and " & _
                     "                  tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " and " & _
                     "                  tranSalesHeader.VoucherTypeCode IN (" & strVoucherTypeCode & ") And " & _
                     "                  tranSalesHeader.SalesType = " & CONST_SALESTYPE_CREDIT & " " & _
                     "          UNION ALL " & _
                     "          SELECT  tranOPeningBalance.Code, " & _
                     "                  tranOPeningBalance.VoucherTypeCode,  " & _
                     "                  tranOPeningBalance.DocumentDate,  " & _
                     "                  'Opening Balance',  " & _
                     "                  tranOPeningBalance.Amount As NetAmount,  " & _
                     "                  (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)  " & _
                     "                   FROM   mstSettlementAllocationDetail  " & _
                     "                   WHERE  mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranOPeningBalance.VoucherTypeCode And  " & _
                     "                          mstSettlementAllocationDetail.AgainstCode = tranOPeningBalance.Code  " & _
                     "                  ) As [SettledAmount]  " & _
                     "          FROM    tranOPeningBalance  " & _
                     "          WHERE   tranOPeningBalance.AccountCode = " & txtAccount.Tag & " and  " & _
                     "                  tranOPeningBalance.CompanyCode =  " & ObjInfoCtl.CompanyCode & "  and  " & _
                     "                  tranOPeningBalance.YearCode =  " & ObjInfoCtl.YearCode & "  and  " & _
                     "                  tranOPeningBalance.VoucherTypeCode IN (" & strVoucherTypeCode & ") And  " & _
                     "                  tranOPeningBalance.NTType = 0 And  " & _
                     "                  ISNULL(tranOPeningBalance.IsSettle,0) = 1  " & _
                     "          ) As A " & _
                     "Order by A.DocumentDate, A.VoucherTypeCode"

            dtbSettlementData = oGetRecordSet.OpenRecordSet(strSql)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Exit Help Button Click "
    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()


        If bolCustomerHelp Then
            txtAccount.Focus()
            Exit Sub
        End If
    End Sub
#End Region

#Region " Search Control Grid Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        Dim strSql As String
        Dim intI As Integer

        If bolCustomerHelp Then
            txtAccount.Tag = r(0)
            txtAccount.Text = r(1)

            oCustomerEnt = oCustomerData.SelectSingleRecord(txtAccount.Tag)

            Call FillDebitBillEntries()
            Call FillCreditBillEntries()

        ElseIf bolReverseSettlementHelp Then

            dgDebitEntry.RowCount = 0
            dgDebitEntry.Rows.Clear()

            dgDebitEntry.Rows.Add(1)

            'dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_CODE, 0).Value = 0
            'dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_VOUCHERTYPE, 0).Value = r(1)
            'dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_ENTRYCODE, 0).Value = r(0)
            'dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_DATE, 0).Value = r(2)
            'dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_RECEIPTNO, 0).Value = r(3)
            'dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_NETAMOUNT, 0).Value = r(4)
            'dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_SETTLEAMOUNT, 0).Value = r(5)
            'dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_PENDING, 0).Value = r(6)

            strSql = "SELECT	mstSettlementAllocationdetail.Code, " & _
                     "          mstSettlementAllocationdetail.VoucherTypeCode,	" & _
                     "          mstSettlementAllocationdetail.HeaderCode,	" & _
                     "          tranCashEntry.DocumentDate, " & _
                     "          ISNULL(mstReceiptBookIssue.ReceiptNo,'') As DocumentNo, " & _
                     "          tranCashEntry.Amount As NetAmount, " & _
                     "          mstSettlementAllocationDetail.Amount As SettleAmount " & _
                     "FROM      mstsettlementallocationdetail " & _
                     "          INNER JOIN tranCashEntry On mstsettlementallocationdetail.HeaderCode = tranCashEntry.Code " & _
                     "                     And mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode " & _
                     "          LEFT JOIN mstReceiptBookIssue On tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code " & _
                     "WHERE     mstsettlementallocationdetail.AgainstCode =  " & r(0) & _
                     " UNION ALL " & _
                     "SELECT	mstSettlementAllocationdetail.Code, " & _
                     "          mstSettlementAllocationdetail.VoucherTypeCode,  " & _
                     "          mstSettlementAllocationdetail.HeaderCode,	" & _
                     "          tranOpeningBalance.DocumentDate, " & _
                     "          'Opening Balance' As DocumentNo, " & _
                     "          tranOpeningBalance.Amount AS NetAmount, " & _
                     "          mstSettlementAllocationDetail.Amount As SettleAmount " & _
                     "FROM	    mstsettlementallocationdetail  " & _
                     "          INNER JOIN tranOpeningBalance On mstsettlementallocationdetail.HeaderCode = tranOpeningBalance.Code " & _
                     "                      And mstSettlementAllocationDetail.VoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                     "WHERE	    mstsettlementallocationdetail.AgainstCode = " & r(0) & _
                     " UNION ALL " & _
                     "SELECT	mstSettlementAllocationdetail.Code, " & _
                     "          mstSettlementAllocationdetail.VoucherTypeCode,	 " & _
                     "          mstSettlementAllocationdetail.HeaderCode,	" & _
                     "          tranSalesReturnHeader.DocumentDate, " & _
                     "          tranSalesReturnHeader.DocumentNoPrefix+''+tranSalesReturnHeader.DocumentNo+''+tranSalesReturnHeader.DocumentNoSufix As DocumentNo, " & _
                     "          tranSalesReturnHeader.NetAmount AS NetAmount, " & _
                     "          mstSettlementAllocationDetail.Amount As SettleAmount " & _
                     "FROM	    mstsettlementallocationdetail  " & _
                     "          INNER JOIN tranSalesReturnHeader On mstsettlementallocationdetail.HeaderCode = tranSalesReturnHeader.Code " & _
                     "          And mstSettlementAllocationDetail.VoucherTypeCode = tranSalesReturnHeader.VoucherTypeCode " & _
                     "WHERE	    mstsettlementallocationdetail.AgainstCode = " & r(0)

            dtbCreditDataForReverseSettlement = oGetRecordSet.OpenRecordSet(strSql)

            If dtbCreditDataForReverseSettlement.Rows.Count > 0 Then

                dgCreditEntryNew.RowCount = 0
                dgCreditEntryNew.Rows.Clear()


                dgCreditEntryNew.Rows.Add(dtbCreditDataForReverseSettlement.Rows.Count)

                For intI = 0 To dgCreditEntryNew.Rows.Count - 1

                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_CODE, intI).Value = dtbCreditDataForReverseSettlement.Rows(intI)("Code")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_VOUCHERTYPE, intI).Value = dtbCreditDataForReverseSettlement.Rows(intI)("VoucherTypeCode")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_ENTRYCODE, intI).Value = dtbCreditDataForReverseSettlement.Rows(intI)("HeaderCode")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_DATE, intI).Value = dtbCreditDataForReverseSettlement.Rows(intI)("DocumentDate")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_RECEIPTNO, intI).Value = dtbCreditDataForReverseSettlement.Rows(intI)("DocumentNo")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_NETAMOUNT, intI).Value = dtbCreditDataForReverseSettlement.Rows(intI)("NetAmount")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_SETTLEAMOUNT, intI).Value = dtbCreditDataForReverseSettlement.Rows(intI)("SettleAmount")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_PENDING, intI).Value = 0

                Next

            Else

                dgCreditEntryNew.RowCount = 0
                dgCreditEntryNew.Rows.Clear()
            End If
        End If

        lblInstruction.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region

#Region " Debit Bill Help "

    Private Sub FillDebitBillEntries()

        Dim strSql As String
        Dim oRecordSet As New Business.GetRecordSet
        Dim dtbDebitBillData As DataTable
        Dim intLoop As Integer

        Try


            Dim strTableName As String
            Dim strReturnTableName As String
            Dim intOpeningVoucherType As String

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strTableName = "tranSalesHeader"
                strReturnTableName = "tranSalesReturnDetail"
                intOpeningVoucherType = CONST_VOUCHERTYPE_OPENINGBALANCE
            Else
                strTableName = "tranSalesHeaderI"
                intOpeningVoucherType = CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL
                strReturnTableName = "tranSalesReturnDetailI"
            End If

            strSql = "SELECT    A.Code, " & _
                     "          A.VoucherTypeCode, " & _
                     "          A.DocumentNo, " & _
                     "          A.DocumentDate, " & _
                     "          A.NetAmount, " & _
                     "          A.ReturnAmount, " & _
                     "          A.SettleAmount, " & _
                     "          A.NetAmount - A.SettleAmount - A.ReturnAmount As PendingAmount, " & _
                     "          0 As KasarAmount " & _
                     "FROM      (  " & _
                     "          SELECT  tranOpeningBalance.Code, " & _
                     "                  tranOpeningBalance.VoucherTypeCode, " & _
                     "                  tranOpeningBalance.DocumentDate, " & _
                     "                  'Opening Balance' As DocumentNo, " & _
                     "                  tranOpeningBalance.Amount As NetAmount, " & _
                     "                  0 As ReturnAmount, " & _
                     "                  ISNULL((SELECT SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                     "                          FROM    mstSettlementAllocationDetail " & _
                     "                          WHERE   mstSettlementAllocationDetail.AgainstCode = tranOpeningBalance.Code " & _
                     "                                  AND mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                     "                  ),0) As SettleAmount " & _
                     "          FROM    tranOpeningBalance " & _
                     "          WHERE   tranOpeningBalance.YearCode = " & ObjInfoCtl.YearCode & " AND  " & _
                     "                  tranOpeningBalance.AccountCode = " & txtAccount.Tag & " AND " & _
                     "                  tranOpeningBalance.VoucherTypeCode = " & intOpeningVoucherType & " And  " & _
                     "                  tranOpeningBalance.NTType = " & CONST_DEBIT & " " & _
                     "          UNION ALL " & _
                     "          SELECT  " & strTableName & ".Code, " & _
                     "                  " & strTableName & ".VoucherTypeCode, " & _
                     "                  " & strTableName & ".DocumentDate, " & _
                     "                  " & strTableName & ".DocumentNoPrefix+''+" & strTableName & ".DocumentNo+''+" & strTableName & ".DocumentNoSufix As DocumentNo, " & _
                     "                  (" & strTableName & ".NetAmount - " & strTableName & ".ReceivedAmount - " & strTableName & ".ReceivedAmountCard) As NetAmount,  " & _
                     "                  ISNULL((SELECT SUM(" & strReturnTableName & ".Amount) " & _
                     "                          FROM   " & strReturnTableName & " " & _
                     "                          WHERE  " & strReturnTableName & ".SalesCode = " & strTableName & ".Code) " & _
                     "                  ,0) As ReturnAmount, " & _
                     "                  ISNULL((SELECT SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                     "                          FROM    mstSettlementAllocationDetail " & _
                     "                          WHERE   mstSettlementAllocationDetail.AgainstCode = " & strTableName & ".Code " & _
                     "                                  AND mstSettlementAllocationDetail.AgainstVoucherTypeCode = " & strTableName & ".VoucherTypeCode  " & _
                     "                  ),0) As SettleAmount  " & _
                     "          FROM    " & strTableName & " " & _
                     "          WHERE   " & strTableName & ".CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
                     "                  AND " & strTableName & ".YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "                  AND " & strTableName & ".NetAmount > 0 " & _
                     "                  AND " & strTableName & ".SalesType = " & CONST_SALESTYPE_CREDIT & " " & _
                     "                  AND " & strTableName & ".CustomerCode = " & txtAccount.Tag & " " & _
                     "          ) As A  " & _
                     "WHERE     A.NetAmount - A.SettleAmount - A.ReturnAmount  > 0 " & _
                     "ORDER BY  A.DocumentDate"

            dtbDebitBillData = oRecordSet.OpenRecordSet(strSql)

            dgDebitEntry.RowCount = 0
            dgDebitEntry.Rows.Clear()
            If dtbDebitBillData.Rows.Count > 0 Then


                dgDebitEntry.Rows.Add(dtbDebitBillData.Rows.Count)

                For intLoop = 0 To dtbDebitBillData.Rows.Count - 1

                    dgDebitEntry.Item(GRID_DEBIT_ROW_STATUS, intLoop).Value = 0
                    dgDebitEntry.Item(GRID_DEBIT_CODE, intLoop).Value = 0
                    dgDebitEntry.Item(GRID_DEBIT_HEADERCODE, intLoop).Value = dtbDebitBillData.Rows(intLoop)("Code")
                    dgDebitEntry.Item(GRID_DEBIT_VOUCHERTYPECODE, intLoop).Value = dtbDebitBillData.Rows(intLoop)("VoucherTypeCode")
                    dgDebitEntry.Item(GRID_DEBIT_DOCUMENTNO, intLoop).Value = dtbDebitBillData.Rows(intLoop)("DocumentNo")
                    dgDebitEntry.Item(GRID_DEBIT_DATE, intLoop).Value = dtbDebitBillData.Rows(intLoop)("DocumentDate")
                    dgDebitEntry.Item(GRID_DEBIT_NET_AMOUNT, intLoop).Value = dtbDebitBillData.Rows(intLoop)("NetAmount")
                    dgDebitEntry.Item(GRID_DEBIT_RETURN_AMOUNT, intLoop).Value = dtbDebitBillData.Rows(intLoop)("ReturnAmount")
                    dgDebitEntry.Item(GRID_DEBIT_SETTLE_AMOUNT, intLoop).Value = dtbDebitBillData.Rows(intLoop)("SettleAmount")
                    dgDebitEntry.Item(GRID_DEBIT_PENDING_AMOUNT, intLoop).Value = dtbDebitBillData.Rows(intLoop)("PendingAmount")
                    dgDebitEntry.Item(GRID_DEBIT_KASAR_AMOUNT, intLoop).Value = dtbDebitBillData.Rows(intLoop)("KasarAmount")

                Next

                dgDebitEntry.Rows(0).Selected = False

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
            Me.Close()
            Me.Dispose()
        End Try
    End Sub

#End Region

#Region " Credit Bill Help "

    Private Sub FillCreditBillEntries()
        Dim strSql As String
        Dim strVoucherTypeCode As String
        Dim oRecordSet As New Business.GetRecordSet
        Dim dtbCreditBillData As DataTable
        Dim intLoop As Integer
        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strVoucherTypeCode = CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & "," & CONST_VOUCHERTYPE_OPENINGBALANCE & "," & CONST_VOUCHERTYPE_CASH_RECEIPT
            Else
                strVoucherTypeCode = CONST_VOUCHERTYPE_SALES_RETAIL_OTHER & "," & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & "," & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL
            End If

            strSql = "SELECT    A.Code, " & _
                     "          A.VoucherTypeCode, " & _
                     "          A.DocumentDate, " & _
                     "          A.DocumentNo, " & _
                     "          Convert(Decimal(15,2), A.NetAmount) As NetAmount, " & _
                     "          Convert(Decimal(15,2), A.SettledAmount + ISNULL(tmpSettleBill.Amount,0)) As SettledAmount, " & _
                     "          Convert(Decimal(15,2), (A.NetAmount - A.SettledAmount - ISNULL(tmpSettleBill.Amount,0))) As PendingAmount  " & _
                     "FROM      " & _
                     "          (SELECT tranSalesReturnHeader.Code,  " & _
                     "                  tranSalesReturnHeader.VoucherTypeCode,  " & _
                     "                  tranSalesReturnHeader.DocumentDate, " & _
                     "                  tranSalesReturnHeader.DocumentNoPrefix + '' + tranSalesReturnHeader.DocumentNo + ''+ tranSalesReturnHeader.DocumentNoSufix As DocumentNo, " & _
                     "                  tranSalesReturnHeader.NetAmount As NetAmount, " & _
                     "                  (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0) " & _
                     "                   FROM   mstSettlementAllocationDetail " & _
                     "                   WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranSalesReturnHeader.VoucherTypeCode And " & _
                     "                          mstSettlementAllocationDetail.HeaderCode = tranSalesReturnHeader.Code " & _
                     "                  ) As [SettledAmount] " & _
                     "          FROM    tranSalesReturnHeader " & _
                     "          WHERE   tranSalesReturnHeader.CustomerCOde = " & txtAccount.Tag & " and " & _
                     "                  tranSalesReturnHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " and " & _
                     "                  tranSalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " and " & _
                     "                  tranSalesReturnHeader.VoucherTypeCode IN (" & strVoucherTypeCode & ")  " & _
                     "          UNION ALL " & _
                     "          SELECT  tranCashEntry.Code, " & _
                     "                  tranCashEntry.VoucherTypeCode,  " & _
                     "                  tranCashEntry.DocumentDate,  " & _
                     "                  ISNULL(mstReceiptBookIssue.ReceiptNo,'') As DocumentNo, " & _
                     "                  tranCashEntry.Amount As NetAmount,  " & _
                     "                  (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)  " & _
                     "                   FROM   mstSettlementAllocationDetail  " & _
                     "                   WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode And  " & _
                     "                          mstSettlementAllocationDetail.HeaderCode = tranCashEntry.Code  " & _
                     "                  ) As [SettledAmount]  " & _
                     "          FROM    tranCashEntry  " & _
                     "                  LEFT JOIN mstReceiptBookIssue On tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code " & _
                     "          WHERE   tranCashEntry.AccountCode = " & txtAccount.Tag & " and  " & _
                     "                  tranCashEntry.CompanyCode =  " & ObjInfoCtl.CompanyCode & "  and  " & _
                     "                  tranCashEntry.YearCode =  " & ObjInfoCtl.YearCode & "  and  " & _
                     "                  tranCashEntry.VoucherTypeCode IN (" & strVoucherTypeCode & ") " & _
                     "          UNION ALL " & _
                     "          SELECT  tranOPeningBalance.Code, " & _
                     "                  tranOPeningBalance.VoucherTypeCode,  " & _
                     "                  tranOPeningBalance.DocumentDate,  " & _
                     "                  'Opening Balance',  " & _
                     "                  tranOPeningBalance.Amount As NetAmount,  " & _
                     "                  (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)  " & _
                     "                   FROM   mstSettlementAllocationDetail  " & _
                     "                   WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranOPeningBalance.VoucherTypeCode And  " & _
                     "                          mstSettlementAllocationDetail.HeaderCode = tranOPeningBalance.Code  " & _
                     "                  ) As [SettledAmount]  " & _
                     "          FROM    tranOPeningBalance  " & _
                     "          WHERE   tranOPeningBalance.AccountCode = " & txtAccount.Tag & " and  " & _
                     "                  tranOPeningBalance.CompanyCode =  " & ObjInfoCtl.CompanyCode & "  and  " & _
                     "                  tranOPeningBalance.YearCode =  " & ObjInfoCtl.YearCode & "  and  " & _
                     "                  tranOPeningBalance.VoucherTypeCode IN (" & strVoucherTypeCode & ") And  " & _
                     "                  tranOPeningBalance.NTType = 1 " & _
                     "          ) As A " & _
                     "         LEFT JOIN tmpSettleBill On A.Code = tmpSettleBill.BillCode And A.VoucherTypeCode = tmpSettleBill.VoucherTypeCode " & _
                     " WHERE  (A.NetAmount - A.SettledAmount - ISNULL(tmpSettleBill.Amount,0)) > 0 " & _
                     "Order by A.DocumentDate"

            dtbCreditBillData = oRecordSet.OpenRecordSet(strSql)

            If dtbCreditBillData.Rows.Count > 0 Then

                dgCreditEntryNew.RowCount = 0
                dgCreditEntryNew.Rows.Clear()

                dgCreditEntryNew.Rows.Add(dtbCreditBillData.Rows.Count)

                For intLoop = 0 To dtbCreditBillData.Rows.Count - 1

                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_CODE, intLoop).Value = 0
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_VOUCHERTYPE, intLoop).Value = dtbCreditBillData.Rows(intLoop)("VoucherTypeCode")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_ENTRYCODE, intLoop).Value = dtbCreditBillData.Rows(intLoop)("Code")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_DATE, intLoop).Value = dtbCreditBillData.Rows(intLoop)("DocumentDate")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_RECEIPTNO, intLoop).Value = dtbCreditBillData.Rows(intLoop)("DocumentNo")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_NETAMOUNT, intLoop).Value = dtbCreditBillData.Rows(intLoop)("NetAmount")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_SETTLEAMOUNT, intLoop).Value = dtbCreditBillData.Rows(intLoop)("SettledAmount")
                    dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_PENDING, intLoop).Value = dtbCreditBillData.Rows(intLoop)("PendingAmount")

                Next

                dgCreditEntryNew.Rows(0).Selected = False

            Else

                dgCreditEntryNew.RowCount = 0
                dgCreditEntryNew.Rows.Clear()

            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
            Me.Close()
            Me.Dispose()
        End Try
    End Sub
#End Region

#Region " Grid Debit Selection Change "

    'Private Sub dgDebitEntry_RowPostPaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs) Handles dgDebitEntry.RowPostPaint

    'End Sub

    'Private Sub dgCreditEntry_RowPostPaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs) Handles dgCreditEntry.RowPostPaint
    '    'dgCreditEntry.Rows(0).Selected = False
    'End Sub

    Private Sub dgDebitEntry_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgDebitEntry.SelectionChanged
        Dim dgvRow As DataGridViewRow
        Dim dblTotalDebitAmount As Double

        For Each dgvRow In dgDebitEntry.SelectedRows
            dblTotalDebitAmount += dgvRow.Cells(GRID_DEBIT_PENDING_AMOUNT).Value
        Next

        txtTotalDebitAmount.Text = Format(dblTotalDebitAmount, "#0.00")

        txtRemainingAmount.Text = Format(CDbl(txtTotalDebitAmount.Text) - CDbl(txtTotalCreditAmount.Text) - CDbl(txtBadDebts.Text), "#0.00")
        If CDbl(txtRemainingAmount.Text) = 0 Then
            txtRemainingAmount.BackColor = Drawing.Color.Green
            HeaderToolBar.Items(0).Enabled = True
        Else
            txtRemainingAmount.BackColor = Drawing.Color.Red
            HeaderToolBar.Items(0).Enabled = False
        End If
    End Sub
#End Region

#Region " Grid Credit Selection Change "

    'Private Sub dgCreditEntry_CellValidating(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellValidatingEventArgs) Handles dgCreditEntry.CellValidating
    '    If e.ColumnIndex = GRID_COLUMN_CREDIT_SETTLEMENT_PENDING Then

    '        dgCreditEntry.Item(GRID_COLUMN_CREDIT_SETTLEMENT_PENDING, dgCreditEntry.CurrentRow.Index).Value = Format(CDbl(dgCreditEntry.Item(GRID_COLUMN_CREDIT_SETTLEMENT_PENDING, dgCreditEntry.CurrentRow.Index).Value), "#0.00")
    '        dgCreditEntry.Item(GRID_COLUMN_CREDIT_SETTLEMENT_PENDING, dgCreditEntry.CurrentRow.Index).Selected = True

    '    End If
    'End Sub

    Private Sub dgCreditEntryNew_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgCreditEntryNew.CellEndEdit

        dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_PENDING, dgCreditEntryNew.CurrentRow.Index).Value = Format(CDbl(dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_PENDING, dgCreditEntryNew.CurrentRow.Index).Value), "#0.00")

    End Sub



    Private Sub dgCreditEntryNew_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgCreditEntryNew.KeyDown
        Dim objDBError As New Business.DBError
        Try

            If bolReverseSettlementMode Then

                If e.KeyCode = Keys.Delete Then

                    If MsgBox("Do You Want To Delete Settle Entry...?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                        objDBError = oSettlementData.DeleteSingleRecord(CInt(dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_CODE, dgCreditEntryNew.CurrentRow.Index).Value))

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                            Exit Sub
                        Else

                            If dgDebitEntry.Item(GRID_DEBIT_VOUCHERTYPECODE, 0).Value = CONST_VOUCHERTYPE_OPENINGBALANCE Or _
                               dgDebitEntry.Item(GRID_DEBIT_VOUCHERTYPECODE, 0).Value = CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL Then

                                objDBError = oOpeningBalance.UpdateSettleStatus(dgDebitEntry.Item(GRID_DEBIT_HEADERCODE, 0).Value, CONST_NO)

                            Else
                                objDBError = oSalesData.UpdateSettleStatus(dgDebitEntry.Item(GRID_DEBIT_HEADERCODE, 0).Value, CONST_NO)
                            End If

                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                Call MsgBox(objDBError.ErrorDesc)
                                Exit Sub
                            End If

                            'objDBError = oSettlementData.DeleteBadDebtsRecord(dgDebitEntry.Item(GRID_COLUMN_DEBIT_SETTLEMENT_ENTRYCODE, 0).Value, btyEntryType)
                            'If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            '    Call MsgBox(objDBError.ErrorDesc)
                            '    Exit Sub
                            'End If

                        End If

                        dgCreditEntryNew.Rows.Remove(dgCreditEntryNew.CurrentRow)

                    End If

                End If
            End If



        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dgCreditEntryNew_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgCreditEntryNew.SelectionChanged
        Dim dgvRow As DataGridViewRow
        Dim dblTotalCreditAmount As Double

        For Each dgvRow In dgCreditEntryNew.SelectedRows
            dblTotalCreditAmount += dgvRow.Cells(GRID_COLUMN_CREDIT_SETTLEMENT_PENDING).Value
        Next

        txtTotalCreditAmount.Text = Format(dblTotalCreditAmount, "#0.00")
        txtRemainingAmount.Text = Format(CDbl(txtTotalDebitAmount.Text) - CDbl(txtTotalCreditAmount.Text) - CDbl(txtBadDebts.Text), "#0.00")
        If CDbl(txtRemainingAmount.Text) = 0 Then
            txtRemainingAmount.BackColor = Drawing.Color.Green
            HeaderToolBar.Items(0).Enabled = True
        Else
            txtRemainingAmount.BackColor = Drawing.Color.Red
            HeaderToolBar.Items(0).Enabled = False
        End If
    End Sub

#End Region

    Private Sub txtBadDebts_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBadDebts.Validated
        If CDbl(txtBadDebts.Text) <> 0 Then
            txtBadDebts.Text = Format(CDbl(txtBadDebts.Text), "#0.00")
            txtRemainingAmount.Text = Format(CDbl(txtTotalDebitAmount.Text) - CDbl(txtTotalCreditAmount.Text) - CDbl(txtBadDebts.Text), "#0.00")
            If CDbl(txtRemainingAmount.Text) = 0 Then
                txtRemainingAmount.BackColor = Drawing.Color.Green
                HeaderToolBar.Items(0).Enabled = True
            Else
                txtRemainingAmount.BackColor = Drawing.Color.Red
                HeaderToolBar.Items(0).Enabled = False
            End If
        End If
    End Sub

#Region " Save Settlement Entry "

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim objDBError As New Business.DBError
        Dim intI As Integer

        If txtAccount.Tag > 0 Then

            With oSettlementEnt

                'For intI = 0 To dgCreditEntryNew.RowCount - 1

                '    If dgCreditEntryNew.Rows(intI).Selected Then

                '        .AgainstCode = dgDebitEntry.Item(GRID_DEBIT_HEADERCODE, dgDebitEntry.CurrentRow.Index).Value
                '        .AgainstVoucherTypeCode = dgDebitEntry.Item(GRID_DEBIT_VOUCHERTYPECODE, dgDebitEntry.CurrentRow.Index).Value

                '        .Amount = dgDebitEntry.Item(GRID_DEBIT_PENDING_AMOUNT, intI).Value
                '        .HeaderCode = dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_ENTRYCODE, intI).Value
                '        .VoucherTypeCode = dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_VOUCHERTYPE, intI).Value
                '        .UserCode = ObjInfoCtl.UserCode
                '        .KasarAmount = dgDebitEntry.Item(GRID_DEBIT_KASAR_AMOUNT, intI).Value


                '        objDBError = oSettlementData.InsertRecord(oSettlementEnt)
                '    End If

                'Next

                For intI = 0 To dgDebitEntry.RowCount - 1

                    If dgDebitEntry.Rows(intI).Selected Then

                        .AgainstCode = dgDebitEntry.Item(GRID_DEBIT_HEADERCODE, intI).Value
                        .AgainstVoucherTypeCode = dgDebitEntry.Item(GRID_DEBIT_VOUCHERTYPECODE, intI).Value

                        .Amount = dgDebitEntry.Item(GRID_DEBIT_PENDING_AMOUNT, intI).Value
                        .HeaderCode = dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_ENTRYCODE, dgCreditEntryNew.CurrentRow.Index).Value
                        .VoucherTypeCode = dgCreditEntryNew.Item(GRID_COLUMN_CREDIT_SETTLEMENT_VOUCHERTYPE, dgCreditEntryNew.CurrentRow.Index).Value
                        .UserCode = ObjInfoCtl.UserCode
                        .KasarAmount = dgDebitEntry.Item(GRID_DEBIT_KASAR_AMOUNT, intI).Value

                        objDBError = oSettlementData.InsertRecord(oSettlementEnt)
                    End If

                Next

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("SettlementDetail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                If MsgBox("Settlement Done Successfully.... Do You Want To Make Another Settlement ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                    Call FillDebitBillEntries()
                    Call FillCreditBillEntries()

                    txtBadDebts.Text = Format(0, "#0.00")
                    txtTotalCreditAmount.Text = Format(0, "#0.00")
                    txtTotalDebitAmount.Text = Format(0, "#0.00")

                    dgCreditEntryNew.Refresh()
                    dgDebitEntry.Refresh()

                Else
                    Me.Close()
                    Me.Dispose()
                End If

            End With

        Else
            Call MsgBox("Please Select Account.....!", MsgBoxStyle.Critical, Me.Text)
            txtAccount.Focus()
        End If

    End Sub

#End Region

    Private Sub btnReverseSettlement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReverseSettlement.Click

        lblReverseNo.Visible = True
        txtReverseDocumentNo.Visible = True
        btnDocumentNoHelp.Visible = True
        lblReverseSettlementMode.Visible = True
        btnReverseSettlement.Focus()


        dgDebitEntry.RowCount = 0
        dgDebitEntry.Rows.Clear()

        dgCreditEntryNew.RowCount = 0
        dgCreditEntryNew.Rows.Clear()

        FlashTimer.Enabled = True

        bolReverseSettlementMode = True
        btnOffReverseSettlement.Visible = True

        pnlTotalEntry.Visible = False

        btnDocumentNoHelp.Focus()

    End Sub

    Private Sub FlashTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FlashTimer.Tick

        If bBlink Then
            Me.lblReverseSettlementMode.Visible = True
            bBlink = False
        Else
            Me.lblReverseSettlementMode.Visible = False
            bBlink = True
        End If

    End Sub

    Private Sub btnOffReverseSettlement_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOffReverseSettlement.Click

        bolReverseSettlementMode = False

        dgCreditEntryNew.RowCount = 0
        dgDebitEntry.RowCount = 0

        dgDebitEntry.Rows.Clear()
        dgCreditEntryNew.Rows.Clear()

        lblReverseSettlementMode.Visible = False
        FlashTimer.Enabled = False

        lblReverseNo.Visible = False
        txtReverseDocumentNo.Visible = False
        btnDocumentNoHelp.Visible = False
        lblReverseSettlementMode.Visible = False
        btnOffReverseSettlement.Visible = False

        pnlTotalEntry.Visible = True

        Call FillCreditBillEntries()
        Call FillDebitBillEntries()

    End Sub

    Private Sub txtAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccount.KeyUp

        If e.KeyCode <> Keys.Tab Then

            If txtAccount.Text <> "" Then

                dtbCustomer = oCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCustomerHelp = True
                bolReverseSettlementHelp = False


                SearchControl.dtTable = dtbCustomer
                SearchControl.HelpField = "CustomerName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False

                SearchControl.txtSearch.Text = txtAccount.Text

                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "Account Help"

            Else

                txtAccount.Tag = 0
            End If

        End If
    End Sub
End Class
