#Region " Imports "

Imports Business
Imports Entities
Imports System.Collections.Generic
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Drawing.Imaging
Imports System.Drawing.Printing

Imports System.Net
#End Region

Public Class frmtaxPurchaseReturn

    Inherits frmParent
    Dim _drillDownCode As Integer
    'Printing 
    Dim m_streams As IList(Of IO.Stream)
    Dim ps As Printing.PrinterSettings ' populated with a return from a PrintDialog
    Dim m_currentPageIndex As Integer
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
    Private Const Cons_Grid_Search_SupplierName As Byte = 3
    Private Const Cons_Grid_Search_SupplierCity As Byte = 4
    Private Const Cons_Grid_Search_NetAmount As Byte = 5
    Private Const Cons_Grid_Search_UserName As Byte = 6

#End Region

#Region " Constants Detail For Grid "

    Private Const Cons_Grid_Detail_RawStatus As Byte = 0
    Private Const Cons_Grid_Detail_SrNo As Byte = 1
    Private Const Cons_Grid_Detail_Code As Byte = 2
    Private Const Cons_Grid_Detail_HeaderCode As Byte = 3
    Private Const Cons_Grid_Detail_PurchaseHeaderCode As Byte = 4
    Private Const Cons_Grid_Detail_PurchaseDetailCode As Byte = 5
    Private Const Cons_Grid_Detail_ItemCode As Byte = 6
    Private Const Cons_Grid_Detail_TagItemCode As Byte = 7
    Private Const Cons_Grid_Detail_BarCode As Byte = 8
    Private Const Cons_Grid_Detail_ItemName As Byte = 9
    Private Const Cons_Grid_Detail_DesignNo As Byte = 10
    Private Const Cons_Grid_Detail_Size As Byte = 11
    Private Const Cons_Grid_Detail_Color As Byte = 12
    Private Const Cons_Grid_Detail_Quantity As Byte = 13
    Private Const Cons_Grid_Detail_Rate As Byte = 14
    Private Const Cons_Grid_Detail_Amount As Byte = 15
    Private Const Cons_Grid_Detail_MRP As Byte = 16
    Private Const Cons_Grid_Detail_VAT_Percentage As Byte = 17
    Private Const Cons_Grid_Detail_VAT_Amount As Byte = 18
    Private Const Cons_Grid_Detail_CST_Percentage As Byte = 19
    Private Const Cons_Grid_Detail_CST_Amount As Byte = 20
#End Region

