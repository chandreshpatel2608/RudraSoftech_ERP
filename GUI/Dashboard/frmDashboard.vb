Public Class frmDashboard

    Dim dtbDBStockSearch As DataTable

    Private Sub frmDashboard_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Me.WindowState = FormWindowState.Maximized

        SetDashBoardData()

    End Sub

    Private Sub SetDashBoardData()

        Dim oUserData As New Business.User
        Dim oUserEnt As New Entities.User


        oUserEnt = oUserData.SelectSingleRecord(ObjInfoCtl.UserCode)

        If oUserEnt IsNot Nothing Then

            Select Case oUserEnt.TopLeftDashBoardCode

                Case DashBoard.AccountBalance
                    pnlDBAccountBalance.Visible = True
                    tbPanelMain.Controls.Add(pnlDBAccountBalance, 0, 0)

                Case DashBoard.DailySales
                    pnlDBDailySales.Visible = True
                    tbPanelMain.Controls.Add(pnlDBDailySales, 0, 0)

                Case DashBoard.TopSales
                    dtpTopSalesFrom.Value = Date.Today
                    dtpTopSalesTo.Value = Date.Today

                    pnlDBTopSales.Visible = True
                    tbPanelMain.Controls.Add(pnlDBTopSales, 0, 0)


                Case DashBoard.TopPurchase
                    pnlDBTopPurchase.Visible = True
                    tbPanelMain.Controls.Add(pnlDBTopPurchase, 0, 0)

                Case DashBoard.StockSearch
                    pnlDBStockSearch.Visible = True
                    tbPanelMain.Controls.Add(pnlDBStockSearch, 0, 0)

            End Select


            Select Case oUserEnt.TopRightDashBoardCode

                Case DashBoard.AccountBalance
                    pnlDBAccountBalance.Visible = True
                    tbPanelMain.Controls.Add(pnlDBAccountBalance, 0, 1)

                Case DashBoard.DailySales
                    pnlDBDailySales.Visible = True
                    tbPanelMain.Controls.Add(pnlDBDailySales, 0, 1)

                Case DashBoard.TopSales
                    dtpTopSalesFrom.Value = Date.Today
                    dtpTopSalesTo.Value = Date.Today
                    pnlDBTopSales.Visible = True
                    tbPanelMain.Controls.Add(pnlDBTopSales, 0, 1)


                Case DashBoard.TopPurchase
                    pnlDBTopPurchase.Visible = True
                    tbPanelMain.Controls.Add(pnlDBTopPurchase, 0, 1)

                Case DashBoard.StockSearch
                    pnlDBStockSearch.Visible = True
                    tbPanelMain.Controls.Add(pnlDBStockSearch, 0, 1)

            End Select

            Select Case oUserEnt.BottomLeftDashBoardCode
                Case DashBoard.AccountBalance
                    pnlDBAccountBalance.Visible = True
                    tbPanelMain.Controls.Add(pnlDBAccountBalance, 1, 0)
                Case DashBoard.DailySales
                    pnlDBDailySales.Visible = True
                    tbPanelMain.Controls.Add(pnlDBDailySales, 1, 0)
                Case DashBoard.TopSales
                    dtpTopSalesFrom.Value = Date.Today
                    dtpTopSalesTo.Value = Date.Today
                    pnlDBTopSales.Visible = True
                    tbPanelMain.Controls.Add(pnlDBTopSales, 1, 0)
                Case DashBoard.TopPurchase
                    pnlDBTopPurchase.Visible = True
                    tbPanelMain.Controls.Add(pnlDBTopPurchase, 1, 0)

                Case DashBoard.StockSearch
                    pnlDBStockSearch.Visible = True
                    tbPanelMain.Controls.Add(pnlDBStockSearch, 1, 0)

            End Select

            Select Case oUserEnt.BottomRightDashBoardCode
                Case DashBoard.AccountBalance
                    pnlDBAccountBalance.Visible = True
                    tbPanelMain.Controls.Add(pnlDBAccountBalance, 1, 1)
                Case DashBoard.DailySales
                    pnlDBDailySales.Visible = True
                    tbPanelMain.Controls.Add(pnlDBDailySales, 1, 1)
                Case DashBoard.TopSales
                    dtpTopSalesFrom.Value = Date.Today
                    dtpTopSalesTo.Value = Date.Today
                    pnlDBTopSales.Visible = True
                    tbPanelMain.Controls.Add(pnlDBTopSales, 1, 1)
                Case DashBoard.TopPurchase
                    pnlDBTopPurchase.Visible = True
                    tbPanelMain.Controls.Add(pnlDBTopPurchase, 1, 1)

                Case DashBoard.StockSearch
                    pnlDBStockSearch.Visible = True
                    tbPanelMain.Controls.Add(pnlDBStockSearch, 1, 1)

            End Select

            If pnlDBAccountBalance.Visible Then
                Call FillPartyBalanceDashBoard()
            End If

            If pnlDBDailySales.Visible Then
                dtpBillDate.Value = Date.Today
                Call FillDailySalesDashBoard()
            End If

            If pnlDBDailySales.Visible Then
                Call FillTopSalesDashBoard()
            End If

            If pnlDBTopPurchase.Visible Then
                FillTopPurchaseDashBoard()
            End If

            If pnlDBStockSearch.Visible Then
                FillStockSearchDashBoard()
            End If
        End If

    End Sub


