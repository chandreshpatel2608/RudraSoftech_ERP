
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

Public Class frmIceCream

    Inherits frmParent

    Dim _drillDownCode As Integer
    Dim totalTax As Double
    Dim totalIGST As Double
    Dim totalSPCess As Double
#Region " Initial Form "
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(ByVal drillDownCode As Integer)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        _drillDownCode = drillDownCode
        intSelectedCode = drillDownCode
        ' Add any initialization after the InitializeComponent() call.

    End Sub
#End Region

#Region " Constants For Search Grid "

    Private Const Cons_Grid_Search_Code As Byte = 0
    Private Const Cons_Grid_Search_BillDate As Byte = 1
    Private Const Cons_Grid_Search_BillNo As Byte = 2
    Private Const Cons_Grid_Search_CustomerName As Byte = 3
    Private Const Cons_Grid_Search_SalesType As Byte = 4
    Private Const Cons_Grid_Search_InvoiceType As Byte = 5
    Private Const Cons_Grid_Search_NetAmount As Byte = 6

#End Region

#Region " Constatn For Customer Search Grid "
    Private Const CONST_SEARCH_CUSTOMERGRID_CODE As Byte = 0
    Private Const CONST_SEARCH_CUSTOMERGRID_NAME As Byte = 1
#End Region

#Region " Constatn For UDF Grid "
    Private Const CONST_UDF_CODE As Byte = 0
    Private Const CONST_UDF_FIELD_CODE As Byte = 1
    Private Const CONST_UDF_FIELD_NAME As Byte = 2
    Private Const CONST_UDF_FIELD_VALUE As Byte = 3
    Private Const CONST_UDF_FIELD_AMOUNT As Byte = 4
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

#End Region

#Region " Constants Detail For Grid "

    Private Const Cons_Grid_Detail_RowStatus As Byte = 0
    Private Const Cons_Grid_Detail_SequenceNo As Byte = 1
    Private Const Cons_Grid_Detail_Code As Byte = 2
    Private Const Cons_Grid_Detail_HeaderCode As Byte = 3
    Private Const Cons_Grid_Detail_ItemCode As Byte = 4
    Private Const Cons_Grid_Detail_TagItemCode As Byte = 5
    Private Const Cons_Grid_Detail_ItemName As Byte = 6
    Private Const Cons_Grid_Detail_Quantity As Byte = 7
    Private Const Cons_Grid_Detail_UOM As Byte = 8
    Private Const Cons_Grid_Detail_Rate As Byte = 9
    Private Const Cons_Grid_Detail_Disc As Byte = 10
    Private Const Cons_Grid_Detail_VATPercentage As Byte = 11
    Private Const Cons_Grid_Detail_VATAmount As Byte = 12
    Private Const Cons_Grid_Detail_Amount As Byte = 13
    Private Const Cons_Grid_Detail_RecordDelete As Byte = 14
    Private Const Cons_Grid_Detail_IsReturnItem As Byte = 15
    Private Const Cons_Grid_Detail_IGST As Byte = 16
    Private Const Cons_Grid_Detail_IGSTPercentage As Byte = 17
#End Region

#Region " Private Properties & Methods "

    Dim strQuantityDecimalFormat As String

    Dim datEntryTime As Date
    Dim strStartUpPath As String
    Dim intItemCode As Integer
    Dim dtbReportData As New DataTable
    Dim dtbPendingBills As New DataTable

    Dim intSelectedCode As Integer

    Dim oGetRecordSet As New Business.GetRecordSet
    Dim OAccountData As New Business.Account

    Dim oHeaderData As New Business.SalesHeader
    Dim oHeaderEnt As New Entities.SalesHeader

    Dim oDetailData As New Business.SalesDetail
    Dim oDetailEnt As New Entities.SalesDetail

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem

    Dim oItemNotes As New Business.ItemNotes
    Dim dtbItemNotes As New DataTable

    Dim oUDFEntryData As New Business.UDFEntry
    Dim oUDFEntryEnt As New Entities.UDFEntry
    Dim oUDFTemplateDetail As New Business.UDFTemplateDetail

    Dim oItemEnt As New Entities.Item
    Dim oItemData As New Business.Item
    Dim dtbWithoutStockItem As DataTable

    Dim oItemCategoryTaxDetailEnt As New Entities.ItemCategoryTaxDetail
    Dim oItemCategoryTaxDetailData As New Business.ItemCategoryTaxDetail

    Dim oItemCategoryEnt As New Entities.ItemCategory
    Dim oItemCategoryData As New Business.ItemCategory

    Dim oUOMEnt As New Entities.UOM
    Dim oUOMData As New Business.UOM

    Dim oCompanyData As New Business.Company
    Dim oEntCompany As New Entities.Company

    Dim OCustomerData As New Business.Customer
    Dim OCustomerEnt As New Entities.Customer

    Dim OCustomerCityData As New Business.City
    Dim OCustomerCityEnt As New Entities.City

    Dim OSalesManData As New Business.SalesMan
    Dim OSalesManEnt As New Entities.Salesman

    Dim OAgentData As New Business.Agent
    Dim OAgentEnt As New Entities.Agent

    Dim OTransportData As New Business.Transport
    Dim OTransportEnt As New Entities.Transport

    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo
    Dim dtbDesignNO As New DataTable

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size
    Dim dtbSize As New DataTable

    Dim oColorData As New Business.Color
    Dim oColorEnt As New Entities.Color
    Dim dtbColor As New DataTable

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo
    Dim dtbLotNo As New DataTable

    Dim oJobOrderData As New Business.JobOrderHeader
    Dim dtbJobOrder As New DataTable

    Dim oAccountSetup As New Business.AccountSetup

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
    Dim dtbExtraField As New DataTable
    Dim dtbCompany As New DataTable
    Dim dtbSearchCompany As New DataTable
    Dim dtbCustomerItemWiseSales As New DataTable

    Dim dtbAgent As New DataTable
    Dim dtbTransport As New DataTable

    Dim dtbCustomerLedger As DataTable
    Dim dtbSalesEntry As DataTable

    'Help Constants

    Dim bolCustomerHelp As Boolean = False
    Dim bolTagItemHelp As Boolean = False
    Dim bolReturnItemHelp As Boolean = False
    Dim bolSalesHistory As Boolean = False
    Dim bolWithoutStockItem As Boolean = False
    Dim bolSizeHelp As Boolean = False
    Dim bolColorHelp As Boolean = False
    Dim bolLotNoHelp As Boolean = False
    Dim bolItemNotesHelp As Boolean = False

    Dim bolJobOrderHelp As Boolean = False


    Dim bolTransportHelp As Boolean = False
    Dim bolAgentHelp As Boolean = False

    Dim bolFormLoad As Boolean = True
    Dim bolEditFromCalculator As Boolean = False

    'Tax Percentage
    Dim dblVATPercentage As Double
    Dim dblAdditionalVATPercentage As Double
    Dim dblIGSTPercentage As Double
    Dim dblSPCessPercentage As Double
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
    Dim intCSTAccount As Integer
    Dim intFreightAccount As Integer

    Dim intServiceTaxAccount As Integer
    Dim intCessAccount As Integer
    Dim intHigherCessAccount As Integer

    Dim intSalesHistoryItemCode As Integer
    Dim intCustomerGroupCode As Integer

    Dim btyEntryType As Byte
    Dim btyStockType As Byte

    Dim btyBillSettle As Byte = 0
    Dim bolHelpCloseByEscape As Boolean = False

    'Sales Detail Variables
    Dim dblTotalVATAmount As Double
    Dim dblTotalAddVATAmount As Double
    Dim dblTotalCSTAmount As Double
    Dim dblTotalFreightAmount As Double

    Dim strItemUOM As String
    Dim strItemName As String
    Dim strBarCode As String
    Dim dblQuantity As Double
    Dim dblRate As Double
    Dim dblNetRate As Double
    Dim dblItemAmount As Double
    Dim btyIsReturnItem As Byte


    Dim dblItemDiscountPercentage As Double
    Dim dblItemDiscountAmount As Double

    Dim bolIsOutStateCustomer As Boolean = False

    'Dim bolAddClick As Boolean = False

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

    Dim dblFinalDiscountPercentage As Double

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

    Dim btyCalculatorRequired As Byte

    Dim bolOrigionalInvoice As Boolean = True
    Dim bolDuplicateInvoice As Boolean = False
    Dim bolTripicateInvoice As Boolean = False
    Dim bolDocumentNoChange As Boolean = False

    Dim oTaxDetail As New Business.TaxDetail

#End Region

#Region " Form_Load "

    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then

            Me.BackColor = Drawing.Color.LightGray

            Me.tabEntry.BackColor = Drawing.Color.LightGray
            Me.tabSearch.BackColor = Drawing.Color.LightGray
            Me.pnlEntry.BackColor = Drawing.Color.LightGray
            Me.pnlSearch.BackColor = Drawing.Color.LightGray
            Me.grpBillSummary.BackColor = Drawing.Color.LightGray

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

            lblCustomerBalance.ForeColor = Drawing.Color.Red
            'Me.txtEstimate.Text = oHeaderData.SelectMaxEstimateNo(cmbCompany.SelectedValue, ObjInfoCtl.YearCode)

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlEntry.BackColor = Drawing.Color.RosyBrown
            Me.pnlSearch.BackColor = Drawing.Color.RosyBrown
            Me.grpBillSummary.BackColor = Drawing.Color.RosyBrown

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

            lblCustomerBalance.ForeColor = Drawing.Color.Yellow

        End If

    End Sub

