#Region " Imports "

Imports Business
Imports Entities
Imports System.Collections.Generic
Imports System.IO

#End Region

Public Class frmOpeningStock
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_TAG_ITEMCODE As Byte = 0
    Const GRID_COLUMN_TAG_ITEMSHORTNAME As Byte = 1
    Const GRID_COLUMN_TAG_ITEMNAME As Byte = 2
    Const GRID_COLUMN_TAG_SUPPLIERCODE As Byte = 3
    Const GRID_COLUMN_TAG_SUPPLIERNAME As Byte = 4
    Const GRID_COLUMN_TAG_BARCODE As Byte = 5
    Const GRID_COLUMN_TAG_SIZECODE As Byte = 6
    Const GRID_COLUMN_TAG_SIZENAME As Byte = 7
    Const GRID_COLUMN_TAG_COLORCODE As Byte = 8
    Const GRID_COLUMN_TAG_COLORNAME As Byte = 9

    Const GRID_COLUMN_TAG_LOTNCODE As Byte = 10
    Const GRID_COLUMN_TAG_LOTNO As Byte = 11

    Const GRID_COLUMN_TAG_DESIGNCODE As Byte = 12
    Const GRID_COLUMN_TAG_DESIGNNAME As Byte = 13
    Const GRID_COLUMN_TAG_QUANTITY As Byte = 14
    Const GRID_COLUMN_TAG_UOM As Byte = 15
    Const GRID_COLUMN_TAG_PURCHASERATE As Byte = 16
    Const GRID_COLUMN_TAG_MARGINPERCENTAGE As Byte = 17
    Const GRID_COLUMN_TAG_MRP As Byte = 18
    Const GRID_COLUMN_TAG_DISCOUNTPERCENTAGE As Byte = 19
    Const GRID_COLUMN_TAG_SELLRATE As Byte = 20
    Const GRID_COLUMN_TAG_WHOLESELLRATE As Byte = 21
    Const GRID_COLUMN_TAG_BARCODESTYLE As Byte = 22
    Const GRID_COLUMN_TAG_IMAGE As Byte = 23
    Const GRID_COLUMN_TAG_IMAGENAME As Byte = 24

#End Region

#Region " Private Properties & Methods "

    Dim btyEntryType As Byte

    Dim oData As New Business.TagItem
    Dim oEnt As New Entities.TagItem

    Dim oItemData As New Business.Item
    Dim oItemEnt As New Entities.Item

    Dim oColorData As New Business.Color
    Dim oColorEnt As New Entities.Color

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo


    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

    Dim oSupplierData As New Business.Supplier
    Dim oSupplierEnt As New Entities.Supplier

    Dim oCostMethodData As New Business.CostEncryptMethod
    Dim oCostMethodEnt As New Entities.CostEncryptMethod

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oItemCategoryEnt As New Entities.ItemCategory
    Dim oItemCategoryData As New Business.ItemCategory

    Dim oUOMEnt As New Entities.UOM
    Dim oUOMData As New Business.UOM

    Dim dtbLotNo As New DataTable
    Dim dtbItem As New DataTable
    Dim dtbColor As New DataTable
    Dim dtbSize As New DataTable
    Dim dtbDesignNo As New DataTable
    Dim dtbSupplier As New DataTable
    Dim dtbCompany As New DataTable

    Dim bolItemHelpByGrid As Boolean = False
    Dim bolDesignNoHelpByGrid As Boolean = False
    Dim bolSizeHelpByGrid As Boolean = False
    Dim bolColorHelpByGrid As Boolean = False

    Dim bolItemHelp As Boolean = False
    Dim bolColorHelp As Boolean = False
    Dim bolSizeHelp As Boolean = False
    Dim bolDesignHelp As Boolean = False
    Dim bolSupplierHelp As Boolean = False
    Dim bolCompanyHelp As Boolean = False
    Dim bolLotNoHelp As Boolean = False

    Dim intCostPriceRs As Integer
    Dim dblCostPricePaisa As String

    
    Dim btyCalculatorRequired As Byte
    Dim strUOMName As String
    Dim strItemShortName As String
    Dim dblCalculatorFactor As Double

    Dim btyBarCodeStyle As Byte
    Dim strBarCode As String = String.Empty

    Dim dblTotalQuantity As Double
    Dim strImageName As String

    Dim bolPanelHideByEscape As Boolean = False

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            dtbSupplier = oSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            oCostMethodEnt = oCostMethodData.SelectAllRecord()
            dtbCompany = oCompanyData.SelectAllRecord()
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

            Call ResetControls()
            Call ResetDetailControls()

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)
            txtMRPPercentage.Text = 1
            txtSupplier.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Form Keydown Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If (e.KeyCode = Keys.F12) Then

            btyEntryType = CONST_ENTRYTYPE_ILLEGAL
            Call SetEntryType(btyEntryType)

            Exit Sub

        ElseIf e.KeyCode = Keys.F9 Then

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Exit Sub
        End If

        If e.KeyCode = Keys.F7 Then
            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolColorHelp Then

                frmMaster = New frmColor
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

                    SearchControl.dtTable = dtbColor
                    SearchControl.HelpField = "ColorName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False
                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = " Color Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolItemHelp Then

                frmMaster = New frmItem
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

                    SearchControl.dtTable = dtbItem
                    SearchControl.HelpField = "ItemName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Item Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolLotNoHelp Then

                frmMaster = New frmLotNo
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

                    SearchControl.dtTable = dtbLotNo
                    SearchControl.HelpField = "LotNoName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Lot No Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If


            ElseIf bolDesignHelp Then

                frmMaster = New frmDesignNo
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

                    SearchControl.dtTable = dtbDesignNo
                    SearchControl.HelpField = "DesignNoName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Design No Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolSizeHelp Then

                frmMaster = New frmSize
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

                    SearchControl.dtTable = dtbSize
                    SearchControl.HelpField = "SizeName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False
                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Size Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"


                End If


            ElseIf bolSupplierHelp Then


                frmMaster = New frmSupplier
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSupplier = oSupplierData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbSupplier

                    SearchControl.HelpField = "SupplierName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False
                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Supplier Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"


                End If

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

