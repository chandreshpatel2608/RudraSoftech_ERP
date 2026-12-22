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

Public Class frmEstimate

    Inherits frmParent


#Region " Constants For Search Grid "

    Private Const Cons_Grid_Search_Code As Byte = 0
    Private Const Cons_Grid_Search_BillDate As Byte = 1
    Private Const Cons_Grid_Search_BillNo As Byte = 2
    Private Const Cons_Grid_Search_CustomerName As Byte = 3
    Private Const Cons_Grid_Search_CompanyName As Byte = 4
    Private Const Cons_Grid_Search_NetAmount As Byte = 5


#End Region

#Region " Constatn For Customer Search Grid "
    Private Const CONST_SEARCH_CUSTOMERGRID_CODE As Byte = 0
    Private Const CONST_SEARCH_CUSTOMERGRID_NAME As Byte = 1
#End Region

#Region " Constant For Tag Item Search Grid "

    Private Const CONST_SEARCH_TAGITEMGRID_CODE As Byte = 0
    Private Const CONST_SEARCH_TAGITEMGRID_ITEMNAME As Byte = 1
    Private Const CONST_SEARCH_TAGITEMGRID_BARCODE As Byte = 2
    Private Const CONST_SEARCH_TAGITEMGRID_SIZENAME As Byte = 3
    Private Const CONST_SEARCH_TAGITEMGRID_COLORNAME As Byte = 4
    Private Const CONST_SEARCH_TAGITEMGRID_QUANTITY As Byte = 5
    Private Const CONST_SEARCH_TAGITEMGRID_UOM As Byte = 6
    Private Const CONST_SEARCH_TAGITEMGRID_TAGPRICE As Byte = 7
    Private Const CONST_SEARCH_TAGITEMGRID_COSTPRICE As Byte = 8
    Private Const CONST_SEARCH_TAGITEMGRID_CALCREQUIRED As Byte = 9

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
    Private Const Cons_Grid_Detail_Quantity As Byte = 8
    Private Const Cons_Grid_Detail_UOM As Byte = 9
    Private Const Cons_Grid_Detail_PCs As Byte = 10
    Private Const Cons_Grid_Detail_Rate As Byte = 11
    Private Const Cons_Grid_Detail_LessPercentage As Byte = 12
    Private Const Cons_Grid_Detail_LessAmount As Byte = 13
    Private Const Cons_Grid_Detail_NetRate As Byte = 14
    Private Const Cons_Grid_Detail_VATPercentage As Byte = 15
    Private Const Cons_Grid_Detail_VATAmount As Byte = 16
    Private Const Cons_Grid_Detail_AddVATPercentage As Byte = 17
    Private Const Cons_Grid_Detail_AddVATAmount As Byte = 18
    Private Const Cons_Grid_Detail_Amount As Byte = 19
    Private Const Cons_Grid_Detail_ProfitAmount As Byte = 20
    Private Const Cons_Grid_Detail_AddCharges As Byte = 21
    Private Const Cons_Grid_Detail_ItemNotesCode As Byte = 22
    Private Const Cons_Grid_Detail_QuantityDescription As Byte = 23
    Private Const Cons_Grid_Detail_OrigionalQuantity As Byte = 24
    Private Const Cons_Grid_Detail_StockType As Byte = 25
    Private Const Cons_Grid_Detail_ItemImage As Byte = 26
    Private Const Cons_Grid_Detail_RecordDelete As Byte = 27
    Private Const Cons_Grid_Detail_IsReturnItem As Byte = 28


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

    Dim dtbReportData As New DataTable

    Dim intSelectedCode As Integer
    Dim dblFinalDiscountPercentage As Double
    Dim oGetRecordSet As New Business.GetRecordSet

    Dim oHeaderData As New Business.EstimateHeader
    Dim oHeaderEnt As New Entities.EstimateHeader

    Dim oDetailData As New Business.EstimateDetail
    Dim oDetailEnt As New Entities.EstimateDetail

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem

    Dim oItemEnt As New Entities.Item
    Dim oItemData As New Business.Item
    Dim dtbWithoutStockItem As DataTable

    Dim oItemCategoryTaxDetailEnt As New Entities.ItemCategoryTaxDetail
    Dim oItemCategoryTaxDetailData As New Business.ItemCategoryTaxDetail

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


    Dim OTaxDetail As New Business.TaxDetail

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
    Dim dtbTaxRate As New DataTable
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

    Dim bolAgentHelp As Boolean = False

    Dim bolFormLoad As Boolean = True
    Dim bolEditFromCalculator As Boolean = False

    ''Tax Percentage
    'Dim dblVATPercentage As Double
    'Dim dblAdditionalVATPercentage As Double
    Dim dblItemOrigionalQuantity As Double

    Dim dblActualRate As Double

    Dim dblItemCostPrice As Double
    Dim dblProfitAmount As Double
    Dim dblTotalProfitAmount As Double
    Dim strQuantityDescription As String

    Dim myDataView As DataView
    Dim myParamterDataView As DataView


    Dim intSalesHistoryItemCode As Integer
    Dim intCustomerGroupCode As Integer

    Dim btyEntryType As Byte
    Dim btyStockType As Byte

    Dim bolHelpCloseByEscape As Boolean = False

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



    'Printing 
    Dim m_streams As IList(Of IO.Stream)
    Dim ps As Printing.PrinterSettings ' populated with a return from a PrintDialog
    Dim m_currentPageIndex As Integer


#End Region

