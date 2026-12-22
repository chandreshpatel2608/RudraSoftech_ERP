#Region " Imports "

Imports Demo.Business
Imports Demo.Entities
Imports System.Collections.Generic

#End Region

Public Class frmBarcodeStockInquiry

#Region " Constants For Item Grid "

    Private Const Cons_Grid_TagItem_Code As Byte = 0
    Private Const Cons_Grid_TagItem_BarCode As Byte = 1
    Private Const Cons_Grid_TagItem_ItemCategory As Byte = 2
    Private Const Cons_Grid_TagItem_ItemName As Byte = 3
    Private Const Cons_Grid_TagItem_Brand As Byte = 4
    Private Const Cons_Grid_TagItem_Style As Byte = 5
    Private Const Cons_Grid_TagItem_Pattern As Byte = 6
    Private Const Cons_Grid_TagItem_DesignNo As Byte = 7
    Private Const Cons_Grid_TagItem_Size As Byte = 8
    Private Const Cons_Grid_TagItem_Color As Byte = 9
    Private Const Cons_Grid_TagItem_LotNo As Byte = 10
    Private Const Cons_Grid_TagItem_Stock As Byte = 11
    Private Const Cons_Grid_TagItem_CostRate As Byte = 12
    Private Const Cons_Grid_TagItem_SellRate As Byte = 13

#End Region

#Region " Private Properties & Methods "
    Dim oTagItemData As New Business.TagItem
    Dim oTagItemEnt As New Entities.TagItem
    Dim dtbStock As DataTable
    Dim myDataView As DataView
    Dim btyEntryType As Byte
    Dim intSelectedBarCode As Integer
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            btyEntryType = CONST_ENTRYTYPE_LEGAL
            SetEntryType(btyEntryType)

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
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
        End If
    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightSteelBlue
            Me.Panel1.BackColor = Drawing.Color.LightSteelBlue

            btyEntryType = btyPassEntryType
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If

        Call GetStockData()

    End Sub
#End Region