#Region " Const For Help Grid "

    Private Const CONST_ITEMHELP_PURCHASEHEADERCODE As Byte = 0
    Private Const CONST_ITEMHELP_PURCHASEDETAILCODE As Byte = 1
    Private Const CONST_ITEMHELP_DOCUMENTNO As Byte = 2
    Private Const CONST_ITEMHELP_DATE As Byte = 3
    Private Const CONST_ITEMHELP_ITEMCODE As Byte = 4
    Private Const CONST_ITEMHELP_TAGITEMCODE As Byte = 5
    Private Const CONST_ITEMHELP_ITEMNAME As Byte = 6
    Private Const CONST_ITEMHELP_BARCODE As Byte = 7
    Private Const CONST_ITEMHELP_QUANTITY As Byte = 8
    Private Const CONST_ITEMHELP_NETRATE As Byte = 9
    Private Const CONST_ITEMHELP_CURRENTQUANTITY As Byte = 10
    Private Const CONST_ITEMHELP_DESIGNNO As Byte = 11
    Private Const CONST_ITEMHELP_SIZE As Byte = 12
    Private Const CONST_ITEMHELP_COLOR As Byte = 13

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oHeaderData As New Business.PurchaseReturnHeader
    Dim oHeaderEnt As New Entities.PurchaseReturnHeader

    Dim oDetailData As New Business.PurchaseReturnDetail
    Dim oDetailEnt As New Entities.PurchaseReturnDetail

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem

    Dim oPurchaseEnt As New Entities.PurchaseHeader
    Dim oPurchaseData As New Business.PurchaseHeader

    Dim oCompanyData As New Business.Company
    Dim oEntCompany As New Entities.Company

    Dim OCityData As New Business.City
    Dim OCityEnt As New Entities.City

    Dim OSupplierData As New Business.Supplier
    Dim OSupplierEnt As New Entities.Supplier

    Dim OUserData As New Business.User
    Dim oAccountSetup As New Business.AccountSetup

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
    Dim dtbTagItem As New DataTable
    Dim dtbUser As New DataTable
    Dim dtbCompany As New DataTable
    Dim dtbOnlyItem As New DataTable
    Dim dtbSearchCompany As New DataTable
    Dim dtbPurchaseData As New DataTable
    Dim dtbPurchaseReturnData As DataTable

    'Help Constants
    Dim bolSupplierHelp As Boolean = False
    Dim bolTagItemHelp As Boolean = False
    Dim bolCalculatedByUserHelp As Boolean = False
    Dim bolAuthorizedByUserHelp As Boolean = False
    Dim bolPurchaseHelp As Boolean = False
    Dim bolOnlyItemHelp As Boolean = False

    Dim bolFormLoad As Boolean = True

    Dim myDataView As DataView
    Dim intVoucherType As Integer

    'Ledger Posting
    Dim intPurchaseReturnLedgerAccount As Integer
    Dim intVATLedgerAccount As Integer
    Dim intAddVATLedgerAccount As Integer
    Dim intCSTLedgerAccount As Integer
    Dim intDiscountLedgerAccount As Integer

    Dim intPurchaseHeaderCode As Integer
    Dim intPurchaseDetailCode As Integer


    Dim dblItemQuantity As Double

    Dim oOnlyItemData As New Business.Item
    Dim oOnlytemEnt As New Entities.Item
    Dim btyEntryType As Byte

    Dim btyIsOutStateSupplier As Byte
    Dim bolPanelHideByEscape As Boolean = False

    Dim dblVATPercentage As Double
    Dim dblCSTPercentage As Double

    Dim dblVATAmount As Double

    Dim dblItemVATPercentage As Double
    Dim dblItemCSTPercentage As Double
    Dim intItemCode As Integer

    Dim dblTotalVATAmount As Double
    Dim dblTotalCSTAmount As Double

    Dim oTaxData As New Business.TaxDetail
    Dim oTaxEnt As New Entities.TaxDetail
    Dim dtbTax As New DataTable
    Dim OItemData As New Business.Item
    Dim oItemEnt As New Entities.Item

    Dim oUOMEnt As New Entities.UOM
    Dim oUOMData As New Business.UOM

    Dim oItemCategoryEnt As New Entities.ItemCategory
    Dim oItemCategoryData As New Business.ItemCategory

    Dim oItemCategoryTaxEnt As New Entities.ItemCategoryTaxDetail
    Dim oItemCategoryTaxData As New Business.ItemCategoryTaxDetail
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbSearchCompany = oCompanyData.SelectAllRecord()

            If dtbCompany.Rows.Count > 0 Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                End With

                With Me.cmbSearchCompany
                    .DataSource = dtbSearchCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                End With
            End If

            cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            cmbSearchCompany.SelectedValue = ObjInfoCtl.CompanyCode


            dtbUser = OUserData.SelectAllRecordForHelp()


            dtbOnlyItem = oOnlyItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbSupplier = OSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)


            Call GetVoucherTypeDetail()
            Call ResetHeaderControl()
            Call ResetDetailControl()
            Call LoadDataInGrid()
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


            'btnSupplierHelp.Focus()
            txtSupplier.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub frmSales_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Dim objDBError As New Business.DBError
        Try
            oDetailData.DeleteAllTempPurchaseReturnItemRecords(ObjInfoCtl.UserCode)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Temp Item Record Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Form Key Down Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F2 Then
            Call btnSave_Click(sender, e)

        ElseIf (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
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
            Me.BackColor = Drawing.Color.LightGray
            Me.tabTotal.BackColor = Drawing.Color.LightGray
            Me.tabEntry.BackColor = Drawing.Color.LightGray
            Me.tabSearch.BackColor = Drawing.Color.LightGray
            Me.pnlEntry.BackColor = Drawing.Color.LightGray
            Me.pnlSearch.BackColor = Drawing.Color.LightGray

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

            cmbCompany.Enabled = True
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode


            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call GetVoucherTypeDetail()

            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""
            .dtpBillDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .txtCalculatedBy.Tag = 0
            .txtCalculatedBy.Text = ""

            .txtAuthorizedBy.Tag = 0
            .txtAuthorizedBy.Text = ""

            'Detail Control
            .txtPurchaseBillNo.Tag = 0
            .txtPurchaseBillNo.Text = ""
            .txtItemName.Text = ""
            .txtAmount.Text = Format(0, "#0.00")
            .txtQuantity.Text = Format(0, "#0.00")
            .txtTotalPcs.Text = Format(0, "#0.00")
            .txtRate.Text = Format(0, "#0.00")
            .txtAmount.Text = Format(0, "#0.00")

            .txtDiscountPercentage.Text = Format(0, "#0.00")
            .txtDiscountAmount.Text = Format(0, "#0.00")
            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtAdditionalVATAmount.Text = Format(0, "#0.00")
            .txtVATAmount.Text = Format(0, "#0.00")
            .txtCSTAmount.Text = Format(0, "#0.00")
            dblTotalVATAmount = 0
            dblTotalCSTAmount = 0

            dblVATPercentage = oTaxData.SelectLatestTaxRate(TaxType.VAT, dtpBillDate.Text, ObjInfoCtl.CompanyCode)
            dblCSTPercentage = oTaxData.SelectLatestTaxRate(TaxType.CST, dtpBillDate.Text, ObjInfoCtl.CompanyCode)

            .txtNetBillAmount.Text = Format(0, "#0.00")

            .txtNotes.Text = ""

            .txtRoundOffAmount.Text = Format(0, "#0.00")

            .dgItemDetail.Rows.Clear()
            .dgItemDetail.RowCount = 0

            .txtReferenceNo.Text = ""

            intSelectedCode = 0

        End With
    End Sub

#End Region

#Region " Reset Detail Control "

    Private Sub ResetDetailControl()
        With Me
            .txtBarCode.Text = ""
            .txtItemName.Text = ""
            .txtItemName.Tag = 0
            .txtColor.Text = ""
            .txtSize.Text = ""
            .txtDesignNo.Text = ""
            .txtQuantity.Text = Format(0, "#0.00")
            .txtRate.Text = Format(0, "#0.00")
            .txtAmount.Text = Format(0, "#0.00")
            .lblTagPrice.Text = 0
            intItemCode = 0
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

    Private Sub GetVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then

                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_PURCHASE_RETURN)
                intVoucherType = CONST_VOUCHERTYPE_PURCHASE_RETURN

            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_PURCHASE_RETURN_ILLEGAL)
                intVoucherType = CONST_VOUCHERTYPE_PURCHASE_RETURN_ILLEGAL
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
                    strDocumentNo = Format(CInt(oHeaderData.SelectMaxBillNo(cmbCompany.SelectedValue, ObjInfoCtl.YearCode)), strDocumentNoFormat)
                Else
                    strDocumentNo = Format(Now(), "ddMMHHmm")
                End If

                lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim


            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", "Purchase Return VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub btnSupplierHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


        If dtbSupplier.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolSupplierHelp = True
            bolTagItemHelp = False
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = False

            SearchGrid.dtTable = dtbSupplier

            SearchGrid.HelpField = "SupplierName"

            SearchGrid.LoadDataTableData = True
            SearchGrid.txtSearch.Text = ""

            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        Else
            Call MsgBox("No Records Found for Supplier...!!!")
            Exit Sub
        End If
    End Sub
    Private Sub txtSupplier_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSupplier.KeyUp
        If e.KeyCode <> Keys.Tab And txtSupplier.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolSupplierHelp = True
            bolTagItemHelp = False
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = False

            SearchGrid.dtTable = dtbSupplier
            SearchGrid.HelpField = "SupplierName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtSupplier.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"
        End If
    End Sub

    Private Sub btnPurchaseBillHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        dtbPurchaseData = oPurchaseData.GetCompanyWiseSupplierWisePurchaseBill(cmbCompany.SelectedValue, txtSupplier.Tag, btyEntryType)

        If dtbPurchaseData.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolSupplierHelp = False
            bolTagItemHelp = False
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = True

            SearchGrid.txtSearch.Text = ""
            SearchGrid.dtTable = dtbPurchaseData
            SearchGrid.HelpField = "DocumentNo"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Purchase Bill Help"

        Else
            Call MsgBox("No Records Found for Purchase Bill...!!!")
            Exit Sub
        End If
    End Sub
    Private Sub txtPurchaseBillNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPurchaseBillNo.KeyUp
        dtbPurchaseData = oPurchaseData.GetCompanyWiseSupplierWisePurchaseBill(cmbCompany.SelectedValue, txtSupplier.Tag, btyEntryType)
        If e.KeyCode <> Keys.Tab And txtPurchaseBillNo.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolSupplierHelp = False
            bolTagItemHelp = False
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = True

            SearchGrid.dtTable = dtbPurchaseData
            SearchGrid.HelpField = "DocumentNo"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtPurchaseBillNo.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Purchase Bill Help"
            lblInstruction.Text = ""
        End If
    End Sub

    Private Sub btnItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        'dtbTagItem = oTagItemData.SelectSupplierWisePurchaseItemHelp(cmbCompany.SelectedValue, txtPurchaseBillNo.Tag, txtSupplier.Tag)

        If dtbTagItem.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolSupplierHelp = False
            bolTagItemHelp = True
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = False

            SearchGrid.dtTable = dtbTagItem


            SearchGrid.HelpField = "ItemName"

            SearchGrid.LoadDataTableData = True

            SearchGrid.txtSearch.Text = ""

            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_PURCHASEHEADERCODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_PURCHASEDETAILCODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_TAGITEMCODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_ITEMCODE).Visible = False


            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Purchase Item Help"

        Else
            Call MsgBox("No Records Found for Purchase Item...!!!")
            Exit Sub
        End If
    End Sub

    Private Sub btnAuthorizedByUserHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If dtbUser.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolSupplierHelp = False
            bolTagItemHelp = False
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = True
            bolPurchaseHelp = False

            SearchGrid.dtTable = dtbUser


            SearchGrid.HelpField = "UserName"

            SearchGrid.LoadDataTableData = True
            SearchGrid.txtSearch.Text = ""

            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Created By User Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"
        Else
            Call MsgBox("No Records Found for User...!!!")
            Exit Sub
        End If
    End Sub
    Private Sub txtAuthorizedBy_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAuthorizedBy.KeyUp
        If e.KeyCode <> Keys.Tab And txtAuthorizedBy.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolSupplierHelp = False
            bolTagItemHelp = False
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = True
            bolPurchaseHelp = False

            SearchGrid.dtTable = dtbUser
            SearchGrid.HelpField = "UserName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtAuthorizedBy.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Created By User Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"
        End If
    End Sub

    Private Sub btnCalculatedByUserHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If dtbUser.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()



            bolSupplierHelp = False
            bolTagItemHelp = False
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = True
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = False

            SearchGrid.txtSearch.Text = ""

            SearchGrid.dtTable = dtbUser


            SearchGrid.HelpField = "UserName"


            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Created By User Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"
        Else
            Call MsgBox("No Records Found for User...!!!")
            Exit Sub
        End If
    End Sub
    Private Sub txtCalculatedBy_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCalculatedBy.KeyUp
        If e.KeyCode <> Keys.Tab And txtCalculatedBy.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolSupplierHelp = False
            bolTagItemHelp = False
            bolOnlyItemHelp = False
            bolCalculatedByUserHelp = True
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = False

            SearchGrid.dtTable = dtbUser
            SearchGrid.HelpField = "UserName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtCalculatedBy.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Created By User Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"
        End If
    End Sub

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click

        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()

        If bolPurchaseHelp Then
            txtPurchaseBillNo.Tag = 0
            txtPurchaseBillNo.Text = ""
            'btnPurchaseBillHelp.Focus()
            txtPurchaseBillNo.Focus()
            Exit Sub
        End If

        If bolAuthorizedByUserHelp Then
            txtAuthorizedBy.Tag = 0
            txtAuthorizedBy.Text = ""
            'btnAuthorizedByUserHelp.Focus()
            txtAuthorizedBy.Focus()
            Exit Sub
        End If

        If bolCalculatedByUserHelp Then
            txtCalculatedBy.Tag = 0
            txtCalculatedBy.Text = ""
            'btnCalculatedByUserHelp.Focus()
            txtCalculatedBy.Focus()
            Exit Sub
        End If


        If bolSupplierHelp Then
            txtSupplier.Tag = 0
            txtSupplier.Text = ""
            'btnSupplierHelp.Focus()
            txtSupplier.Focus()
            Exit Sub
        End If

        If bolTagItemHelp Then
            txtItemName.Tag = 0
            txtItemName.Text = ""
            txtItemName.Focus()
            Exit Sub
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click

        'Dim dblGrossAmount As Double
        'Dim intI As Integer
        Dim objDBError As New Business.DBError
        'Dim intTotalPcs As Integer

        If bolSupplierHelp Then

            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)
            OSupplierEnt = OSupplierData.SelectSingleRecord(txtSupplier.Tag)

            If OSupplierEnt IsNot Nothing Then

                'txtDueDays.Text = OSupplierEnt.DueDays
                'dtpDueDate.Value = CDate(dtpBillDate.Text).AddDays(txtDueDays.Text)


                OCityEnt = OCityData.SelectSingleRecord(OSupplierEnt.CityCode)
                If OCityEnt IsNot Nothing Then
                    If OCityEnt.StateCode = ObjInfoCtl.CompanyStateCode Then
                        btyIsOutStateSupplier = CONST_NO
                    Else
                        btyIsOutStateSupplier = CONST_YES
                    End If
                Else
                    OCityEnt = New Entities.City
                    btyIsOutStateSupplier = CONST_NO
                End If
            End If
            dtbTagItem = oTagItemData.SelectSupplierWisePurchaseItemHelp(cmbCompany.SelectedValue, txtPurchaseBillNo.Tag, txtSupplier.Tag, btyEntryType)

            'btnPurchaseBillHelp.Focus()
            txtPurchaseBillNo.Focus()
            lblInstruction.Text = ""

        ElseIf bolPurchaseHelp Then

            txtPurchaseBillNo.Tag = r(0)
            txtPurchaseBillNo.Text = r(3)

            dtbTagItem = oTagItemData.SelectSupplierWisePurchaseItemHelp(cmbCompany.SelectedValue, txtPurchaseBillNo.Tag, txtSupplier.Tag, btyEntryType)


        ElseIf bolTagItemHelp Then

            txtItemName.Tag = r(CONST_ITEMHELP_TAGITEMCODE)
            txtItemName.Text = r(CONST_ITEMHELP_ITEMNAME)

            txtBarCode.Text = r(CONST_ITEMHELP_BARCODE)
            txtSize.Text = r(CONST_ITEMHELP_SIZE)
            txtDesignNo.Text = r(CONST_ITEMHELP_DESIGNNO)
            txtColor.Text = r(CONST_ITEMHELP_COLOR)
            dblItemQuantity = r(CONST_ITEMHELP_CURRENTQUANTITY)
            txtQuantity.Text = dblItemQuantity
            txtRate.Text = Format(CDbl(r(CONST_ITEMHELP_NETRATE)), "#0.00")
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
            txtQuantity.Focus()

            intPurchaseHeaderCode = r(CONST_ITEMHELP_PURCHASEHEADERCODE)
            intPurchaseDetailCode = r(CONST_ITEMHELP_PURCHASEDETAILCODE)

            oTagItemEnt = oTagItemData.SelectSingleRecord(txtItemName.Tag)
            If oTagItemEnt IsNot Nothing Then
                lblTagPrice.Text = oTagItemEnt.TagPrice
                intItemCode = oTagItemEnt.ItemCode
            Else
                lblTagPrice.Text = 0
            End If
            oItemEnt = OItemData.SelectSingleRecord(intItemCode)

            If oItemEnt IsNot Nothing Then
                oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                If oItemCategoryEnt IsNot Nothing Then


                    'Tax Detail
                    If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                        If btyIsOutStateSupplier = CONST_NO Then
                            dblItemVATPercentage = oItemCategoryTaxData.GetAsOnDateTaxRate(TaxType.VAT, oItemEnt.ItemCategoryCode, dtpBillDate.Text)
                            dblItemCSTPercentage = 0
                        Else
                            dblItemVATPercentage = 0
                            dblItemCSTPercentage = oItemCategoryTaxData.GetAsOnDateTaxRate(3, oItemEnt.ItemCategoryCode, dtpBillDate.Text)
                        End If
                    Else
                        dblItemVATPercentage = 0
                        dblItemCSTPercentage = 0
                    End If
                End If
            End If
        ElseIf bolOnlyItemHelp Then
            txtItemName.Tag = r(0)
            txtItemName.Text = r(1)
            txtQuantity.Focus()

            intItemCode = r(0)

        ElseIf bolCalculatedByUserHelp Then

            txtCalculatedBy.Text = r(1)
            txtCalculatedBy.Tag = r(0)
            lblInstruction.Text = ""
            'btnAuthorizedByUserHelp.Focus()
            txtAuthorizedBy.Focus()

        ElseIf bolAuthorizedByUserHelp Then

            txtAuthorizedBy.Text = r(1)
            txtAuthorizedBy.Tag = r(0)
            lblInstruction.Text = ""
            txtNotes.Focus()

        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbPurchaseReturnDetail As New DataTable
        Dim intPurchaseReturnDetail As Integer

        Dim dviewSupplier As New DataView(dtbSupplier)
        Dim dviewTagItem As New DataView(dtbTagItem)
        Dim dviewUser As New DataView(dtbUser)
        Dim intTotalPcs As Double

        Try

            oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)

            With Me

                .txtSupplier.Tag = oHeaderEnt.SupplierCode
                OSupplierEnt = OSupplierData.SelectSingleRecord(txtSupplier.Tag)

                dviewSupplier.RowFilter = "SupplierCode = " & oHeaderEnt.SupplierCode
                If dviewSupplier.Count > 0 Then
                    txtSupplier.Text = dviewSupplier.Item(0)(1)
                Else
                    txtSupplier.Text = ""
                End If

                .dtpBillDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                .lblDocumentNo.Text = oHeaderEnt.DocumentNoPrefix & oHeaderEnt.DocumentNo
                strDocumentNo = oHeaderEnt.DocumentNo

                .txtPurchaseBillNo.Text = oHeaderEnt.DocumentNoSufix
                .txtCalculatedBy.Tag = oHeaderEnt.CalculatedBy
                dviewUser.RowFilter = "UserCode = " & oHeaderEnt.CalculatedBy
                If dviewUser.Count > 0 Then
                    txtCalculatedBy.Text = dviewUser.Item(0)(1)
                Else
                    txtCalculatedBy.Text = ""

                End If

                .txtAuthorizedBy.Tag = oHeaderEnt.AuthorizedBy

                dviewUser.RowFilter = "UserCode = " & oHeaderEnt.AuthorizedBy
                If dviewUser.Count > 0 Then
                    txtAuthorizedBy.Text = dviewUser.Item(0)(1)
                Else
                    txtAuthorizedBy.Text = ""
                End If

                .txtNotes.Text = oHeaderEnt.Notes
                .txtReferenceNo.Text = oHeaderEnt.ReferenceNo
                'Bill Summary Region

                .txtAdditionalVATAmount.Text = Format(oHeaderEnt.TotalAddVatAmount, "#0.00")
                .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")
                .txtRoundOffAmount.Text = Format(0, "#0.00")
                .txtVATAmount.Text = Format(oHeaderEnt.TotalVatAmount, "#0.00")
                .txtCSTAmount.Text = Format(oHeaderEnt.TotalCSTAmount, "#0.00")
                .txtDiscountPercentage.Text = Format(oHeaderEnt.DiscountPercentage, "#0.00")
                .txtDiscountAmount.Text = Format(oHeaderEnt.DiscountAmount, "#0.00")


                dtbPurchaseReturnDetail = oDetailData.SelectAllRecord(oHeaderEnt.Code)

                If dtbPurchaseReturnDetail.Rows.Count > 0 Then

                    dgItemDetail.Rows.Clear()
                    dgItemDetail.Rows.Add(dtbPurchaseReturnDetail.Rows.Count)

                    For intPurchaseReturnDetail = 0 To dtbPurchaseReturnDetail.Rows.Count - 1

                        dgItemDetail.Item(Cons_Grid_Detail_RawStatus, intPurchaseReturnDetail).Value = GridRowStatus.Ideal
                        dgItemDetail.Item(Cons_Grid_Detail_SrNo, intPurchaseReturnDetail).Value = intPurchaseReturnDetail + 1
                        dgItemDetail.Item(Cons_Grid_Detail_Code, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("Code")
                        dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("HeaderCode")
                        dgItemDetail.Item(Cons_Grid_Detail_PurchaseDetailCode, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("PurchaseDetailCode")
                        dgItemDetail.Item(Cons_Grid_Detail_PurchaseHeaderCode, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("PurchaseHeaderCode")
                        dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("ItemCode")
                        dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("TagItemCode")
                        dgItemDetail.Item(Cons_Grid_Detail_BarCode, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("BarCode")
                        dgItemDetail.Item(Cons_Grid_Detail_ItemName, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("ItemName")
                        dgItemDetail.Item(Cons_Grid_Detail_DesignNo, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("DesignNo")
                        dgItemDetail.Item(Cons_Grid_Detail_Size, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("SizeName")
                        dgItemDetail.Item(Cons_Grid_Detail_Color, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("ColorName")
                        dgItemDetail.Item(Cons_Grid_Detail_Quantity, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("Quantity")
                        dgItemDetail.Item(Cons_Grid_Detail_Rate, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("Rate")
                        dgItemDetail.Item(Cons_Grid_Detail_Amount, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("Amount")
                        dgItemDetail.Item(Cons_Grid_Detail_MRP, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("MRP")
                        dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("GSTPercentage")
                        dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("GST")
                        dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("IGSTPercentage")
                        dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intPurchaseReturnDetail).Value = dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("IGST")
                        intTotalPcs += dtbPurchaseReturnDetail.Rows(intPurchaseReturnDetail)("Quantity")
                    Next

                    txtTotalPcs.Text = intTotalPcs

                    dtbTagItem = oTagItemData.SelectSupplierWisePurchaseItemHelp(cmbCompany.SelectedValue, txtPurchaseBillNo.Tag, txtSupplier.Tag, btyEntryType)

                    cmbCompany.Enabled = False

                End If

            End With

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Public Function SaveData() As Boolean

        If ValidateData() Then

            Dim objDBError As New DBError
            Dim IntX As Integer

            Try

                With oHeaderEnt
                    If bolAddRecord And btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                        Call GetVoucherTypeDetail()
                    End If

                    .AddVatPercentage = 0
                    .AuthorizedBy = CInt(txtAuthorizedBy.Tag)
                    .CalculatedBy = CInt(txtCalculatedBy.Tag)
                    .CompanyCode = cmbCompany.SelectedValue
                    .CSTPercentage = 0
                    .DiscountPercentage = CDbl(txtDiscountPercentage.Text)
                    .DiscountAmount = CDbl(txtDiscountAmount.Text)
                    .DocumentDate = CDate(dtpBillDate.Text)
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = CStr(txtPurchaseBillNo.Text)
                    .GrossAmount = CDbl(txtGrossAmount.Text)
                    .RoundOffAmount = CDbl(txtRoundOffAmount.Text)
                    .NetAmount = CDbl(txtNetBillAmount.Text)
                    .Notes = CStr(txtNotes.Text)
                    .PurchaseHeaderCode = txtPurchaseBillNo.Tag
                    .SupplierCode = CInt(txtSupplier.Tag)
                    .TotalAddVatAmount = CDbl(txtAdditionalVATAmount.Text)
                    .TotalVatAmount = CDbl(txtVATAmount.Text)
                    .TotalCSTAmount = txtCSTAmount.Text
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode
                    .VatPercentage = 0
                    .ReferenceNo = txtReferenceNo.Text
                End With

                If bolAddRecord Then

                    objDBError = oHeaderData.InsertRecord(oHeaderEnt, intPurchaseReturnLedgerAccount, _
                                                          intVATLedgerAccount, _
                                                          intAddVATLedgerAccount, _
                                                          intCSTLedgerAccount, _
                                                          intDiscountLedgerAccount, _
                                                          btyEntryType)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                        Exit Function

                    Else

                        intSelectedCode = objDBError.ReturnCode

                        For IntX = 0 To dgItemDetail.Rows.Count - 1
                            With oDetailEnt
                                .Amount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Amount, IntX).Value)
                                .HeaderCode = intSelectedCode
                                .PurchaseDetailCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_PurchaseDetailCode, IntX).Value)
                                .PurchaseHeaderCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_PurchaseHeaderCode, IntX).Value)
                                .Quantity = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                                .Rate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, IntX).Value)
                                .TagItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, IntX).Value)
                                .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                                .GSTPer = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, IntX).Value)
                                .GSTAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, IntX).Value)
                                .IGSTPer = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, IntX).Value)
                                .IGSTAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, IntX).Value)
                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Return Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Return False
                                Exit Function

                            End If
                        Next


                        Return True

                    End If
                Else

                    objDBError = oHeaderData.UpdateRecord(oHeaderEnt, intPurchaseReturnLedgerAccount, intVATLedgerAccount, intAddVATLedgerAccount, intCSTLedgerAccount, intDiscountLedgerAccount, btyEntryType)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                        Exit Function
                    End If


                    Return True

                End If

                objDBError = oDetailData.DeleteAllTempPurchaseReturnItemRecords(ObjInfoCtl.UserCode)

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
            'btnSupplierHelp.Focus()
            txtSupplier.Focus()
            Return RetVal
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

        'If Me.dgItemDetail.RowCount = 0 Then
        '    RetVal = False
        '    Call MsgBox("Purchase Detail Entry Not Found")
        '    Return RetVal
        'End If

        intPurchaseReturnLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.PurchaseAccount, cmbCompany.SelectedValue)

        If intPurchaseReturnLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Purchase Return Account...!")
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
            Call MsgBox("Account Setup Not Set For Purchase CST Account...!")
            Return RetVal
        End If


        intDiscountLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.DiscountAccount, ObjInfoCtl.CompanyCode)
        If intDiscountLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Discount Account...!")
            Return RetVal
        End If

        Return RetVal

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


        If intSelectedCode Then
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


        If SaveData() Then

            If MsgBox("Do You Want To Print Purchase Return Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                Call btnPrint_Click(sender, e)
                SetToolBarButton(frmMode.Add)

                Call ResetHeaderControl()
                Call ResetDetailControl()

                bolAddRecord = True
                bolEditRecord = False

                Exit Sub
            Else
                SetToolBarButton(frmMode.Add)

                Call ResetHeaderControl()
                Call ResetDetailControl()

                bolAddRecord = True
                bolEditRecord = False
            End If

        End If


    End Sub
#End Region

#Region " Print Click"
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Call PrintSalesBill()

    End Sub

    Private Sub btnFinalPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    'Private Sub PrintEnvelope()
    '    Dim dtbReportData As New DataTable
    '    Dim OReportData As New Business.GetRecordSet
    '    Dim strSql As String

    '    Dim strEnvelopeHeading As String
    '    Dim strCustomerName As String
    '    Dim strAddress1 As String
    '    Dim strAddress2 As String
    '    Dim strCity As String
    '    Dim strContactNo As String
    '    Dim strNotes As String
    '    Dim strCompanyName As String
    '    Dim strCompanyAddress As String
    '    Dim btyOnBlankCover As Byte
    '    Dim strCompanyPhoneNo As String

    '    Try

    '        If rdoPrintBillEnglish.Checked Then

    '            strSql = "SELECT    mstCustomer.Name As CustomerName, " & _
    '                  "          mstCustomer.Address1 As Address1, " & _
    '                  "          mstCustomer.Address2 As Address2, " & _
    '                  "          mstCustomer.PinCode As PinCode, " & _
    '                  "          ISNULL(mstCity.Name,'') As CityName, " & _
    '                  "          ISNULL(mstTaluka.Name,'') As TalukaName, " & _
    '                  "          ISNULL(mstDistrict.Name,'') As DistrictName, " & _
    '                  "          ISNULL(mstState.Name,'') As StateName, " & _
    '                  "          mstCustomer.PhoneNo1 As PhoneNo, " & _
    '                  "          mstCustomer.MobileNo1 As MobileNo, " & _
    '                  "          mstCompany.Name As CompanyName, " & _
    '                  "          mstCompany.Address1 As CompanyAddress1, " & _
    '                  "          mstCompany.Address2 As CompanyAddress2, " & _
    '                  "          mstCompany.PhoneNo As CompanyPhoneNo, " & _
    '                  "          CompanyCity.Name As CompanyCityName, " & _
    '                  "          CompanyCity.STDCode As CompanyCitySTDCode, " & _
    '                  "          tranSalesReturnHeader.TransportCharges, " & _
    '                  "          ISNULL(mstTransport.Name,'') As TransportName, " & _
    '                  "          ISNULL(mstTransport.NameGujarati,'') As TransportNameGujarati, " & _
    '                  "          ISNULL(mstTransport.MobileNo,'') As TransportMobileNo, " & _
    '                  "          tranSalesReturnHeader.Parcels " & _
    '                  "FROM      tranSalesReturnHeader " & _
    '                  "          LEFT JOIN mstCustomer ON tranSalesReturnHeader.CustomerCode = mstCustomer.Code   " & _
    '                  "          LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
    '                  "          LEFT JOIN mstTaluka On mstCity.TalukaCode = mstTaluka.Code " & _
    '                  "          LEFT JOIN mstDistrict On mstTaluka.DistrictCode = mstDistrict.Code " & _
    '                  "          LEFT JOIN mstState On mstDistrict.StateCode = mstState.Code " & _
    '                  "          LEFT JOIN mstCompany On mstCompany.Code = tranSalesReturnHeader.CompanyCode " & _
    '                  "          LEFT JOIN mstCity CompanyCity On mstCompany.CityCode = CompanyCity.Code " & _
    '                  "          LEFT JOIN mstTransport On tranSalesReturnHeader.TransportCode = mstTransport.Code " & _
    '                  "WHERE     tranSalesReturnHeader.Code = " & intSelectedCode

    '        Else
    '            strSql = "SELECT    mstCustomer.NameGujarati As CustomerName, " & _
    '                     "          mstCustomer.Address1Gujarati As Address1, " & _
    '                     "          mstCustomer.Address2Gujarati As Address2, " & _
    '                     "          mstCustomer.PinCode As PinCode, " & _
    '                     "          ISNULL(mstCity.NameGujarati,'') As CityName, " & _
    '                     "          ISNULL(mstTaluka.NameGujarati,'') As TalukaName, " & _
    '                     "          ISNULL(mstDistrict.NameGujarati,'') As DistrictName, " & _
    '                     "          ISNULL(mstState.NameGujarati,'') As StateName, " & _
    '                     "          mstCustomer.PhoneNo1 As PhoneNo, " & _
    '                     "          mstCustomer.MobileNo1 As MobileNo, " & _
    '                     "          mstCompany.NameGujarati As CompanyName, " & _
    '                     "          mstCompany.Address1Gujarati As CompanyAddress1, " & _
    '                     "          mstCompany.Address2Gujarati As CompanyAddress2, " & _
    '                     "          mstCompany.PhoneNo As CompanyPhoneNo, " & _
    '                     "          CompanyCity.NameGujarati As CompanyCityName, " & _
    '                     "          CompanyCity.STDCode As CompanyCitySTDCode, " & _
    '                     "          ISNULL(mstTransport.Name,'') As TransportName, " & _
    '                     "          ISNULL(mstTransport.NameGujarati,'') As TransportNameGujarati, " & _
    '                     "          ISNULL(mstTransport.MobileNo,'') As TransportMobileNo, " & _
    '                     "          tranSalesReturnHeader.TransportCharges, " & _
    '                     "          tranSalesReturnHeader.Parcels " & _
    '                     "FROM      tranSalesReturnHeader " & _
    '                     "          LEFT JOIN mstCustomer ON tranSalesReturnHeader.CustomerCode = mstCustomer.Code " & _
    '                     "          LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
    '                     "          LEFT JOIN mstTaluka On mstCity.TalukaCode = mstTaluka.Code " & _
    '                     "          LEFT JOIN mstDistrict On mstTaluka.DistrictCode = mstDistrict.Code " & _
    '                     "          LEFT JOIN mstState On mstDistrict.StateCode = mstState.Code " & _
    '                     "          LEFT JOIN mstCompany On mstCompany.Code = tranSalesReturnHeader.CompanyCode " & _
    '                     "          LEFT JOIN mstTransport On tranSalesReturnHeader.TransportCode = mstTransport.Code " & _
    '                     "          LEFT JOIN mstCity CompanyCity On mstCompany.CityCode = CompanyCity.Code " & _
    '                     "WHERE     tranSalesReturnHeader.Code = " & intSelectedCode

    '        End If

    '        dtbReportData = OReportData.OpenRecordSet(strSql)

    '        If dtbReportData.Rows.Count > 0 Then
    '            If rdoPrintBillEnglish.Checked Then
    '                strEnvelopeHeading = dtbReportData.Rows(0)("CityName") & " ( T : " & dtbReportData.Rows(0)("TalukaName") & ") (D : " & dtbReportData.Rows(0)("DistrictName") & ")"
    '            Else
    '                strEnvelopeHeading = dtbReportData.Rows(0)("CityName") & " ( ta : " & dtbReportData.Rows(0)("TalukaName") & ") (> : " & dtbReportData.Rows(0)("DistrictName") & ")"
    '            End If

    '            strCustomerName = dtbReportData.Rows(0)("CustomerName")
    '            strAddress1 = dtbReportData.Rows(0)("Address1")
    '            strAddress2 = dtbReportData.Rows(0)("Address2")
    '            strCity = dtbReportData.Rows(0)("CityName") & " " & dtbReportData.Rows(0)("PinCode") & " " & dtbReportData.Rows(0)("StateName")
    '            strContactNo = IIf(dtbReportData.Rows(0)("PhoneNo") <> "", "(P) ", "") & dtbReportData.Rows(0)("PhoneNo") & IIf(dtbReportData.Rows(0)("MobileNo") <> "", " (M) ", "") & dtbReportData.Rows(0)("MobileNo")

    '            If rdoPrintBillEnglish.Checked Then
    '                If dtbReportData.Rows(0)("TransportCharges") <> 0 Then
    '                    strNotes = "Rent is Given. Parcels : " & dtbReportData.Rows(0)("Parcels") & " Rs. " & dtbReportData.Rows(0)("TransportCharges")

    '                Else
    '                    strNotes = "Parcels : " & dtbReportData.Rows(0)("Parcels")
    '                End If

    '                If chkEnvelopeOnBlank.Checked Then
    '                    strNotes = strNotes & " Transport : " & dtbReportData.Rows(0)("TransportName") & " Mob. No : " & dtbReportData.Rows(0)("TransportMobileNo")
    '                End If

    '            Else
    '                If dtbReportData.Rows(0)("TransportCharges") <> 0 Then
    '                    strNotes = "BaaDu Aapola Co.  pasa-la : " & dtbReportData.Rows(0)("Parcels") & ", $pIyaa : " & dtbReportData.Rows(0)("TransportCharges") & " pUra."

    '                Else
    '                    strNotes = "pasa-la : " & dtbReportData.Rows(0)("Parcels")
    '                End If

    '                If chkEnvelopeOnBlank.Checked Then
    '                    strNotes = strNotes & " T/ansapaoT- : " & dtbReportData.Rows(0)("TransportNameGujarati") & " maao. naM : " & dtbReportData.Rows(0)("TransportMobileNo")
    '                End If

    '            End If

    '            strCompanyName = dtbReportData.Rows(0)("CompanyName")
    '            strCompanyAddress = dtbReportData.Rows(0)("CompanyAddress1") & " " & dtbReportData.Rows(0)("CompanyAddress2") & " " & dtbReportData.Rows(0)("CompanyCityName")
    '            strCompanyPhoneNo = "Phone No : " & dtbReportData.Rows(0)("CompanyCitySTDCode") & " - " & dtbReportData.Rows(0)("CompanyPhoneNo")

    '            If chkEnvelopeOnBlank.Checked Then
    '                btyOnBlankCover = CONST_YES
    '            Else
    '                btyOnBlankCover = CONST_NO
    '            End If

    '            Dim ShowViewer As New frmReportViewer

    '            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

    '            If rdoPrintBillEnglish.Checked Then
    '                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_UTILITY_ENVELOPE_ENGLISH.rdlc"
    '            Else
    '                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_UTILITY_ENVELOPE_GUJARATI.rdlc"
    '            End If


    '            Dim p As ReportParameter() = New ReportParameter(10) {}


    '            p(0) = New ReportParameter("EnvelopeHeading", strEnvelopeHeading)
    '            p(1) = New ReportParameter("CustomerName", strCustomerName)
    '            p(2) = New ReportParameter("Address1", strAddress1)
    '            p(3) = New ReportParameter("Address2", strAddress2)
    '            p(4) = New ReportParameter("City", strCity)
    '            p(5) = New ReportParameter("ContactNo", strContactNo)
    '            p(6) = New ReportParameter("Notes", strNotes)
    '            p(7) = New ReportParameter("CompanyName", strCompanyName)
    '            p(8) = New ReportParameter("CompanyAddress", strCompanyAddress)
    '            p(9) = New ReportParameter("OnBlankCover", btyOnBlankCover)
    '            p(10) = New ReportParameter("CompanyPhoneNo", strCompanyPhoneNo)

    '            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_CITYWISE_CUSTOMERWISE_OUTSTANDING", dtbReportData))
    '            ShowViewer.RViewer.LocalReport.SetParameters(p)

    '            ShowViewer.Show()
    '        End If




    '    Catch ex As Exception

    '    End Try
    'End Sub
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
    Private Sub PrintSalesBill()

        Dim OSalesHeaderData As New Business.SalesHeader 
        Dim dtbReportData As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSql As String
        Dim dtbTotal As New DataTable
        Try
            strSql = "Select    tranPurchaseReturnHeader.Code As Code, " & _
                     "          mstTagItem.PurchaseDate As PurchaseDate, " & _
                     "          ISNULL(tranPurchaseReturnHeader.DocumentNoSufix,'') As PurchaseBillNo, " & _
                     "          tranPurchaseReturnHeader.DocumentNoPrefix +''+tranPurchaseReturnHeader.DocumentNo AS DocumentNo,  " & _
                     "          Convert(varchar(10), tranPurchaseReturnHeader.DocumentDate,104) As DocumentDate,  " & _
                     "          tranPurchaseReturnHeader.VoucherTypeCode,  " & _
                     "          tranPurchaseReturnHeader.GrossAmount, " & _
                     "          tranPurchaseReturnHeader.DiscountPercentage As DiscountPercentage, " & _
                     "          tranPurchaseReturnHeader.DiscountAmount As DiscountAmount, " & _
                    "          tranPurchaseReturnDetail.GSTPercentage As SGST, " & _
                    "          tranPurchaseReturnDetail.IGSTPercentage As CGST, " & _
                     "          tranPurchaseReturnDetail.GST As VATAmount, " & _
                     "          tranPurchaseReturnDetail.GST As AdditionalVAT,  " & _
                     "          tranPurchaseReturnDetail.IGST As CST,  " & _
                     "          tranPurchaseReturnHeader.NetAmount, " & _
                     "            ISNULL(mstSupplier.Address1,'') as Notes, " & _
                     "          ISNULL(mstSupplier.Name,'') As SupplierName,  " & _
                     "          ISNULL(mstCity.Name,'') + ' ' + mstSupplier.Pincode  As CityName,  " & _
                     "          ISNULL(mstSupplier.STNo,'') As BillEntryUserName,  " & _
                     "          tranPurchaseReturnDetail.Quantity As Quantity, " & _
                     "          tranPurchaseReturnDetail.Rate As Rate,  " & _
                     "          tranPurchaseReturnDetail.Amount As Amount,  " & _
                     "          ISNULL(mstTagItem.Name,'') As ItemName,  " & _
                     "          ISNULL(mstITEM.ShortName,'') As ItemShortName,  " & _
                     "          ISNULL(tranPurchaseReturnHeader.ReferenceNo,'') As ReferenceNo,  " & _
                     "          ISNULL(mstTagItem.TagPrice,'') As MRP,  " & _
                     "          mstCompany.STNO As SizeName,  " & _
                     "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                     "          ISNULL(mstCompany.Address1,'') As CompanyAddress1, " & _
                     "          ISNULL(CompanyCity.Name,'') As CompanyCity, " & _
                     "          ISNULL(mstCompany.Address2,'') As CompanyAddress2, " & _
                     "          ISNULL(mstCompany.PinCode,'') As CompanyPinCode, " & _
                     "          ISNULL(mstCompany.MobileNo,'') As CompanyMobileNo, " & _
                     "          ISNULL(mstCompany.PhoneNo,'') As CompanyPhoneNo, " & _
                     "          ISNULL(mstCompany.EmailID,'') As CompanyEmailID, " & _
                     "          ISNULL(mstCompany.WebSite,'') As CompanyWebSite, " & _
                     "          mstCompany.STNO  As DesignNo " & _
                     "FROM      tranPurchaseReturnHeader " & _
                     "          LEFT JOIN tranPurchaseHeader On tranPurchaseReturnHeader.PurchaseHeaderCode = tranPurchaseHeader.Code " & _
                     "          LEFT JOIN tranPurchaseReturnDetail On tranPurchaseReturnHeader.Code = tranPurchaseReturnDetail.HeaderCode  " & _
                     "          LEFT JOIN mstSupplier On tranPurchaseReturnHeader.SupplierCode = mstSupplier.Code  " & _
                     "          LEFT JOIN mstCity On mstSupplier.CityCode = mstCity.Code   " & _
                     "          LEFT JOIN mstState On mstCity.StateCode = mstState.code  " & _
                     "          LEFT JOIN mstTagItem ON tranPurchaseReturnDetail.TagItemCode = mstTagItem.Code  " & _
                     "          LEFT JOIN mstSize On mstTagItem.SizeCode = mstSize.Code " & _
                     "          LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
                     "          LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                     "          LEFT JOIN mstUOM ON mstItemCategory.UOMCode = mstUOM.Code  " & _
                     "          LEFT JOIN mstUser ON tranPurchaseReturnHeader.UserCode = mstUser.Code  " & _
                     "          LEFT JOIN mstCompany ON tranPurchaseReturnHeader.CompanyCode = mstCompany.Code " & _
                     "          LEFT JOIN mstCity CompanyCity ON mstCompany.CityCode = CompanyCity.Code " & _
                     "          LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                     "WHERE     tranPurchaseReturnHeader.Code = " & intSelectedCode

            dtbReportData = OReportData.OpenRecordSet(strSql)

            dtbTotal = OSalesHeaderData.PurchaseBill(intSelectedCode)


            If dtbReportData IsNot Nothing Then
                Dim strCompanyName As String
                Dim ShowViewer As New frmReportViewer
                strCompanyName = dtbReportData(0)("CompanyName")
                strCompanyName = strCompanyName & " , " & dtbReportData(0)("CompanyCity")
                Dim p As ReportParameter()
                p = New ReportParameter(3) {}
                p(0) = New ReportParameter("CompanyName", strCompanyName)
                p(1) = New ReportParameter("OrigionalDuplicate", 0)
                Dim datReportdate As String
                datReportdate = dtbReportData(0)("DocumentDate")
                p(2) = New ReportParameter("ReportDate", datReportdate)

                Dim strEntryType As String

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    strEntryType = ""
                Else
                    strEntryType = ""
                End If

                p(3) = New ReportParameter("ReportEntryType", strEntryType)

                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then
                    Dim report As LocalReport = New LocalReport()

                    report.ReportPath = "Reports\" & "aPurchaseReturn.rdlc"
                    report.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PURCHASE_RETURN_BILL", dtbReportData))

                    report.SetParameters(p)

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

                    If dtbReportData.Rows(0)("VatAmount").ToString() = "0" Then
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\aIPurchaseReturn.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\aPurchaseReturn.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PURCHASE_RETURN_BILL", dtbReportData))
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_BillPrint", dtbTotal))
                    ShowViewer.RViewer.LocalReport.SetParameters(p)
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
            Call LoadDataInGrid()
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

#Region " Search Tab "

    Private Sub LoadDataInGrid()
        Try
            dtbPurchaseReturnData = New DataTable


            dtbPurchaseReturnData = oHeaderData.SelectAllRecord(cmbSearchCompany.SelectedValue, ObjInfoCtl.YearCode, btyEntryType, 1)

            myDataView = New DataView(dtbPurchaseReturnData)

            dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbPurchaseReturnData.Columns("Code").ToString
            dgSearch.Columns(Cons_Grid_Search_Date).DataPropertyName = dtbPurchaseReturnData.Columns("DocumentDate").ToString
            dgSearch.Columns(Cons_Grid_Search_DocumentNo).DataPropertyName = dtbPurchaseReturnData.Columns("DocumentNo").ToString
            dgSearch.Columns(Cons_Grid_Search_SupplierName).DataPropertyName = dtbPurchaseReturnData.Columns("SupplierName").ToString
            dgSearch.Columns(Cons_Grid_Search_SupplierCity).DataPropertyName = dtbPurchaseReturnData.Columns("SupplierCityName").ToString
            dgSearch.Columns(Cons_Grid_Search_NetAmount).DataPropertyName = dtbPurchaseReturnData.Columns("NetAmount").ToString
            dgSearch.Columns(Cons_Grid_Search_UserName).DataPropertyName = dtbPurchaseReturnData.Columns("UserName").ToString

            dgSearch.DataSource = myDataView

            SetToolBarButton(frmMode.Search)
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

#Region " Calculate Net Bill Amount "

    Private Sub CalculateNetBillAmount()

        Dim dblNetBillAmount As Double
        txtNetBillAmount.Text = Format(CDbl(txtGrossAmount.Text) - CDbl(txtDiscountAmount.Text) + CDbl(txtVATAmount.Text) + CDbl(txtAdditionalVATAmount.Text) + CDbl(txtCSTAmount.Text), "#0.00")
        dblNetBillAmount = Math.Round(CDbl(txtNetBillAmount.Text), MidpointRounding.ToEven, MidpointRounding.ToEven)

        txtRoundOffAmount.Text = Format(dblNetBillAmount - CDbl(txtNetBillAmount.Text), "#0.00")
        txtNetBillAmount.Text = Format(dblNetBillAmount, "#0.00")




    End Sub
#End Region

#Region " Detail Button Click Event "

#Region " Detail Add Button "

    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click

        Dim objDBError As New Business.DBError
        Dim dblGrossAmount As Double

        Dim intI As Integer
        Dim intTotalPcs As Integer


        If txtItemName.Tag > 0 Then

            If Val(txtQuantity.Text) = 0 Then
                MsgBox("Please Enter Quantity...", MsgBoxStyle.OkOnly, "Quantity Required.")
                txtQuantity.Focus()
                Exit Sub
            ElseIf Val(txtRate.Text) = 0 Then
                MsgBox("Please Enter Rate value...", MsgBoxStyle.OkOnly, "Rate Required.")
                txtRate.Focus()
                Exit Sub
            End If

            dgItemDetail.Rows.Add(1)
            intRowPosition = dgItemDetail.Rows.Count - 1

            dgItemDetail.Item(Cons_Grid_Detail_RawStatus, intRowPosition).Value = GridRowStatus.Add
            dgItemDetail.Item(Cons_Grid_Detail_SrNo, intRowPosition).Value = dgItemDetail.RowCount
            dgItemDetail.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0

            If bolAddRecord Then
                dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
            Else
                dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
            End If

            dgItemDetail.Item(Cons_Grid_Detail_PurchaseHeaderCode, intRowPosition).Value = intPurchaseHeaderCode
            dgItemDetail.Item(Cons_Grid_Detail_PurchaseDetailCode, intRowPosition).Value = intPurchaseDetailCode

            If txtBarCode.Text <> "" Then
                dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = txtItemName.Tag
            Else
                dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value = 0
            End If

            dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = intItemCode


            dgItemDetail.Item(Cons_Grid_Detail_BarCode, intRowPosition).Value = txtBarCode.Text
            dgItemDetail.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = txtItemName.Text

            dgItemDetail.Item(Cons_Grid_Detail_DesignNo, intRowPosition).Value = txtDesignNo.Text
            dgItemDetail.Item(Cons_Grid_Detail_Size, intRowPosition).Value = txtSize.Text
            dgItemDetail.Item(Cons_Grid_Detail_Color, intRowPosition).Value = txtColor.Text

            dgItemDetail.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = txtQuantity.Text
            dgItemDetail.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = txtRate.Text
            dgItemDetail.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = txtAmount.Text
            dgItemDetail.Item(Cons_Grid_Detail_MRP, intRowPosition).Value = lblTagPrice.Text
            dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intRowPosition).Value = dblItemVATPercentage * (CDbl(txtAmount.Text) - CDbl(txtDiscountAmount.Text)) * 0.01
            dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, intRowPosition).Value = dblItemVATPercentage
            dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, intRowPosition).Value = dblItemCSTPercentage
            dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intRowPosition).Value = dblItemCSTPercentage * (CDbl(txtAmount.Text) - CDbl(txtDiscountAmount.Text)) * 0.01
            If bolEditRecord Then

                With oDetailEnt
                    .Amount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Amount, intRowPosition).Value)
                    .HeaderCode = intSelectedCode
                    .PurchaseDetailCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_PurchaseDetailCode, intRowPosition).Value)
                    .PurchaseHeaderCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_PurchaseHeaderCode, intRowPosition).Value)
                    .Quantity = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value)
                    .Rate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intRowPosition).Value)
                    .TagItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value)
                    .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value)
                    .GSTPer = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Percentage, intRowPosition).Value)
                    .GSTAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intRowPosition).Value)
                    .IGSTPer = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Percentage, intRowPosition).Value)
                    .IGSTAmount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intRowPosition).Value)
                End With

                objDBError = oDetailData.InsertRecord(oDetailEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Sales Return Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            End If

            For intI = 0 To dgItemDetail.Rows.Count - 1
                dblGrossAmount += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Amount, intI).Value)
                intTotalPcs += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intI).Value)
                dblTotalVATAmount += CDbl(dgItemDetail.Item(Cons_Grid_Detail_VAT_Amount, intI).Value)
                dblTotalCSTAmount += CDbl(dgItemDetail.Item(Cons_Grid_Detail_CST_Amount, intI).Value)
                dgItemDetail.Rows(intI).Selected = False

            Next

            txtTotalPcs.Text = Format(intTotalPcs, "#0.00")
            txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")
            txtVATAmount.Text = Format(dblTotalVATAmount, "#0.00")
            txtAdditionalVATAmount.Text = Format(dblTotalVATAmount, "#0.00")
            txtCSTAmount.Text = Format(dblTotalCSTAmount, "#0.00")
            Call CalculateNetBillAmount()
            Call ResetDetailControl()

            txtBarCode.Focus()

        Else
            Call MsgBox("Please Select Item....!")
        End If

    End Sub
