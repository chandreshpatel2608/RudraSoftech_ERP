#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmUpadEntry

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
    Const GRID_COLUMN_AP_CODE As Byte = 0
    Const GRID_COLUMN_AP_DATE As Byte = 1
    Const GRID_COLUMN_AP_DOCUMENTNO As Byte = 2
    Const GRID_COLUMN_AP_CUSTOMER As Byte = 3
    Const GRID_COLUMN_AP_CITY As Byte = 4
    Const GRID_COLUMN_AP_AMOUNT As Byte = 5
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

    Dim oData As New Business.AdvancePayment
    Dim oEnt As New Entities.AdvancePayment

    Dim dtbCashPayament As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Business Object
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oAccountSetup As New Business.AccountSetup
    Dim intCashAccount As Integer

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim dtbAccountLedger As DataTable
 
    Dim OGetRecordSet As New Business.GetRecordSet

    Dim dtbCompany As New DataTable
    Dim dtbAccountData As New DataTable

    Dim oCashData As New Business.CashMaster
    Dim oCashEnt As New Entities.CashMaster

    Dim dtbCashAccount As New DataTable

    Dim bolAccountHelp As Boolean = False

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

    Dim bolPanelHideByEscape As Boolean = False
    Dim bolCashAccountHelp As Boolean = False

#End Region

