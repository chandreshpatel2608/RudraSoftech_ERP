#Region " Imports "

Imports Business
Imports Entities
Imports System.Collections.Generic
Imports System.IO
Imports Microsoft.Reporting.WinForms


#End Region

Public Class frmStock

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_TAG_ITEM_CODE As Byte = 0
    Const GRID_COLUMN_TAG_ITEM_BARCODE As Byte = 1
    Const GRID_COLUMN_TAG_ITEM_SHORTNAME As Byte = 2
    Const GRID_COLUMN_TAG_ITEM_NAME As Byte = 3
    Const GRID_COLUMN_TAG_ITEM_MRP As Byte = 4
    Const GRID_COLUMN_TAG_ITEM_QUANTITY As Byte = 5
    Const GRID_COLUMN_TAG_ITEM_SUPPLIERGROUP As Byte = 6
    Const GRID_COLUMN_TAG_ITEM_REFERENCENO As Byte = 7
    Const GRID_COLUMN_TAG_ITEM_SIZE As Byte = 8
    Const GRID_COLUMN_TAG_ITEM_IMAGE As Byte = 9
    Const GRID_COLUMN_TAG_ITEM_COMPANY As Byte = 10

#End Region

#Region " Constant For Free Uten Grid "
    Const GRID_COLUMN_FREEITEM_ROWSTATUS As Byte = 0
    Const GRID_COLUMN_FREEITEM_CODE As Byte = 1
    Const GRID_COLUMN_FREEITEM_HEADERCODE As Byte = 2
    Const GRID_COLUMN_FREEITEM_TAGITEMCODE As Byte = 3
    Const GRID_COLUMN_FREEITEM_TAGITEMNAME As Byte = 4
    Const GRID_COLUMN_FREEITEM_UNIT As Byte = 5
#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer
    Dim btyEntryType As Byte
    Dim oData As New Business.TagItem
    Dim oEnt As New Entities.TagItem

    Dim dtbTagItem As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim dblTagPrice As Double

    'Business Objects
    Dim oItemData As New Business.Item
    Dim oItemEnt As New Entities.Item

    Dim oColorData As New Business.Color
    Dim oColorEnt As New Entities.Color

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size

    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo

    Dim oSupplierData As New Business.Supplier
    Dim oSupplierEnt As New Entities.Supplier

    Dim oCostMethodData As New Business.CostEncryptMethod
    Dim oCostMethodEnt As New Entities.CostEncryptMethod

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    'Tables

    Dim dtbItem As New DataTable
    Dim dtbColor As New DataTable
    Dim dtbSize As New DataTable
    Dim dtbDesignNo As New DataTable
    Dim dtbSupplier As New DataTable
    Dim dtbCompany As New DataTable
    Dim dtbLotNo As New DataTable

    Dim bolItemHelp As Boolean = False
    Dim bolColorHelp As Boolean = False
    Dim bolSizeHelp As Boolean = False
    Dim bolDesignHelp As Boolean = False
    Dim bolSupplierHelp As Boolean = False
    Dim bolReferenceNoHelp As Boolean = False
    Dim bolItemHistory As Boolean = False
    Dim bolCompanyHelp As Boolean = False
    Dim bolLotNoHelp As Boolean = False

    Dim strCodeSupplierGroup As String

    Dim intCostPriceRs As Integer
    Dim dblCostPricePaisa As String

    Dim myDataView As DataView
    Dim dblOrigionalQuantity As Double

    'For Calculator
    Dim oItemCategoryEnt As New Entities.ItemCategory
    Dim oItemCategoryData As New Business.ItemCategory
    Dim oUOMEnt As New Entities.UOM
    Dim oUOMData As New Business.UOM
    Dim btyCalculatorRequired As Byte
    Dim dblCalculatorFactor As Double

    Dim btyBarCodeStyle As Byte
    'Dim strBarCode As String = String.Empty

    Dim strImageName As String = String.Empty

    Dim bolPanelHideByEscape As Boolean = False
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            Call ResetControls()

            dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            dtbSupplier = oSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            oCostMethodEnt = oCostMethodData.SelectAllRecord()
            dtbCompany = oCompanyData.SelectAllRecord()
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)



            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            SetToolBarButton(frmMode.Add)
            TabControlMain.SelectTab(1)
            'btnItemHelp.Focus()
            txtItem.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#Region " Form Keydown Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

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

            End If

            If bolLotNoHelp Then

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
                    lblHelpName.Text = " Lot No Help"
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

#End Region

#Region " Reset Control "

    Public Sub ResetControls()

        With Me
            .txtShortName.Text = ""
            .txtName.Text = ""
            .txtItem.Text = ""
            .txtItem.Tag = 0
            .txtSize.Text = ""
            .txtSize.Tag = 0
            .txtLotNo.Tag = 0
            .txtLotNo.Text = ""
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            '.strBarCode = ""

            .txtColor.Text = ""
            .txtColor.Tag = 0

            .txtDesignNo.Text = ""
            .txtDesignNo.Tag = 0

            .txtCostPrice.Text = Format(0, "#0.00")
            .txtPurchaseRate.Text = Format(0, "#0.00")
            .txtAdditionalCharges.Text = Format(0, "#0.00")
            .txtDiscountPercentage.Text = Format(0, "#0.00")
            .txtProfitAmount.Text = Format(0, "#0.00")
            .txtMRP.Text = Format(0, "#0.00")
            .txtSellRate.Text = Format(0, "#0.00")
            .txtWholeSalesRate.Text = Format(0, "#0.00")
            .txtQuantity.Text = Format(1, "#0.00")
            .txtPcs.Text = Format(1, "#0.00")
            .txtRemainingStock.Text = Format(0, "#0.00")
            .txtProductionQuantity.Text = Format(0, "#0.00")

            .txtSalesReturnQuantity.Text = Format(0, "#0.00")
            .txtPurchaseReturnQuantity.Text = Format(0, "#0.00")
            .txtRemainingStock.Text = Format(1, "#0.00")


            .txtProfitPercentage.Text = Format(0, "#0.00")

            .txtReferenceNo.Text = ""

            .txtSupplier.Text = ""
            .txtSupplier.Tag = 0

            .txtDiscountPercentage.Text = Format(0, "#0.00")

            .dtpBillDate.Value = Date.Today

            .chkIsWeightable.Checked = False
            .chkAllowToSellAsFree.Checked = False
            .txtWeight.Text = Format(0, "#0.000")

            .txtMaximumQuantity.Text = Format(0, "#0.00")
            .txtMinimumQuantity.Text = Format(0, "#0.00")
            .txtReOrderQuantityLevel.Text = Format(0, "#0.00")
            .txtMinimumReorderQuantity.Text = Format(0, "#0.00")
            .txtSalesManCommission.Text = Format(0, "#0.00")

            .dlgOpenFile.FileName = ""
            lblCostEncryptCharacter.Text = ""
            .picItemImage.BackgroundImage = Nothing
            tabControlDetail.SelectTab(0)
            .btnCalculator.Enabled = False

            .txtPcs.Visible = True
            .lblPCs.Visible = True

            .strImageName = ""
            picItemImage.BackgroundImage = Nothing

            Call GenerateBarCode()

            '.btnItemHelp.Focus()
            .txtItem.Focus()

        End With

    End Sub

