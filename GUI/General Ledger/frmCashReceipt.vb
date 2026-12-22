#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmCashReceipt

    Inherits frmParent
    Dim _drillDownCode As Integer

#Region " Initial Form "
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(ByVal drillDownCode As Integer)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        _drillDownCode = drillDownCode
        intSelectedCode = drillDownCode

        ' Add any initialization after the InitializeComponent() call.

    End Sub
#End Region

#Region " Constants For Grid "

    Const GRID_COLUMN_CR_CODE As Byte = 0
    Const GRID_COLUMN_CR_DATE As Byte = 1
    Const GRID_COLUMN_CR_documentNo As Byte = 2
    Const GRID_COLUMN_CR_CUSTOMER As Byte = 3
    Const GRID_COLUMN_CR_CITY As Byte = 4
    Const GRID_COLUMN_CR_AMOUNT As Byte = 5

#End Region

#Region " Constant For Detail Grid "

    Const GRID_DETAIL_ROW_STATUS As Byte = 0
    Const GRID_DETAIL_CODE As Byte = 1
    Const GRID_DETAIL_HEADERCODE As Byte = 2
    Const GRID_DETAIL_VOUCHERTYPECODE As Byte = 3
    Const GRID_DETAIL_DOCUMENTNO As Byte = 4
    Const GRID_DETAIL_DATE As Byte = 5
    Const GRID_DETAIL_NET_AMOUNT As Byte = 6
    Const GRID_DETAIL_RETURN_AMOUNT As Byte = 7
    Const GRID_DETAIL_SETTLE_AMOUNT As Byte = 8
    Const GRID_DETAIL_PENDING_AMOUNT As Byte = 9
    Const GRID_DETAIL_KASAR_AMOUNT As Byte = 10

#End Region

