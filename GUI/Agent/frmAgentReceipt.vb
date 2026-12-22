#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmAgentReceipt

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

    Const GRID_COLUMN_BP_CODE As Byte = 0
    Const GRID_COLUMN_BP_DATE As Byte = 1
    Const GRID_COLUMN_BP_DOCUMENTNO As Byte = 2
    Const GRID_COLUMN_BP_CUSTOMER As Byte = 3
    Const GRID_COLUMN_BP_CITY As Byte = 4
    Const GRID_COLUMN_BP_AMOUNT As Byte = 5
    Const GRID_COLUMN_BP_CHEQUENO As Byte = 6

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

#Region " Private Properties & Methods "

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer

    Dim intSelectedCode As Integer

    Dim oData As New Business.BankReceipt
    Dim oEnt As New Entities.BankReceipt

    Dim dtbBankReceipt As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim oSupData As New Business.Supplier
    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim dtbAccountLedger As DataTable

    Dim oBankAccountData As New Business.BankMaster
    Dim oBankAccountEnt As New Entities.BankMaster


    Dim oChequeData As New Business.ChequeHeader

    Dim OGetRecordSet As New Business.GetRecordSet

    Dim dtbCompany As New DataTable
    Dim dtbSearchCompany As New DataTable
    Dim dtbAccount As New DataTable
    Dim dtbSup As New DataTable
    Dim dtbCity As New DataTable
    Dim dtbBankAccount As New DataTable
    Dim dtbPendingBill As New DataTable

    Dim bolBankAccountHelp As Boolean = False
    Dim bolAccountHelp As Boolean = False
    Dim bolSupHelp As Boolean = False
    Dim bolBillHelp As Boolean = False

    Dim myDataView As DataView

    'Document No Variables

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolFormLoad As Boolean = True

    Dim oSettlementData As New Business.SettlementAllocationDetail
    Dim oSettlementEnt As New Entities.SettlementAllocationDetail
    Dim dtbSettlementData As DataTable


    Dim intBankChargesAccount As Integer
    Dim intKasarAccount As Integer
    Dim intCompanyCode As Integer

    Dim intBillVoucherType As Integer

    Dim bolPanelHideByEscape As Boolean = False

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbSearchCompany = oCompanyData.SelectAllRecord()


            If dtbCompany IsNot Nothing Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .ValueMember = "CompanyCode"
                    .DisplayMember = "CompanyName"
                    .SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If


            dtbSup = oSupData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue) 
            dtbBankAccount = oBankAccountData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            Call ResetControls()

            bolFormLoad = False
            SetToolBarButton(frmMode.Add)

            If _drillDownCode <> 0 Then
                'GetRecordDetail(_drillDownCode)
                bolAddRecord = False
                bolEditRecord = True
                intSelectedCode = _drillDownCode
                Call GetRecordDetail(intSelectedCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If

            dtpBillDate.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frmBankReceipt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form

        If e.KeyCode = Keys.F7 Then
            If bolBankAccountHelp Then
                frmMaster = New frmBank
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbBankAccount = oBankAccountData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchControl.dtTable = dtbBankAccount
                    SearchControl.HelpField = "BankName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Bank Help"
                    lblInstruction.Text = "Press F7 For Create New Bank." 
                End If
            ElseIf bolSupHelp Then

                frmMaster = New frmSupplier
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSup = oSupData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchControl.dtTable = dtbSup
                    SearchControl.HelpField = "SupplierName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Supplier Help"
                    lblInstructions.Text = "Press F7 For Supplier."


                End If
            ElseIf bolAccountHelp Then

                frmMaster = New frmCustomer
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
            If bolAccountHelp Then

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
                    lblInstructions.Text = "Press F7 For Supplier, F8 For General Account."


                End If
            End If

        End If

        If e.KeyCode = Keys.Escape Then
            If pnlHelpGrid.Visible Then
                bolPanelHideByEscape = True
                pnlHelpGrid.Visible = False
                pnlHelpGrid.SendToBack()
                bolPanelHideByEscape = False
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
    Private Sub ResetControls()

        With Me

            .dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpChequeDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .cmbCompany.Enabled = True

            .TabControlMain.SelectedTab = TabControlMain.TabPages(0)

            .txtBankAccount.Tag = 0
            .txtBankAccount.Text = ""

            .dgReceiptDetail.RowCount = 0
            .dgReceiptDetail.Rows.Clear()

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            .txtChequeNo.Tag = 0
            .txtChequeNo.Text = ""
            .txtTotalDiscountAmount.Text = 0
            .txtNotes.Text = ""
            .txtFrom.Tag = 0
            .txtFrom.Text = ""
            .txtAmount.Text = ""
            .cmbPaymentMode.SelectedIndex = BankReceiptPaymentType.Cheque 
            .txtBankCharges.Text = "" 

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

            OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_BANK_RECEIPT)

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

                strDocumentNo = Format(CInt(oData.SelectMaxBillNo(cmbCompany.SelectedValue, _
                                                               ObjInfoCtl.YearCode, _
                                                               CONST_VOUCHERTYPE_BANK_RECEIPT _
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

#Region " Company Selected Value Change "
    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If Not bolFormLoad Then
            Call GetVoucherTypeDetail()
            Call GetCustomerWisePendingCreditBills()
        End If
    End Sub
#End Region

#Region " Get Account Balance "


    Private Sub GetAccountBalance()
        Try
            lblAccountBalance.Text = ""
            If txtAccount.Tag <> 0 Then

                dtbAccountLedger = oAccountData.AccountBalanceLegal(txtAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                If dtbAccountLedger IsNot Nothing Then
                    lblAccountBalance.Visible = True
                    If dtbAccountLedger.Rows(0)("NetAmount") <> 0 Then
                        lblAccountBalance.Text = Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) & IIf(dtbAccountLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                    End If
                End If

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Methods "

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Dim dtFrom As New DataTable
        Dim dtbCheck As New DataTable
        Dim oGetReportData As New Business.GetRecordSet
        Try

            oEnt = oData.SelectSingleRecord(intPassCode)


            With Me

                .cmbCompany.Enabled = False
                .cmbCompany.SelectedValue = oEnt.CompanyCode

                .dtpDocumentDate.Text = Format(oEnt.DocumentDate, "dd/MM/yyyy")
                .dtpChequeDate.Text = Format(oEnt.ChequeDate, "dd/MM/yyyy")

                'Bank Account
                .txtBankAccount.Tag = oEnt.BankCode
                oBankAccountEnt = oBankAccountData.SelectSingleRecord(oEnt.BankCode)
                If oBankAccountEnt IsNot Nothing Then
                    .txtBankAccount.Text = oBankAccountEnt.Name
                Else
                    .txtBankAccount.Text = ""
                End If

                'Party Account
                .txtAccount.Tag = oEnt.AccountCode
                oAccountEnt = oAccountData.SelectSingleRecord(oEnt.AccountCode)
                If oAccountEnt IsNot Nothing Then
                    .txtAccount.Text = oAccountEnt.Name
                Else
                    .txtAccount.Text = ""
                End If
                strSql = " SELECT transalesheader.SALESMANCODE,mstsupplier.Name FROM transalesheader inner join mstsupplier on transalesheader.SALESMANCODE=mstsupplier.code  where customercode= " & oEnt.AccountCode & ""
                dtFrom = oGetReportData.OpenRecordSet(strSql)

                If dtFrom IsNot Nothing Then
                    .txtFrom.Tag = dtFrom.Rows(0)(0).ToString()
                    .txtFrom.Text = dtFrom.Rows(0)(1).ToString()
                Else
                    .txtFrom.Text = "" 
                End If
                Call GetCustomerWisePendingCreditBills()

                'Settlement allocationDetail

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

                .txtTotalDiscountAmount.Text = oEnt.KasarAmount

                .txtChequeNo.Text = oEnt.ChequeNo

                .txtNotes.Text = oEnt.Notes

                .txtAmount.Text = Format(oEnt.Amount, "#0.00")
                lblDocumentNo.Text = oEnt.DocumentNoPrefix & oEnt.DocumentNo & oEnt.DocumentNoSufix
                strDocumentNo = oEnt.DocumentNo
                DocumentNoPrefix = oEnt.DocumentNoPrefix
                DocumentNoSufix = oEnt.DocumentNoSufix

                .cmbPaymentMode.SelectedIndex = oEnt.Mode
                .txtBankCharges.Text = Format(oEnt.BankCharges, "#0.00")

            End With

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean
        Dim objDBError As New DBError
        Dim RetVal As Boolean = True
        Try

            If ValidateData() Then
                With oEnt

                    .AccountCode = txtAccount.Tag
                    .Amount = CDbl(txtAmount.Text)
                    .BankCode = txtBankAccount.Tag
                    .ChequeDate = CDate(dtpChequeDate.Text)
                    .ChequeNo = txtChequeNo.Text
                    .CompanyCode = cmbCompany.SelectedValue
                    .DocumentDate = Format(CDate(dtpDocumentDate.Text), "yyyy-MM-dd")
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix
                    .Notes = txtNotes.Text
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = CONST_VOUCHERTYPE_BANK_RECEIPT
                    .YearCode = ObjInfoCtl.YearCode
                    .Mode = cmbPaymentMode.SelectedIndex
                    .BankCharges = Val(txtBankCharges.Text)
                    .AgainstBillCode = 0
                    .KasarAmount = txtTotalDiscountAmount.Text
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt, intBankChargesAccount, intKasarAccount)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode

                        For intLoop As Integer = 0 To dgReceiptDetail.RowCount - 1
                            If dgReceiptDetail.Item(GRID_DETAIL_ROW_STATUS, intLoop).Value = GridRowStatus.Add Then


                                With oSettlementEnt
                                    .AgainstCode = dgReceiptDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value
                                    .AgainstVoucherTypeCode = dgReceiptDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, intLoop).Value
                                    .Amount = dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value
                                    .HeaderCode = intSelectedCode
                                    .UserCode = ObjInfoCtl.UserCode
                                    .VoucherTypeCode = CONST_VOUCHERTYPE_BANK_RECEIPT
                                    .KasarAmount = dgReceiptDetail.Item(GRID_DETAIL_KASAR_AMOUNT, intLoop).Value
                                End With

                                objDBError = oSettlementData.InsertRecord(oSettlementEnt)
                                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Function
                                    DialogResult = Windows.Forms.DialogResult.Cancel
                                End If
                            End If
                        Next



                        If MessageBox.Show("Record Added Successfully... !" & vbCr & "Do You Want To Print Voucher ?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.Yes Then
                            Call PrintVoucher()
                        End If

                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                Else

                    objDBError = oData.UpdateRecord(oEnt, intBankChargesAccount, intKasarAccount)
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
                                    .VoucherTypeCode = CONST_VOUCHERTYPE_BANK_RECEIPT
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
            Else
                RetVal = False
            End If

            Return RetVal
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

#Region " Validate Data "

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True
        Dim oAccountSetup As New Business.AccountSetup


        'If CDate(dtpDocumentDate.Text) < ObjInfoCtl.datYearStartDate Then
        '    RetVal = False
        '    Call MsgBox("Bill Date Not In Financial Year")
        '    dtpDocumentDate.Focus()
        '    Return RetVal
        'End If

        'If CDate(dtpDocumentDate.Text) > ObjInfoCtl.datYearEndDate Then
        '    RetVal = False
        '    Call MsgBox("Bill Date Not In Financial Year")
        '    dtpDocumentDate.Focus()
        '    Return RetVal
        'End If

        If txtBankAccount.Tag = 0 Then
            Call MsgBox("Please Select Bank Account..!", MsgBoxStyle.Information, Me.Text)
            txtBankAccount.Focus()
            RetVal = False
            Return RetVal
        End If

        If txtAccount.Tag = 0 Then
            Call MsgBox("Please Select Party Account..!", MsgBoxStyle.Information, Me.Text)
            txtAccount.Focus()
            RetVal = False
            Return RetVal
        End If

        If Val(txtAmount.Text) <= 0 Then
            Call MsgBox("Please Enter Proper Amount..!", MsgBoxStyle.Information, Me.Text)
            txtAmount.Focus()
            RetVal = False
            Return RetVal
        End If

        intBankChargesAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CardChargesAccount, cmbCompany.SelectedValue)
        If intBankChargesAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Bank/Card Charges Account...!")
            Return RetVal
        End If

        intKasarAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.BadDebtsAccount, cmbCompany.SelectedValue)
        If intKasarAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Kasar Account...!")
            Return RetVal
        End If



        Return RetVal

    End Function

#End Region

#End Region

#Region " Toolbar Button Events "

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BP_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BP_CODE, dgSearch.CurrentRow.Index).Value)
        oEnt = oData.SelectSingleRecord(intSelectedCode)

        If intSelectedCode Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_BP_CODE, dgSearch.CurrentRow.Index).Value
            If ObjInfoCtl.UserType <> 0 Then
                MsgBox("Please contact admin for delete record")
                Exit Sub
            End If
            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                objDBError = oData.DeleteRecord(intSelectedCode)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    Call LoadDataInGrid()
                End If

            End If
        End If

    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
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

            intLedgerHeaderCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BP_CODE, dgSearch.CurrentRow.Index).Value)

            dtbJVData = oAccountData.PrintLedgerJV(intLedgerHeaderCode, CONST_ENTRYTYPE_LEGAL)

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

        If SaveData() Then
            SetToolBarButton(frmMode.Add)
            bolAddRecord = True
            bolEditRecord = False
        End If

    End Sub
