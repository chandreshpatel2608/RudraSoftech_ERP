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
'Imports Microsoft.Reporting.WinForms

#End Region

Public Class frmSalesReturn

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
    Private Const Cons_Grid_Search_Date As Byte = 1
    Private Const Cons_Grid_Search_DocumentNo As Byte = 2
    Private Const Cons_Grid_Search_CustomerName As Byte = 3
    Private Const Cons_Grid_Search_CustomerCity As Byte = 4
    Private Const Cons_Grid_Search_NetAmount As Byte = 5
    Private Const Cons_Grid_Search_UserName As Byte = 6

#End Region

#Region " Constants Detail For Grid "

    Private Const Cons_Grid_Detail_RowStatus As Byte = 0
    Private Const Cons_Grid_Detail_Code As Byte = 1
    Private Const Cons_Grid_Detail_HeaderCode As Byte = 2
    Private Const Cons_Grid_Detail_TagItemCode As Byte = 3
    Private Const Cons_Grid_Detail_BarCode As Byte = 4
    Private Const Cons_Grid_Detail_ItemName As Byte = 5
    Private Const Cons_Grid_Detail_Quantity As Byte = 6
    Private Const Cons_Grid_Detail_UOM As Byte = 7
    Private Const Cons_Grid_Detail_PCs As Byte = 8
    Private Const Cons_Grid_Detail_Rate As Byte = 9
    Private Const Cons_Grid_Detail_LessPercentage As Byte = 10
    Private Const Cons_Grid_Detail_LessAmount As Byte = 11
    Private Const Cons_Grid_Detail_NetRate As Byte = 12
    Private Const Cons_Grid_Detail_VATPercentage As Byte = 13
    Private Const Cons_Grid_Detail_VATAmount As Byte = 14
    Private Const Cons_Grid_Detail_AddVATPercentage As Byte = 15
    Private Const Cons_Grid_Detail_AddVATAmount As Byte = 16
    Private Const Cons_Grid_Detail_Amount As Byte = 17
    Private Const Cons_Grid_Detail_ProfitAmount As Byte = 18
    Private Const Cons_Grid_Detail_AddCharges As Byte = 19
    Private Const Cons_Grid_Detail_ItemNotesCode As Byte = 20
    Private Const Cons_Grid_Detail_QuantityDescription As Byte = 21
    Private Const Cons_Grid_Detail_OrigionalQuantity As Byte = 22
    Private Const Cons_Grid_Detail_StockType As Byte = 23
    Private Const Cons_Grid_Detail_ItemImage As Byte = 24
    Private Const Cons_Grid_Detail_RecordDelete As Byte = 25
    Private Const Cons_Grid_Detail_SalesHeaderCode As Byte = 26

#End Region

#Region " Constant For Tag Item Search Grid "

    Private Const CONST_SEARCH_TAGITEMGRID_CODE As Byte = 0
    Private Const CONST_SEARCH_TAGITEMGRID_ITEMCODE As Byte = 1
    Private Const CONST_SEARCH_TAGITEMGRID_SALESHEADERCODE As Byte = 2
    Private Const CONST_SEARCH_TAGITEMGRID_BILLDATE As Byte = 3
    Private Const CONST_SEARCH_TAGITEMGRID_BILLNO As Byte = 4
    Private Const CONST_SEARCH_TAGITEMGRID_ITEMNAME As Byte = 5
    Private Const CONST_SEARCH_TAGITEMGRID_BARCODE As Byte = 6
    Private Const CONST_SEARCH_TAGITEMGRID_SIZENAME As Byte = 7
    Private Const CONST_SEARCH_TAGITEMGRID_QUANTITY As Byte = 8
    Private Const CONST_SEARCH_TAGITEMGRID_UOM As Byte = 9
    Private Const CONST_SEARCH_TAGITEMGRID_SALERATE As Byte = 10
    Private Const CONST_SEARCH_TAGITEMGRID_TAGPRICE As Byte = 11
    Private Const CONST_SEARCH_TAGITEMGRID_LESSPERCENTAGE As Byte = 12
    Private Const CONST_SEARCH_TAGITEMGRID_LESSAMOUNT As Byte = 13
    Private Const CONST_SEARCH_TAGITEMGRID_COSTPRICE As Byte = 14
    Private Const CONST_SEARCH_TAGITEMGRID_CALCREQUIRED As Byte = 15
    Private Const CONST_SEARCH_TAGITEMGRID_REFERENCENO As Byte = 16
    Private Const CONST_SEARCH_TAGITEMGRID_STOCKTYPE As Byte = 17

    Private Const CONST_SEARCH_TAGITEMGRID_VATPERCENTAGE As Byte = 18
    Private Const CONST_SEARCH_TAGITEMGRID_VATAMOUNT As Byte = 19
    Private Const CONST_SEARCH_TAGITEMGRID_ADDVATPERCENTAGE As Byte = 20
    Private Const CONST_SEARCH_TAGITEMGRID_ADDVATAMOUNT As Byte = 21

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer
    Dim oHeaderData As New Business.SalesReturnHeader
    Dim oHeaderEnt As New Entities.SalesReturnHeader

    Dim bolIsOutStateCustomer As Boolean = False
    Dim oDetailData As New Business.SalesReturnDetail
    Dim oDetailEnt As New Entities.SalesReturnDetail
     
    Dim OCustomerCityData As New Business.City
    Dim OCustomerCityEnt As New Entities.City

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim OCustomerData As New Business.Customer
    Dim OCustomerEnt As New Entities.Customer

    Dim OUserData As New Business.User
    Dim oAccountSetup As New Business.AccountSetup

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String
    Dim intVoucherType As Integer

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Grid Row Position
    Dim intRowPosition As Integer

    'Data Tables
    Dim dtbCustomer As New DataTable
    Dim dtbTagItem As New DataTable
    Dim dtbCompany As New DataTable
    Dim dtbSalesReturnData As DataTable

    'Help Constants
    Dim bolCustomerHelp As Boolean = False
    Dim bolTagItemHelp As Boolean = False
    Dim bolCustomerBillHelp As Boolean = False


    Dim bolFormLoad As Boolean = True
    Dim bolFromItemHelp As Boolean
    Dim myDataView As DataView


    'Ledger Posting
    Dim intSalesReturnLedgerAccount As Integer
    Dim intCashLedgerAccount As Integer
    Dim intCardLedgerAccount As Integer
    Dim intVATLedgerAccount As Integer
    Dim intAddVATLedgerAccount As Integer
    Dim intDiscountLedgerAccount As Integer

    Dim dblItemVATPercentage As Double
    Dim dblItemVATAmount As Double
    Dim dblItemAddVATPercentage As Double
    Dim dblItemAddVATAmount As Double

    'Item Detail 

    Dim dblTotalVATAmount As Double
    Dim dblTotalAddVATAmount As Double
    Dim strItemUOM As String
    Dim strItemName As String
    Dim dblQuantity As Double
    Dim dblRate As Double
    Dim dblNetRate As Double
    Dim dblLessPercentage As Double
    Dim dblLessAmount As Double
    Dim dblItemAmount As Double
    Dim btyStockType As Byte
    Dim intSalesHeaderCode As Integer

    Dim btyEntryType As Byte

    Dim bolLegalItemExist As Boolean = False
    Dim bolIllegalItemExist As Boolean = False


    Dim dtbReportData As New DataTable
    Dim m_streams As IList(Of IO.Stream)
    Dim ps As Printing.PrinterSettings ' populated with a return from a PrintDialog
    Dim m_currentPageIndex As Integer

    Dim bolPanelHideByEscape As Boolean = False

