#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSupplierWiseProfit
    Inherits frmParent
#Region " Private Properties & Objects"


    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim oSupplierData As New Business.Supplier
    Dim oSupplierEnt As New Entities.Supplier
    Dim dtbSupplier As New DataTable

    Dim oGetRecordDat As New Business.GetRecordSet
    Dim dtbPurchaseBill As New DataTable
    Dim strSql As String

    Dim bolCompanyHelp As Boolean = False
    Dim bolSupplierHelp As Boolean = False
    Dim bolPurchaseBillHelp As Boolean = False

    Dim btyEntryType As Byte

#End Region
#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbSupplier = oSupplierData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControl()

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""

            .txtPurchaseBillNo.Tag = 0
            .txtPurchaseBillNo.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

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


            strSQL = "SELECT    tranSalesHeader.CompanyCode, " & _
                     "          ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                     "          transalesheader.DocumentNoPrefix +''+transalesheader.DocumentNo+''+transalesheader.DocumentNoSufix AS DocumentNo,  " & _
                     "          transalesheader.DocumentDate,  " & _
                     "          ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                     "          ISNULL(mstSupplier.Name,'') As SupplierName, " & _
                     "          ISNULL(tranPurchaseHeader.BillNo,'') As SupplierBillNo, " & _
                     "          ISNULL(tranPurchaseHeader.DocumentDate,'1900-01-01') As PurchaseDate, " & _
                     "          ISNULL(mstTagItem.Name,ISNULL(mstItem.Name,'')) As ItemName, " & _
                     "          ISNULL((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Quantity ELSE tranSalesDetail.Quantity * - 1 END),0) As Quantity, " & _
                     "          ISNULL(tranSalesDetail.NetRate,0) As Rate, " & _
                     "          ISNULL((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.Amount ELSE tranSalesDetail.Amount * - 1 END),0) As Amount, " & _
                     "          ISNULL((CASE WHEN tranSalesDetail.IsReturnItem = 0 THEN tranSalesDetail.ProfitAmount ELSE tranSalesDetail.ProfitAmount * - 1 END),0)  As ProfitAmount " & _
                     "FROM      tranSalesHeader " & _
                     "          LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code  " & _
                     "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
                     "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code  " & _
                     "          LEFT JOIN tranSalesDetail ON tranSalesHeader.Code = tranSalesDetail.HeaderCode  " & _
                     "          LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                     "          LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code " & _
                     "          LEFT JOIN mstItem ON tranSalesDetail.ItemCode = mstItem.Code " & _
                     "          LEFT JOIN tranPurchaseHeader ON mstTagItem.PurchaseCode = tranPurchaseHeader.Code " & _
                     "WHERE     tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                     "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " "

            If txtSupplier.Tag <> 0 Then
                strSQL = strSQL & " AND mstTagItem.SupplierCode = " & txtSupplier.Tag & " "
            End If

            If txtPurchaseBillNo.Tag <> 0 Then
                strSQL = strSQL & " AND mstTagItem.PurchaseCode = " & txtPurchaseBillNo.Tag & " "
            End If

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then

                strSQL = strSQL & "UNION ALL " & _
                                  "SELECT    tranSalesHeaderI.CompanyCode, " & _
                                  "          ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                                  "          transalesheaderI.DocumentNoPrefix +''+transalesheaderI.DocumentNo+''+transalesheaderI.DocumentNoSufix AS DocumentNo,  " & _
                                  "          transalesheaderI.DocumentDate,  " & _
                                  "          ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                                  "          ISNULL(mstSupplier.Name,'') As SupplierName, " & _
                                  "          ISNULL(tranPurchaseHeader.BillNo,'') As SupplierBillNo, " & _
                                  "          ISNULL(tranPurchaseHeader.DocumentDate,'1900-01-01') As PurchaseDate, " & _
                                  "          ISNULL(mstTagItem.Name,ISNULL(mstItem.Name,'')) As ItemName, " & _
                                  "          ISNULL((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Quantity ELSE tranSalesDetailI.Quantity * - 1 END),0) As Quantity, " & _
                                  "          ISNULL(tranSalesDetailI.NetRate,0) As Rate, " & _
                                  "          ISNULL((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.Amount ELSE tranSalesDetailI.Amount * - 1 END),0) As Amount, " & _
                                  "          ISNULL((CASE WHEN tranSalesDetailI.IsReturnItem = 0 THEN tranSalesDetailI.ProfitAmount ELSE tranSalesDetailI.ProfitAmount * - 1 END),0)  As ProfitAmount " & _
                                  "FROM      tranSalesHeaderI " & _
                                  "          LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code  " & _
                                  "          LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code  " & _
                                  "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code  " & _
                                  "          LEFT JOIN tranSalesDetailI ON tranSalesHeaderI.Code = tranSalesDetailI.HeaderCode  " & _
                                  "          LEFT JOIN mstTagItem ON tranSalesDetailI.TagItemCode = mstTagItem.Code " & _
                                  "          LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code " & _
                                  "          LEFT JOIN mstItem ON tranSalesDetailI.ItemCode = mstItem.Code " & _
                                  "          LEFT JOIN tranPurchaseHeader ON mstTagItem.PurchaseCode = tranPurchaseHeader.Code " & _
                                  "WHERE     tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                                  "          AND tranSalesHeaderI.CompanyCode = " & txtCompany.Tag & " " & _
                                  "          AND tranSalesHeaderI.YearCode = " & ObjInfoCtl.YearCode & " "

                If txtSupplier.Tag <> 0 Then
                    strSQL = strSQL & " AND mstTagItem.SupplierCode = " & txtSupplier.Tag & " "
                End If

                If txtPurchaseBillNo.Tag <> 0 Then
                    strSQL = strSQL & " AND mstTagItem.PurchaseCode = " & txtPurchaseBillNo.Tag & " "
                End If

            End If

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then
                If dtb.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_SUPPLIERWISE_PROFIT.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SUPPLIERWISE_PROFIT.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SUPPLIERWISE_PROFIT.rdlc"
                    End If



                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_SUPPLIERWISE_PROFIT", dtb))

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

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCompanyHelp = True
        bolSupplierHelp = False
        bolPurchaseBillHelp = False

        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Company Help"

    End Sub

    Private Sub btnSupplierHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSupplierHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCompanyHelp = False
        bolSupplierHelp = True
        bolPurchaseBillHelp = False


        SearchControl.dtTable = dtbSupplier

        SearchControl.HelpField = "SupplierName"

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Supplier Help"



    End Sub

    Private Sub btnPurchaseBillNoHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPurchaseBillNoHelp.Click

        strSql = "SELECT    tranPurchaseHeader.Code, " & _
                 "          tranPurchaseHeader.DocumentNoPrefix+''+tranPurchaseHeader.DocumentNo+''+tranPurchaseHeader.DocumentNoSufix As DocumentNo, " & _
                 "          tranPurchaseHeader.DocumentDate, " & _
                 "          tranPurchaseHeader.BillNo As SupplierBillNo, " & _
                 "          tranPurchaseHeader.ChallanNo, " & _
                 "          tranPurchaseHeader.NetAmount " & _
                 "FROM      tranPurchaseHeader " & _
                 "WHERE     tranPurchaseHeader.SupplierCode = " & txtSupplier.Tag & " AND "

        If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            strSql = strSql & " tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & " AND "
        Else
            strSql = strSql & " tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE_ILLEGAL & " AND "
        End If

        strSql = strSql & " tranPurchaseHeader.YearCode = " & ObjInfoCtl.YearCode

        dtbPurchaseBill = oGetRecordDat.OpenRecordSet(strSql)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCompanyHelp = False
        bolSupplierHelp = False
        bolPurchaseBillHelp = True

        SearchControl.dtTable = dtbPurchaseBill
        SearchControl.HelpField = "DocumentNo"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "PurchaseBill Help"

    End Sub


#End Region

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then

            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)

            dtpFromDate.Focus()
        ElseIf bolSupplierHelp Then
            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)

            btnPurchaseBillNoHelp.Focus()
        ElseIf bolPurchaseBillHelp Then
            txtPurchaseBillNo.Tag = r(0)
            txtPurchaseBillNo.Text = r(1)

        End If


        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region


End Class