#Region " Form_Load "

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

            dtbCashAccount = oCashData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            intCashAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, cmbCompany.SelectedValue)
            txtCashAccount.Tag = intCashAccount

            oCashEnt = oCashData.SelectSingleRecord(intCashAccount)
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
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(_drillDownCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frmCashPayment_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form

        If e.KeyCode = Keys.F7 Then

            If bolAccountHelp Then

                frmMaster = New frmSupplier
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbAccountData = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchControl.dtTable = dtbAccountData
                    SearchControl.HelpField = "AccountName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Account Help"
                    lblInstructions.Text = "Press F7 For Supplier, F8 For General Account."


                End If
            End If

        ElseIf e.KeyCode = Keys.F8 Then
            If bolAccountHelp Then

                frmMaster = New frmGeneralAccount
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbAccountData = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchControl.dtTable = dtbAccountData
                    SearchControl.HelpField = "AccountName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Account Help"
                    lblInstructions.Text = "Press F7 For Supplier, F8 For General Account."


                End If
            End If

        End If

    End Sub

#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then



            If bolAddRecord Then
                Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
                btyEntryType = CONST_ENTRYTYPE_ILLEGAL

                Call GetVoucherTypeDetail()

            End If


        ElseIf e.KeyCode = Keys.F9 Then
            If bolAddRecord Then
                Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
                btyEntryType = CONST_ENTRYTYPE_LEGAL
                Call GetVoucherTypeDetail()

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
                txtSearchReceiptNo.Enabled = True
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
                txtSearchReceiptNo.Enabled = True
                txtSearchCity.Enabled = True
                txtSearchAccountName.Text = ""
            Else
                Call GetAccountBalance()
            End If
        End If
    End Sub

#End Region

#Region " Reset Controls "

    Public Sub ResetControls()

        With Me

            lblAmountToWord.Text = ""
            .cmbCompany.Enabled = True

            .TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            .txtNotes.Text = ""

            .txtAmount.Text = Format(0, "#0.00")

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)
            Call GetVoucherTypeDetail()

            dtbAccountData = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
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
        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False 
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

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_PAYROLL_AdvancePayment)
                intVoucherType = CONST_VOUCHERTYPE_PAYROLL_AdvancePayment
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_PAYROLL_AdvancePayment_ILLEGAL)
                intVoucherType = CONST_VOUCHERTYPE_PAYROLL_AdvancePayment_ILLEGAL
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

                strDocumentNo = Format(CInt(oData.SelectMaxBillNo(cmbCompany.SelectedValue, _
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

                If oEnt.VoucherTypeCode = CONST_VOUCHERTYPE_PAYROLL_AdvancePayment Then
                    btyEntryType = CONST_ENTRYTYPE_LEGAL
                Else
                    btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                End If

                Call SetEntryType(btyEntryType)

                .cmbCompany.Enabled = False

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

                .txtAmount.Text = Format(oEnt.Amount, "#0.00")

                .cmbCompany.SelectedValue = oEnt.CompanyCode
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
        Dim RetVal As Boolean = True
        Try
            If ValidateData() Then
                With oEnt
                    .AccountCode = txtAccount.Tag
                    .Amount = CDbl(txtAmount.Text)
                    .CashCode = txtCashAccount.Tag
                    .CashCollectedUserCode = ObjInfoCtl.UserCode
                    .CompanyCode = cmbCompany.SelectedValue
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

                    objDBError = oData.InsertRecord(btyEntryType, oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode


                        Call MsgBox("Record Added Successfully... !")

                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                Else
                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(btyEntryType, oEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        Call MsgBox("Record Updated Successfully... !")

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

#Region " Print Voucher "
    'Private Sub PrintVoucher()
    '    Dim dtbReportData As New DataTable
    '    Dim OReportData As New Business.GetRecordSet
    '    Dim strSql As String
    '    Dim strAmountInWord As String
    '    Try

    '        strSql = "Select	tranCashEntry.DocumentDate, " & _
    '                 "          tranCashEntry.DocumentNoPrefix+''+tranCashEntry.DocumentNo+''+tranCashEntry.DocumentNoSufix As DocumentNo, " & _
    '                 "          ISNULL(mstCustomer.Name,'') As AccountName, " & _
    '                 "          ISNULL(mstCustomer.Address1,'') As Address1, " & _
    '                 "          ISNULL(mstCustomer.Address2,'') As Address2, " & _
    '                 "          ISNULL(mstCity.Name,'') As CityName, " & _
    '                 "          ISNULL(mstCustomer.PinCode,'') As PinCode, " & _
    '                 "          tranCashEntry.Amount, " & _
    '                 "          tranCashEntry.Notes, " & _
    '                 "          ISNULL(mstCompany.Name,'') As CompanyName " & _
    '                 "FROM      tranCashEntry " & _
    '                 "          LEFT JOIN mstCustomer ON tranCashEntry.AccountCode = mstCustomer.Code " & _
    '                 "          LEFT JOIN mstCity ON mstCustomer.CityCOde = mstCity.Code " & _
    '                 "          LEFT JOIN mstCompany ON tranCashEntry.CompanyCode = mstCompany.Code " & _
    '                 "WHERE     tranCashEntry.Code = " & intSelectedCode


    '        dtbReportData = OReportData.OpenRecordSet(strSql)

    '        If dtbReportData IsNot Nothing Then


    '            Dim strCompanyName As String
    '            Dim ShowViewer As New frmReportViewer

    '            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local


    '            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "CashReceiptEnglish.rdlc"


    '            strCompanyName = dtbReportData(0)("CompanyName")

    '            Dim p As ReportParameter()
    '            p = New ReportParameter(1) {}


    '            p(0) = New ReportParameter("CompanyName", strCompanyName)

    '            strAmountInWord = OReportData.AmtInWord(dtbReportData.Rows(0)("Amount"))

    '            p(1) = New ReportParameter("AmountInWord", strAmountInWord)


    '            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_VOU_CASH_RECEIPT", dtbReportData))
    '            ShowViewer.RViewer.LocalReport.SetParameters(p)
    '            ShowViewer.Show()

    '        End If

    '    Catch ex As Exception
    '        Call MsgBox(ex.Message)
    '    End Try
    'End Sub
#End Region

#Region " Validate Data "

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True
        If txtCashAccount.Tag = 0 Then
            RetVal = False
            Call MsgBox("Please Select Cash Account...!")
            Return RetVal
        End If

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
        If txtAccount.Text = "" Then
            Call MsgBox("Please Select Account..!", MsgBoxStyle.Information, Me.Text)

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
        Return RetVal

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AP_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AP_CODE, dgSearch.CurrentRow.Index).Value)
        oEnt = oData.SelectSingleRecord(intSelectedCode)

        If intSelectedCode Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_AP_DOCUMENTNO, dgSearch.CurrentRow.Index).Value

            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                objDBError = oData.DeleteRecord(intSelectedCode, btyEntryType)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    Call btnCancel_Click(sender, e)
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

    Private Sub btnJV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim ShowViewer As New frmReportViewer
        Dim p As ReportParameter()
        Dim intLedgerHeaderCode As Integer
        Dim dtbJVData As New DataTable
        Dim oAccountData As New Business.Account

        Try

            intLedgerHeaderCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AP_CODE, dgSearch.CurrentRow.Index).Value)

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

            dtbCashPayament = oData.SelectAllRecord(ObjInfoCtl.YearCode, btyEntryType, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbCashPayament)

            dgSearch.Columns(GRID_COLUMN_AP_CODE).DataPropertyName = dtbCashPayament.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_AP_DATE).DataPropertyName = dtbCashPayament.Columns("DocumentDate").ToString
            dgSearch.Columns(GRID_COLUMN_AP_DOCUMENTNO).DataPropertyName = dtbCashPayament.Columns("DocumentNo").ToString
            dgSearch.Columns(GRID_COLUMN_AP_CUSTOMER).DataPropertyName = dtbCashPayament.Columns("AccountName").ToString
            dgSearch.Columns(GRID_COLUMN_AP_CITY).DataPropertyName = dtbCashPayament.Columns("CityName").ToString
            dgSearch.Columns(GRID_COLUMN_AP_AMOUNT).DataPropertyName = dtbCashPayament.Columns("Amount").ToString
            dgSearch.DataSource = myDataView
            dgSearch.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()

        txtSearchAccountName.Enabled = True
        txtSearchReceiptNo.Enabled = True
        txtSearchCity.Enabled = True
        txtSearchAccountName.Text = ""
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AP_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If


        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AP_CODE, e.RowIndex).Value)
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

            bolAccountHelp = True
            bolCashAccountHelp = False
            bolPanelHideByEscape = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()



            SearchControl.dtTable = dtbAccountData

            SearchControl.HelpField = "AccountName"

            SearchControl.txtSearch.Text = ""


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(3).Visible = False

            SearchControl.txtSearch.Text = txtAccount.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"
            lblInstructions.Text = "Press F7 For Supplier, F8 For General Account."

        End If
    End Sub

    Private Sub txtCashAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCashAccount.KeyUp
        If e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter And txtCashAccount.Text <> "" Then

            bolAccountHelp = False
            bolCashAccountHelp = True
            bolPanelHideByEscape = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchControl.dtTable = dtbCashAccount

            SearchControl.HelpField = "CashName"

            SearchControl.txtSearch.Text = ""


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCashAccount.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Cash A/c Help ! F7 For New Record."

        End If
    End Sub