#Region "FILL DashBoard"

#Region "FillDailySalesDashBoard"

    Private Sub FillDailySalesDashBoard()

        Dim strSQL As String
        Dim intColCount As Integer
        Dim dtbData As DataTable
        Dim OGetData As New Business.GetRecordSet

        strSQL = " SELECT tranSalesHeader.DocumentDate," & _
                 "       tranSalesHeader.DocumentNoPrefix + tranSalesHeader.DocumentNo + tranSalesHeader.DocumentNoSufix As DocumentNo , " & _
                 "	     tranSalesHeader.CustomerName As CustomerName, " & _
                 "	     ISNULL(mstSalesman.Name,'') As SalesManName, " & _
                 "	     tranSalesHeader.NetAmount As NetAmount " & _
                 " FROM tranSalesHeader " & _
                 "      LEFT JOIN mstSalesMan On tranSalesHeader.SalesManCode = mstSalesMan.Code " & _
                 " WHERE tranSalesHeader.DocumentDate = '" & CDate(dtpBillDate.Value).ToString("yyyy-MM-dd") & "'" & _
                 "  AND tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & _
                 " ORDER BY tranSalesHeader.DocumentNo "

        dtbData = OGetData.OpenRecordSet(strSQL)

        For Each column As DataColumn In dtbData.Columns
            dgDailySales.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
            intColCount += 1
        Next

        dgDailySales.DataSource = dtbData.DefaultView
        If dgDailySales.Rows.Count > 0 Then
            dgDailySales.Rows(0).Selected = False
        End If

        If dtbData.Rows.Count > 0 Then
            lblDailySalesTotal.Text = Format((From p As DataRow In dtbData.Rows _
                                            Select CType(p("NetAmount"), Double)).Sum(), "#0.00")
        Else
            lblDailySalesTotal.Text = Format(0, "#0.00")
        End If

    End Sub

    Private Sub btnDailySalesRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDailySalesRefresh.Click
        FillDailySalesDashBoard()
    End Sub

#End Region

#Region "FillTopSalesDashBoard"

    Private Sub FillTopSalesDashBoard()

        Dim strSQL As String
        Dim intColCount As Integer
        Dim dtbData As DataTable
        Dim OGetData As New Business.GetRecordSet

        strSQL = " SELECT mstTagItem.Name As TagItemName, " & _
                 "	      SUM((CASE WHEN tranSalesDetail.ISReturnItem = 0 " & _
                 "                  THEN tranSalesDetail.Quantity " & _
                 "				    ELSE tranSalesDetail.Quantity* -1 " & _
                 "		  END))As Quantity, " & _
                 "	      SUM((CASE WHEN tranSalesDetail.ISReturnItem = 0 " & _
                 "		            THEN tranSalesDetail.Amount " & _
                 "		            ELSE tranSalesDetail.Amount* -1 " & _
                 "		  END))As Amount " & _
                 " FROM tranSalesDetail " & _
                 "      JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                 "	    JOIN tranSalesHeader On tranSalesDetail.HeaderCode = transalesheader.Code " & _
                 " WHERE tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & _
                 "       AND tranSalesHeader.DocumentDate Between '" & Format(dtpTopSalesFrom.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpTopSalesTo.Value, "yyyy-MM-dd") & "' " & _
                 "  AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & _
                 " GROUP BY mstTagItem.Name " & _
                 " Having SUM((CASE WHEN tranSalesDetail.ISReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount* -1 END))<> 0 " & _
                 " ORDER BY SUM((CASE WHEN tranSalesDetail.ISReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount* -1 END)) Desc"

        dtbData = OGetData.OpenRecordSet(strSQL)

        For Each column As DataColumn In dtbData.Columns
            dgTopSales.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
            intColCount += 1
        Next

        dgTopSales.DataSource = dtbData.DefaultView
        If dgTopSales.Rows.Count > 0 Then
            dgTopSales.Rows(0).Selected = False
        End If


    End Sub

    Private Sub btnTopSalesRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTopSalesRefresh.Click
        Call FillTopSalesDashBoard()
    End Sub

