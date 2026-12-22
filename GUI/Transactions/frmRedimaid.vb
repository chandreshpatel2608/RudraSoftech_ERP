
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

Public Class frmRedimaid

    Inherits frmParent

    Dim _drillDownCode As Integer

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
    Private Const Cons_Grid_Detail_BarCode As Byte = 6
    Private Const Cons_Grid_Detail_ItemName As Byte = 7

    Private Const Cons_Grid_Detail_DesignCode As Byte = 8
    Private Const Cons_Grid_Detail_DesignName As Byte = 9
    Private Const Cons_Grid_Detail_SizeCode As Byte = 10
    Private Const Cons_Grid_Detail_SizeName As Byte = 11
    Private Const Cons_Grid_Detail_ColorCode As Byte = 12
    Private Const Cons_Grid_Detail_ColorName As Byte = 13
    Private Const Cons_Grid_Detail_LotNoCode As Byte = 14
    Private Const Cons_Grid_Detail_LotNoName As Byte = 15

    Private Const Cons_Grid_Detail_Quantity As Byte = 16
    Private Const Cons_Grid_Detail_UOM As Byte = 17
    Private Const Cons_Grid_Detail_PCs As Byte = 18
    Private Const Cons_Grid_Detail_Rate As Byte = 19
    Private Const Cons_Grid_Detail_LessPercentage As Byte = 20
    Private Const Cons_Grid_Detail_LessAmount As Byte = 21
    Private Const Cons_Grid_Detail_NetRate As Byte = 22
    Private Const Cons_Grid_Detail_VATPercentage As Byte = 23
    Private Const Cons_Grid_Detail_VATAmount As Byte = 24
    Private Const Cons_Grid_Detail_AddVATPercentage As Byte = 25
    Private Const Cons_Grid_Detail_AddVATAmount As Byte = 26

    Private Const Cons_Grid_Detail_CSTPercentage As Byte = 27
    Private Const Cons_Grid_Detail_CSTAmount As Byte = 28

    Private Const Cons_Grid_Detail_Amount As Byte = 29
    Private Const Cons_Grid_Detail_ProfitAmount As Byte = 30
    Private Const Cons_Grid_Detail_AddCharges As Byte = 31
    Private Const Cons_Grid_Detail_ItemNotesCode As Byte = 32
    Private Const Cons_Grid_Detail_QuantityDescription As Byte = 33
    Private Const Cons_Grid_Detail_OrigionalQuantity As Byte = 34
    Private Const Cons_Grid_Detail_StockType As Byte = 35
    Private Const Cons_Grid_Detail_ItemImage As Byte = 36
    Private Const Cons_Grid_Detail_RecordDelete As Byte = 37
    Private Const Cons_Grid_Detail_AddNotes As Byte = 38
    Private Const Cons_Grid_Detail_IsReturnItem As Byte = 39
    Private Const Cons_Grid_Detail_FreeQuantity As Byte = 40
    Private Const Cons_Grid_Detail_JobOrderDetailCode As Byte = 41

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
    Dim bolSalesManHelp As Boolean = False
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
    Dim dblCSTPercentage As Double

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

    Dim bolDocumentNoChange As Boolean = False

    Dim oTaxDetail As New Business.TaxDetail

#End Region