#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)
        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray

            Me.tabEntry.BackColor = Drawing.Color.LightGray
            Me.tabSearch.BackColor = Drawing.Color.LightGray
            Me.pnlHelpGrid.BackColor = Drawing.Color.LightGray
            Me.pnlGeneralTab.BackColor = Drawing.Color.LightGray
            Me.pnlAdditionalDetailTab.BackColor = Drawing.Color.LightGray
            Me.pnlSeach.BackColor = Drawing.Color.LightGray
            btyEntryType = btyPassEntryType


            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
            End If

        Else

            Me.BackColor = Drawing.Color.RosyBrown

            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlHelpGrid.BackColor = Drawing.Color.RosyBrown

            Me.pnlGeneralTab.BackColor = Drawing.Color.RosyBrown
            Me.pnlAdditionalDetailTab.BackColor = Drawing.Color.RosyBrown
            Me.pnlSeach.BackColor = Drawing.Color.RosyBrown
            btyEntryType = btyPassEntryType

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
            End If

        End If
    End Sub
#End Region

#Region " Set Toolbar Buttons "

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
        btnPrintSeperator.Visible = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False
            btnPrint.Visible = False
            btnPrintSeperator.Visible = False
        ElseIf mode = frmMode.Search Then
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            'btnDelete.Visible = False
            'btnDeleteSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False
        ElseIf mode = frmMode.View Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False
            btnPrint.Visible = False
            btnPrintSeperator.Visible = False
        End If
    End Sub

#End Region

#Region "Methods"

#Region " Get Record Detail "

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim strStartUpPath As String

        Try

            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me

                .txtCompany.Tag = oEnt.CompanyCode

                oCompanyEnt = oCompanyData.SelectSingleRecord(oEnt.CompanyCode)
                If oCompanyEnt IsNot Nothing Then
                    .txtCompany.Text = oCompanyEnt.Name
                Else
                    .txtCompany.Text = ""
                    oCompanyEnt = New Entities.Company
                End If

                .txtColor.Tag = oEnt.ColorCode

                oColorEnt = oColorData.SelectSingleRecord(oEnt.ColorCode)
                If oColorEnt IsNot Nothing Then
                    .txtColor.Text = oColorEnt.Name
                Else
                    .txtColor.Text = ""
                End If

                txtDesignNo.Tag = oEnt.DesignCode
                oDesignNoEnt = oDesignNoData.SelectSingleRecord(oEnt.DesignCode)
                If oDesignNoEnt IsNot Nothing Then
                    .txtDesignNo.Text = oDesignNoEnt.Name
                Else
                    .txtDesignNo.Text = ""
                End If


                .txtLotNo.Tag = oEnt.LotNoCode

                oLotNoEnt = oLotNoData.SelectSingleRecord(oEnt.LotNoCode)
                If oLotNoEnt IsNot Nothing Then
                    .txtLotNo.Text = oLotNoEnt.Name
                Else
                    .txtLotNo.Text = ""
                End If

                .txtCostPrice.Text = Format(CDbl(oEnt.CostPrice), "#0.00")
                .txtPurchaseRate.Text = Format(CDbl(oEnt.PurchasePrice), "#0.00")
                .txtAdditionalCharges.Text = Format(CDbl(txtCostPrice.Text) - CDbl(txtPurchaseRate.Text), "#0.00")

                .txtDiscountPercentage.Text = Format(CDbl(oEnt.DiscountPercentage), "#0.00")
                .txtItem.Tag = oEnt.ItemCode

                oItemEnt = oItemData.SelectSingleRecord(oEnt.ItemCode)
                If oItemEnt IsNot Nothing Then
                    .txtItem.Text = oItemEnt.Name
                Else
                    .txtItem.Text = ""
                End If

                .txtProfitAmount.Text = Format(CDbl(oEnt.MarkUpValue), "#0.00")
                .txtProfitPercentage.Text = Format(Math.Round((100 * CDbl(txtProfitAmount.Text)) / CDbl(txtCostPrice.Text), 2), "#0.00")

                .txtMRP.Text = Format(CDbl(oEnt.TagPrice), "#0.00")
                .txtSellRate.Text = Format(CDbl(oEnt.SellRate), "#0.00")
                .txtWholeSalesRate.Text = Format(CDbl(oEnt.WholeSalesRate), "#0.00")
                .txtName.Text = oEnt.Name

                .txtQuantity.Text = Format(CDbl(oEnt.Quantity), "#0.00")
                .txtPcs.Text = Format(CDbl(oEnt.Pcs), "#0.00")

                .txtPcs.Visible = False
                .lblPCs.Visible = False

                .txtSaleQuantity.Text = Format(CDbl(oEnt.SaleQuantity), "#0.00")
                .txtSalesReturnQuantity.Text = Format(CDbl(oEnt.SalesReturnQuantity), "#0.00")
                .txtPurchaseReturnQuantity.Text = Format(CDbl(oEnt.PurchaseReturnQuantity), "#0.00")
                .txtProductionQuantity.Text = Format(oEnt.ProductionQuantity, "#0.00")

                .txtRemainingStock.Text = Format(CDbl(oEnt.CurrentStock), "#0.00")

                .txtReferenceNo.Text = oEnt.ReferenceNo
                .txtShortName.Text = oEnt.ShortName

                .txtSize.Tag = oEnt.SizeCode

                oSizeEnt = oSizeData.SelectSingleRecord(oEnt.SizeCode)
                If oSizeEnt IsNot Nothing Then
                    .txtSize.Text = oSizeEnt.Name
                Else
                    .txtSize.Text = ""
                End If

                .txtSupplier.Tag = oEnt.SupplierCode

                oSupplierEnt = oSupplierData.SelectSingleRecord(oEnt.SupplierCode)
                If oSupplierEnt IsNot Nothing Then
                    .txtSupplier.Text = oSupplierEnt.Name
                Else
                    .txtSupplier.Text = ""
                End If

                .dtpBillDate.Value = oEnt.PurchaseDate


                dblOrigionalQuantity = oEnt.Quantity

                intCostPriceRs = Math.Round(Val(txtCostPrice.Text), 0)

                intCostPriceRs = Int(txtCostPrice.Text)
                dblCostPricePaisa = Format(Val(txtCostPrice.Text) - intCostPriceRs, "#0.00")
                dblCostPricePaisa = dblCostPricePaisa.ToString.Replace(".", "")
                dblCostPricePaisa = Format(CDbl(dblCostPricePaisa), "#000")

                .chkIsWeightable.Checked = IIf(oEnt.IsWeightable = CONST_YES, True, False)
                .chkAllowToSellAsFree.Checked = IIf(oEnt.AllowSellAsFree = CONST_YES, True, False)
                .txtWeight.Text = Format(CDbl(oEnt.Weight), "#0.000")

                .txtMaximumQuantity.Text = Format(Val(oEnt.MaxQuantity), "#0.00")
                .txtMinimumQuantity.Text = Format(Val(oEnt.MinQuantity), "#0.00")
                .txtReOrderQuantityLevel.Text = Format(Val(oEnt.ReOrderQuantityLevel), "#0.00")
                .txtMinimumReorderQuantity.Text = Format(Val(oEnt.MinReOrderQuantity), "#0.00")

                .lblCostEncryptCharacter.Text = oEnt.SecreatCode

                .txtSalesManCommission.Text = Format(oEnt.SalesManCommission, "#0.00")

                strStartUpPath = Application.StartupPath

                If File.Exists(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oEnt.ImageName) Then
                    picItemImage.BackgroundImage = New Bitmap(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oEnt.ImageName)
                    picItemImage.BackgroundImageLayout = ImageLayout.Stretch
                Else
                    picItemImage.BackgroundImage = Nothing
                End If


                .lblRemainingQuantity.Visible = True
                .txtRemainingStock.Visible = True
                .lblProduction.Visible = True
                .txtProductionQuantity.Visible = True
                .lblSaleQuantity.Visible = True
                .txtSaleQuantity.Visible = True


                txtBarcode.Text = oEnt.BarCode

            End With

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Validate Data "

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True

        If txtItem.Tag = 0 Then
            Call MsgBox("Please Select Item..!", MsgBoxStyle.Information, Me.Text)
            'btnItemHelp.Focus()
            txtItem.Focus()
            RetVal = False
            Return RetVal
        End If

        If Val(txtQuantity.Text) = 0 Then
            Call MsgBox("Please Enter Quantity..!", MsgBoxStyle.Information, Me.Text)
            txtQuantity.Focus()
            RetVal = False
            Return RetVal
        End If

        Return RetVal
        If txtColor.Text = "" Then
            txtItem.Tag = 0
        End If
        If txtCompany.Text = "" Then
            txtCompany.Tag = 0
        End If
        If txtDesignNo.Text = "" Then
            txtDesignNo.Tag = 0
        End If
        If txtLotNo.Text = "" Then
            txtLotNo.Tag = 0
        End If
        If txtSupplier.Text = "" Then
            txtSupplier.Tag = 0
        End If
        If txtSize.Text = "" Then
            txtSize.Tag = 0
        End If

    End Function

