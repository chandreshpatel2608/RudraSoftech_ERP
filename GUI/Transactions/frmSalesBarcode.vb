
#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms

Imports System.Collections.Generic

Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Drawing.Imaging
Imports System.Drawing.Printing

Imports System.Net

#End Region

Public Class frmSalesBarcode

    Inherits frmParent

    Dim _drillDownCode As Integer

#Region " Constants For Search Grid "

    Private Const Cons_Grid_Search_Code As Byte = 0
    Private Const Cons_Grid_Search_BillDate As Byte = 1
    Private Const Cons_Grid_Search_BillNo As Byte = 2
    Private Const Cons_Grid_Search_CustomerName As Byte = 3
    Private Const Cons_Grid_Search_CompanyName As Byte = 4
    Private Const Cons_Grid_Search_SalesType As Byte = 5
    Private Const Cons_Grid_Search_InvoiceType As Byte = 6
    Private Const Cons_Grid_Search_NetAmount As Byte = 7
    Private Const Cons_Grid_Search_RecievedAmount As Byte = 8
    Private Const Cons_Grid_Search_PendingAmount As Byte = 9
    Private Const Cons_Grid_Search_EntryTime As Byte = 10

#End Region

#Region " Constatn For Customer Search Grid "
    Private Const CONST_SEARCH_CUSTOMERGRID_CODE As Byte = 0
    Private Const CONST_SEARCH_CUSTOMERGRID_NAME As Byte = 1
#End Region

#Region " Constant For Tag Item Search Grid "

    Private Const CONST_SEARCH_TAGITEMGRID_CODE As Byte = 0
    Private Const CONST_SEARCH_TAGITEMGRID_ITEMCODE As Byte = 1
    Private Const CONST_SEARCH_TAGITEMGRID_BARCODE As Byte = 2
    Private Const CONST_SEARCH_TAGITEMGRID_ITEMNAME As Byte = 3
    Private Const CONST_SEARCH_TAGITEMGRID_DATE As Byte = 4
    Private Const CONST_SEARCH_TAGITEMGRID_SIZENAME As Byte = 5
    Private Const CONST_SEARCH_TAGITEMGRID_COLORNAME As Byte = 6
    Private Const CONST_SEARCH_TAGITEMGRID_DESIGNNO As Byte = 7
    Private Const CONST_SEARCH_TAGITEMGRID_LOTNO As Byte = 8
    Private Const CONST_SEARCH_TAGITEMGRID_QUANTITY As Byte = 9
    Private Const CONST_SEARCH_TAGITEMGRID_UOM As Byte = 10
    Private Const CONST_SEARCH_TAGITEMGRID_TAGPRICE As Byte = 11
    Private Const CONST_SEARCH_TAGITEMGRID_DISCOUNTPERCENTAGE As Byte = 12
    Private Const CONST_SEARCH_TAGITEMGRID_COSTPRICE As Byte = 13
    Private Const CONST_SEARCH_TAGITEMGRID_CALCREQUIRED As Byte = 14
    Private Const CONST_SEARCH_TAGITEMGRID_VATPERCENTAGE As Byte = 15
    Private Const CONST_SEARCH_TAGITEMGRID_ADD_VAT_PERCENTAGE As Byte = 16
#End Region

#Region " Constants Detail For Grid "

    Private Const Cons_Grid_Detail_RowStatus As Byte = 0
    Private Const Cons_Grid_Detail_SequenceNo As Byte = 1
    Private Const Cons_Grid_Detail_Code As Byte = 2
    Private Const Cons_Grid_Detail_HeaderCode As Byte = 3
    Private Const Cons_Grid_Detail_ItemCode As Byte = 4
    Private Const Cons_Grid_Detail_TagItemCode As Byte = 5
    Private Const Cons_Grid_Detail_BarCode As Byte = 6
    Private Const Cons_Grid_Detail_ItemName As Byte = 7
    Private Const Cons_Grid_Detail_Size As Byte = 8
    Private Const Cons_Grid_Detail_Quantity As Byte = 9
    Private Const Cons_Grid_Detail_UOM As Byte = 10
    Private Const Cons_Grid_Detail_PCs As Byte = 11
    Private Const Cons_Grid_Detail_Rate As Byte = 12
    Private Const Cons_Grid_Detail_LessPercentage As Byte = 13
    Private Const Cons_Grid_Detail_LessAmount As Byte = 14
    Private Const Cons_Grid_Detail_NetRate As Byte = 15
    Private Const Cons_Grid_Detail_VATPercentage As Byte = 16
    Private Const Cons_Grid_Detail_VATAmount As Byte = 17
    Private Const Cons_Grid_Detail_AddVATPercentage As Byte = 18
    Private Const Cons_Grid_Detail_AddVATAmount As Byte = 19
    Private Const Cons_Grid_Detail_Amount As Byte = 20
    Private Const Cons_Grid_Detail_ProfitAmount As Byte = 21
    Private Const Cons_Grid_Detail_AddCharges As Byte = 22
    Private Const Cons_Grid_Detail_ItemNotes As Byte = 23
    Private Const Cons_Grid_Detail_QuantityDescription As Byte = 24
    Private Const Cons_Grid_Detail_OrigionalQuantity As Byte = 25
    Private Const Cons_Grid_Detail_StockType As Byte = 26
    Private Const Cons_Grid_Detail_ItemImage As Byte = 27
    Private Const Cons_Grid_Detail_RecordDelete As Byte = 28
    Private Const Cons_Grid_Detail_IsReturnItem As Byte = 29
    Private Const Cons_Grid_Detail_AdditionalDetail As Byte = 30

    Private Const Cons_Grid_Detail_SizeCode As Byte = 31
    Private Const Cons_Grid_Detail_ColorCode As Byte = 32
    Private Const Cons_Grid_Detail_DesignCode As Byte = 33
    Private Const Cons_Grid_Detail_LotNoCode As Byte = 34
    Private Const Cons_Grid_Detail_Delivered As Byte = 35
    Private Const Cons_Grid_Detail_SalesManCode As Byte = 36
    Private Const Cons_Grid_Detail_SalesManName As Byte = 37


#End Region

#Region " Const For Return Item Help Grid "

    Private Const CONST_ITEMHELP_SALESHEADERCODE As Byte = 0
    Private Const CONST_ITEMHELP_DOCUMENTNO As Byte = 1
    Private Const CONST_ITEMHELP_DATE As Byte = 2
    Private Const CONST_ITEMHELP_TAGITEMCODE As Byte = 3
    Private Const CONST_ITEMHELP_ITEMNAME As Byte = 4
    Private Const CONST_ITEMHELP_QUANTITY As Byte = 5
    Private Const CONST_ITEMHELP_NETRATE As Byte = 6
    Private Const CONST_ITEMHELP_COSTRATE As Byte = 7
    Private Const CONST_ITEMHELP_VATPercentage As Byte = 8
    Private Const CONST_ITEMHELP_VATAmount As Byte = 9
    Private Const CONST_ITEMHELP_AddVatPercentage As Byte = 10
    Private Const CONST_ITEMHELP_AddVatAmount As Byte = 11
    Private Const CONST_ITEMHELP_CalculatorRequired As Byte = 12
    Private Const CONST_ITEMHELP_BarCode As Byte = 13

#End Region

#Region " Private Properties & Methods "
    Dim bolDocumentNoChange As Boolean = False

    Dim datEntryTime As Date
    Dim dblYearlySalesAmount As Double
    'Dim dblCompanyVatPercenatage As Double
    'Dim dblCompanyADDVatPercentage As Double
    Dim bolManualDiscount As Boolean = False
    Dim dtbReportData As New DataTable

    Dim intSelectedCode As Integer

    Dim oCouponIssueData As New Business.CouponIssueDetail
    Dim oCouponIssueEnt As New Entities.CouponIssueDetail

    Dim oGetRecordSet As New Business.GetRecordSet

    Dim oHeaderData As New Business.SalesHeader
    Dim oHeaderEnt As New Entities.SalesHeader

    Dim oDetailData As New Business.SalesDetail
    Dim oDetailEnt As New Entities.SalesDetail

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem

    Dim oItemEnt As New Entities.Item
    Dim oItemData As New Business.Item
    Dim dtbWithoutStockItem As DataTable

    Dim oItemCategoryTaxDetailEnt As New Entities.ItemCategoryTaxDetail
    Dim oItemCategoryTaxDetailData As New Business.ItemCategoryTaxDetail

    Dim oCompanyData As New Business.Company
    Dim oEntCompany As New Entities.Company

    Dim OAccountData As New Business.Account
    Dim dtbAccount As New DataTable


    Dim OCustomerData As New Business.Customer
    Dim OCustomerEnt As New Entities.Customer

    Dim OCustomerCityData As New Business.City
    Dim OCustomerCityEnt As New Entities.City

    Dim OCustomerGroupData As New Business.CustomerGroup
    Dim OCustomerGroupEnt As New Entities.CustomerGroup

    Dim OSalesManData As New Business.SalesMan
    Dim OSalesManEnt As New Entities.Salesman

    Dim OTaxDetail As New Business.TaxDetail

    Dim oAccountSetup As New Business.AccountSetup

    Dim oItemCategoryEnt As New Entities.ItemCategory
    Dim oItemCategoryData As New Business.ItemCategory
    Dim oUOMData As New Business.UOM
    Dim oUOMEnt As New Entities.UOM

    Dim btyCalculatorRequired As Byte
    'Document No Variables
    Dim intVoucherType As Integer
    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Grid Row Position
    Dim intRowPosition As Integer

    Dim dtbTagItem As New DataTable
    Dim dtbReturnItem As New DataTable
    Dim dtbSalesMan As New DataTable
    Dim dtbCustomerGroup As New DataTable
    'Dim dtbTaxRate As New DataTable
    Dim dtbCompany As New DataTable
    Dim dtbSearchCompany As New DataTable
    Dim dtbCustomerItemWiseSales As New DataTable
    Dim dtbCouponData As New DataTable


    Dim dtbCustomerLedger As DataTable
    Dim dtbSalesEntry As DataTable

    'Help Constants

    Dim bolCustomerCityHelp As Boolean = False
    Dim bolCustomerGroupHelp As Boolean = False
    Dim bolCustomerHelp As Boolean = False
    Dim bolTagItemHelp As Boolean = False
    Dim bolItemHelpBySearch As Boolean = False
    Dim bolTagItemHelpBySearch As Boolean = False

    Dim bolReturnItemHelp As Boolean = False
    Dim bolSalesManHelp As Boolean = False
    Dim bolItemSalesManHelp As Boolean = False
    Dim bolSalesHistory As Boolean = False
    Dim bolWithoutStockItem As Boolean = False
    Dim bolFromCouponCodeHelp As Boolean = False
    Dim bolToCouponCodeHelp As Boolean = False

    Dim bolFormLoad As Boolean = True
    Dim bolEditFromCalculator As Boolean = False

    Dim bolLegalItemExist As Boolean = False
    Dim bolIllegalItemExist As Boolean = False

    Dim bolEditLegalItemExist As Boolean = False
    Dim bolEditIllegalItemExist As Boolean = False

    'Tax Percentage
    Dim dblVATPercentage As Double
    Dim dblAdditionalVATPercentage As Double
    Dim dblItemOrigionalQuantity As Double

    Dim dblActualRate As Double


    Dim dblItemCostPrice As Double
    Dim dblProfitAmount As Double
    Dim dblTotalProfitAmount As Double
    Dim strQuantityDescription As String

    Dim myDataView As DataView

    'Ledger Posting
    Dim intSalesLedgerAccount As Integer
    Dim intCashLedgerAccount As Integer
    Dim intCardLedgerAccount As Integer
    Dim intCardChargesLedgerAccount As Integer
    Dim intVATAccount As Integer
    Dim intAddVATAccount As Integer
    Dim intDiscountAccount As Integer
    Dim intBadDebtsAccount As Integer

    Dim intServiceTaxAccount As Integer
    Dim intCessAccount As Integer
    Dim intHigherCessAccount As Integer
    Dim intCouponAccount As Integer

    Dim intSalesHistoryItemCode As Integer
    Dim intCustomerGroupCode As Integer

    Dim btyEntryType As Byte
    Dim btyStockType As Byte

    Dim bolHelpCloseByEscape As Boolean = False

    'Sales Detail Variables
    Dim dblTotalVATAmount As Double
    Dim dblTotalAddVATAmount As Double
    Dim strItemUOM As String
    Dim strItemName As String
    Dim strBarCode As String
    Dim strSize As String
    Dim dblQuantity As Double
    Dim dblRate As Double
    Dim dblNetRate As Double
    Dim dblItemAmount As Double
    Dim btyIsReturnItem As Byte

    Dim intItemCode As Integer

    Dim intSizeCode As Integer
    Dim intColorCode As Integer
    Dim intDesignCode As Integer
    Dim intLotNoCode As Integer


    Dim dblItemDiscountPercentage As Double
    Dim dblItemDiscountAmount As Double

    'Printing 
    Dim m_streams As IList(Of IO.Stream)
    Dim ps As Printing.PrinterSettings ' populated with a return from a PrintDialog
    Dim m_currentPageIndex As Integer

    'Legal Bill Data
    Dim dblDiscountAmountLegal As Double
    Dim dblDiscountPercentageLegal As Double
    Dim dblGrossAmountLegal As Double
    Dim dblNetAmountLegal As Double
    Dim dblTotalProfitAmountLegal As Double
    Dim dblRoundOffAmountLegal As Double
    Dim dblReceivedAmountCashLegal As Double
    Dim dblReceivedAmountCardLegal As Double
    Dim dblOutStandingAmountLegal As Double
    Dim dblSalesReturnAmountLegal As Double

    'Ilegal Bill Data

    Dim dblDiscountAmountILegal As Double
    Dim dblDiscountPercentageILegal As Double
    Dim dblGrossAmountILegal As Double
    Dim dblNetAmountILegal As Double
    Dim dblTotalProfitAmountILegal As Double
    Dim dblRoundOffAmountILegal As Double
    Dim dblReceivedAmountCashILegal As Double
    Dim dblReceivedAmountCardILegal As Double
    Dim dblOutStandingAmountILegal As Double
    Dim dblSalesReturnAmountILegal As Double

    Public dblFinalDiscountPercentage As Double

    Dim dblTestGrossAmountLegal As Double
    Dim dblTestGrossAmountOther As Double
    Dim dblTestSalesReturnAmountLegal As Double
    Dim dblTestSalesReturnAmountOther As Double
    Dim dblTestCashReceivedAmountLegal As Double
    Dim dblTestCashReceivedAmountOther As Double
    Dim dblTestNetAmountLegal As Double
    Dim dblTestNetAmountOther As Double
    Dim dblTestOutStandingAmountLegal As Double
    Dim dblTestOutStandingAmountOther As Double
    Dim dblTestFinalDiscountAmountLegal As Double
    Dim dblTestFinalDiscountAmountOther As Double

    Dim intItemSalesManCode As Integer
    Dim strItemSalesManName As String

#End Region

#Region " Form_Load "

    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then

            Me.BackColor = Drawing.Color.LightSteelBlue

            Me.tabEntry.BackColor = Drawing.Color.LightSteelBlue
            Me.tabSearch.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlEntry.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlSearch.BackColor = Drawing.Color.LightSteelBlue
            'Me.pnlSalesReturnTab.BackColor = Drawing.Color.LightSteelBlue
            Me.grpBillSummary.BackColor = Drawing.Color.LightSteelBlue

            btyEntryType = btyPassEntryType

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

            cmbInvoiceType.Enabled = True

            lblCustomerBalance.ForeColor = Drawing.Color.Red

        Else

            'If TabControlMain.SelectedTab.TabIndex = 1 Or bolEditRecord Then

            Me.BackColor = Drawing.Color.RosyBrown

            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlEntry.BackColor = Drawing.Color.RosyBrown
            Me.pnlSearch.BackColor = Drawing.Color.RosyBrown
            Me.grpBillSummary.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

            cmbInvoiceType.Enabled = False
            lblCustomerBalance.ForeColor = Drawing.Color.Yellow

            'End If

        End If

    End Sub

#Region " Form Load Event "

    Public Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            If ObjInfoCtl.CRMEnable = CONST_YES Then
                pnlCouponDetail.Visible = True
            End If

            ps = New Printing.PrinterSettings

            dtbCompany = oCompanyData.SelectAllRecord()
            If dtbCompany.Rows.Count > 0 Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                    .SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If

            dtbAccount = OAccountData.SelectAllARAPAccounts(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbSalesMan = OSalesManData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbCustomerGroup = OCustomerGroupData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbWithoutStockItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)


            If _drillDownCode = 0 Then
                Call ResetHeaderControl()
                Call ResetDetailControl()
                SetToolBarButton(frmMode.Add)
            Else
                Call GetDefaultVoucherTypeDetail()
            End If

            bolFormLoad = False

            If _drillDownCode <> 0 Then

                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(_drillDownCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
                pnlEntry.Enabled = False
            End If

            If ObjInfoCtl.ShowItemWiseSalesMan = CONST_NO Then
                dgSales.Columns(Cons_Grid_Detail_SalesManName).Visible = False
            End If

            txtBarCode.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Form Key Down Event "

    Private Sub frm_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        Dim objDBError As New Business.DBError
        Try
            oDetailData.DeleteAllTempSalesItemRecords(ObjInfoCtl.UserCode)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Record Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolCustomerHelp Then

                grpAddCustomer.Visible = True
                grpAddCustomer.BringToFront()

                txtNewCustomerName.Text = dgCustomerHelp.txtSearch.Text
                txtNewCustomerGroup.Tag = 0
                txtNewCustomerGroup.Text = ""
                txtNewCustomerMobileNo.Text = ""
                txtCustomerAddress1.Text = ""
                txtCustomerAddress2.Text = ""

                txtNewCustomerName.Focus()

            ElseIf bolSalesManHelp Then

                frmMaster = New frmSalesMan
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSalesMan = OSalesManData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbSalesMan
                    SearchGrid.HelpField = "SalesManName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Sales Man Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolCustomerCityHelp Then

                frmMaster = New frmCity
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbCustomerGroup = OCustomerGroupData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbCustomerGroup
                    SearchGrid.HelpField = "CustomerGroupName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Customer Group Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolWithoutStockItem Then

                frmMaster = New frmItem
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbWithoutStockItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbWithoutStockItem
                    SearchGrid.HelpField = "ItemName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Without Stock Item Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolCustomerGroupHelp Then

                frmMaster = New frmCustomerGroup
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    SearchGrid.dtTable = ObjInfoCtl.dtbCityHelp
                    SearchGrid.HelpField = "CityName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Customer City Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolTagItemHelp Then

                frmMaster = New frmStock
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbTagItem = oTagItemData.SelectAllForSalesRecord(ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbTagItem
                    SearchGrid.HelpField = "ItemName"
                    SearchGrid.LoadDataTableData = True

                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ITEMCODE).Visible = False
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_COSTPRICE).Visible = False
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CALCREQUIRED).Visible = False
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_VATPERCENTAGE).Visible = False
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ADD_VAT_PERCENTAGE).Visible = False
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_DISCOUNTPERCENTAGE).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Item Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"
                End If

            End If



        ElseIf e.KeyCode = Keys.F2 Then

            Call btnSave_Click(sender, e)

        ElseIf (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
            End If

        ElseIf e.KeyCode = Keys.F9 Then

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
                btyEntryType = CONST_ENTRYTYPE_LEGAL
            End If


        End If

    End Sub

#End Region

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()
        Dim objDBError As New Business.DBError

        With Me

            intItemSalesManCode = 0
            strItemSalesManName = ""
            dtbCouponData = New DataTable

            bolDocumentNoChange = False
            bolLegalItemExist = True
            bolIllegalItemExist = False

            .lblCustomerBalance.Text = ""
            .lblLastVisitOn.Text = ""
            .lblYearlySales.Text = ""



            .cmbInvoiceType.SelectedIndex = ObjInfoCtl.ShowExchangeAmountPanelInRetailBill
            .cmbSalesType.SelectedIndex = CONST_SALESTYPE_CASH
            .cmbCompany.Enabled = True
            .cmbInvoiceType.Enabled = True

            .chkReturnItem.Checked = False

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call GetDefaultVoucherTypeDetail()

            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""
            .txtCustomerPrintName.Text = ""
            .txtCustomerMobileNo.Text = ""

            .dtpBillDate.Value = Date.Today

            .txtSalesMan.Tag = 0
            .txtSalesMan.Text = ""

            .txtFinalDiscount.Text = Format(0, "#0.00")
            .txtAdditionalAmount.Text = Format(0, "#0.00")
            .txtFinalDiscountPercentage.Text = Format(0, "#0.000")
            .txtSalesReturnAmount.Text = Format(0, "#0.00")
            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtGrossAmount.BackColor = Drawing.Color.Black
            '.txtTotalPcs.Text = 0

            dblTotalAddVATAmount = Format(0, "#0.00")
            dblTotalVATAmount = Format(0, "#0.00")

            .txtNetBillAmount.Text = Format(0, "#0.00")
            .txtOutStandingAmount.Text = Format(0, "#0.00")
            .txtReceivedAmount.Text = Format(0, "#0.00")
            .txtReceivedAmountCard.Text = Format(0, "#0.00")

            .txtCardSwapCharges.Text = 0
            .txtReceivedAmount.Enabled = True
            .txtReceivedAmountCard.Enabled = True

            .txtNotes.Text = ObjInfoCtl.RetailSalesDefaultNotes
            .txtRoundOff.Text = Format(0, "#0.00")

            .dgSales.Rows.Clear()
            .dgSales.RowCount = 0

            intSelectedCode = 0

            'Legal Bill Data
            dblDiscountAmountLegal = 0
            dblDiscountPercentageLegal = 0
            dblGrossAmountLegal = 0
            dblNetAmountLegal = 0
            dblTotalProfitAmountLegal = 0
            dblRoundOffAmountLegal = 0
            dblReceivedAmountCashLegal = 0
            dblReceivedAmountCardLegal = 0
            dblOutStandingAmountLegal = 0
            dblSalesReturnAmountLegal = 0

            'Ilegal Bill Data

            dblDiscountAmountILegal = 0
            dblDiscountPercentageILegal = 0
            dblGrossAmountILegal = 0
            dblNetAmountILegal = 0
            dblTotalProfitAmountILegal = 0
            dblRoundOffAmountILegal = 0
            dblReceivedAmountCashILegal = 0
            dblReceivedAmountCardILegal = 0
            dblOutStandingAmountILegal = 0
            dblSalesReturnAmountILegal = 0

            dblFinalDiscountPercentage = 0

            dblTestGrossAmountLegal = 0
            dblTestGrossAmountOther = 0
            dblTestSalesReturnAmountLegal = 0
            dblTestSalesReturnAmountOther = 0

            dblTestCashReceivedAmountLegal = 0
            dblTestCashReceivedAmountOther = 0

            dblTestNetAmountLegal = 0
            dblTestNetAmountOther = 0
            dblTestOutStandingAmountLegal = 0
            dblTestOutStandingAmountOther = 0
            dblTestFinalDiscountAmountLegal = 0
            dblTestFinalDiscountAmountOther = 0

            txtGrossLegal.Text = dblTestGrossAmountLegal
            txtGrossOther.Text = dblTestGrossAmountOther

            txtSalesReturnLegal.Text = dblTestSalesReturnAmountLegal
            txtSalesReturnOther.Text = dblTestSalesReturnAmountOther

            txtCashReceivedLegal.Text = dblTestCashReceivedAmountLegal
            txtCashReceivedOther.Text = dblTestCashReceivedAmountOther

            txtCardReceivedLegal.Text = 0
            txtCardReceivedOther.Text = 0

            txtNetBillLegal.Text = dblTestNetAmountLegal
            txtNetBillOther.Text = dblTestNetAmountOther
            txtDiscountLegal.Text = dblTestFinalDiscountAmountLegal
            txtDiscountOther.Text = dblTestFinalDiscountAmountOther

            txtOutStandingLegal.Text = dblTestOutStandingAmountLegal
            txtOutStandingOther.Text = dblTestOutStandingAmountOther

            dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_PCs).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_LessAmount).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_Amount).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_Rate).HeaderText = ""

            .txtCouponAmount.Text = Format(0, "#0.00")
            .txtFromCouponCode.Tag = 0
            .txtFromCouponCode.Text = ""

            .txtToCouponCode.Tag = 0
            .txtToCouponCode.Text = ""

        End With


        objDBError = oDetailData.DeleteAllTempSalesItemRecords(ObjInfoCtl.UserCode)

        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

    End Sub

