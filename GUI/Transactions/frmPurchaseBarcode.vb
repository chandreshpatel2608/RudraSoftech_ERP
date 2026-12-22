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

Public Class frmPurchaseBarcode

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
    Private Const Cons_Grid_Search_DocumentNo As Byte = 2
    Private Const Cons_Grid_Search_BillNo As Byte = 3
    Private Const Cons_Grid_Search_ChallanNo As Byte = 4
    Private Const Cons_Grid_Search_SupplierName As Byte = 5
    Private Const Cons_Grid_Search_NetAmount As Byte = 6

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
    Private Const Cons_Grid_Detail_Code As Byte = 1
    Private Const Cons_Grid_Detail_SRNo As Byte = 2
    Private Const Cons_Grid_Detail_HeaderCode As Byte = 3
    Private Const Cons_Grid_Detail_ItemCode As Byte = 4
    Private Const Cons_Grid_Detail_ItemName As Byte = 5
    Private Const Cons_Grid_Detail_DesignCode As Byte = 6
    Private Const Cons_Grid_Detail_DesignNo As Byte = 7
    Private Const Cons_Grid_Detail_SizeCode As Byte = 8
    Private Const Cons_Grid_Detail_SizeName As Byte = 9
    Private Const Cons_Grid_Detail_ColorCode As Byte = 10
    Private Const Cons_Grid_Detail_ColorName As Byte = 11
    Private Const Cons_Grid_Detail_LotNoCode As Byte = 12
    Private Const Cons_Grid_Detail_LotNoName As Byte = 13

    Private Const Cons_Grid_Detail_Quantity As Byte = 14
    Private Const Cons_Grid_Detail_UOM As Byte = 15
    Private Const Cons_Grid_Detail_Pcs As Byte = 16
    Private Const Cons_Grid_Detail_PurchaseRate As Byte = 17
    Private Const Cons_Grid_Detail_Rate As Byte = 18
    Private Const Cons_Grid_Detail_CostRate As Byte = 19
    Private Const Cons_Grid_Detail_MRPPercentage As Byte = 20
    Private Const Cons_Grid_Detail_MRPAmount As Byte = 21
    Private Const Cons_Grid_Detail_DiscAmount As Byte = 22
    Private Const Cons_Grid_Detail_SellRate As Byte = 23
    Private Const Cons_Grid_Detail_Barcode As Byte = 24
    Private Const Cons_Grid_Detail_TotalAmount As Byte = 25

    Private Const Cons_Grid_Detail_VAT_Percentage As Byte = 26
    Private Const Cons_Grid_Detail_VAT_Amount As Byte = 27
    Private Const Cons_Grid_Detail_ADD_VAT_Percentage As Byte = 28
    Private Const Cons_Grid_Detail_ADD_VAT_Amount As Byte = 29
    Private Const Cons_Grid_Detail_CST_Percentage As Byte = 30
    Private Const Cons_Grid_Detail_CST_Amount As Byte = 31
    Private Const Cons_Grid_Detail_CompanyBarcode As Byte = 32

    Private Const Cons_Grid_Detail_IsExstingStock As Byte = 33
    Private Const Cons_Grid_Detail_TagItemCode As Byte = 34

#End Region

#Region " Constatn For UDF Grid "
    Private Const CONST_UDF_CODE As Byte = 0
    Private Const CONST_UDF_FIELD_CODE As Byte = 1
    Private Const CONST_UDF_FIELD_NAME As Byte = 2
    Private Const CONST_UDF_FIELD_VALUE As Byte = 3
    Private Const CONST_UDF_FIELD_AMOUNT As Byte = 4
#End Region


#Region " Private Properties & Methods "

    Dim myDataView As DataView



    Dim LabelFileName As String
    Dim PreviewFileName As String
    Dim Result As Boolean

    Const csFormCaption As String = "LabelBrowser"
    Const csConnected As String = "Connected"
    Const csNotConnected As String = "Not connected"
    Const vtPrompt As Integer = 1
    'Private Var As LabelGalleryPlus3WR.WRVar
    Dim oUDFEntryData As New Business.UDFEntry
    Dim oUDFEntryEnt As New Entities.UDFEntry
    Dim oUDFTemplateDetail As New Business.UDFTemplateDetail

    Dim intSelectedCode As Integer
    Dim dtbPurchaseEntry As DataTable

    'Document No Variables
    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Grid Row Position
    Dim intRowPosition As Integer

    'Data Tables
    Dim dtbSupplier As New DataTable
    Dim dtbItem As New DataTable
    Dim dtbColor As New DataTable
    Dim dtbDesignNo As New DataTable
    Dim dtbSize As New DataTable
    Dim dtbAgent As New DataTable
    Dim dtbTransport As New DataTable
    Dim dtbTagItem As New DataTable
    Dim dtbBarCodeData As New DataTable
    Dim dtbAccountLedger As New DataTable
    Dim dtbLotNo As New DataTable

    Dim dtbExtraField As New DataTable
    'Help Constants
    Dim bolSupplierHelp As Boolean = False
    Dim bolItemHelp As Boolean = False
    Dim bolAgentHelp As Boolean = False
    Dim bolTransportHelp As Boolean = False
    Dim bolColorHelp As Boolean = False
    Dim bolDesignNoHelp As Boolean = False
    Dim bolSizeHelp As Boolean = False
    Dim bolLotNoHelp As Boolean = False
    Dim bolExistingItemHelp As Boolean = False

    Dim bolItemHelpByGrid As Boolean = False
    Dim bolDesignNoHelpByGrid As Boolean = False
    Dim bolSizeHelpByGrid As Boolean = False
    Dim bolColorHelpByGrid As Boolean = False


    'Business Objects
    Dim oHeaderData As New Business.PurchaseHeader
    Dim oHeaderEnt As New Entities.PurchaseHeader

    Dim oDetailData As New Business.PurchaseDetail
    Dim oDetailEnt As New Entities.PurchaseDetail

    Dim oItemCategoryEnt As New Entities.ItemCategory
    Dim oItemCategoryData As New Business.ItemCategory

    Dim oItemCategoryTaxEnt As New Entities.ItemCategoryTaxDetail
    Dim oItemCategoryTaxData As New Business.ItemCategoryTaxDetail


    Dim oUOMEnt As New Entities.UOM
    Dim oUOMData As New Business.UOM

    Dim OSupplierData As New Business.Supplier
    Dim OSupplierEnt As New Entities.Supplier

    Dim OItemData As New Business.Item
    Dim oItemEnt As New Entities.Item

    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

    Dim OColorData As New Business.Color
    Dim OColorEnt As New Entities.Color

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo


    Dim oAgentData As New Business.Agent
    Dim OAgentEnt As New Entities.Agent
    Dim OTransportData As New Business.Transport

    Dim OTagItemData As New Business.TagItem
    Dim oTagItemEnt As New Entities.TagItem

    Dim oAccountSetup As New Business.AccountSetup
    Dim oAccountData As New Business.Account

    Dim oCityEnt As New Entities.City
    Dim oCityData As New Business.City

    Dim btyIsOutStateSupplier As Byte

    Dim btyEntryType As Byte
    Dim intVoucherType As Integer

    'Ledger Posting
    Dim intPurchaseLedgerAccount As Integer
    Dim intCashLedgerAccount As Integer
    Dim intVATLedgerAccount As Integer
    Dim intAddVATLedgerAccount As Integer
    Dim intCSTLedgerAccount As Integer
    Dim intDiscountLedgerAccount As Integer
    Dim intExciseLedgerAccount As Integer
    Dim intCessLedgerAccount As Integer
    Dim intHigherLedgerAccount As Integer

    Dim dblVATPercentage As Double
    Dim dblAddVATPercentage As Double
    Dim dblCSTPercentage As Double

    Dim dblVATAmount As Double
    Dim dblAddVATAmount As Double

    Dim dblItemVATPercentage As Double
    Dim dblItemADDVatPercentage As Double
    Dim dblItemCSTPercentage As Double

    Dim oTaxData As New Business.TaxDetail
    Dim oTaxEnt As New Entities.TaxDetail
    Dim dtbTax As New DataTable
    'Barcode variables 
    Dim oPrintBarCodeData As New Business.PrintBarCode
    Dim oPrintBarCodeEnt As New Entities.PrintBarCode

    Dim dtb As New DataTable
    Dim ShowViewer As New frmReportViewer
    ''
    Dim strCompanyName1 As String = String.Empty
    Dim strBarCode1 As String = String.Empty
    Dim strDepartment1 As String = String.Empty
    Dim strItemCategory1 As String = String.Empty
    Dim strItemShortName1 As String = String.Empty
    Dim strItemName1 As String = String.Empty
    Dim strBrand1 As String = String.Empty
    Dim strStyle1 As String = String.Empty
    Dim strPattern1 As String = String.Empty
    Dim strColor1 As String = String.Empty
    Dim strSize1 As String = String.Empty
    Dim dblMRP1 As Double
    Dim dblSellRate1 As Double
    Dim dblCostPrice1 As Double
    Dim strSecreateCode1 As String = String.Empty
    Dim dblQuantity1 As Double
    Dim datPurchaseDate1 As DateTime
    Dim strReferenceNo1 As String = String.Empty
    Dim strSupplierCode1 As String = String.Empty

    Dim strCompanyName2 As String = String.Empty
    Dim strBarCode2 As String = String.Empty
    Dim strDepartment2 As String = String.Empty
    Dim strItemCategory2 As String = String.Empty
    Dim strItemShortName2 As String = String.Empty
    Dim strItemName2 As String = String.Empty
    Dim strBrand2 As String = String.Empty
    Dim strStyle2 As String = String.Empty
    Dim strPattern2 As String = String.Empty
    Dim strColor2 As String = String.Empty
    Dim strSize2 As String = String.Empty
    Dim dblMRP2 As Double
    Dim dblSellRate2 As Double
    Dim dblCostPrice2 As Double
    Dim strSecreateCode2 As String = String.Empty
    Dim dblQuantity2 As Double
    Dim datPurchaseDate2 As DateTime
    Dim strReferenceNo2 As String = String.Empty
    Dim strSupplierCode2 As String = String.Empty

    Dim strCompanyName3 As String = String.Empty
    Dim strBarCode3 As String = String.Empty
    Dim strDepartment3 As String = String.Empty
    Dim strItemCategory3 As String = String.Empty
    Dim strItemShortName3 As String = String.Empty
    Dim strItemName3 As String = String.Empty
    Dim strBrand3 As String = String.Empty
    Dim strStyle3 As String = String.Empty
    Dim strPattern3 As String = String.Empty
    Dim strColor3 As String = String.Empty
    Dim strSize3 As String = String.Empty
    Dim dblMRP3 As Double
    Dim dblSellRate3 As Double
    Dim dblCostPrice3 As Double
    Dim strSecreateCode3 As String = String.Empty
    Dim dblQuantity3 As Double
    Dim datPurchaseDate3 As DateTime
    Dim strReferenceNo3 As String = String.Empty
    Dim strSupplierCode3 As String = String.Empty

    Dim strCompanyName4 As String = String.Empty
    Dim strBarCode4 As String = String.Empty
    Dim strDepartment4 As String = String.Empty
    Dim strItemCategory4 As String = String.Empty
    Dim strItemShortName4 As String = String.Empty
    Dim strItemName4 As String = String.Empty
    Dim strBrand4 As String = String.Empty
    Dim strStyle4 As String = String.Empty
    Dim strPattern4 As String = String.Empty
    Dim strColor4 As String = String.Empty
    Dim strSize4 As String = String.Empty
    Dim dblMRP4 As Double
    Dim dblSellRate4 As Double
    Dim dblCostPrice4 As Double
    Dim strSecreateCode4 As String = String.Empty
    Dim dblQuantity4 As Double
    Dim datPurchaseDate4 As DateTime
    Dim strReferenceNo4 As String = String.Empty
    Dim strSupplierCode4 As String = String.Empty

    Dim strCompanyName5 As String = String.Empty
    Dim strBarCode5 As String = String.Empty
    Dim strDepartment5 As String = String.Empty
    Dim strItemCategory5 As String = String.Empty
    Dim strItemShortName5 As String = String.Empty
    Dim strItemName5 As String = String.Empty
    Dim strBrand5 As String = String.Empty
    Dim strStyle5 As String = String.Empty
    Dim strPattern5 As String = String.Empty
    Dim strColor5 As String = String.Empty
    Dim strSize5 As String = String.Empty
    Dim dblMRP5 As Double
    Dim dblSellRate5 As Double
    Dim dblCostPrice5 As Double
    Dim strSecreateCode5 As String = String.Empty
    Dim dblQuantity5 As Double
    Dim datPurchaseDate5 As DateTime
    Dim strReferenceNo5 As String = String.Empty
    Dim strSupplierCode5 As String = String.Empty

    Dim btyNoOfBlankBarCode As Byte


    Dim dtbReportData As New DataTable
    Dim m_streams As IList(Of IO.Stream)
    Dim ps As Printing.PrinterSettings ' populated with a return from a PrintDialog
    Dim m_currentPageIndex As Integer

    Dim btyCalculatorRequired As Byte
    Dim dblCalculatorFactor As Double


    Dim dblTotalGrossAmount As Double
    Dim dblTotalVATAmount As Double
    Dim dblTotalADDVATAmount As Double
    Dim dblTotalCSTAmount As Double
    Dim dblTotalQuantity As Double
    Dim dblTotalPCs As Double

    Dim intSizeSequenceNo As Integer

    Dim btyIsExistingStock As Byte
    Dim intTagItemCode As Integer
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            If ObjInfoCtl.CRMEnable Then
                btnExtraFields.Visible = True
            Else
                btnExtraFields.Visible = False
            End If

            'All Supplier For GetRecordDetail Search
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbColor = OColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSupplier = OSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbAgent = oAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbTransport = OTransportData.SelectAllTransportForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbItem = OItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetHeaderControl()
            Call ResetDetailControl()

            SetToolBarButton(frmMode.Add)

            If _drillDownCode <> 0 Then
                'GetRecordDetail(_drillDownCode)
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(_drillDownCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If

            txtSupplier.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#Region " Form Keydown Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolAgentHelp Then

                frmMaster = New frmAgent
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbAgent = oAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbAgent
                    SearchGrid.HelpField = "AgentName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Agent Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolColorHelp Then

                frmMaster = New frmColor
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbColor = OColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbColor
                    SearchGrid.HelpField = "ColorName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = " Color Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolLotNoHelp Then

                frmMaster = New frmLotNo
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbLotNo
                    SearchGrid.HelpField = "LotNoName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = " Lot No Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolItemHelp Then

                frmMaster = New frmItem
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbItem = OItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbItem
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

                    dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbSize
                    SearchGrid.HelpField = "SizeName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Size Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If


            ElseIf bolSupplierHelp Then

                frmMaster = New frmSupplier
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSupplier = OSupplierData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbSupplier
                    SearchGrid.HelpField = "SupplierName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Supplier Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"


                End If

            ElseIf bolTransportHelp Then

                frmMaster = New frmTransport
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbTransport = OTransportData.SelectAllTransportForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbTransport
                    SearchGrid.HelpField = "TransportName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Transport Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"


                End If

            End If

        End If


        If e.KeyCode = Keys.F4 Then
            Call DesignNoHelp()
        End If

        'If e.KeyCode = Keys.F1 Then
        '    Call ExistingItemHelp()
        'End If



        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            If bolAddRecord Then
                Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
                btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                Call GetVoucherTypeDetail()
            End If

        ElseIf e.KeyCode = Keys.F9 Then
            If bolAddRecord Then
                Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
                btyEntryType = CONST_ENTRYTYPE_LEGAL
                Call GetVoucherTypeDetail()

            End If

        End If

    End Sub
#End Region

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()

        With Me

            dlgOpenFile.FileName = ""

            .dtpDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpDueDate.Value = Date.Today
            .dtpDueDate.Checked = False
            .cmbPurchaseType.SelectedIndex = CONST_SALESTYPE_CREDIT


            .txtAdditionalCharges.Text = Format(0, "#0.00")
            .txtAgent.Tag = 0
            .txtAgent.Text = ""
            .txtAmount.Text = Format(0, "#0.00")
            .txtBillNo.Text = ""
            .txtChallanNo.Text = ""

            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtDiscount.Text = Format(0, "#0.00")
            .txtDiscountPercentage.Text = 0

            .txtItem.Tag = 0
            .txtItem.Text = ""

            .txtLotNo.Tag = 0
            .txtLotNo.Text = ""

            .txtAdditionalCharges.Text = Format(0, "#0.00")

            .txtMRP.Text = Format(0, "#0.00")
            .txtMRPPercentage.Text = Format(0, "#0.00")
            .txtNetBillAmount.Text = Format(0, "#0.00")
            .txtNotes.Text = ""
            .txtQuantity.Text = Format(0, "#0.00")
            .txtPcs.Text = Format(0, "#0.00")
            .txtRateDifference.Text = Format(0, "#0.00")
            .txtRate.Text = Format(0, "#0.00")
            .txtRoundOffAmount.Text = Format(0, "#0.00")
            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""
            btyIsOutStateSupplier = CONST_NO
            .txtTransport.Tag = 0
            .txtTransport.Text = ""

            dblVATPercentage = oTaxData.SelectLatestTaxRate(TaxType.VAT, dtpDate.Text, ObjInfoCtl.CompanyCode)
            dblAddVATPercentage = oTaxData.SelectLatestTaxRate(TaxType.ADDITIONAL_VAT, dtpDate.Text, ObjInfoCtl.CompanyCode)
            dblCSTPercentage = oTaxData.SelectLatestTaxRate(TaxType.CST, dtpDate.Text, ObjInfoCtl.CompanyCode)


            txtVATAmount.Text = Format(0, "#0.00") 
            txtAdditionalVATAmount.Text = Format(0, "#0.00")

            txtCSTPercentage.Text = Format(0, "#0.00")
            txtCSTAmount.Text = Format(0, "#0.00")

            txtCessAmount.Text = Format(0, "#0.00")
            txtExciseAmount.Text = Format(0, "#0.00")
            txtHigherCessAmount.Text = Format(0, "#0.00")

            .dgItemDetail.Rows.Clear()
            .dgItemDetail.RowCount = 0

            .txtColor.Tag = 0
            .txtColor.Text = ""

            .txtSize.Text = ""
            .txtSize.Tag = 0
            .txtItem.Tag = 0
            .txtItem.Text = ""
            .txtRate.Text = ""
            .txtMRP.Text = ""
            .txtAmount.Text = ""
            .txtDesignNo.Tag = 0
            .txtDesignNo.Text = ""

            dblTotalGrossAmount = 0
            dblTotalVATAmount = 0
            dblTotalADDVATAmount = 0
            dblTotalCSTAmount = 0

            .lblSupplierAccountBalance.Text = ""
            .txtSupplierCity.Text = ""
            .txtSupplierPhoneNo.Text = ""


            If ObjInfoCtl.ActivateCompanyBarcode = CONST_NO Then
                dgItemDetail.Columns(Cons_Grid_Detail_CompanyBarcode).Visible = False
            End If

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)
            Call GetVoucherTypeDetail()

            bolAddRecord = True


        End With
    End Sub