#Region " Form Load Event "

    Private Sub frmWholeSales_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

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


    Public Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try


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
            totalTax = 0
            totalIGST = 0
            totalSPCess = 0
            dtbSalesMan = OSalesManData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbAgent = OAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbTransport = OTransportData.SelectAllTransportForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbDesignNO = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbWithoutStockItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbItemNotes = oItemNotes.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            Call ResetHeaderControl()
            Call ResetDetailControl()

            bolFormLoad = False
            SetToolBarButton(frmMode.Add)

            'Call BindSalesManTextBox()
            If _drillDownCode <> 0 Then
                'GetRecordDetail(_drillDownCode)
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(_drillDownCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If

            txtItem.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Form Key Down Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolCustomerHelp Then

                frmMaster = New frmCustomer
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then
                    frmMaster.Close()
                    frmMaster.Dispose()


                    SearchGrid.dtTable = ObjInfoCtl.dtbCustomerHelp
                    SearchGrid.HelpField = "CustomerName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Customer Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If
            ElseIf bolTransportHelp Then

                frmMaster = New frmTransport
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbTransport = OTransportData.SelectAllTransportForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbTransport
                    SearchGrid.HelpField = "TransportName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Transport Help"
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
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_UOM).Visible = False

                    If ObjInfoCtl.UserType = CONST_USERTYPE_EMPLOYEE Then
                        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_COSTPRICE).Visible = False
                    End If

                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CALCREQUIRED).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Item Help"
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
                    lblHelpName.Text = "Item Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"
                End If

            End If



            'ElseIf e.KeyCode = Keys.F6 Then

            'Call GetCustomerWiseItemSalesHistory()

        ElseIf e.KeyCode = Keys.F2 Then

            Call btnSave_Click(sender, e)

        ElseIf (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then


            btyEntryType = CONST_ENTRYTYPE_ILLEGAL
            Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
            Call GetDefaultVoucherTypeDetail()
            txtEstimate.Text = txtDocumentNo.Text

        ElseIf e.KeyCode = Keys.F9 Then

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            Call GetDefaultVoucherTypeDetail()

            'ElseIf e.KeyCode = Keys.Escape Then

            '    If pnlHelpGrid.Visible = True Then
            '        pnlHelpGrid.Visible = False
            '        pnlHelpGrid.SendToBack()

            '        If bolCustomerHelp Then
            '            txtCustomer.Focus()
            '        ElseIf bolSalesHistory Then
            '            txtItem.Focus()
            '        ElseIf bolAgentHelp Then
            '            txtAgent.Focus()
            '        ElseIf bolTransportHelp Then
            '            txtTransport.Focus()
            '        ElseIf bolTagItemHelp Then
            '            btnItemHelp.Focus()
            '        End If

            '    End If
        ElseIf e.KeyCode = Keys.Escape Then
            Me.Close()
        End If

    End Sub

#End Region

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()
        Dim objDBError As New Business.DBError
        With Me

            .dtpBillDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpDueDate.Text = Format(Date.Today, "dd/MM/yyyy")

            dgExtraFields.RowCount = 0
            dgExtraFields.Rows.Clear()
            .lblCustomerBalance.Text = ""


            .cmbInvoiceType.SelectedIndex = 1
            .cmbSalesType.SelectedIndex = ObjInfoCtl.WholeSalesDefaultSalesType
            .cmbCompany.Enabled = True
            .cmbInvoiceType.Enabled = True

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call GetDefaultVoucherTypeDetail()
            bolDocumentNoChange = False
            txtEstimate.Text = txtDocumentNo.Text
            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""
            .txtTransport.Tag = 0
            .txtTransport.Text = ""
            .txtAgent.Tag = 0
            .txtAgent.Text = ""
            .txtLRNo.Text = ""

            .txtFinalDiscount.Text = Format(0, "#0.00")
            .txtFinalDiscountPercentage.Text = Format(0, "#0.00")
            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtSalesReturnAmount.Text = Format(0, "#0.00")


            .txtIGST.Text = Format(0, "#0.00")
            .txtSGST.Text = Format(0, "#0.00")
            .txtCGST.Text = Format(0, "#0.00")


            dblTotalAddVATAmount = 0
            dblTotalVATAmount = 0
            dblTotalCSTAmount = 0
            dblTotalFreightAmount = 0

            .txtFreightPercentage.Text = Format(0, "#0.00")
            .txtFreightAmount.Text = Format(0, "#0.00")

            .txtNetBillAmount.Text = Format(0, "#0.00")

            .txtReceivedAmount.Text = Format(0, "#0.00")
            .txtOutStandingAmount.Text = Format(0, "#0.00")

            .txtAdditionalAmount.Text = Format(0, "#0.00")

            .txtNotes.Text = ""
            .txtRoundOffAmount.Text = Format(0, "#0.00")

            .dgSales.Rows.Clear()
            .dgSales.RowCount = 0

            intSelectedCode = 0

            dblFinalDiscountPercentage = 0

            dgItemSummary.Columns(0).HeaderText = dgSales.RowCount
            dgItemSummary.Columns(2).HeaderText = ""
            dgItemSummary.Columns(3).HeaderText = ""
            dgItemSummary.Columns(1).HeaderText = ""
            dgItemSummary.Columns(4).HeaderText = ""
            .dtpLRDate.Text = CDate(dtpBillDate.Text)

            .cmbItemSearchBy.SelectedIndex = ObjInfoCtl.WholeSalesItemSearchBy
            '.cmbTaxType.SelectedIndex = ObjInfoCtl.WholeSalesTaxInRate
            .bolIsOutStateCustomer = False


            .txtNo.Text = ""
            .txtJobOrderNo.Tag = 0
            .txtJobOrderNo.Text = ""

            bolOrigionalInvoice = True
            bolDuplicateInvoice = False



            objDBError = oDetailData.DeleteAllTempSalesItemRecords(ObjInfoCtl.UserCode)

            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        End With
    End Sub

#End Region

#Region " Reset Detail Control "

    Private Sub ResetDetailControl()
        With Me
            .txtItem.Tag = 0
            .txtItem.Text = ""


            .txtItemNotes.Text = ""

            intItemCode = 0

            .txtQuantity.Text = Format(0, "#0.00")
            .txtRate.Text = Format(0, "#0.00")
            .txtAmount.Text = Format(0, "#0.00")
            .txtDisc.Text = Format(0, "#0.00")

            strItemName = ""
            strBarCode = ""
            strItemUOM = ""
            strQuantityDescription = ""

            dblItemAmount = 0
            dblQuantity = 0
            dblRate = 0
            dblItemDiscountPercentage = 0
            dblItemDiscountAmount = 0
            dblNetRate = 0
            dblItemOrigionalQuantity = 0
            lblStockQuantity.Text = ""
            dblVATPercentage = 0
            dblAdditionalVATPercentage = 0
            dblIGSTPercentage = 0
            .txtDisc.Text = ""
            btyIsReturnItem = IIf(chkReturnItem.Checked, 1, 0)
            btyStockType = CONST_ENTRYTYPE_LEGAL
            grpItemImage.Visible = False
            'bolAddClick = False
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

    Private Sub GetDefaultVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType

        Dim intI As Byte

        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then

                If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_RETAIL Then
                    OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_RETAIL)
                    intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_RETAIL
                ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                    OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_TAX)
                    intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_TAX

                ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_SERVICE Then
                    OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE)
                    intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE
                End If

            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_OTHER)
                intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_OTHER
            End If

            If OVoucherEnt IsNot Nothing Then

                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"
                    For intI = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNo(cmbCompany.SelectedValue, _
                                                                            ObjInfoCtl.YearCode, _
                                                                            intVoucherType)), strDocumentNoFormat)
                Else
                    strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNoIllegal(cmbCompany.SelectedValue, _
                                                                                   ObjInfoCtl.YearCode, intVoucherType)), strDocumentNoFormat)
                End If


                'lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim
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
    Private Sub txtCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomer.KeyUp

        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtCustomer.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCustomerHelp = True
            bolTagItemHelp = False

            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolAgentHelp = False
            bolTransportHelp = False
            bolSizeHelp = False
            bolColorHelp = False
            bolLotNoHelp = False
            bolItemNotesHelp = False
            bolJobOrderHelp = False

            SearchGrid.dtTable = ObjInfoCtl.dtbCustomerHelp
            SearchGrid.HelpField = "CustomerName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.txtSearch.Text = txtCustomer.Text

            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_CUSTOMERGRID_CODE).Visible = False

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Customer Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If

    End Sub

    Private Sub txtItemNotes_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtItemNotes.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCustomerHelp = False
            bolTagItemHelp = False

            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolAgentHelp = False
            bolTransportHelp = False
            bolSizeHelp = False
            bolColorHelp = False
            bolLotNoHelp = False
            bolItemNotesHelp = True
            bolJobOrderHelp = False

            SearchGrid.dtTable = dtbItemNotes
            SearchGrid.HelpField = "Notes"
            SearchGrid.LoadDataTableData = True
            SearchGrid.txtSearch.Text = txtItemNotes.Text

            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Item Notes Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"
        ElseIf e.KeyCode = Keys.Escape Then
            txtItemNotes.Visible = False
        End If

    End Sub
    Private Sub txtJobOrderNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtJobOrderNo.KeyUp

        'If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtJobOrderNo.Text <> "" Then

        '    pnlHelpGrid.Visible = True
        '    pnlHelpGrid.BringToFront()

        '    bolCustomerHelp = False
        '    bolTagItemHelp = False

        '    bolSalesHistory = False
        '    bolReturnItemHelp = False
        '    bolWithoutStockItem = False
        '    bolAgentHelp = False
        '    bolTransportHelp = False
        '    bolSizeHelp = False
        '    bolColorHelp = False
        '    bolLotNoHelp = False
        '    bolItemNotesHelp = False
        '    bolJobOrderHelp = True

        '    dtbJobOrder = oJobOrderData.SelectCustomerWisePendingJobOrderForSales(txtCustomer.Tag, cmbCompany.SelectedValue)

        '    SearchGrid.dtTable = dtbJobOrder
        '    SearchGrid.HelpField = "DocumentNo"
        '    SearchGrid.LoadDataTableData = True
        '    SearchGrid.SearchGridNew.Columns(0).Visible = False
        '    SearchGrid.txtSearch.Text = txtJobOrderNo.Text

        '    SearchGrid.txtSearch.Focus()
        '    lblHelpName.Text = "Job Order Help"


        'End If
    End Sub
    Private Sub txtAgent_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAgent.KeyUp
        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtAgent.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCustomerHelp = False
            bolTagItemHelp = False
            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolAgentHelp = True
            bolTransportHelp = False
            bolSizeHelp = False
            bolColorHelp = False
            bolLotNoHelp = False
            bolItemNotesHelp = False
            bolJobOrderHelp = False


            SearchGrid.dtTable = dtbAgent
            SearchGrid.HelpField = "AgentName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtAgent.Text

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Agent Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If

    End Sub



    Private Sub txtTransport_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTransport.KeyUp
        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtTransport.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCustomerHelp = False
            bolTagItemHelp = False

            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolAgentHelp = False
            bolTransportHelp = True
            bolSizeHelp = False
            bolColorHelp = False
            bolLotNoHelp = False
            bolItemNotesHelp = False
            bolJobOrderHelp = False

            SearchGrid.dtTable = dtbTransport
            SearchGrid.HelpField = "TransportName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtTransport.Text

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Transport Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub
    Private Sub btnWithoutStockItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnWithoutStockItemHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCustomerHelp = False
        bolTagItemHelp = False

        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = True
        bolAgentHelp = False
        bolTransportHelp = False
        bolSizeHelp = False
        bolColorHelp = False
        bolLotNoHelp = False
        bolItemNotesHelp = False
        bolJobOrderHelp = False


        SearchGrid.txtSearch.Text = ""
        SearchGrid.dtTable = dtbWithoutStockItem
        SearchGrid.HelpField = "ItemName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False
        SearchGrid.txtSearch.Text = txtItem.Text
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
            txtItem.Focus()
            bolSalesHistory = False
            Exit Sub
        End If

        If bolTagItemHelp Then
            txtItem.Tag = 0
            txtItem.Text = ""
            txtItem.Focus()
            Exit Sub
        End If

        If bolCustomerHelp Then
            txtCustomer.Tag = 0
            txtCustomer.Text = ""
            txtCustomer.Focus()
            Exit Sub
        End If


        If bolTransportHelp Then
            txtTransport.Tag = 0
            txtTransport.Text = ""
            txtTransport.Focus()
            Exit Sub
        End If


    End Sub


