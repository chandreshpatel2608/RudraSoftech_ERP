#Region " Imports "

Imports Demo.Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmStockItemwise

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim myDataView As DataView

    Dim oItemData As New Business.Item
    Dim oItemEnt As New Entities.Item
    Dim dtbItem As DataTable

    Dim btyEntryType As Byte

#End Region

#Region " Constants For Grid "

    Const GRID_COLUMN_ITEM_NAME As Byte = 0
    Const GRID_COLUMN_PURCHASE As Byte = 1
    Const GRID_COLUMN_SALE As Byte = 2
    Const GRID_COLUMN_CLOSING As Byte = 3
    Const GRID_COLUMN_AVG_COST As Byte = 4
    Const GRID_COLUMN_AVG_MRP As Byte = 5
    Const GRID_COLUMN_COSTAMOUNT As Byte = 6
    Const GRID_COLUMN_MRPAMOUNT As Byte = 7

#End Region

#Region " Form Load "
    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbItem = oItemData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            Call ResetControl()
            GetStockData()
            txtItem.Focus()
            'For i As Integer = 0 To dgStockData.Rows.Count - 1
            '    For j As Integer = 0 To dgStockData.Columns.Count - 1
            '        If dgStockData.Rows(i).Cells(3).Value.ToString().Trim() <= 5 Then

            '            With dgStockData
            '                .Rows(i).Cells(j).Style.BackColor = Color.Gray
            '            End With

            '        End If
            '    Next
            'Next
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

            .txtItem.Tag = 0
            .txtItem.Text = ""


            .txtQuantity.Text = 0
            .cmbQuantityCheck.SelectedIndex = 2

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
            Me.pnlReportData.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown

            Me.grpMain.BackColor = Drawing.Color.RosyBrown
            Me.pnlReportData.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If

    End Sub
#End Region

