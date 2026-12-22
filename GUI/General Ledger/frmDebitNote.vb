#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmDebitNote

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

    Const GRID_SEARCH_CODE As Byte = 0
    Const GRID_SEARCH_DATE As Byte = 1
    Const GRID_SEARCH_DOCUMENTNO As Byte = 2
    Const GRID_SEARCH_ACCOUNT As Byte = 3
    Const GRID_SEARCH_CITY As Byte = 4
    Const GRID_SEARCH_AMOUNT As Byte = 5

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oGetData As New Business.GetRecordSet

    Dim oData As New Business.DebitNote
    Dim oEnt As New Entities.DebitNote
    Dim dtbSearch As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Business Object
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As DataTable

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim dtbAccount As DataTable

    Dim dtbAgainstAccount As DataTable

    Dim bolAccountHelp As Boolean = False
    Dim bolAgainstAccountHelp As Boolean = False

    Dim myDataView As DataView

    'Document No Variables
    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolFormLoad As Boolean = True

    Dim btyEntryType As Byte
    Dim intVoucherType As Integer

    Dim bolPanelHideByEscape As Boolean = False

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

            OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_DEBITNOTE_LEGAL)
            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"
                    For intI As Integer = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next
                End With
            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

            dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbAgainstAccount = oAccountData.SelectInternalAccount(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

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

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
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
        If e.Modifiers = Keys.Alt And e.KeyCode = Keys.X Then
            Me.Close()
            Me.Dispose()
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
                txtSearchDate.Enabled = True
                txtSearchCity.Enabled = True
                txtSearchAccountName.Text = ""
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

            End If

        End If

    End Sub

#End Region

#Region " Reset Controls "

    Public Sub ResetControls()

        With Me

            .TabControlMain.SelectedTab = TabControlMain.TabPages(0)

            .dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            .txtAgainstAccount.Tag = 0
            .txtAgainstAccount.Text = ""

            .txtNotes.Text = ""

            .txtAmount.Text = Format(0, "#0.00")
            .lblAccountBalance.Text = ""
            .lblAmountInWord.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call GetVoucherTypeDetail()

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

        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                intVoucherType = CONST_VOUCHERTYPE_DEBITNOTE_LEGAL
            Else
                intVoucherType = CONST_VOUCHERTYPE_DEBITNOTE_OTHER
            End If

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strDocumentNo = Format(CInt(oData.SelectMaxBillNo(cmbCompany.SelectedValue, ObjInfoCtl.YearCode, CONST_VOUCHERTYPE_DEBITNOTE_LEGAL)), strDocumentNoFormat)
            Else
                strDocumentNo = Format(Now(), "ddMMHHmm")
            End If

            lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Try

            oEnt = oData.SelectSingleRecord(intPassCode)

            With Me

                .dtpDocumentDate.Text = Format(oEnt.DocumentDate, "dd/MM/yyyy")
                .cmbCompany.SelectedValue = oEnt.CompanyCode

                .txtAccount.Tag = oEnt.AccountCode
                oAccountEnt = oAccountData.SelectSingleRecord(oEnt.AccountCode)
                If oAccountEnt IsNot Nothing Then
                    .txtAccount.Text = oAccountEnt.Name
                Else
                    .txtAccount.Text = ""
                End If


                .txtAgainstAccount.Tag = oEnt.AgainstAccountCode
                oAccountEnt = oAccountData.SelectSingleRecord(oEnt.AgainstAccountCode)
                If oAccountEnt IsNot Nothing Then
                    .txtAgainstAccount.Text = oAccountEnt.Name
                Else
                    .txtAgainstAccount.Text = ""
                End If

                .txtNotes.Text = oEnt.Notes
                .txtAmount.Text = Format(oEnt.Amount, "#0.00")

                lblDocumentNo.Text = DocumentNoPrefix & oEnt.DocumentNo & DocumentNoSufix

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
                    .AgainstAccountCode = txtAgainstAccount.Tag
                    .CompanyCode = cmbCompany.SelectedValue
                    .DocumentDate = Format(CDate(dtpDocumentDate.Text), "yyyy-MM-dd")
                    .Notes = txtNotes.Text
                    .UserCode = ObjInfoCtl.UserCode
                    .Amount = CDbl(txtAmount.Text)
                    .DocumentNo = strDocumentNo
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(btyEntryType, oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        If MessageBox.Show("Record Added Successfully... !" & vbCr & "Do You Want To Print Voucher ?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.Yes Then
                            Call PrintVoucher()
                        End If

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

        If txtAccount.Text = "" Then
            Call MsgBox("Please Select Account..!", MsgBoxStyle.Information, Me.Text)
            'btnCustomerHelp.Focus()
            txtAccount.Focus()
            RetVal = False
            Return RetVal
        End If

        If txtAgainstAccount.Text = "" Then
            Call MsgBox("Please Select Against Account..!", MsgBoxStyle.Information, Me.Text)
            'btnAgainstAccountHelp.Focus()
            txtAgainstAccount.Focus()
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

#Region " Print Voucher "

    Private Sub PrintVoucher()
        Dim dtbReportData As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSql As String
        Dim strAmountInWord As String
        Try

            strSql = "Select	tranCrDrNoteHeader.DocumentDate, " & _
                     "          tranCrDrNoteHeader.DocumentNo As DocumentNo, " & _
                     "          ISNULL(mstCustomer.Name,'') As AccountName, " & _
                     "          ISNULL(mstCustomer.Address1,'') As Address1, " & _
                     "          ISNULL(mstCustomer.Address2,'') As Address2, " & _
                     "          ISNULL(mstCity.Name,'') As CityName, " & _
                     "          ISNULL(mstCustomer.MobileNo,'') As PinCode, " & _
                     "          tranCrDrNoteHeader.Amount, " & _
                     "          tranCrDrNoteHeader.Notes, " & _
                     "          ISNULL(mstCompany.Name,'') As CompanyName " & _
                     "FROM      tranCrDrNoteHeader " & _
                     "          LEFT JOIN mstCustomer ON tranCrDrNoteHeader.AccountCode = mstCustomer.Code " & _
                     "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstCompany ON tranCrDrNoteHeader.CompanyCode = mstCompany.Code " & _
                     "WHERE     tranCrDrNoteHeader.Code = " & intSelectedCode


            dtbReportData = OReportData.OpenRecordSet(strSql)

            If dtbReportData IsNot Nothing Then


                Dim strCompanyName As String
                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "DebitNOTE.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "DebitNOTE.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "DebitNOTE.rdlc"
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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_SEARCH_CODE, dgSearch.CurrentRow.Index).Value)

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

            intSelectedCode = CInt(Me.dgSearch.Item(GRID_SEARCH_CODE, dgSearch.CurrentRow.Index).Value)
            oEnt = oData.SelectSingleRecord(intSelectedCode)

            If intSelectedCode > 0 Then
                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(GRID_SEARCH_CODE, dgSearch.CurrentRow.Index).Value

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
            If dgSearch.RowCount > 0 Then



                intLedgerHeaderCode = CInt(Me.dgSearch.Item(GRID_SEARCH_CODE, dgSearch.CurrentRow.Index).Value)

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
                btnSearch.Focus()
            End If
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try

            dtbSearch = New DataTable

            dtbSearch = oData.SelectAllRecord(ObjInfoCtl.YearCode, btyEntryType)

            myDataView = New DataView(dtbSearch)

            dgSearch.Columns(GRID_SEARCH_CODE).DataPropertyName = dtbSearch.Columns("Code").ToString
            dgSearch.Columns(GRID_SEARCH_DATE).DataPropertyName = dtbSearch.Columns("DocumentDate").ToString
            dgSearch.Columns(GRID_SEARCH_DOCUMENTNO).DataPropertyName = dtbSearch.Columns("DocumentNo").ToString
            dgSearch.Columns(GRID_SEARCH_ACCOUNT).DataPropertyName = dtbSearch.Columns("AccountName").ToString
            dgSearch.Columns(GRID_SEARCH_CITY).DataPropertyName = dtbSearch.Columns("CityName").ToString
            dgSearch.Columns(GRID_SEARCH_AMOUNT).DataPropertyName = dtbSearch.Columns("Amount").ToString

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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_SEARCH_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_SEARCH_CODE, e.RowIndex).Value)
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

    Private Sub btnCustomerHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolAccountHelp = True
        bolAgainstAccountHelp = False

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        SearchControl.txtSearch.Text = ""
        SearchControl.dtTable = dtbAccount
        SearchControl.HelpField = "AccountName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Account Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"


    End Sub
    Private Sub txtAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtAccount.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            bolAccountHelp = True
            bolAgainstAccountHelp = False

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtAccount.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub

    Private Sub btnAgainstAccountHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolAccountHelp = False
        bolAgainstAccountHelp = True

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl.txtSearch.Text = ""
        SearchControl.dtTable = dtbAgainstAccount
        SearchControl.HelpField = "AccountName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Against Account Help"
        lblInstruction.Text = "Press F7 To Add New Master Record"


    End Sub
    Private Sub txtAgainstAccountKeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAgainstAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtAgainstAccount.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            bolAccountHelp = False
            bolAgainstAccountHelp = True

            SearchControl.dtTable = dtbAgainstAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtAgainstAccount.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Against Account Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub



