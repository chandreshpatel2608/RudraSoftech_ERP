#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmJournalVoucher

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

#Region " Constants For Search Grid "

    Const GRID_COLUMN_JV_CODE As Byte = 0
    Const GRID_COLUMN_JV_DETAILCODE As Byte = 1
    Const GRID_COLUMN_JV_DATE As Byte = 2
    Const GRID_COLUMN_JV_DOCUMENTNO As Byte = 3
    Const GRID_COLUMN_JV_ACCOUNTNAME As Byte = 4
    Const GRID_COLUMN_JV_NTTYPE As Byte = 5
    Const GRID_COLUMN_JV_AMOUNT As Byte = 6
    Const GRID_COLUMN_JV_NOTES As Byte = 7

#End Region

#Region " Constant For Credit Entry Grid "

    Const GRID_CREDIT_ROW_STATUS As Byte = 0
    Const GRID_CREDIT_CODE As Byte = 1
    Const GRID_CREDIT_HEADERCODE As Byte = 2
    Const GRID_CREDIT_ACCOUNTCODE As Byte = 3
    Const GRID_CREDIT_ACCOUNTNAME As Byte = 4
    Const GRID_CREDIT_AMOUNT As Byte = 5
    Const GRID_CREDIT_NTTYPE As Byte = 6

#End Region

#Region " Constant For Debit Entry Grid "

    Const GRID_DEBIT_ROW_STATUS As Byte = 0
    Const GRID_DEBIT_CODE As Byte = 1
    Const GRID_DEBIT_HEADERCODE As Byte = 2
    Const GRID_DEBIT_ACCOUNTCODE As Byte = 3
    Const GRID_DEBIT_ACCOUNTNAME As Byte = 4
    Const GRID_DEBIT_AMOUNT As Byte = 5
    Const GRID_DEBIT_NTTYPE As Byte = 6

#End Region