#End Region

#Region " Reset Detail Control "

    Private Sub ResetDetailControl()
        With Me
            .txtBarCode.Tag = 0
            .txtBarCode.Text = ""

            strItemName = ""
            strBarCode = ""
            strSize = ""
            strItemUOM = ""
            strQuantityDescription = ""
            intItemCode = 0
            intSizeCode = 0
            intColorCode = 0
            intDesignCode = 0
            intLotNoCode = 0

            dblItemAmount = 0
            dblQuantity = 0
            dblRate = 0
            dblItemDiscountPercentage = 0
            dblItemDiscountAmount = 0
            dblNetRate = 0
            dblItemOrigionalQuantity = 0
            dblVATPercentage = 0
            dblAdditionalVATPercentage = 0

            btyIsReturnItem = 0
            btyStockType = CONST_ENTRYTYPE_LEGAL

        End With

    End Sub

#End Region

#End Region

#Region " Set Tool Bar Buttons "

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Visible = True
        btnAddSeparator.Visible = True
        btnEdit.Visible = True
        btnEditSeparator.Visible = True
        btnSave.Visible = True
        btnSaveSeparator.Visible = True
        btnDelete.Visible = True
        btnDeleteSeparator.Visible = True
        btnCancel.Visible = True
        btnCancelSeparator.Visible = True
        btnPrint.Visible = True
        btnPrintSeparator.Visible = True
        btnJV.Visible = True
        btnJVSeperator.Visible = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then


            btnAdd.Visible = False
            btnAddSeparator.Visible = False

            If mode = frmMode.Edit Then

                btnDelete.Visible = True
                btnDeleteSeparator.Visible = True

                btnEdit.Visible = True
                btnEditSeparator.Visible = True

                btnSave.Visible = False
                btnSaveSeparator.Visible = False

            Else
                btnDelete.Visible = False
                btnDeleteSeparator.Visible = False

                btnEdit.Visible = False
                btnEditSeparator.Visible = False

            End If

            btnPrint.Visible = False
            btnPrintSeparator.Visible = False

            btnJV.Visible = False
            btnJVSeperator.Visible = False

        ElseIf mode = frmMode.Search Then

            'btnAdd.Visible = False
            'btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False

            Call LoadDataInGrid()
            Call ResetSearchControl()

        ElseIf mode = frmMode.View Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False

        End If
    End Sub

#End Region

#Region " Get VoucherType Detail "

    Private Sub GetIlegalVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType

        Try

            OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_SALES_RETAIL)

            intVoucherType = CONST_VOUCHERTYPE_SALES_RETAIL

            If OVoucherEnt IsNot Nothing Then

                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix
                    DocumentNoDigit = .Digit
                End With

                strDocumentNo = Format(Now(), "ddMMHHmm")

                'strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNoIllegal(cmbCompany.SelectedValue, _
                '                                                   ObjInfoCtl.YearCode, intVoucherType)), strDocumentNoFormat)

                lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim
                txtDocumentNo.Text = strDocumentNo

                'lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim

            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", "Sales VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try
    End Sub

    Private Sub GetDefaultVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType

        Dim intI As Byte

        Try

            If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_RETAIL Then

                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_SALES_RETAIL)
                intVoucherType = CONST_VOUCHERTYPE_SALES_RETAIL

            ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then

                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_SALES_TAX)
                intVoucherType = CONST_VOUCHERTYPE_SALES_TAX

            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_ESTIMATE)
                intVoucherType = CONST_VOUCHERTYPE_ESTIMATE

            End If

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix & "/" & ObjInfoCtl.strYearShortName
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"
                    For intI = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With

                strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNo(cmbCompany.SelectedValue, _
                                                                        ObjInfoCtl.YearCode, _
                                                                        intVoucherType)), strDocumentNoFormat)


                lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim
                txtDocumentNo.Text = strDocumentNo

            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", "Sales VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try
    End Sub

#End Region

#Region " Help Button Click Event "

    Private Sub btnCustomerHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
        bolCustomerCityHelp = False
        bolCustomerGroupHelp = False
        bolCustomerHelp = True
        bolTagItemHelp = False
        bolTagItemHelpBySearch = False
        bolItemHelpBySearch = False
        bolSalesManHelp = False
        bolItemSalesManHelp = False
        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = False
        bolFromCouponCodeHelp = False
        bolToCouponCodeHelp = False

        SearchGrid.dtTable = dtbAccount
        SearchGrid.HelpField = "AccountName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.txtSearch.Text = ""

        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_CUSTOMERGRID_CODE).Visible = False

        SearchGrid.txtSearch.Focus()
        lblHelpName.Text = "Customer Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"

    End Sub

    Private Sub btnItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemHelp.Click

        dtbTagItem = New DataTable

        If chkReturnItem.Checked Then
            dtbTagItem = oTagItemData.SelectRetailSoldItemHelp(cmbCompany.SelectedValue, ObjInfoCtl.CompanyWiseSellItem, txtCustomer.Tag)
        Else
            dtbTagItem = oTagItemData.SelectAllForSalesRecord(ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)
        End If

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCustomerCityHelp = False
        bolCustomerGroupHelp = False
        bolCustomerHelp = False
        bolTagItemHelp = False
        bolTagItemHelpBySearch = True
        bolSalesManHelp = False
        bolItemSalesManHelp = False
        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = False
        bolFromCouponCodeHelp = False
        bolToCouponCodeHelp = False

        SearchGrid.txtSearch.Text = ""
        SearchGrid.dtTable = dtbTagItem
        SearchGrid.HelpField = "ItemName"
        SearchGrid.LoadDataTableData = True

        For intx As Integer = 0 To SearchGrid.SearchGridNew.ColumnCount - 1
            SearchGrid.SearchGridNew.Columns(intx).Visible = True
        Next

        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ITEMCODE).Visible = False
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_DATE).Visible = False

        If ObjInfoCtl.ShowCostRateInRetailSales = CONST_NO Then
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_COSTPRICE).Visible = False
        End If

        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CALCREQUIRED).Visible = False
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_VATPERCENTAGE).Visible = False
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ADD_VAT_PERCENTAGE).Visible = False

        SearchGrid.txtSearch.Focus()

        lblHelpName.Text = "Item Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"
    End Sub

    Private Sub btnWithoutStockItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnWithoutStockItemHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCustomerCityHelp = False
        bolCustomerGroupHelp = False
        bolCustomerHelp = False
        bolTagItemHelp = False
        bolTagItemHelpBySearch = False
        bolSalesManHelp = False
        bolItemSalesManHelp = False
        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = True
        bolFromCouponCodeHelp = False
        bolToCouponCodeHelp = False

        SearchGrid.txtSearch.Text = ""
        SearchGrid.dtTable = dtbWithoutStockItem
        SearchGrid.HelpField = "ItemName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False

        SearchGrid.txtSearch.Focus()

        lblHelpName.Text = "Item Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"

    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()

        If bolSalesHistory Then
            txtBarCode.Focus()
            bolSalesHistory = False
            Exit Sub
        End If

        If bolTagItemHelp Then
            bolTagItemHelp = False
            btnItemHelp.Focus()
            Exit Sub
        End If

        If bolTagItemHelpBySearch Then
            bolTagItemHelpBySearch = False
            Exit Sub
        End If
        If bolItemHelpBySearch Then
            bolItemHelpBySearch = False
            Exit Sub
        End If
        If bolCustomerHelp Then
            bolCustomerHelp = False
            txtCustomer.Focus()
            Exit Sub
        End If


        'If bolSalesManHelp Then
        '    btnSalesmanHelp.Focus()
        '    Exit Sub
        'End If
    End Sub


#End Region

#Region " Search Control Grid Double Click "

    Private Sub dgCustomerHelp_grid_click(ByVal r() As String) Handles dgCustomerHelp.SearchGridNew_Click
        Dim strSql As String
        Dim dtbLastBillDate As DataTable

        Try

            txtCustomer.Tag = r(CONST_SEARCH_CUSTOMERGRID_CODE)
            txtCustomer.Text = r(CONST_SEARCH_CUSTOMERGRID_NAME)
            txtCustomerPrintName.Text = r(CONST_SEARCH_CUSTOMERGRID_NAME)
            txtCustomerMobileNo.Text = r(2)

            dtbCustomerLedger = OAccountData.AccountBalanceBoth(txtCustomer.Tag, ObjInfoCtl.YearCode, dtpBillDate.Value, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            If dtbCustomerLedger IsNot Nothing Then
                lblCustomerBalance.Visible = True
                If dtbCustomerLedger.Rows(0)("NetAmount") <> 0 Then
                    lblCustomerBalance.Text = ": " & Math.Abs(dtbCustomerLedger.Rows(0)("NetAmount")) & IIf(dtbCustomerLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                Else
                    lblCustomerBalance.Text = ""
                End If
            Else
                lblCustomerBalance.Text = ""
            End If

            strSql = "Select TOP 1 A.DocumentDate " & _
                     "FROM (Select DocumentDate " & _
                     "      From    tranSalesHeader " & _
                     "      Where   CustomerCode = " & txtCustomer.Tag & " " & _
                     "      UNION ALL " & _
                     "      Select  DocumentDate " & _
                     "      From    tranSalesHeaderI " & _
                     "      Where   CustomerCode = " & txtCustomer.Tag & " " & _
                     "      ) As A " & _
                     "Order by Convert(DateTime, A.DocumentDate) DESC"

            dtbLastBillDate = oGetRecordSet.OpenRecordSet(strSql)
            If dtbLastBillDate.Rows.Count > 0 Then
                lblLastVisitOn.Text = ": " & Format(dtbLastBillDate.Rows(0)("DocumentDate"), "dd-MM-yy")
            Else
                lblLastVisitOn.Text = ""
            End If

            If dtbLastBillDate IsNot Nothing Then
                dtbLastBillDate = Nothing
            End If

            Call GetYearlySalesOfCustomer()

            dtbCouponData = oCouponIssueData.SelectCustomerIssueCoupon(txtCustomer.Tag)

            bolCustomerHelp = False
            bolHelpCloseByEscape = False

            lblInstruction.Text = ""

            pnlCustomerHelp.Visible = False
            pnlCustomerHelp.SendToBack()

            txtSalesMan.Focus()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    'Private Sub GetItemDetailsByCode()
    '    'Abhishek
    '    Dim dtbBarCodeItem As DataTable

    '    Try


    '        dtbBarCodeItem = oTagItemData.GetTagItemByCode(txtBarCode.Tag, dtpBillDate.Value, ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)

    '        If dtbBarCodeItem.Rows.Count > 0 Then

    '            txtBarCode.Tag = dtbBarCodeItem.Rows(0)("TagItemCode")

    '            If dtbBarCodeItem.Rows(0)("StockEntryType") = CONST_ENTRYTYPE_LEGAL Then
    '                dblVATPercentage = dtbBarCodeItem.Rows(0)("VATPercentage")
    '                dblAdditionalVATPercentage = dtbBarCodeItem.Rows(0)("AddVATPercentage")
    '            Else
    '                dblVATPercentage = 0
    '                dblAdditionalVATPercentage = 0
    '            End If

    '            intItemCode = dtbBarCodeItem.Rows(0)("ItemCode")
    '            intSizeCode = dtbBarCodeItem.Rows(0)("SizeCode")
    '            intColorCode = dtbBarCodeItem.Rows(0)("ColorCode")
    '            intDesignCode = dtbBarCodeItem.Rows(0)("DesignCode")
    '            intLotNoCode = dtbBarCodeItem.Rows(0)("LotNoCode")

    '            strItemName = dtbBarCodeItem.Rows(0)("ItemName")
    '            strBarCode = dtbBarCodeItem.Rows(0)("BarCode")
    '            strSize = dtbBarCodeItem.Rows(0)("Size")

    '            dblItemOrigionalQuantity = dtbBarCodeItem.Rows(0)("Quantity")
    '            dblRate = dtbBarCodeItem.Rows(0)("Rate")
    '            dblItemDiscountPercentage = dtbBarCodeItem.Rows(0)("DiscountPercentage")
    '            If dblItemDiscountPercentage = 0 Then
    '                dblItemDiscountAmount = dtbBarCodeItem.Rows(0)("Discount")
    '                dblItemDiscountPercentage = Math.Round((100 * dtbBarCodeItem.Rows(0)("Discount")) / dtbBarCodeItem.Rows(0)("Rate"), 0)
    '            Else
    '                dblItemDiscountAmount = dtbBarCodeItem.Rows(0)("DiscountPercentage") * dblRate / 100
    '            End If

    '            dblNetRate = dblRate - dblItemDiscountAmount
    '            dblItemCostPrice = dtbBarCodeItem.Rows(0)("CostRate")
    '            If ObjInfoCtl.ShowCostRateInRetailSales = CONST_YES Then
    '                dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = Math.Round(dblItemCostPrice, 0)
    '            End If

    '            intSalesHistoryItemCode = dtbBarCodeItem.Rows(0)("ItemCode")
    '            strItemUOM = dtbBarCodeItem.Rows(0)("UOM")
    '            dblQuantity = dtbBarCodeItem.Rows(0)("MinSellQuantity")
    '            btyStockType = dtbBarCodeItem.Rows(0)("StockEntryType")

    '            If chkReturnItem.Checked Then
    '                btyIsReturnItem = CONST_YES
    '            Else
    '                btyIsReturnItem = CONST_NO
    '            End If

    '            Call btnDetailAdd_Click(sender, e)

    '        Else

    '            Call MsgBox("Record Not Found Or Item Is Not Valid For Selected Company...!")

    '            Call ResetDetailControl()

    '            Call btnItemHelp_Click(sender, e)

    '        End If

    '    Catch ex As Exception
    '        Call MsgBox(ex.Message)
    '    End Try

    'End Sub
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click

        If bolTagItemHelp Then

            txtBarCode.Tag = r(CONST_SEARCH_TAGITEMGRID_CODE)
            txtBarCode.Text = r(CONST_SEARCH_TAGITEMGRID_BARCODE)

            txtBarCode.Focus()
            'Call GetItemDetailsByCode()

            'bolTagItemHelp = False

        ElseIf bolTagItemHelpBySearch Or bolItemHelpBySearch Then
            txtBarCode.Tag = r(CONST_SEARCH_TAGITEMGRID_CODE)
            txtBarCode.Text = r(CONST_SEARCH_TAGITEMGRID_BARCODE)

            txtBarCode.Focus()
            'Call GetItemDetailsByCode()

            'bolTagItemHelpBySearch = False

        ElseIf bolCustomerGroupHelp Then

            bolCustomerGroupHelp = False

            txtNewCustomerGroup.Text = r(1)
            txtNewCustomerGroup.Tag = r(0)

            btnCustomerAdd.Focus()
            lblInstruction.Text = ""

        ElseIf bolCustomerCityHelp Then

            bolCustomerCityHelp = False

            txtNewCustomerCity.Text = r(1)
            txtNewCustomerCity.Tag = r(0)

            txtNewCustomerGroup.Focus()
            lblInstruction.Text = ""

        ElseIf bolSalesManHelp Then

            bolSalesManHelp = False

            txtSalesMan.Text = r(1)
            txtSalesMan.Tag = r(0)

            '    If MsgBox("Do You Want To Set Salesman For All Items ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
            For intLoop As Integer = 0 To dgSales.RowCount - 1
                dgSales.Item(Cons_Grid_Detail_SalesManCode, intLoop).Value = txtSalesMan.Tag
                dgSales.Item(Cons_Grid_Detail_SalesManName, intLoop).Value = txtSalesMan.Text


            Next
            'End If

            cmbInvoiceType.Focus()
            lblInstruction.Text = ""

        ElseIf bolItemSalesManHelp Then

            bolItemSalesManHelp = False


            dgSales.Item(Cons_Grid_Detail_SalesManCode, dgSales.CurrentRow.Index).Value = r(0)
            dgSales.Item(Cons_Grid_Detail_SalesManName, dgSales.CurrentRow.Index).Value = r(1)

            txtSalesMan.Text = r(1)
            txtSalesMan.Tag = r(0)

            intItemSalesManCode = r(0)
            strItemSalesManName = r(1)

            lblInstruction.Text = ""

            'btnCloseItemNotes.Focus()

        ElseIf bolFromCouponCodeHelp Then

            txtFromCouponCode.Tag = r(2)
            txtFromCouponCode.Text = r(3)

            txtToCouponCode.Focus()

        ElseIf bolToCouponCodeHelp Then
            txtToCouponCode.Tag = r(2)
            txtToCouponCode.Text = r(3)
            Dim dtbGetCouponData As New DataTable
            Dim dblCouponAmount As Double
            'Abhishek
            'Calculate Coupon Amount
            dtbGetCouponData = oCouponIssueData.SelectCustomerWiseCouponAmount(txtCustomer.Tag, txtFromCouponCode.Tag, txtToCouponCode.Tag)
            If dtbGetCouponData.Rows.Count > 0 Then
                dblCouponAmount = dtbGetCouponData.Rows(0)("Amount")
            Else
                dblCouponAmount = 0
            End If

            txtCouponAmount.Text = Format(dblCouponAmount, "#0.00")
            Call CalculateNetBillAmount()

        ElseIf bolWithoutStockItem Then

            Call AddWithoutStockItemToGrid(CInt(r(0)), CStr(r(1)))

        End If

        lblInstruction.Text = ""
        bolHelpCloseByEscape = False
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Add Without Stock Item "

    Private Sub AddWithoutStockItemToGrid(ByVal intPassItemCode As Integer, ByVal strItemName As String)
        Dim objDBError As New Business.DBError


        oItemEnt = oItemData.SelectSingleRecord(intPassItemCode)
        If oItemEnt IsNot Nothing Then
            oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
            If oItemCategoryEnt IsNot Nothing Then
                oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                If oUOMEnt IsNot Nothing Then
                    strItemUOM = oUOMEnt.Symbol
                Else
                    strItemUOM = ""
                End If
            Else
                strItemUOM = ""
            End If
        Else
            strItemUOM = ""
        End If

        'If txtBarCode.Tag > 0 Then

        dgSales.Rows.Add(1)

        intRowPosition = dgSales.Rows.Count - 1

        dblItemAmount = dblNetRate * dblQuantity
        dblProfitAmount = Math.Round(dblItemAmount - CDbl(dblItemCostPrice * dblQuantity), 2)

        dgSales.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = GridRowStatus.Add
        dgSales.Item(Cons_Grid_Detail_SequenceNo, intRowPosition).Value = dgSales.RowCount

        dgSales.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0

        If bolEditRecord Then
            dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
        Else
            dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
        End If

        dgSales.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = intPassItemCode
        dgSales.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = ""
        dgSales.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = strItemName
        dgSales.Item(Cons_Grid_Detail_Size, intRowPosition).Value = ""
        dgSales.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = Format(1, "#0.00")
        dgSales.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = strItemUOM
        dgSales.Item(Cons_Grid_Detail_PCs, intRowPosition).Value = 1
        dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(oItemEnt.DefaultMRP, "#0.00")
        dgSales.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value = Format(0, "#0.00")
        dgSales.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value = Format(0, "#0.00")
        dgSales.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value = Format(oItemEnt.DefaultMRP, "#0.00")
        dgSales.Item(Cons_Grid_Detail_AddCharges, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = Format(oItemEnt.DefaultMRP, "#0.00")
        dgSales.Item(Cons_Grid_Detail_ProfitAmount, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_ItemNotes, intRowPosition).Value = ""
        dgSales.Item(Cons_Grid_Detail_QuantityDescription, intRowPosition).Value = ""
        dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_StockType, intRowPosition).Value = ObjInfoCtl.DefaultEntryType
        dgSales.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = 0

        If chkReturnItem.Checked Then
            dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = 1
            dgSales.Rows(intRowPosition).DefaultCellStyle.ForeColor = Drawing.Color.Red
        Else
            dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = 0
        End If

        dgSales.Item(Cons_Grid_Detail_SizeCode, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_ColorCode, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_DesignCode, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_LotNoCode, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_Delivered, intRowPosition).Value = CONST_YES
        dgSales.Item(Cons_Grid_Detail_SalesManCode, intRowPosition).Value = intItemSalesManCode
        dgSales.Item(Cons_Grid_Detail_SalesManName, intRowPosition).Value = strItemSalesManName

        dgSales.FirstDisplayedScrollingRowIndex = dgSales.RowCount - 1

        Call CalculateNetBillAmount()
        Call ResetDetailControl()

        txtBarCode.Focus()

    End Sub

#End Region

#Region " Calculate Net Bill Amount "

    Public Sub CalculateNetBillAmount()

        Dim dblActualAmount As Double
        Dim dblNetBillAmount As Double

        Dim dblGrossAmount As Double
        Dim dblSalesReturnAmount As Double
        Dim dblTotalAdditionalCharges As Double

        Dim dblGridTotalQuantity As Double
        Dim dblGridTotalPcs As Double
        Dim dblGridTotalDiscount As Double
        Dim dblGridTotalAmount As Double
        Dim dblGridTotalRate As Double

        dblTotalProfitAmount = 0
        dblTotalProfitAmountLegal = 0
        dblTotalProfitAmountILegal = 0

        dblTestCashReceivedAmountOther = 0
        dblTestCashReceivedAmountLegal = 0
        dblTestGrossAmountOther = 0
        dblTestGrossAmountLegal = 0
        dblTestNetAmountOther = 0
        dblTestNetAmountLegal = 0
        dblTestOutStandingAmountOther = 0
        dblTestOutStandingAmountLegal = 0
        dblTestSalesReturnAmountOther = 0
        dblTestSalesReturnAmountLegal = 0
        dblTestFinalDiscountAmountOther = 0
        dblTestFinalDiscountAmountLegal = 0

        dblTotalVATAmount = 0
        dblTotalAddVATAmount = 0

        For intI As Integer = 0 To dgSales.Rows.Count - 1

            If dgSales.Item(Cons_Grid_Detail_IsReturnItem, intI).Value = CONST_NO Then

                If dgSales.Item(Cons_Grid_Detail_RowStatus, intI).Value <> GridRowStatus.Delete Then

                    dblTotalVATAmount += CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                    dblTotalAddVATAmount += CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, intI).Value)
                    dblGrossAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblTotalProfitAmount += CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value)

                    dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                    dblGridTotalPcs += CDbl(dgSales.Item(Cons_Grid_Detail_PCs, intI).Value)
                    dblGridTotalDiscount += CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intI).Value)
                    dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)

                    If dgSales.Item(Cons_Grid_Detail_StockType, intI).Value = CONST_ENTRYTYPE_LEGAL Then
                        dblTestGrossAmountLegal += dgSales.Item(Cons_Grid_Detail_Amount, intI).Value
                        dblTotalProfitAmountLegal += dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value
                    Else
                        dblTestGrossAmountOther += dgSales.Item(Cons_Grid_Detail_Amount, intI).Value
                        dblTotalProfitAmountILegal += dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value
                    End If

                End If

                dblTotalAdditionalCharges += dgSales.Item(Cons_Grid_Detail_AddCharges, intI).Value
            Else

                If dgSales.Item(Cons_Grid_Detail_RowStatus, intI).Value <> GridRowStatus.Delete Then

                    dblTotalVATAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                    dblTotalAddVATAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, intI).Value)

                    dblSalesReturnAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblTotalProfitAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value)

                    dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                    dblGridTotalPcs -= CDbl(dgSales.Item(Cons_Grid_Detail_PCs, intI).Value)
                    dblGridTotalDiscount -= CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intI).Value)
                    dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)

                    If dgSales.Item(Cons_Grid_Detail_StockType, intI).Value = CONST_ENTRYTYPE_LEGAL Then
                        dblTestSalesReturnAmountLegal += dgSales.Item(Cons_Grid_Detail_Amount, intI).Value
                        dblTotalProfitAmountLegal -= dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value
                    Else
                        dblTestSalesReturnAmountOther += dgSales.Item(Cons_Grid_Detail_Amount, intI).Value
                        dblTotalProfitAmountILegal -= dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value
                    End If

                End If

            End If

        Next

        If dblTotalAdditionalCharges <> 0 Then
            txtAdditionalAmount.Text = Format(dblTotalAdditionalCharges, "#0.00")
        End If

        dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblGridTotalQuantity, "#0.00")
        dgItemSummary.Columns(Cons_Grid_Detail_PCs).HeaderText = dblGridTotalPcs
        dgItemSummary.Columns(Cons_Grid_Detail_LessAmount).HeaderText = Format(dblGridTotalDiscount, "#0.00")
        dgItemSummary.Columns(Cons_Grid_Detail_Amount).HeaderText = Format(dblGridTotalAmount, "#0.00")
        dgItemSummary.Columns(Cons_Grid_Detail_Rate).HeaderText = Format(dblGridTotalRate, "#0.00")

        txtGrossLegal.Text = Format(dblTestGrossAmountLegal, "#0.00")
        txtGrossOther.Text = Format(dblTestGrossAmountOther, "#0.00")

        txtSalesReturnLegal.Text = Format(dblTestSalesReturnAmountLegal, "#0.00")
        txtSalesReturnOther.Text = Format(dblTestSalesReturnAmountOther, "#0.00")

        If bolEditRecord Then
            If Not bolManualDiscount Then
                txtFinalDiscount.Text = Format(Math.Round((CDbl(dblGrossAmount) - CDbl(dblSalesReturnAmount)) * dblFinalDiscountPercentage * 0.01, 2), "#0.00")
            End If
        End If

        dblTestFinalDiscountAmountLegal = Math.Round(dblFinalDiscountPercentage * (dblTestGrossAmountLegal - dblTestSalesReturnAmountLegal) * 0.01, 2)
        dblTestFinalDiscountAmountOther = Math.Round(dblFinalDiscountPercentage * (dblTestGrossAmountOther - dblTestSalesReturnAmountOther) * 0.01, 2)

        txtDiscountLegal.Text = Format(dblTestFinalDiscountAmountLegal, "#0.00")
        txtDiscountOther.Text = Format(dblTestFinalDiscountAmountOther, "#0.00")


        txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
        txtSalesReturnAmount.Text = Format(dblSalesReturnAmount, "#0.00")

        dblTotalVATAmount = dblTotalVATAmount - Math.Round((dblTotalVATAmount * dblFinalDiscountPercentage) * 0.01)
        dblTotalAddVATAmount = dblTotalAddVATAmount - Math.Round((dblTotalAddVATAmount * dblFinalDiscountPercentage) * 0.01)


        dblTotalProfitAmountLegal = dblTotalProfitAmountLegal - Val(txtDiscountLegal.Text) - dblTotalVATAmount - dblTotalAddVATAmount
        dblTotalProfitAmountILegal = dblTotalProfitAmountILegal - Val(txtDiscountOther.Text)

        dblActualAmount = Val(txtGrossAmount.Text) - Val(txtFinalDiscount.Text) - Val(txtSalesReturnAmount.Text) + Val(txtAdditionalAmount.Text) - Val(txtCouponAmount.Text)
        dblNetBillAmount = Math.Round(dblActualAmount, MidpointRounding.ToEven, MidpointRounding.ToEven)
        txtRoundOff.Text = Format(dblNetBillAmount - dblActualAmount, "#0.00")
        txtNetBillAmount.Text = Format(dblNetBillAmount, "#0.00")


        'Legal
        dblActualAmount = dblTestGrossAmountLegal - dblTestFinalDiscountAmountLegal - dblTestSalesReturnAmountLegal + Val(txtAdditionalAmount.Text) - Val(txtCouponAmount.Text)
        dblTestNetAmountLegal = Math.Round(dblActualAmount, MidpointRounding.ToEven, MidpointRounding.ToEven)
        txtRoundOffLegal.Text = Format(dblTestNetAmountLegal - dblActualAmount, "#0.00")
        txtNetBillLegal.Text = Format(dblTestNetAmountLegal, "#0.00")

        'Other
        dblActualAmount = dblTestGrossAmountOther - dblTestFinalDiscountAmountOther - dblTestSalesReturnAmountOther + Val(txtAdditionalAmount.Text) - Val(txtCouponAmount.Text)
        dblTestNetAmountOther = Math.Round(dblActualAmount, MidpointRounding.ToEven, MidpointRounding.ToEven)
        txtRoundOffOther.Text = Format(dblTestNetAmountOther - dblActualAmount, "#0.00")
        txtNetBillOther.Text = Format(dblTestNetAmountOther, "#0.00")

        txtOutStandingLegal.Text = 0
        txtOutStandingOther.Text = 0

        If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CASH Or cmbSalesType.SelectedIndex = CONST_SALESTYPE_CARD Then

            If bolAddRecord Then
                txtReceivedAmount.Text = Format(dblNetBillAmount, "#0.00")
                txtCashReceivedLegal.Text = Format(dblTestNetAmountLegal, "#0.00")
                txtCashReceivedOther.Text = Format(dblTestNetAmountOther, "#0.00")

                dblTestCashReceivedAmountLegal = txtCashReceivedLegal.Text
                dblTestCashReceivedAmountOther = txtCashReceivedOther.Text

                txtReceivedAmountCard.Text = Format(0, "#0.00")
                txtCardReceivedLegal.Text = Format(0, "#0.00")
                txtCardReceivedOther.Text = Format(0, "#0.00")

                txtOutStandingAmount.Text = Format(0, "#0.00")
                txtOutStandingLegal.Text = Format(0, "#0.00")
                txtOutStandingOther.Text = Format(0, "#0.00")

            Else
                'txtReceivedAmount.Text = Format(dblNetBillAmount, "#0.00")
                If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CASH Then

                    txtReceivedAmount.Text = Format(dblNetBillAmount, "#0.00")
                    txtCashReceivedLegal.Text = Format(dblTestNetAmountLegal, "#0.00")
                    txtCashReceivedOther.Text = Format(dblTestNetAmountOther, "#0.00")

                    dblTestCashReceivedAmountLegal = txtCashReceivedLegal.Text
                    dblTestCashReceivedAmountOther = txtCashReceivedOther.Text

                    txtReceivedAmountCard.Text = Format(0, "#0.00")
                    txtCardReceivedLegal.Text = Format(0, "#0.00")
                    txtCardReceivedOther.Text = Format(0, "#0.00")

                    txtOutStandingAmount.Text = Format(0, "#0.00")
                    txtOutStandingLegal.Text = Format(0, "#0.00")
                    txtOutStandingOther.Text = Format(0, "#0.00")

                ElseIf cmbSalesType.SelectedIndex = CONST_SALESTYPE_CARD Then

                    txtCashReceivedLegal.Text = Format(0, "#0.00")
                    txtCashReceivedOther.Text = Format(0, "#0.00")

                    dblTestCashReceivedAmountLegal = txtCashReceivedLegal.Text
                    dblTestCashReceivedAmountOther = txtCashReceivedOther.Text

                    txtCardReceivedLegal.Text = Format(CDbl(txtReceivedAmountCard.Text), "#0.00")
                    txtCardReceivedOther.Text = Format(0, "#0.00")

                    txtOutStandingAmount.Text = Format(0, "#0.00")
                    txtOutStandingLegal.Text = Format(0, "#0.00")
                    txtOutStandingOther.Text = Format(0, "#0.00")

                End If


            End If
        Else
            txtOutStandingAmount.Text = Format(dblNetBillAmount - Val(txtReceivedAmount.Text) - Val(txtReceivedAmountCard.Text), "#0.00")
            txtOutStandingLegal.Text = Format(dblTestNetAmountLegal - Val(txtCashReceivedLegal.Text) - Val(txtReceivedAmountCard.Text), "#0.00")
            txtOutStandingOther.Text = Format(dblTestNetAmountOther - Val(txtCashReceivedOther.Text), "#0.00")


        End If


        If Val(txtOutStandingAmount.Text) <> 0 Then
            cmbSalesType.SelectedIndex = CONST_SALESTYPE_CREDIT
        ElseIf Val(txtReceivedAmountCard.Text) > 0 Then
            cmbSalesType.SelectedIndex = CONST_SALESTYPE_CARD
        Else
            cmbSalesType.SelectedIndex = CONST_SALESTYPE_CASH
        End If

    End Sub