#Region " Form_Load "

    'Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

    '    If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then

    '        Me.BackColor = Drawing.Color.LightGray

    '        Me.tabEntry.BackColor = Drawing.Color.LightGray
    '        Me.tabSearch.BackColor = Drawing.Color.LightGray
    '        Me.pnlEntry.BackColor = Drawing.Color.LightGray
    '        Me.pnlSearch.BackColor = Drawing.Color.LightGray
    '        Me.grpBillSummary.BackColor = Drawing.Color.LightGray

    '        If TabControlMain.SelectedTab.TabIndex = 1 Then
    '            Call LoadDataInGrid()
    '            Call ResetSearchControl()
    '        End If

    '        lblCustomerBalance.ForeColor = Drawing.Color.Red

    '    Else

    '        Me.BackColor = Drawing.Color.RosyBrown
    '        Me.tabEntry.BackColor = Drawing.Color.RosyBrown
    '        Me.tabSearch.BackColor = Drawing.Color.RosyBrown
    '        Me.pnlEntry.BackColor = Drawing.Color.RosyBrown
    '        Me.pnlSearch.BackColor = Drawing.Color.RosyBrown
    '        Me.grpBillSummary.BackColor = Drawing.Color.RosyBrown

    '        If TabControlMain.SelectedTab.TabIndex = 1 Then
    '            Call LoadDataInGrid()
    '            Call ResetSearchControl()
    '        End If

    '        lblCustomerBalance.ForeColor = Drawing.Color.Yellow

    '    End If

    'End Sub

#Region " Form Load Event "


    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            dtbSalesMan = OSalesManData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbAgent = OAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbTransport = OTransportData.SelectAllTransportForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            dtbWithoutStockItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            Call ResetHeaderControl()
            Call ResetDetailControl()


            bolFormLoad = False
            SetToolBarButton(frmMode.Add)

            'Call BindSalesManTextBox()

            txtItem.Focus()



        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Bind Autosource "
    'Private Sub BindSalesManTextBox()
    '    '***AutoComplete TextBox

    '    txtSalesMan.AutoCompleteMode = AutoCompleteMode.SuggestAppend
    '    txtSalesMan.AutoCompleteSource = AutoCompleteSource.CustomSource
    '    Dim Suggestions As AutoCompleteStringCollection = New AutoCompleteStringCollection
    '    Dim i As Integer = 0
    '    For i = 0 To dtbSalesMan.Rows.Count - 1
    '        Suggestions.Add(dtbSalesMan.Rows(i)("SalesManName").ToString)
    '    Next
    '    txtSalesMan.AutoCompleteCustomSource = Suggestions
    'End Sub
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

                    Call btnCustomerHelp_Click(sender, e)

                End If

            ElseIf bolAgentHelp Then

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

                    dtbTagItem = oTagItemData.SelectAllForSalesRecord(txtCustomer.Tag, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbTagItem
                    SearchGrid.HelpField = "ItemName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False
                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_UOM).Visible = False

                    If ObjInfoCtl.UserType = CONST_USERTYPE_EMPLOYEE Then
                        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_COSTPRICE).Visible = False
                    End If

                    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CALCREQUIRED).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Item Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"
                End If

            End If

            'ElseIf e.KeyCode = Keys.F6 Then

            'Call GetCustomerWiseItemSalesHistory()

        ElseIf e.KeyCode = Keys.F2 Then

            Call btnSave_Click(sender, e)

            'ElseIf e.KeyCode = Keys.F12 Then

            '    btyEntryType = CONST_ENTRYTYPE_ILLEGAL
            '    Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
            '    Call GetIlegalVoucherTypeDetail()


            'ElseIf e.KeyCode = Keys.F9 Then

            '    btyEntryType = CONST_ENTRYTYPE_LEGAL
            '    Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            '    Call GetDefaultVoucherTypeDetail()

            'ElseIf e.KeyCode = Keys.Escape Then

            '    If pnlHelpGrid.Visible = True Then
            '        pnlHelpGrid.Visible = False
            '        pnlHelpGrid.SendToBack()

            '        If bolCustomerHelp Then
            '            btnCustomerHelp.Focus()
            '        ElseIf bolSalesHistory Then
            '            txtItem.Focus()
            '        ElseIf bolAgentHelp Then
            '            btnAgentHelp.Focus()

            '        ElseIf bolTagItemHelp Then
            '            btnItemHelp.Focus()
            '        End If

            '    End If

        End If
        If e.Modifiers = Keys.Alt And e.KeyCode = Keys.X Then
            Me.Close()
            Me.Dispose()
        End If

    End Sub

#End Region

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()

        With Me

            .lblCustomerBalance.Text = ""
            .cmbCompany.Enabled = True



            Call GetDefaultVoucherTypeDetail()

            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""
            .txtCustomerAddress1.Text = ""
            .txtCustomerAddress2.Text = ""
            .txtCustomerCity.Text = ""

            .dtpBillDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .txtFinalDiscount.Text = Format(0, "#0.00")
            .txtFinalDiscountPercentage.Text = Format(0, "#0.00")
            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtGrossAmount.BackColor = Drawing.Color.Black



            .txtNetBillAmount.Text = Format(0, "#0.00")
            .SV.Text = ""
            .CV.Text = ""
            .txtF.Text = ""
            .txtNotes.Text = ""
            .txtRoundOffAmount.Text = Format(0, "#0.00")

            .dgSales.Rows.Clear()
            .dgSales.RowCount = 0

            intSelectedCode = 0

            dblFinalDiscountPercentage = 0

            dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_LessAmount).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_Amount).HeaderText = ""
            dgItemSummary.Columns(Cons_Grid_Detail_Rate).HeaderText = ""

        End With
    End Sub

#End Region