#Region " Reset Control "

    Public Sub ResetControls()

        With Me

            .dtpBillDate.Value = Date.Today
            .txtSupplier.Text = ""
            .txtSupplier.Tag = 0
            
            dblTotalQuantity = 0
            .txtItem.Text = ""
            .txtItem.Tag = 0
            .txtColor.Text = ""
            .txtColor.Tag = 0
            .strUOMName = ""
            .lblUOM.Text = ""
            '.strBarCode = ""
            .txtColor.Text = ""
            .txtColor.Tag = 0

            .txtLotNo.Text = ""
            .txtLotNo.Tag = 0

            '.txtSize.Text = ""
            '.txtSize.Tag = 0
            '.txtDesignNo.Text = ""
            '.txtDesignNo.Tag = 0
            '.txtQuantity.Text = Format(0, "#0.00")
            '.txtPurchaseRate.Text = Format(0, "#0.00")
            '.txtMRP.Text = Format(0, "#0.00")
            '.txtSellRate.Text = Format(0, "#0.00")
            '.txtDiscountPercentage.Text = Format(0, "#0.00")
            .txtDesignNo.Text = ""
            .txtDesignNo.Tag = 0

            .dgStockSummary.Columns(GRID_COLUMN_TAG_COLORNAME).HeaderText = Format(dblTotalQuantity, "#0.00")

            .dgItemDetail.RowCount = 0
            .dgItemDetail.Rows.Clear()


        End With
    End Sub

    Public Sub ResetDetailControls()
        With Me

            .strBarCode = ""
            .txtBarcode.Text = ""
            '.txtSize.Text = ""
            '.txtSize.Tag = 0
            '.txtDesignNo.Text = ""
            '.txtDesignNo.Tag = 0
            .txtQuantity.Text = Format(1, "#0.00")
            '.txtPurchaseRate.Text = 0
            '.txtMRPPercentage.text = 0
            '.txtMRP.Text = 0
            '.txtDiscountPercentage.Text = 0
            '.txtSellRate.Text = 0
            '.txtWholeSaleRate.Text = 0
            .strItemShortName = ""
        End With
    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)
        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.pnlHelpGrid.BackColor = Drawing.Color.LightGray
            Me.grpHeader.BackColor = Drawing.Color.LightGray
            Me.grpDetail.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlHelpGrid.BackColor = Drawing.Color.RosyBrown
            Me.grpHeader.BackColor = Drawing.Color.RosyBrown
            Me.grpDetail.BackColor = Drawing.Color.RosyBrown
            btyEntryType = btyPassEntryType

        End If
    End Sub
#End Region

