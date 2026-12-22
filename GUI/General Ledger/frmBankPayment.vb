#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.Text.RegularExpressions
Imports System.IO

#End Region

Public Class frmBankPayment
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

#Region " Constant For Detail Grid "

    Const GRID_DETAIL_ROW_STATUS As Byte = 0
    Const GRID_DETAIL_CODE As Byte = 1
    Const GRID_DETAIL_HEADERCODE As Byte = 2
    Const GRID_DETAIL_VOUCHERTYPECODE As Byte = 3
    Const GRID_DETAIL_DATE As Byte = 4
    Const GRID_DETAIL_DOCUMENTNO As Byte = 5
    Const GRID_DETAIL_NET_AMOUNT As Byte = 6
    Const GRID_DETAIL_RETURN_AMOUNT As Byte = 7
    Const GRID_DETAIL_SETTLE_AMOUNT As Byte = 8
    Const GRID_DETAIL_PENDING_AMOUNT As Byte = 9
    Const GRID_DETAIL_KASAR_AMOUNT As Byte = 10

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim dtbAccountLedger As DataTable
    Dim dtbBankLedger As DataTable

    Dim oData As New Business.BankPayment
    Dim oEnt As New Entities.BankPayment

    Dim dtbBankPayament As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim OCompanyBankData As New Business.ChequeHeader
    Dim OCompanyBankEnt As New Entities.ChequeHeader

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account

    Dim oBankAccountData As New Business.BankMaster
    Dim oBankAccountEnt As New Entities.BankMaster

    Dim oSettlementData As New Business.SettlementAllocationDetail
    Dim oSettlementEnt As New Entities.SettlementAllocationDetail
    Dim dtbSettlementData As DataTable

    Dim oChequeData As New Business.ChequeHeader

    Dim OGetRecordSet As New Business.GetRecordSet

    Dim dtbCompany As New DataTable
    Dim dtbAccount As New DataTable

    Dim dtbBankAccount As New DataTable
    Dim dtbChequeDetail As New DataTable


    Dim bolBankAccountHelp As Boolean = False
    Dim bolAccountHelp As Boolean = False
    Dim bolChequeHelp As Boolean = False


    Dim myDataView As DataView

    'Document No Variables

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolFormLoad As Boolean = True

    Dim intBankChargesAccount As Integer
    Dim intBadDebtsAccount As Integer
    Dim bolFirstTime As Boolean = True

    Dim bolPanelHideByEscape As Boolean = False
#End Region

#Region " Form_Load "

    Private Sub frmBankPayment_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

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

            ElseIf bolAccountHelp Then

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
                    lblInstruction.Text = "Press F7 For Supplier, F8 For General Account."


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
                    lblInstruction.Text = "Press F7 For Supplier, F8 For General Account."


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

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()


            If dtbCompany IsNot Nothing Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .ValueMember = "CompanyCode"
                    .DisplayMember = "CompanyName"
                    .SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If

            dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            dtbBankAccount = oBankAccountData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            Call ResetControls()

            bolFormLoad = False
            SetToolBarButton(frmMode.Add)

            If _drillDownCode <> 0 Then
                'GetRecordDetail(_drillDownCode)
                bolAddRecord = False
                bolEditRecord = True
                intSelectedCode = _drillDownCode
                Call GetRecordDetail(_drillDownCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If



        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

#End Region

#Region " Reset Controls "

    Public Sub ResetControls()

        With Me

            .dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpChequeDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .cmbCompany.Enabled = True

            .TabControlMain.SelectedTab = TabControlMain.TabPages(0)

            .txtBankAccount.Tag = 0
            .txtBankAccount.Text = ""

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            .txtChequeNo.Tag = 0
            .txtChequeNo.Text = ""

            .txtNotes.Text = ""

            .txtAmount.Text = ""
            .cmbPaymentMode.SelectedIndex = BankReceiptPaymentType.Cheque

            .txtBankCharges.Text = Format(0, "#0.00")
            .txtKasarAmount.Text = Format(0, "#0.00")

            .lblAccountBalance.Text = ""
            .lblBankBalace.Text = ""

            dgPaymentDetail.RowCount = 0
            dgPaymentDetail.Rows.Clear()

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
        btnPrint.Visible = True
        btnPrintSeperator.Visible = True
        btnJV.Visible = True
        btnJVSeperator.Visible = True
        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False
            btnPrint.Visible = False
            btnPrintSeperator.Visible = False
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
            btnPrint.Visible = False
            btnPrintSeperator.Visible = False
        End If
    End Sub
#End Region

#Region " Get VoucherType Detail "

    Private Sub GetVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try

            OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_BANK_PAYMENT)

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
                                                               CONST_VOUCHERTYPE_BANK_PAYMENT _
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
        End If
    End Sub