#End Region

#Region " Save Data "

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then

                If bolAddRecord Then
                    Call GenerateBarCode()
                End If

                With oEnt

                    .BarCode = txtBarcode.Text
                    .BarCodePrinted = CONST_NO
                    .ColorCode = txtColor.Tag
                    .CompanyCode = txtCompany.Tag
                    .CostPrice = CDbl(txtCostPrice.Text)
                    .PurchasePrice = CDbl(txtPurchaseRate.Text)
                    .DiscountPercentage = CDbl(txtDiscountPercentage.Text)
                    .ItemCode = txtItem.Tag
                    .MarkUpValue = CDbl(txtProfitAmount.Text)
                    .Name = txtName.Text
                    .Notes = ""
                    .PurchaseCode = 0
                    .PurchaseDetailCode = 0
                    .PurchaseDate = dtpBillDate.Value
                    .Quantity = txtQuantity.Text
                    .Pcs = txtPcs.Text
                    .ReferenceNo = txtReferenceNo.Text
                    .SaleQuantity = 0
                    .SellRate = CDbl(txtSellRate.Text)
                    .WholeSalesRate = CDbl(txtWholeSalesRate.Text)
                    .ShortName = txtShortName.Text
                    .SizeCode = txtSize.Tag
                    .DesignCode = txtDesignNo.Tag
                    .SupplierCode = txtSupplier.Tag
                    .SupplierGroupCode = 0
                    .TagPrice = CDbl(txtMRP.Text)
                    .UserCode = ObjInfoCtl.UserCode
                    .YearCode = ObjInfoCtl.YearCode
                    .IsWeightable = IIf(chkIsWeightable.Checked, CONST_YES, CONST_NO)
                    .AllowSellAsFree = IIf(chkAllowToSellAsFree.Checked, CONST_YES, CONST_NO)
                    .Weight = CDbl(txtWeight.Text)
                    .MaxQuantity = CDbl(Val(txtMaximumQuantity.Text))
                    .MinQuantity = CDbl(Val(txtMinimumQuantity.Text))
                    .ReOrderQuantityLevel = CDbl(Val(txtReOrderQuantityLevel.Text))
                    .MinQuantity = CDbl(Val(txtMinimumReorderQuantity.Text))
                    .SecreatCode = lblCostEncryptCharacter.Text
                    .StockEntryType = btyEntryType
                    .SalesManCommission = CDbl(txtSalesManCommission.Text) 
                    .LotNoCode = txtLotNo.Tag

                    .SalesReturnQuantity = CDbl(txtSalesReturnQuantity.Text)
                    .PurchaseReturnQuantity = CDbl(txtPurchaseReturnQuantity.Text)
                    .ProductionQuantity = CDbl(txtProductionQuantity.Text)
                    .CurrentStock = CDbl(txtRemainingStock.Text)

                    .ImageName = strImageName
                    .ProductionHeaderCode = 0
                    .ProductionDetailCode = 0
                    .JobOrderDetailCode = 0

                End With


                If bolAddRecord Then

                    If btyBarCodeStyle = CONST_BARCODESTYLE_SAME Then
                        objDBError = oData.InsertManualRecord(oEnt)
                    Else
                        'For intLoop As Integer = 1 To Val(txtQuantity.Text)
                        '    Call GenerateBarCode()
                        '    With oEnt
                        '        .BarCode = strBarCode
                        '        .Quantity = 1
                        '        .Pcs = 1
                        '    End With
                        '    objDBError = oData.InsertManualRecord(oEnt)
                        'Next
                    End If

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode

                        'Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        If MsgBox("Record Added Successfully...! Do You Want To Reset Detail", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                            DialogResult = Windows.Forms.DialogResult.OK
                            Call ResetControls()
                            'btnSupplierHelp.Focus()
                            txtSupplier.Focus()

                        Else
                            With Me
                                Call GenerateBarCode()
                                .txtSize.Text = ""
                                .txtSize.Tag = 0

                                '.strBarCode = ""

                                .txtDesignNo.Text = ""
                                .txtDesignNo.Tag = 0

                                .txtLotNo.Text = ""
                                .txtLotNo.Tag = 0

                                '.txtCostPrice.Text = Format(0, "#0.00")
                                '.txtPurchaseRate.Text = Format(0, "#0.00")
                                '.txtAdditionalCharges.Text = Format(0, "#0.00")
                                '.txtDiscountPercentage.Text = Format(0, "#0.00")
                                '.txtProfitAmount.Text = Format(0, "#0.00")
                                '.txtMRP.Text = Format(0, "#0.00")
                                '.txtSellRate.Text = Format(0, "#0.00")
                                .txtQuantity.Text = Format(1, "#0.00")
                                .txtPcs.Text = Format(1, "#0.00")
                                .txtRemainingStock.Text = Format(0, "#0.00")

                                .txtProfitPercentage.Text = Format(0, "#0.00")

                                .txtReferenceNo.Text = ""
                                .chkIsWeightable.Checked = False
                                .chkAllowToSellAsFree.Checked = False
                                .txtWeight.Text = Format(0, "#0.000")

                                .txtMaximumQuantity.Text = Format(0, "#0.00")
                                .txtMinimumQuantity.Text = Format(0, "#0.00")
                                .txtReOrderQuantityLevel.Text = Format(0, "#0.00")
                                .txtMinimumReorderQuantity.Text = Format(0, "#0.00")
                                .txtSalesManCommission.Text = Format(0, "#0.00")

                                .dlgOpenFile.FileName = ""
                                'lblCostEncryptCharacter.Text = ""
                                .picItemImage.BackgroundImage = Nothing
                                tabControlDetail.SelectTab(0)
                                '.btnCalculator.Enabled = False
                                'btnSizeHelp.Focus()
                                txtSize.Focus()
                            End With


                        End If


                        bolAddRecord = True
                        bolEditRecord = False

                    End If

                    SetToolBarButton(frmMode.Add)
                    tabControlDetail.SelectTab(0)

                Else

                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK

                        Call ResetControls()

                        'btnSupplierHelp.Focus()
                        txtSupplier.Focus()
                        bolAddRecord = True
                        bolEditRecord = False
                        SetToolBarButton(frmMode.Search)
                        TabControlMain.SelectTab(1)
                    End If


                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function