#End Region

#Region " Form_Load "
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            dtbCustomer = OCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbCompany = oCompanyData.SelectAllRecord()

            If dtbCompany.Rows.Count > 0 Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                End With
                cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            End If

            'Call GetVoucherTypeDetail()
            Call ResetHeaderControl()
            Call ResetDetailControl()

            bolFormLoad = False
            SetToolBarButton(frmMode.Add)

            If _drillDownCode <> 0 Then
                'GetRecordDetail(_drillDownCode)
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(_drillDownCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If


            'btnCustomerHelp.Focus()
            txtCustomer.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Form Key Down Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            btyEntryType = CONST_ENTRYTYPE_ILLEGAL
            Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)

            If bolEditRecord And TabControlMain.SelectedIndex = 0 Then
                GetRecordDetail(intSelectedCode)
            End If

        ElseIf e.KeyCode = Keys.F9 Then

            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            btyEntryType = CONST_ENTRYTYPE_LEGAL

            If bolEditRecord And TabControlMain.SelectedIndex = 0 Then
                GetRecordDetail(intSelectedCode)
            End If
        End If

        If e.KeyCode = Keys.Escape Then
            If pnlHelpGrid.Visible Then
                bolPanelHideByEscape = True
                pnlHelpGrid.Visible = False
                pnlHelpGrid.SendToBack()
                bolPanelHideByEscape = False
            End If
        End If
    End Sub

#End Region

#Region " Set Entry Type "

    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightSteelBlue
            Me.tabTotal.BackColor = Drawing.Color.LightSteelBlue
            Me.tabEntry.BackColor = Drawing.Color.LightSteelBlue
            Me.tabSearch.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlEntry.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlSearch.BackColor = Drawing.Color.LightSteelBlue

            btyEntryType = btyPassEntryType

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If


        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.tabTotal.BackColor = Drawing.Color.RosyBrown
            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlEntry.BackColor = Drawing.Color.RosyBrown
            Me.pnlSearch.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

        End If

    End Sub

#End Region

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()

        With Me

            .bolLegalItemExist = True
            .bolIllegalItemExist = False

            .cmbCompany.Enabled = True
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            .cmbSalesType.SelectedIndex = CONST_SALESTYPE_CREDIT

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            .bolIsOutStateCustomer = False

            Call GetDefaultVoucherTypeDetail()

            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""

            .dtpBillDate.Text = Format(Date.Today, "dd/MM/yyyy")

            'Detail Control
            .txtBarCode.Tag = 0
            .txtBarCode.Text = ""

            .txtDiscountAmount.Text = Format(0, "#0.00")
            .txtDiscountPercentage.Text = 0
            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtNetBillAmount.Text = Format(0, "#0.00")
            .txtRoundOffAmount.Text = Format(0, "#0.00")
            .txtReturnCharges.Text = Format(0, "#0.00")
            .txtVATPercentage.Text = Format(0, "#0.00")
            .txtAddVATPercentage.Text = Format(0, "#0.00")
            .txtCSTPercentage.Text = Format(0, "#0.00")

            .txtNotes.Text = ""


            dblTotalAddVATAmount = Format(0, "#0.00")
            dblTotalVATAmount = Format(0, "#0.00")

            .dgSalesReturn.Rows.Clear()
            .dgSalesReturn.RowCount = 0

            intSelectedCode = 0

        End With
    End Sub

#End Region

#Region " Reset Detail Control "


    Private Sub ResetDetailControl()
        With Me

            .txtBarCode.Text = ""
            .txtBarCode.Tag = 0

            strItemName = ""
            dblItemAmount = 0
            dblQuantity = 0
            dblRate = 0
            dblNetRate = 0
            strItemUOM = ""
            intSalesHeaderCode = 0
            btyStockType = CONST_ENTRYTYPE_LEGAL
            dblLessAmount = 0
            dblLessPercentage = 0
        End With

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
        btnPrint.Visible = True
        btnPrintSeparator.Visible = True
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
            'btnPrint.Visible = False
            'btnPrintSeparator.Visible = False
        End If
    End Sub

#End Region

#Region " Get VoucherType Detail "

    Private Sub GetDefaultVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try


            If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CASH Then
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_SALES_RETURN_CASH)
                intVoucherType = CONST_VOUCHERTYPE_SALES_RETURN_CASH
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_SALES_RETURN_CREDIT)
                intVoucherType = CONST_VOUCHERTYPE_SALES_RETURN_CREDIT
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


                strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNo(cmbCompany.SelectedValue, ObjInfoCtl.YearCode)), strDocumentNoFormat)

                lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim


            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", "Sales Return VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub GetIlegalVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try

            If cmbSalesType.SelectedIndex = CONST_SALESTYPE_CASH Then
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_SALES_RETURN_CASH)
                intVoucherType = CONST_VOUCHERTYPE_SALES_RETURN_CASH
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_SALES_RETURN_CREDIT)
                intVoucherType = CONST_VOUCHERTYPE_SALES_RETURN_CREDIT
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


                strDocumentNo = Format(Now(), "ddMMHHmm")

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

#End Region

