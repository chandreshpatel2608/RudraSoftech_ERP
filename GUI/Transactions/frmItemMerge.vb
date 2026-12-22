
#Region " Imports "
Imports Business
Imports Entities
#End Region

Public Class frmItemMerge
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oTagItemData As New Business.TagItem
    Dim oTagItemEnt As New Entities.TagItem

    Dim oItemData As New Business.Item
    Dim oItemEnt As New Entities.Item
    
    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size

    Dim oColorData As New Business.Color
    Dim oColorEnt As New Entities.Color

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo

    Dim dtbTagItemForBulk As New DataTable

    Dim dtbTagItem As New DataTable
    Dim dtbItem As New DataTable
    Dim dtbDesignNo As New DataTable
    Dim dtbSize As New DataTable
    Dim dtbColor As New DataTable
    Dim dtbLotNo As New DataTable

    Dim bolTagItemHelp As Boolean = False
    Dim bolItemHelp As Boolean = False
    Dim bolSizeHelp As Boolean = False
    Dim bolDesignNoHelp As Boolean = False
    Dim bolColorHelp As Boolean = False
    Dim bolLotNoHelp As Boolean = False



    Dim bolFilterItemHelp As Boolean = False
    Dim bolFilterSizeHelp As Boolean = False
    Dim bolFilterDesignNoHelp As Boolean = False
    Dim bolFilterColorHelp As Boolean = False
    Dim bolFilterLotNoHelp As Boolean = False

    Dim btyEntryType As Byte

    Dim intOldGridRowPosition As Integer
    Dim intNewGridRowPosition As Integer

    Dim strBarCode As String = String.Empty
    Dim dblTotalOldAmount As Double

    Dim bolPanelHideByEscape As Boolean = False

#End Region

#Region " Constant For Old Item Grid "

    Const CONS_OLD_TAGITEMCODE As Byte = 0
    Const CONS_OLD_BARCODE As Byte = 1
    Const CONS_OLD_ITEMNAME As Byte = 2
    Const CONS_OLD_DESIGNNO As Byte = 3
    Const CONS_OLD_SIZE As Byte = 4
    Const CONS_OLD_COLOR As Byte = 5
    Const CONS_OLD_LOTNO As Byte = 6
    Const CONS_OLD_QUANTITY As Byte = 7
    Const CONS_OLD_UOM As Byte = 8
    Const CONS_OLD_PCS As Byte = 9
    Const CONS_OLD_RATE As Byte = 10
    Const CONS_OLD_AMOUNT As Byte = 11
    Const CONS_OLD_DELETE As Byte = 12

#Region " Constant For Tag Item Search Grid "

    'Private Const CONST_SEARCH_TAGITEMGRID_CODE As Byte = 0
    'Private Const CONST_SEARCH_TAGITEMGRID_ITEMCODE As Byte = 1
    'Private Const CONST_SEARCH_TAGITEMGRID_BARCODE As Byte = 2
    'Private Const CONST_SEARCH_TAGITEMGRID_ITEMNAME As Byte = 3
    'Private Const CONST_SEARCH_TAGITEMGRID_DATE As Byte = 4
    'Private Const CONST_SEARCH_TAGITEMGRID_SIZENAME As Byte = 5
    'Private Const CONST_SEARCH_TAGITEMGRID_COLORNAME As Byte = 6
    'Private Const CONST_SEARCH_TAGITEMGRID_DESIGNNO As Byte = 7
    'Private Const CONST_SEARCH_TAGITEMGRID_LOTNO As Byte = 8
    'Private Const CONST_SEARCH_TAGITEMGRID_QUANTITY As Byte = 9
    'Private Const CONST_SEARCH_TAGITEMGRID_UOM As Byte = 10
    'Private Const CONST_SEARCH_TAGITEMGRID_TAGPRICE As Byte = 11
    'Private Const CONST_SEARCH_TAGITEMGRID_DISCOUNTPERCENTAGE As Byte = 12
    'Private Const CONST_SEARCH_TAGITEMGRID_COSTPRICE As Byte = 13
    'Private Const CONST_SEARCH_TAGITEMGRID_CALCREQUIRED As Byte = 14