#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()

        If bolAccountHelp Then
            'btnCustomerHelp.Focus()
            txtAccount.Focus()
            Exit Sub
        End If

        If bolAgainstAccountHelp Then
            'btnAgainstAccountHelp.Focus()
            txtAgainstAccount.Focus()
            Exit Sub
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolAccountHelp Then
            Dim dtbAccountBalance As DataTable

            txtAccount.Tag = r(0)
            txtAccount.Text = r(1)

            dtbAccountBalance = oAccountData.AccountBalanceBoth(txtAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            If dtbAccountBalance IsNot Nothing Then

                If dtbAccountBalance.Rows(0)("NetAmount") <> 0 Then
                    lblAccountBalance.Text = Math.Abs(dtbAccountBalance.Rows(0)("NetAmount")) & IIf(dtbAccountBalance.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                Else
                    lblAccountBalance.Text = ""
                End If



            End If


            'btnAgainstAccountHelp.Focus()
            txtAgainstAccount.Focus()
            lblInstruction.Text = ""

        End If

        If bolAgainstAccountHelp Then

            txtAgainstAccount.Tag = r(0)
            txtAgainstAccount.Text = r(1)

            txtAmount.Focus()
            lblInstruction.Text = ""

        End If

        lblInstruction.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

    Private Sub txtAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.Validated
        If Val(txtAmount.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtAmount.Text), "##,##,###.00")
            lblAmountInWord.Text = oGetData.AmtInWord(CDbl(txtAmount.Text))
        End If
    End Sub


#Region " Search Textbox Event "

    Private Sub txtSearchDocumentNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDocumentNo.TextChanged
        myDataView.RowFilter = "DocumentNo Like '%" & txtSearchDocumentNo.Text & "%'"
        dgSearch.DataSource = myDataView

    End Sub
    Private Sub txtSearchAccountName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchAccountName.TextChanged

        myDataView.RowFilter = "AccountName Like '%" & txtSearchAccountName.Text & "%'"
        dgSearch.DataSource = myDataView

    End Sub

    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged

        myDataView.RowFilter = "CityName Like '%" & txtSearchCity.Text & "%'"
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
            dtbAccount = oAccountData.SelectAllCustomerSupplierGeneralAccount(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            'btnCustomerHelp_Click(sender, e)
            Exit Sub
        End If

        If bolAgainstAccountHelp Then
            dtbAgainstAccount = oAccountData.SelectInternalAccount(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            'btnAgainstAccountHelp_Click(sender, e)
            Exit Sub
        End If
    End Sub

#End Region

  
    Private Sub dtpDocumentDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not bolFormLoad Then
            If bolAddRecord Then
                If ObjInfoCtl.AllowUserBackDatedEntry = CONST_NO Then
                    If dtpDocumentDate.Text < Format(Date.Today, "dd/MM/yyyy") Then
                        Call MsgBox("Back Dated Entry Prohibited...!", MsgBoxStyle.Critical, Me.Text)
                        dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
                        dtpDocumentDate.Focus()
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolAccountHelp Then
                txtAccount.Text = ""
                txtAccount.Tag = 0
                'btnCustomerHelp.Focus()
                txtAccount.Focus()
                Exit Sub
            End If

            If bolAgainstAccountHelp Then
                txtAgainstAccount.Text = ""
                txtAgainstAccount.Tag = 0
                'btnAgainstAccountHelp.Focus()
                txtAgainstAccount.Focus()
                Exit Sub
            End If



        End If

    End Sub

    Private Sub dtpDocumentDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDocumentDate.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            txtAccount.Focus()
        End If
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_SEARCH_CODE, dgSearch.CurrentRow.Index).Value)
        Call PrintVoucher()
    End Sub

    Private Sub txtNotes_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNotes.KeyPress
        If Asc(e.KeyChar) = 13 Then
            Call btnSave_Click(Me, New EventArgs)
        End If
    End Sub
End Class