#End Region

#End Region

#Region " Control Events "

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            SetToolBarButton(frmMode.Search)
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region " Search Tab "

    Private Sub LoadDataInGrid()

        Try
            dtbBankReceipt = New DataTable
            dtbBankReceipt = oData.SelectAllRecord(ObjInfoCtl.YearCode, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbBankReceipt)

            dgSearch.Columns(GRID_COLUMN_BP_CODE).DataPropertyName = dtbBankReceipt.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_BP_DATE).DataPropertyName = dtbBankReceipt.Columns("DocumentDate").ToString
            dgSearch.Columns(GRID_COLUMN_BP_DOCUMENTNO).DataPropertyName = dtbBankReceipt.Columns("DocumentNo").ToString
            dgSearch.Columns(GRID_COLUMN_BP_CUSTOMER).DataPropertyName = dtbBankReceipt.Columns("AccountName").ToString
            dgSearch.Columns(GRID_COLUMN_BP_CITY).DataPropertyName = dtbBankReceipt.Columns("CityName").ToString
            dgSearch.Columns(GRID_COLUMN_BP_AMOUNT).DataPropertyName = dtbBankReceipt.Columns("Amount").ToString
            dgSearch.Columns(GRID_COLUMN_BP_CHEQUENO).DataPropertyName = dtbBankReceipt.Columns("ChequeNo").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearchRefresh.Click
        Call LoadDataInGrid()
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BP_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BP_CODE, e.RowIndex).Value)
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

    'Private Sub btnBankHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '    If dtbBankAccount.Rows.Count > 0 Then

    '        pnlHelpGrid.Visible = True
    '        pnlHelpGrid.BringToFront()

    '        bolAccountHelp = False
    '        bolBankAccountHelp = True
    '        bolBillHelp = False

    '        SearchControl.dtTable = dtbBankAccount


    '        SearchControl.HelpField = "AccountNo"

    '        SearchControl.LoadDataTableData = True
    '        SearchControl.SearchGridNew.Columns(0).Visible = False

    '        SearchControl.txtSearch.Text = ""
    '        SearchControl.txtSearch.Focus()
    '        lblHelpName.Text = "Bank Account Help"
    '        lblInstruction.Text = "Press F7 To Add New Bank Account"

    '    Else
    '        Call MsgBox("No Records Found for Bank Account...!!!")
    '        Exit Sub

    '    End If
    'End Sub

    Private Sub btnAccountHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbAccount.Rows.Count > 0 Then


        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()


        If bolBankAccountHelp Then
            txtBankAccount.Tag = 0
            txtBankAccount.Text = ""
            txtBankAccount.Focus()
            Exit Sub
        End If

        If bolAccountHelp Then
            txtAccount.Tag = 0
            txtAccount.Text = ""

            txtAccount.Focus()
            Exit Sub
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        Dim dtbBankLedger As DataTable

        If bolAccountHelp Then

            txtAccount.Tag = r(0)
            txtAccount.Text = r(1) 
            Call GetAccountBalance()
            Call GetCustomerWisePendingCreditBills()
            If oCustomerEnt IsNot Nothing Then
                If oCustomerEnt.ReceiptMode = CONST_RECEIPT_PAYMENT_MODE_BILLTOBILL Then
                    pnlBankPaymentDetail.Enabled = True
                    txtBillNo.Focus()
                    Exit Sub
                Else
                    pnlBankPaymentDetail.Enabled = False
                    txtAmount.Focus()
                    txtAmount.Select()
                End If
            Else
                txtAmount.Focus()
                txtAmount.Select()
            End If
        ElseIf bolSupHelp Then

            txtFrom.Tag = r(0)
            txtFrom.Text = r(1)
            txtAccount.Focus()
        ElseIf bolBankAccountHelp Then

            txtBankAccount.Tag = r(0)
            txtBankAccount.Text = r(1)

            dtbBankLedger = oAccountData.AccountBalanceLegal(txtBankAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            If dtbBankLedger IsNot Nothing Then
                lblBankBalace.Visible = True
                If dtbBankLedger.Rows(0)("NetAmount") <> 0 Then
                    lblBankBalace.Text = Math.Abs(dtbBankLedger.Rows(0)("NetAmount")) & IIf(dtbBankLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                Else
                    lblBankBalace.Text = ""
                End If
            End If
            txtFrom.Focus()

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

        End If

        lblInstruction.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Amount Validated "
    Private Sub txtAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.Validated
        If Val(txtAmount.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtAmount.Text), "##,###.00")
        End If
    End Sub
#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchAccountName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchAccountName.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchAccountName.Text.ToString.Replace("[", "")
        myDataView.RowFilter = "AccountName Like '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView

    End Sub

    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchCity.Text.ToString.Replace("[", "")
        myDataView.RowFilter = "CityName Like '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchReceiptNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchReceiptNo.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchReceiptNo.Text.ToString.Replace("[", "")

        myDataView.RowFilter = "DocumentNo Like '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchChequeNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchChequeNo.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchChequeNo.Text.ToString.Replace("[", "")

        myDataView.RowFilter = "ChequeNo Like '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchNetAmount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchNetAmount.TextChanged
        If txtSearchNetAmount.Text <> "" Then
            myDataView.RowFilter = "Amount = " & Val(txtSearchNetAmount.Text) & ""
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

    End Sub

    Private Sub txtSearchDate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDate.TextChanged
        If txtSearchDate.Text <> "" Then
            myDataView.RowFilter = "DocumentDate = '" & txtSearchDate.Text & "'"
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If
    End Sub

#End Region

    Private Sub cmbPaymentMode_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbPaymentMode.SelectedIndexChanged
        If Not bolFormLoad Then
            Select Case cmbPaymentMode.SelectedIndex
                Case BankReceiptPaymentType.Cash
                    pnlBankPaymentDetail.Visible = False
                Case BankReceiptPaymentType.Cheque
                    pnlBankPaymentDetail.Visible = True
                    pnlBankPaymentDetail.Enabled = True
                    lblPaymentMode.Text = "Cheque No"
                    lblPaymentDate.Text = "Cheque Date"
                    txtChequeNo.Focus()
                Case BankReceiptPaymentType.DD
                    pnlBankPaymentDetail.Visible = True
                    pnlBankPaymentDetail.Enabled = True
                    lblPaymentMode.Text = "DD No"
                    lblPaymentDate.Text = "DD Date"
                    txtChequeNo.Focus()
                Case BankReceiptPaymentType.NEFT
                    pnlBankPaymentDetail.Visible = True
                    pnlBankPaymentDetail.Enabled = True
                    lblPaymentMode.Text = "Order No"
                    lblPaymentDate.Text = "Date"
                    txtChequeNo.Focus()
                Case BankReceiptPaymentType.RTGS
                    pnlBankPaymentDetail.Visible = True
                    pnlBankPaymentDetail.Enabled = True
                    lblPaymentMode.Text = "Order No"
                    lblPaymentDate.Text = "Date"
                    txtChequeNo.Focus()
                Case BankReceiptPaymentType.Card
                    pnlBankPaymentDetail.Visible = False
            End Select
        End If
    End Sub

    Private Sub txtBankCharges_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBankCharges.Validated
        If Val(txtBankCharges.Text) > 0 Then
            txtBankCharges.Text = Format(CDbl(txtBankCharges.Text), "#0.00")
        Else
            txtBankCharges.Text = Format(0, "#0.00")
        End If
    End Sub

#Region " Get CustomerWise Pending Bills "

    Private Sub GetCustomerWisePendingCreditBills()
        Dim strSql As String
        Dim ORecordSet As New Business.GetRecordSet


        Try

            oCustomerEnt = oCustomerData.SelectSingleRecord(txtAccount.Tag)

            If oCustomerEnt IsNot Nothing Then

                If oCustomerEnt.ReceiptMode = CONST_RECEIPT_PAYMENT_MODE_BILLTOBILL Then

                    pnlPendingBillDetail.Enabled = True

                    strSql = "SELECT    A.Code, " & _
                             "          A.VoucherTypeCode, " & _
                             "          A.DocumentNo, " & _
                             "          A.DocumentDate, " & _
                             "          A.NetAmount, " & _
                             "          A.ReturnAmount, " & _
                             "          A.SettleAmount, " & _
                             "          A.NetAmount - A.SettleAmount - A.ReturnAmount As PendingAmount, " & _
                             "          0 As KasarAmount " & _
                             "FROM      (   SELECT  tranSalesHeader.Code, " & _
                             "                  tranSalesHeader.VoucherTypeCode, " & _
                             "                  tranSalesHeader.DocumentDate, " & _
                             "                  tranSalesHeader.DocumentNoPrefix+''+ tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                             "                  (tranSalesHeader.NetAmount - tranSalesHeader.ReceivedAmount - tranSalesHeader.ReceivedAmountCard) As NetAmount,  " & _
                             "                  ISNULL((SELECT SUM(tranSalesReturnDetail.Amount) " & _
                             "                          FROM   tranSalesReturnDetail " & _
                             "                          WHERE  tranSalesReturnDetail.SalesCode = tranSalesHeader.Code) " & _
                             "                  ,0) As ReturnAmount, " & _
                             "                  ISNULL((SELECT SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                             "                          FROM    mstSettlementAllocationDetail " & _
                             "                          WHERE   mstSettlementAllocationDetail.AgainstCode = tranSalesHeader.Code " & _
                             "                                  AND mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranSalesHeader.VoucherTypeCode  " & _
                             "                  ),0) As SettleAmount  " & _
                             "          FROM    tranSalesHeader " & _
                             "          WHERE   tranSalesHeader.CompanyCode = " & cmbCompany.SelectedValue & " " & _
                             "                  AND tranSalesHeader.NetAmount > 0 " & _
                             "                  AND tranSalesHeader.SalesType = " & CONST_SALESTYPE_CREDIT & " " & _
                             "                  AND tranSalesHeader.CustomerCode = " & txtAccount.Tag & " AND tranSalesHeader.SalesManCode = " & txtFrom.Tag & " " & _
                             "          ) As A  " & _
                             "WHERE     A.NetAmount - A.SettleAmount - A.ReturnAmount  > 0 " & _
                             "ORDER BY  A.DocumentDate"

                    dtbPendingBill = ORecordSet.OpenRecordSet(strSql)

                End If
            Else
                pnlPendingBillDetail.Enabled = False

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Print Voucher "
    Private Sub PrintVoucher()
        Dim dtbReportData As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSql As String
        Dim strAmountInWord As String

        Try

            strSql = "Select	tranBankEntry.Code, " & _
                     "          tranBankEntry.DocumentDate, " & _
                     "          tranBankEntry.DocumentNoPrefix+''+tranBankEntry.DocumentNo+''+tranBankEntry.DocumentNoSufix As DocumentNo, " & _
                     "          ISNULL(mstAccount.Name,'') As AccountName, " & _
                     "          mstAccount.Address1 As Address1,  " & _
                     "          mstAccount.Address2 As Address2,  " & _
                     "          ISNULL(mstCity.Name,'') As CityName,  " & _
                     "          ISNULL(mstCity.PinCode,'') As PinCode,  " & _
                     "          tranBankEntry.Amount, " & _
                     "          tranBankEntry.Notes, " & _
                     "          tranBankEntry.ChequeNo, " & _
                     "          tranBankEntry.ChequeDate, " & _
                     "          ISNULL(mstCompany.Name,'') As CompanyName, mstCompany.Address1 As CompanyAddress1, mstCompany.Address2 As CompanyAddress2,mstCity.Name as CompanyCity,mstCompany.Pincode as CompanyPinCode,mstCompany.STNo as CompanySTNo ,mstbank.Name as BankName, " & _
                     "        mstSupplier.Name as SupplierName,mstSupplier.STNO as SupplierGST,mstCity1.Name AS SupplierCity,mstCustomer.GSTNO AS GST, (CASE WHEN mstSettlementAllocationDetail.AgainstVoucherTypeCode IN (99,100) THEN tranOpeningBalance.DocumentDate ELSE tranSalesHeader.DocumentDate END) AS BillDate, " & _
                     "          (Case when mstSettlementAllocationDetail.AgainstVoucherTypeCode IN (99,100) THEN  'Opening Balance' ELSE tranSalesHeader.DocumentNo END) As BillNo,  " & _
                     "          (CASE WHEN mstSettlementAllocationDetail.AgainstVoucherTypeCode IN (99,100) THEN tranOpeningBalance.Amount ELSE tranSalesHeader.NetAmount END) AS BillAmount,  " & _
                     "          ISNULL((SELECT SUM(tranSalesReturnDetail.Amount)  " & _
                     "                  FROM      tranSalesReturnDetail " & _
                     "                  WHERE     tranSalesReturnDetail.SalesCode = tranSalesHeader.Code)  " & _
                     "          ,0) As ReturnAmount,  " & _
                     "          mstsettlementallocationdetail.Amount As SettleAmount,  " & _
                     "          mstsettlementallocationdetail.KasarAmount As BillKasarAmount  " & _
                     "FROM      tranBankEntry " & _
                     "          LEFT JOIN mstAccount ON tranBankEntry.AccountCode = mstAccount.Code  " & _
                     "          LEFT JOIN mstCity ON mstAccount.CityCOde = mstCity.Code  " & _
                     "          LEFT JOIN mstCompany ON tranBankEntry.CompanyCode = mstCompany.Code  " & _
                     "          LEFT JOIN mstSettlementAllocationDetail On tranBankEntry.Code = mstSettlementAllocationDetail.HeaderCode " & _
                     "          LEFT JOIN tranSalesHeader ON mstsettlementallocationdetail.AgainstCode = tranSalesHeader.Code And mstsettlementallocationdetail.AgainstVoucherTypeCode = tranSalesHeader.VoucherTypeCode   " & _
                     "          LEFT JOIN mstSupplier ON tranSalesHeader.salesmanCode = mstSupplier.Code And mstsettlementallocationdetail.AgainstVoucherTypeCode = tranSalesHeader.VoucherTypeCode   " & _
                     "          LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code   " & _
                     "          LEFT JOIN tranOpeningBalance ON mstSettlementAllocationDetail.AgainstCode = tranOpeningBalance.Code And mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                     "          LEFT JOIN mstCity as mstCity1 ON mstSupplier.CityCOde = mstCity1.Code  " & _
                     "          LEFT JOIN mstbank  ON tranBankEntry.BankCode = mstbank.Code  " & _
                     "WHERE     tranBankEntry.Code = " & intSelectedCode

            dtbReportData = OReportData.OpenRecordSet(strSql)

            If dtbReportData IsNot Nothing Then


                Dim strCompanyName As String
                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "AgentReceipt.rdlc"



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

        txtTotalDiscountAmount.Text = Format(dblKasarAmount, "#0.00")
        txtAmount.Text = Format(dblReceivedAmount, "#0.00")
    End Sub

    Private Sub dgReceiptDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgReceiptDetail.CellEndEdit
        If e.ColumnIndex = GRID_DETAIL_PENDING_AMOUNT Then
            If dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value < CDbl(dgReceiptDetail.Item(GRID_DETAIL_NET_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value) - CDbl(dgReceiptDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value) Then
                If MsgBox("Do You Want Remaining Amount To Kasar ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    dgReceiptDetail.Item(GRID_DETAIL_KASAR_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value = CDbl(dgReceiptDetail.Item(GRID_DETAIL_NET_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value) - CDbl(dgReceiptDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value) - CDbl(dgReceiptDetail.Item(GRID_DETAIL_PENDING_AMOUNT, dgReceiptDetail.CurrentRow.Index).Value)
                End If
            End If
        End If
        Call CalculateBillAmount()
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

            bolAccountHelp = False
            bolBankAccountHelp = False
            bolBillHelp = True
            bolSupHelp = False
            SearchControl.dtTable = dtbPendingBill
            SearchControl.HelpField = "DocumentNo"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(GRID_PENDING_BILL_CODE).Visible = False
            SearchControl.SearchGridNew.Columns(GRID_PENDING_BILL_VOCHERTYPE).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()

        End If
    End Sub
    Private Sub txtAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtAccount.Text <> "" Then
            Dim oGetReportData As New Business.GetRecordSet
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolAccountHelp = True
            bolBankAccountHelp = False
            bolBillHelp = False
            bolSupHelp = False
            If txtFrom.Text <> "" Then
                strSql = "SELECT  FinalSource.AccountCode,FinalSource.AccountName,CONVERT(Decimal(15,2), ABS(ISNULL(SUM(FinalSource.NetAmount),0))) As NetAmount, "
                strSql = strSql & " (CASE WHEN ISNULL(SUM(FinalSource.NetAmount),0) > 0 THEN 'Cr.'  ELSE 'Dr.' END) As ' ',FinalSource.City ,FinalSource.MasterTypecode "
                strSql = strSql & " FROM ( SELECT mstAccount.Code As AccountCode,mstAccount.Name As AccountName,SUM(NetAmount) As NetAmount, "
                strSql = strSql & " ISNULL(mstCity.Name,'') As City  ,case when mstAccount.MasterTypecode =1 then case when  mstAccount.charttypecode=0 then 3 else  mstAccount.MasterTypecode end else  mstAccount.MasterTypecode  end as MasterTypecode "
                strSql = strSql & " FROM  mstAccount LEFT JOIN transalesheader On transalesheader.CustomerCode = mstAccount.Code  "
                strSql = strSql & " LEFT JOIN mstCity On mstAccount.CityCode = mstCity.Code WHERE   mstAccount.CompanyCode = " & ObjInfoCtl.CompanyCode & " and transalesheader.SalesManCode =" & txtFrom.Tag & "  GROUP BY mstAccount.Code,mstAccount.Name, mstCity.Name,mstAccount.MasterTypecode, mstAccount.charttypecode "
                strSql = strSql & " ) AS FinalSource GROUP BY  FinalSource.AccountCode,FinalSource.AccountName, FinalSource.City,FinalSource.MasterTypecode "
                strSql = strSql & " Order by FinalSource.AccountName "
                dtbAccount = oGetReportData.OpenRecordSet(strSql)

                SearchControl.dtTable = dtbAccount
                SearchControl.HelpField = "AccountName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False
                SearchControl.SearchGridNew.Columns(3).Visible = False
                SearchControl.txtSearch.Text = txtAccount.Text
                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "Account Help"
                lblInstructions.Text = "Press F7 For Customer, F8 For General Account."
            Else
                MsgBox("First select supplier", MsgBoxStyle.Information)
                txtFrom.Focus()
            End If
            

        End If

    End Sub
    Private Sub txtBankAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBankAccount.KeyUp

        If e.KeyCode <> Keys.Tab And txtBankAccount.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolAccountHelp = False
            bolBankAccountHelp = True
            bolBillHelp = False
            bolSupHelp = False
            SearchControl.dtTable = dtbBankAccount
            SearchControl.HelpField = "BankName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtBankAccount.Text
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
                cmbPaymentMode.Focus()
            End If

            btnDetailAdd.Enabled = False
            txtPendingAmount.Enabled = False
            txtDiscountAmount.Enabled = False

        End If
    End Sub

#End Region

    Private Sub dtpDocumentDate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDocumentDate.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            txtBankAccount.Focus()
        End If
    End Sub
    Private Sub dtpChequeDate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            txtAmount.Focus()
        End If
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolBankAccountHelp Then
                txtBankAccount.Tag = 0
                txtBankAccount.Text = ""
                txtBankAccount.Focus()
                Exit Sub
            End If

            If bolAccountHelp Then
                txtAccount.Tag = 0
                txtAccount.Text = ""

                txtAccount.Focus()
                Exit Sub
            End If

        End If

    End Sub
    Private Sub btnItemCat_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemCat.Click
        Dim frm As New frmBank
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim frm As New frmGeneralAccount
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        PrintVoucher()
    End Sub

    Private Sub txtFrom_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFrom.KeyUp
        If e.KeyCode <> Keys.Tab And txtFrom.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            bolAccountHelp = False
            bolSupHelp = True
            bolBankAccountHelp = False
            bolBillHelp = False

            SearchControl.dtTable = dtbSup
            SearchControl.HelpField = "SupplierName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(3).Visible = False
            SearchControl.txtSearch.Text = txtFrom.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"
            lblInstructions.Text = "Press F7 For Customer, F8 For General Account."

        End If
    End Sub

    Private Sub txtReturnAmount_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtReturnAmount.KeyUp
        If txtReturnAmount.Text <> "" Then
            txtPendingAmount.Text = Val(txtBillAmount.Text) - Val(txtReturnAmount.Text)
        End If
    End Sub

    Private Sub txtDiscountAmount_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDiscountAmount.KeyUp
        If txtDiscountAmount.Text <> "" Then
            If txtReturnAmount.Text <> "" Then
                txtPendingAmount.Text = (Val(txtBillAmount.Text) - Val(txtReturnAmount.Text)) - Val(txtDiscountAmount.Text)
            Else
                txtPendingAmount.Text = Val(txtBillAmount.Text) - Val(txtDiscountAmount.Text)
            End If 
        End If
    End Sub
     
End Class