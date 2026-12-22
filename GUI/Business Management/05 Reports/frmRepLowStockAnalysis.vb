#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepLowStockAnalysis
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim myDataView As DataView

    Dim oItemCategoryData As New Business.ItemCategory
    Dim oItemCategoryEnt As New Entities.ItemCategory

    Dim oBrandData As New Business.Brand
    Dim oBrandEnt As New Entities.Brand

    Dim oSupplierData As New Business.Supplier
    Dim oSupplierEnt As New Entities.Supplier

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size

    Dim oColorData As New Business.Color
    Dim oColorEnt As New Entities.Color

    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo

    Dim oDepartmentData As New Business.Department
    Dim oDepartmentEnt As New Entities.Department

    Dim oStyleData As New Business.Style
    Dim oStyleEnt As New Entities.Style

    Dim oPatternData As New Business.Pattern
    Dim oPatternEnt As New Entities.Pattern

    Dim oItemData As New Business.Item
    Dim oItemEnt As New Entities.Item

    Dim dtbItemCategory As DataTable
    Dim dtbDepartment As DataTable
    Dim dtbBrand As DataTable
    Dim dtbStyle As DataTable
    Dim dtbPattern As DataTable
    Dim dtbItem As DataTable
    Dim dtbSupplier As New DataTable
    Dim dtbSize As New DataTable
    Dim dtbColor As New DataTable
    Dim dtbDesignNo As New DataTable
    Dim dtbLotNo As New DataTable

    Dim bolItemCategory As Boolean = False
    Dim bolDepartment As Boolean = False
    Dim bolBrand As Boolean = False
    Dim bolStyle As Boolean = False
    Dim bolPattern As Boolean = False
    Dim bolItemHelp As Boolean = False

    Dim bolSize As Boolean = False
    Dim bolColor As Boolean = False
    Dim bolDesignNo As Boolean = False
    Dim bolLotNo As Boolean = False
    Dim bolSupplier As Boolean = False

    Dim btyEntryType As Byte

#End Region