#Region " Reset Detail Control "

    Private Sub ResetDetailControl()
        With Me
            .txtItem.Tag = 0
            .txtItem.Text = ""

            .txtQuantity.Text = Format(0, "#0.00")
            .txtRate.Text = Format(0, "#0.00")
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

        btnPrintSeparator.Visible = True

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


            btnPrintSeparator.Visible = False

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

            OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_WHOLESALES_RETAIL)

            intVoucherType = CONST_VOUCHERTYPE_WHOLESALES_RETAIL

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix
                    DocumentNoDigit = .Digit
                End With

                strDocumentNo = Format(Now(), "ddMMHHmmss")

                txtNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim

            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", "Whole Sales VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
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


            OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_QUOTATION)
            intVoucherType = CONST_VOUCHERTYPE_QUOTATION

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

                strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNo(cmbCompany.SelectedValue, _
                                                                        ObjInfoCtl.YearCode)), strDocumentNoFormat)


                txtNo.Text = strDocumentNo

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

    Private Sub btnCustomerHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomerHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCustomerHelp = True
        bolTagItemHelp = False

        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = False
        bolAgentHelp = False


        SearchGrid.dtTable = ObjInfoCtl.dtbCustomerHelp
        SearchGrid.HelpField = "CustomerName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.txtSearch.Text = ""

        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_CUSTOMERGRID_CODE).Visible = False

        SearchGrid.txtSearch.Focus()
        lblHelpName.Text = "Customer Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"

    End Sub

    Private Sub btnItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemHelp.Click

        dtbTagItem = oTagItemData.SelectAllItemRecord(ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCustomerHelp = False
        bolTagItemHelp = True

        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = False
        bolAgentHelp = False


        SearchGrid.txtSearch.Text = ""
        SearchGrid.dtTable = dtbTagItem
        SearchGrid.HelpField = "ItemName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False



        SearchGrid.txtSearch.Focus()

        lblHelpName.Text = "Item Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"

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


        SearchGrid.txtSearch.Text = ""
        SearchGrid.dtTable = dtbWithoutStockItem
        SearchGrid.HelpField = "ItemName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False

        SearchGrid.txtSearch.Focus()

        lblHelpName.Text = "Item Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"

    End Sub

    Private Sub btnSalesmanHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        bolCustomerHelp = False
        bolTagItemHelp = False

        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = False
        bolAgentHelp = False



        SearchGrid.dtTable = dtbSalesMan
        SearchGrid.HelpField = "SalesManName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(0).Visible = False
        SearchGrid.txtSearch.Text = ""

        SearchGrid.txtSearch.Focus()
        lblHelpName.Text = "Sales Man Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"

    End Sub

    Private Sub btnAgentHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        bolCustomerHelp = False
        bolTagItemHelp = False

        bolSalesHistory = False
        bolReturnItemHelp = False
        bolWithoutStockItem = False
        bolAgentHelp = True



        SearchGrid.dtTable = dtbAgent
        SearchGrid.HelpField = "AgentName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(0).Visible = False
        SearchGrid.txtSearch.Text = ""

        SearchGrid.txtSearch.Focus()
        lblHelpName.Text = "Agent Help"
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
            btnItemHelp.Focus()
            Exit Sub
        End If

        If bolCustomerHelp Then
            btnCustomerHelp.Focus()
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

            'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            '    dtbCustomerLedger = OCustomerData.CustomerCompanyWiseAccountBalance(txtCustomer.Tag, ObjInfoCtl.YearCode)
            'Else
            '    dtbCustomerLedger = OCustomerData.CustomerCompanyWiseIllegalAccountBalance(txtCustomer.Tag, ObjInfoCtl.YearCode)
            'End If


            If dtbCustomerLedger IsNot Nothing Then
                lblCustomerBalance.Visible = True
                If dtbCustomerLedger.Rows(0)("NetAmount") <> 0 Then
                    lblCustomerBalance.Text = Math.Abs(dtbCustomerLedger.Rows(0)("NetAmount")) & IIf(dtbCustomerLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                Else
                    lblCustomerBalance.Text = ""
                End If

            End If

            If OCustomerEnt IsNot Nothing Then
                txtCustomerAddress1.Text = OCustomerEnt.Address1
                txtCustomerAddress2.Text = OCustomerEnt.Address2

                OCustomerCityEnt = OCustomerCityData.SelectSingleRecord(OCustomerEnt.CityCode)
                If OCustomerCityEnt IsNot Nothing Then
                    txtCustomerCity.Text = OCustomerCityEnt.Name
                Else
                    txtCustomerCity.Text = ""
                End If
            End If

            bolCustomerHelp = False
            dtpBillDate.Focus()

            lblInstruction.Text = ""


        ElseIf bolTagItemHelp Then

            txtItem.Tag = r(0)
            txtItem.Text = r(1)
            lblInstruction.Text = ""
            txtRate.Text = r(3)

            'oTagItemEnt = oTagItemData.SelectSingleRecord(txtItem.Tag)

            'If oTagItemEnt IsNot Nothing Then

            '    Call GetSelectedItemDetail()
            '    txtRate.Text = Format(dblRate, "#0.00")
            '    txtDiscountPercentage.Text = Format(dblItemDiscountPercentage, "#0.00")
            '    txtDiscount.Text = Format(dblItemDiscountAmount, "#0.00")
            '    txtNetRate.Text = Format(dblNetRate, "#0.00")

            '    dblItemCostPrice = dblItemCostPrice
            'Else
            '    txtRate.Text = Format(0, "#0.00")
            '    txtDiscountPercentage.Text = Format(0, "#0.00")
            '    txtDiscount.Text = Format(0, "#0.00")
            '    txtNetRate.Text = Format(0, "#0.00")

            '    dblItemCostPrice = 0
            'End If

            txtQuantity.Focus()

            bolTagItemHelp = False
        ElseIf bolWithoutStockItem Then

            Call AddWithoutStockItemToGrid(CInt(r(0)), CStr(r(1)))


        End If

        lblInstruction.Text = ""
        bolHelpCloseByEscape = False
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region "Add Without Stock Item "

    Private Sub AddWithoutStockItemToGrid(ByVal intItemCode As Integer, ByVal strItemName As String)
        Dim objDBError As New Business.DBError

        Dim oItemCategoryEnt As New Entities.ItemCategory
        Dim oItemCategoryData As New Business.ItemCategory
        Dim oUOMData As New Business.UOM
        Dim oUOMEnt As New Entities.UOM

        oItemEnt = oItemData.SelectSingleRecord(intItemCode)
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

        'If txtItem.Tag > 0 Then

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

        dgSales.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = intItemCode
        dgSales.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = ""
        dgSales.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = strItemName
        dgSales.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = Format(1, "#0.00")
        dgSales.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = strItemUOM
        dgSales.Item(Cons_Grid_Detail_PCs, intRowPosition).Value = Format(1, "#0.00")
        dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(0, "#0.00")
        dgSales.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value = Format(0, "#0.00")
        dgSales.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value = Format(0, "#0.00")
        dgSales.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_AddCharges, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_ProfitAmount, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_ItemNotesCode, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_QuantityDescription, intRowPosition).Value = ""
        dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_StockType, intRowPosition).Value = ObjInfoCtl.DefaultEntryType
        dgSales.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = 0
        dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = 0

        dgSales.FirstDisplayedScrollingRowIndex = dgSales.RowCount - 1

        Call CalculateNetBillAmount()
        Call ResetDetailControl()

        txtItem.Focus()

    End Sub

