#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmCouponIssue

    Inherits frmParent

#Region " Constants For Search Grid "

    Private Const Cons_Grid_Search_Code As Byte = 0
    Private Const Cons_Grid_Search_BillDate As Byte = 1
    Private Const Cons_Grid_Search_DocumentNo As Byte = 2
    Private Const Cons_Grid_Search_CustomerName As Byte = 3
    Private Const Cons_Grid_Search_Amount As Byte = 4


#End Region

#Region " Constants Detail For Grid "

    Private Const Cons_Grid_Detail_RowStatus As Byte = 0
    Private Const Cons_Grid_Detail_Code As Byte = 1
    Private Const Cons_Grid_Detail_HeaderCode As Byte = 2
    Private Const Cons_Grid_Detail_CouponCode As Byte = 3
    Private Const Cons_Grid_Detail_CouponNo As Byte = 4
    Private Const Cons_Grid_Detail_Amount As Byte = 5
    
#End Region

#Region " Private Properties & Methods "

    Dim myDataView As DataView

    Dim intSelectedCode As Integer

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Grid Row Position
    Dim intRowPosition As Integer

    'Data Tables
    Dim dtbCustomer As New DataTable
    Dim dtbCouponData As New DataTable

    'Help Constants
    Dim bolCustomerHelp As Boolean = False
    Dim bolFromCouponHelp As Boolean = False
    Dim bolToCouponHelp As Boolean = False

    'Business Objects
    Dim oHeaderData As New Business.CouponIssueHeader
    Dim oHeaderEnt As New Entities.CouponIssueHeader

    Dim oDetailData As New Business.CouponIssueDetail
    Dim oDetailEnt As New Entities.CouponIssueDetail

    Dim OCustomerData As New Business.Customer
    Dim OCustomerEnt As New Entities.Customer

    Dim OCouponData As New Business.CouponDetail
    Dim OCouponEnt As New Entities.CouponDetail

    Dim intVoucherType As Integer
    Dim dtbAccountLedger As New DataTable
    Dim OAccountData As New Business.Account

    Dim intCouponIssueAccountCode As Integer
    Dim intCouponExpenseAccountCode As Integer
    Dim intCashAccountCode As Integer

    Dim dblNetAmount As Double
#End Region


#Region " Form_Load "
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbCustomer = ObjInfoCtl.dtbCustomerHelp
            dtbCouponData = OCouponData.SelectAllRecordForIssue()
            
            Call ResetHeaderControl()
            Call ResetDetailControl()

            SetToolBarButton(frmMode.Add)

            dtpDocumentDate.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Form Keydown Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolCustomerHelp Then

                frmMaster = New frmCustomer
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbCustomer = ObjInfoCtl.dtbCustomerHelp

                    SearchGrid.dtTable = dtbCustomer
                    SearchGrid.HelpField = "CustomerName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Customer Help"
                    lblInstructions.Text = "Press F7 To Add New Master Record"


                End If

            End If

        End If


    End Sub
#End Region

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()

        With Me

            .dtpDocumentDate.Value = Date.Today

            Call GetVoucherTypeDetail()

            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""
            .txtNotes.Text = ""
            .txtNetAmount.Text = Format(0, "#0.00")
            .cmbPaymentType.SelectedIndex = 0
            .dgCouponDetail.Rows.Clear()
            .dgCouponDetail.RowCount = 0
            .lblAccountBalance.Text = ""
            .dblNetAmount = 0
            bolAddRecord = True


        End With
    End Sub

#End Region

#Region " Reset Detail Control "
    Private Sub ResetDetailControl()
        With Me

            .txtFromCouponNo.Tag = 0
            .txtFromCouponNo.Text = ""
            .txtToCouponNo.Tag = 0
            .txtToCouponNo.Text = ""

        End With

    End Sub
#End Region

#Region " Reset Search TextBox "

    Private Sub ResetSearchControl()

        txtSearchDate.Text = ""
        txtSearchCustomer.Text = ""
        txtSearchAmount.Text = ""


    End Sub
#End Region