#End Region

#Region " Methods "

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbSalesDetail As New DataTable
        Dim dtbSalesReturnDetail As New DataTable

        Dim intSalesDetail As Integer

        Dim dviewCustomer As New DataView(dtbAccount)
        Dim dviewTagItem As New DataView(dtbTagItem)
        Dim dviewSalesMan As New DataView(dtbSalesMan)

        Dim dblGridTotalQuantity As Double
        Dim dblGridTotalPcs As Double
        Dim dblGridTotalDiscount As Double
        Dim dblGridTotalAmount As Double
        Dim dblGridTotalRate As Double


        Try
            intSelectedCode = intPassCode

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)
            Else
                oHeaderEnt = oHeaderData.SelectSingleRecordWithIllegal(intPassCode)
            End If

            With Me

                intVoucherType = oHeaderEnt.VoucherTypeCode

                'Customer
                .txtCustomer.Tag = oHeaderEnt.CustomerCode
                .txtCustomerPrintName.Text = oHeaderEnt.CustomerName

                OCustomerEnt = OCustomerData.SelectSingleRecord(txtCustomer.Tag)

                If OCustomerEnt IsNot Nothing Then
                    txtCustomer.Text = OCustomerEnt.Name
                    txtCustomerMobileNo.Text = OCustomerEnt.MobileNo
                    intCustomerGroupCode = OCustomerEnt.CustomerGroupCode

                    dtbCustomerLedger = OAccountData.AccountBalanceBoth(txtCustomer.Tag, ObjInfoCtl.YearCode, dtpBillDate.Value, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)


                    If dtbCustomerLedger IsNot Nothing Then
                        lblCustomerBalance.Visible = True
                        If dtbCustomerLedger.Rows(0)("NetAmount") <> 0 Then
                            lblCustomerBalance.Text = "Net Ledger : " & Math.Abs(dtbCustomerLedger.Rows(0)("NetAmount")) & IIf(dtbCustomerLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                        Else
                            lblCustomerBalance.Text = ""
                        End If

                    End If

                Else
                    txtCustomer.Text = oHeaderEnt.CustomerName
                    txtCustomerMobileNo.Text = ""
                    lblCustomerBalance.Text = ""
                End If

                .cmbCompany.SelectedValue = oHeaderEnt.CompanyCode
                .cmbSalesType.SelectedIndex = oHeaderEnt.SalesType
                .cmbInvoiceType.SelectedIndex = oHeaderEnt.InvoiceType
                .txtCardNo.Text = oHeaderEnt.Notes
                .bankName.Text = oHeaderEnt.Address2
                dblTotalProfitAmount = oHeaderEnt.TotalProfitAmount

                .dtpBillDate.Value = oHeaderEnt.DocumentDate
                .lblDocumentNo.Text = oHeaderEnt.DocumentNoPrefix & oHeaderEnt.DocumentNo & oHeaderEnt.DocumentNoSufix
                .txtDocumentNo.Text = oHeaderEnt.DocumentNo

                DocumentNoPrefix = oHeaderEnt.DocumentNoPrefix
                DocumentNoSufix = oHeaderEnt.DocumentNoSufix
                strDocumentNo = oHeaderEnt.DocumentNo

                .txtSalesMan.Tag = oHeaderEnt.SalesManCode

                dviewSalesMan.RowFilter = "SalesManCode = " & oHeaderEnt.SalesManCode
                If dviewSalesMan.Count > 0 Then
                    txtSalesMan.Text = dviewSalesMan.Item(0)(1)
                Else
                    txtSalesMan.Text = ""
                End If

                .txtNotes.Text = oHeaderEnt.Notes

                'Bill Summary Region

                dblTotalAddVATAmount = oHeaderEnt.AdditionalVAT
                dblTotalVATAmount = oHeaderEnt.VATAmount

                .txtFinalDiscount.Text = Format(oHeaderEnt.DiscountAmount, "#0.00")
                .txtAdditionalAmount.Text = Format(oHeaderEnt.AdditionalCharges, "#0.00")
                .txtFinalDiscountPercentage.Text = Format(Math.Round(oHeaderEnt.DiscountPercentage, 3), "#0.000")
                dblFinalDiscountPercentage = oHeaderEnt.DiscountPercentage

                .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                .txtSalesReturnAmount.Text = Format(oHeaderEnt.SalesReturnAmount, "#0.00")
                .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")
                .txtRoundOff.Text = Format(oHeaderEnt.RoundOffAmount, "#0.00")

                .txtReceivedAmount.Text = Format(oHeaderEnt.ReceivedAmount, "#0.00")
                .txtReceivedAmountCard.Text = Format(oHeaderEnt.ReceivedAmountCard, "#0.00")
                .txtOutStandingAmount.Text = Format(oHeaderEnt.OutStandingAmount, "#0.00")

                .txtCardSwapCharges.Text = oHeaderEnt.CardSwapPercentage

                .txtFromCouponCode.Tag = oHeaderEnt.FromCouponCode
                .txtToCouponCode.Tag = oHeaderEnt.ToCouponCode
                'Abhishek Jain Need to set text for coupon No

                .txtCouponAmount.Text = Format(oHeaderEnt.CouponAmount, "#0.00")


                'Get Detail Records For Sales Items
                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    dtbSalesDetail = oDetailData.SelectAllRecord(oHeaderEnt.Code)
                Else
                    dtbSalesDetail = oDetailData.SelectAllRecordWithIllegal(oHeaderEnt.Code)
                End If

                If dtbSalesDetail.Rows.Count > 0 Then

                    dgSales.RowCount = 0
                    dgSales.Rows.Clear()

                    dgSales.Rows.Add(dtbSalesDetail.Rows.Count)

                    bolEditLegalItemExist = False
                    bolEditIllegalItemExist = False

                    For intSalesDetail = 0 To dtbSalesDetail.Rows.Count - 1

                        dgSales.Item(Cons_Grid_Detail_RowStatus, intSalesDetail).Value = GridRowStatus.Ideal
                        dgSales.Item(Cons_Grid_Detail_SequenceNo, intSalesDetail).Value = intSalesDetail + 1
                        dgSales.Item(Cons_Grid_Detail_Code, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Code")
                        dgSales.Item(Cons_Grid_Detail_HeaderCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("HeaderCode")
                        dgSales.Item(Cons_Grid_Detail_ItemCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemCode")
                        dgSales.Item(Cons_Grid_Detail_TagItemCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("TagItemCode")
                        dgSales.Item(Cons_Grid_Detail_BarCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("BarCode")
                        dgSales.Item(Cons_Grid_Detail_ItemName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemName")
                        dgSales.Item(Cons_Grid_Detail_Size, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("SizeName")
                        dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Quantity")
                        dgSales.Item(Cons_Grid_Detail_UOM, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("UOMName")
                        dgSales.Item(Cons_Grid_Detail_PCs, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("PCs")
                        dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Rate")
                        dgSales.Item(Cons_Grid_Detail_LessPercentage, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("LessPercentage")
                        dgSales.Item(Cons_Grid_Detail_LessAmount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("LessAmount")
                        dgSales.Item(Cons_Grid_Detail_NetRate, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("NetRate")
                        dgSales.Item(Cons_Grid_Detail_AddCharges, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("AddCharges")
                        dgSales.Item(Cons_Grid_Detail_VATPercentage, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("VATPercentage")
                        dgSales.Item(Cons_Grid_Detail_VATAmount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("VATAmount")
                        dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("AddVATPercentage")
                        dgSales.Item(Cons_Grid_Detail_AddVATAmount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("AddVATAmount")
                        dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Amount")
                        dgSales.Item(Cons_Grid_Detail_ProfitAmount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ProfitAmount")
                        dgSales.Item(Cons_Grid_Detail_ItemNotes, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemNotes")
                        dgSales.Item(Cons_Grid_Detail_QuantityDescription, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("QuantityDescription")
                        dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, intSalesDetail).Value = 0
                        dgSales.Item(Cons_Grid_Detail_StockType, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("StockType")

                        dgSales.Item(Cons_Grid_Detail_SizeCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("SizeCode")
                        dgSales.Item(Cons_Grid_Detail_DesignCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("DesignCode")
                        dgSales.Item(Cons_Grid_Detail_ColorCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ColorCode")
                        dgSales.Item(Cons_Grid_Detail_LotNoCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("LotNoCode")
                        dgSales.Item(Cons_Grid_Detail_Delivered, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Delivered")
                        dgSales.Item(Cons_Grid_Detail_SalesManCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("SalesManCode")
                        dgSales.Item(Cons_Grid_Detail_SalesManName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("SalesManName")


                        If dtbSalesDetail.Rows(intSalesDetail)("StockType") = CONST_ENTRYTYPE_LEGAL Then
                            If Not bolEditLegalItemExist Then
                                bolEditLegalItemExist = True
                            End If
                        Else
                            If Not bolEditIllegalItemExist Then
                                bolEditIllegalItemExist = True
                            End If
                        End If


                        dgSales.Item(Cons_Grid_Detail_IsReturnItem, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem")

                        If dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem") = CONST_YES Then
                            dgSales.Rows(intSalesDetail).DefaultCellStyle.ForeColor = Drawing.Color.Red

                            dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                            dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                            dblGridTotalPcs -= CDbl(dgSales.Item(Cons_Grid_Detail_PCs, intSalesDetail).Value)
                            dblGridTotalDiscount -= CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intSalesDetail).Value)
                            dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                        Else
                            dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                            dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                            dblGridTotalPcs += CDbl(dgSales.Item(Cons_Grid_Detail_PCs, intSalesDetail).Value)
                            dblGridTotalDiscount += CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intSalesDetail).Value)
                            dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                        End If

                    Next

                    dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblGridTotalQuantity, "#0.00")
                    dgItemSummary.Columns(Cons_Grid_Detail_PCs).HeaderText = dblGridTotalPcs
                    dgItemSummary.Columns(Cons_Grid_Detail_LessAmount).HeaderText = Format(dblGridTotalDiscount, "#0.00")
                    dgItemSummary.Columns(Cons_Grid_Detail_Amount).HeaderText = Format(dblGridTotalAmount, "#0.00")
                    dgItemSummary.Columns(Cons_Grid_Detail_Rate).HeaderText = Format(dblGridTotalRate, "#0.00")


                End If

            End With

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Function SaveLegalBill() As Boolean

        Dim objDBError As New DBError

        Try

            If bolAddRecord Then
                If Not bolDocumentNoChange Then
                    Call GetDefaultVoucherTypeDetail()
                End If


            Else
                If cmbCompany.SelectedValue <> oHeaderEnt.CompanyCode Or _
                    cmbInvoiceType.SelectedIndex <> oHeaderEnt.InvoiceType Or _
                    (oHeaderEnt.ReceivedAmountCard = 0 And Val(txtReceivedAmountCard.Text) > 0) Then
                    If Not bolEditLegalItemExist Then
                        Call GetDefaultVoucherTypeDetail()
                    End If
                End If
            End If

            With oHeaderEnt
                If Val(txtDiscountLegal.Text) <> 0 Then
                    .DiscountAmount = CDbl(txtDiscountLegal.Text)
                Else
                    .DiscountAmount = 0
                End If


                .DiscountPercentage = dblFinalDiscountPercentage
                If Val(txtSalesReturnLegal.Text) <> 0 Then
                    .SalesReturnAmount = CDbl(txtSalesReturnLegal.Text)
                Else
                    .SalesReturnAmount = 0
                End If

                If Val(txtGrossLegal.Text) <> 0 Then
                    .GrossAmount = CDbl(txtGrossLegal.Text)
                Else
                    .GrossAmount = 0
                End If

                .InterestRate = 0
                If Val(txtNetBillLegal.Text) <> 0 Then
                    .NetAmount = CDbl(txtNetBillLegal.Text)
                Else
                    .NetAmount = 0
                End If

                .TotalProfitAmount = dblTotalProfitAmountLegal

                If Val(txtRoundOffLegal.Text) <> 0 Then
                    .RoundOffAmount = CDbl(txtRoundOffLegal.Text)
                Else
                    .RoundOffAmount = 0
                End If
                If Val(txtCashReceivedLegal.Text) <> 0 Then
                    .ReceivedAmount = CDbl(txtCashReceivedLegal.Text)
                Else
                    .ReceivedAmount = 0
                End If
                If Val(txtCardReceivedLegal.Text) <> 0 Then
                    .ReceivedAmountCard = CDbl(txtCardReceivedLegal.Text)
                Else
                    .ReceivedAmountCard = 0
                End If
                If Val(txtOutStandingLegal.Text) <> 0 Then
                    .OutStandingAmount = CDbl(txtOutStandingLegal.Text)
                Else
                    .OutStandingAmount = 0
                End If
                .Notes = CStr(txtNotes.Text)
                .AdditionalCharges = Val(txtAdditionalAmount.Text)
                .AdditionalVAT = dblTotalAddVATAmount
                .VATAmount = dblTotalVATAmount
                .CompanyCode = cmbCompany.SelectedValue
                .CustomerCityCode = 0
                .CustomerCode = CInt(txtCustomer.Tag)
                .DocumentDate = CDate(dtpBillDate.Value)
                .DocumentNo = strDocumentNo
                .DocumentNoPrefix = DocumentNoPrefix
                .DocumentNoSufix = DocumentNoSufix
                .DueDate = CDate(dtpBillDate.Value)
                .TrialDateTime = CDate(dtpBillDate.Value)
                .DeliveryDateTime = CDate(dtpBillDate.Value)
                .PerDayInterest = 0
                .SalesManCode = CInt(txtSalesMan.Tag)
                If .ReceivedAmountCard <> 0 Then
                    .SalesType = CONST_SALESTYPE_CARD
                    .Notes = CStr(bankName.Text)
                    .Address2 = CStr(txtCardNo.Text)
                Else
                    If .OutStandingAmount <> 0 Then
                        .SalesType = CONST_SALESTYPE_CREDIT
                    Else
                        .SalesType = CONST_SALESTYPE_CASH
                    End If
                    .Address2 = ""
                End If
                .UserCode = ObjInfoCtl.UserCode
                .VoucherTypeCode = intVoucherType
                .YearCode = ObjInfoCtl.YearCode
                .InvoiceType = cmbInvoiceType.SelectedIndex
                .CustomerName = Me.txtCustomerPrintName.Text
                .CityName = ""
                .Address1 = ""

                .CardSwapPercentage = Me.txtCardSwapCharges.Text
                .VATPercentage = 0
                .AddVATPercentage = 0
                .CSTPercentage = 0
                .CSTAmount = 0
                .EstimateCode = 0
                .AgentCode = 0
                .TransportCode = 0
                .LRNo = ""
                .FreightPercentage = 0
                .FreightAmount = 0
                .EstimateNo = ""
                .EstimateDate = dtpBillDate.Value
                .LRDate = dtpBillDate.Value
                .BaleNo = ""
                .TaxInRate = CONST_WHOLESALES_TAX_INCLUDE
                .EntryTime = datEntryTime
                .TransportCode = 0
                .ServiceTaxAmount = 0
                .ServiceTaxPercentage = 0
                .CessAmount = 0
                .CessPercentage = 0
                .HigherCessAmount = 0
                .HigherCessPercentage = 0

                .FromCouponCode = txtFromCouponCode.Tag
                .ToCouponCode = txtToCouponCode.Tag
                .CouponAmount = txtCouponAmount.Text
            End With

            'If bolAddRecord Then

            objDBError = oHeaderData.InsertRecordWholeSales(oHeaderEnt, _
                                                  intSalesLedgerAccount, _
                                                  intCashLedgerAccount, _
                                                  intCardLedgerAccount, _
                                                  intVATAccount, _
                                                  intAddVATAccount, _
                                                  intDiscountAccount, _
                                                  intBadDebtsAccount, _
                                                  intCardChargesLedgerAccount, _
                                                  intServiceTaxAccount, _
                                                  intCessAccount, _
                                                  intHigherCessAccount, intCouponAccount)

            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
                Exit Function
            Else

                intSelectedCode = objDBError.ReturnCode
                'Insert Sales Records
                For IntX As Integer = 0 To dgSales.Rows.Count - 1

                    If dgSales.Item(Cons_Grid_Detail_StockType, IntX).Value = CONST_ENTRYTYPE_LEGAL Then
                        If dgSales.Item(Cons_Grid_Detail_RowStatus, IntX).Value <> GridRowStatus.Delete Then
                            With oDetailEnt
                                .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
                                .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
                                .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
                                .HeaderCode = intSelectedCode
                                .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                                .FreeQuantity = 0
                                .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_PCs, IntX).Value)
                                .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
                                .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                                .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                                .VATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value)
                                .VATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value)
                                .ProfitAmount = CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, IntX).Value)
                                .LessPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_LessPercentage, IntX).Value)
                                .LessAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, IntX).Value)
                                .AddCharges = CDbl(dgSales.Item(Cons_Grid_Detail_AddCharges, IntX).Value)
                                .NetRate = CDbl(dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value)
                                .ItemNotes = CStr(dgSales.Item(Cons_Grid_Detail_ItemNotes, IntX).Value)
                                .QuantityDescription = CStr(dgSales.Item(Cons_Grid_Detail_QuantityDescription, IntX).Value)
                                .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
                                .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                                .LotNoCode = CInt(dgSales.Item(Cons_Grid_Detail_LotNoCode, IntX).Value)
                                .Delivered = CByte(dgSales.Item(Cons_Grid_Detail_Delivered, IntX).Value)
                                .SalesManCode = CInt(dgSales.Item(Cons_Grid_Detail_SalesManCode, IntX).Value)
                                .CSTPercentage = 0
                                .CSTAmount = 0
                                .DesignCode = CInt(dgSales.Item(Cons_Grid_Detail_DesignCode, IntX).Value)
                                .ColorCode = CInt(dgSales.Item(Cons_Grid_Detail_ColorCode, IntX).Value)
                                .SizeCode = CInt(dgSales.Item(Cons_Grid_Detail_SizeCode, IntX).Value)
                                .SalesStockEntryType = CInt(dgSales.Item(Cons_Grid_Detail_StockType, IntX).Value)
                                .JobOrderDetailCode = 0
                            End With

                            objDBError = oDetailData.InsertSalesDetailRecord(oDetailEnt)

                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                objDBError = oHeaderData.DeleteRecord(intSelectedCode, ObjInfoCtl.CompanyCode)
                                Return False
                                Exit Function

                            End If
                        End If

                    End If
                Next
            End If

            Return True

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

    Private Function SaveIllegalBill() As Boolean
        Dim objDBError As New DBError

        Try

            If bolAddRecord Then
                If Not bolLegalItemExist Then
                    Call GetIlegalVoucherTypeDetail()
                End If
            Else
                If Not bolEditIllegalItemExist And Not bolLegalItemExist Then
                    Call GetIlegalVoucherTypeDetail()
                End If
            End If

            With oHeaderEnt
                If Val(txtDiscountOther.Text) <> 0 Then
                    .DiscountAmount = CDbl(txtDiscountOther.Text)
                Else
                    .DiscountAmount = 0
                End If

                .DiscountPercentage = dblFinalDiscountPercentage
                If Val(txtGrossOther.Text) <> 0 Then
                    .GrossAmount = CDbl(txtGrossOther.Text)
                Else
                    .GrossAmount = 0
                End If

                .InterestRate = 0
                If Val(txtNetBillOther.Text) <> 0 Then
                    .NetAmount = CDbl(txtNetBillOther.Text)
                Else
                    .NetAmount = 0
                End If

                .TotalProfitAmount = dblTotalProfitAmountILegal
                If Val(txtRoundOffOther.Text) <> 0 Then
                    .RoundOffAmount = CDbl(txtRoundOffOther.Text)
                Else
                    .RoundOffAmount = 0
                End If
                If Val(txtCashReceivedOther.Text) <> 0 Then
                    .ReceivedAmount = CDbl(txtCashReceivedOther.Text)
                Else
                    .ReceivedAmount = 0
                End If

                If Val(txtCardReceivedOther.Text) > 0 Then
                    .ReceivedAmountCard = CDbl(txtCardReceivedOther.Text)
                Else
                    .ReceivedAmountCard = 0
                End If
                If Val(txtOutStandingOther.Text) <> 0 Then
                    .OutStandingAmount = CDbl(txtOutStandingOther.Text)
                Else
                    .OutStandingAmount = 0
                End If

                If Val(txtSalesReturnOther.Text) <> 0 Then
                    .SalesReturnAmount = CDbl(txtSalesReturnOther.Text)
                Else
                    .SalesReturnAmount = 0
                End If

                .AdditionalCharges = Val(txtAdditionalAmount.Text)
                .AdditionalVAT = dblTotalAddVATAmount
                .VATAmount = dblTotalVATAmount
                .CompanyCode = cmbCompany.SelectedValue
                .CustomerCityCode = 0
                .CustomerCode = CInt(txtCustomer.Tag)
                .DocumentDate = CDate(dtpBillDate.Value)
                .DocumentNo = strDocumentNo
                .DocumentNoPrefix = DocumentNoPrefix
                .DocumentNoSufix = DocumentNoSufix
                .Notes = CStr(bankName.Text)
                .PerDayInterest = 0
                .SalesManCode = CInt(txtSalesMan.Tag)

                If .ReceivedAmountCard <> 0 Then
                    .SalesType = CONST_SALESTYPE_CARD
                Else
                    If .OutStandingAmount <> 0 Then
                        .SalesType = CONST_SALESTYPE_CREDIT
                    Else
                        .SalesType = CONST_SALESTYPE_CASH
                    End If
                End If

                .UserCode = ObjInfoCtl.UserCode
                .VoucherTypeCode = intVoucherType
                .YearCode = ObjInfoCtl.YearCode
                .InvoiceType = cmbInvoiceType.SelectedIndex
                .CustomerName = Me.txtCustomerPrintName.Text
                .CityName = ""
                .Address1 = ""
                .Address2 = ""

                .DueDate = CDate(dtpBillDate.Value)
                .TrialDateTime = CDate(dtpBillDate.Value)
                .DeliveryDateTime = CDate(dtpBillDate.Value)
                .CardSwapPercentage = txtCardSwapCharges.Text
                .VATPercentage = 0
                .AddVATPercentage = 0
                .CSTPercentage = 0
                .CSTAmount = 0
                .EstimateCode = 0
                .AgentCode = 0
                .TransportCode = 0
                .LRNo = ""
                .FreightPercentage = 0
                .FreightAmount = 0
                .EstimateNo = ""
                .EstimateDate = dtpBillDate.Value
                .LRDate = dtpBillDate.Value
                .BaleNo = ""
                .TaxInRate = CONST_WHOLESALES_TAX_INCLUDE
                .EntryTime = datEntryTime

                .ServiceTaxAmount = 0
                .ServiceTaxPercentage = 0
                .CessAmount = 0
                .CessPercentage = 0
                .HigherCessAmount = 0
                .HigherCessPercentage = 0
                .TransportCode = 0
                .FromCouponCode = txtFromCouponCode.Tag
                .ToCouponCode = txtToCouponCode.Tag
                .CouponAmount = txtCouponAmount.Text

            End With

            objDBError = oHeaderData.InsertIllegalRecord(intSelectedCode, oHeaderEnt, intSalesLedgerAccount, intCashLedgerAccount, intCardLedgerAccount, intCardChargesLedgerAccount, intDiscountAccount, intBadDebtsAccount, intCouponAccount)

            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then

                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
                Exit Function

            Else

                intSelectedCode = objDBError.ReturnCode

                For IntX As Integer = 0 To dgSales.Rows.Count - 1

                    If dgSales.Item(Cons_Grid_Detail_StockType, IntX).Value = CONST_ENTRYTYPE_ILLEGAL Then

                        If dgSales.Item(Cons_Grid_Detail_RowStatus, IntX).Value <> GridRowStatus.Delete Then

                            With oDetailEnt
                                .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
                                .HeaderCode = intSelectedCode
                                .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                                .FreeQuantity = 0
                                .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_PCs, IntX).Value)
                                .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
                                .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                                .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                                .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                                .VATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value)
                                .VATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value)
                                .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
                                .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
                                .ProfitAmount = CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, IntX).Value)
                                .LessPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_LessPercentage, IntX).Value)
                                .LessAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, IntX).Value)
                                .AddCharges = CDbl(dgSales.Item(Cons_Grid_Detail_AddCharges, IntX).Value)
                                .NetRate = CDbl(dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value)
                                .ItemNotes = CStr(dgSales.Item(Cons_Grid_Detail_ItemNotes, IntX).Value)
                                .QuantityDescription = CStr(dgSales.Item(Cons_Grid_Detail_QuantityDescription, IntX).Value)
                                .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
                                .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                                .LotNoCode = CInt(dgSales.Item(Cons_Grid_Detail_LotNoCode, IntX).Value)
                                .Delivered = CByte(dgSales.Item(Cons_Grid_Detail_Delivered, IntX).Value)
                                .SalesManCode = CInt(dgSales.Item(Cons_Grid_Detail_SalesManCode, IntX).Value)
                                .CSTPercentage = 0
                                .CSTAmount = 0
                                .DesignCode = CInt(dgSales.Item(Cons_Grid_Detail_DesignCode, IntX).Value)
                                .ColorCode = CInt(dgSales.Item(Cons_Grid_Detail_ColorCode, IntX).Value)
                                .SizeCode = CInt(dgSales.Item(Cons_Grid_Detail_SizeCode, IntX).Value)
                                .SalesStockEntryType = CONST_ENTRYTYPE_ILLEGAL
                                .JobOrderDetailCode = 0
                            End With

                            objDBError = oDetailData.InsertSalesIllegalRecord(oDetailEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Function
                            End If

                        End If
                    End If

                Next
            End If

            Return True

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

    Public Function NewSaveData() As Boolean
        Dim objDBError As New Business.DBError


        If ValidateData() Then

            Try

                datEntryTime = Now()

                'If bolEditRecord Then
                objDBError = oHeaderData.DeleteRecord(intSelectedCode, ObjInfoCtl.CompanyCode)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                    Exit Function
                End If
                'End If

                intSelectedCode = 0

                If bolLegalItemExist Then
                    If Not SaveLegalBill() Then
                        Return False
                    End If
                End If

                If bolIllegalItemExist Then
                    If Not SaveIllegalBill() Then
                        Return False
                    End If
                End If

                Return True

            Catch ex As Exception
                Call MsgBox(ex.Message)
            End Try
        End If
    End Function

#End Region

#Region " Validate Data "
    Private Function ValidateData() As Boolean

        Dim RetVal As Boolean = True
        Dim btyLoop As Byte

        Try

            If Val(txtOutStandingAmount.Text) <> 0 Then
                If txtCustomer.Tag = 0 Then
                    RetVal = False
                    Call MsgBox("Plesae Enter Customer Name")
                    txtCustomer.Focus()
                    Return RetVal
                End If
            End If

            If dtpBillDate.Value < ObjInfoCtl.datYearStartDate Or _
                dtpBillDate.Value > ObjInfoCtl.datYearEndDate Then
                RetVal = False
                Call MsgBox("Bill Date Not In Financial Year")
                Return RetVal
            End If

            If Me.dgSales.RowCount = 0 Then
                RetVal = False
                Call MsgBox("Sales Detail Entry Not Found")
                Return RetVal
            End If

            intSalesLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesAccount, cmbCompany.SelectedValue)
            If intSalesLedgerAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Sales Account...!")
                Return RetVal
            End If

            intCashLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, cmbCompany.SelectedValue)
            If intCashLedgerAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Cash Sales Account...!")
                Return RetVal
            End If

            intCardLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CardSalesAccount, cmbCompany.SelectedValue)
            If intCardLedgerAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Card Sales Account...!")
                Return RetVal
            End If

            intCardChargesLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CardChargesAccount, cmbCompany.SelectedValue)
            If intCardChargesLedgerAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Card Charges Account...!")
                Return RetVal
            End If


            intVATAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesVATAccount, cmbCompany.SelectedValue)
            If intVATAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For VAT Account...!")
                Return RetVal
            End If

            intAddVATAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesAddVATAccount, cmbCompany.SelectedValue)
            If intAddVATAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For ADD VAT Account...!")
                Return RetVal
            End If

            intDiscountAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.DiscountAccount, cmbCompany.SelectedValue)
            If intDiscountAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Discount Account...!")
                Return RetVal
            End If

            intServiceTaxAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.ServiceTaxAccount, cmbCompany.SelectedValue)
            intCessAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CessAccount, cmbCompany.SelectedValue)
            intHigherCessAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.HigherCessAccount, cmbCompany.SelectedValue)

            intCouponAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CouponIssueAccount, cmbCompany.SelectedValue)
            If Val(txtCouponAmount.Text) > 0 Then
                If intCouponAccount = 0 Then
                    RetVal = False
                    Call MsgBox("Account Setup Not Set For Coupon Account...!")
                    Return RetVal
                End If
            End If

            'If Card Payment Then Set all item as Legal
            If Val(txtReceivedAmountCard.Text) > 0 Then

                cmbSalesType.SelectedIndex = CONST_SALESTYPE_CARD

                For btyLoop = 0 To dgSales.Rows.Count - 1
                    dgSales.Item(Cons_Grid_Detail_StockType, btyLoop).Value = CONST_ENTRYTYPE_LEGAL
                Next

                txtGrossLegal.Text = txtGrossAmount.Text
                txtSalesReturnLegal.Text = txtSalesReturnAmount.Text
                txtDiscountLegal.Text = txtFinalDiscount.Text
                txtNetBillLegal.Text = txtNetBillAmount.Text
                txtRoundOffLegal.Text = txtRoundOff.Text
                txtCashReceivedLegal.Text = txtReceivedAmount.Text
                txtCardReceivedLegal.Text = txtReceivedAmountCard.Text
                txtCardReceivedOther.Text = 0
                txtOutStandingLegal.Text = txtOutStandingAmount.Text

                txtGrossOther.Text = 0
                txtSalesReturnOther.Text = 0
                txtDiscountOther.Text = 0
                txtNetBillOther.Text = 0
                txtRoundOffOther.Text = 0
                txtCashReceivedOther.Text = 0
                txtCardReceivedOther.Text = 0
                txtOutStandingOther.Text = 0

            Else

                If ObjInfoCtl.ManualConfigureSalesBill = CONST_YES Then

                    If MessageBox.Show("Do You Want To Save Bill ?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = Windows.Forms.DialogResult.Yes Then

                        For btyLoop = 0 To dgSales.Rows.Count - 1
                            dgSales.Item(Cons_Grid_Detail_StockType, btyLoop).Value = CONST_ENTRYTYPE_LEGAL
                        Next

                        txtGrossLegal.Text = txtGrossAmount.Text
                        txtSalesReturnLegal.Text = txtSalesReturnAmount.Text
                        txtDiscountLegal.Text = txtFinalDiscount.Text
                        txtNetBillLegal.Text = txtNetBillAmount.Text
                        txtRoundOffLegal.Text = txtRoundOff.Text
                        txtCashReceivedLegal.Text = txtReceivedAmount.Text
                        txtCardReceivedLegal.Text = txtReceivedAmountCard.Text
                        txtCardReceivedOther.Text = 0
                        txtOutStandingLegal.Text = txtOutStandingAmount.Text

                        txtGrossOther.Text = 0
                        txtSalesReturnOther.Text = 0
                        txtDiscountOther.Text = 0
                        txtNetBillOther.Text = 0
                        txtRoundOffOther.Text = 0
                        txtCashReceivedOther.Text = 0
                        txtCardReceivedOther.Text = 0
                        txtOutStandingOther.Text = 0
                    Else

                        For btyLoop = 0 To dgSales.Rows.Count - 1
                            dgSales.Item(Cons_Grid_Detail_StockType, btyLoop).Value = CONST_ENTRYTYPE_ILLEGAL
                        Next

                        txtGrossOther.Text = txtGrossAmount.Text
                        txtSalesReturnOther.Text = txtSalesReturnAmount.Text
                        txtDiscountOther.Text = txtFinalDiscount.Text
                        txtNetBillOther.Text = txtNetBillAmount.Text
                        txtRoundOffOther.Text = txtRoundOff.Text
                        txtCashReceivedOther.Text = txtReceivedAmount.Text
                        txtCardReceivedOther.Text = txtReceivedAmountCard.Text
                        txtCardReceivedOther.Text = 0
                        txtOutStandingOther.Text = txtOutStandingAmount.Text

                        txtGrossLegal.Text = 0
                        txtSalesReturnLegal.Text = 0
                        txtDiscountLegal.Text = 0
                        txtNetBillLegal.Text = 0
                        txtRoundOffLegal.Text = 0
                        txtCashReceivedLegal.Text = 0
                        txtCardReceivedLegal.Text = 0
                        txtCardReceivedOther.Text = 0
                        txtOutStandingLegal.Text = 0
                    End If
                End If
            End If

            bolLegalItemExist = False
            bolIllegalItemExist = False

            For btyLoop = 0 To dgSales.Rows.Count - 1
                If dgSales.Item(Cons_Grid_Detail_RowStatus, btyLoop).Value <> GridRowStatus.Delete Then
                    If dgSales.Item(Cons_Grid_Detail_StockType, btyLoop).Value = CONST_ENTRYTYPE_ILLEGAL Then
                        If Not bolIllegalItemExist Then
                            bolIllegalItemExist = True
                        End If
                    Else
                        If Not bolLegalItemExist Then
                            bolLegalItemExist = True

                            If bolEditRecord Then
                                If Not bolEditLegalItemExist Then
                                    bolAddRecord = True
                                    bolEditRecord = False
                                End If
                            End If

                        End If
                    End If

                End If
            Next

            Return RetVal
        Catch ex As Exception
            Call MsgBox(ex.Message)
            RetVal = False
        End Try
    End Function
#End Region

#Region "Toolbar Button Events"

#Region " Add Click "

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetHeaderControl()
        Call ResetDetailControl()
        'Call ResetItemReturnDetailControl()
        TabControlMain.SelectTab(0)
        txtBarCode.Focus()
    End Sub
#End Region

#Region " Edit Click "

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click

        Try


            If ObjInfoCtl.AllowUserBackDatedEntry = CONST_NO And oHeaderEnt.DocumentDate < Date.Today Then
                Call MsgBox("You Can Not Edit Bill..!", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If


            btyEntryType = CONST_ENTRYTYPE_ILLEGAL
            Call GetRecordDetail(intSelectedCode)
            btyEntryType = CONST_ENTRYTYPE_LEGAL

            btnEdit.Visible = False
            btnEditSeparator.Visible = False

            btnSave.Visible = True
            btnSaveSeparator.Visible = True

            pnlEntry.Enabled = True

            Call CalculateNetBillAmount()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Delete Click "
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

        Dim objDBError As New DBError

        If ObjInfoCtl.UserType = CONST_USERTYPE_ADMIN Then

            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode > 0 Then

                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(Cons_Grid_Search_BillNo, dgSearch.CurrentRow.Index).Value

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then

                    objDBError = oHeaderData.DeleteRecord(intSelectedCode, ObjInfoCtl.CompanyCode)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else

                        SetToolBarButton(frmMode.Search)

                    End If

                End If
            End If

        End If

    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        pnlEntry.Enabled = True

        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetHeaderControl()
        Call ResetDetailControl()
        TabControlMain.SelectTab(0)
        btnSave.Enabled = True
        txtBarCode.Focus()

    End Sub

#End Region

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click

        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        Me.Close()
        Me.Dispose()

    End Sub

#End Region

#Region " Print JV "

    Private Sub btnJV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnJV.Click

        Dim ShowViewer As New frmReportViewer
        Dim p As ReportParameter()
        Dim intLedgerHeaderCode As Integer
        Dim dtbJVData As New DataTable
        Dim oAccountData As New Business.Account

        Try

            intLedgerHeaderCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            dtbJVData = oAccountData.PrintLedgerJV(intLedgerHeaderCode, btyEntryType)

            If dtbJVData IsNot Nothing Then

                Dim strCompanyName As String

                strCompanyName = ObjInfoCtl.strCompanyName

                p = New ReportParameter(0) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "VOUCHER_LEDGER_JV.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_LEDGER_JV.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "VOUCHER_LEDGER_JV.rdlc"
                End If

                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_PROC_VOUCHER_LEDGER_JV", dtbJVData))


                ShowViewer.Show()



            End If


        Catch ex As Exception

            Call MsgBox(ex.Message)

        End Try
    End Sub

#End Region

#Region " SMS Send "

    Private Sub SendSalesOwnerSMS()

        Dim OSMSData As New Business.SMSSettings
        Dim oSMSEnt As New Entities.SMSSettings
        Dim strSMSData As String = String.Empty

        Try

            oSMSEnt = OSMSData.SelectSingleRecord(SMSSettingFor.SalesOwner)

            If oSMSEnt IsNot Nothing Then
                If oSMSEnt.Active = CONST_YES Then
                    oEntCompany = oCompanyData.SelectSingleRecord(cmbCompany.SelectedValue)

                    If oEntCompany IsNot Nothing Then

                        If oEntCompany.MobileNo <> "" Then
                            strSMSData = oSMSEnt.SMSText

                            strSMSData = strSMSData.Replace("<Status>", IIf(bolAddRecord, "Add", "Update"))
                            strSMSData = strSMSData.Replace("<BillDate>", Format(dtpBillDate.Value, "dd-MM-yy") & " : " & Format(DateTime.Now, "hh:mm tt"))
                            strSMSData = strSMSData.Replace("<BillNo>", strDocumentNo)
                            strSMSData = strSMSData.Replace("<CustomerName>", CStr(txtCustomer.Text))
                            strSMSData = strSMSData.Replace("<BillType>", cmbSalesType.Text)
                            strSMSData = strSMSData.Replace("<NetAmount>", Val(txtNetBillAmount.Text))

                            If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
                                If Not ObjInfoCtl.SendSMSViaSIM(oEntCompany.MobileNo, strSMSData.ToString) Then

                                End If
                            Else
                                If Not ObjInfoCtl.SendSMSViaInternet(oEntCompany.MobileNo, strSMSData.ToString, "Trans") Then

                                End If
                            End If

                        End If

                    End If

                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub SendSalesSMS()
        Dim OSMSData As New Business.SMSSettings
        Dim oSMSEnt As New Entities.SMSSettings
        Dim strSMSText As String
        Try

            oSMSEnt = OSMSData.SelectSingleRecord(SMSSettingFor.Sales)
            If oSMSEnt IsNot Nothing Then
                If oSMSEnt.Active = CONST_YES Then
                    strSMSText = oSMSEnt.SMSText.Replace("<NetAmount>", Val(txtNetBillAmount.Text))
                    strSMSText = strSMSText.Replace("<BillDate>", Format(dtpBillDate.Value, "dd-MM-yy"))
                    strSMSText = strSMSText.Replace("<BillNo>", strDocumentNo)
                    strSMSText = strSMSText.Replace("<BillType>", cmbSalesType.Text)
                    strSMSText = strSMSText.Replace("<CustomerName>", txtCustomer.Text)
                    strSMSText = strSMSText.Replace("<BillType>", cmbSalesType.Text)
                    If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
                        If Not ObjInfoCtl.SendSMSViaSIM(txtCustomerMobileNo.Text, strSMSText) Then
                            Call MsgBox("SMS Send Failed..")
                        End If
                    Else
                        If Not ObjInfoCtl.SendSMSViaInternet(txtCustomerMobileNo.Text, strSMSText, "Trans") Then

                        End If
                    End If

                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Try

            'btnSave.Enabled = False

            If NewSaveData() Then

                If _drillDownCode = 0 Then

                    If ObjInfoCtl.ShowExchangeAmountPanelInRetailBill = CONST_YES Then

                        If Val(txtReceivedAmount.Text) <> 0 Then
                            pnlFinalReceipt.Visible = True
                            txtFinalReceiptBillAmount.Text = txtNetBillAmount.Text
                            txtFinalReceiptCashReceipt.Text = ""
                            txtFinalReceiptExchangeAmount.Text = ""

                            txtFinalReceiptCashReceipt.Focus()

                            Exit Sub
                        End If

                    End If


                    If MsgBox("Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                        PrintSalesBillFirstTime()
                    End If


                    If ObjInfoCtl.SMSEnabled = CONST_YES Then
                        Call SendSalesOwnerSMS()
                    End If

                    If ObjInfoCtl.SMSEnabled = CONST_YES And txtCustomerMobileNo.Text <> "" Then
                        If MsgBox("Do You Want To Send SMS ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                            Call SendSalesSMS()
                        End If
                    End If

                    If ObjInfoCtl.ShowRetailSalesLastBill = CONST_NO Then

                        If TabControlMain.SelectedTab.TabIndex = 0 Then

                            Call ResetHeaderControl()
                            Call ResetDetailControl()

                            txtBarCode.Focus()
                            SetToolBarButton(frmMode.Add)

                        End If

                        bolAddRecord = True
                        bolEditRecord = False
                        'btnSave.Enabled = True

                    Else

                        If intSelectedCode > 0 Then

                            'btnSave.Enabled = True
                            bolAddRecord = False
                            bolEditRecord = True


                            btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                            Call GetRecordDetail(intSelectedCode)
                            btyEntryType = CONST_ENTRYTYPE_LEGAL

                            'Call GetRecordDetail(intSelectedCode)
                            TabControlMain.SelectTab(0)
                            SetToolBarButton(frmMode.Edit)
                            pnlEntry.Enabled = False

                        End If

                    End If


                Else

                    Me.Close()
                    Me.Dispose()

                End If


            End If



        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Print Click"

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim strInvoice As String
        Dim blnRetail As Boolean = False
        strInvoice = CStr(Me.dgSearch.Item(Cons_Grid_Search_InvoiceType, dgSearch.CurrentRow.Index).Value)
        If strInvoice = "Retail" Then
            blnRetail = True
        End If
        Call PrintSalesBill(blnRetail)

        If TabControlMain.SelectedTab.TabIndex = 0 Then
            Call ResetHeaderControl()
            Call ResetDetailControl()
            SetToolBarButton(frmMode.Add)

            bolAddRecord = True
            bolEditRecord = False
        End If



    End Sub

    Private Sub GetYearlySalesOfCustomer()
        Dim dtbYearlySales As New DataTable
        Dim strSql As String
        Dim oGetData As New Business.GetRecordSet


        Try

            If txtCustomer.Tag <> 0 Then

                strSql = "SELECT SUM(FinalSource.NetSales) AS NetSales " & _
                         "FROM   (Select ISNULL(SUM(NetAmount),0) As NetSales " & _
                         "        From   tranSalesHeader " & _
                         "        WHERE  CustomerCode = " & txtCustomer.Tag & " " & _
                         "        UNION ALL " & _
                         "        Select ISNULL(SUM(NetAmount),0) As NetSales " & _
                         "        From   tranSalesHeaderI " & _
                         "        WHERE  CustomerCode = " & txtCustomer.Tag & " " & _
                         "        ) As FinalSource "

                dtbYearlySales = oGetData.OpenRecordSet(strSql)

                If dtbYearlySales.Rows.Count > 0 Then
                    dblYearlySalesAmount = dtbYearlySales.Rows(0)("NetSales")
                    lblYearlySales.Text = ": " & Format(dblYearlySalesAmount, "#0.00")
                Else
                    lblYearlySales.Text = ""
                End If

            Else
                lblYearlySales.Text = ""
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PrintSalesBillFirstTime()

        Dim ShowViewer As New frmReportViewer
        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim p As ReportParameter()
        Dim strAmountInWord As String
        Dim oGetData As New Business.GetRecordSet
        Try

            dtbReportData = oHeaderData.PrintBill(intSelectedCode, CONST_ENTRYTYPE_ILLEGAL, ObjInfoCtl.ProcedureNameSalesBill)

            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String

                'Dim dviewTax As New DataView(dtbTaxRate)


                strCompanyName = dtbReportData(0)("CompanyName")

                p = New ReportParameter(8) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)
                p(1) = New ReportParameter("BillType", "Cash")
                p(2) = New ReportParameter("OrigionalDuplicate", "Original")

                p(3) = New ReportParameter("InvoiceType", "Retail")

                dblTotalProfitAmount = 0
                p(4) = New ReportParameter("TotalProfitCode", 0)

                strCompanyAddress = dtbReportData(0)("CompanyAddress1") & dtbReportData(0)("CompanyAddress2")
                strCompanyCity = dtbReportData(0)("CompanyCity")
                strContactDetail = dtbReportData(0)("CompanyPhoneNo") & " " & dtbReportData(0)("CompanyMobileNo")

                p(5) = New ReportParameter("Address", strCompanyAddress)
                p(6) = New ReportParameter("City", strCompanyCity)
                p(7) = New ReportParameter("ContactDetail", strContactDetail)

                strAmountInWord = oGetData.AmtInWord(Math.Abs(CDbl(dtbReportData(0)("NetAmount"))))

                p(8) = New ReportParameter("AmountInWord", strAmountInWord)

                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then

                    'Print Directly Start
                    Dim report As LocalReport = New LocalReport()
                    report.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")
                    report.SetParameters(p)
                    report.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))

                    Export(report)

                    m_currentPageIndex = 0
                    Print()

                    If m_streams IsNot Nothing Then
                        For Each stream As Stream In m_streams
                            stream.Close()
                        Next
                        m_streams = Nothing
                    End If
                    'Print Directly End

                Else

                    '*******************Old Code which puted in exeptions

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    '    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\SalesBill.rdlc"

                    'Else
                    '    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\SalesBill.rdlc"
                    'End If
                    If cmbInvoiceType.Text = "Retail" Then
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\RetailBill.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\SalesBill.rdlc"
                    End If
                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))
                    ShowViewer.Show()

                End If

            End If



        Catch ex As Exception

            Call MsgBox(ex.Message)

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")) Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & dtbReportData(0)("SalesBillFileName")
            End If
            'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")

            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))


            ShowViewer.Show()

        End Try
    End Sub

    Private Sub PrintSalesBill(ByVal retail As Boolean)

        Dim ShowViewer As New frmReportViewer
        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim p As ReportParameter()
        Dim intPrintSelectedBillCode As Integer
        Dim strAmountInWord As String
        Dim oGetData As New Business.GetRecordSet
        Try

            intPrintSelectedBillCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            dtbReportData = oHeaderData.PrintBill(intPrintSelectedBillCode, 1, ObjInfoCtl.ProcedureNameSalesBill)


            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String

                strCompanyName = dtbReportData(0)("CompanyName")

                p = New ReportParameter(8) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)
                p(1) = New ReportParameter("BillType", "Cash")
                p(2) = New ReportParameter("OrigionalDuplicate", "Original")

                p(3) = New ReportParameter("InvoiceType", "Retail")

                dblTotalProfitAmount = 0
                p(4) = New ReportParameter("TotalProfitCode", 0)

                strCompanyAddress = dtbReportData(0)("CompanyAddress1") & dtbReportData(0)("CompanyAddress2")
                strCompanyCity = dtbReportData(0)("CompanyCity")
                strContactDetail = dtbReportData(0)("CompanyPhoneNo") & " " & dtbReportData(0)("CompanyMobileNo")

                p(5) = New ReportParameter("Address", strCompanyAddress)
                p(6) = New ReportParameter("City", strCompanyCity)
                p(7) = New ReportParameter("ContactDetail", strContactDetail)

                strAmountInWord = oGetData.AmtInWord(Math.Abs(CDbl(dtbReportData(0)("NetAmount"))))

                p(8) = New ReportParameter("AmountInWord", strAmountInWord)


                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then

                    '*******Print Directly Start
                    Dim report As LocalReport = New LocalReport()

                    report.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")

                    report.SetParameters(p)
                    report.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))


                    Export(report)

                    m_currentPageIndex = 0
                    Print()

                    If m_streams IsNot Nothing Then
                        For Each stream As Stream In m_streams
                            stream.Close()
                        Next
                        m_streams = Nothing
                    End If

                    '*******Print Directly End

                Else

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If retail = True Then
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\RetailBill.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\SalesBill.rdlc"
                    End If
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))


                    ShowViewer.Show()

                End If

            End If

        Catch ex As Exception

            Call MsgBox(ex.Message)


            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")) Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & dtbReportData(0)("SalesBillFileName")
            End If
            'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")


            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))


            ShowViewer.Show()

        End Try
    End Sub