#Region " Help Button Click Event "


    Private Sub btnCustomerHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolCustomerHelp = True
        bolTagItemHelp = False
        bolCustomerBillHelp = False


        lblInstruction.Text = "Press F7 To Add New Master Record"


        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchGrid.txtSearch.Text = ""
        SearchGrid.dtTable = dtbCustomer
        SearchGrid.HelpField = "CustomerName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(0).Visible = False

        SearchGrid.txtSearch.Focus()
        lblHelpName.Text = "Customer Help"

    End Sub
    Private Sub txtCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomer.KeyUp
        If e.KeyCode <> Keys.Tab And txtCustomer.Text <> "" Then
            bolCustomerHelp = True
            bolTagItemHelp = False
            bolCustomerBillHelp = False


            lblInstruction.Text = "Press F7 To Add New Master Record"


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchGrid.txtSearch.Text = ""
            SearchGrid.dtTable = dtbCustomer
            SearchGrid.HelpField = "CustomerName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtCustomer.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Customer Help"
        End If
    End Sub


    Private Sub btnItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemHelp.Click
        'Dim oItemData As New Business.Item
        'dtbTagItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
        dtbTagItem = oTagItemData.SelectCustomerWiseSoldItemHelp(cmbCompany.SelectedValue, ObjInfoCtl.CompanyWiseSellItem, txtCustomer.Tag)

        bolCustomerHelp = False
        bolTagItemHelp = True
        bolCustomerBillHelp = False

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()



        SearchGrid.txtSearch.Text = txtBarCode.Text
        SearchGrid.txtSearch.Focus()

        SearchGrid.dtTable = dtbTagItem
        SearchGrid.HelpField = "ItemName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ITEMNAME).Visible = True
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CODE).Visible = False
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ITEMCODE).Visible = False
        SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_SALESHEADERCODE).Visible = False
        '  SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_UOM).Visible = False
 

        '    SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_CALCREQUIRED).Visible = False
        ' SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_LESSAMOUNT).Visible = False
        '  SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_LESSPERCENTAGE).Visible = False
        ' SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_STOCKTYPE).Visible = False

        ' SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_VATAMOUNT).Visible = False
        ' SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_VATPERCENTAGE).Visible = False
        ' SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ADDVATAMOUNT).Visible = False
        ' SearchGrid.SearchGridNew.Columns(CONST_SEARCH_TAGITEMGRID_ADDVATPERCENTAGE).Visible = False

        SearchGrid.txtSearch.Focus()
        lblHelpName.Text = "Sales Item Help"

    End Sub

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click

        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()

        If bolCustomerHelp Then
            'btnCustomerHelp.Focus()
            txtCustomer.Focus()
            txtCustomer.Tag = 0
            txtCustomer.Text = ""
            Exit Sub
        End If

        If bolTagItemHelp Then
            btnItemHelp.Focus()
            txtBarCode.Tag = 0
            txtBarCode.Text = ""
            Exit Sub
        End If

        If bolCustomerBillHelp Then
            'btnBillNoHelp.Focus()
            txtSalesBillNo.Focus()
            txtSalesBillNo.Tag = 0
            txtSalesBillNo.Text = ""

        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click

        Dim intRowPosition As Integer
        Dim objDBError As New Business.DBError
        Try


            If bolCustomerHelp Then

                txtCustomer.Tag = r(0)
                txtCustomer.Text = r(1)

                'btnBillNoHelp.Focus()
                txtSalesBillNo.Focus()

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

                End If
                If Not bolIsOutStateCustomer Then
                    txtVATPercentage.Text = dblItemVATPercentage
                    txtAddVATPercentage.Text = dblItemAddVATPercentage
                    'Else
                    '    txtCSTPercentage.Text = dblitem
                End If
                lblInstruction.Text = ""


            ElseIf bolTagItemHelp Then


                bolFromItemHelp = True

                intSalesHeaderCode = r(CONST_SEARCH_TAGITEMGRID_SALESHEADERCODE)
                txtBarCode.Tag = r(CONST_SEARCH_TAGITEMGRID_CODE)
                txtBarCode.Text = r(CONST_SEARCH_TAGITEMGRID_BARCODE)

                strItemName = r(CONST_SEARCH_TAGITEMGRID_ITEMNAME)
                dblQuantity = r(CONST_SEARCH_TAGITEMGRID_QUANTITY)
                strItemUOM = r(CONST_SEARCH_TAGITEMGRID_UOM)
                dblRate = r(CONST_SEARCH_TAGITEMGRID_TAGPRICE)
                dblLessPercentage = r(CONST_SEARCH_TAGITEMGRID_LESSPERCENTAGE)
                dblLessAmount = r(CONST_SEARCH_TAGITEMGRID_LESSAMOUNT)
                dblNetRate = r(CONST_SEARCH_TAGITEMGRID_SALERATE)
                dblItemAmount = dblQuantity * dblNetRate
                btyStockType = r(CONST_SEARCH_TAGITEMGRID_STOCKTYPE)

                dblItemVATPercentage = r(CONST_SEARCH_TAGITEMGRID_VATPERCENTAGE)
                dblItemAddVATPercentage = r(CONST_SEARCH_TAGITEMGRID_ADDVATPERCENTAGE)

                dblItemVATAmount = r(CONST_SEARCH_TAGITEMGRID_VATAMOUNT)
                dblItemAddVATAmount = r(CONST_SEARCH_TAGITEMGRID_ADDVATAMOUNT)

                dgSalesReturn.Rows.Add(1)
                intRowPosition = dgSalesReturn.Rows.Count - 1

                dgSalesReturn.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = intRowPosition + 1
                dgSalesReturn.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0
                If bolEditRecord Then
                    dgSalesReturn.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
                Else
                    dgSalesReturn.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
                End If

                dgSalesReturn.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = txtBarCode.Tag
                dgSalesReturn.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = txtBarCode.Text
                dgSalesReturn.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = strItemName
                dgSalesReturn.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = Format(dblQuantity, "#0.00")
                dgSalesReturn.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = strItemUOM
                dgSalesReturn.Item(Cons_Grid_Detail_PCs, intRowPosition).Value = Format(dblQuantity, "#0.00")
                dgSalesReturn.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(dblRate, "#0.00")
                dgSalesReturn.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value = Format(dblLessPercentage, "#0.00")
                dgSalesReturn.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value = Format(dblLessAmount, "#0.00")
                dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value = dblNetRate
                dgSalesReturn.Item(Cons_Grid_Detail_AddCharges, intRowPosition).Value = 0
                dgSalesReturn.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = dblItemAmount
                dgSalesReturn.Item(Cons_Grid_Detail_ProfitAmount, intRowPosition).Value = 0
                dgSalesReturn.Item(Cons_Grid_Detail_ItemNotesCode, intRowPosition).Value = 0
                dgSalesReturn.Item(Cons_Grid_Detail_QuantityDescription, intRowPosition).Value = ""

                dgSalesReturn.Item(Cons_Grid_Detail_OrigionalQuantity, intRowPosition).Value = 0
                dgSalesReturn.Item(Cons_Grid_Detail_StockType, intRowPosition).Value = btyStockType

                dgSalesReturn.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = dblItemVATPercentage
                dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = dblItemVATAmount

                dgSalesReturn.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value = dblItemAddVATPercentage
                dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = dblItemAddVATAmount

                dgSalesReturn.Item(Cons_Grid_Detail_SalesHeaderCode, intRowPosition).Value = intSalesHeaderCode

                Dim dblGrossAmount As Double
                Dim dblVATAmount As Double
                Dim dblAddVATAmount As Double

                For intI As Integer = 0 To dgSalesReturn.Rows.Count - 1

                    dblGrossAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblVATAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                    dblAddVATAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intI).Value)


                Next

                txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
                dblTotalVATAmount = Format(dblVATAmount, "#0.00")
                dblTotalAddVATAmount = Format(dblAddVATAmount, "#0.00")


                Call CalculateNetBillAmount(True)

                If bolEditRecord Then

                    With oDetailEnt
                        .AddVATAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value)
                        .AddVATPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value)
                        .Amount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Amount, intRowPosition).Value)
                        .HeaderCode = intSelectedCode
                        .Quantity = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value)
                        .Pcs = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_PCs, intRowPosition).Value)
                        .Rate = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value)
                        .TagItemCode = CInt(dgSalesReturn.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value)
                        .VATAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value)
                        .VATPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value)
                        .LessPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value)
                        .LessAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value)
                        .NetRate = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value)

                    End With

                    If CByte(dgSalesReturn.Item(Cons_Grid_Detail_StockType, intRowPosition).Value) = CONST_ENTRYTYPE_LEGAL Then
                        objDBError = oDetailData.InsertRecord(oDetailEnt)
                    Else
                        objDBError = oDetailData.InsertIllegalRecord(oDetailEnt)
                    End If

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Return Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        objDBError = oHeaderData.DeleteRecord(intSelectedCode, btyEntryType)
                        Exit Sub
                    End If

                    dgSalesReturn.Item(Cons_Grid_Detail_Code, intRowPosition).Value = objDBError.ReturnCode

                End If


                Call ResetDetailControl()

                bolFromItemHelp = False

                btnItemHelp.Focus()

            ElseIf bolCustomerBillHelp Then
                btnItemHelp.Focus()
                txtSalesBillNo.Tag = r(0)
                txtSalesBillNo.Text = r(1)

                If MsgBox("Do You Want To Add All Items For Selected Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    Call AddItemsBillWise()
                End If
            End If

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub AddItemsBillWise()
        Dim dtbSalesDetail As New DataTable
        Dim oSalesDetail As New Business.SalesDetail
        Dim dblGrossAmount As Double
        Dim dblVATAmount As Double
        Dim dblAddVATAmount As Double



        Try
            dtbSalesDetail = oSalesDetail.SelectAllRecord(txtSalesBillNo.Tag)
            If dtbSalesDetail.Rows.Count > 0 Then

                For intLoop As Integer = 0 To dtbSalesDetail.Rows.Count - 1

                    dgSalesReturn.Rows.Add(1)
                    intRowPosition = dgSalesReturn.Rows.Count - 1

                    dgSalesReturn.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = intRowPosition + 1

                    dgSalesReturn.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0

                    If bolEditRecord Then
                        dgSalesReturn.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
                    Else
                        dgSalesReturn.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
                    End If

                    dgSalesReturn.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("ItemCode")
                    dgSalesReturn.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = ""
                    dgSalesReturn.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("ItemName")
                    dgSalesReturn.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = Format(dtbSalesDetail.Rows(intLoop)("Quantity"), "#0.00")
                    dgSalesReturn.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("UOMName")
                    dgSalesReturn.Item(Cons_Grid_Detail_PCs, intRowPosition).Value = Format(dtbSalesDetail.Rows(intLoop)("Quantity"), "#0.00")
                    dgSalesReturn.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = Format(dtbSalesDetail.Rows(intLoop)("Rate"), "#0.00")
                    dgSalesReturn.Item(Cons_Grid_Detail_LessPercentage, intRowPosition).Value = Format(dtbSalesDetail.Rows(intLoop)("LessPercentage"), "#0.00")
                    dgSalesReturn.Item(Cons_Grid_Detail_LessAmount, intRowPosition).Value = Format(dtbSalesDetail.Rows(intLoop)("LessAmount"), "#0.00")
                    dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intRowPosition).Value = Format(dtbSalesDetail.Rows(intLoop)("NetRate"), "#0.00")
                    dgSalesReturn.Item(Cons_Grid_Detail_AddCharges, intRowPosition).Value = 0
                    dgSalesReturn.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = Format(dtbSalesDetail.Rows(intLoop)("Amount"), "#0.00")
                    dgSalesReturn.Item(Cons_Grid_Detail_ProfitAmount, intRowPosition).Value = 0
                    dgSalesReturn.Item(Cons_Grid_Detail_ItemNotesCode, intRowPosition).Value = 0
                    dgSalesReturn.Item(Cons_Grid_Detail_QuantityDescription, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("QuantityDescription")

                    dgSalesReturn.Item(Cons_Grid_Detail_OrigionalQuantity, intRowPosition).Value = 0
                    dgSalesReturn.Item(Cons_Grid_Detail_StockType, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("StockType")

                    dgSalesReturn.Item(Cons_Grid_Detail_VATPercentage, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("VATPercentage")
                    dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("VATAmount")

                    dgSalesReturn.Item(Cons_Grid_Detail_AddVATPercentage, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("AddVatPercentage")
                    dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("AddVatAmount")

                    dgSalesReturn.Item(Cons_Grid_Detail_SalesHeaderCode, intRowPosition).Value = dtbSalesDetail.Rows(intLoop)("HeaderCode")


                    dblGrossAmount += CDbl(dtbSalesDetail.Rows(intLoop)("Amount"))
                    dblVATAmount += CDbl(dtbSalesDetail.Rows(intLoop)("VATAmount"))
                    dblAddVATAmount += CDbl(dtbSalesDetail.Rows(intLoop)("AddVatAmount"))

                Next



                txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
                dblTotalVATAmount = Format(dblVATAmount, "#0.00")
                dblTotalAddVATAmount = Format(dblAddVATAmount, "#0.00")

                Call CalculateNetBillAmount(True)

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbSalesReturnDetail As New DataTable

        Dim intSalesDetail As Integer

        Dim dviewCustomer As New DataView(dtbCustomer)
        Dim dviewTagItem As New DataView(dtbTagItem)

        Try
            If intPassCode <> 0 Then


                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)
                Else
                    oHeaderEnt = oHeaderData.SelectSingleRecordWithIllegal(intPassCode)
                End If

                With Me

                    intVoucherType = oHeaderEnt.VoucherTypeCode
                    .txtCustomer.Tag = oHeaderEnt.CustomerCode

                    dviewCustomer.RowFilter = "CustomerCode = " & oHeaderEnt.CustomerCode
                    If dviewCustomer.Count > 0 Then
                        txtCustomer.Text = dviewCustomer.Item(0)(1)
                    Else
                        txtCustomer.Text = ""
                    End If

                    .cmbCompany.SelectedValue = oHeaderEnt.CompanyCode
                    .cmbSalesType.SelectedIndex = oHeaderEnt.SalesType
                    .dtpBillDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                    .lblDocumentNo.Text = oHeaderEnt.DocumentNoPrefix & oHeaderEnt.DocumentNo & oHeaderEnt.DocumentNoSufix

                    .DocumentNoPrefix = oHeaderEnt.DocumentNoPrefix
                    .DocumentNoSufix = oHeaderEnt.DocumentNoSufix
                    strDocumentNo = oHeaderEnt.DocumentNo

                    .txtNotes.Text = oHeaderEnt.Notes

                    dblTotalAddVATAmount = oHeaderEnt.TotalAddVatAmount
                    dblTotalVATAmount = oHeaderEnt.TotalVatAmount
                    .txtVATAmount.Text = oHeaderEnt.TotalVatAmount
                    .txtAddVATAmount.Text = oHeaderEnt.TotalAddVatAmount
                    .txtDiscountAmount.Text = Format(oHeaderEnt.DiscountAmount, "#0.00")
                    .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                    '.txtVATPercentage.Text = Format(oHeaderEnt.VATPercentage, "#0.00")
                    '.txtVATAmount.Text = Format(oHeaderEnt.VATAmount, "#0.00")
                    '.txtAddVATPercentage.Text = Format(oHeaderEnt.AddVATPercentage, "#0.00")
                    '.txtAddVATAmount.Text = Format(oHeaderEnt.AdditionalVAT, "#0.00")
                    .txtCSTPercentage.Text = Format(oHeaderEnt.CSTPercentage, "#0.00")
                    .txtCSTAmount.Text = Format(oHeaderEnt.CSTAmount, "#0.00")
                    .txtDiscountPercentage.Text = Math.Round(100 * Val(txtDiscountAmount.Text) / Val(txtGrossAmount.Text), 0)
                    .txtReturnCharges.Text = Format(oHeaderEnt.ReturnCharges, "#0.00")
                    .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")
                    .txtRoundOffAmount.Text = Format(oHeaderEnt.RoundOffAmount, "#0.00")

                    'Get Detail Records For Sales Items
                    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                        dtbSalesReturnDetail = oDetailData.SelectAllRecord(oHeaderEnt.Code)
                    Else
                        dtbSalesReturnDetail = oDetailData.SelectAllRecordWithIllegal(oHeaderEnt.Code)
                    End If

                    If dtbSalesReturnDetail.Rows.Count > 0 Then

                        dgSalesReturn.RowCount = 0
                        dgSalesReturn.Rows.Clear()
                        dgSalesReturn.Rows.Add(dtbSalesReturnDetail.Rows.Count)

                        For intSalesDetail = 0 To dtbSalesReturnDetail.Rows.Count - 1

                            dgSalesReturn.Item(Cons_Grid_Detail_RowStatus, intSalesDetail).Value = intSalesDetail + 1
                            dgSalesReturn.Item(Cons_Grid_Detail_Code, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("Code")
                            dgSalesReturn.Item(Cons_Grid_Detail_HeaderCode, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("HeaderCode")
                            dgSalesReturn.Item(Cons_Grid_Detail_TagItemCode, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("TagItemCode")
                            dgSalesReturn.Item(Cons_Grid_Detail_BarCode, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("BarCode")
                            dgSalesReturn.Item(Cons_Grid_Detail_ItemName, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("ItemName")
                            dgSalesReturn.Item(Cons_Grid_Detail_Quantity, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("Quantity")
                            dgSalesReturn.Item(Cons_Grid_Detail_UOM, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("UOMName")
                            dgSalesReturn.Item(Cons_Grid_Detail_PCs, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("Quantity")
                            dgSalesReturn.Item(Cons_Grid_Detail_Rate, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("Rate")
                            dgSalesReturn.Item(Cons_Grid_Detail_LessPercentage, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("LessPercentage")
                            dgSalesReturn.Item(Cons_Grid_Detail_LessAmount, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("LessAmount")
                            dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("NetRate")
                            dgSalesReturn.Item(Cons_Grid_Detail_AddCharges, intSalesDetail).Value = 0
                            dgSalesReturn.Item(Cons_Grid_Detail_VATPercentage, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("VATPercentage")
                            dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("VATAmount")
                            dgSalesReturn.Item(Cons_Grid_Detail_AddVATPercentage, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("AddVATPercentage")
                            dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("AddVATAmount")
                            dgSalesReturn.Item(Cons_Grid_Detail_Amount, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("Amount")
                            dgSalesReturn.Item(Cons_Grid_Detail_ProfitAmount, intSalesDetail).Value = 0
                            dgSalesReturn.Item(Cons_Grid_Detail_ItemNotesCode, intSalesDetail).Value = 0
                            dgSalesReturn.Item(Cons_Grid_Detail_QuantityDescription, intSalesDetail).Value = ""
                            dgSalesReturn.Item(Cons_Grid_Detail_OrigionalQuantity, intSalesDetail).Value = 0
                            dgSalesReturn.Item(Cons_Grid_Detail_StockType, intSalesDetail).Value = dtbSalesReturnDetail.Rows(intSalesDetail)("StockType")

                        Next

                    End If

                End With

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Validate Data "

    Private Function ValidateData() As Boolean

        Dim RetVal As Boolean = True

        Dim btyLoop As Byte
        If txtCustomer.Text = "" Then
            txtCustomer.Tag = 0
        End If
        If txtSalesBillNo.Text = "" Then
            txtSalesBillNo.Tag = 0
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

        If Val(txtNetBillAmount.Text) = 0 Then
            RetVal = False
            Call MsgBox("Invalid Net Bill Amount")
            Return RetVal
        End If

        'If Me.dgSalesReturn.RowCount = 0 Then
        '    RetVal = False
        '    Call MsgBox("Sales Return Detail Entry Not Found")
        '    Return RetVal
        'End If

        intSalesReturnLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesAccount, cmbCompany.SelectedValue)

        If intSalesReturnLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Sales Return Account...!")
            Return RetVal
        End If

        intCashLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, cmbCompany.SelectedValue)
        intCardLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CardSalesAccount, cmbCompany.SelectedValue)
        intVATLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesVATAccount, cmbCompany.SelectedValue)
        intAddVATLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesAddVATAccount, cmbCompany.SelectedValue)
        intDiscountLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.DiscountAccount, cmbCompany.SelectedValue)

        bolLegalItemExist = False
        bolIllegalItemExist = False

        If dgSalesReturn.Rows.Count > 0 Then

            For btyLoop = 0 To dgSalesReturn.Rows.Count - 1
                If dgSalesReturn.Item(Cons_Grid_Detail_StockType, btyLoop).Value = CONST_ENTRYTYPE_ILLEGAL Then
                    If Not bolIllegalItemExist Then
                        bolIllegalItemExist = True
                    End If
                Else
                    If Not bolLegalItemExist Then
                        bolLegalItemExist = True
                    End If
                End If
            Next

        End If

        Return RetVal

    End Function


    Private Sub PrintSalesBill()
        Dim ShowViewer As New frmReportViewer

        Try

            dtbReportData = oHeaderData.PrintBill(intSelectedCode, btyEntryType)

            If dtbReportData IsNot Nothing Then

                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then

                    Dim report As LocalReport = New LocalReport()

                    report.ReportPath = ObjInfoCtl.ReportPath & "SalesReturn.rdlc"
                    report.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesReturn_Print", dtbReportData))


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
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "SalesReturn.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "SalesReturn.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "SalesReturn.rdlc"
                    End If
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "SalesReturn.rdlc"
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesReturn_Print", dtbReportData))
                    ShowViewer.Show()
                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "SalesReturn.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "SalesReturn.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "SalesReturn.rdlc"
            End If
            'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "SalesReturn.rdlc"
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))
            ShowViewer.Show()
        End Try
    End Sub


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
#End Region

#Region "Toolbar Button Events"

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

        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            bolEditRecord = True
            bolAddRecord = False
            SetToolBarButton(frmMode.Edit)
            Call GetRecordDetail(intSelectedCode)
            TabControlMain.SelectTab(0)

        End If
    End Sub
#End Region

#Region " Delete Click "
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

        Dim objDBError As New DBError

        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(Cons_Grid_Search_DocumentNo, dgSearch.CurrentRow.Index).Value

            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                objDBError = oHeaderData.DeleteRecord(intSelectedCode, btyEntryType)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    Call LoadDataInGrid()
                End If

            End If
        End If


    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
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

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If NewSaveData() Then

            If MsgBox("Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                'PrintSalesBillFirstTime()
                btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                PrintSalesBill()
                btyEntryType = CONST_ENTRYTYPE_LEGAL

                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()


                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False

            Else
                If TabControlMain.SelectedTab.TabIndex = 0 Then
                    Call ResetHeaderControl()
                    Call ResetDetailControl()


                    txtBarCode.Focus()
                    SetToolBarButton(frmMode.Add)
                End If

                bolAddRecord = True
                bolEditRecord = False
            End If
        End If

    End Sub

    Public Function NewSaveData() As Boolean
        If ValidateData() Then

            Try

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    If Not SaveLegalBill() Then
                        Return False
                    End If
                Else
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

    Private Function SaveLegalBill() As Boolean
        Dim objDBError As New DBError

        Try

            If bolAddRecord Then
                Call GetDefaultVoucherTypeDetail()
            End If

            With oHeaderEnt

                .CompanyCode = cmbCompany.SelectedValue
                .CustomerCityCode = 0
                .CustomerCode = CInt(txtCustomer.Tag)
                .DiscountAmount = CDbl(txtDiscountAmount.Text)
                .DocumentDate = CDate(dtpBillDate.Text)
                .DocumentNo = strDocumentNo
                .DocumentNoPrefix = DocumentNoPrefix
                .DocumentNoSufix = DocumentNoSufix
                .GrossAmount = CDbl(txtGrossAmount.Text)
                .NetAmount = CDbl(txtNetBillAmount.Text)
                .Notes = CStr(txtNotes.Text)
                .ReturnCharges = CDbl(txtReturnCharges.Text)
                .TotalAddVatAmount = dblTotalAddVATAmount
                .TotalVatAmount = dblTotalVATAmount
                .UserCode = ObjInfoCtl.UserCode
                .VoucherTypeCode = intVoucherType
                .YearCode = ObjInfoCtl.YearCode
                .RoundOffAmount = CDbl(txtRoundOffAmount.Text)
                .SalesType = cmbSalesType.SelectedIndex
                .VATPercentage = txtVATPercentage.Text
                .AddVATPercentage = txtAddVATPercentage.Text
                .CSTPercentage = txtCSTPercentage.Text
                .CSTAmount = txtCSTAmount.Text 
            End With

            If bolAddRecord Then

                objDBError = oHeaderData.InsertRecord(oHeaderEnt, _
                                                      intSalesReturnLedgerAccount, _
                                                      intCashLedgerAccount, _
                                                      intCardLedgerAccount, _
                                                      intVATLedgerAccount, _
                                                      intAddVATLedgerAccount, _
                                                      intDiscountLedgerAccount)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                    Exit Function

                Else

                    intSelectedCode = objDBError.ReturnCode

                    For IntX As Integer = 0 To dgSalesReturn.Rows.Count - 1


                        If dgSalesReturn.Item(Cons_Grid_Detail_StockType, IntX).Value = CONST_ENTRYTYPE_LEGAL Then
                            With oDetailEnt
                                .AddVATAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
                                .AddVATPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
                                .Amount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Amount, IntX).Value)
                                .HeaderCode = intSelectedCode
                                .Pcs = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_PCs, IntX).Value)
                                .Quantity = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                                .Rate = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Rate, IntX).Value)
                                .SalesCode = CInt(dgSalesReturn.Item(Cons_Grid_Detail_SalesHeaderCode, IntX).Value)
                                .TagItemCode = CInt(dgSalesReturn.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                                .VATAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, IntX).Value)
                                .VATPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATPercentage, IntX).Value)
                                .NetRate = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_NetRate, IntX).Value)
                                .LessPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_LessPercentage, IntX).Value)
                                .LessAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_LessAmount, IntX).Value)
                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt)

                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Return False
                                Exit Function
                            End If
                        End If
                    Next
                End If

                Return True

            Else 'Edit Case

                objDBError = oHeaderData.UpdateRecord(oHeaderEnt, _
                                                     intSalesReturnLedgerAccount, _
                                                     intCashLedgerAccount, _
                                                     intCardLedgerAccount, _
                                                     intVATLedgerAccount, _
                                                     intAddVATLedgerAccount, _
                                                     intDiscountLedgerAccount)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                    Exit Function
                Else
                    Return True
                End If

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

    Private Function SaveIllegalBill() As Boolean
        Dim objDBError As New DBError

        Try


            If bolAddRecord Then
                Call GetIlegalVoucherTypeDetail()
            End If

            With oHeaderEnt

                .CompanyCode = cmbCompany.SelectedValue
                .CustomerCityCode = 0
                .CustomerCode = CInt(txtCustomer.Tag)
                .DiscountAmount = txtDiscountAmount.Text
                .DocumentDate = CDate(dtpBillDate.Text)
                .DocumentNo = strDocumentNo
                .DocumentNoPrefix = DocumentNoPrefix
                .DocumentNoSufix = DocumentNoSufix
                .GrossAmount = CDbl(txtGrossAmount.Text)
                .NetAmount = CDbl(txtNetBillAmount.Text)
                .Notes = CStr(txtNotes.Text)
                .ReturnCharges = CDbl(txtReturnCharges.Text)
                .TotalAddVatAmount = dblTotalAddVATAmount
                .TotalVatAmount = dblTotalVATAmount
                .UserCode = ObjInfoCtl.UserCode
                .VoucherTypeCode = intVoucherType
                .YearCode = ObjInfoCtl.YearCode
                .RoundOffAmount = CDbl(txtRoundOffAmount.Text)
                .SalesType = cmbSalesType.SelectedIndex

            End With

            If bolAddRecord Then

                objDBError = oHeaderData.InsertIllegalRecord(intSelectedCode, _
                                                             oHeaderEnt, _
                                                             intSalesReturnLedgerAccount, _
                                                             intCashLedgerAccount, _
                                                             intCardLedgerAccount, _
                                                             intDiscountLedgerAccount)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                    Exit Function
                Else

                    intSelectedCode = objDBError.ReturnCode

                    For IntX As Integer = 0 To dgSalesReturn.Rows.Count - 1


                        If dgSalesReturn.Item(Cons_Grid_Detail_StockType, IntX).Value = CONST_ENTRYTYPE_ILLEGAL Then
                            With oDetailEnt
                                .AddVATAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, IntX).Value)
                                .AddVATPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATPercentage, IntX).Value)
                                .Amount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Amount, IntX).Value)
                                .HeaderCode = intSelectedCode
                                .Pcs = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_PCs, IntX).Value)
                                .Quantity = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                                .Rate = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Rate, IntX).Value)
                                .SalesCode = CInt(dgSalesReturn.Item(Cons_Grid_Detail_SalesHeaderCode, IntX).Value)
                                .TagItemCode = CInt(dgSalesReturn.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                                .VATAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, IntX).Value)
                                .VATPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATPercentage, IntX).Value)
                                .NetRate = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_NetRate, IntX).Value)
                                .LessPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_LessPercentage, IntX).Value)
                                .LessAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_LessAmount, IntX).Value)
                            End With

                            objDBError = oDetailData.InsertIllegalRecord(oDetailEnt)

                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Return False
                                Exit Function
                            End If

                        End If
                    Next
                End If

                Return True

            Else 'Edit Case

                objDBError = oHeaderData.UpdateIllegalRecord(oHeaderEnt, _
                                                             intSalesReturnLedgerAccount, _
                                                             intCashLedgerAccount, _
                                                             intCardLedgerAccount, _
                                                             intDiscountLedgerAccount)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                    Exit Function
                Else
                    Return True
                End If

            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function