#Region " Set Tool Bar Buttons "

    Public Sub SetToolBarButton(ByVal mode As frmMode)

        btnAdd.Enabled = True
        btnEdit.Enabled = True
        btnSave.Enabled = True
        btnDelete.Enabled = True
        btnCancel.Enabled = True


        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False

            btnEdit.Enabled = False

            btnDelete.Enabled = False



        ElseIf mode = frmMode.Search Then
            btnAdd.Enabled = False
            btnSave.Enabled = False
            btnCancel.Enabled = False

            Call LoadDataInGrid()
            Call ResetSearchControl()

        ElseIf mode = frmMode.View Then
            btnAdd.Enabled = False

            btnSave.Enabled = False

            btnCancel.Enabled = False


        End If
    End Sub

#End Region

#Region " Get VoucherType Detail "

    Private Sub GetVoucherTypeDetail()
        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try

            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_CRM_COUPONISSUE)
            intVoucherType = CONST_VOUCHERTYPE_CRM_COUPONISSUE

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix & "/" & ObjInfoCtl.strYearShortName
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"

                    For intI = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With



                strDocumentNo = Format(CInt(oHeaderData.SelectMaxDocumentNo(ObjInfoCtl.CompanyCode, _
                                                                        ObjInfoCtl.YearCode _
                                                                        )), strDocumentNoFormat)


                txtDocumentNo.Text = strDocumentNo

            Else
                MessageBox.Show("Record not found", "Coupon Issue VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

      
        If bolCustomerHelp Then
            txtCustomer.Tag = 0
            txtCustomer.Text = ""
            txtCustomer.Focus()
        End If

        If bolFromCouponHelp Then
            txtFromCouponNo.Tag = 0
            txtFromCouponNo.Text = ""
            txtFromCouponNo.Focus()
        End If

        If bolToCouponHelp Then
            txtToCouponNo.Tag = 0
            txtToCouponNo.Text = ""
            txtToCouponNo.Focus()
        End If

        lblInstructions.Text = ""
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click


        Try

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

            If bolCustomerHelp Then

                txtCustomer.Tag = r(0)
                txtCustomer.Text = r(1)

                dtbAccountLedger = OAccountData.AccountBalanceBoth(txtCustomer.Tag, ObjInfoCtl.YearCode, dtpDocumentDate.Value, ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                If dtbAccountLedger IsNot Nothing Then
                    lblAccountBalance.Visible = True
                    If dtbAccountLedger.Rows(0)("NetAmount") <> 0 Then
                        lblAccountBalance.Text = Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) & IIf(dtbAccountLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                    Else
                        lblAccountBalance.Text = ""
                    End If

                End If

                lblInstructions.Text = ""
                txtFromCouponNo.Focus()


            ElseIf bolFromCouponHelp Then
                txtFromCouponNo.Text = r(1)
                txtFromCouponNo.Tag = r(0)

                txtToCouponNo.Focus()
                lblInstructions.Text = ""

            ElseIf bolToCouponHelp Then

                txtToCouponNo.Text = r(1)
                txtToCouponNo.Tag = r(0)
                lblInstructions.Text = ""

                btnSave.Focus()


            Else
                Exit Sub
            End If

            

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbDetail As New DataTable
        Dim intDetail As Integer


        Try
            oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)

            With Me

                .dtpDocumentDate.Value = oHeaderEnt.DocumentDate
                .txtDocumentNo.Text = Format(Val(oHeaderEnt.DocumentNo), strDocumentNoFormat)
                .txtNetAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")
                .txtNotes.Text = oHeaderEnt.Notes
                .txtCustomer.Tag = oHeaderEnt.CustomerCode

                OCustomerEnt = OCustomerData.SelectSingleRecord(txtCustomer.Tag)
                If OCustomerEnt IsNot Nothing Then

                    txtCustomer.Text = OCustomerEnt.Name
                    txtCustomerMobileNo.Text = OCustomerEnt.MobileNo

                Else
                    txtCustomer.Name = ""
                    txtCustomerMobileNo.Text = ""
                End If


                'Get Detail Records
                dtbDetail = oDetailData.SelectAllRecord(oHeaderEnt.Code)


                If dtbDetail.Rows.Count > 0 Then

                    dgCouponDetail.Rows.Clear()
                    dgCouponDetail.Rows.Add(dtbDetail.Rows.Count)

                    For intDetail = 0 To dtbDetail.Rows.Count - 1

                        dgCouponDetail.Item(Cons_Grid_Detail_RowStatus, intDetail).Value = GridRowStatus.Ideal
                        dgCouponDetail.Item(Cons_Grid_Detail_Code, intDetail).Value = dtbDetail.Rows(intDetail)("Code")
                        dgCouponDetail.Item(Cons_Grid_Detail_HeaderCode, intDetail).Value = dtbDetail.Rows(intDetail)("HeaderCode")
                        dgCouponDetail.Item(Cons_Grid_Detail_CouponCode, intDetail).Value = dtbDetail.Rows(intDetail)("CouponCode")
                        dgCouponDetail.Item(Cons_Grid_Detail_CouponNo, intDetail).Value = dtbDetail.Rows(intDetail)("CouponNo")
                        dgCouponDetail.Item(Cons_Grid_Detail_Amount, intDetail).Value = dtbDetail.Rows(intDetail)("Amount")

                        dgCouponDetail.Rows(intDetail).Selected = False

                    Next

                  

                    dgCouponDetail.FirstDisplayedScrollingRowIndex = dgCouponDetail.RowCount - 1


                End If

            End With

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim IntX As Integer
        Dim intEntryCode As Integer

        If ValidateData() Then

            Try

                With oHeaderEnt

                    If bolAddRecord Then
                        Call GetVoucherTypeDetail()
                    End If


                    .DocumentNo = CStr(txtDocumentNo.Text)
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .DocumentDate = CDate(dtpDocumentDate.Value)
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix
                    .NetAmount = CDbl(txtNetAmount.Text)
                    .Notes = CStr(txtNotes.Text)
                    .CustomerCode = CInt(txtCustomer.Tag)
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode
                End With


                If bolAddRecord Then

                    objDBError = oHeaderData.InsertRecord(oHeaderEnt, intCouponIssueAccountCode, intCashAccountCode, intCouponExpenseAccountCode)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Function
                    Else


                        intEntryCode = objDBError.ReturnCode
                        intSelectedCode = objDBError.ReturnCode

                     
                        For IntX = 0 To dgCouponDetail.Rows.Count - 1

                            With oDetailEnt

                                .HeaderCode = intSelectedCode
                                .CouponCode = CInt(dgCouponDetail.Item(Cons_Grid_Detail_CouponCode, IntX).Value)
                                .Amount = CDbl(dgCouponDetail.Item(Cons_Grid_Detail_Amount, IntX).Value)
                                .Status = 0
                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt)

                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add New Iterm Record Has Failed" & vbNewLine & _
                                               "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                               "ErrorDesc: " & objDBError.ErrorDesc, "Job Order Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                objDBError = oHeaderData.DeleteRecord(intEntryCode)

                                Me.Close()
                                Me.Dispose()

                            End If
                        Next

                        Call MsgBox("Record Saved Successfully...!", MsgBoxStyle.Information, Me.Text)
                        Call ResetHeaderControl()
                        Call ResetDetailControl()

                        dtpDocumentDate.Focus()

                    End If

                Else 'Edit Record

                    objDBError = oHeaderData.UpdateRecord(oHeaderEnt, intCouponIssueAccountCode, intCashAccountCode, intCouponExpenseAccountCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                        Exit Function
                    End If

                    Call MsgBox("Record Saved Successfully...!", MsgBoxStyle.Information, Me.Text)

                    Call ResetHeaderControl()
                    Call ResetDetailControl()

                    txtCustomer.Focus()

                End If

            Catch ex As Exception
                Call MsgBox(ex.Message)
            End Try

        End If

    End Function

#End Region

#Region " Validate Data "

    Private Function ValidateData() As Boolean

        Dim RetVal As Boolean = True
        Dim oAccountSetup As New Business.AccountSetup
        Try

            intCashAccountCode = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, ObjInfoCtl.CompanyCode)
            If intCashAccountCode <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Cash Account...!")
                Return RetVal
            End If

            intCouponIssueAccountCode = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CouponIssueAccount, ObjInfoCtl.CompanyCode)
            If intCouponIssueAccountCode <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Coupon Issue Account...!")
                Return RetVal
            End If

            intCouponExpenseAccountCode = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CouponExpenseAccount, ObjInfoCtl.CompanyCode)
            If intCouponExpenseAccountCode <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Coupon Issue Expense Account...!")
                Return RetVal
            End If


            If txtCustomer.Tag = 0 Then
                RetVal = False
                Call MsgBox("Plesae Select Customer")
                txtCustomer.Focus()
                Return RetVal
            End If

            If dtpDocumentDate.Value < ObjInfoCtl.datYearStartDate Or _
                dtpDocumentDate.Value > ObjInfoCtl.datYearEndDate Then
                RetVal = False
                Call MsgBox("Issue Date Not In Financial Year")
                Return RetVal
            End If

            Return RetVal
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function
#End Region

