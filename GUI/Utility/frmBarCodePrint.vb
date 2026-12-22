#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmBarcodePrint

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oData As New Business.TagItem
    Dim oEnt As New Entities.TagItem

    Dim oPrintBarCodeData As New Business.PrintBarCode
    Dim oPrintBarCodeEnt As New Entities.PrintBarCode

    ''
    Dim strCompanyName1 As String = String.Empty
    Dim strBarCode1 As String = String.Empty
    Dim strDepartment1 As String = String.Empty
    Dim strItemCategory1 As String = String.Empty
    Dim strItemShortName1 As String = String.Empty
    Dim strItemName1 As String = String.Empty
    Dim strBrand1 As String = String.Empty
    Dim strStyle1 As String = String.Empty
    Dim strPattern1 As String = String.Empty
    Dim strColor1 As String = String.Empty
    Dim strSize1 As String = String.Empty

    Dim dblMRP1 As Double
    Dim strSecreateCode1 As String = String.Empty
    Dim dblQuantity1 As Double
    Dim datPurchaseDate1 As DateTime
    Dim strReferenceNo1 As String = String.Empty
    Dim strSupplierCode1 As String = String.Empty
    Dim dblCostPrice1 As Double
    Dim dblSellRate1 As Double

    Dim strCompanyName2 As String = String.Empty
    Dim strBarCode2 As String = String.Empty
    Dim strDepartment2 As String = String.Empty
    Dim strItemCategory2 As String = String.Empty
    Dim strItemShortName2 As String = String.Empty
    Dim strItemName2 As String = String.Empty
    Dim strBrand2 As String = String.Empty
    Dim strStyle2 As String = String.Empty
    Dim strPattern2 As String = String.Empty
    Dim strColor2 As String = String.Empty
    Dim strSize2 As String = String.Empty


    Dim dblMRP2 As Double
    Dim strSecreateCode2 As String = String.Empty
    Dim dblQuantity2 As Double
    Dim datPurchaseDate2 As DateTime
    Dim strReferenceNo2 As String = String.Empty
    Dim strSupplierCode2 As String = String.Empty
    Dim dblCostPrice2 As Double
    Dim dblSellRate2 As Double

    Dim strCompanyName3 As String = String.Empty
    Dim strBarCode3 As String = String.Empty
    Dim strDepartment3 As String = String.Empty
    Dim strItemCategory3 As String = String.Empty
    Dim strItemShortName3 As String = String.Empty
    Dim strItemName3 As String = String.Empty
    Dim strBrand3 As String = String.Empty
    Dim strStyle3 As String = String.Empty
    Dim strPattern3 As String = String.Empty
    Dim strColor3 As String = String.Empty
    Dim strSize3 As String = String.Empty

    Dim dblMRP3 As Double
    Dim strSecreateCode3 As String = String.Empty
    Dim dblQuantity3 As Double
    Dim datPurchaseDate3 As DateTime
    Dim strReferenceNo3 As String = String.Empty
    Dim strSupplierCode3 As String = String.Empty
    Dim dblCostPrice3 As Double
    Dim dblSellRate3 As Double

    Dim strCompanyName4 As String = String.Empty
    Dim strBarCode4 As String = String.Empty
    Dim strDepartment4 As String = String.Empty
    Dim strItemCategory4 As String = String.Empty
    Dim strItemShortName4 As String = String.Empty
    Dim strItemName4 As String = String.Empty
    Dim strBrand4 As String = String.Empty
    Dim strStyle4 As String = String.Empty
    Dim strPattern4 As String = String.Empty
    Dim strColor4 As String = String.Empty
    Dim strSize4 As String = String.Empty

    Dim dblMRP4 As Double
    Dim strSecreateCode4 As String = String.Empty
    Dim dblQuantity4 As Double
    Dim datPurchaseDate4 As DateTime
    Dim strReferenceNo4 As String = String.Empty
    Dim strSupplierCode4 As String = String.Empty
    Dim dblCostPrice4 As Double
    Dim dblSellRate4 As Double

    Dim strCompanyName5 As String = String.Empty
    Dim strBarCode5 As String = String.Empty
    Dim strDepartment5 As String = String.Empty
    Dim strItemCategory5 As String = String.Empty
    Dim strItemShortName5 As String = String.Empty
    Dim strItemName5 As String = String.Empty
    Dim strBrand5 As String = String.Empty
    Dim strStyle5 As String = String.Empty
    Dim strPattern5 As String = String.Empty
    Dim strColor5 As String = String.Empty
    Dim strSize5 As String = String.Empty

    Dim dblMRP5 As Double
    Dim strSecreateCode5 As String = String.Empty
    Dim dblQuantity5 As Double
    Dim datPurchaseDate5 As DateTime
    Dim strReferenceNo5 As String = String.Empty
    Dim strSupplierCode5 As String = String.Empty
    Dim dblCostPrice5 As Double
    Dim dblSellRate5 As Double

    Dim intTotalPrintCode As Integer

    Dim dtbSupplier As New DataTable
    Dim dtbItem As New DataTable

    Dim OSupplierData As New Business.Supplier
    Dim OItemData As New Business.TagItem

    Dim bolSupplierHelp As Boolean = False
    Dim bolItemHelp As Boolean = False

    Dim strSearch As String = String.Empty
    Dim myDataView As DataView


    Dim LG As LabelGalleryPlus3WR.LGApp
    Dim LabelIntf As LabelGalleryPlus3WR.LGLabel

    Dim LabelFileName As String
    Dim PreviewFileName As String
    Dim Result As Boolean

    Const csFormCaption As String = "LabelBrowser"
    Const csConnected As String = "Connected"
    Const csNotConnected As String = "Not connected"
    Const vtPrompt As Integer = 1
    Private Var As LabelGalleryPlus3WR.WRVar


#End Region

#Region " Constants "

    Const GRID_COLUMN_TAGITEM_CODE As Byte = 0
    Const GRID_COLUMN_TAGITEM_PURCHASEDATE As Byte = 1
    Const GRID_COLUMN_TAGITEM_SUPPLIER As Byte = 2
    Const GRID_COLUMN_TAGITEM_SUPPLIERCODE As Byte = 3
    Const GRID_COLUMN_TAGITEM_BARCODE As Byte = 4
    Const GRID_COLUMN_TAGITEM_ITEMCATEGORY As Byte = 5
    Const GRID_COLUMN_TAGITEM_DEPARTMENT As Byte = 6
    Const GRID_COLUMN_TAGITEM_BRAND As Byte = 7
    Const GRID_COLUMN_TAGITEM_STYLE As Byte = 8
    Const GRID_COLUMN_TAGITEM_PATTERN As Byte = 9
    Const GRID_COLUMN_TAGITEM_SHORTNAME As Byte = 10
    Const GRID_COLUMN_TAGITEM_NAME As Byte = 11
    Const GRID_COLUMN_TAGITEM_COLOR As Byte = 12
    Const GRID_COLUMN_TAGITEM_SIZE As Byte = 13
    Const GRID_COLUMN_TAGITEM_MRP As Byte = 14
    Const GRID_COLUMN_TAGITEM_REFERENCENO As Byte = 15
    Const GRID_COLUMN_TAGITEM_QUANTITY As Byte = 16
    Const GRID_COLUMN_TAGITEM_SECREATECODE As Byte = 17
    Const GRID_COLUMN_TAGITEM_PRINT_QUANTITY As Byte = 18
    Const GRID_COLUMN_TAGITEM_PRINT As Byte = 19
    Const GRID_COLUMN_TAGITEM_COSTPRICE As Byte = 20
    Const GRID_COLUMN_TAGITEM_SELLRATE As Byte = 21


#End Region

#Region " Form_Load "

    Private Sub GetTagItemData()
        Dim strSql As String
        Dim oRecordSet As New Business.GetRecordSet()

        Try
            strSql = "SELECT    mstTagItem.Code As TagItemCode, " & _
                     "          mstTagItem.Name AS [Item Name],  " & _
                     "          mstTagItem.ShortName AS [Short Name],  " & _
                     "          mstTagItem.BarCode As BarCode,  " & _
                     "          Convert(varchar(10), mstTagItem.PurchaseDate,105) As Date,  " & _
                     "          mstTagItem.SellRate As Rate,  " & _
                     "          mstTagItem.ReferenceNo,  " & _
                     "          ISNULL(mstSupplier.Name,'') As Supplier " & _
                     "FROM      mstTagItem  " & _
                     "          LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code  " & _
                     "WHERE     mstTagItem.CurrentStock > 0  " & _
                     "ORDER BY  mstTagItem.Name"

            dtbItem = oRecordSet.OpenRecordSet(strSql)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbSupplier = OSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call GetTagItemData()
            Call ResetControl()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F7 Then
            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolItemHelp Then


                frmMaster = New frmStock
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    Call GetTagItemData()

                    SearchControl1.dtTable = dtbItem
                    SearchControl1.HelpField = "[Item Name]"
                    SearchControl1.LoadDataTableData = True
                    SearchControl1.SearchGridNew.Columns(0).Visible = False

                    bolSupplierHelp = False
                    bolItemHelp = True

                End If
            End If
        End If
    End Sub

    Private Sub ResetControl()
        With Me
            .dtpFromDate.Value = Date.Today
            .dtpToDate.Value = Date.Today
            .rdoAllStock.Checked = True
            .txtSupplierName.Tag = 0
            .txtSupplierName.Text = ""
            .chkCheckAll.Checked = False
            .txtItem.Tag = 0
            .txtItem.Text = ""

            Select Case ObjInfoCtl.DefaultBarCodeSize
                Case BarCodeSize.Stickers8
                    rdo8StickerNova.Checked = True
                Case BarCodeSize.Stickers12
                    rdo12StickerNova.Checked = True
                Case BarCodeSize.Stickers16
                    rdo16StickerNova.Checked = True
                Case BarCodeSize.Stickers24
                    rdo24StikerNova.Checked = True
                Case BarCodeSize.Stickers30
                    rdo30StikersNova.Checked = True
                Case BarCodeSize.Stickers40
                    rdo40Stickers.Checked = True
                Case BarCodeSize.Stickers48
                    rdo48Stikers.Checked = True
                Case BarCodeSize.Stickers65
                    rdo65Stikers.Checked = True
                Case BarCodeSize.Stickers84
                    rdo84Stikers.Checked = True

                Case BarCodeSize.Stickers1
                    rdo1StickerNova.Checked = True

                Case BarCodeSize.Stickers2
                    rdo2StickerNova.Checked = True

            End Select


        End With
    End Sub

#End Region