#End Region

#End Region

#Region " Slip Decimal "

    Private Sub SlipDecimal(ByVal Number As Decimal)
        intCostPriceRs = Int(Number)
        dblCostPricePaisa = Number - intCostPriceRs
        dblCostPricePaisa = dblCostPricePaisa.ToString.Replace(".", "")
        dblCostPricePaisa = Format(CDbl(dblCostPricePaisa), "#000")
    End Sub

#End Region

#Region "Toolbar Button Events"

#Region " Add Click "

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        TabControlMain.SelectTab(0)
        Call ResetControls()

    End Sub
#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_TAG_ITEM_CODE, dgSearch.CurrentRow.Index).Value)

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
        Dim dlgResult As DialogResult

        Try

            If ObjInfoCtl.UserType = CONST_USERTYPE_ADMIN Then

                dlgResult = MessageBox.Show("Delete Selected Record(s): ?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    For intI As Integer = 0 To dgSearch.RowCount - 1
                        If dgSearch.Rows(intI).Selected Then
                            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_TAG_ITEM_CODE, intI).Value)
                            If intSelectedCode <> 0 Then
                                objDBError = oData.DeleteRecord(intSelectedCode)
                                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                    MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                    "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Sub
                                End If
                            End If
                        End If
                    Next
                    Call LoadDataInGrid()
                End If
            Else
                Call MsgBox("You Are Not Authorized To Delete Stock...!")
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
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

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Call SaveData()
    End Sub
#End Region

#Region " Print Click "

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Call GetStockAnalysisData()

    End Sub
#End Region

    Private Sub GetStockAnalysisData()

        Dim strSQL As New System.Text.StringBuilder
        Dim dtbReportData As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Try


            strSQL.Append("SELECT   ISNULL(mstItemCategory.Name,'') As ItemCategoryName, " & _
                          "         ISNULL(mstBrand.Name,'') As BrandName, " & _
                          "         ISNULL(mstDepartment.Name,'') as DepartmentName, " & _
                          "         ISNULL(mstStyle.Name,'') As StyleName, " & _
                          "         ISNULL(mstPattern.Name,'') As PatternName, " & _
                          "         ISNULL(mstSize.Name,'') As SizeName, " & _
                          "         ISNULL(mstColor.Name,'') As ColorName, " & _
                          "         ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                          "         ISNULL(mstLotNo.Name,'') As LotNo, " & _
                          "         ISNULL(mstSupplier.Name,'') As SupplierName, " & _
                          "         ISNULL(mstCity.Name,'') As CityName, " & _
                          "         mstTagItem.BarCode As BarCode, " & _
                          "         mstTagItem.ShortName As ItemShortName, " & _
                          "         mstTagItem.Name As ItemName, " & _
                          "         mstTagItem.Quantity As PurchaseQuantity, " & _
                          "         mstTagItem.PurchaseReturnQuantity As PurchaseReturnQuantity, " & _
                          "         mstTagItem.SalesReturnQuantity As SalesReturnQuantity, " & _
                          "         mstTagItem.SaleQuantity As SaleQuantity, " & _
                          "         mstTagItem.CurrentStock As RemainingQuantity, " & _
                          "         mstTagItem.PurchasePrice, " & _
                          "         mstTagItem.PurchaseDate, " & _
                          "         mstTagItem.TagPrice " & _
                          "FROM     mstTagItem " & _
                          "         LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
                          "         LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                          "         LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code " & _
                          "         LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
                          "         LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
                          "         LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
                          "         LEFT JOIN mstUOM ON mstItemCategory.UOMCode = mstUOM.Code " & _
                          "         LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                          "         LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                          "         LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                          "         LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code " & _
                          "         LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code  " & _
                          "         LEFT JOIN mstCity ON mstSupplier.CityCode = mstCity.Code		 " & _
                        "WHERE	    mstTagItem.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND mstTagItem.IsDeleted = 0 AND mstTagItem.CurrentStock > 0")


            strSQL.Append(" ORDER BY mstTagItem.Code")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            If dtbReportData.Rows.Count > 0 Then

                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_STOCK_ANALYSIS_ENGLISH.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_STOCK_ANALYSIS_ENGLISH.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_STOCK_ANALYSIS_ENGLISH.rdlc"
                End If
                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_STOCK_ANALYSIS_ENGLISH.rdlc"

                Dim p As ReportParameter() = New ReportParameter(5) {}

                p(0) = New ReportParameter("CompanyName", "")
                p(1) = New ReportParameter("ReportName", "Stock Analysis")
                p(2) = New ReportParameter("Group1By", "")
                p(3) = New ReportParameter("Group2By", "")
                p(4) = New ReportParameter("Group3By", "")
                p(5) = New ReportParameter("ReportType", "Summary")


                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_STOCK_ANALYSIS", dtbReportData))

                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub


#End Region