#End Region

#End Region

#Region " Constant For New Item Grid "

    Const CONS_NEW_ITEMCODE As Byte = 0
    Const CONS_NEW_ITEMNAME As Byte = 1
    Const CONS_NEW_DESIGNCODE As Byte = 2
    Const CONS_NEW_DESIGNNO As Byte = 3
    Const CONS_NEW_SIZECODE As Byte = 4
    Const CONS_NEW_SIZE As Byte = 5
    Const CONS_NEW_COLORCODE As Byte = 6
    Const CONS_NEW_COLOR As Byte = 7
    Const CONS_NEW_LOTNOCODE As Byte = 8
    Const CONS_NEW_LOTNO As Byte = 9
    Const CONS_NEW_QUANTITY As Byte = 10
    Const CONS_NEW_UOM As Byte = 11
    Const CONS_NEW_PCS As Byte = 12
    Const CONS_NEW_RATE As Byte = 13
    Const CONS_NEW_MRP As Byte = 14
    Const CONS_NEW_AMOUNT As Byte = 15
    Const CONS_NEW_DELETE As Byte = 16

#End Region

#Region " Form Load Event "


    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call ResetNewItemData()
            Call ResetOldItemData()

            txtOldBarcode.Focus()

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

        ElseIf e.KeyCode = Keys.F9 Then

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)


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
            Me.grpNewItem.BackColor = Drawing.Color.LightGray
            Me.grpOldItem.BackColor = Drawing.Color.LightGray
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            Me.grpNewItem.BackColor = Drawing.Color.RosyBrown
            Me.grpOldItem.BackColor = Drawing.Color.RosyBrown
        End If
    End Sub
#End Region

#Region " Reset Old Item Data "
    Private Sub ResetOldItemData()
        With Me
            .txtOldAmount.Text = ""
            .txtOldBarcode.Text = ""
            .txtOldBarcode.Tag = 0
            .txtOldColor.Text = ""
            .txtOldDesignNo.Text = ""
            .txtOldItemName.Text = ""
            .txtOldItemName.Tag = 0
            .txtOldLotNo.Text = ""
            .txtOldPcs.Text = ""
            .txtOldQuantity.Text = ""
            .txtOldRate.Text = ""
            .txtOldSize.Text = ""
        End With
    End Sub
#End Region

#Region " Reset New Item Data "
    Private Sub ResetNewItemData()
        With Me
            .txtNewAmount.Text = ""
            .txtNewColor.Tag = 0
            .txtNewColor.Text = ""
            .txtNewDesignNo.Tag = 0
            .txtNewDesignNo.Text = ""
            .txtNewItemName.Tag = 0
            .txtNewItemName.Text = ""
            .txtNewLotNo.Tag = 0
            .txtNewLotNo.Text = ""
            .txtNewPcs.Text = 0
            .txtNewQuantity.Text = ""
            .txtNewCostRate.Text = ""
            .txtNewSize.Tag = 0
            .txtNewSize.Text = ""

        End With
    End Sub
#End Region