#End Region

#End Region

#Region " TextBox Validated Event "

    Private Sub txtQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.Validated
        If Val(txtQuantity.Text) > 0 Then
            'If Val(txtQuantity.Text) > dblItemQuantity Then
            '    If MsgBox("Quantity Is Greater Than Stock Quantity..! Continue ?") = MsgBoxResult.Yes Then
            '        txtQuantity.Text = dblItemQuantity
            '        txtAmount.Text = Format(Val(txtQuantity.Text) * Val(txtRate.Text), "#0.00")
            '    Else
            '        txtQuantity.Focus()
            '    End If
            'Else
            '    txtAmount.Text = Format(Val(txtQuantity.Text) * Val(txtRate.Text), "#0.00")
            'End If
        End If
    End Sub

    Private Sub txtRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRate.Validated
        If Val(txtRate.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
        Else
            txtRate.Focus()
        End If
    End Sub

    Private Sub txtVAT_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVATAmount.Validated
        txtVATAmount.Text = Format(Val(txtVATAmount.Text), "#0.00")
        Call CalculateNetBillAmount()
    End Sub


    Private Sub txtRoundOff_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRoundOffAmount.Validated
        txtRoundOffAmount.Text = Format(Val(txtRoundOffAmount.Text), "#0.00")
        Call CalculateNetBillAmount()
    End Sub

#End Region

#Region " Combo Selected Index Change "
    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If Not bolFormLoad Then
            Call GetVoucherTypeDetail()
            dtbOnlyItem = oOnlyItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbSupplier = OSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
        End If
    End Sub
#End Region

#Region " Bill Date Lost Focus "

    'Private Sub dtpBillDate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
    '    If Not bolFormLoad Then

    '        If dtpBillDate.Value < ObjInfoCtl.datYearStartDate Or _
    '            dtpBillDate.Value > ObjInfoCtl.datYearEndDate Then

    '            Call MsgBox("Bill Date Not In Financial Year")
    '            Exit Sub
    '        End If

    '    End If
    'End Sub

#End Region

#Region " Grid Events "

    Private Sub dgItemDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemDetail.CellEndEdit
        Dim dblCalculateQuantity As Double
        Dim dblCalculateNetRate As Double
        Dim dblCalculateAmount As Double

        Dim intI As Integer
        Dim dblGrossAmount As Double
        Dim intTotalPcs As Double
        Dim objDBError As New Business.DBError
        'Dim dblOrigionalQuantity As Double
        Try

            dblCalculateQuantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, dgItemDetail.CurrentRow.Index).Value
            dblCalculateNetRate = dgItemDetail.Item(Cons_Grid_Detail_Rate, dgItemDetail.CurrentRow.Index).Value
            dblCalculateAmount = dgItemDetail.Item(Cons_Grid_Detail_Quantity, dgItemDetail.CurrentRow.Index).Value * dgItemDetail.Item(Cons_Grid_Detail_Rate, dgItemDetail.CurrentRow.Index).Value

            dgItemDetail.Item(Cons_Grid_Detail_Quantity, dgItemDetail.CurrentRow.Index).Value = Format(dblCalculateQuantity, "#0.00")
            dgItemDetail.Item(Cons_Grid_Detail_Rate, dgItemDetail.CurrentRow.Index).Value = Format(dblCalculateNetRate, "#0.00")
            dgItemDetail.Item(Cons_Grid_Detail_Amount, dgItemDetail.CurrentRow.Index).Value = Format(dblCalculateAmount, "#0.00")

            If bolEditRecord Then


                With oDetailEnt
                    .Amount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Amount, intRowPosition).Value)
                    .HeaderCode = intSelectedCode
                    .PurchaseHeaderCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_PurchaseHeaderCode, intRowPosition).Value)
                    .PurchaseDetailCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_PurchaseDetailCode, intRowPosition).Value)
                    .Quantity = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value)
                    .Rate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intRowPosition).Value)
                    .TagItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, intRowPosition).Value)
                    .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value)
                    .Code = CInt(dgItemDetail.Item(Cons_Grid_Detail_Code, intRowPosition).Value)
                End With
                objDBError = oDetailData.UpdateRecord(oDetailEnt)

            End If

            For intI = 0 To dgItemDetail.Rows.Count - 1
                dblGrossAmount += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Amount, intI).Value)
                intTotalPcs += CInt(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intI).Value)
            Next

            txtTotalPcs.Text = intTotalPcs
            txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")

            Call CalculateNetBillAmount()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dgItemDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgItemDetail.KeyDown

        If e.KeyCode = Keys.Delete Then

            Dim intI As Integer
            Dim intTotalPcs As Integer
            Dim dblGrossAmount As Double

            Dim intPurchaseReturnDetailCode As Integer
            Dim intPurchaseReturnDetailItemCode As Integer
            Dim dblPurchaseReturnDetailQuantity As Double

            Dim dbError As New Business.DBError

            Try

                If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                    intPurchaseReturnDetailCode = dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value
                    intPurchaseReturnDetailItemCode = dgItemDetail.Item(Cons_Grid_Detail_TagItemCode, dgItemDetail.CurrentRow.Index).Value
                    dblPurchaseReturnDetailQuantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, dgItemDetail.CurrentRow.Index).Value

                    If bolEditRecord Then
                        dbError = oDetailData.DeleteSingleRecord(intPurchaseReturnDetailCode, intPurchaseReturnDetailItemCode, dblPurchaseReturnDetailQuantity)
                    End If

                    dgItemDetail.Rows.Remove(dgItemDetail.CurrentRow)

                    For intI = 0 To dgItemDetail.Rows.Count - 1

                        dgItemDetail.Item(Cons_Grid_Detail_SrNo, intI).Value = intI + 1

                        dblGrossAmount += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Amount, intI).Value)
                        intTotalPcs += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intI).Value)

                    Next

                    txtTotalPcs.Text = Format(intTotalPcs, "#0.00")
                    txtGrossAmount.Text = Format(dblGrossAmount, "#0.00")

                    Call CalculateNetBillAmount()

                End If

            Catch ex As Exception
                Call MsgBox(ex.Message)
            End Try

        End If
    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBillNo.TextChanged

        Dim strSearchText As String
        strSearchText = txtSearchBillNo.Text.ToString.Replace("[", "")

        myDataView.RowFilter = "DocumentNo LIKE '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCustomer.TextChanged

        Dim strSearchText As String
        strSearchText = txtSearchCustomer.Text.ToString.Replace("[", "")

        myDataView.RowFilter = "SupplierName LIKE '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView
    End Sub


    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchCity.Text.ToString.Replace("[", "")

        myDataView.RowFilter = "SupplierCityName LIKE '%" & strSearchText & "%'"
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

