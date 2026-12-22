
#Region " Imports "

Imports Demo.Business
Imports Demo.Entities
Imports Microsoft.Reporting.WinForms

Imports System.Collections.Generic

Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Drawing.Imaging
Imports System.Drawing.Printing

Imports System.Net

#End Region

Public Class frmService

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
    Private Const Cons_Grid_Detail_ItemName As Byte = 6
    Private Const Cons_Grid_Detail_SrNo As Byte = 7
    Private Const Cons_Grid_Detail_Quantity As Byte = 8
    Private Const Cons_Grid_Detail_UOM As Byte = 9
    Private Const Cons_Grid_Detail_Rate As Byte = 10
    Private Const Cons_Grid_Detail_Amount As Byte = 11
    Private Const Cons_Grid_Detail_RecordDelete As Byte = 12
    Private Const Cons_Grid_Detail_IsReturnItem As Byte = 13

#End Region

#Region " Private Properties & Methods "

    Dim strQuantityDecimalFormat As String

    Dim datEntryTime As Date
    Dim strStartUpPath As String
    Dim intItemCode As Integer
    Dim dtbReportData As New DataTable
    Dim dtbPendingBills As New DataTable
    Dim strImageName As String = String.Empty
    Dim intSelectedCode As Integer
    Dim intSelectedbillNo As Integer
    Dim oGetRecordSet As New Business.GetRecordSet
    Dim OAccountData As New Business.Account

    Dim oHeaderData As New Business.SalesHeader
    Dim oHeaderEnt As New Entities.SalesHeader

    Dim oDetailData As New Business.SalesDetail
    Dim oDetailEnt As New Entities.SalesDetail

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem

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

    Dim OTransportData As New Business.Transport
    Dim OTransportEnt As New Entities.Transport

    Dim oAccountSetup As New Business.AccountSetup

    'Document No Variables
    Dim intVoucherType As Integer

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Grid Row Position
    Dim intRowPosition As Integer

    Dim dtbTagItem As New DataTable
    Dim dtbReturnItem As New DataTable

    Dim dtbExtraField As New DataTable
    Dim dtbCompany As New DataTable
    Dim dtbSearchCompany As New DataTable
    Dim dtbCustomerItemWiseSales As New DataTable

    Dim dtbCustomerLedger As DataTable
    Dim dtbSalesEntry As DataTable

    Dim dtbTransport As New DataTable
    'Help Constants

    Dim bolCustomerHelp As Boolean = False
    Dim bolTagItemHelp As Boolean = False
    Dim bolReturnItemHelp As Boolean = False
    Dim bolSalesHistory As Boolean = False
    Dim bolWithoutStockItem As Boolean = False
    Dim bolItemEditHelp As Boolean = False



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

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

            lblCustomerBalance.ForeColor = Drawing.Color.Red
            'Me.txtEstimate.Text = oHeaderData.SelectMaxEstimateNo(cmbCompany.SelectedValue, ObjInfoCtl.YearCode)

        Else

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

            Dim dtNaration As New DataTable
            Dim dt As New DataTable
            ps = New Printing.PrinterSettings

            dt = oCompanyData.SelectAllRecord(True)
            If dt.Rows.Count > 0 Then
                With Me.cmbSubCompany
                    .DataSource = dt
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                    .SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If
            If dtbCompany.Rows.Count > 0 Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                    .SelectedValue = ObjInfoCtl.CompanyCode
                End With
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

            ElseIf bolTagItemHelp Then

                frmMaster = New frmStock
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbTagItem = oTagItemData.SelectAllForSalesRecord(txtCustomer.Tag, cmbCompany.SelectedValue)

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


        ElseIf e.KeyCode = Keys.F9 Then

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)

        End If

    End Sub

#End Region

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()
        Dim objDBError As New Business.DBError
        With Me

            .dtpBillDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .lblCustomerBalance.Text = ""
            .picImage.BackgroundImage = Nothing
            .cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_SERVICE
            .cmbSalesType.SelectedIndex = ObjInfoCtl.WholeSalesDefaultSalesType
            .cmbCompany.Enabled = True
            .cmbInvoiceType.Enabled = True
            .txtDocumentNo.Text = ""
            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            bolDocumentNoChange = False
            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""

            .txtLRNo.Text = ""

            .txtCSTAmount.Text = Format(0, "#0.00")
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


            .txtNetBillAmount.Text = Format(0, "#0.00")

            .txtReceivedAmount.Text = Format(0, "#0.00")
            .txtOutStandingAmount.Text = Format(0, "#0.00")
            .txtParcel.Text = ""
            .txtRoundOffAmount.Text = Format(0, "#0.00")
            txtCharges.Text = Format(0, "#0.00")
            .dgSales.Rows.Clear()
            .dgSales.RowCount = 0

            intSelectedCode = 0

            dblFinalDiscountPercentage = 0

            dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = dgSales.RowCount
            dgItemSummary.Columns(4).HeaderText = ""
            dgItemSummary.Columns(5).HeaderText = ""
            dgItemSummary.Columns(6).HeaderText = ""

            .dtpLRDate.Text = CDate(dtpBillDate.Text)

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
            .txtItem.Tag = 0
            .txtItem.Text = ""
            intItemCode = 0

            .txtAmount.Text = Format(0, "#0.00")
            .txtSrNo.Text = ""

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
            btyIsReturnItem = 0
            btyStockType = CONST_ENTRYTYPE_LEGAL
            .txtSrNo.Text = ""
            .txtRate.Text = ""
            .txtQuantity.Text = ""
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

            btnPrint.Visible = True
            btnPrintSeparator.Visible = True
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

    'Private Sub GetDefaultVoucherTypeDetail()

    '    Dim oVoucherData As New Business.VoucherType
    '    Dim OVoucherEnt As New Entities.VoucherType

    '    Dim intI As Byte

    '    Try

    '        If btyEntryType = CONST_ENTRYTYPE_LEGAL Then

    '            If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_RETAIL Then
    '                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_RETAIL)
    '                intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_RETAIL
    '            ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
    '                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_TAX)
    '                intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_TAX

    '            ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_SERVICE Then
    '                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE)
    '                intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE
    '            ElseIf cmbInvoiceType.SelectedIndex = 3 Or cmbInvoiceType.SelectedIndex = 4 Then
    '                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_RETAIL)
    '                intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_RETAIL
    '            End If

    '        Else
    '            OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_OTHER)
    '            intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_OTHER
    '        End If

    '        If OVoucherEnt IsNot Nothing Then

    '            With OVoucherEnt
    '                DocumentNoPrefix = .Prefix
    '                DocumentNoSufix = .Sufix
    '                DocumentNoDigit = .Digit
    '                strDocumentNoFormat = "#"
    '                For intI = 1 To DocumentNoDigit
    '                    strDocumentNoFormat = strDocumentNoFormat & "0"
    '                Next

    '            End With

    '            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
    '                strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNo(cmbCompany.SelectedValue, _
    '                                                                        ObjInfoCtl.YearCode, _
    '                                                                        intVoucherType)), strDocumentNoFormat)
    '            Else
    '                strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNoIllegal(cmbCompany.SelectedValue, _
    '                                                                               ObjInfoCtl.YearCode, intVoucherType)), strDocumentNoFormat)
    '            End If


    '            'lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim
    '            txtDocumentNo.Text = strDocumentNo


    '        Else
    '            MessageBox.Show("VoucherType Records Not Found For Company..!!", "Sales VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            Me.Close()
    '            Me.Dispose()
    '        End If

    '    Catch ex As Exception
    '        Call MsgBox(ex.Message)
    '    Finally
    '        oVoucherData = Nothing
    '        OVoucherEnt = Nothing
    '    End Try
    'End Sub