#Region " Text Box Key Up Event "

    Private Sub txtSupplier_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSupplier.KeyUp
        If e.KeyCode <> Keys.Tab And txtSupplier.Text <> "" Then
            bolSupplierHelp = True
            bolItemHelp = False
            bolItemHelpByGrid = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolCompanyHelp = False
            bolLotNoHelp = False

            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            SearchControl.dtTable = dtbSupplier
            SearchControl.HelpField = "SupplierName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Supplier Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchControl.txtSearch.Text = txtSupplier.Text
            SearchControl.txtSearch.Focus()
        End If
    End Sub

    Private Sub txtCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCompany.KeyUp
        If e.KeyCode <> Keys.Tab And txtCompany.Text <> "" Then

            bolCompanyHelp = True
            bolItemHelp = False
            bolItemHelpByGrid = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False

            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False


            SearchControl.dtTable = dtbCompany
            SearchControl.HelpField = "CompanyName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Company Help"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchControl.txtSearch.Text = txtCompany.Text
            SearchControl.txtSearch.Focus()

        End If

    End Sub

    Private Sub txtItem_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyUp
        If e.KeyCode <> Keys.Tab And txtItem.Text <> "" Then

            bolItemHelp = True
            bolItemHelpByGrid = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolCompanyHelp = False
            bolLotNoHelp = False

            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            SearchControl.dtTable = dtbItem
            SearchControl.HelpField = "ItemName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Item Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.txtSearch.Text = txtItem.Text
            SearchControl.txtSearch.Focus()
        End If
    End Sub

    Private Sub txtLotNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLotNo.KeyUp
        If e.KeyCode <> Keys.Tab And txtLotNo.Text <> "" Then

            bolItemHelp = False
            bolItemHelpByGrid = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolCompanyHelp = False
            bolLotNoHelp = True

            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            SearchControl.dtTable = dtbLotNo
            SearchControl.HelpField = "LotNoName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Lot No Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.txtSearch.Text = txtLotNo.Text
            SearchControl.txtSearch.Focus()
        End If
    End Sub

    Private Sub txtSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSize.KeyUp
        If e.KeyCode <> Keys.Tab And txtSize.Text <> "" Then

            bolSizeHelp = True
            bolItemHelp = False
            bolItemHelpByGrid = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolCompanyHelp = False
            bolLotNoHelp = False

            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            SearchControl.dtTable = dtbSize
            SearchControl.HelpField = "SizeName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            lblHelpName.Text = "Size Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchControl.txtSearch.Text = txtSize.Text
            SearchControl.txtSearch.Focus()

        End If
    End Sub

    Private Sub txtColor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtColor.KeyUp

        If e.KeyCode <> Keys.Tab Then

            If txtColor.Text <> "" Then

                bolItemHelp = False
                bolItemHelpByGrid = False
                bolSupplierHelp = False
                bolColorHelp = True
                bolDesignHelp = False
                bolSizeHelp = False
                bolCompanyHelp = False
                bolLotNoHelp = False

                bolDesignNoHelpByGrid = False
                bolSizeHelpByGrid = False
                bolColorHelpByGrid = False

                SearchControl.dtTable = dtbColor
                SearchControl.HelpField = "ColorName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False


                lblHelpName.Text = "Color Help"
                lblInstruction.Text = "Press F7 To Add New Master Record"

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()
                SearchControl.txtSearch.Text = txtColor.Text
                SearchControl.txtSearch.Focus()
            Else
                txtColor.Tag = 0
            End If


        End If
    End Sub

    'Private Sub txtDesignNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDesignNo.KeyUp
    '    If e.KeyCode <> Keys.Tab And txtDesignNo.Text <> "" Then
    '        bolItemHelp = False
    '        bolSupplierHelp = False
    '        bolColorHelp = False
    '        bolDesignHelp = True
    '        bolSizeHelp = False
    '        bolCompanyHelp = False

    '        SearchControl.dtTable = dtbDesignNo
    '        SearchControl.HelpField = "DesignNoName"
    '        SearchControl.LoadDataTableData = True
    '        SearchControl.SearchGridNew.Columns(0).Visible = False


    '        lblHelpName.Text = "Design No Help"
    '        lblInstruction.Text = "Press F7 To Add New Master Record"

    '        pnlHelpGrid.Visible = True
    '        pnlHelpGrid.BringToFront()
    '        SearchControl.txtSearch.Text = txtDesignNo.Text
    '        SearchControl.txtSearch.Focus()

    '    End If

    'End Sub
#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        pnlHelpGrid.Visible = False

        If bolColorHelp Then
            txtColor.Tag = 0
            txtColor.Text = ""
            txtColor.Focus()
            Exit Sub
        End If

        If bolSizeHelp Then
            txtSize.Tag = 0
            txtSize.Text = ""
            txtSize.Focus()

            Exit Sub
        End If

        If bolCompanyHelp Then
            txtCompany.Tag = 0
            txtCompany.Text = ""
            txtCompany.Focus()
            Exit Sub
        End If

        If bolDesignHelp Then
            txtDesignNo.Tag = 0
            txtDesignNo.Text = ""
            txtDesignNo.Focus()
            Exit Sub
        End If

        If bolItemHelp Then
            txtItem.Tag = 0
            txtItem.Text = ""
            txtItem.Focus()
            Exit Sub
        End If

        If bolLotNoHelp Then
            txtLotNo.Tag = 0
            txtLotNo.Text = ""
            txtLotNo.Focus()
            Exit Sub
        End If


        If bolSupplierHelp Then
            txtSupplier.Tag = 0
            txtSupplier.Text = ""
            txtSupplier.Focus()
            Exit Sub
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Dim OTempTagItemEnt As New Entities.TagItem

        If bolItemHelp Then

            txtItem.Text = r(1)
            txtItem.Tag = r(0)

            oItemEnt = oItemData.SelectSingleRecord(txtItem.Tag)

            If oItemEnt IsNot Nothing Then

                strItemShortName = oItemEnt.ShortName

                oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                If oItemCategoryEnt IsNot Nothing Then

                    btyBarCodeStyle = oItemCategoryEnt.BarCodeStyle

                    oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                    If oUOMEnt IsNot Nothing Then
                        strUOMName = oUOMEnt.Symbol
                        btyCalculatorRequired = oUOMEnt.CalculatorRequired
                        dblCalculatorFactor = oUOMEnt.CalculatorFormula
                    Else
                        btyCalculatorRequired = 0
                        dblCalculatorFactor = 0
                    End If
                Else
                    btyBarCodeStyle = 0
                End If


            End If


            lblUOM.Text = strUOMName


            txtBarcode.Focus()

        ElseIf bolItemHelpByGrid Then

            bolItemHelpByGrid = False


            dgItemDetail.Item(GRID_COLUMN_TAG_ITEMCODE, dgItemDetail.CurrentRow.Index).Value = r(0)
            dgItemDetail.Item(GRID_COLUMN_TAG_ITEMNAME, dgItemDetail.CurrentRow.Index).Value = r(1)


            lblInstruction.Text = ""

        ElseIf bolSizeHelpByGrid Then

            bolSizeHelpByGrid = False


            dgItemDetail.Item(GRID_COLUMN_TAG_SIZECODE, dgItemDetail.CurrentRow.Index).Value = r(0)
            dgItemDetail.Item(GRID_COLUMN_TAG_SIZENAME, dgItemDetail.CurrentRow.Index).Value = r(1)


            lblInstruction.Text = ""

        ElseIf bolColorHelpByGrid Then

            bolColorHelpByGrid = False


            dgItemDetail.Item(GRID_COLUMN_TAG_COLORCODE, dgItemDetail.CurrentRow.Index).Value = r(0)
            dgItemDetail.Item(GRID_COLUMN_TAG_COLORNAME, dgItemDetail.CurrentRow.Index).Value = r(1)


            lblInstruction.Text = ""

        ElseIf bolDesignNoHelpByGrid Then

            bolDesignNoHelpByGrid = False


            dgItemDetail.Item(GRID_COLUMN_TAG_DESIGNCODE, dgItemDetail.CurrentRow.Index).Value = r(0)
            dgItemDetail.Item(GRID_COLUMN_TAG_DESIGNNAME, dgItemDetail.CurrentRow.Index).Value = r(1)


            lblInstruction.Text = ""



        ElseIf bolColorHelp Then

            txtColor.Text = r(1)
            txtColor.Tag = r(0)
            lblInstruction.Text = ""
            txtLotNo.Focus()


        ElseIf bolLotNoHelp Then

            txtLotNo.Text = r(1)
            txtLotNo.Tag = r(0)
            lblInstruction.Text = ""
            txtDesignNo.Focus()


        ElseIf bolSizeHelp Then

            txtSize.Text = r(1)
            txtSize.Tag = r(0)
            lblInstruction.Text = ""

            txtColor.Focus()

        ElseIf bolCompanyHelp Then

            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)

            lblInstruction.Text = ""
            txtSupplier.Focus()


        ElseIf bolSupplierHelp Then
            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)

            txtItem.Focus()
            lblInstruction.Text = ""


        Else
            Exit Sub
        End If

        lblInstruction.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region

