#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO


#End Region

Public Class frmGeneralExpence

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

    Const GRID_COLUMN_EX_CODE As Byte = 0
    Const GRID_COLUMN_EX_DATE As Byte = 1
    Const GRID_COLUMN_EX_DOCUMENTNO As Byte = 2
    Const GRID_COLUMN_EX_ACCOUNT As Byte = 3
    Const GRID_COLUMN_EX_CITY As Byte = 4
    Const GRID_COLUMN_EX_AMOUNT As Byte = 5
    Const GRID_COLUMN_EX_SETTLE_AMOUNT As Byte = 6
    Const GRID_COLUMN_EX_USER As Byte = 7

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.GeneralExpence
    Dim oEnt As New Entities.GeneralExpence

    Dim dtbGeneralExpence As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Business Object
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    'Dim oExpenceAccountData As New Business.GeneralAccount
    'Dim oExpenceAccountEnt As New Entities.GeneralAccount

    Dim oAccountData As New Business.Account
    Dim oAccountrEnt As New Entities.Account


    Dim OGetRecordSet As New Business.GetRecordSet

    Dim oAccountSetup As New Business.AccountSetup

    Dim dtbCompany As New DataTable
    Dim dtbSearchCompany As New DataTable

    Dim dtbAccount As New DataTable
    Dim dtbExpenceAccount As New DataTable

    Dim bolExpenceAccountHelp As Boolean = False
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

            dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbExpenceAccount = oAccountData.SelectCashBankAccount(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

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
            End If

        End If

    End Sub

#End Region

#Region " Reset Controls "

    Public Sub ResetControls()

        With Me

            .cmbCompany.Enabled = True
            .dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpReceiptDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .TabControlMain.SelectedTab = TabControlMain.TabPages(0)

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            .txtPaidByAccount.Tag = 0
            .txtPaidByAccount.Text = ""
            .txtGSTP.Text = ""
            .txtGSTAmt.Text = ""
            .txtNotes.Text = ""

            .txtAmount.Text = ""

            .lblAccountBalance.Text = ""
            .lblPayByAccountBalance.Text = ""
            .lblAmountToWord.Text = ""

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
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL)
                intVoucherType = CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(cmbCompany.SelectedValue, CONST_VOUCHERTYPE_EXPENCE_ENTRY_ILLEGAL)
                intVoucherType = CONST_VOUCHERTYPE_EXPENCE_ENTRY_ILLEGAL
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
                    strDocumentNo = Format(CInt(oData.SelectMaxBillNo(cmbCompany.SelectedValue, _
                                                               ObjInfoCtl.YearCode, _
                                                               CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL _
                                                               )), strDocumentNoFormat)

                Else
                    strDocumentNo = Format(Now(), "ddMMHHmm")
                End If

                lblDocumentNo.Text = strDocumentNo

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