#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click


        If bolCustomerHelp Then


            txtCustomer.Tag = r(CONST_SEARCH_CUSTOMERGRID_CODE)
            txtCustomer.Text = r(CONST_SEARCH_CUSTOMERGRID_NAME)

            OCustomerEnt = OCustomerData.SelectSingleRecord(txtCustomer.Tag)

            If OCustomerEnt IsNot Nothing Then

                dtpDueDate.Text = CDate(dtpBillDate.Text).AddDays(OCustomerEnt.CreditDays)

                'If bolAddRecord Then
                '    If cmbCompany.SelectedValue <> OCustomerEnt.CompanyCode Then
                '        cmbCompany.SelectedValue = OCustomerEnt.CompanyCode
                '    End If
                'End If

                OCustomerCityEnt = OCustomerCityData.SelectSingleRecord(OCustomerEnt.CityCode)

                If OCustomerCityEnt IsNot Nothing Then
                    If OCustomerCityEnt.StateCode <> ObjInfoCtl.CompanyStateCode Then
                        bolIsOutStateCustomer = True
                    Else
                        bolIsOutStateCustomer = False
                    End If
                Else
                    bolIsOutStateCustomer = False
                End If
                If bolAddRecord Then
                    txtAgent.Tag = OCustomerEnt.AgentCode
                    OAgentEnt = OAgentData.SelectSingleRecord(OCustomerEnt.AgentCode)
                    If OAgentEnt IsNot Nothing Then
                        txtAgent.Text = OAgentEnt.Name
                    Else
                        txtAgent.Text = ""
                        OAgentEnt = New Entities.Agent
                    End If
                    txtTransport.Tag = OCustomerEnt.CustomerGroupCode
                    OTransportEnt = OTransportData.SelectSingleRecord(OCustomerEnt.CustomerGroupCode)
                    If OTransportEnt IsNot Nothing Then
                        txtTransport.Text = OTransportEnt.Name
                    Else
                        txtTransport.Text = ""
                        OTransportEnt = New Entities.Transport
                    End If
                End If

            Else
                bolIsOutStateCustomer = False
            End If


            'If Not bolIsOutStateCustomer Then
            '    txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
            '    txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
            '    'txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, dtpBillDate.Value, cmbCompany.SelectedValue)

            'Else
            '    'txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, dtpBillDate.Value, cmbCompany.SelectedValue)
            '    'txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, dtpBillDate.Value, cmbCompany.SelectedValue)
            '    txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
            'End If





            dtbCustomerLedger = OAccountData.AccountBalanceBoth(txtCustomer.Tag, ObjInfoCtl.YearCode, CDate(dtpBillDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            If dtbCustomerLedger IsNot Nothing Then
                lblCustomerBalance.Visible = True
                If dtbCustomerLedger.Rows(0)("NetAmount") <> 0 Then
                    lblCustomerBalance.Text = Math.Abs(dtbCustomerLedger.Rows(0)("NetAmount")) & IIf(dtbCustomerLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                Else
                    lblCustomerBalance.Text = ""
                End If
            End If

            bolCustomerHelp = False
            lblInstruction.Text = ""

            dtpBillDate.Focus()

        ElseIf bolAgentHelp Then

            bolAgentHelp = False

            txtAgent.Text = r(1)
            txtAgent.Tag = r(0)

            txtTransport.Focus()
            lblInstruction.Text = ""

        ElseIf bolTransportHelp Then

            bolTransportHelp = False

            txtTransport.Text = r(1)
            txtTransport.Tag = r(0)

            txtLRNo.Focus()

            lblInstruction.Text = ""



        ElseIf bolTagItemHelp Then

            txtItem.Tag = r(0)
            txtItem.Text = r(3)
            lblInstruction.Text = ""

            oTagItemEnt = oTagItemData.SelectSingleRecord(txtItem.Tag)


            Dim dblCalculatorFactor As Double

            If oTagItemEnt IsNot Nothing Then

                Call GetSelectedItemDetail()

                txtRate.Text = Format(dblRate, "#0.00")

                'dblItemCostPrice = dblItemCostPrice

                oItemEnt = oItemData.SelectSingleRecord(oTagItemEnt.ItemCode)

                If oItemEnt IsNot Nothing Then
                    intItemCode = oItemEnt.Code

                    oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                    If oItemCategoryEnt IsNot Nothing Then
                        oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                        If oUOMEnt IsNot Nothing Then
                            btyCalculatorRequired = oUOMEnt.CalculatorRequired
                            dblCalculatorFactor = oUOMEnt.CalculatorFormula
                        Else
                            btyCalculatorRequired = 0
                            dblCalculatorFactor = 0
                        End If
                    End If
                End If

            Else
                txtRate.Text = Format(0, "#0.00")
                dblItemCostPrice = 0
            End If
            bolTagItemHelp = False

            txtQuantity.Focus()

        ElseIf bolWithoutStockItem Then
            Dim btyCalculatorRequired As Byte
            Dim dblCalculatorFactor As Double
            Dim dtbItemTaxDetail As New DataTable
            Dim strSql As String
            Dim oGetTaxData As New Business.GetRecordSet

            txtItem.Tag = r(0)
            txtItem.Text = r(1)

            lblInstruction.Text = ""
            oItemEnt = oItemData.SelectSingleRecord(txtItem.Tag)
            If oItemEnt IsNot Nothing Then
                intItemCode = oItemEnt.Code
                oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                If oItemCategoryEnt IsNot Nothing Then
                    oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                    If oUOMEnt IsNot Nothing Then
                        strItemUOM = oUOMEnt.Symbol
                        btyCalculatorRequired = oUOMEnt.CalculatorRequired
                        dblCalculatorFactor = oUOMEnt.CalculatorFormula
                    Else
                        strItemUOM = ""
                        btyCalculatorRequired = 0
                        dblCalculatorFactor = 0
                    End If

                    strSql = "select " & _
                             "      ISNULL((SELECT  TOP 1 mstItemCategoryTaxDetail.TaxRate  " & _
                             " From mstItemCategoryTaxDetail " & _
                             " Where   mstItemCategoryTaxDetail.HeaderCode = mstItemCategory.Code And  " & _
                             " mstItemCategoryTaxDetail.TaxCode = 1 And  " & _
                             " mstItemCategoryTaxDetail.EffectiveDate <= '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "'   " & _
                             " ORDER BY mstItemCategoryTaxDetail.EffectiveDate DESC),0) As VATPercentage,  " & _
                             " ISNULL((SELECT  TOP 1 mstItemCategoryTaxDetail.TaxRate    " & _
                             " From mstItemCategoryTaxDetail  " & _
                             " Where  mstItemCategoryTaxDetail.HeaderCode = mstItemCategory.Code And    " & _
                             " mstItemCategoryTaxDetail.TaxCode = 2 And    " & _
                             " mstItemCategoryTaxDetail.EffectiveDate <= '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "'   " & _
                             " ORDER BY mstItemCategoryTaxDetail.EffectiveDate DESC),0) As AddVATPercentage ,  " & _
                              " ISNULL((SELECT  TOP 1 mstItemCategoryTaxDetail.TaxRate    " & _
                             " From mstItemCategoryTaxDetail  " & _
                             " Where  mstItemCategoryTaxDetail.HeaderCode = mstItemCategory.Code And    " & _
                             " mstItemCategoryTaxDetail.TaxCode = 3 And    " & _
                             " mstItemCategoryTaxDetail.EffectiveDate <= '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "'   " & _
                             " ORDER BY mstItemCategoryTaxDetail.EffectiveDate DESC),0) As CSTPercentage   " & _
                                "                From mstItem  " & _
                                "                LEFT JOIN mstItemCategory On mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                            "Where mstItem.Code = " & txtItem.Tag

                    dtbItemTaxDetail = oGetTaxData.OpenRecordSet(strSql)
                    If dtbItemTaxDetail.Rows.Count > 0 Then
                        If btyEntryType = CONST_ENTRYTYPE_LEGAL AndAlso cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                            If Not bolIsOutStateCustomer Then
                                dblVATPercentage = dtbItemTaxDetail.Rows(0)("VATPercentage")
                                dblAdditionalVATPercentage = dtbItemTaxDetail.Rows(0)("AddVATPercentage")
                                dblIGSTPercentage = 0
                            Else
                                dblVATPercentage = 0
                                dblAdditionalVATPercentage = 0
                                dblIGSTPercentage = dtbItemTaxDetail.Rows(0)("CSTPercentage")
                            End If
                        ElseIf btyEntryType = CONST_ENTRYTYPE_ILLEGAL AndAlso cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                            If Not bolIsOutStateCustomer Then
                                dblVATPercentage = dtbItemTaxDetail.Rows(0)("VATPercentage")
                                dblAdditionalVATPercentage = dtbItemTaxDetail.Rows(0)("AddVATPercentage")
                                dblIGSTPercentage = 0
                            Else
                                dblVATPercentage = 0
                                dblAdditionalVATPercentage = 0
                                dblIGSTPercentage = dtbItemTaxDetail.Rows(0)("CSTPercentage")
                            End If
                        Else
                            dblVATPercentage = 0
                            dblAdditionalVATPercentage = 0
                            dblIGSTPercentage = 0
                        End If

                    End If
                Else
                    strItemUOM = ""
                End If
            Else
                strItemUOM = ""
            End If

            If oItemEnt IsNot Nothing Then


                txtRate.Text = Format(oItemEnt.DefaultMRP, "#0.00")
                dblItemCostPrice = 0

            Else

                txtRate.Text = Format(0, "#0.00")
                dblItemCostPrice = 0
            End If

            txtQuantity.Focus()
        End If


        lblInstruction.Text = ""
        bolHelpCloseByEscape = False
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Calculate Net Bill Amount "

    Private Sub CalculateNetBillAmount(ByVal bolByItemDetail As Boolean)

        Dim dblActualAmount As Double
        Dim dblGrossAmount As Double
        Dim dblSalesReturnAmount As Double
        Dim dblGridTotalQuantity As Double
        Dim dblGridTotalAmount As Double
        Dim dblGridTotalRate As Double
        Dim dblGridTaxAmount As Double
        Dim dblGridCess As Double
        dblTotalProfitAmount = 0

        dblTotalVATAmount = 0
        totalIGST = 0
        totalSPCess = 0
        totalTax = 0
        dblGridCess = 0
        If bolByItemDetail Then

            For intI As Integer = 0 To dgSales.Rows.Count - 1

                If dgSales.Item(Cons_Grid_Detail_RowStatus, intI).Value <> GridRowStatus.Delete Then

                    If dgSales.Item(Cons_Grid_Detail_IsReturnItem, intI).Value = 0 Then
                        dblGrossAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                        dblGridTaxAmount += CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                        ' dblGridCess += CDbl(dgSales.Item(Cons_Grid_Detail_IGST, intI).Value)
                        dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                        dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                        dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)
                        totalTax += CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                        totalIGST += CDbl(dgSales.Item(Cons_Grid_Detail_IGST, intI).Value)
                        totalSPCess += CDbl(dgSales.Item(Cons_Grid_Detail_IGSTPercentage, intI).Value)
                    Else
                        dblSalesReturnAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                        dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                        dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                        dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)
                    End If
                End If
            Next
            dgItemSummary.Columns(0).HeaderText = dgSales.RowCount
            dgItemSummary.Columns(1).HeaderText = Format(dblGridTotalQuantity, "#0.00")
            dgItemSummary.Columns(2).HeaderText = Format(dblGridTotalRate, "#0.00")
            dgItemSummary.Columns(4).HeaderText = Format(dblGridTotalAmount, "#0.00")
            dgItemSummary.Columns(3).HeaderText = Format(dblGridTaxAmount, "#0.00")
            'If txtFreightAmount.Text <> "0.00" Then
            '    dblGrossAmount = dblGrossAmount + Val(txtFreightAmount.Text)
            'End If
            txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
            txtSalesReturnAmount.Text = Format(dblSalesReturnAmount, "#0.00")

            If Val(txtAdditionalAmount.Text) <> 0 Then
                txtSGST.Text = Format(totalTax / 2, "#0.00") + Val(txtAdditionalAmount.Text) / 2
                txtCGST.Text = Format(totalTax / 2, "#0.00") + Val(txtAdditionalAmount.Text) / 2
                txtIGST.Text = Format(totalIGST, "#0.00")
            Else
                txtSGST.Text = Format(totalTax / 2, "#0.00")
                txtCGST.Text = Format(totalTax / 2, "#0.00")
                txtIGST.Text = Format(totalIGST, "#0.00")
            End If
            'Else
            '    Dim FinalTotalTax As Double
            '    FinalTotalTax = dblGrossAmount - CDbl(txtFinalDiscount.Text)
            '    FinalTotalTax = Format((totalTax - CDbl(txtFinalDiscount.Text)) / 2, "#0.00")
            '    txtSGST.Text = FinalTotalTax
            '    txtCGST.Text = FinalTotalTax
            '    txtCESS.Text = FinalTotalTax
            'End If

        Else
            dblSalesReturnAmount = CDbl(txtSalesReturnAmount.Text)
            dblGrossAmount = CDbl(txtGrossAmount.Text)
        End If

        txtNetBillAmount.Text = CDbl(txtGrossAmount.Text) - CDbl(txtSalesReturnAmount.Text) - CDbl(txtFinalDiscount.Text) + CDbl(txtFreightAmount.Text) + CDbl(txtAdditionalAmount.Text)
        dblActualAmount = Math.Round(CDbl(txtNetBillAmount.Text), MidpointRounding.ToEven, MidpointRounding.ToEven)
        txtRoundOffAmount.Text = Format(dblActualAmount - CDbl(txtNetBillAmount.Text), "#0.00")
        txtNetBillAmount.Text = Format(dblActualAmount, "#0.00")
        txtOutStandingAmount.Text = Format(dblActualAmount - CDbl(txtReceivedAmount.Text), "#0.00")

    End Sub

#End Region



#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbSalesDetail As New DataTable
        Dim dtbSalesReturnDetail As New DataTable

        Dim intSalesDetail As Integer

        Dim dviewCustomer As New DataView(ObjInfoCtl.dtbCustomerHelp)
        Dim dviewTagItem As New DataView(dtbTagItem)
        Dim dviewSalesMan As New DataView(dtbSalesMan)
        Dim dviewAgent As New DataView(dtbAgent)
        Dim dviewTransport As New DataView(dtbTransport)
        Dim dblGridTotalQuantity As Double
        Dim dblGridTotalAmount As Double
        Dim dblGridTotalRate As Double
        Dim dblGridTaxAmount As Double


        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)
            Else
                oHeaderEnt = oHeaderData.SelectSingleRecordWithIllegal(intPassCode)
            End If

            pnlEntry.Enabled = False

            With Me

                'Customer
                .txtCustomer.Tag = oHeaderEnt.CustomerCode

                OCustomerEnt = OCustomerData.SelectSingleRecord(txtCustomer.Tag)

                If OCustomerEnt IsNot Nothing Then

                    txtCustomer.Text = OCustomerEnt.Name
                    intCustomerGroupCode = OCustomerEnt.CustomerGroupCode

                    dtbCustomerLedger = OAccountData.AccountBalanceBoth(txtCustomer.Tag, ObjInfoCtl.YearCode, CDate(dtpBillDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)


                    If dtbCustomerLedger IsNot Nothing Then
                        lblCustomerBalance.Visible = True
                        If dtbCustomerLedger.Rows(0)("NetAmount") <> 0 Then
                            lblCustomerBalance.Text = Math.Abs(dtbCustomerLedger.Rows(0)("NetAmount")) & IIf(dtbCustomerLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                        Else
                            lblCustomerBalance.Text = ""
                        End If

                    End If

                    OCustomerCityEnt = OCustomerCityData.SelectSingleRecord(OCustomerEnt.CityCode)
                    If OCustomerCityEnt IsNot Nothing Then
                        If OCustomerCityEnt.StateCode <> ObjInfoCtl.CompanyStateCode Then
                            bolIsOutStateCustomer = True
                        Else
                            bolIsOutStateCustomer = False
                        End If
                    Else
                        bolIsOutStateCustomer = False
                    End If

                Else
                    txtCustomer.Text = oHeaderEnt.CustomerName
                    lblCustomerBalance.Text = ""
                    bolIsOutStateCustomer = False
                End If



                .cmbCompany.SelectedValue = oHeaderEnt.CompanyCode
                .cmbSalesType.SelectedIndex = oHeaderEnt.SalesType
                .cmbInvoiceType.SelectedIndex = oHeaderEnt.InvoiceType

                dblTotalProfitAmount = oHeaderEnt.TotalProfitAmount

                .dtpBillDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                '.lblDocumentNo.Text = oHeaderEnt.DocumentNoPrefix & oHeaderEnt.DocumentNo & oHeaderEnt.DocumentNoSufix
                .txtDocumentNo.Text = oHeaderEnt.DocumentNo


                DocumentNoPrefix = oHeaderEnt.DocumentNoPrefix
                DocumentNoSufix = oHeaderEnt.DocumentNoSufix
                strDocumentNo = oHeaderEnt.DocumentNo
                .txtAgent.Tag = oHeaderEnt.AgentCode
                dviewAgent.RowFilter = "AgentCode = " & oHeaderEnt.AgentCode
                If dviewAgent.Count > 0 Then
                    txtAgent.Text = dviewAgent.Item(0)(1)
                Else
                    txtAgent.Text = ""
                End If
                .dtpDueDate.Text = Format(oHeaderEnt.DueDate, "dd/MM/yyyy")
                .txtTransport.Tag = oHeaderEnt.TransportCode
                dviewTransport.RowFilter = "TransportCode = " & oHeaderEnt.TransportCode
                If dviewTransport.Count > 0 Then
                    txtTransport.Text = dviewTransport.Item(0)(1)
                Else
                    txtTransport.Text = ""
                End If

                .txtNotes.Text = oHeaderEnt.Notes
                .txtLRNo.Text = oHeaderEnt.LRNo
                .txtEstimate.Text = oHeaderEnt.EstimateNo
                .dtpLRDate.Text = Format(oHeaderEnt.LRDate, "dd/MM/yyyy")
                .txtNo.Text = oHeaderEnt.BaleNo
                'Bill Summary Region

                dblTotalAddVATAmount = oHeaderEnt.AdditionalVAT
                dblTotalVATAmount = oHeaderEnt.VATAmount
                .txtIGST.Text = oHeaderEnt.CSTAmount
                .txtSGST.Text = oHeaderEnt.VATAmount
                .txtCGST.Text = oHeaderEnt.AdditionalVAT
                .txtFinalDiscount.Text = Format(oHeaderEnt.DiscountAmount, "#0.00")
                .txtFinalDiscountPercentage.Text = Format(Math.Round(oHeaderEnt.DiscountPercentage, 0), "#0.00")
                dblFinalDiscountPercentage = oHeaderEnt.DiscountPercentage

                .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                .txtSalesReturnAmount.Text = Format(oHeaderEnt.SalesReturnAmount, "#0.00")

                .txtFreightPercentage.Text = Format(oHeaderEnt.FreightPercentage, "#0.00")
                .txtFreightAmount.Text = Format(oHeaderEnt.FreightAmount, "#0.00")
                .txtAdditionalAmount.Text = Format(oHeaderEnt.AdditionalCharges, "#0.00")
                .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")

                .txtReceivedAmount.Text = Format(oHeaderEnt.ReceivedAmount, "#0.00")
                .txtOutStandingAmount.Text = Format(oHeaderEnt.OutStandingAmount, "#0.00")

                .txtRoundOffAmount.Text = Format(oHeaderEnt.RoundOffAmount, "#0.00")

                btyBillSettle = oHeaderEnt.IsSettle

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

                    For intSalesDetail = 0 To dtbSalesDetail.Rows.Count - 1

                        dgSales.Item(Cons_Grid_Detail_RowStatus, intSalesDetail).Value = GridRowStatus.Ideal
                        dgSales.Item(Cons_Grid_Detail_SequenceNo, intSalesDetail).Value = intSalesDetail + 1
                        dgSales.Item(Cons_Grid_Detail_Code, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Code")
                        dgSales.Item(Cons_Grid_Detail_HeaderCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("HeaderCode")
                        dgSales.Item(Cons_Grid_Detail_ItemCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemCode")
                        dgSales.Item(Cons_Grid_Detail_TagItemCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("TagItemCode")
                        dgSales.Item(Cons_Grid_Detail_ItemName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemName")
                        dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Quantity")
                        dgSales.Item(Cons_Grid_Detail_UOM, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("UOMName")
                        dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Rate")
                        dgSales.Item(Cons_Grid_Detail_VATAmount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("VatAmount") * 2
                        dgSales.Item(Cons_Grid_Detail_VATPercentage, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("VatPercentage") * 2
                        dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Amount")
                        dgSales.Item(Cons_Grid_Detail_IsReturnItem, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem")
                        dgSales.Item(Cons_Grid_Detail_IGST, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("CSTAmount")
                        dgSales.Item(Cons_Grid_Detail_IGSTPercentage, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("CSTPercentage")
                        dgSales.Item(Cons_Grid_Detail_Disc, intSalesDetail).Value = IIf(dtbSalesDetail.Rows(intSalesDetail)("LessAmount") = "0.00", "", dtbSalesDetail.Rows(intSalesDetail)("LessAmount"))

                        If dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem") = CONST_YES Then
                            dgSales.Rows(intSalesDetail).DefaultCellStyle.ForeColor = Drawing.Color.Red

                            dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                            dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                            dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                        Else
                            dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                            dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                            dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                            dblGridTaxAmount += CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, intSalesDetail).Value)

                        End If

                    Next

                    dgItemSummary.Columns(0).HeaderText = dgSales.RowCount
                    dgItemSummary.Columns(1).HeaderText = Format(dblGridTotalQuantity, "#0.00")
                    dgItemSummary.Columns(4).HeaderText = Format(dblGridTotalAmount, "#0.00")
                    dgItemSummary.Columns(2).HeaderText = Format(dblGridTotalRate, "#0.00")
                    dgItemSummary.Columns(3).HeaderText = Format(dblGridTaxAmount, "#0.00")
                End If

                dtbExtraField = oUDFEntryData.SelectAllRecord(intSelectedCode)
                If dtbExtraField.Rows.Count > 0 Then

                    dgExtraFields.Columns(CONST_UDF_CODE).DataPropertyName = dtbExtraField.Columns("FieldCode").ToString
                    dgExtraFields.Columns(CONST_UDF_FIELD_CODE).DataPropertyName = dtbExtraField.Columns("FieldCode").ToString
                    dgExtraFields.Columns(CONST_UDF_FIELD_NAME).DataPropertyName = dtbExtraField.Columns("FieldName").ToString
                    dgExtraFields.Columns(CONST_UDF_FIELD_VALUE).DataPropertyName = dtbExtraField.Columns("FieldValue").ToString
                    dgExtraFields.Columns(CONST_UDF_FIELD_AMOUNT).DataPropertyName = dtbExtraField.Columns("FieldAmount").ToString

                    For intUDFFields As Integer = 0 To dtbExtraField.Rows.Count - 1

                        dgExtraFields.Rows.Add(dtbExtraField.Rows(intUDFFields)("Code"), _
                                                dtbExtraField.Rows(intUDFFields)("FieldCode"), _
                                                dtbExtraField.Rows(intUDFFields)("FieldName"), _
                                                dtbExtraField.Rows(intUDFFields)("FieldValue"), _
                                                dtbExtraField.Rows(intUDFFields)("FieldAmount") _
                                                )

                    Next
                End If

            End With


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Function SaveILLegalBill() As Boolean
        Dim objDBError As New DBError


        Try


            With oHeaderEnt

                .DiscountAmount = CDbl(txtFinalDiscount.Text)
                .DiscountPercentage = dblFinalDiscountPercentage
                .SalesReturnAmount = CDbl(txtSalesReturnAmount.Text)
                .GrossAmount = CDbl(txtGrossAmount.Text)
                .InterestRate = 0
                .NetAmount = CDbl(txtNetBillAmount.Text)
                .TotalProfitAmount = dblTotalProfitAmount
                .RoundOffAmount = CDbl(txtRoundOffAmount.Text)
                .ReceivedAmount = CDbl(txtReceivedAmount.Text)
                .ReceivedAmountCard = 0
                .OutStandingAmount = txtOutStandingAmount.Text
                .AdditionalCharges = CDbl(txtAdditionalAmount.Text)
                .AdditionalVAT = CDbl(txtCGST.Text)
                .VATAmount = CDbl(txtSGST.Text)
                .CompanyCode = cmbCompany.SelectedValue
                .CustomerCityCode = 0
                .CustomerCode = CInt(txtCustomer.Tag)
                .DocumentDate = CDate(dtpBillDate.Text)
                .DocumentNo = strDocumentNo
                .DocumentNoPrefix = DocumentNoPrefix
                .DocumentNoSufix = DocumentNoSufix
                .DueDate = CDate(dtpDueDate.Text)
                .Notes = CStr(txtNotes.Text)
                .PerDayInterest = 0
                .SalesManCode = 0
                .SalesType = cmbSalesType.SelectedIndex
                .UserCode = ObjInfoCtl.UserCode
                .VoucherTypeCode = intVoucherType
                .YearCode = ObjInfoCtl.YearCode
                .InvoiceType = cmbInvoiceType.SelectedIndex
                .CustomerName = Me.txtCustomer.Text
                .CityName = ""
                .Address1 = ""
                .Address2 = ""
                .DeliveryDateTime = "1900-01-01"
                .TrialDateTime = "1900-01-01"
                .CardSwapPercentage = 0
                .VATPercentage = 0
                .AddVATPercentage = 0
                .CSTPercentage = 0
                .CSTAmount = CDbl(txtIGST.Text)
                .EstimateCode = txtEstimate.Tag
                .AgentCode = txtAgent.Tag
                .TransportCode = txtTransport.Tag
                .LRNo = txtLRNo.Text
                .FreightPercentage = txtFreightPercentage.Text
                .FreightAmount = txtFreightAmount.Text
                .EstimateNo = txtEstimate.Text
                .EstimateDate = CDate(dtpBillDate.Text)
                .LRDate = CDate(dtpLRDate.Text)
                .BaleNo = txtNo.Text
                .TaxInRate = 0
                .EntryTime = datEntryTime
                .ServiceTaxPercentage = 0
                .ServiceTaxAmount = 0
                .CessAmount = 0
                .CessPercentage = 0
                .HigherCessPercentage = 0
                .HigherCessAmount = 0
                .Notes = txtNotes.Text
            End With

            'If bolAddRecord Then

            If bolEditRecord Then
                objDBError = oHeaderData.DeleteRecord(intSelectedCode, ObjInfoCtl.CompanyCode)
            End If

            objDBError = oHeaderData.InsertIllegalRecordWholeSales(oHeaderEnt, _
                                                         intSalesLedgerAccount, _
                                                         intCashLedgerAccount, _
                                                         intCardLedgerAccount)

            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
                Exit Function
            Else

                intSelectedCode = objDBError.ReturnCode
                'Insert Sales Records
                For IntX As Integer = 0 To dgSales.Rows.Count - 1

                    If dgSales.Item(Cons_Grid_Detail_RowStatus, IntX).Value <> GridRowStatus.Delete Then
                        With oDetailEnt
                            .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
                            .HeaderCode = intSelectedCode
                            .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
                            .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                            .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
                            .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                            If String.IsNullOrEmpty(dgSales.Item(Cons_Grid_Detail_IGSTPercentage, IntX).Value) Then
                                .CSTPercentage = 0
                            Else
                                .CSTPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_IGSTPercentage, IntX).Value)
                            End If
                            .CSTAmount = CDbl(dgSales.Item(Cons_Grid_Detail_IGST, IntX).Value)
                            .DesignCode = 0
                            .ColorCode = 0
                            .SizeCode = 0
                            If String.IsNullOrEmpty(dgSales.Item(Cons_Grid_Detail_Disc, IntX).Value) Then
                                .LessAmount = 0
                            Else
                                .LessAmount = CDbl(dgSales.Item(Cons_Grid_Detail_Disc, IntX).Value)
                            End If
                            .VATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value / 2)
                            .VATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value / 2)
                            .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value / 2)
                            .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value / 2)

                            .SalesStockEntryType = CONST_ENTRYTYPE_ILLEGAL
                            .Delivered = CONST_YES
                            .SalesManCode = 0
                            .ItemNotes = ""
                            .QuantityDescription = ""
                            .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                        End With

                        objDBError = oDetailData.InsertSalesIllegalRecord(oDetailEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                Next

                'Insert Extra Fileds
                For intX As Integer = 0 To dgExtraFields.Rows.Count - 1
                    With oUDFEntryEnt

                        .FieldCode = CInt(dgExtraFields.Item(CONST_UDF_FIELD_CODE, intX).Value)
                        .FieldValue = CStr(dgExtraFields.Item(CONST_UDF_FIELD_VALUE, intX).Value)
                        .HeaderCode = intSelectedCode
                        .FieldAmount = CStr(dgExtraFields.Item(CONST_UDF_FIELD_AMOUNT, intX).Value)
                    End With
                    objDBError = oUDFEntryData.InsertRecord(oUDFEntryEnt)
                Next

            End If

            Return True

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

    Private Function SaveLegalBill() As Boolean

        Dim objDBError As New DBError


        Try

            If bolAddRecord Then

                If Not bolDocumentNoChange Then
                    Call GetDefaultVoucherTypeDetail()
                End If

            Else
                If cmbCompany.SelectedValue <> oHeaderEnt.CompanyCode Or _
                    cmbInvoiceType.SelectedIndex <> oHeaderEnt.InvoiceType Then
                    Call GetDefaultVoucherTypeDetail()
                End If
            End If

            With oHeaderEnt

                If Val(txtFinalDiscount.Text) > 0 Then
                    .DiscountAmount = CDbl(txtFinalDiscount.Text)
                Else
                    .DiscountAmount = 0
                End If


                .DiscountPercentage = dblFinalDiscountPercentage
                .SalesReturnAmount = Val(txtSalesReturnAmount.Text)

                If Val(txtGrossAmount.Text) <> 0 Then
                    .GrossAmount = CDbl(txtGrossAmount.Text)
                Else
                    .GrossAmount = 0
                End If

                .InterestRate = 0
                If Val(txtNetBillAmount.Text) <> 0 Then
                    .NetAmount = CDbl(txtNetBillAmount.Text)
                Else
                    .NetAmount = 0
                End If


                .TotalProfitAmount = dblTotalProfitAmount
                .RoundOffAmount = CDbl(txtRoundOffAmount.Text)
                If Val(txtReceivedAmount.Text) <> 0 Then
                    .ReceivedAmount = CDbl(txtReceivedAmount.Text)
                Else
                    .ReceivedAmount = 0
                End If

                .ReceivedAmountCard = 0
                If Val(txtOutStandingAmount.Text) <> 0 Then
                    .OutStandingAmount = CDbl(txtOutStandingAmount.Text)
                Else
                    .OutStandingAmount = 0
                End If

                If Val(txtAdditionalAmount.Text) <> 0 Then
                    .AdditionalCharges = CDbl(txtAdditionalAmount.Text)
                Else
                    .AdditionalCharges = CDbl(txtAdditionalAmount.Text)
                End If
                .VATAmount = CDbl(txtSGST.Text)
                .AdditionalVAT = CDbl(txtCGST.Text)
                .CompanyCode = cmbCompany.SelectedValue
                .CustomerCityCode = 0
                .CustomerCode = CInt(txtCustomer.Tag)
                .DocumentDate = CDate(dtpBillDate.Text)
                .DocumentNo = strDocumentNo
                .DocumentNoPrefix = DocumentNoPrefix
                .DocumentNoSufix = DocumentNoSufix
                .DueDate = CDate(dtpDueDate.Text)
                .Notes = CStr(txtNotes.Text)
                .PerDayInterest = 0
                .SalesManCode = 0
                .SalesType = cmbSalesType.SelectedIndex
                .UserCode = ObjInfoCtl.UserCode
                .VoucherTypeCode = intVoucherType
                .YearCode = ObjInfoCtl.YearCode
                .InvoiceType = cmbInvoiceType.SelectedIndex
                .CustomerName = Me.txtCustomer.Text
                .CityName = ""
                .Address1 = ""
                .Address2 = ""
                .DeliveryDateTime = "1900-01-01"
                .TrialDateTime = "1900-01-01"
                .CardSwapPercentage = 0
                .VATPercentage = 0
                .AddVATPercentage = 0
                .CessPercentage = 0
                .CessAmount = 0
                .EstimateCode = txtEstimate.Tag
                .AgentCode = txtAgent.Tag
                .TransportCode = txtTransport.Tag
                .LRNo = txtLRNo.Text
                .FreightPercentage = txtFreightPercentage.Text
                .FreightAmount = txtFreightAmount.Text
                .EstimateNo = txtEstimate.Text
                .EstimateDate = CDate(dtpBillDate.Text)
                .LRDate = CDate(dtpLRDate.Text)
                .BaleNo = txtNo.Text
                .TaxInRate = 0
                .EntryTime = datEntryTime
                .ServiceTaxPercentage = 0
                .ServiceTaxAmount = 0
                .CSTPercentage = 0
                .CSTAmount = CDbl(txtIGST.Text)
                .HigherCessPercentage = 0
                .HigherCessAmount = 0
            End With

            'If bolAddRecord Then

            If bolEditRecord Then
                objDBError = oHeaderData.DeleteRecord(intSelectedCode, ObjInfoCtl.CompanyCode)
            End If

            objDBError = oHeaderData.InsertRecordWholeSales(oHeaderEnt, _
                                             intSalesLedgerAccount, _
                                             intCashLedgerAccount, _
                                             intCardLedgerAccount, _
                                             intVATAccount, _
                                             intAddVATAccount, _
                                             intCSTAccount, _
                                             intFreightAccount, _
                                             intDiscountAccount, _
                                             intServiceTaxAccount, _
                                             intCessAccount, _
                                             intHigherCessAccount)

            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
                Exit Function
            Else

                intSelectedCode = objDBError.ReturnCode
                'Insert Sales Records
                For IntX As Integer = 0 To dgSales.Rows.Count - 1

                    If dgSales.Item(Cons_Grid_Detail_RowStatus, IntX).Value <> GridRowStatus.Delete Then
                        With oDetailEnt
                            .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
                            .HeaderCode = intSelectedCode
                            .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
                            .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                            .NetRate = 0
                            .ItemNotes = ""
                            .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                            .QuantityDescription = ""
                            .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
                            .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                            If String.IsNullOrEmpty(dgSales.Item(Cons_Grid_Detail_IGSTPercentage, IntX).Value) Then
                                .CSTPercentage = 0
                            Else
                                .CSTPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_IGSTPercentage, IntX).Value)
                            End If

                            .CSTAmount = CDbl(dgSales.Item(Cons_Grid_Detail_IGST, IntX).Value)
                            .DesignCode = 0
                            .ColorCode = 0
                            .SizeCode = 0
                            If String.IsNullOrEmpty(dgSales.Item(Cons_Grid_Detail_Disc, IntX).Value) Then
                                .LessAmount = 0
                            Else
                                .LessAmount = CDbl(dgSales.Item(Cons_Grid_Detail_Disc, IntX).Value)
                            End If

                            .VATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value / 2)
                            .VATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value / 2)
                            .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value / 2)
                            .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value / 2)
                            .SalesStockEntryType = CONST_ENTRYTYPE_LEGAL
                            .Delivered = CONST_YES
                            .SalesManCode = 0
                        End With

                        objDBError = oDetailData.InsertSalesDetailRecord(oDetailEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                            objDBError = oHeaderData.DeleteRecord(intSelectedCode, ObjInfoCtl.CompanyCode)
                            Return False
                            Exit Function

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

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    If Not SaveLegalBill() Then
                        Return False
                    End If
                Else
                    If Not SaveILLegalBill() Then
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

        Try


            'If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CREDIT Then
            If Val(txtOutStandingAmount.Text) > 0 Then
                If txtCustomer.Tag = 0 Then
                    RetVal = False
                    Call MsgBox("Plesae Enter Customer Name")
                    txtCustomer.Focus()
                    Return RetVal
                End If
            End If

            If CDate(dtpBillDate.Text) < ObjInfoCtl.datYearStartDate Then
                RetVal = False
                Call MsgBox("Bill Date Not In Financial Year")
                dtpBillDate.Focus()
                Return RetVal
            End If

            If CDate(dtpBillDate.Text) > ObjInfoCtl.datYearEndDate Then
                RetVal = False
                Call MsgBox("Bill Date Not In Financial Year")
                dtpBillDate.Focus()
                Return RetVal
            End If
            'If Me.dgSales.RowCount = 0 Then
            '    RetVal = False
            '    Call MsgBox("Sales Detail Entry Not Found")
            '    Return RetVal
            'End If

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

            intFreightAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.FreightAccount, cmbCompany.SelectedValue)
            If intFreightAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Freight Account...!")
                Return RetVal
            End If

            intCSTAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesCSTAccount, cmbCompany.SelectedValue)
            If intCSTAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For CST Account...!")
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

            intBadDebtsAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.BadDebtsAccount, cmbCompany.SelectedValue)
            If intBadDebtsAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Bad Debts / RoundOff Account...!")
                Return RetVal
            End If


            intServiceTaxAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.ServiceTaxAccount, cmbCompany.SelectedValue)
            intCessAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CessAccount, cmbCompany.SelectedValue)
            intHigherCessAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.HigherCessAccount, cmbCompany.SelectedValue)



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
        pnlEntry.Enabled = True
        TabControlMain.SelectTab(0)
        txtCustomer.Focus()
    End Sub
