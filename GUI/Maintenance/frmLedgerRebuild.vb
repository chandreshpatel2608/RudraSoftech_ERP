Imports Business
Imports Entities

Public Class frmLedgerRebuild

#Region " Private Variables & Objects "

    Dim oVoucherTypeData As New Business.VoucherType
    Dim oVoucherTypeEnt As New Entities.VoucherType

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oAccountSetupData As New Business.AccountSetup
    Dim dtbAccountSetupData As New DataTable

    Dim dtbCompany As New DataTable
    Dim dtbVoucherType As New DataTable

    Dim intTransactionCode As Integer
    Dim dtbTransactionData As New DataTable

    Dim oLedgerData As New Business.Ledger

    Dim intProductionAccountCode As Integer
    Dim intPurchaseAccountCode As Integer
    Dim intSalesAccountCode As Integer
    Dim intPurchaseVATAccountCode As Integer
    Dim intCashSalesAccountCode As Integer
    Dim intCashPurchaseAccountCode As Integer
    Dim intBadDebtsAccountCode As Integer
    Dim intCardSalesAccountCode As Integer
    Dim intPurchaseAddVATAccountCode As Integer
    Dim intDiscountAccountCode As Integer
    Dim intExciseAccountCode As Integer
    Dim intCessAccountCode As Integer
    Dim intHigherCessAccountCode As Integer
    Dim intCardChargesAccountCode As Integer
    Dim intPurchaseCSTAccountCode As Integer
    Dim intFreightAccountCode As Integer
    Dim intSalaryAccountCode As Integer

    Dim intPartyAccountCode As Integer
    Dim intBankAccountCode As Integer

    Dim intSalesVATAccountCode As Integer
    Dim intSalesAddVATAccountCode As Integer
    Dim intSalesCSTAccountCode As Integer


    Dim bolFormLoad As Boolean = False


#End Region

#Region " Constant For Grid "
    Private Const CONST_GRID_VOUCHERTYPE_CODE As Byte = 0
    Private Const CONST_GRID_VOUCHERTYPE_NAME As Byte = 1
    Private Const CONST_GRID_VOUCHERTYPE_TOTAL_RECORDS As Byte = 2
    Private Const CONST_GRID_VOUCHERTYPE_SELECT As Byte = 3

#End Region

#Region " Form Load Event "
    Private Sub frmLedgerRebuild_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            dtbCompany = oCompanyData.SelectAllRecord()
            If dtbCompany.Rows.Count > 0 Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                    .SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If
            dtpFromDate.Value = ObjInfoCtl.datYearStartDate
            dtpToDate.Value = ObjInfoCtl.datYearEndDate

            dtbAccountSetupData = oAccountSetupData.SelectAllRecord(cmbCompany.SelectedValue)
            SetAccountSetupAccount()

            Call FillVoucherTypeData()

            bolFormLoad = True
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Set Account Setup Account "
    Private Sub SetAccountSetupAccount()
        Try
            For intI As Integer = 0 To dtbAccountSetupData.Rows.Count - 1

                Select Case CInt(dtbAccountSetupData.Rows(intI)("AccountSetupDescCode"))

                    Case AccountSetupDescCode.PurchaseAccount
                        intPurchaseAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.ProductionAccount
                        intProductionAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")


                    Case AccountSetupDescCode.SalesAccount

                        intSalesAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.PurchaseVATAccount

                        intPurchaseVATAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")


                    Case AccountSetupDescCode.PurchaseAddVATAccount

                        intPurchaseAddVATAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")


                    Case AccountSetupDescCode.CashSalesAccount

                        intCashSalesAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.CardSalesAccount

                        intCardSalesAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.CashPurchaseAccount

                        intCashPurchaseAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.BadDebtsAccount

                        intBadDebtsAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.DiscountAccount

                        intDiscountAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")


                    Case AccountSetupDescCode.ExciseAccount

                        intExciseAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.CessAccount

                        intCessAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.HigherCessAccount

                        intHigherCessAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")


                    Case AccountSetupDescCode.CardChargesAccount

                        intCardChargesAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.PurchaseCSTAccount

                        intPurchaseCSTAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.FreightAccount

                        intFreightAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.SalaryAccount

                        intSalaryAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")


                    Case AccountSetupDescCode.SalesVATAccount
                        intSalesVATAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.SalesAddVATAccount
                        intSalesAddVATAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")

                    Case AccountSetupDescCode.SalesCSTAccount
                        intSalesCSTAccountCode = dtbAccountSetupData.Rows(intI)("AccountCode")



                End Select

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Fill VoucherType Data "

    Private Sub FillVoucherTypeData()
        Try
            dtbVoucherType = oVoucherTypeData.SelectLegalVoucherType(ObjInfoCtl.CompanyCode, dtpFromDate.Value, dtpToDate.Value)

            dgVoucher.RowCount = 0
            dgVoucher.Rows.Clear()

            dgVoucher.Columns(CONST_GRID_VOUCHERTYPE_CODE).DataPropertyName = dtbVoucherType.Columns("Code").ToString
            dgVoucher.Columns(CONST_GRID_VOUCHERTYPE_NAME).DataPropertyName = dtbVoucherType.Columns("Name").ToString
            dgVoucher.Columns(CONST_GRID_VOUCHERTYPE_TOTAL_RECORDS).DataPropertyName = dtbVoucherType.Columns("TotalRecords").ToString
            dgVoucher.Columns(CONST_GRID_VOUCHERTYPE_SELECT).DataPropertyName = dtbVoucherType.Columns("Code").ToString

            For intLoop As Integer = 0 To dtbVoucherType.Rows.Count - 1
                dgVoucher.Rows.Add(1)
                dgVoucher.Item(CONST_GRID_VOUCHERTYPE_CODE, intLoop).Value = dtbVoucherType.Rows(intLoop)("Code")
                dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, intLoop).Value = dtbVoucherType.Rows(intLoop)("Name")
                dgVoucher.Item(CONST_GRID_VOUCHERTYPE_TOTAL_RECORDS, intLoop).Value = dtbVoucherType.Rows(intLoop)("TotalRecords")
                dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, intLoop).Value = 0
            Next


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Process Button Click "

    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click

        Call RebuildProcess()

    End Sub

