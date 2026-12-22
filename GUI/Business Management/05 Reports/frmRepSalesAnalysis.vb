#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms

#End Region

Public Class frmRepSalesAnalysis
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim btyEntryType As Byte

#End Region

#Region " Constants For Grid "

    Const GRID_COLUMN_SR_NO As Byte = 0
    Const GRID_COLUMN_DESCRIPTION As Byte = 1
    Const GRID_COLUMN_SALES_QUANTITY As Byte = 2
    Const GRID_COLUMN_SALES_AMOUNT As Byte = 3
    Const GRID_COLUMN_PERCENTAGE As Byte = 4

#End Region

#Region " Constants For Analysis Type"

    Const CONST_ANALYSISBY_ITEMCATEGORY As Byte = 0
    Const CONST_ANALYSISBY_DEPARTMENT As Byte = 1
    Const CONST_ANALYSISBY_BRAND As Byte = 2
    Const CONST_ANALYSISBY_STYLE As Byte = 3
    Const CONST_ANALYSISBY_PATTERN As Byte = 4
    Const CONST_ANALYSISBY_ITEM As Byte = 5
    Const CONST_ANALYSISBY_SIZE As Byte = 6
    Const CONST_ANALYSISBY_COLOR As Byte = 7
    Const CONST_ANALYSISBY_DESIGNNO As Byte = 8
    Const CONST_ANALYSISBY_LOTNO As Byte = 9



#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Call ResetControl()
            cmbAnalysisBy.Focus()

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

            .cmbAnalysisBy.SelectedIndex = 0
            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")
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

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.grpMain.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region


