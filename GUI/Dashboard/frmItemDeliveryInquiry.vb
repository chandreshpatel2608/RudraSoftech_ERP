#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Drawing.Imaging
Imports System.Drawing.Printing

Imports System.Collections.Generic
Imports System.Net

#End Region

Public Class frmItemDeliveryInquiry

    Inherits frmParent

#Region " Constants For Grid "

    Private Const Cons_Grid_Code As Byte = 0
    Private Const Cons_Grid_HeaderCode As Byte = 1
    Private Const Cons_Grid_Date As Byte = 2
    Private Const Cons_Grid_BillNo As Byte = 3
    Private Const Cons_Grid_CustomerName As Byte = 4
    Private Const Cons_Grid_MobileNo As Byte = 5
    Private Const Cons_Grid_ItemName As Byte = 6
    Private Const Cons_Grid_Quantity As Byte = 7
    Private Const Cons_Grid_Rate As Byte = 8
    Private Const Cons_Grid_Delivered As Byte = 9
    Private Const Cons_Grid_EntryType As Byte = 10

#End Region

#Region " Private Properties & Methods "
    Dim oGetRecordSet As New Business.GetRecordSet
    Dim dtbSalesData As New DataTable
    Dim strSql As String

    Dim OSalesDetailData As New Business.SalesDetail
    Dim OSalesDetailEnt As New Entities.SalesDetail

    Dim OSalesHeaderData As New Business.SalesHeader
    Dim OSalesHeaderEnt As New Entities.SalesHeader



    Dim myDataView As DataView
    Dim btyEntryType As Byte
    Dim bolFormLoad As Boolean = True

    Dim strMobileNo As String = String.Empty
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            Call ResetControl()
            bolFormLoad = False
            Call LoadDataInGrid()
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

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.Panel2.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
            If Not bolFormLoad Then
                Call LoadDataInGrid()
            End If



        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel2.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
            If Not bolFormLoad Then
                Call LoadDataInGrid()
            End If


        End If
    End Sub
#End Region

#Region " Reset Control "
    Private Sub ResetControl()
        With Me

            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = ObjInfoCtl.datYearEndDate

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub
#End Region