#End Region

#Region " Calculate Net Bill Amount "

    Private Sub CalculateNetBillAmount()

        Dim dblActualAmount As Double
        Dim dblNetBillAmount As Double

        Dim dblGrossAmount As Double

        Dim dblGridTotalQuantity As Double
        Dim dblGridTotalDiscount As Double
        Dim dblGridTotalAmount As Double
        Dim dblGridTotalRate As Double

        dblTotalProfitAmount = 0

        For intI As Integer = 0 To dgSales.Rows.Count - 1
            If dgSales.Item(Cons_Grid_Detail_RowStatus, intI).Value <> GridRowStatus.Delete Then
                dblGrossAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                dblTotalProfitAmount += CDbl(dgSales.Item(Cons_Grid_Detail_ProfitAmount, intI).Value)

                dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intI).Value)
                dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value)
                dblGridTotalDiscount += CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intI).Value)
                dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intI).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intI).Value)

            End If
        Next

        dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblGridTotalQuantity, "#0.00")
        dgItemSummary.Columns(Cons_Grid_Detail_LessAmount).HeaderText = Format(dblGridTotalDiscount, "#0.00")
        dgItemSummary.Columns(Cons_Grid_Detail_Amount).HeaderText = Format(dblGridTotalAmount, "#0.00")
        dgItemSummary.Columns(Cons_Grid_Detail_Rate).HeaderText = Format(dblGridTotalRate, "#0.00")
       
        txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
        If txtF.Text <> "" Then
            dblGrossAmount = Val(txtF.Text) + dblGrossAmount
        End If
        If CP.Text <> "" Then
            SV.Text = Format(Math.Round((dblGrossAmount - CDbl(txtFinalDiscount.Text)) * CDbl(SP.Text) * 0.01, 2), "#0.00")
            CV.Text = Format(Math.Round((dblGrossAmount - CDbl(txtFinalDiscount.Text)) * CDbl(CP.Text) * 0.01, 2), "#0.00")
        Else
            If SP.Text <> "" Then
                SP.Text = Format(Math.Round((dblGrossAmount - CDbl(txtFinalDiscount.Text)) * CDbl(SP.Text) * 0.01, 2), "#0.00")
                CP.Text = Format(Math.Round((dblGrossAmount - CDbl(txtFinalDiscount.Text)) * CDbl(CP.Text) * 0.01, 2), "#0.00")
            Else
                SP.Text = 0
                CP.Text = 0
                SV.Text = 0
                CV.Text = 0
            End If
            
        End If
        'Total
        dblActualAmount = Val(txtGrossAmount.Text) - Val(txtFinalDiscount.Text) + Val(SV.Text) + Val(CV.Text) + Val(txtF.Text)

        dblNetBillAmount = Math.Floor(dblActualAmount)
        txtRoundOffAmount.Text = Format(dblNetBillAmount - dblActualAmount, "#0.00")
        txtNetBillAmount.Text = Format(dblNetBillAmount, "#0.00")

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


            oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)

            With Me

                'Customer
                .txtCustomer.Tag = oHeaderEnt.CustomerCode

                OCustomerEnt = OCustomerData.SelectSingleRecord(txtCustomer.Tag)

                If OCustomerEnt IsNot Nothing Then
                    txtCustomer.Text = OCustomerEnt.Name
                    intCustomerGroupCode = OCustomerEnt.CustomerGroupCode

                    'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    '    dtbCustomerLedger = OCustomerData.CustomerCompanyWiseAccountBalance(txtCustomer.Tag, ObjInfoCtl.YearCode)
                    'Else
                    '    dtbCustomerLedger = OCustomerData.CustomerCompanyWiseIllegalAccountBalance(txtCustomer.Tag, ObjInfoCtl.YearCode)
                    'End If


                    'If dtbCustomerLedger IsNot Nothing Then
                    '    lblCustomerBalance.Visible = True
                    '    If dtbCustomerLedger.Rows(0)("NetAmount") <> 0 Then
                    '        lblCustomerBalance.Text = Math.Abs(dtbCustomerLedger.Rows(0)("NetAmount")) & IIf(dtbCustomerLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                    '    Else
                    '        lblCustomerBalance.Text = ""
                    '    End If

                    'End If

                    txtCustomerAddress1.Text = OCustomerEnt.Address1
                    txtCustomerAddress2.Text = OCustomerEnt.Address2
                    OCustomerCityEnt = OCustomerCityData.SelectSingleRecord(OCustomerEnt.CityCode)
                    If OCustomerCityEnt IsNot Nothing Then
                        txtCustomerCity.Text = OCustomerCityEnt.Name
                    Else
                        txtCustomerCity.Text = ""
                    End If

                Else
                    txtCustomer.Text = oHeaderEnt.CustomerName
                    'dblCustomerInterestRate = 0
                    lblCustomerBalance.Text = ""

                    txtCustomerAddress1.Text = OCustomerEnt.Address1
                    txtCustomerAddress2.Text = OCustomerEnt.Address2
                    txtCustomerCity.Text = ""
                End If



                .cmbCompany.SelectedValue = oHeaderEnt.CompanyCode


                .dtpBillDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                txtNo.Text = oHeaderEnt.DocumentNoPrefix & oHeaderEnt.DocumentNo & oHeaderEnt.DocumentNoSufix

                DocumentNoPrefix = oHeaderEnt.DocumentNoPrefix
                DocumentNoSufix = oHeaderEnt.DocumentNoSufix
                strDocumentNo = oHeaderEnt.DocumentNo
                .txtNotes.Text = oHeaderEnt.Notes

                'Bill Summary Region


                .txtFinalDiscount.Text = Format(oHeaderEnt.DiscountAmount, "#0.00")
                .txtFinalDiscountPercentage.Text = Format(Math.Round(oHeaderEnt.DiscountPercentage, 0), "#0.00")


                .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")

                .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")
                .txtRoundOffAmount.Text = Format(oHeaderEnt.RoundOffAmount, "#0.00")
                .SP.Text = oHeaderEnt.SGSTPercentage
                .CP.Text = oHeaderEnt.CGSTPercentage
                .SV.Text = oHeaderEnt.SGST
                .CV.Text = oHeaderEnt.CGST
                .txtF.Text = oHeaderEnt.AgentCode



                dtbSalesDetail = oDetailData.SelectAllRecord(oHeaderEnt.Code)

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
                        dgSales.Item(Cons_Grid_Detail_BarCode, intSalesDetail).Value = 0
                        dgSales.Item(Cons_Grid_Detail_ItemName, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("ItemName")

                        dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Quantity")
                        dgSales.Item(Cons_Grid_Detail_UOM, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("UOMName")

                        dgSales.Item(Cons_Grid_Detail_PCs, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Quantity")
                        dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Rate")
                        dgSales.Item(Cons_Grid_Detail_LessPercentage, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("DiscountPercentage")
                        dgSales.Item(Cons_Grid_Detail_LessAmount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("DiscountAmount")
                        dgSales.Item(Cons_Grid_Detail_NetRate, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("NetRate")
                        dgSales.Item(Cons_Grid_Detail_VATPercentage, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("VATPercentage")
                        dgSales.Item(Cons_Grid_Detail_VATAmount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("VATAmount")
                        dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("AddVATPercentage")
                        dgSales.Item(Cons_Grid_Detail_AddVATAmount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("AddVATAmount")
                        dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value = dtbSalesDetail.Rows(intSalesDetail)("Amount")


                        dblGridTotalAmount += CDbl(dgSales.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value)
                        dblGridTotalQuantity += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value)
                        dblGridTotalDiscount += CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, intSalesDetail).Value)
                        dblGridTotalRate += CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value) * CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value)

                    Next

                    dgItemSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblGridTotalQuantity, "#0.00")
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
        Dim btyRowStatus As Byte

        Try

            If bolAddRecord Then
                Call GetDefaultVoucherTypeDetail()
            Else
                If cmbCompany.SelectedValue <> oHeaderEnt.CompanyCode Then
                    Call GetDefaultVoucherTypeDetail()
                End If
            End If

            With oHeaderEnt

                .DiscountAmount = CDbl(txtFinalDiscount.Text)
                .DiscountPercentage = CDbl(txtFinalDiscountPercentage.Text)
                .GrossAmount = CDbl(txtGrossAmount.Text)
                .NetAmount = CDbl(txtNetBillAmount.Text)
                .RoundOffAmount = CDbl(txtRoundOffAmount.Text)
                .CompanyCode = cmbCompany.SelectedValue

                .CustomerCode = CInt(txtCustomer.Tag)
                .DocumentDate = CDate(dtpBillDate.Text)
                .DocumentNo = txtNo.Text
                .DocumentNoPrefix = DocumentNoPrefix
                .DocumentNoSufix = DocumentNoSufix
                .Notes = CStr(txtNotes.Text)
                .SalesManCode = 0
                .UserCode = ObjInfoCtl.UserCode
                .VoucherTypeCode = intVoucherType
                .YearCode = ObjInfoCtl.YearCode

                .CustomerName = Me.txtCustomer.Text
                .CityName = txtCustomerCity.Text
                .Address1 = txtCustomerAddress1.Text
                .Address2 = txtCustomerAddress2.Text
                If txtF.Text = "" Then
                    .AgentCode = 0
                Else
                    .AgentCode = txtF.Text
                End If

                .SGSTPercentage = SP.Text
                .CGSTPercentage = CP.Text
                .SGST = SV.Text
                .CGST = CV.Text
            End With

            If bolAddRecord Then
                objDBError = oHeaderData.InsertRecord(oHeaderEnt)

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
                                .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
                                .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                                .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                                .VATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value)
                                .VATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value)
                                .DiscountPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_LessPercentage, IntX).Value)
                                .DiscountAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, IntX).Value)
                                .NetRate = CDbl(dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value)
                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt)

                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then

                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Estimate Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                                Return False
                                Exit Function

                            End If
                        End If
                    Next
                End If

            Else ' Update Record

                objDBError = oHeaderData.UpdateRecord(oHeaderEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                Else
                    For IntX As Integer = 0 To dgSales.RowCount - 1

                        With oDetailEnt
                            .AddVATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
                            .AddVATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
                            .Amount = CDbl(dgSales.Item(Cons_Grid_Detail_Amount, IntX).Value)
                            .HeaderCode = intSelectedCode
                            .Quantity = CDbl(dgSales.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                            .Rate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, IntX).Value)
                            .TagItemCode = CInt(dgSales.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                            .ItemCode = CInt(dgSales.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                            .VATAmount = CDbl(dgSales.Item(Cons_Grid_Detail_VATAmount, IntX).Value)
                            .VATPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_VATPercentage, IntX).Value)
                            .Code = CDbl(dgSales.Item(Cons_Grid_Detail_Code, IntX).Value)
                            .DiscountPercentage = CDbl(dgSales.Item(Cons_Grid_Detail_LessPercentage, IntX).Value)
                            .DiscountAmount = CDbl(dgSales.Item(Cons_Grid_Detail_LessAmount, IntX).Value)
                            .NetRate = CDbl(dgSales.Item(Cons_Grid_Detail_NetRate, IntX).Value)
                        End With


                        btyRowStatus = dgSales.Item(Cons_Grid_Detail_RowStatus, IntX).Value

                        Select Case btyRowStatus
                            Case GridRowStatus.Add

                                objDBError = oDetailData.InsertRecord(oDetailEnt)

                                'If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                '    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Whole Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                '    objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                                '    Return False
                                '    Exit Function
                                'End If

                            Case GridRowStatus.Edit

                                objDBError = oDetailData.UpdateRecord(oDetailEnt)

                            Case GridRowStatus.Delete

                                objDBError = oDetailData.DeleteRecord(oDetailEnt.Code)

                        End Select
                    Next
                End If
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

                If Not SaveLegalBill() Then
                    Return False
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
                Call MsgBox("Estimate Detail Entry Not Found")
                Return RetVal
            End If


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
        TabControlMain.SelectTab(0)
        txtItem.Focus()
    End Sub
