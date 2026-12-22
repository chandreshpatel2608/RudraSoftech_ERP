#Region " Imports "

Imports Business
Imports Entities
Imports System.IO

#End Region

Public Class frmParameterSetup

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oData As New Business.ParameterSetup
    Dim oEnt As New Entities.ParameterSetup
    Dim dtbParameterSetup As DataTable

    Dim oCompanyData As New Business.Company
    Dim dtbCompany As New DataTable

    Dim myDataView As DataView
    Dim strColorName As String

    Dim strDefaultBackColor As String = "-5192482"

    Dim dtbSetupInfo As New DataTable
    Dim oSetupInfoEnt As New Entities.SetupInfo
    Dim oSetupInfoData As New Business.SetupInfo

#End Region

#Region " Constants For Setup Info Grid "
    Private Const CONST_GRID_SETUP_CODE As Byte = 0
    Private Const CONST_GRID_SETUP_SETUPDATE As Byte = 1
    Private Const CONST_GRID_SETUP_SETUPAMOUNT As Byte = 2
    Private Const CONST_GRID_SETUP_AMCPERCENTAGE As Byte = 3
    Private Const CONST_GRID_SETUP_AMCAMOUNT As Byte = 4
    Private Const CONST_GRID_SETUP_AMCDUEDATE As Byte = 5
    Private Const CONST_GRID_SETUP_AMCRECEIVED As Byte = 6
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbParameterSetup = oData.SelectAllRecord()
            dtbCompany = oCompanyData.SelectAllRecord()

            If dtbCompany.Rows.Count > 0 Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                End With
            End If

            myDataView = New DataView(dtbParameterSetup)

            myDataView.RowFilter = "Code = " & ParameterSetup.DefaultCompanyCode
            cmbCompany.SelectedValue = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.NoOfCompanies
            txtNoOfCompaniesLicence.Text = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ReportPath
            txtReportPath.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.StockImagePath
            txtStockImagePath.Text = CStr(myDataView.Item(0)("Value"))


            myDataView.RowFilter = "Code = " & ParameterSetup.PanelColor
            txtPanelColor.BackColor = Drawing.Color.FromArgb(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.BackupPath
            txtBackupPath.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.DefaultEntryType
            cmbDefaultEntryType.SelectedIndex = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowZeroStock
            cmbShowZeroStock.SelectedIndex = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.CompanyWiseItemSell
            cmbCompanyWiseItemSell.SelectedIndex = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.DefaultBarCodeSize
            cmbDefaultBarCodeSize.SelectedIndex = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowPrintPreview
            cmbShowPrintPreview.SelectedIndex = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.SalesBillPrintMode
            cmbBillPrintMode.SelectedIndex = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.LicenceType
            cmbLicenceType.SelectedIndex = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.TotalUsage
            txtUsageTime.Text = CInt(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.LicenctTo
            txtLicenceTo.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ReportPath
            txtReportPath.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.StockImagePath
            txtStockImagePath.Text = CStr(myDataView.Item(0)("Value"))


            myDataView.RowFilter = "Code = " & ParameterSetup.SMSEnable
            cmbSMSEnabled.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ProductionEnable
            cmbProductionEnable.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.PortName
            txtPortName.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.AnalyticsActivated
            cmbDashBoardActivated.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.BusinessType
            cmbBusinessType.SelectedIndex = 0

            myDataView.RowFilter = "Code = " & ParameterSetup.AskBackupOnExit
            cmbAskBackupOnExit.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.CheckReturnItemSold
            cmbCheckReturnItemIsSold.SelectedIndex = CByte(myDataView.Item(0)("Value"))


            myDataView.RowFilter = "Code = " & ParameterSetup.DebtorsReceiptMode
            cmbDebtorsReceiptMode.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.CreditorsPaymentMode
            cmbCreditorsPaymentMode.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.CheckReturnItemSold
            cmbCheckReturnItemIsSold.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowCompanyWiseMasters
            cmbShowCompanyWiseMasters.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.WholesalesItemSearchBy
            cmbItemSearchBy.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.WholeSaleTaxInRate
            cmbTaxInRate.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.Payroll
            cmbPayrollEnable.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.SensorDetection
            cmbSensorDetection.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.CostRateInSalesBill
            cmbShowCostRateInRetail.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.WholeSalesDefaultSalesType
            cmbSalesType.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowExchangeAmountPanel
            cmbInvoiceType.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowExchangeAmountPanel
            cmbShowExchangeAmountPanel.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.CashDiscountOnWholeSaleBill
            cmbCashDiscountOnWholeSale.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowRetailSalesLastBill
            cmbShowRetailSalesLastBill.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            

            myDataView.RowFilter = "Code = " & ParameterSetup.ManualConfigureRetailSales
            cmbManualConfigureSalesBill.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowItemWiseSalesManInRetailSales
            cmbShowItemWiseSalesMan.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.ActivateCompanyBarcode
            cmbActivateCompanyBarcode.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.SetItemWiseTaxInWholeSaleBill
            cmbItemwiseTaxInWholeSales.SelectedIndex = CByte(myDataView.Item(0)("Value"))


            myDataView.RowFilter = "Code = " & ParameterSetup.CRMEnable
            cmbCRMEnable.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.AutoSizeIncrementInPurchase
            cmbAutoIncrementSizeInPurchase.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.RecordSearchType
            cmbRecordSearchType.SelectedIndex = CByte(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.RetailSalesDefaultNotes
            txtRetailSalesNotes.Text = CStr(myDataView.Item(0)("Value"))


            If ObjInfoCtl.UserCode = 1 Then
                pnlAdmin.Visible = True
                pnlAdmin.BringToFront()
                pnlNormalUser.Visible = False
                pnlNormalUser.SendToBack()
            Else
                pnlAdmin.Visible = False
                pnlAdmin.SendToBack()
                pnlNormalUser.Visible = True
                pnlNormalUser.BringToFront()

            End If

            Call LoadSetupInformation()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Set Toolbar Button "

    Public Sub SetToolBarButton(ByVal mode As frmMode)

        btnSave.Enabled = True

    End Sub

#End Region

#Region "Methods"

    Public Function SaveData() As Boolean
        Dim objDBError As New DBError
        Dim intI As Integer

        Try

            For intI = 0 To dtbParameterSetup.Rows.Count - 1

                Select Case CInt(dtbParameterSetup.Rows(intI)("Code"))

                    Case ParameterSetup.DefaultCompanyCode
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbCompany.SelectedValue
                        End With

                    Case ParameterSetup.NoOfCompanies

                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = CInt(txtNoOfCompaniesLicence.Text)
                        End With

                    Case ParameterSetup.ReportPath

                        With oEnt

                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = CStr(txtReportPath.Text)

                        End With

                    Case ParameterSetup.StockImagePath

                        With oEnt

                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = CStr(txtStockImagePath.Text)

                        End With


                    Case ParameterSetup.PanelColor
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = txtPanelColor.BackColor.ToArgb()
                        End With


                    Case ParameterSetup.BackupPath
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = txtBackupPath.Text
                        End With

                    Case ParameterSetup.LicenceType
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbLicenceType.SelectedIndex
                        End With

                    Case ParameterSetup.TotalUsage
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = Val(txtUsageTime.Text)
                        End With


                    Case ParameterSetup.LicenctTo
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = txtLicenceTo.Text
                        End With

                    Case ParameterSetup.DefaultEntryType
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbDefaultEntryType.SelectedIndex
                        End With

                    Case ParameterSetup.ShowZeroStock
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbShowZeroStock.SelectedIndex
                        End With

                    Case ParameterSetup.CompanyWiseItemSell
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbCompanyWiseItemSell.SelectedIndex
                        End With

                    Case ParameterSetup.DefaultBarCodeSize
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbDefaultBarCodeSize.SelectedIndex
                        End With

                    Case ParameterSetup.ShowPrintPreview
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbShowPrintPreview.SelectedIndex
                        End With

                    Case ParameterSetup.SalesBillPrintMode
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbBillPrintMode.SelectedIndex
                        End With


                    Case ParameterSetup.SMSEnable
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbSMSEnabled.SelectedIndex
                        End With

                    Case ParameterSetup.ProductionEnable
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbProductionEnable.SelectedIndex
                        End With


                    Case ParameterSetup.PortName
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = txtPortName.Text
                        End With

                    Case ParameterSetup.AnalyticsActivated
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbDashBoardActivated.SelectedIndex
                        End With

                    Case ParameterSetup.TotalUsage
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = txtUsageTime.Text
                        End With

                        'Case ParameterSetup.BusinessType
                        '    With oEnt
                        '        .Code = dtbParameterSetup.Rows(intI)("Code")
                        '        .Value = cmbBusinessType.SelectedIndex
                        '    End With

                    Case ParameterSetup.AskBackupOnExit
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbAskBackupOnExit.SelectedIndex
                        End With

                    Case ParameterSetup.CheckReturnItemSold
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbCheckReturnItemIsSold.SelectedIndex
                        End With

                    Case ParameterSetup.DebtorsReceiptMode
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbDebtorsReceiptMode.SelectedIndex
                        End With


                    Case ParameterSetup.CreditorsPaymentMode
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbCreditorsPaymentMode.SelectedIndex
                        End With


                    Case ParameterSetup.ShowCompanyWiseMasters
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbShowCompanyWiseMasters.SelectedIndex
                        End With


                    Case ParameterSetup.WholesalesItemSearchBy
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbItemSearchBy.SelectedIndex
                        End With

                    Case ParameterSetup.WholeSaleTaxInRate
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbTaxInRate.SelectedIndex
                        End With

                    Case ParameterSetup.Payroll
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbPayrollEnable.SelectedIndex
                        End With

                    Case ParameterSetup.SensorDetection
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbSensorDetection.SelectedIndex
                        End With

                    Case ParameterSetup.CostRateInSalesBill
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbShowCostRateInRetail.SelectedIndex
                        End With

                    Case ParameterSetup.WholeSalesDefaultSalesType
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbSalesType.SelectedIndex
                        End With

                    Case ParameterSetup.ShowExchangeAmountPanel
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbInvoiceType.SelectedIndex
                        End With

                    Case ParameterSetup.CashDiscountOnWholeSaleBill
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbCashDiscountOnWholeSale.SelectedIndex
                        End With


                    Case ParameterSetup.ShowRetailSalesLastBill
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbShowRetailSalesLastBill.SelectedIndex
                        End With

                        'Case ParameterSetup.ManageStockGroupWise
                        '    With oEnt
                        '        .Code = dtbParameterSetup.Rows(intI)("Code")
                        '        .Value = cmbManageStockGroupWise.SelectedIndex
                        '    End With

                    Case ParameterSetup.ManualConfigureRetailSales
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbManualConfigureSalesBill.SelectedIndex
                        End With

                    Case ParameterSetup.ShowItemWiseSalesManInRetailSales
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbShowItemWiseSalesMan.SelectedIndex
                        End With

                    Case ParameterSetup.ActivateCompanyBarcode
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbActivateCompanyBarcode.SelectedIndex
                        End With

                    Case ParameterSetup.SetItemWiseTaxInWholeSaleBill
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbItemwiseTaxInWholeSales.SelectedIndex
                        End With

                    Case ParameterSetup.CRMEnable
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbCRMEnable.SelectedIndex
                        End With


                    Case ParameterSetup.AutoSizeIncrementInPurchase
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbAutoIncrementSizeInPurchase.SelectedIndex
                        End With

                    Case ParameterSetup.RecordSearchType
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = cmbRecordSearchType.SelectedIndex
                        End With

                    Case ParameterSetup.RetailSalesDefaultNotes
                        With oEnt
                            .Code = dtbParameterSetup.Rows(intI)("Code")
                            .Value = txtRetailSalesNotes.Text
                        End With




                End Select

                If CInt(dtbParameterSetup.Rows(intI)("Code")) <> ParameterSetup.LastUpdatedOn Then

                    objDBError = oData.UpdateRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Function
                    End If
                End If


            Next

            Call UpdateGlobalParameter()

            Me.Close()
            Me.Dispose()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

#End Region

#Region " Update Global Parameters "

    Private Sub UpdateGlobalParameter()
        Dim objDBError As New Business.DBError
        Dim oMenuData As New Business.Menu

        Try

            dtbParameterSetup = New DataTable
            dtbParameterSetup = oData.SelectAllRecord()

            ObjInfoCtl.dtbAppParameter = New DataTable
            ObjInfoCtl.dtbAppParameter = dtbParameterSetup

            myDataView = New DataView(dtbParameterSetup)

            myDataView.RowFilter = "Code = " & ParameterSetup.NoOfCompanies
            ObjInfoCtl.NoOfCompaniesLicence = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.DefaultEntryType
            ObjInfoCtl.DefaultEntryType = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowZeroStock
            ObjInfoCtl.ShowZeroStock = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CompanyWiseItemSell
            ObjInfoCtl.CompanyWiseSellItem = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.DefaultBarCodeSize
            ObjInfoCtl.DefaultBarCodeSize = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowPrintPreview
            ObjInfoCtl.ShowPrintPreview = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SalesBillPrintMode
            ObjInfoCtl.BillPrintMode = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ReportPath
            ObjInfoCtl.ReportPath = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.StockImagePath
            ObjInfoCtl.StockImagePath = myDataView.Item(0)("Value")


            myDataView.RowFilter = "Code = " & ParameterSetup.SMSEnable
            ObjInfoCtl.SMSEnabled = myDataView.Item(0)("Value")

            If ObjInfoCtl.SMSEnabled = CONST_YES Then
                objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_SMS, CONST_YES)
            Else
                objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_SMS, CONST_NO)
            End If

            myDataView.RowFilter = "Code = " & ParameterSetup.ProductionEnable
            ObjInfoCtl.ProductionEnable = myDataView.Item(0)("Value")

            If ObjInfoCtl.ProductionEnable = CONST_YES Then
                objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_PRODUCTION, CONST_YES)
            Else
                objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_PRODUCTION, CONST_NO)
            End If

            myDataView.RowFilter = "Code = " & ParameterSetup.Payroll
            ObjInfoCtl.PayrollEnable = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CRMEnable
            ObjInfoCtl.CRMEnable = myDataView.Item(0)("Value")


            'If ObjInfoCtl.PayrollEnable = CONST_YES Then
            '    objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_PAYROLL, CONST_YES)
            'Else
            '    objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_PAYROLL, CONST_NO)
            'End If

            If ObjInfoCtl.CRMEnable = CONST_YES Then
                objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_CRM, CONST_YES)
            Else
                objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_CRM, CONST_NO)
            End If


            myDataView.RowFilter = "Code = " & ParameterSetup.PortName
            ObjInfoCtl.PortName = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.AnalyticsActivated
            ObjInfoCtl.DashBoardActivated = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.AskBackupOnExit
            ObjInfoCtl.AskBackupOnExit = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.BackupPath
            ObjInfoCtl.BackupPath = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CheckReturnItemSold
            ObjInfoCtl.CheckReturnItemIsSold = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.DebtorsReceiptMode
            ObjInfoCtl.DebtorsReceiptMode = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CreditorsPaymentMode
            ObjInfoCtl.CreditorsPaymentMode = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowCompanyWiseMasters
            ObjInfoCtl.ShowCompanyWiseMasters = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.WholesalesItemSearchBy
            ObjInfoCtl.WholeSalesItemSearchBy = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.WholeSaleTaxInRate
            ObjInfoCtl.WholeSalesTaxInRate = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SensorDetection
            ObjInfoCtl.SensorDetection = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CostRateInSalesBill
            ObjInfoCtl.ShowCostRateInRetailSales = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.WholeSalesDefaultSalesType
            ObjInfoCtl.WholeSalesDefaultSalesType = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowExchangeAmountPanel
            ObjInfoCtl.ShowExchangeAmountPanelInRetailBill = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CashDiscountOnWholeSaleBill
            ObjInfoCtl.CashDiscountOnWholeSaleBill = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowRetailSalesLastBill
            ObjInfoCtl.ShowRetailSalesLastBill = myDataView.Item(0)("Value")

            'myDataView.RowFilter = "Code = " & ParameterSetup.ManageStockGroupWise
            'ObjInfoCtl.ManageStockGroupWise = myDataView.Item(0)("Value")


            myDataView.RowFilter = "Code = " & ParameterSetup.ManualConfigureRetailSales
            ObjInfoCtl.ManualConfigureSalesBill = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowItemWiseSalesManInRetailSales
            ObjInfoCtl.ShowItemWiseSalesMan = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ActivateCompanyBarcode
            ObjInfoCtl.ActivateCompanyBarcode = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SetItemWiseTaxInWholeSaleBill
            ObjInfoCtl.SetItemWiseTaxInWholeSales = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.AutoSizeIncrementInPurchase
            ObjInfoCtl.AutoIncrementSizeInPurchase = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.RecordSearchType
            ObjInfoCtl.RecordSearchType = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.RetailSalesDefaultNotes
            ObjInfoCtl.RetailSalesDefaultNotes = myDataView.Item(0)("Value")



            If ObjInfoCtl.DashBoardActivated = CONST_YES Then
                objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_DASHBOARD, CONST_YES)
            Else
                objDBError = oMenuData.UpdateMenuStatus(CONST_MENU_DASHBOARD, CONST_NO)
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region "Toolbar Button Events"

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Call SaveData()

    End Sub