#Region " Get Stock Data "

    Private Sub GetStockData()

        Dim strGroupBy As String = String.Empty
        Dim strSecondGroupBy As String = String.Empty

        Dim dblTotalGrossAmount As Double
        Dim dblTotalDiscountAmount As Double
        Dim dblTotalNetAmount As Double


        Try

            strSQL = New System.Text.StringBuilder

            Select Case CByte(cmbAnalysisBy.SelectedIndex)
                Case CONST_ANALYSISBY_BRAND
                    strGroupBy = "mstBrand"
                Case CONST_ANALYSISBY_COLOR
                    strGroupBy = "mstColor"
                Case CONST_ANALYSISBY_DEPARTMENT
                    strGroupBy = "mstDepartment"
                Case CONST_ANALYSISBY_DESIGNNO
                    strGroupBy = "mstDesignNo"
                Case CONST_ANALYSISBY_ITEM
                    strGroupBy = "mstItem"
                Case CONST_ANALYSISBY_ITEMCATEGORY
                    strGroupBy = "mstItemCategory"
                Case CONST_ANALYSISBY_LOTNO
                    strGroupBy = "mstLotNo"
                Case CONST_ANALYSISBY_PATTERN
                    strGroupBy = "mstPattern"
                Case CONST_ANALYSISBY_SIZE
                    strGroupBy = "mstSize"
                Case CONST_ANALYSISBY_STYLE
                    strGroupBy = "mstStyle"

            End Select
            strSQL.Append("SELECT FinalSource.Name, SUM(FinalSource.Quantity) As Quantity, SUM(FinalSource.GrossAmount) As GrossAmount, SUM(FinalSource.Discount) As Discount FROM ( ")

            strSQL.Append("SELECT   ISNULL(" & strGroupBy & ".Name,'') As Name, " & _
                          "         SUM((CASE WHEN IsReturnItem = 0 THEN tranSalesDetail.Quantity ELSE tranSalesDetail.Quantity*-1 END)) As Quantity, " & _
                          "         SUM((CASE WHEN IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount*-1 END)) As GrossAmount, " & _
                          "         ROUND((SUM((CASE WHEN IsReturnItem = 0 THEN tranSalesDetail.Amount * tranSalesHeader.DiscountPercentage * 0.01 ELSE tranSalesDetail.Amount*-1* tranSalesHeader.DiscountPercentage * 0.01 END))),2) As Discount " & _
                          "FROM     transalesdetail " & _
                          "         LEFT JOIN tranSalesHeader ON tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                          "         LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code  " & _
                          "         LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
                          "         LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                          "         LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code  " & _
                          "         LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code  " & _
                          "         LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code  " & _
                          "         LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code  " & _
                          "         LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code  " & _
                          "         LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code  " & _
                          "         LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code  " & _
                          "         LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code  " & _
                          "WHERE    tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                          "         AND tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
                          "GROUP BY " & strGroupBy & ".Name " & _
                          "UNION ALL " & _
                          "SELECT 	ISNULL(" & strGroupBy & ".Name,'') As Name, " & _
                          "         SUM((transalesReturndetail.Quantity *-1 )) As Quantity, " & _
                          "         SUM((transalesReturndetail.Amount*-1) ) As GrossAmount, " & _
                          "         0 As Discount  " & _
                          "FROM	    transalesReturndetail " & _
                          "         LEFT JOIN tranSalesReturnHeader ON tranSalesReturnDetail.HeaderCode = tranSalesReturnHeader.Code " & _
                          "         LEFT JOIN mstTagItem ON transalesReturndetail.TagItemCode = mstTagItem.Code  " & _
                          "         LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
                          "         LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                          "         LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code  " & _
                          "         LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code  " & _
                          "         LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code  " & _
                          "         LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code  " & _
                          "         LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code  " & _
                          "         LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code  " & _
                          "         LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code  " & _
                          "         LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code  " & _
                          "WHERE    tranSalesReturnHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                          "         AND tranSalesReturnHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
                          "GROUP BY " & strGroupBy & ".Name")

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSQL.Append(" UNION ALL " & _
                            "SELECT   ISNULL(" & strGroupBy & ".Name,'') As Name, " & _
                              "         SUM((CASE WHEN IsReturnItem = 0 THEN tranSalesDetailI.Quantity ELSE tranSalesDetailI.Quantity*-1 END)) As Quantity, " & _
                              "         SUM((CASE WHEN IsReturnItem = 0 THEN tranSalesDetailI.Amount ELSE tranSalesDetailI.Amount*-1 END)) As GrossAmount, " & _
                              "         ROUND((SUM((CASE WHEN IsReturnItem = 0 THEN tranSalesDetailI.Amount * tranSalesHeaderI.DiscountPercentage * 0.01 ELSE tranSalesDetailI.Amount*-1* tranSalesHeaderI.DiscountPercentage * 0.01 END))),2) As Discount " & _
                              "FROM     transalesdetailI " & _
                              "         LEFT JOIN tranSalesHeaderI ON tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code " & _
                              "         LEFT JOIN mstTagItem ON tranSalesDetailI.TagItemCode = mstTagItem.Code  " & _
                              "         LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
                              "         LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                              "         LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code  " & _
                              "         LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code  " & _
                              "         LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code  " & _
                              "         LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code  " & _
                              "         LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code  " & _
                              "         LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code  " & _
                              "         LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code  " & _
                              "         LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code  " & _
                              "WHERE    tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                              "         AND tranSalesHeaderI.CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
                              "GROUP BY " & strGroupBy & ".Name " & _
                              "UNION ALL " & _
                              "SELECT 	ISNULL(" & strGroupBy & ".Name,'') As Name, " & _
                              "         SUM((transalesReturndetailI.Quantity *-1 )) As Quantity, " & _
                              "         SUM((transalesReturndetailI.Amount*-1) ) As GrossAmount, " & _
                              "         0 As Discount  " & _
                              "FROM	    transalesReturndetailI " & _
                              "         LEFT JOIN tranSalesReturnHeaderI ON tranSalesReturnDetailI.HeaderCode = tranSalesReturnHeaderI.Code " & _
                              "         LEFT JOIN mstTagItem ON transalesReturndetailI.TagItemCode = mstTagItem.Code  " & _
                              "         LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code " & _
                              "         LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                              "         LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code  " & _
                              "         LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code  " & _
                              "         LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code  " & _
                              "         LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code  " & _
                              "         LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code  " & _
                              "         LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code  " & _
                              "         LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code  " & _
                              "         LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code  " & _
                              "WHERE    tranSalesReturnHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                              "         AND tranSalesReturnHeaderI.CompanyCode = " & ObjInfoCtl.CompanyCode & " " & _
                              "GROUP BY " & strGroupBy & ".Name")
            End If

            strSQL.Append(" ) As FinalSource Group By FinalSource.Name")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            dgStockData.RowCount = 0
            dgStockData.Rows.Clear()

            Dim dblTotalQuantity As Double


            If dtbReportData.Rows.Count > 0 Then

                dblTotalGrossAmount = Math.Round((From p As DataRow In dtbReportData.Rows _
                                                                       Select CType(p("GrossAmount"), Double)).Sum(), 0)


                dblTotalDiscountAmount = Math.Round((From p As DataRow In dtbReportData.Rows _
                                                                       Select CType(p("Discount"), Double)).Sum(), 0)
                dblTotalNetAmount = dblTotalGrossAmount - dblTotalDiscountAmount
                dblTotalQuantity = Math.Round((From p As DataRow In dtbReportData.Rows _
                                                                       Select CType(p("Quantity"), Double)).Sum(), 0)

                dgStockData.Rows.Add(dtbReportData.Rows.Count)

                For IntLoop As Integer = 0 To dgStockData.Rows.Count - 1
                    dgStockData.Item(GRID_COLUMN_SR_NO, IntLoop).Value = IntLoop + 1
                    dgStockData.Item(GRID_COLUMN_DESCRIPTION, IntLoop).Value = dtbReportData.Rows(IntLoop)("Name")
                    dgStockData.Item(GRID_COLUMN_SALES_QUANTITY, IntLoop).Value = dtbReportData.Rows(IntLoop)("Quantity")
                    dgStockData.Item(GRID_COLUMN_SALES_AMOUNT, IntLoop).Value = dtbReportData.Rows(IntLoop)("GrossAmount") - dtbReportData.Rows(IntLoop)("Discount")
                    dgStockData.Item(GRID_COLUMN_PERCENTAGE, IntLoop).Value = Math.Round((100 * dgStockData.Item(GRID_COLUMN_SALES_AMOUNT, IntLoop).Value) / dblTotalNetAmount, 2)
                Next

            End If

            dgSummary.Columns(GRID_COLUMN_SALES_AMOUNT).HeaderText = Format(Math.Round(dblTotalNetAmount, 0), "#0.00")
            dgSummary.Columns(GRID_COLUMN_SALES_QUANTITY).HeaderText = Format(Math.Round(dblTotalQuantity, 2), "#0.00")
            dgSummary.Columns(GRID_COLUMN_PERCENTAGE).HeaderText = Format(100, "#0.00")


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region


    Private Sub btnShowData_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnShowData.Click
        Call GetStockData()
    End Sub

    Private Sub btnToolExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

End Class