#Region " Text Box Key Up Events "

    Private Sub txtOldItemName_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtOldItemName.KeyUp

        If e.KeyCode <> Keys.Tab And txtOldItemName.Text <> "" Then

            dtbTagItem = oTagItemData.SelectAllForSalesRecord(0, ObjInfoCtl.CompanyCode)

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolTagItemHelp = True
            bolColorHelp = False
            bolDesignNoHelp = False
            bolSizeHelp = False
            bolItemHelp = False
            bolLotNoHelp = False

            bolFilterColorHelp = False
            bolFilterDesignNoHelp = False
            bolFilterItemHelp = False
            bolFilterLotNoHelp = False
            bolFilterSizeHelp = False


            SearchControl.txtSearch.Text = ""
            SearchControl.dtTable = dtbTagItem


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(1).Visible = False

            SearchControl.HelpField = "ItemName"
            SearchControl.txtSearch.Text = txtOldItemName.Text
            SearchControl.txtSearch.Focus()

            lblHelpName.Text = "Item Help"


        End If

    End Sub

    Private Sub txtOldBarcode_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtOldBarcode.KeyUp

        If e.KeyCode <> Keys.Tab And txtOldBarcode.Text <> "" Then

            dtbTagItem = oTagItemData.SelectAllForSalesRecord(0, ObjInfoCtl.CompanyCode)

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolTagItemHelp = True
            bolColorHelp = False
            bolDesignNoHelp = False
            bolSizeHelp = False
            bolItemHelp = False
            bolLotNoHelp = False
            bolFilterColorHelp = False
            bolFilterDesignNoHelp = False
            bolFilterItemHelp = False
            bolFilterLotNoHelp = False
            bolFilterSizeHelp = False

            SearchControl.txtSearch.Text = ""
            SearchControl.dtTable = dtbTagItem


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(1).Visible = False

            SearchControl.HelpField = "Barcode"
            SearchControl.txtSearch.Text = txtOldBarcode.Text
            SearchControl.txtSearch.Focus()

            lblHelpName.Text = "Item Help"


        End If

    End Sub

    Private Sub txtNewItemName_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNewItemName.KeyUp

        If e.KeyCode <> Keys.Tab And txtNewItemName.Text <> "" Then


            bolTagItemHelp = False
            bolColorHelp = False
            bolDesignNoHelp = False
            bolSizeHelp = False
            bolItemHelp = True
            bolLotNoHelp = False

            bolFilterColorHelp = False
            bolFilterDesignNoHelp = False
            bolFilterItemHelp = False
            bolFilterLotNoHelp = False
            bolFilterSizeHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()



            SearchControl.dtTable = dtbItem
            SearchControl.HelpField = "ItemName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtNewItemName.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Item Help"

        End If
    End Sub

    Private Sub txtNewLotNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNewLotNo.KeyUp

        If e.KeyCode <> Keys.Tab And txtNewLotNo.Text <> "" Then


            bolTagItemHelp = False
            bolColorHelp = False
            bolDesignNoHelp = False
            bolSizeHelp = False
            bolItemHelp = False
            bolLotNoHelp = True

            bolFilterColorHelp = False
            bolFilterDesignNoHelp = False
            bolFilterItemHelp = False
            bolFilterLotNoHelp = False
            bolFilterSizeHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()



            SearchControl.dtTable = dtbLotNo
            SearchControl.HelpField = "LotNoName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtNewLotNo.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Lot No Help"

        End If
    End Sub

    Private Sub txtNewColor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNewColor.KeyUp

        If e.KeyCode <> Keys.Tab And txtNewColor.Text <> "" Then


            bolTagItemHelp = False
            bolColorHelp = True
            bolDesignNoHelp = False
            bolSizeHelp = False
            bolItemHelp = False
            bolLotNoHelp = False

            bolFilterColorHelp = False
            bolFilterDesignNoHelp = False
            bolFilterItemHelp = False
            bolFilterLotNoHelp = False
            bolFilterSizeHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchControl.dtTable = dtbColor
            SearchControl.HelpField = "ColorName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtNewColor.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Color Help"

        End If
    End Sub

    Private Sub txtNewSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNewSize.KeyUp

        If e.KeyCode <> Keys.Tab And txtNewSize.Text <> "" Then


            bolTagItemHelp = False
            bolColorHelp = False
            bolDesignNoHelp = False
            bolSizeHelp = True
            bolItemHelp = False
            bolLotNoHelp = False

            bolFilterColorHelp = False
            bolFilterDesignNoHelp = False
            bolFilterItemHelp = False
            bolFilterLotNoHelp = False
            bolFilterSizeHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchControl.dtTable = dtbSize
            SearchControl.HelpField = "SizeName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtNewSize.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Size Help"

        End If
    End Sub

    Private Sub txtNewDesignNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNewDesignNo.KeyUp

        If e.KeyCode <> Keys.Tab And txtNewDesignNo.Text <> "" Then


            bolTagItemHelp = False
            bolColorHelp = False
            bolDesignNoHelp = True
            bolSizeHelp = False
            bolItemHelp = False
            bolLotNoHelp = False

            bolFilterColorHelp = False
            bolFilterDesignNoHelp = False
            bolFilterItemHelp = False
            bolFilterLotNoHelp = False
            bolFilterSizeHelp = False


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchControl.dtTable = dtbDesignNo
            SearchControl.HelpField = "DesignNoName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtNewDesignNo.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Design No Help"

        End If
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchControl_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolColorHelp Then
            txtNewColor.Tag = r(0)
            txtNewColor.Text = r(1)
            txtNewLotNo.Focus()
        ElseIf bolDesignNoHelp Then
            txtNewDesignNo.Tag = r(0)
            txtNewDesignNo.Text = r(1)
            txtNewSize.Focus()
        ElseIf bolItemHelp Then
            txtNewItemName.Tag = r(0)
            txtNewItemName.Text = r(1)

            txtNewDesignNo.Focus()

        ElseIf bolLotNoHelp Then
            txtNewLotNo.Tag = r(0)
            txtNewLotNo.Text = r(1)
            txtNewQuantity.Focus()

        ElseIf bolSizeHelp Then
            txtNewSize.Tag = r(0)
            txtNewSize.Text = r(1)
            txtNewColor.Focus()

        ElseIf bolTagItemHelp Then

            txtOldBarcode.Tag = r(0)
            txtOldItemName.Tag = r(0)
            txtOldItemName.Text = r(3)
            txtOldBarcode.Text = r(2)

            oTagItemEnt = oTagItemData.SelectSingleRecord(txtOldBarcode.Tag)
            If oTagItemEnt IsNot Nothing Then
                oDesignNoEnt = oDesignNoData.SelectSingleRecord(oTagItemEnt.DesignCode)
                If oDesignNoEnt IsNot Nothing Then
                    txtOldDesignNo.Text = oDesignNoEnt.Name
                Else
                    txtOldDesignNo.Text = ""
                End If

                oSizeEnt = oSizeData.SelectSingleRecord(oTagItemEnt.SizeCode)
                If oSizeEnt IsNot Nothing Then
                    txtOldSize.Text = oSizeEnt.Name
                Else
                    txtOldSize.Text = ""
                End If

                oColorEnt = oColorData.SelectSingleRecord(oTagItemEnt.ColorCode)
                If oColorEnt IsNot Nothing Then
                    txtOldColor.Text = oColorEnt.Name
                Else
                    txtOldColor.Text = ""
                End If

                oLotNoEnt = oLotNoData.SelectSingleRecord(oTagItemEnt.LotNoCode)
                If oLotNoEnt IsNot Nothing Then
                    txtOldLotNo.Text = oLotNoEnt.Name
                Else
                    txtOldLotNo.Text = ""
                End If

                txtOldQuantity.Text = oTagItemEnt.CurrentStock
                txtOldPcs.Text = oTagItemEnt.CurrentStock
                txtOldRate.Text = Format(oTagItemEnt.CostPrice, "#0.00")
                txtOldAmount.Text = Format(Math.Round(oTagItemEnt.CurrentStock * oTagItemEnt.CostPrice, 0), "#0.00")
            Else
                txtOldLotNo.Text = ""
                txtOldColor.Text = ""
                txtOldSize.Text = ""
                txtOldDesignNo.Text = ""
                txtOldQuantity.Text = ""
                txtOldRate.Text = ""
                txtOldAmount.Text = ""
            End If

            txtOldQuantity.Focus()
        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

