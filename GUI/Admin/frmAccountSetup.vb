#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmAccountSetup

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.AccountSetup
    Dim dtbAccountSetup As DataTable

    Dim oAccountData As New Business.Account
    Dim dtbAccount As DataTable

    Dim bolPurchaseAcHelp As Boolean = False
    Dim bolSalesAcHelp As Boolean = False
    Dim bolPurchaseVATAcHelp As Boolean = False
    Dim bolPurchaseAddVATAcHelp As Boolean = False
    Dim bolCashSalesAcHelp As Boolean = False
    Dim bolCardSalesAcHelp As Boolean = False
    Dim bolCashPurchaseAcHelp As Boolean = False
    Dim bolBadDebtsAcHelp As Boolean = False
    Dim bolBankChargesAcHelp As Boolean = False
    Dim bolDiscountAcHelp As Boolean = False
    Dim bolExciseAcHelp As Boolean = False
    Dim bolCessAcHelp As Boolean = False
    Dim bolHigherCessAcHelp As Boolean = False
    Dim bolCardCharngesAcHelp As Boolean = False
    Dim bolPurchaseCSTAcHelp As Boolean = False
    Dim bolFreightAcHelp As Boolean = False
    Dim bolSalaryAcHelp As Boolean = False
    Dim bolProductionAcHelp As Boolean = False
    Dim bolSalesVATAcHelp As Boolean = False
    Dim bolSalesAddVATAcHelp As Boolean = False
    Dim bolSalesCSTAcHelp As Boolean = False

    Dim bolCouponIssueAcHelp As Boolean = False
    Dim bolCouponExpenseAcHelp As Boolean = False

    Dim bolServiceTaxAcHelp As Boolean = False
    Dim bolLoanAcHelp As Boolean = False