#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click


        Try


            'strSql = "SELECT * From mstSettlementAllocationDetail Where AgainstCode = " & intSelectedCode
            'dtbCheckData = oGetRecordSet.OpenRecordSet(strSql)

            'If dtbCheckData.Rows.Count > 0 Then
            '    Call MsgBox("Bill Is Already Settle.. You Can Not Edit It.", MsgBoxStyle.Critical, Me.Text)
            '    Exit Sub
            'End If

            'btyEntryType = CONST_ENTRYTYPE_ILLEGAL
            'Call GetRecordDetail(intSelectedCode)
            'btyEntryType = CONST_ENTRYTYPE_LEGAL

            btnEdit.Visible = False
            btnEditSeparator.Visible = False

            btnSave.Visible = True
            btnSaveSeparator.Visible = True

            pnlEntry.Enabled = True

            Call CalculateNetBillAmount(True)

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
                        Call btnCancel_Click(sender, e)

                    End If

                End If
            End If

        End If

    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        ResetHeaderControl()
        ResetDetailControl()
        'ResetItemReturnDetailControl()

        TabControlMain.SelectTab(1)
        SetToolBarButton(frmMode.Search)

        pnlEntry.Enabled = True

        btnAdd.Visible = True
        bolAddRecord = True
        bolEditRecord = False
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

    '#Region " SMS Send "

    '    Private Sub SendSalesSMS()
    '        Dim OSMSData As New Business.SMSSettings
    '        Dim oSMSEnt As New Entities.SMSSettings
    '        Dim strSMSText As String = String.Empty

    '        Try
    '            oSMSEnt = OSMSData.SelectSingleRecord(SMSSettingFor.WholeSales)
    '            If oSMSEnt IsNot Nothing Then
    '                If oSMSEnt.Active = CONST_YES Then

    '                    strSMSText = oSMSEnt.SMSText.Replace("<NetAmount>", Val(txtNetBillAmount.Text))
    '                    strSMSText = strSMSText.Replace("<BillDate>", Format(CDate(dtpBillDate.Text), "dd/MM/yy"))
    '                    strSMSText = strSMSText.Replace("<BillType>", cmbSalesType.Text)
    '                    strSMSText = strSMSText.Replace("<BillNo>", strDocumentNo)
    '                    strSMSText = strSMSText.Replace("<CustomerName>", txtCustomer.Text)
    '                    strSMSText = strSMSText.Replace("<TransportName>", txtTransport.Text)
    '                    strSMSText = strSMSText.Replace("<LRNo>", txtLRNo.Text)

    '                    If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
    '                        If Not ObjInfoCtl.SendSMSViaSIM(OCustomerEnt.MobileNo, strSMSText) Then
    '                            Call MsgBox("SMS Send Failed..")
    '                        End If
    '                    Else
    '                        If Not ObjInfoCtl.SendSMSViaInternet(OCustomerEnt.MobileNo, strSMSText) Then

    '                        End If
    '                    End If

    '                End If
    '            End If

    '        Catch ex As Exception
    '            Call MsgBox(ex.Message)
    '        End Try

    '    End Sub

    '#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Try

            btnSave.Enabled = False

            If NewSaveData() Then

                If MsgBox("Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    bolOrigionalInvoice = True
                    bolDuplicateInvoice = False
                    PrintSalesBill()
                End If

                'If MsgBox("Do You Want To Print Duplicate Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                '    bolOrigionalInvoice = False
                '    bolDuplicateInvoice = True
                '    PrintSalesBill()
                'End If

                'If MsgBox("Do You Want To Print Challan ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                '    bolOrigionalInvoice = False
                '    bolDuplicateInvoice = True
                '    PrintChallan()
                'End If


                'If OCustomerEnt IsNot Nothing Then
                '    If ObjInfoCtl.SMSEnabled = CONST_YES And OCustomerEnt.MobileNo <> "" Then
                '        If MsgBox("Do You Want To Send SMS ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                '            Call SendSalesSMS()
                '        End If
                '    End If
                'End If


                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()

                    txtCustomer.Focus()

                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If

            btnSave.Enabled = True

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Print Click"

    Private Sub btnPrintInvoiceOrigional_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintInvoiceOrigional.Click

        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

        If intSelectedCode <> 0 Then

            bolOrigionalInvoice = True
            bolDuplicateInvoice = False
            bolTripicateInvoice = False
            Call PrintSalesBill()

            If TabControlMain.SelectedTab.TabIndex = 0 Then
                Call ResetHeaderControl()
                Call ResetDetailControl()
                SetToolBarButton(frmMode.Add)
            End If

            bolAddRecord = True
            bolEditRecord = False

        End If

    End Sub
    Private Sub btnPrintInvoiceDuplicate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintInvoiceDuplicate.Click

        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

        If intSelectedCode <> 0 Then

            bolOrigionalInvoice = False
            bolDuplicateInvoice = True
            bolTripicateInvoice = False
            Call PrintSalesBill()

            If TabControlMain.SelectedTab.TabIndex = 0 Then
                Call ResetHeaderControl()
                Call ResetDetailControl()
                SetToolBarButton(frmMode.Add)
            End If

            bolAddRecord = True
            bolEditRecord = False

        End If

    End Sub

    Private Sub btnPrintChallan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintChallan.Click
        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

        If intSelectedCode <> 0 Then

            bolOrigionalInvoice = False
            bolDuplicateInvoice = True

            Call PrintChallan()

        End If
    End Sub
    Private Sub PrintChallan()
        Dim ShowViewer As New frmReportViewer
        Dim strAmountInWord As String
        Dim oGetData As New Business.GetRecordSet
        Dim p As ReportParameter()

        Try

            'intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            dtbReportData = oHeaderData.PrintBill(intSelectedCode, btyEntryType, "Proc_SalesBillPrint")

            If dtbReportData IsNot Nothing Then


                p = New ReportParameter(1) {}
                p(0) = New ReportParameter("OrigionalDuplicate", "Original")

                strAmountInWord = oGetData.AmtInWord(CDbl(dtbReportData(0)("NetAmount")))

                p(1) = New ReportParameter("AmountInWord", strAmountInWord)

                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then

                    Dim report As LocalReport = New LocalReport()

                    'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    '    report.ReportPath = ObjInfoCtl.ReportPath & "aChalan.rdlc"
                    'Else
                    report.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc"
                    'End If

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

                    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "Challan.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "Challan.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "Challan.rdlc"
                        End If
                        'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aChalan.rdlc"
                    Else
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "Challan.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "Chalan.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "Challan.rdlc"
                        End If
                        'If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc") Then
                        '    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc"
                        'Else
                        '    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "WholeSalesChallanDuplicate.rdlc"
                        'End If
                        'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PENDING_WHOLESALE_BILL_SUMMARY", dtbPendingBills))

                    ShowViewer.Show()

                End If

            End If


        Catch ex As Exception

            Call MsgBox(ex.Message)


            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local


            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "aChalan.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aChalan.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "aChalan.rdlc"
                End If


            Else
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "WholeSalesChallanDuplicate.rdlc"
                End If

            End If


            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))


            ShowViewer.Show()

        End Try
    End Sub
    Private Sub PrintHalf()

        Dim ShowViewer As New frmReportViewer
        Dim OSalesHeaderData As New Business.SalesHeader
        Dim OSalesHeaderEnt As New Entities.SalesHeader
        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim p As ReportParameter()
        Dim dtbReportData As New DataTable
        Dim strAmountInWord As String
        Dim oGetData As New Business.GetRecordSet
        Dim totalTax As Double = 0
        Try
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbReportData = OSalesHeaderData.PrintBill(intSelectedCode, CONST_ENTRYTYPE_LEGAL, ObjInfoCtl.ProcedureNameSalesBill)
            Else
                dtbReportData = OSalesHeaderData.PrintBill(intSelectedCode, CONST_ENTRYTYPE_ILLEGAL, ObjInfoCtl.ProcedureNameSalesBill)
            End If




            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String

                'Dim dviewTax As New DataView(dtbTaxRate)


                strCompanyName = dtbReportData(0)("CompanyName")

                p = New ReportParameter(8) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)
                p(1) = New ReportParameter("BillType", "")
                If bolOrigionalInvoice = True Then
                    p(2) = New ReportParameter("OrigionalDuplicate", "Original")
                ElseIf bolTripicateInvoice = True Then
                    p(2) = New ReportParameter("OrigionalDuplicate", "TRIPLICATE")
                Else
                    p(2) = New ReportParameter("OrigionalDuplicate", "Duplicate")
                End If

                p(3) = New ReportParameter("InvoiceType", "")
                p(4) = New ReportParameter("TotalProfitCode", 0)

                strCompanyAddress = dtbReportData(0)("CompanyAddress1") & dtbReportData(0)("CompanyAddress2")
                strCompanyCity = dtbReportData(0)("CompanyCity")
                totalTax = CDbl(dtbReportData(0)("AdditionalVAT")) + CDbl(dtbReportData(0)("VATAmount"))
                strContactDetail = oGetData.AmtInWord(Math.Abs(totalTax))
                strAmountInWord = oGetData.AmtInWord(Math.Abs(CDbl(dtbReportData(0)("NetAmount"))))


                p(5) = New ReportParameter("Address", strCompanyAddress)
                p(6) = New ReportParameter("City", totalTax)
                p(7) = New ReportParameter("ContactDetail", strContactDetail)
                p(8) = New ReportParameter("Amountword", strAmountInWord)

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If dtbReportData.Rows(0)("VatAmount").ToString() = "0" Then
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\IGSThalf.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\rTaxBill.rdlc"

                End If

                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))
                ShowViewer.Show()

                ' End If

            End If


        Catch ex As Exception

            Call MsgBox(ex.Message)


        End Try
    End Sub
    Private Sub PrintBlank()

        Dim ShowViewer As New frmReportViewer
        Dim OSalesHeaderData As New Business.SalesHeader
        Dim OSalesHeaderEnt As New Entities.SalesHeader
        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim p As ReportParameter()
        Dim dtbReportData As New DataTable
        Dim strAmountInWord As String
        Dim oGetData As New Business.GetRecordSet
        Dim totalTax As Double = 0
        Dim dtbTotal As New DataTable


        Try
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbReportData = OSalesHeaderData.PrintBill(intSelectedCode, CONST_ENTRYTYPE_LEGAL, ObjInfoCtl.ProcedureNameSalesBill)
            Else
                dtbReportData = OSalesHeaderData.PrintBill(intSelectedCode, CONST_ENTRYTYPE_ILLEGAL, ObjInfoCtl.ProcedureNameSalesBill)
            End If
            dtbTotal = OSalesHeaderData.PrintSalesBill(intSelectedCode)



            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String

                'Dim dviewTax As New DataView(dtbTaxRate)


                strCompanyName = dtbReportData(0)("CompanyName")

                p = New ReportParameter(8) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)
                p(1) = New ReportParameter("BillType", "")
                If bolOrigionalInvoice = True Then
                    p(2) = New ReportParameter("OrigionalDuplicate", "Original")
                ElseIf bolTripicateInvoice = True Then
                    p(2) = New ReportParameter("OrigionalDuplicate", "TRIPLICATE")
                Else
                    p(2) = New ReportParameter("OrigionalDuplicate", "Duplicate")
                End If

                p(3) = New ReportParameter("InvoiceType", "")
                p(4) = New ReportParameter("TotalProfitCode", 0)

                strCompanyAddress = dtbReportData(0)("CompanyAddress1") & dtbReportData(0)("CompanyAddress2")
                strCompanyCity = dtbReportData(0)("CompanyCity")
                totalTax = CDbl(dtbReportData(0)("AdditionalVAT")) + CDbl(dtbReportData(0)("VATAmount"))
                strContactDetail = oGetData.AmtInWord(Math.Abs(totalTax))
                strAmountInWord = oGetData.AmtInWord(Math.Abs(CDbl(dtbReportData(0)("NetAmount"))))


                p(5) = New ReportParameter("Address", strCompanyAddress)
                p(6) = New ReportParameter("City", totalTax)
                p(7) = New ReportParameter("ContactDetail", strContactDetail)
                p(8) = New ReportParameter("AmountInWord", strAmountInWord)

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local


                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")) Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "blank.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\\blank.rdlc"
                End If
                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")

                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_SalesBillPrint", dtbTotal))
                ShowViewer.Show()

                ' End If

            End If


        Catch ex As Exception

            Call MsgBox(ex.Message)


        End Try
    End Sub
    Private Sub PrintSalesBill()

        Dim ShowViewer As New frmReportViewer
        Dim OSalesHeaderData As New Business.SalesHeader
        Dim OSalesHeaderEnt As New Entities.SalesHeader
        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim p As ReportParameter()
        Dim dtbReportData As New DataTable
        Dim dtbTotal As New DataTable
        Dim strAmountInWord As String
        Dim oGetData As New Business.GetRecordSet

        Try
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbReportData = OSalesHeaderData.PrintBill(intSelectedCode, CONST_ENTRYTYPE_LEGAL, ObjInfoCtl.ProcedureNameSalesBill)
            Else
                dtbReportData = OSalesHeaderData.PrintBill(intSelectedCode, CONST_ENTRYTYPE_ILLEGAL, ObjInfoCtl.ProcedureNameSalesBill)
            End If

            dtbTotal = OSalesHeaderData.PrintSalesBill(intSelectedCode)


            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String
                Dim strInvoiceType As String
                'Dim dviewTax As New DataView(dtbTaxRate)
                Select Case CByte(dtbReportData.Rows(0)("InvoiceType"))
                    Case CONST_INVOICETYPE_RETAIL
                        strInvoiceType = "Retail Invoice"
                    Case CONST_INVOICETYPE_TAX
                        strInvoiceType = "Tax Invoice"
                    Case CONST_INVOICETYPE_SERVICE
                        strInvoiceType = "Service Invoice"
                End Select

                strCompanyName = dtbReportData(0)("CompanyName")

                p = New ReportParameter(8) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)
                If cmbSalesType.SelectedIndex = 1 Then
                    p(1) = New ReportParameter("BillType", "Credit")
                Else
                    p(1) = New ReportParameter("BillType", "Cash")
                End If
                If bolOrigionalInvoice = True Then
                    p(2) = New ReportParameter("OrigionalDuplicate", "Original")
                ElseIf bolTripicateInvoice = True Then
                    p(2) = New ReportParameter("OrigionalDuplicate", "TRIPLICATE")
                Else
                    p(2) = New ReportParameter("OrigionalDuplicate", "Duplicate")
                End If

                p(3) = New ReportParameter("InvoiceType", "")
                p(4) = New ReportParameter("TotalProfitCode", 0)

                strCompanyAddress = dtbReportData(0)("CompanyAddress1") & dtbReportData(0)("CompanyAddress2")
                strCompanyCity = dtbReportData(0)("CompanyCity")
                If dtbReportData.Rows(0)("VatAmount").ToString() <> "0" Then
                    totalTax = CDbl(dtbReportData(0)("AdditionalVAT")) + CDbl(dtbReportData(0)("VATAmount"))
                Else
                    totalTax = CDbl(dtbReportData(0)("CSTAmount"))
                End If
                strAmountInWord = oGetData.AmtInWord(Math.Abs(CDbl(dtbReportData(0)("NetAmount"))))

                strContactDetail = oGetData.AmtInWord(Math.Abs(totalTax))

                p(5) = New ReportParameter("Address", strCompanyAddress)
                p(6) = New ReportParameter("City", totalTax)
                p(7) = New ReportParameter("ContactDetail", strContactDetail)
                p(8) = New ReportParameter("AmountInWord", strAmountInWord)
                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then
                    'Print Directly Start
                    Dim report As LocalReport = New LocalReport()

                    report.ReportPath = "Reports\SalesBill.rdlc"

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
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    Select Case CByte(dtbReportData.Rows(0)("InvoiceType"))
                        Case CONST_INVOICETYPE_RETAIL
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\SalesBillwihtoutGST.rdlc"
                        Case Else
                            If dtbReportData.Rows(0)("VatAmount").ToString() = "0" Then
                                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\IGSTBill.rdlc"
                            Else
                                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\SalesBill.rdlc"
                            End If

                    End Select
                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_SalesBillPrint", dtbTotal))
                    ShowViewer.Show()
                End If
            End If


        Catch ex As Exception

            Call MsgBox(ex.Message)


        End Try
    End Sub