#Region " Get Stock Data "

    Private Sub GetStockData()

        Dim strSql As String
        Dim oGetData As New Business.GetRecordSet
        Dim intColCount As Integer

        Try

            strSql = "SELECT  mstTagItem.Code, " & _
                     "        mstTagItem.BarCode, " & _
                     "        ISNULL(mstItemCategory.Name,'') As ItemCategoryName, " & _
                     "        mstTagItem.Name As ItemName, " & _
                     "        ISNULL(mstBrand.Name,'') As BrandName, " & _
                     "        ISNULL(mstStyle.Name,'') As StyleName, " & _
                     "        ISNULL(mstPattern.Name,'') As PatternName, " & _
                     "        ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                     "        ISNULL(mstSize.Name,'') As SizeName, " & _
                     "        ISNULL(mstColor.Name,'') As ColorName, " & _
                     "        ISNULL(mstLotNo.Name,'') As LotNo, " & _
                     "        mstTagItem.CurrentStock As Stock, " & _
                     "        mstTagItem.CostPrice, " & _
                     "        mstTagItem.TagPrice " & _
                     "FROM    mstTagItem " & _
                     "        LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                     "        LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                     "        LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
                     "        LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
                     "        LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
                     "        LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                     "        LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                     "        LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                     "        LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code " & _
                     "WHERE   mstTagItem.IsDeleted = " & CONST_NO


            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSql = strSql & " And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL
            Else
                strSql = strSql & " And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_ILLEGAL
            End If

            strSql = strSql & " ORDER BY mstTagItem.Code"


            dtbStock = oGetData.OpenRecordSet(strSql)

            myDataView = New DataView(dtbStock)
            For Each column As DataColumn In dtbStock.Columns
                dgStock.Columns(intColCount).DataPropertyName = dtbStock.Columns(intColCount).ToString
                intColCount += 1
            Next

            Call FilterGrid()

            If dtbStock.Rows.Count > 0 Then
                dgStock.Rows(0).Selected = False
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Filter Grid "
    Private Sub FilterGrid()
        Dim strFilter As New System.Text.StringBuilder

        Try

            If txtBarCode.Text <> "" Then
                strFilter.Append(" AND BarCode Like '%" & txtBarCode.Text & "%'")
            End If

            If txtItemCategory.Text <> "" Then
                strFilter.Append(" AND ItemCategoryName Like '%" & txtItemCategory.Text & "%'")
            End If

            If txtItemName.Text <> "" Then
                strFilter.Append(" AND ItemName Like '%" & txtItemName.Text & "%'")
            End If

            If txtBrand.Text <> "" Then
                strFilter.Append(" AND BrandName Like '%" & txtBrand.Text & "%'")
            End If

            If txtStyle.Text <> "" Then
                strFilter.Append(" AND StyleName Like '%" & txtStyle.Text & "%'")
            End If

            If txtPattern.Text <> "" Then
                strFilter.Append(" AND PatternName Like '%" & txtPattern.Text & "%'")
            End If

            If txtSize.Text <> "" Then
                strFilter.Append(" AND SizeName = '" & txtSize.Text & "'")
            End If

            If txtDesignNo.Text <> "" Then
                strFilter.Append(" AND DesignNo Like '%" & txtDesignNo.Text & "%'")
            End If

            If txtColor.Text <> "" Then
                strFilter.Append(" AND ColorName Like '%" & txtColor.Text & "%'")
            End If

            If txtLotNo.Text <> "" Then
                strFilter.Append(" AND LotNo Like '%" & txtLotNo.Text & "%'")
            End If

            If Val(txtCostRate.Text) <> 0 Then
                strFilter.Append(" AND CostPrice = " & txtCostRate.Text)
            Else
                strFilter.Append(" AND 1 = 1")
            End If

            If Val(txtSellRate.Text) <> 0 Then
                strFilter.Append(" AND TagPrice = " & txtSellRate.Text)
            Else
                strFilter.Append(" AND 1 = 1")
            End If

            If txtStock.Text <> "" Then
                strFilter.Append(" AND Stock = " & Val(txtStock.Text))
            End If

            If strFilter.Length > 5 Then
                strFilter.Remove(0, 4)
            End If


            myDataView.RowFilter = strFilter.ToString
            dgStock.DataSource = myDataView


            Dim intStock As Double
            Dim intCostRate As Double
            Dim intSaleRate As Double

            For intLoop As Integer = 0 To dgStock.RowCount - 1
                intStock += dgStock.Item(Cons_Grid_TagItem_Stock, intLoop).Value
                intCostRate += CDbl(dgStock.Item(Cons_Grid_TagItem_CostRate, intLoop).Value) * CDbl(dgStock.Item(Cons_Grid_TagItem_Stock, intLoop).Value)
                intSaleRate += CDbl(dgStock.Item(Cons_Grid_TagItem_SellRate, intLoop).Value) * CDbl(dgStock.Item(Cons_Grid_TagItem_Stock, intLoop).Value)
            Next

            dgItemSummary.Columns(Cons_Grid_TagItem_Stock).HeaderText = intStock

            If intStock > 0 Then
                dgItemSummary.Columns(Cons_Grid_TagItem_CostRate).HeaderText = Math.Round(intCostRate \ intStock, 0)
                dgItemSummary.Columns(Cons_Grid_TagItem_SellRate).HeaderText = Math.Round(intSaleRate \ intStock, 0)
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtBrand_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBrand.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtItemCategory_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItemCategory.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtItemName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItemName.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtStyle_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtStyle.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtPattern_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPattern.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtLotNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLotNo.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSize_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSize.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtColor_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtColor.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtStock_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtStock.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtCostRate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCostRate.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtSellRate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSellRate.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtReferenceNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDesignNo.TextChanged
        Call FilterGrid()
    End Sub

#End Region