#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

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

                'Cheque Detail
                .txtChequeNo.Tag = oEnt.ChequeCode
                .txtChequeNo.Text = oEnt.ChequeNo

                .txtNotes.Text = oEnt.Notes


                lblDocumentNo.Text = oEnt.DocumentNoPrefix & oEnt.DocumentNo & oEnt.DocumentNoSufix
                strDocumentNo = oEnt.DocumentNo
                DocumentNoPrefix = oEnt.DocumentNoPrefix
                DocumentNoSufix = oEnt.DocumentNoSufix

                .cmbPaymentMode.SelectedIndex = oEnt.Mode

                .txtBankCharges.Text = Format(oEnt.BankCharges, "#0.00")
                .txtKasarAmount.Text = Format(oEnt.KasarAmount, "#0.00")


                dtbSettlementData = oSettlementData.SelectAllRecord(intSelectedCode, oEnt.VoucherTypeCode)

                If dtbSettlementData.Rows.Count > 0 Then
                    dgPaymentDetail.RowCount = 0
                    dgPaymentDetail.Rows.Clear()

                    For intLoop As Integer = 0 To dtbSettlementData.Rows.Count - 1

                        dgPaymentDetail.Rows.Add(1)

                        dgPaymentDetail.Item(GRID_DETAIL_ROW_STATUS, intLoop).Value = GridRowStatus.Ideal
                        dgPaymentDetail.Item(GRID_DETAIL_CODE, intLoop).Value = dtbSettlementData.Rows(intLoop)("Code")
                        dgPaymentDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value = dtbSettlementData.Rows(intLoop)("AgainstCode")
                        dgPaymentDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, intLoop).Value = dtbSettlementData.Rows(intLoop)("AgainstVoucherTypeCode")
                        dgPaymentDetail.Item(GRID_DETAIL_DATE, intLoop).Value = dtbSettlementData.Rows(intLoop)("DocumentDate")
                        dgPaymentDetail.Item(GRID_DETAIL_DOCUMENTNO, intLoop).Value = dtbSettlementData.Rows(intLoop)("DocumentNo")
                        dgPaymentDetail.Item(GRID_DETAIL_NET_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("NetAmount")
                        dgPaymentDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("Amount")
                        dgPaymentDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("NetAmount") - dtbSettlementData.Rows(intLoop)("Amount")
                        dgPaymentDetail.Item(GRID_DETAIL_KASAR_AMOUNT, intLoop).Value = dtbSettlementData.Rows(intLoop)("KasarAmount")
                        dgPaymentDetail.Rows(intLoop).Selected = True

                    Next


                Else
                    dgPaymentDetail.RowCount = 0
                    dgPaymentDetail.Rows.Clear()
                End If


                .txtAmount.Text = Format(oEnt.Amount, "#0.00")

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
                    .ChequeCode = txtChequeNo.Tag
                    .ChequeDate = CDate(dtpChequeDate.Text)
                    .ChequeNo = txtChequeNo.Text
                    .CompanyCode = cmbCompany.SelectedValue
                    .DocumentDate = Format(CDate(dtpDocumentDate.Text), "yyyy-MM-dd")


                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix

                    .Notes = txtNotes.Text
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = CONST_VOUCHERTYPE_BANK_PAYMENT
                    .YearCode = ObjInfoCtl.YearCode
                    .Mode = cmbPaymentMode.SelectedIndex
                    .BankCharges = CDbl(txtBankCharges.Text)
                    .KasarAmount = CDbl(txtKasarAmount.Text)
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt, intBankChargesAccount, intBadDebtsAccount)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode

                        For intLoop As Integer = 0 To dgPaymentDetail.RowCount - 1
                            If dgPaymentDetail.Rows(intLoop).Selected Then
                                With oSettlementEnt
                                    .AgainstCode = dgPaymentDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value
                                    .AgainstVoucherTypeCode = dgPaymentDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, intLoop).Value
                                    .Amount = dgPaymentDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value
                                    .HeaderCode = intSelectedCode
                                    .UserCode = ObjInfoCtl.UserCode
                                    .VoucherTypeCode = CONST_VOUCHERTYPE_BANK_PAYMENT
                                    .KasarAmount = dgPaymentDetail.Item(GRID_DETAIL_KASAR_AMOUNT, intLoop).Value
                                End With

                                objDBError = oSettlementData.InsertRecord(oSettlementEnt)
                                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Function
                                    DialogResult = Windows.Forms.DialogResult.Cancel
                                End If

                            End If
                        Next
                        If cmbPaymentMode.SelectedIndex = BankReceiptPaymentType.Cheque Then
                            If MsgBox("Record Added Successfully...!" & vbCrLf & "Do You Want To Print Cheque ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                                cmbToolAccountPay.SelectedIndex = 1

                                Call PrintCheque()

                                pnlChequePrint.Visible = True
                                pnlChequePrint.BringToFront()
                                pnlChequePrint.Refresh()

                            End If

                        Else
                            Call MsgBox("Record Saved Successfully....!")

                        End If


                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                Else


                    objDBError = oData.UpdateRecord(oEnt, intBankChargesAccount, intBadDebtsAccount)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        If cmbPaymentMode.SelectedIndex = BankReceiptPaymentType.Cheque Then
                            If MsgBox("Record Updated Successfully...!" & vbCrLf & "Do You Want To Print Cheque ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                                cmbToolAccountPay.SelectedIndex = 1

                                Call PrintCheque()

                                pnlChequePrint.Visible = True
                                pnlChequePrint.BringToFront()
                                pnlChequePrint.Refresh()

                            End If

                        Else
                            Call MsgBox("Record Saved Successfully....!")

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

#Region " Print Cheque "
    Private Sub PrintCheque()
        Dim dtbReportData As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSql As String
        Dim strAmountInWord As String
        Dim btyAccountPay As Byte
        Dim strDate As String
        Dim Day1 As String = String.Empty
        Dim Day2 As String = String.Empty
        Dim Month1 As String = String.Empty
        Dim Month2 As String = String.Empty
        Dim Year1 As String = String.Empty
        Dim Year2 As String = String.Empty
        Dim Year3 As String = String.Empty
        Dim Year4 As String = String.Empty


        Try

            strSql = "SELECT mstAccount.Name As AccountName, " & _
                     "       '' AS AccountNameGujarati, " & _
                     "       tranBankEntry.ChequeNo AS ChequeNo,  " & _
                     "       tranBankEntry.ChequeDate As CheqeDate, " & _
                     "       tranBankEntry.Notes As Notes, " & _
                     "       '' As NotesGujarati, " & _
                     "       tranBankEntry.Amount  As ChequeAmount " & _
                     "FROM   tranBankEntry " & _
                     "       LEFT JOIN mstAccount ON tranBankEntry.AccountCode = mstAccount.Code " & _
                     "WHERE  tranBankEntry.Code = " & intSelectedCode


            dtbReportData = OReportData.OpenRecordSet(strSql)

            If dtbReportData IsNot Nothing Then

                pnlChequePrint.Visible = True
                pnlChequePrint.BringToFront()

                RViewerChequePrint.ProcessingMode = ProcessingMode.Local

                RViewerChequePrint.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_UTILITY_CHEQUE_PRINT_ENGLISH.rdlc"

                Dim p As ReportParameter()
                p = New ReportParameter(9) {}

                btyAccountPay = CONST_YES
                p(0) = New ReportParameter("AccountPay", btyAccountPay)

                strAmountInWord = OReportData.AmtInWord(dtbReportData.Rows(0)("ChequeAmount"))
                strAmountInWord = strAmountInWord.ToString.Replace("Rupees", "      ")

                p(1) = New ReportParameter("AmountInWord", strAmountInWord)

                strDate = Format(CDate(dtbReportData.Rows(0)("CheqeDate")), "ddMMyyyy")

                Dim substrings() As String = Regex.Split(strDate, "")

                For ctr As Integer = 0 To substrings.Length - 1
                    Select Case ctr
                        Case 0

                        Case 1
                            Day1 = substrings(ctr)

                        Case 2
                            Day2 = substrings(ctr)

                        Case 3
                            Month1 = substrings(ctr)

                        Case 4
                            Month2 = substrings(ctr)

                        Case 5
                            Year1 = substrings(ctr)

                        Case 6
                            Year2 = substrings(ctr)

                        Case 7
                            Year3 = substrings(ctr)
                        Case 8

                            Year4 = substrings(ctr)

                    End Select
                Next

                p(2) = New ReportParameter("Day1", Day1.ToString)
                p(3) = New ReportParameter("Day2", Day2.ToString)
                p(4) = New ReportParameter("Month1", Month1.ToString)
                p(5) = New ReportParameter("Month2", Month2.ToString)
                p(6) = New ReportParameter("Year1", Year1.ToString)
                p(7) = New ReportParameter("Year2", Year2.ToString)
                p(8) = New ReportParameter("Year3", Year3.ToString)
                p(9) = New ReportParameter("Year4", Year4.ToString)



                RViewerChequePrint.LocalReport.DataSources.Clear()
                RViewerChequePrint.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_UTILITY_CHEQUE_PRINT", dtbReportData))
                RViewerChequePrint.LocalReport.SetParameters(p)

                RViewerChequePrint.Show()
                RViewerChequePrint.Refresh()
                RViewerChequePrint.RefreshReport()

                bolFirstTime = False

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Validate Data "

    Private Function ValidateData() As Boolean

        Dim RetVal As Boolean = True
        Dim oAccountSetup As New Business.AccountSetup
        Dim oGetRecordData As New Business.GetRecordSet
        Dim strSql As String
        Dim dtbCheckNoValidate As DataTable

        Try
            If bolAddRecord Then

                If txtChequeNo.Text <> "" Then

                    strSql = "SELECT    * " & _
                             "FROM      tranBankEntry " & _
                             "WHERE     ChequeNo = '" & txtChequeNo.Text & "' And " & _
                             "          tranBankEntry.CompanyCode = " & cmbCompany.SelectedValue & " And " & _
                             "          tranBankEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_BANK_PAYMENT

                    dtbCheckNoValidate = oGetRecordData.OpenRecordSet(strSql)
                    If dtbCheckNoValidate.Rows.Count > 0 Then
                        RetVal = False
                        Call MsgBox("Cheque No Already Given...!")
                        Return RetVal
                    End If

                End If

            End If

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

            If txtBankAccount.Text = "" Then
                Call MsgBox("Please Select Bank Account..!", MsgBoxStyle.Information, Me.Text)
                'btnAccountHelp.Focus()
                txtAccount.Focus()
                RetVal = False
                Return RetVal
            End If

            If txtAccount.Text = "" Then
                Call MsgBox("Please Select Party Account..!", MsgBoxStyle.Information, Me.Text)
                'btnBankHelp.Focus()
                txtBankAccount.Focus()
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

            intBadDebtsAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.BadDebtsAccount, cmbCompany.SelectedValue)
            If intBadDebtsAccount <= 0 Then
                RetVal = False
                Call MsgBox("Account Setup Not Set For Bad Debts Account...!")
                Return RetVal
            End If

            Return RetVal
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

#End Region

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
            dtbBankPayament = New DataTable
            dtbBankPayament = oData.SelectAllRecord(ObjInfoCtl.YearCode, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbBankPayament)

            dgSearch.Columns(GRID_COLUMN_BP_CODE).DataPropertyName = dtbBankPayament.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_BP_DATE).DataPropertyName = dtbBankPayament.Columns("DocumentDate").ToString
            dgSearch.Columns(GRID_COLUMN_BP_DOCUMENTNO).DataPropertyName = dtbBankPayament.Columns("DocumentNo").ToString
            dgSearch.Columns(GRID_COLUMN_BP_CUSTOMER).DataPropertyName = dtbBankPayament.Columns("AccountName").ToString
            dgSearch.Columns(GRID_COLUMN_BP_CITY).DataPropertyName = dtbBankPayament.Columns("CityName").ToString
            dgSearch.Columns(GRID_COLUMN_BP_AMOUNT).DataPropertyName = dtbBankPayament.Columns("Amount").ToString
            dgSearch.Columns(GRID_COLUMN_BP_CHEQUENO).DataPropertyName = dtbBankPayament.Columns("ChequeNo").ToString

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

    Private Sub btnBankHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbBankAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolAccountHelp = False
            bolBankAccountHelp = True
            bolChequeHelp = False

            SearchControl.dtTable = dtbBankAccount


            SearchControl.HelpField = "AccountNo"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Bank Account Help"
            lblInstruction.Text = "Press F7 To Add New Bank Account"

        Else
            Call MsgBox("No Records Found for Bank Account...!!!")
            Exit Sub

        End If
    End Sub
    Private Sub txtBankAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBankAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtBankAccount.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolAccountHelp = False
            bolBankAccountHelp = True
            bolChequeHelp = False

            SearchControl.dtTable = dtbBankAccount
            SearchControl.HelpField = "BankName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtBankAccount.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Bank Account Help"
            lblInstruction.Text = "No Records Found for Bank Account"

        End If
    End Sub

    Private Sub btnAccountHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolAccountHelp = True
            bolBankAccountHelp = False
            bolChequeHelp = False

            SearchControl.dtTable = dtbAccount


            SearchControl.HelpField = "AccountName"


            SearchControl.txtSearch.Text = ""
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(3).Visible = False


            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"
            lblInstruction.Text = "Press F7 For Supplier, F8 For General Account"
        Else
            Call MsgBox("No Records Found for Account...!!!")
            Exit Sub
        End If
    End Sub
    Private Sub txtAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtAccount.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolAccountHelp = True
            bolBankAccountHelp = False
            bolChequeHelp = False

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtAccount.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"
            lblInstruction.Text = "Press F7 For Supplier, F8 For General Account"

        End If
    End Sub

    Private Sub btnChequeHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If dtbChequeDetail.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True

            pnlHelpGrid.BringToFront()

            bolAccountHelp = False
            bolBankAccountHelp = False
            bolChequeHelp = True

            SearchControl.dtTable = dtbChequeDetail


            SearchControl.HelpField = "ChequeNo"


            SearchControl.LoadDataTableData = True
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Text = ""

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Cheque No Help"

        Else
            Call MsgBox("No Records Found for Cheque...!!!")
            Exit Sub
        End If


    End Sub
    'Private Sub txtChequeNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtChequeNo.KeyUp
    '    If e.KeyCode <> Keys.Tab And txtChequeNo.Text <> "" Then

    '        pnlHelpGrid.Visible = True
    '        pnlHelpGrid.BringToFront()

    '        bolAccountHelp = False
    '        bolBankAccountHelp = False
    '        bolChequeHelp = True

    '        SearchControl.dtTable = dtbChequeDetail
    '        SearchControl.HelpField = "ChequeNo"
    '        SearchControl.LoadDataTableData = True
    '        SearchControl.SearchGridNew.Columns(0).Visible = False

    '        SearchControl.txtSearch.Text = txtChequeNo.Text

    '        SearchControl.txtSearch.Focus()
    '        lblHelpName.Text = "Cheque No Help"
    '        lblInstruction.Text = ""

    '    End If
    'End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()

        If bolBankAccountHelp Then
            'btnBankHelp.Focus()
            txtBankAccount.Focus()
            Exit Sub
        End If

        If bolAccountHelp Then
            'btnAccountHelp.Focus()
            txtAccount.Focus()
            dgPaymentDetail.RowCount = 0
            dgPaymentDetail.Rows.Clear()

            Exit Sub
        End If

        If bolChequeHelp Then
            'btnChequeHelp.Focus()
            txtChequeNo.Focus()
            Exit Sub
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

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Dim strSql As String
        Try




            If bolAccountHelp Then

                txtAccount.Tag = r(0)
                txtAccount.Text = r(1)

                cmbPaymentMode.Focus()

                lblInstruction.Text = ""

                Call GetAccountBalance()


                If dtbAccountLedger.Rows(0)("NetAmount") > 0 Then
                    Call GetPendingBillsDetail()
                End If

                cmbPaymentMode.Focus()

            ElseIf bolBankAccountHelp Then

                txtBankAccount.Tag = r(0)
                txtBankAccount.Text = r(1)

                strSql = "SELECT    Top 1 ChequeNo As ChequeNo " & _
                         "FROM      tranBankEntry " & _
                         "WHERE     VoucherTypeCode = " & CONST_VOUCHERTYPE_BANK_PAYMENT & " " & _
                         "          And BankCode = " & txtBankAccount.Tag & " " & _
                         "ORDER BY  tranBankEntry.Code DESC"

                dtbChequeDetail = OGetRecordSet.OpenRecordSet(strSql)

                If dtbChequeDetail.Rows.Count > 0 Then
                    txtChequeNo.Text = Format(Val(dtbChequeDetail.Rows(0)("ChequeNo")) + 1, "#000000")
                Else
                    txtChequeNo.Text = ""
                End If

                dtbBankLedger = oAccountData.AccountBalanceLegal(txtBankAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                If dtbBankLedger IsNot Nothing Then
                    If dtbBankLedger.Rows(0)("NetAmount") <> 0 Then
                        lblBankBalace.Text = Math.Abs(dtbBankLedger.Rows(0)("NetAmount")) & IIf(dtbBankLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                    Else
                        lblBankBalace.Text = ""
                    End If
                End If

                'btnAccountHelp.Focus()
                txtAccount.Focus()
                lblInstruction.Text = ""

            ElseIf bolChequeHelp Then

                txtChequeNo.Tag = r(0)
                txtChequeNo.Text = r(1)

                txtAmount.Focus()
                lblInstruction.Text = ""

            End If

            lblInstruction.Text = ""
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Get Pending Bills Detail "

    Private Sub GetPendingBillsDetail()

        Dim strSql As String
        Dim dtbData As DataTable

        Try

            dgPaymentDetail.RowCount = 0
            dgPaymentDetail.Rows.Clear()



            strSql = "SELECT    A.Code, " & _
                     "          A.VoucherTypeCode, " & _
                     "          A.DocumentDate, " & _
                     "          A.DocumentNo, " & _
                     "          A.NetAmount, " & _
                     "          A.ReturnAmount, " & _
                     "          A.SettleAmount, " & _
                     "          A.NetAmount - A.SettleAmount - A.ReturnAmount As PendingAmount, " & _
                     "          0 As KasarAmount " & _
                     "FROM      ( " & _
                     "          SELECT  tranOpeningBalance.Code, " & _
                     "                  tranOpeningBalance.VoucherTypeCode, " & _
                     "                  tranOpeningBalance.DocumentDate, " & _
                     "                  'Opening Balance' As DocumentNo, " & _
                     "                  tranOpeningBalance.Amount As NetAmount, " & _
                     "                  0 As ReturnAmount, " & _
                     "                  ISNULL((SELECT SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                     "                          FROM   mstSettlementAllocationDetail " & _
                     "                          WHERE  mstSettlementAllocationDetail.AgainstCode = tranOpeningBalance.Code " & _
                     "                                  AND mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                     "                  ),0) As SettleAmount " & _
                     "          FROM    tranOpeningBalance " & _
                     "          WHERE   tranOpeningBalance.YearCode = (Select Top 1 Code From mstYear Order By Code) AND " & _
                     "                  tranOpeningBalance.AccountCode = " & txtAccount.Tag & " AND " & _
                     "                  tranOpeningBalance.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " And " & _
                     "                  tranOpeningBalance.NTType = 1 " & _
                     "          UNION ALL" & _
                     "          SELECT  tranPurchaseHeader.Code, " & _
                     "                  tranPurchaseHeader.VoucherTypeCode, " & _
                     "                  tranPurchaseHeader.DocumentDate, " & _
                     "                  tranPurchaseHeader.ChallanNo As DocumentNo, " & _
                     "                  tranPurchaseHeader.NetAmount, " & _
                     "                  ISNULL((SELECT sum(tranPurchaseReturnHeader.NetAmount) " & _
                     "                          FROM   tranPurchaseReturnHeader " & _
                     "                          WHERE  tranPurchaseReturnHeader.DocumentNoSufix = tranPurchaseHeader.ChallanNo) " & _
                     "                  ,0) As ReturnAmount, " & _
                     "                  ISNULL((SELECT SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                     "                          FROM   mstSettlementAllocationDetail " & _
                     "                          WHERE  mstSettlementAllocationDetail.AgainstCode = tranPurchaseHeader.Code " & _
                     "                                  AND mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranPurchaseHeader.VoucherTypeCode " & _
                     "                  ),0) As SettleAmount " & _
                     "          FROM      tranPurchaseHeader " & _
                     "          WHERE  tranPurchaseHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_PURCHASE & " " & _
                     "                 AND tranPurchaseHeader.PurchaseType = " & CONST_SALESTYPE_CREDIT & "  " & _
                     "                 AND tranPurchaseHeader.SupplierCode = " & txtAccount.Tag & " " & _
                     "          UNION ALL " & _
                     "          SELECT  tranJobInHeader.Code, " & _
                     "                  tranJobInHeader.VoucherTypeCode, " & _
                     "                  tranJobInHeader.DocumentDate, " & _
                     "                  tranJobInHeader.BillNo As DocumentNo, " & _
                     "                  tranJobInHeader.NetAmount, " & _
                     "                  0 As ReturnAmount, " & _
                     "                  ISNULL((SELECT SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                     "                          FROM   mstSettlementAllocationDetail " & _
                     "                          WHERE  mstSettlementAllocationDetail.AgainstCode = tranJobInHeader.Code " & _
                     "                                  AND mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranJobInHeader.VoucherTypeCode " & _
                     "                  ),0) As SettleAmount " & _
                     "          FROM      tranJobInHeader " & _
                     "          WHERE  tranJobInHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_JOB_ORDER_IN & " " & _
                     "                 AND tranJobInHeader.BillType = " & CONST_SALESTYPE_CREDIT & "  " & _
                     "                 AND tranJobInHeader.WorkerCode = " & txtAccount.Tag & " " & _
                     ") As A " & _
                     "WHERE     A.NetAmount - A.SettleAmount - A.ReturnAmount > 0 " & _
                     "ORDER BY  A.DocumentDate"

            dtbData = OGetRecordSet.OpenRecordSet(strSql)

            If dtbData.Rows.Count > 0 Then

                For intLoop As Integer = 0 To dtbData.Rows.Count - 1
                    dgPaymentDetail.Rows.Add(1)
                    dgPaymentDetail.Item(GRID_DETAIL_ROW_STATUS, intLoop).Value = GridRowStatus.Add
                    dgPaymentDetail.Item(GRID_DETAIL_CODE, intLoop).Value = 0
                    dgPaymentDetail.Item(GRID_DETAIL_HEADERCODE, intLoop).Value = dtbData.Rows(intLoop)("Code")
                    dgPaymentDetail.Item(GRID_DETAIL_VOUCHERTYPECODE, intLoop).Value = dtbData.Rows(intLoop)("VoucherTypeCode")
                    dgPaymentDetail.Item(GRID_DETAIL_DATE, intLoop).Value = dtbData.Rows(intLoop)("DocumentDate")
                    dgPaymentDetail.Item(GRID_DETAIL_DOCUMENTNO, intLoop).Value = dtbData.Rows(intLoop)("DocumentNo")
                    dgPaymentDetail.Item(GRID_DETAIL_NET_AMOUNT, intLoop).Value = dtbData.Rows(intLoop)("NetAmount")
                    dgPaymentDetail.Item(GRID_DETAIL_RETURN_AMOUNT, intLoop).Value = dtbData.Rows(intLoop)("ReturnAmount")
                    dgPaymentDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, intLoop).Value = dtbData.Rows(intLoop)("SettleAmount")
                    dgPaymentDetail.Item(GRID_DETAIL_PENDING_AMOUNT, intLoop).Value = dtbData.Rows(intLoop)("PendingAmount")
                    dgPaymentDetail.Item(GRID_DETAIL_KASAR_AMOUNT, intLoop).Value = dtbData.Rows(intLoop)("KasarAmount")
                Next

                dgPaymentDetail.Rows(0).Selected = False

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Amount Validated "
    Private Sub txtAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.Validated

        If Val(txtAmount.Text) > Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) Then
            If MsgBox("Cheque Amount is Larger than Account Balance..! Continue ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                txtAmount.Text = Format(CDbl(Math.Abs(dtbAccountLedger.Rows(0)("NetAmount"))), "##,###.00")
            End If
        End If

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

    Private Sub txtSearchReceiptNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDocumentNo.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchDocumentNo.Text.ToString.Replace("[", "")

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

#Region " Document Date Validated "


    Private Sub dtpDocumentDate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        If Not bolFormLoad Then

            If bolAddRecord Then
                If ObjInfoCtl.AllowUserBackDatedEntry = CONST_NO Then
                    If dtpDocumentDate.Text < Format(CDate(dtpDocumentDate.Text), "dd/MM/yyyy") Then
                        Call MsgBox("Back Dated Entry Prohibited...!", MsgBoxStyle.Critical, Me.Text)
                        dtpDocumentDate.Text = Format(CDate(dtpDocumentDate.Text), "dd/MM/yyyy")
                        dtpDocumentDate.Focus()
                    End If
                End If

                dtpChequeDate.Text = CDate(dtpDocumentDate.Text)
            End If

        End If

    End Sub

#End Region

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        pnlChequePrint.Visible = False
        pnlChequePrint.SendToBack()
    End Sub

    Private Sub cmbPaymentMode_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbPaymentMode.SelectedIndexChanged

        txtChequeNo.Text = ""
        txtChequeNo.Tag = 0

        Select Case cmbPaymentMode.SelectedIndex
            Case BankReceiptPaymentType.Cash
                pnlBankPaymentDetail.Visible = False
                txtChequeNo.Tag = 0
                txtChequeNo.Text = ""
            Case BankReceiptPaymentType.Cheque
                pnlBankPaymentDetail.Visible = True
                lblPaymentMode.Text = "Cheque No"
                lblPaymentDate.Text = "Cheque Date"

                If dtbChequeDetail.Rows.Count > 0 Then
                    txtChequeNo.Text = Format(CInt(dtbChequeDetail.Rows(0)("ChequeNo")) + 1, "#000000")
                Else
                    txtChequeNo.Text = ""
                End If

            Case BankReceiptPaymentType.DD
                pnlBankPaymentDetail.Visible = True
                txtChequeNo.Tag = 0
                txtChequeNo.Text = ""
                lblPaymentMode.Text = "DD No"
                lblPaymentDate.Text = "DD Date"
            Case BankReceiptPaymentType.NEFT
                pnlBankPaymentDetail.Visible = True
                lblPaymentMode.Text = "Order No"
                lblPaymentDate.Text = "Date"
                txtChequeNo.Tag = 0
                txtChequeNo.Text = ""
            Case BankReceiptPaymentType.RTGS
                pnlBankPaymentDetail.Visible = True
                lblPaymentMode.Text = "Order No"
                lblPaymentDate.Text = "Date"
                txtChequeNo.Tag = 0
                txtChequeNo.Text = ""
            Case BankReceiptPaymentType.Card
                pnlBankPaymentDetail.Visible = False
                txtChequeNo.Tag = 0
                txtChequeNo.Text = ""
        End Select

    End Sub

    Private Sub txtBankCharges_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBankCharges.Validated
        If Val(txtBankCharges.Text) > 0 Then
            txtBankCharges.Text = Format(CDbl(txtBankCharges.Text), "#0.00")
        Else
            txtBankCharges.Text = Format(0, "#0.00")
        End If
    End Sub

    Private Sub CalculateBillAmount()
        Dim dgvRow As DataGridViewRow
        Dim dblPaymentAmount As Double
        Dim dblKasarAmount As Double

        For Each dgvRow In dgPaymentDetail.SelectedRows
            dblPaymentAmount += dgvRow.Cells(GRID_DETAIL_PENDING_AMOUNT).Value
            dblKasarAmount += dgvRow.Cells(GRID_DETAIL_KASAR_AMOUNT).Value
        Next

        txtKasarAmount.Text = Format(dblKasarAmount, "#0.00")
        txtAmount.Text = Format(dblPaymentAmount, "#0.00")
    End Sub

    Private Sub dgPaymentDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgPaymentDetail.CellEndEdit
        If e.ColumnIndex = GRID_DETAIL_PENDING_AMOUNT Then
            If dgPaymentDetail.Item(GRID_DETAIL_PENDING_AMOUNT, dgPaymentDetail.CurrentRow.Index).Value < CDbl(dgPaymentDetail.Item(GRID_DETAIL_NET_AMOUNT, dgPaymentDetail.CurrentRow.Index).Value) - CDbl(dgPaymentDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, dgPaymentDetail.CurrentRow.Index).Value) Then
                If MsgBox("Do You Want Remaining Amount To Kasar ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                    dgPaymentDetail.Item(GRID_DETAIL_KASAR_AMOUNT, dgPaymentDetail.CurrentRow.Index).Value = CDbl(dgPaymentDetail.Item(GRID_DETAIL_NET_AMOUNT, dgPaymentDetail.CurrentRow.Index).Value) - CDbl(dgPaymentDetail.Item(GRID_DETAIL_RETURN_AMOUNT, dgPaymentDetail.CurrentRow.Index).Value) - CDbl(dgPaymentDetail.Item(GRID_DETAIL_SETTLE_AMOUNT, dgPaymentDetail.CurrentRow.Index).Value) - CDbl(dgPaymentDetail.Item(GRID_DETAIL_PENDING_AMOUNT, dgPaymentDetail.CurrentRow.Index).Value)
                End If
            End If
        End If

        Call CalculateBillAmount()
    End Sub

    Private Sub dgPaymentDetail_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgPaymentDetail.SelectionChanged
        Call CalculateBillAmount()
    End Sub

    Private Sub dgPaymentDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgPaymentDetail.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
        End If
    End Sub

    Private Sub cmbToolAccountPay_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbToolAccountPay.SelectedIndexChanged
        If Not bolFirstTime Then
            Call PrintCheque()
        End If
    End Sub

    Private Sub btnPrintCheque_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintCheque.Click
        Call PrintCheque()
    End Sub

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
                     "          ISNULL(mstCompany.Name,'') As CompanyName, " & _
                     "          (CASE mstSettlementAllocationDetail.AgainstVoucherTypeCode WHEN 100 THEN tranOpeningBalance.DocumentDate WHEN " & CONST_VOUCHERTYPE_PURCHASE & " THEN tranPurchaseHeader.DocumentDate ELSE '' END) AS BillDate, " & _
                     "          (Case mstSettlementAllocationDetail.AgainstVoucherTypeCode WHEN 100 THEN 'Opening Balance' WHEN " & CONST_VOUCHERTYPE_PURCHASE & " THEN tranPurchaseHeader.BillNo ELSE '' END) As BillNo,  " & _
                     "          (CASE mstSettlementAllocationDetail.AgainstVoucherTypeCode WHEN 100 THEN tranOpeningBalance.Amount WHEN " & CONST_VOUCHERTYPE_PURCHASE & " THEN tranPurchaseHeader.NetAmount ELSE 0 END) AS BillAmount,  " & _
                     "                  ISNULL((SELECT SUM(tranPurchaseReturnDetail.Amount) " & _
                     "                          FROM   tranPurchaseReturnDetail " & _
                     "                          WHERE  tranPurchaseReturnDetail.PurchaseHeaderCode = tranPurchaseHeader.Code) " & _
                     "                  ,0) As ReturnAmount, " & _
                     "          mstsettlementallocationdetail.Amount As SettleAmount,  " & _
                     "          mstsettlementallocationdetail.KasarAmount As BillKasarAmount  " & _
                     "FROM      tranBankEntry " & _
                     "          LEFT JOIN mstAccount ON tranBankEntry.AccountCode = mstAccount.Code  " & _
                     "          LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstCompany ON tranBankEntry.CompanyCode = mstCompany.Code  " & _
                     "          LEFT JOIN mstSettlementAllocationDetail On tranBankEntry.Code = mstSettlementAllocationDetail.HeaderCode " & _
                     "          LEFT JOIN tranPurchaseHeader ON mstsettlementallocationdetail.AgainstCode = tranPurchaseHeader.Code And mstsettlementallocationdetail.AgainstVoucherTypeCode = tranPurchaseHeader.VoucherTypeCode   " & _
                     "          LEFT JOIN tranOpeningBalance ON mstSettlementAllocationDetail.AgainstCode = tranOpeningBalance.Code And mstSettlementAllocationDetail.AgainstVoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                     "WHERE     tranBankEntry.Code = " & intSelectedCode

            dtbReportData = OReportData.OpenRecordSet(strSql)

            If dtbReportData IsNot Nothing Then

                Dim strCompanyName As String
                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local


                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "BankPayment.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "BankPayment.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "BankPayment.rdlc"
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

    Private Sub btnPrintVoucher_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrintVoucher.Click
        Call PrintVoucher()
    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolBankAccountHelp Then
                txtBankAccount.Text = ""
                txtBankAccount.Tag = 0
                'btnBankHelp.Focus()
                txtBankAccount.Focus()
                Exit Sub
            End If

            If bolAccountHelp Then
                'btnAccountHelp.Focus()
                txtAccount.Text = ""
                txtAccount.Tag = 0
                txtAccount.Focus()
                ' dgPaymentDetail.RowCount = 0
                'dgPaymentDetail.Rows.Clear()

                Exit Sub
            End If

            If bolChequeHelp Then
                txtChequeNo.Text = ""
                txtChequeNo.Tag = 0
                'btnChequeHelp.Focus()
                txtChequeNo.Focus()
                Exit Sub
            End If

        End If

    End Sub

    Private Sub dtpDocumentDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDocumentDate.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            txtBankAccount.Focus()
        End If
    End Sub

    Private Sub btnItemCat_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemCat.Click
        Dim frm As New frmBank
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim frm As New frmGeneralAccount
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub dtpDocumentDate_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDocumentDate.Leave
        If dtpDocumentDate.Text <> "" Then
            dtpChequeDate.Text = dtpDocumentDate.Text
        End If
    End Sub
End Class