#Region " Toolbar Button Click Event "
    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Dim intLoop As Integer
        Dim objDBError As New Business.DBError
        Dim strSecreatCode As String

        Try



            For intLoop = 0 To dgItemDetail.Rows.Count - 1

                With oEnt

                    If Trim(dgItemDetail.Item(GRID_COLUMN_TAG_BARCODE, intLoop).Value) = "" Then
                        Call GenerateBarCode()
                    Else
                        strBarCode = Trim(dgItemDetail.Item(GRID_COLUMN_TAG_BARCODE, intLoop).Value)
                    End If

                    .AllowSellAsFree = CONST_NO
                    .BarCode = strBarCode
                    .BarCodePrinted = CONST_NO
                    .ColorCode = dgItemDetail.Item(GRID_COLUMN_TAG_COLORCODE, intLoop).Value
                    .CompanyCode = txtCompany.Tag
                    .CostPrice = dgItemDetail.Item(GRID_COLUMN_TAG_PURCHASERATE, intLoop).Value
                    .DesignCode = dgItemDetail.Item(GRID_COLUMN_TAG_DESIGNCODE, intLoop).Value

                    .IsDeleted = CONST_NO
                    .IsWeightable = CONST_NO
                    .ItemCode = dgItemDetail.Item(GRID_COLUMN_TAG_ITEMCODE, intLoop).Value

                    If dgItemDetail.Item(GRID_COLUMN_TAG_PURCHASERATE, intLoop).Value > 0 Then
                        .MarkUpPercentage = dgItemDetail.Item(GRID_COLUMN_TAG_MARGINPERCENTAGE, intLoop).Value
                    Else
                        .MarkUpPercentage = 0
                    End If

                    If dgItemDetail.Item(GRID_COLUMN_TAG_DISCOUNTPERCENTAGE, intLoop).Value > 0 Then
                        .DiscountPercentage = dgItemDetail.Item(GRID_COLUMN_TAG_DISCOUNTPERCENTAGE, intLoop).Value
                    Else
                        .DiscountPercentage = 0
                    End If


                    .MarkUpValue = dgItemDetail.Item(GRID_COLUMN_TAG_SELLRATE, intLoop).Value - dgItemDetail.Item(GRID_COLUMN_TAG_PURCHASERATE, intLoop).Value
                    .MaxQuantity = 0
                    .MinQuantity = 0
                    .MinReOrderQuantity = 0
                    .Name = dgItemDetail.Item(GRID_COLUMN_TAG_ITEMNAME, intLoop).Value
                    .Notes = ""
                    .Pcs = dgItemDetail.Item(GRID_COLUMN_TAG_QUANTITY, intLoop).Value
                    .ProductionQuantity = 0
                    .PurchaseCode = 0
                    .PurchaseDate = dtpBillDate.Value
                    .PurchaseDetailCode = 0
                    .PurchasePrice = dgItemDetail.Item(GRID_COLUMN_TAG_PURCHASERATE, intLoop).Value
                    .Quantity = dgItemDetail.Item(GRID_COLUMN_TAG_QUANTITY, intLoop).Value
                    .ReferenceNo = ""
                    .ReOrderQuantityLevel = 0
                    .SaleQuantity = 0
                    .SalesManCommission = 0
                    .PurchaseReturnQuantity = 0
                    .SalesReturnQuantity = 0
                    .CurrentStock = dgItemDetail.Item(GRID_COLUMN_TAG_QUANTITY, intLoop).Value

                    strSecreatCode = ObjInfoCtl.setCostEncryptCharacter(Val(dgItemDetail.Item(GRID_COLUMN_TAG_PURCHASERATE, intLoop).Value))

                    .SecreatCode = strSecreatCode
                    .SellRate = dgItemDetail.Item(GRID_COLUMN_TAG_SELLRATE, intLoop).Value
                    .WholeSalesRate = dgItemDetail.Item(GRID_COLUMN_TAG_WHOLESELLRATE, intLoop).Value
                    .ShortName = dgItemDetail.Item(GRID_COLUMN_TAG_ITEMSHORTNAME, intLoop).Value
                    .SizeCode = dgItemDetail.Item(GRID_COLUMN_TAG_SIZECODE, intLoop).Value
                    .StockEntryType = btyEntryType
                    .SupplierCode = dgItemDetail.Item(GRID_COLUMN_TAG_SUPPLIERCODE, intLoop).Value
                    .SupplierGroupCode = 0
                    .TagPrice = dgItemDetail.Item(GRID_COLUMN_TAG_MRP, intLoop).Value
                    .UserCode = ObjInfoCtl.UserCode
                    .Weight = 0
                    .YearCode = ObjInfoCtl.YearCode
                    .LotNoCode = dgItemDetail.Item(GRID_COLUMN_TAG_LOTNCODE, intLoop).Value
                    .ImageName = dgItemDetail.Item(GRID_COLUMN_TAG_IMAGENAME, intLoop).Value
                    .ProductionHeaderCode = 0
                    .ProductionDetailCode = 0
                    .JobOrderDetailCode = 0
                End With

                If dgItemDetail.Item(GRID_COLUMN_TAG_BARCODESTYLE, intLoop).Value = CONST_BARCODESTYLE_SAME Or Trim(dgItemDetail.Item(GRID_COLUMN_TAG_BARCODE, intLoop).Value) <> "" Then
                    objDBError = oData.InsertManualRecord(oEnt)
                Else
                    For intInnerLoop As Integer = 1 To dgItemDetail.Item(GRID_COLUMN_TAG_QUANTITY, intLoop).Value

                        Call GenerateBarCode()

                        With oEnt
                            .BarCode = strBarCode
                            .Quantity = 1
                            .Pcs = 1
                        End With
                        objDBError = oData.InsertManualRecord(oEnt)
                    Next
                End If

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.Close()
                    Me.Dispose()
                End If

            Next

            Call MsgBox("Record Saved Successfully...!", MsgBoxStyle.Information, Me.Text)
            Call ResetControls()
            Call ResetDetailControls()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Generate BarCode "

    Private Sub GenerateBarCode()
        Dim intMaxCode As Integer
        intMaxCode = oData.SelectMaxCode()

        strBarCode = Format(dtpBillDate.Value.Month, "#00") & _
                     Format(CInt(dtpBillDate.Value.Year.ToString.Substring(2, 2)), "#00") & _
                     Format(intMaxCode, "#00000000")

    End Sub