#Region " Constants For Grid "


    Const GRID_COLUMN_ITEM_NAME As Byte = 0
    Const GRID_COLUMN_SIZE As Byte = 1
    Const GRID_COLUMN_PURCHASE As Byte = 2
    Const GRID_COLUMN_SALE As Byte = 3
    Const GRID_COLUMN_CLOSING As Byte = 4
    Const GRID_COLUMN_PURCHASERATE As Byte = 5
    Const GRID_COLUMN_SELLRATE As Byte = 6
    Const GRID_COLUMN_AvgCostRate As Byte = 7

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            dtbBrand = oBrandData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            dtbDepartment = oDepartmentData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbItemCategory = oItemCategoryData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbPattern = oPatternData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            dtbStyle = oStyleData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSupplier = oSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControl()
            txtQuantity.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
            Call GetStockData()
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            Call GetStockData()
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .txtBrand.Tag = 0
            .txtBrand.Text = ""

            .txtDepartment.Tag = 0
            .txtDepartment.Text = ""

            .txtItemCategory.Tag = 0
            .txtItemCategory.Text = ""

            .txtPattern.Tag = 0
            .txtPattern.Text = ""

            .txtStyle.Tag = 0
            .txtStyle.Text = ""

            .txtQuantity.Text = 0
            .cmbQuantityCheck.SelectedIndex = 2
            .cmbGroupBy.SelectedIndex = 0
            .txtGroupBy.Tag = 0
            .txtGroupBy.Text = ""
            .txtGroupBy.Enabled = False

            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.grpMain.BackColor = Drawing.Color.LightGray
            Me.pnlSelection.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown

            Me.grpMain.BackColor = Drawing.Color.RosyBrown
            Me.pnlSelection.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Get Stock Data "

    Private Sub GetStockData()

        Dim strGroupBy As String = String.Empty
        Dim strSecondGroupBy As String = String.Empty

        Try

            strSQL = New System.Text.StringBuilder

            If rdoBrand.Checked Then
                strGroupBy = "mstBrand"
            End If

            If rdoDepartment.Checked Then
                strGroupBy = "mstDepartment"
            End If

            If rdoItem.Checked Then
                strGroupBy = "mstItem"
            End If

            If rdoItemCategory.Checked Then
                strGroupBy = "mstItemCategory"
            End If

            If rdoPattern.Checked Then
                strGroupBy = "mstPattern"
            End If

            If rdoStyle.Checked Then
                strGroupBy = "mstStyle"
            End If

            strSQL.Append("SELECT   ISNULL(" & strGroupBy & ".Name,'') As Name, ")

            If cmbGroupBy.SelectedIndex = 1 Then ' Size
                strSQL.Append("ISNULL(mstSize.Name,'') As GroupName, ")
            ElseIf cmbGroupBy.SelectedIndex = 2 Then
                strSQL.Append("ISNULL(mstColor.Name,'') As GroupName, ")
            ElseIf cmbGroupBy.SelectedIndex = 3 Then
                strSQL.Append("ISNULL(mstDesignNo.Name,'') As GroupName, ")
            ElseIf cmbGroupBy.SelectedIndex = 4 Then
                strSQL.Append("ISNULL(mstLotNo.Name,'') As GroupName, ")
            Else
                strSQL.Append("'' As GroupName, ")
            End If

            strSQL.Append("         ISNULL(SUM(mstTagItem.Quantity) - SUM(mstTagItem.PurchaseReturnQuantity),0) As PurchaseQty, " & _
                          "         ISNULL(SUM(mstTagItem.SaleQuantity) - SUM(mstTagItem.SalesReturnQuantity),0) As SaleQty, " & _
                          "         ISNULL(SUM(mstTagItem.CurrentStock),0) As ClosingQty, " & _
                          "         ISNULL(Round(AVG(mstTagItem.CostPrice),0),2)As AvgPurchaseRate, " & _
                          "         ISNULL(Round(AVG(mstTagItem.SellRate),0),2)As AvgSellRate, " & _
                          "         ISNULL(Round(Sum(mstTagItem.CurrentStock*mstTagItem.CostPrice),0),2)As AvgCostRate " & _
                          "FROM     mstTagItem " & _
                          "         LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                          "         LEFT JOIN mstItemCategory On mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                          "         LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
                          "         LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
                          "         LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
                          "         LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code " & _
                          "         LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                          "         LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                          "         LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code " & _
                          "         LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                          "WHERE    mstTagItem.IsDeleted = 0 ")

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL.Append(" And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL)
            End If

            If txtItem.Tag <> 0 Then
                strSQL.Append(" And mstTagItem.ItemCode = " & txtItem.Tag)
            End If

            If txtBrand.Tag <> 0 Then
                strSQL.Append(" And mstItem.BrandCode = " & txtBrand.Tag)
            End If

            If txtStyle.Tag <> 0 Then
                strSQL.Append(" And mstItem.StyleCode = " & txtStyle.Tag)
            End If

            If txtPattern.Tag <> 0 Then
                strSQL.Append(" And mstItem.PatternCode = " & txtPattern.Tag)
            End If

            If txtItemCategory.Tag <> 0 Then
                strSQL.Append(" And mstItem.ItemCategoryCode = " & txtItemCategory.Tag)
            End If

            If txtDepartment.Tag <> 0 Then
                strSQL.Append(" And mstItem.DepartmentCode = " & txtDepartment.Tag)
            End If

            If txtSupplier.Tag <> 0 Then
                strSQL.Append(" And mstTagItem.SupplierCode = " & txtSupplier.Tag)
            End If


            If cmbGroupBy.SelectedIndex = 1 Then ' Size
                If txtGroupBy.Tag <> 0 Then
                    strSQL.Append(" And mstTagItem.SizeCode = " & txtGroupBy.Tag)
                End If

            ElseIf cmbGroupBy.SelectedIndex = 2 Then
                If txtGroupBy.Tag <> 0 Then
                    strSQL.Append(" And mstTagItem.ColorCode = " & txtGroupBy.Tag)
                End If
            ElseIf cmbGroupBy.SelectedIndex = 3 Then
                If txtGroupBy.Tag <> 0 Then
                    strSQL.Append(" And mstTagItem.DesignCode = " & txtGroupBy.Tag)
                End If
            ElseIf cmbGroupBy.SelectedIndex = 4 Then
                If txtGroupBy.Tag <> 0 Then
                    strSQL.Append(" And mstTagItem.LotNoCode = " & txtGroupBy.Tag)
                End If
            End If

            strSQL.Append(" GROUP BY " & strGroupBy & ".Name")

            If cmbGroupBy.SelectedIndex = 1 Then ' Size
                strSQL.Append(", mstSize.Name ")
                dgStockData.Columns(GRID_COLUMN_SIZE).HeaderText = "Size"
            ElseIf cmbGroupBy.SelectedIndex = 2 Then
                strSQL.Append(", mstColor.Name")
                dgStockData.Columns(GRID_COLUMN_SIZE).HeaderText = "Color"
            ElseIf cmbGroupBy.SelectedIndex = 3 Then
                strSQL.Append(", mstDesignNo.Name")
                dgStockData.Columns(GRID_COLUMN_SIZE).HeaderText = "Design No"
            ElseIf cmbGroupBy.SelectedIndex = 4 Then
                strSQL.Append(", mstLotNo.Name")
                dgStockData.Columns(GRID_COLUMN_SIZE).HeaderText = "Lot No"
            Else
                dgStockData.Columns(GRID_COLUMN_SIZE).HeaderText = ""
            End If

            If txtQuantity.Text <> "" Then
                If cmbQuantityCheck.SelectedIndex = 0 Then 'less than
                    strSQL.Append(" HAVING ISNULL(SUM(mstTagItem.CurrentStock),0) < " & Val(txtQuantity.Text))
                ElseIf cmbQuantityCheck.SelectedIndex = 1 Then ' Equal To
                    strSQL.Append(" HAVING ISNULL(SUM(mstTagItem.CurrentStock),0) = " & Val(txtQuantity.Text))
                Else
                    strSQL.Append(" HAVING ISNULL(SUM(mstTagItem.CurrentStock),0) > " & Val(txtQuantity.Text))
                End If
            End If

            strSQL.Append(" ORDER BY " & strGroupBy & ".Name")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            myDataView = New DataView(dtbReportData)

            dgStockData.Columns(GRID_COLUMN_ITEM_NAME).DataPropertyName = dtbReportData.Columns("Name").ToString
            dgStockData.Columns(GRID_COLUMN_SIZE).DataPropertyName = dtbReportData.Columns("GroupName").ToString
            dgStockData.Columns(GRID_COLUMN_PURCHASE).DataPropertyName = dtbReportData.Columns("PurchaseQty").ToString
            dgStockData.Columns(GRID_COLUMN_SALE).DataPropertyName = dtbReportData.Columns("SaleQty").ToString
            dgStockData.Columns(GRID_COLUMN_CLOSING).DataPropertyName = dtbReportData.Columns("ClosingQty").ToString
            dgStockData.Columns(GRID_COLUMN_PURCHASERATE).DataPropertyName = dtbReportData.Columns("AvgPurchaseRate").ToString
            dgStockData.Columns(GRID_COLUMN_SELLRATE).DataPropertyName = dtbReportData.Columns("AvgSellRate").ToString
            dgStockData.Columns(GRID_COLUMN_AvgCostRate).DataPropertyName = dtbReportData.Columns("AvgCostRate").ToString

            dgStockData.DataSource = myDataView

            If dgStockData.Rows.Count > 0 Then
                dgStockData.Rows(0).Selected = False
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " TextBox Key Up Event "

    Private Sub txtBrand_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBrand.KeyUp

        If e.KeyCode <> Keys.Tab And txtBrand.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = True
            bolItemHelp = False
            bolDepartment = False
            bolItemCategory = False
            bolPattern = False
            bolStyle = False
            bolColor = False
            bolSize = False
            bolDesignNo = False
            bolLotNo = False
            bolSupplier = False


            SearchControl.dtTable = dtbBrand

            SearchControl.HelpField = "BrandName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtBrand.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Brand Help"

        End If
    End Sub

    Private Sub txtDepartment_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDepartment.KeyUp
        If e.KeyCode <> Keys.Tab And txtDepartment.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolItemHelp = False
            bolDepartment = True
            bolItemCategory = False
            bolPattern = False
            bolStyle = False
            bolColor = False
            bolSize = False
            bolDesignNo = False
            bolLotNo = False
            bolSupplier = False

            SearchControl.dtTable = dtbDepartment

            SearchControl.HelpField = "DepartmentName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtDepartment.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Department Help"

        End If
    End Sub

    Private Sub txtItemCategory_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItemCategory.KeyUp
        If e.KeyCode <> Keys.Tab And txtItemCategory.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolItemHelp = False
            bolDepartment = False
            bolItemCategory = True
            bolPattern = False
            bolStyle = False
            bolColor = False
            bolSize = False
            bolDesignNo = False
            bolLotNo = False
            bolSupplier = False

            SearchControl.dtTable = dtbItemCategory

            SearchControl.HelpField = "ItemCategoryName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtItemCategory.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "ItemCategory Help"

        End If
    End Sub

    Private Sub txtPattern_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPattern.KeyUp
        If e.KeyCode <> Keys.Tab And txtPattern.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolItemHelp = False
            bolDepartment = False
            bolItemCategory = False
            bolPattern = True
            bolStyle = False
            bolColor = False
            bolSize = False
            bolDesignNo = False
            bolLotNo = False
            bolSupplier = False

            SearchControl.dtTable = dtbPattern

            SearchControl.HelpField = "PatternName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtPattern.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Pattern Help"

        End If
    End Sub

    Private Sub txtStyle_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtStyle.KeyUp
        If e.KeyCode <> Keys.Tab And txtStyle.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolBrand = False
            bolItemHelp = False
            bolDepartment = False
            bolItemCategory = False
            bolPattern = False
            bolStyle = True
            bolColor = False
            bolSize = False
            bolDesignNo = False
            bolLotNo = False
            bolSupplier = False

            SearchControl.dtTable = dtbStyle

            SearchControl.HelpField = "StyleName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtStyle.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Style Help"

        End If
    End Sub

    Private Sub txtItem_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyUp
        If e.KeyCode <> Keys.Tab And txtItem.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolBrand = False
            bolItemHelp = True
            bolDepartment = False
            bolItemCategory = False
            bolPattern = False
            bolStyle = False
            bolColor = False
            bolSize = False
            bolDesignNo = False
            bolLotNo = False
            bolSupplier = False

            SearchControl.dtTable = dtbItem

            SearchControl.HelpField = "ItemName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtItem.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Item Help"

        End If
    End Sub

    Private Sub txtSupplier_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSupplier.KeyUp

        If e.KeyCode <> Keys.Tab And txtSupplier.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolItemHelp = False
            bolDepartment = False
            bolItemCategory = False
            bolPattern = False
            bolStyle = False
            bolColor = False
            bolSize = False
            bolDesignNo = False
            bolLotNo = False
            bolSupplier = True

            SearchControl.dtTable = dtbSupplier

            SearchControl.HelpField = "SupplierName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtSupplier.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"

        End If
    End Sub

    Private Sub txtGroupBy_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGroupBy.KeyUp
        If e.KeyCode <> Keys.Tab And txtGroupBy.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolItemHelp = False
            bolDepartment = False
            bolItemCategory = False
            bolPattern = False
            bolStyle = False
            bolColor = False
            bolSize = False
            bolDesignNo = False
            bolLotNo = False
            bolSupplier = False
            Select Case CByte(cmbGroupBy.SelectedIndex)
                Case 1 'Size
                    bolSize = True
                    SearchControl.dtTable = dtbSize
                    SearchControl.HelpField = "SizeName"
                    lblHelpName.Text = "Size Help"
                Case 2 'Color
                    bolColor = True
                    SearchControl.dtTable = dtbColor
                    SearchControl.HelpField = "ColorName"
                    lblHelpName.Text = "Color Help"
                Case 3 'DesignNo
                    bolDesignNo = True
                    SearchControl.dtTable = dtbDesignNo
                    SearchControl.HelpField = "DesignNoName"
                    lblHelpName.Text = "Design No Help"
                Case 4 'LotNo
                    bolLotNo = True
                    SearchControl.dtTable = dtbLotNo
                    SearchControl.HelpField = "LotNoName"
                    lblHelpName.Text = "Lot No Help"
            End Select

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtGroupBy.Text
            SearchControl.txtSearch.Focus()

        End If
    End Sub


#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolBrand Then

            txtBrand.Tag = r(0)
            txtBrand.Text = r(1)

            btnShowData.Focus()


        ElseIf bolDepartment Then

            txtDepartment.Tag = r(0)
            txtDepartment.Text = r(1)

            btnShowData.Focus()

        ElseIf bolItemCategory Then

            txtItemCategory.Tag = r(0)
            txtItemCategory.Text = r(1)

            btnShowData.Focus()

        ElseIf bolPattern Then

            txtPattern.Tag = r(0)
            txtPattern.Text = r(1)

            btnShowData.Focus()


        ElseIf bolStyle Then

            txtStyle.Tag = r(0)
            txtStyle.Text = r(1)

            btnShowData.Focus()

        ElseIf bolItemHelp Then

            txtItem.Tag = r(0)
            txtItem.Text = r(1)

            cmbGroupBy.Focus()

        ElseIf bolSupplier Then
            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)
            btnShowData.Focus()

        ElseIf bolSize Then
            txtGroupBy.Tag = r(0)
            txtGroupBy.Text = r(1)
            btnShowData.Focus()
        ElseIf bolColor Then
            txtGroupBy.Tag = r(0)
            txtGroupBy.Text = r(1)
            btnShowData.Focus()
        ElseIf bolDesignNo Then
            txtGroupBy.Tag = r(0)
            txtGroupBy.Text = r(1)
            btnShowData.Focus()
        ElseIf bolLotNo Then
            txtGroupBy.Tag = r(0)
            txtGroupBy.Text = r(1)
            btnShowData.Focus()
        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


    End Sub

#End Region

#Region " Help Close "
    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolBrand Then
            txtBrand.Tag = 0
            txtBrand.Text = ""

            txtBrand.Focus()


        ElseIf bolDepartment Then
            txtDepartment.Tag = 0
            txtDepartment.Text = ""

            txtDepartment.Focus()

        ElseIf bolItemCategory Then
            txtItemCategory.Tag = 0
            txtItemCategory.Text = ""

            txtItemCategory.Focus()

        ElseIf bolPattern Then
            txtPattern.Tag = 0
            txtPattern.Text = ""

            txtPattern.Focus()

        ElseIf bolStyle Then

            txtStyle.Tag = 0
            txtStyle.Text = ""

            txtStyle.Focus()

        ElseIf bolItemHelp Then

            txtItem.Tag = 0
            txtItem.Text = ""

            txtItem.Focus()

        End If

    End Sub

#End Region

    Private Sub btnShowData_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnShowData.Click
        Call GetStockData()
    End Sub

    Private Sub cmbGroupBy_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbGroupBy.SelectedIndexChanged
        If cmbGroupBy.SelectedIndex <> 0 Then
            txtGroupBy.Enabled = True
            txtGroupBy.Focus()
        Else
            txtGroupBy.Enabled = False
            txtGroupBy.Tag = 0
            txtGroupBy.Text = ""
        End If
    End Sub

    Private Sub rdoBrand_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoBrand.CheckedChanged
        If Not rdoBrand.Checked Then
            txtBrand.Tag = 0
            txtBrand.Text = ""
        Else
            txtBrand.Focus()
        End If
    End Sub
    Private Sub rdoItemCategory_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoItemCategory.CheckedChanged
        If Not rdoItemCategory.Checked Then
            txtItemCategory.Tag = 0
            txtItemCategory.Text = ""
        Else
            txtItemCategory.Focus()
        End If
    End Sub

    Private Sub rdoDepartment_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoDepartment.CheckedChanged
        If Not rdoDepartment.Checked Then
            txtDepartment.Tag = 0
            txtDepartment.Text = ""
        Else
            txtDepartment.Focus()
        End If
    End Sub

    Private Sub rdoStyle_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoStyle.CheckedChanged
        If Not rdoStyle.Checked Then
            txtStyle.Tag = 0
            txtStyle.Text = ""
        Else
            txtStyle.Focus()
        End If
    End Sub

    Private Sub rdoPattern_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoPattern.CheckedChanged
        If Not rdoPattern.Checked Then
            txtPattern.Tag = 0
            txtPattern.Text = ""
        Else
            txtPattern.Focus()
        End If
    End Sub

    Private Sub rdoItem_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoItem.CheckedChanged
        If Not rdoItem.Checked Then
            txtItem.Tag = 0
            txtItem.Text = ""
        Else
            txtItem.Focus()
        End If
    End Sub
#Region " Print "
    Private Sub btnToolPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Try
            If dtbReportData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_BUSINESS_LOWSTOCK_ANALYSIS.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_BUSINESS_LOWSTOCK_ANALYSIS.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_BUSINESS_LOWSTOCK_ANALYSIS.rdlc"
                End If

                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_BUSINESS_LOWSTOCK_ANALYSIS.rdlc"

                Dim p As ReportParameter() = New ReportParameter(1) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text))

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_BUSINESS_LOWSTOCK_ANALYSIS", dtbReportData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

End Class