#Region "Control Events"
    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then

            If dgSearch.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)
            End If

            Call LoadDataInGrid()

        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region " Help Button Click "

    Private Sub btnItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolItemHelp = True
        bolLotNoHelp = False
        bolSupplierHelp = False
        bolColorHelp = False
        bolDesignHelp = False
        bolSizeHelp = False
        bolReferenceNoHelp = False
        bolItemHistory = False
        bolCompanyHelp = False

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

    End Sub
    Private Sub txtItem_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyUp
        If e.KeyCode <> Keys.Tab And txtItem.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemHelp = True
            bolLotNoHelp = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolReferenceNoHelp = False
            bolItemHistory = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbItem
            SearchControl.HelpField = "ItemName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtItem.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Item Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub

    Private Sub btnColorHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolItemHelp = False
        bolSupplierHelp = False
        bolLotNoHelp = False
        bolColorHelp = True
        bolDesignHelp = False
        bolSizeHelp = False
        bolItemHistory = False
        bolReferenceNoHelp = False
        bolCompanyHelp = False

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

    End Sub
    Private Sub txtColor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtColor.KeyUp
        If e.KeyCode <> Keys.Tab And txtColor.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemHelp = False
            bolSupplierHelp = False
            bolLotNoHelp = False
            bolColorHelp = True
            bolDesignHelp = False
            bolSizeHelp = False
            bolItemHistory = False
            bolReferenceNoHelp = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbColor
            SearchControl.HelpField = "ColorName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtColor.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Color Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub


    Private Sub btnDesignNoHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolItemHelp = False
        bolSupplierHelp = False
        bolLotNoHelp = False
        bolColorHelp = False
        bolDesignHelp = True
        bolSizeHelp = False
        bolItemHistory = False
        bolReferenceNoHelp = False
        bolCompanyHelp = False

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

    End Sub
    Private Sub txtDesignNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDesignNo.KeyUp
        If e.KeyCode <> Keys.Tab And txtDesignNo.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemHelp = False
            bolSupplierHelp = False
            bolLotNoHelp = False
            bolColorHelp = False
            bolDesignHelp = True
            bolSizeHelp = False
            bolItemHistory = False
            bolReferenceNoHelp = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbDesignNo
            SearchControl.HelpField = "DesignNoName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtDesignNo.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Design No Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub


    Private Sub btnSizeHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolItemHelp = False
        bolSupplierHelp = False
        bolLotNoHelp = False
        bolColorHelp = False
        bolDesignHelp = False
        bolSizeHelp = True
        bolItemHistory = False
        bolReferenceNoHelp = False
        bolCompanyHelp = False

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


    End Sub
    Private Sub txtSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSize.KeyUp
        If e.KeyCode <> Keys.Tab And txtSize.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemHelp = False
            bolSupplierHelp = False
            bolLotNoHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = True
            bolItemHistory = False
            bolReferenceNoHelp = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbSize
            SearchControl.HelpField = "SizeName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtSize.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Size Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub

    Private Sub btnSupplierHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


        bolItemHelp = False
        bolSupplierHelp = True
        bolColorHelp = False
        bolLotNoHelp = False
        bolDesignHelp = False
        bolSizeHelp = False
        bolItemHistory = False
        bolReferenceNoHelp = False
        bolCompanyHelp = False

        SearchControl.dtTable = dtbSupplier
        SearchControl.HelpField = "SupplierName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        lblHelpName.Text = "Supplier Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()

    End Sub
    Private Sub txtSupplier_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSupplier.KeyUp
        If e.KeyCode <> Keys.Tab And txtSupplier.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemHelp = False
            bolSupplierHelp = True
            bolColorHelp = False
            bolLotNoHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolItemHistory = False
            bolReferenceNoHelp = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbSupplier
            SearchControl.HelpField = "SupplierName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtSupplier.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolItemHelp = False
        bolReferenceNoHelp = False
        bolSupplierHelp = False
        bolColorHelp = False
        bolDesignHelp = False
        bolSizeHelp = False
        bolLotNoHelp = False
        bolItemHistory = False
        bolCompanyHelp = True

        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        lblHelpName.Text = "Company Help"

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()

    End Sub
    Private Sub txtCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCompany.KeyUp
        If e.KeyCode <> Keys.Tab And txtCompany.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemHelp = False
            bolReferenceNoHelp = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False
            bolItemHistory = False
            bolCompanyHelp = True

            SearchControl.dtTable = dtbCompany
            SearchControl.HelpField = "CompanyName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCompany.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Company Help"
            lblInstruction.Text = ""

        End If
    End Sub

    Private Sub btnLotNoHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolItemHelp = False
        bolReferenceNoHelp = False
        bolSupplierHelp = False
        bolColorHelp = False
        bolDesignHelp = False
        bolSizeHelp = False
        bolLotNoHelp = True
        bolItemHistory = False
        bolCompanyHelp = False

        SearchControl.dtTable = dtbLotNo
        SearchControl.HelpField = "LotNoName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        lblHelpName.Text = "Lot No Help"

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()

    End Sub
    Private Sub txtLotNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLotNo.KeyUp
        If e.KeyCode <> Keys.Tab And txtLotNo.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemHelp = False
            bolReferenceNoHelp = False
            bolSupplierHelp = False
            bolColorHelp = False
            bolDesignHelp = False
            bolSizeHelp = False
            bolLotNoHelp = True
            bolItemHistory = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbLotNo
            SearchControl.HelpField = "LotNoName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtLotNo.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Lot No Help Help"
            lblInstruction.Text = ""

        End If
    End Sub

#End Region

#Region " Refresh Help Data "
    Private Sub btnRefreshHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click

        If bolColorHelp Then
            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

            Call btnColorHelp_Click(sender, e)

        ElseIf bolItemHelp Then

            dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

            Call btnItemHelp_Click(sender, e)

        ElseIf bolSizeHelp Then
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

            Call btnSizeHelp_Click(sender, e)

        ElseIf bolSupplierHelp Then
            dtbSupplier = oSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call btnSupplierHelp_Click(sender, e)

        ElseIf bolCompanyHelp Then
            dtbCompany = oCompanyData.SelectAllRecord()

            Call btnCompanyHelp_Click(sender, e)

        ElseIf bolDesignHelp Then
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)
            Call btnDesignNoHelp_Click(sender, e)

        End If

    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        If bolColorHelp Then
            txtColor.Tag = 0
            txtColor.Text = ""
            'btnColorHelp.Focus()
            txtColor.Focus()
            Exit Sub
        End If
        If bolCompanyHelp Then
            txtCompany.Tag = 0
            txtCompany.Text = ""
            'btnCompanyHelp.Focus()
            txtCompany.Focus()
            Exit Sub
        End If
        If bolDesignHelp Then
            txtDesignNo.Tag = 0
            txtDesignNo.Text = ""
            'btnDesignNoHelp.Focus()
            txtDesignNo.Focus()
            Exit Sub
        End If
        If bolItemHelp Then
            txtItem.Tag = 0
            txtItem.Text = ""
            'btnItemHelp.Focus()
            txtItem.Focus()
            Exit Sub
        End If
        If bolSupplierHelp Then
            txtSupplier.Tag = 0
            txtSupplier.Text = ""
            'btnSupplierHelp.Focus()
            txtSupplier.Focus()
            Exit Sub
        End If
        If bolLotNoHelp Then
            txtLotNo.Tag = 0
            txtLotNo.Text = ""
            'btnLotNoHelp.Focus()
            txtLotNo.Focus()
            Exit Sub
        End If

    End Sub