#End Region

#Region " Text Box Validate Event "
    Private Sub txtMRPPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRPPercentage.Validated
        If Val(txtPurchaseRate.Text) > 0 Then
            If Val(txtMRPPercentage.Text) > 0 Then
                txtMRP.Text = Format(CDbl(txtPurchaseRate.Text) + Math.Round(CDbl(txtPurchaseRate.Text) * CDbl(txtMRPPercentage.Text) * 0.01, 0), "#0.00")
                txtSellRate.Text = Format(CDbl(txtMRP.Text), "#0.00")
                txtWholeSaleRate.Text = Format(CDbl(txtMRP.Text), "#0.00")
            End If
        Else
            txtPurchaseRate.Text = Format(0, "#0.00")
        End If

        txtMRPPercentage.Text = Val(txtMRPPercentage.Text)

    End Sub
    Private Sub txtDiscountPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscountPercentage.Validated
        If Val(txtDiscountPercentage.Text) <> 0 Then
            txtSellRate.Text = Format(CDbl(txtMRP.Text) - Math.Round(Val(txtMRP.Text) * Val(txtDiscountPercentage.Text) * 0.01, 0), "#0.00")
            txtWholeSaleRate.Text = Format(CDbl(txtMRP.Text) - Math.Round(Val(txtMRP.Text) * Val(txtDiscountPercentage.Text) * 0.01, 0), "#0.00")
        End If
    End Sub
    Private Sub txtMRP_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRP.Validated

        If Val(txtMRP.Text) > 0 Then
            txtMRP.Text = Format(CDbl(txtMRP.Text), "#0.00")
            txtSellRate.Text = Format(CDbl(txtMRP.Text), "#0.00")
            txtWholeSaleRate.Text = Format(CDbl(txtMRP.Text), "#0.00")

            If Val(txtPurchaseRate.Text) = 0 Then
                txtPurchaseRate.Text = Math.Round((Val(txtMRP.Text) * 100 / (100 + Val(txtMRPPercentage.Text))), 0)
            Else
                txtMRPPercentage.Text = Format(Math.Round((Val(txtMRP.Text) * 100 / Val(txtPurchaseRate.Text)), 0) - 100, "#0.00")
            End If

        Else
            txtMRP.Text = Format(0, "#0.00")
            txtSellRate.Text = Format(0, "#0.00")
            txtWholeSaleRate.Text = Format(0, "#0.00")

        End If

    End Sub

    Private Sub txtPurchaseRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPurchaseRate.Validated
        If Val(txtPurchaseRate.Text) > 0 Then
            txtPurchaseRate.Text = Format(CDbl(txtPurchaseRate.Text), "#0.00")
        Else
            txtPurchaseRate.Text = Format(0, "#0.00")
        End If
    End Sub

    Private Sub txtQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.Validated
        If Val(txtQuantity.Text) > 0 Then
            txtQuantity.Text = Format(CDbl(txtQuantity.Text), "#0.000")
        Else
            txtQuantity.Text = Format(0, "#0.000")
        End If
    End Sub

