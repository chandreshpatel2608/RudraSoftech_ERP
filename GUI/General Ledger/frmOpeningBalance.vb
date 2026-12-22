#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmOpeningBalance
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.OpeningBalance
    Dim oEnt As New Entities.OpeningBalance

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim dtbAccount As DataTable

    Dim oCompanyData As New Business.Company

    Dim dtbCompany As New DataTable


    Dim bolCustomerHelp As Boolean = False
    Dim bolSupplierHelp As Boolean = False
    Dim bolGeneralAccountHelp As Boolean = False
    Dim bolCashHelp As Boolean = False
    Dim bolBankHelp As Boolean = False

    Dim bolFormload As Boolean = True
    Dim btyEntryType As Byte
    Dim intVoucherType As Integer

    Dim bolPanelHideByEscape As Boolean = False

    Dim oGetRecordSet As New Business.GetRecordSet
    Dim dtbOpeningBalanceData As New DataTable


#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            oData = New Business.OpeningBalance()
            oEnt = New Entities.OpeningBalance()



            dtbCompany = oCompanyData.SelectAllRecord()
            If dtbCompany IsNot Nothing Then
                With Me
                    .cmbCompany.DataSource = dtbCompany
                    .cmbCompany.ValueMember = "CompanyCode"
                    .cmbCompany.DisplayMember = "CompanyName"
                    .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If

            dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call ResetControls()

            bolFormload = False
            Call GetOpeningBalanceDifferenceData()

            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()
        With Me

            .txtAccount.Tag = 0
            .txtAccount.Text = ""
            .txtAmount.Text = ""
            .txtNotes.Text = ""

            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            .cmbNTType.SelectedIndex = 0

            .dtpDocumentDate.Text = ObjInfoCtl.datYearStartDate

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)

            .dtpDocumentDate.Focus()

        End With
    End Sub


    Public Sub SetToolBarButton(ByVal mode As frmMode)

        btnSave.Visible = True
        btnSaveSeparator.Visible = True
        btnDelete.Visible = True
        btnDeleteSeparator.Visible = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then

            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False
        ElseIf mode = frmMode.Search Then

            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False

        ElseIf mode = frmMode.View Then

            btnSave.Visible = False
            btnSaveSeparator.Visible = False

        End If
    End Sub
#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            If ObjInfoCtl.UserType = CONST_USERTYPE_ADMIN Then

                Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
                btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                Call GetRecordDetail()
            End If

        ElseIf e.KeyCode = Keys.F9 Then

            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call GetRecordDetail()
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
            Me.pnlEntryMain.BackColor = Drawing.Color.LightGray
            Me.pnlDetail.BackColor = Drawing.Color.LightGray

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.pnlEntryMain.BackColor = Drawing.Color.RosyBrown
            Me.pnlDetail.BackColor = Drawing.Color.RosyBrown

        End If

    End Sub
#End Region