#End Region

#Region " Tool Bar Button Click Event "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Button Old Item Add Click Event "
    Private Sub btnOldAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOldAdd.Click

        If txtOldBarcode.Tag <> 0 And Val(txtOldQuantity.Text) > 0 Then
            dgOldItemDetail.Rows.Add(1)
            intOldGridRowPosition = dgOldItemDetail.Rows.Count - 1
            dgOldItemDetail.Item(CONS_OLD_TAGITEMCODE, intOldGridRowPosition).Value = txtOldBarcode.Tag
            dgOldItemDetail.Item(CONS_OLD_BARCODE, intOldGridRowPosition).Value = txtOldBarcode.Text
            dgOldItemDetail.Item(CONS_OLD_ITEMNAME, intOldGridRowPosition).Value = txtOldItemName.Text
            dgOldItemDetail.Item(CONS_OLD_DESIGNNO, intOldGridRowPosition).Value = txtOldDesignNo.Text
            dgOldItemDetail.Item(CONS_OLD_SIZE, intOldGridRowPosition).Value = txtOldSize.Text
            dgOldItemDetail.Item(CONS_OLD_COLOR, intOldGridRowPosition).Value = txtOldColor.Text
            dgOldItemDetail.Item(CONS_OLD_LOTNO, intOldGridRowPosition).Value = txtOldLotNo.Text
            dgOldItemDetail.Item(CONS_OLD_QUANTITY, intOldGridRowPosition).Value = txtOldQuantity.Text
            dgOldItemDetail.Item(CONS_OLD_UOM, intOldGridRowPosition).Value = ""
            dgOldItemDetail.Item(CONS_OLD_PCS, intOldGridRowPosition).Value = txtOldPcs.Text
            dgOldItemDetail.Item(CONS_OLD_RATE, intOldGridRowPosition).Value = txtOldRate.Text
            dgOldItemDetail.Item(CONS_OLD_AMOUNT, intOldGridRowPosition).Value = txtOldAmount.Text

            dblTotalOldAmount += CDbl(txtOldAmount.Text)

            Call ResetOldItemData()
            txtOldBarcode.Focus()
        End If
    End Sub
