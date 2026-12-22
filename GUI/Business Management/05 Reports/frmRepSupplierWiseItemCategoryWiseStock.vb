#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSupplierWiseItemCategoryWiseStock

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oItemCategoryData As New Business.ItemCategory
    Dim oItemCategoryEnt As New Entities.ItemCategory

    Dim oSupplierData As New Business.Supplier
    Dim oSupplierEnt As New Entities.Supplier

    Dim dtbItemCategory As DataTable
    Dim dtbSupplier As DataTable

    Dim bolItemCategoryHelp As Boolean = False
    Dim bolSupplierHelp As Boolean = False

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            dtbItemCategory = oItemCategoryData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSupplier = oSupplierData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControl()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .txtItemCategory.Tag = 0
            .txtItemCategory.Text = ""

            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""


            .picWaiting.Visible = False
            .StatusLabelInstruction.Text = ""

            Call SetEntryType(btyEntryType)

        End With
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
            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Print Button Click "
    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Dim objDBError As New Business.DBError
        Try

            picWaiting.Visible = True
            StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
            Me.Refresh()

            Call GetReportData()

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_SUPPLIERWISE_ITEMCATEGORYWISE_STOCK.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SUPPLIERWISE_ITEMCATEGORYWISE_STOCK.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SUPPLIERWISE_ITEMCATEGORYWISE_STOCK.rdlc"
                    End If



                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "Supplier Wise Item Category Wise Stock")
                    p(2) = New ReportParameter("ReportOptions", "")

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_STOCK_ANALYSIS", dtbReportData))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False
                StatusLabelInstruction.Text = ""
                Me.Refresh()

                Call ResetControl()

            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Get Report Data "
    Private Sub GetReportData()
        Try
            strSQL = New System.Text.StringBuilder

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

            If txtItemCategory.Tag > 0 Then
                strSQL.Append(" AND mstItem.ItemCategoryCode = " & txtItemCategory.Tag)
            End If

            If txtSupplier.Tag > 0 Then
                strSQL.Append(" AND mstTagItem.SupplierCode = " & txtSupplier.Tag)
            End If

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL.Append(" AND mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL)
            Else
                strSQL.Append(" AND mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_ILLEGAL)
            End If

            strSQL.Append(" ORDER BY mstSupplier.Name, mstItemCategory.Name")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Help Button Click "
    Private Sub btnSupplierGroupHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupplierGroupHelp.Click
        If dtbItemCategory.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemCategoryHelp = False
            bolSupplierHelp = True


            SearchControl.dtTable = dtbSupplier
            SearchControl.HelpField = "SupplierName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"

        Else
            Call MsgBox("No Records Found for Supplier...!!!")
            Exit Sub

        End If
    End Sub

    Private Sub btnItemCategoryHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnItemCategoryHelp.Click

        If dtbItemCategory.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolItemCategoryHelp = True
            bolSupplierHelp = False


            SearchControl.dtTable = dtbItemCategory
            SearchControl.HelpField = "ItemCategoryName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Item Category Help"

        Else
            Call MsgBox("No Records Found for Item Category...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolItemCategoryHelp Then

            txtItemCategory.Tag = r(0)
            txtItemCategory.Text = r(1)


        ElseIf bolSupplierHelp Then

            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)

            btnItemCategoryHelp.Focus()


        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region




End Class