#End Region

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged

        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            SetToolBarButton(frmMode.Search)

            pnlEntry.Enabled = True
            btnAdd.Visible = True
            bolAddRecord = True
            bolEditRecord = False

        Else
            If bolAddRecord Then
                SetToolBarButton(frmMode.Add)
                btyEntryType = CONST_ENTRYTYPE_LEGAL
                SetEntryType(btyEntryType)
            End If

        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try

            dtbSalesEntry = New DataTable

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbSalesEntry = oHeaderData.SelectAllRecord(ObjInfoCtl.YearCode, ObjInfoCtl.datYearStartDate, ObjInfoCtl.datYearEndDate, ObjInfoCtl.CompanyCode)
            Else
                dtbSalesEntry = oHeaderData.SelectAllRecordWithIllegal(ObjInfoCtl.YearCode, ObjInfoCtl.datYearStartDate, ObjInfoCtl.datYearEndDate, ObjInfoCtl.CompanyCode)
            End If

            myDataView = New DataView(dtbSalesEntry)

            dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbSalesEntry.Columns("Code").ToString
            dgSearch.Columns(Cons_Grid_Search_BillDate).DataPropertyName = dtbSalesEntry.Columns("DocumentDate").ToString
            dgSearch.Columns(Cons_Grid_Search_BillNo).DataPropertyName = dtbSalesEntry.Columns("DocumentNo").ToString
            dgSearch.Columns(Cons_Grid_Search_CustomerName).DataPropertyName = dtbSalesEntry.Columns("CustomerName").ToString
            dgSearch.Columns(Cons_Grid_Search_CompanyName).DataPropertyName = dtbSalesEntry.Columns("CompanyName").ToString
            dgSearch.Columns(Cons_Grid_Search_SalesType).DataPropertyName = dtbSalesEntry.Columns("SalesType").ToString
            dgSearch.Columns(Cons_Grid_Search_InvoiceType).DataPropertyName = dtbSalesEntry.Columns("InvoiceType").ToString
            dgSearch.Columns(Cons_Grid_Search_NetAmount).DataPropertyName = dtbSalesEntry.Columns("NetAmount").ToString
            dgSearch.Columns(Cons_Grid_Search_RecievedAmount).DataPropertyName = dtbSalesEntry.Columns("ReceivedAmount").ToString
            dgSearch.Columns(Cons_Grid_Search_PendingAmount).DataPropertyName = dtbSalesEntry.Columns("OutStandingAmount").ToString
            dgSearch.Columns(Cons_Grid_Search_EntryTime).DataPropertyName = dtbSalesEntry.Columns("EntryTime").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ResetSearchControl()

        txtSearchBillNo.Enabled = True
        txtSearchCustomer.Enabled = True
        txtSearchCompany.Enabled = True
        txtSearchSalesType.Enabled = True
        txtSearchInvoiceType.Enabled = True
        txtSearchDate.Enabled = True
        txtSearchNetAmount.Enabled = True
        txtSearchPendingAmount.Enabled = True
        txtSearchReceivedAmount.Enabled = True

        txtSearchBillNo.Text = ""
        txtSearchCompany.Text = ""
        txtSearchSalesType.Text = ""
        txtSearchInvoiceType.Text = ""
        txtSearchCustomer.Text = ""
        txtSearchDate.Text = ""
        txtSearchNetAmount.Text = ""
        txtSearchPendingAmount.Text = ""
        txtSearchReceivedAmount.Text = ""

    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
        Call ResetSearchControl()
    End Sub

    'Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
    '    If e.RowIndex >= 0 Then
    '        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)
    '    End If
    'End Sub

    Private Sub dgSearch_CellDoubleClitck(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick

        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)

        If intSelectedCode > 0 Then
            bolAddRecord = False
            bolEditRecord = True
            Call GetRecordDetail(intSelectedCode)
            TabControlMain.SelectTab(0)
            SetToolBarButton(frmMode.Edit)
            pnlEntry.Enabled = False
        End If

    End Sub

    Private Sub dgSearch_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnEdit_Click(sender, e)
        ElseIf e.KeyCode = Keys.Delete Then
            Me.btnDelete_Click(sender, e)
        End If
    End Sub