#End Region

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            SetToolBarButton(frmMode.Search)
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try

            dtbSalesEntry = New DataTable

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbSalesEntry = oHeaderData.SelectAllWholeSalesRecordLegal(ObjInfoCtl.YearCode, ObjInfoCtl.datYearStartDate, ObjInfoCtl.datYearEndDate, ObjInfoCtl.CompanyCode, ObjInfoCtl.ShowCompanyWiseMasters)
            Else
                dtbSalesEntry = oHeaderData.SelectAllWholeSalesRecordIllegal(ObjInfoCtl.YearCode, ObjInfoCtl.datYearStartDate, ObjInfoCtl.datYearEndDate, ObjInfoCtl.CompanyCode, ObjInfoCtl.ShowCompanyWiseMasters)
            End If

            myDataView = New DataView(dtbSalesEntry)

            dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbSalesEntry.Columns("Code").ToString
            dgSearch.Columns(Cons_Grid_Search_BillDate).DataPropertyName = dtbSalesEntry.Columns("DocumentDate").ToString
            dgSearch.Columns(Cons_Grid_Search_BillNo).DataPropertyName = dtbSalesEntry.Columns("DocumentNo").ToString
            dgSearch.Columns(Cons_Grid_Search_CustomerName).DataPropertyName = dtbSalesEntry.Columns("CustomerName").ToString
            dgSearch.Columns(Cons_Grid_Search_SalesType).DataPropertyName = dtbSalesEntry.Columns("SalesType").ToString
            dgSearch.Columns(Cons_Grid_Search_InvoiceType).DataPropertyName = dtbSalesEntry.Columns("InvoiceType").ToString
            dgSearch.Columns(Cons_Grid_Search_NetAmount).DataPropertyName = dtbSalesEntry.Columns("NetAmount").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ResetSearchControl()
        txtSearchBillNo.Enabled = True
        txtSearchCustomer.Enabled = True

        txtSearchSalesType.Enabled = True
        txtSearchInvoiceType.Enabled = True
        txtSearchDate.Enabled = True
        txtSearchNetAmount.Enabled = True


        txtSearchBillNo.Text = ""

        txtSearchSalesType.Text = ""
        txtSearchInvoiceType.Text = ""
        txtSearchCustomer.Text = ""
        txtSearchDate.Text = ""
        txtSearchNetAmount.Text = ""


    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
        Call ResetSearchControl()
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)
        End If
    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick

        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)

        If intSelectedCode > 0 Then
            bolAddRecord = False
            bolEditRecord = True
            Call GetRecordDetail(intSelectedCode)
            TabControlMain.SelectTab(0)
            SetToolBarButton(frmMode.Edit)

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
        Dim Tax As Double
        Dim SPCess As Double
        Dim IGST As Double
        Dim dt As New DataTable
        Dim finalTotal As Double
        finalTotal = 0
        If txtItem.Text <> "" Then

            If Val(txtQuantity.Text) = 0 Then
                MsgBox("Quantity Can Not Be Zero...", MsgBoxStyle.OkOnly, "Quantity Required.")
                txtQuantity.Focus()
                Exit Sub
            End If

            dgSales.Rows.Add(1)

            intRowPosition = dgSales.Rows.Count - 1

            dblItemAmount = CDbl(txtRate.Text) * CDbl(txtQuantity.Text)

            dblProfitAmount = Math.Round(dblItemAmount - CDbl(dblItemCostPrice * CDbl(txtQuantity.Text)), 2)

            dgSales.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = GridRowStatus.Add
            dgSales.Item(Cons_Grid_Detail_SequenceNo, intRowPosition).Value = dgSales.RowCount

            dgSales.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0

            If bolEditRecord Then
                dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
            Else
                dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
            End If

            dgSales.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = intItemCode
            dgSales.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = IIf(bolWithoutStockItem, 0, txtItem.Tag)
            dgSales.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = txtItem.Text

            dgSales.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = Format(CDbl(txtQuantity.Text), "#0.00")
            dgSales.Item(Cons_Grid_Detail_Disc, intRowPosition).Value = txtDisc.Text
            dgSales.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = strItemUOM

            If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                dblVATPercentage = dblVATPercentage * 2
                If txtDisc.Text <> "" Then
                    Tax = Format(CDbl((txtAmount.Text - CDbl(txtDisc.Text)) * dblVATPercentage / (dblVATPercentage + 100)), "#0.00")
                    IGST = CDbl((txtAmount.Text) - CDbl(txtDisc.Text)) * dblIGSTPercentage * 0.01
                Else
                    Tax = Format(CDbl((txtAmount.Text * dblVATPercentage) / (100 + dblVATPercentage)), "#0.00")
                    IGST = CDbl(txtAmount.Text) * dblIGSTPercentage / (100 + dblIGSTPercentage)
                End If
                'SPCess = txtQuantity.Text * dblSPCessPercentage

                '  dblActualRate = dblItemAmount - (dblItemAmount * (dblVATPercentage + dblAdditionalVATPercentage) / 100)

                dgSales.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = dblVATPercentage
                dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = Tax
                dgSales.Item(Cons_Grid_Detail_IGST, intRowPosition).Value = IGST
                dgSales.Item(Cons_Grid_Detail_IGSTPercentage, intRowPosition).Value = dblIGSTPercentage
                dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(CDbl(txtRate.Text), "#0.00")
                dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = Format(CDbl(txtAmount.Text), "#0.00")

            Else
                dblItemDiscountPercentage = 100 - ((100 / (100 + dblVATPercentage)) * 100)
                dblItemDiscountAmount = dblItemDiscountPercentage * Format(CDbl(txtRate.Text), "#0.00") * 0.01 * CDbl(txtQuantity.Text)
                dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = 0
                dgSales.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = 0
                dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(CDbl(txtRate.Text), "#0.000")
                dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = Format(CDbl(txtAmount.Text), "#0.00")
            End If

            dblActualRate = dblItemAmount
            If chkReturnItem.Checked = False Then
                dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = 0
            Else
                dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = 1
                dgSales.Rows(intRowPosition).DefaultCellStyle.ForeColor = Drawing.Color.Red
            End If


            dgSales.FirstDisplayedScrollingRowIndex = dgSales.RowCount - 1

            If Not bolWithoutStockItem Then
                objDBError = oDetailData.InsertTempSalesItemRecord(txtItem.Tag, ObjInfoCtl.UserCode, CDbl(txtQuantity.Text))
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Add", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If


            Call CalculateNetBillAmount(True)
            Call ResetDetailControl()

            txtItem.Focus()


        Else
            MsgBox("Please Enter Item...", MsgBoxStyle.OkOnly, "Item Required.")
            txtItem.Focus()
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

                Call CalculateNetBillAmount(True)

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#End Region