#End Region

#Region " Button Old Item Add Click Event "
    Private Sub btnNewAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNewAdd.Click

        If txtNewItemName.Tag <> 0 And Val(txtNewQuantity.Text) > 0 And Val(txtNewMRP.Text) > 0 Then

            dgNewItemDetail.Rows.Add(1)
            intNewGridRowPosition = dgNewItemDetail.Rows.Count - 1

            dgNewItemDetail.Item(CONS_NEW_ITEMCODE, intNewGridRowPosition).Value = txtNewItemName.Tag
            dgNewItemDetail.Item(CONS_NEW_ITEMNAME, intNewGridRowPosition).Value = txtNewItemName.Text
            dgNewItemDetail.Item(CONS_NEW_DESIGNCODE, intNewGridRowPosition).Value = txtNewDesignNo.Tag
            dgNewItemDetail.Item(CONS_NEW_DESIGNNO, intNewGridRowPosition).Value = txtNewDesignNo.Text
            dgNewItemDetail.Item(CONS_NEW_SIZECODE, intNewGridRowPosition).Value = txtNewSize.Tag
            dgNewItemDetail.Item(CONS_NEW_SIZE, intNewGridRowPosition).Value = txtNewSize.Text
            dgNewItemDetail.Item(CONS_NEW_LOTNOCODE, intNewGridRowPosition).Value = txtNewLotNo.Tag
            dgNewItemDetail.Item(CONS_NEW_LOTNO, intNewGridRowPosition).Value = txtNewLotNo.Text
            dgNewItemDetail.Item(CONS_NEW_QUANTITY, intNewGridRowPosition).Value = txtNewQuantity.Text
            dgNewItemDetail.Item(CONS_NEW_UOM, intNewGridRowPosition).Value = ""
            dgNewItemDetail.Item(CONS_NEW_PCS, intNewGridRowPosition).Value = txtNewPcs.Text
            dgNewItemDetail.Item(CONS_NEW_RATE, intNewGridRowPosition).Value = Val(txtNewCostRate.Text)
            dgNewItemDetail.Item(CONS_NEW_MRP, intNewGridRowPosition).Value = txtNewMRP.Text
            dgNewItemDetail.Item(CONS_NEW_AMOUNT, intNewGridRowPosition).Value = txtNewAmount.Text

            Call ResetNewItemData()
            txtNewItemName.Focus()
        End If
    End Sub