#Region " VAT & ADD VAT Validated "

    Private Sub txtAddVATPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        Call CalculateNetBillAmount()
    End Sub
    Private Sub txtCSTPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        Call CalculateNetBillAmount()
    End Sub
    Private Sub txtVATPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        Call CalculateNetBillAmount()
    End Sub

#End Region

#Region " Discount Amount & Percentage Lost Focus "

    Private Sub txtDiscountAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscountAmount.LostFocus
        txtDiscountAmount.Text = Format(Val(txtDiscountAmount.Text), "#0.00")
        txtDiscountPercentage.Text = Format(Math.Round(CDbl(txtDiscountAmount.Text) * 100 / CDbl(txtGrossAmount.Text), 0), "#0.00")
        Call CalculateNetBillAmount()
    End Sub
    Private Sub txtDiscountPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscountPercentage.LostFocus
        txtDiscountAmount.Text = Format(Val(txtGrossAmount.Text) * Val(txtDiscountPercentage.Text) * 0.01, "#0.00")
        Call CalculateNetBillAmount()
    End Sub

#End Region


    Private Sub txtItemName_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItemName.KeyUp
        If e.KeyCode <> Keys.Tab And txtItemName.Text <> "" Then

            bolTagItemHelp = True
            bolSupplierHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = False
            bolOnlyItemHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchGrid.dtTable = dtbTagItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True

            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_PURCHASEHEADERCODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_PURCHASEDETAILCODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_TAGITEMCODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_ITEMCODE).Visible = False
            SearchGrid.SearchGridNew.Columns(CONST_ITEMHELP_ITEMCODE).Visible = False

            SearchGrid.txtSearch.Text = txtItemName.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Item Help"


        End If
        If e.KeyCode = Keys.F4 Then

            bolTagItemHelp = False
            bolSupplierHelp = False
            bolCalculatedByUserHelp = False
            bolAuthorizedByUserHelp = False
            bolPurchaseHelp = False
            bolOnlyItemHelp = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchGrid.dtTable = dtbOnlyItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True

            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtItemName.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Item Help"

        End If
    End Sub


    Private Sub txtBarCode_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.Validated
        If txtBarCode.Text <> "" Then
            myDataView = New DataView(dtbTagItem)
            myDataView.RowFilter = "BarCode LIKE '%" & txtBarCode.Text & "%'"

            If myDataView.Count > 0 Then

                intPurchaseHeaderCode = myDataView.Item(0)("PurchaseHeaderCode")
                intPurchaseDetailCode = myDataView.Item(0)("PurchaseDetailCode")

                txtItemName.Text = myDataView.Item(0)("ItemName")
                txtItemName.Tag = myDataView.Item(0)("TagItemCode")

                txtSize.Text = myDataView.Item(0)("Size")
                txtDesignNo.Text = myDataView.Item(0)("DesignNo")
                txtColor.Text = myDataView.Item(0)("Color")
                dblItemQuantity = myDataView.Item(0)("CurrentStock")
                txtQuantity.Text = dblItemQuantity
                txtRate.Text = Format(CDbl(myDataView.Item(0)("Rate")), "#0.00")
                txtAmount.Text = Format(CDbl(txtQuantity.Text) * CDbl(txtRate.Text), "#0.00")
                oTagItemEnt = oTagItemData.SelectSingleRecord(myDataView.Item(0)("Code"))
                If oTagItemEnt IsNot Nothing Then
                    lblTagPrice.Text = oTagItemEnt.TagPrice
                Else
                    lblTagPrice.Text = 0
                End If

                txtQuantity.Focus()
            Else
                Call MsgBox("Item Not Found...!", MsgBoxStyle.Information, Me.Text)
                txtItemName.Focus()
            End If
        Else
            txtItemName.Focus()
        End If
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged

        If bolPanelHideByEscape Then

            If bolPurchaseHelp Then
                txtPurchaseBillNo.Tag = 0
                txtPurchaseBillNo.Text = ""
                'btnPurchaseBillHelp.Focus()
                txtPurchaseBillNo.Focus()
                Exit Sub
            End If

            If bolAuthorizedByUserHelp Then
                txtAuthorizedBy.Tag = 0
                txtAuthorizedBy.Text = ""
                'btnAuthorizedByUserHelp.Focus()
                txtAuthorizedBy.Focus()
                Exit Sub
            End If

            If bolCalculatedByUserHelp Then
                txtCalculatedBy.Tag = 0
                txtCalculatedBy.Text = ""
                'btnCalculatedByUserHelp.Focus()
                txtCalculatedBy.Focus()
                Exit Sub
            End If


            If bolSupplierHelp Then
                txtSupplier.Tag = 0
                txtSupplier.Text = ""
                'btnSupplierHelp.Focus()
                txtSupplier.Focus()
                Exit Sub
            End If

            If bolTagItemHelp Then
                txtItemName.Tag = 0
                txtItemName.Text = ""
                txtItemName.Focus()
                Exit Sub
            End If


        End If

    End Sub

End Class