#End Region

#Region " Print Button Click "
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Call PrintSalesBill()
    End Sub
#End Region

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            If dgSearch.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)
            End If
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region "Search Tab"
    Private Sub LoadDataInGrid()
        Try
            dtbSalesReturnData = New DataTable

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbSalesReturnData = oHeaderData.SelectAllRecord(ObjInfoCtl.YearCode, ObjInfoCtl.CompanyCode)
            Else
                dtbSalesReturnData = oHeaderData.SelectAllRecordWithIllegal(ObjInfoCtl.YearCode)
            End If

            myDataView = New DataView(dtbSalesReturnData)

            dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbSalesReturnData.Columns("Code").ToString
            dgSearch.Columns(Cons_Grid_Search_Date).DataPropertyName = dtbSalesReturnData.Columns("DocumentDate").ToString
            dgSearch.Columns(Cons_Grid_Search_DocumentNo).DataPropertyName = dtbSalesReturnData.Columns("DocumentNo").ToString
            dgSearch.Columns(Cons_Grid_Search_CustomerName).DataPropertyName = dtbSalesReturnData.Columns("CustomerName").ToString
            dgSearch.Columns(Cons_Grid_Search_CustomerCity).DataPropertyName = dtbSalesReturnData.Columns("CustomerCityName").ToString
            dgSearch.Columns(Cons_Grid_Search_NetAmount).DataPropertyName = dtbSalesReturnData.Columns("NetAmount").ToString
            dgSearch.Columns(Cons_Grid_Search_UserName).DataPropertyName = dtbSalesReturnData.Columns("UserName").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ResetSearchControl()
        txtSearchBillNo.Enabled = True
        txtSearchCity.Enabled = True
        txtSearchCustomer.Enabled = True
        txtSearchDate.Enabled = True
        txtSearchNetAmount.Enabled = True

        txtSearchBillNo.Text = ""
        txtSearchCity.Text = ""
        txtSearchCustomer.Text = ""
        txtSearchDate.Text = ""
        txtSearchNetAmount.Text = ""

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