#End Region

#Region " Quantity Validated "

    Private Sub txtNewQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNewQuantity.Validated
        If Val(txtNewQuantity.Text) > 0 Then
            txtNewCostRate.Text = Format(Math.Round(dblTotalOldAmount / CDbl(txtNewQuantity.Text), 2), "#0.00")
        Else
            txtNewCostRate.Text = Format(0, "#0.00")
        End If

        txtNewPcs.Text = txtNewQuantity.Text
        txtNewAmount.Text = Format(Math.Round(Val(txtNewQuantity.Text) * Val(txtNewCostRate.Text), 0), "#0.00")

    End Sub

    Private Sub txtOldQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOldQuantity.Validated
        txtOldAmount.Text = Format(Math.Round(Val(txtOldQuantity.Text) * Val(txtOldRate.Text), 0), "#0.00")
        txtOldPcs.Text = txtOldQuantity.Text
    End Sub

#End Region

#Region " Save Button Click "
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim objDBError As New Business.DBError
        Dim strSecreatCode As String

        Try

        
            If MsgBox("Are You Sure To Merge Items ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                For intLoop As Integer = 0 To dgOldItemDetail.RowCount - 1
                    oTagItemEnt = oTagItemData.SelectSingleRecord(dgOldItemDetail.Item(CONS_OLD_TAGITEMCODE, intLoop).Value)
                    If oTagItemEnt IsNot Nothing Then
                        With oTagItemEnt
                            .ProductionQuantity = .ProductionQuantity + dgOldItemDetail.Item(CONS_OLD_QUANTITY, intLoop).Value
                        End With

                        objDBError = oTagItemData.UpdateProductionQuantity(oTagItemEnt.Code, oTagItemEnt.ProductionQuantity)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                            Exit Sub
                        End If
                    End If
                Next


                For intLoop As Integer = 0 To dgNewItemDetail.RowCount - 1

                    With oTagItemEnt

                        Call GenerateBarCode()

                        .AllowSellAsFree = CONST_NO
                        .BarCode = strBarCode
                        .BarCodePrinted = CONST_NO
                        .ColorCode = dgNewItemDetail.Item(CONS_NEW_COLORCODE, intLoop).Value
                        .CompanyCode = ObjInfoCtl.CompanyCode
                        .CostPrice = dgNewItemDetail.Item(CONS_NEW_RATE, intLoop).Value
                        .DesignCode = dgNewItemDetail.Item(CONS_NEW_DESIGNCODE, intLoop).Value
                        .DiscountPercentage = 0
                        .IsDeleted = CONST_NO
                        .IsWeightable = CONST_NO
                        .ItemCode = dgNewItemDetail.Item(CONS_NEW_ITEMCODE, intLoop).Value

                        If dgNewItemDetail.Item(CONS_NEW_RATE, intLoop).Value > 0 Then
                            .MarkUpPercentage = (100 * (dgNewItemDetail.Item(CONS_NEW_MRP, intLoop).Value - dgNewItemDetail.Item(CONS_NEW_RATE, intLoop).Value)) / dgNewItemDetail.Item(CONS_NEW_RATE, intLoop).Value
                        Else
                            .MarkUpPercentage = 0
                        End If

                        .MarkUpValue = dgNewItemDetail.Item(CONS_NEW_MRP, intLoop).Value - dgNewItemDetail.Item(CONS_NEW_RATE, intLoop).Value
                        .MaxQuantity = 0
                        .MinQuantity = 0
                        .MinReOrderQuantity = 0
                        .Name = dgNewItemDetail.Item(CONS_NEW_ITEMNAME, intLoop).Value
                        .Notes = ""
                        .Pcs = dgNewItemDetail.Item(CONS_NEW_QUANTITY, intLoop).Value
                        .ProductionQuantity = 0
                        .PurchaseCode = 0
                        .PurchaseDate = Date.Today
                        .PurchaseDetailCode = 0
                        .PurchasePrice = dgNewItemDetail.Item(CONS_NEW_RATE, intLoop).Value
                        .Quantity = dgNewItemDetail.Item(CONS_NEW_QUANTITY, intLoop).Value
                        .ReferenceNo = ""
                        .ReOrderQuantityLevel = 0
                        .SaleQuantity = 0
                        .SalesManCommission = 0
                        .PurchaseReturnQuantity = 0
                        .SalesReturnQuantity = 0
                        .CurrentStock = dgNewItemDetail.Item(CONS_NEW_QUANTITY, intLoop).Value


                        strSecreatCode = ObjInfoCtl.setCostEncryptCharacter(Val(dgNewItemDetail.Item(CONS_NEW_RATE, intLoop).Value))

                        .SecreatCode = strSecreatCode
                        .SellRate = dgNewItemDetail.Item(CONS_NEW_MRP, intLoop).Value
                        .ShortName = ""
                        .SizeCode = dgNewItemDetail.Item(CONS_NEW_SIZECODE, intLoop).Value
                        .StockEntryType = btyEntryType
                        .SupplierCode = 0
                        .SupplierGroupCode = 0
                        .TagPrice = dgNewItemDetail.Item(CONS_NEW_MRP, intLoop).Value
                        .UserCode = ObjInfoCtl.UserCode
                        .Weight = 0
                        .YearCode = ObjInfoCtl.YearCode
                        .LotNoCode = 0
                        .ImageName = ""

                        .ProductionHeaderCode = 0
                        .ProductionDetailCode = 0
                    End With



                    objDBError = oTagItemData.InsertManualRecord(oTagItemEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Me.Close()
                        Me.Dispose()
                    End If

                Next


            End If

            Call MsgBox("Item Merge Successfully...!")
            Me.Close()
            Me.Dispose()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region


#Region " Generate BarCode "

    Private Sub GenerateBarCode()
        Dim intMaxCode As Integer
        intMaxCode = oTagItemData.SelectMaxCode()

        strBarCode = Format(Date.Today.Month, "#00") & _
                     Format(CInt(Date.Today.Year.ToString.Substring(2, 2)), "#00") & _
                     Format(intMaxCode, "#00000000")

    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolColorHelp Then
                txtNewColor.Text = ""
                txtNewColor.Tag = 0
                txtNewColor.Focus()
                Exit Sub
            End If

            If bolDesignNoHelp Then
                txtNewDesignNo.Text = ""
                txtNewDesignNo.Tag = 0
                txtNewDesignNo.Focus()
                Exit Sub
            End If

            If bolItemHelp Then
                txtNewItemName.Text = ""
                txtNewItemName.Tag = 0
                txtNewItemName.Focus()
                Exit Sub
            End If

            If bolLotNoHelp Then
                txtNewLotNo.Text = ""
                txtNewLotNo.Tag = 0
                txtNewLotNo.Focus()
                Exit Sub
            End If


            If bolSizeHelp Then
                txtNewSize.Text = ""
                txtNewSize.Tag = 0
                txtNewSize.Focus()
                Exit Sub
            End If

            If bolTagItemHelp Then

                txtOldItemName.Text = ""
                txtOldItemName.Tag = 0
                txtOldItemName.Focus()
                Exit Sub
            End If


        End If

    End Sub
End Class