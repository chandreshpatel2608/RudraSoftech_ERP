#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmPurchaseReturnRegister
    Inherits frmParent

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        If cmbReportType.SelectedIndex = CONST_REPORTTYPE_DETAIL Then 'Detail
            Call GetReportData()
        Else 'Summary
            Call GetSummaryReportData()
        End If

        'Call ResetControl()

        'Call ResetControl()

    End Sub

#End Region

#Region " Report Data "

    Private Sub GetReportData()

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try

            strSQL = "select	tranPurchaseReturnHeader.Code As Code, " & _
                     "          tranPurchaseReturnHeader.DocumentNoPrefix+''+tranPurchaseReturnHeader.DocumentNo+''+tranPurchaseReturnHeader.DocumentNoSufix As DocumentNo, " & _
                     "          tranPurchaseReturnHeader.DocumentDate, " & _
                     "          tranPurchaseReturnDetail.Quantity, " & _
                     "          tranPurchaseReturnDetail.Rate, " & _
                     "          tranPurchaseReturnHeader.GrossAmount, " & _
                     "          tranPurchaseReturnHeader.TotalVATAmount, " & _
                     "          tranPurchaseReturnHeader.TotalAddVATAmount, " & _
                     "          tranPurchaseReturnHeader.TotalCSTAmount, " & _
                     "          tranPurchaseReturnHeader.DiscountAmount, " & _
                     "          tranPurchaseReturnHeader.NetAmount, " & _
                     "          ISNULL(mstTagItem.Name,'') As ItemName,  " & _
                     "          ISNULL(mstSize.Name,'') As SizeName,  " & _
                     "          ISNULL(mstSupplier.Name,'') As SupplierName,  " & _
                     "          ISNULL(mstCity.Name,'') As CityName,  " & _
                     "          ISNULL(mstSupplier.PhoneNo,'') As PhoneNo,  " & _
                     "          ISNULL(mstSupplier.MobileNo,'') As MobileNo  " & _
                     "FROM      tranPurchaseReturnHeader " & _
                     "          LEFT JOIN tranPurchaseReturnDetail ON tranPurchaseReturnHeader.Code=tranPurchaseReturnDetail.HeaderCode  " & _
                     "          LEFT JOIN mstTagItem ON tranPurchaseReturnDetail.TagItemCode = mstTagItem.Code  " & _
                     "          LEFT JOIN mstSize On mstTagItem.SizeCode = mstSize.Code  " & _
                     "          LEFT JOIN mstSupplier ON tranPurchaseReturnHeader.SupplierCode = mstSupplier.Code  " & _
                     "          LEFT JOIN mstCity ON mstSupplier.CityCode = mstCity.Code " & _
                     "WHERE     tranPurchaseReturnHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL = strSQL & " And tranPurchaseReturnHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_RETURN
            Else
                strSQL = strSQL & " And tranPurchaseReturnHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_RETURN_ILLEGAL
            End If

            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND tranPurchaseReturnHeader.CompanyCode = " & txtCompany.Tag
            End If

            If txtSupplier.Tag <> 0 Then
                strSQL = strSQL & " AND tranPurchaseReturnHeader.SupplierCode = " & txtSupplier.Tag
            End If

            strSQL = strSQL & " Order By tranPurchaseReturnHeader.DocumentDate, " & _
                              "          tranPurchaseReturnHeader.DocumentNo "

            dtbDetail = OReportData.OpenRecordSet(strSQL)
            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_PURCHASE_RETURN.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_PURCHASE_RETURN.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_PURCHASE_RETURN.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(3) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Purchase Return Register ")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))
                    p(3) = New ReportParameter("ReportType", "Detail")

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PURCHASE_RETURN_REGISTER1", dtbDetail))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()

                Else
                    Call MsgBox("No Data Found...!!!")
                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub GetSummaryReportData()

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try

            strSQL = "select	tranPurchaseReturnHeader.Code As Code, " & _
                     "          tranPurchaseReturnHeader.DocumentNoPrefix+''+tranPurchaseReturnHeader.DocumentNo+''+tranPurchaseReturnHeader.DocumentNoSufix As DocumentNo, " & _
                     "          tranPurchaseReturnHeader.DocumentDate, " & _
                     "          tranPurchaseReturnDetail.Quantity, " & _
                     "          tranPurchaseReturnDetail.Rate, " & _
                     "          tranPurchaseReturnHeader.GrossAmount, " & _
                     "          tranPurchaseReturnHeader.TotalVATAmount, " & _
                     "          tranPurchaseReturnHeader.TotalAddVATAmount, " & _
                     "          tranPurchaseReturnHeader.TotalCSTAmount, " & _
                     "          tranPurchaseReturnHeader.DiscountAmount, " & _
                     "          tranPurchaseReturnHeader.NetAmount, " & _
                     "          ISNULL(mstTagItem.Name,'') As ItemName,  " & _
                     "          ISNULL(mstSize.Name,'') As SizeName,  " & _
                     "          ISNULL(mstSupplier.Name,'') As SupplierName,  " & _
                     "          ISNULL(mstCity.Name,'') As CityName,  " & _
                     "          ISNULL(mstSupplier.PhoneNo,'') As PhoneNo,  " & _
                     "          ISNULL(mstSupplier.MobileNo,'') As MobileNo  " & _
                     "FROM      tranPurchaseReturnHeader " & _
                     "          LEFT JOIN tranPurchaseReturnDetail ON tranPurchaseReturnHeader.Code=tranPurchaseReturnDetail.HeaderCode  " & _
                     "          LEFT JOIN mstTagItem ON tranPurchaseReturnDetail.TagItemCode = mstTagItem.Code  " & _
                     "          LEFT JOIN mstSize On mstTagItem.SizeCode = mstSize.Code  " & _
                     "          LEFT JOIN mstSupplier ON tranPurchaseReturnHeader.SupplierCode = mstSupplier.Code  " & _
                     "          LEFT JOIN mstCity ON mstSupplier.CityCode = mstCity.Code " & _
                     "WHERE     tranPurchaseReturnHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL = strSQL & " And tranPurchaseReturnHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_RETURN
            Else
                strSQL = strSQL & " And tranPurchaseReturnHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_RETURN_ILLEGAL
            End If

            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND tranPurchaseReturnHeader.CompanyCode = " & txtCompany.Tag
            End If

            If txtSupplier.Tag <> 0 Then
                strSQL = strSQL & " AND tranPurchaseReturnHeader.SupplierCode = " & txtSupplier.Tag
            End If

            strSQL = strSQL & " Order By tranPurchaseReturnHeader.DocumentDate, " & _
                              "          tranPurchaseReturnHeader.DocumentNo "

            dtbDetail = OReportData.OpenRecordSet(strSQL)
            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_PURCHASERETURN_SUMMARY.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_PURCHASERETURN_SUMMARY.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_PURCHASERETURN_SUMMARY.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Purchase Return Register-Summary ")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))
                    'p(3) = New ReportParameter("ReportType", "Detail")

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PURCHASE_RETURN_REGISTER1", dtbDetail))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()

                Else
                    Call MsgBox("No Data Found...!!!")
                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Private Variables And Constants "

    Dim oCompanyData As New Business.Company
    Dim OSupplierData As New Business.Supplier

    Dim dtbCompany As New DataTable
    Dim dtbSupplier As New DataTable

    Dim bolSupplierHelp As Boolean = False
    Dim bolCompanyHelp As Boolean = False

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbSupplier = OSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

            Call ResetControl()
            btnSupplierHelp.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")


            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            txtSupplier.Tag = 0
            txtSupplier.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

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

#Region " Supplier and Compaly Help Button Click "

    Private Sub btnSupplierHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSupplierHelp.Click
        If dtbSupplier.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolSupplierHelp = True
            bolCompanyHelp = False

            SearchControl.dtTable = dtbSupplier
            SearchControl.HelpField = "SupplierName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"

        Else
            Call MsgBox("No Records Found for Supplier...!!!")
            Exit Sub
        End If

    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolSupplierHelp = False
            bolCompanyHelp = True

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

#Region " Help Close Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        SearchControl.Visible = False
    End Sub

#End Region

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then
            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)

            btnSupplierHelp.Focus()
        Else
            txtSupplier.Text = r(1)
            txtSupplier.Tag = r(0)

            dtpFromDate.Focus()

        End If

        pnlHelpGrid.Visible = False

    End Sub
#End Region


End Class