#Region " Toolbar Button Events "

#Region " Add Click "

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetHeaderControl()
        Call ResetDetailControl()
    End Sub

#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If dgSearch.RowCount > 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode > 0 Then
                bolEditRecord = True
                bolAddRecord = False
                SetToolBarButton(frmMode.Edit)
                Call GetRecordDetail(intSelectedCode)
                TabControlMain.SelectTab(0)
            End If
        End If

    End Sub
#End Region

#Region " Delete Click "
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

        Dim objDBError As New DBError
        If dgSearch.RowCount > 0 Then


            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)


            If intSelectedCode > 0 Then
                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(Cons_Grid_Search_DocumentNo, dgSearch.CurrentRow.Index).Value

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call LoadDataInGrid()
                        Call ResetSearchControl()
                    End If

                End If
            End If

        End If
    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        ResetHeaderControl()
        ResetDetailControl()
        TabControlMain.SelectTab(1)
        SetToolBarButton(frmMode.Search)
        btnAdd.Enabled = True
        bolAddRecord = True
        bolEditRecord = False
    End Sub

#End Region

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Call SaveData()
        SetToolBarButton(frmMode.Add)
        bolAddRecord = True
        bolEditRecord = False

    End Sub
#End Region

#Region "Print Click"
    
#End Region

