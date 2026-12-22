#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmStockAnalysis

    Inherits frmParent

#Region " Private Properties & Methods "
    'manthan
    Dim oItemData As New Business.Item
    Dim OItemEnt As New Entities.Item

    Dim oItemCategoryData As New Business.ItemCategory
    Dim oItemCategoryEnt As New Entities.ItemCategory

    Dim oBrandData As New Business.Brand
    Dim oBrandEnt As New Entities.Brand

    Dim oDepartmentData As New Business.Department
    Dim oDepartmentEnt As New Entities.Department

    Dim oStyleData As New Business.Style
    Dim oStyleEnt As New Entities.Style

    Dim oPatternData As New Business.Pattern
    Dim oPatternEnt As New Entities.Pattern

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size

    Dim oColorData As New Business.Color
    Dim oColorEnt As New Entities.Color

    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo

    Dim oSupplierData As New Business.Supplier
    Dim oSupplierEnt As New Entities.Supplier

    'manthan
    Dim dtbItem As DataTable
    Dim dtbItemCategory As DataTable
    Dim dtbDepartment As DataTable
    Dim dtbBrand As DataTable
    Dim dtbStyle As DataTable
    Dim dtbPattern As DataTable
    Dim dtbSize As DataTable
    Dim dtbColor As DataTable
    Dim dtbSupplier As DataTable
    Dim dtbPurchaseBillNo As DataTable

    Dim dtbDesignNo As DataTable
    Dim dtbLotNo As DataTable

    'manthan
    Dim bolItem As Boolean = False
    Dim bolItemCategory As Boolean = False
    Dim bolDepartment As Boolean = False
    Dim bolBrand As Boolean = False
    Dim bolStyle As Boolean = False
    Dim bolPattern As Boolean = False
    Dim bolSize As Boolean = False
    Dim bolColor As Boolean = False
    Dim bolSupplier As Boolean = False
    Dim bolPurchaseBillNoHelp As Boolean = False

    Dim bolDesignNoHelp As Boolean = False
    Dim bolLotNoHelp As Boolean = False

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbBrand = oBrandData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbDepartment = oDepartmentData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbItem = oItemData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbItemCategory = oItemCategoryData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbPattern = oPatternData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbStyle = oStyleData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSupplier = oSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControl()

            btnItemCategoryHelp.Focus()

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

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .txtBrand.Tag = 0
            .txtBrand.Text = ""

            .txtColor.Tag = 0
            .txtColor.Text = ""

            .txtDepartment.Tag = 0
            .txtDepartment.Text = ""
            'manthan
            .txtItem.Tag = 0
            .txtItem.Text = ""

            .txtItemCategory.Tag = 0
            .txtItemCategory.Text = ""

            .txtPattern.Tag = 0
            .txtPattern.Text = ""

            .txtSize.Tag = 0
            .txtSize.Text = ""

            .txtStyle.Tag = 0
            .txtStyle.Text = ""

            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""

            .txtPurchaseBillNo.Tag = 0
            .txtPurchaseBillNo.Text = ""

            .txtDesignNo.Tag = 0
            .txtDesignNo.Text = ""

            .txtLotNo.Tag = 0
            .txtLotNo.Text = ""

            .cmbGroup1.SelectedIndex = 0
            .cmbGroup2.SelectedIndex = 0
            .cmbGroup3.SelectedIndex = 0

            .cmbReportType.SelectedIndex = CONST_REPORTTYPE_DETAIL

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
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