#End Region

#End Region

    Private Sub btnColorDialog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnColorDialog.Click
        ColorDialog1.AnyColor = True
        If ColorDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtPanelColor.BackColor = ColorDialog1.Color
            strColorName = ColorDialog1.Color.R & " , " & ColorDialog1.Color.R & ", " & ColorDialog1.Color.G & ", " & ColorDialog1.Color.B
        End If
    End Sub

    Private Sub btnSetDefault_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSetDefault.Click
        txtPanelColor.BackColor = Drawing.Color.FromArgb(strDefaultBackColor)
    End Sub

    Private Sub btnBackupPath_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBackupPath.Click
        If dlgBackupPath.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtBackupPath.Text = dlgBackupPath.SelectedPath
        End If
    End Sub

    Private Sub btnAMCDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAMCDetailAdd.Click
     
        Dim objDBError As New Business.DBError


        Try

            With oSetupInfoEnt
                .AMCAmount = txtAMCAmount.Text
                .AMCDueDate = Format(dtpSetupDate.Value.AddYears(1), "yyyy-MM-dd")
                .AMCPercentage = txtAMCPercentage.Text
                .AMCReceived = CONST_NO
                .SetupAmount = txtSoftwareCost.Text
                .SetupDate = Format(dtpSetupDate.Value, "yyyy-MM-dd")
            End With

            objDBError = oSetupInfoData.InsertRecord(oSetupInfoEnt)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                Call MsgBox(objDBError.ErrorDesc)
            End If

            Call LoadSetupInformation()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtAMCPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAMCPercentage.LostFocus
        If Val(txtSoftwareCost.Text) > 0 Then
            txtAMCAmount.Text = Format(Math.Round(CDbl(txtSoftwareCost.Text) * CDbl(txtAMCPercentage.Text) * 0.01), "#0.00")
        End If
    End Sub

    Private Sub LoadSetupInformation()
        Dim intColCount As Byte
        Try

            dtbSetupInfo = oSetupInfoData.SelectAllRecord()
            For Each column As DataColumn In dtbSetupInfo.Columns
                dgSetUpInfo.Columns(intColCount).DataPropertyName = dtbSetupInfo.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgSetUpInfo.DataSource = dtbSetupInfo.DefaultView
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub dgSetUpInfo_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSetUpInfo.CellContentClick
        Dim objDBError As New Business.DBError

        Try


            If e.ColumnIndex = CONST_GRID_SETUP_AMCRECEIVED Then

                dgSetUpInfo.EndEdit()

                With oSetupInfoEnt
                    .Code = dgSetUpInfo.Item(CONST_GRID_SETUP_CODE, dgSetUpInfo.CurrentRow.Index).Value
                    .AMCAmount = dgSetUpInfo.Item(CONST_GRID_SETUP_AMCAMOUNT, dgSetUpInfo.CurrentRow.Index).Value
                    .AMCDueDate = CDate(dgSetUpInfo.Item(CONST_GRID_SETUP_AMCDUEDATE, dgSetUpInfo.CurrentRow.Index).Value).AddYears(1)
                    .AMCPercentage = dgSetUpInfo.Item(CONST_GRID_SETUP_AMCPERCENTAGE, dgSetUpInfo.CurrentRow.Index).Value
                    .AMCReceived = dgSetUpInfo.Item(CONST_GRID_SETUP_AMCRECEIVED, dgSetUpInfo.CurrentRow.Index).Value
                    .SetupAmount = dgSetUpInfo.Item(CONST_GRID_SETUP_SETUPAMOUNT, dgSetUpInfo.CurrentRow.Index).Value
                    .SetupDate = dgSetUpInfo.Item(CONST_GRID_SETUP_SETUPDATE, dgSetUpInfo.CurrentRow.Index).Value
                End With

                objDBError = oSetupInfoData.UpdateRecord(oSetupInfoEnt)
                Call MsgBox("Setup Info Updates Successfully...!")

                Call LoadSetupInformation()

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try



    End Sub

    Private Sub btnGenerateLicence_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerateLicence.Click
        If File.Exists("C:\Windows\setuprudrasoftech.txt") = False Then
            My.Computer.FileSystem.WriteAllText("C:\Windows\setuprudrasoftech.txt", txtReportPath.Text, False)
            Call MsgBox("Licence Generated..!", MsgBoxStyle.Information, "Rudra Softech")
        End If

    End Sub
End Class