#End Region

#Region " Control Events "

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            If dgSearch.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)
            End If
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region " Search Tab "

    Private Sub LoadDataInGrid()
        Dim dtbDetailEntry As DataTable
        Try
            dtbDetailEntry = New DataTable

            dtbDetailEntry = oHeaderData.SelectAllRecord(ObjInfoCtl.YearCode, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbDetailEntry)

            dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbDetailEntry.Columns("Code").ToString
            dgSearch.Columns(Cons_Grid_Search_BillDate).DataPropertyName = dtbDetailEntry.Columns("DocumentDate").ToString
            dgSearch.Columns(Cons_Grid_Search_DocumentNo).DataPropertyName = dtbDetailEntry.Columns("DocumentNo").ToString
            dgSearch.Columns(Cons_Grid_Search_CustomerName).DataPropertyName = dtbDetailEntry.Columns("CustomerName").ToString
            dgSearch.Columns(Cons_Grid_Search_Amount).DataPropertyName = dtbDetailEntry.Columns("NetAmount").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
        Call ResetSearchControl()
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If
    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)
        If intSelectedCode > 0 Then
            bolAddRecord = False
            bolEditRecord = True
            Call GetRecordDetail(intSelectedCode)
            TabControlMain.SelectTab(0)
            SetToolBarButton(frmMode.Edit)
        End If
    End Sub

    Private Sub dgSearch_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnEdit_Click(sender, e)
        ElseIf e.KeyCode = Keys.Delete Then
            Me.btnDelete_Click(sender, e)
        End If
    End Sub

#End Region

#Region " Data TextBox Key Up Event "