#End Region

#Region " Reset Detail Control "
    Private Sub ResetDetailControl()
        With Me
            btyIsExistingStock = 0
            intTagItemCode = 0
            .txtQuantity.Text = ""
            .txtPcs.Text = ""
            .txtAmount.Text = ""
            .txtItem.Text = ""
            .txtRate.Text = ""
            .txtMRP.Text = ""
            .txtSellRate.Text = ""
            .txtMRP.Enabled = True
            .txtSellRate.Enabled = True
            .txtMRPPercentage.Enabled = True
            .txtRate.Enabled = True
            .txtDisc.Text = ""
            '.txtColor.Tag = 0
            '.txtColor.Text = ""

        End With

    End Sub
#End Region

#End Region

#Region " Set Tax Detail "

    Private Sub SetTaxDetail()

        Try
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then

                OSupplierEnt = OSupplierData.SelectSingleRecord(txtSupplier.Tag)

                If OSupplierEnt IsNot Nothing Then

                    oCityEnt = oCityData.SelectSingleRecord(OSupplierEnt.CityCode)

                    If oCityEnt IsNot Nothing Then

                        If oCityEnt.StateCode = ObjInfoCtl.CompanyStateCode Then 

                            txtVATAmount.Text = Format(0, "#0.00")
                            txtAdditionalVATAmount.Text = Format(0, "#0.00") 
                            txtCSTAmount.Text = Format(0, "#0.00")
                        Else
                            txtCSTPercentage.Text = Format(dblCSTPercentage, "#0.00")
                            txtCSTAmount.Text = Format(0, "#0.00")
                            txtVATAmount.Text = Format(0, "#0.00")
                            txtAdditionalVATAmount.Text = Format(0, "#0.00")
                        End If
                    Else
                        oCityEnt = New Entities.City
                    End If

                Else

                    txtVATAmount.Text = Format(0, "#0.00") 
                    txtAdditionalVATAmount.Text = Format(0, "#0.00") 
                    txtCSTPercentage.Text = Format(0, "#0.00")
                    txtCSTAmount.Text = Format(0, "#0.00")
                End If
            Else
                 
                txtVATAmount.Text = Format(0, "#0.00") 
                txtAdditionalVATAmount.Text = Format(0, "#0.00")

                txtCSTPercentage.Text = Format(0, "#0.00")
                txtCSTAmount.Text = Format(0, "#0.00")

            End If



        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            'oCityEnt = Nothing
            'oCityData = Nothing
        End Try
    End Sub

#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then

            Me.BackColor = Drawing.Color.LightSteelBlue
            Me.tabEntry.BackColor = Drawing.Color.LightSteelBlue
            Me.tabSearch.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlHelpGrid.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlHeader.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlSearch.BackColor = Drawing.Color.LightSteelBlue
            Me.grpBillSummary.BackColor = Drawing.Color.LightSteelBlue

            btyEntryType = btyPassEntryType

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlHelpGrid.BackColor = Drawing.Color.RosyBrown
            Me.pnlHeader.BackColor = Drawing.Color.RosyBrown
            Me.pnlSearch.BackColor = Drawing.Color.RosyBrown
            Me.grpBillSummary.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
            Call SetTaxDetail()
            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

        End If

        Call CalculateNetBillAmount()

    End Sub

#End Region

#Region " Reset Search TextBox "

    Private Sub ResetSearchControl()

        txtSearchSupplierBillNo.Enabled = True
        txtSearchChallanNo.Enabled = True
        txtSearchDate.Enabled = True
        txtSearchNetAmount.Enabled = True
        txtSearchSupplier.Enabled = True
        txtSearchDocumentNo.Enabled = True

        txtSearchSupplierBillNo.Text = ""
        txtSearchChallanNo.Text = ""
        txtSearchDate.Text = ""
        txtSearchSupplier.Text = ""
        txtSearchNetAmount.Text = ""
        txtSearchDocumentNo.Text = ""

    End Sub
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


        btnPrint.Visible = False
        btnPrintSeparator.Visible = False
        btnJV.Visible = True
        btnJVSeperator.Visible = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False


            btnPrint.Visible = False
            btnPrintSeparator.Visible = False
            btnJV.Visible = False
            btnJVSeperator.Visible = False
        ElseIf mode = frmMode.Search Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False

            btnPrint.Visible = True
            btnPrintSeparator.Visible = True

            Call LoadDataInGrid()
            Call ResetSearchControl()

        ElseIf mode = frmMode.View Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False

            btnPrint.Visible = False
            btnPrintSeparator.Visible = False
        End If
    End Sub

#End Region

