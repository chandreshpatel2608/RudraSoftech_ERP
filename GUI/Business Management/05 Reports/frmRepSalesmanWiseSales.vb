#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSalesmanWiseSales
    Inherits frmParent


#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim oSalesManData As New Business.SalesMan
    Dim oSalesManEnt As New Entities.Salesman
    Dim dtbSalesMan As New DataTable

    Dim bolCompanyHelp As Boolean
    Dim bolSalesManHelp As Boolean

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbSalesMan = oSalesManData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

            Call ResetControl()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
          

            .txtSalesman.Tag = 0
            .txtSalesman.Text = ""

            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .cmbReportType.SelectedIndex = 0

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

            strSQL = "SELECT    FINALSOURCE.Code, " & _
                     "          FINALSOURCE.DocumentDate, " & _
                     "          FINALSOURCE.DocumentNo, " & _
                     "          FINALSOURCE.SalesManCode, " & _
                     "          FINALSOURCE.SalesManShortName, " & _
                     "          FINALSOURCE.SalesManName, " & _
                     "          FINALSOURCE.CommissionPercentage, " & _
                     "          FINALSOURCE.ItemName, " & _
                     "          FINALSOURCE.Quantity, " & _
                     "          Round(Round(FINALSOURCE.Amount - (FINALSOURCE.Amount * FINALSOURCE.DiscountPercentage * 0.01),2),0) AS Amount, " & _
                     "          Round(Round(FINALSOURCE.CommissionAmount - (FINALSOURCE.CommissionAmount * FINALSOURCE.DiscountPercentage * 0.01) ,2),2) As CommissionAmount, " & _
                     "          Round(ROUND(FINALSOURCE.ItemCommission - (FINALSOURCE.ItemCommission * FINALSOURCE.DiscountPercentage * 0.01),2),2) As ItemCommission " & _
                     "FROM      ( " & _
                     "          SELECT	tranSalesHeader.Code, " & _
                     "                  tranSalesHeader.DocumentDate, " & _
                     "                  tranSalesHeader.DocumentNo, " & _
                     "                  tranSalesDetail.SalesManCode, " & _
                     "                  ISNULL(mstSalesMan.SalesManCode,'') As SalesManShortName, " & _
                     "                  ISNULL(mstSalesMan.Name,'') As SalesManName, " & _
                     "                  ISNULL(mstSalesMan.Commission,0) AS CommissionPercentage, " & _
                     "                  ISNULL(mstTagItem.Name,ISNULL(mstItem.Name,'')) As ItemName, " & _
                     "                  (CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Quantity ELSE tranSalesDetail.Quantity*-1 END) As Quantity, " & _
                     "                  (CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount*-1 END) As Amount, " & _
                     "                  ISNULL((CASE WHEN mstSalesMan.CommissionOn = 0 THEN  " & _
                     "                                  Round((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.ProfitAmount ELSE tranSalesDetail.ProfitAmount * -1 END) * mstSalesMan.Commission * 0.01,2)  " & _
                     "                              ELSE  " & _
                     "                                  Round((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount * -1 END) * mstSalesMan.Commission * 0.01,2)  " & _
                     "                  END),0) As CommissionAmount, " & _
                     "                  ISNULL((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN  " & _
                     "                                      tranSalesDetail.Quantity * ISNULL(mstTagItem.SalesManCommission,0)  " & _
                     "                               ELSE tranSalesDetail.Quantity*-1* ISNULL(mstTagItem.SalesManCommission,0)  " & _
                     "                          End) " & _
                     "                  ,0) As ItemCommission, " & _
                     "                  tranSalesHeader.DiscountPercentage " & _
                     "          FROM    tranSalesDetail " & _
                     "                  LEFT JOIN tranSalesHeader On tranSalesDetail.HeaderCode = tranSalesHeader.Code " & _
                     "                  LEFT JOIN mstSalesMan On tranSalesDetail.SalesManCode = mstSalesMan.Code " & _
                     "                  LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                     "                  LEFT JOIN mstTagItem On tranSalesDetail.TagItemCode = mstTagitem.Code " & _
                     "                  LEFT JOIN mstItem On tranSalesDetail.ItemCode = mstItem.Code " & _
                     "          WHERE   tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' AND " & _
                     "                  tranSalesHeader.CompanyCode = " & txtCompany.Tag & " "
            If txtSalesman.Tag <> 0 Then
                strSQL = strSQL & " AND tranSalesDetail.SalesManCode = " & txtSalesman.Tag
            End If

            strSQL = strSQL & " UNION  ALL " & _
                     "          SELECT	tranSalesHeaderI.Code, " & _
                     "                  tranSalesHeaderI.DocumentDate, " & _
                     "                  tranSalesHeaderI.DocumentNo, " & _
                     "                  tranSalesDetailI.SalesManCode, " & _
                     "                  ISNULL(mstSalesMan.SalesManCode,'') As SalesManShortName,  " & _
                     "                  ISNULL(mstSalesMan.Name,'') As SalesManName, " & _
                     "                  ISNULL(mstSalesMan.Commission,0) AS CommissionPercentage, " & _
                     "                  ISNULL(mstTagItem.Name,ISNULL(mstItem.Name,'')) As ItemName, " & _
                     "                  (CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Quantity ELSE tranSalesDetailI.Quantity*-1 END) As Quantity, " & _
                     "                  (CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Amount ELSE tranSalesDetailI.Amount*-1 END) As Amount, " & _
                     "                  ISNULL((CASE WHEN mstSalesMan.CommissionOn = 0 THEN  " & _
                     "                  Round((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.ProfitAmount ELSE tranSalesDetailI.ProfitAmount * -1 END) * mstSalesMan.Commission * 0.01,2)  " & _
                     "                          ELSE   " & _
                     "                              Round((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Amount ELSE tranSalesDetailI.Amount * -1 END) * mstSalesMan.Commission * 0.01,2)  " & _
                     "                  END),0) As CommissionAmount, " & _
                     "                  ISNULL((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN  " & _
                     "                                      tranSalesDetailI.Quantity * ISNULL(mstTagItem.SalesManCommission, 0) " & _
                     "                              ELSE tranSalesDetailI.Quantity*-1* ISNULL(mstTagItem.SalesManCommission,0)  " & _
                     "                  End),0) As ItemCommission, " & _
                     "                  tranSalesHeaderI.DiscountPercentage " & _
                     "          FROM	tranSalesDetailI  " & _
                     "                  LEFT JOIN tranSalesHeaderI On tranSalesDetailI.HeaderCode = tranSalesHeaderI.Code  " & _
                     "                  LEFT JOIN mstSalesMan On tranSalesDetailI.SalesManCode = mstSalesMan.Code " & _
                     "                  LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                     "                  LEFT JOIN mstTagItem On tranSalesDetailI.TagItemCode = mstTagitem.Code " & _
                     "                  LEFT JOIN mstItem On tranSalesDetailI.ItemCode = mstItem.Code " & _
                     "          WHERE   1 = " & btyEntryType & " AND " & _
                     "                  tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' AND " & _
                     "                  tranSalesHeaderI.CompanyCode = " & txtCompany.Tag & " "

            If txtSalesman.Tag <> 0 Then
                strSQL = strSQL & " AND tranSalesDetailI.SalesManCode = " & txtSalesman.Tag
            End If

            strSQL = strSQL & "          ) As FINALSOURCE " & _
                              "ORDER BY FINALSOURCE.SalesManShortName, FINALSOURCE.DocumentDate, FINALSOURCE.DocumentNo, FINALSOURCE.ItemName"

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then

                If dtb.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_SALESMANWISE_SALES.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SALESMANWISE_SALES.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SALESMANWISE_SALES.rdlc"
                        End If


                    Dim p As ReportParameter() = New ReportParameter(3) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))
                    p(3) = New ReportParameter("ReportType", CInt(cmbReportType.SelectedIndex))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_SALEMANWISE_SALES", dtb))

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

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then
            bolCompanyHelp = True
            bolSalesManHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbCompany

            SearchControl.HelpField = "CompanyName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Company Help"

        Else
            Call MsgBox("No Records Found for Company...!!!")
            Exit Sub
        End If

    End Sub


    Private Sub btnSalesmanHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalesmanHelp.Click

        If dtbSalesMan.Rows.Count > 0 Then
            bolCompanyHelp = False
            bolSalesManHelp = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbSalesMan


            SearchControl.HelpField = "SalesManName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Sales Man Help"

        Else
            Call MsgBox("No Records Found for Sales Man...!!!")
            Exit Sub
        End If

    End Sub

#End Region

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then
            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)

            btnSalesmanHelp.Focus()
        ElseIf bolSalesManHelp Then
            txtSalesman.Text = r(1)
            txtSalesman.Tag = r(0)

            dtpFromDate.Focus()
        End If

        pnlHelpGrid.Visible = False

    End Sub
#End Region

End Class