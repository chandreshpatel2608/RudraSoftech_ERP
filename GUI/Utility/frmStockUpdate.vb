#Region " Imports "

Imports Business
Imports Entities
Imports System.Collections.Generic

#End Region

Public Class frmStockUpdate

#Region " Constants For Item Grid "

    Private Const Cons_Grid_TagItem_Code As Byte = 0
    Private Const Cons_Grid_TagItem_BarCode As Byte = 1
    Private Const Cons_Grid_TagItem_ItemCategory As Byte = 2
    Private Const Cons_Grid_TagItem_ItemName As Byte = 3
    Private Const Cons_Grid_TagItem_Brand As Byte = 4
    Private Const Cons_Grid_TagItem_ReferenceNo As Byte = 5
    Private Const Cons_Grid_TagItem_Size As Byte = 6
    Private Const Cons_Grid_TagItem_Color As Byte = 7
    Private Const Cons_Grid_TagItem_Stock As Byte = 8
    Private Const Cons_Grid_TagItem_CostRate As Byte = 9
    Private Const Cons_Grid_TagItem_MRP As Byte = 10
    Private Const Cons_Grid_TagItem_SellRate As Byte = 11
    Private Const Cons_Grid_TagItem_DiscountPercentage As Byte = 12
    Private Const Cons_Grid_TagItem_Commission As Byte = 13
    Private Const Cons_Grid_TagItem_SelectUnSelect As Byte = 14

#End Region