#Region " Button Process Click "

    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        Dim strSql As String
        Dim dtb As New DataTable
        Dim OGetRecordSet As New Business.GetRecordSet

        Try

            If rdoPurchaseStock.Checked Or rdoOpeningStock.Checked Or rdoAllStock.Checked Then

                strSql = "SELECT    mstTagItem.Code As Code, " & _
                     "          mstTagItem.PurchaseDate As PurchaseDate, " & _
                     "          ISNULL(mstSupplier.Name, '') As SupplierName, " & _
                     "          ISNULL(mstSupplier.SupplierCode, '') As SupplierCode, " & _
                     "          mstTagItem.BarCode As BarCode, " & _
                     "          ISNULL(mstItemCategory.Name, '') As ItemCategoryName, " & _
                     "          ISNULL(mstDepartment.Name, '') As DepartmentName, " & _
                     "          ISNULL(mstBrand.Name, '') As BrandName, " & _
                     "          ISNULL(mstStyle.Name, '') As StyleName, " & _
                     "          ISNULL(mstPattern.Name, '') As PatternName, " & _
                     "          ISNULL(mstLotNo.Name,mstItem.ShortName) AS ShortItemName, " & _
                     "          mstTagItem.Name AS ItemName, " & _
                     "          ISNULL(mstColor.Name, '') As ColorName, " & _
                     "          ISNULL(mstSize.Name, '') As SizeName, " & _
                     "          mstTagItem.TagPrice As TagPrice, " & _
                     "          ISNULL(mstDesignNo.Name,ISNULL(tranPurchaseHeader.ChallanNo,''))  AS ReferenceNo, " & _
                     "          mstTagItem.CurrentStock As Quantity, " & _
                     "          mstTagItem.SecreatCode AS SecreatCode, " & _
                     "          mstTagItem.CurrentStock As PrintQuantity, " & _
                     "          0 As BarCodePrinted, " & _
                     "          mstTagItem.CostPrice As CostPrice, " & _
                     "          mstTagItem.SellRate As SellRate " & _
                     "FROM      mstTagItem " & _
                     "          LEFT JOIN tranPurchaseHeader On mstTagItem.PurchaseCode = tranPurchaseHeader.Code " & _
                     "          LEFT JOIN mstColor On mstTagItem.ColorCode = mstColor.Code " & _
                     "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                     "          LEFT JOIN mstSupplier On mstTagItem.SupplierCode = mstSupplier.Code " & _
                     "          LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
                     "          LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code " & _
                     "          LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                     "          LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
                     "          LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
                     "          LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                     "          LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
                     "          LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code " & _
                     "WHERE     mstTagItem.IsDeleted = 0 and mstTagItem.BarCode <> '0'  " & _
                     "          AND mstTagItem.PurchaseDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' "

                If chkOnlyNew.Checked Then
                    strSql = strSql & " and mstTagItem.BarcodePrinted = 0 "
                End If

                If rdoPurchaseStock.Checked Then
                    strSql = strSql & " AND mstTagItem.PurchaseCode <> 0 "
                ElseIf rdoOpeningStock.Checked Then
                    strSql = strSql & " AND mstTagItem.PurchaseCode = 0 "
                End If

                If txtSupplierName.Tag <> 0 Then
                    strSql = strSql & " And mstTagItem.SupplierCode = " & txtSupplierName.Tag
                End If

                If txtItem.Tag <> 0 Then
                    strSql = strSql & " And mstTagItem.Code = " & txtItem.Tag
                End If

                strSql = strSql & " ORDER By mstTagItem.PurchaseDate"

            Else

                strSql = "Select    tranSalesDetail.TagItemCode AS Code, " & _
                         "          tranSalesHeader.DocumentDate As PurchaseDate, " & _
                         "          ISNULL(mstSupplier.Name, '') As SupplierName, " & _
                         "          ISNULL(mstSupplier.SupplierCode, '') As SupplierCode, " & _
                         "          mstTagItem.BarCode As BarCode, " & _
                         "          ISNULL(mstItemCategory.Name, '') As ItemCategoryName, " & _
                         "          ISNULL(mstDepartment.Name, '') As DepartmentName, " & _
                         "          ISNULL(mstBrand.Name, '') As BrandName, " & _
                         "          ISNULL(mstStyle.Name, '') As StyleName, " & _
                         "          ISNULL(mstPattern.Name, '') As PatternName, " & _
                         "          mstTagItem.ShortName AS ShortItemName, " & _
                         "          mstTagItem.Name AS ItemName, " & _
                         "          ISNULL(mstColor.Name, '') As ColorName, " & _
                         "          ISNULL(mstSize.Name, '') As SizeName, " & _
                         "          mstTagItem.TagPrice As TagPrice, " & _
                         "          ISNULL(mstDesignNo.Name,'')  AS ReferenceNo, " & _
                         "          tranSalesDetail.Quantity As Quantity, " & _
                         "          mstTagItem.SecreatCode AS SecreatCode, " & _
                         "          tranSalesDetail.Quantity As PrintQuantity, " & _
                         "          0 As BarCodePrinted, " & _
                         "          mstTagItem.CostPrice As CostPrice, " & _
                         "          mstTagItem.SellRate As SellRate " & _
                         "From      tranSalesDetail " & _
                         "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                         "          LEFT JOIN mstTagItem On tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                         "          LEFT JOIN mstColor On mstTagItem.ColorCode = mstColor.Code " & _
                         "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code  " & _
                         "          LEFT JOIN mstSupplier On mstTagItem.SupplierCode = mstSupplier.Code  " & _
                         "          LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code  " & _
                         "          LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code  " & _
                         "          LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                         "          LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code  " & _
                         "          LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code  " & _
                         "          LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                         "          LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code  " & _
                         "WHERE     tranSalesDetail.IsReturnItem = 1 AND tranSalesHeader.DocumentDate BETWEEN '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' " & _
                         "UNION ALL " & _
                         "Select    tranSalesDetailI.TagItemCode AS Code, " & _
                         "          tranSalesHeaderI.DocumentDate As PurchaseDate,  " & _
                         "          ISNULL(mstSupplier.Name, '') As SupplierName,  " & _
                         "          ISNULL(mstSupplier.SupplierCode, '') As SupplierCode,  " & _
                         "          mstTagItem.BarCode As BarCode,  " & _
                         "          ISNULL(mstItemCategory.Name, '') As ItemCategoryName,  " & _
                         "          ISNULL(mstDepartment.Name, '') As DepartmentName,  " & _
                         "          ISNULL(mstBrand.Name, '') As BrandName,  " & _
                         "          ISNULL(mstStyle.Name, '') As StyleName,  " & _
                         "          ISNULL(mstPattern.Name, '') As PatternName,  " & _
                         "          mstTagItem.ShortName AS ShortItemName,  " & _
                         "          mstTagItem.Name AS ItemName,  " & _
                         "          ISNULL(mstColor.Name, '') As ColorName,  " & _
                         "          ISNULL(mstSize.Name, '') As SizeName,  " & _
                         "          mstTagItem.SellRate As TagPrice,  " & _
                         "          ISNULL(mstDesignNo.Name,'')  AS ReferenceNo, " & _
                         "          tranSalesDetailI.Quantity As Quantity,  " & _
                         "          mstTagItem.SecreatCode AS SecreatCode,  " & _
                         "          tranSalesDetailI.Quantity As PrintQuantity,  " & _
                         "          0 As BarCodePrinted,   " & _
                         "          mstTagItem.CostPrice As CostPrice, " & _
                         "          mstTagItem.SellRate As SellRate " & _
                         "From      tranSalesDetailI " & _
                         "          LEFT JOIN tranSalesHeaderI On tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code " & _
                         "          LEFT JOIN mstTagItem On tranSalesDetailI.TagItemCode = mstTagItem.Code " & _
                         "          LEFT JOIN mstColor On mstTagItem.ColorCode = mstColor.Code  " & _
                         "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code  " & _
                         "          LEFT JOIN mstSupplier On mstTagItem.SupplierCode = mstSupplier.Code  " & _
                         "          LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code  " & _
                         "          LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code  " & _
                         "          LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                         "          LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code  " & _
                         "          LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code  " & _
                         "          LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                         "          LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code  " & _
                         "WHERE     tranSalesDetailI.IsReturnItem = 1 AND tranSalesHeaderI.DocumentDate BETWEEN '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' "

            End If


            dtb = OGetRecordSet.OpenRecordSet(strSql)

            myDataView = New DataView(dtb)

            'If dtb.Rows.Count > 0 Then

            dgTagItem.Columns(GRID_COLUMN_TAGITEM_CODE).DataPropertyName = dtb.Columns("Code").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_PURCHASEDATE).DataPropertyName = dtb.Columns("PurchaseDate").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_SUPPLIER).DataPropertyName = dtb.Columns("SupplierName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_SUPPLIERCODE).DataPropertyName = dtb.Columns("SupplierCode").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_BARCODE).DataPropertyName = dtb.Columns("BarCode").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_ITEMCATEGORY).DataPropertyName = dtb.Columns("ItemCategoryName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_DEPARTMENT).DataPropertyName = dtb.Columns("DepartmentName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_BRAND).DataPropertyName = dtb.Columns("BrandName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_STYLE).DataPropertyName = dtb.Columns("StyleName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_PATTERN).DataPropertyName = dtb.Columns("PatternName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_SHORTNAME).DataPropertyName = dtb.Columns("ShortItemName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_NAME).DataPropertyName = dtb.Columns("ItemName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_COLOR).DataPropertyName = dtb.Columns("ColorName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_SIZE).DataPropertyName = dtb.Columns("SizeName").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_MRP).DataPropertyName = dtb.Columns("TagPrice").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_QUANTITY).DataPropertyName = dtb.Columns("Quantity").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_SECREATECODE).DataPropertyName = dtb.Columns("SecreatCode").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_REFERENCENO).DataPropertyName = dtb.Columns("ReferenceNo").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_PRINT_QUANTITY).DataPropertyName = dtb.Columns("PrintQuantity").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_PRINT).DataPropertyName = dtb.Columns("BarCodePrinted").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_COSTPRICE).DataPropertyName = dtb.Columns("CostPrice").ToString
            dgTagItem.Columns(GRID_COLUMN_TAGITEM_SELLRATE).DataPropertyName = dtb.Columns("SellRate").ToString

            dgTagItem.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try


    End Sub
#End Region

#Region " Button Cancle Click "
    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Button Print Click "

    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim dtb As New DataTable


        Try

            oData.TruncateTable("mstPrintTag")

            Call InsertRecordInPrintTable()

            dtb = oPrintBarCodeData.SelectAllRecord()

            If dtb.Rows.Count > 0 Then

                Dim ShowViewer As New frmReportViewer

                If rdo1StickerNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode1StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode1StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode1StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode1StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If rdo2StickerNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode2StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode2StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode2StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode2StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If rdo8StickerNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode8StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode8StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode8StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode8StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If rdo12StickerNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode12StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode12StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode12StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode12StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If rdoBarcodePrinter.Checked Then



                    For intBarcodeLoop As Integer = 0 To dtb.Rows.Count - 1
                        Dim strOutPut As New System.Text.StringBuilder

                        strOutPut.Append("<xpml><page quantity='0' pitch='25.4 mm'></xpml>SIZE 81.3 mm, 25.4 mm " & vbCrLf & _
                                         "DIRECTION 0,0 " & vbCrLf & _
                                         "REFERENCE 0,0 " & vbCrLf & _
                                         "OFFSET 0 mm " & vbCrLf & _
                                         "SET PEEL OFF " & vbCrLf & _
                                         "SET CUTTER OFF  " & vbCrLf & _
                                         "<xpml></page></xpml><xpml><page quantity='1' pitch='25.4 mm'></xpml>SET TEAR ON  " & vbCrLf & _
                                         "CLS " & vbCrLf & _
                                         "BARCODE 605,74,""128M"",31,0,180,3,6, ""!105" & dtb.Rows(intBarcodeLoop)("Barcode1") & " "" " & vbCrLf & _
                                         "CODEPAGE 1252  " & vbCrLf & _
                                         "TEXT 535,39,""0"",180,9,9, """ & dtb.Rows(intBarcodeLoop)("Barcode1") & """  " & vbCrLf & _
                                         "TEXT 569,193,""0"",180,9,9, """ & dtb.Rows(intBarcodeLoop)("CompanyName1") & """  " & vbCrLf & _
                                         "TEXT 532,164,""0"",180,7,7, """ & dtb.Rows(intBarcodeLoop)("ItemName1") & """  " & vbCrLf & _
                                         "TEXT 532,139,""0"",180,7,7, """ & dtb.Rows(intBarcodeLoop)("Size1") & """ " & vbCrLf & _
                                         "TEXT 545,107,""0"",180,9,9, """ & dtb.Rows(intBarcodeLoop)("MRP1") & """  " & vbCrLf & _
                                         "BARCODE 280,74,""128M"",31,0,180,3,6,""!105" & dtb.Rows(intBarcodeLoop)("BarCode2") & """  " & vbCrLf & _
                                         "TEXT 210,39,""0"",180,9,9, """ & dtb.Rows(intBarcodeLoop)("BarCode2") & """  " & vbCrLf & _
                                         "TEXT 244,193,""0"",180,9,9, """ & dtb.Rows(intBarcodeLoop)("CompanyName2") & """ " & vbCrLf & _
                                         "TEXT 207,164,""0"",180,7,7, """ & dtb.Rows(intBarcodeLoop)("ItemName2") & """ " & vbCrLf & _
                                         "TEXT 207,139,""0"",180,7,7, """ & dtb.Rows(intBarcodeLoop)("Size2") & """  " & vbCrLf & _
                                         "TEXT 220,107,""0"",180,9,9, """ & dtb.Rows(intBarcodeLoop)("MRP2") & """  " & vbCrLf & _
                                         "PRINT 1,1 " & vbCrLf & _
                                         "<xpml></page></xpml><xpml><end/></xpml>")

                        Dim strDFName As String = String.Empty
                        strDFName = "D:\" + "BARCODE.Prn"
                        Dim objWriter As New System.IO.StreamWriter(strDFName)
                        objWriter.Write(strOutPut.ToString)
                        objWriter.Close()
                        Shell("cmd.exe /c" & "type " & strDFName & "> PRN")

                    Next
                End If

                If rdo16StickerNova.Checked Then

                    For intBarcodeLoop As Integer = 0 To dtb.Rows.Count - 1

                        CloseLabel()
                        LabelFileName = Application.StartupPath & "\jinee.lbl"
                        Connect()
                        OpenLabel(LabelFileName)

                        For i As Integer = 1 To LabelIntf.Variables.Count

                            If LabelIntf.Variables.Item(i).VarType = vtPrompt Then
                                Select Case UCase(Trim(LabelIntf.Variables.Item(i).Name))

                                    Case "BAR CODE1"
                                        Var = LabelIntf.Variables.FindByName(i)
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("BarCode1"))
                                    Case "TEXT1"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("SecreatCode1"))
                                    Case "TEXT3"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("SupplierCode1"))
                                    Case "TEXT4"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("Size1"))
                                    Case "TEXT5"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("MRP1") & "/-")
                                    Case "TEXT6"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("BarCode1"))
                                    Case "TEXT7"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("ItemShortName1"))


                                    Case "BAR CODE2"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("Barcode2"))
                                    Case "TEXT8"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("SecreatCode2"))
                                    Case "TEXT14"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("MRP2") & "/-")
                                    Case "TEXT10"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("SupplierCode2"))
                                    Case "TEXT11"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("Size2"))
                                    Case "TEXT12"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("Barcode2"))
                                    Case "TEXT13"
                                        LabelIntf.Variables.Item(i).SetValue(dtb.Rows(intBarcodeLoop)("ItemShortName2"))
                                End Select
                            End If

                        Next

                        Result = LabelIntf.Print("1")
                        CloseLabel()

                    Next

                End If



                If rdo24StikerNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode24StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode24StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode24StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode24StickerNova.rdlc"
                    End If
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If


                If rdo30StikersNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode30StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode30StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode30StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode30StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If


                If rdo48Stikers.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode48StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode48StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode48StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode48StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If rdo40Stickers.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode40StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode40StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode40StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode40StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If rdo65Stikers.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode65StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode65StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode65StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode65StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If rdo84Stikers.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode84StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintBarCode84StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintBarCode84StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintBarCode84StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_MSTPRINTTAG_ALL", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Insert Record In Print Table "

#Region " Insert 12 Stickers "

    Private Sub Insert12StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""


                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1


                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strCompanyName2 = ""
                    strBarCode2 = ""
                    strReferenceNo2 = ""
                    datPurchaseDate2 = Date.Today
                    dblQuantity2 = 0
                    dblMRP2 = 0
                    dblCostPrice2 = 0
                    dblSellRate2 = 0
                    strSecreateCode2 = ""

                    strItemCategory2 = ""
                    strItemShortName2 = ""
                    strItemName2 = ""
                    strBrand2 = ""
                    strStyle2 = ""
                    strPattern2 = ""
                    strColor2 = ""
                    strSize2 = ""
                    strSupplierCode2 = ""

                    With oPrintBarCodeEnt
                        .BarCode2 = strBarCode2
                        .Brand2 = strBrand2
                        .Color2 = strColor2
                        .CompanyName2 = strCompanyName2
                        .Department2 = strDepartment2
                        .ItemCategory2 = strItemCategory2
                        .ItemShortName2 = strItemShortName2
                        .ItemName2 = strItemName2
                        .MRP2 = dblMRP2
                        .CostPrice2 = dblCostPrice2
                        .SellRate2 = dblSellRate2
                        .Pattern2 = strPattern2
                        .PurchaseDate2 = datPurchaseDate2
                        .Quantity2 = dblQuantity2
                        .ReferenceNo2 = strReferenceNo2
                        .SecreateCode2 = strSecreateCode2
                        .Size2 = strSize2
                        .Style2 = strStyle2
                        .SupplierCode2 = strSupplierCode2

                        SetEntityForOtherRecord(2)
                    End With

            End Select

            If intCount = 2 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)

                ClearEntity(1)
                ClearEntity(2)


                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If

        Next

        For intI = 0 To dgTagItem.RowCount - 1

            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then


                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then

                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    'objDBError = oData
                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value

                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value


                            Case 2
                                strCompanyName2 = ObjInfoCtl.strCompanyName
                                strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value


                        End Select

                        If intCount = 2 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1
                                    SetEntityForOtherRecord(1)
                                End If

                                If intCount >= 2 Then
                                    .BarCode2 = strBarCode2
                                    .Brand2 = strBrand2
                                    .Color2 = strColor2
                                    .CompanyName2 = strCompanyName2
                                    .Department2 = strDepartment2
                                    .ItemCategory2 = strItemCategory2
                                    .ItemShortName2 = strItemShortName2
                                    .ItemName2 = strItemName2
                                    .MRP2 = dblMRP2
                                    .CostPrice2 = dblCostPrice2
                                    .SellRate2 = dblSellRate2
                                    .Pattern2 = strPattern2
                                    .PurchaseDate2 = datPurchaseDate2
                                    .Quantity2 = dblQuantity2
                                    .ReferenceNo2 = strReferenceNo2
                                    .SecreateCode2 = strSecreateCode2
                                    .Size2 = strSize2
                                    .Style2 = strStyle2
                                    .SupplierCode2 = strSupplierCode2

                                    SetEntityForOtherRecord(2)
                                End If

                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            If intCount = 2 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                SetOtherRecordNull(2)

                                ClearEntity(1)
                                ClearEntity(2)

                            End If
                        End If

                    Next
                End If
            End If
        Next
    End Sub

#End Region

#Region " Insert 1 Stickers "
    Private Sub Insert1StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""

                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1
                        SetEntityForOtherRecord(1)
                    End With

                    'Case 2
                    '    strCompanyName2 = ""
                    '    strBarCode2 = ""
                    '    strReferenceNo2 = ""
                    '    datPurchaseDate2 = Date.Today
                    '    dblQuantity2 = 0
                    '    dblMRP2 = 0
                    '    dblCostPrice2 = 0
                    '    strSecreateCode2 = ""

                    '    strItemCategory2 = ""
                    '    strItemShortName2 = ""
                    '    strItemName2 = ""
                    '    strBrand2 = ""
                    '    strStyle2 = ""
                    '    strPattern2 = ""
                    '    strColor2 = ""
                    '    strSize2 = ""
                    '    strSupplierCode2 = ""

                    '    With oPrintBarCodeEnt
                    '        .BarCode2 = strBarCode2
                    '        .Brand2 = strBrand2
                    '        .Color2 = strColor2
                    '        .CompanyName2 = strCompanyName2
                    '        .Department2 = strDepartment2
                    '        .ItemCategory2 = strItemCategory2
                    '        .ItemShortName2 = strItemShortName2
                    '        .ItemName2 = strItemName2
                    '        .MRP2 = dblMRP2
                    '        .CostPrice2 = dblCostPrice2
                    '        .Pattern2 = strPattern2
                    '        .PurchaseDate2 = datPurchaseDate2
                    '        .Quantity2 = dblQuantity2
                    '        .ReferenceNo2 = strReferenceNo2
                    '        .SecreateCode2 = strSecreateCode2
                    '        .Size2 = strSize2
                    '        .Style2 = strStyle2
                    '        .SupplierCode2 = strSupplierCode2

                    '        SetEntityForOtherRecord(2)
                    '    End With

                    'Case 3
                    '    strCompanyName3 = ""
                    '    strBarCode3 = ""
                    '    strReferenceNo3 = ""
                    '    datPurchaseDate3 = Date.Today
                    '    dblQuantity3 = 0
                    '    dblMRP3 = 0
                    '    dblCostPrice3 = 0
                    '    strSecreateCode3 = ""

                    '    strItemCategory3 = ""
                    '    strItemShortName3 = ""
                    '    strItemName3 = ""
                    '    strBrand3 = ""
                    '    strStyle3 = ""
                    '    strPattern3 = ""
                    '    strColor3 = ""
                    '    strSize3 = ""
                    '    strSupplierCode3 = ""

                    '    With oPrintBarCodeEnt
                    '        .BarCode3 = strBarCode3
                    '        .Brand3 = strBrand3
                    '        .Color3 = strColor3
                    '        .CompanyName3 = strCompanyName3
                    '        .Department3 = strDepartment3
                    '        .ItemCategory3 = strItemCategory3
                    '        .ItemShortName3 = strItemShortName3
                    '        .ItemName3 = strItemName3
                    '        .MRP3 = dblMRP3
                    '        .CostPrice3 = dblCostPrice3
                    '        .Pattern3 = strPattern3
                    '        .PurchaseDate3 = datPurchaseDate3
                    '        .Quantity3 = dblQuantity3
                    '        .ReferenceNo3 = strReferenceNo3
                    '        .SecreateCode3 = strSecreateCode3
                    '        .Size3 = strSize3
                    '        .Style3 = strStyle3
                    '        .SupplierCode3 = strSupplierCode3

                    '        SetEntityForOtherRecord(3)
                    '    End With
            End Select



            If intCount = 1 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                'SetOtherRecordNull(2)
                'SetOtherRecordNull(3)
                ClearEntity(1)
                'ClearEntity(2)
                'ClearEntity(3)

                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If
        Next

        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then

                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then


                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value


                                'Case 2
                                '    strCompanyName2 = ObjInfoCtl.strCompanyName
                                '    strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                '    strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                '    datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                '    dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                '    dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                '    dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                '    strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                '    strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                '    strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                '    strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                '    strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                '    strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                '    strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                '    strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                '    strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                '    strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                                'Case 3
                                '    strCompanyName3 = ObjInfoCtl.strCompanyName
                                '    strBarCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                '    strReferenceNo3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                '    datPurchaseDate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                '    dblQuantity3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                '    dblMRP3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                '    dblCostPrice3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                '    strSecreateCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                '    strItemCategory3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                '    strItemShortName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                '    strItemName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                '    strBrand3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                '    strStyle3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                '    strPattern3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                '    strColor3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                '    strSize3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                '    strSupplierCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                        End Select

                        If intCount = 1 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1
                                    SetEntityForOtherRecord(1)
                                End If

                                'If intCount >= 2 Then
                                '    .BarCode2 = strBarCode2
                                '    .Brand2 = strBrand2
                                '    .Color2 = strColor2
                                '    .CompanyName2 = strCompanyName2
                                '    .Department2 = strDepartment2
                                '    .ItemCategory2 = strItemCategory2
                                '    .ItemShortName2 = strItemShortName2
                                '    .ItemName2 = strItemName2
                                '    .MRP2 = dblMRP2
                                '    .CostPrice2 = dblCostPrice2
                                '    .Pattern2 = strPattern2
                                '    .PurchaseDate2 = datPurchaseDate2
                                '    .Quantity2 = dblQuantity2
                                '    .ReferenceNo2 = strReferenceNo2
                                '    .SecreateCode2 = strSecreateCode2
                                '    .Size2 = strSize2
                                '    .Style2 = strStyle2
                                '    .SupplierCode2 = strSupplierCode2

                                '    SetEntityForOtherRecord(2)
                                'End If
                                'If intCount >= 3 Then
                                '    .BarCode3 = strBarCode3
                                '    .Brand3 = strBrand3
                                '    .Color3 = strColor3
                                '    .CompanyName3 = strCompanyName3
                                '    .Department3 = strDepartment3
                                '    .ItemCategory3 = strItemCategory3
                                '    .ItemShortName3 = strItemShortName3
                                '    .ItemName3 = strItemName3
                                '    .MRP3 = dblMRP3
                                '    .CostPrice3 = dblCostPrice3

                                '    .Pattern3 = strPattern3
                                '    .PurchaseDate3 = datPurchaseDate3
                                '    .Quantity3 = dblQuantity3
                                '    .ReferenceNo3 = strReferenceNo3
                                '    .SecreateCode3 = strSecreateCode3
                                '    .Size3 = strSize3
                                '    .Style3 = strStyle3
                                '    .SupplierCode3 = strSupplierCode3

                                '    SetEntityForOtherRecord(3)
                                'End If

                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If

                            If intCount = 1 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                'SetOtherRecordNull(2)
                                'SetOtherRecordNull(3)
                                ClearEntity(1)
                                'ClearEntity(2)
                                'ClearEntity(3)
                            End If
                        End If

                    Next
                End If

            End If
        Next
    End Sub

#End Region

#Region " Insert 2 Stickers "
    Private Sub Insert2StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""

                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1
                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strCompanyName2 = ""
                    strBarCode2 = ""
                    strReferenceNo2 = ""
                    datPurchaseDate2 = Date.Today
                    dblQuantity2 = 0
                    dblMRP2 = 0
                    dblCostPrice2 = 0
                    dblSellRate2 = 0
                    strSecreateCode2 = ""

                    strItemCategory2 = ""
                    strItemShortName2 = ""
                    strItemName2 = ""
                    strBrand2 = ""
                    strStyle2 = ""
                    strPattern2 = ""
                    strColor2 = ""
                    strSize2 = ""
                    strSupplierCode2 = ""

                    With oPrintBarCodeEnt
                        .BarCode2 = strBarCode2
                        .Brand2 = strBrand2
                        .Color2 = strColor2
                        .CompanyName2 = strCompanyName2
                        .Department2 = strDepartment2
                        .ItemCategory2 = strItemCategory2
                        .ItemShortName2 = strItemShortName2
                        .ItemName2 = strItemName2
                        .MRP2 = dblMRP2
                        .CostPrice2 = dblCostPrice2
                        .SellRate2 = dblSellRate2
                        .Pattern2 = strPattern2
                        .PurchaseDate2 = datPurchaseDate2
                        .Quantity2 = dblQuantity2
                        .ReferenceNo2 = strReferenceNo2
                        .SecreateCode2 = strSecreateCode2
                        .Size2 = strSize2
                        .Style2 = strStyle2
                        .SupplierCode2 = strSupplierCode2

                        SetEntityForOtherRecord(2)
                    End With

                
            End Select



            If intCount = 2 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)
                'SetOtherRecordNull(3)
                ClearEntity(1)
                ClearEntity(2)
                'ClearEntity(3)

                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If
        Next

        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then

                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then


                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value


                            Case 2
                                strCompanyName2 = ObjInfoCtl.strCompanyName
                                strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                                'Case 3
                                '    strCompanyName3 = ObjInfoCtl.strCompanyName
                                '    strBarCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                '    strReferenceNo3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                '    datPurchaseDate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                '    dblQuantity3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                '    dblMRP3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                '    dblCostPrice3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                '    strSecreateCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                '    strItemCategory3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                '    strItemShortName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                '    strItemName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                '    strBrand3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                '    strStyle3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                '    strPattern3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                '    strColor3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                '    strSize3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                '    strSupplierCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                        End Select

                        If intCount = 2 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1
                                    SetEntityForOtherRecord(1)
                                End If

                                If intCount >= 2 Then
                                    .BarCode2 = strBarCode2
                                    .Brand2 = strBrand2
                                    .Color2 = strColor2
                                    .CompanyName2 = strCompanyName2
                                    .Department2 = strDepartment2
                                    .ItemCategory2 = strItemCategory2
                                    .ItemShortName2 = strItemShortName2
                                    .ItemName2 = strItemName2
                                    .MRP2 = dblMRP2
                                    .CostPrice2 = dblCostPrice2
                                    .SellRate2 = dblSellRate2
                                    .Pattern2 = strPattern2
                                    .PurchaseDate2 = datPurchaseDate2
                                    .Quantity2 = dblQuantity2
                                    .ReferenceNo2 = strReferenceNo2
                                    .SecreateCode2 = strSecreateCode2
                                    .Size2 = strSize2
                                    .Style2 = strStyle2
                                    .SupplierCode2 = strSupplierCode2

                                    SetEntityForOtherRecord(2)
                                End If
                                'If intCount >= 3 Then
                                '    .BarCode3 = strBarCode3
                                '    .Brand3 = strBrand3
                                '    .Color3 = strColor3
                                '    .CompanyName3 = strCompanyName3
                                '    .Department3 = strDepartment3
                                '    .ItemCategory3 = strItemCategory3
                                '    .ItemShortName3 = strItemShortName3
                                '    .ItemName3 = strItemName3
                                '    .MRP3 = dblMRP3
                                '    .CostPrice3 = dblCostPrice3

                                '    .Pattern3 = strPattern3
                                '    .PurchaseDate3 = datPurchaseDate3
                                '    .Quantity3 = dblQuantity3
                                '    .ReferenceNo3 = strReferenceNo3
                                '    .SecreateCode3 = strSecreateCode3
                                '    .Size3 = strSize3
                                '    .Style3 = strStyle3
                                '    .SupplierCode3 = strSupplierCode3

                                '    SetEntityForOtherRecord(3)
                                'End If

                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If

                            If intCount = 2 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                SetOtherRecordNull(2)
                                'SetOtherRecordNull(3)
                                ClearEntity(1)
                                ClearEntity(2)
                                'ClearEntity(3)
                            End If
                        End If

                    Next
                End If

            End If
        Next
    End Sub

#End Region

#Region " Insert 24 Stickers "

    Private Sub Insert24StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""

                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1
                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strCompanyName2 = ""
                    strBarCode2 = ""
                    strReferenceNo2 = ""
                    datPurchaseDate2 = Date.Today
                    dblQuantity2 = 0
                    dblMRP2 = 0
                    dblCostPrice2 = 0
                    dblSellRate2 = 0
                    strSecreateCode2 = ""

                    strItemCategory2 = ""
                    strItemShortName2 = ""
                    strItemName2 = ""
                    strBrand2 = ""
                    strStyle2 = ""
                    strPattern2 = ""
                    strColor2 = ""
                    strSize2 = ""
                    strSupplierCode2 = ""

                    With oPrintBarCodeEnt
                        .BarCode2 = strBarCode2
                        .Brand2 = strBrand2
                        .Color2 = strColor2
                        .CompanyName2 = strCompanyName2
                        .Department2 = strDepartment2
                        .ItemCategory2 = strItemCategory2
                        .ItemShortName2 = strItemShortName2
                        .ItemName2 = strItemName2
                        .MRP2 = dblMRP2
                        .CostPrice2 = dblCostPrice2
                        .SellRate2 = dblSellRate2
                        .Pattern2 = strPattern2
                        .PurchaseDate2 = datPurchaseDate2
                        .Quantity2 = dblQuantity2
                        .ReferenceNo2 = strReferenceNo2
                        .SecreateCode2 = strSecreateCode2
                        .Size2 = strSize2
                        .Style2 = strStyle2
                        .SupplierCode2 = strSupplierCode2

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strCompanyName3 = ""
                    strBarCode3 = ""
                    strReferenceNo3 = ""
                    datPurchaseDate3 = Date.Today
                    dblQuantity3 = 0
                    dblMRP3 = 0
                    dblCostPrice3 = 0
                    dblSellRate3 = 0
                    strSecreateCode3 = ""

                    strItemCategory3 = ""
                    strItemShortName3 = ""
                    strItemName3 = ""
                    strBrand3 = ""
                    strStyle3 = ""
                    strPattern3 = ""
                    strColor3 = ""
                    strSize3 = ""
                    strSupplierCode3 = ""

                    With oPrintBarCodeEnt
                        .BarCode3 = strBarCode3
                        .Brand3 = strBrand3
                        .Color3 = strColor3
                        .CompanyName3 = strCompanyName3
                        .Department3 = strDepartment3
                        .ItemCategory3 = strItemCategory3
                        .ItemShortName3 = strItemShortName3
                        .ItemName3 = strItemName3
                        .MRP3 = dblMRP3
                        .CostPrice3 = dblCostPrice3
                        .SellRate3 = dblSellRate3
                        .Pattern3 = strPattern3
                        .PurchaseDate3 = datPurchaseDate3
                        .Quantity3 = dblQuantity3
                        .ReferenceNo3 = strReferenceNo3
                        .SecreateCode3 = strSecreateCode3
                        .Size3 = strSize3
                        .Style3 = strStyle3
                        .SupplierCode3 = strSupplierCode3

                        SetEntityForOtherRecord(3)
                    End With
            End Select



            If intCount = 3 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)
                SetOtherRecordNull(3)
                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)

                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If
        Next

        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then

                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then


                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value


                            Case 2
                                strCompanyName2 = ObjInfoCtl.strCompanyName
                                strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 3
                                strCompanyName3 = ObjInfoCtl.strCompanyName
                                strBarCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                        End Select

                        If intCount = 3 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1
                                    SetEntityForOtherRecord(1)
                                End If

                                If intCount >= 2 Then
                                    .BarCode2 = strBarCode2
                                    .Brand2 = strBrand2
                                    .Color2 = strColor2
                                    .CompanyName2 = strCompanyName2
                                    .Department2 = strDepartment2
                                    .ItemCategory2 = strItemCategory2
                                    .ItemShortName2 = strItemShortName2
                                    .ItemName2 = strItemName2
                                    .MRP2 = dblMRP2
                                    .CostPrice2 = dblCostPrice2
                                    .SellRate2 = dblSellRate2
                                    .Pattern2 = strPattern2
                                    .PurchaseDate2 = datPurchaseDate2
                                    .Quantity2 = dblQuantity2
                                    .ReferenceNo2 = strReferenceNo2
                                    .SecreateCode2 = strSecreateCode2
                                    .Size2 = strSize2
                                    .Style2 = strStyle2
                                    .SupplierCode2 = strSupplierCode2

                                    SetEntityForOtherRecord(2)
                                End If
                                If intCount >= 3 Then
                                    .BarCode3 = strBarCode3
                                    .Brand3 = strBrand3
                                    .Color3 = strColor3
                                    .CompanyName3 = strCompanyName3
                                    .Department3 = strDepartment3
                                    .ItemCategory3 = strItemCategory3
                                    .ItemShortName3 = strItemShortName3
                                    .ItemName3 = strItemName3
                                    .MRP3 = dblMRP3
                                    .CostPrice3 = dblCostPrice3
                                    .SellRate3 = dblSellRate3

                                    .Pattern3 = strPattern3
                                    .PurchaseDate3 = datPurchaseDate3
                                    .Quantity3 = dblQuantity3
                                    .ReferenceNo3 = strReferenceNo3
                                    .SecreateCode3 = strSecreateCode3
                                    .Size3 = strSize3
                                    .Style3 = strStyle3
                                    .SupplierCode3 = strSupplierCode3

                                    SetEntityForOtherRecord(3)
                                End If

                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            If intCount = 3 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                SetOtherRecordNull(2)
                                SetOtherRecordNull(3)
                                ClearEntity(1)
                                ClearEntity(2)
                                ClearEntity(3)
                            End If
                        End If

                    Next
                End If

            End If
        Next
    End Sub

#End Region

#Region " Insert 48 Stickers "

    Private Sub Insert48StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""

                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strCompanyName2 = ""
                    strBarCode2 = ""
                    strReferenceNo2 = ""
                    datPurchaseDate2 = Date.Today
                    dblQuantity2 = 0
                    dblMRP2 = 0
                    dblCostPrice2 = 0
                    dblSellRate2 = 0
                    strSecreateCode2 = ""

                    strItemCategory2 = ""
                    strItemShortName2 = ""
                    strItemName2 = ""
                    strBrand2 = ""
                    strStyle2 = ""
                    strPattern2 = ""
                    strColor2 = ""
                    strSize2 = ""
                    strSupplierCode2 = ""

                    With oPrintBarCodeEnt
                        .BarCode2 = strBarCode2
                        .Brand2 = strBrand2
                        .Color2 = strColor2
                        .CompanyName2 = strCompanyName2
                        .Department2 = strDepartment2
                        .ItemCategory2 = strItemCategory2
                        .ItemShortName2 = strItemShortName2
                        .ItemName2 = strItemName2
                        .MRP2 = dblMRP2
                        .CostPrice2 = dblCostPrice2
                        .SellRate2 = dblSellRate2
                        .Pattern2 = strPattern2
                        .PurchaseDate2 = datPurchaseDate2
                        .Quantity2 = dblQuantity2
                        .ReferenceNo2 = strReferenceNo2
                        .SecreateCode2 = strSecreateCode2
                        .Size2 = strSize2
                        .Style2 = strStyle2
                        .SupplierCode2 = strSupplierCode2

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strCompanyName3 = ""
                    strBarCode3 = ""
                    strReferenceNo3 = ""
                    datPurchaseDate3 = Date.Today
                    dblQuantity3 = 0
                    dblMRP3 = 0
                    dblCostPrice3 = 0
                    dblSellRate3 = 0
                    strSecreateCode3 = ""

                    strItemCategory3 = ""
                    strItemShortName3 = ""
                    strItemName3 = ""
                    strBrand3 = ""
                    strStyle3 = ""
                    strPattern3 = ""
                    strColor3 = ""
                    strSize3 = ""
                    strSupplierCode3 = ""

                    With oPrintBarCodeEnt
                        .BarCode3 = strBarCode3
                        .Brand3 = strBrand3
                        .Color3 = strColor3
                        .CompanyName3 = strCompanyName3
                        .Department3 = strDepartment3
                        .ItemCategory3 = strItemCategory3
                        .ItemShortName3 = strItemShortName3
                        .ItemName3 = strItemName3
                        .MRP3 = dblMRP3
                        .CostPrice3 = dblCostPrice3
                        .SellRate3 = dblSellRate3
                        .Pattern3 = strPattern3
                        .PurchaseDate3 = datPurchaseDate3
                        .Quantity3 = dblQuantity3
                        .ReferenceNo3 = strReferenceNo3
                        .SecreateCode3 = strSecreateCode3
                        .Size3 = strSize3
                        .Style3 = strStyle3
                        .SupplierCode3 = strSupplierCode3

                        SetEntityForOtherRecord(3)
                    End With

                Case 4
                    strCompanyName4 = ""
                    strBarCode4 = ""
                    strReferenceNo4 = ""
                    datPurchaseDate4 = Date.Today
                    dblQuantity4 = 0
                    dblMRP4 = 0
                    dblCostPrice4 = 0
                    dblSellRate4 = 0
                    strSecreateCode4 = ""

                    strItemCategory4 = ""
                    strItemShortName4 = ""
                    strItemName4 = ""
                    strBrand4 = ""
                    strStyle4 = ""
                    strPattern4 = ""
                    strColor4 = ""
                    strSize4 = ""
                    strSupplierCode4 = ""

                    With oPrintBarCodeEnt
                        .BarCode4 = strBarCode4
                        .Brand4 = strBrand4
                        .Color4 = strColor4
                        .CompanyName4 = strCompanyName4
                        .Department4 = strDepartment4
                        .ItemCategory4 = strItemCategory4
                        .ItemShortName4 = strItemShortName4
                        .ItemName4 = strItemName4
                        .MRP4 = dblMRP4
                        .CostPrice4 = dblCostPrice4
                        .SellRate4 = dblSellRate4
                        .Pattern4 = strPattern4
                        .PurchaseDate4 = datPurchaseDate4
                        .Quantity4 = dblQuantity4
                        .ReferenceNo4 = strReferenceNo4
                        .SecreateCode4 = strSecreateCode4
                        .Size4 = strSize4
                        .Style4 = strStyle4
                        .SupplierCode4 = strSupplierCode4

                        SetEntityForOtherRecord(4)
                    End With

            End Select



            If intCount = 4 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)
                SetOtherRecordNull(3)
                SetOtherRecordNull(4)

                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)


                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE


        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If

        Next


        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then


                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then


                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 2
                                strCompanyName2 = ObjInfoCtl.strCompanyName
                                strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 3
                                strCompanyName3 = ObjInfoCtl.strCompanyName
                                strBarCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 4
                                strCompanyName4 = ObjInfoCtl.strCompanyName
                                strBarCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                        End Select

                        If intCount = 4 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1

                                    SetEntityForOtherRecord(1)
                                End If

                                If intCount >= 2 Then
                                    .BarCode2 = strBarCode2
                                    .Brand2 = strBrand2
                                    .Color2 = strColor2
                                    .CompanyName2 = strCompanyName2
                                    .Department2 = strDepartment2
                                    .ItemCategory2 = strItemCategory2
                                    .ItemShortName2 = strItemShortName2
                                    .ItemName2 = strItemName2
                                    .MRP2 = dblMRP2
                                    .CostPrice2 = dblCostPrice2
                                    .SellRate2 = dblSellRate2
                                    .Pattern2 = strPattern2
                                    .PurchaseDate2 = datPurchaseDate2
                                    .Quantity2 = dblQuantity2
                                    .ReferenceNo2 = strReferenceNo2
                                    .SecreateCode2 = strSecreateCode2
                                    .Size2 = strSize2
                                    .Style2 = strStyle2
                                    .SupplierCode2 = strSupplierCode2

                                    SetEntityForOtherRecord(2)
                                End If
                                If intCount >= 3 Then
                                    .BarCode3 = strBarCode3
                                    .Brand3 = strBrand3
                                    .Color3 = strColor3
                                    .CompanyName3 = strCompanyName3
                                    .Department3 = strDepartment3
                                    .ItemCategory3 = strItemCategory3
                                    .ItemShortName3 = strItemShortName3
                                    .ItemName3 = strItemName3
                                    .MRP3 = dblMRP3
                                    .CostPrice3 = dblCostPrice3
                                    .SellRate3 = dblSellRate3
                                    .Pattern3 = strPattern3
                                    .PurchaseDate3 = datPurchaseDate3
                                    .Quantity3 = dblQuantity3
                                    .ReferenceNo3 = strReferenceNo3
                                    .SecreateCode3 = strSecreateCode3
                                    .Size3 = strSize3
                                    .Style3 = strStyle3
                                    .SupplierCode3 = strSupplierCode3

                                    SetEntityForOtherRecord(3)
                                End If

                                If intCount >= 4 Then
                                    .BarCode4 = strBarCode4
                                    .Brand4 = strBrand4
                                    .Color4 = strColor4
                                    .CompanyName4 = strCompanyName4
                                    .Department4 = strDepartment4
                                    .ItemCategory4 = strItemCategory4
                                    .ItemShortName4 = strItemShortName4
                                    .ItemName4 = strItemName4
                                    .MRP4 = dblMRP4
                                    .CostPrice4 = dblCostPrice4
                                    .SellRate4 = dblSellRate4
                                    .Pattern4 = strPattern4
                                    .PurchaseDate4 = datPurchaseDate4
                                    .Quantity4 = dblQuantity4
                                    .ReferenceNo4 = strReferenceNo4
                                    .SecreateCode4 = strSecreateCode4
                                    .Size4 = strSize4
                                    .Style4 = strStyle4
                                    .SupplierCode4 = strSupplierCode4

                                    SetEntityForOtherRecord(4)
                                End If

                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            If intCount = 4 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                SetOtherRecordNull(2)
                                SetOtherRecordNull(3)
                                SetOtherRecordNull(4)

                                ClearEntity(1)
                                ClearEntity(2)
                                ClearEntity(3)
                                ClearEntity(4)

                            End If
                        End If
                    Next
                End If
            End If
        Next
    End Sub

#End Region

#Region " Insert 40 Stickers "

    Private Sub Insert40StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""


                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strCompanyName2 = ""
                    strBarCode2 = ""
                    strReferenceNo2 = ""
                    datPurchaseDate2 = Date.Today
                    dblQuantity2 = 0
                    dblMRP2 = 0
                    dblCostPrice2 = 0
                    dblSellRate2 = 0
                    strSecreateCode2 = ""

                    strItemCategory2 = ""
                    strItemShortName2 = ""
                    strItemName2 = ""
                    strBrand2 = ""
                    strStyle2 = ""
                    strPattern2 = ""
                    strColor2 = ""
                    strSize2 = ""
                    strSupplierCode2 = ""

                    With oPrintBarCodeEnt
                        .BarCode2 = strBarCode2
                        .Brand2 = strBrand2
                        .Color2 = strColor2
                        .CompanyName2 = strCompanyName2
                        .Department2 = strDepartment2
                        .ItemCategory2 = strItemCategory2
                        .ItemShortName2 = strItemShortName2
                        .ItemName2 = strItemName2
                        .MRP2 = dblMRP2
                        .CostPrice2 = dblCostPrice2
                        .SellRate2 = dblSellRate2
                        .Pattern2 = strPattern2
                        .PurchaseDate2 = datPurchaseDate2
                        .Quantity2 = dblQuantity2
                        .ReferenceNo2 = strReferenceNo2
                        .SecreateCode2 = strSecreateCode2
                        .Size2 = strSize2
                        .Style2 = strStyle2
                        .SupplierCode2 = strSupplierCode2

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strCompanyName3 = ""
                    strBarCode3 = ""
                    strReferenceNo3 = ""
                    datPurchaseDate3 = Date.Today
                    dblQuantity3 = 0
                    dblMRP3 = 0
                    dblCostPrice3 = 0
                    dblSellRate3 = 0
                    strSecreateCode3 = ""

                    strItemCategory3 = ""
                    strItemShortName3 = ""
                    strItemName3 = ""
                    strBrand3 = ""
                    strStyle3 = ""
                    strPattern3 = ""
                    strColor3 = ""
                    strSize3 = ""
                    strSupplierCode3 = ""

                    With oPrintBarCodeEnt
                        .BarCode3 = strBarCode3
                        .Brand3 = strBrand3
                        .Color3 = strColor3
                        .CompanyName3 = strCompanyName3
                        .Department3 = strDepartment3
                        .ItemCategory3 = strItemCategory3
                        .ItemShortName3 = strItemShortName3
                        .ItemName3 = strItemName3
                        .MRP3 = dblMRP3
                        .CostPrice3 = dblCostPrice3
                        .SellRate3 = dblSellRate3
                        .Pattern3 = strPattern3
                        .PurchaseDate3 = datPurchaseDate3
                        .Quantity3 = dblQuantity3
                        .ReferenceNo3 = strReferenceNo3
                        .SecreateCode3 = strSecreateCode3
                        .Size3 = strSize3
                        .Style3 = strStyle3
                        .SupplierCode3 = strSupplierCode3

                        SetEntityForOtherRecord(3)
                    End With

                Case 4
                    strCompanyName4 = ""
                    strBarCode4 = ""
                    strReferenceNo4 = ""
                    datPurchaseDate4 = Date.Today
                    dblQuantity4 = 0
                    dblMRP4 = 0
                    dblCostPrice4 = 0
                    dblSellRate4 = 0
                    strSecreateCode4 = ""

                    strItemCategory4 = ""
                    strItemShortName4 = ""
                    strItemName4 = ""
                    strBrand4 = ""
                    strStyle4 = ""
                    strPattern4 = ""
                    strColor4 = ""
                    strSize4 = ""
                    strSupplierCode4 = ""


                    With oPrintBarCodeEnt
                        .BarCode4 = strBarCode4
                        .Brand4 = strBrand4
                        .Color4 = strColor4
                        .CompanyName4 = strCompanyName4
                        .Department4 = strDepartment4
                        .ItemCategory4 = strItemCategory4
                        .ItemShortName4 = strItemShortName4
                        .ItemName4 = strItemName4
                        .MRP4 = dblMRP4
                        .CostPrice4 = dblCostPrice4
                        .SellRate4 = dblSellRate4
                        .Pattern4 = strPattern4
                        .PurchaseDate4 = datPurchaseDate4
                        .Quantity4 = dblQuantity4
                        .ReferenceNo4 = strReferenceNo4
                        .SecreateCode4 = strSecreateCode4
                        .Size4 = strSize4
                        .Style4 = strStyle4
                        .SupplierCode4 = strSupplierCode4

                        SetEntityForOtherRecord(4)
                    End With


                Case 5
                    strCompanyName5 = ""
                    strBarCode5 = ""
                    strReferenceNo5 = ""
                    datPurchaseDate5 = Date.Today
                    dblQuantity5 = 0
                    dblMRP5 = 0
                    dblCostPrice5 = 0
                    dblSellRate5 = 0
                    strSecreateCode5 = ""

                    strItemCategory5 = ""
                    strItemShortName5 = ""
                    strItemName5 = ""
                    strBrand5 = ""
                    strStyle5 = ""
                    strPattern5 = ""
                    strColor5 = ""
                    strSize5 = ""
                    strSupplierCode5 = ""

                    With oPrintBarCodeEnt
                        .BarCode5 = strBarCode5
                        .Brand5 = strBrand5
                        .Color5 = strColor5
                        .CompanyName5 = strCompanyName5
                        .Department5 = strDepartment5
                        .ItemCategory5 = strItemCategory5
                        .ItemShortName5 = strItemShortName5
                        .ItemName5 = strItemName5
                        .MRP5 = dblMRP5
                        .CostPrice5 = dblCostPrice5
                        .SellRate5 = dblSellRate5
                        .Pattern5 = strPattern5
                        .PurchaseDate5 = datPurchaseDate5
                        .Quantity5 = dblQuantity5
                        .ReferenceNo5 = strReferenceNo5
                        .SecreateCode5 = strSecreateCode5
                        .Size5 = strSize5
                        .Style5 = strStyle5
                        .SupplierCode5 = strSupplierCode5

                        SetEntityForOtherRecord(5)
                    End With


            End Select



            If intCount = 5 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)
                SetOtherRecordNull(3)
                SetOtherRecordNull(4)
                SetOtherRecordNull(5)
                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)
                ClearEntity(5)

                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE


        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If

        Next


        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then


                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then


                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                                strDepartment1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_DEPARTMENT, intI).Value
                            Case 2
                                strCompanyName2 = ObjInfoCtl.strCompanyName
                                strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                                strDepartment2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_DEPARTMENT, intI).Value
                            Case 3
                                strCompanyName3 = ObjInfoCtl.strCompanyName
                                strBarCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                                strDepartment3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_DEPARTMENT, intI).Value
                            Case 4
                                strCompanyName4 = ObjInfoCtl.strCompanyName
                                strBarCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                                strDepartment4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_DEPARTMENT, intI).Value
                            Case 5
                                strCompanyName5 = ObjInfoCtl.strCompanyName
                                strBarCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                                strDepartment5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_DEPARTMENT, intI).Value
                        End Select

                        If intCount = 5 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1

                                    SetEntityForOtherRecord(1)
                                End If

                                If intCount >= 2 Then
                                    .BarCode2 = strBarCode2
                                    .Brand2 = strBrand2
                                    .Color2 = strColor2
                                    .CompanyName2 = strCompanyName2
                                    .Department2 = strDepartment2
                                    .ItemCategory2 = strItemCategory2
                                    .ItemShortName2 = strItemShortName2
                                    .ItemName2 = strItemName2
                                    .MRP2 = dblMRP2
                                    .CostPrice2 = dblCostPrice2
                                    .SellRate2 = dblSellRate2
                                    .Pattern2 = strPattern2
                                    .PurchaseDate2 = datPurchaseDate2
                                    .Quantity2 = dblQuantity2
                                    .ReferenceNo2 = strReferenceNo2
                                    .SecreateCode2 = strSecreateCode2
                                    .Size2 = strSize2
                                    .Style2 = strStyle2
                                    .SupplierCode2 = strSupplierCode2

                                    SetEntityForOtherRecord(2)
                                End If
                                If intCount >= 3 Then
                                    .BarCode3 = strBarCode3
                                    .Brand3 = strBrand3
                                    .Color3 = strColor3
                                    .CompanyName3 = strCompanyName3
                                    .Department3 = strDepartment3
                                    .ItemCategory3 = strItemCategory3
                                    .ItemShortName3 = strItemShortName3
                                    .ItemName3 = strItemName3
                                    .MRP3 = dblMRP3
                                    .CostPrice3 = dblCostPrice3
                                    .SellRate3 = dblSellRate3
                                    .Pattern3 = strPattern3
                                    .PurchaseDate3 = datPurchaseDate3
                                    .Quantity3 = dblQuantity3
                                    .ReferenceNo3 = strReferenceNo3
                                    .SecreateCode3 = strSecreateCode3
                                    .Size3 = strSize3
                                    .Style3 = strStyle3
                                    .SupplierCode3 = strSupplierCode3

                                    SetEntityForOtherRecord(3)
                                End If

                                If intCount >= 4 Then
                                    .BarCode4 = strBarCode4
                                    .Brand4 = strBrand4
                                    .Color4 = strColor4
                                    .CompanyName4 = strCompanyName4
                                    .Department4 = strDepartment4
                                    .ItemCategory4 = strItemCategory4
                                    .ItemShortName4 = strItemShortName4
                                    .ItemName4 = strItemName4
                                    .MRP4 = dblMRP4
                                    .CostPrice4 = dblCostPrice4
                                    .SellRate4 = dblSellRate4
                                    .Pattern4 = strPattern4
                                    .PurchaseDate4 = datPurchaseDate4
                                    .Quantity4 = dblQuantity4
                                    .ReferenceNo4 = strReferenceNo4
                                    .SecreateCode4 = strSecreateCode4
                                    .Size4 = strSize4
                                    .Style4 = strStyle4
                                    .SupplierCode4 = strSupplierCode4

                                    SetEntityForOtherRecord(4)
                                End If

                                If intCount >= 5 Then
                                    .BarCode5 = strBarCode5
                                    .Brand5 = strBrand5
                                    .Color5 = strColor5
                                    .CompanyName5 = strCompanyName5
                                    .Department5 = strDepartment5
                                    .ItemCategory5 = strItemCategory5
                                    .ItemShortName5 = strItemShortName5
                                    .ItemName5 = strItemName5
                                    .MRP5 = dblMRP5
                                    .CostPrice5 = dblCostPrice5
                                    .SellRate5 = dblSellRate5
                                    .Pattern5 = strPattern5
                                    .PurchaseDate5 = datPurchaseDate5
                                    .Quantity5 = dblQuantity5
                                    .ReferenceNo5 = strReferenceNo5
                                    .SecreateCode5 = strSecreateCode5
                                    .Size5 = strSize5
                                    .Style5 = strStyle5
                                    .SupplierCode5 = strSupplierCode5

                                    SetEntityForOtherRecord(5)
                                End If

                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            If intCount = 5 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                SetOtherRecordNull(2)
                                SetOtherRecordNull(3)
                                SetOtherRecordNull(4)
                                SetOtherRecordNull(5)

                                ClearEntity(1)
                                ClearEntity(2)
                                ClearEntity(3)
                                ClearEntity(4)
                                ClearEntity(5)
                            End If
                        End If

                    Next

                End If
            End If
        Next

    End Sub

#End Region

#Region " Insert 30 Stickers "

    Private Sub Insert30StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""

                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strCompanyName2 = ""
                    strBarCode2 = ""
                    strReferenceNo2 = ""
                    datPurchaseDate2 = Date.Today
                    dblQuantity2 = 0
                    dblMRP2 = 0
                    dblCostPrice2 = 0
                    dblSellRate2 = 0
                    strSecreateCode2 = ""

                    strItemCategory2 = ""
                    strItemShortName2 = ""
                    strItemName2 = ""
                    strBrand2 = ""
                    strStyle2 = ""
                    strPattern2 = ""
                    strColor2 = ""
                    strSize2 = ""
                    strSupplierCode2 = ""

                    With oPrintBarCodeEnt
                        .BarCode2 = strBarCode2
                        .Brand2 = strBrand2
                        .Color2 = strColor2
                        .CompanyName2 = strCompanyName2
                        .Department2 = strDepartment2
                        .ItemCategory2 = strItemCategory2
                        .ItemShortName2 = strItemShortName2
                        .ItemName2 = strItemName2
                        .MRP2 = dblMRP2
                        .CostPrice2 = dblCostPrice2
                        .SellRate2 = dblSellRate2
                        .Pattern2 = strPattern2
                        .PurchaseDate2 = datPurchaseDate2
                        .Quantity2 = dblQuantity2
                        .ReferenceNo2 = strReferenceNo2
                        .SecreateCode2 = strSecreateCode2
                        .Size2 = strSize2
                        .Style2 = strStyle2
                        .SupplierCode2 = strSupplierCode2
                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strCompanyName3 = ""
                    strBarCode3 = ""
                    strReferenceNo3 = ""
                    datPurchaseDate3 = Date.Today
                    dblQuantity3 = 0
                    dblMRP3 = 0
                    dblCostPrice3 = 0
                    dblSellRate3 = 0
                    strSecreateCode3 = ""

                    strItemCategory3 = ""
                    strItemShortName3 = ""
                    strItemName3 = ""
                    strBrand3 = ""
                    strStyle3 = ""
                    strPattern3 = ""
                    strColor3 = ""
                    strSize3 = ""
                    strSupplierCode3 = strSupplierCode3

                    With oPrintBarCodeEnt
                        .BarCode3 = strBarCode3
                        .Brand3 = strBrand3
                        .Color3 = strColor3
                        .CompanyName3 = strCompanyName3
                        .Department3 = strDepartment3
                        .ItemCategory3 = strItemCategory3
                        .ItemShortName3 = strItemShortName3
                        .ItemName3 = strItemName3
                        .MRP3 = dblMRP3
                        .CostPrice3 = dblCostPrice3
                        .SellRate3 = dblSellRate3
                        .Pattern3 = strPattern3
                        .PurchaseDate3 = datPurchaseDate3
                        .Quantity3 = dblQuantity3
                        .ReferenceNo3 = strReferenceNo3
                        .SecreateCode3 = strSecreateCode3
                        .Size3 = strSize3
                        .Style3 = strStyle3
                        .SupplierCode3 = strSupplierCode3

                        SetEntityForOtherRecord(3)
                    End With

                Case 4
                    strCompanyName4 = ""
                    strBarCode4 = ""
                    strReferenceNo4 = ""
                    datPurchaseDate4 = Date.Today
                    dblQuantity4 = 0
                    dblMRP4 = 0
                    dblCostPrice4 = 0
                    dblSellRate4 = 0
                    strSecreateCode4 = ""

                    strItemCategory4 = ""
                    strItemShortName4 = ""
                    strItemName4 = ""
                    strBrand4 = ""
                    strStyle4 = ""
                    strPattern4 = ""
                    strColor4 = ""
                    strSize4 = ""
                    strSupplierCode4 = ""

                    With oPrintBarCodeEnt
                        .BarCode4 = strBarCode4
                        .Brand4 = strBrand4
                        .Color4 = strColor4
                        .CompanyName4 = strCompanyName4
                        .Department4 = strDepartment4
                        .ItemCategory4 = strItemCategory4
                        .ItemShortName4 = strItemShortName4
                        .ItemName4 = strItemName4
                        .MRP4 = dblMRP4
                        .CostPrice4 = dblCostPrice4
                        .SellRate4 = dblSellRate4
                        .Pattern4 = strPattern4
                        .PurchaseDate4 = datPurchaseDate4
                        .Quantity4 = dblQuantity4
                        .ReferenceNo4 = strReferenceNo4
                        .SecreateCode4 = strSecreateCode4
                        .Size4 = strSize4
                        .Style4 = strStyle4
                        .SupplierCode4 = strSupplierCode4

                        SetEntityForOtherRecord(4)
                    End With


                Case 5
                    strCompanyName5 = ""
                    strBarCode5 = ""
                    strReferenceNo5 = ""
                    datPurchaseDate5 = Date.Today
                    dblQuantity5 = 0
                    dblMRP5 = 0
                    dblCostPrice5 = 0
                    dblSellRate5 = 0
                    strSecreateCode5 = ""

                    strItemCategory5 = ""
                    strItemShortName5 = ""
                    strItemName5 = ""
                    strBrand5 = ""
                    strStyle5 = ""
                    strPattern5 = ""
                    strColor5 = ""
                    strSize5 = ""
                    strSupplierCode5 = ""

                    With oPrintBarCodeEnt
                        .BarCode5 = strBarCode5
                        .Brand5 = strBrand5
                        .Color5 = strColor5
                        .CompanyName5 = strCompanyName5
                        .Department5 = strDepartment5
                        .ItemCategory5 = strItemCategory5
                        .ItemShortName5 = strItemShortName5
                        .ItemName5 = strItemName5
                        .MRP5 = dblMRP5
                        .CostPrice5 = dblCostPrice5
                        .SellRate5 = dblSellRate5
                        .Pattern5 = strPattern5
                        .PurchaseDate5 = datPurchaseDate5
                        .Quantity5 = dblQuantity5
                        .ReferenceNo5 = strReferenceNo5
                        .SecreateCode5 = strSecreateCode5
                        .Size5 = strSize5
                        .Style5 = strStyle5
                        .SupplierCode5 = strSupplierCode5

                        SetEntityForOtherRecord(5)
                    End With


            End Select



            If intCount = 5 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)
                SetOtherRecordNull(3)
                SetOtherRecordNull(4)
                SetOtherRecordNull(5)
                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)
                ClearEntity(5)

                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE


        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If

        Next


        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then

                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then


                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 2
                                strCompanyName2 = ObjInfoCtl.strCompanyName
                                strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                            Case 3
                                strCompanyName3 = ObjInfoCtl.strCompanyName
                                strBarCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 4
                                strCompanyName4 = ObjInfoCtl.strCompanyName
                                strBarCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 5
                                strCompanyName5 = ObjInfoCtl.strCompanyName
                                strBarCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value


                        End Select

                        If intCount = 5 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1
                                    SetEntityForOtherRecord(1)
                                End If

                                If intCount >= 2 Then
                                    .BarCode2 = strBarCode2
                                    .Brand2 = strBrand2
                                    .Color2 = strColor2
                                    .CompanyName2 = strCompanyName2
                                    .Department2 = strDepartment2
                                    .ItemCategory2 = strItemCategory2
                                    .ItemShortName2 = strItemShortName2
                                    .ItemName2 = strItemName2
                                    .MRP2 = dblMRP2
                                    .CostPrice2 = dblCostPrice2
                                    .SellRate2 = dblSellRate2
                                    .Pattern2 = strPattern2
                                    .PurchaseDate2 = datPurchaseDate2
                                    .Quantity2 = dblQuantity2
                                    .ReferenceNo2 = strReferenceNo2
                                    .SecreateCode2 = strSecreateCode2
                                    .Size2 = strSize2
                                    .Style2 = strStyle2
                                    .SupplierCode2 = strSupplierCode2

                                    SetEntityForOtherRecord(2)
                                End If
                                If intCount >= 3 Then
                                    .BarCode3 = strBarCode3
                                    .Brand3 = strBrand3
                                    .Color3 = strColor3
                                    .CompanyName3 = strCompanyName3
                                    .Department3 = strDepartment3
                                    .ItemCategory3 = strItemCategory3
                                    .ItemShortName3 = strItemShortName3
                                    .ItemName3 = strItemName3
                                    .MRP3 = dblMRP3
                                    .CostPrice3 = dblCostPrice3
                                    .SellRate3 = dblSellRate3
                                    .Pattern3 = strPattern3
                                    .PurchaseDate3 = datPurchaseDate3
                                    .Quantity3 = dblQuantity3
                                    .ReferenceNo3 = strReferenceNo3
                                    .SecreateCode3 = strSecreateCode3
                                    .Size3 = strSize3
                                    .Style3 = strStyle3
                                    .SupplierCode3 = strSupplierCode3
                                    SetEntityForOtherRecord(3)
                                End If

                                If intCount >= 4 Then
                                    .BarCode4 = strBarCode4
                                    .Brand4 = strBrand4
                                    .Color4 = strColor4
                                    .CompanyName4 = strCompanyName4
                                    .Department4 = strDepartment4
                                    .ItemCategory4 = strItemCategory4
                                    .ItemShortName4 = strItemShortName4
                                    .ItemName4 = strItemName4
                                    .MRP4 = dblMRP4
                                    .CostPrice4 = dblCostPrice4
                                    .SellRate4 = dblSellRate4
                                    .Pattern4 = strPattern4
                                    .PurchaseDate4 = datPurchaseDate4
                                    .Quantity4 = dblQuantity4
                                    .ReferenceNo4 = strReferenceNo4
                                    .SecreateCode4 = strSecreateCode4
                                    .Size4 = strSize4
                                    .Style4 = strStyle4
                                    .SupplierCode4 = strSupplierCode4

                                    SetEntityForOtherRecord(4)
                                End If

                                If intCount >= 5 Then
                                    .BarCode5 = strBarCode5
                                    .Brand5 = strBrand5
                                    .Color5 = strColor5
                                    .CompanyName5 = strCompanyName5
                                    .Department5 = strDepartment5
                                    .ItemCategory5 = strItemCategory5
                                    .ItemShortName5 = strItemShortName5
                                    .ItemName5 = strItemName5
                                    .MRP5 = dblMRP5
                                    .CostPrice5 = dblCostPrice5
                                    .SellRate5 = dblSellRate5
                                    .Pattern5 = strPattern5
                                    .PurchaseDate5 = datPurchaseDate5
                                    .Quantity5 = dblQuantity5
                                    .ReferenceNo5 = strReferenceNo5
                                    .SecreateCode5 = strSecreateCode5
                                    .Size5 = strSize5
                                    .Style5 = strStyle5
                                    .SupplierCode5 = strSupplierCode5

                                    SetEntityForOtherRecord(5)
                                End If


                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            If intCount = 5 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                SetOtherRecordNull(2)
                                SetOtherRecordNull(3)
                                SetOtherRecordNull(4)
                                SetOtherRecordNull(5)

                                ClearEntity(1)
                                ClearEntity(2)
                                ClearEntity(3)
                                ClearEntity(4)
                                ClearEntity(5)
                            End If
                        End If

                    Next
                End If

            End If
        Next


    End Sub

#End Region

#Region " Insert 65 Stickers "

    Private Sub Insert65StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""

                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strCompanyName2 = ""
                    strBarCode2 = ""
                    strReferenceNo2 = ""
                    datPurchaseDate2 = Date.Today
                    dblQuantity2 = 0
                    dblMRP2 = 0
                    dblCostPrice2 = 0
                    dblSellRate2 = 0
                    strSecreateCode2 = ""

                    strItemCategory2 = ""
                    strItemShortName2 = ""
                    strItemName2 = ""
                    strBrand2 = ""
                    strStyle2 = ""
                    strPattern2 = ""
                    strColor2 = ""
                    strSize2 = ""
                    strSupplierCode2 = ""

                    With oPrintBarCodeEnt
                        .BarCode2 = strBarCode2
                        .Brand2 = strBrand2
                        .Color2 = strColor2
                        .CompanyName2 = strCompanyName2
                        .Department2 = strDepartment2
                        .ItemCategory2 = strItemCategory2
                        .ItemShortName2 = strItemShortName2
                        .ItemName2 = strItemName2
                        .MRP2 = dblMRP2
                        .CostPrice2 = dblCostPrice2
                        .SellRate2 = dblSellRate2
                        .Pattern2 = strPattern2
                        .PurchaseDate2 = datPurchaseDate2
                        .Quantity2 = dblQuantity2
                        .ReferenceNo2 = strReferenceNo2
                        .SecreateCode2 = strSecreateCode2
                        .Size2 = strSize2
                        .Style2 = strStyle2
                        .SupplierCode2 = strSupplierCode2

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strCompanyName3 = ""
                    strBarCode3 = ""
                    strReferenceNo3 = ""
                    datPurchaseDate3 = Date.Today
                    dblQuantity3 = 0
                    dblMRP3 = 0
                    dblCostPrice3 = 0
                    dblSellRate3 = 0
                    strSecreateCode3 = ""

                    strItemCategory3 = ""
                    strItemShortName3 = ""
                    strItemName3 = ""
                    strBrand3 = ""
                    strStyle3 = ""
                    strPattern3 = ""
                    strColor3 = ""
                    strSize3 = ""
                    strSupplierCode3 = ""

                    With oPrintBarCodeEnt
                        .BarCode3 = strBarCode3
                        .Brand3 = strBrand3
                        .Color3 = strColor3
                        .CompanyName3 = strCompanyName3
                        .Department3 = strDepartment3
                        .ItemCategory3 = strItemCategory3
                        .ItemShortName3 = strItemShortName3
                        .ItemName3 = strItemName3
                        .MRP3 = dblMRP3
                        .CostPrice3 = dblCostPrice3
                        .SellRate3 = dblSellRate3
                        .Pattern3 = strPattern3
                        .PurchaseDate3 = datPurchaseDate3
                        .Quantity3 = dblQuantity3
                        .ReferenceNo3 = strReferenceNo3
                        .SecreateCode3 = strSecreateCode3
                        .Size3 = strSize3
                        .Style3 = strStyle3
                        .SupplierCode3 = strSupplierCode3

                        SetEntityForOtherRecord(3)
                    End With

                Case 4
                    strCompanyName4 = ""
                    strBarCode4 = ""
                    strReferenceNo4 = ""
                    datPurchaseDate4 = Date.Today
                    dblQuantity4 = 0
                    dblMRP4 = 0
                    dblCostPrice4 = 0
                    dblSellRate4 = 0
                    strSecreateCode4 = ""

                    strItemCategory4 = ""
                    strItemShortName4 = ""
                    strItemName4 = ""
                    strBrand4 = ""
                    strStyle4 = ""
                    strPattern4 = ""
                    strColor4 = ""
                    strSize4 = ""
                    strSupplierCode4 = ""

                    With oPrintBarCodeEnt
                        .BarCode4 = strBarCode4
                        .Brand4 = strBrand4
                        .Color4 = strColor4
                        .CompanyName4 = strCompanyName4
                        .Department4 = strDepartment4
                        .ItemCategory4 = strItemCategory4
                        .ItemShortName4 = strItemShortName4
                        .ItemName4 = strItemName4
                        .MRP4 = dblMRP4
                        .CostPrice4 = dblCostPrice4
                        .SellRate4 = dblSellRate4
                        .Pattern4 = strPattern4
                        .PurchaseDate4 = datPurchaseDate4
                        .Quantity4 = dblQuantity4
                        .ReferenceNo4 = strReferenceNo4
                        .SecreateCode4 = strSecreateCode4
                        .Size4 = strSize4
                        .Style4 = strStyle4
                        .SupplierCode4 = strSupplierCode4

                        SetEntityForOtherRecord(4)
                    End With


                Case 5
                    strCompanyName5 = ""
                    strBarCode5 = ""
                    strReferenceNo5 = ""
                    datPurchaseDate5 = Date.Today
                    dblQuantity5 = 0
                    dblMRP5 = 0
                    dblCostPrice5 = 0
                    dblSellRate5 = 0
                    strSecreateCode5 = ""

                    strItemCategory5 = ""
                    strItemShortName5 = ""
                    strItemName5 = ""
                    strBrand5 = ""
                    strStyle5 = ""
                    strPattern5 = ""
                    strColor5 = ""
                    strSize5 = ""
                    strSupplierCode5 = ""

                    With oPrintBarCodeEnt
                        .BarCode5 = strBarCode5
                        .Brand5 = strBrand5
                        .Color5 = strColor5
                        .CompanyName5 = strCompanyName5
                        .Department5 = strDepartment5
                        .ItemCategory5 = strItemCategory5
                        .ItemShortName5 = strItemShortName5
                        .ItemName5 = strItemName5
                        .MRP5 = dblMRP5
                        .CostPrice5 = dblCostPrice5
                        .SellRate5 = dblSellRate5
                        .Pattern5 = strPattern5
                        .PurchaseDate5 = datPurchaseDate5
                        .Quantity5 = dblQuantity5
                        .ReferenceNo5 = strReferenceNo5
                        .SecreateCode5 = strSecreateCode5
                        .Size5 = strSize5
                        .Style5 = strStyle5
                        .SupplierCode5 = strSupplierCode5

                        SetEntityForOtherRecord(5)
                    End With


            End Select



            If intCount = 5 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)
                SetOtherRecordNull(3)
                SetOtherRecordNull(4)
                SetOtherRecordNull(5)
                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)
                ClearEntity(5)

                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE


        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If

        Next

        For intI = 0 To dgTagItem.RowCount - 1

            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then

                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then

                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value

                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 2
                                strCompanyName2 = ObjInfoCtl.strCompanyName
                                strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value

                                strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                            Case 3
                                strCompanyName3 = ObjInfoCtl.strCompanyName
                                strBarCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 4
                                strCompanyName4 = ObjInfoCtl.strCompanyName
                                strBarCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 5
                                strCompanyName5 = ObjInfoCtl.strCompanyName
                                strBarCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode5 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value


                        End Select

                        If intCount = 5 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1

                                    SetEntityForOtherRecord(1)
                                End If

                                If intCount >= 2 Then
                                    .BarCode2 = strBarCode2
                                    .Brand2 = strBrand2
                                    .Color2 = strColor2
                                    .CompanyName2 = strCompanyName2
                                    .Department2 = strDepartment2
                                    .ItemCategory2 = strItemCategory2
                                    .ItemShortName2 = strItemShortName2
                                    .ItemName2 = strItemName2
                                    .MRP2 = dblMRP2
                                    .CostPrice2 = dblCostPrice2
                                    .SellRate2 = dblSellRate2
                                    .Pattern2 = strPattern2
                                    .PurchaseDate2 = datPurchaseDate2
                                    .Quantity2 = dblQuantity2
                                    .ReferenceNo2 = strReferenceNo2
                                    .SecreateCode2 = strSecreateCode2
                                    .Size2 = strSize2
                                    .Style2 = strStyle2
                                    .SupplierCode2 = strSupplierCode2
                                    SetEntityForOtherRecord(2)
                                End If
                                If intCount >= 3 Then
                                    .BarCode3 = strBarCode3
                                    .Brand3 = strBrand3
                                    .Color3 = strColor3
                                    .CompanyName3 = strCompanyName3
                                    .Department3 = strDepartment3
                                    .ItemCategory3 = strItemCategory3
                                    .ItemShortName3 = strItemShortName3
                                    .ItemName3 = strItemName3
                                    .MRP3 = dblMRP3
                                    .CostPrice3 = dblCostPrice3
                                    .SellRate3 = dblSellRate3
                                    .Pattern3 = strPattern3
                                    .PurchaseDate3 = datPurchaseDate3
                                    .Quantity3 = dblQuantity3
                                    .ReferenceNo3 = strReferenceNo3
                                    .SecreateCode3 = strSecreateCode3
                                    .Size3 = strSize3
                                    .Style3 = strStyle3
                                    .SupplierCode3 = strSupplierCode3

                                    SetEntityForOtherRecord(3)
                                End If

                                If intCount >= 4 Then
                                    .BarCode4 = strBarCode4
                                    .Brand4 = strBrand4
                                    .Color4 = strColor4
                                    .CompanyName4 = strCompanyName4
                                    .Department4 = strDepartment4
                                    .ItemCategory4 = strItemCategory4
                                    .ItemShortName4 = strItemShortName4
                                    .ItemName4 = strItemName4
                                    .MRP4 = dblMRP4
                                    .CostPrice4 = dblCostPrice4
                                    .SellRate4 = dblSellRate4
                                    .Pattern4 = strPattern4
                                    .PurchaseDate4 = datPurchaseDate4
                                    .Quantity4 = dblQuantity4
                                    .ReferenceNo4 = strReferenceNo4
                                    .SecreateCode4 = strSecreateCode4
                                    .Size4 = strSize4
                                    .Style4 = strStyle4
                                    .SupplierCode4 = strSupplierCode4

                                    SetEntityForOtherRecord(4)
                                End If

                                If intCount >= 5 Then
                                    .BarCode5 = strBarCode5
                                    .Brand5 = strBrand5
                                    .Color5 = strColor5
                                    .CompanyName5 = strCompanyName5
                                    .Department5 = strDepartment5
                                    .ItemCategory5 = strItemCategory5
                                    .ItemShortName5 = strItemShortName5
                                    .ItemName5 = strItemName5
                                    .MRP5 = dblMRP5
                                    .CostPrice5 = dblCostPrice5
                                    .SellRate5 = dblSellRate5
                                    .Pattern5 = strPattern5
                                    .PurchaseDate5 = datPurchaseDate5
                                    .Quantity5 = dblQuantity5
                                    .ReferenceNo5 = strReferenceNo5
                                    .SecreateCode5 = strSecreateCode5
                                    .Size5 = strSize5
                                    .Style5 = strStyle5
                                    .SupplierCode5 = strSupplierCode5

                                    SetEntityForOtherRecord(5)
                                End If


                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            If intCount = 5 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                SetOtherRecordNull(2)
                                SetOtherRecordNull(3)
                                SetOtherRecordNull(4)
                                SetOtherRecordNull(5)

                                ClearEntity(1)
                                ClearEntity(2)
                                ClearEntity(3)
                                ClearEntity(4)
                                ClearEntity(5)
                            End If
                        End If

                    Next

                End If
            End If
        Next

    End Sub

#End Region

#Region " Insert 84 Stickers "

    Private Sub Insert84StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strCompanyName1 = ""
                    strBarCode1 = ""
                    strReferenceNo1 = ""
                    datPurchaseDate1 = Date.Today
                    dblQuantity1 = 0
                    dblMRP1 = 0
                    dblCostPrice1 = 0
                    dblSellRate1 = 0
                    strSecreateCode1 = ""

                    strItemCategory1 = ""
                    strItemShortName1 = ""
                    strItemName1 = ""
                    strBrand1 = ""
                    strStyle1 = ""
                    strPattern1 = ""
                    strColor1 = ""
                    strSize1 = ""
                    strSupplierCode1 = ""

                    With oPrintBarCodeEnt
                        .BarCode1 = strBarCode1
                        .Brand1 = strBrand1
                        .Color1 = strColor1
                        .CompanyName1 = strCompanyName1
                        .Department1 = strDepartment1
                        .ItemCategory1 = strItemCategory1
                        .ItemShortName1 = strItemShortName1
                        .ItemName1 = strItemName1
                        .MRP1 = dblMRP1
                        .CostPrice1 = dblCostPrice1
                        .SellRate1 = dblSellRate1
                        .Pattern1 = strPattern1
                        .PurchaseDate1 = datPurchaseDate1
                        .Quantity1 = dblQuantity1
                        .ReferenceNo1 = strReferenceNo1
                        .SecreateCode1 = strSecreateCode1
                        .Size1 = strSize1
                        .Style1 = strStyle1
                        .SupplierCode1 = strSupplierCode1

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strCompanyName2 = ""
                    strBarCode2 = ""
                    strReferenceNo2 = ""
                    datPurchaseDate2 = Date.Today
                    dblQuantity2 = 0
                    dblMRP2 = 0
                    dblCostPrice2 = 0
                    dblSellRate2 = 0
                    strSecreateCode2 = ""

                    strItemCategory2 = ""
                    strItemShortName2 = ""
                    strItemName2 = ""
                    strBrand2 = ""
                    strStyle2 = ""
                    strPattern2 = ""
                    strColor2 = ""
                    strSize2 = ""
                    strSupplierCode2 = ""

                    With oPrintBarCodeEnt
                        .BarCode2 = strBarCode2
                        .Brand2 = strBrand2
                        .Color2 = strColor2
                        .CompanyName2 = strCompanyName2
                        .Department2 = strDepartment2
                        .ItemCategory2 = strItemCategory2
                        .ItemShortName2 = strItemShortName2
                        .ItemName2 = strItemName2
                        .MRP2 = dblMRP2
                        .CostPrice2 = dblCostPrice2
                        .SellRate2 = dblSellRate2
                        .Pattern2 = strPattern2
                        .PurchaseDate2 = datPurchaseDate2
                        .Quantity2 = dblQuantity2
                        .ReferenceNo2 = strReferenceNo2
                        .SecreateCode2 = strSecreateCode2
                        .Size2 = strSize2
                        .Style2 = strStyle2
                        .SupplierCode2 = strSupplierCode2

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strCompanyName3 = ""
                    strBarCode3 = ""
                    strReferenceNo3 = ""
                    datPurchaseDate3 = Date.Today
                    dblQuantity3 = 0
                    dblMRP3 = 0
                    dblCostPrice3 = 0
                    dblSellRate3 = 0
                    strSecreateCode3 = ""

                    strItemCategory3 = ""
                    strItemShortName3 = ""
                    strItemName3 = ""
                    strBrand3 = ""
                    strStyle3 = ""
                    strPattern3 = ""
                    strColor3 = ""
                    strSize3 = ""
                    strSupplierCode3 = ""

                    With oPrintBarCodeEnt
                        .BarCode3 = strBarCode3
                        .Brand3 = strBrand3
                        .Color3 = strColor3
                        .CompanyName3 = strCompanyName3
                        .Department3 = strDepartment3
                        .ItemCategory3 = strItemCategory3
                        .ItemShortName3 = strItemShortName3
                        .ItemName3 = strItemName3
                        .MRP3 = dblMRP3
                        .CostPrice3 = dblCostPrice3
                        .SellRate3 = dblSellRate3
                        .Pattern3 = strPattern3
                        .PurchaseDate3 = datPurchaseDate3
                        .Quantity3 = dblQuantity3
                        .ReferenceNo3 = strReferenceNo3
                        .SecreateCode3 = strSecreateCode3
                        .Size3 = strSize3
                        .Style3 = strStyle3
                        .SupplierCode3 = strSupplierCode3

                        SetEntityForOtherRecord(3)
                    End With

                Case 4
                    strCompanyName4 = ""
                    strBarCode4 = ""
                    strReferenceNo4 = ""
                    datPurchaseDate4 = Date.Today
                    dblQuantity4 = 0
                    dblMRP4 = 0
                    dblCostPrice4 = 0
                    dblSellRate4 = 0
                    strSecreateCode4 = ""

                    strItemCategory4 = ""
                    strItemShortName4 = ""
                    strItemName4 = ""
                    strBrand4 = ""
                    strStyle4 = ""
                    strPattern4 = ""
                    strColor4 = ""
                    strSize4 = ""
                    strSupplierCode4 = ""

                    With oPrintBarCodeEnt
                        .BarCode4 = strBarCode4
                        .Brand4 = strBrand4
                        .Color4 = strColor4
                        .CompanyName4 = strCompanyName4
                        .Department4 = strDepartment4
                        .ItemCategory4 = strItemCategory4
                        .ItemShortName4 = strItemShortName4
                        .ItemName4 = strItemName4
                        .MRP4 = dblMRP4
                        .CostPrice4 = dblCostPrice4
                        .SellRate4 = dblSellRate4
                        .Pattern4 = strPattern4
                        .PurchaseDate4 = datPurchaseDate4
                        .Quantity4 = dblQuantity4
                        .ReferenceNo4 = strReferenceNo4
                        .SecreateCode4 = strSecreateCode4
                        .Size4 = strSize4
                        .Style4 = strStyle4
                        .SupplierCode4 = strSupplierCode4

                        SetEntityForOtherRecord(4)
                    End With

            End Select



            If intCount = 4 Then

                objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)
                SetOtherRecordNull(3)
                SetOtherRecordNull(4)

                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)


                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE


        For intI = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    intTotalItemQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                    objDBError = oData.UpdateBarcodePrintStatus(dgTagItem.Item(GRID_COLUMN_TAGITEM_CODE, intI).Value)
                End If
            End If

        Next

        For intI = 0 To dgTagItem.RowCount - 1

            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then

                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then

                    intItemQuantity = dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value

                    For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                        intCount += 1
                        intTotalCount += 1

                        Select Case intCount

                            Case 1

                                strCompanyName1 = ObjInfoCtl.strCompanyName
                                strBarCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode1 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 2
                                strCompanyName2 = ObjInfoCtl.strCompanyName
                                strBarCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode2 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value
                            Case 3
                                strCompanyName3 = ObjInfoCtl.strCompanyName
                                strBarCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode3 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                            Case 4
                                strCompanyName4 = ObjInfoCtl.strCompanyName
                                strBarCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BARCODE, intI).Value
                                strReferenceNo4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_REFERENCENO, intI).Value
                                datPurchaseDate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PURCHASEDATE, intI).Value
                                dblQuantity4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_QUANTITY, intI).Value
                                dblMRP4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_MRP, intI).Value
                                dblCostPrice4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COSTPRICE, intI).Value
                                dblSellRate4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SELLRATE, intI).Value
                                strSecreateCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SECREATECODE, intI).Value

                                strItemCategory4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_ITEMCATEGORY, intI).Value
                                strItemShortName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SHORTNAME, intI).Value
                                strItemName4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_NAME, intI).Value
                                strBrand4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_BRAND, intI).Value
                                strStyle4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_STYLE, intI).Value
                                strPattern4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_PATTERN, intI).Value
                                strColor4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_COLOR, intI).Value
                                strSize4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SIZE, intI).Value
                                strSupplierCode4 = dgTagItem.Item(GRID_COLUMN_TAGITEM_SUPPLIERCODE, intI).Value

                        End Select

                        If intCount = 4 Or (intTotalCount = intTotalItemQuantity) Then

                            With oPrintBarCodeEnt

                                If intCount >= 1 Then
                                    .BarCode1 = strBarCode1
                                    .Brand1 = strBrand1
                                    .Color1 = strColor1
                                    .CompanyName1 = strCompanyName1
                                    .Department1 = strDepartment1
                                    .ItemCategory1 = strItemCategory1
                                    .ItemShortName1 = strItemShortName1
                                    .ItemName1 = strItemName1
                                    .MRP1 = dblMRP1
                                    .CostPrice1 = dblCostPrice1
                                    .SellRate1 = dblSellRate1
                                    .Pattern1 = strPattern1
                                    .PurchaseDate1 = datPurchaseDate1
                                    .Quantity1 = dblQuantity1
                                    .ReferenceNo1 = strReferenceNo1
                                    .SecreateCode1 = strSecreateCode1
                                    .Size1 = strSize1
                                    .Style1 = strStyle1
                                    .SupplierCode1 = strSupplierCode1

                                    SetEntityForOtherRecord(1)
                                End If

                                If intCount >= 2 Then
                                    .BarCode2 = strBarCode2
                                    .Brand2 = strBrand2
                                    .Color2 = strColor2
                                    .CompanyName2 = strCompanyName2
                                    .Department2 = strDepartment2
                                    .ItemCategory2 = strItemCategory2
                                    .ItemShortName2 = strItemShortName2
                                    .ItemName2 = strItemName2
                                    .MRP2 = dblMRP2
                                    .CostPrice2 = dblCostPrice2
                                    .SellRate2 = dblSellRate2
                                    .Pattern2 = strPattern2
                                    .PurchaseDate2 = datPurchaseDate2
                                    .Quantity2 = dblQuantity2
                                    .ReferenceNo2 = strReferenceNo2
                                    .SecreateCode2 = strSecreateCode2
                                    .Size2 = strSize2
                                    .Style2 = strStyle2
                                    .SupplierCode2 = strSupplierCode2

                                    SetEntityForOtherRecord(2)
                                End If
                                If intCount >= 3 Then
                                    .BarCode3 = strBarCode3
                                    .Brand3 = strBrand3
                                    .Color3 = strColor3
                                    .CompanyName3 = strCompanyName3
                                    .Department3 = strDepartment3
                                    .ItemCategory3 = strItemCategory3
                                    .ItemShortName3 = strItemShortName3
                                    .ItemName3 = strItemName3
                                    .MRP3 = dblMRP3
                                    .CostPrice3 = dblCostPrice3
                                    .SellRate3 = dblSellRate3
                                    .Pattern3 = strPattern3
                                    .PurchaseDate3 = datPurchaseDate3
                                    .Quantity3 = dblQuantity3
                                    .ReferenceNo3 = strReferenceNo3
                                    .SecreateCode3 = strSecreateCode3
                                    .Size3 = strSize3
                                    .Style3 = strStyle3
                                    .SupplierCode3 = strSupplierCode3

                                    SetEntityForOtherRecord(3)
                                End If

                                If intCount >= 4 Then
                                    .BarCode4 = strBarCode4
                                    .Brand4 = strBrand4
                                    .Color4 = strColor4
                                    .CompanyName4 = strCompanyName4
                                    .Department4 = strDepartment4
                                    .ItemCategory4 = strItemCategory4
                                    .ItemShortName4 = strItemShortName4
                                    .ItemName4 = strItemName4
                                    .MRP4 = dblMRP4
                                    .CostPrice4 = dblCostPrice4
                                    .SellRate4 = dblSellRate4
                                    .Pattern4 = strPattern4
                                    .PurchaseDate4 = datPurchaseDate4
                                    .Quantity4 = dblQuantity4
                                    .ReferenceNo4 = strReferenceNo4
                                    .SecreateCode4 = strSecreateCode4
                                    .Size4 = strSize4
                                    .Style4 = strStyle4
                                    .SupplierCode4 = strSupplierCode4

                                    SetEntityForOtherRecord(4)
                                End If

                            End With

                            objDBError = oPrintBarCodeData.InsertRecord(oPrintBarCodeEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add new record has failed" & vbNewLine & _
                                                "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                            If intCount = 4 Or (intTotalCount = intTotalItemQuantity - 1) Then
                                intCount = 0
                                SetOtherRecordNull(1)
                                SetOtherRecordNull(2)
                                SetOtherRecordNull(3)
                                SetOtherRecordNull(4)

                                ClearEntity(1)
                                ClearEntity(2)
                                ClearEntity(3)
                                ClearEntity(4)

                            End If
                        End If

                    Next
                End If
            End If
        Next

    End Sub
#End Region

    Private Sub InsertRecordInPrintTable()

        If rdoBarcodePrinter.Checked Then
            Call Insert2StrikersRecord()
            Exit Sub
        End If

        If rdo1StickerNova.Checked Then
            Call Insert1StrikersRecord()
            Exit Sub
        End If

        If rdo2StickerNova.Checked Then
            Call Insert2StrikersRecord()
            Exit Sub
        End If


        If rdo8StickerNova.Checked Then
            Call Insert12StrikersRecord()
            Exit Sub
        End If

        If rdo12StickerNova.Checked Then
            Call Insert12StrikersRecord()
            Exit Sub
        End If

        If rdo16StickerNova.Checked Then
            Call Insert12StrikersRecord()
            Exit Sub
        End If


        If rdo24StikerNova.Checked Then
            Call Insert24StrikersRecord()
            Exit Sub
        End If

        If rdo48Stikers.Checked Then
            Call Insert48StrikersRecord()
            Exit Sub
        End If

        If rdo40Stickers.Checked Then
            Call Insert40StrikersRecord()
            Exit Sub
        End If

        If rdo30StikersNova.Checked Then
            Call Insert30StrikersRecord()
            Exit Sub
        End If

        If rdo65Stikers.Checked Then
            Call Insert65StrikersRecord()
            Exit Sub
        End If

        If rdo84Stikers.Checked Then
            Call Insert84StrikersRecord()
            Exit Sub
        End If

    End Sub

#End Region

#Region " Set Other Detail Blanck For Print "

    Private Sub ClearEntity(ByVal intCount As Integer)

        Select Case intCount
            Case 1
                strBarCode1 = String.Empty
                strBrand1 = String.Empty
                strColor1 = String.Empty
                strCompanyName1 = String.Empty
                strDepartment1 = String.Empty
                strItemCategory1 = String.Empty
                strItemShortName1 = String.Empty
                strItemName1 = String.Empty
                dblMRP1 = 0
                dblCostPrice1 = 0
                dblSellRate1 = 0
                strPattern1 = String.Empty
                datPurchaseDate1 = Date.Today
                dblQuantity1 = 0
                strReferenceNo1 = String.Empty
                strSecreateCode1 = String.Empty
                strSize1 = String.Empty
                strStyle1 = String.Empty
                strSupplierCode1 = String.Empty
            Case 2
                strBarCode2 = String.Empty
                strBrand2 = String.Empty
                strColor2 = String.Empty
                strCompanyName2 = String.Empty
                strDepartment2 = String.Empty
                strItemCategory2 = String.Empty
                strItemShortName2 = String.Empty
                strItemName2 = String.Empty
                dblMRP2 = 0
                dblCostPrice2 = 0
                dblSellRate2 = 0
                strPattern2 = String.Empty
                datPurchaseDate2 = Date.Today
                dblQuantity2 = 0
                strReferenceNo2 = String.Empty
                strSecreateCode2 = String.Empty
                strSize2 = String.Empty
                strStyle2 = String.Empty
                strSupplierCode2 = String.Empty
            Case 3
                strBarCode3 = String.Empty
                strBrand3 = String.Empty
                strColor3 = String.Empty
                strCompanyName3 = String.Empty
                strDepartment3 = String.Empty
                strItemCategory3 = String.Empty
                strItemShortName3 = String.Empty
                strItemName3 = String.Empty
                dblMRP3 = 0
                dblCostPrice3 = 0
                dblSellRate3 = 0
                strPattern3 = String.Empty
                datPurchaseDate3 = Date.Today
                dblQuantity3 = 0
                strReferenceNo3 = String.Empty
                strSecreateCode3 = String.Empty
                strSize3 = String.Empty
                strStyle3 = String.Empty
                strSupplierCode3 = String.Empty

            Case 4
                strBarCode4 = String.Empty
                strBrand4 = String.Empty
                strColor4 = String.Empty
                strCompanyName4 = String.Empty
                strDepartment4 = String.Empty
                strItemCategory4 = String.Empty
                strItemShortName4 = String.Empty
                strItemName4 = String.Empty
                dblMRP4 = 0
                dblCostPrice4 = 0
                dblSellRate4 = 0
                strPattern4 = String.Empty
                datPurchaseDate4 = Date.Today
                dblQuantity4 = 0
                strReferenceNo4 = String.Empty
                strSecreateCode4 = String.Empty
                strSize4 = String.Empty
                strStyle4 = String.Empty
                strSupplierCode4 = String.Empty

            Case 5
                strBarCode5 = String.Empty
                strBrand5 = String.Empty
                strColor5 = String.Empty
                strCompanyName5 = String.Empty
                strDepartment5 = String.Empty
                strItemCategory5 = String.Empty
                strItemShortName5 = String.Empty
                strItemName5 = String.Empty
                dblMRP5 = 0
                dblCostPrice5 = 0
                dblSellRate5 = 0
                strPattern5 = String.Empty
                datPurchaseDate5 = Date.Today
                dblQuantity5 = 0
                strReferenceNo5 = String.Empty
                strSecreateCode5 = String.Empty
                strSize5 = String.Empty
                strStyle5 = String.Empty
                strSupplierCode5 = String.Empty
        End Select


    End Sub

    Private Sub SetOtherRecordNull(ByVal btyPassCode As Byte)

        Select Case btyPassCode
            Case 1


                strBarCode2 = String.Empty
                strBrand2 = String.Empty
                strColor2 = String.Empty
                strCompanyName2 = String.Empty
                strDepartment2 = String.Empty
                strItemCategory2 = String.Empty
                strItemShortName2 = String.Empty
                strItemName2 = String.Empty
                dblMRP2 = 0
                dblCostPrice2 = 0
                dblSellRate2 = 0
                strPattern2 = String.Empty
                datPurchaseDate2 = Date.Today
                dblQuantity2 = 0
                strReferenceNo2 = String.Empty
                strSecreateCode2 = String.Empty
                strSize2 = String.Empty
                strStyle2 = String.Empty
                strSupplierCode2 = String.Empty

                '************

                strBarCode3 = String.Empty
                strBrand3 = String.Empty
                strColor3 = String.Empty
                strCompanyName3 = String.Empty
                strDepartment3 = String.Empty
                strItemCategory3 = String.Empty
                strItemShortName3 = String.Empty
                strItemName3 = String.Empty
                dblMRP3 = 0
                dblCostPrice3 = 0
                dblSellRate3 = 0
                strPattern3 = String.Empty
                datPurchaseDate3 = Date.Today
                dblQuantity3 = 0
                strReferenceNo3 = String.Empty
                strSecreateCode3 = String.Empty
                strSize3 = String.Empty
                strStyle3 = String.Empty
                strSupplierCode3 = String.Empty


                strBarCode4 = String.Empty
                strBrand4 = String.Empty
                strColor4 = String.Empty
                strCompanyName4 = String.Empty
                strDepartment4 = String.Empty
                strItemCategory4 = String.Empty
                strItemShortName4 = String.Empty
                strItemName4 = String.Empty
                dblMRP4 = 0
                dblCostPrice4 = 0
                dblSellRate4 = 0
                strPattern4 = String.Empty
                datPurchaseDate4 = Date.Today
                dblQuantity4 = 0
                strReferenceNo4 = String.Empty
                strSecreateCode4 = String.Empty
                strSize4 = String.Empty
                strStyle4 = String.Empty
                strSupplierCode4 = String.Empty

                strBarCode5 = String.Empty
                strBrand5 = String.Empty
                strColor5 = String.Empty
                strCompanyName5 = String.Empty
                strDepartment5 = String.Empty
                strItemCategory5 = String.Empty
                strItemShortName5 = String.Empty
                strItemName5 = String.Empty
                dblMRP5 = 0
                dblCostPrice5 = 0
                dblSellRate5 = 0
                strPattern5 = String.Empty
                datPurchaseDate5 = Date.Today
                dblQuantity5 = 0
                strReferenceNo5 = String.Empty
                strSecreateCode5 = String.Empty
                strSize5 = String.Empty
                strStyle5 = String.Empty
                strSupplierCode5 = String.Empty

            Case 2


                strBarCode3 = String.Empty
                strBrand3 = String.Empty
                strColor3 = String.Empty
                strCompanyName3 = String.Empty
                strDepartment3 = String.Empty
                strItemCategory3 = String.Empty
                strItemShortName3 = String.Empty
                strItemName3 = String.Empty
                dblMRP3 = 0
                dblCostPrice3 = 0
                dblSellRate3 = 0
                strPattern3 = String.Empty
                datPurchaseDate3 = Date.Today
                dblQuantity3 = 0
                strReferenceNo3 = String.Empty
                strSecreateCode3 = String.Empty
                strSize3 = String.Empty
                strStyle3 = String.Empty
                strSupplierCode3 = String.Empty


                strBarCode4 = String.Empty
                strBrand4 = String.Empty
                strColor4 = String.Empty
                strCompanyName4 = String.Empty
                strDepartment4 = String.Empty
                strItemCategory4 = String.Empty
                strItemShortName4 = String.Empty
                strItemName4 = String.Empty
                dblMRP4 = 0
                dblCostPrice4 = 0
                dblSellRate4 = 0
                strPattern4 = String.Empty
                datPurchaseDate4 = Date.Today
                dblQuantity4 = 0
                strReferenceNo4 = String.Empty
                strSecreateCode4 = String.Empty
                strSize4 = String.Empty
                strStyle4 = String.Empty
                strSupplierCode4 = String.Empty

                strBarCode5 = String.Empty
                strBrand5 = String.Empty
                strColor5 = String.Empty
                strCompanyName5 = String.Empty
                strDepartment5 = String.Empty
                strItemCategory5 = String.Empty
                strItemShortName5 = String.Empty
                strItemName5 = String.Empty
                dblMRP5 = 0
                dblCostPrice5 = 0
                dblSellRate5 = 0
                strPattern5 = String.Empty
                datPurchaseDate5 = Date.Today
                dblQuantity5 = 0
                strReferenceNo5 = String.Empty
                strSecreateCode5 = String.Empty
                strSize5 = String.Empty
                strStyle5 = String.Empty
                strSupplierCode5 = String.Empty

            Case 3


                strBarCode4 = String.Empty
                strBrand4 = String.Empty
                strColor4 = String.Empty
                strCompanyName4 = String.Empty
                strDepartment4 = String.Empty
                strItemCategory4 = String.Empty
                strItemShortName4 = String.Empty
                strItemName4 = String.Empty
                dblMRP4 = 0
                dblCostPrice4 = 0
                dblSellRate4 = 0
                strPattern4 = String.Empty
                datPurchaseDate4 = Date.Today
                dblQuantity4 = 0
                strReferenceNo4 = String.Empty
                strSecreateCode4 = String.Empty
                strSize4 = String.Empty
                strStyle4 = String.Empty
                strSupplierCode4 = String.Empty


                strBarCode5 = String.Empty
                strBrand5 = String.Empty
                strColor5 = String.Empty
                strCompanyName5 = String.Empty
                strDepartment5 = String.Empty
                strItemCategory5 = String.Empty
                strItemShortName5 = String.Empty
                strItemName5 = String.Empty
                dblMRP5 = 0
                dblCostPrice5 = 0
                dblSellRate5 = 0
                strPattern5 = String.Empty
                datPurchaseDate5 = Date.Today
                dblQuantity5 = 0
                strReferenceNo5 = String.Empty
                strSecreateCode5 = String.Empty
                strSize5 = String.Empty
                strStyle5 = String.Empty
                strSupplierCode5 = String.Empty

            Case 4

                strBarCode5 = String.Empty
                strBrand5 = String.Empty
                strColor5 = String.Empty
                strCompanyName5 = String.Empty
                strDepartment5 = String.Empty
                strItemCategory5 = String.Empty
                strItemShortName5 = String.Empty
                strItemName5 = String.Empty
                dblMRP5 = 0
                dblCostPrice5 = 0
                dblSellRate5 = 0
                strPattern5 = String.Empty
                datPurchaseDate5 = Date.Today
                dblQuantity5 = 0
                strReferenceNo5 = String.Empty
                strSecreateCode5 = String.Empty
                strSize5 = String.Empty
                strStyle5 = String.Empty
                strSupplierCode5 = String.Empty

        End Select

    End Sub

    Private Sub SetEntityForOtherRecord(ByVal btyPassCode As Byte)
        With oPrintBarCodeEnt
            Select Case btyPassCode
                Case 1

                    .BarCode2 = String.Empty
                    .Brand2 = String.Empty
                    .Color2 = String.Empty
                    .CompanyName2 = String.Empty
                    .Department2 = String.Empty
                    .ItemCategory2 = String.Empty
                    .ItemShortName2 = String.Empty
                    .ItemName2 = String.Empty
                    .MRP2 = 0
                    .CostPrice2 = 0
                    .SellRate2 = 0
                    .Pattern2 = String.Empty
                    .PurchaseDate2 = Date.Today
                    .Quantity2 = 0
                    .ReferenceNo2 = String.Empty
                    .SecreateCode2 = String.Empty
                    .Size2 = String.Empty
                    .Style2 = String.Empty
                    .SupplierCode2 = String.Empty
                    '************

                    .BarCode3 = String.Empty
                    .Brand3 = String.Empty
                    .Color3 = String.Empty
                    .CompanyName3 = String.Empty
                    .Department3 = String.Empty
                    .ItemCategory3 = String.Empty
                    .ItemShortName3 = String.Empty
                    .ItemName3 = String.Empty
                    .MRP3 = 0
                    .CostPrice3 = 0
                    .SellRate3 = 0
                    .Pattern3 = String.Empty
                    .PurchaseDate3 = Date.Today
                    .Quantity3 = 0
                    .ReferenceNo3 = String.Empty
                    .SecreateCode3 = String.Empty
                    .Size3 = String.Empty
                    .Style3 = String.Empty
                    .SupplierCode3 = String.Empty

                    .BarCode4 = String.Empty
                    .Brand4 = String.Empty
                    .Color4 = String.Empty
                    .CompanyName4 = String.Empty
                    .Department4 = String.Empty
                    .ItemCategory4 = String.Empty
                    .ItemShortName4 = String.Empty
                    .ItemName4 = String.Empty
                    .MRP4 = 0
                    .CostPrice4 = 0
                    .SellRate4 = 0
                    .Pattern4 = String.Empty
                    .PurchaseDate4 = Date.Today
                    .Quantity4 = 0
                    .ReferenceNo4 = String.Empty
                    .SecreateCode4 = String.Empty
                    .Size4 = String.Empty
                    .Style4 = String.Empty
                    .SupplierCode4 = String.Empty

                    .BarCode5 = String.Empty
                    .Brand5 = String.Empty
                    .Color5 = String.Empty
                    .CompanyName5 = String.Empty
                    .Department5 = String.Empty
                    .ItemCategory5 = String.Empty
                    .ItemShortName5 = String.Empty
                    .ItemName5 = String.Empty
                    .MRP5 = 0
                    .CostPrice5 = 0
                    .SellRate5 = 0
                    .Pattern5 = String.Empty
                    .PurchaseDate5 = Date.Now
                    .Quantity5 = 0
                    .ReferenceNo5 = String.Empty
                    .SecreateCode5 = String.Empty
                    .Size5 = String.Empty
                    .Style5 = String.Empty
                    .SupplierCode5 = String.Empty
                Case 2


                    .BarCode3 = String.Empty
                    .Brand3 = String.Empty
                    .Color3 = String.Empty
                    .CompanyName3 = String.Empty
                    .Department3 = String.Empty
                    .ItemCategory3 = String.Empty
                    .ItemShortName3 = String.Empty
                    .ItemName3 = String.Empty
                    .MRP3 = 0
                    .CostPrice3 = 0
                    .SellRate3 = 0
                    .Pattern3 = String.Empty
                    .PurchaseDate3 = Date.Today
                    .Quantity3 = 0
                    .ReferenceNo3 = String.Empty
                    .SecreateCode3 = String.Empty
                    .Size3 = String.Empty
                    .Style3 = String.Empty
                    .SupplierCode3 = String.Empty

                    .BarCode4 = String.Empty
                    .Brand4 = String.Empty
                    .Color4 = String.Empty
                    .CompanyName4 = String.Empty
                    .Department4 = String.Empty
                    .ItemCategory4 = String.Empty
                    .ItemShortName4 = String.Empty
                    .ItemName4 = String.Empty
                    .MRP4 = 0
                    .CostPrice4 = 0
                    .SellRate4 = 0
                    .Pattern4 = String.Empty
                    .PurchaseDate4 = Date.Today
                    .Quantity4 = 0
                    .ReferenceNo4 = String.Empty
                    .SecreateCode4 = String.Empty
                    .Size4 = String.Empty
                    .Style4 = String.Empty
                    .SupplierCode4 = String.Empty

                    .BarCode5 = String.Empty
                    .Brand5 = String.Empty
                    .Color5 = String.Empty
                    .CompanyName5 = String.Empty
                    .Department5 = String.Empty
                    .ItemCategory5 = String.Empty
                    .ItemShortName5 = String.Empty
                    .ItemName5 = String.Empty
                    .MRP5 = 0
                    .CostPrice5 = 0
                    .SellRate5 = 0
                    .Pattern5 = String.Empty
                    .PurchaseDate5 = Date.Today
                    .Quantity5 = 0
                    .ReferenceNo5 = String.Empty
                    .SecreateCode5 = String.Empty
                    .Size5 = String.Empty
                    .Style5 = String.Empty
                    .SupplierCode5 = String.Empty
                Case 3

                    .BarCode4 = String.Empty
                    .Brand4 = String.Empty
                    .Color4 = String.Empty
                    .CompanyName4 = String.Empty
                    .Department4 = String.Empty
                    .ItemCategory4 = String.Empty
                    .ItemShortName4 = String.Empty
                    .ItemName4 = String.Empty
                    .MRP4 = 0
                    .CostPrice4 = 0
                    .SellRate4 = 0
                    .Pattern4 = String.Empty
                    .PurchaseDate4 = Date.Today
                    .Quantity4 = 0
                    .ReferenceNo4 = String.Empty
                    .SecreateCode4 = String.Empty
                    .Size4 = String.Empty
                    .Style4 = String.Empty
                    .SupplierCode4 = String.Empty

                    .BarCode5 = String.Empty
                    .Brand5 = String.Empty
                    .Color5 = String.Empty
                    .CompanyName5 = String.Empty
                    .Department5 = String.Empty
                    .ItemCategory5 = String.Empty
                    .ItemShortName5 = String.Empty
                    .ItemName5 = String.Empty
                    .MRP5 = 0
                    .CostPrice5 = 0
                    .SellRate5 = 0
                    .Pattern5 = String.Empty
                    .PurchaseDate5 = Date.Today
                    .Quantity5 = 0
                    .ReferenceNo5 = String.Empty
                    .SecreateCode5 = String.Empty
                    .Size5 = String.Empty
                    .Style5 = String.Empty
                    .SupplierCode5 = String.Empty
                Case 4

                    .BarCode5 = String.Empty
                    .Brand5 = String.Empty
                    .Color5 = String.Empty
                    .CompanyName5 = String.Empty
                    .Department5 = String.Empty
                    .ItemCategory5 = String.Empty
                    .ItemShortName5 = String.Empty
                    .ItemName5 = String.Empty
                    .MRP5 = 0
                    .CostPrice5 = 0
                    .SellRate5 = 0
                    .Pattern5 = String.Empty
                    .PurchaseDate5 = Date.Today
                    .Quantity5 = 0
                    .ReferenceNo5 = String.Empty
                    .SecreateCode5 = String.Empty
                    .Size5 = String.Empty
                    .Style5 = String.Empty
                    .SupplierCode5 = String.Empty
            End Select
        End With
    End Sub

#End Region

#Region " Help Button Click Event "

    Private Sub btnSupplierHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupplierHelp.Click

        If dtbSupplier IsNot Nothing Then
            If dtbSupplier.Rows.Count > 0 Then

                SearchControl1.dtTable = dtbSupplier
                SearchControl1.HelpField = "SupplierName"
                SearchControl1.LoadDataTableData = True
                SearchControl1.SearchGridNew.Columns(0).Visible = False


                bolItemHelp = False
                bolSupplierHelp = True

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()
                SearchControl1.txtSearch.Focus()
                lblHelpName.Text = "Supplier Help"

            Else
                Call MsgBox("No Records Found For Supplier")
            End If
        End If

    End Sub

    Private Sub btnItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemHelp.Click

        If dtbItem IsNot Nothing Then
            If dtbItem.Rows.Count > 0 Then
                SearchControl1.dtTable = dtbItem
                SearchControl1.HelpField = "[Item Name]"
                SearchControl1.LoadDataTableData = True
                SearchControl1.SearchGridNew.Columns(0).Visible = False

                bolSupplierHelp = False
                bolItemHelp = True

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()
                SearchControl1.txtSearch.Focus()
                lblHelpName.Text = "Item Help"
            Else
                Call MsgBox("No Records Found For Supplier Group")
            End If
        End If


    End Sub


#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchControl1_grid_click(ByVal r() As String) Handles SearchControl1.SearchGridNew_Click

        If bolSupplierHelp Then
            txtSupplierName.Text = r(1)
            txtSupplierName.Tag = r(0)
            pnlHelpGrid.Visible = False
            btnItemHelp.Focus()

            Exit Sub
        End If


        If bolItemHelp Then
            txtItem.Text = r(1)
            txtItem.Tag = r(0)
            pnlHelpGrid.Visible = False
            HeaderToolBar.Focus()
            Exit Sub
        End If


    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click


        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolSupplierHelp Then
            btnSupplierHelp.Focus()
            txtSupplierName.Text = ""
            txtSupplierName.Tag = 0
            Exit Sub
        End If

        If bolItemHelp Then
            btnItemHelp.Focus()
            txtItem.Text = ""
            txtItem.Tag = 0
            Exit Sub
        End If
    End Sub

#End Region

#Region " Button Refresh Click "

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click
        If bolItemHelp Then
            Call GetTagItemData()
            Call btnItemHelp_Click(sender, e)
        End If
    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged
        myDataView.RowFilter = "ItemName LIKE '%" & txtSearchName.Text & "%'"
        dgTagItem.DataSource = myDataView
    End Sub
    Private Sub txtSearchBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBarCode.TextChanged
        myDataView.RowFilter = "BarCode LIKE '%" & txtSearchBarCode.Text & "%'"
        dgTagItem.DataSource = myDataView
    End Sub
    Private Sub txtSearchColor_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchColor.TextChanged
        myDataView.RowFilter = "ColorName LIKE '%" & txtSearchColor.Text & "%'"
        dgTagItem.DataSource = myDataView
    End Sub
    Private Sub txtSearchMRP_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchMRP.TextChanged
        myDataView.RowFilter = "TagPrice = " & txtSearchMRP.Text
        dgTagItem.DataSource = myDataView
    End Sub
    Private Sub txtSearchReferenceNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchReferenceNo.TextChanged
        myDataView.RowFilter = "ReferenceNo LIKE '%" & txtSearchReferenceNo.Text & "%'"
        dgTagItem.DataSource = myDataView
    End Sub
    Private Sub txtSearchShortName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchShortName.TextChanged
        myDataView.RowFilter = "ShortItemName LIKE '%" & txtSearchShortName.Text & "%'"
        dgTagItem.DataSource = myDataView
    End Sub

#End Region

    Private Sub chkCheckAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkCheckAll.CheckedChanged

        Dim intI As Integer
        Dim dblTotalQuantity As Double

        If chkCheckAll.Checked Then
            For intI = 0 To dgTagItem.RowCount - 1
                dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value = True
                dblTotalQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
            Next
        Else
            For intI = 0 To dgTagItem.RowCount - 1
                dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value = False

            Next
        End If

        If dblTotalQuantity <> 0 Then
            lblSelectedQuantity.Text = dblTotalQuantity
        Else
            lblSelectedQuantity.Text = ""
        End If

    End Sub

    Private Sub dgTagItem_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgTagItem.CellContentClick
        Dim dblTotalQuantity As Double

        If e.ColumnIndex = GRID_COLUMN_TAGITEM_PRINT Then
            dgTagItem.EndEdit()
        End If

        For intI As Integer = 0 To dgTagItem.RowCount - 1
            If Not IsDBNull(dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value) Then
                If dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value Then
                    dblTotalQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
                End If
            End If
        Next

        If dblTotalQuantity <> 0 Then
            lblSelectedQuantity.Text = dblTotalQuantity
        Else
            lblSelectedQuantity.Text = ""
        End If

    End Sub


#Region " Sato Barcode Printing "
    Sub Connect()
        ' Create LabelGallery object
        Try


            'If LG Is Nothing Then
            '    ' Run LabelGallery
            '    LG = New LabelGalleryPlus3WR.LGApp
            'End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Sub Disconnect()
        'Close application
        Try


            If Not (LG Is Nothing) Then
                LG.Quit()
                LG = Nothing
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Sub OpenLabel(ByVal FileName As String)

        Try


            ' Close previously opened label
            CloseLabel()

            'Open label
            LabelIntf = LG.LabelOpenEx(LabelFileName)
            ''frmMain.Caption = csFormCaption & " - [" & LabelFileName & "]"

            ' Get preview picture
            ''GetPreview

            'Enable Data menu
            ''mmiPrint.Enabled = True
            ''mmiData.Enabled = True
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Sub CloseLabel()
        Try


            If Not LabelIntf Is Nothing Then
                'Close label
                LabelIntf.Free()
                LabelIntf = Nothing
                LabelFileName = ""
                ''frmMain.Caption = csFormCaption
                ''Picture1.Visible = False
                ''mmiData.Enabled = False
                ''mmiPrint.Enabled = False
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

    Private Sub NumTo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles NumTo.Validated
        Dim intI As Integer
        Dim dblTotalQuantity As Double

        Try

            For intI = 0 To dgTagItem.RowCount - 1
                dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value = 0
            Next

            For intI = NumFrom.Value - 1 To NumTo.Value - 1
                dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT, intI).Value = 1
                dblTotalQuantity += dgTagItem.Item(GRID_COLUMN_TAGITEM_PRINT_QUANTITY, intI).Value
            Next

            If dblTotalQuantity <> 0 Then
                lblSelectedQuantity.Text = dblTotalQuantity
            Else
                lblSelectedQuantity.Text = ""
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub


End Class