#End Region

#Region " Rebuild Process "

    Private Sub RebuildProcess()

        Dim intVoucherTypeCode As Integer = 0

        Try

            btnProcess.Enabled = False
            btnExit.Enabled = False

            If MsgBox("Are You Sure To Do Ledger Rebuilding..?", MsgBoxStyle.YesNo, lblHeading.Text) = MsgBoxResult.Yes Then

                For btyVoucherTypeLoop As Byte = 0 To dgVoucher.RowCount - 1

                    intVoucherTypeCode = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_CODE, btyVoucherTypeLoop).Value

                    Select Case intVoucherTypeCode

                        Case CONST_VOUCHERTYPE_BANK_PAYMENT

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call BankPaymentLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES

                        Case CONST_VOUCHERTYPE_BANK_RECEIPT

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call BankReceiptLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES

                        Case CONST_VOUCHERTYPE_CASH_PAYMENT

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call CashPaymentLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES

                        Case CONST_VOUCHERTYPE_CASH_PAYMENT_ILLEGAL

                        Case CONST_VOUCHERTYPE_CASH_RECEIPT

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call CashReceiptLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES

                        Case CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL

                        Case CONST_VOUCHERTYPE_CREDITNOTE_LEGAL

                        Case CONST_VOUCHERTYPE_CREDITNOTE_OTHER

                        Case CONST_VOUCHERTYPE_DEBITNOTE_LEGAL
                        Case CONST_VOUCHERTYPE_DEBITNOTE_OTHER

                        Case CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL
                        Case CONST_VOUCHERTYPE_EXPENCE_ENTRY_ILLEGAL

                        Case CONST_VOUCHERTYPE_INCOME_LEGAL
                        Case CONST_VOUCHERTYPE_INCOME_OTHER

                        Case CONST_VOUCHERTYPE_JOB_ORDER_IN

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call JobWorkReceivedLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES

                        Case CONST_VOUCHERTYPE_JOB_ORDER_IN_OTHER
                        Case CONST_VOUCHERTYPE_JV_LEGAL

                        Case CONST_VOUCHERTYPE_JV_OTHER
                        Case CONST_VOUCHERTYPE_OPENINGBALANCE
                        Case CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL

                        Case CONST_VOUCHERTYPE_PURCHASE

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call PurchaseLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES

                        Case CONST_VOUCHERTYPE_PURCHASE_ILLEGAL

                        Case CONST_VOUCHERTYPE_PURCHASE_RETURN

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call PurchaseReturnLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES


                        Case CONST_VOUCHERTYPE_PURCHASE_RETURN_ILLEGAL

                        Case CONST_VOUCHERTYPE_SALES_RETAIL

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call SalesRetailLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES

                        Case CONST_VOUCHERTYPE_ESTIMATE

                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call SalesRetailLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES


                        Case CONST_VOUCHERTYPE_SALES_RETAIL_OTHER

                        Case CONST_VOUCHERTYPE_SALES_RETURN_CASH
                        Case CONST_VOUCHERTYPE_SALES_RETURN_CREDIT
                        Case CONST_VOUCHERTYPE_SALES_TAX

                        Case CONST_VOUCHERTYPE_WHOLESALES_OTHER

                        Case CONST_VOUCHERTYPE_WHOLESALES_RETAIL
                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call WholeSalesLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES
                        Case CONST_VOUCHERTYPE_WHOLESALES_TAX
                            lblVoucherType.Text = dgVoucher.Item(CONST_GRID_VOUCHERTYPE_NAME, btyVoucherTypeLoop).Value
                            lblVoucherType.Refresh()
                            Call WholeSalesLedgerPosting(intVoucherTypeCode)
                            dgVoucher.Item(CONST_GRID_VOUCHERTYPE_SELECT, btyVoucherTypeLoop).Value = CONST_YES
                    End Select
                Next

            End If

            lblVoucherType.Text = ""
            lblRecords.Text = ""
            Call MsgBox("Ledger Rebuilding Completed Successfully...!")
            Me.Close()
            Me.Dispose()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Cash Receipt Ledger Posting "

    Private Sub CashReceiptLedgerPosting(ByVal intPassVoucherTypeCode As Integer)

        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer

        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildCashReceiptLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), intBadDebtsAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("Cash Receipt Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Cash Payment Ledger Posting "

    Private Sub CashPaymentLedgerPosting(ByVal intPassVoucherTypeCode As Integer)

        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer

        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildCashPaymentLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), intBadDebtsAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("Cash Payment Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Bank Receipt Ledger Posting "

    Private Sub BankReceiptLedgerPosting(ByVal intPassVoucherTypeCode As Integer)

        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer

        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildBankReceiptLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), intCardChargesAccountCode, intBadDebtsAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("Bank Receipt Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Bank Payment Ledger Posting "
    Private Sub BankPaymentLedgerPosting(ByVal intPassVoucherTypeCode As Integer)
        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer
        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildBankPaymentLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), intCardChargesAccountCode, intBadDebtsAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("Bank Payment Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Sales Retail Posting "

    Private Sub SalesRetailLedgerPosting(ByVal intPassVoucherTypeCode As Integer)
        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer
        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildRetailSalesLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), _
                                                                      intSalesAccountCode, _
                                                                      intCashSalesAccountCode, _
                                                                      intCardSalesAccountCode, _
                                                                      intSalesVATAccountCode, _
                                                                      intSalesAddVATAccountCode, _
                                                                      intDiscountAccountCode, _
                                                                      intBadDebtsAccountCode, _
                                                                      intCardChargesAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("Sales Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " WholeSales Ledger Posting "

    Private Sub WholeSalesLedgerPosting(ByVal intPassVoucherTypeCode As Integer)
        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer
        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildWholeSalesLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), _
                                                                     intSalesAccountCode, _
                                                                     intCashSalesAccountCode, _
                                                                     intCardSalesAccountCode, _
                                                                     intSalesVATAccountCode, _
                                                                     intSalesAddVATAccountCode, _
                                                                     intSalesCSTAccountCode, _
                                                                     intDiscountAccountCode, _
                                                                     intFreightAccountCode, _
                                                                     intCardChargesAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("WholeSales Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Purchase Ledger Posting "

    Private Sub PurchaseLedgerPosting(ByVal intPassVoucherTypeCode As Integer)
        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer
        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildPurchaseLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), _
                                                                   intPurchaseAccountCode, _
                                                                   intCashPurchaseAccountCode, _
                                                                   intPurchaseVATAccountCode, _
                                                                   intPurchaseAddVATAccountCode, _
                                                                   intPurchaseCSTAccountCode, _
                                                                   intDiscountAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("Purchase Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Purchase Return Ledger Posting "

    Private Sub PurchaseReturnLedgerPosting(ByVal intPassVoucherTypeCode As Integer)
        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer
        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, _cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildPurchaseReturnLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), _
                                                                         intPurchaseAccountCode, _
                                                                         intCashPurchaseAccountCode, _
                                                                         intPurchaseVATAccountCode, _
                                                                         intPurchaseAddVATAccountCode, _
                                                                         intPurchaseCSTAccountCode, _
                                                                         intDiscountAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("Purchase Return Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region


#Region " Job Work Received Ledger Posting "

    Private Sub JobWorkReceivedLedgerPosting(ByVal intPassVoucherTypeCode As Integer)

        Dim objDBError As New Business.DBError
        Dim dblTotalRecords As Integer

        Try

            dtbTransactionData = oLedgerData.GetVoucherTypeWiseTransactionCode(intPassVoucherTypeCode, cmbCompany.SelectedValue, dtpFromDate.Value, dtpToDate.Value)
            If dtbTransactionData.Rows.Count > 0 Then
                dblTotalRecords = dtbTransactionData.Rows.Count
                For intLoop As Integer = 0 To dtbTransactionData.Rows.Count - 1
                    objDBError = oLedgerData.RebuildJobWorkReceivedLedger(dtbTransactionData.Rows(intLoop)("HeaderCode"), intCardSalesAccountCode, intProductionAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox("Job Received Ledger Posting : " & objDBError.ErrorDesc)
                        Exit Sub
                    Else
                        lblRecords.Text = (intLoop + 1) & "\" & dblTotalRecords
                        lblRecords.Refresh()
                    End If
                Next
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Selection Parameter Change "

    Private Sub dtpFromDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpFromDate.ValueChanged
        If bolFormLoad Then
            FillVoucherTypeData()
        End If
    End Sub
    Private Sub dtpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpToDate.ValueChanged
        If bolFormLoad Then
            FillVoucherTypeData()
        End If
    End Sub
    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If bolFormLoad Then
            FillVoucherTypeData()
        End If
    End Sub

#End Region

End Class