#End Region

    Private Sub SetItemDetail()
        If oItemEnt IsNot Nothing Then
            txtShortName.Text = oItemEnt.ShortName
            txtName.Text = oItemEnt.Name
            txtDiscountPercentage.Text = Format(CDbl(oItemEnt.DiscountPercentage), "#0.00")
            lblInstruction.Text = "Press F6 For Item Inward History"
        End If

    End Sub

#Region " MRP Cost Markup Validated "

    Private Sub txtProfitPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProfitPercentage.LostFocus
        txtProfitPercentage.Text = Format(CDbl(Val(txtProfitPercentage.Text)), "#0.00")

        txtProfitAmount.Text = Format(Math.Round(CDbl(txtCostPrice.Text) * CDbl(txtProfitPercentage.Text) * 0.01, 0), "#0.00")

        txtMRP.Text = Format(CDbl(txtCostPrice.Text) + CDbl(txtProfitAmount.Text), "#0.00")
        txtSellRate.Text = Format(CDbl(txtMRP.Text), "#0.00")
        txtWholeSalesRate.Text = Format(CDbl(txtMRP.Text), "#0.00")

    End Sub

#End Region

#Region " Search Control Grid Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        Dim OTempTagItemEnt As New Entities.TagItem

        If bolItemHelp Then

            txtItem.Text = r(1)
            txtItem.Tag = r(0)

            oItemEnt = oItemData.SelectSingleRecord(txtItem.Tag)

            Call SetItemDetail()
            'GenerateBarCode()

            If oItemEnt IsNot Nothing Then
                oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                If oItemCategoryEnt IsNot Nothing Then

                    btyBarCodeStyle = oItemCategoryEnt.BarCodeStyle

                    oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                    If oUOMEnt IsNot Nothing Then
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

            If btyCalculatorRequired <> 0 Then
                btnCalculator.Enabled = True
                txtQuantity.Enabled = False
                txtPcs.Enabled = False
            Else
                btnCalculator.Enabled = False
                txtQuantity.Enabled = True
                txtPcs.Enabled = True
            End If

            'btnColorHelp.Focus()
            txtColor.Focus()

        ElseIf bolColorHelp Then

            txtColor.Text = r(1)
            txtColor.Tag = r(0)
            lblInstruction.Text = ""
            'btnSizeHelp.Focus()
            txtSize.Focus()
        ElseIf bolLotNoHelp Then
            txtLotNo.Tag = r(0)
            txtLotNo.Text = r(1)
            txtShortName.Focus()
        ElseIf bolSizeHelp Then

            txtSize.Text = r(1)
            txtSize.Tag = r(0)
            lblInstruction.Text = ""

            'btnDesignNoHelp.Focus()
            txtDesignNo.Focus()

        ElseIf bolDesignHelp Then

            txtDesignNo.Text = r(1)
            txtDesignNo.Tag = r(0)
            lblInstruction.Text = ""
            'btnLotNoHelp.Focus()
            txtLotNo.Focus()


        ElseIf bolCompanyHelp Then

            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)
            lblInstruction.Text = ""
            txtPurchaseRate.Focus()


        ElseIf bolSupplierHelp Then
            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)

            oSupplierEnt = oSupplierData.SelectSingleRecord(txtSupplier.Tag)
            If oSupplierEnt IsNot Nothing Then
                txtProfitPercentage.Text = Format(oSupplierEnt.DefaultMRPPercentage, "#0.00")
            End If

            txtReferenceNo.Focus()
            lblInstruction.Text = ""

        ElseIf bolReferenceNoHelp Then

            txtReferenceNo.Text = r(1)
            OTempTagItemEnt = oData.SelectSingleRecord(r(0))

            If OTempTagItemEnt IsNot Nothing Then

                txtItem.Tag = OTempTagItemEnt.ItemCode
                oItemEnt = oItemData.SelectSingleRecord(txtItem.Tag)

                txtItem.Text = oItemEnt.Name

                Call SetItemDetail()

                txtSupplier.Tag = OTempTagItemEnt.SupplierCode
                oSupplierEnt = oSupplierData.SelectSingleRecord(txtSupplier.Tag)
                If oSupplierEnt IsNot Nothing Then
                    txtSupplier.Text = oSupplierEnt.Name
                Else
                    txtSupplier.Text = ""
                End If

            End If
            Call GenerateBarCode()

            dtpBillDate.Focus()

        Else
            Exit Sub
        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region