#Region " Calculate Net Bill Amount "

    Private Sub CalculateNetBillAmount(ByVal bolByItemDetail As Boolean)
        Dim dblActualAmount As Double
        Dim dblNetBillAmount As Double
        Dim dblVATAmount As Double
        Dim dblAddVATAmount As Double
        Dim dblVatPer As Double
        Dim dblTotalCSTAmount As Double = 0
        Dim intI As Integer
        If bolByItemDetail = True Then
            For intI = 0 To dgSalesReturn.Rows.Count - 1
                dgSalesReturn.Item(Cons_Grid_Detail_RowStatus, intI).Value = intI + 1
                dblVATAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                dblAddVATAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intI).Value)
                dblVatPer = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATPercentage, intI).Value)
                ' dblTotalCSTAmount -= CDbl(dgSalesReturn.Item(Cons_Grid_Detail_CSTAmount, intI).Value)
            Next
            txtVATPercentage.Text = dblVatPer
            txtAddVATPercentage.Text = dblVatPer
            txtVATAmount.Text = Format(dblVATAmount, "#0.00")
            txtAddVATAmount.Text = Format(dblAddVATAmount, "#0.00")
            txtCSTAmount.Text = Format(dblTotalCSTAmount, "#0.00")
            dblActualAmount = Val(txtGrossAmount.Text) _
                                + Val(txtReturnCharges.Text) _
                               - Val(txtDiscountAmount.Text) + CDbl(txtVATAmount.Text) + CDbl(txtAddVATAmount.Text) + CDbl(IIf(txtCSTAmount.Text = "", 0, txtCSTAmount.Text))


            dblNetBillAmount = Math.Floor(dblActualAmount)

            txtRoundOffAmount.Text = Format(dblNetBillAmount - dblActualAmount, "#0.00")

            txtNetBillAmount.Text = Format(dblNetBillAmount, "#0.00")
            txtRoundOffAmount.Enabled = False 
        End If

    End Sub