#Region " Get Opening Balance Difference Data "
    Private Sub GetOpeningBalanceDifferenceData()
        Dim strSql As String
        Try
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then

                strSql = "Select    ISNULL(SUM((CASE WHEN NTTYPE = 0 THEN Amount ELSE 0 END)),0) As DebitBalance,  " & _
                         "          ISNULL(SUM((CASE WHEN NTTYPE = 1 THEN Amount ELSE 0 END)),0) As CreditBalance  " & _
                         "FROM      stmLedger " & _
                         "WHERE     stmLedger.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                         "          stmLedger.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " AND " & _
                         "          stmLedger.CompanyCode = " & cmbCompany.SelectedValue

            Else
                strSql = "Select    ISNULL(SUM((CASE WHEN NTTYPE = 0 THEN Amount ELSE 0 END)),0) As DebitBalance,  " & _
                         "          ISNULL(SUM((CASE WHEN NTTYPE = 1 THEN Amount ELSE 0 END)),0) As CreditBalance  " & _
                         "FROM      stmLedgerDuplicate " & _
                         "WHERE     stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                         "          stmLedgerDuplicate.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " AND " & _
                         "          stmLedgerDuplicate.CompanyCode = " & cmbCompany.SelectedValue
            End If

            dtbOpeningBalanceData = oGetRecordSet.OpenRecordSet(strSql)

            txtDebitBalance.Text = Format(CDbl(dtbOpeningBalanceData.Rows(0)("DebitBalance")), "#0.00")
            txtCreditBalance.Text = Format(CDbl(dtbOpeningBalanceData.Rows(0)("CreditBalance")), "#0.00")

            If CDbl(txtDebitBalance.Text) > CDbl(txtCreditBalance.Text) Then
                txtOpeningDifference.Text = Format(CDbl(txtDebitBalance.Text) - CDbl(txtCreditBalance.Text), "#0.00")
                lblDifference.Text = "Dr."
            Else
                txtOpeningDifference.Text = Format(CDbl(txtCreditBalance.Text) - CDbl(txtDebitBalance.Text), "#0.00")
                lblDifference.Text = "Cr."
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Methods"

    Public Sub GetRecordDetail()
        Try
            oEnt = oData.SelectSingleRecord(btyEntryType, txtAccount.Tag, cmbCompany.SelectedValue, ObjInfoCtl.YearCode)

            If oEnt IsNot Nothing Then

                bolEditRecord = True
                bolAddRecord = False

                With Me
                    intSelectedCode = oEnt.Code
                    .dtpDocumentDate.Text = Format(oEnt.DocumentDate, "dd/MM/yyyy")
                    .txtAmount.Text = Format(CDbl(oEnt.Amount), "#0.00")
                    .txtNotes.Text = oEnt.Notes
                    .cmbNTType.SelectedIndex = oEnt.NTType

                End With

                
            Else
                oEnt = New Entities.OpeningBalance
                oData = New Business.OpeningBalance

                txtAmount.Text = 0
                txtNotes.Text = ""

                bolAddRecord = True
                bolEditRecord = False

            End If

            txtAmount.Focus()
            txtAmount.SelectAll()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            With oEnt

                .AccountCode = Me.txtAccount.Tag
                If Val(txtAmount.Text) <> 0 Then
                    .Amount = CDbl(txtAmount.Text)
                Else
                    .Amount = 0
                End If

                .CompanyCode = Me.cmbCompany.SelectedValue
                .DocumentDate = CDate(Me.dtpDocumentDate.Text)
                .Notes = Me.txtNotes.Text
                .NTType = Me.cmbNTType.SelectedIndex
                .UserCode = ObjInfoCtl.UserCode
                .IsSettle = CONST_NO

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    .VoucherTypeCode = CONST_VOUCHERTYPE_OPENINGBALANCE
                Else
                    .VoucherTypeCode = CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL
                End If

                .YearCode = ObjInfoCtl.YearCode

            End With

            If bolAddRecord Then

                objDBError = oData.InsertRecord(btyEntryType, oEnt)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    DialogResult = Windows.Forms.DialogResult.Cancel
                Else

                    intSelectedCode = objDBError.ReturnCode

                    Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                    DialogResult = Windows.Forms.DialogResult.OK
                    Call ResetControls()
                    'btnAccountHelp.Focus()
                    txtAccount.Focus()
                    bolAddRecord = True
                    bolEditRecord = False
                End If

            Else
                If oEnt.Amount <> 0 Then
                    objDBError = oData.UpdateRecord(btyEntryType, oEnt)
                Else
                    objDBError = oData.DeleteRecord(oEnt.Code)
                End If


                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    DialogResult = Windows.Forms.DialogResult.Cancel
                Else

                    Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                    DialogResult = Windows.Forms.DialogResult.OK
                    Call ResetControls()
                    'btnAccountHelp.Focus()
                    txtAccount.Focus()
                    bolAddRecord = True
                    bolEditRecord = False
                End If

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function

#End Region

#Region "Toolbar Button Events"

#Region " Delete Click "

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

        'Dim objDBError As New DBError

        'intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_COLOR_CODE, dgSearch.CurrentRow.Index).Value)


        'If intSelectedCode Then
        '    Dim dlgResult As DialogResult
        '    Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_COLOR_NAME, dgSearch.CurrentRow.Index).Value

        '    dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        '    If dlgResult = DialogResult.Yes Then
        '        objDBError = oData.DeleteRecord(intSelectedCode)
        '        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
        '            MessageBox.Show("Record deletion has failed" & vbNewLine & _
        '                            "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
        '                            "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Else
        '            Call LoadDataInGrid()
        '        End If

        '    End If
        'End If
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

        Call SaveData()
        Call GetOpeningBalanceDifferenceData()
        SetToolBarButton(frmMode.Add)
        bolAddRecord = True
        bolEditRecord = False

    End Sub
#End Region

#End Region

#Region " Help Button Click "

    Private Sub btnAccountHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbAccount.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(3).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"


        Else
            Call MsgBox("No Records Found for Account ...!!!")
            Exit Sub

        End If

    End Sub
    Private Sub txtAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtAccount.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtAccount.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"
            'lblInstruction.Text = ""

        End If
    End Sub
#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtAccount.Tag = r(0)
        txtAccount.Text = r(1)

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        Call GetRecordDetail()


    End Sub

#End Region

#Region " Amount Validate "

    Private Sub txtAmount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.Validated
        If Val(txtAmount.Text) > 0 Then
            txtAmount.Text = Format(CDbl(txtAmount.Text), "#0.00")
        Else
            txtAmount.Text = Format(0, "#0.00")
        End If
    End Sub

#End Region

    Private Sub cmbCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbCompany.SelectedValueChanged
        If Not bolFormload Then
            Call GetRecordDetail()
        End If
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then


            txtAccount.Text = ""
            txtAccount.Tag = 0
            txtAccount.Focus()
            Exit Sub
        End If





    End Sub

End Class