#End Region

#Region " Button Detail Add "
    Private Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click
        Dim intRowPosition As Integer
        Try

            If txtItem.Tag = 0 Then
                Call MsgBox("Please Select Item...!", MsgBoxStyle.Information, Me.Text)
                txtItem.Focus()
                Exit Sub
            End If

            If Val(txtQuantity.Text) = 0 Then
                Call MsgBox("Please Enter Quantity...!", MsgBoxStyle.Information, Me.Text)
                txtQuantity.Focus()
                Exit Sub
            End If
            If Val(txtMRP.Text) = 0 Then
                Call MsgBox("Please Enter MRP...!", MsgBoxStyle.Information, Me.Text)
                txtMRP.Focus()
                Exit Sub
            End If
        

            dgItemDetail.Rows.Add(1)

            intRowPosition = dgItemDetail.Rows.Count - 1

            dgItemDetail.Item(GRID_COLUMN_TAG_ITEMCODE, intRowPosition).Value = txtItem.Tag
            dgItemDetail.Item(GRID_COLUMN_TAG_ITEMSHORTNAME, intRowPosition).Value = strItemShortName
            dgItemDetail.Item(GRID_COLUMN_TAG_ITEMNAME, intRowPosition).Value = txtItem.Text
            dgItemDetail.Item(GRID_COLUMN_TAG_BARCODE, intRowPosition).Value = Trim(txtBarcode.Text)

            dgItemDetail.Item(GRID_COLUMN_TAG_SUPPLIERCODE, intRowPosition).Value = txtSupplier.Tag
            dgItemDetail.Item(GRID_COLUMN_TAG_SUPPLIERNAME, intRowPosition).Value = Trim(txtSupplier.Text)

            dgItemDetail.Item(GRID_COLUMN_TAG_SIZECODE, intRowPosition).Value = txtSize.Tag
            dgItemDetail.Item(GRID_COLUMN_TAG_SIZENAME, intRowPosition).Value = txtSize.Text
            dgItemDetail.Item(GRID_COLUMN_TAG_COLORCODE, intRowPosition).Value = txtColor.Tag
            dgItemDetail.Item(GRID_COLUMN_TAG_COLORNAME, intRowPosition).Value = txtColor.Text

            dgItemDetail.Item(GRID_COLUMN_TAG_LOTNCODE, intRowPosition).Value = txtLotNo.Tag
            dgItemDetail.Item(GRID_COLUMN_TAG_LOTNO, intRowPosition).Value = txtLotNo.Text

            dgItemDetail.Item(GRID_COLUMN_TAG_DESIGNCODE, intRowPosition).Value = txtDesignNo.Tag
            dgItemDetail.Item(GRID_COLUMN_TAG_DESIGNNAME, intRowPosition).Value = txtDesignNo.Text
            dgItemDetail.Item(GRID_COLUMN_TAG_QUANTITY, intRowPosition).Value = CDbl(txtQuantity.Text)
            dgItemDetail.Item(GRID_COLUMN_TAG_UOM, intRowPosition).Value = strUOMName
            dgItemDetail.Item(GRID_COLUMN_TAG_PURCHASERATE, intRowPosition).Value = CDbl(txtPurchaseRate.Text)
            dgItemDetail.Item(GRID_COLUMN_TAG_MRP, intRowPosition).Value = CDbl(txtMRP.Text)
            dgItemDetail.Item(GRID_COLUMN_TAG_DISCOUNTPERCENTAGE, intRowPosition).Value = Val(txtDiscountPercentage.Text)
            dgItemDetail.Item(GRID_COLUMN_TAG_SELLRATE, intRowPosition).Value = CDbl(txtSellRate.Text)
            dgItemDetail.Item(GRID_COLUMN_TAG_WHOLESELLRATE, intRowPosition).Value = CDbl(txtWholeSaleRate.Text)
            dgItemDetail.Item(GRID_COLUMN_TAG_MARGINPERCENTAGE, intRowPosition).Value = CDbl(txtMRPPercentage.Text)
            dgItemDetail.Item(GRID_COLUMN_TAG_BARCODESTYLE, intRowPosition).Value = btyBarCodeStyle
            dgItemDetail.Item(GRID_COLUMN_TAG_IMAGENAME, intRowPosition).Value = ""

            dblTotalQuantity += dgItemDetail.Item(GRID_COLUMN_TAG_QUANTITY, intRowPosition).Value

            dgStockSummary.Columns(GRID_COLUMN_TAG_COLORNAME).HeaderText = Format(dblTotalQuantity, "#0.000")

            Call ResetDetailControls()

            txtBarcode.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub dgItemDetail_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemDetail.CellDoubleClick

        If e.ColumnIndex = GRID_COLUMN_TAG_ITEMNAME Then

            bolItemHelp = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolCompanyHelp = False
            bolItemHelpByGrid = True
            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            SearchControl.dtTable = dtbItem
            SearchControl.HelpField = "ItemName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Item Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()

        ElseIf e.ColumnIndex = GRID_COLUMN_TAG_DESIGNNAME Then

            bolSizeHelp = False
            bolItemHelp = False
            bolItemHelpByGrid = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolCompanyHelp = False

            bolDesignNoHelpByGrid = True
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = False

            SearchControl.dtTable = dtbDesignNo
            SearchControl.HelpField = "DesignNoName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            lblHelpName.Text = "Design No Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()

        ElseIf e.ColumnIndex = GRID_COLUMN_TAG_SIZENAME Then

            bolSizeHelp = False
            bolItemHelp = False
            bolItemHelpByGrid = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolCompanyHelp = False

            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = True
            bolColorHelpByGrid = False

            SearchControl.dtTable = dtbSize
            SearchControl.HelpField = "SizeName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            lblHelpName.Text = "Size Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
        ElseIf e.ColumnIndex = GRID_COLUMN_TAG_COLORNAME Then
            bolItemHelp = False
            bolItemHelpByGrid = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolCompanyHelp = False

            bolDesignNoHelpByGrid = False
            bolSizeHelpByGrid = False
            bolColorHelpByGrid = True

            SearchControl.dtTable = dtbColor
            SearchControl.HelpField = "ColorName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            lblHelpName.Text = "Color Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()

        End If
    End Sub

    Private Sub dgItemDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemDetail.CellEndEdit

        Dim dblPurchaseRate As Double
        Dim dblMarkupPercentage As Double
        Dim dblMRP As Double

        Try
            dblPurchaseRate = dgItemDetail.Item(GRID_COLUMN_TAG_PURCHASERATE, dgItemDetail.CurrentRow.Index).Value
            dblMarkupPercentage = dgItemDetail.Item(GRID_COLUMN_TAG_MARGINPERCENTAGE, dgItemDetail.CurrentRow.Index).Value
            dblMRP = dgItemDetail.Item(GRID_COLUMN_TAG_MRP, dgItemDetail.CurrentRow.Index).Value

            If e.ColumnIndex = GRID_COLUMN_TAG_QUANTITY Then
                dblTotalQuantity = 0

                For Intx As Integer = 0 To dgItemDetail.RowCount - 1
                    dblTotalQuantity += dgItemDetail.Item(GRID_COLUMN_TAG_QUANTITY, Intx).Value
                Next

                dgStockSummary.Columns(GRID_COLUMN_TAG_COLORNAME).HeaderText = Format(dblTotalQuantity, "#0.00")

            ElseIf e.ColumnIndex = GRID_COLUMN_TAG_PURCHASERATE Then

                dgItemDetail.Item(GRID_COLUMN_TAG_MRP, dgItemDetail.CurrentRow.Index).Value = Format(Math.Round((dblPurchaseRate * dblMarkupPercentage * 0.01) + dblPurchaseRate, 0), "#0.00")

            ElseIf e.ColumnIndex = GRID_COLUMN_TAG_MRP Then
                dgItemDetail.Item(GRID_COLUMN_TAG_MARGINPERCENTAGE, dgItemDetail.CurrentRow.Index).Value = Format(Math.Round((dblMRP * 100 / dblPurchaseRate), 0) - 100, "#0.00")
            ElseIf e.ColumnIndex = GRID_COLUMN_TAG_MARGINPERCENTAGE Then
                dgItemDetail.Item(GRID_COLUMN_TAG_MRP, dgItemDetail.CurrentRow.Index).Value = Format(Math.Round(dblPurchaseRate + (dblPurchaseRate * dblMarkupPercentage * 0.01), 0), "#0.00")
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dgItemDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgItemDetail.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dblTotalQuantity = dblTotalQuantity - dgItemDetail.Item(GRID_COLUMN_TAG_QUANTITY, dgItemDetail.CurrentRow.Index).Value
                dgStockSummary.Columns(GRID_COLUMN_TAG_COLORNAME).HeaderText = Format(dblTotalQuantity, "#0.00")
                dgItemDetail.Rows.Remove(dgItemDetail.CurrentRow)
            End If
        End If
    End Sub

    Private Sub dgItemDetail_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemDetail.CellClick

        Dim strStartUpPath As String

        If e.ColumnIndex = GRID_COLUMN_TAG_IMAGE Then
            strImageName = dgItemDetail.Item(GRID_COLUMN_TAG_IMAGENAME, dgItemDetail.CurrentRow.Index).Value
            grpItemImage.Visible = True
            grpItemImage.BringToFront()

            strStartUpPath = Application.StartupPath

            If File.Exists(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & strImageName) Then
                picItemImage.BackgroundImage = New Bitmap(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oEnt.ImageName)
                picItemImage.BackgroundImageLayout = ImageLayout.Stretch
            Else
                picItemImage.BackgroundImage = Nothing
            End If
            btnBrowseItemImage.Focus()
        End If

    End Sub

