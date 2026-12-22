#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRegOpeningStock

    Inherits frmParent
#Region " Private Properties & Methods "

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim btyEntryType As Byte
    Dim dtbCompany As DataTable
    Dim oCompanyData As New Business.Company

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            dtbCompany = oCompanyData.SelectAllRecord()
            Call ResetControl()

            cmbGroupBy.Focus()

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

            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .cmbGroupBy.SelectedIndex = 5
            .cmbReportType.SelectedIndex = 0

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

    Private Sub GetOpeningStockData()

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
                          "WHERE	mstTagItem.PurchaseCode = 0 AND " & _
                          "         mstTagItem.ProductionHeaderCode = 0 ")
            If txtCompany.Tag <> 0 Then
                strSQL.Append(" AND mstTagItem.CompanyCode = " & txtCompany.Tag)
            End If

            strSQL.Append(" AND mstTagItem.IsDeleted = 0 ")

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL.Append(" AND mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL)
            Else
                strSQL.Append(" AND mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_ILLEGAL)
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

            Call GetOpeningStockData()

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_OPENING_STOCK_REGISTER.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_OPENING_STOCK_REGISTER.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_OPENING_STOCK_REGISTER.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(3) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("GroupBy", cmbGroupBy.SelectedIndex)
                    p(2) = New ReportParameter("ShowDetail", cmbReportType.SelectedIndex)
                    p(3) = New ReportParameter("ReportName", Me.Text)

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

#Region " Help Button Click "
    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Item Category Help"

    End Sub
#End Region
#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtCompany.Text = r(1)
        txtCompany.Tag = r(0)

        cmbGroupBy.Focus()

        pnlHelpGrid.Visible = False

    End Sub
#End Region

End Class