#Region " Bill Date Value Change "

    'Private Sub dtpBillDate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
    '    If Not bolFormLoad Then

    '        If bolAddRecord Then
    '            If ObjInfoCtl.AllowUserBackDatedEntry = CONST_NO Then
    '                If CDate(dtpBillDate.Text) < Date.Today Then
    '                    Call MsgBox("Back Dated Entry Prohibited...!", MsgBoxStyle.Critical, Me.Text)
    '                    dtpBillDate.Text = Format(Date.Today, "dd/MM/yyyy")
    '                    dtpBillDate.Focus()
    '                End If
    '            End If
    '        End If

    '    End If

    'End Sub

#End Region

#Region " Combo Selected Index Change "

    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If Not bolFormLoad Then
            Call GetDefaultVoucherTypeDetail()
        End If
    End Sub

    Private Sub cmbInvoiceType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not bolFormLoad Then
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                Call GetDefaultVoucherTypeDetail()
            End If
            Call CalculateNetBillAmount(False)
        Else
            Call CalculateNetBillAmount(False)
        End If
    End Sub

    Private Sub cmbTaxType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not bolFormLoad Then
            If dgSales.RowCount > 0 Then
                Call ChangeTaxTypeEffectToRecords()
            End If
        End If
    End Sub

    Private Sub ChangeTaxTypeEffectToRecords()
        Try

            For IntX As Integer = 0 To dgSales.RowCount - 1
                dblRate = dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value


                dblItemDiscountPercentage = 0
                dblItemDiscountAmount = 0

                'dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value = Format(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value - Math.Round(dblRate * dblItemDiscountPercentage * 0.01, 2), "#0.00")
                dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value = Format(CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value), "#0.00")

                dblItemAmount = dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value

            Next

            txtFinalDiscount.Text = 0
            txtFinalDiscountPercentage.Text = 0

            Call CalculateNetBillAmount(True)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cmbSalesType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbSalesType.SelectedIndexChanged
        If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CREDIT Then
            dtpDueDate.Enabled = True
        Else
            txtReceivedAmount.Text = Format(txtNetBillAmount.Text, "#0.00")
            txtOutStandingAmount.Text = Format(0, "#0.00")
            dtpDueDate.Enabled = False
            dtpDueDate.Text = CDate(dtpBillDate.Text)
        End If
    End Sub