#End Region

#Region " Sales Detail Button Click Event "

#Region " Detail Sales Add Button "

    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click

        Dim objDBError As New Business.DBError

        Dim intSrNo As Integer = 0

        If txtBarCode.Tag > 0 Then

            If dblNetRate = 0 Then
                MsgBox("Rate value Is Zero...", MsgBoxStyle.OkOnly, "Rate Required.")
                Exit Sub
            End If

            dgSales.Rows.Add(1)

            For intx As Integer = 0 To dgSales.RowCount - 1
                If dgSales.Item(Cons_Grid_Detail_RowStatus, intx).Value <> GridRowStatus.Delete Then
                    intSrNo += 1
                End If
            Next

            intRowPosition = dgSales.Rows.Count - 1

            dblItemAmount = dblNetRate * dblQuantity
            dblProfitAmount = Math.Round(dblItemAmount - CDbl(dblItemCostPrice * dblQuantity), 2)

            dgSales.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = GridRowStatus.Add
            dgSales.Item(Cons_Grid_Detail_SequenceNo, intRowPosition).Value = intSrNo

            dgSales.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0

            If bolEditRecord Then
                dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
            Else
                dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
            End If

            dgSales.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = intItemCode
            dgSales.Item(Cons_Grid_Detail_SizeCode, intRowPosition).Value = intSizeCode
            dgSales.Item(Cons_Grid_Detail_ColorCode, intRowPosition).Value = intColorCode
            dgSales.Item(Cons_Grid_Detail_DesignCode, intRowPosition).Value = intDesignCode
            dgSales.Item(Cons_Grid_Detail_LotNoCode, intRowPosition).Value = intLotNoCode
            dgSales.Item(Cons_Grid_Detail_Delivered, intRowPosition).Value = CONST_YES
            dgSales.Item(Cons_Grid_Detail_SalesManCode, intRowPosition).Value = intItemSalesManCode
            dgSales.Item(Cons_Grid_Detail_SalesManName, intRowPosition).Value = strItemSalesManName

            dgSales.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = txtBarCode.Tag
            dgSales.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = strBarCode
            dgSales.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = strItemName
            dgSales.Item(Cons_Grid_Detail_Size, intRowPosition).Value = strSize
            dgSales.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = Format(dblQuantity, "#0.00")
            dgSales.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = strItemUOM
            dgSales.Item(Cons_Grid_Detail_PCs, intRowPosition).Value = 1
            dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(dblRate, "#0.00")
            dgSales.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value = Format(dblItemDiscountPercentage, "#0.00")
            dgSales.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value = Format(dblItemDiscountAmount, "#0.00")
            dgSales.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value = dblNetRate
            dgSales.Item(Cons_Grid_Detail_AddCharges, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = dblItemAmount
            dgSales.Item(Cons_Grid_Detail_ProfitAmount, intRowPosition).Value = dblProfitAmount
            dgSales.Item(Cons_Grid_Detail_ItemNotes, intRowPosition).Value = ""
            dgSales.Item(Cons_Grid_Detail_QuantityDescription, intRowPosition).Value = ""
            dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, intRowPosition).Value = dblItemOrigionalQuantity

            dgSales.Item(Cons_Grid_Detail_StockType, intRowPosition).Value = btyStockType

            dgSales.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = dblVATPercentage
            dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value = dblAdditionalVATPercentage

            dblActualRate = dblItemAmount - (dblItemAmount * (dblVATPercentage + dblAdditionalVATPercentage) / 100)

            dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = Math.Round(dblItemAmount * dblVATPercentage * 0.01, 2)
            dgSales.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = Math.Round(dblItemAmount * dblAdditionalVATPercentage * 0.01, 2)

            dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = btyIsReturnItem

            If btyIsReturnItem = CONST_YES Then
                dgSales.Rows(intRowPosition).DefaultCellStyle.ForeColor = Drawing.Color.Red
            End If

            dgSales.FirstDisplayedScrollingRowIndex = dgSales.RowCount - 1

            objDBError = oDetailData.InsertTempSalesItemRecord(txtBarCode.Tag, ObjInfoCtl.UserCode, dblQuantity * IIf(btyIsReturnItem = CONST_YES, -1, 1))
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Add", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Call CalculateNetBillAmount()
            Call ResetDetailControl()

            txtBarCode.Focus()

        Else

            MsgBox("Please Enter Item...", MsgBoxStyle.OkOnly, "Item Required.")
            btnItemHelp.Focus()
            Exit Sub

        End If

    End Sub

#End Region

#Region " Detail Sales Delete Button "

    Private Sub btnDetailDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailDelete.Click

        Dim intSalesDetailCode As Integer
        Dim intSalesDetailItemCode As Integer
        Dim dblSalesDetailQuantity As Double

        Dim dbError As New Business.DBError

        Try

            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                intSalesDetailCode = dgSales.Item(Cons_Grid_Detail_Code, dgSales.CurrentRow.Index).Value
                intSalesDetailItemCode = dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value
                dblSalesDetailQuantity = dgSales.Item(Cons_Grid_Detail_Quantity, dgSales.CurrentRow.Index).Value


                dgSales.Item(Cons_Grid_Detail_RowStatus, dgSales.CurrentRow.Index).Value = GridRowStatus.Delete
                dgSales.Rows(dgSales.CurrentRow.Index).Visible = False

                dbError = oDetailData.DeleteTempSalesItemRecord(intSalesDetailItemCode, ObjInfoCtl.UserCode)

                If dbError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & dbError.ErrorDesc, "Temp Item Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                Dim intSrNo As Integer = 0
                For intX As Integer = 0 To dgSales.RowCount - 1
                    If dgSales.Item(Cons_Grid_Detail_RowStatus, intX).Value <> GridRowStatus.Delete Then
                        intSrNo += 1
                        dgSales.Item(Cons_Grid_Detail_SequenceNo, intX).Value = intSrNo
                    End If
                Next

                Call CalculateNetBillAmount()

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#End Region