#Region " Load Data In Grid "

    Private Sub LoadDataInGrid()
        Try

            strSql = "SELECT    tranSalesDetail.Code AS Code, " & _
                     "          tranSalesHeader.Code AS HeaderCode, " & _
                     "          tranSalesHeader.DocumentDate AS DocumentDate, " & _
                     "          tranSalesHeader.DocumentNo As DocumentNo, " & _
                     "          tranSalesHeader.CustomerName As CustomerName, " & _
                     "          ISNULL(mstCustomer.MobileNo,'') As MobileNo, " & _
                     "          ISNULL(mstItem.Name,'') As ItemName, " & _
                     "          tranSalesDetail.Quantity As Quantity, " & _
                     "          tranSalesDetail.rate As NetRate, " & _
                     "          0 As Delivered, " & _
                     "          0 As EntryType " & _
                     "FROM      tranSalesDetail " & _
                     "          LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                     "          LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                     "          LEFT JOIN mstItem On tranSalesDetail.ItemCode = mstItem.Code " & _
                     "WHERE     tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' AND " & _
                     "          tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & "  " & _
                     "UNION ALL " & _
                     "SELECT    tranSalesDetailI.Code AS Code, " & _
                     "          tranSalesHeaderI.Code AS HeaderCode, " & _
                     "          tranSalesHeaderI.DocumentDate AS DocumentDate, " & _
                     "          tranSalesHeaderI.DocumentNo As DocumentNo, " & _
                     "          tranSalesHeaderI.CustomerName As CustomerName, " & _
                     "          ISNULL(mstCustomer.MobileNo,'') As MobileNo, " & _
                     "          ISNULL(mstItem.Name,'') As ItemName, " & _
                     "          tranSalesDetailI.Quantity As Quantity, " & _
                     "          tranSalesDetailI.NetRate As NetRate, " & _
                     "          0 As Delivered, " & _
                     "          1 As EntryType " & _
                     "FROM      tranSalesDetailI " & _
                     "          LEFT JOIN tranSalesHeaderI On tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code " & _
                     "          LEFT JOIN mstCustomer On tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                     "          LEFT JOIN mstItem On tranSalesDetailI.ItemCode = mstItem.Code " & _
                     "WHERE     1 = " & btyEntryType & " AND " & _
                     "          tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' AND " & _
                     "          tranSalesHeaderI.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranSalesDetailI.Delivered = " & CONST_NO

            dtbSalesData = oGetRecordSet.OpenRecordSet(strSql)


            myDataView = New DataView(dtbSalesData)

            dgSalesDetail.Columns(Cons_Grid_Code).DataPropertyName = dtbSalesData.Columns("Code").ToString
            dgSalesDetail.Columns(Cons_Grid_HeaderCode).DataPropertyName = dtbSalesData.Columns("HeaderCode").ToString
            dgSalesDetail.Columns(Cons_Grid_Date).DataPropertyName = dtbSalesData.Columns("DocumentDate").ToString
            dgSalesDetail.Columns(Cons_Grid_BillNo).DataPropertyName = dtbSalesData.Columns("DocumentNo").ToString
            dgSalesDetail.Columns(Cons_Grid_CustomerName).DataPropertyName = dtbSalesData.Columns("CustomerName").ToString
            dgSalesDetail.Columns(Cons_Grid_ItemName).DataPropertyName = dtbSalesData.Columns("ItemName").ToString
            dgSalesDetail.Columns(Cons_Grid_MobileNo).DataPropertyName = dtbSalesData.Columns("MobileNo").ToString
            dgSalesDetail.Columns(Cons_Grid_Quantity).DataPropertyName = dtbSalesData.Columns("Quantity").ToString
            dgSalesDetail.Columns(Cons_Grid_Rate).DataPropertyName = dtbSalesData.Columns("NetRate").ToString
            dgSalesDetail.Columns(Cons_Grid_Delivered).DataPropertyName = dtbSalesData.Columns("Delivered").ToString
            dgSalesDetail.Columns(Cons_Grid_EntryType).DataPropertyName = dtbSalesData.Columns("EntryType").ToString
            

            dgSalesDetail.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region