#Region " Private Properties & Methods "
    'Business Object

    Dim oHeaderData As New Business.JVHeader
    Dim oHeaderEnt As New Entities.JVHeader

    Dim oDetailData As New Business.JVDetail
    Dim oDetailEnt As New Entities.JVDetail

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account

    'Boolean Variables
    Dim bolCreditAccountHelp As Boolean = False
    Dim bolDebitAccountHelp As Boolean = False

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False
    Dim bolFormLoad As Boolean = True

    'Data Tables
    Dim dtbAccount As DataTable
    Dim dtbSearch As DataTable
    Dim dtbCompany As DataTable

    Dim myDataView As DataView

    'Document No Variables

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim btyEntryType As Byte
    Dim intSelectedCode As Integer
    Dim intVoucherType As Integer
    Dim intCompanyCode As Integer

    Dim dblTotalCreditAmount As Double
    Dim dblTotalDebitAmount As Double

    Dim bolPanelHideByEscape As Boolean = False
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)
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

            Call ResetControls()
            Call ResetCreditDetailControls()
            Call ResetDebitDetailControls()

            bolFormLoad = False
            SetToolBarButton(frmMode.Add)

            Me.dtpDocumentDate.Text = Date.Today
            If _drillDownCode <> 0 Then
                'GetRecordDetail(_drillDownCode)
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(_drillDownCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If


            txtCreditAccount.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

#End Region

#Region " Form Key Down Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form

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


        If e.KeyCode = Keys.F7 Then

            If bolCreditAccountHelp Or bolDebitAccountHelp Then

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
            If bolCreditAccountHelp Or bolDebitAccountHelp Then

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

        ElseIf e.KeyCode = Keys.F6 Then
            If bolCreditAccountHelp Or bolDebitAccountHelp Then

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
            Me.pnlHeader.BackColor = Drawing.Color.LightGray
            Me.pnlFooter.BackColor = Drawing.Color.LightGray
            Me.pnlCreditEntry.BackColor = Drawing.Color.LightGray
            Me.pnlDebitEntry.BackColor = Drawing.Color.LightGray
            Me.pnlGrid.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
            End If


        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlEntry.BackColor = Drawing.Color.RosyBrown
            Me.pnlGrid.BackColor = Drawing.Color.RosyBrown
            Me.pnlHeader.BackColor = Drawing.Color.RosyBrown
            Me.pnlFooter.BackColor = Drawing.Color.RosyBrown
            Me.pnlCreditEntry.BackColor = Drawing.Color.RosyBrown
            Me.pnlDebitEntry.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
            End If
        End If

    End Sub

#End Region

#Region " Reset Controls "

    Public Sub ResetControls()

        With Me

            .TabControlMain.SelectedTab = TabControlMain.TabPages(0)

            .txtNotes.Text = ""

            .txtCreditTotal.Text = Format(0, "#0.00")
            .txtDebitTotal.Text = Format(0, "#0.00")

            .dgCreditEntries.RowCount = 0
            .dgCreditEntries.Rows.Clear()

            .dgDebitEntries.RowCount = 0
            .dgDebitEntries.Rows.Clear()

            Call GetVoucherTypeDetail()

        End With
    End Sub

    Private Sub ResetCreditDetailControls()
        With Me
            .txtCreditAccount.Text = ""
            .txtCreditAccount.Tag = 0
            .txtCreditAmount.Text = ""
        End With
    End Sub

    Private Sub ResetDebitDetailControls()
        With Me
            .txtDebitAccount.Text = ""
            .txtDebitAccount.Tag = 0
            .txtDebitAmount.Text = ""
        End With
    End Sub

#End Region

#Region " Set Tool Bar Button "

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
                OVoucherEnt = oVoucherData.SelectSingleRecord(intCompanyCode, CONST_VOUCHERTYPE_JV_LEGAL)
                intVoucherType = CONST_VOUCHERTYPE_JV_LEGAL
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(intCompanyCode, CONST_VOUCHERTYPE_JV_OTHER)
                intVoucherType = CONST_VOUCHERTYPE_JV_OTHER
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

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    strDocumentNo = Format(CInt(oHeaderData.SelectMaxDocumentNo(intCompanyCode, ObjInfoCtl.YearCode, intVoucherType)), strDocumentNoFormat)
                Else
                    strDocumentNo = Format(Now(), "ddMMHHmm")
                End If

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_JV_CODE, dgSearch.CurrentRow.Index).Value)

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

            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_JV_CODE, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode > 0 Then
                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_JV_CODE, dgSearch.CurrentRow.Index).Value

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = oHeaderData.DeleteRecord(intSelectedCode, btyEntryType)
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

            intLedgerHeaderCode = CInt(Me.dgSearch.Item(GRID_COLUMN_JV_CODE, dgSearch.CurrentRow.Index).Value)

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
            If dgSearch.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)
                txtSearchAccountName.Focus()
            End If

            Call LoadDataInGrid()
            txtSearchDocumentNo.Focus()

        Else
            SetToolBarButton(frmMode.Add)
        End If

        

    End Sub

#End Region

#Region " Company Selected Value Change "
    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If Not bolFormLoad Then
            Call GetVoucherTypeDetail()
        End If
    End Sub
#End Region

#Region " Textbox Keyup "

    Private Sub txtCreditAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCreditAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtCreditAccount.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCreditAccountHelp = True
            bolDebitAccountHelp = False

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCreditAccount.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "F6 - Add Customer | F7 - Add  Supplier | F8 - Add General A/c"


        ElseIf e.KeyCode = Keys.Escape Then
            txtNotes.Focus()
        End If

    End Sub

    Private Sub txtDebitAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDebitAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtDebitAccount.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCreditAccountHelp = False
            bolDebitAccountHelp = True

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtDebitAccount.Text
            lblHelpName.Text = "F6 - Add Customer | F7 - Add  Supplier | F8 - Add General A/c"
            SearchControl.txtSearch.Focus()

        End If
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        lblInstructions.Text = ""

        pnlHelpGrid.SendToBack()

        If bolCreditAccountHelp Then
            txtCreditAccount.Tag = 0
            txtCreditAccount.Text = ""
            txtCreditAccount.Focus()

        ElseIf bolDebitAccountHelp Then
            txtDebitAccount.Tag = 0
            txtDebitAccount.Text = ""
            txtDebitAccount.Focus()
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Try
            If bolCreditAccountHelp Then

                txtCreditAccount.Tag = r(0)
                txtCreditAccount.Text = r(1)

                txtCreditAmount.Focus()
            ElseIf bolDebitAccountHelp Then
                txtDebitAccount.Tag = r(0)
                txtDebitAccount.Text = r(1)

                txtDebitAmount.Focus()
            End If

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Text Box Amount Validated "

    Private Sub txtDebitAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDebitAmount.Validated
        If Val(txtDebitAmount.Text) > 0 Then
            txtDebitAmount.Text = Format(CDbl(txtDebitAmount.Text), "##,##,###.00")
        End If
    End Sub

    Private Sub txtCreditAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCreditAmount.Validated
        If Val(txtCreditAmount.Text) > 0 Then
            txtCreditAmount.Text = Format(CDbl(txtCreditAmount.Text), "##,##,###.00")
        End If
    End Sub