#Region " Constant For Pending Bill Help "

    Const GRID_PENDING_BILL_CODE As Byte = 0
    Const GRID_PENDING_BILL_VOCHERTYPE As Byte = 1
    Const GRID_PENDING_BILL_DOCUMENTNO As Byte = 2
    Const GRID_PENDING_BILL_DOCUMENTDATE As Byte = 3
    Const GRID_PENDING_BILL_NETAMOUNT As Byte = 4
    Const GRID_PENDING_BILL_RETURN_AMOUNT As Byte = 5
    Const GRID_PENDING_BILL_SETTLE_AMOUNT As Byte = 6
    Const GRID_PENDING_BILL_PENDING_AMOUNT As Byte = 7

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.CashReceipt
    Dim oEnt As New Entities.CashReceipt
    Dim dtbCashReceipt As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Business Object
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim dtbAccount As DataTable
    Dim dtbAccountLedger As DataTable

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer


    Dim oSettlementData As New Business.SettlementAllocationDetail
    Dim oSettlementEnt As New Entities.SettlementAllocationDetail
    Dim dtbSettlementData As DataTable

    Dim oAccountSetup As New Business.AccountSetup

    Dim dtbPendingBill As New DataTable
    Dim bolCustomerHelp As Boolean = False
    Dim bolBillHelp As Boolean = False
    Dim myDataView As DataView

    'Document No Variables

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolFormLoad As Boolean = True

    Dim btyEntryType As Byte
    Dim intVoucherType As Integer

    Dim intCompanyCode As Integer
    Dim intCashAccountCode As Integer

    Dim intBadDebtsAccount As Integer
    Dim dtbCompany As DataTable
    Dim oAccountSetupData As New Business.AccountSetup
    Dim intBillVoucherType As Integer

    Dim bolPanelHideByEscape As Boolean = False

    Dim oCashData As New Business.CashMaster
    Dim oCashEnt As New Entities.CashMaster

    Dim dtbCashAccount As New DataTable
    Dim bolCashAccountHelp As Boolean = False
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            
            intCompanyCode = ObjInfoCtl.CompanyCode
            dtbCompany = oCompanyData.SelectAllRecord()

            If dtbCompany IsNot Nothing Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .ValueMember = "CompanyCode"
                    .DisplayMember = "CompanyName"
                    .SelectedValue = intCompanyCode
                End With
            End If

            dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            intCashAccountCode = oAccountSetupData.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, cmbCompany.SelectedValue)

            dtbCashAccount = oCashData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            intCashAccountCode = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, cmbCompany.SelectedValue)
            txtCashAccount.Tag = intCashAccountCode

            oCashEnt = oCashData.SelectSingleRecord(intCashAccountCode)
            If oCashEnt IsNot Nothing Then
                txtCashAccount.Text = oCashEnt.Name
            Else
                'Need to handle if not cash a/c find
            End If


         
            Me.dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
            Call ResetControls()
            bolFormLoad = False
            SetToolBarButton(frmMode.Add)

            If _drillDownCode <> 0 Then
                'GetRecordDetail(_drillDownCode)
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(_drillDownCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If

            dtpDocumentDate.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frmCashPayment_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form

        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
       (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then



            If bolAddRecord Then
                Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
                btyEntryType = CONST_ENTRYTYPE_ILLEGAL

                Call GetVoucherTypeDetail()
                'SetDefaultCashAccount()
            End If


        ElseIf e.KeyCode = Keys.F9 Then
            If bolAddRecord Then
                Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
                btyEntryType = CONST_ENTRYTYPE_LEGAL
                Call GetVoucherTypeDetail()
                'SetDefaultCashAccount()
            End If
        End If

        If e.KeyCode = Keys.F7 Then

            If bolCustomerHelp Then

                frmMaster = New frmSupplier
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchControl.dtTable = dtbAccount
                    SearchControl.HelpField = "AccountName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Account Help"
                    lblInstructions.Text = "Press F7 For Customer, F8 For General Account."


                End If
            End If

        ElseIf e.KeyCode = Keys.F8 Then
            If bolCustomerHelp Then

                frmMaster = New frmGeneralAccount
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchControl.dtTable = dtbAccount
                    SearchControl.HelpField = "AccountName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Account Help"
                    lblInstructions.Text = "Press F7 For Customer, F8 For General Account."


                End If
            End If

        End If

    End Sub

#End Region

#Region " Form Key Down Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Escape Then 
            If pnlHelpGrid.Visible Then
                bolPanelHideByEscape = True
                pnlHelpGrid.Visible = False
                pnlHelpGrid.SendToBack()
                bolPanelHideByEscape = False
            End If
        End If

        If e.Modifiers = Keys.Alt And e.KeyCode = Keys.X Then
            Me.Close()
            Me.Dispose()
        End If

    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.tabEntry.BackColor = Drawing.Color.LightGray
            Me.tabSearch.BackColor = Drawing.Color.LightGray
            Me.pnlEntry.BackColor = Drawing.Color.LightGray
            Me.pnlGrid.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                txtSearchAccountName.Enabled = True
                txtSearchDate.Enabled = True
                txtSearchCity.Enabled = True
                txtSearchAccountName.Text = ""
            Else
                Call GetAccountBalance()
            End If


        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlEntry.BackColor = Drawing.Color.RosyBrown
            Me.pnlGrid.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                txtSearchAccountName.Enabled = True
                txtSearchDate.Enabled = True
                txtSearchCity.Enabled = True
                txtSearchAccountName.Text = ""
            Else
                Call GetAccountBalance()
            End If
        End If

    End Sub

#End Region

#Region " Reset Controls "
    Private Sub ResetBillDetailControls()
        With Me
            .txtBillNo.Tag = 0
            .txtBillNo.Text = ""
            .txtBillAmount.Text = Format(0, "#0.00")
            .txtReturnAmount.Text = Format(0, "#0.00")
            .txtPaidAmount.Text = Format(0, "#0.00")
            .txtPendingAmount.Text = Format(0, "#0.00")
            .txtDiscountAmount.Text = Format(0, "#0.00")
        End With
    End Sub
    Public Sub ResetControls()

        With Me

            .TabControlMain.SelectedTab = TabControlMain.TabPages(0)

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            .txtNotes.Text = ""

            .txtAmount.Text = Format(0, "#0.00")
            .txtKasarAmount.Text = Format(0, "#0.00")
            .lblAccountBalance.Text = ""
            .dgReceiptDetail.RowCount = 0
            .dgReceiptDetail.Rows.Clear()

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call GetVoucherTypeDetail()
            .dtpDocumentDate.Focus()
        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Visible = True
        btnAddSeparator.Visible = True
        btnEdit.Visible = True
        btnEditSeparator.Visible = True
        btnSave.Visible = True
        btnSaveSeparator.Visible = True
        btnDelete.Visible = True
        btnDeleteSeparator.Visible = True
        btnCancel.Visible = True
        btnCancelSeparator.Visible = True
        btnJV.Visible = True
        btnJVSeperator.Visible = True
        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False
            btnJV.Visible = False
            btnJVSeperator.Visible = False
        ElseIf mode = frmMode.Search Then
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            'btnDelete.Visible = False
            'btnDeleteSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False

            Call LoadDataInGrid()

        ElseIf mode = frmMode.View Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False
        End If
    End Sub

#End Region

#Region " Get VoucherType Detail "

    Private Sub GetVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte



        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                OVoucherEnt = oVoucherData.SelectSingleRecord(intCompanyCode, CONST_VOUCHERTYPE_CASH_RECEIPT)
                intVoucherType = CONST_VOUCHERTYPE_CASH_RECEIPT
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(intCompanyCode, CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL)
                intVoucherType = CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL
            End If


            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"
                    For intI = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With

                strDocumentNo = Format(CInt(oData.SelectMaxBillNo(intCompanyCode, _
                                                               ObjInfoCtl.YearCode, _
                                                               intVoucherType _
                                                               )), strDocumentNoFormat)



                lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim

            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try

    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Try

            oEnt = oData.SelectSingleRecord(intPassCode)

            With Me

                If oEnt.VoucherTypeCode = CONST_VOUCHERTYPE_CASH_RECEIPT Then
                    btyEntryType = CONST_ENTRYTYPE_LEGAL
                Else
                    btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                End If

                Call SetEntryType(btyEntryType)

                .cmbCompany.SelectedValue = oEnt.CompanyCode
                .txtAccount.Tag = oEnt.AccountCode

                oAccountEnt = oAccountData.SelectSingleRecord(oEnt.AccountCode)

                If oAccountEnt IsNot Nothing Then
                    .txtAccount.Text = oAccountEnt.Name
                Else
                    .txtAccount.Text = ""
                End If


                .txtCashAccount.Tag = oEnt.CashCode
                oCashEnt = oCashData.SelectSingleRecord(oEnt.CashCode)

                If oCashEnt IsNot Nothing Then
                    .txtCashAccount.Text = oCashEnt.Name
                Else
                    .txtCashAccount.Text = ""
                    oCashEnt = New Entities.CashMaster
                End If


                .txtNotes.Text = oEnt.Notes


                dtbSettlementData = oSettlementData.SelectAllRecord(intSelectedCode, oEnt.VoucherTypeCode)

                If dtbSettlementData.Rows.Count > 0 Then
                    dgReceiptDetail.RowCount = 0
                    dgReceiptDetail.Rows.Clear()

                    For intLoop As Integer = 0 To dtbSettlementData.Rows.Count - 1

                        dgReceiptDetail.Rows.Add(1)

                        dgReceiptDetail.Item(GRID_DETAIL_ROW_STATUS, intLoop).Value = GridRowStatus.Ideal
                        dgReceiptDetail.Item(GRID_DETAIL_CODE, intLoop).Value = dtbSettlementData.Rows(intLoop)("Code")
                        dgReceiptDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value = dtbSettlementData.Rows(intLoop)("AgainstCode")
                        dgReceiptDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, intLoop).Value = dtbSettlementData.Rows(intLoop)("AgainstVoucherTypeCode")
                        dgReceiptDetail.Item(GRID_DETAIL_DATE, intLoop).Value = dtbSettlementData.Rows(intLoop)("DocumentDate")
                        dgReceiptDetail.Item(GRID_DETAIL_DOCUMENTNO, intLoop).Value = dtbSettlementData.Rows(intLoop)("DocumentNo")
                        dgReceiptDetail.Item(GRID_DETAIL_NET_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("NetAmount")
                        dgReceiptDetail.Item(GRID_DETAIL_RETURN_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("ReturnAmount")
                        dgReceiptDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("Amount")
                        dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("NetAmount") - dtbSettlementData.Rows(intLoop)("Amount") - dtbSettlementData.Rows(intLoop)("ReturnAmount")
                        dgReceiptDetail.Item(GRID_DETAIL_KASAR_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("KasarAmount")
                        dgReceiptDetail.Rows(intLoop).Selected = True

                    Next

                Else

                    dgReceiptDetail.RowCount = 0
                    dgReceiptDetail.Rows.Clear()
                End If


                .txtAmount.Text = Format(oEnt.Amount, "#0.00")
                .txtKasarAmount.Text = Format(oEnt.KasarAmount, "#0.00")
                .dtpDocumentDate.Text = Format(oEnt.DocumentDate, "dd/MM/yyyy")

                lblDocumentNo.Text = oEnt.DocumentNoPrefix & oEnt.DocumentNo & oEnt.DocumentNoSufix
                strDocumentNo = oEnt.DocumentNo
                DocumentNoPrefix = oEnt.DocumentNoPrefix
                DocumentNoSufix = oEnt.DocumentNoSufix

            End With

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then

                With oEnt
                    .AccountCode = txtAccount.Tag
                    .Amount = CDbl(txtAmount.Text)
                    .KasarAmount = CDbl(txtKasarAmount.Text)
                    .CashCode = txtCashAccount.Tag
                    .CashCollectedUserCode = ObjInfoCtl.UserCode
                    .CompanyCode = intCompanyCode
                    .DocumentDate = Format(CDate(dtpDocumentDate.Text), "yyyy-MM-dd")
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix
                    .Notes = txtNotes.Text
                    .ReceiptCode = 0
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode
                    .AgainstBillCode = 0
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(btyEntryType, intBadDebtsAccount, oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode


                        For intLoop As Integer = 0 To dgReceiptDetail.RowCount - 1

                            If dgReceiptDetail.Item(GRID_DETAIL_ROW_STATUS, intLoop).Value = GridRowStatus.Add Then

                                If Val(dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value) <> 0 Then

                                    With oSettlementEnt
                                        .AgainstCode = dgReceiptDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value
                                        .AgainstVoucherTypeCode = dgReceiptDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, intLoop).Value
                                        .Amount = dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value
                                        .HeaderCode = intSelectedCode
                                        .UserCode = ObjInfoCtl.UserCode
                                        .VoucherTypeCode = intVoucherType
                                        .KasarAmount = dgReceiptDetail.Item(GRID_DETAIL_KASAR_AMOUNT, intLoop).Value
                                    End With

                                    objDBError = oSettlementData.InsertRecord(oSettlementEnt)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                        DialogResult = Windows.Forms.DialogResult.Cancel
                                    End If
                                End If

                            End If
                        Next

                        If MessageBox.Show("Record Added Successfully... !" & vbCr & "Do You Want To Print Voucher ?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.Yes Then
                            Call PrintVoucher()
                        End If

                        oCustomerEnt = oCustomerData.SelectSingleRecord(txtAccount.Tag)
                        If oCustomerEnt IsNot Nothing Then


                            If ObjInfoCtl.SMSEnabled = CONST_YES And oCustomerEnt.MobileNo <> "" Then
                                If MsgBox("Do You Want To Send SMS ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                                    Call SendSalesSMS()
                                End If
                            End If
                        Else
                            oCustomerEnt = New Entities.Customer
                        End If


                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                Else
                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(btyEntryType, intBadDebtsAccount, oEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        For intLoop As Integer = 0 To dgReceiptDetail.RowCount - 1
                            If dgReceiptDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value = GridRowStatus.Add Then
                                With oSettlementEnt
                                    .AgainstCode = dgReceiptDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value
                                    .AgainstVoucherTypeCode = dgReceiptDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, intLoop).Value
                                    .Amount = dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value
                                    .HeaderCode = intSelectedCode
                                    .UserCode = ObjInfoCtl.UserCode
                                    .VoucherTypeCode = intVoucherType
                                    .KasarAmount = dgReceiptDetail.Item(GRID_DETAIL_KASAR_AMOUNT, intLoop).Value
                                End With

                                objDBError = oSettlementData.InsertRecord(oSettlementEnt)
                                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Function
                                    DialogResult = Windows.Forms.DialogResult.Cancel
                                End If
                            End If
                            If dgReceiptDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value = GridRowStatus.Delete Then
                                objDBError = oSettlementData.DeleteRecord(dgReceiptDetail.Item(GRID_DETAIL_CODE, intLoop).Value)
                                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Function
                                    DialogResult = Windows.Forms.DialogResult.Cancel
                                End If

                            End If
                        Next


                        If MessageBox.Show("Record Updates Successfully... !" & vbCr & "Do You Want To Print Voucher ?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.Yes Then
                            Call PrintVoucher()
                        End If

                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                End If

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

#Region " Validate Data "

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True
        Dim oAccountSetup As New Business.AccountSetup

        If CDate(dtpDocumentDate.Text) < ObjInfoCtl.datYearStartDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpDocumentDate.Focus()
            Return RetVal
        End If

        If CDate(dtpDocumentDate.Text) > ObjInfoCtl.datYearEndDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpDocumentDate.Focus()
            Return RetVal
        End If

        If txtAccount.Tag = 0 Then
            Call MsgBox("Please Select Customer..!", MsgBoxStyle.Information, Me.Text)
            txtAccount.Focus()
            RetVal = False
            Return RetVal
        End If

        If txtCashAccount.Tag = 0 Then
            Call MsgBox("Please Select Cash A/c..!", MsgBoxStyle.Information, Me.Text)
            txtCashAccount.Focus()
            RetVal = False
            Return RetVal
        End If


        If Val(txtAmount.Text) <= 0 Then
            Call MsgBox("Please Enter Proper Amount..!", MsgBoxStyle.Information, Me.Text)
            txtAmount.Focus()
            RetVal = False
            Return RetVal
        End If

        intBadDebtsAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.BadDebtsAccount, cmbCompany.SelectedValue)
        If intBadDebtsAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Bad Debts Account...!")
            Return RetVal
        End If

        Return RetVal

    End Function

#End Region

#End Region

#Region " Print Voucher "
    Private Sub PrintVoucher()
        Dim dtbReportData As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSql As String
        Dim strAmountInWord As String
        Try

            strSql = "Select	tranCashEntry.Code, " & _
                   "          tranCashEntry.DocumentDate, " & _
                   "          tranCashEntry.DocumentNoPrefix+''+tranCashEntry.DocumentNo+''+tranCashEntry.DocumentNoSufix As DocumentNo, " & _
                   "          ISNULL(mstAccount.Name,'') As AccountName, " & _
                   "          mstAccount.Address1 As Address1,  " & _
                   "          mstAccount.Address2 As Address2,  " & _
                   "          ISNULL(mstCity.Name,'') As CityName,  " & _
                   "          ISNULL(mstCity.PinCode,'') As PinCode,  " & _
                   "          tranCashEntry.Amount, " & _
                   "          tranCashEntry.Notes, " & _
                   "          '' As ChequeNo, " & _
                   "          tranCashEntry.DocumentDate As ChequeDate, " & _
                   "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                   "          (CASE WHEN mstSettlementAllocationDetail.AgainstVoucherTypeCode IN (99,100) THEN tranOpeningBalance.DocumentDate ELSE tranSalesHeader.DocumentDate END) AS BillDate, " & _
                   "          (Case when mstSettlementAllocationDetail.AgainstVoucherTypeCode IN (99,100) THEN  'Opening Balance' ELSE tranSalesHeader.DocumentNo END) As BillNo,  " & _
                   "          (CASE WHEN mstSettlementAllocationDetail.AgainstVoucherTypeCode IN (99,100) THEN tranOpeningBalance.Amount ELSE tranSalesHeader.NetAmount END) AS BillAmount,  " & _
                   "          ISNULL((SELECT SUM(tranSalesReturnDetail.Amount)  " & _
                   "                  FROM      tranSalesReturnDetail " & _
                   "                  WHERE     tranSalesReturnDetail.SalesCode = tranSalesHeader.Code)  " & _
                   "          ,0) As ReturnAmount,  " & _
                   "          mstsettlementallocationdetail.Amount As SettleAmount,  " & _
                   "          mstsettlementallocationdetail.KasarAmount As BillKasarAmount  " & _
                   "FROM      tranCashEntry " & _
                   "          LEFT JOIN mstAccount ON tranCashEntry.AccountCode = mstAccount.Code  " & _
                   "          LEFT JOIN mstCity ON mstAccount.CityCOde = mstCity.Code  " & _
                   "          LEFT JOIN mstCompany ON tranCashEntry.CompanyCode = mstCompany.Code  " & _
                   "          LEFT JOIN mstSettlementAllocationDetail On tranCashEntry.Code = mstSettlementAllocationDetail.HeaderCode " & _
                   "          LEFT JOIN tranSalesHeader ON mstsettlementallocationdetail.AgainstCode = tranSalesHeader.Code And mstsettlementallocationdetail.AgainstVoucherTypeCode = tranSalesHeader.VoucherTypeCode   " & _
                   "          LEFT JOIN tranOpeningBalance ON mstSettlementAllocationDetail.AgainstCode = tranOpeningBalance.Code And mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                   "WHERE     tranCashEntry.Code = " & intSelectedCode



            dtbReportData = OReportData.OpenRecordSet(strSql)

            If dtbReportData IsNot Nothing Then


                Dim strCompanyName As String
                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "CashReceipt.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "CashReceipt.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "CashReceipt.rdlc"
                End If


                strCompanyName = dtbReportData(0)("CompanyName")

                Dim p As ReportParameter()
                p = New ReportParameter(1) {}


                p(0) = New ReportParameter("CompanyName", strCompanyName)

                strAmountInWord = OReportData.AmtInWord(dtbReportData.Rows(0)("Amount"))

                p(1) = New ReportParameter("AmountInWord", strAmountInWord)

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_VOU_CASH_RECEIPT", dtbReportData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Toolbar Button Events"

#Region " Add Click "
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetControls()

    End Sub
#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CR_CODE, dgSearch.CurrentRow.Index).Value)

        If intSelectedCode > 0 Then
            bolEditRecord = True
            bolAddRecord = False
            SetToolBarButton(frmMode.Edit)
            Call GetRecordDetail(intSelectedCode)
            TabControlMain.SelectTab(0)
        End If
    End Sub
#End Region

#Region " Delete Click "
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

        Dim objDBError As New DBError
        If ObjInfoCtl.UserType = CONST_USERTYPE_ADMIN Then

            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CR_CODE, dgSearch.CurrentRow.Index).Value)
            oEnt = oData.SelectSingleRecord(intSelectedCode)

            If intSelectedCode > 0 Then
                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_CR_CODE, dgSearch.CurrentRow.Index).Value
                If ObjInfoCtl.UserType <> 0 Then
                    MsgBox("Please contact admin for delete record")
                    Exit Sub
                End If
                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = oData.DeleteRecord(intSelectedCode, btyEntryType)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call LoadDataInGrid()
                    End If

                End If
            End If
        End If
    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
        TabControlMain.SelectTab(1)
        SetToolBarButton(frmMode.Search)
        btnAdd.Enabled = True
        bolAddRecord = True
        bolEditRecord = False
    End Sub

#End Region

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Print JV "

    Private Sub btnJV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnJV.Click

        Dim ShowViewer As New frmReportViewer
        Dim p As ReportParameter()
        Dim intLedgerHeaderCode As Integer
        Dim dtbJVData As New DataTable
        Dim oAccountData As New Business.Account

        Try

            intLedgerHeaderCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CR_CODE, dgSearch.CurrentRow.Index).Value)

            dtbJVData = oAccountData.PrintLedgerJV(intLedgerHeaderCode, btyEntryType)

            If dtbJVData IsNot Nothing Then

                Dim strCompanyName As String

                strCompanyName = ObjInfoCtl.strCompanyName

                p = New ReportParameter(0) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "VOUCHER_LEDGER_JV.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_LEDGER_JV.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "VOUCHER_LEDGER_JV.rdlc"
                End If

                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_PROC_VOUCHER_LEDGER_JV", dtbJVData))


                ShowViewer.Show()



            End If


        Catch ex As Exception

            Call MsgBox(ex.Message)

        End Try
    End Sub


#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If platinumTextbox.platinumTextBox.requiredFieldsCheck(Me) = True Then
            Call SaveData()
            SetToolBarButton(frmMode.Add)
            bolAddRecord = True
            bolEditRecord = False
        Else
            MsgBox("There are required fields in the Form !", MsgBoxStyle.Exclamation, Me.Text)
        End If

    End Sub
#End Region

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            SetToolBarButton(frmMode.Search)
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try

            dtbCashReceipt = New DataTable

            dtbCashReceipt = oData.SelectAllRecord(ObjInfoCtl.YearCode, btyEntryType, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbCashReceipt)

            dgSearch.Columns(GRID_COLUMN_CR_CODE).DataPropertyName = dtbCashReceipt.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_CR_DATE).DataPropertyName = dtbCashReceipt.Columns("DocumentDate").ToString
            dgSearch.Columns(GRID_COLUMN_CR_documentNo).DataPropertyName = dtbCashReceipt.Columns("DocumentNo").ToString
            dgSearch.Columns(GRID_COLUMN_CR_CUSTOMER).DataPropertyName = dtbCashReceipt.Columns("CustomerName").ToString
            dgSearch.Columns(GRID_COLUMN_CR_CITY).DataPropertyName = dtbCashReceipt.Columns("CityName").ToString
            dgSearch.Columns(GRID_COLUMN_CR_AMOUNT).DataPropertyName = dtbCashReceipt.Columns("Amount").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()

        txtSearchAccountName.Enabled = True
        txtSearchDate.Enabled = True
        txtSearchCity.Enabled = True
        txtSearchAccountName.Text = ""
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CR_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CR_CODE, e.RowIndex).Value)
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