#Region " Form_Load "

    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then

            Me.BackColor = Drawing.Color.LightSteelBlue

            Me.tabEntry.BackColor = Drawing.Color.LightSteelBlue
            Me.tabSearch.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlEntry.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlSearch.BackColor = Drawing.Color.LightSteelBlue
            Me.grpBillSummary.BackColor = Drawing.Color.LightSteelBlue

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


    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try


            ps = New Printing.PrinterSettings

            If ObjInfoCtl.CRMEnable Then
                btnExtraFields.Visible = True
            Else
                btnExtraFields.Visible = False
            End If

            dtbCompany = oCompanyData.SelectAllRecord()
            If dtbCompany.Rows.Count > 0 Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                    .SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If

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


            ElseIf bolItemNotesHelp Then

                frmMaster = New frmItemNotes
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbItemNotes = oItemNotes.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbItemNotes
                    SearchGrid.HelpField = "Notes"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Iten Notes Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolAgentHelp Then

                frmMaster = New frmAgent
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbAgent = OAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbAgent
                    SearchGrid.HelpField = "AgentName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Agent Help"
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

                    dtbTagItem = oTagItemData.SelectAllForSalesRecord(ObjInfoCtl.CompanyWiseSellItem, ObjInfoCtl.CompanyCode)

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

            ElseIf bolSizeHelp Then
                frmMaster = New frmSize
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbSize
                    SearchGrid.HelpField = "SizeName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Size Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"
                End If

            ElseIf bolColorHelp Then
                frmMaster = New frmColor
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbColor
                    SearchGrid.HelpField = "ColorName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Color Help"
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


            .cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX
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



            .txtSalesMan.Tag = 0
            .txtSalesMan.Text = ""

            .txtAgent.Tag = 0
            .txtAgent.Text = ""

            .txtTransport.Tag = 0
            .txtTransport.Text = ""

            .txtLRNo.Text = ""

            .txtFinalDiscount.Text = Format(0, "#0.00")
            .txtFinalDiscountPercentage.Text = Format(0, "#0.00")
            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtSalesReturnAmount.Text = Format(0, "#0.00")


            .txtServiceTaxPercentage.Text = Format(0, "#0.00")
            .txtCessPercentage.Text = Format(0, "#0.00")
            .txtHigherCessPercentage.Text = Format(0, "#0.00")

            .txtVATPercentage.Text = Format(0, "#0.00")
            .txtAddVATPercentage.Text = Format(0, "#0.00")
            .txtCSTPercentage.Text = Format(0, "#0.00")


            .txtServiceTaxAmount.Text = Format(0, "#0.00")
            .txtCessAmount.Text = Format(0, "#0.00")
            .txtHigherCessAmount.Text = Format(0, "#0.00")


            dblTotalAddVATAmount = 0
            dblTotalVATAmount = 0
            dblTotalCSTAmount = 0
            dblTotalFreightAmount = 0

            .txtVATAmount.Text = Format(dblTotalVATAmount, "#0.00")
            .txtAddVATAmount.Text = Format(dblTotalAddVATAmount, "#0.00")


            .txtCSTAmount.Text = Format(0, "#0.00")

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

            dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = dgSales.RowCount
            dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_LessAmount).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_Amount).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_Rate).HeaderText = ""

            .txtBaleNo.Text = ""
            .dtpLRDate.Text = CDate(dtpBillDate.Text)

            .cmbItemSearchBy.SelectedIndex = ObjInfoCtl.WholeSalesItemSearchBy
            .cmbTaxType.SelectedIndex = ObjInfoCtl.WholeSalesTaxInRate
            .bolIsOutStateCustomer = False


            .txtJobOrderNo.Tag = 0
            .txtJobOrderNo.Text = ""

            bolOrigionalInvoice = True
            bolDuplicateInvoice = False
            cmbInvoiceType.SelectedIndex = 1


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
            .txtDesignNo.Tag = 0
            .txtDesignNo.Text = ""

            .txtItemNotes.Text = ""

            .txtColor.Tag = 0
            .txtColor.Text = ""
            .txtSize.Tag = 0
            .txtSize.Text = ""
            .txtLotNo.Tag = 0
            .txtLotNo.Text = ""

            intItemCode = 0

            .txtQuantity.Text = Format(0, "#0.00")
            .txtPcs.Text = 0
            .txtRate.Text = Format(0, "#0.00")
            .txtDiscountPercentage.Text = Format(0, "#0.0000")
            .txtDiscount.Text = Format(0, "#0.00")
            .txtNetRate.Text = Format(0, "#0.00")
            .txtAmount.Text = Format(0, "#0.00")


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
            dblCSTPercentage = 0
            dblAdditionalVATPercentage = 0

            btyIsReturnItem = IIf(chkReturnItem.Checked, 1, 0)
            btyStockType = CONST_ENTRYTYPE_LEGAL
            btnInchCalculator.Enabled = False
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
            bolSalesManHelp = False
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
            bolSalesManHelp = False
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

        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtJobOrderNo.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCustomerHelp = False
            bolTagItemHelp = False
            bolSalesManHelp = False
            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolAgentHelp = False
            bolTransportHelp = False
            bolSizeHelp = False
            bolColorHelp = False
            bolLotNoHelp = False
            bolItemNotesHelp = False
            bolJobOrderHelp = True

            dtbJobOrder = oJobOrderData.SelectCustomerWisePendingJobOrderForSales(txtCustomer.Tag, cmbCompany.SelectedValue)

            SearchGrid.dtTable = dtbJobOrder
            SearchGrid.HelpField = "DocumentNo"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtJobOrderNo.Text

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Job Order Help"


        End If
    End Sub
    Private Sub txtSalesMan_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSalesMan.KeyUp

        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtSalesMan.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCustomerHelp = False
            bolTagItemHelp = False
            bolSalesManHelp = True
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


            SearchGrid.dtTable = dtbSalesMan
            SearchGrid.HelpField = "SalesManName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtSalesMan.Text

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Sales Man Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If


    End Sub

    Private Sub txtAgent_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAgent.KeyUp
        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtAgent.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCustomerHelp = False
            bolTagItemHelp = False
            bolSalesManHelp = False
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
            bolSalesManHelp = False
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
        bolSalesManHelp = False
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

        If bolSalesManHelp Then
            txtSalesMan.Tag = 0
            txtSalesMan.Text = ""
            txtSalesMan.Focus()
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

                If bolAddRecord Then
                    If cmbCompany.SelectedValue <> OCustomerEnt.CompanyCode Then
                        cmbCompany.SelectedValue = OCustomerEnt.CompanyCode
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


                If bolAddRecord Then
                    txtAgent.Tag = OCustomerEnt.AgentCode
                    OAgentEnt = OAgentData.SelectSingleRecord(OCustomerEnt.AgentCode)
                    If OAgentEnt IsNot Nothing Then
                        txtAgent.Text = OAgentEnt.Name
                    Else
                        txtAgent.Text = ""
                        OAgentEnt = New Entities.Agent
                    End If

                End If
            Else
                bolIsOutStateCustomer = False
            End If


            If Not bolIsOutStateCustomer Then
                txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                'txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, dtpBillDate.Value, cmbCompany.SelectedValue)

            Else
                'txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, dtpBillDate.Value, cmbCompany.SelectedValue)
                'txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, dtpBillDate.Value, cmbCompany.SelectedValue)
                txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
            End If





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


        ElseIf bolTagItemHelp Then

            txtItem.Tag = r(0)
            txtItem.Text = r(3)
            lblInstruction.Text = ""

            oTagItemEnt = oTagItemData.SelectSingleRecord(txtItem.Tag)


            Dim dblCalculatorFactor As Double

            If oTagItemEnt IsNot Nothing Then

                Call GetSelectedItemDetail()

                txtRate.Text = Format(dblRate, "#0.00")
                txtDiscountPercentage.Text = Format(dblItemDiscountPercentage, "#0.0000")
                txtDiscount.Text = Format(dblItemDiscountAmount, "#0.00")
                txtNetRate.Text = Format(dblNetRate, "#0.00")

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
                txtDiscountPercentage.Text = Format(0, "#0.0000")
                txtDiscount.Text = Format(0, "#0.00")
                txtNetRate.Text = Format(0, "#0.00")

                dblItemCostPrice = 0
            End If


            If btyCalculatorRequired <> 0 Then
                btnInchCalculator.Enabled = True
                btnInchCalculator.Focus()
            Else
                btnInchCalculator.Enabled = False
                txtQuantity.Focus()
            End If

            bolTagItemHelp = False

        ElseIf bolSalesManHelp Then

            bolSalesManHelp = False

            txtSalesMan.Text = r(1)
            txtSalesMan.Tag = r(0)

            txtAgent.Focus()
            lblInstruction.Text = ""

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

        ElseIf bolSizeHelp Then
            bolSizeHelp = False
            txtSize.Tag = r(0)
            txtSize.Text = r(1)
            txtColor.Focus()

        ElseIf bolColorHelp Then
            bolColorHelp = False
            txtColor.Tag = r(0)
            txtColor.Text = r(1)
            txtLotNo.Focus()

        ElseIf bolLotNoHelp Then
            bolLotNoHelp = False
            txtLotNo.Tag = r(0)
            txtLotNo.Text = r(1)
            txtQuantity.Focus()

        ElseIf bolItemNotesHelp Then
            txtItemNotes.Text = r(1)
            dgSales.Item(Cons_Grid_Detail_ItemNotesCode, dgSales.CurrentRow.Index).Value = txtItemNotes.Text
            txtItemNotes.Visible = False
            dgSales.Focus()

        ElseIf bolJobOrderHelp Then

            txtJobOrderNo.Tag = r(0)
            txtJobOrderNo.Text = r(1)
            Call AddJobOrderItems()
            txtBaleNo.Focus()


        ElseIf bolWithoutStockItem Then
            Dim btyCalculatorRequired As Byte
            Dim dblCalculatorFactor As Double
            Dim dtbItemTaxDetail As New DataTable
            Dim strSql As String
            Dim oGetTaxData As New Business.GetRecordSet

            txtItem.Tag = r(0)
            txtItem.Text = r(1)
            'abhishek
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
                             " ORDER BY mstItemCategoryTaxDetail.EffectiveDate DESC),0) As AddVATPercentage,   " & _
                            " ISNULL((SELECT  TOP 1 mstItemCategoryTaxDetail.TaxRate   " & _
                             "                   From mstItemCategoryTaxDetail " & _
                              "  Where  mstItemCategoryTaxDetail.HeaderCode = mstItemCategory.Code And    " & _
                               "   mstItemCategoryTaxDetail.TaxCode = 7 And            " & _
                                " mstItemCategoryTaxDetail.EffectiveDate <= '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "'   " & _
                               " ORDER BY mstItemCategoryTaxDetail.EffectiveDate DESC),0) As CSTPercentage  " & _
                                "                From mstItem  " & _
                                "                LEFT JOIN mstItemCategory On mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                            "Where mstItem.Code = " & txtItem.Tag

                    dtbItemTaxDetail = oGetTaxData.OpenRecordSet(strSql)
                    If dtbItemTaxDetail.Rows.Count > 0 Then
                        If btyEntryType = CONST_ENTRYTYPE_LEGAL Then


                            If Not bolIsOutStateCustomer Then
                                dblVATPercentage = dtbItemTaxDetail.Rows(0)("VATPercentage")
                                dblAdditionalVATPercentage = dtbItemTaxDetail.Rows(0)("AddVATPercentage")
                                txtVATPercentage.Text = dblVATPercentage
                                txtAddVATPercentage.Text = dblAdditionalVATPercentage
                                dblCSTPercentage = 0
                            Else
                                dblVATPercentage = 0
                                dblAdditionalVATPercentage = 0
                                dblCSTPercentage = dtbItemTaxDetail.Rows(0)("CSTPercentage")
                            End If

                        Else

                            dblVATPercentage = 0
                            dblAdditionalVATPercentage = 0
                            dblCSTPercentage = 0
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
                txtDiscountPercentage.Text = Format(0, "#0.0000")
                txtDiscount.Text = Format(0, "#0.00")
                txtNetRate.Text = Format(oItemEnt.DefaultMRP, "#0.00")

                dblItemCostPrice = 0

            Else

                txtRate.Text = Format(0, "#0.00")
                txtDiscountPercentage.Text = Format(0, "#0.0000")
                txtDiscount.Text = Format(0, "#0.00")
                txtNetRate.Text = Format(0, "#0.00")
                dblItemCostPrice = 0
            End If

            If btyCalculatorRequired <> 0 Then
                btnInchCalculator.Enabled = True
                txtDesignNo.Focus()
            Else
                btnInchCalculator.Enabled = False
                txtDesignNo.Focus()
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
        Dim dblGridTotalPcs As Double
        Dim dblGridTotalDiscount As Double
        Dim dblGridTotalAmount As Double
        Dim dblGridTotalRate As Double

        dblTotalProfitAmount = 0

        dblTotalVATAmount = 0
        dblTotalAddVATAmount = 0
        dblTotalCSTAmount = 0

        If bolByItemDetail Then

            For intI As Integer = 0 To dgSales.Rows.Count - 1

                If dgSales.Item(Cons_Grid_Detail_RowStatus, intI).Value <> GridRowStatus.Delete Then

                    If dgSales.Item(Cons_Grid_Detail_IsReturnItem, intI).Value = 0 Then
                        dblGrossAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)

                        dblTotalVATAmount += CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                        dblTotalAddVATAmount += CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, intI).Value)
                        dblTotalCSTAmount += CDbl(dgSales.Item(Cons_Grid_Detail_CSTAmount, intI).Value)
                        dblTotalProfitAmount += CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value)
                        dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                        dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                        dblGridTotalPcs += CDbl(dgSales.Item(Cons_Grid_Detail_PCs, intI).Value)
                        dblGridTotalDiscount += CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intI).Value)
                        dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)
                    Else
                        dblSalesReturnAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)

                        dblTotalVATAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                        dblTotalAddVATAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, intI).Value)
                        dblTotalCSTAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_CSTAmount, intI).Value)
                        dblTotalProfitAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value)
                        dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                        dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                        dblGridTotalPcs -= CDbl(dgSales.Item(Cons_Grid_Detail_PCs, intI).Value)
                        dblGridTotalDiscount -= CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intI).Value)
                        dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)
                    End If


                End If

            Next

            dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = dgSales.RowCount
            dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblGridTotalQuantity, "#0.00")
            dgItemSummary.Columns(Cons_Grid_Detail_PCs).HeaderText = dblGridTotalPcs
            dgItemSummary.Columns(Cons_Grid_Detail_LessAmount).HeaderText = Format(dblGridTotalDiscount, "#0.00")
            dgItemSummary.Columns(Cons_Grid_Detail_Rate).HeaderText = Format(dblGridTotalRate, "#0.00")
            dgItemSummary.Columns(Cons_Grid_Detail_Amount).HeaderText = Format(dblGridTotalAmount, "#0.00")

            txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
            txtSalesReturnAmount.Text = Format(dblSalesReturnAmount, "#0.00")

        Else
            dblSalesReturnAmount = CDbl(txtSalesReturnAmount.Text)
            dblGrossAmount = CDbl(txtGrossAmount.Text)
            dblTotalVATAmount = CDbl(txtVATAmount.Text)
            dblTotalAddVATAmount = CDbl(txtAddVATAmount.Text)
            dblTotalCSTAmount = CDbl(txtCSTAmount.Text)
        End If

        txtServiceTaxAmount.Text = Format(Math.Round((dblGrossAmount - CDbl(txtDiscount.Text)) * CDbl(txtServiceTaxPercentage.Text) * 0.01, 2), "#0.00")
        txtCessAmount.Text = Format(Math.Round(CDbl(txtServiceTaxAmount.Text) * CDbl(txtCessPercentage.Text) * 0.01, 2), "#0.00")
        txtHigherCessAmount.Text = Format(Math.Round(CDbl(txtServiceTaxAmount.Text) * CDbl(txtHigherCessPercentage.Text) * 0.01, 2), "#0.00")

        If ObjInfoCtl.SetItemWiseTaxInWholeSales = CONST_YES Then
            txtVATAmount.Text = Format(dblTotalVATAmount, "#0.00")
            txtAddVATAmount.Text = Format(dblTotalAddVATAmount, "#0.00")
            txtCSTAmount.Text = Format(dblTotalCSTAmount, "#0.00")
        Else
            txtVATAmount.Text = Format(Math.Round((dblGrossAmount - CDbl(txtFinalDiscount.Text) + CDbl(txtServiceTaxAmount.Text) + CDbl(txtCessAmount.Text) + CDbl(txtHigherCessAmount.Text)) * CDbl(txtVATPercentage.Text) * 0.01, 2), "#0.00")
            txtAddVATAmount.Text = Format(Math.Round((dblGrossAmount - CDbl(txtFinalDiscount.Text) + CDbl(txtServiceTaxAmount.Text) + CDbl(txtCessAmount.Text) + CDbl(txtHigherCessAmount.Text)) * CDbl(txtAddVATPercentage.Text) * 0.01, 2), "#0.00")
            txtCSTAmount.Text = Format(Math.Round((dblGrossAmount - CDbl(txtFinalDiscount.Text) + CDbl(txtServiceTaxAmount.Text) + CDbl(txtCessAmount.Text) + CDbl(txtHigherCessAmount.Text)) * CDbl(txtCSTPercentage.Text) * 0.01, 2), "#0.00")
        End If


        'Total

        txtNetBillAmount.Text = CDbl(txtGrossAmount.Text) - CDbl(txtSalesReturnAmount.Text) - CDbl(txtFinalDiscount.Text) + CDbl(txtVATAmount.Text) + CDbl(txtAddVATAmount.Text) + CDbl(txtCSTAmount.Text) + CDbl(txtFreightAmount.Text) + CDbl(txtAdditionalAmount.Text) + CDbl(txtServiceTaxAmount.Text) + CDbl(txtHigherCessAmount.Text) + CDbl(txtCessAmount.Text)
        dblActualAmount = Math.Round(CDbl(txtNetBillAmount.Text), MidpointRounding.ToEven, MidpointRounding.ToEven)
        txtRoundOffAmount.Text = Format(dblActualAmount - CDbl(txtNetBillAmount.Text), "#0.00")
        txtNetBillAmount.Text = Format(dblActualAmount, "#0.00")

        txtOutStandingAmount.Text = Format(dblActualAmount - CDbl(txtReceivedAmount.Text), "#0.00")

    End Sub

#End Region

