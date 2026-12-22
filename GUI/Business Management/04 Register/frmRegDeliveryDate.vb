#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRegDeliveryDate

    Inherits frmParent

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

            cmbReportType.SelectedIndex = CONST_REPORTTYPE_DETAIL

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Help Button Click "
    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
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

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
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

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        picWaiting.Visible = True
        StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
        Me.Refresh()

        Dim dtb As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String


        Try

            strSQL = "SELECT	tranSalesHeader.DocumentDate, " & _
                     "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                     "          ISNULL(mstCustomer.Name,tranSalesHeader.CustomerName) As CustomerName, " & _
                     "          ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, "

            If cmbReportType.SelectedIndex = CONST_REPORTTYPE_DETAIL Then
                strSQL = strSQL & " ISNULL(mstItem.Name,'') As ItemName, "
            Else
                strSQL = strSQL & " '' As ItemName, "
            End If

            strSQL = strSQL & "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                              "          tranSalesHeader.DeliveryDateTime " & _
                              "FROM      transalesheader " & _
                              "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                              "          LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code "

            If cmbReportType.SelectedIndex = CONST_REPORTTYPE_DETAIL Then
                strSQL = strSQL & " LEFT JOIN tranSalesDetail ON tranSalesHeader.Code = tranSalesDetail.HeaderCode And tranSalesDetail.IsReturnItem = 0 " & _
                                  " LEFT JOIN mstItem ON tranSalesDetail.ItemCode = mstItem.Code " & _
                                  " WHERE tranSalesDetail.Delivered = " & CONST_NO & " AND " & _
                                  "       transalesheader.DeliverydateTime BETWEEN '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                                  "       AND ((" & txtCompany.Tag & " = 0 AND 1=1) OR (" & txtCompany.Tag & " <> 0 AND tranSalesHeader.CompanyCode = " & txtCompany.Tag & ")) "
            Else
                strSQL = strSQL & "WHERE transalesheader.DeliverydateTime BETWEEN '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                              "      AND ((" & txtCompany.Tag & " = 0 AND 1=1) OR (" & txtCompany.Tag & " <> 0 AND tranSalesHeader.CompanyCode = " & txtCompany.Tag & ")) "

            End If



            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                strSQL = strSQL & " UNION ALL "

                strSQL = strSQL & "SELECT	tranSalesHeaderI.DocumentDate, " & _
                                 "          tranSalesHeaderI.DocumentNoPrefix+''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix As DocumentNo, " & _
                                 "          ISNULL(mstCustomer.Name,tranSalesHeaderI.CustomerName) As CustomerName, " & _
                                 "          ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, "

                If cmbReportType.SelectedIndex = CONST_REPORTTYPE_DETAIL Then
                    strSQL = strSQL & " ISNULL(mstItem.Name,'') As ItemName, "
                Else
                    strSQL = strSQL & " '' As ItemName, "
                End If

                strSQL = strSQL & "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                                  "          tranSalesHeaderI.DeliveryDateTime " & _
                                  "FROM      transalesheaderI " & _
                                  "          LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                                  "          LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code "

                If cmbReportType.SelectedIndex = CONST_REPORTTYPE_DETAIL Then
                    strSQL = strSQL & " LEFT JOIN tranSalesDetailI ON tranSalesHeaderI.Code = tranSalesDetailI.HeaderCode And tranSalesDetailI.IsReturnItem = 0 " & _
                                      " LEFT JOIN mstItem ON tranSalesDetailI.ItemCode = mstItem.Code " & _
                                      " WHERE tranSalesDetailI.Delivered = " & CONST_NO & " AND transalesheaderI.DeliverydateTime BETWEEN '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                                      "      AND ((" & txtCompany.Tag & " = 0 AND 1=1) OR (" & txtCompany.Tag & " <> 0 AND tranSalesHeaderI.CompanyCode = " & txtCompany.Tag & ")) "

                Else

                    strSQL = strSQL & "WHERE transalesheaderI.DeliverydateTime BETWEEN '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                                  "      AND ((" & txtCompany.Tag & " = 0 AND 1=1) OR (" & txtCompany.Tag & " <> 0 AND tranSalesHeaderI.CompanyCode = " & txtCompany.Tag & ")) "

                End If


            End If

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then

                If dtb.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_DELIVERYDATE.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_DELIVERYDATE.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_DELIVERYDATE.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REG_DELIVERYDATE", dtb))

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

End Class