#Region " TextBox Validated Event "

    Private Sub txtFinalDiscountPercentage_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscountPercentage.GotFocus
        If Val(txtFinalDiscountPercentage.Text) = 0 Then
            txtFinalDiscountPercentage.Text = ""
        End If
    End Sub

    Private Sub txtFinalDiscount_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscount.GotFocus
        If Val(txtFinalDiscountPercentage.Text) = 0 Then
            txtFinalDiscount.Text = ""
        End If
        If Val(txtFinalDiscount.Text) = 0 Then
            txtFinalDiscount.Text = ""
        End If
    End Sub

    Private Sub txtAdditionalAmount_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdditionalAmount.GotFocus
        If Val(txtAdditionalAmount.Text) = 0 Then
            txtAdditionalAmount.Text = ""
        End If
    End Sub

    Private Sub txtAdditionalAmount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdditionalAmount.KeyUp
        Call CalculateNetBillAmount()
    End Sub
    Private Sub txtAdditionalAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdditionalAmount.LostFocus
        txtAdditionalAmount.Text = Format(Val(txtAdditionalAmount.Text), "#0.00")
    End Sub


    Private Sub txtFinalDiscount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFinalDiscount.KeyUp
        bolManualDiscount = True
        If Val(txtFinalDiscount.Text) <> 0 Then
            dblFinalDiscountPercentage = Math.Round(CDbl(txtFinalDiscount.Text) * 100 / (CDbl(txtGrossAmount.Text) - CDbl(txtSalesReturnAmount.Text)), 3)
            txtFinalDiscountPercentage.Text = Format(dblFinalDiscountPercentage, "#0.000")
        Else
            dblFinalDiscountPercentage = 0
            txtFinalDiscount.Text = ""
            txtFinalDiscountPercentage.Text = 0
        End If

        Call CalculateNetBillAmount()
        bolManualDiscount = False
    End Sub

    Private Sub txtFinalDiscountPercentage_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFinalDiscountPercentage.KeyUp
        Dim dblFinalDiscount As Double
        bolManualDiscount = True
        If Val(txtFinalDiscountPercentage.Text) <> 0 Then
            dblFinalDiscountPercentage = txtFinalDiscountPercentage.Text
            dblFinalDiscount = Format(Math.Round((CDbl(txtGrossAmount.Text) - CDbl(txtSalesReturnAmount.Text)) * dblFinalDiscountPercentage * 0.01, 2), "#0.00")
            If dblFinalDiscount <> 0 Then
                txtFinalDiscount.Text = Format(dblFinalDiscount, "#0.00")
            End If
        End If

        Call CalculateNetBillAmount()
        bolManualDiscount = False
    End Sub

    Private Sub txtFinalDiscount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscount.LostFocus
        txtFinalDiscount.Text = Format(Val(txtFinalDiscount.Text), "#0.00")
    End Sub

    Private Sub txtFinalDiscountPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscountPercentage.LostFocus
        If Val(txtFinalDiscountPercentage.Text) <> 0 Then
            txtFinalDiscountPercentage.Text = Format(CDbl(txtFinalDiscountPercentage.Text), "#0.000")
        Else
            txtFinalDiscountPercentage.Text = Format(0, "#0.000")
        End If
    End Sub

#End Region

#Region " Bill Date Value Change "

    Private Sub dtpBillDate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpBillDate.LostFocus
        If Not bolFormLoad Then

            If dtpBillDate.Value < ObjInfoCtl.datYearStartDate Or _
                dtpBillDate.Value > ObjInfoCtl.datYearEndDate Then

                Call MsgBox("Bill Date Not In Financial Year")
                dtpBillDate.Focus()
                Exit Sub
            End If

            If bolAddRecord Then
                If ObjInfoCtl.AllowUserBackDatedEntry = CONST_NO Then
                    If dtpBillDate.Value < Date.Today Then
                        Call MsgBox("Back Dated Entry Prohibited...!", MsgBoxStyle.Critical, Me.Text)
                        dtpBillDate.Value = Date.Today
                        dtpBillDate.Focus()
                    End If
                End If
            End If

        End If

    End Sub

#End Region

#Region " Combo Selected Index Change "

    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged

        If Not bolFormLoad Then
            Call GetDefaultVoucherTypeDetail()
        End If
    End Sub

    Private Sub cmbInvoiceType_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbInvoiceType.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbInvoiceType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbInvoiceType.SelectedIndexChanged
        If Not bolFormLoad Then
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                Call GetDefaultVoucherTypeDetail()
            End If
        End If
    End Sub

    Private Sub cmbSalesType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbSalesType.SelectedIndexChanged
        If Not bolFormLoad Then
            If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CARD Then
                txtCardNo.Visible = True
                bank.Visible = True
                card.Visible = True
                bankName.Visible = True
                txtReceivedAmountCard.Text = txtReceivedAmount.Text
                txtReceivedAmount.Text = "0.00"
            Else
                txtCardNo.Visible = False
                bank.Visible = False
                card.Visible = False
                bankName.Visible = False
            End If
        End If
    End Sub

#End Region

#Region " Refresh Button Click Event "

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click
        If bolCustomerHelp Then

            Call btnCustomerHelp_Click(sender, e)


        ElseIf bolSalesManHelp Then
            dtbSalesMan = OSalesManData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

        ElseIf bolTagItemHelp Then

            Call btnItemHelp_Click(sender, e)

        ElseIf bolTagItemHelpBySearch Or bolItemHelpBySearch Then

            Call btnItemHelp_Click(sender, e)

        End If
    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBillNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchBillNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchSalesType_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchSalesType.TextChanged
        myDataView.RowFilter = "SalesType LIKE '%" & txtSearchSalesType.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchInvoiceType_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchInvoiceType.TextChanged
        myDataView.RowFilter = "InvoiceType LIKE '%" & txtSearchInvoiceType.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchCompany_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCompany.TextChanged
        myDataView.RowFilter = "CompanyName LIKE '%" & txtSearchCompany.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub


    Private Sub txtSearchCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCustomer.TextChanged
        myDataView.RowFilter = "CustomerName LIKE '%" & txtSearchCustomer.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub


    Private Sub txtSearchNetAmount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchNetAmount.TextChanged
        If txtSearchNetAmount.Text <> "" Then
            myDataView.RowFilter = "NetAmount = " & Val(txtSearchNetAmount.Text) & ""
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

    End Sub

    Private Sub txtSearchReceivedAmount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchReceivedAmount.TextChanged
        If txtSearchReceivedAmount.Text <> "" Then
            myDataView.RowFilter = "ReceivedAmount = " & Val(txtSearchReceivedAmount.Text) & ""
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

    End Sub

    Private Sub txtSearchPendingAmount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchPendingAmount.TextChanged
        If txtSearchPendingAmount.Text <> "" Then
            myDataView.RowFilter = "OutStandingAmount = " & Val(txtSearchPendingAmount.Text) & ""
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

    End Sub



    Private Sub txtSearchDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDate.Validated
        If txtSearchDate.Text <> "" Then
            myDataView.RowFilter = "DocumentDate = '" & txtSearchDate.Text & "'"
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

    End Sub


#End Region

#Region " Sales Grid Events "

    Private Sub dgSales_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellDoubleClick
        If e.ColumnIndex = Cons_Grid_Detail_SalesManName Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            bolCustomerCityHelp = False
            bolCustomerGroupHelp = False
            bolCustomerHelp = False
            bolTagItemHelp = False
            bolTagItemHelpBySearch = False
            bolItemHelpBySearch = False
            bolSalesManHelp = False
            bolItemSalesManHelp = True
            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolFromCouponCodeHelp = False
            bolToCouponCodeHelp = False

            SearchGrid.dtTable = dtbSalesMan
            SearchGrid.HelpField = "SalesManName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.txtSearch.Text = ""
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Focus()
            lblCustomerHelp.Text = "Sales Man Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"
        End If
    End Sub

    Private Sub dgSales_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgSales.GotFocus
        lblInstruction.Text = "Press BackSpace For Return To BarCode"
    End Sub

    Private Sub dgSales_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgSales.LostFocus
        lblInstruction.Text = ""
    End Sub

    Private Sub dgSales_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgSales.KeyUp
        If e.KeyCode = Keys.Escape Then
            txtCustomer.Focus()
        End If
        If e.KeyCode = Keys.Back Then
            txtBarCode.Focus()
        End If

    End Sub

    Private Sub dgSales_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellEndEdit
        If e.ColumnIndex = Cons_Grid_Detail_Quantity Or _
                e.ColumnIndex = Cons_Grid_Detail_Rate Or _
                    e.ColumnIndex = Cons_Grid_Detail_LessPercentage Or _
                e.ColumnIndex = Cons_Grid_Detail_LessAmount Or _
                e.ColumnIndex = Cons_Grid_Detail_NetRate Or _
            e.ColumnIndex = Cons_Grid_Detail_AddCharges Then
            If bolAddRecord = True Then
                Dim dblChangeQuantity As Double = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, dgSales.CurrentRow.Index).Value)
                Dim dblChangeOrgQuantity As Double = CDbl(dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, dgSales.CurrentRow.Index).Value)
                If dblChangeQuantity <= dblChangeOrgQuantity Then
                    Call UpdateSalesDetail(dgSales.CurrentCell.ColumnIndex)
                Else
                    MsgBox("Quantity Not More than current Stock..!")
                    txtBarCode.Focus()
                    Exit Sub
                End If

            Else
                Call UpdateSalesDetail(dgSales.CurrentCell.ColumnIndex)
            End If
            txtBarCode.Focus()
        End If
    End Sub

    Private Sub dgSales_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellClick

        oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)

        If oTagItemEnt IsNot Nothing Then
            dblItemCostPrice = oTagItemEnt.CostPrice

            oItemEnt = oItemData.SelectSingleRecord(oTagItemEnt.ItemCode)
            If oItemEnt IsNot Nothing Then
                oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                If oItemCategoryEnt IsNot Nothing Then
                    oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                    If oUOMEnt IsNot Nothing Then
                        btyCalculatorRequired = oUOMEnt.CalculatorRequired
                    Else
                        btyCalculatorRequired = 0
                    End If
                Else
                    btyCalculatorRequired = 0
                End If
            Else
                btyCalculatorRequired = 0
            End If

        Else
            dblItemCostPrice = 0
        End If

        If ObjInfoCtl.ShowCostRateInRetailSales = CONST_YES Then

            dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = Math.Round(dblItemCostPrice, 0)
            dgItemSummary.Refresh()
        End If

        If e.ColumnIndex = Cons_Grid_Detail_ItemImage Then
            Dim strStartUpPath As String

            strStartUpPath = Application.StartupPath

            oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)
            If oTagItemEnt IsNot Nothing Then
                If File.Exists(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oTagItemEnt.ImageName) Then
                    picItemImage.BackgroundImage = New Bitmap(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oTagItemEnt.ImageName)
                    picItemImage.BackgroundImageLayout = ImageLayout.Stretch

                    grpItemImage.Visible = True
                    grpItemImage.BringToFront()
                    btnImageClose.Focus()
                Else
                    picItemImage.BackgroundImage = Nothing
                    Call MsgBox("No Image Found...!")
                End If

            End If

        ElseIf e.ColumnIndex = Cons_Grid_Detail_RecordDelete Then
            Call btnDetailDelete_Click(sender, e)
        ElseIf e.ColumnIndex = Cons_Grid_Detail_AdditionalDetail Then
            pnlItemAdditionalDetail.Visible = True
            txtItemNotes.Text = dgSales.Item(Cons_Grid_Detail_ItemNotes, dgSales.CurrentRow.Index).Value
            'chkDelivered.Checked = IIf(dgSales.Item(Cons_Grid_Detail_Delivered, dgSales.CurrentRow.Index).Value = CONST_YES, True, False)


            txtItemNotes.Focus()
        End If


    End Sub

#End Region

#Region " Item Additional Detail Close Button "
    Private Sub btnCloseItemNotes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCloseItemNotes.Click
        dgSales.Item(Cons_Grid_Detail_ItemNotes, dgSales.CurrentRow.Index).Value = txtItemNotes.Text
        'dgSales.Item(Cons_Grid_Detail_Delivered, dgSales.CurrentRow.Index).Value = IIf(chkDelivered.Checked, CONST_YES, CONST_NO)

        pnlItemAdditionalDetail.Visible = False
        txtBarCode.Focus()
    End Sub
#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged

        If Not bolFormLoad Then

            If pnlHelpGrid.Visible = False Then

                If bolHelpCloseByEscape Then

                    If bolCustomerHelp Then
                        txtCustomer.Focus()
                    ElseIf bolSalesHistory Then
                        txtBarCode.Focus()
                    ElseIf bolTagItemHelp Then
                        btnItemHelp.Focus()
                    ElseIf bolTagItemHelpBySearch Then
                        btnItemHelp.Focus()
                    End If

                End If
            Else
                bolHelpCloseByEscape = True
            End If
        End If
    End Sub

#Region " BarCode Validated "

    Private Sub txtBarCode_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.GotFocus
        txtBarCode.BackColor = Drawing.Color.NavajoWhite
        lblInstruction.Text = "Press SpaceBar For Stock Help. F4 For Item Help"
    End Sub
    Private Sub txtBarCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.LostFocus
        txtBarCode.BackColor = Drawing.Color.White
        lblInstruction.Text = ""
    End Sub


    Private Sub txtBarCode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBarCode.KeyDown

        If (e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab) Then
            Call txtBarCode_Validated(sender, e)
        ElseIf e.KeyCode = Keys.F4 Then
            Call btnWithoutStockItemHelp_Click(sender, e)
            SearchGrid.txtSearch.Focus()
        ElseIf e.KeyCode = Keys.Escape Then
            If txtBarCode.Text = "" And dgSales.RowCount > 0 Then
                dgSales.Rows(dgSales.RowCount - 1).Cells(Cons_Grid_Detail_Quantity).Selected = True
                dgSales.Select()
                dgSales.BeginEdit(True)
            End If
        ElseIf e.KeyCode = Keys.Space Then
            bolTagItemHelpBySearch = True
            bolItemHelpBySearch = True
            Call btnItemHelp_Click(sender, e)
            SearchGrid.txtSearch.Focus()
        End If
    End Sub

    Private Sub txtBarCode_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.Validated

        Dim dtbBarCodeItem As DataTable

        If txtBarCode.Text <> "" Then

            If chkReturnItem.Checked Then
                If ObjInfoCtl.CheckReturnItemIsSold = CONST_YES Then

                    dtbBarCodeItem = oTagItemData.GetBarCodeWiseReturnItem(txtBarCode.Text, ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue, txtCustomer.Tag)
                    If dtbBarCodeItem.Rows.Count > 0 Then
                        intItemSalesManCode = dtbBarCodeItem.Rows(0)("SalesManCode")
                        strItemSalesManName = dtbBarCodeItem.Rows(0)("SalesManName")
                    Else
                        intItemSalesManCode = 0
                        strItemSalesManName = ""
                    End If

                Else
                    dtbBarCodeItem = oTagItemData.GetBarCodeWiseReturnItemFromStock(txtBarCode.Text)
                End If
            Else

                If bolTagItemHelpBySearch Then
                    dtbBarCodeItem = oTagItemData.GetTagItemByCode(txtBarCode.Tag, dtpBillDate.Value, ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)
                Else
                    dtbBarCodeItem = oTagItemData.GetBarCodeWiseItem(txtBarCode.Text, dtpBillDate.Value, ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)
                End If

            End If

            If dtbBarCodeItem.Rows.Count > 0 Then

                txtBarCode.Tag = dtbBarCodeItem.Rows(0)("TagItemCode")

                dblVATPercentage = dtbBarCodeItem.Rows(0)("VATPercentage")
                dblAdditionalVATPercentage = dtbBarCodeItem.Rows(0)("AddVATPercentage")

                intItemCode = dtbBarCodeItem.Rows(0)("ItemCode")
                intSizeCode = dtbBarCodeItem.Rows(0)("SizeCode")
                intColorCode = dtbBarCodeItem.Rows(0)("ColorCode")
                intDesignCode = dtbBarCodeItem.Rows(0)("DesignCode")
                intLotNoCode = dtbBarCodeItem.Rows(0)("LotNoCode")

                strItemName = dtbBarCodeItem.Rows(0)("ItemName")
                strBarCode = dtbBarCodeItem.Rows(0)("BarCode")
                strSize = dtbBarCodeItem.Rows(0)("Size")

                dblItemOrigionalQuantity = dtbBarCodeItem.Rows(0)("Quantity")
                dblRate = dtbBarCodeItem.Rows(0)("Rate")
                dblItemDiscountPercentage = dtbBarCodeItem.Rows(0)("DiscountPercentage")
                If dblItemDiscountPercentage = 0 Then
                    dblItemDiscountAmount = dtbBarCodeItem.Rows(0)("Discount")
                    dblItemDiscountPercentage = Math.Round((100 * dtbBarCodeItem.Rows(0)("Discount")) / dtbBarCodeItem.Rows(0)("Rate"), 0)
                Else
                    dblItemDiscountAmount = dtbBarCodeItem.Rows(0)("DiscountPercentage") * dblRate / 100
                End If

                dblNetRate = dblRate - dblItemDiscountAmount
                dblItemCostPrice = dtbBarCodeItem.Rows(0)("CostRate")
                If ObjInfoCtl.ShowCostRateInRetailSales = CONST_YES Then
                    dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = Math.Round(dblItemCostPrice, 0)
                End If

                intSalesHistoryItemCode = dtbBarCodeItem.Rows(0)("ItemCode")
                strItemUOM = dtbBarCodeItem.Rows(0)("UOM")
                dblQuantity = dtbBarCodeItem.Rows(0)("MinSellQuantity")
                btyStockType = dtbBarCodeItem.Rows(0)("StockEntryType")

                If chkReturnItem.Checked Then
                    btyIsReturnItem = CONST_YES
                Else
                    btyIsReturnItem = CONST_NO
                End If

                Call btnDetailAdd_Click(sender, e)

            Else

                Call MsgBox("Record Not Found Or Item Is Not Valid For Selected Company...!")

                Call ResetDetailControl()

                Call btnItemHelp_Click(sender, e)

            End If

        End If

        bolTagItemHelpBySearch = False
        bolTagItemHelp = False
    End Sub

#End Region

#Region " Update Sales Detail Grid Record "

    Private Sub UpdateSalesDetail(ByVal intColumnIndex As Integer)

        Dim dblChangeQuantity As Double
        Dim dblChangeNetRate As Double
        Dim dblChangeDiscountPercentage As Double
        Dim dblChangeDiscountAmount As Double
        Dim dblChangeNetAmount As Double
        Dim intChangeRowNumber As Integer
        Dim dblItemSellRate As Double
        Dim objDBError As New Business.DBError

        Try

            bolEditFromCalculator = False
            intChangeRowNumber = dgSales.CurrentRow.Index

            oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, intChangeRowNumber).Value)

            If oTagItemEnt IsNot Nothing Then
                dblItemCostPrice = oTagItemEnt.CostPrice
                dblItemSellRate = oTagItemEnt.SellRate
            Else
                dblItemCostPrice = 0
                dblItemSellRate = 0
                oTagItemEnt = New Entities.TagItem
            End If

            Select Case intColumnIndex

                Case Cons_Grid_Detail_Quantity

                    dblChangeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    dblChangeDiscountAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intChangeRowNumber).Value)
                    dblChangeDiscountPercentage = 100 * dblChangeDiscountAmount / CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    dblChangeNetRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) - dblChangeDiscountAmount
                    dblChangeNetAmount = dblChangeNetRate * dblChangeQuantity

                    If oTagItemEnt IsNot Nothing Then
                        If bolAddRecord Then
                            objDBError = oDetailData.DeleteTempSalesItemRecord(oTagItemEnt.Code, ObjInfoCtl.UserCode)
                            objDBError = oDetailData.InsertTempSalesItemRecord(oTagItemEnt.Code, ObjInfoCtl.UserCode, CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value))
                        End If

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Add", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                    End If

                Case Cons_Grid_Detail_AddCharges

                    dblChangeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    dblChangeDiscountAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intChangeRowNumber).Value)
                    dblChangeDiscountPercentage = 100 * dblChangeDiscountAmount / CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    dblChangeNetRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) - dblChangeDiscountAmount
                    dblChangeNetAmount = dblChangeNetRate * dblChangeQuantity

                    If oTagItemEnt IsNot Nothing Then
                        If bolAddRecord Then
                            objDBError = oDetailData.DeleteTempSalesItemRecord(oTagItemEnt.Code, ObjInfoCtl.UserCode)
                            objDBError = oDetailData.InsertTempSalesItemRecord(oTagItemEnt.Code, ObjInfoCtl.UserCode, CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value))
                        End If

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Add", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                    End If


                Case Cons_Grid_Detail_LessPercentage

                    dblChangeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    dblChangeDiscountPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_LessPercentage, intChangeRowNumber).Value)
                    dblChangeDiscountAmount = Math.Round(CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) * dblChangeDiscountPercentage * 0.01, 0)
                    dblChangeNetRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) - dblChangeDiscountAmount
                    dblChangeNetAmount = dblChangeNetRate * dblChangeQuantity

                Case Cons_Grid_Detail_LessAmount
                    dblChangeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    dblChangeDiscountAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intChangeRowNumber).Value)
                    dblChangeDiscountPercentage = 100 * dblChangeDiscountAmount / CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    dblChangeNetRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) - dblChangeDiscountAmount
                    dblChangeNetAmount = dblChangeNetRate * dblChangeQuantity

                Case Cons_Grid_Detail_NetRate

                    dblChangeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    dblChangeNetRate = CDbl(dgSales.Item(Cons_Grid_Detail_NetRate, intChangeRowNumber).Value)
                    If dblChangeNetRate > dblItemSellRate Then
                        dblChangeDiscountAmount = 0
                        dblChangeDiscountPercentage = 0
                    Else
                        dblChangeDiscountAmount = Math.Abs(dblChangeNetRate - CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value))
                        dblChangeDiscountPercentage = 100 * dblChangeDiscountAmount / CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    End If

                    dblChangeNetAmount = dblChangeNetRate * dblChangeQuantity


                Case Cons_Grid_Detail_Rate

                    dblChangeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    dblChangeNetRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)

                    dblChangeDiscountAmount = 0
                    dblChangeDiscountPercentage = 0

                    dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value = dblChangeNetRate

                    dblChangeNetAmount = dblChangeNetRate * dblChangeQuantity

            End Select

            If btyCalculatorRequired = CONST_NO Then
                dgSales.Item(Cons_Grid_Detail_PCs, intChangeRowNumber).Value = dblChangeQuantity
            End If

            dgSales.Item(Cons_Grid_Detail_NetRate, intChangeRowNumber).Value = dblChangeNetRate
            dgSales.Item(Cons_Grid_Detail_LessAmount, intChangeRowNumber).Value = dblChangeDiscountAmount
            dgSales.Item(Cons_Grid_Detail_LessPercentage, intChangeRowNumber).Value = dblChangeDiscountPercentage
            dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value = dblChangeNetAmount

            dblVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, intChangeRowNumber).Value)
            dblAdditionalVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intChangeRowNumber).Value)

            dblActualRate = Math.Round((CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value) / (100 + dblVATPercentage + dblAdditionalVATPercentage)) * 100, 2)

            dgSales.Item(Cons_Grid_Detail_VATAmount, intChangeRowNumber).Value = Math.Round(dblActualRate * dblVATPercentage * 0.01, 2)
            dgSales.Item(Cons_Grid_Detail_AddVATAmount, intChangeRowNumber).Value = Math.Round(dblActualRate * dblAdditionalVATPercentage * 0.01, 2)
            dgSales.Item(Cons_Grid_Detail_ProfitAmount, intChangeRowNumber).Value = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value) - (CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value) * dblItemCostPrice)

            If bolEditRecord Then
                If dgSales.Item(Cons_Grid_Detail_RowStatus, intChangeRowNumber).Value <> GridRowStatus.Add Then
                    dgSales.Item(Cons_Grid_Detail_RowStatus, intChangeRowNumber).Value = GridRowStatus.Edit
                End If
            End If

            dgSales.RefreshEdit()

            Call CalculateNetBillAmount()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Print Direct To Printer "
    ' Routine to provide to the report renderer, in order to
    ' save an image for each page of the report.

    Private Function CreateStream(ByVal name As String, ByVal fileNameExtension As String, ByVal encoding As Encoding, ByVal mimeType As String, ByVal willSeek As Boolean) As Stream
        Dim stream As Stream = New MemoryStream()
        m_streams.Add(stream)
        Return stream
    End Function


    ' Export the given report as an EMF (Enhanced Metafile) file.
    Private Sub Export(ByVal report As LocalReport)
        'Dim deviceInfo As String = "<DeviceInfo>" & _
        '    "<OutputFormat>EMF</OutputFormat>" & _
        '    "<PageWidth>8.5in</PageWidth>" & _
        '    "<PageHeight>11in</PageHeight>" & _
        '    "<MarginTop>0.25in</MarginTop>" & _
        '    "<MarginLeft>0.25in</MarginLeft>" & _
        '    "<MarginRight>0.25in</MarginRight>" & _
        '    "<MarginBottom>0.25in</MarginBottom>" & _
        '    "</DeviceInfo>"

        Dim deviceInfo As String = "<DeviceInfo>" & _
          "<OutputFormat>EMF</OutputFormat>" & _
          "</DeviceInfo>"

        Dim warnings As Warning()
        m_streams = New List(Of Stream)()
        report.Render("Image", deviceInfo, AddressOf CreateStream, warnings)
        For Each stream As Stream In m_streams
            stream.Position = 0
        Next
    End Sub

    ' Handler for PrintPageEvents
    Private Sub PrintPage(ByVal sender As Object, ByVal ev As PrintPageEventArgs)
        Dim pageImage As New Metafile(m_streams(m_currentPageIndex))

        ' Adjust rectangular area with printer margins.
        Dim adjustedRect As New Rectangle(ev.PageBounds.Left - CInt(ev.PageSettings.HardMarginX), _
                                          ev.PageBounds.Top - CInt(ev.PageSettings.HardMarginY), _
                                          ev.PageBounds.Width, _
                                          ev.PageBounds.Height)

        ' Draw a white background for the report
        ev.Graphics.FillRectangle(Brushes.White, adjustedRect)

        ' Draw the report content
        ev.Graphics.DrawImage(pageImage, adjustedRect)

        ' Prepare for the next page. Make sure we haven't hit the end.
        m_currentPageIndex += 1
        ev.HasMorePages = (m_currentPageIndex < m_streams.Count)
    End Sub

    Private Sub Print()
        If m_streams Is Nothing OrElse m_streams.Count = 0 Then
            Throw New Exception("Error: no stream to print.")
        End If
        Dim printDoc As New PrintDocument()
        If Not printDoc.PrinterSettings.IsValid Then
            Throw New Exception("Error: cannot find the default printer.")
        Else
            AddHandler printDoc.PrintPage, AddressOf PrintPage
            m_currentPageIndex = 0
            printDoc.Print()
        End If
    End Sub