#End Region

#Region " Detail Button Click Event "

#Region " Detail Delete Button "

    Private Sub btnDetailDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailDelete.Click

        Dim dbError As New Business.DBError

        Dim intSalesDetailCode As Integer
        Dim intSalesDetailItemCode As Integer
        Dim dblSalesDetailQuantity As Double

        Dim intI As Integer
        Dim intTotalPcs As Integer
        Dim dblGrossAmount As Double
        Dim dblVATAmount As Double
        Dim dblAddVATAmount As Double

        Try
            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                intSalesDetailCode = dgSalesReturn.Item(Cons_Grid_Detail_Code, dgSalesReturn.CurrentRow.Index).Value
                intSalesDetailItemCode = dgSalesReturn.Item(Cons_Grid_Detail_TagItemCode, dgSalesReturn.CurrentRow.Index).Value
                dblSalesDetailQuantity = dgSalesReturn.Item(Cons_Grid_Detail_Quantity, dgSalesReturn.CurrentRow.Index).Value

                dgSalesReturn.Rows.Remove(dgSalesReturn.CurrentRow)

                If bolEditRecord Then
                    If CByte(dgSalesReturn.Item(Cons_Grid_Detail_StockType, dgSalesReturn.CurrentRow.Index).Value) = CONST_ENTRYTYPE_LEGAL Then
                        dbError = oDetailData.DeleteSingleRecord(intSalesDetailCode, intSalesDetailItemCode, dblSalesDetailQuantity)
                    Else
                        dbError = oDetailData.DeleteSingleRecordIllegal(intSalesDetailCode, intSalesDetailItemCode, dblSalesDetailQuantity)
                    End If
                End If

                For intI = 0 To dgSalesReturn.Rows.Count - 1

                    dgSalesReturn.Item(Cons_Grid_Detail_RowStatus, intI).Value = intI + 1

                    dblGrossAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Amount, intI).Value)
                    dblVATAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                    dblAddVATAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intI).Value)

                    intTotalPcs += CInt(dgSalesReturn.Item(Cons_Grid_Detail_PCs, intI).Value)
                Next

                txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
                dblTotalVATAmount = Format(dblVATAmount, "#0.00")
                dblTotalAddVATAmount = Format(dblAddVATAmount, "#0.00")

                Call CalculateNetBillAmount(False)

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#End Region

    Private Sub txtDiscountAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscountAmount.LostFocus
        txtDiscountAmount.Text = Format(Val(txtDiscountAmount.Text), "#0.00")
        txtDiscountPercentage.Text = Math.Round(100 * Val(txtDiscountAmount.Text) / Val(txtGrossAmount.Text), 0)
        Call CalculateNetBillAmount(False)
    End Sub

    Private Sub txtReturnCharges_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReturnCharges.LostFocus
        txtReturnCharges.Text = Format(Val(txtReturnCharges.Text), "#0.00")
        Call CalculateNetBillAmount(False)
    End Sub


    Private Sub txtDiscountPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscountPercentage.LostFocus
        txtDiscountAmount.Text = Format(Math.Round(CDbl(txtGrossAmount.Text) * CDbl(txtDiscountPercentage.Text) * 0.01, 0), "#0.00")
        Call CalculateNetBillAmount(False)
    End Sub

