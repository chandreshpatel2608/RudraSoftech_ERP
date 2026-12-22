#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmSalesUtility

    Inherits frmParent
    Dim strSql As String
    Dim dtbCardSalesData As New DataTable
    Dim dtbExchangeSalesData As New DataTable
    Dim dtbExchangeSalesHeaderData As New DataTable

    Dim oSalesHeaderData As New Business.SalesHeader
    Dim oSalesDetailData As New Business.SalesDetail
    Dim oSalesHeaderEnt As New Entities.SalesHeader
    Dim oSalesDetailEnt As New Entities.SalesDetail

    Dim oGetRecordSet As New Business.GetRecordSet
    Dim myDataView As DataView

    Dim strConvertedSalesBillCode As New System.Text.StringBuilder


#Region " Constants For Grid "
    Const GRID_COLUMN_CODE As Byte = 0
    Const GRID_COLUMN_DETAILCODE As Byte = 1
    Const GRID_COLUMN_DOCUMENTDATE As Byte = 2
    Const GRID_COLUMN_DOCUMENTNO As Byte = 3
    Const GRID_COLUMN_TAGITEMCODE As Byte = 4
    Const GRID_COLUMN_BARCODE As Byte = 5
    Const GRID_COLUMN_ITEMNAME As Byte = 6
    Const GRID_COLUMN_QUANTITY As Byte = 7
    Const GRID_COLUMN_AMOUNT As Byte = 8

#End Region

#Region " Constants For Exchange Grid "
    Const GRID_COLUMN_EX_HEADERCODE As Byte = 0
    Const GRID_COLUMN_EX_DETAILCODE As Byte = 1
    Const GRID_COLUMN_EX_TAGITEMCODE As Byte = 2
    Const GRID_COLUMN_EX_ROW_UPDATED As Byte = 3
#End Region

#Region " Button Process Click "
    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        lblInstructions.Text = "Please Wait... Calculating Data...."
        grpMain.Enabled = False
        Me.Refresh()
        Call GetCardSalesData()
        Me.Refresh()
        grpMain.Enabled = True
        lblInstructions.Text = ""
    End Sub
#End Region