#Region " Customer Textbox "

    Private Sub txtCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomer.KeyUp

        If e.KeyCode <> Keys.Tab And txtCustomer.Text <> "" Then

            bolCustomerHelp = True
            bolFromCouponHelp = False
            bolFromCouponHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstructions.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = ObjInfoCtl.dtbCustomerHelp
            SearchGrid.HelpField = "CustomerName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtCustomer.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Customer Help"

        End If
    End Sub

    Private Sub txtFromCouponNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFromCouponNo.KeyUp

        If e.KeyCode <> Keys.Tab And txtFromCouponNo.Text <> "" Then

            bolCustomerHelp = False
            bolFromCouponHelp = True
            bolToCouponHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstructions.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbCouponData
            SearchGrid.HelpField = "CouponCode"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.strColumnType = "system.integer"
            SearchGrid.txtSearch.Text = txtFromCouponNo.Text


            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Coupon Help"

        End If
    End Sub

    Private Sub txtToCouponNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtToCouponNo.KeyUp

        If e.KeyCode <> Keys.Tab And txtToCouponNo.Text <> "" Then

            bolCustomerHelp = False
            bolFromCouponHelp = False
            bolToCouponHelp = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstructions.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbCouponData
            SearchGrid.HelpField = "CouponCode"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.strColumnType = "system.integer"
            SearchGrid.txtSearch.Text = txtToCouponNo.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Coupon Help"

        End If
    End Sub

#End Region

#End Region

#Region " Detail Add Button "

    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click

        Dim objDBError As New Business.DBError
        Dim intDetailCode As Integer
        Dim dtbGetCouponData As New DataTable

        Try

            If txtFromCouponNo.Tag = 0 Then
                MsgBox("Please Select From Coupon No...", MsgBoxStyle.OkOnly, "Coupon No.")
                txtFromCouponNo.Focus()
                Exit Sub
            End If

            If txtToCouponNo.Tag = 0 Then
                MsgBox("Please Select To Coupon No...", MsgBoxStyle.OkOnly, "Coupon No.")
                txtToCouponNo.Focus()
                Exit Sub
            End If

            dtbGetCouponData = OCouponData.SelectRecordsBetweenCouponCode(txtFromCouponNo.Tag, txtToCouponNo.Tag)

            For intLoop As Integer = 0 To dtbGetCouponData.Rows.Count - 1


                dgCouponDetail.Rows.Add(1)

                intRowPosition = dgCouponDetail.Rows.Count - 1

                dgCouponDetail.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = GridRowStatus.Add
                dgCouponDetail.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0

                If bolAddRecord Then
                    dgCouponDetail.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
                Else
                    dgCouponDetail.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
                End If

                dgCouponDetail.Item(Cons_Grid_Detail_CouponCode, intRowPosition).Value = dtbGetCouponData.Rows(intLoop)("Code")
                dgCouponDetail.Item(Cons_Grid_Detail_CouponNo, intRowPosition).Value = dtbGetCouponData.Rows(intLoop)("CouponCode")
                dgCouponDetail.Item(Cons_Grid_Detail_Amount, intRowPosition).Value = dtbGetCouponData.Rows(intLoop)("Amount")

                dblNetAmount += dtbGetCouponData.Rows(intLoop)("Amount")

                If bolEditRecord Then

                    With oDetailEnt

                        .HeaderCode = intSelectedCode
                        .CouponCode = dtbGetCouponData.Rows(intLoop)("Code")
                        .Amount = dtbGetCouponData.Rows(intLoop)("Amount")
                        .Status = 0

                    End With

                    objDBError = oDetailData.InsertRecord(oDetailEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add new detail record has failed" & vbNewLine & _
                                       "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                       "ErrorDesc: " & objDBError.ErrorDesc, "Purchase Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                        Exit Sub
                    Else
                        intDetailCode = objDBError.ReturnCode

                        dgCouponDetail.Item(Cons_Grid_Detail_Code, intRowPosition).Value = intDetailCode
                    End If

                End If

            Next

            txtNetAmount.Text = Format(dblNetAmount, "#0.00")

            Call ResetDetailControl()

            txtFromCouponNo.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

End Class