#Region " BarCode Item Cell Double Click "

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgStock.CellDoubleClick
        intSelectedBarCode = dgStock.Item(0, dgStock.CurrentRow.Index).Value
        GetSelectedItemDetail(intSelectedBarCode)
    End Sub

    Private Sub GetSelectedItemDetail(ByVal intItemCode As Integer)
        Dim strSql As String
        Dim dtbPurchaseDetail As DataTable
        Dim dtbSalesDetail As DataTable
        Dim oGetData As New Business.GetRecordSet
        Dim intColCount As Integer
        Try

            'Fill PurchaseDetail
            strSql = "Select mstTagItem.PurchaseDate, " & _
                     "       ISNULL(tranPurchaseHeader.BillNo, '') As BillNo, " & _
                     "       ISNULL(mstSupplier.Name,'') As SupplierName, " & _
                     "       mstTagItem.Quantity, " & _
                     "       mstTagItem.PurchasePrice " & _
                     "From   mstTagItem " & _
                     "       LEFT JOIN tranPurchaseHeader ON mstTagItem.PurchaseCode = tranPurchaseHeader.Code " & _
                     "       LEFT JOIN mstSupplier On tranPurchaseHeader.SupplierCode = mstSupplier.Code " & _
                     "Where  mstTagItem.Code = " & intItemCode

            dtbPurchaseDetail = oGetData.OpenRecordSet(strSql)

            For Each column As DataColumn In dtbPurchaseDetail.Columns
                dgPurchaseDetail.Columns(intColCount).DataPropertyName = dtbPurchaseDetail.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgPurchaseDetail.DataSource = dtbPurchaseDetail.DefaultView

            'dgPurchaseDetail.RowCount = 0
            'dgPurchaseDetail.Rows.Clear()

            'If dtbPurchaseDetail.Rows.Count > 0 Then


            'End If

            'Fill SalesDetail
            strSql = "Select tranSalesHeader.DocumentDate, " & _
                     "       ISNULL(tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix, '') As BillNo, " & _
                     "       ISNULL(tranSalesHeader.CustomerName,'') As CustomerName, " & _
                     "       (CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Quantity ELSE tranSalesDetail.Quantity *-1 END) As Quantity, " & _
                     "       tranSalesDetail.NetRate " & _
                     "From   tranSalesDetail " & _
                     "       LEFT JOIN tranSalesHeader ON tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                     "Where  tranSalesDetail.TagItemCode = " & intItemCode & " " & _
                     "UNION ALL " & _
                     "Select tranSalesHeaderI.DocumentDate, " & _
                     "       ISNULL(tranSalesHeaderI.DocumentNoPrefix+''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix, '') As BillNo, " & _
                     "       ISNULL(tranSalesHeaderI.CustomerName,'') As CustomerName, " & _
                     "       (CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Quantity ELSE tranSalesDetailI.Quantity *-1 END) As Quantity, " & _
                     "       tranSalesDetailI.NetRate " & _
                     "From   tranSalesDetailI " & _
                     "       LEFT JOIN tranSalesHeaderI ON tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code " & _
                     "Where  tranSalesDetailI.TagItemCode = " & intItemCode & " " & _
                     "UNION ALL " & _
                     "Select tranSalesReturnHeader.DocumentDate, " & _
                     "       ISNULL(tranSalesReturnHeader.DocumentNoPrefix+''+tranSalesReturnHeader.DocumentNo+''+tranSalesReturnHeader.DocumentNoSufix, '') As BillNo, " & _
                     "       ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                     "       tranSalesReturnDetail.Quantity *-1 As Quantity, " & _
                     "       tranSalesReturnDetail.Rate As NetRate " & _
                     "From   tranSalesReturnDetail " & _
                     "       LEFT JOIN tranSalesReturnHeader ON tranSalesReturnDetail.HeaderCode = tranSalesReturnHeader.Code " & _
                     "       LEFT JOIN mstCustomer ON tranSalesReturnHeader.CustomerCode = mstCustomer.Code " & _
                     "Where  tranSalesReturnDetail.TagItemCode = " & intItemCode & " " & _
                     "UNION ALL " & _
                     "Select tranSalesReturnHeaderI.DocumentDate, " & _
                     "       ISNULL(tranSalesReturnHeaderI.DocumentNoPrefix+''+tranSalesReturnHeaderI.DocumentNo+''+tranSalesReturnHeaderI.DocumentNoSufix, '') As BillNo, " & _
                     "       ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                     "       tranSalesReturnDetailI.Quantity *-1 As Quantity, " & _
                     "       tranSalesReturnDetailI.Rate As NetRate " & _
                     "From   tranSalesReturnDetailI " & _
                     "       LEFT JOIN tranSalesReturnHeaderI ON tranSalesReturnDetailI.HeaderCode = tranSalesReturnHeaderI.Code " & _
                     "       LEFT JOIN mstCustomer ON tranSalesReturnHeaderI.CustomerCode = mstCustomer.Code " & _
                     "Where  tranSalesReturnDetailI.TagItemCode = " & intItemCode


            dtbSalesDetail = oGetData.OpenRecordSet(strSql)

            intColCount = 0
            For Each column As DataColumn In dtbSalesDetail.Columns
                dgSalesDetail.Columns(intColCount).DataPropertyName = dtbSalesDetail.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgSalesDetail.DataSource = dtbSalesDetail.DefaultView

            'dgSalesDetail.RowCount = 0
            'dgSalesDetail.Rows.Clear()

            'If dtbSalesDetail.Rows.Count > 0 Then

            'End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

End Class