#Region " Design No Validated "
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

                        dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

                    Else
                        txtDesignNo.Text = ""
                    End If

                End If
            Else
                txtDesignNo.Tag = 0
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Lot No Validated "
    'Private Sub txtLotNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLotNo.Validated
    '    Dim myDataView As DataView
    '    Dim objDBError As New Business.DBError

    '    Try

    '        If txtLotNo.Text <> "" Then

    '            myDataView = New DataView(dtbLotNo)
    '            myDataView.RowFilter = "LotNoName Like '" & txtLotNo.Text & "'"

    '            If myDataView.Count > 0 Then
    '                txtLotNo.Tag = myDataView.Item(0)("LotNoCode")
    '            Else
    '                If MsgBox("Do You Want To Add New Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

    '                    With oLotNoEnt
    '                        .Name = txtLotNo.Text
    '                        .UserCode = ObjInfoCtl.UserCode
    '                    End With

    '                    objDBError = oLotNoData.InsertRecord(oLotNoEnt)

    '                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
    '                        Call MsgBox(objDBError.ErrorDesc)
    '                    Else
    '                        txtLotNo.Tag = objDBError.ReturnCode
    '                    End If

    '                    dtbLotNo = oLotNoData.SelectAllRecord()

    '                Else
    '                    txtLotNo.Text = ""
    '                    txtLotNo.Tag = 0
    '                End If

    '            End If
    '        Else
    '            txtLotNo.Tag = 0
    '        End If

    '    Catch ex As Exception
    '        Call MsgBox(ex.Message)
    '    End Try
    'End Sub