#Region " Get VoucherType Detail "

    Private Sub GetVoucherTypeDetail()
        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_PURCHASE)
                intVoucherType = CONST_VOUCHERTYPE_PURCHASE
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_PURCHASE)
                intVoucherType = CONST_VOUCHERTYPE_PURCHASE_ILLEGAL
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


                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNo(ObjInfoCtl.CompanyCode, _
                                                                            ObjInfoCtl.YearCode _
                                                                            )), strDocumentNoFormat)

                Else
                    strDocumentNo = Format(Now(), "ddMMHHmm")
                End If

                lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim

            Else
                MessageBox.Show("Record not found", "Purchase VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolSizeHelp Then
            txtSize.Tag = 0
            txtSize.Text = ""
            intSizeSequenceNo = 0
            txtSize.Focus()
        End If

        If bolAgentHelp Then
            txtAgent.Tag = 0
            txtAgent.Text = ""
            txtAgent.Focus()
        End If

        If bolColorHelp Then
            txtColor.Tag = 0
            txtColor.Text = ""
            txtColor.Focus()
        End If

        If bolItemHelp Then
            txtItem.Tag = 0
            txtItem.Text = ""
            txtItem.Focus()
        End If

        If bolSupplierHelp Then
            txtSupplier.Tag = 0
            txtSupplier.Text = ""
            txtSupplier.Focus()
        End If

        If bolTransportHelp Then
            txtTransport.Tag = 0
            txtTransport.Text = ""
            txtTransport.Focus()
        End If

        lblInstruction.Text = ""
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click
        Dim objDBError As New Business.DBError

        Try

            If bolColorHelp Then
                txtColor.Tag = r(0)
                txtColor.Text = r(1)
                bolColorHelp = False
                lblInstruction.Text = ""
                txtLotNo.Focus()

            ElseIf bolSizeHelp Then
                txtSize.Tag = r(0)
                txtSize.Text = r(1)
                bolSizeHelp = False
                intSizeSequenceNo = r(2)
                lblInstruction.Text = ""
                txtColor.Focus()

            ElseIf bolSupplierHelp Then

                txtSupplier.Tag = r(0)
                txtSupplier.Text = r(1)
                bolSupplierHelp = False
                txtSupplierCity.Text = r(2)
                txtSupplierPhoneNo.Text = r(3)

                OSupplierEnt = OSupplierData.SelectSingleRecord(txtSupplier.Tag)

                If OSupplierEnt IsNot Nothing Then

                    txtDueDays.Text = OSupplierEnt.DueDays
                    dtpDueDate.Value = CDate(dtpDate.Text).AddDays(txtDueDays.Text)
                    txtAgent.Tag = OSupplierEnt.AgentCode
                    OAgentEnt = oAgentData.SelectSingleRecord(OSupplierEnt.AgentCode)

                    If OAgentEnt IsNot Nothing Then
                        txtAgent.Text = OAgentEnt.Name
                    Else
                        txtAgent.Text = ""
                    End If

                    txtMRPPercentage.Text = Format(OSupplierEnt.DefaultMRPPercentage, "#0.00")

                    oCityEnt = oCityData.SelectSingleRecord(OSupplierEnt.CityCode)
                    If oCityEnt IsNot Nothing Then
                        If oCityEnt.StateCode = ObjInfoCtl.CompanyStateCode Then
                            btyIsOutStateSupplier = CONST_NO
                        Else
                            btyIsOutStateSupplier = CONST_YES
                        End If
                    Else
                        oCityEnt = New Entities.City
                        btyIsOutStateSupplier = CONST_NO
                    End If

                    Call SetTaxDetail()

                    dtbAccountLedger = oAccountData.AccountBalanceBoth(txtSupplier.Tag, ObjInfoCtl.YearCode, dtpDate.Text, ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    If dtbAccountLedger IsNot Nothing Then
                        lblSupplierAccountBalance.Visible = True
                        If dtbAccountLedger.Rows(0)("NetAmount") <> 0 Then
                            lblSupplierAccountBalance.Text = Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) & IIf(dtbAccountLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                        Else
                            lblSupplierAccountBalance.Text = ""
                        End If

                    End If


                Else
                    txtAgent.Tag = 0
                    txtAgent.Text = 0
                End If

                lblInstruction.Text = ""
                dtpDate.Focus()

            ElseIf bolItemHelp Then

                Dim dblTopSellRate As Double

                txtItem.Text = r(1)
                txtItem.Tag = r(0)
                bolItemHelp = False
                oItemEnt = OItemData.SelectSingleRecord(txtItem.Tag)

                If oItemEnt IsNot Nothing Then
                    oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                    If oItemCategoryEnt IsNot Nothing Then

                        'Unit Of Mesurement Detail

                        oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                        If oUOMEnt IsNot Nothing Then
                            btnInchCalculator.Text = oUOMEnt.Symbol
                            btyCalculatorRequired = oUOMEnt.CalculatorRequired
                            dblCalculatorFactor = oUOMEnt.CalculatorFormula
                        Else
                            btnInchCalculator.Text = ""
                            btyCalculatorRequired = 0
                            dblCalculatorFactor = 0
                        End If

                        'Tax Detail
                        If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                            If btyIsOutStateSupplier = CONST_NO Then
                                dblItemVATPercentage = oItemCategoryTaxData.GetAsOnDateTaxRate(TaxType.VAT, oItemEnt.ItemCategoryCode, dtpDate.Text)
                                dblItemADDVatPercentage = oItemCategoryTaxData.GetAsOnDateTaxRate(TaxType.ADDITIONAL_VAT, oItemEnt.ItemCategoryCode, dtpDate.Text)
                                dblItemCSTPercentage = 0 
                            Else
                                dblItemVATPercentage = 0
                                dblItemADDVatPercentage = 0
                                dblItemCSTPercentage = oItemCategoryTaxData.GetAsOnDateTaxRate(TaxType.CST, oItemEnt.ItemCategoryCode, dtpDate.Text)
                                txtCSTPercentage.Text = dblItemCSTPercentage
                            End If
                        Else
                            dblItemVATPercentage = 0
                            dblItemADDVatPercentage = 0
                            dblItemCSTPercentage = 0
                        End If

                    End If
                End If

                If btyCalculatorRequired <> 0 Then
                    btnInchCalculator.Enabled = True
                    txtQuantity.Enabled = False
                    txtPcs.Enabled = False
                Else
                    btnInchCalculator.Enabled = False
                    txtQuantity.Enabled = True
                    txtPcs.Enabled = True
                End If


                dblTopSellRate = OItemData.GetTopSalesRate(txtItem.Tag)

                txtMRP.Text = Format(dblTopSellRate, "#0.00")
                txtSellRate.Text = Format(dblTopSellRate, "#0.00")
                btyIsExistingStock = CONST_NO
                intTagItemCode = 0
                lblInstruction.Text = "Enter Size Wise Rate Difference"
                txtRateDifference.Text = ""
                txtRateDifference.Focus()

            ElseIf bolExistingItemHelp Then
                txtItem.Text = r(3)
                txtItem.Tag = r(1)
                intTagItemCode = r(0)

                bolExistingItemHelp = False

                oItemEnt = OItemData.SelectSingleRecord(txtItem.Tag)
                oTagItemEnt = OTagItemData.SelectSingleRecord(intTagItemCode)

                If oItemEnt IsNot Nothing Then
                    oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                    If oItemCategoryEnt IsNot Nothing Then

                        'Unit Of Mesurement Detail

                        oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                        If oUOMEnt IsNot Nothing Then
                            btnInchCalculator.Text = oUOMEnt.Symbol
                            btyCalculatorRequired = oUOMEnt.CalculatorRequired
                            dblCalculatorFactor = oUOMEnt.CalculatorFormula
                        Else
                            btnInchCalculator.Text = ""
                            btyCalculatorRequired = 0
                            dblCalculatorFactor = 0
                        End If

                        'Tax Detail
                        If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                            If btyIsOutStateSupplier = CONST_NO Then
                                dblItemVATPercentage = oItemCategoryTaxData.GetAsOnDateTaxRate(TaxType.VAT, oItemEnt.ItemCategoryCode, dtpDate.Text)
                                dblItemADDVatPercentage = oItemCategoryTaxData.GetAsOnDateTaxRate(TaxType.ADDITIONAL_VAT, oItemEnt.ItemCategoryCode, dtpDate.Text)
                                dblItemCSTPercentage = 0
                            Else
                                dblItemVATPercentage = 0
                                dblItemADDVatPercentage = 0
                                dblItemCSTPercentage = oItemCategoryTaxData.GetAsOnDateTaxRate(TaxType.CST, oItemEnt.ItemCategoryCode, dtpDate.Text)
                            End If
                        Else
                            dblItemVATPercentage = 0
                            dblItemADDVatPercentage = 0
                            dblItemCSTPercentage = 0
                        End If

                    End If
                End If

                If btyCalculatorRequired <> 0 Then
                    btnInchCalculator.Enabled = True
                    txtQuantity.Enabled = False
                    txtPcs.Enabled = False
                Else
                    btnInchCalculator.Enabled = False
                    txtQuantity.Enabled = True
                    txtPcs.Enabled = True
                End If

                If oTagItemEnt IsNot Nothing Then
                    txtRate.Text = Format(oTagItemEnt.PurchasePrice, "#0.00")
                    txtMRP.Text = Format(oTagItemEnt.TagPrice, "#0.00")
                    txtSellRate.Text = Format(oTagItemEnt.SellRate, "#0.00")

                    txtSize.Tag = oTagItemEnt.SizeCode
                    oSizeEnt = oSizeData.SelectSingleRecord(oTagItemEnt.SizeCode)
                    If oSizeEnt IsNot Nothing Then
                        txtSize.Text = oSizeEnt.Name
                    Else
                        oSizeEnt = New Entities.Size
                    End If

                    txtDesignNo.Tag = oTagItemEnt.DesignCode
                    oDesignNoEnt = oDesignNoData.SelectSingleRecord(oTagItemEnt.DesignCode)
                    If oDesignNoEnt IsNot Nothing Then
                        txtDesignNo.Text = oDesignNoEnt.Name
                    Else
                        oDesignNoEnt = New Entities.DesignNo
                    End If

                    txtLotNo.Tag = oTagItemEnt.LotNoCode
                    oLotNoEnt = oLotNoData.SelectSingleRecord(oTagItemEnt.LotNoCode)
                    If oLotNoEnt IsNot Nothing Then
                        txtLotNo.Text = oLotNoEnt.Name
                    Else
                        oLotNoEnt = New Entities.LotNo
                    End If

                    txtColor.Tag = oTagItemEnt.ColorCode
                    OColorEnt = OColorData.SelectSingleRecord(oTagItemEnt.ColorCode)
                    If OColorEnt IsNot Nothing Then
                        txtColor.Text = OColorEnt.Name
                    Else
                        OColorEnt = New Entities.Color
                    End If

                    'txtRate.Enabled = False
                    txtMRP.Enabled = False
                    txtSellRate.Enabled = False
                    txtMRPPercentage.Enabled = False
                Else
                    txtRate.Text = Format(0, "#0.00")
                    txtMRP.Text = Format(0, "#0.00")
                    txtSellRate.Text = Format(0, "#0.00")
                End If

                'Abhishek
                btyIsExistingStock = CONST_YES

                lblInstruction.Text = "Enter Size Wise Rate Difference"
                txtRateDifference.Text = ""

                txtQuantity.Focus()

            ElseIf bolAgentHelp Then
                txtAgent.Text = r(1)
                txtAgent.Tag = r(0)
                bolAgentHelp = False
                lblInstruction.Text = ""
                txtTransport.Focus()

            ElseIf bolLotNoHelp Then
                txtLotNo.Text = r(1)
                txtLotNo.Tag = r(0)
                bolLotNoHelp = False
                lblInstruction.Text = ""
                txtQuantity.Focus()

            ElseIf bolTransportHelp Then
                txtTransport.Text = r(1)
                txtTransport.Tag = r(0)
                bolTransportHelp = False
                lblInstruction.Text = ""
                txtDiscountPercentage.Focus()

            ElseIf bolDesignNoHelp Then
                txtDesignNo.Text = r(1)
                txtDesignNo.Tag = r(0)
                bolDesignNoHelp = False
                lblInstruction.Text = ""

                Call SetPriceByDesignNo()

                txtSize.Focus()

            ElseIf bolItemHelpByGrid Then

                bolItemHelpByGrid = False

                dgItemDetail.Item(Cons_Grid_Detail_ItemCode, dgItemDetail.CurrentRow.Index).Value = r(0)
                dgItemDetail.Item(Cons_Grid_Detail_ItemName, dgItemDetail.CurrentRow.Index).Value = r(1)

                If bolEditRecord Then

                    oDetailEnt = oDetailData.SelectSingleRecord(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)

                    With oDetailEnt
                        .SrNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, dgItemDetail.CurrentRow.Index).Value)
                        .MRPAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, dgItemDetail.CurrentRow.Index).Value)
                        .SellRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_SellRate, dgItemDetail.CurrentRow.Index).Value)
                        .WholeSalesRate = .SellRate
                        .Rate = dgItemDetail.Item(Cons_Grid_Detail_Rate, dgItemDetail.CurrentRow.Index).Value
                        .CostRate = dgItemDetail.Item(Cons_Grid_Detail_CostRate, dgItemDetail.CurrentRow.Index).Value
                        .Quantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, dgItemDetail.CurrentRow.Index).Value
                        .Pcs = dgItemDetail.Item(Cons_Grid_Detail_Pcs, dgItemDetail.CurrentRow.Index).Value
                        .TotalAmount = dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, dgItemDetail.CurrentRow.Index).Value
                        .VatAmount = dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, dgItemDetail.CurrentRow.Index).Value
                        .AddVatAmount = dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, dgItemDetail.CurrentRow.Index).Value
                        .CSTAmount = dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, dgItemDetail.CurrentRow.Index).Value
                        .Code = CInt(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)
                        .VatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .AddVatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .CSTPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .CompanyBarcode = CStr(dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, dgItemDetail.CurrentRow.Index).Value)
                        .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, dgItemDetail.CurrentRow.Index).Value)
                        .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, dgItemDetail.CurrentRow.Index).Value)
                        .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, dgItemDetail.CurrentRow.Index).Value)
                        .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, dgItemDetail.CurrentRow.Index).Value)
                        .SrNo = dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, dgItemDetail.CurrentRow.Index).Value
                        .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, dgItemDetail.CurrentRow.Index).Value)
                    End With

                    objDBError = oDetailData.UpdateRecord(oDetailEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                lblInstruction.Text = ""

            ElseIf bolSizeHelpByGrid Then

                bolSizeHelpByGrid = False


                dgItemDetail.Item(Cons_Grid_Detail_SizeCode, dgItemDetail.CurrentRow.Index).Value = r(0)
                dgItemDetail.Item(Cons_Grid_Detail_SizeName, dgItemDetail.CurrentRow.Index).Value = r(1)

                If bolEditRecord Then

                    oDetailEnt = oDetailData.SelectSingleRecord(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)

                    With oDetailEnt
                        .MRPAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, dgItemDetail.CurrentRow.Index).Value)
                        .SellRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_SellRate, dgItemDetail.CurrentRow.Index).Value)
                        .WholeSalesRate = .SellRate
                        .SrNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, dgItemDetail.CurrentRow.Index).Value)
                        .Rate = dgItemDetail.Item(Cons_Grid_Detail_Rate, dgItemDetail.CurrentRow.Index).Value
                        .CostRate = dgItemDetail.Item(Cons_Grid_Detail_CostRate, dgItemDetail.CurrentRow.Index).Value
                        .Quantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, dgItemDetail.CurrentRow.Index).Value
                        .Pcs = dgItemDetail.Item(Cons_Grid_Detail_Pcs, dgItemDetail.CurrentRow.Index).Value
                        .TotalAmount = dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, dgItemDetail.CurrentRow.Index).Value
                        .VatAmount = dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, dgItemDetail.CurrentRow.Index).Value
                        .AddVatAmount = dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, dgItemDetail.CurrentRow.Index).Value
                        .CSTAmount = dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, dgItemDetail.CurrentRow.Index).Value
                        .Code = CInt(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)
                        .VatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .AddVatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .CSTPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .CompanyBarcode = CStr(dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, dgItemDetail.CurrentRow.Index).Value)
                        .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, dgItemDetail.CurrentRow.Index).Value)
                        .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, dgItemDetail.CurrentRow.Index).Value)
                        .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, dgItemDetail.CurrentRow.Index).Value)
                        .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, dgItemDetail.CurrentRow.Index).Value)
                        .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, dgItemDetail.CurrentRow.Index).Value)
                    End With

                    objDBError = oDetailData.UpdateRecord(oDetailEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If


                lblInstruction.Text = ""

            ElseIf bolColorHelpByGrid Then

                bolColorHelpByGrid = False


                dgItemDetail.Item(Cons_Grid_Detail_ColorCode, dgItemDetail.CurrentRow.Index).Value = r(0)
                dgItemDetail.Item(Cons_Grid_Detail_ColorName, dgItemDetail.CurrentRow.Index).Value = r(1)

                If bolEditRecord Then

                    oDetailEnt = oDetailData.SelectSingleRecord(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)

                    With oDetailEnt
                        .MRPAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, dgItemDetail.CurrentRow.Index).Value)
                        .SellRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_SellRate, dgItemDetail.CurrentRow.Index).Value)
                        .WholeSalesRate = .SellRate
                        .SrNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, dgItemDetail.CurrentRow.Index).Value)
                        .Rate = dgItemDetail.Item(Cons_Grid_Detail_Rate, dgItemDetail.CurrentRow.Index).Value
                        .CostRate = dgItemDetail.Item(Cons_Grid_Detail_CostRate, dgItemDetail.CurrentRow.Index).Value
                        .Quantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, dgItemDetail.CurrentRow.Index).Value
                        .Pcs = dgItemDetail.Item(Cons_Grid_Detail_Pcs, dgItemDetail.CurrentRow.Index).Value
                        .TotalAmount = dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, dgItemDetail.CurrentRow.Index).Value
                        .VatAmount = dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, dgItemDetail.CurrentRow.Index).Value
                        .AddVatAmount = dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, dgItemDetail.CurrentRow.Index).Value
                        .CSTAmount = dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, dgItemDetail.CurrentRow.Index).Value
                        .Code = CInt(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)
                        .VatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .AddVatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .CSTPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .CompanyBarcode = CStr(dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, dgItemDetail.CurrentRow.Index).Value)
                        .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, dgItemDetail.CurrentRow.Index).Value)
                        .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, dgItemDetail.CurrentRow.Index).Value)
                        .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, dgItemDetail.CurrentRow.Index).Value)
                        .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, dgItemDetail.CurrentRow.Index).Value)
                        .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, dgItemDetail.CurrentRow.Index).Value)
                    End With

                    objDBError = oDetailData.UpdateRecord(oDetailEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                lblInstruction.Text = ""

            ElseIf bolDesignNoHelpByGrid Then

                bolDesignNoHelpByGrid = False


                dgItemDetail.Item(Cons_Grid_Detail_DesignCode, dgItemDetail.CurrentRow.Index).Value = r(0)
                dgItemDetail.Item(Cons_Grid_Detail_DesignNo, dgItemDetail.CurrentRow.Index).Value = r(1)

                If bolEditRecord Then

                    oDetailEnt = oDetailData.SelectSingleRecord(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)

                    With oDetailEnt
                        .MRPAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, dgItemDetail.CurrentRow.Index).Value)
                        .SellRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_SellRate, dgItemDetail.CurrentRow.Index).Value)
                        .WholeSalesRate = .SellRate
                        .Rate = dgItemDetail.Item(Cons_Grid_Detail_Rate, dgItemDetail.CurrentRow.Index).Value
                        .CostRate = dgItemDetail.Item(Cons_Grid_Detail_CostRate, dgItemDetail.CurrentRow.Index).Value
                        .Quantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, dgItemDetail.CurrentRow.Index).Value
                        .Pcs = dgItemDetail.Item(Cons_Grid_Detail_Pcs, dgItemDetail.CurrentRow.Index).Value
                        .TotalAmount = dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, dgItemDetail.CurrentRow.Index).Value
                        .VatAmount = dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, dgItemDetail.CurrentRow.Index).Value
                        .AddVatAmount = dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, dgItemDetail.CurrentRow.Index).Value
                        .CSTAmount = dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, dgItemDetail.CurrentRow.Index).Value
                        .Code = CInt(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)
                        .VatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .AddVatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .CSTPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, dgItemDetail.CurrentRow.Index).Value)
                        .CompanyBarcode = CStr(dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, dgItemDetail.CurrentRow.Index).Value)
                        .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, dgItemDetail.CurrentRow.Index).Value)
                        .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, dgItemDetail.CurrentRow.Index).Value)
                        .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, dgItemDetail.CurrentRow.Index).Value)
                        .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, dgItemDetail.CurrentRow.Index).Value)
                        .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, dgItemDetail.CurrentRow.Index).Value)
                        .SrNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, dgItemDetail.CurrentRow.Index).Value)
                    End With

                    objDBError = oDetailData.UpdateRecord(oDetailEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                lblInstruction.Text = ""

            Else
                Exit Sub
            End If

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Calculate Net Bill Amount "

    Private Sub CalculateNetBillAmount()

        Dim dblNetAmountAfterDiscount As Double

        Try

            dblTotalGrossAmount = 0
            dblTotalVATAmount = 0
            dblTotalADDVATAmount = 0
            dblTotalCSTAmount = 0
            dblTotalQuantity = 0
            dblTotalPCs = 0


            If dgItemDetail.RowCount > 0 Then
                For intI As Integer = 0 To dgItemDetail.Rows.Count - 1
                    dblTotalGrossAmount += CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intI).Value)
                    dblTotalQuantity += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intI).Value)
                    dblTotalPCs += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Pcs, intI).Value)
                    dblTotalVATAmount += CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intI).Value)
                Next

                dgSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblTotalQuantity, "#0.00")
                dgSummary.Columns(Cons_Grid_Detail_Pcs).HeaderText = Format(dblTotalPCs, "#0.00")
                dgSummary.Columns(Cons_Grid_Detail_TotalAmount).HeaderText = Format(dblTotalGrossAmount, "#0.00")

                If dgItemDetail.RowCount > 0 Then
                    dgItemDetail.FirstDisplayedScrollingRowIndex = dgItemDetail.RowCount - 1
                End If

                txtGrossAmount.Text = Format(dblTotalGrossAmount, "#0.00")

            End If

            dblNetAmountAfterDiscount = CDbl(txtGrossAmount.Text) - CDbl(txtDiscount.Text)

            txtVATAmount.Text = Format(Math.Round(dblTotalVATAmount, 2), "#0.00")
            txtAdditionalVATAmount.Text = Format(Math.Round(dblTotalVATAmount, 2), "#0.00")
            txtCSTAmount.Text = Format(Math.Round(dblNetAmountAfterDiscount * CDbl(txtCSTPercentage.Text) * 0.01, 2), "#0.00")


            txtNetBillAmount.Text = Format(CDbl(txtGrossAmount.Text) _
                                           - CDbl(txtDiscount.Text) _
                                           + CDbl(txtAdditionalCharges.Text) _
                                           + CDbl(txtCSTAmount.Text) _
                                           + CDbl(txtVATAmount.Text) _
                                           + CDbl(txtExciseAmount.Text) _
                                           + CDbl(txtCessAmount.Text) _
                                           + CDbl(txtHigherCessAmount.Text) _
                                           + CDbl(txtAdditionalVATAmount.Text), "#0.00")

            Dim dblNetBillAmount As Double

            'dblNetBillAmount = Math.Floor(CDbl(txtNetBillAmount.Text))

            dblNetBillAmount = Math.Round(CDbl(txtNetBillAmount.Text), MidpointRounding.ToEven, MidpointRounding.ToEven)

            txtRoundOffAmount.Text = Format(dblNetBillAmount - CDbl(txtNetBillAmount.Text), "#0.00")
            txtNetBillAmount.Text = Format(dblNetBillAmount, "#0.00")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbPurchaseDetail As New DataTable
        Dim intPurchaseDetail As Integer

        Dim dviewSupplier As New DataView(dtbSupplier)
        Dim dviewAgent As New DataView(dtbAgent)
        Dim dviewTransport As New DataView(dtbTransport)


        Try
            oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)

            With Me
                .cmbPurchaseType.SelectedIndex = oHeaderEnt.PurchaseType
                .dtpDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                .lblDocumentNo.Text = oHeaderEnt.DocumentNoPrefix & Format(Val(oHeaderEnt.DocumentNo), strDocumentNoFormat) & oHeaderEnt.DocumentNoSufix

                strDocumentNo = oHeaderEnt.DocumentNo
                DocumentNoPrefix = oHeaderEnt.DocumentNoPrefix
                DocumentNoSufix = oHeaderEnt.DocumentNoSufix

                .dtpDueDate.Value = oHeaderEnt.DueDate

                .txtAdditionalCharges.Text = Format(oHeaderEnt.AdditionalCharges, "#0.00")
                .txtAdditionalVATAmount.Text = Format(oHeaderEnt.AdditionalVATAmount, "#0.00")
                .txtAgent.Tag = oHeaderEnt.AgentCode

                dviewAgent.RowFilter = "AgentCode = " & oHeaderEnt.AgentCode
                If dviewAgent.Count > 0 Then
                    txtAgent.Text = dviewAgent.Item(0)(1)
                Else
                    txtAgent.Text = ""
                End If

                .txtBillNo.Text = oHeaderEnt.BillNo
                .txtChallanNo.Text = oHeaderEnt.ChallanNo
                .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                .txtDiscount.Text = Format(oHeaderEnt.Discount, "#0.00")
                .txtDiscountPercentage.Text = Format(oHeaderEnt.DiscountPercentage, "#0.00")

                dblTotalGrossAmount = Format(oHeaderEnt.GrossAmount, "#0.00")


                .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")
                .txtNotes.Text = oHeaderEnt.Notes

                .txtRoundOffAmount.Text = Format(oHeaderEnt.RoundOff, "#0.00")
                .txtSupplier.Tag = oHeaderEnt.SupplierCode

                OSupplierEnt = OSupplierData.SelectSingleRecord(txtSupplier.Tag)
                If OSupplierEnt IsNot Nothing Then

                    txtSupplier.Text = OSupplierEnt.Name

                    'oCityEnt = New Entities.City
                    'oCityData = New Business.City

                    oCityEnt = oCityData.SelectSingleRecord(OSupplierEnt.CityCode)
                    If oCityEnt IsNot Nothing Then
                        txtSupplierCity.Text = oCityEnt.Name
                        If oCityEnt.StateCode = ObjInfoCtl.CompanyStateCode Then
                            btyIsOutStateSupplier = CONST_NO
                        Else
                            btyIsOutStateSupplier = CONST_YES
                        End If
                    Else
                        oCityEnt = New Entities.City
                        btyIsOutStateSupplier = CONST_NO
                    End If
                Else
                    txtSupplier.Name = ""
                    btyIsOutStateSupplier = CONST_NO
                End If


                .txtTransport.Tag = oHeaderEnt.TransportCode
                dviewTransport.RowFilter = "TransportCode = " & oHeaderEnt.TransportCode

                If dviewTransport.Count > 0 Then
                    txtTransport.Text = dviewTransport.Item(0)(1)
                Else
                    txtTransport.Text = ""
                End If

                '.txtTransportCharges.Text = Format(oHeaderEnt.TransportCharges, "#0.00")
                .txtVATAmount.Text = Format(oHeaderEnt.VATAmount, "#0.00")

                dviewTransport.RowFilter = "TransportCode = " & oHeaderEnt.TransportCode

                If dviewTransport.Count > 0 Then
                    txtTransport.Text = dviewTransport.Item(0)(1)
                Else
                    txtTransport.Text = ""
                End If 
                .txtCSTPercentage.Text = Format(oHeaderEnt.CSTPercentage, "#0.00")
                .txtCSTAmount.Text = Format(oHeaderEnt.CSTAmount, "#0.00")

                .txtExciseAmount.Text = Format(oHeaderEnt.ExciseAmount, "#0.00")
                .txtCessAmount.Text = Format(oHeaderEnt.EducationCessAmount, "#0.00")
                .txtHigherCessAmount.Text = Format(oHeaderEnt.HigherEducationCessAmount, "#0.00")


                'Bill Image
                If oHeaderEnt.BillImage IsNot Nothing Then
                    Using ms As New IO.MemoryStream(CType(oHeaderEnt.BillImage, Byte()))
                        Dim img As Image = Image.FromStream(ms)
                        picBillImage.BackgroundImage = img
                        picBillImage.BackgroundImageLayout = ImageLayout.Stretch
                    End Using
                End If

                'Get Detail Records
                dtbPurchaseDetail = oDetailData.SelectAllRecord(oHeaderEnt.Code)

                dblTotalGrossAmount = 0
                dblTotalCSTAmount = 0
                dblTotalADDVATAmount = 0
                dblTotalVATAmount = 0
                dblTotalQuantity = 0
                dblTotalPCs = 0

                If dtbPurchaseDetail.Rows.Count > 0 Then

                    dgItemDetail.Rows.Clear()
                    dgItemDetail.Rows.Add(dtbPurchaseDetail.Rows.Count)

                    For intPurchaseDetail = 0 To dtbPurchaseDetail.Rows.Count - 1

                        dgItemDetail.Item(Cons_Grid_Detail_RowStatus, intPurchaseDetail).Value = GridRowStatus.Ideal
                        dgItemDetail.Item(Cons_Grid_Detail_Code, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("Code")
                        dgItemDetail.Item(Cons_Grid_Detail_SRNo, intPurchaseDetail).Value = intPurchaseDetail + 1
                        dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("HeaderCode")
                        dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ItemCode")
                        dgItemDetail.Item(Cons_Grid_Detail_ItemName, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ItemName")
                        dgItemDetail.Item(Cons_Grid_Detail_ColorCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ColorCode")
                        dgItemDetail.Item(Cons_Grid_Detail_ColorName, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ColorName")
                        dgItemDetail.Item(Cons_Grid_Detail_SizeCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("SizeCode")
                        dgItemDetail.Item(Cons_Grid_Detail_SizeName, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("SizeName")
                        dgItemDetail.Item(Cons_Grid_Detail_DesignCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("DesignCode")
                        dgItemDetail.Item(Cons_Grid_Detail_DesignNo, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("DesignNo")
                        dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("LotNoCode")
                        dgItemDetail.Item(Cons_Grid_Detail_LotNoName, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("LotNoName")
                        dgItemDetail.Item(Cons_Grid_Detail_Quantity, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("Quantity")
                        dgItemDetail.Item(Cons_Grid_Detail_Pcs, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("Pcs")
                        dgItemDetail.Item(Cons_Grid_Detail_PurchaseRate, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("PurchaseRate")
                        dgItemDetail.Item(Cons_Grid_Detail_Rate, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("PurchaseRate")
                        dgItemDetail.Item(Cons_Grid_Detail_CostRate, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("CostRate")
                        dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("MRPAmount")
                        dgItemDetail.Item(Cons_Grid_Detail_SellRate, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("SellRate")
                        'dgItemDetail.Item(Cons_Grid_Detail_ReferenceNo, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ReferenceNo")
                        dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("TotalAmount") 
                        dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("VATPercentage")
                        dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("VATAmount")
                        dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("SrNo")
                        dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("AddVATPercentage")
                        dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("AddVATAmount")
                        dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("CSTPercentage")
                        dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("CSTAmount")
                        dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("CompanyBarcode")

                        dblTotalGrossAmount += dtbPurchaseDetail.Rows(intPurchaseDetail)("TotalAmount")
                        dblTotalQuantity += dtbPurchaseDetail.Rows(intPurchaseDetail)("Quantity")
                        dblTotalPCs += dtbPurchaseDetail.Rows(intPurchaseDetail)("Pcs")

                        dgItemDetail.Rows(intPurchaseDetail).Selected = False

                    Next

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

                    dgSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblTotalQuantity, "#0.00")
                    dgSummary.Columns(Cons_Grid_Detail_Pcs).HeaderText = Format(dblTotalPCs, "#0.00")
                    dgSummary.Columns(Cons_Grid_Detail_TotalAmount).HeaderText = Format(dblTotalGrossAmount, "#0.00")

                    dgItemDetail.FirstDisplayedScrollingRowIndex = dgItemDetail.RowCount - 1


                End If

            End With

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim IntX As Integer
        Dim intEntryCode As Integer
        Dim intDetailCode As Integer

        If ValidateData() Then

            Try

                With oHeaderEnt

                    If bolAddRecord Then
                        Call GetVoucherTypeDetail()
                    End If

                    .AdditionalCharges = CDbl(Val(txtAdditionalCharges.Text))
                    .AdditionalVATAmount = CDbl(Val(txtAdditionalVATAmount.Text))
                    .AgentCode = CInt(txtAgent.Tag)
                    .DueDate = CDate(dtpDueDate.Value)
                    .ChallanNo = CStr(txtChallanNo.Text)
                    .BillNo = CStr(txtBillNo.Text)
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .Discount = CDbl(txtDiscount.Text)
                    .DiscountPercentage = CDbl(Val(txtDiscountPercentage.Text))
                    .DocumentDate = CDate(dtpDate.Text)
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix
                    .GrossAmount = txtGrossAmount.Text
                    .NetAmount = CDbl(txtNetBillAmount.Text)
                    .Notes = CStr(txtNotes.Text)
                    .RoundOff = CDbl(txtRoundOffAmount.Text)
                    .SupplierCode = CInt(txtSupplier.Tag)
                    .TransportCode = CInt(txtTransport.Tag)
                    .UserCode = ObjInfoCtl.UserCode
                    .VATAmount = CDbl(txtVATAmount.Text)
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode
                    .PurchaseType = cmbPurchaseType.SelectedIndex
                    .VATPercentage = 0
                    .AddVATPercentage = 0
                    .CSTPercentage = CDbl(txtCSTPercentage.Text)
                    .CSTAmount = CDbl(txtCSTAmount.Text)
                    .ExciseAmount = CDbl(txtExciseAmount.Text)
                    .EducationCessAmount = CDbl(txtCessAmount.Text)
                    .HigherEducationCessAmount = CDbl(txtHigherCessAmount.Text)


                End With


                If bolAddRecord Then

                    objDBError = oHeaderData.InsertRecord(oHeaderEnt, _
                                                          intPurchaseLedgerAccount, _
                                                          intCashLedgerAccount, _
                                                          intVATLedgerAccount, _
                                                          intAddVATLedgerAccount, _
                                                          intDiscountLedgerAccount, _
                                                          intCSTLedgerAccount, _
                                                          intExciseLedgerAccount, _
                                                          intCessLedgerAccount, _
                                                          intHigherLedgerAccount, _
                                                          btyEntryType)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Function
                    Else


                        intEntryCode = objDBError.ReturnCode
                        intSelectedCode = objDBError.ReturnCode

                        If dlgOpenFile.FileName <> "" Then

                            oHeaderEnt = oHeaderData.SelectSingleRecord(intSelectedCode)

                            With oHeaderEnt
                                .BillImage = System.IO.File.ReadAllBytes(dlgOpenFile.FileName)
                            End With

                            objDBError = oHeaderData.UpdateBillImage(oHeaderEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Function
                                DialogResult = Windows.Forms.DialogResult.Cancel
                            End If
                        End If

                        For IntX = 0 To dgItemDetail.Rows.Count - 1

                            With oDetailEnt

                                .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, IntX).Value)
                                .HeaderCode = intEntryCode
                                .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                                .MRPAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, IntX).Value)
                                If dgItemDetail.Item(Cons_Grid_Detail_SellRate, IntX).Value = "" Then
                                    .SellRate = 0
                                Else
                                    .SellRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_SellRate, IntX).Value)
                                End If

                                .WholeSalesRate = .SellRate
                                .Quantity = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                                .Pcs = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Pcs, IntX).Value)
                                .Rate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, IntX).Value)
                                .CostRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CostRate, IntX).Value)
                                .ReferenceNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_Barcode, IntX).Value)
                                .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, IntX).Value)
                                .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, IntX).Value)
                                .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, IntX).Value)
                                .TotalAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, IntX).Value)
                                .IsItemInExistingStock = CByte(dgItemDetail.Item(Cons_Grid_Detail_IsExstingStock, IntX).Value)
                                .SecreatCode = ObjInfoCtl.setCostEncryptCharacter(oDetailEnt.CostRate)
                                .VatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, IntX).Value)
                                .VatAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, IntX).Value)
                                .AddVatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, IntX).Value)
                                .AddVatAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, IntX).Value)
                                .CSTPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, IntX).Value)
                                .CSTAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, IntX).Value)
                                .ItemShortName = ""
                                .SrNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, IntX).Value)
                                .CompanyBarcode = CStr(dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, IntX).Value)

                                intTagItemCode = dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, IntX).Value
                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt, intTagItemCode)

                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add New Iterm Record Has Failed" & vbNewLine & _
                                               "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                               "ErrorDesc: " & objDBError.ErrorDesc, "Purchase Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                objDBError = oHeaderData.DeleteRecord(intEntryCode)

                                Me.Close()
                                Me.Dispose()

                            Else

                                intDetailCode = objDBError.ReturnCode

                                If oDetailEnt.IsItemInExistingStock = CONST_NO Then

                                    Dim btyBarcodeStyleCode As Byte = 0

                                    oItemEnt = OItemData.SelectSingleRecord(oDetailEnt.ItemCode)
                                    If oItemEnt IsNot Nothing Then
                                        oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                                        If oItemCategoryEnt IsNot Nothing Then
                                            btyBarcodeStyleCode = oItemCategoryEnt.BarCodeStyle
                                        End If
                                    End If

                                    If btyBarcodeStyleCode = CONST_BARCODESTYLE_SAME Then
                                        objDBError = oDetailData.InsertSingleTagItemRecord(intDetailCode, btyEntryType, oDetailEnt.Quantity, oDetailEnt.Pcs)
                                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                            MessageBox.Show("Add Tag Item Records Has Failed" & vbNewLine & _
                                           "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                           "ErrorDesc: " & objDBError.ErrorDesc, "Tag Items", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                            objDBError = oHeaderData.DeleteRecord(intEntryCode)
                                            Me.Close()
                                            Me.Dispose()
                                        End If
                                    Else
                                        For intLoop As Integer = 1 To Val(oDetailEnt.Quantity)
                                            objDBError = oDetailData.InsertSingleTagItemRecord(intDetailCode, btyEntryType, 1, 1)
                                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                                MessageBox.Show("Add Tag Item Records Has Failed" & vbNewLine & _
                                               "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                               "ErrorDesc: " & objDBError.ErrorDesc, "Tag Items", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                                objDBError = oHeaderData.DeleteRecord(intEntryCode)
                                                Me.Close()
                                                Me.Dispose()
                                            End If
                                        Next

                                    End If

                                End If

                            End If
                        Next

                        'Insert Extra Fileds
                        If dgExtraFields.RowCount > 0 Then

                            objDBError = oUDFEntryData.DeleteRecord(intSelectedCode)

                            For intLoop As Integer = 0 To dgExtraFields.Rows.Count - 1
                                With oUDFEntryEnt
                                    .FieldCode = CInt(dgExtraFields.Item(CONST_UDF_FIELD_CODE, intLoop).Value)
                                    .FieldValue = CStr(dgExtraFields.Item(CONST_UDF_FIELD_VALUE, intLoop).Value)
                                    .HeaderCode = intSelectedCode
                                    .FieldAmount = CStr(dgExtraFields.Item(CONST_UDF_FIELD_AMOUNT, intLoop).Value)
                                End With
                                objDBError = oUDFEntryData.InsertRecord(oUDFEntryEnt)
                            Next

                        End If

                        MsgBox("Saved Successfully", MsgBoxStyle.Information)
                        'If MsgBox("Bill Saved Successfully" & vbCrLf & " Do You Want To Print Barcode ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                        '    grpBarCodePrint.Visible = True
                        '    grpBarCodePrint.BringToFront()
                        '    btnFreeBarCode.Focus()

                        '    Exit Function
                        'End If

                        Call ResetHeaderControl()
                        Call ResetDetailControl()

                        txtSupplier.Focus()

                    End If

                Else 'Edit Record

                    objDBError = oHeaderData.UpdateRecord(oHeaderEnt, intPurchaseLedgerAccount, intCashLedgerAccount, intVATLedgerAccount, intAddVATLedgerAccount, intDiscountLedgerAccount, intCSTLedgerAccount, intExciseLedgerAccount, intCessLedgerAccount, intHigherLedgerAccount, btyEntryType)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                        Exit Function
                    End If

                    If dlgOpenFile.FileName <> "" Then
                        With oHeaderEnt
                            .BillImage = System.IO.File.ReadAllBytes(dlgOpenFile.FileName)
                        End With

                        objDBError = oHeaderData.UpdateBillImage(oHeaderEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Function
                            DialogResult = Windows.Forms.DialogResult.Cancel
                        End If

                    End If

                    'Insert Extra Fileds
                    If dgExtraFields.RowCount > 0 Then

                        objDBError = oUDFEntryData.DeleteRecord(intSelectedCode)

                        For intLoop As Integer = 0 To dgExtraFields.Rows.Count - 1
                            With oUDFEntryEnt
                                .FieldCode = CInt(dgExtraFields.Item(CONST_UDF_FIELD_CODE, intLoop).Value)
                                .FieldValue = CStr(dgExtraFields.Item(CONST_UDF_FIELD_VALUE, intLoop).Value)
                                .HeaderCode = intSelectedCode
                                .FieldAmount = CStr(dgExtraFields.Item(CONST_UDF_FIELD_AMOUNT, intLoop).Value)
                            End With
                            objDBError = oUDFEntryData.InsertRecord(oUDFEntryEnt)
                        Next

                    End If

                    'If MsgBox("Bill Updated Successfully" & vbCrLf & " Do You Want To Print Barcode ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    '    grpBarCodePrint.Visible = True
                    '    grpBarCodePrint.BringToFront()
                    '    btnFreeBarCode.Focus()
                    '    Exit Function
                    'End If


                    Call ResetHeaderControl()
                    Call ResetDetailControl()

                    txtSupplier.Focus()

                End If

            Catch ex As Exception
                Call MsgBox(ex.Message)
            End Try

        End If

    End Function


#End Region

#Region " Validate Data "

    Private Function ValidateData() As Boolean

        Dim RetVal As Boolean = True

        If txtSupplier.Tag = 0 Then
            RetVal = False
            Call MsgBox("Plesae Select Supplier")
            txtSupplier.Focus()
            Return RetVal
        End If

        If CDate(dtpDate.Text) < ObjInfoCtl.datYearStartDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpDate.Focus()
            Return RetVal
        End If

        If CDate(dtpDate.Text) > ObjInfoCtl.datYearEndDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpDate.Focus()
            Return RetVal
        End If

        If Val(txtNetBillAmount.Text) = 0 Then
            RetVal = False
            Call MsgBox("Invalid Net Bill Amount")
            Return RetVal
        End If

        'If Me.dgItemDetail.RowCount = 0 Then
        '    RetVal = False
        '    Call MsgBox("Purchase Detail Entry Not Found")
        '    Return RetVal
        'End If

        intPurchaseLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.PurchaseAccount, ObjInfoCtl.CompanyCode)
        If intPurchaseLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Purchase Account...!")
            Return RetVal
        End If

        intCashLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, ObjInfoCtl.CompanyCode)
        If intCashLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Cash Purchase Account...!")
            Return RetVal
        End If

        intVATLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.PurchaseVATAccount, ObjInfoCtl.CompanyCode)
        If intVATLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For VAT Account...!")
            Return RetVal
        End If

        intAddVATLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.PurchaseAddVATAccount, ObjInfoCtl.CompanyCode)
        If intAddVATLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For ADD VAT Account...!")
            Return RetVal
        End If

        intCSTLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.PurchaseCSTAccount, ObjInfoCtl.CompanyCode)
        If intCSTLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For CST Account...!")
            Return RetVal
        End If


        intDiscountLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.DiscountAccount, ObjInfoCtl.CompanyCode)
        If intDiscountLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Discount Account...!")
            Return RetVal
        End If

        intExciseLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.ExciseAccount, ObjInfoCtl.CompanyCode)
        If intExciseLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Excise Account...!")
            Return RetVal
        End If

        intCessLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CessAccount, ObjInfoCtl.CompanyCode)
        If intCessLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Cess Account...!")
            Return RetVal
        End If

        intHigherLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.HigherCessAccount, ObjInfoCtl.CompanyCode)
        If intHigherLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Higher Cess Account...!")
            Return RetVal
        End If

        Return RetVal

    End Function