#End Region

#Region " Button Credit Detail Click "

    Private Sub btnCreditAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCreditAdd.Click
        Dim intI As Integer
        Dim intCreditRowPosition As Integer

        Try
            If txtCreditAccount.Tag = 0 Then
                MsgBox("Please Select Credit Account...", MsgBoxStyle.OkOnly, "Account Required.")
                txtCreditAccount.Focus()
                Exit Sub
            End If

            If Val(txtCreditAmount.Text) = 0 Then
                MsgBox("Please Enter Amount...", MsgBoxStyle.OkOnly, "Amount Required.")
                txtCreditAmount.Focus()
                Exit Sub
            End If

            dgCreditEntries.Rows.Add(1)
            intCreditRowPosition = dgCreditEntries.Rows.Count - 1

            dgCreditEntries.Item(GRID_CREDIT_ROW_STATUS, intCreditRowPosition).Value = GridRowStatus.Add
            dgCreditEntries.Item(GRID_CREDIT_CODE, intCreditRowPosition).Value = 0
            If bolAddRecord Then
                dgCreditEntries.Item(GRID_CREDIT_HEADERCODE, intCreditRowPosition).Value = 0
            Else
                dgCreditEntries.Item(GRID_CREDIT_HEADERCODE, intCreditRowPosition).Value = intSelectedCode
            End If

            dgCreditEntries.Item(GRID_CREDIT_ACCOUNTCODE, intCreditRowPosition).Value = txtCreditAccount.Tag
            dgCreditEntries.Item(GRID_CREDIT_ACCOUNTNAME, intCreditRowPosition).Value = txtCreditAccount.Text
            dgCreditEntries.Item(GRID_CREDIT_AMOUNT, intCreditRowPosition).Value = Format(CDbl(txtCreditAmount.Text), "#0.00")
            dgCreditEntries.Item(GRID_CREDIT_NTTYPE, intCreditRowPosition).Value = CONST_CREDIT

            dblTotalCreditAmount = 0
            For intI = 0 To dgCreditEntries.Rows.Count - 1
                If dgCreditEntries.Item(GRID_CREDIT_ROW_STATUS, intI).Value <> GridRowStatus.Delete Then
                    dblTotalCreditAmount += CDbl(dgCreditEntries.Item(GRID_CREDIT_AMOUNT, intI).Value)
                    dgCreditEntries.Rows(intI).Selected = False
                End If

            Next

            txtCreditTotal.Text = Format(dblTotalCreditAmount, "#0.00")
            Call ResetCreditDetailControls()
            txtDebitAccount.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Button Debit Detail Click "

    Private Sub btnDebitAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDebitAdd.Click
        Dim intI As Integer
        Dim intDebitRowPosition As Integer

        Try
            If txtDebitAccount.Tag = 0 Then
                MsgBox("Please Select Debit Account...", MsgBoxStyle.OkOnly, "Account Required.")
                txtDebitAccount.Focus()
                Exit Sub
            End If

            If Val(txtDebitAmount.Text) = 0 Then
                MsgBox("Please Enter Amount...", MsgBoxStyle.OkOnly, "Amount Required.")
                txtDebitAmount.Focus()
                Exit Sub
            End If

            dgDebitEntries.Rows.Add(1)
            intDebitRowPosition = dgDebitEntries.Rows.Count - 1

            dgDebitEntries.Item(GRID_DEBIT_ROW_STATUS, intDebitRowPosition).Value = GridRowStatus.Add
            dgDebitEntries.Item(GRID_DEBIT_CODE, intDebitRowPosition).Value = 0
            If bolAddRecord Then
                dgDebitEntries.Item(GRID_DEBIT_HEADERCODE, intDebitRowPosition).Value = GridRowStatus.Add
            Else
                dgDebitEntries.Item(GRID_DEBIT_HEADERCODE, intDebitRowPosition).Value = intSelectedCode
            End If

            dgDebitEntries.Item(GRID_DEBIT_ACCOUNTCODE, intDebitRowPosition).Value = txtDebitAccount.Tag
            dgDebitEntries.Item(GRID_DEBIT_ACCOUNTNAME, intDebitRowPosition).Value = txtDebitAccount.Text
            dgDebitEntries.Item(GRID_DEBIT_AMOUNT, intDebitRowPosition).Value = Format(CDbl(txtDebitAmount.Text), "#0.00")
            dgDebitEntries.Item(GRID_DEBIT_NTTYPE, intDebitRowPosition).Value = CONST_DEBIT

            dblTotalDebitAmount = 0
            For intI = 0 To dgDebitEntries.Rows.Count - 1
                If dgDebitEntries.Item(GRID_CREDIT_ROW_STATUS, intI).Value <> GridRowStatus.Delete Then
                    dblTotalDebitAmount += CDbl(dgDebitEntries.Item(GRID_DEBIT_AMOUNT, intI).Value)
                    dgDebitEntries.Rows(intI).Selected = False
                End If
                
            Next

            txtDebitTotal.Text = Format(dblTotalDebitAmount, "#0.00")
            Call ResetDebitDetailControls()
            txtCreditAccount.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Search Grid Events "
    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_JV_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_JV_CODE, e.RowIndex).Value)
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

