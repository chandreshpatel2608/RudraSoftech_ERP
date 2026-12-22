Imports Entities
Public Interface ILedger

    Function GetVoucherTypeWiseTransactionCode(ByVal intVoucherTypeCode As Integer, ByVal intCompanyCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime) As DataTable

    Function RebuildRetailSalesLedger(ByVal intHeaderCode As Integer, _
                                      ByVal intSalesAccountCode As Integer, _
                                      ByVal intCashAccountCode As Integer, _
                                      ByVal intCardAccountCode As Integer, _
                                      ByVal intVATAccountCode As Integer, _
                                      ByVal intAddVATAccountCode As Integer, _
                                      ByVal intDiscountAccountCode As Integer, _
                                      ByVal intBadDebtsAccountCode As Integer, _
                                      ByVal intCardChargesAccountCode As Integer _
                                      ) As DBError

    Function RebuildWholeSalesLedger(ByVal intHeaderCode As Integer, _
                                      ByVal intSalesAccountCode As Integer, _
                                      ByVal intCashAccountCode As Integer, _
                                      ByVal intCardAccountCode As Integer, _
                                      ByVal intVATAccountCode As Integer, _
                                      ByVal intAddVATAccountCode As Integer, _
                                      ByVal intCSTAccountCode As Integer, _
                                      ByVal intBadDebtsAccountCode As Integer, _
                                      ByVal intFreightAccountCode As Integer, _
                                      ByVal intCardChargesAccountCode As Integer _
                                      ) As DBError


    Function RebuildPurchaseLedger(ByVal intHeaderCode As Integer, _
                                      ByVal intPurchaseAccountCode As Integer, _
                                      ByVal intCashAccountCode As Integer, _
                                      ByVal intVATAccountCode As Integer, _
                                      ByVal intAddVATAccountCode As Integer, _
                                      ByVal intCSTAccountCode As Integer, _
                                      ByVal intDiscountAccountCode As Integer _
                                      ) As DBError

    Function RebuildPurchaseReturnLedger(ByVal intHeaderCode As Integer, _
                                      ByVal intPurchaseAccountCode As Integer, _
                                      ByVal intCashAccountCode As Integer, _
                                      ByVal intVATAccountCode As Integer, _
                                      ByVal intAddVATAccountCode As Integer, _
                                      ByVal intCSTAccountCode As Integer, _
                                      ByVal intDiscountAccountCode As Integer _
                                      ) As DBError


    Function RebuildBankPaymentLedger(ByVal intHeaderCode As Integer, _
                                      ByVal intBankChargesAccount As Integer, _
                                      ByVal intBadDebtsAccountCode As Integer _
                                      ) As DBError

    Function RebuildBankReceiptLedger(ByVal intHeaderCode As Integer, _
                                      ByVal intBankChargesAccount As Integer, _
                                      ByVal intBadDebtsAccountCode As Integer _
                                      ) As DBError

    Function RebuildCashPaymentLedger(ByVal intHeaderCode As Integer, _
                                      ByVal intBadDebtsAccountCode As Integer _
                                      ) As DBError

    Function RebuildCashReceiptLedger(ByVal intHeaderCode As Integer, _
                                      ByVal intBadDebtsAccountCode As Integer _
                                      ) As DBError

    Function RebuildJobWorkReceivedLedger(ByVal intHeaderCode As Integer, _
                                          ByVal intCashLedgerAccountCode As Integer, _
                                      ByVal intProductionAccountCode As Integer _
                                      ) As DBError


    Function GetOpeningBalanceDifference(ByVal intCompanyCode As Integer, _
                                    ByVal intYearCode As Integer _
                                    ) As DataTable



End Interface