#End Region


#Region " Picture Add / Remove Button Click "

    Private Sub btnClearImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearImage.Click
        picItemImage.BackgroundImage = Nothing
        strImageName = ""
        dgItemDetail.Item(GRID_COLUMN_TAG_IMAGENAME, dgItemDetail.CurrentRow.Index).Value = strImageName
        dgItemDetail.Item(GRID_COLUMN_TAG_IMAGE, dgItemDetail.CurrentRow.Index).Value = ""
        grpItemImage.Visible = False
    End Sub

    Private Sub btnBrowseItemImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowseItemImage.Click

        dlgOpenFile.Filter = "Image Files|*.jpg"
        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath
        dlgOpenFile.FileName = ""

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picItemImage.BackgroundImage = Image.FromFile(dlgOpenFile.FileName)
            picItemImage.BackgroundImageLayout = ImageLayout.Stretch
            strImageName = dlgOpenFile.SafeFileName
        Else
            picItemImage.BackgroundImage = Nothing
            strImageName = ""
        End If

    End Sub
    Private Sub btnImageOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImageOk.Click

        dgItemDetail.Item(GRID_COLUMN_TAG_IMAGENAME, dgItemDetail.CurrentRow.Index).Value = strImageName
        dgItemDetail.Item(GRID_COLUMN_TAG_IMAGE, dgItemDetail.CurrentRow.Index).Value = "Y"
        picItemImage.BackgroundImage = Nothing
        grpItemImage.Visible = False

    End Sub

#End Region

#Region " Form Close Event "
    Private Sub frmMain_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        If dgItemDetail.RowCount > 0 Then
            If MsgBox("Do You Want To Save Data ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                Call btnSave_Click(sender, e)
            End If
        End If
    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolColorHelp Then
                txtColor.Tag = 0
                txtColor.Text = ""
                txtColor.Focus()
                Exit Sub
            End If

            If bolSizeHelp Then
                txtSize.Tag = 0
                txtSize.Text = ""
                txtSize.Focus()

                Exit Sub
            End If

            If bolCompanyHelp Then
                txtCompany.Tag = 0
                txtCompany.Text = ""
                txtCompany.Focus()
                Exit Sub
            End If

            If bolDesignHelp Then
                txtDesignNo.Tag = 0
                txtDesignNo.Text = ""
                txtDesignNo.Focus()
                Exit Sub
            End If

            If bolItemHelp Then
                txtItem.Tag = 0
                txtItem.Text = ""
                txtItem.Focus()
                Exit Sub
            End If

            If bolLotNoHelp Then
                txtLotNo.Tag = 0
                txtLotNo.Text = ""
                txtLotNo.Focus()
                Exit Sub
            End If


            If bolSupplierHelp Then
                txtSupplier.Tag = 0
                txtSupplier.Text = ""
                txtSupplier.Focus()
                Exit Sub
            End If

        End If

    End Sub
     
End Class