#Region " Text Box Validated Event "

    Private Sub txtPurchaseRate_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPurchaseRate.KeyUp
        txtCostPrice.Text = Format(Val(txtPurchaseRate.Text) + Val(txtAdditionalCharges.Text), "#0.00")
        Call SlipDecimal(CDbl(Val(txtCostPrice.Text)))
        lblCostEncryptCharacter.Text = ObjInfoCtl.setCostEncryptCharacter(CDbl(txtCostPrice.Text))
    End Sub

    Private Sub txtPurchaseRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPurchaseRate.Validated
        txtPurchaseRate.Text = Format(CDbl(Val(txtPurchaseRate.Text)), "#0.00")
    End Sub

    Private Sub txtAdditionalCharges_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdditionalCharges.KeyUp
        txtCostPrice.Text = Format(CDbl(Val(txtPurchaseRate.Text)) + CDbl(Val(txtAdditionalCharges.Text)), "#0.00")
        Call SlipDecimal(CDbl(Val(txtCostPrice.Text)))
        lblCostEncryptCharacter.Text = ObjInfoCtl.setCostEncryptCharacter(CDbl(txtCostPrice.Text))
    End Sub

    Private Sub txtAdditionalCharges_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdditionalCharges.Validated
        txtAdditionalCharges.Text = Format(CDbl(Val(txtAdditionalCharges.Text)), "#0.00")
    End Sub

    Private Sub txtCostPrice_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCostPrice.KeyUp
        txtAdditionalCharges.Text = Format(Val(txtCostPrice.Text) - Val(txtPurchaseRate.Text), "#0.00")
        Call SlipDecimal(CDbl(Val(txtCostPrice.Text)))
        lblCostEncryptCharacter.Text = ObjInfoCtl.setCostEncryptCharacter(CDbl(txtCostPrice.Text))
    End Sub

    Private Sub txtCostPrice_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCostPrice.Validated
        txtCostPrice.Text = Format(CDbl(Val(txtCostPrice.Text)), "#0.00")
    End Sub

    Private Sub setCostEncryptCharacter(ByVal dblValue As Double)
        Dim strValue As String
        Dim i As Byte
        Dim strEncryptValue As String = String.Empty
        Dim btyValue As Byte
        Try
            strValue = CStr(CInt(dblValue))

            ' Split the string into separate 
            Dim arrayLetters As Array = strValue.ToCharArray()

            'Show each digit in a popup
            For i = 0 To arrayLetters.Length - 1
                btyValue = arrayLetters(i).ToString
                Select Case btyValue
                    Case 0
                        strEncryptValue &= oCostMethodEnt.Num0
                    Case 1
                        strEncryptValue &= oCostMethodEnt.Num1
                    Case 2
                        strEncryptValue &= oCostMethodEnt.Num2
                    Case 3
                        strEncryptValue &= oCostMethodEnt.Num3
                    Case 4
                        strEncryptValue &= oCostMethodEnt.Num4
                    Case 5
                        strEncryptValue &= oCostMethodEnt.Num5
                    Case 6
                        strEncryptValue &= oCostMethodEnt.Num6
                    Case 7
                        strEncryptValue &= oCostMethodEnt.Num7
                    Case 8
                        strEncryptValue &= oCostMethodEnt.Num8
                    Case 9
                        strEncryptValue &= oCostMethodEnt.Num9
                End Select

            Next

            lblCostEncryptCharacter.Text = strEncryptValue

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtProfitAmount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProfitAmount.KeyUp
        txtMRP.Text = Format(CDbl(Val(txtCostPrice.Text)) + CDbl(Val(txtProfitAmount.Text)), "#0.00")
    End Sub

    Private Sub txtProfitAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProfitAmount.Validated
        txtProfitAmount.Text = Format(CDbl(Val(txtProfitAmount.Text)), "#0.00")
        If CDbl(txtCostPrice.Text) > 0 Then
            txtProfitPercentage.Text = Format(Math.Round((100 * CDbl(txtProfitAmount.Text)) / CDbl(txtCostPrice.Text), 2), "#0.00")
        Else
            txtProfitPercentage.Text = Format(0, "#0.00")
        End If
    End Sub

    Private Sub txtMRP_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMRP.KeyUp
        txtSellRate.Text = Format(Val(txtMRP.Text), "#0.00")
        txtProfitAmount.Text = Format(Val(txtMRP.Text) - Val(txtCostPrice.Text), "#0.00")
        If CDbl(txtCostPrice.Text) > 0 Then
            txtProfitPercentage.Text = Format(Math.Round((100 * CDbl(txtProfitAmount.Text)) / CDbl(txtCostPrice.Text), 2), "#0.00")
        Else
            txtProfitPercentage.Text = Format(0, "#0.00")
        End If
    End Sub

    Private Sub txtMRP_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRP.Validated
        txtMRP.Text = Format(CDbl(Val(txtMRP.Text)), "#0.00")
    End Sub

    Private Sub txtQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.Validated

        txtQuantity.Text = Format(CDbl(Val(txtQuantity.Text)), "#0.00")
        txtPcs.Text = Format(CDbl(Val(txtQuantity.Text)), "#0.00")

        If Val(txtQuantity.Text) > 0 Then
            If bolAddRecord Then
                txtSaleQuantity.Text = Format(CDbl(0), "#0.00")
                txtSalesReturnQuantity.Text = Format(CDbl(0), "#0.00")
                txtPurchaseReturnQuantity.Text = Format(CDbl(0), "#0.00")
                txtProductionQuantity.Text = Format(CDbl(0), "#0.00")
                txtRemainingStock.Text = Format(CDbl(Val(txtQuantity.Text)), "#0.00")
            ElseIf bolEditRecord Then
                txtRemainingStock.Text = Format(CDbl(Val(txtQuantity.Text) - Val(txtSaleQuantity.Text) - Val(txtPurchaseReturnQuantity.Text) + Val(txtSalesReturnQuantity.Text) - Val(txtProductionQuantity.Text)), "#0.00")
            End If
        End If

    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try
            dtbTagItem = New DataTable


            dtbTagItem = oData.SelectAllRecords(ObjInfoCtl.ShowCompanyWiseMasters, btyEntryType, ObjInfoCtl.CompanyCode)


            myDataView = New DataView(dtbTagItem)

            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_CODE).DataPropertyName = dtbTagItem.Columns("TagItemCode").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_SHORTNAME).DataPropertyName = dtbTagItem.Columns("ItemShortName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_BARCODE).DataPropertyName = dtbTagItem.Columns("BarCode").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_NAME).DataPropertyName = dtbTagItem.Columns("ItemName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_MRP).DataPropertyName = dtbTagItem.Columns("Rate").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_QUANTITY).DataPropertyName = dtbTagItem.Columns("Quantity").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_SUPPLIERGROUP).DataPropertyName = dtbTagItem.Columns("SupplierName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_REFERENCENO).DataPropertyName = dtbTagItem.Columns("ReferenceNo").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_SIZE).DataPropertyName = dtbTagItem.Columns("SizeName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_IMAGE).DataPropertyName = dtbTagItem.Columns("ColorName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_COMPANY).DataPropertyName = dtbTagItem.Columns("CompanyName").ToString

            Call FilterGrid()

            SetToolBarButton(frmMode.Search)
            dgSearch.Focus()


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_TAG_ITEM_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If
    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_TAG_ITEM_CODE, e.RowIndex).Value)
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