#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click


        Call GetRecordDetail(intSelectedCode)

        btnEdit.Visible = False
        btnEditSeparator.Visible = False

        btnSave.Visible = True
        btnSaveSeparator.Visible = True

        pnlEntry.Enabled = True

        Call CalculateNetBillAmount()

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

                    objDBError = oHeaderData.DeleteRecord(intSelectedCode)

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

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Try
            btnSave.Enabled = False
            If NewSaveData() Then

                If MsgBox("Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    PrintEstimate()
                End If


                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()

                    txtItem.Focus()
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

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub

    Private Sub PrintEstimate(Optional ByVal Delivery As Boolean = False)

        Dim ShowViewer As New frmReportViewer
        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim p As ReportParameter()

        Try 
            dtbReportData = oHeaderData.PrintEstimate(intSelectedCode)
            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String
                Dim dblTotalProfitAmount As Double
                Dim dblProfitKey As Double

                strCompanyName = dtbReportData(0)("CompanyName")

                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then

                    '*******Print Directly Start
                    Dim report As LocalReport = New LocalReport()

                    'report.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")

                    report.ReportPath = ObjInfoCtl.ReportPath & "Challan.rdlc"

                    report.SetParameters(p)
                    report.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_EstimatePrint", dtbReportData))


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
                    If Delivery = True Then
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "DeliveryChalan.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "Esitmate.rdlc"
                    End If 
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_EstimatePrint", dtbReportData))

                    ShowViewer.Show()
                End If
            End If


        Catch ex As Exception

            Call MsgBox(ex.Message)


            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "Challan.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "Challan.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "Challan.rdlc"
            End If 
            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_EstimatePrint", dtbReportData))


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


            dtbSalesEntry = oHeaderData.SelectAllRecord(ObjInfoCtl.YearCode, ObjInfoCtl.CompanyCode)

            If dtbSalesEntry.Rows.Count > 0 Then

                myDataView = New DataView(dtbSalesEntry)

                dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbSalesEntry.Columns("Code").ToString
                dgSearch.Columns(Cons_Grid_Search_BillDate).DataPropertyName = dtbSalesEntry.Columns("DocumentDate").ToString
                dgSearch.Columns(Cons_Grid_Search_BillNo).DataPropertyName = dtbSalesEntry.Columns("DocumentNo").ToString
                dgSearch.Columns(Cons_Grid_Search_CustomerName).DataPropertyName = dtbSalesEntry.Columns("CustomerName").ToString
                dgSearch.Columns(Cons_Grid_Search_CompanyName).DataPropertyName = dtbSalesEntry.Columns("CompanyName").ToString
                dgSearch.Columns(Cons_Grid_Search_NetAmount).DataPropertyName = dtbSalesEntry.Columns("NetAmount").ToString

                dgSearch.DataSource = myDataView
                dgSearch.Focus()
            Else
                MessageBox.Show("No Records Found", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                If myDataView IsNot Nothing Then
                    myDataView.RowFilter = "DocumentNo = '0'"
                    dgSearch.DataSource = myDataView
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ResetSearchControl()
        txtSearchBillNo.Enabled = True
        txtSearchCustomer.Enabled = True
        txtSearchCompany.Enabled = True
        txtSearchDate.Enabled = True
        txtSearchNetAmount.Enabled = True

        txtSearchBillNo.Text = ""
        txtSearchCompany.Text = ""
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

        Dim intItemCode As Integer

        If txtItem.Tag > 0 Then



            'If dblNetRate = 0 Then
            '    MsgBox("Rate value Can Not Be Zero...", MsgBoxStyle.OkOnly, "Rate Required.")
            '    txtNetRate.Focus()
            '    Exit Sub
            'End If

            'If Val(txtQuantity.Text) = 0 Then
            '    MsgBox("Quantity Can Not Be Zero...", MsgBoxStyle.OkOnly, "Quantity Required.")
            '    txtQuantity.Focus()
            '    Exit Sub
            'End If

            dblQuantity = CDbl(txtQuantity.Text)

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

            dgSales.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = intItemCode
            dgSales.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = txtItem.Tag
            dgSales.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = strBarCode
            dgSales.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = txtItem.Text
            dgSales.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = Format(dblQuantity, "#0.00")
            dgSales.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = strItemUOM
            dgSales.Item(Cons_Grid_Detail_PCs, intRowPosition).Value = Format(dblQuantity, "#0.00")
            dgSales.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(CDbl(txtRate.Text), "#0.00")
            'dgSales.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value = 0
            'dgSales.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value = Format(CDbl(txtDiscount.Text), "#0.00")
            dgSales.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value = dblNetRate
            dgSales.Item(Cons_Grid_Detail_AddCharges, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = dblQuantity * Format(CDbl(txtRate.Text), "#0.00")
            dgSales.Item(Cons_Grid_Detail_ProfitAmount, intRowPosition).Value = dblProfitAmount
            dgSales.Item(Cons_Grid_Detail_ItemNotesCode, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_QuantityDescription, intRowPosition).Value = ""
            dgSales.Item(Cons_Grid_Detail_OrigionalQuantity, intRowPosition).Value = dblItemOrigionalQuantity
            dgSales.Item(Cons_Grid_Detail_StockType, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value = 0

            dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_IsReturnItem, intRowPosition).Value = 0

            dgSales.FirstDisplayedScrollingRowIndex = dgSales.RowCount - 1

            Call CalculateNetBillAmount()
            Call ResetDetailControl()

            txtItem.Focus()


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
        If Val(txtFinalDiscount.Text) = 0 Then
            txtFinalDiscount.Text = ""
        End If
    End Sub

    Private Sub txtFinalDiscount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFinalDiscount.KeyUp
        If Val(txtFinalDiscount.Text) <> 0 Then
            dblFinalDiscountPercentage = CDbl(txtFinalDiscount.Text) * 100 / (CDbl(txtGrossAmount.Text))
            txtFinalDiscountPercentage.Text = Format(Math.Round(dblFinalDiscountPercentage, 0), "#0.00")
        Else
            txtFinalDiscount.Text = 0
            txtFinalDiscountPercentage.Text = 0
            dblFinalDiscountPercentage = 0

        End If

        Call CalculateNetBillAmount()

    End Sub

    Private Sub txtFinalDiscountPercentage_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFinalDiscountPercentage.KeyUp
        dblFinalDiscountPercentage = Val(txtFinalDiscountPercentage.Text)
        txtFinalDiscount.Text = Format(Math.Round((CDbl(txtGrossAmount.Text)) * dblFinalDiscountPercentage * 0.01, 0), "#0.00")
        Call CalculateNetBillAmount()
    End Sub

    Private Sub txtFinalDiscount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscount.LostFocus
        txtFinalDiscount.Text = Format(Val(txtFinalDiscount.Text), "#0.00")
    End Sub


#End Region

#Region " Bill Date Value Change "

    'Private Sub dtpBillDate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpBillDate.LostFocus
    '    If Not bolFormLoad Then
    '        If CDate(dtpBillDate.Text) < ObjInfoCtl.datYearStartDate Or _
    '            CDate(dtpBillDate.Text) > ObjInfoCtl.datYearEndDate Then

    '            Call MsgBox("Bill Date Not In Financial Year")
    '            dtpBillDate.Focus()
    '            Exit Sub
    '        End If
    '    End If

    'End Sub
    Private Sub dtpBillDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        dtbTaxRate = OTaxDetail.GetAsOnDateTaxRate(CDate(dtpBillDate.Text), cmbCompany.SelectedValue)
    End Sub


#End Region

#Region " Combo Selected Index Change "

    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged

        If Not bolFormLoad Then
            Call GetDefaultVoucherTypeDetail()
        End If
    End Sub

#End Region

#Region " Refresh Button Click Event "

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click
        If bolCustomerHelp Then

            Call btnCustomerHelp_Click(sender, e)
        ElseIf bolTagItemHelp Then

            Call btnItemHelp_Click(sender, e)

        End If
    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBillNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchBillNo.Text & "%'"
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

        oTagItemEnt = oTagItemData.SelectSingleRecord(dgSales.Item(Cons_Grid_Detail_TagItemCode, dgSales.CurrentRow.Index).Value)

        If oTagItemEnt IsNot Nothing Then
            dblCostRate = oTagItemEnt.CostPrice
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
        End If

    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged

        If Not bolFormLoad Then

            If pnlHelpGrid.Visible = False Then
                If bolHelpCloseByEscape Then

                    If bolCustomerHelp Then
                        btnCustomerHelp.Focus()
                    ElseIf bolSalesHistory Then
                        txtItem.Focus()
                    ElseIf bolTagItemHelp Then
                        btnItemHelp.Focus()
                    End If
                End If
            Else
                bolHelpCloseByEscape = True
            End If
        End If
    End Sub

#Region " BarCode Validated "

    Private Sub txtItem_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItem.GotFocus
        lblInstruction.Text = "Press Enter For Item Help"
    End Sub

    Private Sub txtItem_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyDown

        If e.KeyCode = Keys.Enter Then
            Call btnItemHelp_Click(sender, e)
            SearchGrid.txtSearch.Focus()
        ElseIf e.KeyCode = Keys.F4 Then
            Call btnWithoutStockItemHelp_Click(sender, e)
        ElseIf e.KeyCode = Keys.Escape Then
            txtNotes.Focus()
        End If

    End Sub


    Private Sub GetSelectedItemDetail()

        Dim dtbBarCodeItem As DataTable

        Try

            If txtItem.Text <> "" Then

                dtbBarCodeItem = oTagItemData.GetBarCodeWiseItem(oTagItemEnt.BarCode, CDate(dtpBillDate.Text), ObjInfoCtl.CompanyWiseSellItem, cmbCompany.SelectedValue)

                If dtbBarCodeItem.Rows.Count > 0 Then

                    txtItem.Tag = dtbBarCodeItem.Rows(0)("TagItemCode")

                    strItemName = dtbBarCodeItem.Rows(0)("ItemName")
                    strBarCode = dtbBarCodeItem.Rows(0)("BarCode")
                    dblItemOrigionalQuantity = dtbBarCodeItem.Rows(0)("Quantity")
                    dblRate = dtbBarCodeItem.Rows(0)("Rate")
                    dblItemDiscountPercentage = dtbBarCodeItem.Rows(0)("DiscountPercentage")
                    dblItemDiscountAmount = dtbBarCodeItem.Rows(0)("DiscountPercentage") * dblRate / 100
                    dblNetRate = dblRate - dblItemDiscountAmount
                    dblItemCostPrice = dtbBarCodeItem.Rows(0)("CostRate")
                    intSalesHistoryItemCode = dtbBarCodeItem.Rows(0)("ItemCode")
                    strItemUOM = dtbBarCodeItem.Rows(0)("UOM")
                    dblQuantity = dtbBarCodeItem.Rows(0)("MinSellQuantity")
                    btyStockType = dtbBarCodeItem.Rows(0)("StockEntryType")
                    btyIsReturnItem = CONST_NO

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
                    dblChangeNetRate = CDbl(dgSales.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) - dblChangeDiscountAmount
                    dblChangeNetAmount = dblChangeNetRate * dblChangeQuantity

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

            dgSales.Item(Cons_Grid_Detail_PCs, intChangeRowNumber).Value = dgSales.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value
            dgSales.Item(Cons_Grid_Detail_NetRate, intChangeRowNumber).Value = dblChangeNetRate
            dgSales.Item(Cons_Grid_Detail_LessAmount, intChangeRowNumber).Value = dblChangeDiscountAmount
            dgSales.Item(Cons_Grid_Detail_LessPercentage, intChangeRowNumber).Value = dblChangeDiscountPercentage
            dgSales.Item(Cons_Grid_Detail_Amount, intChangeRowNumber).Value = dblChangeNetAmount



            dgSales.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = 0
            dgSales.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = 0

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

#Region " Number Calculator Button And Text Box Click Events "

    Private Sub txtCalculatorValue_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCalculatorValue.KeyDown

        If e.KeyCode = Keys.Enter Then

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

    Private Sub txtQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.Validated
        If Val(txtQuantity.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
        End If
    End Sub


    Private Sub pnlEntry_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles pnlEntry.Paint

    End Sub

    Private Sub QuatationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuatationToolStripMenuItem.Click

        Call PrintEstimate()

        If TabControlMain.SelectedTab.TabIndex = 0 Then
            Call ResetHeaderControl()
            Call ResetDetailControl()
            SetToolBarButton(frmMode.Add)
        End If

        bolAddRecord = True
        bolEditRecord = False
    End Sub

    Private Sub DeliveryChalanToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeliveryChalanToolStripMenuItem.Click

        Call PrintEstimate(True)

        If TabControlMain.SelectedTab.TabIndex = 0 Then
            Call ResetHeaderControl()
            Call ResetDetailControl()
            SetToolBarButton(frmMode.Add)
        End If

        bolAddRecord = True
        bolEditRecord = False
    End Sub


    Private Sub txtRate_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRate.Validated
        If Val(txtRate.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
        End If
    End Sub

    Private Sub SP_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SP.Validated
        CalculateNetBillAmount()
    End Sub


    Private Sub CP_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CP.Validated
        CalculateNetBillAmount()
    End Sub

    Private Sub txtF_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtF.Validated
        CalculateNetBillAmount()
    End Sub

    Private Sub txtF_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtF.KeyUp
        CalculateNetBillAmount()
    End Sub

    Private Sub dgSales_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellDoubleClick

    End Sub

    Private Sub MonthlyStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Call PrintEstimate()

        If TabControlMain.SelectedTab.TabIndex = 0 Then
            Call ResetHeaderControl()
            Call ResetDetailControl()
            SetToolBarButton(frmMode.Add)
        End If

        bolAddRecord = True
        bolEditRecord = False
    End Sub
End Class