#End Region

#Region " Toolbar Button Events "

#Region " Add Click "

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetHeaderControl()
        Call ResetDetailControl()
    End Sub

#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If dgSearch.RowCount > 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode > 0 Then
                bolEditRecord = True
                bolAddRecord = False
                SetToolBarButton(frmMode.Edit)
                Call GetRecordDetail(intSelectedCode)
                TabControlMain.SelectTab(0)
            End If
        End If

    End Sub
#End Region

#Region " Delete Click "
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

        Dim objDBError As New DBError
        If dgSearch.RowCount > 0 Then


            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)


            If intSelectedCode > 0 Then
                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(Cons_Grid_Search_BillNo, dgSearch.CurrentRow.Index).Value

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call LoadDataInGrid()
                        Call ResetSearchControl()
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
        TabControlMain.SelectTab(1)
        SetToolBarButton(frmMode.Search)
        btnAdd.Enabled = True
        bolAddRecord = True
        bolEditRecord = False
    End Sub

#End Region

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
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

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Call SaveData()
        SetToolBarButton(frmMode.Add)
        bolAddRecord = True
        bolEditRecord = False

    End Sub
#End Region

#Region "Print Click"
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Call PrintPurchaseBill()
    End Sub
#End Region

#End Region

#Region " Control Events "

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            SetToolBarButton(frmMode.Search)
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region " Search Tab "

    Private Sub LoadDataInGrid()

        Try
            dtbPurchaseEntry = New DataTable

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbPurchaseEntry = oHeaderData.SelectCompanyYearWiseRecord(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            Else
                dtbPurchaseEntry = oHeaderData.SelectCompanyYearWiseIllegalRecord(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            End If

            myDataView = New DataView(dtbPurchaseEntry)

            dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbPurchaseEntry.Columns("Code").ToString
            dgSearch.Columns(Cons_Grid_Search_BillDate).DataPropertyName = dtbPurchaseEntry.Columns("DocumentDate").ToString
            dgSearch.Columns(Cons_Grid_Search_DocumentNo).DataPropertyName = dtbPurchaseEntry.Columns("DocumentNo").ToString
            dgSearch.Columns(Cons_Grid_Search_BillNo).DataPropertyName = dtbPurchaseEntry.Columns("BillNo").ToString
            dgSearch.Columns(Cons_Grid_Search_ChallanNo).DataPropertyName = dtbPurchaseEntry.Columns("ChallanNo").ToString
            dgSearch.Columns(Cons_Grid_Search_SupplierName).DataPropertyName = dtbPurchaseEntry.Columns("SupplierName").ToString
            dgSearch.Columns(Cons_Grid_Search_NetAmount).DataPropertyName = dtbPurchaseEntry.Columns("NetAmount").ToString

            dgSearch.DataSource = myDataView

            Dim _contextmenu As New ContextMenuStrip
            _contextmenu.Items.Add("Convert")
            AddHandler _contextmenu.ItemClicked, AddressOf contextmenu_click
            For Each rw As DataGridViewRow In dgSearch.Rows
                For Each c As DataGridViewCell In rw.Cells
                    c.ContextMenuStrip = _contextmenu
                Next
            Next

            dgSearch.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
        Call ResetSearchControl()
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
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

#Region " TextBox Validated Event "

    Private Sub txtQuantity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtQuantity.KeyUp
        If e.KeyCode = Keys.Escape Then
            txtQuantity.Text = 0
            lblInstruction.Text = ""
            txtNotes.Focus()
        End If
    End Sub

    Private Sub txtQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.Validated

        If txtQuantity.Text <> "" Then
            txtQuantity.Text = Format(CDbl(txtQuantity.Text), "#0.00")
            txtPcs.Text = Format(CDbl(txtQuantity.Text), "#0.00")
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * Val(txtRate.Text), "#0.00")

            If btyCalculatorRequired = 0 Then
                txtPcs.Enabled = False
            Else
                txtPcs.Enabled = True
            End If

        Else
            txtQuantity.Text = ""
            txtQuantity.Focus()
            lblInstruction.Text = "Press Esc For Exit..!"
        End If

    End Sub

    Private Sub txtMRPPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRPPercentage.Validated
        txtMRP.Text = Format(CDbl(txtRate.Text) + Math.Round(CDbl(txtRate.Text) * CDbl(txtMRPPercentage.Text) * 0.01, 0), "#0.00")
        txtSellRate.Text = Format(CDbl(txtMRP.Text), "#0.00")
    End Sub

    Private Sub txtRateDifference_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRateDifference.GotFocus
        lblInstruction.Text = "Enter Size Wise Rate Difference"
    End Sub

    Private Sub txtRateDifference_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRateDifference.LostFocus
        lblInstruction.Text = ""
    End Sub

    Private Sub txtRateDifference_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRateDifference.Validated
        If Val(txtRateDifference.Text) > 0 Then
            txtRateDifference.Text = Format(CDbl(txtRateDifference.Text), "#0.00")
        Else
            txtRateDifference.Text = Format(0, "#0.00")
        End If
    End Sub

    Private Sub txtRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRate.Validated
        If Val(txtRate.Text) > 0 Then
            txtRate.Text = Format(CDbl(txtRate.Text), "#0.00")
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * Val(txtRate.Text), "#0.00")

        Else
            txtRate.Text = Format(0, "#0.00")
        End If

    End Sub

    Private Sub txtSellRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSellRate.Validated
        If Val(txtSellRate.Text) > 0 Then
            txtSellRate.Text = Format(CDbl(txtSellRate.Text), "#0.00")
        Else
            txtSellRate.Focus()
        End If
    End Sub

    Private Sub txtMRP_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRP.Validated
        If Val(txtMRP.Text) > 0 Then
            txtMRP.Text = Format(CDbl(txtMRP.Text), "#0.00")
            txtSellRate.Text = Format(CDbl(txtMRP.Text), "#0.00")
            txtMRPPercentage.Text = Format(Math.Round((100 * CDbl(txtMRP.Text) / CDbl(txtRate.Text)) - 100, 2), "#0.00")
        Else
            txtMRP.Text = Format(0, "#0.00")
            txtSellRate.Text = Format(0, "#0.00")
        End If

    End Sub

    Private Sub txtAdditionalCharges_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdditionalCharges.LostFocus
        'If Val(txtAdditionalCharges.Text) > 0 Then

        '    'Else
        '    '    txtAdditionalCharges.Text = Format(0, "#0.00")
        'End If
        txtAdditionalCharges.Text = Format(CDbl(txtAdditionalCharges.Text), "#0.00")
        Call CalculateNetBillAmount()

    End Sub

    Private Sub txtDiscountPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscountPercentage.LostFocus

        Dim objDBError As New Business.DBError

        Try

            'txtDiscount.Text = Math.Round(Val(dgSummary.Columns(Cons_Grid_Detail_TotalAmount).HeaderText) * Val(txtDiscountPercentage.Text) * 0.01)
            txtDiscount.Text = Math.Round(Val(txtGrossAmount.Text) * Val(txtDiscountPercentage.Text) * 0.01)
            txtDiscount.Text = Format(CDbl(txtDiscount.Text), "#0.00")

            Call CalculateNetBillAmount()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtDiscount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscount.LostFocus
        If Val(txtDiscount.Text) > 0 Then
            txtDiscount.Text = Format(CDbl(txtDiscount.Text), "#0.00")
        Else
            txtDiscount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount()
    End Sub

