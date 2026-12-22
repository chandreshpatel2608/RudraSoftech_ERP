#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmVoucherType

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.VoucherType
    Dim oEnt As New Entities.VoucherType
    Dim dtbVoucherType As DataTable


#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim intI As Integer
        Try

            dtbVoucherType = oData.SelectAllRecord(ObjInfoCtl.CompanyCode)

            For intI = 0 To dtbVoucherType.Rows.Count - 1

                Select Case CInt(dtbVoucherType.Rows(intI)("Code"))
                    'Masters

                    Case CONST_VOUCHERTYPE_MASTER_SUPPLIER
                        Me.txtSupplierPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtSupplierSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtSupplierDigit.Text = dtbVoucherType.Rows(intI)("Digit")
                        Me.chkSupplierShowYear.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtSupplierStartNo.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_MASTER_SALESMAN
                        Me.txtSalesManPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtSalesManSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtSalesManDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkSalesManShowYear.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtSalesManStartNo.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")


                    Case CONST_VOUCHERTYPE_MASTER_WORKER
                        Me.txtWorkerPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtWorkerSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtWorkerDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkWorkerShowYear.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtWorkerStartNo.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_MASTER_CUSTOMER
                        Me.txtCustomerPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtCustomerSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtCustomerDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkCustomerShowYear.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtCustomerStartNo.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_BANK_PAYMENT
                        Me.txtBankPaymentPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtBankPaymentSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtBankPaymentDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearBankPayment.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoBankPayment.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_BANK_RECEIPT

                        Me.txtBankReceiptPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtBankReceiptSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtBankReceiptDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearBankReceipt.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoBankReceipt.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_CASH_PAYMENT

                        Me.txtCashPaymentPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtCashPaymentSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtCashPaymentDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearCashPayment.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoCashPayment.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_CASH_RECEIPT

                        Me.txtCashReceiptPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtCashReceiptSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtCashReceiptDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearCashReceipt.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoCashReceipt.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_PURCHASE

                        Me.txtPurchasePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtPurchaseSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtPurchaseDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearPurchase.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoPurchase.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_PURCHASE_RETURN

                        Me.txtPurchaseReturnPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtPurchaseReturnSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtPurchaseReturnDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearPurchaseReturn.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoPurchaseReturn.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_SALES_RETAIL
                        Me.txtSalesRetailCashPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtSalesRetailCashSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtSalesRetailCashDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearSalesRetail.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoSalesRetail.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_SALES_TAX

                        Me.txtSalesTaxCashPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtSalesTaxCashSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtSalesTaxCashDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearSalesTax.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoSalesTax.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_WHOLESALES_RETAIL
                        Me.txtWholeSalesRetailPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtWholeSalesRetailSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtWholeSalesRetailDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearWholeSalesRetail.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoWholeSalesRetail.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_WHOLESALES_TAX

                        Me.txtWholeSalesTaxPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtWholeSalesTaxSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtWholeSalesTaxDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearWholeSalesTax.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoWholeSalesTax.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")


                    Case CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE

                        Me.txtWholeSaleServiceInvoicePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtWholeSaleServiceInvoiceSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtWholeSaleServiceInvoiceDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkWholeSaleServiceInvoiceShowYear.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoWholeSaleServiceInvoice.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")


                    Case CONST_VOUCHERTYPE_ESTIMATE

                        Me.txtEstimatePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtEstimateSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtEstimateDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearEstimate.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoEstimate.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_SALES_RETURN_CASH

                        Me.txtSalesReturnPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtSalesReturnSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtSalesReturnDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearSalesReturn.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoSalesReturnCash.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")


                    Case CONST_VOUCHERTYPE_SALES_RETURN_CREDIT

                        Me.txtSalesReturnChallanPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtSalesReturnChallanSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtSalesReturnChallanDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearSalesReturnCredit.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoSalesReturnCredit.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_QUOTATION

                        Me.txtChallanPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtChallanSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtChallanDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearQuotation.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoQuotation.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_CREDITNOTE_LEGAL

                        Me.txtCreditNotePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtCreditNoteSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtCreditNoteDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearCreditNote.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoCreditNote.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_DEBITNOTE_LEGAL

                        Me.txtDebitNotePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtDebitNoteSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtDebitNoteDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearDebitNote.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoDebitNote.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")


                    Case CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL

                        Me.txtGeneralExpencePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtGeneralExpenceSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtGeneralExpenceDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearExpenceEntry.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoExpenceEntry.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_INCOME_LEGAL

                        Me.txtIncomeEntryPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtIncomeEntrySufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtIncomeEntryDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearIncomeEntry.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoIncomeEntry.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_JV_LEGAL

                        Me.txtJVPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtJVSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtJVDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearJournalVoucher.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoJV.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")


                    Case CONST_VOUCHERTYPE_JOB_ORDER_OUT

                        Me.txtJobWorkOutPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtJobWorkOutSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtJobWorkOutDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearJobOut.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoJobOut.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_JOB_ORDER_IN

                        Me.txtJobWorkInPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtJobWorkInSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtJobWorkInDigit.Text = dtbVoucherType.Rows(intI)("Digit")


                        Me.chkShowYearJobIn.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoJobIn.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_PAYROLL_SALARY_POSTING

                        Me.txtSalaryPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtSalarySufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtSalaryDigit.Text = dtbVoucherType.Rows(intI)("Digit") 
                        Me.chkShowYearSalary.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoSalary.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_JOB_ORDER

                        Me.txtJobOrderPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtJobOrderSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtJobOrderDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkShowYearJobOrder.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoJobOrder.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_CRM_COUPONISSUE

                        Me.txtCouponIssuePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtCouponIssueSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtCouponIssueDigit.Text = dtbVoucherType.Rows(intI)("Digit")

                        Me.chkCouponIssueShowYear.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtCouponIssueStartNo.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_PAYROLL_Loan

                        Me.txtLoanPrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtLoanSufix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtLoanDigit.Text = dtbVoucherType.Rows(intI)("Digit")  
                        Me.chkShowYearLoan.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoLoan.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                    Case CONST_VOUCHERTYPE_PAYROLL_AdvancePayment

                        Me.txtAdvancePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtAdvanceSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtAdvanceDigit.Text = dtbVoucherType.Rows(intI)("Digit") 
                        Me.chkShowAdvance.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoAdvance.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                        'Payroll Chandresh
                    Case CONST_VOUCHERTYPE_MASTER_EMPLOYEE

                        Me.txtEmployeePrefix.Text = dtbVoucherType.Rows(intI)("Prefix")
                        Me.txtEmployeeSuffix.Text = dtbVoucherType.Rows(intI)("Sufix")
                        Me.txtEmployeeDigit.Text = dtbVoucherType.Rows(intI)("Digit")
                        Me.chkShowEmp.Checked = IIf(dtbVoucherType.Rows(intI)("ShowYear") = 1, True, False)
                        Me.txtStartNoEmploye.Text = dtbVoucherType.Rows(intI)("DocumentNoStartFrom")

                End Select
            Next

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try


    End Sub