#End Region

#Region " Fill Stock Search "
    Private Sub FillStockSearchDashBoard()

        Dim strSQL As String
        Dim intColCount As Integer

        Dim OGetData As New Business.GetRecordSet

        strSQL = " SELECT	mstTagItem.PurchaseDate, " & _
                 "          mstTagItem.BarCode, " & _
                 "          mstTagitem.Name, " & _
                 "          ISNULL(mstSupplier.Name,'') As Supplier, " & _
                 "          ISNULL(mstSize.Name,'') As SizeName, " & _
                 "          ISNULL(mstColor.Name,'') As ColorName, " & _
                 "          Convert(Decimal(10,2), mstTagitem.CurrentStock) As Quantity, " & _
                 "          Convert(Decimal(10, 2), mstTagItem.TagPrice) As MRP " & _
                 "FROM      mstTagitem " & _
                 "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                 "          LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                 "          LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code " & _
                 "WHERE     mstTagitem.CurrentStock > 0 " & _
                 "          And mstTagItem.IsDeleted = " & CONST_NO & " " & _
                 "ORDER BY  mstTagItem.Name"


        dtbDBStockSearch = OGetData.OpenRecordSet(strSQL)

        For Each column As DataColumn In dtbDBStockSearch.Columns
            dgStockSearch.Columns(intColCount).DataPropertyName = dtbDBStockSearch.Columns(intColCount).ToString
            intColCount += 1
        Next

        dgStockSearch.DataSource = dtbDBStockSearch.DefaultView
        If dgStockSearch.Rows.Count > 0 Then
            dgStockSearch.Rows(0).Selected = False
        End If

        txtSearchDate.Text = ""
        txtSearchColor.Text = ""
        txtSearchItemName.Text = ""
        txtSearchSupplier.Text = ""
        txtSearchMRP.Text = ""
        txtSearchQuantity.Text = ""
        txtSearchSize.Text = ""
    End Sub

    Private Sub FilterStockSearchGrid()
        Dim strFilter As String = String.Empty

        If txtSearchDate.Text <> "" Then
            strFilter = strFilter & " AND PurchaseDate = '" & txtSearchDate.Text & "'"
        End If

        If txtSearchBarCode.Text <> "" Then
            strFilter = strFilter & " AND BarCode Like '%" & txtSearchBarCode.Text & "%'"
        End If

        If txtSearchColor.Text <> "" Then
            strFilter = strFilter & " AND ColorName Like '%" & txtSearchColor.Text & "%'"
        End If
        If txtSearchItemName.Text <> "" Then
            strFilter = strFilter & " AND Name Like '%" & txtSearchItemName.Text & "%'"
        End If

        If txtSearchSize.Text <> "" Then
            strFilter = strFilter & " AND SizeName Like '%" & txtSearchSize.Text & "%'"
        End If

        If txtSearchSupplier.Text <> "" Then
            strFilter = strFilter & " AND SupplierName Like '%" & txtSearchSupplier.Text & "%'"
        End If



        If strFilter.Length > 5 Then
            strFilter = strFilter.Remove(0, 4)
        End If

        dtbDBStockSearch.DefaultView.RowFilter = strFilter
        dgStockSearch.DataSource = dtbDBStockSearch.DefaultView

    End Sub

    Private Sub txtSearchDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDate.Validated
        Call FilterStockSearchGrid()
    End Sub

    Private Sub txtSearchBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBarCode.TextChanged
        Call FilterStockSearchGrid()
    End Sub

    Private Sub txtSearchColor_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchColor.TextChanged
        Call FilterStockSearchGrid()
    End Sub

    Private Sub txtSearchItemName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchItemName.TextChanged
        Call FilterStockSearchGrid()
    End Sub

    Private Sub txtSearchSize_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchSize.TextChanged
        Call FilterStockSearchGrid()
    End Sub

    Private Sub txtSearchQuantity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchQuantity.TextChanged
        Try
            dtbDBStockSearch.DefaultView.RowFilter = "Quantity = " & txtSearchQuantity.Text & ""
            dgStockSearch.DataSource = dtbDBStockSearch.DefaultView
        Catch ex As Exception

        End Try
      
    End Sub

    Private Sub txtSearchMRP_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchMRP.TextChanged
        dtbDBStockSearch.DefaultView.RowFilter = "MRP = " & txtSearchMRP.Text & ""
        dgStockSearch.DataSource = dtbDBStockSearch.DefaultView
    End Sub


    Private Sub btnStockSearchRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStockSearchRefresh.Click
        Call FillStockSearchDashBoard()
    End Sub