#End Region

#Region " Button Refresh Click Event "

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click

        If bolSupplierHelp Then
            dtbSupplier = OSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
        ElseIf bolColorHelp Then
            dtbColor = OColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            'Call btnColorHelp_Click(sender, e)
        ElseIf bolAgentHelp Then
            dtbAgent = oAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            'Call btnAgentHelp_Click(sender, e)
        ElseIf bolTransportHelp Then
            dtbTransport = OTransportData.SelectAllTransportForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            'Call btnTransportHelp_Click(sender, e)
        ElseIf bolItemHelp Then
            dtbItem = OItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            'Call btnItemHelp_Click(sender, e)
        End If

    End Sub

#End Region

#Region " Tax Percentage Validated "
     

    Private Sub txtCSTPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCSTPercentage.Validated
        txtCSTAmount.Text = Math.Round((CDbl(txtGrossAmount.Text) - CDbl(txtDiscount.Text)) * CDbl(txtCSTPercentage.Text) * 0.01, 2)

    End Sub

    Private Sub txtExciseAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtExciseAmount.Validated
        '   Call CalculateNetBillAmount()
        txtNetBillAmount.Text = Format(CDbl(txtGrossAmount.Text) _
                                        - CDbl(txtDiscount.Text) _
                                        + CDbl(txtAdditionalCharges.Text) _
                                        + CDbl(txtCSTAmount.Text) _
                                        + CDbl(txtVATAmount.Text) _
                                        + CDbl(txtExciseAmount.Text) _
                                        + CDbl(txtCessAmount.Text) _
                                        + CDbl(txtHigherCessAmount.Text) _
                                        + CDbl(txtAdditionalVATAmount.Text), "#0.00")
    End Sub

    'Private Sub txtCessAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCessAmount.Validated
    '    Call CalculateNetBillAmount(True)
    'End Sub

    'Private Sub txtHigherCessAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtHigherCessAmount.Validated
    '    Call CalculateNetBillAmount(True)
    'End Sub

