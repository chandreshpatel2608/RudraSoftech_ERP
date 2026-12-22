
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
''LotnoCode = Tno(ChalanNo)
Public Class frm2Embrodary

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
    Private Const Cons_Grid_Detail_Date As Byte = 1
    Private Const Cons_Grid_Detail_Tno As Byte = 2
    Private Const Cons_Grid_Detail_ItemCode As Byte = 3 
    Private Const Cons_Grid_Detail_ItemName As Byte = 4
    Private Const Cons_Grid_Detail_Quantity As Byte = 5
    Private Const Cons_Grid_Detail_Rate As Byte = 6
    Private Const Cons_Grid_Detail_Amount As Byte = 7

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

    Dim oHeaderData As New Business.EmbrodaryHeader
    Dim oHeaderEnt As New Entities.SalesHeader

    Dim oDetailData As New Business.EmbrodaryDetail
    Dim oDetailEnt As New Entities.SalesDetail

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem


    Dim oItemEnt As New Entities.Item
    Dim oItemData As New Business.Item
    Dim dtbWithoutStockItem As DataTable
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


    Dim OTransportData As New Business.Transport
    Dim OTransportEnt As New Entities.Transport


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

    Dim dtbCompany As New DataTable
    Dim dtbSearchCompany As New DataTable
    Dim dtbCustomerItemWiseSales As New DataTable

    ' Dim dtbAgent As New DataTable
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

            Me.BackColor = Drawing.Color.Linen

            Me.tabEntry.BackColor = Drawing.Color.Linen
            Me.tabSearch.BackColor = Drawing.Color.Linen
            Me.pnlEntry.BackColor = Drawing.Color.Linen
            Me.pnlSearch.BackColor = Drawing.Color.Linen
            Me.grpBillSummary.BackColor = Drawing.Color.Linen
            Me.grpCustomer.BackColor = Drawing.Color.Linen
            Me.grpAdditionalDetail.BackColor = Drawing.Color.Linen
            Me.grpBillDetail.BackColor = Drawing.Color.Linen
            Me.grpItemDetail.BackColor = Drawing.Color.Linen
            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

            lblCustomerBalance.ForeColor = Drawing.Color.Red
            'Me.txtEstimate.Text = oHeaderData.SelectMaxEstimateNo(cmbCompany.SelectedValue, ObjInfoCtl.YearCode)

        Else

            Me.BackColor = Drawing.Color.Linen
            Me.tabEntry.BackColor = Drawing.Color.Linen
            Me.tabSearch.BackColor = Drawing.Color.Linen
            Me.pnlEntry.BackColor = Drawing.Color.Linen
            Me.pnlSearch.BackColor = Drawing.Color.Linen
            Me.grpBillSummary.BackColor = Drawing.Color.Linen
            Me.grpAdditionalDetail.BackColor = Drawing.Color.Linen
            Me.grpBillDetail.BackColor = Drawing.Color.Linen
            Me.grpItemDetail.BackColor = Drawing.Color.Linen
            Me.grpCustomer.BackColor = Drawing.Color.Linen
            Me.grpBillSummary.BackColor = Drawing.Color.Linen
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


            dtbTransport = OTransportData.SelectAllTransportForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbWithoutStockItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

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

         
        ElseIf e.KeyCode = Keys.F9 Then

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            Call GetDefaultVoucherTypeDetail()

        ElseIf e.KeyCode = Keys.Escape Then

            If pnlHelpGrid.Visible = True Then
                pnlHelpGrid.Visible = False
                pnlHelpGrid.SendToBack()

                If bolCustomerHelp Then
                    txtCustomer.Focus() 
                End If

            End If

        End If

    End Sub