#Region " Button Exit Click "



    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Grid Events "

   
    Private Sub dgSalesDetail_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSalesDetail.CellContentClick

        If e.ColumnIndex = Cons_Grid_Delivered Then
            dgSalesDetail.EndEdit()
        End If

        
    End Sub

    Private Sub dgSalesDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSalesDetail.CellEndEdit
        Dim objDBError As New Business.DBError
        Try
            If dgSalesDetail.Item(Cons_Grid_EntryType, e.RowIndex).Value = CONST_ENTRYTYPE_LEGAL Then
                OSalesDetailEnt = OSalesDetailData.SelectSingleRecord(dgSalesDetail.Item(Cons_Grid_Code, e.RowIndex).Value)
                With OSalesDetailEnt
                    .Delivered = dgSalesDetail.Item(Cons_Grid_Delivered, e.RowIndex).Value
                End With

                objDBError = OSalesDetailData.UpdateRecord(OSalesDetailEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objDBError.ErrorDesc)
                End If

            Else
                OSalesDetailEnt = OSalesDetailData.SelectSingleRecordIllegal(dgSalesDetail.Item(Cons_Grid_Code, e.RowIndex).Value)
                With OSalesDetailEnt
                    .Delivered = dgSalesDetail.Item(Cons_Grid_Delivered, e.RowIndex).Value
                End With

                objDBError = OSalesDetailData.UpdateRecordIllegal(OSalesDetailEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objDBError.ErrorDesc)
                End If
            End If
            'strMobileNo = dgSalesDetail.Item(Cons_Grid_MobileNo, e.RowIndex).Value
            'If strMobileNo <> "" And ObjInfoCtl.SMSEnabled = CONST_YES Then
            '    If MsgBox("Do You Want To Send SMS ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
            '        Call SendItemDeliverySMS()
            '    End If
            'End If

            If MsgBox("Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                Call PrintSalesBill(dgSalesDetail.Item(Cons_Grid_HeaderCode, e.RowIndex).Value)
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub SendItemDeliverySMS()
        Dim OSMSData As New Business.SMSSettings
        Dim oSMSEnt As New Entities.SMSSettings
        Dim strSMSText As String
        Try

            oSMSEnt = OSMSData.SelectSingleRecord(SMSSettingFor.ItemDelivery)
            If oSMSEnt IsNot Nothing Then
                If oSMSEnt.Active = CONST_YES Then

                    strSMSText = oSMSEnt.SMSText.Trim

                    'strSMSText = strSMSText.Replace("<BillDate>", Format(dtpBillDate.Value, "dd-MM-yy"))
                    'strSMSText = strSMSText.Replace("<BillNo>", strDocumentNo)
                    'strSMSText = strSMSText.Replace("<BillType>", cmbSalesType.Text)
                    'strSMSText = strSMSText.Replace("<CustomerName>", txtCustomer.Text)
                    'strSMSText = strSMSText.Replace("<BillType>", cmbSalesType.Text)

                    If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
                        If Not ObjInfoCtl.SendSMSViaSIM(strMobileNo, strSMSText) Then
                            Call MsgBox("SMS Send Failed..")
                        End If
                    Else
                        If Not ObjInfoCtl.SendSMSViaInternet(strMobileNo, strSMSText, "Trans") Then

                        End If
                    End If

                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#Region " Date Values Change Event "

    Private Sub dtpFromDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not bolFormLoad Then
            Call LoadDataInGrid()
        End If
    End Sub
    Private Sub dtpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpToDate.Validating
        If Not bolFormLoad Then
            Call LoadDataInGrid()
        End If
    End Sub

#End Region

    Private Sub PrintSalesBill(ByVal intSelectedCode As Integer)

        Dim ShowViewer As New frmReportViewer

        Dim strCompanyAddress As String
        Dim strCompanyCity As String
        Dim strContactDetail As String
        Dim p As ReportParameter()
        Dim dtbReportData As New DataTable


        Try

            dtbReportData = OSalesHeaderData.PrintBill(intSelectedCode, CONST_ENTRYTYPE_ILLEGAL, ObjInfoCtl.ProcedureNameSalesBill)



            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String

                'Dim dviewTax As New DataView(dtbTaxRate)


                strCompanyName = dtbReportData(0)("CompanyName")

                p = New ReportParameter(7) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)
                p(1) = New ReportParameter("BillType", "")
                p(2) = New ReportParameter("OrigionalDuplicate", "Original")
                p(3) = New ReportParameter("InvoiceType", "")
                p(4) = New ReportParameter("TotalProfitCode", 0)

                strCompanyAddress = dtbReportData(0)("CompanyAddress1") & dtbReportData(0)("CompanyAddress2")
                strCompanyCity = dtbReportData(0)("CompanyCity")
                strContactDetail = dtbReportData(0)("CompanyPhoneNo") & " " & dtbReportData(0)("CompanyMobileNo")

                p(5) = New ReportParameter("Address", strCompanyAddress)
                p(6) = New ReportParameter("City", strCompanyCity)
                p(7) = New ReportParameter("ContactDetail", strContactDetail)


                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")) Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & dtbReportData(0)("SalesBillFileName")
                End If

                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & dtbReportData(0)("SalesBillFileName")

                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))
                ShowViewer.Show()

                ' End If

            End If
           

        Catch ex As Exception

            Call MsgBox(ex.Message)


        End Try
    End Sub

End Class