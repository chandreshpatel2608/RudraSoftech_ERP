#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmSalesRegister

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

            If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then

                strSQL = "SELECT     0 As Code, " & _
                          "          FinalSource.CompanyCode, " & _
                          "          FinalSource.CompanyName, " & _
                          "          FinalSource.DocumentNo, " & _
                          "          FinalSource.DocumentDate, " & _
                          "          FinalSource.CustomerName, " & _
                          "          FinalSource.SalesManCode, " & _
                          "          FinalSource.SalesManName, " & _
                          "          FinalSource.CityName, " & _
                          "          '' As ItemName, " & _
                          "          0 As Quantity, " & _
                          "          0 As TagPrice, " & _
                          "          0 As ItemRate, " & _
                          "          0 As ItemAmount, " & _
                          "          SUM(FinalSource.RoundOffAmount) As RoundOffAmount, " & _
                          "          SUM(FinalSource.GrossAmount) - SUM(FinalSource.SalesReturnAmount) As GrossAmount, " & _
                          "          SUM(FinalSource.DiscountAmount) As DiscountAmount, " & _
                          "          SUM(FinalSource.AdditionalCharges) As AdditionalCharges, " & _
                          "          SUM(FinalSource.FreightAmount) As FreightAmount, " & _
                          "          SUM(FinalSource.ReceivedAmount) As ReceivedAmount, " & _
                          "          SUM(FinalSource.ReceivedAmountCard) As ReceivedAmountCard, " & _
                          "          SUM(FinalSource.OutStandingAmount) As OutStandingAmount, " & _
                          "          SUM(FinalSource.NetAmount) NetAmount " & _
                          "FROM      ( " & _
                          "          SELECT  tranSalesHeader.CompanyCode As CompanyCode,  " & _
                          "                  ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                          "                  transalesheader.DocumentNoPrefix +''+transalesheader.DocumentNo+''+transalesheader.DocumentNoSufix AS DocumentNo, " & _
                          "                  transalesheader.DocumentDate, " & _
                          "                  transalesHeader.RoundOffAmount, " & _
                          "                  tranSalesHeader.GrossAmount, " & _
                          "                  tranSalesHeader.SalesReturnAmount, " & _
                          "                  tranSalesHeader.DiscountAmount, " & _
                          "                  tranSalesHeader.AdditionalCharges, " & _
                          "                  tranSalesHeader.FreightAmount As FreightAmount, " & _
                          "                  tranSalesHeader.ReceivedAmount, " & _
                          "                  tranSalesHeader.ReceivedAmountCard, " & _
                          "                  tranSalesHeader.OutStandingAmount, " & _
                          "                  tranSalesHeader.NetAmount,  " & _
                          "                  ISNULL(tranSalesHeader.CustomerName,'') As CustomerName, " & _
                          "                 ISNULL(mstCity.Name,'') As CityName, " & _
                          "                 ISNULL(mstSalesMan.SalesManCode,'') As SalesManCode, " & _
                          "                 ISNULL(mstSalesMan.Name,'') As SalesManName " & _
                          "          FROM    tranSalesHeader " & _
                          "                  LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                          "                  LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                          "                  LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                          "                  LEFT JOIN mstSalesMan ON tranSalesHeader.SalesManCode = mstSalesMan.Code " & _
                          "          WHERE   tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " AND  " & _
                          "                  tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

                If cmbSalesType.SelectedIndex <> 3 Then
                    strSQL = strSQL & " AND tranSalesHeader.SalesType = " & cmbSalesType.SelectedIndex & "  "
                End If

                If cmbInvoiceType.SelectedIndex <> 3 Then
                    strSQL = strSQL & " AND tranSalesHeader.InvoiceType = " & cmbInvoiceType.SelectedIndex
                End If

                If txtCompany.Tag <> 0 Then
                    strSQL = strSQL & " AND tranSalesHeader.CompanyCode = " & txtCompany.Tag
                End If

                strSQL = strSQL & " UNION ALL " & _
                                  " Select  tranSalesHeaderI.CompanyCode As CompanyCode, " & _
                                  "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                                  "         tranSalesHeaderI.DocumentNoPrefix +''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix AS DocumentNo, " & _
                                  "         tranSalesHeaderI.DocumentDate, " & _
                                  "         tranSalesHeaderI.RoundOffAmount, " & _
                                  "         tranSalesHeaderI.GrossAmount, " & _
                                  "         tranSalesHeaderI.SalesReturnAmount, " & _
                                  "         tranSalesHeaderI.DiscountAmount, " & _
                                  "         tranSalesHeaderI.AdditionalCharges, " & _
                                  "         tranSalesHeaderI.FreightAmount As FreightAmount, " & _
                                  "         tranSalesHeaderI.ReceivedAmount, " & _
                                  "         tranSalesHeaderI.ReceivedAmountCard, " & _
                                  "         tranSalesHeaderI.OutStandingAmount, " & _
                                  "         tranSalesHeaderI.NetAmount, " & _
                                  "         ISNULL(tranSalesHeaderI.CustomerName,'') As CustomerName, " & _
                                  "         ISNULL(mstCity.Name,'') As CityName, " & _
                                  "         ISNULL(mstSalesMan.SalesManCode,'') As SalesManCode, " & _
                                  "         ISNULL(mstSalesMan.Name,'') As SalesManName " & _
                                  " FROM    tranSalesHeaderI " & _
                                  "         LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                                  "         LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                                  "         LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code  " & _
                                  "         LEFT JOIN mstSalesMan ON tranSalesHeaderI.SalesManCode = mstSalesMan.Code " & _
                                  " WHERE   tranSalesHeaderI.YearCode = " & ObjInfoCtl.YearCode & " AND  " & _
                                  "         tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "'  "

                If cmbSalesType.SelectedIndex <> 3 Then
                    strSQL = strSQL & " AND tranSalesHeaderI.SalesType = " & cmbSalesType.SelectedIndex & "  "
                End If

                If cmbInvoiceType.SelectedIndex <> 3 Then
                    strSQL = strSQL & " AND tranSalesHeaderI.InvoiceType = " & cmbInvoiceType.SelectedIndex
                End If

                If txtCompany.Tag <> 0 Then
                    strSQL = strSQL & " AND tranSalesHeaderI.CompanyCode = " & txtCompany.Tag
                End If

                strSQL = strSQL & " And " & btyEntryType & " = " & CONST_ENTRYTYPE_ILLEGAL & "  " & _
                                  "      ) As FinalSource " & _
                                  "GROUP BY  FinalSource.CompanyCode, " & _
                                  "          FinalSource.CompanyName, " & _
                                  "          FinalSource.DocumentNo, " & _
                                  "          FinalSource.DocumentDate, " & _
                                  "          FinalSource.CustomerName, " & _
                                  "          FinalSource.CityName, " & _
                                  "          FinalSource.SalesManCode, " & _
                                  "          FinalSource.SalesManName " & _
                                  "ORDER BY FinalSource.DocumentDate, FinalSource.DocumentNo"


            Else


                strSQL = "SELECT    tranSalesHeader.Code As Code, " & _
                         "          tranSalesHeader.CompanyCode As CompanyCode,  " & _
                         "          ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                         "          transalesheader.DocumentNoPrefix +''+transalesheader.DocumentNo+''+transalesheader.DocumentNoSufix AS DocumentNo, " & _
                         "          transalesheader.DocumentDate, " & _
                         "          transalesHeader.RoundOffAmount, " & _
                         "          tranSalesHeader.DiscountAmount, " & _
                         "          tranSalesHeader.DiscountPercentage, " & _
                         "          tranSalesHeader.ReceivedAmount, " & _
                         "          tranSalesHeader.ReceivedAmountCard, " & _
                         "          tranSalesHeader.OutStandingAmount, " & _
                         "          tranSalesHeader.NetAmount,  " & _
                         "          ISNULL(tranSalesHeader.CustomerName,'') As CustomerName, " & _
                         "          ISNULL(mstCity.Name,'') As CityName, " & _
                         "          ISNULL(mstSalesMan.SalesManCode,'') As SalesManCode, " & _
                         "          ISNULL(mstSalesMan.Name,'') As SalesManName, " & _
                         "          ISNULL(mstTagItem.Barcode,'') As Barcode, " & _
                         "          ISNULL(mstTagItem.Name,mstItem.Name) As ItemName, " & _
                         "          ISNULL(mstSize.Name,'') As SizeName, " & _
                         "          ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                         "          ISNULL(mstColor.Name,'') As ColorName, " & _
                         "          ISNULL((Case when tranSalesDetail.IsReturnItem = 0 then tranSalesDetail.Quantity else tranSalesDetail.Quantity * -1 end), 0) As Quantity, " & _
                         "          ISNULL(mstTagItem.TagPrice, 0) As TagPrice, " & _
                         "          ISNULL(tranSalesDetail.NetRate, 0) As ItemRate, " & _
                         "          ISNULL((Case when tranSalesDetail.IsReturnItem = 0 then tranSalesDetail.Amount else tranSalesDetail.Amount * -1 end), 0) As ItemAmount " & _
                         "FROM      tranSalesHeader " & _
                         "          INNER JOIN tranSalesDetail ON tranSalesHeader.Code = tranSalesDetail.HeaderCode And tranSalesDetail.IsReturnItem = 0 " & _
                         "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                         "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                         "          LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                         "          LEFT JOIN mstItem ON tranSalesDetail.ItemCode = mstItem.Code " & _
                         "          LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                         "          LEFT JOIN mstSalesMan ON tranSalesHeader.SalesManCode = mstSalesMan.Code " & _
                         "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                         "          LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                         "          LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                         "WHERE     tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " AND  " & _
                         "          tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

                If cmbSalesType.SelectedIndex <> 3 Then
                    strSQL = strSQL & " AND tranSalesHeader.SalesType = " & cmbSalesType.SelectedIndex & "  "
                End If

                If cmbInvoiceType.SelectedIndex <> 3 Then
                    strSQL = strSQL & " AND tranSalesHeader.InvoiceType = " & cmbInvoiceType.SelectedIndex
                End If

                If txtCompany.Tag <> 0 Then
                    strSQL = strSQL & " AND tranSalesHeader.CompanyCode = " & txtCompany.Tag
                End If

                If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then

                    strSQL = strSQL & " UNION ALL " & _
                                      " Select  tranSalesHeaderI.Code As Code, " & _
                                      "         tranSalesHeaderI.CompanyCode As CompanyCode, " & _
                                      "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                                      "         tranSalesHeaderI.DocumentNoPrefix +''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix AS DocumentNo, " & _
                                      "         tranSalesHeaderI.DocumentDate, " & _
                                      "         tranSalesHeaderI.RoundOffAmount, " & _
                                      "         tranSalesHeaderI.DiscountAmount, " & _
                                      "          tranSalesHeaderI.DiscountPercentage, " & _
                                      "         tranSalesHeaderI.ReceivedAmount, " & _
                                      "         tranSalesHeaderI.ReceivedAmountCard, " & _
                                      "         tranSalesHeaderI.OutStandingAmount, " & _
                                      "         tranSalesHeaderI.NetAmount, " & _
                                      "         ISNULL(tranSalesHeaderI.CustomerName,'') As CustomerName, " & _
                                      "         ISNULL(mstCity.Name,'') As CityName, " & _
                                      "         ISNULL(mstSalesMan.SalesManCode,'') As SalesManCode, " & _
                                      "         ISNULL(mstSalesMan.Name,'') As SalesManName, " & _
                                      "          ISNULL(mstTagItem.Barcode,'') As Barcode, " & _
                                      "         ISNULL(mstTagItem.Name,mstItem.Name) As ItemName, " & _
                                      "          ISNULL(mstSize.Name,'') As SizeName, " & _
                                      "          ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                                      "          ISNULL(mstColor.Name,'') As ColorName, " & _
                                      "         ISNULL((Case when tranSalesDetailI.IsReturnItem = 0 then tranSalesDetailI.Quantity else tranSalesDetailI.Quantity * -1 end), 0) As Quantity, " & _
                                      "          ISNULL(mstTagItem.TagPrice, 0) As TagPrice, " & _
                                      "         ISNULL(tranSalesDetailI.NetRate, 0) As ItemRate, " & _
                                      "         ISNULL((Case when tranSalesDetailI.IsReturnItem = 0 then tranSalesDetailI.Amount else tranSalesDetailI.Amount * -1 end), 0) As ItemAmount " & _
                                      " FROM    tranSalesHeaderI " & _
                                      "         INNER JOIN tranSalesDetailI ON tranSalesHeaderI.Code = tranSalesDetailI.HeaderCode And tranSalesDetailI.IsReturnItem = 0 " & _
                                      "         LEFT JOIN mstTagItem ON tranSalesDetailI.TagItemCode = mstTagItem.Code " & _
                                      "          LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                                      "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                                      "         LEFT JOIN mstItem ON tranSalesDetailI.ItemCode = mstItem.Code " & _
                                      "         LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code  " & _
                                      "         LEFT JOIN mstSalesMan ON tranSalesHeaderI.SalesManCode = mstSalesMan.Code " & _
                                      "          LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                                      "          LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                                      "          LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                                      " WHERE   tranSalesHeaderI.YearCode = " & ObjInfoCtl.YearCode & " AND  " & _
                                      "         tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "'  "

                    If cmbSalesType.SelectedIndex <> 3 Then
                        strSQL = strSQL & " AND tranSalesHeaderI.SalesType = " & cmbSalesType.SelectedIndex & "  "
                    End If

                    If cmbInvoiceType.SelectedIndex <> 3 Then
                        strSQL = strSQL & " AND tranSalesHeaderI.InvoiceType = " & cmbInvoiceType.SelectedIndex
                    End If

                    If txtCompany.Tag <> 0 Then
                        strSQL = strSQL & " AND tranSalesHeaderI.CompanyCode = " & txtCompany.Tag
                    End If


                End If

            End If

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then

                If dtb.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_SALES.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_SALES.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_SALES.rdlc"
                        End If
                    Else
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_SALES_DETAIL.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_SALES_DETAIL.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_SALES_DETAIL.rdlc"
                        End If
                    End If

                    Dim p As ReportParameter() = New ReportParameter(4) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))
                    p(3) = New ReportParameter("ReportType", CStr(cmbReportType.SelectedIndex))
                    p(4) = New ReportParameter("OnlyDateTotal", CInt(IIf(chkDateWiseSummary.Checked, 1, 0)))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REG_SALES", dtb))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()

                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False
                StatusLabelInstruction.Text = ""
                Me.Refresh()


            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim dtbCompany As New DataTable

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()

            cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY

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
            .txtCompany.Tag = 0
            .txtCompany.Text = ""

            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            cmbInvoiceType.SelectedIndex = 3
            cmbSalesType.SelectedIndex = 3
            .cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        txtCompany.Tag = 0
        txtCompany.Text = ""

        btnCompanyHelp.Focus()
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then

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