#Region " Load Data In Search Grid "
    Private Sub LoadDataInGrid()
        Try
            dtbSearch = oHeaderData.SelectAllRecord(ObjInfoCtl.YearCode, btyEntryType, ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbSearch)

            dgSearch.Columns(GRID_COLUMN_JV_CODE).DataPropertyName = dtbSearch.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_JV_DETAILCODE).DataPropertyName = dtbSearch.Columns("DetailCode").ToString
            dgSearch.Columns(GRID_COLUMN_JV_DATE).DataPropertyName = dtbSearch.Columns("DocumentDate").ToString
            dgSearch.Columns(GRID_COLUMN_JV_DOCUMENTNO).DataPropertyName = dtbSearch.Columns("DocumentNo").ToString
            dgSearch.Columns(GRID_COLUMN_JV_ACCOUNTNAME).DataPropertyName = dtbSearch.Columns("AccountName").ToString
            dgSearch.Columns(GRID_COLUMN_JV_NTTYPE).DataPropertyName = dtbSearch.Columns("NTType").ToString
            dgSearch.Columns(GRID_COLUMN_JV_AMOUNT).DataPropertyName = dtbSearch.Columns("Amount").ToString
            dgSearch.Columns(GRID_COLUMN_JV_NOTES).DataPropertyName = dtbSearch.Columns("Notes").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region "Save And Get Methods"
    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Dim intI As Integer
        Dim dtbData As DataTable
        Dim intCreditRowPosition As Integer
        Dim intDebitRowPosition As Integer
        Try

            Call ResetControls()
            Call ResetDebitDetailControls()
            Call ResetCreditDetailControls()

            dtbData = oHeaderData.SelectSingleRecord(intPassCode)

            If dtbData.Rows.Count > 0 Then
                With Me
                    .dtpDocumentDate.Text = dtbData.Rows(0)("DocumentDate")
                    .lblDocumentNo.Text = dtbData.Rows(0)("DocumentNo")
                    strDocumentNo = dtbData.Rows(0)("DocumentNo")
                    .cmbCompany.SelectedValue = dtbData.Rows(0)("CompanyCode")
                    .txtNotes.Text = dtbData.Rows(0)("Notes")
                End With

                For intI = 0 To dtbData.Rows.Count - 1

                    If dtbData.Rows(intI)("NTType") = CONST_CREDIT Then

                        dgCreditEntries.Rows.Add(1)
                        intCreditRowPosition = dgCreditEntries.Rows.Count - 1

                        dgCreditEntries.Item(GRID_CREDIT_ROW_STATUS, intCreditRowPosition).Value = GridRowStatus.Ideal
                        dgCreditEntries.Item(GRID_CREDIT_CODE, intCreditRowPosition).Value = dtbData.Rows(intI)("DetailCode")
                        dgCreditEntries.Item(GRID_CREDIT_HEADERCODE, intCreditRowPosition).Value = intSelectedCode
                        dgCreditEntries.Item(GRID_CREDIT_ACCOUNTCODE, intCreditRowPosition).Value = dtbData.Rows(intI)("AccountCode")
                        dgCreditEntries.Item(GRID_CREDIT_ACCOUNTNAME, intCreditRowPosition).Value = dtbData.Rows(intI)("AccountName")
                        dgCreditEntries.Item(GRID_CREDIT_AMOUNT, intCreditRowPosition).Value = Format(CDbl(dtbData.Rows(intI)("Amount")), "#0.00")
                        dgCreditEntries.Item(GRID_CREDIT_NTTYPE, intCreditRowPosition).Value = CONST_CREDIT

                        

                    Else
                        dgDebitEntries.Rows.Add(1)
                        intDebitRowPosition = dgDebitEntries.Rows.Count - 1

                        dgDebitEntries.Item(GRID_DEBIT_ROW_STATUS, intDebitRowPosition).Value = GridRowStatus.Ideal
                        dgDebitEntries.Item(GRID_DEBIT_CODE, intDebitRowPosition).Value = dtbData.Rows(intI)("DetailCode")
                        dgDebitEntries.Item(GRID_DEBIT_HEADERCODE, intDebitRowPosition).Value = intSelectedCode
                        dgDebitEntries.Item(GRID_DEBIT_ACCOUNTCODE, intDebitRowPosition).Value = dtbData.Rows(intI)("AccountCode")
                        dgDebitEntries.Item(GRID_DEBIT_ACCOUNTNAME, intDebitRowPosition).Value = dtbData.Rows(intI)("AccountName")
                        dgDebitEntries.Item(GRID_DEBIT_AMOUNT, intDebitRowPosition).Value = Format(CDbl(dtbData.Rows(intI)("Amount")), "#0.00")
                        dgDebitEntries.Item(GRID_DEBIT_NTTYPE, intDebitRowPosition).Value = CONST_DEBIT

                       

                    End If


                Next


                dblTotalCreditAmount = 0
                For intTotalLoop As Integer = 0 To dgCreditEntries.Rows.Count - 1
                    dblTotalCreditAmount += CDbl(dgCreditEntries.Item(GRID_CREDIT_AMOUNT, intTotalLoop).Value)
                    dgCreditEntries.Rows(intTotalLoop).Selected = False
                Next

                txtCreditTotal.Text = Format(dblTotalCreditAmount, "#0.00")
                dblTotalDebitAmount = 0
                For intTotalLoop As Integer = 0 To dgDebitEntries.Rows.Count - 1
                    dblTotalDebitAmount += CDbl(dgDebitEntries.Item(GRID_DEBIT_AMOUNT, intTotalLoop).Value)
                    dgDebitEntries.Rows(intTotalLoop).Selected = False
                Next

                txtDebitTotal.Text = Format(dblTotalDebitAmount, "#0.00")


            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True


        If CDate(dtpDocumentDate.Text) < ObjInfoCtl.datYearStartDate Then
            RetVal = False
            Call MsgBox("Date Not In Financial Year")
            dtpDocumentDate.Focus()
            Return RetVal
        End If

        If CDate(dtpDocumentDate.Text) > ObjInfoCtl.datYearEndDate Then
            RetVal = False
            Call MsgBox("Date Not In Financial Year")
            dtpDocumentDate.Focus()
            Return RetVal
        End If


        If CDbl(txtDebitTotal.Text) <> CDbl(txtCreditTotal.Text) Then
            Call MsgBox("Debit Credit Entry Not Match..!", MsgBoxStyle.Information, Me.Text)
            txtCreditAccount.Focus()
            RetVal = False
            Return RetVal
        End If

        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim intLoop As Integer
        Dim btyRowStatus As Byte

        Try
            If ValidateData() Then

                With oHeaderEnt
                    .CompanyCode = cmbCompany.SelectedValue
                    .DocumentDate = CDate(dtpDocumentDate.Text)
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix
                    .Notes = Trim(txtNotes.Text)
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode
                End With

                If bolAddRecord Then
                    objDBError = oHeaderData.InsertRecord(oHeaderEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else
                        intSelectedCode = objDBError.ReturnCode
                        For intLoop = 0 To dgCreditEntries.RowCount - 1
                            With oDetailEnt
                                .AccountCode = dgCreditEntries.Item(GRID_CREDIT_ACCOUNTCODE, intLoop).Value
                                .Amount = dgCreditEntries.Item(GRID_CREDIT_AMOUNT, intLoop).Value
                                .HeaderCode = intSelectedCode
                                .NTType = CONST_CREDIT
                            End With

                            objDBError = oDetailData.InsertRecord(oHeaderEnt, oDetailEnt, btyEntryType)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                DialogResult = Windows.Forms.DialogResult.Cancel
                                objDBError = oHeaderData.DeleteRecord(intSelectedCode, btyEntryType)
                            End If
                        Next

                        For intLoop = 0 To dgDebitEntries.RowCount - 1
                            With oDetailEnt
                                .AccountCode = dgDebitEntries.Item(GRID_CREDIT_ACCOUNTCODE, intLoop).Value
                                .Amount = dgDebitEntries.Item(GRID_CREDIT_AMOUNT, intLoop).Value
                                .HeaderCode = intSelectedCode
                                .NTType = CONST_DEBIT
                            End With

                            objDBError = oDetailData.InsertRecord(oHeaderEnt, oDetailEnt, btyEntryType)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                DialogResult = Windows.Forms.DialogResult.Cancel
                                objDBError = oHeaderData.DeleteRecord(intSelectedCode, btyEntryType)
                            End If
                        Next

                        objDBError = oDetailData.UpdateAgainstAccountCode(intSelectedCode)


                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        Call ResetCreditDetailControls()
                        Call ResetDebitDetailControls()

                        bolAddRecord = True
                        bolEditRecord = False

                        txtCreditAccount.Focus()
                    End If

                Else 'Edit Case

                    oHeaderEnt.Code = intSelectedCode
                    objDBError = oHeaderData.UpdateRecord(oHeaderEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else
                        'Credit Entries
                        For intLoop = 0 To dgCreditEntries.RowCount - 1
                            btyRowStatus = dgCreditEntries.Item(GRID_CREDIT_ROW_STATUS, intLoop).Value

                            Select Case btyRowStatus

                                Case GridRowStatus.Add
                                    With oDetailEnt
                                        .AccountCode = dgCreditEntries.Item(GRID_CREDIT_ACCOUNTCODE, intLoop).Value
                                        .Amount = dgCreditEntries.Item(GRID_CREDIT_AMOUNT, intLoop).Value
                                        .HeaderCode = intSelectedCode
                                        .NTType = CONST_CREDIT
                                    End With

                                    objDBError = oDetailData.InsertRecord(oHeaderEnt, oDetailEnt, btyEntryType)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        DialogResult = Windows.Forms.DialogResult.Cancel
                                        objDBError = oHeaderData.DeleteRecord(intSelectedCode, btyEntryType)
                                    End If
                                Case GridRowStatus.Delete
                                    objDBError = oDetailData.DeleteRecord(dgCreditEntries.Item(GRID_CREDIT_CODE, intLoop).Value, btyEntryType)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Credit Detail Delete : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If
                            End Select
                        Next
                        'Debit Entries
                        For intLoop = 0 To dgDebitEntries.RowCount - 1
                            btyRowStatus = dgDebitEntries.Item(GRID_DEBIT_ROW_STATUS, intLoop).Value

                            Select Case btyRowStatus

                                Case GridRowStatus.Add
                                    With oDetailEnt
                                        .AccountCode = dgDebitEntries.Item(GRID_CREDIT_ACCOUNTCODE, intLoop).Value
                                        .Amount = dgDebitEntries.Item(GRID_CREDIT_AMOUNT, intLoop).Value
                                        .HeaderCode = intSelectedCode
                                        .NTType = CONST_DEBIT
                                    End With

                                    objDBError = oDetailData.InsertRecord(oHeaderEnt, oDetailEnt, btyEntryType)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        DialogResult = Windows.Forms.DialogResult.Cancel
                                        objDBError = oHeaderData.DeleteRecord(intSelectedCode, btyEntryType)
                                    End If

                                Case GridRowStatus.Delete

                                    objDBError = oDetailData.DeleteRecord(dgDebitEntries.Item(GRID_DEBIT_CODE, intLoop).Value, btyEntryType)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Debit Detail Delete : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If
                            End Select
                        Next


                        objDBError = oDetailData.UpdateAgainstAccountCode(intSelectedCode)


                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        Call ResetCreditDetailControls()
                        Call ResetDebitDetailControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If
                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

#End Region

    Private Sub dgCreditEntries_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgCreditEntries.KeyDown
        If e.KeyCode = Keys.Delete Then
            dblTotalCreditAmount = 0
            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dgCreditEntries.Item(GRID_CREDIT_ROW_STATUS, dgCreditEntries.CurrentRow.Index).Value = GridRowStatus.Delete
                dgCreditEntries.Rows(dgCreditEntries.CurrentRow.Index).Visible = False

                For intI As Integer = 0 To dgCreditEntries.Rows.Count - 1
                    If dgCreditEntries.Item(GRID_CREDIT_ROW_STATUS, intI).Value <> GridRowStatus.Delete Then
                        dblTotalCreditAmount += CDbl(dgCreditEntries.Item(GRID_CREDIT_AMOUNT, intI).Value)
                        dgCreditEntries.Rows(intI).Selected = False
                    End If
                Next

                txtCreditTotal.Text = Format(dblTotalCreditAmount, "#0.00")

            End If
        End If
    End Sub

    Private Sub dgDebitEntries_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgDebitEntries.KeyDown
        If e.KeyCode = Keys.Delete Then
            dblTotalDebitAmount = 0
            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dgDebitEntries.Item(GRID_DEBIT_ROW_STATUS, dgDebitEntries.CurrentRow.Index).Value = GridRowStatus.Delete
                dgDebitEntries.Rows(dgDebitEntries.CurrentRow.Index).Visible = False


                For intI As Integer = 0 To dgDebitEntries.Rows.Count - 1
                    If dgDebitEntries.Item(GRID_DEBIT_ROW_STATUS, intI).Value <> GridRowStatus.Delete Then
                        dblTotalDebitAmount += CDbl(dgDebitEntries.Item(GRID_DEBIT_AMOUNT, intI).Value)
                        dgDebitEntries.Rows(intI).Selected = False
                    End If
                Next

                txtDebitTotal.Text = Format(dblTotalDebitAmount, "#0.00")
            End If
        End If
    End Sub


    Private Sub txtSearchDocumentNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDocumentNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchDocumentNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchAccountName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchAccountName.TextChanged
        myDataView.RowFilter = "AccountName LIKE '%" & txtSearchAccountName.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub


    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolCreditAccountHelp Then
                txtCreditAccount.Tag = 0
                txtCreditAccount.Text = ""
                txtCreditAccount.Focus()
                Exit Sub
            End If
            If bolDebitAccountHelp Then
                txtDebitAccount.Tag = 0
                txtDebitAccount.Text = ""
                txtDebitAccount.Focus()
                Exit Sub
            End If
        End If

    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        'Call Print()
    End Sub
End Class