#Region " Add Job Order Items "
    Private Sub AddJobOrderItems()
        'Abhishek Jain
        Dim intRowPosition As Integer
        Dim oJobOrderDetail As New Business.JobOrderDetail
        Dim dtbJobOrderDetail As New DataTable

        Try

            dtbJobOrderDetail = oJobOrderDetail.SelectAllRecordForSales(txtJobOrderNo.Tag)

            If dtbJobOrderDetail.Rows.Count > 0 Then
                For intLoop As Integer = 0 To dtbJobOrderDetail.Rows.Count - 1
                    dgSales.Rows.Add(1)

                    intRowPosition = dgSales.Rows.Count - 1

                    dgSales.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = GridRowStatus.Add
                    dgSales.Item(Cons_Grid_Detail_SequenceNo, intRowPosition).Value = dgSales.RowCount
                    dgSales.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0

                    If bolEditRecord Then
                        dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
                    Else
                        dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
                    End If

                    dgSales.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("ItemCode")
                    dgSales.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("TagItemCode")
                    dgSales.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("BarCode")
                    dgSales.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("ItemName")
                    dgSales.Item(Cons_Grid_Detail_DesignCode, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("DesignCode")
                    dgSales.Item(Cons_Grid_Detail_DesignName, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("DesignNo")
                    dgSales.Item(Cons_Grid_Detail_SizeCode, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("SizeCode")
                    dgSales.Item(Cons_Grid_Detail_SizeName, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("Size")
                    dgSales.Item(Cons_Grid_Detail_ColorCode, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("ColorCode")
                    dgSales.Item(Cons_Grid_Detail_ColorName, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("Color")
                    dgSales.Item(Cons_Grid_Detail_LotNoCode, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("LotNoCode")
                    dgSales.Item(Cons_Grid_Detail_LotNoName, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("LotNo")

                    dgSales.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("Quantity")
                    dgSales.Item(Cons_Grid_Detail_FreeQuantity, intRowPosition).Value = 0
                    dgSales.Item(Cons_Grid_Detail_JobOrderDetailCode, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("Code")
                    dgSales.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("UOM")
                    dgSales.Item(Cons_Grid_Detail_PCs, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("Quantity")
                    dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("Rate")
                    dgSales.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value = Format(0, "#0.0000")
                    dgSales.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value = Format(0, "#0.00")
                    dgSales.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("Rate")
                    dgSales.Item(Cons_Grid_Detail_AddCharges, intRowPosition).Value = 0
                    dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = CDbl(dtbJobOrderDetail.Rows(intLoop)("Quantity")) * CDbl(dtbJobOrderDetail.Rows(intLoop)("Rate"))
                    dgSales.Item(Cons_Grid_Detail_ProfitAmount, intRowPosition).Value = CDbl(dtbJobOrderDetail.Rows(intLoop)("Quantity")) * CDbl(dtbJobOrderDetail.Rows(intLoop)("Rate")) - CDbl(dtbJobOrderDetail.Rows(intLoop)("Quantity")) * CDbl(dtbJobOrderDetail.Rows(intLoop)("CostRate"))
                    dgSales.Item(Cons_Grid_Detail_ItemNotesCode, intRowPosition).Value = ""
                    dgSales.Item(Cons_Grid_Detail_QuantityDescription, intRowPosition).Value = ""
                    dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("Quantity")
                    dgSales.Item(Cons_Grid_Detail_StockType, intRowPosition).Value = dtbJobOrderDetail.Rows(intLoop)("StockEntryType")


                    If Not bolIsOutStateCustomer Then
                        dblVATPercentage = dtbJobOrderDetail.Rows(intLoop)("VATPercentage")
                        dblAdditionalVATPercentage = dtbJobOrderDetail.Rows(intLoop)("AddVATPercentage")
                        dblCSTPercentage = 0
                    Else
                        dblVATPercentage = 0
                        dblAdditionalVATPercentage = 0
                        dblCSTPercentage = dtbJobOrderDetail.Rows(intLoop)("CSTPercentage")
                    End If

                    dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value = dblVATPercentage
                    dgSales.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = dblAdditionalVATPercentage
                    dgSales.Item(Cons_Grid_Detail_CSTPercentage, intRowPosition).Value = dblCSTPercentage

                    dblActualRate = dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value

                    dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = Math.Round(dblActualRate * dblVATPercentage * 0.01, 2)
                    dgSales.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = Math.Round(dblActualRate * dblAdditionalVATPercentage * 0.01, 2)
                    dgSales.Item(Cons_Grid_Detail_CSTAmount, intRowPosition).Value = Math.Round(dblActualRate * dblCSTPercentage * 0.01, 2)

                    dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = 0


                Next

                dgSales.FirstDisplayedScrollingRowIndex = dgSales.RowCount - 1
                Call CalculateNetBillAmount(True)

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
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
        Dim dblGridTotalDiscount As Double
        Dim dblGridTotalAmount As Double
        Dim dblGridTotalRate As Double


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

                .dtpDueDate.Text = Format(oHeaderEnt.DueDate, "dd/MM/yyyy")
                .txtSalesMan.Tag = oHeaderEnt.SalesManCode

                dviewSalesMan.RowFilter = "SalesManCode = " & oHeaderEnt.SalesManCode
                If dviewSalesMan.Count > 0 Then
                    txtSalesMan.Text = dviewSalesMan.Item(0)(1)
                Else
                    txtSalesMan.Text = ""
                End If

                .txtAgent.Tag = oHeaderEnt.AgentCode
                dviewAgent.RowFilter = "AgentCode = " & oHeaderEnt.AgentCode
                If dviewAgent.Count > 0 Then
                    txtAgent.Text = dviewAgent.Item(0)(1)
                Else
                    txtAgent.Text = ""
                End If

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

                .txtBaleNo.Text = oHeaderEnt.BaleNo
                .dtpLRDate.Text = Format(oHeaderEnt.LRDate, "dd/MM/yyyy")

                'Bill Summary Region

                dblTotalAddVATAmount = oHeaderEnt.AdditionalVAT
                dblTotalVATAmount = oHeaderEnt.VATAmount

                .txtFinalDiscount.Text = Format(oHeaderEnt.DiscountAmount, "#0.00")
                .txtFinalDiscountPercentage.Text = Format(Math.Round(oHeaderEnt.DiscountPercentage, 0), "#0.00")
                dblFinalDiscountPercentage = oHeaderEnt.DiscountPercentage

                .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                .txtSalesReturnAmount.Text = Format(oHeaderEnt.SalesReturnAmount, "#0.00")

                .txtVATPercentage.Text = Format(oHeaderEnt.VATPercentage, "#0.00")
                .txtVATAmount.Text = Format(oHeaderEnt.VATAmount, "#0.00")
                .txtAddVATPercentage.Text = Format(oHeaderEnt.AddVATPercentage, "#0.00")
                .txtAddVATAmount.Text = Format(oHeaderEnt.AdditionalVAT, "#0.00")
                .txtCSTPercentage.Text = Format(oHeaderEnt.CSTPercentage, "#0.00")
                .txtCSTAmount.Text = Format(oHeaderEnt.CSTAmount, "#0.00")
                .txtFreightPercentage.Text = Format(oHeaderEnt.FreightPercentage, "#0.00")
                .txtFreightAmount.Text = Format(oHeaderEnt.FreightAmount, "#0.00")
                .txtAdditionalAmount.Text = Format(oHeaderEnt.AdditionalCharges, "#0.00")


                .txtServiceTaxPercentage.Text = Format(oHeaderEnt.ServiceTaxPercentage, "#0.00")
                .txtServiceTaxAmount.Text = Format(oHeaderEnt.ServiceTaxAmount, "#0.00")

                .txtCessPercentage.Text = Format(oHeaderEnt.CessPercentage, "#0.00")
                .txtCessAmount.Text = Format(oHeaderEnt.CessAmount, "#0.00")

                .txtHigherCessPercentage.Text = Format(oHeaderEnt.HigherCessPercentage, "#0.00")
                .txtHigherCessAmount.Text = Format(oHeaderEnt.HigherCessAmount, "#0.00")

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
                        dgSales.Item(Cons_Grid_Detail_BarCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("BarCode")
                        dgSales.Item(Cons_Grid_Detail_ItemName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemName")

                        dgSales.Item(Cons_Grid_Detail_DesignCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("DesignCode")
                        dgSales.Item(Cons_Grid_Detail_DesignName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("DesignNo")
                        dgSales.Item(Cons_Grid_Detail_SizeCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("SizeCode")
                        dgSales.Item(Cons_Grid_Detail_SizeName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("SizeName")
                        dgSales.Item(Cons_Grid_Detail_ColorCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ColorCode")
                        dgSales.Item(Cons_Grid_Detail_ColorName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ColorName")
                        dgSales.Item(Cons_Grid_Detail_LotNoCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("LotNoCode")
                        dgSales.Item(Cons_Grid_Detail_LotNoName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("LotNoName")


                        dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Quantity")
                        dgSales.Item(Cons_Grid_Detail_FreeQuantity, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("FreeQuantity")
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
                        dgSales.Item(Cons_Grid_Detail_ItemNotesCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemNotes")
                        dgSales.Item(Cons_Grid_Detail_QuantityDescription, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("QuantityDescription")
                        dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, intSalesDetail).Value = 0
                        dgSales.Item(Cons_Grid_Detail_StockType, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("StockType")

                        dgSales.Item(Cons_Grid_Detail_JobOrderDetailCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("JobOrderDetailCode")

                        dgSales.Item(Cons_Grid_Detail_IsReturnItem, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem")

                        If dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem") = CONST_YES Then
                            dgSales.Rows(intSalesDetail).DefaultCellStyle.ForeColor = Drawing.Color.Red

                            dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                            dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                            dblGridTotalDiscount -= CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intSalesDetail).Value)
                            dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                        Else
                            dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                            dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                            dblGridTotalDiscount += CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intSalesDetail).Value)
                            dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                        End If

                    Next

                    dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = dgSales.RowCount
                    dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblGridTotalQuantity, "#0.00")
                    dgItemSummary.Columns(Cons_Grid_Detail_LessAmount).HeaderText = Format(dblGridTotalDiscount, "#0.00")
                    dgItemSummary.Columns(Cons_Grid_Detail_Amount).HeaderText = Format(dblGridTotalAmount, "#0.00")
                    dgItemSummary.Columns(Cons_Grid_Detail_Rate).HeaderText = Format(dblGridTotalRate, "#0.00")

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
                .DiscountPercentage = CDbl(txtFinalDiscountPercentage.Text)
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
                .AdditionalVAT = dblTotalAddVATAmount
                .VATAmount = dblTotalVATAmount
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
                .SalesManCode = CInt(txtSalesMan.Tag)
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
                .VATPercentage = txtVATPercentage.Text
                .AddVATPercentage = txtAddVATPercentage.Text
                .CSTPercentage = txtCSTPercentage.Text
                .CSTAmount = txtCSTAmount.Text
                .EstimateCode = txtEstimate.Tag
                .AgentCode = txtAgent.Tag
                .TransportCode = txtTransport.Tag
                .LRNo = txtLRNo.Text
                .FreightPercentage = txtFreightPercentage.Text
                .FreightAmount = txtFreightAmount.Text
                .EstimateNo = txtEstimate.Text
                .EstimateDate = CDate(dtpBillDate.Text)
                .LRDate = CDate(dtpLRDate.Text)
                .BaleNo = txtBaleNo.Text
                .TaxInRate = cmbTaxType.SelectedIndex
                .EntryTime = datEntryTime
                .ServiceTaxPercentage = 0
                .ServiceTaxAmount = 0
                .CessAmount = 0
                .CessPercentage = 0
                .HigherCessPercentage = 0
                .HigherCessAmount = 0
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
                            .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
                            .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
                            .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
                            .HeaderCode = intSelectedCode
                            .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .FreeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_FreeQuantity, IntX).Value)
                            .JobOrderDetailCode = CInt(dgSales.Item(Cons_Grid_Detail_JobOrderDetailCode, IntX).Value)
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
                            .ItemNotes = CStr(dgSales.Item(Cons_Grid_Detail_ItemNotesCode, IntX).Value)
                            .QuantityDescription = CStr(dgSales.Item(Cons_Grid_Detail_QuantityDescription, IntX).Value)
                            .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
                            .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                            .CSTPercentage = 0
                            .CSTAmount = 0
                            .LotNoCode = CInt(dgSales.Item(Cons_Grid_Detail_LotNoCode, IntX).Value)
                            .DesignCode = CInt(dgSales.Item(Cons_Grid_Detail_DesignCode, IntX).Value)
                            .ColorCode = CInt(dgSales.Item(Cons_Grid_Detail_ColorCode, IntX).Value)
                            .SizeCode = CInt(dgSales.Item(Cons_Grid_Detail_SizeCode, IntX).Value)
                            .SalesStockEntryType = CONST_ENTRYTYPE_ILLEGAL
                            .Delivered = CONST_YES
                            .SalesManCode = 0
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

            'Else ' Update Record

            '    objDBError = oHeaderData.UpdateIllegalRecordWholeSales(oHeaderEnt, _
            '                                   intSalesLedgerAccount, _
            '                                    intCashLedgerAccount, _
            '                                   intDiscountAccount)

            '    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
            '    Else
            '        For IntX As Integer = 0 To dgSales.RowCount - 1

            '            With oDetailEnt
            '                .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
            '                .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
            '                .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
            '                .HeaderCode = intSelectedCode
            '                .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
            '                .FreeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_FreeQuantity, IntX).Value)
            '                .JobOrderDetailCode = CInt(dgSales.Item(Cons_Grid_Detail_JobOrderDetailCode, IntX).Value)
            '                .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_PCs, IntX).Value)
            '                .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
            '                .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
            '                .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
            '                .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
            '                .VATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value)
            '                .VATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value)
            '                .ProfitAmount = CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, IntX).Value)
            '                .LessPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_LessPercentage, IntX).Value)
            '                .LessAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, IntX).Value)
            '                .AddCharges = CDbl(dgSales.Item(Cons_Grid_Detail_AddCharges, IntX).Value)
            '                .NetRate = CDbl(dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value)
            '                .ItemNotes = CStr(dgSales.Item(Cons_Grid_Detail_ItemNotesCode, IntX).Value)
            '                .QuantityDescription = CStr(dgSales.Item(Cons_Grid_Detail_QuantityDescription, IntX).Value)
            '                .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
            '                .Code = CInt(dgSales.Item(Cons_Grid_Detail_Code, IntX).Value)
            '                .LotNoCode = CInt(dgSales.Item(Cons_Grid_Detail_LotNoCode, IntX).Value)
            '                .CSTPercentage = 0
            '                .CSTAmount = 0
            '                .DesignCode = CInt(dgSales.Item(Cons_Grid_Detail_DesignCode, IntX).Value)
            '                .ColorCode = CInt(dgSales.Item(Cons_Grid_Detail_ColorCode, IntX).Value)
            '                .SizeCode = CInt(dgSales.Item(Cons_Grid_Detail_SizeCode, IntX).Value)
            '                .SalesStockEntryType = CONST_ENTRYTYPE_ILLEGAL
            '                .Delivered = CONST_YES
            '                .SalesManCode = 0
            '            End With

            '            btyRowStatus = dgSales.Item(Cons_Grid_Detail_RowStatus, IntX).Value

            '            Select Case btyRowStatus
            '                Case GridRowStatus.Add

            '                    objDBError = oDetailData.InsertSalesIllegalRecord(oDetailEnt)

            '                Case GridRowStatus.Edit

            '                    objDBError = oDetailData.UpdateRecordIllegal(oDetailEnt)

            '                Case GridRowStatus.Delete

            '                    objDBError = oDetailData.DeleteSingleRecordIllegal(oDetailEnt.Code, oDetailEnt.TagItemCode, oDetailEnt.Quantity, oDetailEnt.FreeQuantity, oDetailEnt.IsReturnItem)

            '            End Select
            '        Next
            '    End If
            'End If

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


                .DiscountPercentage = CDbl(txtFinalDiscountPercentage.Text)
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

                If Val(txtAddVATAmount.Text) <> 0 Then
                    .AdditionalVAT = CDbl(txtAddVATAmount.Text)
                Else
                    .AdditionalVAT = 0
                End If

                If Val(txtVATAmount.Text) <> 0 Then
                    .VATAmount = CDbl(txtVATAmount.Text)
                Else
                    .VATAmount = 0
                End If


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
                .SalesManCode = CInt(txtSalesMan.Tag)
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
                .VATPercentage = txtVATPercentage.Text
                .AddVATPercentage = txtAddVATPercentage.Text
                .CSTPercentage = txtCSTPercentage.Text
                .CSTAmount = txtCSTAmount.Text
                .EstimateCode = txtEstimate.Tag
                .AgentCode = txtAgent.Tag
                .TransportCode = txtTransport.Tag
                .LRNo = txtLRNo.Text
                .FreightPercentage = txtFreightPercentage.Text
                .FreightAmount = txtFreightAmount.Text
                .EstimateNo = txtEstimate.Text
                .EstimateDate = CDate(dtpBillDate.Text)
                .LRDate = CDate(dtpLRDate.Text)
                .BaleNo = txtBaleNo.Text
                .TaxInRate = cmbTaxType.SelectedIndex
                .EntryTime = datEntryTime
                .ServiceTaxPercentage = CDbl(txtServiceTaxPercentage.Text)
                .ServiceTaxAmount = CDbl(txtServiceTaxAmount.Text)
                .CessPercentage = CDbl(txtCessPercentage.Text)
                .CessAmount = CDbl(txtCessAmount.Text)
                .HigherCessPercentage = CDbl(txtHigherCessPercentage.Text)
                .HigherCessAmount = CDbl(txtHigherCessAmount.Text)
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
                            .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
                            .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
                            .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
                            .HeaderCode = intSelectedCode
                            .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .FreeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_FreeQuantity, IntX).Value)
                            .JobOrderDetailCode = CInt(dgSales.Item(Cons_Grid_Detail_JobOrderDetailCode, IntX).Value)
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
                            .ItemNotes = CStr(dgSales.Item(Cons_Grid_Detail_ItemNotesCode, IntX).Value)
                            .QuantityDescription = CStr(dgSales.Item(Cons_Grid_Detail_QuantityDescription, IntX).Value)
                            .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
                            .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                            .LotNoCode = CInt(dgSales.Item(Cons_Grid_Detail_LotNoCode, IntX).Value)
                            .CSTPercentage = 0
                            .CSTAmount = 0
                            .DesignCode = CInt(dgSales.Item(Cons_Grid_Detail_DesignCode, IntX).Value)
                            .ColorCode = CInt(dgSales.Item(Cons_Grid_Detail_ColorCode, IntX).Value)
                            .SizeCode = CInt(dgSales.Item(Cons_Grid_Detail_SizeCode, IntX).Value)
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

                'Insert Extra Fileds
                'If dgExtraFields.RowCount > 0 Then

                '    objDBError = oUDFEntryData.DeleteRecord(intSelectedCode)

                '    For intX As Integer = 0 To dgExtraFields.Rows.Count - 1
                '        With oUDFEntryEnt
                '            .FieldCode = CInt(dgExtraFields.Item(CONST_UDF_FIELD_CODE, intX).Value)
                '            .FieldValue = CStr(dgExtraFields.Item(CONST_UDF_FIELD_VALUE, intX).Value)
                '            .HeaderCode = intSelectedCode
                '            .FieldAmount = CStr(dgExtraFields.Item(CONST_UDF_FIELD_AMOUNT, intX).Value)
                '        End With
                '        objDBError = oUDFEntryData.InsertRecord(oUDFEntryEnt)
                '    Next

                'End If

            End If


            'Else ' Update Record

            '    objDBError = oHeaderData.UpdateRecordWholeSales(oHeaderEnt, _
            '                                   intSalesLedgerAccount, _
            '                                   intCashLedgerAccount, _
            '                                    intCardLedgerAccount, _
            '                                   intVATAccount, _
            '                                   intAddVATAccount, _
            '                                   intCSTAccount, _
            '                                   intFreightAccount, _
            '                                   intDiscountAccount)

            '    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then

            '    Else

            '        For IntX As Integer = 0 To dgSales.RowCount - 1

            '            With oDetailEnt
            '                .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
            '                .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
            '                .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
            '                .HeaderCode = intSelectedCode
            '                .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
            '                .FreeQuantity = CDbl(dgSales.Item(Cons_Grid_Detail_FreeQuantity, IntX).Value)
            '                .JobOrderDetailCode = CInt(dgSales.Item(Cons_Grid_Detail_JobOrderDetailCode, IntX).Value)
            '                .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_PCs, IntX).Value)
            '                .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
            '                .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
            '                .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
            '                .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
            '                .VATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value)
            '                .VATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value)
            '                .ProfitAmount = CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, IntX).Value)
            '                .LessPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_LessPercentage, IntX).Value)
            '                .LessAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, IntX).Value)
            '                .AddCharges = CDbl(dgSales.Item(Cons_Grid_Detail_AddCharges, IntX).Value)
            '                .NetRate = CDbl(dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value)
            '                .ItemNotes = CStr(dgSales.Item(Cons_Grid_Detail_ItemNotesCode, IntX).Value)
            '                .QuantityDescription = CStr(dgSales.Item(Cons_Grid_Detail_QuantityDescription, IntX).Value)
            '                .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
            '                .Code = CInt(dgSales.Item(Cons_Grid_Detail_Code, IntX).Value)
            '                .LotNoCode = CInt(dgSales.Item(Cons_Grid_Detail_LotNoCode, IntX).Value)
            '                .CSTPercentage = 0
            '                .CSTAmount = 0
            '                .DesignCode = CInt(dgSales.Item(Cons_Grid_Detail_DesignCode, IntX).Value)
            '                .ColorCode = CInt(dgSales.Item(Cons_Grid_Detail_ColorCode, IntX).Value)
            '                .SizeCode = CInt(dgSales.Item(Cons_Grid_Detail_SizeCode, IntX).Value)
            '                .SalesStockEntryType = CONST_ENTRYTYPE_LEGAL
            '                .Delivered = CONST_YES
            '                .SalesManCode = 0
            '            End With

            '            btyRowStatus = dgSales.Item(Cons_Grid_Detail_RowStatus, IntX).Value

            '            Select Case btyRowStatus
            '                Case GridRowStatus.Add

            '                    objDBError = oDetailData.InsertSalesDetailRecord(oDetailEnt)

            '                Case GridRowStatus.Edit

            '                    objDBError = oDetailData.UpdateRecord(oDetailEnt)

            '                Case GridRowStatus.Delete

            '                    objDBError = oDetailData.DeleteSingleRecord(oDetailEnt.Code, oDetailEnt.TagItemCode, oDetailEnt.Quantity, oDetailEnt.FreeQuantity, oDetailEnt.IsReturnItem)

            '            End Select
            '        Next
            '    End If
            'End If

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
        'Call ResetItemReturnDetailControl()
        TabControlMain.SelectTab(0)
        txtItem.Focus()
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

#Region " SMS Send "

    Private Sub SendSalesSMS()
        Dim OSMSData As New Business.SMSSettings
        Dim oSMSEnt As New Entities.SMSSettings
        Dim strSMSText As String = String.Empty

        Try
            oSMSEnt = OSMSData.SelectSingleRecord(SMSSettingFor.WholeSales)
            If oSMSEnt IsNot Nothing Then
                If oSMSEnt.Active = CONST_YES Then

                    strSMSText = oSMSEnt.SMSText.Replace("<NetAmount>", Val(txtNetBillAmount.Text))
                    strSMSText = strSMSText.Replace("<BillDate>", Format(CDate(dtpBillDate.Text), "dd/MM/yy"))
                    strSMSText = strSMSText.Replace("<BillType>", cmbSalesType.Text)
                    strSMSText = strSMSText.Replace("<BillNo>", strDocumentNo)
                    strSMSText = strSMSText.Replace("<CustomerName>", txtCustomer.Text)
                    strSMSText = strSMSText.Replace("<AgentName>", txtAgent.Text)
                    strSMSText = strSMSText.Replace("<TransportName>", txtTransport.Text)
                    strSMSText = strSMSText.Replace("<LRNo>", txtLRNo.Text)

                    If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
                        If Not ObjInfoCtl.SendSMSViaSIM(OCustomerEnt.MobileNo, strSMSText) Then
                            Call MsgBox("SMS Send Failed..")
                        End If
                    Else
                        'If Not ObjInfoCtl.SendSMSViaInternet(OCustomerEnt.MobileNo, strSMSText) Then

                        'End If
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


                If OCustomerEnt IsNot Nothing Then
                    If ObjInfoCtl.SMSEnabled = CONST_YES And OCustomerEnt.MobileNo <> "" Then
                        If MsgBox("Do You Want To Send SMS ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                            Call SendSalesSMS()
                        End If
                    End If
                End If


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

    Private Sub btnPrintEnvelope_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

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

                    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                        report.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallan.rdlc"
                    Else
                        report.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc"
                    End If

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
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "WholeSalesChallan.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallan.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "WholeSalesChallan.rdlc"
                        End If
                        'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallan.rdlc"
                    Else
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallanDuplicate.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "WholeSalesChallanDuplicate.rdlc"
                        End If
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
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "WholeSalesChallan.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallan.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "WholeSalesChallan.rdlc"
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

    Private Sub PrintSalesBill()

        Dim ShowViewer As New frmReportViewer
        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim strAmountInWord As String
        Dim oGetData As New Business.GetRecordSet

        Dim p As ReportParameter()
        Dim strSQL As String

        Try

            'intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            dtbReportData = oHeaderData.PrintBill(intSelectedCode, btyEntryType, ObjInfoCtl.ProcedureNameSalesBill)

            strSQL = "SELECT FinalSource.SalesCode, " & _
                 "       FinalSource.DocumentDate, " & _
                 "       FinalSource.DocumentNo, " & _
                 "       FinalSource.NetAmount - FinalSource.SettleAmount As NetAmount, " & _
                 "       FinalSource.Days " & _
                 "FROM   (" & _
                 "          SELECT  tranSalesHeader.Code As SalesCode, " & _
                 "                  tranSalesHeader.DocumentDate As DocumentDate, " & _
                 "                  tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                 "                  tranSalesHeader.NetAmount As NetAmount, " & _
                 "                  ISNULL((SELECT   Sum(mstSettlementAllocationDetail.Amount) + sum(mstSettlementAllocationDetail.KasarAmount) " & _
                 "                          FROM     mstSettlementAllocationDetail " & _
                 "                          WHERE    AgainstCode = tranSalesHeader.Code),0) As SettleAmount, " & _
                 "                  DateDiff(dd,tranSalesHeader.DocumentDate, '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "') As Days " & _
                 "          FROM    tranSalesHeader " & _
                 "                  LEFT JOIN stmVoucherType On tranSalesHeader.VoucherTypeCOde = stmVoucherType.Code And stmVoucherType.CompanyCode = tranSalesHeader.CompanyCode " & _
                 "                  LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                 "          WHERE	tranSalesHeader.Code NOT IN (" & intSelectedCode & ") AND tranSalesHeader.DocumentDate Between '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' And '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "' " & _
                 "                  AND tranSalesHeader.CustomerCode = (Select A.CustomerCode from tranSalesHeader A Where A.Code IN (" & intSelectedCode & ")) " & _
                 "                  AND tranSalesHeader.CompanyCode = " & cmbCompany.SelectedValue & "  " & _
                 "                  AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_RETAIL & ", " & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                 "                  AND 0 = " & btyEntryType

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSQL = strSQL & " UNION ALL " & _
                                  "          SELECT  tranSalesHeaderI.Code As SalesCode, " & _
                                  "                  tranSalesHeaderI.DocumentDate As DocumentDate, " & _
                                  "                  tranSalesHeaderI.DocumentNoPrefix+''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix As DocumentNo, " & _
                                  "                  tranSalesHeaderI.NetAmount As NetAmount, " & _
                                  "                  ISNULL((SELECT   Sum(mstSettlementAllocationDetail.Amount) + sum(mstSettlementAllocationDetail.KasarAmount) " & _
                                  "                          FROM     mstSettlementAllocationDetail " & _
                                  "                          WHERE    AgainstCode = tranSalesHeaderI.Code),0) As SettleAmount, " & _
                                  "                  DateDiff(dd,tranSalesHeaderI.DocumentDate, '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "') As Days " & _
                                  "          FROM    tranSalesHeaderI " & _
                                  "                  LEFT JOIN stmVoucherType On tranSalesHeaderI.VoucherTypeCOde = stmVoucherType.Code And stmVoucherType.CompanyCode = tranSalesHeaderI.CompanyCode " & _
                                  "                  LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                                  "          WHERE	tranSalesHeaderI.Code NOT IN (" & intSelectedCode & ") AND tranSalesHeaderI.DocumentDate Between '" & Format(CDate(ObjInfoCtl.datYearStartDate), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "' " & _
                                  "                  AND tranSalesHeaderI.CustomerCode = (Select A.CustomerCode from tranSalesHeaderI A Where A.Code IN (" & intSelectedCode & ")) " & _
                                  "                  AND tranSalesHeaderI.CompanyCode = " & cmbCompany.SelectedValue & "  " & _
                                  "                  AND tranSalesHeaderI.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_OTHER & ") " & _
                                  "                  AND 1 = " & btyEntryType
            End If


            strSQL = strSQL & " ) AS FinalSource " & _
                     "WHERE    FinalSource.NetAmount - FinalSource.SettleAmount > 0"

            dtbPendingBills = oGetData.OpenRecordSet(strSQL)

            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String
                Dim dblTotalProfitAmount As Double
                Dim dblProfitKey As Double
                Dim strInvoiceType As String = String.Empty
                Dim strSalesType As String = String.Empty

                Select Case CByte(dtbReportData.Rows(0)("InvoiceType"))
                    Case CONST_INVOICETYPE_RETAIL
                        strInvoiceType = "Retail Invoice"
                    Case CONST_INVOICETYPE_TAX
                        strInvoiceType = "Tax Invoice"
                    Case CONST_INVOICETYPE_SERVICE
                        strInvoiceType = "Service Invoice"
                End Select

                Select Case CByte(dtbReportData.Rows(0)("SalesType"))
                    Case CONST_SALESTYPE_CREDIT
                        strSalesType = "Credit Sales"
                    Case CONST_SALESTYPE_CASH
                        strSalesType = "Cash Sales"
                    Case CONST_SALESTYPE_CARD
                        strSalesType = "Card Sales"
                End Select

                strSalesType = dtbReportData.Rows(0)("SalesType") & " Sales"

                strCompanyName = dtbReportData(0)("CompanyName")

                p = New ReportParameter(8) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)
                p(1) = New ReportParameter("BillType", strSalesType)

                If bolOrigionalInvoice Then
                    p(2) = New ReportParameter("OrigionalDuplicate", "Original")
                Else
                    p(2) = New ReportParameter("OrigionalDuplicate", "Duplicate")
                End If

                p(3) = New ReportParameter("InvoiceType", strInvoiceType)

                dblTotalProfitAmount = 0
                dblProfitKey = 0

                p(4) = New ReportParameter("TotalProfitCode", dblTotalProfitAmount * dblProfitKey)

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


                    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                        report.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("WholeSaleBillFileName")
                    Else
                        report.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesBillDuplicate.rdlc"
                    End If

                    report.SetParameters(p)
                    report.DataSources.Add(New ReportDataSource("ReportDataSet_" & ObjInfoCtl.ProcedureNameSalesBill, dtbReportData))
                    report.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PENDING_WHOLESALE_BILL_SUMMARY", dtbPendingBills))

                    Export(report)

                    m_currentPageIndex = 0
                    Print()

                    If m_streams IsNot Nothing Then
                        For Each stream As Stream In m_streams
                            stream.Close()
                        Next
                        m_streams = Nothing
                    End If

                Else

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & dtbReportData(0)("WholeSaleBillFileName")) Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("WholeSaleBillFileName")
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & dtbReportData(0)("WholeSaleBillFileName")
                        End If

                    Else
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "WholeSalesBillDuplicate.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesBillDuplicate.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "WholeSalesBillDuplicate.rdlc"
                        End If

                    End If

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_" & ObjInfoCtl.ProcedureNameSalesBill, dtbReportData))
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PENDING_WHOLESALE_BILL_SUMMARY", dtbPendingBills))

                    ShowViewer.Show()

                End If

            End If


        Catch ex As Exception

            Call MsgBox(ex.Message)


            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local


            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & dtbReportData(0)("WholeSaleBillFileName")) Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("WholeSaleBillFileName")
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & dtbReportData(0)("WholeSaleBillFileName")
                End If

            Else
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "WholeSalesBillDuplicate.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesBillDuplicate.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "WholeSalesBillDuplicate.rdlc"
                End If

            End If


            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_" & ObjInfoCtl.ProcedureNameSalesBill, dtbReportData))


            ShowViewer.Show()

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
                dtbSalesEntry = oHeaderData.SelectAllWholeSalesRecordLegal(ObjInfoCtl.YearCode, ObjInfoCtl.datYearStartDate, ObjInfoCtl.datYearEndDate, ObjInfoCtl.CompanyCode, 1)
            Else
                dtbSalesEntry = oHeaderData.SelectAllWholeSalesRecordIllegal(ObjInfoCtl.YearCode, ObjInfoCtl.datYearStartDate, ObjInfoCtl.datYearEndDate, ObjInfoCtl.CompanyCode, 1)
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

        If txtItem.Text <> "" Then

            'bolAddClick = True

            If Val(txtNetRate.Text) = 0 Then
                If MsgBox("Net Rate Is Zero.... Continue...?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                    txtNetRate.Focus()
                    Exit Sub
                End If
            End If

            If Val(txtQuantity.Text) = 0 Then
                MsgBox("Quantity Can Not Be Zero...", MsgBoxStyle.OkOnly, "Quantity Required.")
                txtQuantity.Focus()
                Exit Sub
            End If

            dgSales.Rows.Add(1)

            intRowPosition = dgSales.Rows.Count - 1

            dblItemAmount = CDbl(txtNetRate.Text) * CDbl(txtQuantity.Text)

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
            dgSales.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = IIf(bolWithoutStockItem, "", strBarCode)
            dgSales.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = txtItem.Text

            dgSales.Item(Cons_Grid_Detail_DesignCode, intRowPosition).Value = txtDesignNo.Tag
            dgSales.Item(Cons_Grid_Detail_DesignName, intRowPosition).Value = txtDesignNo.Text
            dgSales.Item(Cons_Grid_Detail_SizeCode, intRowPosition).Value = txtSize.Tag
            dgSales.Item(Cons_Grid_Detail_SizeName, intRowPosition).Value = txtSize.Text
            dgSales.Item(Cons_Grid_Detail_ColorCode, intRowPosition).Value = txtColor.Tag
            dgSales.Item(Cons_Grid_Detail_ColorName, intRowPosition).Value = txtColor.Text
            dgSales.Item(Cons_Grid_Detail_LotNoCode, intRowPosition).Value = txtLotNo.Tag
            dgSales.Item(Cons_Grid_Detail_LotNoName, intRowPosition).Value = txtLotNo.Text

            dgSales.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = Format(CDbl(txtQuantity.Text), "#0.00")
            dgSales.Item(Cons_Grid_Detail_FreeQuantity, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_JobOrderDetailCode, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = strItemUOM
            dgSales.Item(Cons_Grid_Detail_PCs, intRowPosition).Value = txtPcs.Text
            dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(CDbl(txtRate.Text), "#0.00")
            dgSales.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value = Format(CDbl(txtDiscountPercentage.Text), "#0.0000")
            dgSales.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value = Format(CDbl(txtDiscount.Text), "#0.00")
            dgSales.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value = Format(CDbl(txtNetRate.Text), "#0.00")
            dgSales.Item(Cons_Grid_Detail_AddCharges, intRowPosition).Value = 0

            dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = Format(CDbl(txtNetRate.Text) * CDbl(txtQuantity.Text), "#0.00")
            dgSales.Item(Cons_Grid_Detail_ProfitAmount, intRowPosition).Value = dblProfitAmount
            dgSales.Item(Cons_Grid_Detail_ItemNotesCode, intRowPosition).Value = ""
            dgSales.Item(Cons_Grid_Detail_QuantityDescription, intRowPosition).Value = strQuantityDescription
            dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, intRowPosition).Value = dblItemOrigionalQuantity
            dgSales.Item(Cons_Grid_Detail_StockType, intRowPosition).Value = 0

            dgSales.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = dblVATPercentage
            dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value = dblAdditionalVATPercentage
            dgSales.Item(Cons_Grid_Detail_CSTPercentage, intRowPosition).Value = dblCSTPercentage

            dblActualRate = dblItemAmount
            dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = Math.Round(dblActualRate * dblVATPercentage * 0.01, 2)
            dgSales.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = Math.Round(dblActualRate * dblAdditionalVATPercentage * 0.01, 2)
            dgSales.Item(Cons_Grid_Detail_CSTAmount, intRowPosition).Value = Math.Round(dblActualRate * dblCSTPercentage * 0.01, 2)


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

    Private Sub cmbInvoiceType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbInvoiceType.SelectedIndexChanged
        If Not bolFormLoad Then
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                Call GetDefaultVoucherTypeDetail()
            End If

            If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_SERVICE Then

                pnlServiceTax.Visible = True

                txtServiceTaxPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.SERVICE_TAX, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                txtCessPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.EDUCATION_CESS, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                txtHigherCessPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.HIGHER_CESS, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)

                Call CalculateNetBillAmount(False)
            ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then

                pnlServiceTax.Visible = False

                If Not bolIsOutStateCustomer Then
                    txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                    txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                    txtCSTPercentage.Text = 0
                Else
                    txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                End If

                Call CalculateNetBillAmount(False)
            Else

                pnlServiceTax.Visible = False

                txtServiceTaxPercentage.Text = 0
                txtCessPercentage.Text = 0
                txtHigherCessPercentage.Text = 0
                txtVATPercentage.Text = 0
                txtAddVATPercentage.Text = 0
                Call CalculateNetBillAmount(False)

            End If

        End If
    End Sub

    Private Sub cmbTaxType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbTaxType.SelectedIndexChanged
        If Not bolFormLoad Then
            If dgSales.RowCount > 0 Then
                Call ChangeTaxTypeEffectToRecords()
            End If
        End If
    End Sub

    Private Sub ChangeTaxTypeEffectToRecords()
        Try

            For IntX As Integer = 0 To dgSales.RowCount - 1


                dblVATPercentage = dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value
                dblAdditionalVATPercentage = dgSales.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value
                dblCSTPercentage = dgSales.Item(Cons_Grid_Detail_CSTPercentage, IntX).Value

                dblRate = dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value

                If cmbTaxType.SelectedIndex = CONST_WHOLESALES_TAX_INCLUDE Then
                    dblItemDiscountPercentage = 100 - ((100 / (100 + dblVATPercentage + dblAdditionalVATPercentage + dblCSTPercentage)) * 100)
                    dblItemDiscountAmount = dblItemDiscountPercentage * dblRate * 0.01 * dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value

                    dgSales.Item(Cons_Grid_Detail_LessPercentage, IntX).Value = Format(dblItemDiscountPercentage, "#0.0000")
                    dgSales.Item(Cons_Grid_Detail_LessAmount, IntX).Value = Format(dblItemDiscountAmount, "#0.00")

                Else
                    dblItemDiscountPercentage = 0
                    dblItemDiscountAmount = 0

                    dgSales.Item(Cons_Grid_Detail_LessPercentage, IntX).Value = Format(dblItemDiscountPercentage, "#0.0000")
                    dgSales.Item(Cons_Grid_Detail_LessAmount, IntX).Value = Format(dblItemDiscountAmount, "#0.00")

                    dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value = Math.Round(dblItemAmount * dblVATPercentage * 0.01, 2)
                    dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value = Math.Round(dblItemAmount * dblAdditionalVATPercentage * 0.01, 2)

                End If

                dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value = Format(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value - Math.Round(dblRate * dblItemDiscountPercentage * 0.01, 2), "#0.00")
                dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value = Format(Math.Round(CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value), 2), "#0.00")

                dblItemAmount = dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value

                dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value = Math.Round(dblItemAmount * dblVATPercentage * 0.01, 2)
                dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value = Math.Round(dblItemAmount * dblAdditionalVATPercentage * 0.01, 2)
                dgSales.Item(Cons_Grid_Detail_CSTAmount, IntX).Value = Math.Round(dblItemAmount * dblCSTPercentage * 0.01, 2)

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


            If dgSales.RowCount > 0 Then

                oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)


                If oTagItemEnt IsNot Nothing Then
                    dblCostRate = oTagItemEnt.CostPrice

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
                    dblCostRate = 0
                End If

                If e.ColumnIndex = Cons_Grid_Detail_Quantity Then

                    grpNormalCalculator.Text = "Change Quantity"
                    grpNormalCalculator.Visible = True
                    grpNormalCalculator.BringToFront()

                    txtCalculatorValue.Text = CInt(dgSales.Item(Cons_Grid_Detail_Quantity, dgSales.CurrentRow.Index).Value)
                    txtCalculatorValue.Tag = CInt(dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, dgSales.CurrentRow.Index).Value)

                    txtCalculatorValue.Focus()

                ElseIf e.ColumnIndex = Cons_Grid_Detail_LessPercentage Then

                    '    oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)
                    grpNormalCalculator.Text = "Change Discount (%)"

                    grpNormalCalculator.Visible = True
                    grpNormalCalculator.BringToFront()
                    txtCalculatorValue.Text = CInt(dgSales.Item(Cons_Grid_Detail_LessPercentage, dgSales.CurrentRow.Index).Value)
                    txtCalculatorValue.Tag = 100
                    txtCalculatorValue.Focus()

                ElseIf e.ColumnIndex = Cons_Grid_Detail_LessAmount Then

                    'oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)
                    grpNormalCalculator.Text = "Change Discount Amount"
                    grpNormalCalculator.Visible = True
                    grpNormalCalculator.BringToFront()
                    txtCalculatorValue.Text = CInt(dgSales.Item(Cons_Grid_Detail_LessAmount, dgSales.CurrentRow.Index).Value)
                    txtCalculatorValue.Tag = CInt(dgSales.Item(Cons_Grid_Detail_Rate, dgSales.CurrentRow.Index).Value)
                    txtCalculatorValue.Focus()

                ElseIf e.ColumnIndex = Cons_Grid_Detail_NetRate Then

                    'oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)
                    grpNormalCalculator.Text = "Change Net Rate"
                    grpNormalCalculator.Visible = True
                    grpNormalCalculator.BringToFront()
                    txtCalculatorValue.Text = CInt(dgSales.Item(Cons_Grid_Detail_NetRate, dgSales.CurrentRow.Index).Value)

                    txtCalculatorValue.Tag = dblCostRate
                    txtCalculatorValue.Focus()


                ElseIf e.ColumnIndex = Cons_Grid_Detail_ItemImage Then

                    oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)
                    strStartUpPath = Application.StartupPath
                    If File.Exists(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oTagItemEnt.ImageName) Then
                        grpItemImage.Visible = True
                        picItemImage.BackgroundImage = New Bitmap(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oTagItemEnt.ImageName)
                        picItemImage.BackgroundImageLayout = ImageLayout.Stretch
                    Else
                        grpItemImage.Visible = False
                        picItemImage.BackgroundImage = Nothing
                    End If

                ElseIf e.ColumnIndex = Cons_Grid_Detail_Rate Then

                    'oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)
                    grpNormalCalculator.Text = "Change Net Rate"
                    grpNormalCalculator.Visible = True
                    grpNormalCalculator.BringToFront()
                    txtCalculatorValue.Text = CInt(dgSales.Item(Cons_Grid_Detail_Rate, dgSales.CurrentRow.Index).Value)
                    txtCalculatorValue.Tag = dblCostRate
                    txtCalculatorValue.Focus()

                ElseIf e.ColumnIndex = Cons_Grid_Detail_RecordDelete Then
                    Call btnDetailDelete_Click(sender, e)

                ElseIf e.ColumnIndex = Cons_Grid_Detail_AddNotes Then
                    'Call btnDetailDelete_Click(sender, e)
                    txtItemNotes.Visible = True
                    txtItemNotes.Text = dgSales.Item(Cons_Grid_Detail_ItemNotesCode, dgSales.CurrentRow.Index).Value
                    txtItemNotes.Focus()
                End If

            End If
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
                    ElseIf bolSalesManHelp Then
                        txtSalesMan.Text = ""
                        txtSalesMan.Focus()
                    ElseIf bolTransportHelp Then
                        txtTransport.Text = ""
                        txtTransport.Focus()
                    ElseIf bolAgentHelp Then
                        txtAgent.Text = ""
                        txtAgent.Focus()
                    ElseIf bolSalesHistory Then
                        txtItem.Text = ""
                        txtItem.Focus()
                    ElseIf bolTagItemHelp Then
                        txtItem.Text = ""
                        txtItem.Focus()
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
                    dtbTagItem = oTagItemData.SelectAllForSalesRecord(ObjInfoCtl.CompanyWiseSellItem, ObjInfoCtl.CompanyCode)
                Else
                    dtbTagItem = oTagItemData.SelectRetailSoldItemHelp(cmbCompany.SelectedValue, ObjInfoCtl.CompanyWiseSellItem, txtCustomer.Tag)
                End If


                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCustomerHelp = False
                bolTagItemHelp = True
                bolSalesManHelp = False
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
                SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_UOM).Visible = False

                SearchGrid.txtSearch.Text = txtItem.Text
                SearchGrid.txtSearch.Focus()

                lblHelpName.Text = "Item Help"
                lblInstruction.Text = "Press F7 To Add New Master Record"

            End If

        ElseIf e.KeyCode = Keys.Escape Then
            txtSalesMan.Focus()
        End If

    End Sub

    Private Sub GetSelectedItemDetail()

        Dim dtbBarCodeItem As DataTable

        Try

            If txtItem.Text <> "" Then
                'Abhishek Jain

                If chkReturnItem.Checked Then
                    dtbBarCodeItem = oTagItemData.GetBarCodeWiseReturnItem(oTagItemEnt.BarCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue, txtCustomer.Tag)
                Else

                    dtbBarCodeItem = oTagItemData.GetBarCodeWiseItem(oTagItemEnt.BarCode, CDate(dtpBillDate.Text), ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)

                End If



                If dtbBarCodeItem.Rows.Count > 0 Then

                    txtItem.Tag = dtbBarCodeItem.Rows(0)("TagItemCode")

                    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then


                        If Not bolIsOutStateCustomer Then
                            dblVATPercentage = dtbBarCodeItem.Rows(0)("VATPercentage")
                            dblAdditionalVATPercentage = dtbBarCodeItem.Rows(0)("AddVATPercentage")
                            dblCSTPercentage = 0
                        Else
                            dblVATPercentage = 0
                            dblAdditionalVATPercentage = 0
                            dblCSTPercentage = dtbBarCodeItem.Rows(0)("CSTPercentage")
                        End If

                    Else

                        dblVATPercentage = 0
                        dblAdditionalVATPercentage = 0
                        dblCSTPercentage = 0

                    End If

                    txtVATPercentage.Text = dblVATPercentage
                    txtAddVATPercentage.Text = dblAdditionalVATPercentage
                    txtCSTPercentage.Text = dblCSTPercentage

                    strItemName = dtbBarCodeItem.Rows(0)("ItemName")
                    strBarCode = dtbBarCodeItem.Rows(0)("BarCode")
                    dblItemOrigionalQuantity = dtbBarCodeItem.Rows(0)("Quantity")

                    lblStockQuantity.Text = dblItemOrigionalQuantity

                    'If ObjInfoCtl.CashDiscountOnWholeSaleBill = CONST_YES Then
                    '    If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CASH Then
                    '        dblRate = dtbBarCodeItem.Rows(0)("Rate") - dtbBarCodeItem.Rows(0)("Discount")
                    '    Else
                    '        dblRate = dtbBarCodeItem.Rows(0)("Rate")
                    '    End If
                    'Else
                    '    dblRate = dtbBarCodeItem.Rows(0)("Rate") - dtbBarCodeItem.Rows(0)("Discount")
                    'End If
                    dblRate = dtbBarCodeItem.Rows(0)("WholeSalesRate")


                    If cmbTaxType.SelectedIndex = CONST_WHOLESALES_TAX_INCLUDE Then
                        dblItemDiscountPercentage = 100 - ((100 / (100 + dblVATPercentage + dblAdditionalVATPercentage + dblCSTPercentage)) * 100)
                        dblItemDiscountAmount = dblItemDiscountPercentage * dblRate * 0.01
                        txtDiscountPercentage.Enabled = False
                        txtDiscount.Enabled = False
                    Else
                        dblItemDiscountPercentage = dtbBarCodeItem.Rows(0)("DiscountPercentage")
                        dblItemDiscountAmount = dtbBarCodeItem.Rows(0)("DiscountPercentage") * dblRate / 100
                        txtDiscountPercentage.Enabled = True
                        txtDiscount.Enabled = True
                    End If

                    dblNetRate = dblRate - dblItemDiscountAmount

                    dblItemCostPrice = dtbBarCodeItem.Rows(0)("CostRate")

                    intSalesHistoryItemCode = dtbBarCodeItem.Rows(0)("ItemCode")

                    strItemUOM = dtbBarCodeItem.Rows(0)("UOM")
                    dblQuantity = dtbBarCodeItem.Rows(0)("MinSellQuantity")
                    btyStockType = dtbBarCodeItem.Rows(0)("StockEntryType")
                    btyIsReturnItem = IIf(chkReturnItem.Checked, 1, 0)

                    txtLotNo.Tag = dtbBarCodeItem.Rows(0)("LotNoCode")
                    txtLotNo.Text = dtbBarCodeItem.Rows(0)("LotNo")

                    txtSize.Tag = dtbBarCodeItem.Rows(0)("SizeCode")
                    txtSize.Text = dtbBarCodeItem.Rows(0)("Size")

                    txtDesignNo.Tag = dtbBarCodeItem.Rows(0)("DesignCode")
                    txtDesignNo.Text = dtbBarCodeItem.Rows(0)("DesignNo")

                    txtColor.Tag = dtbBarCodeItem.Rows(0)("ColorCode")
                    txtColor.Text = dtbBarCodeItem.Rows(0)("Color")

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

            If oTagItemEnt Is Nothing Then
                oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, intChangeRowNumber).Value)
            End If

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
                    dblChangeDiscountAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intChangeRowNumber).Value)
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
                    dblChangeRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)

                    dblChangeDiscountPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_LessPercentage, intChangeRowNumber).Value)
                    dblChangeDiscountAmount = Math.Round(dblChangeRate * dblChangeDiscountPercentage * 0.01, 2)

                    dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value = dblChangeRate
                    dblChangeNetRate = Math.Round(dblChangeRate - (dblChangeDiscountAmount / dblChangeQuantity), 2)
                    dgSales.Item(Cons_Grid_Detail_NetRate, intChangeRowNumber).Value = dblChangeNetRate

                    dblChangeNetAmount = Math.Round(dgSales.Item(Cons_Grid_Detail_NetRate, intChangeRowNumber).Value * dblChangeQuantity, 2)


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
            dblCSTPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_CSTPercentage, intChangeRowNumber).Value)

            dblItemAmount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value)
            dblActualRate = dblItemAmount

            dgSales.Item(Cons_Grid_Detail_VATAmount, intChangeRowNumber).Value = Math.Round(dblActualRate * dblVATPercentage * 0.01, 2)
            dgSales.Item(Cons_Grid_Detail_AddVATAmount, intChangeRowNumber).Value = Math.Round(dblActualRate * dblAdditionalVATPercentage * 0.01, 2)
            dgSales.Item(Cons_Grid_Detail_CSTAmount, intChangeRowNumber).Value = Math.Round(dblActualRate * dblCSTPercentage * 0.01, 2)

            dgSales.Item(Cons_Grid_Detail_ProfitAmount, intChangeRowNumber).Value = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value) - (CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value) * dblItemCostPrice)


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
                        'If Val(txtCalculatorValue.Text) > Val(txtCalculatorValue.Tag) Then
                        '    If MsgBox("Quantity Not More Than " & txtCalculatorValue.Tag & vbCrLf & "Do You Want To Continue ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                        '        txtCalculatorValue.Text = ""
                        '        txtCalculatorValue.Focus()
                        '        Exit Sub
                        '    End If
                        'End If
                        dgSales.Item(Cons_Grid_Detail_Quantity, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")

                    Case Cons_Grid_Detail_LessAmount

                        'If Val(txtCalculatorValue.Text) > Val(txtCalculatorValue.Tag) Then
                        '    MsgBox("Discount Amount Should Not Be Greater Than " & txtCalculatorValue.Tag, MsgBoxStyle.Critical, Me.Text)
                        '    txtCalculatorValue.Text = ""
                        '    txtCalculatorValue.Focus()
                        '    Exit Sub
                        'End If

                        dgSales.Item(Cons_Grid_Detail_LessAmount, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")

                    Case Cons_Grid_Detail_LessPercentage
                        'If Val(txtCalculatorValue.Text) > Val(txtCalculatorValue.Tag) Then
                        '    MsgBox("Discount Percentage Should Not Be Greater Than " & txtCalculatorValue.Tag, MsgBoxStyle.Critical, Me.Text)
                        '    txtCalculatorValue.Text = ""
                        '    txtCalculatorValue.Focus()
                        '    Exit Sub
                        'End If
                        dgSales.Item(Cons_Grid_Detail_LessPercentage, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")

                    Case Cons_Grid_Detail_NetRate
                        'If Val(txtCalculatorValue.Text) < Val(txtCalculatorValue.Tag) Then
                        '    If MsgBox("Net Rate Should Not Be Less Than " & txtCalculatorValue.Tag & vbCrLf & "Do You Want To Continue ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                        '        txtCalculatorValue.Text = ""
                        '        txtCalculatorValue.Focus()
                        '        Exit Sub
                        '    End If
                        'End If
                        dgSales.Item(Cons_Grid_Detail_NetRate, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")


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

                Case Cons_Grid_Detail_LessAmount

                    If Val(txtCalculatorValue.Text) > Val(txtCalculatorValue.Tag) Then
                        MsgBox("Discount Amount Should Not Be Greater Than " & txtCalculatorValue.Tag, MsgBoxStyle.Critical, Me.Text)
                        txtCalculatorValue.Text = ""
                        txtCalculatorValue.Focus()
                        Exit Sub
                    End If

                    dgSales.Item(Cons_Grid_Detail_LessAmount, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")

                Case Cons_Grid_Detail_LessPercentage
                    If Val(txtCalculatorValue.Text) > Val(txtCalculatorValue.Tag) Then
                        MsgBox("Discount Percentage Should Not Be Greater Than " & txtCalculatorValue.Tag, MsgBoxStyle.Critical, Me.Text)
                        txtCalculatorValue.Text = ""
                        txtCalculatorValue.Focus()
                        Exit Sub
                    End If
                    dgSales.Item(Cons_Grid_Detail_LessPercentage, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")

                Case Cons_Grid_Detail_NetRate
                    If Val(txtCalculatorValue.Text) < Val(txtCalculatorValue.Tag) Then
                        If MsgBox("Net Rate Should Not Be Less Than " & txtCalculatorValue.Tag & vbCrLf & "Do You Want To Continue ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                            txtCalculatorValue.Text = ""
                            txtCalculatorValue.Focus()
                            Exit Sub
                        End If
                    End If
                    dgSales.Item(Cons_Grid_Detail_NetRate, dgSales.CurrentRow.Index).Value = Format(CDbl(txtCalculatorValue.Text), "#0.00")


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

    Private Sub txtQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.Validated
        If Not bolWithoutStockItem Then

            If (Val(txtQuantity.Text) > Val(lblStockQuantity.Text)) Then
                If MsgBox("Quantity Not In Stock.. Continue ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                    MsgBox("Quantity Not More than current Stock..!")
                    txtQuantity.Text = ""
                    txtQuantity.Focus()
                Else
                    If Val(txtQuantity.Text) > 0 Then
                        txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtNetRate.Text), "#0.00")
                        txtPcs.Text = txtQuantity.Text
                    End If
                End If

            Else
                If Val(txtQuantity.Text) > 0 Then
                    txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtNetRate.Text), "#0.00")
                    txtPcs.Text = txtQuantity.Text
                End If
            End If
        Else
            If Val(txtQuantity.Text) > 0 Then
                txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtNetRate.Text), "#0.00")
                txtPcs.Text = txtQuantity.Text
            End If
        End If


    End Sub

    Private Sub txtDiscountPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscountPercentage.Validated
        If Val(txtDiscountPercentage.Text) > 0 Then
            txtDiscount.Text = Format(Math.Round(CDbl(txtRate.Text) * CDbl(txtDiscountPercentage.Text) * 0.01, 2), "#0.00")
            txtNetRate.Text = Format(CDbl(txtRate.Text) - CDbl(txtDiscount.Text), "#0.00")
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtNetRate.Text), "#0.00")
            txtDiscountPercentage.Text = Format(CDbl(txtDiscountPercentage.Text), "#0.0000")
        End If
    End Sub

    Private Sub txtDiscount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscount.Validated
        If Val(txtDiscount.Text) > 0 Then
            txtDiscount.Text = Format(CDbl(txtDiscount.Text), "#0.00")
            txtDiscountPercentage.Text = Format((CDbl(txtDiscount.Text) * 100) / CDbl(txtRate.Text), "#0.0000")
            txtNetRate.Text = Format(CDbl(txtRate.Text) - CDbl(txtDiscount.Text), "#0.00")
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtNetRate.Text), "#0.00")
        End If
    End Sub

    Private Sub txtVATAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVATAmount.Validated
        If Val(txtVATAmount.Text) > 0 Then
            txtVATAmount.Text = Format(CDbl(txtVATAmount.Text), "#0.00")
        Else
            txtVATAmount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(False)

    End Sub

    Private Sub txtFinalDiscountPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscountPercentage.Validated
        If Val(txtFinalDiscountPercentage.Text) > 0 Then
            txtFinalDiscount.Text = Format(Math.Round(CDbl(txtGrossAmount.Text) * CDbl(txtFinalDiscountPercentage.Text) * 0.01, 2), "#0.00")
        Else
            txtFinalDiscount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(False)

    End Sub
    Private Sub txtFinalDiscount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscount.Validated
        'If Val(txtFinalDiscountPercentage.Text) > 0 Then
        '    txtFinalDiscount.Text = Format(Math.Round(CDbl(txtGrossAmount.Text) * CDbl(txtFinalDiscountPercentage.Text) * 0.01, 2), "#0.00")
        'Else
        '    txtFinalDiscount.Text = Format(0, "#0.00")
        'End If

        Call CalculateNetBillAmount(False)

    End Sub

    Private Sub txtAddVATAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAddVATAmount.Validated

        If Val(txtAddVATAmount.Text) > 0 Then
            txtAddVATAmount.Text = Format(CDbl(txtAddVATAmount.Text), "#0.00")
        Else
            txtAddVATAmount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(False)

    End Sub

    Private Sub txtCSTAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCSTAmount.Validated
        If Val(txtCSTAmount.Text) > 0 Then
            txtCSTAmount.Text = Format(CDbl(txtCSTAmount.Text), "#0.00")
        Else
            txtCSTAmount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(False)

    End Sub

    Private Sub txtAdditionalAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdditionalAmount.LostFocus
        Call CalculateNetBillAmount(False)
        txtAdditionalAmount.Text = Format(Val(txtAdditionalAmount.Text), "#0.00")
    End Sub

    Private Sub txtFreightAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFreightAmount.Validated
        Call CalculateNetBillAmount(False)
        txtFreightAmount.Text = Format(Val(txtFreightAmount.Text), "#0.00")
    End Sub

    Private Sub txtRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRate.Validated
        txtDiscount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text) * CDbl(txtDiscountPercentage.Text) * 0.01, "#0.00")
        txtNetRate.Text = Format(CDbl(txtRate.Text) - (CDbl(txtRate.Text) * CDbl(txtDiscountPercentage.Text) * 0.01), "#0.00")
        txtAmount.Text = Format(CDbl(txtNetRate.Text) * CDbl(txtQuantity.Text), "#0.00")
        txtRate.Text = Format(CDbl(txtRate.Text), "#0.00")
    End Sub

    Private Sub btnInchCalculator_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnInchCalculator.Click
        grpMeterCalculator.Visible = True
        grpMeterCalculator.BringToFront()
        Call ResetCalculatorControl()
        txtCalculatorQuantity.Focus()
    End Sub

    Private Sub btnInchCalculatorClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnInchCalculatorClose.Click

        If Val(txtCalculatorHeight.Text) > 0 And Val(txtCalculatorWidth.Text) > 0 Then

            txtQuantity.Text = Math.Round(((CDbl(txtCalculatorHeight.Text) * CDbl(txtCalculatorWidth.Text)) / txtCalculatorFactor.Text) * CDbl(txtCalculatorPcs.Text), oUOMEnt.DecimalPlace)
            txtAmount.Text = Format(Math.Round(CDbl(txtQuantity.Text) * CDbl((txtRate.Text)), 2), "#0.00")
            txtPcs.Text = txtCalculatorPcs.Text
            grpQuantityCalculator.Visible = False

            strQuantityDescription = txtCalculatorHeight.Text & " X " & txtCalculatorWidth.Text

            txtRate.Focus()
            txtRate.SelectAll()

        Else

            Call MsgBox("Please Enter Proper Data..!", MsgBoxStyle.Information, Me.Text)
            txtCalculatorHeight.Focus()

        End If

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

    Private Sub txtDesignNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDesignNo.Validated
        Dim myDataView As DataView
        Dim objDBError As New Business.DBError

        Try

            If txtDesignNo.Text <> "" Then

                myDataView = New DataView(dtbDesignNO)
                myDataView.RowFilter = "DesignNoName Like '" & txtDesignNo.Text & "'"

                If myDataView.Count > 0 Then
                    txtDesignNo.Tag = myDataView.Item(0)("DesignNoCode")
                Else
                    If MsgBox("Do You Want To Add New Design No ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                        With oDesignNoEnt
                            .Name = txtDesignNo.Text
                        End With

                        objDBError = oDesignNoData.InsertRecord(oDesignNoEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            txtDesignNo.Tag = objDBError.ReturnCode
                        End If

                        dtbDesignNO = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    Else
                        txtDesignNo.Text = ""
                    End If

                End If

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#Region " Size Textbox "
    Private Sub txtSize_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSize.LostFocus
        If txtSize.Text = "" Then
            txtSize.Tag = 0
        End If
    End Sub

    Private Sub txtSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSize.KeyUp

        If e.KeyCode <> Keys.Tab And txtSize.Text <> "" Then

            bolCustomerHelp = False
            bolTagItemHelp = False
            bolSalesManHelp = False
            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolAgentHelp = False
            bolTransportHelp = False
            bolSizeHelp = True
            bolColorHelp = False
            bolLotNoHelp = False
            bolItemNotesHelp = False
            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbSize
            SearchGrid.HelpField = "SizeName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtSize.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Size Help"

        End If
    End Sub

#End Region

#Region " Color Textbox "
    Private Sub txtColor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtColor.LostFocus
        If txtColor.Text = "" Then
            txtColor.Tag = 0
        End If
    End Sub

    Private Sub txtColor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtColor.KeyUp

        If e.KeyCode <> Keys.Tab And txtColor.Text <> "" Then

            bolCustomerHelp = False
            bolTagItemHelp = False
            bolSalesManHelp = False
            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolAgentHelp = False
            bolTransportHelp = False
            bolSizeHelp = False
            bolColorHelp = True
            bolLotNoHelp = False
            bolItemNotesHelp = False
            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbColor
            SearchGrid.HelpField = "ColorName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtColor.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Color Help"

        End If
    End Sub

#End Region

#Region " Lot NO Textbox "
    Private Sub txtLotNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLotNo.LostFocus
        If txtLotNo.Text = "" Then
            txtLotNo.Tag = 0
        End If
    End Sub

    Private Sub txtLotNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLotNo.KeyUp

        If e.KeyCode <> Keys.Tab And txtLotNo.Text <> "" Then

            bolCustomerHelp = False
            bolTagItemHelp = False
            bolSalesManHelp = False
            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False
            bolAgentHelp = False
            bolTransportHelp = False
            bolSizeHelp = False
            bolColorHelp = False
            bolLotNoHelp = True
            bolItemNotesHelp = False
            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbLotNo
            SearchGrid.HelpField = "LotNoName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtLotNo.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Lot No Help"

        End If
    End Sub

#End Region

    'Private Sub dtpBillDate_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtpBillDate.KeyUp
    '    If e.KeyCode = Keys.Enter Then
    '        SendKeys.Send("{TAB}")
    '    End If
    'End Sub

    'Private Sub dtpDueDate_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtpDueDate.KeyDown
    '    If e.KeyCode = Keys.Enter Then
    '        SendKeys.Send("{TAB}")
    '    End If
    'End Sub
    'Private Sub dtpLRDate_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtpLRDate.KeyDown
    '    If e.KeyCode = Keys.Enter Then
    '        SendKeys.Send("{TAB}")
    '    End If
    'End Sub

    Private Sub cmbCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbCompany.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbInvoiceType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbInvoiceType.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbSalesType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbSalesType.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbTaxType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbTaxType.KeyUp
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


    Private Sub txtServiceTaxPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtServiceTaxPercentage.Validated

        If Val(txtServiceTaxPercentage.Text) = 0 Then
            txtServiceTaxPercentage.Text = 0
        End If

        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtCessPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCessPercentage.Validated
        If Val(txtCessPercentage.Text) = 0 Then
            txtCessPercentage.Text = 0
        End If
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtHigherCessPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtHigherCessPercentage.Validated
        If Val(txtHigherCessPercentage.Text) = 0 Then
            txtHigherCessPercentage.Text = 0
        End If
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub dgSales_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgSales.KeyDown
        If e.KeyCode = Keys.Delete Then
            Me.btnDetailDelete_Click(sender, e)
        End If
    End Sub

    Private Sub txtAddVATPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAddVATPercentage.Validated
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtVATPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVATPercentage.Validated
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtCSTPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCSTPercentage.Validated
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

    Private Sub btnExtraFields_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExtraFields.Click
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

    'Private Sub dgSales_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgSales.SelectionChanged
    '    txtDesignNo.Text = dgSales.Item(Cons_Grid_Detail_DesignName, dgSales.CurrentRow.Index).Value
    '    txtLotNo.Text = dgSales.Item(Cons_Grid_Detail_LotNoName, dgSales.CurrentRow.Index).Value
    '    txtSize.Text = dgSales.Item(Cons_Grid_Detail_SizeName, dgSales.CurrentRow.Index).Value
    '    txtColor.Text = dgSales.Item(Cons_Grid_Detail_ColorName, dgSales.CurrentRow.Index).Value
    'End Sub

#Region " Quantity Calculator "

    'Private Sub btnCalculator_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCalculator.Click
    '    grpMeterCalculator.Visible = True
    '    grpMeterCalculator.BringToFront()
    '    Call ResetCalculatorControl()
    '    txtCalculatorQuantity.Focus()
    'End Sub

    Private Sub btnCalculatorClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCalculatorMeterClose.Click
        grpMeterCalculator.Visible = False
        txtQuantity.Text = Format(CDbl(txtMeterCalculatorTotalQuantity.Text), strQuantityDecimalFormat)
        txtPcs.Text = Format(CDbl(txtMeterCalculatorTotalPcs.Text), "#0.00")
        strQuantityDescription = txtCalculatorText.Text
        txtNetRate.Focus()
    End Sub

    Private Sub btnCalculatorAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCalculatorMeterAdd.Click



        If CDbl(txtMeterCalculatorTotalQuantity.Text + (txtCalculatorQuantity.Text * txtCalculatorMeterPcs.Text)) > dblItemOrigionalQuantity Then


            txtCalculatorText.Text = txtCalculatorText.Text & "{" & txtCalculatorQuantity.Text & " * " & txtCalculatorMeterPcs.Text & "}"
            txtMeterCalculatorTotalQuantity.Text = Format(CDbl(txtMeterCalculatorTotalQuantity.Text + (txtCalculatorQuantity.Text * txtCalculatorMeterPcs.Text)), strQuantityDecimalFormat)

            txtMeterCalculatorTotalPcs.Text = Format(Val(txtMeterCalculatorTotalPcs.Text) + Val(txtCalculatorMeterPcs.Text), "#0.00")

        Else



            txtCalculatorText.Text = txtCalculatorText.Text & "{" & txtCalculatorQuantity.Text & " * " & txtCalculatorMeterPcs.Text & "}"
            txtMeterCalculatorTotalQuantity.Text = Format(CDbl(txtMeterCalculatorTotalQuantity.Text + (txtCalculatorQuantity.Text * txtCalculatorMeterPcs.Text)), strQuantityDecimalFormat)

            txtMeterCalculatorTotalPcs.Text = Format(Val(txtMeterCalculatorTotalPcs.Text) + Val(txtCalculatorMeterPcs.Text), "#0.00")



        End If

        txtCalculatorQuantity.Text = 0
        txtCalculatorMeterPcs.Text = 0
        txtQtyPcs.Text = 1
        txtCalculatorQuantity.Focus()

    End Sub

    Private Sub txtCalculatorQuantity_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCalculatorQuantity.KeyDown
        If e.KeyCode = Keys.Escape Then
            Call btnCalculatorClose_Click(sender, e)
        End If
    End Sub

    Private Sub txtCalculatorQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCalculatorQuantity.Validated
        If Val(txtCalculatorQuantity.Text) > 0 Then
            txtCalculatorQuantity.Text = Format(CDbl(txtCalculatorQuantity.Text), strQuantityDecimalFormat)
        Else
            txtCalculatorQuantity.Text = 0
        End If

    End Sub

    Private Sub txtCalculatorPcs_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCalculatorMeterPcs.Validated
        If Val(txtCalculatorMeterPcs.Text) > 0 Then
            txtCalculatorMeterPcs.Text = Format(CDbl(txtCalculatorMeterPcs.Text), strQuantityDecimalFormat)
        Else
            txtCalculatorMeterPcs.Text = 0
        End If
    End Sub

    Private Sub btnCalculatorRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCalculatorRemove.Click
        Call ResetCalculatorControl()
    End Sub

    Private Sub ResetCalculatorControl()
        txtCalculatorMeterPcs.Text = ""
        txtCalculatorQuantity.Text = ""
        txtMeterCalculatorTotalQuantity.Text = ""
        txtCalculatorText.Text = ""

        txtMeterCalculatorTotalPcs.Text = 0
        txtMeterCalculatorTotalQuantity.Text = 0
    End Sub

#End Region

    Private Sub Form402ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub dtpBillDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpBillDate.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtEstimate.Focus()
        End If
    End Sub
End Class