#Region " Get Stock Analysis Data "

    Private Sub GetStockAnalysisData()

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

            If txtDepartment.Tag > 0 Then
                strSQL.Append(" AND mstItem.DepartmentCode = " & txtDepartment.Tag)
            End If

            If txtBrand.Tag > 0 Then
                strSQL.Append(" AND mstItem.BrandCode = " & txtBrand.Tag)
            End If

            If txtStyle.Tag > 0 Then
                strSQL.Append(" AND mstItem.StyleCode = " & txtStyle.Tag)
            End If

            If txtPattern.Tag > 0 Then
                strSQL.Append(" AND mstItem.PatternCode = " & txtPattern.Tag)
            End If

            If txtSize.Tag > 0 Then
                strSQL.Append(" AND mstTagItem.SizeCode = " & txtSize.Tag)
            End If

            If txtColor.Tag > 0 Then
                strSQL.Append(" AND mstTagItem.ColorCode = " & txtColor.Tag)
            End If

            If txtDesignNo.Tag > 0 Then
                strSQL.Append(" AND mstTagItem.DesignCode = " & txtDesignNo.Tag)
            End If

            If txtLotNo.Tag > 0 Then
                strSQL.Append(" AND mstTagItem.LotNoCode = " & txtLotNo.Tag)
            End If

            If txtSupplier.Tag > 0 Then
                strSQL.Append(" AND mstTagItem.SupplierCode = " & txtSupplier.Tag)
            End If

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL.Append(" AND mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL)
            Else
                strSQL.Append(" AND mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_ILLEGAL)
            End If

            If txtPurchaseBillNo.Tag > 0 Then
                strSQL.Append(" AND mstTagItem.PurchaseCode = " & txtPurchaseBillNo.Tag)
            End If
            If txtItem.Tag > 0 Then
                strSQL.Append(" AND mstTagItem.ItemCode = " & txtItem.Tag)
            End If

            strSQL.Append(" ORDER BY mstTagItem.Code")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        Try

            picWaiting.Visible = True
            StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
            Me.Refresh()

            Call GetStockAnalysisData()

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_STOCK_ANALYSIS_ENGLISH.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_STOCK_ANALYSIS_ENGLISH.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_STOCK_ANALYSIS_ENGLISH.rdlc"
                    End If

                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_STOCK_ANALYSIS_ENGLISH.rdlc"

                    Dim p As ReportParameter() = New ReportParameter(5) {}

               
                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "Stock Analysis")
                    p(2) = New ReportParameter("Group1By", cmbGroup1.SelectedIndex)
                    p(3) = New ReportParameter("Group2By", cmbGroup2.SelectedIndex)
                    p(4) = New ReportParameter("Group3By", cmbGroup3.SelectedIndex)
                    p(5) = New ReportParameter("ReportType", cmbReportType.SelectedIndex)


                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_STOCK_ANALYSIS", dtbReportData))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False
                StatusLabelInstruction.Text = ""
                Me.Refresh()

                'Call ResetControl()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Help Button Click "

    Private Sub btnItemHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnItemHelp.Click

        If dtbItemCategory.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItem = True
            bolItemCategory = False
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbItem

            SearchControl.HelpField = "ItemName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Item  Help"

        Else
            Call MsgBox("No Records Found for Item ...!!!")
            Exit Sub

        End If

    End Sub
    Private Sub btnItemCategoryHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnItemCategoryHelp.Click

        If dtbItemCategory.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItem = False
            bolItemCategory = True
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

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

    Private Sub btnDepartmentHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDepartmentHelp.Click

        If dtbDepartment.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = True
            bolItem = False
            bolItemCategory = False
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbDepartment


            SearchControl.HelpField = "DepartmentName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Department Help"

        Else
            Call MsgBox("No Records Found for Department...!!!")
            Exit Sub

        End If

    End Sub


    Private Sub btnBrandHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBrandHelp.Click

        If dtbBrand.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = True
            bolColor = False
            bolDepartment = False
            bolItem = False
            bolItemCategory = False
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbBrand


            SearchControl.HelpField = "BrandName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Brand Help"

        Else
            Call MsgBox("No Records Found for Brand...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnColorHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnColorHelp.Click

        If dtbColor.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = True
            bolDepartment = False
            bolItem = False
            bolItemCategory = False
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbColor


            SearchControl.HelpField = "ColorName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Color Help"

        Else
            Call MsgBox("No Records Found for Color...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnPatternHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPatternHelp.Click

        If dtbPattern.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItemCategory = False
            bolItem = False
            bolPattern = True
            bolSize = False
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbPattern


            SearchControl.HelpField = "PatternName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Pattern Help"

        Else
            Call MsgBox("No Records Found for Pattern...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnSizeHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSizeHelp.Click

        If dtbSize.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItemCategory = False
            bolItem = False
            bolPattern = False
            bolSize = True
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbSize


            SearchControl.HelpField = "SizeName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Size Help"

        Else
            Call MsgBox("No Records Found for Size...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnStyleHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnStyleHelp.Click

        If dtbStyle.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItemCategory = False
            bolItem = False
            bolPattern = False
            bolSize = False
            bolStyle = True
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbStyle


            SearchControl.HelpField = "StyleName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Style Help"

        Else
            Call MsgBox("No Records Found for Style...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnDesignNoHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDesignNoHelp.Click

        If dtbDesignNo.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItemCategory = False
            bolItem = False
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = True
            bolLotNoHelp = False

            SearchControl.dtTable = dtbDesignNo


            SearchControl.HelpField = "DesignNoName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Design No Help"

        Else
            Call MsgBox("No Records Found for Design...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnLotNoHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLotNoHelp.Click

        If dtbLotNo.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItemCategory = False
            bolItem = False
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolSupplier = False
            bolPurchaseBillNoHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = True

            SearchControl.dtTable = dtbLotNo


            SearchControl.HelpField = "LotNoName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Lot No Help"

        Else
            Call MsgBox("No Records Found for Lot...!!!")
            Exit Sub

        End If

    End Sub


    Private Sub btnSupplierHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSupplierHelp.Click

        If dtbSupplier.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItemCategory = False
            bolItem = False
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolPurchaseBillNoHelp = False
            bolSupplier = True
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbSupplier


            SearchControl.HelpField = "SupplierName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"

        Else
            Call MsgBox("No Records Found for Supplier Help...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnPurchaseBillNoHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPurchaseBillNoHelp.Click

        Dim strSql As String

        strSql = "SELECT    tranPurchaseHeader.Code, " & _
                 "          tranPurchaseHeader.DocumentNoPrefix+''+tranPurchaseHeader.DocumentNo+''+tranPurchaseHeader.DocumentNoSufix As DocumentNo, " & _
                 "          tranPurchaseHeader.DocumentDate, " & _
                 "          tranPurchaseHeader.BillNo As SupplierBillNo, " & _
                 "          tranPurchaseHeader.ChallanNo, " & _
                 "          tranPurchaseHeader.NetAmount " & _
                 "FROM      tranPurchaseHeader " & _
                 "WHERE     tranPurchaseHeader.SupplierCode = " & txtSupplier.Tag & " AND "

        If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            strSql = strSql & " tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & " AND "
        Else
            strSql = strSql & " tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_ILLEGAL & " AND "
        End If

        strSql = strSql & " tranPurchaseHeader.YearCode = " & ObjInfoCtl.YearCode

        dtbPurchaseBillNo = OReportData.OpenRecordSet(strSql)

        If dtbPurchaseBillNo.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBrand = False
            bolColor = False
            bolDepartment = False
            bolItemCategory = False
            bolItem = False
            bolPattern = False
            bolSize = False
            bolStyle = False
            bolPurchaseBillNoHelp = True
            bolSupplier = False
            bolDesignNoHelp = False
            bolLotNoHelp = False

            SearchControl.dtTable = dtbPurchaseBillNo


            SearchControl.HelpField = "DocumentNo"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "PurchaseBill Help"

        Else
            Call MsgBox("No Records Found.Please Select Supplier First...!!!")
            Exit Sub
        End If

    End Sub


#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolBrand Then

            txtBrand.Tag = r(0)
            txtBrand.Text = r(1)

            btnDepartmentHelp.Focus()


        ElseIf bolColor Then

            txtColor.Tag = r(0)
            txtColor.Text = r(1)

            btnDesignNoHelp.Focus()

        ElseIf bolDepartment Then

            txtDepartment.Tag = r(0)
            txtDepartment.Text = r(1)

            btnStyleHelp.Focus()

        ElseIf bolItemCategory Then

            txtItemCategory.Tag = r(0)
            txtItemCategory.Text = r(1)

            btnBrandHelp.Focus()

        ElseIf bolPattern Then

            txtPattern.Tag = r(0)
            txtPattern.Text = r(1)

            btnSizeHelp.Focus()
        ElseIf bolSize Then

            txtSize.Tag = r(0)
            txtSize.Text = r(1)

            btnColorHelp.Focus()

        ElseIf bolDesignNoHelp Then

            txtDesignNo.Tag = r(0)
            txtDesignNo.Text = r(1)

            btnLotNoHelp.Focus()

        ElseIf bolLotNoHelp Then

            txtLotNo.Tag = r(0)
            txtLotNo.Text = r(1)

            btnSupplierHelp.Focus()
        ElseIf bolStyle Then

            txtStyle.Tag = r(0)
            txtStyle.Text = r(1)

            btnPatternHelp.Focus()
        ElseIf bolSupplier Then

            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)

            btnPurchaseBillNoHelp.Focus()

        ElseIf bolPurchaseBillNoHelp Then

            txtPurchaseBillNo.Tag = r(0)
            txtPurchaseBillNo.Text = r(1)

            btnItemHelp.Focus()
        ElseIf bolItem Then

            txtItem.Tag = r(0)
            txtItem.Text = r(1)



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

            btnBrandHelp.Focus()

        ElseIf bolColor Then
            txtColor.Tag = 0
            txtColor.Text = ""

            btnColorHelp.Focus()

        ElseIf bolDepartment Then
            txtDepartment.Tag = 0
            txtDepartment.Text = ""

            btnDepartmentHelp.Focus()

        ElseIf bolItem Then
            txtItem.Tag = 0
            txtItem.Text = ""

            btnItemHelp.Focus()

        ElseIf bolItemCategory Then
            txtItemCategory.Tag = 0
            txtItemCategory.Text = ""

            btnItemCategoryHelp.Focus()

        ElseIf bolPattern Then
            txtPattern.Tag = 0
            txtPattern.Text = ""

            btnPatternHelp.Focus()

        ElseIf bolSize Then
            txtSize.Tag = 0
            txtSize.Text = ""

            btnSizeHelp.Focus()

        ElseIf bolStyle Then
            txtStyle.Tag = 0
            txtStyle.Text = ""

            btnStyleHelp.Focus()

        ElseIf bolSupplier Then
            txtSupplier.Tag = 0
            txtSupplier.Text = ""

            btnSupplierHelp.Focus()

        End If

    End Sub

#End Region

End Class