#End Region

#Region " Refresh Button Click Event "

    'Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click
    '    If bolCustomerHelp Then

    '        Call btnCustomerHelp_Click(sender, e)


    '    ElseIf bolSalesManHelp Then
    '        dtbSalesMan = OSalesManData.SelectRecordForHelp()
    '        Call btnSalesmanHelp_Click(sender, e)


    '    End If
    'End Sub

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

#Region " Grid Cell Click "


    Private Sub dgSales_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellClick

        Dim dblCostRate As Double

        Try


            'If dgSales.RowCount > 0 Then

            '    oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)


            '    If oTagItemEnt IsNot Nothing Then
            '        dblCostRate = oTagItemEnt.CostPrice

            '        oItemEnt = oItemData.SelectSingleRecord(oTagItemEnt.ItemCode)
            '        If oItemEnt IsNot Nothing Then
            '            oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
            '            If oItemCategoryEnt IsNot Nothing Then
            '                oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
            '                If oUOMEnt IsNot Nothing Then
            '                    btyCalculatorRequired = oUOMEnt.CalculatorRequired
            '                Else
            '                    btyCalculatorRequired = 0
            '                End If
            '            Else
            '                btyCalculatorRequired = 0
            '            End If
            '        Else
            '            btyCalculatorRequired = 0
            '        End If

            '    Else
            '        dblCostRate = 0
            '    End If

            '    If e.ColumnIndex = Cons_Grid_Detail_Quantity Then

            '        grpNormalCalculator.Text = "Change Quantity"
            '        grpNormalCalculator.Visible = True
            '        grpNormalCalculator.BringToFront()

            '        txtCalculatorValue.Text = CInt(dgSales.Item(Cons_Grid_Detail_Quantity, dgSales.CurrentRow.Index).Value)
            '          txtCalculatorValue.Focus()

            '    ElseIf e.ColumnIndex = Cons_Grid_Detail_Rate Then

            '        'oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)
            '        grpNormalCalculator.Text = "Change Net Rate"
            '        grpNormalCalculator.Visible = True
            '        grpNormalCalculator.BringToFront()
            '        txtCalculatorValue.Text = CInt(dgSales.Item(Cons_Grid_Detail_Rate, dgSales.CurrentRow.Index).Value)
            '        txtCalculatorValue.Tag = dblCostRate
            '        txtCalculatorValue.Focus()

            '    ElseIf e.ColumnIndex = Cons_Grid_Detail_RecordDelete Then
            '        Call btnDetailDelete_Click(sender, e)

            '    ElseIf e.ColumnIndex = Cons_Grid_Detail_AddNotes Then
            '        'Call btnDetailDelete_Click(sender, e)
            '        txtItemNotes.Visible = True
            '        txtItemNotes.Text = dgSales.Item(Cons_Grid_Detail_ItemNotesCode, dgSales.CurrentRow.Index).Value
            '        txtItemNotes.Focus()
            '    End If

            'End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged

        If Not bolFormLoad Then

            If pnlHelpGrid.Visible = False Then
                If bolHelpCloseByEscape Then

                    If bolCustomerHelp Then
                        txtCustomer.Text = ""
                        txtCustomer.Focus()
                    ElseIf bolTransportHelp Then
                        txtTransport.Text = ""
                        txtTransport.Focus()
                    ElseIf bolSalesHistory Then
                        txtItem.Text = ""
                        txtItem.Focus()
                    ElseIf bolTagItemHelp Then
                        txtItem.Text = ""
                        txtItem.Focus()
                    ElseIf bolAgentHelp Then
                        txtAgent.Text = ""
                        txtAgent.Focus()
                    End If
                End If
            Else
                bolHelpCloseByEscape = True
            End If
        End If
    End Sub