#End Region



#Region " Image Get Set Clear "

    Private Sub btnSelectImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelectImage.Click
        dlgOpenFile.Filter = "Image Files|*.jpg"
        dlgOpenFile.FileName = ""

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picBillImage.BackgroundImage = Image.FromFile(dlgOpenFile.FileName)
            picBillImage.BackgroundImageLayout = ImageLayout.Stretch
        Else
            picBillImage.BackgroundImage = Nothing
        End If
    End Sub

    Private Sub btnClearImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearImage.Click
        picBillImage.BackgroundImage = Nothing
    End Sub

    Private Sub btnCloseLargeImage_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCloseLargeImage.Click
        picViewLargeImage.BackgroundImage = Nothing
        grpViewEnlarge.Visible = False
        grpViewEnlarge.SendToBack()
    End Sub
    Private Sub btnEnlargeBillImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEnlargeBillImage.Click
        picViewLargeImage.BackgroundImage = picBillImage.BackgroundImage
        picViewLargeImage.BackgroundImageLayout = ImageLayout.Stretch
        grpViewEnlarge.Visible = True
        grpViewEnlarge.BringToFront()
    End Sub


#End Region

#Region " Contest Menu "

    Private Sub dgSearch_CellMouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles dgSearch.CellMouseDown
        If e.RowIndex <> -1 And e.ColumnIndex <> -1 Then
            If e.Button = MouseButtons.Right Then
                Dim clickCell As DataGridViewCell = sender.Rows(e.RowIndex).Cells(e.ColumnIndex)
                clickCell.Selected = True
            End If
        End If
    End Sub

    Private Sub contextmenu_click(ByVal sender As System.Object, _
                                  ByVal e As ToolStripItemClickedEventArgs)

        Dim clickCell As DataGridViewCell = dgSearch.SelectedCells(0)
        Dim intSelectedConvertCode As Integer
        Dim strNewDocumentNoPrefix As String
        Dim strNewDocumentNo As String
        Dim strNewDocumentNoSufix As String
        Dim objDBError As New Business.DBError

        Try


            Select Case e.ClickedItem.Text

                Case "Convert"

                    If MsgBox("Do You Want To Convert Current Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                        intSelectedConvertCode = dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value
                        If intSelectedConvertCode <> 0 Then

                            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                                btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                                Call GetVoucherTypeDetail()
                            Else
                                btyEntryType = CONST_ENTRYTYPE_LEGAL
                                Call GetVoucherTypeDetail()
                            End If

                            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                                btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                            Else
                                btyEntryType = CONST_ENTRYTYPE_LEGAL
                            End If

                        End If

                        strNewDocumentNoPrefix = DocumentNoPrefix
                        strNewDocumentNo = strDocumentNo
                        strNewDocumentNoSufix = DocumentNoSufix

                        objDBError = oHeaderData.ConvertPurchaseBill(btyEntryType, intSelectedConvertCode, strNewDocumentNoPrefix, strNewDocumentNo, strNewDocumentNoSufix)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        Else
                            Call MsgBox("Bill Converted Succesfully...!")
                            Call LoadDataInGrid()
                        End If
                    End If

            End Select

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub



#End Region

#Region "Print Purchase Bill"

    Private Sub PrintPurchaseBill()
        Dim ShowViewer As New frmReportViewer
        Dim p As ReportParameter()
        Dim strInvoiceType As String = String.Empty
        Dim strAmountInWord As String = String.Empty
        Dim oGetData As New Business.GetRecordSet
        Try
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)
            dtbReportData = oHeaderData.PrintBill(intSelectedCode, btyEntryType)

            If dtbReportData IsNot Nothing Then

                Select Case CByte(dtbReportData.Rows(0)("InvoiceType"))
                    Case CONST_INVOICETYPE_RETAIL
                        strInvoiceType = "Purchase Invoice"
                    Case CONST_INVOICETYPE_WithCForm
                        strInvoiceType = "Retail Invoice"
                    Case CONST_INVOICETYPE_WithoutCForm
                        strInvoiceType = "Retail Invoice"
                    Case CONST_INVOICETYPE_TAX
                        strInvoiceType = "Tax Invoice"
                    Case CONST_INVOICETYPE_SERVICE
                        strInvoiceType = "Labour Invoice"
                End Select


                p = New ReportParameter(1) {}

                p(0) = New ReportParameter("InvoiceType", strInvoiceType)


                strAmountInWord = oGetData.AmtInWord(Math.Abs(CDbl(dtbReportData(0)("NetAmount"))))

                p(1) = New ReportParameter("AmountInWord", strAmountInWord)

                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then
                    '*******Print Directly Start
                    Dim report As LocalReport = New LocalReport()

                    report.ReportPath = ObjInfoCtl.ReportPath & "PurchaseBill.rdlc"
                    report.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_PurchaseBill_Print", dtbReportData))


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
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "aPurchaseBill.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aPurchaseBill.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "aPurchaseBill.rdlc"
                    End If

                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PurchaseBill.rdlc"

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet1_Proc_PurchaseBill_Print", dtbReportData))
                    ShowViewer.Show()
                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "aPurchaseBill.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aPurchaseBill.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "aPurchaseBill.rdlc"
            End If
            'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PurchaseBill.rdlc"
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_PurchaseBill_Print", dtbReportData))
            ShowViewer.Show()
        End Try
    End Sub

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

#Region " Inch Calculator "
    Private Sub btnInchCalculator_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnInchCalculator.Click
        grpQuantityCalculator.Visible = True
        lblCalculatorFactor.Text = dblCalculatorFactor
        txtCalculatorPcs.Text = 1
        txtCalculatorHeight.Focus()
    End Sub

    Private Sub btnInchCalculatorClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnInchCalculatorClose.Click

        If Val(txtCalculatorHeight.Text) > 0 And Val(txtCalculatorWidth.Text) > 0 Then
            txtQuantity.Text = Math.Round(((CDbl(txtCalculatorHeight.Text) * CDbl(txtCalculatorWidth.Text)) / dblCalculatorFactor) * CDbl(txtCalculatorPcs.Text), oUOMEnt.DecimalPlace)
            txtAmount.Text = Format(Math.Round(CDbl(txtQuantity.Text) * Val((txtRate.Text)), 2), "#0.00")
            txtPcs.Text = txtCalculatorPcs.Text
            grpQuantityCalculator.Visible = False

            txtRate.Focus()
            txtRate.SelectAll()

        Else
            Call MsgBox("Please Enter Proper Data..!", MsgBoxStyle.Information, Me.Text)
            txtCalculatorHeight.Focus()
        End If

    End Sub

