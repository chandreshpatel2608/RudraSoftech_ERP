#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmSalesReturnRegister

    Inherits frmParent

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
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


            strSQL = "Select   tranSalesReturnHeader.Code As Code, " & _
                    "          tranSalesReturnHeader.CompanyCode As CompanyCode, " & _
                    "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                    "          tranSalesReturnHeader.DocumentNoPrefix +''+tranSalesReturnHeader.DocumentNo+''+tranSalesReturnHeader.DocumentNoSufix AS DocumentNo,  " & _
                    "          tranSalesReturnHeader.DocumentDate, " & _
                    "          tranSalesReturnHeader.NetAmount, " & _
                    "          ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                    "          ISNULL(mstCity.Name,'') As CityName, " & _
                    "          tranSalesReturnDetail.Quantity As Quantity,  " & _
                    "          tranSalesReturnDetail.Rate As Rate,  " & _
                    "          tranSalesReturnDetail.Amount As Amount,  " & _
                    "          ISNULL(mstTagItem.Name,'') As ItemName " & _
                    "FROM      tranSalesReturnHeader " & _
                    "          LEFT JOIN tranSalesReturnDetail On tranSalesReturnHeader.Code = tranSalesReturnDetail.HeaderCode " & _
                    "          LEFT JOIN mstTagItem ON tranSalesReturnDetail.TagItemCode = mstTagItem.Code " & _
                    "          LEFT JOIN mstCustomer ON tranSalesReturnHeader.CustomerCode = mstCustomer.Code " & _
                    "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                    "          LEFT JOIN mstCompany ON tranSalesReturnHeader.CompanyCode = mstCompany.Code " & _
                    "WHERE     tranSalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                    "          tranSalesReturnHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "'"

            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND tranSalesReturnHeader.CompanyCode = " & txtCompany.Tag
            End If

            strSQL = strSQL & " UNION ALL " & _
                              " SELECT   tranSalesReturnHeaderI.Code As Code, " & _
                              "          tranSalesReturnHeaderI.CompanyCode As CompanyCode, " & _
                              "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                              "          tranSalesReturnHeaderI.DocumentNoPrefix +''+tranSalesReturnHeaderI.DocumentNo+''+tranSalesReturnHeaderI.DocumentNoSufix AS DocumentNo,  " & _
                              "          tranSalesReturnHeaderI.DocumentDate, " & _
                              "          tranSalesReturnHeaderI.NetAmount, " & _
                              "          ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                              "          ISNULL(mstCity.Name,'') As CityName, " & _
                              "          tranSalesReturnDetailI.Quantity As Quantity,  " & _
                              "          tranSalesReturnDetailI.Rate As Rate,  " & _
                              "          tranSalesReturnDetailI.Amount As Amount,  " & _
                              "          ISNULL(mstTagItem.Name,'') As ItemName " & _
                              " FROM     tranSalesReturnHeaderI " & _
                              "          LEFT JOIN tranSalesReturnDetailI On tranSalesReturnHeaderI.Code = tranSalesReturnDetailI.HeaderCode " & _
                              "          LEFT JOIN mstTagItem ON tranSalesReturnDetailI.TagItemCode = mstTagItem.Code " & _
                              "          LEFT JOIN mstCustomer ON tranSalesReturnHeaderI.CustomerCode = mstCustomer.Code " & _
                              "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                              "          LEFT JOIN mstCompany ON tranSalesReturnHeaderI.CompanyCode = mstCompany.Code " & _
                              " WHERE    1 = " & btyEntryType & " AND " & _
                              "          tranSalesReturnHeaderI.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                              "          tranSalesReturnHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

            strSQL = strSQL & " UNION ALL " & _
                               " SELECT   tranSalesHeader.Code As Code, " & _
                               "          tranSalesHeader.CompanyCode As CompanyCode, " & _
                               "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                               "          tranSalesHeader.DocumentNoPrefix +''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix AS DocumentNo,  " & _
                               "          tranSalesHeader.DocumentDate, " & _
                               "          tranSalesHeader.NetAmount, " & _
                               "          ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                               "          ISNULL(mstCity.Name,'') As CityName, " & _
                               "          tranSalesDetail.Quantity As Quantity,  " & _
                               "          tranSalesDetail.NetRate As Rate,  " & _
                               "          tranSalesDetail.Amount As Amount,  " & _
                               "          ISNULL(mstTagItem.Name,'') As ItemName " & _
                               " FROM     tranSalesHeader " & _
                               "          INNER JOIN tranSalesDetail On tranSalesHeader.Code = tranSalesDetail.HeaderCode And tranSalesDetail.IsReturnItem = 1 " & _
                               "          LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                               "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                               "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                               "          LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                               " WHERE    tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                               "          tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

            strSQL = strSQL & " UNION ALL " & _
                               " SELECT   tranSalesHeaderI.Code As Code, " & _
                               "          tranSalesHeaderI.CompanyCode As CompanyCode, " & _
                               "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                               "          tranSalesHeaderI.DocumentNoPrefix +''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix AS DocumentNo,  " & _
                               "          tranSalesHeaderI.DocumentDate, " & _
                               "          tranSalesHeaderI.NetAmount, " & _
                               "          ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                               "          ISNULL(mstCity.Name,'') As CityName, " & _
                               "          tranSalesDetailI.Quantity As Quantity,  " & _
                               "          tranSalesDetailI.NetRate As Rate,  " & _
                               "          tranSalesDetailI.Amount As Amount,  " & _
                               "          ISNULL(mstTagItem.Name,'') As ItemName " & _
                               " FROM     tranSalesHeaderI " & _
                               "          INNER JOIN tranSalesDetailI On tranSalesHeaderI.Code = tranSalesDetailI.HeaderCode And tranSalesDetailI.IsReturnItem = 1 " & _
                               "          LEFT JOIN mstTagItem ON tranSalesDetailI.TagItemCode = mstTagItem.Code " & _
                               "          LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                               "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                               "          LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code " & _
                               " WHERE    1 = " & btyEntryType & " AND tranSalesHeaderI.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                               "          tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "


            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then
                If dtb.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_SALES_RETURN_SUMMARY.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_SALES_RETURN_SUMMARY.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_SALES_RETURN_SUMMARY.rdlc"
                        End If

                    End If

                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Sales Return Register")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REG_SALES", dtb))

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

#Region " Private Properties & Objects"

    Dim GujFont As System.Drawing.Font
    Dim EnglishFont As System.Drawing.Font

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            GujFont = New System.Drawing.Font("Tansen Gujarati 2", 18, FontStyle.Regular, GraphicsUnit.Pixel, 0)
            EnglishFont = New System.Drawing.Font("Verdana", 9, FontStyle.Bold, GraphicsUnit.Point, 0)


            dtbCompany = oCompanyData.SelectAllRecord()

            Call ResetControl()

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

        Catch ex As Exception
            MessageBox.Show(ex.Message)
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
            Me.Panel1.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        txtCompany.Tag = 0
        txtCompany.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            rdoEnglishSearch.Checked = True

            SearchControl.dtTable = dtbCompany
            SearchControl.HelpField = "CompanyName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(2).DefaultCellStyle.Font = GujFont
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Company Help"

        Else
            Call MsgBox("No Records Found for Company...!!!")
            Exit Sub
        End If

    End Sub


#End Region

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtCompany.Text = r(1)
        txtCompany.Tag = r(0)

        dtpFromDate.Focus()

        pnlHelpGrid.Visible = False

    End Sub
#End Region

End Class