#Region " Get Card Sales Data"
    Private Sub GetCardSalesData()

        Dim intColCount As Integer

        Try

            strSql = "SELECT    A.HeaderCode, a.DetailCode, A.DocumentDate, A.DocumentNo, A.TagItemCode, A.Barcode, A.ItemName, A.Quantity, A.Amount FROM ( " & _
                     "SELECT    tranSalesHeader.Code As HeaderCode, " & _
                     "          tranSalesDetail.Code As DetailCode, " & _
                     "          tranSalesHeader.DocumentDate, " & _
                     "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.Documentno as DocumentNo, " & _
                     "          ISNULL(msttagitem.Code,0) As TagItemCode, " & _
                     "          ISNULL(msttagitem.BarCode,'') As Barcode, " & _
                     "          mstTagItem.Name As ItemName, " & _
                     "          tranSalesDetail.Quantity, " & _
                     "          tranSalesDetail.Amount  " & _
                     "FROM      tranSalesheader " & _
                     "          LEFt join tranSalesDetail on tranSalesHeader.code = tranSalesDetail.HeaderCode" & _
                     "          INNER JOIN mstTagItem On transalesdetail.tagitemcode = msttagitem.code " & _
                     "WHERE     tranSalesheader.ReceivedAmountCard <> 0 " & _
                     "          AND tranSalesDetail.SalesStockEntryType = " & CONST_ENTRYTYPE_ILLEGAL & " " & _
                     "          AND tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "UNION ALL " & _
                     "SELECT    tranSalesHeader.Code As HeaderCode, " & _
                     "          tranSalesDetail.Code As DetailCode, " & _
                     "          tranSalesHeader.DocumentDate, " & _
                     "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.Documentno as DocumentNo, " & _
                     "          0 As TagItemCode, " & _
                     "          '' As Barcode, " & _
                     "          ISNULL(mstItem.Name,'') As ItemName, " & _
                     "          tranSalesDetail.Quantity, " & _
                     "          tranSalesDetail.Amount  " & _
                     "FROM      tranSalesheader " & _
                     "          LEFt join tranSalesDetail on tranSalesHeader.code = tranSalesDetail.HeaderCode" & _
                     "          LEFt join mstItem on tranSalesDetail.Itemcode = mstItem.Code " & _
                     "WHERE  tranSalesHeader.CompanyCode=" & ObjInfoCtl.CompanyCode & " And   tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     ") As A Order By A.DocumentDate, A.DocumentNo"

            dtbCardSalesData = oGetRecordSet.OpenRecordSet(strSql)

            myDataView = New DataView(dtbCardSalesData)

            For Each column As DataColumn In dtbCardSalesData.Columns
                dgStockData.Columns(intColCount).DataPropertyName = dtbCardSalesData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgStockData.DataSource = myDataView

            If dtbCardSalesData.Rows.Count > 0 Then
                dgSummary.Columns(GRID_COLUMN_QUANTITY).HeaderText = Math.Round((From p As DataRow In dtbCardSalesData.Rows _
                                                                           Select CType(p("Quantity"), Double)).Sum(), 0)

                dgSummary.Columns(GRID_COLUMN_AMOUNT).HeaderText = Format(Math.Round((From p As DataRow In dtbCardSalesData.Rows _
                                                                           Select CType(p("Amount"), Double)).Sum(), 0), "#0,00,000.00")

                Call GetExchangeSalesData()

            End If




        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Get Exchange Sales Data "
    Private Sub GetExchangeSalesData()
        Try

            'strSql = "SELECT    TOP " & dtbCardSalesData.Rows.Count & " tranSalesHeader.Code As Code, " & _
            '         "          Count(tranSalesDetail.Code) - 1 As RecordCount " & _
            '         "FROM      tranSalesHeader " & _
            '         "          INNER JOIN transalesdetail on transalesheader.code = transalesdetail.headercode And tranSalesDetail.IsReturnItem = 0 " & _
            '        "WHERE     tranSalesHeader.OutStandingAmount = 0 And tranSalesHeader.ReceivedAmountCard = 0 " & _
            '         "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
            '         "GROUP BY  tranSalesHeader.Code " & _
            '         "HAVING    Count(tranSalesDetail.Code) > 1 " & _
            '         "ORDER BY  tranSalesHeader.Code"

            strSql = "SELECT    TOP " & dtbCardSalesData.Rows.Count & " tranSalesHeader.Code As Code, " & _
                     "          Count(tranSalesDetail.Code) - 1 As RecordCount " & _
                     "FROM      tranSalesHeader " & _
                     "          INNER JOIN transalesdetail on transalesheader.code = transalesdetail.headercode And tranSalesDetail.IsReturnItem = 0 " & _
                    "WHERE      tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "GROUP BY  tranSalesHeader.Code " & _
                     "HAVING    Count(tranSalesDetail.Code) > 1 " & _
                     "ORDER BY  tranSalesHeader.Code"
            dtbExchangeSalesHeaderData = oGetRecordSet.OpenRecordSet(strSql)
            Dim intRowCount As Integer
            Dim intRowPosition As Integer
            If dtbExchangeSalesHeaderData.Rows.Count > 0 Then
                For intLoop As Integer = 0 To dtbExchangeSalesHeaderData.Rows.Count - 1

                    intRowCount = dtbExchangeSalesHeaderData.Rows(intLoop)("RecordCount")

                    strSql = "SELECT TOP " & intRowCount & " tranSalesHeader.Code As HeaderCode, " & _
                             "       tranSalesDetail.Code As DetailCode, " & _
                             "       tranSalesDetail.TagItemCode As TagItemCode, " & _
                             "       0 As RowStatus, " & _
                             "       tranSalesHeader.DocumentDate As DocumentDate, " & _
                             "       tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo As DocumentNo " & _
                             "FROM   tranSalesHeader " & _
                             "       INNER JOIN tranSalesDetail on tranSalesHeader.code = tranSalesDetail.HeaderCode " & _
                             "WHERE  tranSalesHeader.Code = " & dtbExchangeSalesHeaderData.Rows(intLoop)("Code")

                    dtbExchangeSalesData = oGetRecordSet.OpenRecordSet(strSql)

                    For intInnerLoop As Integer = 0 To dtbExchangeSalesData.Rows.Count - 1
                        dgExchangeSales.Rows.Add(1)
                        intRowPosition = dgExchangeSales.Rows.Count - 1
                        dgExchangeSales.Item(GRID_COLUMN_EX_HEADERCODE, intRowPosition).Value = dtbExchangeSalesData.Rows(intInnerLoop)("HeaderCode")
                        dgExchangeSales.Item(GRID_COLUMN_EX_DETAILCODE, intRowPosition).Value = dtbExchangeSalesData.Rows(intInnerLoop)("DetailCode")
                        dgExchangeSales.Item(GRID_COLUMN_EX_TAGITEMCODE, intRowPosition).Value = dtbExchangeSalesData.Rows(intInnerLoop)("TagItemCode")
                        dgExchangeSales.Item(GRID_COLUMN_EX_ROW_UPDATED, intRowPosition).Value = dtbExchangeSalesData.Rows(intInnerLoop)("RowStatus")
                        dgExchangeSales.Item(4, intRowPosition).Value = dtbExchangeSalesData.Rows(intInnerLoop)("DocumentDate")
                        dgExchangeSales.Item(5, intRowPosition).Value = dtbExchangeSalesData.Rows(intInnerLoop)("DocumentNo")
                    Next

                Next

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub btnShowNormalData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowNormalData.Click
        pnlNormalSalesData.Visible = True
        pnlNormalSalesData.BringToFront()
    End Sub

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

    Private Sub btnToolDone_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolDone.Click
        If MsgBox("Are You Sure ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
            Call ConvertData()
        End If
    End Sub

#Region " Convert Data "
    Private Sub ConvertData()
        Dim oSalesDetailData As New Business.SalesDetail
        Dim intSalesDetailCode As Integer
        Dim intTagItemCode As Integer
        Dim objDBError As New Business.DBError


        Try

            For intX As Integer = 0 To dgStockData.Rows.Count - 1
                'Update Illegal TagItem Code to Exchange Data
                intTagItemCode = dgStockData.Item(GRID_COLUMN_TAGITEMCODE, intX).Value
                intSalesDetailCode = dgExchangeSales.Item(GRID_COLUMN_EX_DETAILCODE, intX).Value

                dgExchangeSales.Item(GRID_COLUMN_EX_ROW_UPDATED, intX).Value = 1

                objDBError = oSalesDetailData.UpdateTagItemCodeAndStatus(intSalesDetailCode, intTagItemCode, CONST_ENTRYTYPE_ILLEGAL)
                If objDBError.ReturnCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objDBError.ErrorDesc)
                    Exit Sub
                End If


                'Update Legal TagItem Code to Card Sales Data
                intTagItemCode = dgExchangeSales.Item(GRID_COLUMN_EX_TAGITEMCODE, intX).Value
                intSalesDetailCode = dgStockData.Item(GRID_COLUMN_DETAILCODE, intX).Value


                objDBError = oSalesDetailData.UpdateTagItemCodeAndStatus(intSalesDetailCode, intTagItemCode, CONST_ENTRYTYPE_LEGAL)
                If objDBError.ReturnCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objDBError.ErrorDesc)
                    Exit Sub
                End If


            Next

            For intX As Integer = 0 To dgExchangeSales.Rows.Count - 1
                If dgExchangeSales.Item(GRID_COLUMN_EX_ROW_UPDATED, intX).Value = 1 Then
                    strConvertedSalesBillCode.Append(", " & dgExchangeSales.Item(GRID_COLUMN_EX_HEADERCODE, intX).Value)
                End If
            Next

            If Len(strConvertedSalesBillCode.ToString) > 3 Then
                strConvertedSalesBillCode.Remove(0, 2)
            End If

            ConvertSalesBill()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region
#Region " Convert Sales Bill "
    Private Sub ConvertSalesBill()
        Dim dtbSalesBillData As New DataTable

        Dim dtbSalesDetailData As New DataTable

        Try
            strSql = "Select Code From tranSalesHeader Where Code In (" & strConvertedSalesBillCode.ToString & ")"
            dtbSalesBillData = oGetRecordSet.OpenRecordSet(strSql)

            For intX As Integer = 0 To dtbSalesBillData.Rows.Count - 1


                'Dim frm As New frmSales(dtbSalesBillData.Rows(intX)("Code"), CONST_ENTRYTYPE_ILLEGAL)
                'frm.Form_Load(Nothing, Nothing)
                'frm.btnEdit.PerformClick()
                'frm.btnSave.PerformClick()

            Next

            Call MsgBox("Records Processed Successfully...!", MsgBoxStyle.Information, Me.Text)

            Me.Close()
            Me.Dispose()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

  
    Private Sub frmSalesUtility_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dtpFromDate.Text = ObjInfoCtl.datYearStartDate
        dtpToDate.Text = ObjInfoCtl.datYearEndDate
    End Sub
End Class