#Region " Company Changes "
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
                .txtAccount.Tag = oEnt.AccountCode
                .txtPaidByAccount.Tag = oEnt.ExpenceAccountCode

                oAccountrEnt = oAccountData.SelectSingleRecord(oEnt.AccountCode)
                If oAccountrEnt IsNot Nothing Then
                    .txtAccount.Text = oAccountrEnt.Name
                Else
                    .txtAccount.Text = ""
                End If


                oAccountrEnt = oAccountData.SelectSingleRecord(oEnt.ExpenceAccountCode)

                If oAccountrEnt IsNot Nothing Then
                    .txtPaidByAccount.Text = oAccountrEnt.Name
                Else
                    .txtPaidByAccount.Text = ""
                End If

                .txtNotes.Text = oEnt.Notes

                .txtReferenceNo.Text = oEnt.ReferenceNo
                .dtpReceiptDate.Text = Format(oEnt.ReferenceDate, "dd/MM/yyyy")

                .txtAmount.Text = Format(oEnt.Amount, "#0.00")
                .txtGSTP.Text = oEnt.Percentage
                .txtGSTAmt.Text = oEnt.TAXAmount
                .cmbCompany.SelectedValue = oEnt.CompanyCode

                lblDocumentNo.Text = oEnt.DocumentNo

            End With
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean
        Dim objDBError As New DBError
        Dim RetVal As Boolean = True
        Dim intVATAccount, intAddVATAccount As Integer
        Try
            intVATAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.PurchaseCSTAccount, cmbCompany.SelectedValue)
            intAddVATAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.PurchaseAddVATAccount, cmbCompany.SelectedValue)

            If ValidateData() Then

                With oEnt

                    .AccountCode = txtAccount.Tag
                    .Amount = CDbl(txtAmount.Text)
                    .AccountCode = txtAccount.Tag
                    .ExpenceAccountCode = txtPaidByAccount.Tag
                    .CompanyCode = cmbCompany.SelectedValue
                    .DocumentDate = Format(CDate(dtpReceiptDate.Text), "yyyy-MM-dd")
                    .DocumentNo = strDocumentNo 
                    .TAXAmount = txtGSTAmt.Text
                    .Percentage = txtGSTP.Text
                    .VATAccount = intVATAccount
                    .AddVATAccount = intAddVATAccount
                    .Notes = txtNotes.Text
                    .ReferenceNo = txtReferenceNo.Text
                    .ReferenceDate = Format(CDate(dtpReceiptDate.Text), "yyyy-MM-dd")
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode

                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(btyEntryType, oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode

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


        'If Format(dtpReceiptDate.Value, "yyyy-MM-dd") < ObjInfoCtl.datYearStartDate Or _
        '    Format(dtpReceiptDate.Value, "yyyy-MM-dd") > ObjInfoCtl.datYearEndDate Then
        '    RetVal = False
        '    Call MsgBox("Date Not In Financial Year")
        '    Return RetVal
        'End If
        If CDate(dtpReceiptDate.Text) < ObjInfoCtl.datYearStartDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpReceiptDate.Focus()
            Return RetVal
        End If

        If CDate(dtpReceiptDate.Text) > ObjInfoCtl.datYearEndDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpReceiptDate.Focus()
            Return RetVal
        End If


        If txtPaidByAccount.Text = "" Then
            Call MsgBox("Please Select Expence Account..!", MsgBoxStyle.Information, Me.Text)
            'btnPaidByAccount.Focus()
            txtPaidByAccount.Focus()
            RetVal = False
            Return RetVal
        End If

        If txtAccount.Text = "" Then
            Call MsgBox("Please Select Account..!", MsgBoxStyle.Information, Me.Text)
            'btnAccountHelp.Focus()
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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_EX_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_EX_CODE, dgSearch.CurrentRow.Index).Value)
        oEnt = oData.SelectSingleRecord(intSelectedCode)

        If intSelectedCode Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_EX_CODE, dgSearch.CurrentRow.Index).Value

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

            dtbGeneralExpence = New DataTable
            dtbGeneralExpence = oData.SelectAllRecord(ObjInfoCtl.YearCode, btyEntryType)

            myDataView = New DataView(dtbGeneralExpence)

            dgSearch.Columns(GRID_COLUMN_EX_ACCOUNT).DataPropertyName = dtbGeneralExpence.Columns("AccountName").ToString
            dgSearch.Columns(GRID_COLUMN_EX_AMOUNT).DataPropertyName = dtbGeneralExpence.Columns("Amount").ToString
            dgSearch.Columns(GRID_COLUMN_EX_CITY).DataPropertyName = dtbGeneralExpence.Columns("CityName").ToString
            dgSearch.Columns(GRID_COLUMN_EX_CODE).DataPropertyName = dtbGeneralExpence.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_EX_DATE).DataPropertyName = dtbGeneralExpence.Columns("DocumentDate").ToString
            dgSearch.Columns(GRID_COLUMN_EX_DOCUMENTNO).DataPropertyName = dtbGeneralExpence.Columns("DocumentNo").ToString
            dgSearch.Columns(GRID_COLUMN_EX_SETTLE_AMOUNT).DataPropertyName = dtbGeneralExpence.Columns("SettleAmount").ToString
            dgSearch.Columns(GRID_COLUMN_EX_USER).DataPropertyName = dtbGeneralExpence.Columns("UserName").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_EX_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_EX_CODE, e.RowIndex).Value)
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

    Private Sub btnAccountHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolAccountHelp = True
        bolExpenceAccountHelp = False

        SearchControl.dtTable = dtbAccount


        SearchControl.HelpField = "AccountName"


        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Account Help"
        lblInstruction.Text = ""


    End Sub
    Private Sub txtAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtAccount.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            bolAccountHelp = True
            bolExpenceAccountHelp = False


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

    Private Sub btnExpenceAccountHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolExpenceAccountHelp = True
        bolAccountHelp = False

        SearchControl.dtTable = dtbExpenceAccount
        SearchControl.HelpField = "AccountName"
        SearchControl.txtSearch.Text = ""

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False


        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "General Account Help"
        lblInstruction.Text = "F7 For New Record"

    End Sub
    Private Sub txtPaidByAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPaidByAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtPaidByAccount.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            bolExpenceAccountHelp = True
            bolAccountHelp = False

            SearchControl.dtTable = dtbExpenceAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtPaidByAccount.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "General Account Help"
            lblInstruction.Text = "F7 For New Record"

        End If
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        lblInstruction.Text = ""
        pnlHelpGrid.SendToBack()

        If bolAccountHelp Then
            'btnAccountHelp.Focus()
            txtAccount.Focus()
            Exit Sub
        End If

        If bolExpenceAccountHelp Then
            'btnPaidByAccount.Focus()
            txtPaidByAccount.Focus()
            Exit Sub
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Dim dtbAccountLedger As DataTable
        Try


            If bolAccountHelp Then

                txtAccount.Text = r(1)
                txtAccount.Tag = r(0)
                'btnPaidByAccount.Focus()
                txtPaidByAccount.Focus()

                dtbAccountLedger = oAccountData.AccountBalanceLegal(txtAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                If dtbAccountLedger IsNot Nothing Then
                    lblAccountBalance.Visible = True
                    If dtbAccountLedger.Rows(0)("NetAmount") <> 0 Then
                        lblAccountBalance.Text = Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) & IIf(dtbAccountLedger.Rows(0)("NetAmount") > 0, " Cr.", " Dr.")
                    Else
                        lblAccountBalance.Text = ""
                    End If
                End If


                lblInstruction.Text = ""

            ElseIf bolExpenceAccountHelp Then

                txtPaidByAccount.Tag = r(0)
                txtPaidByAccount.Text = r(1)


                txtAmount.Focus()
                lblInstruction.Text = ""

                dtbAccountLedger = oAccountData.AccountBalanceLegal(txtPaidByAccount.Tag, ObjInfoCtl.YearCode, CDate(dtpDocumentDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                If dtbAccountLedger IsNot Nothing Then
                    lblPayByAccountBalance.Visible = True
                    If dtbAccountLedger.Rows(0)("NetAmount") <> 0 Then
                        lblPayByAccountBalance.Text = Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) & IIf(dtbAccountLedger.Rows(0)("NetAmount") > 0, " Cr.", " Dr.")
                    Else
                        lblPayByAccountBalance.Text = ""
                    End If
                End If


            End If


            lblInstruction.Text = ""
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region


    Private Sub txtAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.Validated
        If Val(txtAmount.Text) > 0 Then

            txtAmount.Text = Format(CDbl(txtAmount.Text), "##,##,###.00")
            lblAmountToWord.Text = OGetRecordSet.AmtInWord(txtAmount.Text)

        End If
    End Sub

    Private Sub dtpDocumentDate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        If Not bolFormLoad Then

            If CDate(dtpDocumentDate.Text) < ObjInfoCtl.datYearStartDate Or _
                CDate(dtpDocumentDate.Text) > ObjInfoCtl.datYearEndDate Then

                Call MsgBox("Date Not In Financial Year")
                dtpDocumentDate.Focus()
                Exit Sub
            End If

        End If

    End Sub

#Region " Print Voucher "
    Private Sub PrintVoucher()
        Dim dtbReportData As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSql As String
        Dim strAmountInWord As String

        Try

            strSql = "Select	tranExpenceEntry.DocumentDate, " & _
                    "           tranExpenceEntry.DocumentNo As DocumentNo,   tranExpenceEntry.DocumentNoSufix as TAX, tranExpenceEntry.DocumentNoPrefix AS Per, " & _
                    "          ISNULL(mstAccount.Name,'') As AccountName, " & _
                    "          mstAccount.Address1 As Address1,  mstAccount.Address2 As Address2,  " & _
                    "          ISNULL(mstCity.Name,'') As CityName, " & _
                    "          ISNULL(mstCity.PinCode,'') As PinCode, " & _
                    "          tranExpenceEntry.Amount, " & _
                    "          tranExpenceEntry.Notes, " & _
                    "          ISNULL(mstCompany.Name,'') As CompanyName " & _
                    "FROM      tranExpenceEntry " & _
                    "          LEFT JOIN mstAccount ON tranExpenceEntry.AccountCode = mstAccount.Code " & _
                    "          LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code " & _
                    "          LEFT JOIN mstCompany ON tranExpenceEntry.CompanyCode = mstCompany.Code " & _
                    "WHERE     tranExpenceEntry.Code = " & intSelectedCode


            dtbReportData = OReportData.OpenRecordSet(strSql)

            If dtbReportData IsNot Nothing Then


                Dim strCompanyName As String
                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "VOU_ExpenceEntry.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOU_ExpenceEntry.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "VOU_ExpenceEntry.rdlc"
                End If


                strCompanyName = dtbReportData(0)("CompanyName")

                Dim p As ReportParameter()
                p = New ReportParameter(1) {}


                p(0) = New ReportParameter("CompanyName", strCompanyName)

                strAmountInWord = OReportData.AmtInWord(dtbReportData.Rows(0)("Amount"))

                p(1) = New ReportParameter("AmountInWord", strAmountInWord)

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_Expense", dtbReportData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)

                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub dtpReceiptDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        If bolAddRecord Then
            If ObjInfoCtl.AllowUserBackDatedEntry = CONST_NO Then
                If dtpReceiptDate.Text < Format(Date.Today, "dd/MM/yyyy") Then
                    Call MsgBox("Back Dated Entry Prohibited...!", MsgBoxStyle.Critical, Me.Text)
                    dtpReceiptDate.Text = Format(Date.Today, "dd/MM/yyyy")
                    dtpReceiptDate.Focus()
                End If
            End If
        End If
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolAccountHelp Then
                txtAccount.Text = ""
                txtAccount.Tag = 0
                'btnAccountHelp.Focus()
                txtAccount.Focus()
                Exit Sub
            End If

            If bolExpenceAccountHelp Then
                txtPaidByAccount.Text = ""
                txtPaidByAccount.Tag = 0
                'btnPaidByAccount.Focus()
                txtPaidByAccount.Focus()
                Exit Sub
            End If


        End If

    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
          Call PrintVoucher()
    End Sub

    Private Sub txtNotes_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNotes.KeyPress
        If Asc(e.KeyChar) = 13 Then
            Call btnSave_Click(Me, New EventArgs)
        End If
    End Sub

    Private Sub dtpDocumentDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDocumentDate.KeyPress
        If Asc(e.KeyChar) = 13 Then
            Call btnSave_Click(Me, New EventArgs)
        End If
    End Sub

    Private Sub btnItemCat_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemCat.Click
        Dim frm As New frmGeneralAccount 
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        myDataView.RowFilter = "CustomerName LIKE '%" & txtSearch.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtGSTP_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGSTP.KeyUp
        If txtGSTP.Text <> "" Then
            txtGSTAmt.Text = (txtAmount.Text * txtGSTP.Text) / 100
        End If
    End Sub
End Class