#Region " Help Button Click "

    Private Sub txtAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtAccount.Text <> "" Then


            bolCashAccountHelp = False
            bolCustomerHelp = True
            bolPanelHideByEscape = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCustomerHelp = True
            bolBillHelp = False

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(3).Visible = False
            SearchControl.txtSearch.Text = txtAccount.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"
            lblInstructions.Text = "Press F7 For Customer, F8 For General Account."

        End If

    End Sub

    Private Sub txtCashAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCashAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtCashAccount.Text <> "" And e.KeyCode <> Keys.Enter Then

            bolCashAccountHelp = True
            bolCustomerHelp = False
            bolPanelHideByEscape = False
            bolBillHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbCashAccount
            SearchControl.HelpField = "CashName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = txtCashAccount.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Cash A/c Help ! Press F7 for New Record"

        End If

    End Sub


#End Region

    Private Sub GetCustomerWisePendingCreditBills()
        Dim strSql As String
        Dim ORecordSet As New Business.GetRecordSet
        Dim strTableName As String
        Dim strReturnTableName As String
        Dim intOpeningVoucherType As Integer

        Try

            dgReceiptDetail.RowCount = 0
            dgReceiptDetail.Rows.Clear()

            oCustomerEnt = oCustomerData.SelectSingleRecord(txtAccount.Tag)

            If oCustomerEnt IsNot Nothing Then

                'If oCustomerEnt.ReceiptMode = CONST_RECEIPT_PAYMENT_MODE_BILLTOBILL Then

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    strTableName = "tranSalesHeader"
                    strReturnTableName = "tranSalesReturnDetail"
                    intOpeningVoucherType = CONST_VOUCHERTYPE_OPENINGBALANCE
                Else
                    strTableName = "tranSalesHeaderI"
                    intOpeningVoucherType = CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL
                    strReturnTableName = "tranSalesReturnDetailI"
                End If

                strSql = "SELECT    A.Code, " & _
                         "          A.VoucherTypeCode, " & _
                         "          A.DocumentNo, " & _
                         "          A.DocumentDate, " & _
                         "          A.NetAmount, " & _
                         "          A.ReturnAmount, " & _
                         "          A.SettleAmount, " & _
                         "          A.NetAmount - A.SettleAmount - A.ReturnAmount As PendingAmount, " & _
                         "          0 As KasarAmount " & _
                         "FROM      (  " & _
                         "          SELECT  tranOpeningBalance.Code, " & _
                         "                  tranOpeningBalance.VoucherTypeCode, " & _
                         "                  tranOpeningBalance.DocumentDate, " & _
                         "                  'Opening Balance' As DocumentNo, " & _
                         "                  tranOpeningBalance.Amount As NetAmount, " & _
                         "                  0 As ReturnAmount, " & _
                         "                  ISNULL((SELECT SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                         "                          FROM    mstSettlementAllocationDetail " & _
                         "                          WHERE   mstSettlementAllocationDetail.AgainstCode = tranOpeningBalance.Code " & _
                         "                                  AND mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                         "                  ),0) As SettleAmount " & _
                         "          FROM    tranOpeningBalance " & _
                         "          WHERE   tranOpeningBalance.YearCode = " & ObjInfoCtl.YearCode & " AND  " & _
                         "                  tranOpeningBalance.AccountCode = " & txtAccount.Tag & " AND " & _
                         "                  tranOpeningBalance.VoucherTypeCode = " & intOpeningVoucherType & " And  " & _
                         "                  tranOpeningBalance.NTType = " & CONST_DEBIT & " " & _
                         "          UNION ALL " & _
                         "          SELECT  " & strTableName & ".Code, " & _
                         "                  " & strTableName & ".VoucherTypeCode, " & _
                         "                  " & strTableName & ".DocumentDate, " & _
                         "                  " & strTableName & ".DocumentNoPrefix+''+" & strTableName & ".DocumentNo+''+" & strTableName & ".DocumentNoSufix As DocumentNo, " & _
                         "                  (" & strTableName & ".NetAmount - " & strTableName & ".ReceivedAmount - " & strTableName & ".ReceivedAmountCard) As NetAmount,  " & _
                         "                  ISNULL((SELECT SUM(" & strReturnTableName & ".Amount) " & _
                         "                          FROM   " & strReturnTableName & " " & _
                         "                          WHERE  " & strReturnTableName & ".SalesCode = " & strTableName & ".Code) " & _
                         "                  ,0) As ReturnAmount, " & _
                         "                  ISNULL((SELECT SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                         "                          FROM    mstSettlementAllocationDetail " & _
                         "                          WHERE   mstSettlementAllocationDetail.AgainstCode = " & strTableName & ".Code " & _
                         "                                  AND mstSettlementAllocationDetail.AgainstVoucherTypeCode = " & strTableName & ".VoucherTypeCode  " & _
                         "                  ),0) As SettleAmount  " & _
                         "          FROM    " & strTableName & " " & _
                         "          WHERE   " & strTableName & ".CompanyCode = " & cmbCompany.SelectedValue & " " & _
                         "                  AND " & strTableName & ".YearCode = " & ObjInfoCtl.YearCode & " " & _
                         "                  AND " & strTableName & ".NetAmount > 0 " & _
                         "                  AND " & strTableName & ".SalesType = " & CONST_SALESTYPE_CREDIT & " " & _
                         "                  AND " & strTableName & ".CustomerCode = " & txtAccount.Tag & " " & _
                         "          ) As A  " & _
                         "WHERE     A.NetAmount - A.SettleAmount - A.ReturnAmount  > 0 " & _
                         "ORDER BY  A.DocumentDate"

                dtbPendingBill = ORecordSet.OpenRecordSet(strSql)

                If oCustomerEnt.ReceiptMode = CONST_RECEIPT_PAYMENT_MODE_ON_ACCOUNT And bolAddRecord Then

                    For intLoop As Integer = 0 To dtbPendingBill.Rows.Count - 1

                        dgReceiptDetail.Rows.Add(1)

                        dgReceiptDetail.Item(GRID_DETAIL_ROW_STATUS, intLoop).Value = GridRowStatus.Add
                        dgReceiptDetail.Item(GRID_DETAIL_CODE, intLoop).Value = 0
                        dgReceiptDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value = dtbPendingBill.Rows(intLoop)("Code")
                        dgReceiptDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, intLoop).Value = dtbPendingBill.Rows(intLoop)("VoucherTypeCode")
                        dgReceiptDetail.Item(GRID_DETAIL_DOCUMENTNO, intLoop).Value = dtbPendingBill.Rows(intLoop)("DocumentNo")
                        dgReceiptDetail.Item(GRID_DETAIL_DATE, intLoop).Value = dtbPendingBill.Rows(intLoop)("DocumentDate")
                        dgReceiptDetail.Item(GRID_DETAIL_NET_AMOUNT, intLoop).Value = dtbPendingBill.Rows(intLoop)("NetAmount")
                        dgReceiptDetail.Item(GRID_DETAIL_RETURN_AMOUNT, intLoop).Value = dtbPendingBill.Rows(intLoop)("ReturnAmount")
                        dgReceiptDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, intLoop).Value = dtbPendingBill.Rows(intLoop)("SettleAmount")
                        dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value = dtbPendingBill.Rows(intLoop)("PendingAmount")
                        dgReceiptDetail.Item(GRID_DETAIL_KASAR_AMOUNT, intLoop).Value = dtbPendingBill.Rows(intLoop)("KasarAmount")

                        dgReceiptDetail.Rows(0).Selected = False

                    Next


                End If


            Else
                oCustomerEnt = New Entities.Customer
                pnlPendingBillDetail.Enabled = False
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        lblInstructions.Text = ""
        pnlHelpGrid.SendToBack()

        If bolCustomerHelp Then
            txtAccount.Focus()
            Exit Sub
        ElseIf bolCashAccountHelp Then
            txtCashAccount.Focus()
        End If

    End Sub