#Region " Get Stock Data "

    Private Sub GetStockData()

        Dim strGroupBy As String = String.Empty
        Dim strSecondGroupBy As String = String.Empty

        Try

            strSQL = New System.Text.StringBuilder

            strSQL.Append("SELECT  ISNULL(mstItem.Name,'') As Name, " & _
                          "        ISNULL(SUM(mstTagItem.Quantity) - SUM(mstTagItem.PurchaseReturnQuantity),0) As PurchaseQty, " & _
                          "        ISNULL(SUM(mstTagItem.SaleQuantity) - SUM(mstTagItem.SalesReturnQuantity),0) As SaleQty, " & _
                          "        ISNULL(SUM(mstTagItem.CurrentStock),0) As ClosingQty, " & _
                          "        Round(ISNULL(AVG(mstTagItem.CostPrice),0),0)  As AverageCost, " & _
                          "        Round(ISNULL(AVG(mstTagItem.TagPrice),0),0)  As AverageMRP, " & _
                          "        Round(ISNULL(SUM(mstTagItem.CurrentStock),0) * Round(ISNULL(AVG(mstTagItem.CostPrice),0),0),0) As CostAmount, " & _
                          "       Round(ISNULL(SUM(mstTagItem.CurrentStock),0) * Round(ISNULL(AVG(mstTagItem.TagPrice),0),0),0) As MRPAmount " & _
                          "FROM     mstTagItem " & _
                          "         LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                          "WHERE    mstTagItem.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND mstTagItem.IsDeleted = 0 ")

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL.Append(" And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL)
            End If

            If txtItem.Tag <> 0 Then
                strSQL.Append(" And mstItem.Code = " & txtItem.Tag)
            End If


            strSQL.Append(" GROUP BY mstItem.Name ")
            strSQL.Append(" HAVING ISNULL(SUM(mstTagItem.CurrentStock),0) <> " & Val(txtQuantity.Text))
            'If txtQuantity.Text <> "" Then
            '    If cmbQuantityCheck.SelectedIndex = 0 Then 'less than
            '        strSQL.Append(" HAVING ISNULL(SUM(mstTagItem.CurrentStock),0) < " & Val(txtQuantity.Text))
            '    ElseIf cmbQuantityCheck.SelectedIndex = 1 Then ' Equal To
            '        strSQL.Append(" HAVING ISNULL(SUM(mstTagItem.CurrentStock),0) = " & Val(txtQuantity.Text))
            '    Else
            '        strSQL.Append(" HAVING ISNULL(SUM(mstTagItem.CurrentStock),0) > " & Val(txtQuantity.Text))
            '    End If
            'End If

            strSQL.Append(" ORDER BY mstItem.Name")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            myDataView = New DataView(dtbReportData)

            dgStockData.Columns(GRID_COLUMN_ITEM_NAME).DataPropertyName = dtbReportData.Columns("Name").ToString
            dgStockData.Columns(GRID_COLUMN_PURCHASE).DataPropertyName = dtbReportData.Columns("PurchaseQty").ToString
            dgStockData.Columns(GRID_COLUMN_SALE).DataPropertyName = dtbReportData.Columns("SaleQty").ToString
            dgStockData.Columns(GRID_COLUMN_CLOSING).DataPropertyName = dtbReportData.Columns("ClosingQty").ToString

            dgStockData.Columns(GRID_COLUMN_AVG_COST).DataPropertyName = dtbReportData.Columns("AverageCost").ToString
            dgStockData.Columns(GRID_COLUMN_AVG_MRP).DataPropertyName = dtbReportData.Columns("AverageMRP").ToString

            dgStockData.Columns(GRID_COLUMN_COSTAMOUNT).DataPropertyName = dtbReportData.Columns("CostAmount").ToString
            dgStockData.Columns(GRID_COLUMN_MRPAMOUNT).DataPropertyName = dtbReportData.Columns("MRPAmount").ToString

            dgStockData.DataSource = myDataView

            If dgStockData.Rows.Count > 0 Then
                dgStockData.Rows(0).Selected = False
            End If

            If dtbReportData.Rows.Count > 0 Then
                dgStockSummary.Columns(GRID_COLUMN_PURCHASE).HeaderText = (From p As DataRow In dtbReportData.Rows _
                                                                            Select CType(p("PurchaseQty"), Double)).Sum()

                dgStockSummary.Columns(GRID_COLUMN_SALE).HeaderText = (From p As DataRow In dtbReportData.Rows _
                                                                            Select CType(p("SaleQty"), Double)).Sum()

                dgStockSummary.Columns(GRID_COLUMN_CLOSING).HeaderText = (From p As DataRow In dtbReportData.Rows _
                                                                            Select CType(p("ClosingQty"), Double)).Sum()

                dgStockSummary.Columns(GRID_COLUMN_COSTAMOUNT).HeaderText = Format(Math.Round((From p As DataRow In dtbReportData.Rows _
                                                                          Select CType(p("CostAmount"), Double)).Sum(), 2), "#0.00")


                dgStockSummary.Columns(GRID_COLUMN_MRPAMOUNT).HeaderText = Format(Math.Round((From p As DataRow In dtbReportData.Rows _
                                                                          Select CType(p("MRPAmount"), Double)).Sum(), 2), "#0.00")

            Else
                dgStockSummary.Columns(GRID_COLUMN_PURCHASE).HeaderText = ""
                dgStockSummary.Columns(GRID_COLUMN_SALE).HeaderText = ""
                dgStockSummary.Columns(GRID_COLUMN_CLOSING).HeaderText = ""
                dgStockSummary.Columns(GRID_COLUMN_COSTAMOUNT).HeaderText = ""
                dgStockSummary.Columns(GRID_COLUMN_MRPAMOUNT).HeaderText = ""
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " TextBox Key Up Event "
    Private Sub txtBrand_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyUp
        If e.KeyCode <> Keys.Tab And txtItem.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbItem

            SearchControl.HelpField = "ItemName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtItem.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Item Help"

        End If
    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click


        txtItem.Tag = r(0)
        txtItem.Text = r(2)

        cmbQuantityCheck.Focus()

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Help Close "
    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


        txtItem.Tag = 0
        txtItem.Text = ""

        txtItem.Focus()


    End Sub

#End Region

#Region " Button Process Click "
    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        Call GetStockData()
    End Sub
#End Region

#Region " Print "
    Private Sub btnToolPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Try
            If dtbReportData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_BUSINESS_GENERAL_STOCK_ANALYSIS.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_BUSINESS_GENERAL_STOCK_ANALYSIS.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_BUSINESS_GENERAL_STOCK_ANALYSIS.rdlc"
                End If

                Dim p As ReportParameter() = New ReportParameter(1) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text))

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_BUSINESS_GENERAL_STOCK_ANALYSIS", dtbReportData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region


    Private Sub txtItem_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtItem.TextChanged
        If txtItem.Text = "" Then
            txtItem.Tag = 0
        End If
    End Sub

    Private Sub dgStockData_RowPostPaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs) Handles dgStockData.RowPostPaint
        If e.RowIndex < Me.dgStockData.RowCount - 1 Then
            Dim dgvRow As DataGridViewRow = Me.dgStockData.Rows(e.RowIndex)
            If CInt(dgvRow.Cells(3).Value.ToString) <= 5 Then
                dgvRow.DefaultCellStyle.BackColor = Color.FromArgb(236, 236, 255)
            End If

        End If 
    End Sub
End Class