#End Region

#Region " SMS Code "

    'Dim webStream As Stream
    'Dim webResponse As String = ""
    'Dim req As HttpWebRequest
    'Dim res As HttpWebResponse

    'req = WebRequest.Create("http://sms.klicksoft.in/WaveSMS/SMSSender.aspx?LoginID=demo&pwd=demo127&cellNo=919638888003&Message=Test Message")
    'req.Method = "POST"
    'res = req.GetResponse()

    'webStream = res.GetResponseStream()
    'Dim webStreamReader As New StreamReader(webStream)
    'While webStreamReader.Peek >= 0
    '    webResponse = webStreamReader.ReadToEnd()
    'End While

#End Region

#Region " Image Close Button Click "

    Private Sub btnImageClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImageClose.Click
        grpItemImage.BackgroundImage = Nothing
        grpItemImage.Visible = False
        grpItemImage.SendToBack()
    End Sub

#End Region

    Private Sub txtReceivedAmount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtReceivedAmount.KeyUp

        If txtReceivedAmount.Text <> "" Then

            If Math.Abs(CDbl(txtReceivedAmount.Text)) > Math.Abs(dblTestNetAmountLegal) Then
                txtCashReceivedLegal.Text = Format(dblTestNetAmountLegal, "#0.00")
            Else
                txtCashReceivedLegal.Text = Format(CDbl(txtReceivedAmount.Text), "#0.00")
            End If

            txtCashReceivedOther.Text = Format(CDbl(Val(txtReceivedAmount.Text)) - CDbl(Val(txtCashReceivedLegal.Text)), "#0.00")

            txtOutStandingAmount.Text = Format(CDbl(Val(txtNetBillAmount.Text)) - CDbl(Val(txtReceivedAmount.Text)) - CDbl(Val(txtReceivedAmountCard.Text)), "#0.00")

            If Val(txtNetBillLegal.Text) <> 0 Then
                txtOutStandingLegal.Text = Format(CDbl(Val(txtNetBillLegal.Text)) - CDbl(Val(txtCashReceivedLegal.Text)) - CDbl(Val(txtCardReceivedLegal.Text)), "#0.00")
            Else
                txtOutStandingLegal.Text = Format(0, "#0.00")
            End If

            If Val(txtNetBillOther.Text) <> 0 Then
                txtOutStandingOther.Text = Format(CDbl(Val(txtNetBillOther.Text)) - CDbl(Val(txtCashReceivedOther.Text)) - CDbl(Val(txtCardReceivedOther.Text)), "#0.00")
            Else
                txtOutStandingOther.Text = Format(0, "#0.00")
            End If
        Else
            txtCashReceivedLegal.Text = Format(0, "#0.00")
            txtCashReceivedOther.Text = Format(0, "#0.00")
        End If
    End Sub

    Private Sub txtReceivedAmountCard_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtReceivedAmountCard.KeyUp

        If Math.Abs(Val(txtReceivedAmountCard.Text)) > Math.Abs(CDbl(txtNetBillLegal.Text)) - Math.Abs(CDbl(txtCashReceivedLegal.Text)) Then
            txtCardReceivedLegal.Text = Format(CDbl(txtNetBillLegal.Text) - CDbl(txtCashReceivedLegal.Text), "#0.00")
        Else
            txtCardReceivedLegal.Text = Format(Val(txtReceivedAmountCard.Text), "#0.00")
        End If

        txtCardReceivedOther.Text = Format(CDbl(Val(txtReceivedAmountCard.Text)) - CDbl(Val(txtCardReceivedLegal.Text)), "#0.00")

        txtOutStandingAmount.Text = Format(CDbl(Val(txtNetBillAmount.Text)) - CDbl(Val(txtReceivedAmount.Text)) - CDbl(Val(txtReceivedAmountCard.Text)), "#0.00")

        If Val(txtNetBillLegal.Text) <> 0 Then
            txtOutStandingLegal.Text = Format(CDbl(Val(txtNetBillLegal.Text)) - CDbl(Val(txtCashReceivedLegal.Text)) - CDbl(Val(txtCardReceivedLegal.Text)), "#0.00")
        Else
            txtOutStandingLegal.Text = Format(0, "#0.00")
        End If

        If Val(txtNetBillOther.Text) <> 0 Then
            txtOutStandingOther.Text = Format(CDbl(Val(txtNetBillOther.Text)) - CDbl(Val(txtCashReceivedOther.Text)) - CDbl(Val(txtCardReceivedOther.Text)), "#0.00")
        Else
            txtOutStandingOther.Text = Format(0, "#0.00")
        End If

        If Val(txtOutStandingAmount.Text) > 0 Then
            cmbSalesType.SelectedIndex = CONST_SALESTYPE_CREDIT
        Else
            cmbSalesType.SelectedIndex = CONST_SALESTYPE_CASH
        End If

    End Sub

    Private Sub txtReceivedAmountCard_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReceivedAmountCard.LostFocus
        txtReceivedAmountCard.Text = Format(CDbl(Val(txtReceivedAmountCard.Text)), "#0.00")
    End Sub

    Private Sub txtReceivedAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReceivedAmount.LostFocus
        txtReceivedAmount.Text = Format(CDbl(Val(txtReceivedAmount.Text)), "#0.00")
    End Sub

    Private Sub chkReturnItem_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkReturnItem.CheckedChanged
        txtBarCode.Text = ""
        txtBarCode.Tag = 0
        txtBarCode.Focus()
    End Sub

#Region " DOS PRINT "

#Region " REPORT Printing "

    Public Const FONT_STRING As String = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fswiss\fcharset0 Courier New;}} \viewkind4\uc1\pard\f0\fs20 "
    Public Const BOLD_ON As String = "\b "
    Public Const BOLD_OFF As String = "\b0 "
    Public Const BIG_ON As String = "\fs40 "
    Public Const BIG_OFF As String = "\fs20 "
    Public Const SMALL_ON As String = "\fs12 "
    Public Const SMALL_OFF As String = "\fs20 "
    Public Const UNDERLINE_ON As String = "\ul "
    Public Const UNDERLINE_OFF As String = "\ulnone "

    Public Const ALIGN_CENTER As String = "\qc "
    Public Const ALIGN_LEFT As String = "\ql "
    Public Const ALIGN_RIGHT As String = "\qr "
    Public Const LINE_SKIP As String = "\par"


    'Dos Print
    Public DOS_BOLD_ON As String
    Public DOS_BOLD_OFF As String
    Public DOS_BIG_ON As String
    Public DOS_BIG_OFF As String
    Public DOS_UNDERLINE_ON As String
    Public DOS_UNDERLINE_OFF As String
    Public DOS_COMPRESS_ON As String
    Public DOS_COMPRESS_OFF As String
    Public DOS_PAGE_LENGTH As String = Chr(27) + "C" + Chr(43)

    Public formname As String
    Public FilePath As String
    Public FileName As String
    Public FileExt As String
    Public LineLen As Integer

    Dim strFName As String

#End Region

#Region " REport Constant "
    Private intFreeFile As Integer
    Private MyStreamWriter As System.IO.StreamWriter
    Private intMaxLine As Integer
    Private plngLineLen As Long
    '    Private HeaderFixField As ReportField

    Private lngLnCnt As Long

    Public varFileName As Object
    Public varFilePath As Object
    Public varFileExt As Object

    Private lngHeader As Long

    Public lngPageNo As Long
    Public lngReportID As Long
    Public colValueArr As New Collection()

    Public strCompanyName As String
    Public StrLevel5Name As String
    Public strReportTitle As String

#End Region


#Region " Print Bill "

    Private Sub PrintDOSBill()
        If ObjInfoCtl.ReportPath = "Reports\Aashana\" Then
            Call ReportBillPrintDos()
        ElseIf ObjInfoCtl.ReportPath = "Reports\FortuneSports\" Then
            Call ReportBillFortuneSports()
        Else
            Call ReportBillPrintDos()
        End If

        Call PrintFileD()

    End Sub

    Public Sub PrintFileD()

        DOS_BOLD_ON = Chr(27) + Chr(69)
        DOS_BOLD_OFF = Chr(27) + Chr(70)
        DOS_BIG_ON = Chr(14)
        DOS_BIG_OFF = Chr(20)
        DOS_UNDERLINE_ON = Chr(27) + "-1"
        DOS_UNDERLINE_OFF = Chr(27) + "-0"
        DOS_COMPRESS_ON = Chr(15)
        DOS_COMPRESS_OFF = Chr(18)

        Dim strDFName As String

        strDFName = "C:\" + "DOS" + strFName.Substring(0, Len(strFName) - 4) + ".Prn"
        Call MakeDosFile(varFileName, strDFName)

        Shell("cmd.exe /c" & "type " & strDFName & "> PRN")

    End Sub

#Region " Make Dos File "

    Private Sub MakeDosFile(ByVal SourceFile As String, ByVal TargetFile As String)

        Dim SourceTxtStream As System.IO.StreamReader
        Dim TargetTxtStream As System.IO.StreamWriter
        Dim strString As String

        Dim bolPageLength As Boolean
        Dim bolReportcomp As Boolean
        Dim intcount As Integer
        Try

            bolReportcomp = False

            'Source File Object
            SourceTxtStream = OpenFileToRead(SourceFile)

            'Target File Object
            TargetTxtStream = CreateFileToWrite(TargetFile)

            'First line have RTF setting - Skip
            strString = SourceTxtStream.ReadLine()

            'First Line
            strString = SourceTxtStream.ReadLine()

            Do While Not strString Is Nothing
                intcount += 1
                strString = Replace(strString, SMALL_ON, DOS_COMPRESS_ON)
                strString = Replace(strString, SMALL_OFF, DOS_COMPRESS_OFF)
                strString = Replace(strString, BOLD_ON, DOS_BOLD_ON)
                strString = Replace(strString, BOLD_OFF, DOS_BOLD_OFF)

                strString = Replace(strString, BIG_ON, DOS_BIG_ON)
                strString = Replace(strString, BIG_OFF, DOS_BIG_OFF)

                strString = Replace(strString, UNDERLINE_ON, DOS_UNDERLINE_ON)
                strString = Replace(strString, UNDERLINE_OFF, DOS_UNDERLINE_OFF)
                strString = Replace(strString, "}" + LINE_SKIP, "")
                strString = Replace(strString, LINE_SKIP, "")


                If InStr(0 + 1, strString, ALIGN_CENTER) <> 0 Then
                    strString = Replace(strString, ALIGN_CENTER, "")
                    strString = PadC(strString, LineLen, " ")
                End If

                If InStr(0 + 1, strString, ALIGN_LEFT) <> 0 Then
                    strString = Replace(strString, ALIGN_LEFT, "")
                End If

                If InStr(0 + 1, strString, ALIGN_RIGHT) <> 0 Then
                    strString = Replace(strString, ALIGN_RIGHT, "")
                End If

                'Set Comp on if Req.
                If bolReportcomp Then
                    strString = DOS_COMPRESS_ON & strString
                    bolReportcomp = False
                End If

                'Set Page Length on Top of the file
                If Not bolPageLength Then
                    strString = DOS_PAGE_LENGTH & strString
                    bolPageLength = True

                End If

                TargetTxtStream.WriteLine(strString)
                strString = SourceTxtStream.ReadLine()
            Loop

            Call TargetTxtStream.Close()
        Catch objEx As Exception
            MsgBox(objEx.Message)
        End Try


    End Sub

#End Region

#Region " Open File To Read "

    Public Function OpenFileToRead(ByVal strPathFileName As String) As StreamReader

        Dim RetStreamReader As StreamReader

        Try
            ' Create a StreamReader using a Shared (static) File class.
            RetStreamReader = File.OpenText(strPathFileName)
            Return RetStreamReader

        Catch ObjEx As Exception
            MsgBox(ObjEx.ToString, MsgBoxStyle.Critical, "File Open To Read")


        End Try

    End Function

#End Region


#End Region


#Region " Init Report and Create File To Write "

    Private Sub InitReport()

        Try

            intMaxLine = 40

            varFilePath = "C:\"
            varFileExt = "Rep"
            strFName = CStr(Format(DateTime.Now, "ddMMyyyyHHmmss")) + "." + varFileExt


            varFileName = varFilePath + strFName
            MyStreamWriter = CreateFileToWrite(varFileName)
            Call MyStreamWriter.WriteLine(FONT_STRING)
EXIT_POINT:


        Catch objEx As Exception
            Call MsgBox(objEx.Message)
        End Try

    End Sub

    Public Function CreateFileToWrite(ByVal strPathFileName As String) As StreamWriter

        Dim RetStreamWriter As StreamWriter

        Try

            RetStreamWriter = File.CreateText(strPathFileName)
            CreateFileToWrite = RetStreamWriter

        Catch ObjEx As Exception
            Throw ObjEx
        End Try

    End Function