#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        lblInstructions.Text = ""
        pnlHelpGrid.SendToBack()

        'btnCustomerHelp.Focus()
        If bolAccountHelp Then
            txtAccount.Focus()
        End If


    End Sub

#End Region

#Region " Get Account Balance "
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
            If bolAccountHelp Then
                txtAccount.Tag = r(0)
                txtAccount.Text = r(1) 
                txtAmount.Focus()
            ElseIf bolCashAccountHelp Then
                txtCashAccount.Tag = r(0)
                txtCashAccount.Text = r(1)

                txtAccount.Focus()
            End If

            Call GetAccountBalance()

            lblInstructions.Text = ""
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

    Private Sub txtReceivedAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.Validated
        If Val(txtAmount.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtAmount.Text), "##,##,###.00")
            lblAmountToWord.Text = OGetRecordSet.AmtInWord(txtAmount.Text)
        End If
    End Sub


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

#Region " Help Refresh Button "

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click
        If bolAccountHelp Then
            dtbAccountData = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
        ElseIf bolCashAccountHelp Then
            dtbCashAccount = oCashData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
        End If

    End Sub

#End Region
    
    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then


            txtAccount.Text = ""
            txtAccount.Tag = 0
            txtAccount.Focus()
            Exit Sub
        End If



    End Sub

    Private Sub cmbCompany_SelectedValueChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If Not bolFormLoad Then
            Call GetVoucherTypeDetail()
            dtbCashAccount = oCashData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            intCashAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, cmbCompany.SelectedValue)
            txtCashAccount.Tag = intCashAccount
            oCashEnt = oCashData.SelectSingleRecord(intCashAccount)
            If oCashEnt IsNot Nothing Then
                txtCashAccount.Text = oCashEnt.Name
            Else
                txtCashAccount.Tag = 0
                txtCashAccount.Text = ""
            End If

            Call GetAccountBalance()
        End If
    End Sub
     
    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Try
            Dim dtpPrint As New DataTable
            dtpPrint = OGetRecordSet.OpenRecordSet("select * from VIEW_ADVANCEPAYMENTdetail where Code=" & intSelectedCode)
            If dtpPrint.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptAdvancePayment.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptAdvancePayment.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptAdvancePayment.rdlc"
                End If

                Dim p As ReportParameter() = New ReportParameter(1) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text)) 
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_ADVANCEPAYMENTdetail", dtpPrint))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
End Class