#End Region

#Region "FillTopPurchaseDashBoard"

    Private Sub FillTopPurchaseDashBoard()

        Dim strSQL As String
        Dim intColCount As Integer
        Dim dtbData As DataTable
        Dim OGetData As New Business.GetRecordSet

        strSQL = " SELECT mstItem.Name As ItemName, " & _
                 "	      SUM(tranPurchaseDetail.Quantity )As Quantity, " & _
                 "	      SUM(tranPurchaseDetail.TotalAmount)As Amount " & _
                 " FROM tranPurchaseDetail " & _
                 "      JOIN mstItem ON tranPurchaseDetail.ItemCode = mstItem.Code " & _
                 "	    JOIN tranPurchaseHeader On tranPurchaseDetail.HeaderCode = tranPurchaseheader.Code " & _
                 " WHERE tranPurchaseHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & _
                 "  AND tranPurchaseHeader.YearCode = " & ObjInfoCtl.YearCode & _
                 " GROUP BY mstItem.Name " & _
                 " Having SUM(tranPurchaseDetail.TotalAmount)<> 0 " & _
                 " ORDER BY SUM(tranPurchaseDetail.TotalAmount) Desc"

        dtbData = OGetData.OpenRecordSet(strSQL)

        For Each column As DataColumn In dtbData.Columns
            dgTopPurchase.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
            intColCount += 1
        Next

        dgTopPurchase.DataSource = dtbData.DefaultView
        If dgTopPurchase.Rows.Count > 0 Then
            dgTopPurchase.Rows(0).Selected = False
        End If


    End Sub

    Private Sub btnTopPurchaseRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTopPurchaseRefresh.Click
        Call FillTopPurchaseDashBoard()
    End Sub


#End Region

#Region "FillPartyBalanceDashBoard"

    Private Sub FillPartyBalanceDashBoard()

        Dim strSQL As String
        Dim intColCount As Integer
        Dim dtbData As DataTable
        Dim OGetData As New Business.GetRecordSet

        strSQL = " SELECT mstAccount.Name, " & _
                 "        Case WHEN mstAccount.MasterTypeCode = 1 THEN mstCustomer.PhoneNo ELSE mstSupplier.PhoneNo END As PhoneNo, " & _
                 "	      Case WHEN mstAccount.MasterTypeCode = 1 THEN mstCustomer.MobileNo ELSE mstSupplier.MobileNo END As MobileNo, " & _
                 "   	  SUM((CASE WHEN stmLedger.NTTYpe = 0 THEN Amount ELSE Amount *-1 END)) As Amount " & _
                 " FROM stmLedger " & _
                 "	    JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                 "			    And mstAccount.MasterTypeCode IN (1,2) " & _
                 "	    LEFT JOIN mstCustomer ON mstCustomer.Code = mstAccount.Code " & _
                 "	    LEFT JOIN mstSupplier On mstSupplier.Code = mstAccount.Code " & _
                 " WHERE stmLedger.CompanyCode = " & ObjInfoCtl.CompanyCode & _
                 "  AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & _
                 " GROUP BY mstAccount.Name, " & _
                 "		Case WHEN mstAccount.MasterTypeCode = 1 THEN mstCustomer.PhoneNo ELSE mstSupplier.PhoneNo END, " & _
                 "		Case WHEN mstAccount.MasterTypeCode = 1 THEN mstCustomer.MobileNo ELSE mstSupplier.MobileNo END " & _
                 " Having SUM((CASE WHEN stmLedger.NTTYpe = 0 THEN Amount ELSE Amount *-1 END)) <> 0 " & _
                 " ORDER BY SUM((CASE WHEN stmLedger.NTTYpe = 0 THEN Amount ELSE Amount *-1 END)) Desc "

        dtbData = OGetData.OpenRecordSet(strSQL)

        For Each column As DataColumn In dtbData.Columns
            dgPartyBalance.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
            intColCount += 1
        Next

        dgPartyBalance.DataSource = dtbData.DefaultView
        If dgPartyBalance.Rows.Count > 0 Then
            dgPartyBalance.Rows(0).Selected = False
        End If

    End Sub

    Private Sub btnPartyBalRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPartyBalRefresh.Click
        Call FillPartyBalanceDashBoard()
    End Sub

#End Region

#End Region


   
End Class