#Region " Private Properties & Methods "
    Dim oTagItemData As New Business.TagItem
    Dim oTagItemEnt As New Entities.TagItem
    Dim dtbStock As DataTable
    Dim myDataView As DataView
    Dim btyEntryType As Byte
    Dim intSelectedBarCode As Integer

    Dim dtbDesignNo As New DataTable
    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            'txtMRPFrom.Text = Format(0, "#0.00")
            'txtMRPTo.Text = Format(0, "#0.00")

            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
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
            Me.BackColor = Drawing.Color.LightGray
            Me.Panel1.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If

        If Val(lblSelectedItem.Text) <> 0 Then

            Dim intSelectedConvertCode As Integer
            Dim objDBError As New Business.DBError

            If MsgBox("Do You Want To Converted Selected Items ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                For intI As Integer = 0 To dgStock.RowCount - 1


                    If Not IsDBNull(dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, dgStock.CurrentRow.Index).Value) Then
                        If dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value Then

                            intSelectedConvertCode = dgStock.Item(Cons_Grid_TagItem_Code, intI).Value

                            If intSelectedConvertCode <> 0 Then

                                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                                    oTagItemEnt = oTagItemData.SelectSingleRecord(intSelectedConvertCode)
                                    With oTagItemEnt
                                        .StockEntryType = CONST_ENTRYTYPE_LEGAL
                                    End With
                                    objDBError = oTagItemData.UpdateRecord(oTagItemEnt)
                                Else
                                    oTagItemEnt = oTagItemData.SelectSingleRecord(intSelectedConvertCode)
                                    With oTagItemEnt
                                        .StockEntryType = CONST_ENTRYTYPE_ILLEGAL
                                    End With
                                    objDBError = oTagItemData.UpdateRecord(oTagItemEnt)
                                End If

                            End If
                        End If
                    End If
                Next

                Call MsgBox("Item Converted Succesfully...!")

            End If

        End If

        lblSelectedItem.Text = ""
        Call GetStockData()

        For Each row As DataGridViewRow In dgStock.Rows
            row.Cells(Cons_Grid_TagItem_SellRate).Style.BackColor = Drawing.Color.LightPink
            row.Cells(Cons_Grid_TagItem_DiscountPercentage).Style.BackColor = Drawing.Color.LightPink
            row.Cells(Cons_Grid_TagItem_Commission).Style.BackColor = Drawing.Color.LightPink
        Next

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
                     "        mstTagItem.PurchaseDate As PurchaseDate, " & _
                     "        mstTagItem.Name As ItemName, " & _
                     "        ISNULL(mstBrand.Name,'') As BrandName, " & _
                     "        ISNUll(mstDesignNo.Name,'')As DesignNo, " & _
                     "        ISNULL(mstSize.Name,'') As SizeName, " & _
                     "        ISNULL(mstColor.Name,'') As ColorName, " & _
                     "        mstTagItem.CurrentStock As Stock, " & _
                     "        mstTagItem.CostPrice, " & _
                     "        mstTagItem.TagPrice, " & _
                     "        mstTagItem.SellRate, " & _
                     "        mstTagItem.DiscountPercentage, " & _
                     "        mstTagItem.SalesManCommission As Commission, " & _
                     "        0 As Selected " & _
                     "FROM    mstTagItem " & _
                     "        LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                     "        LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                     "        LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
                     "        LEFT JOIN mstDesignNO ON  mstTagItem.DesignCode=mstDesignNo.Code" & _
                     "        LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
                     "        LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
                     "        LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                     "        LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                     "WHERE   mstTagItem.IsDeleted = " & CONST_NO

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSql = strSql & " And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL
            Else
                strSql = strSql & " And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_ILLEGAL
            End If

            strSql = strSql & " ORDER BY mstTagItem.BarCode"


            dtbStock = oGetData.OpenRecordSet(strSql)

            myDataView = New DataView(dtbStock)
            For Each column As DataColumn In dtbStock.Columns
                dgStock.Columns(intColCount).DataPropertyName = dtbStock.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgStock.DataSource = myDataView

            If dtbStock.Rows.Count > 0 Then
                dgStock.Rows(0).Selected = False
            End If

            Call FilterGrid()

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

            If txtItemName.Text <> "" Then
                strFilter.Append(" AND ItemName Like '%" & txtItemName.Text & "%'")
            End If

            If txtBrand.Text <> "" Then
                strFilter.Append(" AND BrandName Like '%" & txtBrand.Text & "%'")
            End If

            If txtReferenceNo.Text <> "" Then
                strFilter.Append(" AND DesignNo Like '%" & txtReferenceNo.Text & "%'")
            End If

            If txtSize.Text <> "" Then
                strFilter.Append(" AND SizeName Like '%" & txtSize.Text & "%'")
            End If

            If txtColor.Text <> "" Then
                strFilter.Append(" AND ColorName Like '%" & txtColor.Text & "%'")
            End If

            If Val(txtCostRate.Text) <> 0 Then
                strFilter.Append(" AND CostPrice = " & txtCostRate.Text)
            Else
                strFilter.Append(" AND 1 = 1")
            End If

            If Val(txtSellRate.Text) <> 0 Then
                strFilter.Append(" AND SellRate = " & txtSellRate.Text)
            Else
                strFilter.Append(" AND 1 = 1")
            End If

            If Val(txtCommission.Text) <> 0 Then
                strFilter.Append(" AND Commission = " & txtCommission.Text)
            Else
                strFilter.Append(" AND 1 = 1")
            End If

            If txtStock.Text <> "" Then
                strFilter.Append(" AND Stock = " & Val(txtStock.Text))
            End If

            'MRP

            If Val(txtMRPFrom.Text) <> 0 Then
                strFilter.Append(" AND SellRate >= " & CDbl(txtMRPFrom.Text))
            Else
                strFilter.Append(" AND 1 = 1")
            End If

            If Val(txtMRPTo.Text) <> 0 Then
                strFilter.Append(" AND SellRate <= " & CDbl(txtMRPTo.Text))
            Else
                strFilter.Append(" AND 1 = 1")
            End If

            If dtpFromdate.Checked And dtpToDate.Checked Then
                strFilter.Append(" AND PurchaseDate >= '" & Format(dtpFromdate.Value, "yyyy-MM-dd") & "' AND PurchaseDate <= '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "'")
            Else
                strFilter.Append(" AND 1 = 1")
            End If

            'If txt.Text <> "" Then
            '    myDataView.RowFilter = "DocumentDate = '" & txtSearchDate.Text & "'"
            '    dgSearch.DataSource = myDataView
            'Else
            '    myDataView.RowFilter = ""
            '    dgSearch.DataSource = myDataView
            'End If

            If strFilter.Length > 5 Then
                strFilter.Remove(0, 4)
            End If

            myDataView.RowFilter = strFilter.ToString
            dgStock.DataSource = myDataView

            If dgStock.Rows.Count > 0 Then
                dgStock.Rows(0).Selected = False
            End If

            'Dim _contextmenu As New ContextMenuStrip
            '_contextmenu.Items.Add("Convert")
            'AddHandler _contextmenu.ItemClicked, AddressOf contextmenu_click
            'For Each rw As DataGridViewRow In dgStock.Rows
            '    rw.ContextMenuStrip = _contextmenu
            'Next

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    '#Region " Content Menu Click "
    '    Private Sub contextmenu_click(ByVal sender As System.Object, _
    '                                  ByVal e As ToolStripItemClickedEventArgs)

    '        Dim clickCell As DataGridViewCell = dgStock.SelectedCells(0)
    '        Dim intSelectedConvertCode As Integer
    '        Dim objDBError As New Business.DBError

    '        Try


    '            Select Case e.ClickedItem.Text

    '                Case "Convert"

    '                    If MsgBox("Do You Want To Convert Item ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

    '                        intSelectedConvertCode = dgStock.Item(Cons_Grid_TagItem_Code, dgStock.CurrentRow.Index).Value
    '                        If intSelectedConvertCode <> 0 Then

    '                            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
    '                                'btyEntryType = CONST_ENTRYTYPE_ILLEGAL
    '                                'Call GetVoucherTypeDetail()
    '                            Else
    '                                'btyEntryType = CONST_ENTRYTYPE_LEGAL
    '                                'Call GetVoucherTypeDetail()
    '                            End If

    '                            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
    '                                oTagItemEnt = oTagItemData.SelectSingleRecord(intSelectedConvertCode)
    '                                With oTagItemEnt
    '                                    .StockEntryType = CONST_ENTRYTYPE_ILLEGAL
    '                                End With
    '                                objDBError = oTagItemData.UpdateRecord(oTagItemEnt)
    '                            Else
    '                                oTagItemEnt = oTagItemData.SelectSingleRecord(intSelectedConvertCode)
    '                                With oTagItemEnt
    '                                    .StockEntryType = CONST_ENTRYTYPE_ILLEGAL
    '                                End With
    '                                objDBError = oTagItemData.UpdateRecord(oTagItemEnt)
    '                            End If

    '                        End If

    '                        Call MsgBox("Bill Converted Succesfully...!")
    '                        GetStockData()

    '                    End If

    '            End Select

    '        Catch ex As Exception
    '            Call MsgBox(ex.Message)
    '        End Try

    '    End Sub
    '#End Region

    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarCode.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtBrand_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBrand.TextChanged
        Call FilterGrid()
    End Sub


    Private Sub txtStockDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtStockDate.Validated
        Call FilterGrid()
    End Sub


    Private Sub txtItemName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItemName.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtReferenceNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReferenceNo.TextChanged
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

    Private Sub txtMRPFrom_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRPFrom.TextChanged
        Call FilterGrid()
    End Sub

    Private Sub txtMRPTo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRPTo.TextChanged
        Call FilterGrid()
    End Sub


    Private Sub chkCheckAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkCheckAll.CheckedChanged
        Dim intI As Integer
        Dim intSelectedItems As Integer

        If chkCheckAll.Checked Then

            For intI = 0 To dgStock.RowCount - 1
                dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value = True
                dgStock.Rows(intI).Selected = True
                intSelectedItems += 1


                dgStock.Item(Cons_Grid_TagItem_DiscountPercentage, intI).Value = Format(Val(txtChangeDiscountPercentage.Text), "#0.00")

                If Val(txtChangeSaleRate.Text) <> 0 Then
                    dgStock.Item(Cons_Grid_TagItem_SellRate, intI).Value = Format(CDbl(txtChangeSaleRate.Text), "#0.00")
                End If

                If Val(txtCommission.Text) <> 0 Then
                    dgStock.Item(Cons_Grid_TagItem_Commission, intI).Value = Format(CDbl(txtChangeCommission.Text), "#0.00")
                End If

            Next

        Else

            For intI = 0 To dgStock.RowCount - 1
                dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value = False
                dgStock.Rows(intI).Selected = False
            Next

        End If

        lblSelectedItem.Text = intSelectedItems

    End Sub

    Private Sub dgStock_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgStock.CellContentClick
        Dim intSelectedItems As Integer

        If e.ColumnIndex = Cons_Grid_TagItem_SelectUnSelect Then
            dgStock.EndEdit()
        End If

        For intI As Integer = 0 To dgStock.RowCount - 1
            If Not IsDBNull(dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value) Then
                If dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value Then
                    intSelectedItems += 1
                    dgStock.Rows(intI).Selected = True

                    If Val(txtChangeDiscountPercentage.Text) <> 0 Then
                        dgStock.Item(Cons_Grid_TagItem_DiscountPercentage, intI).Value = Format(CDbl(txtChangeDiscountPercentage.Text), "#0.00")
                    End If
                    If Val(txtChangeSaleRate.Text) <> 0 Then
                        dgStock.Item(Cons_Grid_TagItem_SellRate, intI).Value = Format(CDbl(txtChangeSaleRate.Text), "#0.00")
                    End If
                    If Val(txtChangeCommission.Text) <> 0 Then
                        dgStock.Item(Cons_Grid_TagItem_Commission, intI).Value = Format(CDbl(txtChangeCommission.Text), "#0.00")
                    End If

                Else
                    dgStock.Rows(intI).Selected = False
                End If
            Else
                dgStock.Rows(intI).Selected = False
            End If
        Next

        lblSelectedItem.Text = intSelectedItems
        
    End Sub

    Private Sub txtChangeDiscountPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChangeDiscountPercentage.Validated
        If Val(txtChangeDiscountPercentage.Text) <> 0 Then
            For intI As Integer = 0 To dgStock.RowCount - 1
                If Not IsDBNull(dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value) Then
                    If dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value Then
                        dgStock.Item(Cons_Grid_TagItem_DiscountPercentage, intI).Value = Format(CDbl(txtChangeDiscountPercentage.Text), "#0.00")
                    End If
                End If
            Next
        End If
    End Sub

    Private Sub txtChangeCommission_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChangeCommission.Validated
        If Val(txtChangeCommission.Text) <> 0 Then
            For intI As Integer = 0 To dgStock.RowCount - 1
                If Not IsDBNull(dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value) Then
                    If dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value Then
                        dgStock.Item(Cons_Grid_TagItem_Commission, intI).Value = Format(CDbl(txtChangeCommission.Text), "#0.00")
                    End If
                End If
            Next
        End If
    End Sub

    Private Sub txtChangeSaleRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChangeSaleRate.Validated
        If Val(txtChangeSaleRate.Text) <> 0 Then
            For intI As Integer = 0 To dgStock.RowCount - 1
                If Not IsDBNull(dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value) Then
                    If dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value Then
                        dgStock.Item(Cons_Grid_TagItem_SellRate, intI).Value = Format(CDbl(txtChangeSaleRate.Text), "#0.00")
                    End If
                End If
            Next
        End If
    End Sub

    Private Sub txtChangeMRP_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChangeMRP.Validated
        If Val(txtChangeMRP.Text) <> 0 Then
            For intI As Integer = 0 To dgStock.RowCount - 1
                If Not IsDBNull(dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value) Then
                    If dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value Then
                        dgStock.Item(Cons_Grid_TagItem_MRP, intI).Value = Format(CDbl(txtChangeMRP.Text), "#0.00")
                    End If
                End If
            Next
        End If
    End Sub


    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim objDBError As New Business.DBError

        Try

            For intI As Integer = 0 To dgStock.RowCount - 1
                If Not IsDBNull(dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value) Then
                    If dgStock.Item(Cons_Grid_TagItem_SelectUnSelect, intI).Value Then
                        oTagItemEnt = oTagItemData.SelectSingleRecord(dgStock.Item(Cons_Grid_TagItem_Code, intI).Value)
                        If oTagItemEnt IsNot Nothing Then
                            With oTagItemEnt
                                .DiscountPercentage = dgStock.Item(Cons_Grid_TagItem_DiscountPercentage, intI).Value
                                .TagPrice = dgStock.Item(Cons_Grid_TagItem_MRP, intI).Value
                                .SellRate = dgStock.Item(Cons_Grid_TagItem_SellRate, intI).Value
                                .SalesManCommission = dgStock.Item(Cons_Grid_TagItem_Commission, intI).Value
                                .BarCode = dgStock.Item(Cons_Grid_TagItem_BarCode, intI).Value
                            End With
                            objDBError = oTagItemData.UpdateRecord(oTagItemEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                Call MsgBox(objDBError.ErrorDesc)
                                Exit Sub
                            End If
                        End If
                    End If
                End If
            Next

            Call MsgBox("Stock Updates Successfully...!", MsgBoxStyle.Information, Me.Text)
            Me.Close()
            Me.Dispose()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub dgStock_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgStock.CellEndEdit
        Dim myDataView As DataView
        Dim strDesignNo As String
        Dim objDBError As New Business.DBError

        Try

        
            If e.ColumnIndex = Cons_Grid_TagItem_ReferenceNo Then
                If dgStock.Item(Cons_Grid_TagItem_ReferenceNo, dgStock.CurrentRow.Index).Value <> "" Then
                    strDesignNo = dgStock.Item(Cons_Grid_TagItem_ReferenceNo, dgStock.CurrentRow.Index).Value
                    myDataView = New DataView(dtbDesignNo)
                    myDataView.RowFilter = "DesignNoName Like '" & strDesignNo & "'"

                    If myDataView.Count > 0 Then
                        'txtDesignNo.Tag = myDataView.Item(0)("DesignNoCode")
                        oTagItemEnt = oTagItemData.SelectSingleRecord(dgStock.Item(Cons_Grid_TagItem_Code, dgStock.CurrentRow.Index).Value)
                        If oTagItemEnt IsNot Nothing Then
                            With oTagItemEnt
                                .DesignCode = myDataView.Item(0)("DesignNoCode")
                            End With
                            objDBError = oTagItemData.UpdateRecord(oTagItemEnt)
                        End If

                    Else

                        With oDesignNoEnt
                            .Name = strDesignNo
                        End With

                        objDBError = oDesignNoData.InsertRecord(oDesignNoEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            oTagItemEnt = oTagItemData.SelectSingleRecord(dgStock.Item(Cons_Grid_TagItem_Code, dgStock.CurrentRow.Index).Value)
                            If oTagItemEnt IsNot Nothing Then
                                With oTagItemEnt
                                    .DesignCode = objDBError.ReturnCode
                                End With
                                objDBError = oTagItemData.UpdateRecord(oTagItemEnt)
                            End If
                        End If

                        dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    End If

                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub



    Private Sub dtpFromdate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpFromdate.ValueChanged
        If dtpFromdate.Checked Then
            Call FilterGrid()
        End If
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpToDate.ValueChanged
        If dtpToDate.Checked Then
            Call FilterGrid()
        End If
    End Sub

End Class