#End Region
    Private Sub ReportBillFortuneSports()
        Dim lngLength As Long

        Dim strHead As String

        Dim strOut As System.Text.StringBuilder
        Dim strReportSubTitle1 As String
        Dim strReportSubTitle2 As String

        Dim intLoop As Integer

        Dim intX As Integer

        Dim intTotalItemLine As Integer = 12
        Dim intTotalQuantity As Integer

        Dim OGetData As New Business.GetRecordSet
        Dim strNumberToWord As String

        Try

            Call InitReport()

            lngPageNo = 1

            strHead = "                                                                               "
            '          12345678901234567890123456789012345678901234567890123456789012345678901234567890

            strReportSubTitle1 = ""
            strReportSubTitle2 = ""


            lngLength = (Len(strHead) / 2) - (Len(strReportTitle) / 2)
            plngLineLen = 60

            strOut = New System.Text.StringBuilder()


            For intX = 0 To 6
                strOut.Append("\par " + vbCrLf)
                lngLnCnt += 1
            Next intX


            ''lngLnCnt  = 6

            If dtbReportData.Rows.Count > 0 Then

                '12345678901234567890123456789012345678901234567890123456789012345678901234567890

                '12345*1234567890123456789012345678901234567890*123456789*1234567890*123456789012
                'No.   Description                              Quantity        Rate   Net Amount

                strOut.Append(BOLD_ON + PadC(dtbReportData.Rows(0)("CompanyName"), Len(strHead)) + BOLD_OFF + "\par " + vbCrLf)
                lngLnCnt += 1

                strOut.Append(BOLD_ON + PadC(dtbReportData.Rows(0)("CompanyAddress1") & " " & dtbReportData.Rows(0)("CompanyAddress2"), Len(strHead)) + BOLD_OFF + "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(BOLD_ON + PadC(dtbReportData.Rows(0)("CompanyCity"), Len(strHead)) + BOLD_OFF + "\par " + vbCrLf)
                lngLnCnt += 1


                strHead = "No.   Description                              Quantity        Rate   Net Amount"

                strOut.Append(BOLD_ON + PadR(dtbReportData.Rows(0)("CustomerName"), 39) & PadL("Bill No : " & dtbReportData.Rows(0)("DocumentNo"), 40) + BOLD_OFF & "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(BOLD_ON + PadR(dtbReportData.Rows(0)("CustomerMobileNo"), 39) & PadL("Date : " & Format(dtbReportData.Rows(0)("DocumentDate"), "dd-MM-yyyy"), 40) + BOLD_OFF & "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(PadR("", Len(strHead), "-") + "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(BOLD_ON + strHead + BOLD_OFF & "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(PadR("", Len(strHead), "-") + "\par " + vbCrLf)
                lngLnCnt += 1

                'lngLnCnt  = 11

                For intLoop = 0 To dtbReportData.Rows.Count - 1

                    intTotalItemLine -= 1

                    strOut.Append(PadR(intLoop + 1, 5) & " ")
                    strOut.Append(PadR(dtbReportData.Rows(intLoop)("ItemName"), 10) & " ")
                    '12345*1234567890123456789012345678901234567890*123456789*1234567890*123456789012
                    'No.   Description                              Quantity        Rate   Net Amount
                    If dtbReportData.Rows(intLoop)("IsReturnItem") = 0 Then
                        strOut.Append(PadC(dtbReportData.Rows(intLoop)("Quantity"), 9) & " ")
                    Else
                        strOut.Append(PadC(dtbReportData.Rows(intLoop)("Quantity") * -1, 9) & " ")
                    End If
                    strOut.Append(PadL(Format(dtbReportData.Rows(intLoop)("NetRate"), "#0.00"), 10))

                    strOut.Append(PadL(Format(dtbReportData.Rows(intLoop)("Amount"), "#0.00"), 12))

                    strOut.Append("\par " + vbCrLf)

                    lngLnCnt = lngLnCnt + 1
                    intTotalQuantity += dtbReportData.Rows(intLoop)("Quantity")
                Next

                For intX = 1 To intTotalItemLine
                    strOut.Append("\par " + vbCrLf)
                    lngLnCnt += 1
                Next


                strOut.Append(PadR("", Len(strHead), "-") + "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(BOLD_ON + PadR(IIf(Format(dtbReportData.Rows(0)("DeliveryDateTime"), "yyyy-MM-dd") <> "1900-01-01", "Del. Date : " & Format(dtbReportData.Rows(0)("DeliveryDateTime"), "dd-MM-yyyy hh:mm"), ""), 28) & PadL(intTotalQuantity, 4) & PadL(Format(CDbl(dtbReportData.Rows(0)("NetAmount")), "#0.00"), 44) & BOLD_OFF & "\par " + vbCrLf)
                lngLnCnt += 1
                strNumberToWord = OGetData.AmtInWord(dtbReportData.Rows(0)("NetAmount"))
                strOut.Append(PadR(strNumberToWord, 75) & "\par " + vbCrLf)
                lngLnCnt += 1

                strOut.Append(PadR("", Len(strHead), "-") + "\par " + vbCrLf)
                lngLnCnt += 1

                strOut.Append(PadR("VAT No:24073605120" & dtbReportData.Rows(0)("SalesManName"), 30) & PadL(dtbReportData.Rows(0)("CompanyName"), 45) & "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append("\par " + vbCrLf)


            End If

            Call MyStreamWriter.WriteLine(strOut.ToString)
            Call MyStreamWriter.WriteLine(Chr(12) + "" + vbCrLf)
            Call MyStreamWriter.WriteLine("}" + "\par")
            Call MyStreamWriter.Close()

        Catch objEx As Exception
            Call MsgBox(objEx.Message)
        End Try
    End Sub
    Private Sub ReportBillPrintDos()

        Dim lngLength As Long

        Dim strHead As String

        Dim strOut As System.Text.StringBuilder
        Dim strReportSubTitle1 As String
        Dim strReportSubTitle2 As String

        Dim intLoop As Integer

        Dim intX As Integer

        Dim intTotalItemLine As Integer = 12
        Dim intTotalQuantity As Integer

        Dim OGetData As New Business.GetRecordSet
        Dim strNumberToWord As String

        Try

            Call InitReport()

            lngPageNo = 1

            strHead = "                                                                               "
            '          12345678901234567890123456789012345678901234567890123456789012345678901234567890

            strReportSubTitle1 = ""
            strReportSubTitle2 = ""


            lngLength = (Len(strHead) / 2) - (Len(strReportTitle) / 2)
            plngLineLen = 60

            strOut = New System.Text.StringBuilder()


            For intX = 0 To 6
                strOut.Append("\par " + vbCrLf)
                lngLnCnt += 1
            Next intX


            ''lngLnCnt  = 6

            If dtbReportData.Rows.Count > 0 Then

                '12345678901234567890123456789012345678901234567890123456789012345678901234567890

                '123456789012345678901234567890 12345 123456 1234567 12345678 12345678 1234567890
                'Description                      Pcs   Rate  Dis(%) Discount NetRate  Net Amount

                strHead = "Description                   Pcs     Rate                  NetRate  Net Amount"

                strOut.Append(BOLD_ON + PadR(dtbReportData.Rows(0)("CustomerName"), 39) & PadL("Bill No : " & dtbReportData.Rows(0)("DocumentNo"), 40) + BOLD_OFF & "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(BOLD_ON + PadR(dtbReportData.Rows(0)("CustomerMobileNo"), 39) & PadL("Date : " & Format(dtbReportData.Rows(0)("DocumentDate"), "dd-MM-yyyy"), 40) + BOLD_OFF & "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(PadR("", Len(strHead), "-") + "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(BOLD_ON + strHead + BOLD_OFF & "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(PadR("", Len(strHead), "-") + "\par " + vbCrLf)
                lngLnCnt += 1

                'lngLnCnt  = 11

                For intLoop = 0 To dtbReportData.Rows.Count - 1

                    intTotalItemLine -= 1

                    strOut.Append(PadR(dtbReportData.Rows(intLoop)("ItemName") & "-" & dtbReportData.Rows(intLoop)("BarCode") & IIf(dtbReportData.Rows(intLoop)("ItemNotes") <> "", "-" & dtbReportData.Rows(intLoop)("ItemNotes"), ""), 29) & " ")
                    If dtbReportData.Rows(intLoop)("IsReturnItem") = 0 Then
                        strOut.Append(PadC(dtbReportData.Rows(intLoop)("Quantity"), 5) & " ")
                    Else
                        strOut.Append(PadC(dtbReportData.Rows(intLoop)("Quantity") * -1, 5) & " ")
                    End If

                    strOut.Append(PadL(Format(dtbReportData.Rows(intLoop)("Rate"), "#0.00"), 7) & " ")
                    strOut.Append(PadL(IIf(dtbReportData.Rows(intLoop)("LessPercentage") = 0, "", dtbReportData.Rows(intLoop)("LessPercentage")), 6) & " ")
                    strOut.Append(PadL(IIf(dtbReportData.Rows(intLoop)("LessAmount") = 0, "", dtbReportData.Rows(intLoop)("LessAmount")), 8) & " ")
                    strOut.Append(PadL(Format(dtbReportData.Rows(intLoop)("NetRate"), "#0.00"), 8) & " ")
                    If dtbReportData.Rows(intLoop)("IsReturnItem") = 0 Then
                        strOut.Append(PadL(Format(dtbReportData.Rows(intLoop)("Amount"), "#0.00"), 10))
                    Else
                        strOut.Append(PadL(Format(dtbReportData.Rows(intLoop)("Amount") * -1, "#0.00"), 10))
                    End If


                    strOut.Append("\par " + vbCrLf)

                    lngLnCnt = lngLnCnt + 1
                    intTotalQuantity += dtbReportData.Rows(intLoop)("Quantity")
                Next

                For intX = 1 To intTotalItemLine
                    strOut.Append("\par " + vbCrLf)
                    lngLnCnt += 1
                Next
                'lngLnCnt  = 11+12 = 23

                strOut.Append(PadR("", Len(strHead), "-") + "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append(BOLD_ON + PadR(IIf(Format(dtbReportData.Rows(0)("DeliveryDateTime"), "yyyy-MM-dd") <> "1900-01-01", "Del. Date : " & Format(dtbReportData.Rows(0)("DeliveryDateTime"), "dd-MM-yyyy hh:mm"), ""), 28) & PadL(intTotalQuantity, 4) & PadL(Format(CDbl(dtbReportData.Rows(0)("NetAmount")), "#0.00"), 44) & BOLD_OFF & "\par " + vbCrLf)
                lngLnCnt += 1
                strNumberToWord = OGetData.AmtInWord(dtbReportData.Rows(0)("NetAmount"))
                strOut.Append(PadR(strNumberToWord, 75) & "\par " + vbCrLf)
                lngLnCnt += 1

                strOut.Append(PadR("", Len(strHead), "-") + "\par " + vbCrLf)
                lngLnCnt += 1

                strOut.Append(PadR("VAT No:24073605120" & dtbReportData.Rows(0)("SalesManName"), 30) & PadL(dtbReportData.Rows(0)("CompanyName"), 45) & "\par " + vbCrLf)
                lngLnCnt += 1
                strOut.Append("\par " + vbCrLf)


            End If

            Call MyStreamWriter.WriteLine(strOut.ToString)
            Call MyStreamWriter.WriteLine(Chr(12) + "" + vbCrLf)
            Call MyStreamWriter.WriteLine("}" + "\par")
            Call MyStreamWriter.Close()

        Catch objEx As Exception
            Call MsgBox(objEx.Message)
        End Try
    End Sub

#Region " Report Functions "

    Public Function CloseReport() As Boolean
        Dim retVal As Boolean = True

        Try

            Call MyStreamWriter.WriteLine("}" + "\par")
            Call MyStreamWriter.Close()
EXIT_POINT:
            CloseReport = retVal

        Catch ObjEx As Exception
            retVal = False
            Return retVal
            GoTo EXIT_POINT
        End Try

    End Function

    Public Function DoEject(ByRef PassStreamWriter As System.IO.StreamWriter)

        Call PassStreamWriter.WriteLine(Chr(12) + "\par")

    End Function

    Public Function PadR(ByVal passString As String, ByVal PassLen As Integer, Optional ByVal passPadChar As Object = "") As String

        Dim strPadString As String
        Dim RetVal As String
        Try
            If passPadChar = "" Then
                passPadChar = " "
            Else
                passPadChar = CStr(passPadChar)
            End If

            If Len(passString) > PassLen Then
                RetVal = Mid(passString, 1, PassLen)
            Else

                strPadString = Space(PassLen - Len(passString))
                strPadString = Replace(strPadString, Space(1), passPadChar)
                RetVal = passString + strPadString
            End If


            PadR = RetVal
        Catch objEx As Exception
            Throw objEx
        End Try

    End Function

    Public Function PadL(ByVal passString As String, ByVal PassLen As Integer, Optional ByVal passPadChar As Object = "") As String

        Dim strPadString As String
        Dim RetVal As String
        Try
            If passPadChar = "" Then
                passPadChar = " "
            Else
                passPadChar = CStr(passPadChar)
            End If

            If Len(passString) > PassLen Then
                RetVal = Mid(passString, 1, PassLen)
            Else
                strPadString = Space(PassLen - Len(passString))
                strPadString = Replace(strPadString, Space(1), passPadChar)
                RetVal = strPadString + passString
            End If

            PadL = RetVal
        Catch objEx As Exception
            Throw objEx
        End Try

    End Function

    Public Function PadC(ByVal passString As String, ByVal PassLen As Integer, Optional ByVal passPadChar As Object = "") As String

        Dim strPadString As String
        Dim RetVal As String
        Dim intPadLen As Integer
        Try
            If passPadChar = "" Then
                passPadChar = " "
            Else
                passPadChar = CStr(passPadChar)
            End If

            If Len(passString) > PassLen Then
                RetVal = Mid(passString, 1, PassLen)
            Else
                strPadString = Space(PassLen - Len(passString))
                strPadString = Replace(strPadString, Space(1), passPadChar)
                intPadLen = (PassLen - Len(passString))
                RetVal = Mid(strPadString, 1, Int(intPadLen / 2)) + passString + Mid(strPadString, 1, Int(intPadLen / 2))
            End If

            PadC = RetVal
        Catch objEx As Exception
            Throw objEx
        End Try

    End Function

#End Region

#End Region

#Region " Customer Add Button "

    Private Sub btnCustomerAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCustomerAdd.Click

        Dim objDBError As New Business.DBError

        If OCustomerEnt Is Nothing Then
            OCustomerEnt = New Entities.Customer
        End If

        If OCustomerData Is Nothing Then
            OCustomerData = New Business.Customer
        End If

        Try

            If txtNewCustomerName.Text <> "" Or txtNewCustomerMobileNo.Text <> "" Then

                With OCustomerEnt
                    .Address1 = Trim(txtCustomerAddress1.Text)
                    .Address2 = Trim(txtCustomerAddress2.Text)
                    .AnniversaryDate = "1900-01-01"
                    .BirthDate = "1900-01-01"
                    .CityCode = txtNewCustomerCity.Tag
                    .CSTNo = ""
                    .CustomerGroupCode = txtNewCustomerGroup.Tag
                    .EmailID = ""
                    .GSTNo = ""
                    .InterestRate = 0
                    .MobileNo = txtNewCustomerMobileNo.Text
                    .Name = StrConv(txtNewCustomerName.Text, VbStrConv.ProperCase)
                    .PhoneNo = ""
                    .PinCode = ""
                    .RefCustomerCode = 0
                    .WebSite = ""
                    .PANNo = ""
                    .CreditDays = 0
                    .CreditLimit = 0
                    .ReceiptMode = CONST_RECEIPT_PAYMENT_MODE_ON_ACCOUNT
                    .CustomerID = CInt(OCustomerData.SelectMaxCustomerID(ObjInfoCtl.CompanyCode))
                    .ContactPerson = .Name
                    .CompanyCode = cmbCompany.SelectedValue
                    .AgentCode = 0
                End With

                objDBError = OCustomerData.InsertRecord(OCustomerEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objDBError.ErrorDesc)
                    Exit Sub
                Else

                    pnlCustomerHelp.Visible = False
                    pnlCustomerHelp.SendToBack()

                    grpAddCustomer.Visible = False
                    grpAddCustomer.SendToBack()

                    txtCustomer.Tag = objDBError.ReturnCode
                    txtCustomer.Text = StrConv(txtNewCustomerName.Text, VbStrConv.ProperCase)
                    txtCustomerMobileNo.Text = txtNewCustomerMobileNo.Text
                    txtCustomerPrintName.Text = StrConv(txtNewCustomerName.Text, VbStrConv.ProperCase)

                    'ObjInfoCtl.dtbCustomerHelp = OCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
                    dtbAccount = OAccountData.SelectAllARAPAccounts(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                End If

            Else
                Call MsgBox("Please Enter Customer Name/MobileNo...!", MsgBoxStyle.Information, Me.Text)
                txtNewCustomerName.Focus()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Textbox Keyup Event "

    Private Sub txtCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomer.KeyUp
        If e.KeyCode <> Keys.Tab Then

            If txtCustomer.Text <> "" Then

                pnlCustomerHelp.Visible = True
                pnlCustomerHelp.BringToFront()
                bolCustomerCityHelp = False
                bolCustomerGroupHelp = False
                bolCustomerHelp = True
                bolTagItemHelp = False
                bolTagItemHelpBySearch = False
                bolSalesManHelp = False
                bolItemSalesManHelp = False
                bolSalesHistory = False
                bolReturnItemHelp = False
                bolWithoutStockItem = False
                bolFromCouponCodeHelp = False
                bolToCouponCodeHelp = False

                dgCustomerHelp.dtTable = dtbAccount
                dgCustomerHelp.HelpField = "AccountName"
                dgCustomerHelp.LoadDataTableData = True
                dgCustomerHelp.txtSearch.Text = txtCustomer.Text

                dgCustomerHelp.SearchGridNew.Columns(CONST_SEARCH_CUSTOMERGRID_CODE).Visible = False

                dgCustomerHelp.txtSearch.Focus()
                lblCustomerHelp.Text = "Customer Help - Press F7 For New Customer Entry....!"
                lblInstruction.Text = "Press F7 To Add New Master Record"
            Else
                txtCustomer.Tag = 0
            End If
        End If
    End Sub

    Private Sub txtCustomerMobileNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomerMobileNo.KeyUp
        If e.KeyCode <> Keys.Tab Then

            If txtCustomerMobileNo.Text <> "" Then

                pnlCustomerHelp.Visible = True
                pnlCustomerHelp.BringToFront()
                bolCustomerCityHelp = False
                bolCustomerGroupHelp = False
                bolCustomerHelp = True
                bolTagItemHelp = False
                bolTagItemHelpBySearch = False
                bolSalesManHelp = False
                bolItemSalesManHelp = False
                bolSalesHistory = False
                bolReturnItemHelp = False
                bolWithoutStockItem = False
                bolFromCouponCodeHelp = False
                bolToCouponCodeHelp = False

                dgCustomerHelp.dtTable = dtbAccount
                dgCustomerHelp.HelpField = "MobileNo"
                dgCustomerHelp.LoadDataTableData = True
                dgCustomerHelp.txtSearch.Text = txtCustomerMobileNo.Text

                dgCustomerHelp.SearchGridNew.Columns(CONST_SEARCH_CUSTOMERGRID_CODE).Visible = False

                dgCustomerHelp.txtSearch.Focus()
                lblCustomerHelp.Text = "Customer Help - Press F7 For New Customer Entry....!"
                lblInstruction.Text = "Press F7 To Add New Master Record"
            Else
                txtCustomer.Tag = 0
            End If
        End If
    End Sub

    Private Sub txtNewCustomerCity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNewCustomerCity.KeyUp
        If e.KeyCode <> Keys.Tab Then

            If txtNewCustomerCity.Text <> "" Then

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCustomerCityHelp = True
                bolCustomerGroupHelp = False
                bolCustomerHelp = False
                bolTagItemHelp = False
                bolTagItemHelpBySearch = False
                bolItemHelpBySearch = False
                bolSalesManHelp = False
                bolItemSalesManHelp = False
                bolSalesHistory = False
                bolReturnItemHelp = False
                bolWithoutStockItem = False
                bolFromCouponCodeHelp = False
                bolToCouponCodeHelp = False

                SearchGrid.dtTable = ObjInfoCtl.dtbCityHelp
                SearchGrid.HelpField = "CityName"
                SearchGrid.LoadDataTableData = True
                SearchGrid.txtSearch.Text = txtNewCustomerCity.Text

                SearchGrid.SearchGridNew.Columns(0).Visible = False

                SearchGrid.txtSearch.Focus()
                lblCustomerHelp.Text = "Customer City Help"
                lblInstruction.Text = "Press F7 To Add New Master Record"
            Else
                txtNewCustomerCity.Tag = 0
            End If
        End If
    End Sub

    Private Sub txtNewCustomerGroup_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNewCustomerGroup.KeyUp
        If e.KeyCode <> Keys.Tab Then

            If txtNewCustomerGroup.Text <> "" Then

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()
                bolCustomerCityHelp = False
                bolCustomerGroupHelp = True
                bolCustomerHelp = False
                bolTagItemHelp = False
                bolTagItemHelpBySearch = False
                bolItemHelpBySearch = False
                bolSalesManHelp = False
                bolItemSalesManHelp = False
                bolSalesHistory = False
                bolReturnItemHelp = False
                bolWithoutStockItem = False
                bolFromCouponCodeHelp = False
                bolToCouponCodeHelp = False

                SearchGrid.dtTable = dtbCustomerGroup
                SearchGrid.HelpField = "CustomerGroupName"
                SearchGrid.LoadDataTableData = True
                SearchGrid.txtSearch.Text = txtNewCustomerGroup.Text

                SearchGrid.SearchGridNew.Columns(0).Visible = False

                SearchGrid.txtSearch.Focus()
                lblCustomerHelp.Text = "Customer Group Help"
                lblInstruction.Text = "Press F7 To Add New Master Record"
            Else
                txtNewCustomerGroup.Tag = 0
            End If
        End If
    End Sub


    Private Sub txtSalesMan_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSalesMan.KeyUp

        If e.KeyCode <> Keys.Tab Then

            If txtSalesMan.Text <> "" Then

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()
                bolCustomerCityHelp = False
                bolCustomerGroupHelp = False
                bolCustomerHelp = False
                bolTagItemHelp = False
                bolTagItemHelpBySearch = False
                bolItemHelpBySearch = False
                bolSalesManHelp = True
                bolItemSalesManHelp = False
                bolSalesHistory = False
                bolReturnItemHelp = False
                bolWithoutStockItem = False
                bolFromCouponCodeHelp = False
                bolToCouponCodeHelp = False

                SearchGrid.dtTable = dtbSalesMan
                SearchGrid.HelpField = "SalesManName"
                SearchGrid.LoadDataTableData = True
                SearchGrid.txtSearch.Text = txtSalesMan.Text

                SearchGrid.SearchGridNew.Columns(0).Visible = False

                SearchGrid.txtSearch.Focus()
                lblCustomerHelp.Text = "Sales Man Help"
                lblInstruction.Text = "Press F7 To Add New Master Record"
            Else
                txtSalesMan.Tag = 0
            End If
        End If
    End Sub

    Private Sub txtFromCouponCode_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFromCouponCode.KeyUp

        If e.KeyCode <> Keys.Tab Then
            If txtFromCouponCode.Text <> "" Then


                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCustomerCityHelp = False
                bolCustomerGroupHelp = False
                bolCustomerHelp = False
                bolTagItemHelp = False
                bolTagItemHelpBySearch = False
                bolItemHelpBySearch = False
                bolSalesManHelp = False
                bolItemSalesManHelp = False
                bolSalesHistory = False
                bolReturnItemHelp = False
                bolWithoutStockItem = False
                bolFromCouponCodeHelp = True
                bolToCouponCodeHelp = False


                lblInstruction.Text = "Press F7 To Add New Master"

                SearchGrid.dtTable = dtbCouponData
                SearchGrid.HelpField = "CouponCode"
                SearchGrid.LoadDataTableData = True
                SearchGrid.SearchGridNew.Columns(0).Visible = False
                SearchGrid.SearchGridNew.Columns(1).Visible = False
                SearchGrid.SearchGridNew.Columns(2).Visible = False
                SearchGrid.strColumnType = "system.integer"
                SearchGrid.txtSearch.Text = txtFromCouponCode.Text


                SearchGrid.txtSearch.Focus()
                lblHelpName.Text = "Coupon Help"
            Else
                txtFromCouponCode.Tag = 0

            End If

        End If
    End Sub

    Private Sub txtToCouponCode_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtToCouponCode.KeyUp

        If e.KeyCode <> Keys.Tab Then
            If txtToCouponCode.Text <> "" Then


                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCustomerCityHelp = False
                bolCustomerGroupHelp = False
                bolCustomerHelp = False
                bolTagItemHelp = False
                bolTagItemHelpBySearch = False
                bolSalesManHelp = False
                bolItemSalesManHelp = False
                bolSalesHistory = False
                bolReturnItemHelp = False
                bolWithoutStockItem = False
                bolFromCouponCodeHelp = False
                bolToCouponCodeHelp = True


                lblInstruction.Text = "Press F7 To Add New Master"

                SearchGrid.dtTable = dtbCouponData
                SearchGrid.HelpField = "CouponCode"
                SearchGrid.LoadDataTableData = True
                SearchGrid.SearchGridNew.Columns(0).Visible = False
                SearchGrid.SearchGridNew.Columns(1).Visible = False
                SearchGrid.SearchGridNew.Columns(2).Visible = False
                SearchGrid.strColumnType = "system.integer"
                SearchGrid.txtSearch.Text = txtToCouponCode.Text


                SearchGrid.txtSearch.Focus()
                lblHelpName.Text = "Coupon Help"
            Else
                txtToCouponCode.Tag = 0

            End If

        End If
    End Sub



#End Region

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Public Sub New(ByVal drillDownCode As Integer, ByVal intPassEntryType As Byte)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        _drillDownCode = drillDownCode
        btyEntryType = intPassEntryType
        ' Add any initialization after the InitializeComponent() call.
    End Sub


    Private Sub btnCustomerHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomerHelpClose.Click
        pnlCustomerHelp.Visible = False
        pnlCustomerHelp.SendToBack()
        txtCustomer.Tag = 0
        txtCustomer.Text = ""
        txtCustomerMobileNo.Text = ""
        txtCustomer.Focus()
    End Sub

    Private Sub btnHideCustomeradd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHideCustomeradd.Click
        grpAddCustomer.Visible = False
        grpAddCustomer.SendToBack()
        txtCustomer.Focus()
    End Sub

#Region " Bill No Validate "

    Private Sub txtDocumentNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentNo.LostFocus

        txtDocumentNo.Text = Format(CInt(txtDocumentNo.Text), strDocumentNoFormat)

        Dim objCheckNameDBError As New Business.DBError

        Try

            If txtDocumentNo.Text.ToString <> "" Then
                objCheckNameDBError = oHeaderData.CheckDocumentNoExist(intSelectedCode, _
                                                                       CInt(txtDocumentNo.Text), _
                                                                       intVoucherType, _
                                                                       ObjInfoCtl.YearCode, _
                                                                       cmbCompany.SelectedValue)

                If objCheckNameDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objCheckNameDBError.ErrorDesc)
                    Exit Sub
                End If

                strDocumentNo = txtDocumentNo.Text
                bolDocumentNoChange = True
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region "Final Receipt Events "

    Private Sub txtFinalReceiptCashReceipt_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFinalReceiptCashReceipt.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub


    Private Sub txtFinalReceiptCashReceipt_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalReceiptCashReceipt.TextChanged
        txtFinalReceiptExchangeAmount.Text = Format(Val(txtFinalReceiptCashReceipt.Text) - Val(txtFinalReceiptBillAmount.Text), "#0.00")
    End Sub

    Private Sub btnDone_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDone.Click

        Try

            pnlFinalReceipt.Visible = False

            If MsgBox("Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                PrintSalesBillFirstTime()
            End If


            If ObjInfoCtl.SMSEnabled = CONST_YES Then
                Call SendSalesOwnerSMS()
            End If

            If ObjInfoCtl.SMSEnabled = CONST_YES And txtCustomerMobileNo.Text <> "" Then
                If MsgBox("Do You Want To Send SMS ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    Call SendSalesSMS()
                End If
            End If

            If TabControlMain.SelectedTab.TabIndex = 0 Then

                Call ResetHeaderControl()
                Call ResetDetailControl()

                txtBarCode.Focus()
                SetToolBarButton(frmMode.Add)

            End If

            bolAddRecord = True
            bolEditRecord = False

            'btnSave.Enabled = True

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region


End Class