#Region " BarCode Validated "

    Private Sub txtItem_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyUp

        If e.KeyCode <> Keys.Tab And txtItem.Text <> "" Then

            If cmbItemSearchBy.SelectedIndex = WholeSalesItemSearchBy.None Then
                Call btnWithoutStockItemHelp_Click(sender, e)
            Else

                If chkReturnItem.Checked = False Then
                    dtbTagItem = oTagItemData.SelectAllForSalesRecord(ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)
                    'Else
                    '    dtbTagItem = oTagItemData.SelectRetailSoldItemHelp(ObjInfoCtl.CompanyWiseSellItem, txtCustomer.Tag)
                End If


                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCustomerHelp = False
                bolTagItemHelp = True

                bolSalesHistory = False
                bolReturnItemHelp = False
                bolWithoutStockItem = False
                bolAgentHelp = False
                bolTransportHelp = False
                bolSizeHelp = False
                bolColorHelp = False
                bolLotNoHelp = False
                bolItemNotesHelp = False
                bolJobOrderHelp = False

                SearchGrid.txtSearch.Text = ""
                SearchGrid.dtTable = dtbTagItem
                If cmbItemSearchBy.SelectedIndex = WholeSalesItemSearchBy.ItemNme Then
                    SearchGrid.HelpField = "ItemName"
                ElseIf cmbItemSearchBy.SelectedIndex = WholeSalesItemSearchBy.Barcode Then
                    SearchGrid.HelpField = "BarCode"
                ElseIf cmbItemSearchBy.SelectedIndex = WholeSalesItemSearchBy.DesignNo Then
                    SearchGrid.HelpField = "DesignNo"
                ElseIf cmbItemSearchBy.SelectedIndex = WholeSalesItemSearchBy.LotNo Then
                    SearchGrid.HelpField = "LotNo"
                End If

                SearchGrid.LoadDataTableData = True
                SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False
                SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ITEMCODE).Visible = False

                SearchGrid.txtSearch.Text = txtItem.Text
                SearchGrid.txtSearch.Focus()

                lblHelpName.Text = "Item Help"
                lblInstruction.Text = "Press F7 To Add New Master Record"

            End If

        ElseIf e.KeyCode = Keys.Escape Then
            'txtSalesMan.Focus()
        End If

    End Sub

    Private Sub GetSelectedItemDetail()

        Dim dtbBarCodeItem As DataTable

        Try

            If txtItem.Text <> "" Then
                '

                If chkReturnItem.Checked Then
                    dtbBarCodeItem = oTagItemData.GetBarCodeWiseReturnItem(oTagItemEnt.BarCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue, txtCustomer.Tag)
                Else

                    dtbBarCodeItem = oTagItemData.GetBarCodeWiseItem(oTagItemEnt.BarCode, CDate(dtpBillDate.Text), ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)

                End If



                If dtbBarCodeItem.Rows.Count > 0 Then

                    txtItem.Tag = dtbBarCodeItem.Rows(0)("TagItemCode")

                    If btyEntryType = CONST_ENTRYTYPE_LEGAL AndAlso cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                        If Not bolIsOutStateCustomer Then
                            dblVATPercentage = dtbBarCodeItem.Rows(0)("VATPercentage")
                            dblAdditionalVATPercentage = dtbBarCodeItem.Rows(0)("AddVATPercentage")
                            dblIGSTPercentage = 0
                        Else
                            dblVATPercentage = 0
                            dblAdditionalVATPercentage = 0
                            dblIGSTPercentage = dtbBarCodeItem.Rows(0)("CSTPercentage")
                        End If

                    ElseIf btyEntryType = CONST_ENTRYTYPE_ILLEGAL AndAlso cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then

                        If Not bolIsOutStateCustomer Then
                            dblVATPercentage = dtbBarCodeItem.Rows(0)("VATPercentage")
                            dblAdditionalVATPercentage = dtbBarCodeItem.Rows(0)("AddVATPercentage")
                            dblIGSTPercentage = 0
                        Else
                            dblVATPercentage = 0
                            dblAdditionalVATPercentage = 0
                            dblIGSTPercentage = dtbBarCodeItem.Rows(0)("CSTPercentage")
                        End If
                    Else
                        dblVATPercentage = 0
                        dblAdditionalVATPercentage = 0
                        dblIGSTPercentage = 0
                    End If


                    strItemName = dtbBarCodeItem.Rows(0)("ItemName")
                    strBarCode = dtbBarCodeItem.Rows(0)("BarCode")
                    dblItemOrigionalQuantity = dtbBarCodeItem.Rows(0)("Quantity")

                    lblStockQuantity.Text = dblItemOrigionalQuantity
                    dblRate = dtbBarCodeItem.Rows(0)("WholeSalesRate")


                    dblItemDiscountPercentage = dtbBarCodeItem.Rows(0)("DiscountPercentage")
                    dblItemDiscountAmount = dtbBarCodeItem.Rows(0)("DiscountPercentage") * dblRate / 100
                    dblNetRate = dblRate - dblItemDiscountAmount

                    dblItemCostPrice = dtbBarCodeItem.Rows(0)("CostRate")

                    intSalesHistoryItemCode = dtbBarCodeItem.Rows(0)("ItemCode")

                    strItemUOM = dtbBarCodeItem.Rows(0)("UOM")
                    dblQuantity = dtbBarCodeItem.Rows(0)("MinSellQuantity")
                    btyStockType = dtbBarCodeItem.Rows(0)("StockEntryType")
                    btyIsReturnItem = IIf(chkReturnItem.Checked, 1, 0)
                Else
                    Call ResetDetailControl()

                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Update Sales Detail Grid Record "

    Private Sub UpdateSalesDetail(ByVal intColumnIndex As Integer)

        Dim dblChangeQuantity As Double
        Dim dblChangeRate As Double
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

            'If oTagItemEnt Is Nothing Then
            '    oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, intChangeRowNumber).Value)
            'End If

            If oTagItemEnt IsNot Nothing Then
                dblItemCostPrice = oTagItemEnt.CostPrice
                dblItemSellRate = oTagItemEnt.SellRate
            Else
                dblItemCostPrice = 0
                dblItemSellRate = 0
            End If

            Select Case intColumnIndex

                Case Cons_Grid_Detail_Quantity

                    dblChangeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    dblChangeDiscountPercentage = 100 * dblChangeDiscountAmount / CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    dblChangeRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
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

                Case Cons_Grid_Detail_Rate

                    dblChangeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    dblChangeRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)

                    dblChangeDiscountAmount = Math.Round(dblChangeRate * dblChangeDiscountPercentage * 0.01, 2)

                    dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value = dblChangeRate
                    dblChangeNetRate = Math.Round(dblChangeRate - (dblChangeDiscountAmount / dblChangeQuantity), 2)
                    dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value = dblChangeNetRate

                    dblChangeNetAmount = Math.Round(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value * dblChangeQuantity, 2)


            End Select

            'If btyCalculatorRequired = CONST_NO Then
            '    dgSales.Item(Cons_Grid_Detail_PCs, intChangeRowNumber).Value = dblChangeQuantity
            'End If

            dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value = dblChangeNetAmount
            dblItemAmount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value)
            dblActualRate = dblItemAmount
            If bolEditRecord Then
                If dgSales.Item(Cons_Grid_Detail_RowStatus, intChangeRowNumber).Value <> GridRowStatus.Add Then
                    dgSales.Item(Cons_Grid_Detail_RowStatus, intChangeRowNumber).Value = GridRowStatus.Edit
                End If
            End If

            dgSales.RefreshEdit()

            Call CalculateNetBillAmount(True)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Number Calculator Button And Text Box Click Events "

    Private Sub txtCalculatorValue_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCalculatorValue.KeyDown

        If e.KeyCode = Keys.Enter Then

            If Val(txtCalculatorValue.Text) > 0 Then
                Select Case dgSales.CurrentCell.ColumnIndex
                    Case Cons_Grid_Detail_Quantity
                        dgSales.Item(Cons_Grid_Detail_Quantity, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")


                    Case Cons_Grid_Detail_Rate

                        dgSales.Item(Cons_Grid_Detail_Rate, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")

                End Select

                grpNormalCalculator.Visible = False
                grpNormalCalculator.SendToBack()

                Call UpdateSalesDetail(dgSales.CurrentCell.ColumnIndex)

                txtItem.Focus()

            End If
        Else
            txtCalculatorValue.Focus()
        End If

    End Sub

    Private Sub btnNumCalRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNumCalRefresh.Click
        txtCalculatorValue.Text = ""
        txtCalculatorValue.Focus()
    End Sub

    Private Sub btnNumCalOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNumCalOk.Click

        If Val(txtCalculatorValue.Text) > 0 Then

            Select Case dgSales.CurrentCell.ColumnIndex
                Case Cons_Grid_Detail_Quantity
                    If Val(txtCalculatorValue.Text) > Val(txtCalculatorValue.Tag) Then
                        If MsgBox("Quantity Not More Than " & txtCalculatorValue.Tag & vbCrLf & "Do You Want To Continue ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                            txtCalculatorValue.Text = ""
                            txtCalculatorValue.Focus()
                            Exit Sub
                        End If
                    End If
                    dgSales.Item(Cons_Grid_Detail_Quantity, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")

                Case Cons_Grid_Detail_Rate

                    dgSales.Item(Cons_Grid_Detail_Rate, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")

            End Select

            grpNormalCalculator.Visible = False
            grpNormalCalculator.SendToBack()

            Call UpdateSalesDetail(dgSales.CurrentCell.ColumnIndex)

            txtItem.Focus()
        End If
    End Sub

    Private Sub btnNumCalClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNumCalClose.Click
        grpNormalCalculator.Visible = False
        grpNormalCalculator.SendToBack()
    End Sub

    Private Sub btnNum1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum1.Click
        txtCalculatorValue.Text &= "1"
    End Sub
    Private Sub btnNum2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum2.Click
        txtCalculatorValue.Text &= "2"
    End Sub
    Private Sub btnNum3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum3.Click
        txtCalculatorValue.Text &= "3"
    End Sub
    Private Sub btnNum4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum4.Click
        txtCalculatorValue.Text &= "4"
    End Sub
    Private Sub btnNum5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum5.Click
        txtCalculatorValue.Text &= "5"
    End Sub
    Private Sub btnNum6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum6.Click
        txtCalculatorValue.Text &= "6"
    End Sub
    Private Sub btnNum7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum7.Click
        txtCalculatorValue.Text &= "7"
    End Sub
    Private Sub btnNum8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum8.Click
        txtCalculatorValue.Text &= "8"
    End Sub
    Private Sub btnNum9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum9.Click
        txtCalculatorValue.Text &= "9"
    End Sub
    Private Sub btnNum0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNum0.Click
        txtCalculatorValue.Text &= "0"
    End Sub

    Private Sub btnNumDecimal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNumDecimal.Click
        txtCalculatorValue.Text &= "."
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

    Private Sub txtQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.Validated
        If Not bolWithoutStockItem Then

            If (Val(txtQuantity.Text) > Val(lblStockQuantity.Text)) Then
                If MsgBox("Quantity Not In Stock.. Continue ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                    MsgBox("Quantity Not More than current Stock..!")
                    txtQuantity.Text = ""
                    txtQuantity.Focus()
                Else
                    If Val(txtQuantity.Text) > 0 Then
                        txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
                    End If
                End If

            Else
                If Val(txtQuantity.Text) > 0 Then
                    txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")

                End If
            End If
        Else
            If Val(txtQuantity.Text) > 0 Then
                txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
                '    txtPcs.Text = txtQuantity.Text
            End If
        End If


    End Sub



    Private Sub txtFinalDiscountPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscountPercentage.Validated
        If Val(txtFinalDiscountPercentage.Text) > 0 Then
            txtFinalDiscount.Text = Format(Math.Round(CDbl(txtGrossAmount.Text) * CDbl(txtFinalDiscountPercentage.Text) * 0.01, 2), "#0.00")
        Else
            txtFinalDiscount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(True)

    End Sub
    Private Sub txtFinalDiscount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscount.Validated
        If Val(txtFinalDiscount.Text) > 0 Then
            txtFinalDiscount.Text = Format(CDbl(txtFinalDiscount.Text), "#0.00")
        Else
            txtFinalDiscount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(True)

    End Sub

    Private Sub txtFreightAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFreightAmount.Validated
        Call CalculateNetBillAmount(False)
        txtFreightAmount.Text = Format(Val(txtFreightAmount.Text), "#0.00")
    End Sub

    Private Sub txtRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRate.Validated
        'txtDisc.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text) * CDbl(txtDiscountPercentage.Text) * 0.01, "#0.00")
        txtAmount.Text = Format(CDbl(txtRate.Text) * CDbl(txtQuantity.Text), "#0.00")
        txtRate.Text = Format(CDbl(txtRate.Text), "#0.00")
        txtDisc.Focus()

    End Sub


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

            If MsgBox("Do You Want To Change Challan No ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                txtEstimate.Text = txtDocumentNo.Text
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtGrossAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGrossAmount.LostFocus
        txtGrossAmount.Text = Format(CDbl(txtGrossAmount.Text), "#0.00")
        Call CalculateNetBillAmount(False)
    End Sub




    Private Sub cmbCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbCompany.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbInvoiceType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbSalesType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbSalesType.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbTaxType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub btnShowAddress_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowAddress.Click
        If txtCustomer.Tag <> 0 Then
            If OCustomerEnt IsNot Nothing Then
                Dim strAddress As String
                strAddress = OCustomerEnt.Address1 & vbCrLf & OCustomerEnt.Address2
                If OCustomerCityEnt IsNot Nothing Then
                    strAddress = strAddress & OCustomerCityEnt.Name & " - " & OCustomerEnt.PinCode
                End If
                Call MsgBox(strAddress, MsgBoxStyle.Information, "Customer Address")
                txtEstimate.Focus()
            End If
        Else
            dtpBillDate.Focus()
        End If

    End Sub

    Private Sub txtReceivedAmount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtReceivedAmount.KeyUp

        If Val(txtReceivedAmount.Text) <> 0 Then
            txtOutStandingAmount.Text = Format(CDbl(txtNetBillAmount.Text) - CDbl(txtReceivedAmount.Text), "#0.00")
        Else
            txtReceivedAmount.Text = Format(0, "#0.00")
            txtOutStandingAmount.Text = Format(CDbl(txtNetBillAmount.Text), "#0.00")
        End If
    End Sub

    Private Sub txtReceivedAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReceivedAmount.Validated
        If Val(txtReceivedAmount.Text) <> 0 Then
            txtReceivedAmount.Text = Format(CDbl(txtReceivedAmount.Text), "#0.00")
        Else
            txtReceivedAmount.Text = Format(0, "#0.00")
        End If
    End Sub

    Private Sub dgSales_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgSales.KeyDown
        If e.KeyCode = Keys.Delete Then
            Me.btnDetailDelete_Click(sender, e)
        End If
    End Sub

    Private Sub txtAddVATPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtVATPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtCSTPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub btnExtraFieldSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExtraFieldSave.Click
        Dim dblAddAmount As Double

        For intLoop As Integer = 0 To dgExtraFields.RowCount - 1
            dblAddAmount += dgExtraFields.Item(CONST_UDF_FIELD_AMOUNT, intLoop).Value
        Next
        txtAdditionalAmount.Text = Format(dblAddAmount, "#0.00")
        If dblAddAmount > 0 Then
            Call CalculateNetBillAmount(False)
        End If

        grpExtraFields.Visible = False
        grpExtraFields.SendToBack()
    End Sub

    Private Sub btnExtraFields_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        grpExtraFields.Visible = True
        grpExtraFields.BringToFront()
        If bolAddRecord Then
            Call FillExtraFieldGrid()
        End If

    End Sub
    Private Sub FillExtraFieldGrid()

        Try

            If dgExtraFields.RowCount = 0 Then

                dtbExtraField = oUDFTemplateDetail.SelectAllRecord(cmbCompany.SelectedValue, UDFEntryTemplate.WhoeSales)

                If dtbExtraField.Rows.Count > 0 Then

                    dgExtraFields.Columns(CONST_UDF_CODE).DataPropertyName = 0
                    dgExtraFields.Columns(CONST_UDF_FIELD_CODE).DataPropertyName = dtbExtraField.Columns("FieldCode").ToString
                    dgExtraFields.Columns(CONST_UDF_FIELD_NAME).DataPropertyName = dtbExtraField.Columns("FieldName").ToString
                    dgExtraFields.Columns(CONST_UDF_FIELD_VALUE).DataPropertyName = dtbExtraField.Columns("FieldName").ToString
                    dgExtraFields.Columns(CONST_UDF_FIELD_AMOUNT).DataPropertyName = dtbExtraField.Columns("FieldName").ToString

                    For intUDFFields As Integer = 0 To dtbExtraField.Rows.Count - 1

                        dgExtraFields.Rows.Add(0, _
                                                dtbExtraField.Rows(intUDFFields)("FieldCode"), _
                                                dtbExtraField.Rows(intUDFFields)("FieldName"), _
                                                "", _
                                                0 _
                                                )

                    Next
                End If

            End If

            dgExtraFields.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        'intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

        'If intSelectedCode <> 0 Then

        '    bolOrigionalInvoice = True
        '    bolDuplicateInvoice = False

        '    Call PrintSalesBill()

        '    If TabControlMain.SelectedTab.TabIndex = 0 Then
        '        Call ResetHeaderControl()
        '        Call ResetDetailControl()
        '        SetToolBarButton(frmMode.Add)
        '    End If

        '    bolAddRecord = True
        '    bolEditRecord = False

        'End If

    End Sub

    Private Sub txtAdditionalAmount_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAdditionalAmount.Validated
        Try
            If Val(txtAdditionalAmount.Text) <> 0 Then
                Call CalculateNetBillAmount(False)
                txtAdditionalAmount.Text = Format(Val(txtAdditionalAmount.Text), "#0.00")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dtpBillDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpBillDate.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtDocumentNo.Focus()
        End If
    End Sub

    Private Sub txtDisc_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDisc.Validated
        If Val(txtDisc.Text) > 0 Then
            txtDisc.Text = Format(CDbl(txtDisc.Text), "#0.00")
            txtAmount.Text = Format((CDbl(txtQuantity.Text) * Val(txtRate.Text)) - Val(txtDisc.Text), "#0.00")
        End If
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = True
                bolDuplicateInvoice = False

                Call PrintBlank()

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtFreightPercentage_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFreightPercentage.Validated
        If Val(txtFreightPercentage.Text) > 0 Then
            txtFreightAmount.Text = Format(Math.Round(CDbl(txtGrossAmount.Text) * CDbl(txtFreightPercentage.Text) * 0.01, 2), "#0.00")
        Else
            txtFreightAmount.Text = Format(0, "#0.00")
        End If
        Call CalculateNetBillAmount(True)

    End Sub

    Private Sub OriginalToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = True
                bolDuplicateInvoice = False

                Call PrintBlank()

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DuplicateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = False
                bolDuplicateInvoice = True

                Call PrintBlank()

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = False
                bolDuplicateInvoice = False
                bolTripicateInvoice = True
                Call PrintSalesBill()

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TriplicateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = False
                bolDuplicateInvoice = False
                bolTripicateInvoice = True
                Call PrintBlank()

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub WithoutGSTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WithoutGSTToolStripMenuItem.Click

        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

        If intSelectedCode <> 0 Then

            bolOrigionalInvoice = False
            bolDuplicateInvoice = True

            Call PrintSalesBill()

            If TabControlMain.SelectedTab.TabIndex = 0 Then
                Call ResetHeaderControl()
                Call ResetDetailControl()
                SetToolBarButton(frmMode.Add)
            End If

            bolAddRecord = True
            bolEditRecord = False

        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim tra As New frmAgent
        tra.Show()
    End Sub

    Private Sub ToolStripMenuItem4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = True
                bolDuplicateInvoice = False
                bolTripicateInvoice = False
                Call PrintHalf()

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ToolStripMenuItem5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = False
                bolDuplicateInvoice = True
                bolTripicateInvoice = False
                Call PrintHalf()

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ToolStripMenuItem6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = False
                bolDuplicateInvoice = False
                bolTripicateInvoice = True
                Call PrintHalf()

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try
    End Sub
End Class