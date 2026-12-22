#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmrptTransport
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oAgentData As New Business.Transport
    Dim oAgentEnt As New Entities.Transport

    Dim dtbAgent As DataTable


    Dim bolAgentHelp As Boolean = False

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder
    Dim btyEntryType As Byte
#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            dtbAgent = oAgentData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            Call ResetControl()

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

            .txtAgent.Tag = 0
            .txtAgent.Text = ""

            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .picWaiting.Visible = False
            .StatusLabelInstruction.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.pnlSelection.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlSelection.BackColor = Drawing.Color.RosyBrown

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
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "repTransportSales.rdlc"



                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "Transport Wise Sales")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_AGENTWISE_PURCHASE", dtbReportData))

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

            strSQL.Append("SELECT   ISNULL(mstTransport.Name,'')As AgentName, " & _
                          "         ISNULL(mstCustomer.Name,'')As SupplierName, " & _
                          "         (tranSalesHeader.DocumentNoPrefix+tranSalesHeader.DocumentNo+tranSalesHeader.DocumentNoSufix)As DocumentNo, " & _
                          "         tranSalesHeader.DocumentDate As DocumentDate, " & _
                          "         ISNULL(tranSalesHeader.LRNo,'') as ChallanNo,  " & _
                          "         ISNULL(tranSalesHeader.NetAmount,'') as NetAmount, " & _
                          "         ISNULL(tranSalesHeader.DocumentNo,'') as BillNo " & _
                          "         FROM     tranSalesHeader " & _
                          "         LEFT JOIN mstTransport ON tranSalesHeader.TransportCode = mstTransport.Code " & _
                          "         LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                          "WHERE    tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' ")

            'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            '    strSQL.Append(" And tranSalesHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_SALES_TAX)
            'Else
            '    strSQL.Append(" And tranSalesHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_ILLEGAL)
            'End If

            If txtAgent.Tag > 0 Then
                strSQL.Append(" AND mstTransport.Code = " & txtAgent.Tag & "  ")
            End If

            strSQL.Append("ORDER BY  mstTransport.Name, " & _
                          "         tranSalesHeader.DocumentDate")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Help Button Click "
    Private Sub btnAgentHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgentHelp.Click

        If dtbAgent.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolAgentHelp = True



            SearchControl.dtTable = dtbAgent
            SearchControl.HelpField = "TransportName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Transport Help"

        Else
            Call MsgBox("No Records Found for Supplier ...!!!")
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

        If bolAgentHelp Then

            txtAgent.Tag = r(0)
            txtAgent.Text = r(1)

        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region
End Class