#Region " Generate BarCode "

    Private Sub GenerateBarCode()
        Dim intMaxCode As Integer
        Dim strBarCode As String
        intMaxCode = oData.SelectMaxCode()

        strBarCode = Format(dtpBillDate.Value.Month, "#00") & _
                     Format(CInt(dtpBillDate.Value.Year.ToString.Substring(2, 2)), "#00") & _
                     Format(intMaxCode, "#00000000")

        txtBarcode.Text = strBarCode

    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchItem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchItem.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSearchCompany_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCompany.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSearchMRP_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchMRP.TextChanged
        Call FilterGrid()

        'If Val(txtSearchMRP.Text) <> 0 Then
        '    myDataView.RowFilter = "Rate = " & Val(txtSearchMRP.Text) & ""
        'Else
        '    myDataView.RowFilter = " 1 = 1"
        'End If
        '1dgSearch.DataSource = myDataView
    End Sub
    Private Sub txtSearchQuantity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchQuantity.TextChanged
        Call FilterGrid()
        'If Val(txtSearchQuantity.Text) <> 0 Then
        '    myDataView.RowFilter = "Quantity = " & Val(txtSearchQuantity.Text) & ""
        'Else
        '    myDataView.RowFilter = " 1 = 1 "
        'End If
        'dgSearch.DataSource = myDataView
    End Sub
    Private Sub txtSearchCost_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchColor.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSearchSize_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchSize.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSearchReferenceNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchReferenceNo.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSearchBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBarCode.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSearchShortName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchShortName.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSearchSupplierGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchSupplierGroup.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub FilterGrid()

        Dim strFilter As String = String.Empty
        Dim strItemName As String
        Dim strSupplierGroup As String
        Dim strReferenceNo As String


        If txtSearchItem.Text <> "" Then
            strItemName = txtSearchItem.Text.ToString.Replace("[", "")
            strFilter = strFilter & " AND ItemName Like '%" & strItemName & "%'"
        End If

        If txtSearchSupplierGroup.Text <> "" Then
            strSupplierGroup = txtSearchSupplierGroup.Text.ToString.Replace("[", "")
            strFilter = strFilter & " AND SupplierName Like '%" & strSupplierGroup & "%'"
        End If

        If txtSearchReferenceNo.Text <> "" Then
            strReferenceNo = txtSearchReferenceNo.Text.ToString.Replace("[", "")
            strFilter = strFilter & " AND ReferenceNo Like '%" & strReferenceNo & "%'"
        End If

        If txtSearchBarCode.Text <> "" Then
            strReferenceNo = txtSearchBarCode.Text.ToString.Replace("[", "")
            strFilter = strFilter & " AND BarCode Like '%" & strReferenceNo & "%'"
        End If

        If txtSearchShortName.Text <> "" Then
            strReferenceNo = txtSearchShortName.Text.ToString.Replace("[", "")
            strFilter = strFilter & " AND ItemShortName Like '%" & strReferenceNo & "%'"
        End If

        If txtSearchSize.Text <> "" Then
            strReferenceNo = txtSearchSize.Text.ToString.Replace("[", "")
            strFilter = strFilter & " AND SizeName = '" & strReferenceNo & "'"
        End If


        If txtSearchColor.Text <> "" Then
            strReferenceNo = txtSearchSize.Text.ToString.Replace("[", "")
            strFilter = strFilter & " AND ColorName Like '%" & strReferenceNo & "%'"
        End If

        If txtSearchCompany.Text <> "" Then
            strReferenceNo = txtSearchCompany.Text.ToString.Replace("[", "")
            strFilter = strFilter & " AND CompanyName Like '%" & strReferenceNo & "%'"
        End If


        If Val(txtSearchMRP.Text) <> 0 Then
            strFilter = strFilter & " And Rate = " & Val(txtSearchMRP.Text) & ""
        Else
            strFilter = strFilter & " And 1 = 1"
        End If

        If Val(txtSearchQuantity.Text) <> 0 Then
            strFilter = strFilter & " And Quantity = " & Val(txtSearchQuantity.Text) & ""
        Else
            strFilter = strFilter & " And 1 = 1"
        End If

        If strFilter.Length > 5 Then
            strFilter = strFilter.Remove(0, 4)
        End If

        myDataView.RowFilter = strFilter
        dgSearch.DataSource = myDataView


        Dim intStock As Integer
        Dim intSaleRate As Integer

        For intLoop As Integer = 0 To dgSearch.RowCount - 1
            intStock += dgSearch.Item(GRID_COLUMN_TAG_ITEM_QUANTITY, intLoop).Value
            intSaleRate += CDbl(dgSearch.Item(GRID_COLUMN_TAG_ITEM_MRP, intLoop).Value) * CDbl(dgSearch.Item(GRID_COLUMN_TAG_ITEM_QUANTITY, intLoop).Value)
        Next



        If intStock > 0 Then
            dgSummary.Columns(GRID_COLUMN_TAG_ITEM_QUANTITY).HeaderText = intStock
            dgSummary.Columns(GRID_COLUMN_TAG_ITEM_MRP).HeaderText = Format(Math.Round(intSaleRate \ intStock, 0), "#0.00")
        Else
            dgSummary.Columns(GRID_COLUMN_TAG_ITEM_QUANTITY).HeaderText = ""
            dgSummary.Columns(GRID_COLUMN_TAG_ITEM_MRP).HeaderText = ""
        End If

    End Sub

#End Region

    Private Sub txtWeight_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtWeight.Validated
        txtWeight.Text = Format(CDbl(txtWeight.Text), "#0.000")
    End Sub

    Private Sub chkIsWeightable_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkIsWeightable.CheckedChanged
        If chkIsWeightable.Checked Then
            txtWeight.Enabled = True
            txtWeight.Focus()
        Else
            txtWeight.Enabled = False
            txtWeight.Text = Format(0, "#0.000")
        End If
    End Sub

    Private Sub txtSellRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSellRate.Validated
        txtSellRate.Text = Format(Val(txtSellRate.Text), "#0.00")
    End Sub

#Region " Picture Add / Remove Button Click "

    Private Sub btnClearImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearImage.Click
        picItemImage.BackgroundImage = Nothing
        strImageName = ""
    End Sub

    Private Sub btnBrowseItemImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowseItemImage.Click

        dlgOpenFile.Filter = "Image Files|*.jpg"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

        If bolEditRecord Then
            dlgOpenFile.FileName = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath & oEnt.ImageName
        Else
            dlgOpenFile.FileName = ""
        End If

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picItemImage.BackgroundImage = Image.FromFile(dlgOpenFile.FileName)
            picItemImage.BackgroundImageLayout = ImageLayout.Stretch
            strImageName = dlgOpenFile.SafeFileName
        Else
            picItemImage.BackgroundImage = Nothing
            strImageName = ""
        End If
    End Sub

#End Region

#Region " Calculator "

    Private Sub btnCalculator_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalculator.Click
        grpQuantityCalculator.Visible = True
        lblCalculatorFactor.Text = dblCalculatorFactor
        txtCalculatorPcs.Text = 1
        txtCalculatorHeight.Focus()
    End Sub

    Private Sub btnCalculatorClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalculatorClose.Click

        If Val(txtCalculatorHeight.Text) > 0 And Val(txtCalculatorWidth.Text) > 0 Then
            txtQuantity.Text = Math.Round(((CDbl(txtCalculatorHeight.Text) * CDbl(txtCalculatorWidth.Text)) / dblCalculatorFactor) * CDbl(txtCalculatorPcs.Text), oUOMEnt.DecimalPlace)
            txtPcs.Text = Val(txtCalculatorPcs.Text)
            grpQuantityCalculator.Visible = False
        Else
            Call MsgBox("Please Enter Proper Data..!", MsgBoxStyle.Information, Me.Text)
            txtCalculatorHeight.Focus()
        End If

    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolColorHelp Then
                txtColor.Tag = 0
                txtColor.Text = ""
                'btnColorHelp.Focus()
                txtColor.Focus()
                Exit Sub
            End If
            If bolCompanyHelp Then
                txtCompany.Tag = 0
                txtCompany.Text = ""
                'btnCompanyHelp.Focus()
                txtCompany.Focus()
                Exit Sub
            End If
            If bolDesignHelp Then
                txtDesignNo.Tag = 0
                txtDesignNo.Text = ""
                'btnDesignNoHelp.Focus()
                txtDesignNo.Focus()
                Exit Sub
            End If
            If bolItemHelp Then
                txtItem.Tag = 0
                txtItem.Text = ""
                'btnItemHelp.Focus()
                txtItem.Focus()
                Exit Sub
            End If
            If bolSupplierHelp Then
                txtSupplier.Tag = 0
                txtSupplier.Text = ""
                'btnSupplierHelp.Focus()
                txtSupplier.Focus()
                Exit Sub
            End If
            If bolLotNoHelp Then
                txtLotNo.Tag = 0
                txtLotNo.Text = ""
                'btnLotNoHelp.Focus()
                txtLotNo.Focus()
                Exit Sub
            End If


        End If

    End Sub

End Class