#End Region

#Region " Help Button Click Event "
    Private Sub txtCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomer.KeyUp

        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtCustomer.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCustomerHelp = True


            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False

            bolItemEditHelp = False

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

    Private Sub btnWithoutStockItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'dtbWithoutStockItem = OCustomerData.SelectItemRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue, txtCustomer.Tag)
        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCustomerHelp = False

        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = True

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


        If bolCustomerHelp Then
            txtCustomer.Tag = 0
            txtCustomer.Text = ""
            txtCustomer.Focus()
            Exit Sub
        End If


        If bolTagItemHelp Then
            txtItem.Tag = 0
            txtItem.Text = ""
            txtItem.Focus()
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

        ElseIf bolTagItemHelp Then
            Dim dt As New DataTable
            intItemCode = r(1)
            txtItem.Text = r(2)
            txtRate.Text = r(3)
            lblInstruction.Text = ""
            dt = oGetRecordSet.OpenRecordSet("select sum(CurrentStock) as  CurrentStock,Code from msttagItem where itemcode=" & intItemCode & " and CurrentStock <> 0 and isDeleted=0 group by Code ")
            If dt.Rows.Count > 0 Then
                ' lblStockQuantity.Text = dt.Rows(0)(0).ToString
                txtItem.Tag = dt.Rows(0)(1).ToString
            Else
                dt = New DataTable
                dt = oGetRecordSet.OpenRecordSet("select Code from msttagItem where itemcode=" & intItemCode & " and CurrentStock = 0 group by Code ")
                lblStockQuantity.Text = 0
                If dt.Rows.Count > 0 Then
                    txtItem.Tag = dt.Rows(0)(0).ToString
                Else
                    txtItem.Tag = intItemCode
                End If

            End If

            dblVATPercentage = txtVATPercentage.Text
            dblAdditionalVATPercentage = txtAddVATPercentage.Text
            txtSrNo.Focus()
            bolTagItemHelp = False



        ElseIf bolWithoutStockItem Then
            Dim btyCalculatorRequired As Byte
            Dim dblCalculatorFactor As Double
            Dim dtbItemTaxDetail As New DataTable
            Dim strSql As String
            Dim oGetTaxData As New Business.GetRecordSet

            txtItem.Tag = r(0)
            txtItem.Text = r(1)
            'txtItemCode.Text = r(1)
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


                txtRate.Text = oItemEnt.DefaultMRP
                dblItemCostPrice = 0

            Else

                txtRate.Text = 0
                dblItemCostPrice = 0
            End If

            txtSrNo.Focus()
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

        dblTotalProfitAmount = 0

        dblTotalVATAmount = 0
        dblTotalAddVATAmount = 0
        dblTotalCSTAmount = 0

        If bolByItemDetail Then

            For intI As Integer = 0 To dgSales.Rows.Count - 1

                If dgSales.Item(Cons_Grid_Detail_RowStatus, intI).Value <> GridRowStatus.Delete Then

                    dblGrossAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                    dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)

                End If

            Next

            dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = dgSales.RowCount
            dgItemSummary.Columns(4).HeaderText = Format(dblGridTotalQuantity, "#0.00")
            dgItemSummary.Columns(5).HeaderText = Format(dblGridTotalRate, "#0.00")
            dgItemSummary.Columns(6).HeaderText = Format(dblGridTotalAmount, "#0.00")


            txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
            txtSalesReturnAmount.Text = Format(dblSalesReturnAmount, "#0.00")

        Else
            dblSalesReturnAmount = CDbl(txtSalesReturnAmount.Text)
            dblGrossAmount = CDbl(txtGrossAmount.Text)
            dblTotalVATAmount = CDbl(txtVATAmount.Text)
            dblTotalAddVATAmount = CDbl(txtAddVATAmount.Text)
            dblTotalCSTAmount = CDbl(txtCSTAmount.Text)
        End If

        'txtServiceTaxAmount.Text = Format(Math.Round((dblGrossAmount - CDbl(txtDiscount.Text)) * CDbl(txtServiceTaxPercentage.Text) * 0.01, 2), "#0.00")

        'If ObjInfoCtl.SetItemWiseTaxInWholeSales = CONST_YES Then
        '    txtVATAmount.Text = Format(dblTotalVATAmount, "#0.00")
        '    txtAddVATAmount.Text = Format(dblTotalAddVATAmount, "#0.00")
        'Else
        If txtCharges.Text = "" Then txtCharges.Text = 0
        dblGrossAmount = dblGrossAmount + CDbl(txtCharges.Text)
        txtVATAmount.Text = Format(Math.Round((dblGrossAmount) * CDbl(txtVATPercentage.Text) * 0.01, 2), "#0.00")
        txtAddVATAmount.Text = Format(Math.Round((dblGrossAmount) * CDbl(txtAddVATPercentage.Text) * 0.01, 2), "#0.00")
        txtCSTAmount.Text = Format(Math.Round((dblGrossAmount) * CDbl(txtCSTPercentage.Text) * 0.01, 2), "#0.00")
        'End If
        txtNetBillAmount.Text = CDbl(txtGrossAmount.Text) - CDbl(txtSalesReturnAmount.Text) + CDbl(txtVATAmount.Text) + CDbl(txtAddVATAmount.Text) + CDbl(txtCSTAmount.Text)
        If txtCharges.Text <> "" Then
            txtNetBillAmount.Text = Format(CDbl(txtNetBillAmount.Text) + CDbl(txtCharges.Text), "#0.00")
        End If
        dblActualAmount = Math.Round(CDbl(txtNetBillAmount.Text), MidpointRounding.ToEven, MidpointRounding.ToEven)
        txtRoundOffAmount.Text = Format(dblActualAmount - CDbl(txtNetBillAmount.Text), "#0.00")
        If txtRoundOffAmount.Text > "0.50" AndAlso txtRoundOffAmount.Text <> "0.00" Then
            txtNetBillAmount.Text = Format(dblActualAmount, "#0.00") + 1
            txtRoundOffAmount.Text = "0.50"
            txtOutStandingAmount.Text = Format(dblActualAmount, "#0.00") + 1
        Else
            txtNetBillAmount.Text = Format(dblActualAmount, "#0.00")
            txtOutStandingAmount.Text = Format(dblActualAmount - CDbl(txtReceivedAmount.Text), "#0.00")
        End If


    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbSalesDetail As New DataTable
        Dim dtbSalesReturnDetail As New DataTable

        Dim intSalesDetail As Integer

        Dim dviewCustomer As New DataView(ObjInfoCtl.dtbCustomerHelp)
        Dim dviewTransport As New DataView(dtbTransport)

        Dim dblGridTotalQuantity As Double
        Dim dblGridTotalAmount As Double
        Dim dblGridTotalRate As Double


        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)
            Else
                oHeaderEnt = oHeaderData.SelectSingleRecordWithIllegal(intPassCode)
            End If

            pnlEntry.Enabled = False
            If Not oHeaderEnt Is Nothing Then
                With Me

                    'Customer
                    .txtCustomer.Tag = oHeaderEnt.CustomerCode

                    OCustomerEnt = OCustomerData.SelectSingleRecord(txtCustomer.Tag)

                    If OCustomerEnt IsNot Nothing Then

                        txtCustomer.Text = OCustomerEnt.Name
                        intCustomerGroupCode = OCustomerEnt.CustomerGroupCode

                        dtbCustomerLedger = OAccountData.AccountBalanceBoth(txtCustomer.Tag, ObjInfoCtl.YearCode, CDate(dtpBillDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
                        strImageName = oHeaderEnt.UploadPic
                        If File.Exists(ObjInfoCtl.StockImagePath & oHeaderEnt.UploadPic) Then
                            picImage.BackgroundImage = New Bitmap(Application.StartupPath & "\GoldGuysWork.jpg")
                            picImage.BackgroundImageLayout = ImageLayout.Stretch
                        Else
                            picImage.BackgroundImage = Nothing
                        End If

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


                    .cmbSubCompany.SelectedValue = oHeaderEnt.BillCode
                    .cmbCompany.SelectedValue = oHeaderEnt.CompanyCode
                    .cmbSalesType.SelectedIndex = oHeaderEnt.SalesType
                    .cmbInvoiceType.SelectedIndex = oHeaderEnt.InvoiceType

                    dblTotalProfitAmount = oHeaderEnt.TotalProfitAmount

                    .dtpBillDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                    .txtDocumentNo.Text = oHeaderEnt.DocumentNo
                    .txtTransport.Text = oHeaderEnt.Transport


                    .txtNotes.Text = oHeaderEnt.Notes
                    .txtLRNo.Text = oHeaderEnt.LRNo
                    .dtpLRDate.Text = Format(oHeaderEnt.LRDate, "dd/MM/yyyy")

                    'Bill Summary Region

                    dblTotalAddVATAmount = oHeaderEnt.AdditionalVAT
                    dblTotalVATAmount = oHeaderEnt.VATAmount

                    .txtCSTPercentage.Text = Format(oHeaderEnt.CSTPercentage, "#0.00")
                    .txtCSTAmount.Text = Format(oHeaderEnt.CSTAmount, "#0.00")
                    dblFinalDiscountPercentage = oHeaderEnt.DiscountPercentage

                    .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                    .txtSalesReturnAmount.Text = Format(oHeaderEnt.SalesReturnAmount, "#0.00")
                    .txtParcel.Text = CInt(oHeaderEnt.Parcel)
                    .txtVATPercentage.Text = Format(oHeaderEnt.VATPercentage, "#0.00")
                    .txtVATAmount.Text = Format(oHeaderEnt.VATAmount, "#0.00")
                    .txtAddVATPercentage.Text = Format(oHeaderEnt.AddVATPercentage, "#0.00")
                    .txtAddVATAmount.Text = Format(oHeaderEnt.AdditionalVAT, "#0.00")
                    .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")
                    .txtCharges.Text = Format(oHeaderEnt.AdditionalCharges, "#0.00")
                    .txtReceivedAmount.Text = Format(oHeaderEnt.ReceivedAmount, "#0.00")
                    .txtOutStandingAmount.Text = Format(oHeaderEnt.OutStandingAmount, "#0.00")

                    .txtRoundOffAmount.Text = Format(oHeaderEnt.RoundOffAmount, "#0.00")

                    btyBillSettle = oHeaderEnt.IsSettle

                    'Get Detail Records For Sales Items
                    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                        dtbSalesDetail = oDetailData.SelectAllRecord(oHeaderEnt.Code, True)
                    Else
                        dtbSalesDetail = oDetailData.SelectAllRecordWithIllegal(oHeaderEnt.Code, True)
                    End If

                    If dtbSalesDetail.Rows.Count > 0 Then

                        dgSales.RowCount = 0
                        dgSales.Rows.Clear()
                        dgSales.Rows.Add(dtbSalesDetail.Rows.Count)

                        For intSalesDetail = 0 To dtbSalesDetail.Rows.Count - 1

                            dgSales.Item(Cons_Grid_Detail_RowStatus, intSalesDetail).Value = GridRowStatus.Ideal
                            dgSales.Item(Cons_Grid_Detail_SequenceNo, intSalesDetail).Value = intSalesDetail + 1
                            dgSales.Item(Cons_Grid_Detail_Code, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Code")
                            dgSales.Item(Cons_Grid_Detail_HeaderCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ICode")
                            dgSales.Item(Cons_Grid_Detail_ItemCode, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemCode")
                            dgSales.Item(Cons_Grid_Detail_ItemName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemName")
                            dgSales.Item(Cons_Grid_Detail_SrNo, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("itemnotes")
                            dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Quantity")
                            dgSales.Item(Cons_Grid_Detail_UOM, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("UOMName")
                            dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Rate")
                            dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Amount")
                            dgSales.Item(Cons_Grid_Detail_IsReturnItem, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem")

                            If dtbSalesDetail.Rows(intSalesDetail)("IsReturnItem") = CONST_YES Then
                                dgSales.Rows(intSalesDetail).DefaultCellStyle.ForeColor = Drawing.Color.Red

                                dblGridTotalAmount -= CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                                dblGridTotalQuantity -= CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                                dblGridTotalRate -= CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                            Else
                                dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                                dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                                dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)
                            End If

                        Next

                        dgItemSummary.Columns(Cons_Grid_Detail_SequenceNo).HeaderText = dgSales.RowCount
                        dgItemSummary.Columns(4).HeaderText = Format(dblGridTotalQuantity, "#0")
                        dgItemSummary.Columns(5).HeaderText = Format(dblGridTotalRate, "#0.00")
                        dgItemSummary.Columns(6).HeaderText = Format(dblGridTotalAmount, "#0.00")


                    End If


                End With
            Else
                MsgBox("No record Exists")
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Function SaveILLegalBill() As Boolean
        Dim objDBError As New DBError


        Try


            With oHeaderEnt

                .DiscountAmount = CDbl(txtCSTAmount.Text)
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
                .AdditionalCharges = 0
                .AdditionalVAT = dblTotalAddVATAmount
                .VATAmount = dblTotalVATAmount
                .CompanyCode = cmbCompany.SelectedValue
                .CustomerCityCode = 0
                .CustomerCode = CInt(txtCustomer.Tag)
                .DocumentDate = CDate(dtpBillDate.Text)
                .DocumentNo = txtDocumentNo.Text
                .DocumentNoPrefix = ""
                .DocumentNoSufix = ""
                .DueDate = CDate(dtpBillDate.Text)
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
                .VATPercentage = txtVATPercentage.Text
                .AddVATPercentage = txtAddVATPercentage.Text
                .CSTPercentage = txtCSTPercentage.Text
                .CSTAmount = txtCSTAmount.Text
                .EstimateCode = 0
                .AgentCode = 0
                .Transport = txtTransport.Text
                .LRNo = txtLRNo.Text
                .FreightPercentage = 0
                .FreightAmount = 0
                .EstimateNo = 0
                .EstimateDate = CDate(dtpBillDate.Text)
                .LRDate = CDate(dtpLRDate.Text)
                .BaleNo = 0
                .TaxInRate = 0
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
                            .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
                            .HeaderCode = intSelectedCode
                            .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
                            .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                            .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
                            .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                            .ItemNotes = Convert.ToString(dgSales.Item(Cons_Grid_Detail_SrNo, IntX).Value)
                            .CSTPercentage = 0
                            .CSTAmount = 0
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
            End If

            Return True

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

    Private Function SaveLegalBill() As Boolean

        Dim objDBError As New DBError


        Try
            With oHeaderEnt

                If Val(txtCSTAmount.Text) > 0 Then
                    .DiscountAmount = CDbl(txtCSTAmount.Text)
                Else
                    .DiscountAmount = "0.00"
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

                .UploadPic = strImageName
                .CompanyCode = cmbCompany.SelectedValue
                .CustomerCityCode = 0
                .CustomerCode = CInt(txtCustomer.Tag)
                .DocumentDate = CDate(dtpBillDate.Text)
                .DocumentNo = txtDocumentNo.Text
                .DocumentNoPrefix = ""
                .DocumentNoSufix = ""
                .DueDate = CDate(dtpBillDate.Text)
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
                .VATPercentage = txtVATPercentage.Text
                .AddVATPercentage = txtAddVATPercentage.Text
                .CSTPercentage = txtCSTPercentage.Text
                .CSTAmount = txtCSTAmount.Text
                .EstimateCode = 0
                .AgentCode = 0
                .Transport = txtTransport.Text
                .LRNo = txtLRNo.Text
                .FreightPercentage = 0
                .FreightAmount = 0
                .EstimateNo = 0
                .EstimateDate = CDate(System.DateTime.Now())
                .LRDate = CDate(dtpLRDate.Text)
                .BaleNo = 0
                .TaxInRate = 0
                .AdditionalCharges = CDbl(txtCharges.Text)
                .BillCode = cmbSubCompany.SelectedValue
                If txtParcel.Text = "" Then txtParcel.Text = 0
                If Not IsDBNull(txtParcel.Text) Then
                    .Parcel = CInt(txtParcel.Text)
                Else
                    .Parcel = 0
                End If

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
            Else
                '  TallyImport(oHeaderEnt.EstimateDate, oHeaderEnt.NetAmount, oHeaderEnt.GrossAmount, oHeaderEnt.VATAmount, oHeaderEnt.AdditionalVAT, txtCustomer.Text, txtRoundOffAmount.Text)
            End If

            objDBError = oHeaderData.InsertRecordImages(oHeaderEnt, _
                                             intSalesLedgerAccount, intCardLedgerAccount, _
                                             intCashLedgerAccount, intVATAccount, intAddVATAccount, intCSTAccount)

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
                            .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                            .ItemNotes = ""
                            .QuantityDescription = ""
                            .IsReturnItem = CByte(dgSales.Item(Cons_Grid_Detail_IsReturnItem, IntX).Value)
                            .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, IntX).Value)
                            .ItemNotes = CStr(dgSales.Item(Cons_Grid_Detail_SrNo, IntX).Value)
                            .LotNoCode = 0
                            .CSTPercentage = 0
                            .CSTAmount = 0
                            .DesignCode = 0
                            .ColorCode = 0
                            .SizeCode = 0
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
    Private Function IMPORTBill(ByVal dt As DataSet, ByVal dtdetail As DataSet) As Boolean
        Dim objDBError As New DBError
        Dim dtRows As New DataTable
        Dim dtTemp As New DataTable
        Dim dtCode As New DataTable
        Dim oGetData As New Business.GetRecordSet
        Try
            For intLoop As Integer = 0 To dt.Tables(0).Rows.Count - 1
                With oHeaderEnt
                    dtCode = oGetData.OpenRecordSet("select Code from mstcustomer where Name='" & dt.Tables(0).Rows(intLoop)("Party") & "'")
                    .DiscountAmount = 0
                    .DiscountPercentage = 0
                    .SalesReturnAmount = 0

                    .GrossAmount = CDbl(dt.Tables(0).Rows(intLoop)("GrossAmount"))

                    .InterestRate = 0
                    .NetAmount = CDbl(dt.Tables(0).Rows(intLoop)("GrossAmount"))
                    .TotalProfitAmount = 0
                    .RoundOffAmount = 0
                    .ReceivedAmount = 0
                    .OutStandingAmount = 0
                    .AdditionalCharges = 0
                    .VATAmount = Format(Math.Round((dt.Tables(0).Rows(intLoop)("GrossAmount")) * 0.04, 2), "#0.00")
                    .AdditionalVAT = Format(Math.Round((dt.Tables(0).Rows(intLoop)("GrossAmount")) * 0.01, 2), "#0.00")

                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .CustomerCityCode = 0
                    .CustomerCode = Convert.ToInt32(dtCode.Rows(0)(0).ToString())
                    .DocumentDate = dt.Tables(0).Rows(intLoop)("Date")
                    .DocumentNo = Format(dt.Tables(0).Rows(intLoop)("No"), "#0000")
                    .DocumentNoPrefix = "WT/"
                    .DocumentNoSufix = ""
                    .DueDate = dt.Tables(0).Rows(intLoop)("Date")
                    .Notes = ""
                    .PerDayInterest = 0
                    .SalesManCode = 0
                    .SalesType = 1
                    .UserCode = 30
                    .VoucherTypeCode = dt.Tables(0).Rows(intLoop)("VoucherTypeCode")
                    .YearCode = ObjInfoCtl.YearCode
                    .InvoiceType = cmbInvoiceType.SelectedIndex
                    .CustomerName = dt.Tables(0).Rows(intLoop)("Party")
                    .CityName = ""
                    .Address1 = ""
                    .Address2 = ""
                    .DeliveryDateTime = "1900-01-01"
                    .TrialDateTime = "1900-01-01"
                    .CardSwapPercentage = 0
                    .VATPercentage = 4
                    .AddVATPercentage = 1
                    .CSTPercentage = 0
                    .CSTAmount = 0
                    .EstimateCode = Format(dt.Tables(0).Rows(intLoop)("No"), "#0000")
                    .AgentCode = 0
                    .Transport = ""
                    .LRNo = 0
                    .FreightPercentage = 0
                    .FreightAmount = 0
                    .EstimateNo = 0
                    .EstimateDate = dt.Tables(0).Rows(intLoop)("Date")
                    .LRDate = dt.Tables(0).Rows(intLoop)("Date")
                    .BaleNo = ""
                    .TaxInRate = 0
                    .EntryTime = dt.Tables(0).Rows(intLoop)("Date")
                    .ServiceTaxPercentage = 0
                    .ServiceTaxAmount = 0
                    .CessPercentage = 0
                    .CessAmount = 0
                    .HigherCessPercentage = 0
                    .HigherCessAmount = 0
                End With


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
                    Dim drMenu() As DataRow = dtdetail.Tables(0).Select("HeaderCode = " & Convert.ToInt32(dt.Tables(0).Rows(intLoop)("No")))
                    'Insert Sales Records
                    If drMenu.Length > 0 Then
                        For i As Integer = 0 To drMenu.Length - 1
                            dtTemp = oGetData.OpenRecordSet("select Name,PartyCode,Code from mstitem where shortName='" & drMenu(i).Item("ItemCode") & "'")
                            If dtTemp.Rows.Count > 0 Then


                                With oDetailEnt
                                    .Amount = CDbl(drMenu(i).Item("Rate") * drMenu(i).Item("Qty").ToString())
                                    .HeaderCode = intSelectedCode
                                    .Quantity = CDbl(drMenu(i).Item("Qty").ToString())
                                    .Pcs = 0
                                    .Rate = CDbl(drMenu(i).Item("Rate").ToString())
                                    .ItemCode = CInt(dtTemp.Rows(0)("Code"))
                                    .NetRate = 0
                                    .ItemNotes = ""
                                    .QuantityDescription = ""
                                    .IsReturnItem = 0
                                    .ItemName = CStr(dtTemp.Rows(0)("Name").ToString().Replace("'", "''"))
                                    .LotNoCode = 0
                                    .CSTPercentage = 0
                                    .CSTAmount = 0
                                    .DesignCode = 0
                                    .ColorCode = 0
                                    .SizeCode = 0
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
                End If


            Next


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
                    If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_RETAIL Then
                        intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_RETAIL
                    ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_TAX Then
                        intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_TAX

                    ElseIf cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_SERVICE Then
                        intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE
                    ElseIf cmbInvoiceType.SelectedIndex = 3 Or cmbInvoiceType.SelectedIndex = 4 Then
                        intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_RETAIL
                    End If

                Else
                    intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_OTHER
                End If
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
        Dim oData As New Business.GetRecordSet
        Dim dtCnt As New DataTable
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
            'If intCashLedgerAccount <= 0 Then
            '    RetVal = False
            '    Call MsgBox("Account Setup Not Set For Cash Sales Account...!")
            '    Return RetVal
            'End If

            intCardLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CardSalesAccount, cmbCompany.SelectedValue)
            If intCardLedgerAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Card Sales Account...!")
                Return RetVal
            End If

            'intCardChargesLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CardChargesAccount, cmbCompany.SelectedValue)
            'If intCardChargesLedgerAccount <= 0 Then
            '    RetVal = False
            '    Call MsgBox("Account Setup Not Set For Card Charges Account...!")
            '    Return RetVal
            'End If


            intVATAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesVATAccount, cmbCompany.SelectedValue)
            If intVATAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For VAT Account...!")
                Return RetVal
            End If

            'intFreightAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.FreightAccount, cmbCompany.SelectedValue)
            'If intFreightAccount <= 0 Then
            '    RetVal = False
            '    Call MsgBox("Account Setup Not Set For Freight Account...!")
            '    Return RetVal
            'End If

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

            'intDiscountAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.DiscountAccount, cmbCompany.SelectedValue)
            'If intDiscountAccount <= 0 Then
            '    RetVal = False
            '    Call MsgBox("Account Setup Not Set For Discount Account...!")
            '    Return RetVal
            'End If

            'intBadDebtsAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.BadDebtsAccount, cmbCompany.SelectedValue)
            'If intBadDebtsAccount <= 0 Then
            '    RetVal = False
            '    Call MsgBox("Account Setup Not Set For Bad Debts / RoundOff Account...!")
            '    Return RetVal
            'End If
            'If bolAddRecord = True Then
            '    dtCnt = oData.OpenRecordSet("select count(*) from transalesheader where documentNo ='" & txtDocumentNo.Text & "' AND COMPANYCODE=" & ObjInfoCtl.CompanyCode & "")
            '    If dtCnt.Rows(0)(0).ToString > 0 Then
            '        RetVal = False
            '        Call MsgBox("Bill No Already Exists...!")
            '        Return RetVal
            '    End If
            'End If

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
    Private Sub TallyImport(ByVal strdate As String, ByVal Amt As String, ByVal TotAmt As String, ByVal Vat As String, ByVal AddVat As String, ByVal strParty As String, ByVal strRound As String)
        Dim exportxml As String
        Dim Request As WebRequest = WebRequest.Create("http://localhost:9000")
        exportxml = "<ENVELOPE>" & "<HEADER>" & "<TALLYREQUEST>Import Data</TALLYREQUEST>" & "</HEADER>" & "<BODY>" & "<IMPORTDATA>" & "<REQUESTDESC>" & "<REPORTNAME>Vouchers</REPORTNAME>" & "<STATICVARIABLES>" & "<SVCURRENTCOMPANY>##Rudra</SVCURRENTCOMPANY>" & "</STATICVARIABLES>" & "</REQUESTDESC>" & "<REQUESTDATA>" & "<TALLYMESSAGE xmlns:UDF='TallyUDF'>" & "<VOUCHER VCHTYPE='Sales' ACTION='Create' OBJVIEW='Accounting Voucher View'>" & "<DATE>" & strdate & "</DATE>" & vbCr & vbLf & "<VOUCHERTYPENAME>Sales</VOUCHERTYPENAME>" & "<VOUCHERNUMBER>1</VOUCHERNUMBER>" & "<PARTYLEDGERNAME>" & "Cash" & "</PARTYLEDGERNAME>" & "<PERSISTEDVIEW>Accounting Voucher View</PERSISTEDVIEW>" & "<EFFECTIVEDATE>" & strdate & "</EFFECTIVEDATE>" & "<ALLLEDGERENTRIES.LIST>" & "<LEDGERNAME>" & strParty & "</LEDGERNAME>" & "<ISDEEMEDPOSITIVE>Yes</ISDEEMEDPOSITIVE>" & "<AMOUNT>" & -Amt & "</AMOUNT>" & "</ALLLEDGERENTRIES.LIST>" & "<ALLLEDGERENTRIES.LIST>" & "<LEDGERNAME>" & "Taxable Sales" & "</LEDGERNAME>" & "<ISDEEMEDPOSITIVE>No</ISDEEMEDPOSITIVE>" & "<AMOUNT>" & TotAmt & "</AMOUNT>" & "</ALLLEDGERENTRIES.LIST>" & "<ALLLEDGERENTRIES.LIST>" & "<LEDGERNAME>" & "Vat 4%" & "</LEDGERNAME>" & "<ISDEEMEDPOSITIVE>No</ISDEEMEDPOSITIVE>" & "<AMOUNT>" & Vat & "</AMOUNT>" & "</ALLLEDGERENTRIES.LIST>" & "<ALLLEDGERENTRIES.LIST>" & "<LEDGERNAME>" & "Add.1%" & "</LEDGERNAME>" & "<ISDEEMEDPOSITIVE>No</ISDEEMEDPOSITIVE>" & "<AMOUNT>" & AddVat & "</AMOUNT>" & "</ALLLEDGERENTRIES.LIST>" & "<ALLLEDGERENTRIES.LIST>" & "<LEDGERNAME>" & "Rounding" & "</LEDGERNAME>" & "<ISDEEMEDPOSITIVE>No</ISDEEMEDPOSITIVE>" & "<AMOUNT>" & strRound & "</AMOUNT>" & "</ALLLEDGERENTRIES.LIST>" & "</VOUCHER>" & "</TALLYMESSAGE>" & "</REQUESTDATA>" & "</IMPORTDATA>" & "</BODY>" & "</ENVELOPE>"

        Dim bytesToWrite As Byte() = Encoding.ASCII.GetBytes(exportxml)

        Request.Method = "POST"
        Request.ContentLength = bytesToWrite.Length
        Request.ContentType = "text/xml"

        Dim newStream As Stream = Request.GetRequestStream()
        newStream.Write(bytesToWrite, 0, bytesToWrite.Length)
        newStream.Close()

        'Dim response As HttpWebResponse = DirectCast(Request.GetResponse(), HttpWebResponse)
        'Dim dataStream As Stream = response.GetResponseStream()
        'Dim reader As New StreamReader(dataStream)

        'Dim responseFromServer As String = reader.ReadToEnd()
        'Dim xmlresponse As String = responseFromServer

    End Sub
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
        Dim conn As System.Data.OleDb.OleDbConnection
        Dim dta As System.Data.OleDb.OleDbDataAdapter
        Dim dta1 As System.Data.OleDb.OleDbDataAdapter
        Dim dts As DataSet
        Dim dtsDetail As DataSet

        Dim excel As String

        Dim objDBError As New Business.DBError


        Try

            'Dim fi As New FileInfo(dlgOpenFile.FileName)
            Dim FileName As String = System.Configuration.ConfigurationManager.AppSettings("Path").ToString & "\Import\BIllHeader.xls"

            'excel = fi.FullName
            conn = New System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + FileName + ";Extended Properties=Excel 12.0;")
            dta = New System.Data.OleDb.OleDbDataAdapter("Select * From [Sheet1$]", conn)
            dta1 = New System.Data.OleDb.OleDbDataAdapter("Select * From [Sheet2$]", conn)
            dts = New DataSet
            dta.Fill(dts, "[Sheet1$]")
            dtsDetail = New DataSet
            dta1.Fill(dtsDetail, "[Sheet2$]")
            IMPORTBill(dts, dtsDetail)

            conn.Close()

            Call MsgBox("File Imported Successfully...!")
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

        'Dim ShowViewer As New frmReportViewer
        'Dim p As ReportParameter()
        'Dim intLedgerHeaderCode As Integer
        'Dim dtbJVData As New DataTable
        'Dim oAccountData As New Business.Account

        'Try

        '    intLedgerHeaderCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

        '    dtbJVData = oAccountData.PrintLedgerJV(intLedgerHeaderCode, btyEntryType)

        '    If dtbJVData IsNot Nothing Then

        '        Dim strCompanyName As String

        '        strCompanyName = ObjInfoCtl.strCompanyName

        '        p = New ReportParameter(0) {}

        '        p(0) = New ReportParameter("CompanyName", strCompanyName)

        '        ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
        '        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "VOUCHER_LEDGER_JV.rdlc") Then
        '            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_LEDGER_JV.rdlc"
        '        Else
        '            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "VOUCHER_LEDGER_JV.rdlc"
        '        End If

        '        ShowViewer.RViewer.LocalReport.SetParameters(p)
        '        ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_PROC_VOUCHER_LEDGER_JV", dtbJVData))


        '        ShowViewer.Show()



        '    End If


        'Catch ex As Exception

        '    Call MsgBox(ex.Message)

        'End Try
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
                    strSMSText = strSMSText.Replace("<BillNo>", txtDocumentNo.Text)
                    strSMSText = strSMSText.Replace("<CustomerName>", txtCustomer.Text)
                    strSMSText = strSMSText.Replace("<TransportName>", txtTransport.Text)
                    strSMSText = strSMSText.Replace("<LRNo>", txtLRNo.Text)

                    If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
                        If Not ObjInfoCtl.SendSMSViaSIM(OCustomerEnt.MobileNo, strSMSText) Then
                            Call MsgBox("SMS Send Failed..")
                        End If
                    Else
                        If Not ObjInfoCtl.SendSMSViaInternet(OCustomerEnt.MobileNo, strSMSText) Then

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

            btnSave.Enabled = False

            If NewSaveData() Then

                'If MsgBox("Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                '    bolOrigionalInvoice = True
                '    bolDuplicateInvoice = False
                '    PrintSalesBill()
                'End If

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
                If bolEditRecord = True Then
                    MsgBox("Updated successfully", MsgBoxStyle.Information, Me.Text)

                Else
                    MsgBox("Saved successfully", MsgBoxStyle.Information, Me.Text)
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
                    '    report.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesChallan.rdlc"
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

    Private Sub PrintSalesBill(ByVal strNo As String)

        Dim ShowViewer As New frmReportViewer(strNo)
        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim strAmountInWord As String
        Dim oGetData As New Business.GetRecordSet

        Dim p As ReportParameter()
        Dim strRptName As String

        Try


            dtbReportData = oHeaderData.PrintBill(intSelectedCode, btyEntryType, ObjInfoCtl.ProcedureNameSalesBill)

            'strSQL = "SELECT FinalSource.SalesCode, " & _
            '     "       FinalSource.DocumentDate, " & _
            '     "       FinalSource.DocumentNo, " & _
            '     "       FinalSource.NetAmount - FinalSource.SettleAmount As NetAmount, " & _
            '     "       FinalSource.Days " & _
            '     "FROM   (" & _
            '     "          SELECT  tranSalesHeader.Code As SalesCode, " & _
            '     "                  tranSalesHeader.DocumentDate As DocumentDate, " & _
            '     "                  tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
            '     "                  tranSalesHeader.NetAmount As NetAmount, " & _
            '     "                  ISNULL((SELECT   Sum(mstSettlementAllocationDetail.Amount) + sum(mstSettlementAllocationDetail.KasarAmount) " & _
            '     "                          FROM     mstSettlementAllocationDetail " & _
            '     "                          WHERE    AgainstCode = tranSalesHeader.Code),0) As SettleAmount, " & _
            '     "                  DateDiff(dd,tranSalesHeader.DocumentDate, '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "') As Days " & _
            '     "          FROM    tranSalesHeader " & _
            '     "                  LEFT JOIN stmVoucherType On tranSalesHeader.VoucherTypeCOde = stmVoucherType.Code And stmVoucherType.CompanyCode = tranSalesHeader.CompanyCode " & _
            '     "                  LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
            '     "          WHERE	tranSalesHeader.Code NOT IN (" & intSelectedCode & ") AND tranSalesHeader.DocumentDate Between '" & Format(ObjInfoCtl.datYearStartDate, "yyyy-MM-dd") & "' And '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "' " & _
            '     "                  AND tranSalesHeader.CustomerCode = (Select A.CustomerCode from tranSalesHeader A Where A.Code IN (" & intSelectedCode & ")) " & _
            '     "                  AND tranSalesHeader.CompanyCode = " & cmbCompany.SelectedValue & "  " & _
            '     "                  AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_RETAIL & ", " & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
            '     "                  AND 0 = " & btyEntryType

            'If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
            '    strSQL = strSQL & " UNION ALL " & _
            '                      "          SELECT  tranSalesHeaderI.Code As SalesCode, " & _
            '                      "                  tranSalesHeaderI.DocumentDate As DocumentDate, " & _
            '                      "                  tranSalesHeaderI.DocumentNoPrefix+''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix As DocumentNo, " & _
            '                      "                  tranSalesHeaderI.NetAmount As NetAmount, " & _
            '                      "                  ISNULL((SELECT   Sum(mstSettlementAllocationDetail.Amount) + sum(mstSettlementAllocationDetail.KasarAmount) " & _
            '                      "                          FROM     mstSettlementAllocationDetail " & _
            '                      "                          WHERE    AgainstCode = tranSalesHeaderI.Code),0) As SettleAmount, " & _
            '                      "                  DateDiff(dd,tranSalesHeaderI.DocumentDate, '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "') As Days " & _
            '                      "          FROM    tranSalesHeaderI " & _
            '                      "                  LEFT JOIN stmVoucherType On tranSalesHeaderI.VoucherTypeCOde = stmVoucherType.Code And stmVoucherType.CompanyCode = tranSalesHeaderI.CompanyCode " & _
            '                      "                  LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
            '                      "          WHERE	tranSalesHeaderI.Code NOT IN (" & intSelectedCode & ") AND tranSalesHeaderI.DocumentDate Between '" & Format(CDate(ObjInfoCtl.datYearStartDate), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpBillDate.Text), "yyyy-MM-dd") & "' " & _
            '                      "                  AND tranSalesHeaderI.CustomerCode = (Select A.CustomerCode from tranSalesHeaderI A Where A.Code IN (" & intSelectedCode & ")) " & _
            '                      "                  AND tranSalesHeaderI.CompanyCode = " & cmbCompany.SelectedValue & "  " & _
            '                      "                  AND tranSalesHeaderI.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_OTHER & ") " & _
            '                      "                  AND 1 = " & btyEntryType
            'End If


            'strSQL = strSQL & " ) AS FinalSource " & _
            '         "WHERE    FinalSource.NetAmount - FinalSource.SettleAmount > 0"

            'dtbPendingBills = oGetData.OpenRecordSet(strSQL)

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
                        strInvoiceType = "Labour Invoice"
                    Case CONST_INVOICETYPE_WithCForm
                        strInvoiceType = "Retail Invoice"
                    Case CONST_INVOICETYPE_WithoutCForm
                        strInvoiceType = "Retail Invoice"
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
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If dtbReportData(0)("BillCode") = "1" Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aDevalBill.rdlc"
                ElseIf dtbReportData(0)("BillCode") = "2" Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aKUBill.rdlc"
                ElseIf dtbReportData(0)("BillCode") = "4" Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aAccountBill.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aRasmayBill.rdlc"
                End If
            End If

            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_" & ObjInfoCtl.ProcedureNameSalesBill, dtbReportData))
            ShowViewer.ShowDialog()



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

            dgSales.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = intItemCode
            dgSales.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = IIf(bolWithoutStockItem, 0, txtItem.Tag)
            dgSales.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = txtItem.Text
            dgSales.Item(Cons_Grid_Detail_SrNo, intRowPosition).Value = txtSrNo.Text
            dgSales.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = txtQuantity.Text

            dgSales.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = strItemUOM
            dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(CDbl(txtRate.Text), "#0.00")

            dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = Format(CDbl(txtRate.Text) * CDbl(txtQuantity.Text), "#0.00")


            dblActualRate = dblItemAmount
            '  dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = 0
            dgSales.FirstDisplayedScrollingRowIndex = dgSales.RowCount - 1

            If Not bolWithoutStockItem Then
                objDBError = oDetailData.InsertTempSalesItemRecord(txtItem.Tag, ObjInfoCtl.UserCode, txtQuantity.Text)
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
                dblSalesDetailQuantity = dgSales.Item(Cons_Grid_Detail_Quantity, dgSales.CurrentRow.Index).Value
                intSalesDetailItemCode = dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value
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



    Private Sub cmbInvoiceType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbInvoiceType.SelectedIndexChanged
        If Not bolFormLoad Then

            If cmbInvoiceType.SelectedIndex = CONST_INVOICETYPE_SERVICE Then
                txtVATAmount.Text = 0
                txtVATPercentage.Text = 0
                txtAddVATPercentage.Text = 0
                txtCSTPercentage.Text = 0
                txtCSTAmount.Text = 0
            ElseIf cmbInvoiceType.SelectedIndex = 4 Then
                txtCSTPercentage.Text = 5
            ElseIf cmbInvoiceType.SelectedIndex = 1 Then
                txtVATPercentage.Text = 4
                txtAddVATPercentage.Text = 1
                txtCSTPercentage.Text = 0
                txtCSTAmount.Text = 0
            ElseIf cmbInvoiceType.SelectedIndex = 0 Then
                txtVATPercentage.Text = 4
                txtAddVATPercentage.Text = 1

                'If bolIsOutStateCustomer = True Then
                '    txtCSTPercentage.Text = 5
                'Else
                '    txtCSTPercentage.Text = 2
                'End If
            ElseIf cmbInvoiceType.SelectedIndex = 3 Then
                txtCSTPercentage.Text = 2
                txtVATAmount.Text = 0
                txtVATPercentage.Text = 0
                txtAddVATPercentage.Text = 0
            End If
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
                dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value = Format(Math.Round(CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value), 2), "#0.00")

                dblItemAmount = dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value

            Next

            txtCSTAmount.Text = 0
            txtCSTPercentage.Text = 0

            Call CalculateNetBillAmount(True)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cmbSalesType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not cmbSalesType.SelectedIndex = CONST_SALESTYPE_CREDIT Then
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



    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged

        If Not bolFormLoad Then

            If pnlHelpGrid.Visible = False Then
                If bolHelpCloseByEscape Then

                    If bolCustomerHelp Then
                        txtCustomer.Text = ""
                        txtCustomer.Focus()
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
    Private Sub GetSelectedItemDetail()

        Dim dtbBarCodeItem As DataTable

        Try

            If txtItem.Text <> "" Then


                dtbBarCodeItem = oTagItemData.GetBarCodeWiseItem(oTagItemEnt.BarCode, CDate(dtpBillDate.Text), ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)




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
                    '    txtCSTPercentage.Text = dblCSTPercentage

                    strItemName = dtbBarCodeItem.Rows(0)("ItemName")
                    strBarCode = dtbBarCodeItem.Rows(0)("BarCode")
                    dblItemOrigionalQuantity = dtbBarCodeItem.Rows(0)("Quantity")

                    lblStockQuantity.Text = dblItemOrigionalQuantity

                    dblRate = dtbBarCodeItem.Rows(0)("WholeSalesRate")


                    'If cmbTaxType.SelectedIndex = CONST_WHOLESALES_TAX_INCLUDE Then
                    '    dblItemDiscountPercentage = 100 - ((100 / (100 + dblVATPercentage + dblAdditionalVATPercentage + dblCSTPercentage)) * 100)
                    '    dblItemDiscountAmount = dblItemDiscountPercentage * dblRate * 0.01
                    '    txtDiscountPercentage.Enabled = False
                    '    txtDiscount.Enabled = False
                    'Else
                    dblItemDiscountPercentage = dtbBarCodeItem.Rows(0)("DiscountPercentage")
                    dblItemDiscountAmount = dtbBarCodeItem.Rows(0)("DiscountPercentage") * dblRate / 100
                    ' txtDiscountPercentage.Enabled = True
                    'txtDiscount.Enabled = True
                    'End If

                    dblNetRate = dblRate - dblItemDiscountAmount

                    dblItemCostPrice = dtbBarCodeItem.Rows(0)("CostRate")

                    intSalesHistoryItemCode = dtbBarCodeItem.Rows(0)("ItemCode")

                    strItemUOM = dtbBarCodeItem.Rows(0)("UOM")
                    dblQuantity = dtbBarCodeItem.Rows(0)("MinSellQuantity")
                    btyStockType = dtbBarCodeItem.Rows(0)("StockEntryType")
                    btyIsReturnItem = 0

                Else

                    Call ResetDetailControl()

                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtItem_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyUp
        If txtItem.Text <> "" Then
            dtbTagItem = oTagItemData.SelectAllForSalesRecord(txtCustomer.Tag, cmbCompany.SelectedValue)


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCustomerHelp = False
            bolTagItemHelp = True
            bolSalesHistory = False
            bolReturnItemHelp = False
            bolWithoutStockItem = False

            SearchGrid.txtSearch.Text = ""
            SearchGrid.dtTable = dtbTagItem
            SearchGrid.HelpField = "ItemName"

            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ITEMCODE).Visible = False

            SearchGrid.txtSearch.Text = txtItem.Text
            SearchGrid.txtSearch.Focus()

            lblHelpName.Text = "Item Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
        If e.KeyCode = Keys.Escape Then
            txtTransport.Focus()
        End If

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
                    dblChangeDiscountPercentage = 100 * dblChangeDiscountAmount / CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    dblChangeRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    dblChangeNetRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) - dblChangeDiscountAmount
                    dblChangeNetAmount = dblChangeNetRate * dblChangeQuantity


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
        'If Not bolWithoutStockItem Then

        '    If (Val(txtQuantity.Text) > Val(lblStockQuantity.Text)) Then
        '        If MsgBox("Quantity Not In Stock.. Continue ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
        '            MsgBox("Quantity Not More than current Stock..!")
        '            txtQuantity.Text = ""
        '            txtQuantity.Focus()
        '        Else
        '            If Val(txtQuantity.Text) > 0 Then
        '                txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
        '            End If
        '        End If

        '    Else
        '        If Val(txtQuantity.Text) > 0 Then
        '            txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")

        '        End If
        '    End If
        'Else

        'End If
        If Val(txtQuantity.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
            '    txtPcs.Text = txtQuantity.Text
        End If
        txtRate.Select()
        txtRate.Focus()

    End Sub

    Private Sub txtVATAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        If Val(txtVATAmount.Text) > 0 Then
            txtVATAmount.Text = Format(CDbl(txtVATAmount.Text), "#0.00")
        Else
            txtVATAmount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(False)

    End Sub


    Private Sub txtAddVATAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs)

        If Val(txtAddVATAmount.Text) > 0 Then
            txtAddVATAmount.Text = Format(CDbl(txtAddVATAmount.Text), "#0.00")
        Else
            txtAddVATAmount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(False)

    End Sub

    Private Sub txtRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRate.Validated
        Try
            If txtRate.Text = "" Then txtRate.Text = 0
            If txtQuantity.Text <> "" Then
                txtAmount.Text = Format(CDbl(txtRate.Text) * CDbl(txtQuantity.Text), "#0.00")
            End If
            txtRate.Text = Format(CDbl(txtRate.Text), "#0.00")
        Catch ex As Exception

        End Try

    End Sub


    Private Sub txtGrossAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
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

    Private Sub cmbSalesType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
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
            Dim frm As New frmCustomer
            frm.Show()
            frm.GetRecordDetail(txtCustomer.Tag)
            frm.bolAddRecord = False
            frm.bolEditRecord = True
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

    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click
        'Dim dt As New DataTable
        'Dim oGetData As New Business.GetRecordSet
        'intSelectedbillNo = intSelectedbillNo + 1
        'dt = oGetData.OpenRecordSet("select code from transalesheader where DocumentNo=" & intSelectedbillNo & " and CompanyCode=" & ObjInfoCtl.CompanyCode)
        'If dt.Rows.Count > 0 Then
        intSelectedCode = intSelectedCode + 1
        Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value = intSelectedCode
        GetRecordDetail(intSelectedCode)
        'End If
    End Sub

    Private Sub btnPrev_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrev.Click
        'Dim dt As New DataTable
        'Dim oGetData As New Business.GetRecordSet
        'intSelectedbillNo = intSelectedbillNo - 1
        'dt = oGetData.OpenRecordSet("select code from transalesheader where DocumentNo=" & intSelectedbillNo & " and CompanyCode=" & ObjInfoCtl.CompanyCode)
        'If dt.Rows.Count > 0 Then
        intSelectedCode = intSelectedCode - 1
        Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value = intSelectedCode
        GetRecordDetail(intSelectedCode)
        ' End If
    End Sub

    Private Sub ToolbtnPicBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        dlgOpenFile.Filter = "PDF Files|*.pdf"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

        If bolEditRecord Then
            dlgOpenFile.FileName = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath & oHeaderEnt.UploadPic
        Else
            dlgOpenFile.FileName = ""
        End If

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picImage.BackgroundImage = Image.FromFile(Application.StartupPath & "\GoldGuysWork.jpg")
            picImage.BackgroundImageLayout = ImageLayout.Stretch
            strImageName = dlgOpenFile.SafeFileName
        Else
            picImage.BackgroundImage = Nothing
            strImageName = ""
        End If
    End Sub

    Private Sub ToolbtnPicRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        picImage.BackgroundImage = Nothing
        strImageName = ""
    End Sub

    Private Sub btnPrintInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintInvoice.Click
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode <> 0 Then

                bolOrigionalInvoice = True
                bolDuplicateInvoice = False

                Call PrintSalesBill(intSelectedCode)

                bolAddRecord = True
                bolEditRecord = False

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub txtCSTAmount_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Val(txtCSTAmount.Text) > 0 Then
            txtCSTAmount.Text = Format(CDbl(txtCSTAmount.Text), "#0.00")
        Else
            txtCSTAmount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtCharges_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCharges.Validated
        If Val(txtCharges.Text) > 0 Then
            txtCharges.Text = Format(CDbl(txtCharges.Text), "#0.00")
        Else
            txtCharges.Text = Format(0, "#0.00")
        End If
        Call CalculateNetBillAmount(False)

    End Sub

    Private Sub txtQuantity_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQuantity.Leave
        If txtQuantity.Text <> "" Then
            txtRate.Focus()
            txtRate.Select()
            txtRate.Focus()
        End If
    End Sub

    Private Sub txtSrNo_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSrNo.Leave
        If txtSrNo.Text <> "" Then
            txtQuantity.Focus()
        End If
    End Sub

    Private Sub btnItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItem.Click
        Dim frm As New frmItem
        frm.Show()
    End Sub
    Private Sub dgSales_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellDoubleClick

        If e.ColumnIndex = Cons_Grid_Detail_ItemName Then

            bolItemEditHelp = False
            bolWithoutStockItem = False
            bolCustomerHelp = False
            bolTagItemHelp = True
            SearchGrid.dtTable = dtbTagItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Item Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()

        End If

    End Sub
    Private Sub dgSales_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellClick
        Dim intChangeRowNumber As Integer
        If bolEditRecord = False Then
            intChangeRowNumber = dgSales.CurrentRow.Index
            dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).ReadOnly = True
            dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).ReadOnly = True
            dgSales.Item(Cons_Grid_Detail_SrNo, intChangeRowNumber).ReadOnly = True
        End If
    End Sub
    Private Sub dgSales_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellEndEdit


        Dim dblChangeSellPrice As Double
        Dim dblChangeDrrate As Double
        Dim dblChangeQuantity As Integer


        Dim objDBError As New Business.DBError
        Dim intChangeRowNumber As Integer

        Try

            oDetailEnt = New Entities.SalesDetail
            oDetailData = New Business.SalesDetail

            If bolEditRecord Then
                intChangeRowNumber = dgSales.CurrentRow.Index
                dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).ReadOnly = False
                dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).ReadOnly = False
                dgSales.Item(Cons_Grid_Detail_SrNo, intChangeRowNumber).ReadOnly = False
                If e.ColumnIndex = Cons_Grid_Detail_Quantity Then
                    dblChangeQuantity = dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value
                    dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value = dblChangeQuantity
                    dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value = Format(CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) * dblChangeQuantity, "#0.00")

                ElseIf e.ColumnIndex = Cons_Grid_Detail_Rate Then
                    dblChangeSellPrice = dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value
                    dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value = Format(dblChangeSellPrice, "#0.00")
                    dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value = Format(CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value) * dblChangeSellPrice, "#0.00")

                End If
                dgSales.RefreshEdit()


                oDetailEnt = oDetailData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_Code, intChangeRowNumber).Value)

                With oDetailEnt
                    'Insert Sales Records 
                    .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    .HeaderCode = oDetailEnt.HeaderCode
                    .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    .Pcs = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    .DRate = 0
                    .DAmt = 0
                    .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, intChangeRowNumber).Value)
                    .ItemName = CStr(dgSales.Item(Cons_Grid_Detail_ItemName, intChangeRowNumber).Value)
                    .LotNoCode = 0
                    .CSTPercentage = 0
                    .CSTAmount = 0
                    .Code = intSelectedCode
                End With

                objDBError = oDetailData.UpdateRecord(oDetailEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            End If

            Call CalculateNetBillAmount(True)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub dtpBillDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpBillDate.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            txtDocumentNo.Focus()
        End If
    End Sub

    Private Sub cmbSalesType_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            cmbInvoiceType.Focus()
        End If
    End Sub

    Private Sub cmbInvoiceType_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles cmbInvoiceType.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            cmbSubCompany.Focus()
        End If
    End Sub

    Private Sub cmbSubCompany_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            txtItem.Focus()
        End If
    End Sub

    Private Sub picImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim prv As New preview(strImageName)
        prv.StartPosition = FormStartPosition.CenterScreen
        prv.Show()
    End Sub
End Class