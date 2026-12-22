#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSlowMovingItem

    Inherits frmParent

#Region " Private Properties & Objects"

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            Call ResetControl()


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .txtNoOfItems.Text = 10

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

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
            Me.Panel1.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        picWaiting.Visible = True
        StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
        Me.Refresh()

        Dim dtb As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try


            strSQL = "SELECT    Top " & Val(txtNoOfItems.Text) & " A.Code, " & _
                      "         A.Name, " & _
                      "         A.Symbol, " & _
                      "         ISNULL(SUM(A.TotalSell),0) As TotalSell " & _
                      "FROM     ( " & _
                      "         SELECT  mstItem.Code, " & _
                      "                 mstItem.Name, " & _
                      "                 SUM(transalesdetail.Quantity)  As TotalSell, " & _
                      "                 mstUOm.Symbol " & _
                      "         FROM    transalesdetail " & _
                      "                 LEFT JOIN mstTagItem On tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                      "                 LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                      "                 LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                      "                 LEFT JOIN mstUOM ON mstItemCategory.UOMCode = mstUOM.Code " & _
                      "                 LEFT JOIN tranSalesHeader ON tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                      "                 LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code  " & _
                      "         WHERE   transalesdetail.IsReturnItem = 0  AND "

            'Abhishek
            'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            '    strSQL = strSQL & " tranSalesHeader.VoucherTypeCode <> " & CONST_VOUCHERTYPE_SALES_CHALLAN & " AND "
            'Else
            '    strSQL = strSQL & " tranSalesHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_SALES_CHALLAN & " AND "
            'End If

            strSQL = strSQL & " tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                      "         GROUP BY mstItem.Code, mstItem.Name, mstuom.Symbol " & _
                      "         UNION ALL " & _
                      "         SELECT  mstItem.Code, " & _
                      "                 mstItem.Name, " & _
                      "                 SUM(transalesdetail.Quantity) * -1 As TotalSell, " & _
                      "                 mstUOm.Symbol " & _
                      "         FROM    transalesdetail " & _
                      "                 LEFT JOIN mstTagItem On tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                      "                 LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                      "                 LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                      "                 LEFT JOIN mstUOM ON mstItemCategory.UOMCode = mstUOM.Code " & _
                      "                 LEFT JOIN tranSalesHeader ON tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                      "                 LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                      "         WHERE   IsReturnItem = 1 AND "

            'Abhishek
            'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            '    strSQL = strSQL & " tranSalesHeader.VoucherTypeCode <> " & CONST_VOUCHERTYPE_SALES_CHALLAN & " AND "
            'Else
            '    strSQL = strSQL & " tranSalesHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_SALES_CHALLAN & " AND "
            'End If

            strSQL = strSQL & " tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                      "         GROUP BY mstItem.Code, mstItem.Name, mstuom.Symbol " & _
                      "         ) AS A " & _
                      "GROUP BY A.Code, A.Name, A.SYmbol " & _
                      "HAVING ISNULL(SUM(A.TotalSell),0) <> 0 " & _
                      "ORDER BY SUM(A.TotalSell) ASC"

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then
                If dtb.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_SLOW_MOVING_ITEMS.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SLOW_MOVING_ITEMS.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SLOW_MOVING_ITEMS.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_FAST_MOVING_ITEMS", dtb))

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

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

End Class