#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim intI As Integer

        Try

            dtbAccount = oAccountData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            dtbAccountSetup = oData.SelectAllRecord(ObjInfoCtl.CompanyCode)

            For intI = 0 To dtbAccountSetup.Rows.Count - 1

                Select Case CInt(dtbAccountSetup.Rows(intI)("AccountSetupDescCode"))

                    Case AccountSetupDescCode.PurchaseAccount
                        txtPurchaseAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtPurchaseAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")
                    Case AccountSetupDescCode.SalesAccount
                        txtSalesAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtSalesAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.PurchaseVATAccount
                        txtPurchaseVATAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtPurchaseVATAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")


                    Case AccountSetupDescCode.PurchaseAddVATAccount
                        txtPurchaseAddVatAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtPurchaseAddVatAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")


                    Case AccountSetupDescCode.CashSalesAccount
                        txtCashSalesAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtCashSalesAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.CardSalesAccount
                        txtCardSalesAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtCardSalesAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.CashPurchaseAccount
                        txtCashPurchaseAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtCashPurchaseAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")
                    Case AccountSetupDescCode.BadDebtsAccount
                        txtBadDebtsAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtBadDebtsAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.DiscountAccount
                        txtDiscountAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtDiscountAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")


                    Case AccountSetupDescCode.ExciseAccount
                        txtExciseAc.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtExciseAc.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.CessAccount
                        txtCessAc.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtCessAc.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.HigherCessAccount
                        txtHigherCessAc.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtHigherCessAc.Text = dtbAccountSetup.Rows(intI)("AccountName")


                    Case AccountSetupDescCode.CardChargesAccount
                        txtCardChargesAc.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtCardChargesAc.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.PurchaseCSTAccount
                        txtPurchaseCSTAc.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtPurchaseCSTAc.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.FreightAccount
                        txtFreightAc.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtFreightAc.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.SalaryAccount
                        txtSalaryAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtSalaryAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.ProductionAccount
                        txtProductionAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtProductionAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.SalesVATAccount
                        txtSalesVATAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtSalesVATAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.SalesAddVATAccount
                        txtSalesAddVATAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtSalesAddVATAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.SalesCSTAccount
                        txtSalesCSTAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtSalesCSTAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.LoanAccount
                        txtLoanAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtLoanAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")

                    Case AccountSetupDescCode.ServiceTaxAccount
                        txtServiceTaxAccount.Tag = dtbAccountSetup.Rows(intI)("AccountCode")
                        txtServiceTaxAccount.Text = dtbAccountSetup.Rows(intI)("AccountName")


                End Select

            Next

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Button Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Help Button Click Event "

    Private Sub btnPurchaseAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPurchaseAcHelp.Click

        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False

        bolPurchaseAcHelp = True
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        bolCouponExpenseAcHelp = False
        bolCouponIssueAcHelp = False

        bolServiceTaxAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If


    End Sub

    Private Sub btnSalesAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalesAcHelp.Click
        bolServiceTaxAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolCouponExpenseAcHelp = False
        bolCouponIssueAcHelp = False

        bolPurchaseAcHelp = False

        bolProductionAcHelp = False
        bolSalesAcHelp = True
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If

    End Sub

    Private Sub btnAddVATAccountHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPurchaseAddVATAccountHelp.Click
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False

        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False

        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = True
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnVATAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPurchaseVATAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = True
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If

    End Sub

    Private Sub btnCardSalesAc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCardSalesAc.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = True
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnCashSalesAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCashSalesAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = True
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If

    End Sub

    Private Sub btnCashPurchaseAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCashPurchaseAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = True
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If

    End Sub

    Private Sub btnBadDebtsAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBadDebtsAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = True
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnCardChargesAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCardChargesAcHelp.Click

        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolCardCharngesAcHelp = True
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnDiscountAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDiscountAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = True
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnExciseAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExciseAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = True
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnCessAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCessAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = True
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False

        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnHigherCessAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHigherCessAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolHigherCessAcHelp = True
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnCSTAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPurchaseCSTAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolHigherCessAcHelp = False
        bolPurchaseCSTAcHelp = True
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnFreightAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFreightAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolHigherCessAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = True
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnSalaryAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalaryAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolHigherCessAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = True

        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnProductionAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProductionAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = True
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolHigherCessAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnSalesVATAc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalesVATAc.Click

        bolSalesVATAcHelp = True
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False

        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If


    End Sub

    Private Sub btnSalesAddVATAc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalesAddVATAc.Click

        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = True
        bolSalesCSTAcHelp = False

        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If


    End Sub

    Private Sub btnSalesCSTAc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalesCSTAc.Click

        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = True

        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If


    End Sub

    Private Sub btnCouponIssueAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCouponIssueAcHelp.Click

        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False

        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = True
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If


    End Sub

    Private Sub btnCouponExpenseAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCouponExpenseAcHelp.Click

        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False

        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = True
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If


    End Sub

    Private Sub btnServiceHelpAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnServiceHelpAcHelp.Click

        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False

        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = True
        bolCouponIssueAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolHigherCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = False
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If


    End Sub



    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchControl_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Dim ObjDBError As New Business.DBError

        Try

            If bolCashPurchaseAcHelp Then
                txtCashPurchaseAccount.Tag = r(0)
                txtCashPurchaseAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.CashPurchaseAccount, txtCashPurchaseAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            ElseIf bolCashSalesAcHelp Then
                txtCashSalesAccount.Tag = r(0)
                txtCashSalesAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.CashSalesAccount, txtCashSalesAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                Else
                    btnCashPurchaseAcHelp.Focus()
                End If


            ElseIf bolCardSalesAcHelp Then
                txtCardSalesAccount.Tag = r(0)
                txtCardSalesAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.CardSalesAccount, txtCardSalesAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                Else
                    btnCashPurchaseAcHelp.Focus()
                End If


            ElseIf bolPurchaseAcHelp Then

                txtPurchaseAccount.Tag = r(0)
                txtPurchaseAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.PurchaseAccount, txtPurchaseAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                Else
                    btnSalesAcHelp.Focus()
                End If

            ElseIf bolSalesAcHelp Then
                txtSalesAccount.Tag = r(0)
                txtSalesAccount.Text = r(1)


                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.SalesAccount, txtSalesAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                Else
                    btnPurchaseVATAcHelp.Focus()
                End If

            ElseIf bolPurchaseVATAcHelp Then
                txtPurchaseVATAccount.Tag = r(0)
                txtPurchaseVATAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.PurchaseVATAccount, txtPurchaseVATAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                Else
                    btnPurchaseAddVATAccountHelp.Focus()
                End If

            ElseIf bolPurchaseAddVATAcHelp Then
                txtPurchaseAddVatAccount.Tag = r(0)
                txtPurchaseAddVatAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.PurchaseAddVATAccount, txtPurchaseAddVatAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                Else
                    btnCashSalesAcHelp.Focus()
                End If

            ElseIf bolBadDebtsAcHelp Then
                txtBadDebtsAccount.Tag = r(0)
                txtBadDebtsAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.BadDebtsAccount, txtBadDebtsAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                Else
                    btnCardChargesAcHelp.Focus()
                End If


            ElseIf bolExciseAcHelp Then

                txtExciseAc.Tag = r(0)
                txtExciseAc.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.ExciseAccount, txtExciseAc.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                Else
                    btnExciseAcHelp.Focus()
                End If


            ElseIf bolDiscountAcHelp Then
                txtDiscountAccount.Tag = r(0)
                txtDiscountAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.DiscountAccount, txtDiscountAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If



            ElseIf bolCessAcHelp Then
                txtCessAc.Tag = r(0)
                txtCessAc.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.CessAccount, txtCessAc.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If


            ElseIf bolCardCharngesAcHelp Then
                txtCardChargesAc.Tag = r(0)
                txtCardChargesAc.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.CardChargesAccount, txtCardChargesAc.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If


            ElseIf bolHigherCessAcHelp Then
                txtHigherCessAc.Tag = r(0)
                txtHigherCessAc.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.HigherCessAccount, txtHigherCessAc.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            ElseIf bolPurchaseCSTAcHelp Then
                txtPurchaseCSTAc.Tag = r(0)
                txtPurchaseCSTAc.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.PurchaseCSTAccount, txtPurchaseCSTAc.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            ElseIf bolFreightAcHelp Then
                txtFreightAc.Tag = r(0)
                txtFreightAc.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.FreightAccount, txtFreightAc.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            ElseIf bolSalaryAcHelp Then
                txtSalaryAccount.Tag = r(0)
                txtSalaryAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.SalaryAccount, txtSalaryAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            ElseIf bolProductionAcHelp Then
                txtProductionAccount.Tag = r(0)
                txtProductionAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.ProductionAccount, txtProductionAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If


            ElseIf bolSalesVATAcHelp Then
                txtSalesVATAccount.Tag = r(0)
                txtSalesVATAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.SalesVATAccount, txtSalesVATAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            ElseIf bolSalesAddVATAcHelp Then
                txtSalesAddVATAccount.Tag = r(0)
                txtSalesAddVATAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.SalesAddVATAccount, txtSalesAddVATAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            ElseIf bolSalesCSTAcHelp Then
                txtSalesCSTAccount.Tag = r(0)
                txtSalesCSTAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.SalesCSTAccount, txtSalesCSTAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If



            ElseIf bolCouponIssueAcHelp Then
                txtCouponIssueAccount.Tag = r(0)
                txtCouponIssueAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.CouponIssueAccount, txtCouponIssueAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            ElseIf bolLoanAcHelp Then
                txtLoanAccount.Tag = r(0)
                txtLoanAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.LoanAccount, txtLoanAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If


            ElseIf bolCouponExpenseAcHelp Then
                txtCouponExpenseAccount.Tag = r(0)
                txtCouponExpenseAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.CouponExpenseAccount, txtCouponExpenseAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            ElseIf bolServiceTaxAcHelp Then
                txtServiceTaxAccount.Tag = r(0)
                txtServiceTaxAccount.Text = r(1)

                ObjDBError = oData.UpdateAccount(AccountSetupDescCode.ServiceTaxAccount, txtServiceTaxAccount.Tag, ObjInfoCtl.CompanyCode)
                If ObjDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Error : " & ObjDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If


            End If

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click
        dtbAccount = oAccountData.SelectInternalAccount(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
        If bolCashPurchaseAcHelp Then
            Call btnCashPurchaseAcHelp_Click(sender, e)
        ElseIf bolCashSalesAcHelp Then
            Call btnCashSalesAcHelp_Click(sender, e)
        ElseIf bolCardSalesAcHelp Then
            Call btnCardSalesAc_Click(sender, e)
        ElseIf bolPurchaseAcHelp Then
            Call btnPurchaseAcHelp_Click(sender, e)
        ElseIf bolProductionAcHelp Then
            Call btnProductionAcHelp_Click(sender, e)
        ElseIf bolSalesAcHelp Then
            Call btnSalesAcHelp_Click(sender, e)
        ElseIf bolPurchaseVATAcHelp Then
            Call btnVATAcHelp_Click(sender, e)
        ElseIf bolBadDebtsAcHelp Then
            Call btnBadDebtsAcHelp_Click(sender, e)
        ElseIf bolBankChargesAcHelp Then
            Call btnCardChargesAcHelp_Click(sender, e)
        ElseIf bolPurchaseAddVATAcHelp Then
            Call btnAddVATAccountHelp_Click(sender, e)
        ElseIf bolDiscountAcHelp Then
            Call btnDiscountAcHelp_Click(sender, e)
        ElseIf bolExciseAcHelp Then
            Call btnExciseAcHelp_Click(sender, e)
        ElseIf bolCessAcHelp Then
            Call btnCessAcHelp_Click(sender, e)
        ElseIf bolHigherCessAcHelp Then
            Call btnHigherCessAcHelp_Click(sender, e)
        ElseIf bolCardCharngesAcHelp Then
            Call btnCardChargesAcHelp_Click(sender, e)
        ElseIf bolFreightAcHelp Then
            Call btnFreightAcHelp_Click(sender, e)
        ElseIf bolPurchaseCSTAcHelp Then
            Call btnCSTAcHelp_Click(sender, e)
        ElseIf bolSalaryAcHelp Then
            Call btnSalaryAcHelp_Click(sender, e)
        ElseIf bolLoanAcHelp Then
            Call btnLoanAcHelp_Click(sender, e)
        ElseIf bolSalesVATAcHelp Then
            Call btnSalesVATAc_Click(sender, e)

        ElseIf bolSalesAddVATAcHelp Then
            Call btnSalesAddVATAc_Click(sender, e)

        ElseIf bolSalesCSTAcHelp Then
            Call btnSalesCSTAc_Click(sender, e)

        
        ElseIf bolCouponIssueAcHelp Then
            Call btnCouponIssueAcHelp_Click(sender, e)

        ElseIf bolCouponExpenseAcHelp Then
            Call btnCouponExpenseAcHelp_Click(sender, e)

        ElseIf bolServiceTaxAcHelp Then
            Call btnServiceHelpAcHelp_Click(sender, e)
        End If
    End Sub

    Private Sub btnLoanAcHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoanAcHelp.Click
        bolPurchaseAcHelp = False
        bolCouponExpenseAcHelp = False
        bolServiceTaxAcHelp = False
        bolCouponIssueAcHelp = False
        bolSalesVATAcHelp = False
        bolSalesAddVATAcHelp = False
        bolSalesCSTAcHelp = False
        bolProductionAcHelp = False
        bolSalesAcHelp = False
        bolPurchaseVATAcHelp = False
        bolCashSalesAcHelp = False
        bolCardSalesAcHelp = False
        bolCashPurchaseAcHelp = False
        bolBadDebtsAcHelp = False
        bolBankChargesAcHelp = False
        bolPurchaseAddVATAcHelp = False
        bolDiscountAcHelp = False
        bolExciseAcHelp = False
        bolCessAcHelp = False
        bolCardCharngesAcHelp = False
        bolHigherCessAcHelp = False
        bolPurchaseCSTAcHelp = False
        bolFreightAcHelp = False
        bolSalaryAcHelp = False
        bolLoanAcHelp = True
        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Account Help"

        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub
End Class
