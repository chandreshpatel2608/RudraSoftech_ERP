#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmAsOnDateStockLedger
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim dtbCompany As DataTable

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbCompany = oCompanyData.SelectAllRecord()

            Call ResetControl()

            dtpAsOnDate.Focus()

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
            .dtpAsOnDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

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
            Me.Panel1.BackColor = Drawing.Color.LightGray
            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown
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

#Region " Get Stock Data "

    Private Sub GetStockData()

        Try
            strSQL = New System.Text.StringBuilder


            strSQL.Append("SELECT   ISNULL(mstItemCategory.Name,'') As ItemCategoryName, " & _
                          "         ISNULL(mstBrand.Name,'') As BrandName,  " & _
                          "         ISNULL(mstDepartment.Name,'') as DepartmentName, " & _
                          "         ISNULL(mstStyle.Name,'') As StyleName,  " & _
                          "         ISNULL(mstPattern.Name,'') As PatternName,  " & _
                          "         ISNULL(mstSize.Name,'') As SizeName,  " & _
                          "         ISNULL(mstColor.Name,'') As ColorName,  " & _
                          "         ISNULL(mstDesignNo.Name,'') As DesignNo,  " & _
                          "         ISNULL(mstLotNo.Name,'') As LotNo,  " & _
                          "         mstTagItem.ShortName As ItemShortName,  " & _
                          "         mstTagItem.Name As ItemName,  " & _
                          "         mstTagItem.Quantity As PurchaseQuantity, " & _
                          "         ISNULL((SELECT SUM(tranPurchaseReturnDetail.Quantity) " & _
                          "                 FROM    tranPurchaseReturnDetail " & _
                          "                         LEFT JOIN tranPurchaseReturnHeader ON tranPurchaseReturnDetail.HeaderCode = tranPurchaseReturnheader.Code " & _
                          "                 WHERE   tranPurchaseReturnDetail.TagItemCode = mstTagItem.Code And " & _
                          "                         tranPurchaseReturnHeader.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' " & _
                          "         ),0)  As PurchaseReturnQuantity, " & _
                          "")


            strSQL.Append("         ISNULL((SELECT SUM((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Quantity ELSE  tranSalesDetail.Quantity*-1 END)) " & _
                          "                 FROM    tranSalesDetail " & _
                          "                         LEFT JOIN tranSalesHeader ON tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                          "                 WHERE   tranSalesDetail.TagItemCode = mstTagItem.Code And " & _
                          "                         tranSalesHeader.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' " & _
                          "         ),0)  + " & _
                          "         ISNULL((SELECT SUM((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Quantity ELSE  tranSalesDetailI.Quantity*-1 END)) " & _
                          "                 FROM    tranSalesDetailI " & _
                          "                         LEFT JOIN tranSalesHeaderI ON tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code " & _
                          "                 WHERE   tranSalesDetailI.TagItemCode = mstTagItem.Code And " & _
                          "                         tranSalesHeaderI.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' " & _
                          "         ),0)  As SaleQuantity,  ")

            strSQL.Append("         ISNULL((SELECT SUM(tranSalesReturnDetail.Quantity*-1) " & _
                          "                 FROM    tranSalesReturnDetail " & _
                          "                         LEFT JOIN tranSalesReturnHeader ON tranSalesReturnDetail.HeaderCode = tranSalesReturnHeader.Code " & _
                          "                 WHERE  tranSalesReturnDetail.TagItemCode = mstTagItem.Code And " & _
                          "                         tranSalesReturnHeader.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' " & _
                          "         ),0) + " & _
                          "         ISNULL((SELECT SUM(tranSalesReturnDetailI.Quantity*-1) " & _
                          "                 FROM    tranSalesReturnDetailI " & _
                          "                         LEFT JOIN tranSalesReturnHeaderI ON tranSalesReturnDetailI.HeaderCode = tranSalesReturnHeaderI.Code " & _
                          "                 WHERE  tranSalesReturnDetailI.TagItemCode = mstTagItem.Code And " & _
                          "                         tranSalesReturnHeaderI.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' " & _
                          "         ),0)   As SaleReturnQuantity,")


            strSQL.Append("         mstTagItem.PurchasePrice,  " & _
                          "         mstTagItem.PurchaseDate,  " & _
                          "         mstTagItem.TagPrice,  " & _
                          "         mstTagItem.ReferenceNo " & _
                          "FROM     mstTagItem " & _
                          "         LEFT JOIN mstItem ON mstTagItem.ItemCode = mstItem.Code  " & _
                          "         LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code  " & _
                          "         LEFT JOIN mstDepartment ON mstItem.DepartmentCode = mstDepartment.Code  " & _
                          "         LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code  " & _
                          "         LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code  " & _
                          "         LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code  " & _
                          "         LEFT JOIN mstUOM ON mstItemCategory.UOMCode = mstUOM.Code  " & _
                          "         LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code  " & _
                          "         LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                          "         LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code  " & _
                          "         LEFT JOIN mstLotNo ON mstTagItem.LotNoCode = mstLotNo.Code " & _
                          "WHERE	mstTagItem.CompanyCode = " & txtCompany.Tag & " AND " & _
                          "         mstTagItem.IsDeleted = 0 AND " & _
                          "         mstTagItem.PurchaseDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "'")

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL.Append(" AND mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL)
            Else
                strSQL.Append(" AND mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_ILLEGAL)
            End If

            If txtCompany.Tag <> 0 Then
                strSQL.Append(" AND mstTagItem.CompanyCode = " & txtCompany.Tag)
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

            Call GetStockData()

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_ASONDATE_STOCK_LEDGER.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_ASONDATE_STOCK_LEDGER.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_ASONDATE_STOCK_LEDGER.rdlc"
                    End If

                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_ASONDATE_STOCK_LEDGER.rdlc"

                    Dim p As ReportParameter() = New ReportParameter(1) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "As On Date Stock Ledger : " & Format(CDate(dtpAsOnDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_ASONDATE_STOCK_LEDGER", dtbReportData))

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

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click



        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Company Help"


    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click


        txtCompany.Tag = r(0)
        txtCompany.Text = r(1)

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region


End Class