#End Region

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()
        Dim objDBError As New Business.DBError
        With Me

            .dtpBillDate.Text = Format(Date.Today, "dd/MM/yyyy") 
            .lblCustomerBalance.Text = ""


            .cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_RETAIL
            .cmbSalesType.SelectedIndex = ObjInfoCtl.WholeSalesDefaultSalesType
            .cmbCompany.Enabled = True
            .cmbInvoiceType.Enabled = True

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call GetDefaultVoucherTypeDetail()
            bolDocumentNoChange = False 
            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""  
            .txtFinalDiscount.Text = Format(0, "#0.00")
            .txtFinalDiscountPercentage.Text = Format(0, "#0.00")
            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtSalesReturnAmount.Text = Format(0, "#0.00")
             
            .txtVATPercentage.Text = Format(0, "#0.00")
            .txtAddVATPercentage.Text = Format(0, "#0.00")
            .txtCSTPercentage.Text = Format(0, "#0.00") 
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
            .txtRoundOffAmount.Text = Format(0, "#0.00")

            .dgSales.Rows.Clear()
            .dgSales.RowCount = 0

            intSelectedCode = 0

            dblFinalDiscountPercentage = 0

            '  dgItemSummary.Columns(Cons_Grid_Detail_Code).HeaderText = dgSales.RowCount
            dgItemSummary.Columns(1).HeaderText = ""
            dgItemSummary.Columns(2).HeaderText = ""
            dgItemSummary.Columns(3).HeaderText = ""
            .bolIsOutStateCustomer = False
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
            intItemCode = 0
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
            dblVATPercentage = 0
            dblCSTPercentage = 0
            dblAdditionalVATPercentage = 0

            btyIsReturnItem = 0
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
                txtBillNo.Text = strDocumentNo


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


    Private Sub txtJobOrderNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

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







