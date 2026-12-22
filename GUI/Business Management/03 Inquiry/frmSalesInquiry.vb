#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmSalesInquiry

    Inherits frmParent

#Region " Constants For Search Grid "

    Private Const Cons_Grid_Search_Code As Byte = 0
    Private Const Cons_Grid_Search_BillDate As Byte = 1
    Private Const Cons_Grid_Search_BillNo As Byte = 2
    Private Const Cons_Grid_Search_CustomerName As Byte = 3
    Private Const Cons_Grid_Search_CompanyName As Byte = 4
    Private Const Cons_Grid_Search_SalesType As Byte = 5
    Private Const Cons_Grid_Search_InvoiceType As Byte = 6
    Private Const Cons_Grid_Search_NetAmount As Byte = 7
    Private Const Cons_Grid_Search_RecievedAmount As Byte = 8
    Private Const Cons_Grid_Search_PendingAmount As Byte = 9


#End Region

#Region " Private Properties & Methods "
    Dim oGetRecordSet As New Business.GetRecordSet

    Dim oCompanyData As New Business.Company
    Dim oEntCompany As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim dtbSalesData As New DataTable
    Dim OSalesData As New Business.SalesHeader

    Dim strSql As String
    Dim myDataView As DataView
    Dim btyEntryType As Byte
    Dim bolFormLoad As Boolean = True

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            dtbCompany = oCompanyData.SelectAllRecord()
            Call ResetControl()
            bolFormLoad = False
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
            Me.Panel1.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
            If Not bolFormLoad Then
                Call LoadDataInGrid()
            End If

            btnRemoveLedger.Visible = False

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
            If Not bolFormLoad Then
                Call LoadDataInGrid()
            End If
            btnRemoveLedger.Visible = True

        End If
    End Sub
#End Region

#Region " Reset Control "
    Private Sub ResetControl()
        With Me
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = ObjInfoCtl.datYearEndDate

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            btnCompanyHelp.Focus()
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

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtCompany.Text = r(1)
        txtCompany.Tag = r(0)

        dtpFromDate.Focus()

        pnlHelpGrid.Visible = False

    End Sub
#End Region

#Region " Process Button Click "

    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        txtSearchBillNo.Enabled = True
        txtSearchCustomer.Enabled = True
        txtSearchDate.Enabled = True
        txtSearchNetAmount.Enabled = True

        Call LoadDataInGrid()
    End Sub

#End Region

#Region " Load Data In Grid "

    Private Sub LoadDataInGrid()
        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbSalesData = OSalesData.SelectAllRecord(ObjInfoCtl.YearCode, CDate(dtpFromDate.Text), CDate(dtpToDate.Text), txtCompany.Tag)
            Else
                dtbSalesData = OSalesData.SelectAllRecordWithIllegal(ObjInfoCtl.YearCode, CDate(dtpFromDate.Text), CDate(dtpToDate.Text), txtCompany.Tag)
            End If


            myDataView = New DataView(dtbSalesData)

            dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbSalesData.Columns("Code").ToString
            dgSearch.Columns(Cons_Grid_Search_BillDate).DataPropertyName = dtbSalesData.Columns("DocumentDate").ToString
            dgSearch.Columns(Cons_Grid_Search_BillNo).DataPropertyName = dtbSalesData.Columns("DocumentNo").ToString
            dgSearch.Columns(Cons_Grid_Search_CustomerName).DataPropertyName = dtbSalesData.Columns("CustomerName").ToString
            dgSearch.Columns(Cons_Grid_Search_CompanyName).DataPropertyName = dtbSalesData.Columns("CompanyName").ToString
            dgSearch.Columns(Cons_Grid_Search_SalesType).DataPropertyName = dtbSalesData.Columns("SalesType").ToString
            dgSearch.Columns(Cons_Grid_Search_InvoiceType).DataPropertyName = dtbSalesData.Columns("InvoiceType").ToString
            dgSearch.Columns(Cons_Grid_Search_NetAmount).DataPropertyName = dtbSalesData.Columns("NetAmount").ToString
            dgSearch.Columns(Cons_Grid_Search_RecievedAmount).DataPropertyName = dtbSalesData.Columns("ReceivedAmount").ToString
            dgSearch.Columns(Cons_Grid_Search_PendingAmount).DataPropertyName = dtbSalesData.Columns("OutStandingAmount").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBillNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchBillNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchSalesType_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchSalesType.TextChanged
        myDataView.RowFilter = "SalesType LIKE '%" & txtSearchSalesType.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCustomer.TextChanged
        myDataView.RowFilter = "CustomerName LIKE '%" & txtSearchCustomer.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub
    Private Sub txtSearchNetAmount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchNetAmount.TextChanged
        If txtSearchNetAmount.Text <> "" Then
            myDataView.RowFilter = "NetAmount = " & Val(txtSearchNetAmount.Text) & ""
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

    End Sub
    Private Sub txtSearchDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDate.Validated
        If txtSearchDate.Text <> "" Then
            myDataView.RowFilter = "DocumentDate = '" & txtSearchDate.Text & "'"
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

    End Sub
#End Region

#Region " Remove Ledger Button Click Event "

    Private Sub btnRemoveLedger_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRemoveLedger.Click
        Dim objDBError As New Business.DBError
        Try
            If MsgBox("Sales Bill Between " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy") & " will be Removed Permanently..." & vbCrLf & "Do You Want To Preceed ? ", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                objDBError = OSalesData.DeleteAllIllegalCashSalesBill(txtCompany.Tag, ObjInfoCtl.YearCode, CDate(dtpFromDate.Text), CDate(dtpToDate.Text))
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objDBError.ErrorDesc)
                Else
                    Call MsgBox("Data Removed Successfully....", MsgBoxStyle.Information, Me.Text)
                    Call ResetControl()
                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

End Class