#End Region



#Region " Search Textbox Event "

    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchSupplierBillNo.TextChanged
        myDataView.RowFilter = "BillNo LIKE '%" & txtSearchSupplierBillNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchChallanNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchChallanNo.TextChanged
        myDataView.RowFilter = "ChallanNo LIKE '%" & txtSearchChallanNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchSupplier_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchSupplier.TextChanged
        myDataView.RowFilter = "SupplierName LIKE '%" & txtSearchSupplier.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchDocumentNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDocumentNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchDocumentNo.Text & "%'"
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

#Region " Data TextBox Key Up Event "

#Region " Supplier Textbox "

    Private Sub txtSupplier_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSupplier.KeyUp

        If e.KeyCode <> Keys.Tab And txtSupplier.Text <> "" And e.KeyCode <> Keys.Enter Then

            bolSupplierHelp = True
            bolDesignNoHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            bolTransportHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            If dtbSupplier.Rows.Count > 0 Then

                SearchGrid.dtTable = dtbSupplier
                SearchGrid.HelpField = "SupplierName"
                SearchGrid.LoadDataTableData = True
                SearchGrid.SearchGridNew.Columns(0).Visible = False

                SearchGrid.txtSearch.Text = txtSupplier.Text
                SearchGrid.txtSearch.Focus()
                lblHelpName.Text = "Supplier Help"
            End If

        End If
    End Sub

#End Region

#Region " Item TextBox "

    Private Sub txtItem_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItem.GotFocus
        lblInstruction.Text = "Press F1 For Enter Stock In Existing BarCode"
    End Sub

    Private Sub txtItem_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItem.LostFocus
        lblInstruction.Text = ""
    End Sub
    Private Sub txtItem_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call ExistingItemHelp()
        End If
    End Sub
    Private Sub txtItem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItem.TextChanged

        If txtItem.Text <> "" Then

            bolItemHelp = True
            bolExistingItemHelp = False
            bolDesignNoHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolSizeHelp = False
            bolSupplierHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtItem.Text

            SearchGrid.txtSearch.Focus()

            lblHelpName.Text = "Item Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"
        Else
            txtItem.Tag = 0
        End If
    End Sub

#End Region

#Region " Lot No Key Up "

    Private Sub DesignNoHelp()
        Try


            bolDesignNoHelp = True
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbDesignNo
            SearchGrid.HelpField = "DesignNoName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Design No Help"
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ExistingItemHelp()
        Dim dtbStock As New DataTable

        Try

            dtbStock = OTagItemData.SelectAllForSalesRecord(0, ObjInfoCtl.CompanyCode)


            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = True
            bolSizeHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchGrid.dtTable = dtbStock
            SearchGrid.HelpField = "Barcode"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ITEMCODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CALCREQUIRED).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_VATPERCENTAGE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ADD_VAT_PERCENTAGE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_DATE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_DISCOUNTPERCENTAGE).Visible = False


            If ObjInfoCtl.ShowCostRateInRetailSales = CONST_NO Then
                SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_COSTPRICE).Visible = False
            End If
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_VATPERCENTAGE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ADD_VAT_PERCENTAGE).Visible = False


            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Existing Stock Help"
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub txtLotNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLotNo.KeyUp

        If e.KeyCode <> Keys.Tab And txtLotNo.Text <> "" And e.KeyCode <> Keys.Enter Then

            bolItemHelp = False
            bolExistingItemHelp = False
            bolDesignNoHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolSizeHelp = False
            bolSupplierHelp = False
            bolTransportHelp = False
            bolLotNoHelp = True

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbLotNo
            SearchGrid.HelpField = "LotNoName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtLotNo.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Lot Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub

#End Region

#Region " Design No Textbox "

    Private Sub txtDesignNo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDesignNo.GotFocus
        lblInstruction.Text = "Press F4 For Design No Help"
    End Sub

    Private Sub txtDesignNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDesignNo.LostFocus
        lblInstruction.Text = ""
    End Sub

    Private Sub txtDesignNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDesignNo.Validated
        Dim myDataView As DataView
        Dim objDBError As New Business.DBError

        Try

            If txtDesignNo.Text <> "" Then

                myDataView = New DataView(dtbDesignNo)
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

                        dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    Else
                        txtDesignNo.Text = ""
                    End If

                End If

                Call SetPriceByDesignNo()

            Else
                txtDesignNo.Tag = 0
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub SetPriceByDesignNo()

        Dim strSql As String
        Dim oGetData As New Business.GetRecordSet
        Dim dtbDesignNoWiseData As New DataTable

        Try

            strSql = "Select    Top 1 mstTagItem.PurchasePrice, mstTagItem.TagPrice, mstTagItem.ItemCode, ISNULL(mstItem.Name,'') As ItemName " & _
                     "From      mstTagItem " & _
                     "          LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                     "Where     mstTagItem.DesignCode = " & txtDesignNo.Tag & " AND " & _
                     "          mstTagItem.SupplierCode = " & txtSupplier.Tag & " " & _
                     "ORDER BY  mstTagItem.Code DESC"

            dtbDesignNoWiseData = oGetData.OpenRecordSet(strSql)

            If dtbDesignNoWiseData.Rows.Count > 0 Then
                txtRate.Text = Format(CDbl(dtbDesignNoWiseData.Rows(0)("PurchasePrice")), "#0.00")
                txtMRP.Text = Format(CDbl(dtbDesignNoWiseData.Rows(0)("TagPrice")), "#0.00")
                txtMRPPercentage.Text = Format(Math.Round((CDbl(dtbDesignNoWiseData.Rows(0)("TagPrice") * 100) / CDbl(dtbDesignNoWiseData.Rows(0)("PurchasePrice"))), 2) - 100, "#0.00")
                txtSellRate.Text = Format(CDbl(dtbDesignNoWiseData.Rows(0)("TagPrice")), "#0.00")

                If txtItem.Tag = 0 Then
                    txtItem.Tag = dtbDesignNoWiseData.Rows(0)("ItemCode")
                    txtItem.Text = dtbDesignNoWiseData.Rows(0)("ItemName")
                End If

            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#Region " Size Textbox "

    Private Sub txtSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSize.KeyUp

        If txtSize.Text <> "" And e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter Then

            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = True
            bolTransportHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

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
    Private Sub txtSize_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSize.LostFocus
        If txtSize.Text = "" Then
            txtSize.Tag = 0
            intSizeSequenceNo = 0
        End If
    End Sub
#End Region

#Region " Color Textbox "

    Private Sub txtColor_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtColor.TextChanged

        If txtColor.Text <> "" Then

            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = True
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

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
        Else
            txtColor.Tag = 0
        End If
    End Sub

#End Region

#Region " Transport Textbox "

    Private Sub txtTransport_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTransport.KeyUp

        If e.KeyCode <> Keys.Tab And txtTransport.Text <> "" And e.KeyCode <> Keys.Enter Then

            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolTransportHelp = True
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbTransport
            SearchGrid.HelpField = "TransportName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtTransport.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Transport Help"

        End If
    End Sub

#End Region

#Region " Agent Textbox "

    Private Sub txtAgent_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAgent.KeyUp

        If e.KeyCode <> Keys.Tab And txtAgent.Text <> "" And e.KeyCode <> Keys.Enter Then

            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = True
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbAgent
            SearchGrid.HelpField = "AgentName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtAgent.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Agent Help"

        End If
    End Sub

#End Region

#End Region

