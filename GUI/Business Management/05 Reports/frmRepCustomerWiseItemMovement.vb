#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepCustomerWiseItemMovement
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer

    Dim btyEntryType As Byte

#End Region

#Region " Constants For Grid "

    Const GRID_COLUMN_SR_NO As Byte = 0
    Const GRID_COLUMN_ITEMNAME As Byte = 1
    'Const GRID_COLUMN_CUSTOMERNAME As Byte = 2
    Const GRID_COLUMN_SALESQUANTITY As Byte = 2
    Const GRID_COLUMN_SALESRETURNQUANTITY As Byte = 3
    Const GRID_COLUMN_AVILABILEQUANTITY As Byte = 4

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
            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""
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

        Dim dblTotalSalesQuantity As Double
        Dim dblTotalSalesReturnQuantity As Double
        Dim dblTotalAvailableQuantity As Double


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
            strSQL.Append("SELECT FinalSource.ItemName,SUM(FinalSource.SalesQuantity) As SalesQuantity, SUM(FinalSource.SalesReturnQuantity) As SalesReturnQuantity, SUM(FinalSource.SalesQuantity)-SUM(FinalSource.SalesReturnQuantity) As AvailableQuantity FROM ( ")

            strSQL.Append("SELECT   ISNULL(" & strGroupBy & ".Name,'') As ItemName, " & _
                          "         Sum((case when tranSalesDetail.IsReturnItem = 0 then tranSalesDetail.Quantity else 0 end)) As SalesQuantity, " & _
                          "         Sum((case when tranSalesDetail.IsReturnItem = 1 then tranSalesDetail.Quantity else 0 end)) As SalesReturnQuantity, " & _
                          "         Sum((case when tranSalesDetail.IsReturnItem = 0 then tranSalesDetail.Quantity else 0 end)) - Sum((case when tranSalesDetail.IsReturnItem = 1 then tranSalesDetail.Quantity else 0 end)) As AvailableQuantity " & _
                          "FROM     transalesdetail " & _
                          "         LEFT JOIN tranSalesHeader ON tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                          "         INNER JOIN mstCustomer ON mstCustomer.Code= tranSalesHeader.CustomerCode " & _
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
                          "         AND tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " ")
            If txtCustomer.Tag <> 0 Then
                strSQL.Append(" And transalesHeader.CustomerCode = " & txtCustomer.Tag)
            End If
            strSQL.Append("GROUP BY " & strGroupBy & ".Name ")

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSQL.Append(" UNION ALL " & _
                              "SELECT   ISNULL(" & strGroupBy & ".Name,'') As ItemName, " & _
                              "         Sum((case when tranSalesDetailI.IsReturnItem = 0 then tranSalesDetailI.Quantity else 0 end)) As SalesQuantity, " & _
                              "         Sum((case when tranSalesDetailI.IsReturnItem = 1 then tranSalesDetailI.Quantity else 0 end)) As SalesReturnQuantity, " & _
                              "         Sum((case when tranSalesDetailI.IsReturnItem = 0 then tranSalesDetailI.Quantity else 0 end)) - Sum((case when tranSalesDetailI.IsReturnItem = 1 then tranSalesDetailI.Quantity else 0 end)) As AvailableQuantity  " & _
                              "FROM     transalesdetailI " & _
                              "         LEFT JOIN tranSalesHeaderI ON tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code " & _
                              "         INNER JOIN mstCustomer ON mstCustomer.Code= tranSalesHeaderI.CustomerCode " & _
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
                              "         AND tranSalesHeaderI.CompanyCode = " & ObjInfoCtl.CompanyCode & " ")
                If txtCustomer.Tag <> 0 Then
                    strSQL.Append(" And transalesHeaderI.CustomerCode = " & txtCustomer.Tag)
                End If
                strSQL.Append("GROUP BY " & strGroupBy & ".Name ")

            End If

            strSQL.Append(" ) As FinalSource Group By FinalSource.ItemName")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            dgStockData.RowCount = 0
            dgStockData.Rows.Clear()

            'Dim dblTotalQuantity As Double


            If dtbReportData.Rows.Count > 0 Then

                dblTotalSalesQuantity = Math.Round((From p As DataRow In dtbReportData.Rows _
                                                                       Select CType(p("SalesQuantity"), Double)).Sum(), 0)


                dblTotalSalesReturnQuantity = Math.Round((From p As DataRow In dtbReportData.Rows _
                                                                       Select CType(p("SalesReturnQuantity"), Double)).Sum(), 0)

                dblTotalAvailableQuantity = Math.Round((From p As DataRow In dtbReportData.Rows _
                                                                       Select CType(p("AvailableQuantity"), Double)).Sum(), 0)

                dgStockData.Rows.Add(dtbReportData.Rows.Count)

                For IntLoop As Integer = 0 To dgStockData.Rows.Count - 1
                    dgStockData.Item(GRID_COLUMN_SR_NO, IntLoop).Value = IntLoop + 1
                    dgStockData.Item(GRID_COLUMN_ITEMNAME, IntLoop).Value = dtbReportData.Rows(IntLoop)("ItemName")
                    'dgStockData.Item(GRID_COLUMN_CUSTOMERNAME, IntLoop).Value = dtbReportData.Rows(IntLoop)("CustomerName")
                    dgStockData.Item(GRID_COLUMN_SALESQUANTITY, IntLoop).Value = dtbReportData.Rows(IntLoop)("SalesQuantity")
                    dgStockData.Item(GRID_COLUMN_SALESRETURNQUANTITY, IntLoop).Value = dtbReportData.Rows(IntLoop)("SalesReturnQuantity")
                    dgStockData.Item(GRID_COLUMN_AVILABILEQUANTITY, IntLoop).Value = dtbReportData.Rows(IntLoop)("AvailableQuantity")
                Next

            End If

            dgSummary.Columns(GRID_COLUMN_SALESQUANTITY).HeaderText = Format(Math.Round(dblTotalSalesQuantity, 0), "#0")
            dgSummary.Columns(GRID_COLUMN_SALESRETURNQUANTITY).HeaderText = Format(Math.Round(dblTotalSalesReturnQuantity, 0), "#0")
            dgSummary.Columns(GRID_COLUMN_AVILABILEQUANTITY).HeaderText = Format(Math.Round(dblTotalAvailableQuantity, 0), "#0")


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


#Region " Customer Keyup Event "
    Private Sub txtCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomer.KeyUp
        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl.dtTable = ObjInfoCtl.dtbCustomerHelp


        SearchControl.HelpField = "CustomerName"


        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = txtCustomer.Text
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Customer Help"
    End Sub
#End Region

   

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        txtCustomer.Text = r(1)
        txtCustomer.Tag = r(0)

        dtpFromDate.Focus()
        pnlHelpGrid.Visible = False

        Call GetStockData()

    End Sub
#End Region
#Region " Help button Close "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click


        txtCustomer.Tag = 0
        txtCustomer.Text = ""

        Call GetStockData()


        pnlHelpGrid.Visible = False
    End Sub

#End Region

#Region " Print "


    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Try
            If dtbReportData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_CUSTOMERWISE_ITEMMOVEMENT.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_CUSTOMERWISE_ITEMMOVEMENT.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_CUSTOMERWISE_ITEMMOVEMENT.rdlc"
                End If

                Dim p As ReportParameter() = New ReportParameter(3) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text))
                p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))
                p(3) = New ReportParameter("CustomerName", txtCustomer.Text)

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_BUSINESS_CUSTOMERWISE_ITEMMOVEMENT", dtbReportData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region
End Class