#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()



        If bolCustomerHelp Then
            txtCustomer.Tag = 0
            txtCustomer.Text = ""
            txtCustomer.Focus()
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

                'dtpDueDate.Text = CDate(dtpBillDate.Text).AddDays(OCustomerEnt.CreditDays)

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


            Else
                bolIsOutStateCustomer = False
            End If

            If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                If Not bolIsOutStateCustomer Then
                    txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                    txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                    ' txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)

                Else
                    'txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, dtpBillDate.Value, cmbCompany.SelectedValue)
                    'txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, dtpBillDate.Value, cmbCompany.SelectedValue)
                    txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                End If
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

                    ' If dgSales.Item(Cons_Grid_Detail_IsReturnItem, intI).Value = 0 Then
                    dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value) 
                    dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                    'dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)
                    'Else
                    '    dblSalesReturnAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    '    dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    '    dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                    '    dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)
                    'End If


                End If

            Next

            ' dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = dgSales.RowCount
            dgItemSummary.Columns(1).HeaderText = Format(dblGridTotalQuantity, "#0.000")
            dgItemSummary.Columns(2).HeaderText = Format(dblGridTotalRate, "#0.00")
            dgItemSummary.Columns(3).HeaderText = Format(dblGridTotalAmount, "#0.00")

            txtGrossAmount.Text = Format(dblGridTotalAmount, "#0.00")
            txtSalesReturnAmount.Text = Format(dblSalesReturnAmount, "#0.00")

        Else
            dblSalesReturnAmount = CDbl(txtSalesReturnAmount.Text)
            dblGrossAmount = CDbl(txtGrossAmount.Text)
            dblTotalVATAmount = CDbl(txtVATAmount.Text)
            dblTotalAddVATAmount = CDbl(txtAddVATAmount.Text)
            dblTotalCSTAmount = CDbl(txtCSTAmount.Text)
        End If


        If ObjInfoCtl.SetItemWiseTaxInWholeSales = CONST_YES Then
            txtVATAmount.Text = Format(dblTotalVATAmount, "#0.00")
            txtAddVATAmount.Text = Format(dblTotalAddVATAmount, "#0.00")
            txtCSTAmount.Text = Format(dblTotalCSTAmount, "#0.00")
        Else
            txtVATAmount.Text = Format(Math.Round((txtGrossAmount.Text) * CDbl(txtVATPercentage.Text) * 0.01, 2), "#0.00")
            txtAddVATAmount.Text = Format(Math.Round((txtGrossAmount.Text) * CDbl(txtAddVATPercentage.Text) * 0.01, 2), "#0.00")
            txtCSTAmount.Text = Format(Math.Round((txtGrossAmount.Text) * CDbl(txtCSTPercentage.Text) * 0.01, 2), "#0.00")
        End If


        'Total

        txtNetBillAmount.Text = CDbl(txtGrossAmount.Text) - CDbl(txtSalesReturnAmount.Text) - CDbl(txtFinalDiscount.Text) + CDbl(txtVATAmount.Text) + CDbl(txtAddVATAmount.Text) + CDbl(txtCSTAmount.Text) + CDbl(txtFreightAmount.Text) + CDbl(txtAdditionalAmount.Text)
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
                .txtBillNo.Text = oHeaderEnt.DocumentNo


                DocumentNoPrefix = oHeaderEnt.DocumentNoPrefix
                DocumentNoSufix = oHeaderEnt.DocumentNoSufix
                strDocumentNo = oHeaderEnt.DocumentNo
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
                        dgSales.Item(Cons_Grid_Detail_Date, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("chalandate")
                        dgSales.Item(Cons_Grid_Detail_Tno, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("LotnoCode")
                        dgSales.Item(Cons_Grid_Detail_ItemName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemName")
                        dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Quantity")
                        dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Rate")
                        dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Amount")
                        'If dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem") = CONST_YES Then
                        '    dgSales.Rows(intSalesDetail).DefaultCellStyle.ForeColor = Drawing.Color.Red

                        '    dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                        '    dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                        '    dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                        'Else
                        dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                        dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                        dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                        'End If 
                    Next 
                    'dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = dgSales.RowCount
                    dgItemSummary.Columns(1).HeaderText = Format(dblGridTotalQuantity, "#0.000")
                    dgItemSummary.Columns(3).HeaderText = Format(dblGridTotalAmount, "#0.00")
                    dgItemSummary.Columns(2).HeaderText = Format(dblGridTotalRate, "#0.00")

                End If
            End With


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    'Private Function SaveILLegalBill() As Boolean
    '    Dim objDBError As New DBError


    '    Try


    '        With oHeaderEnt

    '            .DiscountAmount = CDbl(txtFinalDiscount.Text)
    '            .DiscountPercentage = dblFinalDiscountPercentage
    '            .SalesReturnAmount = CDbl(txtSalesReturnAmount.Text)
    '            .GrossAmount = CDbl(txtGrossAmount.Text)
    '            .InterestRate = 0
    '            .NetAmount = CDbl(txtNetBillAmount.Text)
    '            .TotalProfitAmount = dblTotalProfitAmount
    '            .RoundOffAmount = CDbl(txtRoundOffAmount.Text)
    '            .ReceivedAmount = CDbl(txtReceivedAmount.Text)
    '            .ReceivedAmountCard = 0
    '            .OutStandingAmount = txtOutStandingAmount.Text
    '            .AdditionalCharges = CDbl(txtAdditionalAmount.Text)
    '            .AdditionalVAT = txtAddVATAmount.Text
    '            .VATAmount = txtVATAmount.Text
    '            .CompanyCode = cmbCompany.SelectedValue
    '            .CustomerCityCode = 0
    '            .CustomerCode = CInt(txtCustomer.Tag)
    '            .DocumentDate = CDate(dtpBillDate.Text)
    '            .DocumentNo = strDocumentNo
    '            .DocumentNoPrefix = DocumentNoPrefix
    '            .DocumentNoSufix = DocumentNoSufix
    '            .DueDate = CDate(dtpDueDate.Text)
    '            .Notes = CStr(txtNotes.Text)
    '            .PerDayInterest = 0
    '            .SalesManCode = 0
    '            .SalesType = cmbSalesType.SelectedIndex
    '            .UserCode = ObjInfoCtl.UserCode
    '            .VoucherTypeCode = intVoucherType
    '            .YearCode = ObjInfoCtl.YearCode
    '            .InvoiceType = cmbInvoiceType.SelectedIndex
    '            .CustomerName = Me.txtCustomer.Text
    '            .CityName = ""
    '            .Address1 = ""
    '            .Address2 = ""
    '            .DeliveryDateTime = "1900-01-01"
    '            .TrialDateTime = "1900-01-01"
    '            .CardSwapPercentage = 0
    '            .VATPercentage = txtVATPercentage.Text
    '            .AddVATPercentage = txtAddVATPercentage.Text
    '            .CSTPercentage = txtCSTPercentage.Text
    '            .CSTAmount = txtCSTAmount.Text
    '            .EstimateCode = txtEstimate.Tag
    '            .AgentCode = 0
    '            .TransportCode = txtTransport.Tag
    '            .LRNo = txtLRNo.Text
    '            .FreightPercentage = txtFreightPercentage.Text
    '            .FreightAmount = txtFreightAmount.Text
    '            .EstimateNo = txtEstimate.Text
    '            .EstimateDate = CDate(dtpBillDate.Text)
    '            .LRDate = CDate(dtpLRDate.Text)
    '            .BaleNo = txtBaleNo.Text
    '            .TaxInRate = 0
    '            .EntryTime = datEntryTime
    '            .ServiceTaxPercentage = 0
    '            .ServiceTaxAmount = 0
    '            .CessAmount = 0
    '            .CessPercentage = 0
    '            .HigherCessPercentage = 0
    '            .HigherCessAmount = 0
    '            .Notes = txtNotes.Text
    '        End With

    '        'If bolAddRecord Then

    '        If bolEditRecord Then
    '            objDBError = oHeaderData.DeleteRecord(intSelectedCode, ObjInfoCtl.CompanyCode)
    '        End If

    '        objDBError = oHeaderData.InsertIllegalRecordWholeSales(oHeaderEnt, _
    '                                                     intSalesLedgerAccount, _
    '                                                     intCashLedgerAccount, _
    '                                                     intCardLedgerAccount)

    '        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
    '            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '            Return False
    '            Exit Function
    '        Else

    '            intSelectedCode = objDBError.ReturnCode
    '            'Insert Sales Records
    '            For IntX As Integer = 0 To dgSales.Rows.Count - 1

    '                If dgSales.Item(Cons_Grid_Detail_RowStatus, IntX).Value <> GridRowStatus.Delete Then
    '                    With oDetailEnt
    '                        .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
    '                        .HeaderCode = intSelectedCode
    '                        .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
    '                        .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
    '                        .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
    '                        .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
    '                        .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
    '                        .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
    '                        .CSTPercentage = 0
    '                        .CSTAmount = 0
    '                        .SalesStockEntryType = CONST_ENTRYTYPE_ILLEGAL
    '                        .Delivered = CONST_YES
    '                        .SalesManCode = 0
    '                        .ItemNotes = ""
    '                        .QuantityDescription = ""
    '                    End With

    '                    objDBError = oDetailData.InsertSalesIllegalRecord(oDetailEnt)

    '                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
    '                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '                    End If
    '                End If
    '            Next
    '        End If

    '        Return True

    '    Catch ex As Exception
    '        Call MsgBox(ex.Message)
    '    End Try
    'End Function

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
                .DueDate = CDate(dtpBillDate.Text)
                .Notes = ""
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
                .VATPercentage = txtVATPercentage.Text
                .AddVATPercentage = txtAddVATPercentage.Text
                .CSTPercentage = txtCSTPercentage.Text
                .CSTAmount = txtCSTAmount.Text
                .EstimateCode = txtBillNo.Text
                .AgentCode = 0
                .TransportCode = 0
                .LRNo = 0
                .FreightPercentage = txtFreightPercentage.Text
                .FreightAmount = txtFreightAmount.Text
                .EstimateNo = txtBillNo.Text
                .EstimateDate = CDate(dtpBillDate.Text)
                .LRDate = CDate(DateTime.Now)
                .BaleNo = 0
                .TaxInRate = 0
                .EntryTime = datEntryTime
                .ServiceTaxPercentage = 0
                .ServiceTaxAmount = 0
                .CessPercentage = 0
                .CessAmount = 0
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
                            '.TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                            .QuantityDescription = ""
                            .IsReturnItem = 0
                            .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                            .LotNoCode = CDbl(dgSales.Item(Cons_Grid_Detail_Tno, IntX).Value)
                            .CSTPercentage = 0
                            .CSTAmount = 0
                            .DesignCode = 0
                            .ColorCode = 0
                            .SizeCode = 0
                            .SalesStockEntryType = CONST_ENTRYTYPE_LEGAL
                            .Delivered = CONST_YES
                            .SalesManCode = 0
                            .ChalanDate = CDate(dgSales.Item(Cons_Grid_Detail_Date, IntX).Value)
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
                    If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                        PrintSalesBill(False)
                    Else
                        PrintSalesBill(True)
                    End If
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
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "Challan.rdlc"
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
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "Challan.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "Challan.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "Challan.rdlc"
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
    Private Sub PrintSalesBill(Optional ByVal Notgst As Boolean = False)

        Dim ShowViewer As New frmReportViewer
        Dim OSalesHeaderData As New Business.EmbrodaryHeader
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
                Else
                    p(2) = New ReportParameter("OrigionalDuplicate", "Duplicate")
                End If

                p(3) = New ReportParameter("InvoiceType", "")
                p(4) = New ReportParameter("TotalProfitCode", 0)

                strCompanyAddress = dtbReportData(0)("CompanyAddress1") & dtbReportData(0)("CompanyAddress2")
                strCompanyCity = dtbReportData(0)("CompanyCity")
                strAmountInWord = oGetData.AmtInWord(Math.Abs(CDbl(dtbReportData(0)("NetAmount"))))
                totalTax = CDbl(dtbReportData(0)("AdditionalVAT")) + CDbl(dtbReportData(0)("VATAmount"))
                strContactDetail = oGetData.AmtInWord(Math.Abs(totalTax))

                p(5) = New ReportParameter("Address", strCompanyAddress)
                p(6) = New ReportParameter("City", strCompanyCity)
                p(7) = New ReportParameter("ContactDetail", strContactDetail)
                p(8) = New ReportParameter("AmountInWord", strAmountInWord)

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")) Then

                    If Notgst = True Then
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\aEmbordaryBill.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")
                    End If
                Else
                    If Notgst = True Then
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\aEmbordaryBill.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & dtbReportData(0)("SalesBillFileName")
                    End If

                End If

                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")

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
                p(6) = New ReportParameter("City", strCompanyCity)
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
                ShowViewer.Show()

                ' End If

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



#Region " Detail Sales Delete Button "

    Private Sub btnDetailDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailDelete.Click

        'Dim intSalesDetailCode As Integer
        Dim intSalesDetailItemCode As Integer
        Dim dblSalesDetailQuantity As Double

        Dim dbError As New Business.DBError

        Try

            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                '  intSalesDetailCode = dgSales.Item(Cons_Grid_Detail_Code, dgSales.CurrentRow.Index).Value
                ' intSalesDetailItemCode = dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value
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
                txtVATPercentage.Text = 0
                txtAddVATPercentage.Text = 0
                txtCSTPercentage.Text = 0
                Call CalculateNetBillAmount(False)
            ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                'txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                'txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                'txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)


                If Not bolIsOutStateCustomer Then
                    txtVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                    txtAddVATPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                    txtCSTPercentage.Text = 0
                Else
                    txtCSTPercentage.Text = oTaxDetail.SelectLatestTaxRate(TaxType.CST, CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
                End If

                Call CalculateNetBillAmount(False)
            Else
                txtVATPercentage.Text = 0
                txtAddVATPercentage.Text = 0
                txtCSTPercentage.Text = 0
                Call CalculateNetBillAmount(False)
            End If

        End If
    End Sub



    Private Sub cmbSalesType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbSalesType.SelectedIndexChanged
        If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CREDIT Then
        Else
            txtReceivedAmount.Text = Format(txtNetBillAmount.Text, "#0.00")
            txtOutStandingAmount.Text = Format(0, "#0.00")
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
                    End If
                End If
            Else
                bolHelpCloseByEscape = True
            End If
        End If
    End Sub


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

                'txtItem.Focus()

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
    Private Sub txtFreightAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFreightAmount.Validated
        Call CalculateNetBillAmount(False)
        txtFreightAmount.Text = Format(Val(txtFreightAmount.Text), "#0.00")
    End Sub
    Private Sub txtDocumentNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBillNo.LostFocus

        txtBillNo.Text = Format(CInt(txtBillNo.Text), strDocumentNoFormat)

        Dim objCheckNameDBError As New Business.DBError

        Try

            If txtBillNo.Text.ToString <> "" Then

                objCheckNameDBError = oHeaderData.CheckDocumentNoExist(intSelectedCode, _
                                                                       CInt(txtBillNo.Text), _
                                                                       intVoucherType, _
                                                                       ObjInfoCtl.YearCode, _
                                                                       cmbCompany.SelectedValue)

                If objCheckNameDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objCheckNameDBError.ErrorDesc)
                    Exit Sub
                End If

                strDocumentNo = txtBillNo.Text
                bolDocumentNoChange = True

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

    Private Sub cmbTaxType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub btnShowAddress_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowAddress.Click
        'If txtCustomer.Tag <> 0 Then
        '    If OCustomerEnt IsNot Nothing Then
        '        Dim strAddress As String
        '        strAddress = OCustomerEnt.Address1 & vbCrLf & OCustomerEnt.Address2
        '        If OCustomerCityEnt IsNot Nothing Then
        '            strAddress = strAddress & OCustomerCityEnt.Name & " - " & OCustomerEnt.PinCode
        '        End If
        '        Call MsgBox(strAddress, MsgBoxStyle.Information, "Customer Address")
        '        txtEstimate.Focus()
        '    End If
        'Else
        '    dtpBillDate.Focus()
        'End If
        Dim cust As New frmCustomer
        cust.Show()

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

    Private Sub txtAddVATPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAddVATPercentage.Validated
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtVATPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVATPercentage.Validated
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtCSTPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCSTPercentage.Validated
        Call CalculateNetBillAmount(False)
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

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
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

    Private Sub dtpBillDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpBillDate.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtBillNo.Focus()
        End If
    End Sub

    Private Sub dtpD2_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpD2.Validated
        If dtpD1.Text <> "" And dtpD2.Text <> "" Then
            FillData(dtpD1.Text, dtpD2.Text)
            CalculateNetBillAmount(True)
        End If
    End Sub
    Private Sub FillData(ByVal D1 As Date, ByVal D2 As Date)
        Dim dt As New DataTable
        Dim intSalesDetail As Integer
        Dim dblGridTotalAmount, dblGridTotalQuantity, dblGridTotalRate As Double
        dt = StartUp.get_Datatable("select  i.Name,c.DocumentDate ,d.*   from tranChalanDetail d inner join tranChalan c on c.Code =d.HeaderCode left join mstitem i on d.tagitemcode =i.code where  CONVERT(VARCHAR(10), c.documentDate, 103)  >= '" & dtpD1.Text & "' and  CONVERT(VARCHAR(10), c.documentDate, 103) <='" & dtpD2.Text & "' and c.CustomerCode=" & txtCustomer.Tag)
        If dt.Rows.Count > 0 Then 
            dgSales.RowCount = 0
            dgSales.Rows.Clear()
            dgSales.Rows.Add(dt.Rows.Count) 
            For intSalesDetail = 0 To dt.Rows.Count - 1 
                dgSales.Item(Cons_Grid_Detail_RowStatus, intSalesDetail).Value = GridRowStatus.Ideal
                dgSales.Item(Cons_Grid_Detail_Date, intSalesDetail).Value = dt.Rows(intSalesDetail)("DocumentDate")
                dgSales.Item(Cons_Grid_Detail_Tno, intSalesDetail).Value = dt.Rows(intSalesDetail)("Code")
                dgSales.Item(Cons_Grid_Detail_ItemCode, intSalesDetail).Value = dt.Rows(intSalesDetail)("ItemCode")
                dgSales.Item(Cons_Grid_Detail_ItemName, intSalesDetail).Value = dt.Rows(intSalesDetail)("Name")
                dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value = dt.Rows(intSalesDetail)("Quantity")
                dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value = dt.Rows(intSalesDetail)("Rate")
                dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value = dt.Rows(intSalesDetail)("Amount")
                dblGridTotalAmount += dt.Rows(intSalesDetail)("Amount")
                dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                dblGridTotalRate += Format(CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value), "#0.000")
            Next
            dgItemSummary.Columns(1).HeaderText = Format(dblGridTotalQuantity, "#0.000")
            dgItemSummary.Columns(3).HeaderText = Format(dblGridTotalAmount, "#0.00")
            dgItemSummary.Columns(2).HeaderText = Format(dblGridTotalRate, "#0.00")
        End If
    End Sub
     
    Private Sub WithoutGSTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WithoutGSTToolStripMenuItem.Click

        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

        If intSelectedCode <> 0 Then

            bolOrigionalInvoice = False
            bolDuplicateInvoice = True

            Call PrintSalesBill(True)

            If TabControlMain.SelectedTab.TabIndex = 0 Then
                Call ResetHeaderControl()
                Call ResetDetailControl()
                SetToolBarButton(frmMode.Add)
            End If

            bolAddRecord = True
            bolEditRecord = False

        End If
    End Sub
End Class