#End Region

#Region " Get Account Balanace "


    Private Sub GetAccountBalance()
        Try
            lblAccountBalance.Text = ""
            lblCashLedger.Text = ""

            If txtAccount.Tag <> 0 Then
                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    dtbAccountLedger = oAccountData.AccountBalanceLegal(txtAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
                Else
                    dtbAccountLedger = oAccountData.AccountBalanceIllegal(txtAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
                End If

                If dtbAccountLedger IsNot Nothing Then
                    lblAccountBalance.Visible = True
                    If dtbAccountLedger.Rows(0)("NetAmount") <> 0 Then
                        lblAccountBalance.Text = Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) & IIf(dtbAccountLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                    End If
                End If
            End If

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                dtbAccountLedger = oAccountData.AccountBalanceLegal(txtCashAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            Else
                dtbAccountLedger = oAccountData.AccountBalanceIllegal(txtCashAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            End If

            If dtbAccountLedger IsNot Nothing Then
                lblCashLedger.Visible = True
                If dtbAccountLedger.Rows(0)("NetAmount") <> 0 Then
                    lblCashLedger.Text = Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) & IIf(dtbAccountLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                End If
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        Try

            If bolCustomerHelp Then

                txtAccount.Tag = r(0)
                txtAccount.Text = r(1)

                Call GetAccountBalance()

                Call GetCustomerWisePendingCreditBills()

                If oCustomerEnt IsNot Nothing Then

                    If cmbCompany.SelectedValue <> oCustomerEnt.CompanyCode Then
                        If oCustomerEnt.CompanyCode <> 0 Then
                            cmbCompany.SelectedValue = oCustomerEnt.CompanyCode
                        End If
                    End If

                    If oCustomerEnt.ReceiptMode = CONST_RECEIPT_PAYMENT_MODE_BILLTOBILL Then
                        pnlPendingBillDetail.Enabled = True
                        txtBillNo.Focus()
                        Exit Sub
                    Else

                        pnlPendingBillDetail.Enabled = False

                        txtAmount.Focus()
                        txtAmount.Select()
                    End If
                Else
                    oCustomerEnt = New Entities.Customer
                    txtAmount.Focus()
                    txtAmount.Select()
                End If


            ElseIf bolBillHelp Then
                txtBillNo.Tag = r(GRID_PENDING_BILL_CODE)
                txtBillNo.Text = r(GRID_PENDING_BILL_DOCUMENTNO)

                dtpBillDate.Value = r(GRID_PENDING_BILL_DOCUMENTDATE)
                txtBillAmount.Text = Format(CDbl(r(GRID_PENDING_BILL_NETAMOUNT)), "#0.00")
                txtReturnAmount.Text = Format(CDbl(r(GRID_PENDING_BILL_RETURN_AMOUNT)), "#0.00")
                txtPaidAmount.Text = Format(CDbl(r(GRID_PENDING_BILL_SETTLE_AMOUNT)), "#0.00")
                txtPendingAmount.Text = Format(CDbl(r(GRID_PENDING_BILL_PENDING_AMOUNT)), "#0.00")
                intBillVoucherType = r(GRID_PENDING_BILL_VOCHERTYPE)

                btnDetailAdd.Enabled = True
                txtPendingAmount.Enabled = True
                txtDiscountAmount.Enabled = True


                txtPendingAmount.Focus()

            ElseIf bolCashAccountHelp Then
                txtCashAccount.Tag = r(0)
                txtCashAccount.Text = r(1)
                txtAccount.Focus()
            End If

            lblInstructions.Text = ""
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region


    Private Sub txtAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.Validated
        If Val(txtAmount.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtAmount.Text), "0.00")
            If oCustomerEnt IsNot Nothing Then
                If oCustomerEnt.ReceiptMode = CONST_RECEIPT_PAYMENT_MODE_ON_ACCOUNT Then
                    Call SetAutoSettlement()
                End If
            Else
                oCustomerEnt = New Entities.Customer
            End If

        End If
    End Sub

    Private Sub SetAutoSettlement()
        Dim dblNetAmount As Double
        Dim dblPendingAmount As Double

        Try

            dblNetAmount = CDbl(txtAmount.Text)

            For intX As Integer = 0 To dgReceiptDetail.Rows.Count - 1
                dblPendingAmount = dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intX).Value

                If dblPendingAmount >= dblNetAmount Then
                    dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intX).Value = dblNetAmount
                End If

                dblNetAmount = dblNetAmount - CDbl(dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intX).Value)


            Next

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#Region " Search Textbox Event "


    Private Sub txtSearchDocumentNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDocumentNo.TextChanged

        myDataView.RowFilter = "DocumentNo Like '%" & txtSearchDocumentNo.Text & "%'"
        dgSearch.DataSource = myDataView

    End Sub


    Private Sub txtSearchAccountName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchAccountName.TextChanged

        myDataView.RowFilter = "CustomerName Like '%" & txtSearchAccountName.Text & "%'"
        dgSearch.DataSource = myDataView

    End Sub

    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged

        myDataView.RowFilter = "CityName Like '%" & txtSearchCity.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

    Private Sub CalculateBillAmount()
        Dim dgvRow As DataGridViewRow
        Dim dblReceivedAmount As Double
        Dim dblKasarAmount As Double

        For Each dgvRow In dgReceiptDetail.Rows
            If dgvRow.Cells(GRID_DETAIL_ROW_STATUS).Value <> GridRowStatus.Delete Then
                dblReceivedAmount += dgvRow.Cells(GRID_DETAIL_PENDING_AMOUNT).Value
                dblKasarAmount += dgvRow.Cells(GRID_DETAIL_KASAR_AMOUNT).Value
            End If
        Next

        txtKasarAmount.Text = Format(dblKasarAmount, "#0.00")
        txtAmount.Text = Format(dblReceivedAmount, "#0.00")
    End Sub

    Private Sub dgReceiptDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        If e.ColumnIndex = GRID_DETAIL_PENDING_AMOUNT Then
            If dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value < CDbl(dgReceiptDetail.Item(GRID_DETAIL_NET_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value) - CDbl(dgReceiptDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value) Then
                If MsgBox("Do You Want Remaining Amount To Kasar ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    dgReceiptDetail.Item(GRID_DETAIL_KASAR_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value = CDbl(dgReceiptDetail.Item(GRID_DETAIL_NET_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value) - CDbl(dgReceiptDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value) - CDbl(dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value)
                End If
            End If
        End If
        Call CalculateBillAmount()
    End Sub

#Region " Company Selected Value Change "
    Private Sub cmbCompany_SelectedValueChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If Not bolFormLoad Then
            Call GetVoucherTypeDetail()
            dtbCashAccount = oCashData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            intCashAccountCode = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, cmbCompany.SelectedValue)
            txtCashAccount.Tag = intCashAccountCode
            oCashEnt = oCashData.SelectSingleRecord(intCashAccountCode)
            If oCashEnt IsNot Nothing Then
                txtCashAccount.Text = oCashEnt.Name
            Else
                txtCashAccount.Tag = 0
                txtCashAccount.Text = ""
            End If

            Call GetAccountBalance()
        End If
    End Sub
#End Region

    Private Sub dtpReceiptDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not bolFormLoad Then
            If bolAddRecord Then
                If ObjInfoCtl.AllowUserBackDatedEntry = CONST_NO Then
                    If dtpDocumentDate.Text < Date.Today Then
                        Call MsgBox("Back Dated Entry Prohibited...!", MsgBoxStyle.Critical, Me.Text)
                        dtpDocumentDate.Text = Date.Today
                        dtpDocumentDate.Focus()
                    End If
                End If
            End If

            Call GetAccountBalance()
        End If
    End Sub

    Private Sub dgReceiptDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgReceiptDetail.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
        ElseIf e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                dgReceiptDetail.Item(GRID_DETAIL_ROW_STATUS, dgReceiptDetail.CurrentRow.Index).Value = GridRowStatus.Delete
                dgReceiptDetail.Rows(dgReceiptDetail.CurrentRow.Index).Visible = False

                Call CalculateBillAmount()
            End If
        End If
    End Sub

#Region " TextBox Keyup Event "
    Private Sub txtBillNo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBillNo.GotFocus
        If txtBillNo.Text = "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCustomerHelp = False
            bolBillHelp = True

            SearchControl.dtTable = dtbPendingBill
            SearchControl.HelpField = "DocumentNo"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(GRID_PENDING_BILL_CODE).Visible = False
            SearchControl.SearchGridNew.Columns(GRID_PENDING_BILL_VOCHERTYPE).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()

        End If
    End Sub
#End Region

#Region " Button Detail Add "

    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click
        Dim btyRowPosition As Byte
        If Val(txtPendingAmount.Text) <> 0 Then
            dgReceiptDetail.Rows.Add(1)
            btyRowPosition = dgReceiptDetail.RowCount - 1
            dgReceiptDetail.Item(GRID_DETAIL_ROW_STATUS, btyRowPosition).Value = GridRowStatus.Add
            dgReceiptDetail.Item(GRID_DETAIL_CODE, btyRowPosition).Value = 0
            dgReceiptDetail.Item(GRID_DETAIL_HEADERCODE, btyRowPosition).Value = txtBillNo.Tag
            dgReceiptDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, btyRowPosition).Value = intBillVoucherType
            dgReceiptDetail.Item(GRID_DETAIL_DATE, btyRowPosition).Value = dtpBillDate.Value
            dgReceiptDetail.Item(GRID_DETAIL_DOCUMENTNO, btyRowPosition).Value = txtBillNo.Text
            dgReceiptDetail.Item(GRID_DETAIL_NET_AMOUNT, btyRowPosition).Value = Val(txtBillAmount.Text)
            dgReceiptDetail.Item(GRID_DETAIL_RETURN_AMOUNT, btyRowPosition).Value = Val(txtReturnAmount.Text)
            dgReceiptDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, btyRowPosition).Value = Val(txtPaidAmount.Text)
            dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, btyRowPosition).Value = Val(txtPendingAmount.Text)
            dgReceiptDetail.Item(GRID_DETAIL_KASAR_AMOUNT, btyRowPosition).Value = Val(txtDiscountAmount.Text)

            Call CalculateBillAmount()
            Call ResetBillDetailControls()

            If MsgBox("Do You Want To Settle Another Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                Call txtBillNo.Focus()
            Else
                txtAmount.Focus()
            End If

            btnDetailAdd.Enabled = False
            txtPendingAmount.Enabled = False
            txtDiscountAmount.Enabled = False

        End If
    End Sub

#End Region

    Private Sub txtBillNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBillNo.LostFocus
        If txtBillNo.Text = "" Then
            txtNotes.Focus()
        End If
    End Sub
    Private Sub SendSalesSMS()
        Dim OSMSData As New Business.SMSSettings
        Dim oSMSEnt As New Entities.SMSSettings
        Dim strSMSText As String
        Try
            strSMSText = "Thanks For Payment. We have Credited Your Account With INR " & Format(CDbl(txtAmount.Text), "#0.00") & " " & ObjInfoCtl.strCompanyName

            If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
                If Not ObjInfoCtl.SendSMSViaSIM(oCustomerEnt.MobileNo, strSMSText) Then
                    Call MsgBox("SMS Send Failed..")
                End If
            Else
                If Not ObjInfoCtl.SendSMSViaInternet(oCustomerEnt.MobileNo, strSMSText, "Trans") Then

                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged
        If bolPanelHideByEscape Then
            If bolCustomerHelp Then
                txtAccount.Text = ""
                txtAccount.Tag = 0
                txtAccount.Focus()
                Exit Sub
            End If
        End If
    End Sub

    Private Sub txtNotes_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNotes.KeyPress
        If Asc(e.KeyChar) = 13 Then
            Call btnSave_Click(Me, New EventArgs)
        End If
    End Sub

    Private Sub dtpDocumentDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDocumentDate.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            txtAccount.Focus()
        End If
    End Sub 

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        PrintVoucher()
    End Sub
End Class