#Region " Combo Selected Index Change "
    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If Not bolFormLoad Then
            Call GetDefaultVoucherTypeDetail()
        End If
    End Sub

    Private Sub cmbSalesType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbSalesType.SelectedIndexChanged
        'If Not bolFormLoad Then
        '    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
        '        Call GetDefaultVoucherTypeDetail()
        '    End If
        'End If
    End Sub

#End Region

    Private Sub dgSalesReturn_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSalesReturn.CellClick
        If e.ColumnIndex = Cons_Grid_Detail_RecordDelete Then
            Call btnDetailDelete_Click(sender, e)
        End If
    End Sub

    Private Sub dgSalesReturn_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSalesReturn.CellEndEdit

        Dim dblCalculateQuantity As Double
        Dim dblCalculateNetRate As Double
        Dim dblCalculateAmount As Double

        Dim intI As Integer
        Dim dblGrossAmount As Double
        Dim dblVATAmount As Double
        Dim dblAddVATAmount As Double
        Dim intTotalPcs As Double
        Dim intCurrentRowIndex As Integer

        Dim objDBError As New Business.DBError

        Try

            intCurrentRowIndex = dgSalesReturn.CurrentRow.Index

            dblCalculateQuantity = dgSalesReturn.Item(Cons_Grid_Detail_Quantity, intCurrentRowIndex).Value
            dblCalculateNetRate = dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intCurrentRowIndex).Value
            dblCalculateAmount = dgSalesReturn.Item(Cons_Grid_Detail_Quantity, intCurrentRowIndex).Value * dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intCurrentRowIndex).Value

            dgSalesReturn.Item(Cons_Grid_Detail_Quantity, intCurrentRowIndex).Value = Format(dblCalculateQuantity, "#0.00")
            dgSalesReturn.Item(Cons_Grid_Detail_PCs, intCurrentRowIndex).Value = Format(dblCalculateQuantity, "#0.00")
            dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intCurrentRowIndex).Value = Format(dblCalculateNetRate, "#0.00")
            dgSalesReturn.Item(Cons_Grid_Detail_Amount, intCurrentRowIndex).Value = Format(dblCalculateAmount, "#0.00")

            For intI = 0 To dgSalesReturn.Rows.Count - 1

                dblGrossAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Amount, intI).Value)
                dblVATAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intI).Value)
                dblAddVATAmount += CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intI).Value)

                intTotalPcs += CInt(dgSalesReturn.Item(Cons_Grid_Detail_PCs, intI).Value)
            Next

            If bolEditRecord Then

                With oDetailEnt
                    .AddVATAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATAmount, intCurrentRowIndex).Value)
                    .AddVATPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_AddVATPercentage, intCurrentRowIndex).Value)
                    .Amount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Amount, intCurrentRowIndex).Value)
                    .HeaderCode = intSelectedCode
                    .Quantity = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_Quantity, intCurrentRowIndex).Value)
                    .Pcs = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_PCs, intCurrentRowIndex).Value)
                    .Rate = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intCurrentRowIndex).Value)
                    .TagItemCode = CInt(dgSalesReturn.Item(Cons_Grid_Detail_TagItemCode, intCurrentRowIndex).Value)
                    .VATAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATAmount, intCurrentRowIndex).Value)
                    .VATPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_VATPercentage, intCurrentRowIndex).Value)
                    .LessPercentage = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_LessPercentage, intCurrentRowIndex).Value)
                    .LessAmount = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_LessAmount, intCurrentRowIndex).Value)
                    .NetRate = CDbl(dgSalesReturn.Item(Cons_Grid_Detail_NetRate, intCurrentRowIndex).Value)

                End With

                objDBError = oDetailData.UpdateRecord(oDetailEnt)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Return Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    objDBError = oHeaderData.DeleteRecord(intSelectedCode, btyEntryType)
                    Exit Sub
                End If


            End If

            txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
            dblTotalVATAmount = Format(dblVATAmount, "#0.00")
            dblTotalAddVATAmount = Format(dblAddVATAmount, "#0.00")

            Call CalculateNetBillAmount(False)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btnBillNoHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim dtbCustomerWiseBill As New DataTable
        Dim oSalesData As New Business.SalesHeader
        Try

            dtbCustomerWiseBill = oSalesData.GetCompanyWiseCustomerWiseSalesBill(cmbCompany.SelectedValue, txtCustomer.Tag)
            bolCustomerHelp = False
            bolTagItemHelp = False
            bolCustomerBillHelp = True


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchGrid.txtSearch.Text = ""
            SearchGrid.dtTable = dtbCustomerWiseBill
            SearchGrid.HelpField = "DocumentNo"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Customer Bill Help"

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub txtSalesBillNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSalesBillNo.KeyUp
        Dim dtbCustomerWiseBill As New DataTable
        Dim oSalesData As New Business.SalesHeader
        Try

            dtbCustomerWiseBill = oSalesData.GetCompanyWiseCustomerWiseSalesBill(cmbCompany.SelectedValue, txtCustomer.Tag)
            bolCustomerHelp = False
            bolTagItemHelp = False
            bolCustomerBillHelp = True


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchGrid.txtSearch.Text = ""
            SearchGrid.dtTable = dtbCustomerWiseBill
            SearchGrid.HelpField = "DocumentNo"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtSalesBillNo.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Customer Bill Help"

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBillNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchBillNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCustomer.TextChanged
        myDataView.RowFilter = "CustomerName LIKE '%" & txtSearchCustomer.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then
            If bolCustomerHelp Then
                'btnCustomerHelp.Focus()
                txtCustomer.Focus()
                txtCustomer.Tag = 0
                txtCustomer.Text = ""
                Exit Sub
            End If

            If bolTagItemHelp Then
                btnItemHelp.Focus()
                txtBarCode.Tag = 0
                txtBarCode.Text = ""
                Exit Sub
            End If

            If bolCustomerBillHelp Then
                'btnBillNoHelp.Focus()
                txtSalesBillNo.Focus()
                txtSalesBillNo.Tag = 0
                txtSalesBillNo.Text = ""

            End If



        End If

    End Sub

End Class