#End Region

    Public Sub SetToolBarButton(ByVal mode As frmMode)

        btnSave.Enabled = True

    End Sub

#Region "Methods"

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim intI As Integer

        Try

            For intI = 0 To dtbVoucherType.Rows.Count - 1

                Select Case CInt(dtbVoucherType.Rows(intI)("Code"))

                    Case CONST_VOUCHERTYPE_MASTER_SUPPLIER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = 0
                            .Prefix = txtSupplierPrefix.Text
                            .Sufix = txtSupplierSufix.Text
                            .Digit = txtSupplierDigit.Text
                            .ShowYear = IIf(chkSupplierShowYear.Checked, 1, 0)
                            .DocumentNoStartFrom = txtSupplierStartNo.Text
                        End With



                    Case CONST_VOUCHERTYPE_MASTER_SALESMAN

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = 0
                            .Prefix = txtSalesManPrefix.Text
                            .Sufix = txtSalesManSufix.Text
                            .Digit = txtSalesManDigit.Text
                            .ShowYear = IIf(chkSalesManShowYear.Checked, 1, 0)
                            .DocumentNoStartFrom = txtSalesManStartNo.Text
                        End With

                    Case CONST_VOUCHERTYPE_MASTER_WORKER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = 0
                            .Prefix = txtWorkerPrefix.Text
                            .Sufix = txtWorkerSufix.Text
                            .Digit = txtWorkerDigit.Text
                            .ShowYear = IIf(chkWorkerShowYear.Checked, 1, 0)
                            .DocumentNoStartFrom = txtWorkerStartNo.Text
                        End With


                    Case CONST_VOUCHERTYPE_MASTER_CUSTOMER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = 0
                            .Prefix = txtCustomerPrefix.Text
                            .Sufix = txtCustomerSufix.Text
                            .Digit = txtCustomerDigit.Text
                            .ShowYear = IIf(chkCustomerShowYear.Checked, 1, 0)
                            .DocumentNoStartFrom = txtCustomerStartNo.Text
                        End With


                    Case CONST_VOUCHERTYPE_BANK_PAYMENT

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtBankPaymentPrefix.Text
                            .Sufix = txtBankPaymentSuffix.Text
                            .Digit = txtBankPaymentDigit.Text
                            .ShowYear = IIf(chkShowYearBankPayment.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoBankPayment.Text

                        End With

                    Case CONST_VOUCHERTYPE_BANK_RECEIPT

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtBankReceiptPrefix.Text
                            .Sufix = txtBankReceiptSuffix.Text
                            .Digit = txtBankReceiptDigit.Text
                            .ShowYear = IIf(chkShowYearBankReceipt.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoBankReceipt.Text
                        End With


                    Case CONST_VOUCHERTYPE_CASH_PAYMENT


                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtCashPaymentPrefix.Text
                            .Sufix = txtCashPaymentSuffix.Text
                            .Digit = txtCashPaymentDigit.Text
                            .ShowYear = IIf(chkShowYearCashPayment.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoCashPayment.Text

                        End With


                    Case CONST_VOUCHERTYPE_CASH_PAYMENT_ILLEGAL


                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtCashPaymentPrefix.Text
                            .Sufix = txtCashPaymentSuffix.Text
                            .Digit = txtCashPaymentDigit.Text
                            .ShowYear = IIf(chkShowYearCashPayment.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoCashPayment.Text
                        End With



                    Case CONST_VOUCHERTYPE_CASH_RECEIPT

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtCashReceiptPrefix.Text
                            .Sufix = txtCashReceiptSuffix.Text
                            .Digit = txtCashReceiptDigit.Text
                            .ShowYear = IIf(chkShowYearCashReceipt.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoCashReceipt.Text
                        End With

                    Case CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtCashReceiptPrefix.Text
                            .Sufix = txtCashReceiptSuffix.Text
                            .Digit = txtCashReceiptDigit.Text
                            .ShowYear = IIf(chkShowYearCashReceipt.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoCashReceipt.Text
                        End With


                    Case CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtGeneralExpencePrefix.Text
                            .Sufix = txtGeneralExpenceSufix.Text
                            .Digit = txtGeneralExpenceDigit.Text
                            .ShowYear = IIf(chkShowYearExpenceEntry.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoExpenceEntry.Text

                        End With

                    Case CONST_VOUCHERTYPE_EXPENCE_ENTRY_ILLEGAL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtGeneralExpencePrefix.Text
                            .Sufix = txtGeneralExpenceSufix.Text
                            .Digit = txtGeneralExpenceDigit.Text
                            .ShowYear = IIf(chkShowYearExpenceEntry.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoExpenceEntry.Text

                        End With

                    Case CONST_VOUCHERTYPE_INCOME_LEGAL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtIncomeEntryPrefix.Text
                            .Sufix = txtIncomeEntrySufix.Text
                            .Digit = txtIncomeEntryDigit.Text
                            .ShowYear = IIf(chkShowYearIncomeEntry.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoIncomeEntry.Text

                        End With

                    Case CONST_VOUCHERTYPE_INCOME_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtIncomeEntryPrefix.Text
                            .Sufix = txtIncomeEntrySufix.Text
                            .Digit = txtIncomeEntryDigit.Text
                            .ShowYear = IIf(chkShowYearIncomeEntry.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoIncomeEntry.Text

                        End With

                    Case CONST_VOUCHERTYPE_JV_LEGAL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtJVPrefix.Text
                            .Sufix = txtJVSufix.Text
                            .Digit = txtJVDigit.Text
                            .ShowYear = IIf(chkShowYearJournalVoucher.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoJV.Text
                        End With


                    Case CONST_VOUCHERTYPE_JV_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtJVPrefix.Text
                            .Sufix = txtJVSufix.Text
                            .Digit = txtJVDigit.Text
                            .ShowYear = IIf(chkShowYearJournalVoucher.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoJV.Text
                        End With


                    Case CONST_VOUCHERTYPE_PURCHASE


                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtPurchasePrefix.Text
                            .Sufix = txtPurchaseSuffix.Text
                            .Digit = txtPurchaseDigit.Text
                            .ShowYear = IIf(chkShowYearPurchase.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoPurchase.Text
                        End With

                    Case CONST_VOUCHERTYPE_PURCHASE_RETURN

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtPurchaseReturnPrefix.Text
                            .Sufix = txtPurchaseReturnSuffix.Text
                            .Digit = txtPurchaseReturnDigit.Text
                            .ShowYear = IIf(chkShowYearPurchaseReturn.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoPurchaseReturn.Text
                        End With


                    Case CONST_VOUCHERTYPE_SALES_RETAIL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtSalesRetailCashPrefix.Text
                            .Sufix = txtSalesRetailCashSuffix.Text
                            .Digit = txtSalesRetailCashDigit.Text
                            .ShowYear = IIf(chkShowYearSalesRetail.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoSalesRetail.Text
                        End With



                    Case CONST_VOUCHERTYPE_SALES_RETAIL_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtSalesRetailCashPrefix.Text
                            .Sufix = txtSalesRetailCashSuffix.Text
                            .Digit = txtSalesRetailCashDigit.Text
                            .ShowYear = IIf(chkShowYearSalesRetail.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoSalesRetail.Text
                        End With



                    Case CONST_VOUCHERTYPE_SALES_TAX

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtSalesTaxCashPrefix.Text
                            .Sufix = txtSalesTaxCashSufix.Text
                            .Digit = txtSalesTaxCashDigit.Text
                            .ShowYear = IIf(chkShowYearSalesTax.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoSalesTax.Text
                        End With



                    Case CONST_VOUCHERTYPE_WHOLESALES_RETAIL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtWholeSalesRetailPrefix.Text
                            .Sufix = txtWholeSalesRetailSufix.Text
                            .Digit = txtWholeSalesRetailDigit.Text
                            .ShowYear = IIf(chkShowYearWholeSalesRetail.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoWholeSalesRetail.Text
                        End With


                  


                    Case CONST_VOUCHERTYPE_WHOLESALES_TAX

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtWholeSalesTaxPrefix.Text
                            .Sufix = txtWholeSalesTaxSufix.Text
                            .Digit = txtWholeSalesTaxDigit.Text
                            .ShowYear = IIf(chkShowYearWholeSalesTax.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoWholeSalesTax.Text
                        End With



                    Case CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtWholeSaleServiceInvoicePrefix.Text
                            .Sufix = txtWholeSaleServiceInvoiceSufix.Text
                            .Digit = txtWholeSaleServiceInvoiceDigit.Text
                            .ShowYear = IIf(chkWholeSaleServiceInvoiceShowYear.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoWholeSaleServiceInvoice.Text
                        End With

                    Case CONST_VOUCHERTYPE_WHOLESALES_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtWholeSalesRetailPrefix.Text
                            .Sufix = txtWholeSalesRetailSufix.Text
                            .Digit = txtWholeSalesRetailDigit.Text
                            .ShowYear = IIf(chkShowYearWholeSalesRetail.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoWholeSalesRetail.Text
                        End With


                    Case CONST_VOUCHERTYPE_ESTIMATE

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtEstimatePrefix.Text
                            .Sufix = txtEstimateSufix.Text
                            .Digit = txtEstimateDigit.Text
                            .ShowYear = IIf(chkShowYearEstimate.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoEstimate.Text
                        End With



                    Case CONST_VOUCHERTYPE_SALES_RETURN_CASH

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtSalesReturnPrefix.Text
                            .Sufix = txtSalesReturnSufix.Text
                            .Digit = txtSalesReturnDigit.Text
                            .ShowYear = IIf(chkShowYearSalesReturn.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoSalesReturnCash.Text
                        End With


                    Case CONST_VOUCHERTYPE_SALES_RETURN_CREDIT

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtSalesReturnChallanPrefix.Text
                            .Sufix = txtSalesReturnChallanSufix.Text
                            .Digit = txtSalesReturnChallanDigit.Text
                            .ShowYear = IIf(chkShowYearSalesReturnCredit.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoSalesReturnCredit.Text
                        End With

                    Case CONST_VOUCHERTYPE_QUOTATION

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtChallanPrefix.Text
                            .Sufix = txtChallanSufix.Text
                            .Digit = txtChallanDigit.Text
                            .ShowYear = IIf(chkShowYearQuotation.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoQuotation.Text
                        End With


                    Case CONST_VOUCHERTYPE_CREDITNOTE_LEGAL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtCreditNotePrefix.Text
                            .Sufix = txtCreditNoteSufix.Text
                            .Digit = txtCreditNoteDigit.Text
                            .ShowYear = IIf(chkShowYearCreditNote.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoCreditNote.Text
                        End With

                    Case CONST_VOUCHERTYPE_CREDITNOTE_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtCreditNotePrefix.Text
                            .Sufix = txtCreditNoteSufix.Text
                            .Digit = txtCreditNoteDigit.Text
                            .ShowYear = IIf(chkShowYearCreditNote.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoCreditNote.Text
                        End With


                    Case CONST_VOUCHERTYPE_DEBITNOTE_LEGAL

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtDebitNotePrefix.Text
                            .Sufix = txtDebitNoteSufix.Text
                            .Digit = txtDebitNoteDigit.Text
                            .ShowYear = IIf(chkShowYearDebitNote.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoDebitNote.Text
                        End With

                    Case CONST_VOUCHERTYPE_DEBITNOTE_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtDebitNotePrefix.Text
                            .Sufix = txtDebitNoteSufix.Text
                            .Digit = txtDebitNoteDigit.Text
                            .ShowYear = IIf(chkShowYearDebitNote.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoDebitNote.Text
                        End With


                    Case CONST_VOUCHERTYPE_JOB_ORDER_OUT

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtJobWorkOutPrefix.Text
                            .Sufix = txtJobWorkOutSufix.Text
                            .Digit = txtJobWorkOutDigit.Text
                            .ShowYear = IIf(chkShowYearJobOut.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoJobOut.Text
                        End With

                    Case CONST_VOUCHERTYPE_JOB_ORDER_OUT_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtJobWorkOutPrefix.Text
                            .Sufix = txtJobWorkOutSufix.Text
                            .Digit = txtJobWorkOutDigit.Text
                            .ShowYear = IIf(chkShowYearJobOut.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoJobOut.Text
                        End With

                    Case CONST_VOUCHERTYPE_JOB_ORDER_IN

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtJobWorkInPrefix.Text
                            .Sufix = txtJobWorkInSufix.Text
                            .Digit = txtJobWorkInDigit.Text
                            .ShowYear = IIf(chkShowYearJobIn.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoJobIn.Text
                        End With

                    Case CONST_VOUCHERTYPE_JOB_ORDER_IN_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtJobWorkInPrefix.Text
                            .Sufix = txtJobWorkInSufix.Text
                            .Digit = txtJobWorkInDigit.Text
                            .ShowYear = IIf(chkShowYearJobIn.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoJobIn.Text
                        End With


                    Case CONST_VOUCHERTYPE_PAYROLL_SALARY_POSTING

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtSalaryPrefix.Text
                            .Sufix = txtSalarySufix.Text
                            .Digit = txtSalaryDigit.Text
                            .ShowYear = IIf(chkShowYearSalary.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoSalary.Text
                        End With

                    Case CONST_VOUCHERTYPE_JOB_ORDER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtJobOrderPrefix.Text
                            .Sufix = txtJobOrderSufix.Text
                            .Digit = txtJobOrderDigit.Text
                            .ShowYear = IIf(chkShowYearSalary.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoJobOrder.Text
                        End With


                    Case CONST_VOUCHERTYPE_JOB_ORDER_OTHER

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtJobOrderPrefix.Text
                            .Sufix = txtJobOrderSufix.Text
                            .Digit = txtJobOrderDigit.Text
                            .ShowYear = IIf(chkShowYearSalary.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoJobOrder.Text
                        End With


                    Case CONST_VOUCHERTYPE_CRM_COUPONISSUE

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtCouponIssuePrefix.Text
                            .Sufix = txtCouponIssueSufix.Text
                            .Digit = txtCouponIssueDigit.Text
                            .ShowYear = IIf(chkCouponIssueShowYear.Checked, 1, 0)
                            .DocumentNoStartFrom = txtCouponIssueStartNo.Text
                        End With

                    Case CONST_VOUCHERTYPE_PAYROLL_Loan

                        With oEnt

                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtLoanPrefix.Text
                            .Sufix = txtLoanSufix.Text
                            .Digit = txtLoanDigit.Text
                            .ShowYear = IIf(chkShowYearLoan.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoLoan.Text
                        End With
                    Case CONST_VOUCHERTYPE_PAYROLL_AdvancePayment 
                        With oEnt 
                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtAdvancePrefix.Text
                            .Sufix = txtAdvanceSuffix.Text
                            .Digit = txtAdvanceDigit.Text
                            .ShowYear = IIf(chkShowAdvance.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoAdvance.Text
                        End With
                        'Payroll Chandresh
                    Case CONST_VOUCHERTYPE_MASTER_EMPLOYEE
                        With oEnt
                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = txtEmployeePrefix.Text
                            .Sufix = txtEmployeeSuffix.Text
                            .Digit = txtEmployeeDigit.Text
                            .ShowYear = IIf(chkShowEmp.Checked, 1, 0)
                            .DocumentNoStartFrom = txtStartNoEmploye.Text
                        End With
                    Case Else

                        With oEnt
                            .Code = dtbVoucherType.Rows(intI)("Code")
                            .Name = dtbVoucherType.Rows(intI)("Name")
                            .CompanyCode = dtbVoucherType.Rows(intI)("CompanyCode")
                            .Prefix = ""
                            .Sufix = ""
                            .Digit = 4
                        End With
                End Select

                objDBError = oData.UpdateRecord(oEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function
                End If

            Next

            Call MsgBox("VoucherType Updated Successfully...!!", MsgBoxStyle.Information, Me.Text)
            Me.Close()
            Me.Dispose()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function

#End Region

#Region "Toolbar Button Events"

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If platinumTextbox.platinumTextBox.requiredFieldsCheck(Me) = True Then
            Call SaveData()
        Else
            MsgBox("There are required fields in the VoucherType!", MsgBoxStyle.Exclamation, Me.Text)
        End If

    End Sub
#End Region

#End Region

End Class