#Region " Detail Add Button "

    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click

        Dim objDBError As New Business.DBError
        Dim intDetailCode As Integer
        Dim intSrNo As Integer = 0

        Try

            If txtItem.Tag = 0 Then
                MsgBox("Please Select Item...", MsgBoxStyle.OkOnly, "Item Required.")
                txtItem.Focus()
                Exit Sub
            End If

            If Val(txtQuantity.Text) = 0 Then
                MsgBox("Please Enter Quantity...", MsgBoxStyle.OkOnly, "Quantity Required.")
                txtQuantity.Focus()
                Exit Sub
            End If

            dgItemDetail.Rows.Add(1)
            For intx As Integer = 0 To dgItemDetail.RowCount - 1
                If dgItemDetail.Item(Cons_Grid_Detail_RowStatus, intx).Value <> GridRowStatus.Delete Then
                    intSrNo += 1
                End If
            Next


            intRowPosition = dgItemDetail.Rows.Count - 1

            dgItemDetail.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = GridRowStatus.Add
            dgItemDetail.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0
            dgItemDetail.Item(Cons_Grid_Detail_SRNo, intRowPosition).Value = intSrNo

            If bolAddRecord Then
                dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
            Else
                dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
            End If

            dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = txtItem.Tag
            dgItemDetail.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = txtItem.Text

            dgItemDetail.Item(Cons_Grid_Detail_DesignCode, intRowPosition).Value = txtDesignNo.Tag
            dgItemDetail.Item(Cons_Grid_Detail_DesignNo, intRowPosition).Value = txtDesignNo.Text

            dgItemDetail.Item(Cons_Grid_Detail_SizeCode, intRowPosition).Value = txtSize.Tag
            dgItemDetail.Item(Cons_Grid_Detail_SizeName, intRowPosition).Value = txtSize.Text

            dgItemDetail.Item(Cons_Grid_Detail_ColorCode, intRowPosition).Value = txtColor.Tag
            dgItemDetail.Item(Cons_Grid_Detail_ColorName, intRowPosition).Value = txtColor.Text

            dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, intRowPosition).Value = txtLotNo.Tag
            dgItemDetail.Item(Cons_Grid_Detail_LotNoName, intRowPosition).Value = txtLotNo.Text

            dgItemDetail.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = txtQuantity.Text
            dgItemDetail.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = btnInchCalculator.Text
            dgItemDetail.Item(Cons_Grid_Detail_Pcs, intRowPosition).Value = txtPcs.Text

            dgItemDetail.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = txtRate.Text
            dgItemDetail.Item(Cons_Grid_Detail_PurchaseRate, intRowPosition).Value = txtRate.Text

            dgItemDetail.Item(Cons_Grid_Detail_MRPPercentage, intRowPosition).Value = txtMRPPercentage.Text
            dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intRowPosition).Value = txtMRP.Text
            dgItemDetail.Item(Cons_Grid_Detail_SellRate, intRowPosition).Value = txtSellRate.Text
            dgItemDetail.Item(Cons_Grid_Detail_Barcode, intRowPosition).Value = ""
            dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intRowPosition).Value = txtAmount.Text

            dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, intRowPosition).Value = dblItemVATPercentage
            If txtDisc.Text = "" Then txtDisc.Text = 0
            dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, intRowPosition).Value = CDbl(txtDisc.Text)
            dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intRowPosition).Value = dblItemVATPercentage * (CDbl(txtAmount.Text) - CDbl(txtDisc.Text)) * 0.01
            dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, intRowPosition).Value = dblItemADDVatPercentage
            dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, intRowPosition).Value = dblItemADDVatPercentage * (CDbl(txtAmount.Text) - CDbl(txtDisc.Text)) * 0.01
            dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, intRowPosition).Value = dblItemCSTPercentage
            dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intRowPosition).Value = dblItemCSTPercentage * (CDbl(txtAmount.Text) - CDbl(txtDisc.Text)) * 0.01
            dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, intRowPosition).Value = ""
            dgItemDetail.Item(Cons_Grid_Detail_CostRate, intRowPosition).Value = (CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intRowPosition).Value)) + ((CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intRowPosition).Value) + CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, intRowPosition).Value) + CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intRowPosition).Value)) / CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value))
            dgItemDetail.Item(Cons_Grid_Detail_IsExstingStock, intRowPosition).Value = btyIsExistingStock
            dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = intTagItemCode

            If bolEditRecord Then

                With oDetailEnt

                    .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, intRowPosition).Value)
                    .HeaderCode = intSelectedCode
                    .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value)
                    .MRPAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intRowPosition).Value)
                    .SellRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_SellRate, intRowPosition).Value)
                    .WholeSalesRate = .SellRate
                    .Quantity = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value)
                    .Pcs = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Pcs, intRowPosition).Value)
                    .Rate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intRowPosition).Value)
                    .CostRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CostRate, intRowPosition).Value)
                    .ReferenceNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_Barcode, intRowPosition).Value)
                    .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, intRowPosition).Value)
                    .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, intRowPosition).Value)
                    .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, intRowPosition).Value)
                    .TotalAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intRowPosition).Value)
                    .IsItemInExistingStock = 0
                    .SecreatCode = ObjInfoCtl.setCostEncryptCharacter(oDetailEnt.CostRate)
                    .VatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, intRowPosition).Value)
                    .VatAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intRowPosition).Value)
                    .AddVatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, intRowPosition).Value)
                    .AddVatAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, intRowPosition).Value)
                    .CSTPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, intRowPosition).Value)
                    .CSTAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intRowPosition).Value)
                    .ItemShortName = ""
                    .CompanyBarcode = CStr(dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, intRowPosition).Value)
                    .SrNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, intRowPosition).Value)
                    intTagItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value)
                End With

                objDBError = oDetailData.InsertRecord(oDetailEnt, intTagItemCode)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new detail record has failed" & vbNewLine & _
                                   "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                   "ErrorDesc: " & objDBError.ErrorDesc, "Purchase Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    Exit Sub
                Else
                    intDetailCode = objDBError.ReturnCode

                    dgItemDetail.Item(Cons_Grid_Detail_Code, intRowPosition).Value = intDetailCode
                End If



                'objDBError = oDetailData.InsertSingleTagItemRecord(intDetailCode, btyEntryType, oDetailEnt.Quantity, oDetailEnt.Pcs)
                Dim btyBarcodeStyleCode As Byte = 0

                oItemEnt = OItemData.SelectSingleRecord(oDetailEnt.ItemCode)
                If oItemEnt IsNot Nothing Then
                    oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                    If oItemCategoryEnt IsNot Nothing Then
                        btyBarcodeStyleCode = oItemCategoryEnt.BarCodeStyle
                    End If
                End If

                If btyBarcodeStyleCode = CONST_BARCODESTYLE_SAME Then
                    objDBError = oDetailData.InsertSingleTagItemRecord(intDetailCode, btyEntryType, oDetailEnt.Quantity, oDetailEnt.Pcs)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add Tag Item Records Has Failed" & vbNewLine & _
                       "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                       "ErrorDesc: " & objDBError.ErrorDesc, "Tag Items", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                        'objDBError = oHeaderData.DeleteRecord(intEntryCode)
                        Me.Close()
                        Me.Dispose()
                    End If
                Else
                    For intLoop As Integer = 1 To Val(oDetailEnt.Quantity)
                        objDBError = oDetailData.InsertSingleTagItemRecord(intDetailCode, btyEntryType, 1, 1)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("Add Tag Item Records Has Failed" & vbNewLine & _
                           "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                           "ErrorDesc: " & objDBError.ErrorDesc, "Tag Items", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                            'objDBError = oHeaderData.DeleteRecord(intEntryCode)
                            Me.Close()
                            Me.Dispose()
                        End If
                    Next

                End If

            End If

            Call CalculateNetBillAmount()
            If ObjInfoCtl.AutoIncrementSizeInPurchase = CONST_YES Then
                If intSizeSequenceNo <> 0 Then
                    oSizeEnt = oSizeData.SelectNextSize(intSizeSequenceNo)
                    If oSizeEnt IsNot Nothing Then
                        txtSize.Text = oSizeEnt.Name
                        txtSize.Tag = oSizeEnt.Code
                        intSizeSequenceNo = oSizeEnt.SequenceNo
                    End If
                End If
            End If

            Call ResetDetailControl()

            If Val(txtRateDifference.Text) > 0 Then

                txtMRP.Text = Format(CDbl(txtMRP.Text) + CDbl(txtRateDifference.Text), "#0.00")
                txtSellRate.Text = Format(CDbl(txtMRP.Text), "#0.00")
                txtMRPPercentage.Text = Format(Math.Round((100 * CDbl(txtMRP.Text) / CDbl(txtRate.Text)) - 100, 2), "#0.00")

                txtQuantity.Focus()

            Else
                'Abhishek
                'txtDesignNo.Focus()
                txtItem.Focus()

            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Grid Edit Case "



    'Abhishek Jain
    Private Sub dgItemDetail_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemDetail.CellDoubleClick

        If e.ColumnIndex = Cons_Grid_Detail_ItemName Then

            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = True
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False


            SearchGrid.dtTable = dtbItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Item Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()

        ElseIf e.ColumnIndex = Cons_Grid_Detail_DesignNo Then
            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = True
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            SearchGrid.dtTable = dtbDesignNo
            SearchGrid.HelpField = "DesignNoName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False


            lblHelpName.Text = "Design No Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()

        ElseIf e.ColumnIndex = Cons_Grid_Detail_SizeName Then
            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = True
            bolColorHelpByGrid = False

            SearchGrid.dtTable = dtbSize
            SearchGrid.HelpField = "SizeName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False


            lblHelpName.Text = "Size Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()
        ElseIf e.ColumnIndex = Cons_Grid_Detail_ColorName Then
            bolDesignNoHelp = False
            bolSupplierHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolExistingItemHelp = False
            bolSizeHelp = False
            bolTransportHelp = False
            bolLotNoHelp = False

            bolItemHelpByGrid = False
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = True

            SearchGrid.dtTable = dtbColor
            SearchGrid.HelpField = "ColorName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False


            lblHelpName.Text = "Color Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()

        End If

    End Sub


    Private Sub dgItemDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemDetail.CellEndEdit

        Dim dblChangeMRPPercentage As Double
        Dim dblChangeMRP As Double
        Dim dblChangeSellPrice As Double
        Dim dblChangePurchasePrice As Double
        Dim dblChangeQuantity As Double


        Dim objDBError As New Business.DBError
        Dim intChangeRowNumber As Integer

        Try

            oDetailEnt = New Entities.PurchaseDetail
            oDetailData = New Business.PurchaseDetail

            intChangeRowNumber = dgItemDetail.CurrentRow.Index

            If e.ColumnIndex = Cons_Grid_Detail_Quantity Then
                dblChangeQuantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value
                dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value = Format(dblChangeQuantity, "#0.00")
                dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value = Format(CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) * dblChangeQuantity, "#0.00")

            ElseIf e.ColumnIndex = Cons_Grid_Detail_Rate Then
                dblChangePurchasePrice = dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value
                dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value = Format(dblChangePurchasePrice, "#0.00")
                dgItemDetail.Item(Cons_Grid_Detail_PurchaseRate, intChangeRowNumber).Value = Format(dblChangePurchasePrice, "#0.00")


                dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value = Format(CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value) * dblChangePurchasePrice, "#0.00")
                dgItemDetail.Item(Cons_Grid_Detail_MRPPercentage, intChangeRowNumber).Value = Format(Math.Round(((100 * CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intChangeRowNumber).Value)) / dblChangePurchasePrice) - 100, 2), "#0.00")

            ElseIf e.ColumnIndex = Cons_Grid_Detail_MRPAmount Then
                dblChangeMRP = dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intChangeRowNumber).Value
                dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intChangeRowNumber).Value = Format(dblChangeMRP, "#0.00")
                dgItemDetail.Item(Cons_Grid_Detail_MRPPercentage, intChangeRowNumber).Value = Format(Math.Round((100 * dblChangeMRP) / CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) - 100, 2), "#0.00")

                If MsgBox("Do You Want To Change Sell Rate ? ", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    dgItemDetail.Item(Cons_Grid_Detail_SellRate, intChangeRowNumber).Value = Format(dblChangeMRP, "#0.00")
                End If

            ElseIf e.ColumnIndex = Cons_Grid_Detail_MRPPercentage Then

                dblChangeMRPPercentage = dgItemDetail.Item(Cons_Grid_Detail_MRPPercentage, intChangeRowNumber).Value

                dgItemDetail.Item(Cons_Grid_Detail_MRPPercentage, intChangeRowNumber).Value = Format(dblChangeMRPPercentage, "#0.00")
                dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intChangeRowNumber).Value = Format(Math.Round(CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) + (CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) * dblChangeMRPPercentage * 0.01), 2), "#0.00")

                If MsgBox("Do You Want To Change Sell Rate ? ", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    dgItemDetail.Item(Cons_Grid_Detail_SellRate, intChangeRowNumber).Value = Format(CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intChangeRowNumber).Value), "#0.00")
                End If

            ElseIf e.ColumnIndex = Cons_Grid_Detail_SellRate Then
                dblChangeSellPrice = dgItemDetail.Item(Cons_Grid_Detail_SellRate, intChangeRowNumber).Value
                dgItemDetail.Item(Cons_Grid_Detail_SellRate, intChangeRowNumber).Value = Format(dblChangeSellPrice, "#0.00")
            End If




            dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intChangeRowNumber).Value = Format(Math.Round(CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, intChangeRowNumber).Value) * (CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value) - CDbl(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, intChangeRowNumber).Value)) * 0.01, 2), "#0.00")
            dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, intChangeRowNumber).Value = Format(Math.Round(CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, intChangeRowNumber).Value) * (CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value) - CDbl(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, intChangeRowNumber).Value)) * 0.01, 2), "#0.00")
            dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intChangeRowNumber).Value = Format(Math.Round(CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, intChangeRowNumber).Value) * CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value) * 0.01, 2), "#0.00")
            dgItemDetail.Item(Cons_Grid_Detail_CostRate, intChangeRowNumber).Value = (CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)) + ((CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intChangeRowNumber).Value) + CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, intChangeRowNumber).Value) + CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intChangeRowNumber).Value)) / CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value))

            dgItemDetail.RefreshEdit()

            If bolEditRecord Then

                oDetailEnt = oDetailData.SelectSingleRecord(dgItemDetail.Item(Cons_Grid_Detail_Code, intChangeRowNumber).Value)

                With oDetailEnt
                    .MRPAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_MRPAmount, intChangeRowNumber).Value)
                    .SellRate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_SellRate, intChangeRowNumber).Value)
                    .WholeSalesRate = .SellRate
                    .Rate = dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value
                    .CostRate = dgItemDetail.Item(Cons_Grid_Detail_CostRate, intChangeRowNumber).Value
                    .Quantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value
                    .Pcs = dgItemDetail.Item(Cons_Grid_Detail_Pcs, intChangeRowNumber).Value
                    .TotalAmount = dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value
                    .VatAmount = dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intChangeRowNumber).Value
                    .AddVatAmount = dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Amount, intChangeRowNumber).Value
                    .CSTAmount = dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intChangeRowNumber).Value
                    .Code = CInt(dgItemDetail.Item(Cons_Grid_Detail_Code, intChangeRowNumber).Value)
                    .VatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, intChangeRowNumber).Value)
                    .AddVatPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_ADD_VAT_Percentage, intChangeRowNumber).Value)
                    .CSTPercentage = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, intChangeRowNumber).Value)
                    .CompanyBarcode = CStr(dgItemDetail.Item(Cons_Grid_Detail_CompanyBarcode, intChangeRowNumber).Value)
                    .SrNo = CStr(dgItemDetail.Item(Cons_Grid_Detail_DiscAmount, intChangeRowNumber).Value)
                    .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intChangeRowNumber).Value)
                    .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, intChangeRowNumber).Value)
                    .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, intChangeRowNumber).Value)
                    .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, intChangeRowNumber).Value)
                    .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, intChangeRowNumber).Value)
                End With

                objDBError = oDetailData.UpdateRecord(oDetailEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            End If

            Call CalculateNetBillAmount()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Grid Key Down "

    Private Sub dgItemDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgItemDetail.KeyDown
        If e.KeyCode = Keys.Escape Then
            dgItemDetail.CancelEdit()
            txtNotes.Focus()
        End If

        If e.KeyCode = Keys.Delete Then
            Call btnDetailDelete_Click(sender, e)
        End If
    End Sub

#End Region

#Region " Due Days Validated "

    Private Sub txtDueDays_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDueDays.Validated
        If Val(txtDueDays.Text) > 0 Then
            dtpDueDate.Value = CDate(dtpDate.Text).AddDays(Val(txtDueDays.Text))
        Else
            dtpDueDate.Value = dtpDate.Text
        End If
    End Sub
    Private Sub dtpDueDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpDueDate.Validated
        txtDueDays.Text = DateDiff(DateInterval.Day, CDate(dtpDate.Text), dtpDueDate.Value)
    End Sub

#End Region

#Region " Purchase Type Validated "

    Private Sub cmbPurchaseType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbPurchaseType.SelectedIndexChanged
        If cmbPurchaseType.SelectedIndex = CONST_SALESTYPE_CASH Then
            txtDueDays.Text = 0
            dtpDueDate.Value = dtpDate.Text
        End If
    End Sub

#End Region

#Region " Detail Button Delete "

    Private Sub btnDetailDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailDelete.Click

        Dim objDbError As New Business.DBError

        Try

            If MsgBox("Do You Want To Delete Current Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                If bolEditRecord Then
                    If CInt(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value) <> 0 Then
                        objDbError = oDetailData.DeleteRecord(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)
                        If objDbError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDbError.ErrorDesc)
                            Exit Sub
                        End If
                    End If
                End If

                dgItemDetail.Rows.Remove(dgItemDetail.CurrentRow)
                Dim intSrNo As Integer = 0
                For intx As Integer = 0 To dgItemDetail.RowCount - 1
                    intSrNo += 1
                    dgItemDetail.Item(Cons_Grid_Detail_SRNo, intx).Value = intSrNo
                Next

                Call CalculateNetBillAmount()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Key Down Event "


    Private Sub dtpDueDate_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtpDueDate.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbPurchaseType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbPurchaseType.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

#End Region

    Private Sub txtGrossAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGrossAmount.LostFocus
        Call CalculateNetBillAmount()
        txtGrossAmount.Text = Format(CDbl(txtGrossAmount.Text), "#0.00")
    End Sub

    Private Sub txtBillNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBillNo.Validated

        Dim objCheckNameDBError As New Business.DBError

        Try

            If txtBillNo.Text.ToString <> "" Then

                objCheckNameDBError = oHeaderData.CheckSupplierBillNoExist(txtSupplier.Tag, _
                                                                        txtBillNo.Text, _
                                                                       ObjInfoCtl.YearCode, _
                                                                        intSelectedCode)

                If objCheckNameDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objCheckNameDBError.ErrorDesc)
                    txtBillNo.Focus()
                End If

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btnExtraFieldSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExtraFieldSave.Click
        Dim dblAddAmount As Double

        For intLoop As Integer = 0 To dgExtraFields.RowCount - 1
            dblAddAmount += dgExtraFields.Item(CONST_UDF_FIELD_AMOUNT, intLoop).Value
        Next
        txtAdditionalCharges.Text = Format(dblAddAmount, "#0.00")
        If dblAddAmount > 0 Then
            Call CalculateNetBillAmount()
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

                dtbExtraField = oUDFTemplateDetail.SelectAllRecord(ObjInfoCtl.CompanyCode, UDFEntryTemplate.Purchase)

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

    Private Sub dtpDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDate.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtBillNo.Focus()
        End If
    End Sub

    Private Sub txtDisc_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDisc.Validated
        If Val(txtDisc.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtAmount.Text) - Val(txtDisc.Text), "#0.00")
        End If 
    End Sub

    Private Sub txtExcisePercentage_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtExcisePercentage.Validated
        txtExciseAmount.Text = Math.Round((CDbl(txtGrossAmount.Text) - CDbl(txtDiscount.Text)) * CDbl(txtExcisePercentage.Text) * 0.01, 2)

    End Sub
End Class