#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmBank

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_BANK_CODE As Byte = 0
    Const GRID_COLUMN_BANK_NAME As Byte = 1
    Const GRID_COLUMN_BANK_ACCOUNTNO As Byte = 2
    Const GRID_COLUMN_BANK_BRANCH As Byte = 3

#End Region

#Region " Constants For Cheque Grid "

    Const GRID_COLUMN_CHEQUE_CODE As Byte = 0
    Const GRID_COLUMN_CHEQUE_ISSUEDATE As Byte = 1
    Const GRID_COLUMN_CHEQUE_FROM_CHEQUENO As Byte = 2
    Const GRID_COLUMN_CHEQUE_TO_CHEQUENO As Byte = 3
    Const GRID_COLUMN_CHEQUE_TOTAL_CHEQUES As Byte = 4

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.BankMaster
    Dim oEnt As New Entities.BankMaster

    Dim oChequeHeaderData As New Business.ChequeHeader
    Dim oChequeHeaderEnt As New Entities.ChequeHeader

    Dim oChequeDetailData As New Business.ChequeDetail
    Dim oChequeDetailEnt As New Entities.ChequeDetail

    Dim dtbBank As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim oCityData As New Business.City
    Dim OEntCity As New Entities.City
    Dim dtbCity As New DataTable

    Dim bolPanelHideByEscape As Boolean = False

    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

#End Region

#Region " Form_Load "

    Private Sub frmBank_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmCityMaster As New frmCity

            dlgResult = frmCityMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then

                frmCityMaster.Close()
                frmCityMaster.Dispose()

                dtbCity = oCityData.SelectAllCityHelp()

                SeachGrid.dtTable = dtbCity
                SeachGrid.HelpField = "CityName"
                SeachGrid.LoadDataTableData = True
                SeachGrid.SearchGridNew.Columns(0).Visible = False

                SeachGrid.txtSearch.Focus()
                lblHelpName.Text = " City Help"

                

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


            dtbCity = oCityData.SelectAllCityHelp()

            Call ResetControls()
            Call ResetChequeControls()

            SetToolBarButton(frmMode.Add)


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()
        With Me
            .txtName.Text = ""
            .txtCity.Text = ""
            .txtCity.Tag = 0

            .txtAccountNo.Text = ""
            .cmbAccountType.SelectedIndex = 0
            .txtBranch.Text = ""

            .txtAddress1.Text = ""
            .txtAddress2.Text = ""
            .txtPinCode.Text = ""

            .txtPhoneNo.Text = ""
            .txtMobileNo.Text = ""
            .txtEmailID.Text = ""
            .txtWebSite.Text = ""
            .txtCardSwapPercentage.Text = 0

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtName.Focus()
            .txtName.Select()
        End With
    End Sub

    Public Sub ResetChequeControls()

        With Me
            .dtpChequeIssueDate.Value = Date.Today
            .txtFromChequeNo.Text = ""
            .txtToChequeNo.Text = ""
            .txtNoOfCheques.Text = ""

            .dgChequeDetail.RowCount = 0
            .dgChequeDetail.Rows.Clear()


        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        '  btnAddSeparator.Visible = True
        btnEdit.Enabled = True
        '  btnEditSeparator.Visible = True
        btnSave.Enabled = True
        ' btnSaveSeparator.Visible = True
        btnDelete.Enabled = True
        ' btnDeleteSeparator.Visible = True
        btnCancel.Enabled = True
        ' btnCancelSeparator.Visible = True
        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False
            '    btnAddSeparator.Visible = False
            btnEdit.Enabled = False
            '   btnEditSeparator.Visible = False
            btnDelete.Enabled = False
            '  btnDeleteSeparator.Visible = False
        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            ' btnEditSeparator.Visible = False
            btnSave.Enabled = False
            ' btnSaveSeparator.Visible = False
            btnDelete.Enabled = False
            'btnDeleteSeparator.Visible = False
            btnCancel.Enabled = False
            ' btnCancelSeparator.Visible = False
        ElseIf mode = frmMode.View Then
            btnAdd.Enabled = False
            ' btnAddSeparator.Visible = False
            btnSave.Enabled = False
            ' btnSaveSeparator.Visible = False
            btnCancel.Enabled = False
            ' btnCancelSeparator.Visible = False
        End If
    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbChequeData As New DataTable
        Dim intX As Integer

        Try
            oEnt = oData.SelectSingleRecord(intPassCode)

            With Me

                .txtName.Text = oEnt.Name

                .txtAccountNo.Text = oEnt.AccountNo
                .cmbAccountType.Text = oEnt.AccountType

                .txtBranch.Text = oEnt.Branch

                .txtAddress1.Text = oEnt.Address1

                .txtAddress2.Text = oEnt.Address2

                .txtCity.Tag = oEnt.CityCode

                OEntCity = oCityData.SelectSingleRecord(oEnt.CityCode)
                If OEntCity IsNot Nothing Then
                    .txtCity.Text = OEntCity.Name
                Else
                    .txtCity.Text = ""
                End If

                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo
                .txtEmailID.Text = oEnt.EmailID
                .txtWebSite.Text = oEnt.WebSite
                .txtCardSwapPercentage.Text = oEnt.CardSwapPercentage

                .cmbCompany.SelectedValue = oEnt.CompanyCode

                dtbChequeData = oChequeHeaderData.SelectAllRecord(oEnt.Code)

                If dtbChequeData.Rows.Count > 0 Then

                    dgChequeDetail.Rows.Add(dtbChequeData.Rows.Count)

                    For intX = 0 To dtbChequeData.Rows.Count - 1

                        dgChequeDetail.Item(GRID_COLUMN_BANK_CODE, intX).Value = dtbChequeData.Rows(intX)("Code")
                        dgChequeDetail.Item(GRID_COLUMN_CHEQUE_FROM_CHEQUENO, intX).Value = dtbChequeData.Rows(intX)("FromChequeNo")
                        dgChequeDetail.Item(GRID_COLUMN_CHEQUE_ISSUEDATE, intX).Value = Format(dtbChequeData.Rows(intX)("ReceivedDate"), "dd-MM-yyyy")
                        dgChequeDetail.Item(GRID_COLUMN_CHEQUE_TO_CHEQUENO, intX).Value = dtbChequeData.Rows(intX)("ToChequeNo")
                        dgChequeDetail.Item(GRID_COLUMN_CHEQUE_TOTAL_CHEQUES, intX).Value = dtbChequeData.Rows(intX)("NoOfCheques")

                    Next
                End If

            End With



        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True

        If txtName.Text = "" Then
            Call MsgBox("Please Enter Name..!", MsgBoxStyle.Information, Me.Text)
            txtName.Focus()
            RetVal = False
            Return RetVal
        End If
        If txtCity.Text = "" Then
            txtCity.Tag = 0
            'RetVal = False
            'Return RetVal
        End If

        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim intChequeHeaderCode As Integer
        Dim intChequeNo As Integer
        Dim intX As Integer
        Dim intY As Integer
        Dim intBankCode As Integer

        Try

            If ValidateData() Then

                With oEnt

                    .Name = Me.txtName.Text

                    .AccountNo = Me.txtAccountNo.Text
                    .AccountType = Me.cmbAccountType.Text

                    .Branch = Me.txtBranch.Text

                    .Address1 = Me.txtAddress1.Text

                    .Address2 = Me.txtAddress2.Text

                    .CityCode = Me.txtCity.Tag
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo.Text
                    .MobileNo = Me.txtMobileNo.Text

                    .EmailID = Me.txtEmailID.Text
                    .WebSite = Me.txtWebSite.Text
                    .CardSwapPercentage = Me.txtCardSwapPercentage.Text
                    .CompanyCode = Me.cmbCompany.SelectedValue
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else

                        'Add Cheque Header and Detail Records
                        intBankCode = objDBError.ReturnCode

                        For intX = 0 To dgChequeDetail.Rows.Count - 1

                            With oChequeHeaderEnt
                                .BankCode = intBankCode
                                .FromChequeNo = dgChequeDetail.Item(GRID_COLUMN_CHEQUE_FROM_CHEQUENO, intX).Value
                                .NoOfCheques = dgChequeDetail.Item(GRID_COLUMN_CHEQUE_TOTAL_CHEQUES, intX).Value
                                .ToChequeNo = dgChequeDetail.Item(GRID_COLUMN_CHEQUE_TO_CHEQUENO, intX).Value
                                .ReceivedDate = dgChequeDetail.Item(GRID_COLUMN_CHEQUE_ISSUEDATE, intX).Value
                            End With

                            objDBError = oChequeHeaderData.InsertRecord(oChequeHeaderEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Insert Company Bank Detail Failed" & vbNewLine & _
                                                "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Function
                            End If

                            intChequeHeaderCode = objDBError.ReturnCode

                            ''''Insert Cheque Details
                            intChequeNo = CInt(oChequeHeaderEnt.FromChequeNo)

                            For intY = 0 To CInt(oChequeHeaderEnt.NoOfCheques) - 1

                                With oChequeDetailEnt
                                    .BankCode = intBankCode
                                    .HeaderCode = intChequeHeaderCode
                                    .ChequeNo = intChequeNo
                                    .ChequeStatus = ChequeStatus.UnIssued
                                End With

                                objDBError = oChequeDetailData.InsertRecord(oChequeDetailEnt)
                                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                    MessageBox.Show("Insert Cheque Detail Data Failed" & vbNewLine & _
                                                    "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Function
                                End If

                                intChequeNo += 1

                            Next

                        Next

                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        Call ResetControls()
                        Call ResetChequeControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                Else
                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(oEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                        Call ResetControls()
                        Call ResetChequeControls()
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

#Region "Toolbar Button Events"

#Region " Add Click "
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetControls()
        Call ResetChequeControls()

    End Sub
#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BANK_CODE, dgSearch.CurrentRow.Index).Value)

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

        Try


            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BANK_CODE, dgSearch.CurrentRow.Index).Value)


            If intSelectedCode > 0 Then
                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_BANK_NAME, dgSearch.CurrentRow.Index).Value

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = oData.DeleteRecord(intSelectedCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call LoadDataInGrid()
                        'manthan
                        If dgSearch.Rows.Count > 0 Then
                            SetToolBarButton(frmMode.View)
                        Else
                            SetToolBarButton(frmMode.Search)
                        End If
                        Call LoadDataInGrid()
                    End If

                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        ' platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
        Call ResetChequeControls()
        TabControlMain.SelectTab(1)
        '  SetToolBarButton(frmMode.Search)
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
        If platinumTextbox.platinumTextBox.requiredFieldsCheck(Me) = True Then
            Call SaveData()
            SetToolBarButton(frmMode.Add)
            bolAddRecord = True
            bolEditRecord = False
        Else
            MsgBox("There are required fields in the Bank!", MsgBoxStyle.Exclamation, Me.Text)
        End If

    End Sub
#End Region

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            Call LoadDataInGrid()
            If dgSearch.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)
            End If
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

    Private Sub cmbAccountType_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbAccountType.GotFocus
        cmbAccountType.DroppedDown = True
    End Sub


#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()
        Dim intI As Integer
        Try
            dtbBank = New DataTable
            dtbBank = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            If dtbBank.Rows.Count > 0 Then

                dgSearch.Rows.Clear()
                dgSearch.Columns(GRID_COLUMN_BANK_CODE).DataPropertyName = dtbBank.Columns("BankCode").ToString
                dgSearch.Columns(GRID_COLUMN_BANK_NAME).DataPropertyName = dtbBank.Columns("BankName").ToString
                dgSearch.Columns(GRID_COLUMN_BANK_ACCOUNTNO).DataPropertyName = dtbBank.Columns("AccountNo").ToString
                dgSearch.Columns(GRID_COLUMN_BANK_BRANCH).DataPropertyName = dtbBank.Columns("Branch").ToString

                For intI = 0 To dtbBank.Rows.Count - 1
                    dgSearch.Rows.Add(dtbBank.Rows(intI)("BankCode"), _
                                       dtbBank.Rows(intI)("BankName"), _
                                       dtbBank.Rows(intI)("AccountNo"), _
                                       dtbBank.Rows(intI)("Branch") _
                                       )

                Next
                SetToolBarButton(frmMode.Search)
                dgSearch.Focus()

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BANK_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If
    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_BANK_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(intSelectedCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If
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


    Private Sub tabSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabSearch.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
    End Sub

    Private Sub txtWebSite_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtWebSite.LostFocus

        tabDetailCheque.Focus()

    End Sub

    Private Sub txtNoOfCheques_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNoOfCheques.Validated
        txtToChequeNo.Text = CInt(txtFromChequeNo.Text) + CInt(txtNoOfCheques.Text) - 1
    End Sub

    Private Sub btnChequeSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChequeSave.Click
        Dim intX As Integer
        Dim intChequeNo As Integer
        Dim objDBError As New Business.DBError
        Dim intChequeHeaderCode As Integer

        Try

            dgChequeDetail.Rows.Add(1)

            dgChequeDetail.Item(GRID_COLUMN_CHEQUE_CODE, dgChequeDetail.Rows.Count - 1).Value = 0
            dgChequeDetail.Item(GRID_COLUMN_CHEQUE_ISSUEDATE, dgChequeDetail.Rows.Count - 1).Value = Format(dtpChequeIssueDate.Value, "dd-MM-yyyy")
            dgChequeDetail.Item(GRID_COLUMN_CHEQUE_FROM_CHEQUENO, dgChequeDetail.Rows.Count - 1).Value = CInt(txtFromChequeNo.Text)
            dgChequeDetail.Item(GRID_COLUMN_CHEQUE_TO_CHEQUENO, dgChequeDetail.Rows.Count - 1).Value = CInt(txtToChequeNo.Text)
            dgChequeDetail.Item(GRID_COLUMN_CHEQUE_TOTAL_CHEQUES, dgChequeDetail.Rows.Count - 1).Value = CInt(txtNoOfCheques.Text)

            If bolEditRecord Then


                With oChequeHeaderEnt
                    .BankCode = oEnt.Code
                    .FromChequeNo = CInt(txtFromChequeNo.Text)
                    .NoOfCheques = CInt(txtNoOfCheques.Text)
                    .ToChequeNo = CInt(txtToChequeNo.Text)
                    .ReceivedDate = CDate(dtpChequeIssueDate.Value)
                End With

                objDBError = oChequeHeaderData.InsertRecord(oChequeHeaderEnt)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Insert Cheque Data Failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intChequeHeaderCode = objDBError.ReturnCode

                ''''Insert Cheque Details
                intChequeNo = CInt(txtFromChequeNo.Text)

                For intX = 0 To CInt(txtNoOfCheques.Text) - 1

                    With oChequeDetailEnt
                        .BankCode = oEnt.Code
                        .HeaderCode = intChequeHeaderCode
                        .ChequeNo = intChequeNo
                        .ChequeStatus = ChequeStatus.UnIssued
                    End With

                    objDBError = oChequeDetailData.InsertRecord(oChequeDetailEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Insert Cheque Detail Data Failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    intChequeNo += 1

                Next
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub btnCityHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If dtbCity.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SeachGrid.dtTable = dtbCity
            SeachGrid.HelpField = "CityName"
            SeachGrid.LoadDataTableData = True
            SeachGrid.SearchGridNew.Columns(0).Visible = False

            SeachGrid.txtSearch.Focus()
            lblHelpName.Text = " City Help"
            lblInstructions.Text = "Press F7 To Add New Master Record"
        Else
            Call MsgBox("No Records Found for City...!!!")
            Exit Sub
        End If
    End Sub
    Private Sub txtCity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCity.KeyUp
        If e.KeyCode <> Keys.Tab And txtCity.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SeachGrid.dtTable = dtbCity
            SeachGrid.HelpField = "CityName"
            SeachGrid.LoadDataTableData = True
            SeachGrid.SearchGridNew.Columns(0).Visible = False

            SeachGrid.txtSearch.Text = txtCity.Text

            SeachGrid.txtSearch.Focus()
            lblHelpName.Text = "City Help"
            lblInstructions.Text = "Press F7 To Add New City"

        End If
    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        lblInstructions.Text = ""
        txtCity.Focus()
    End Sub

#Region " Search Control Grid Double Click "

    Private Sub SearchCityControl_grid_click(ByVal r() As String) Handles SeachGrid.SearchGridNew_Click

        txtCity.Tag = r(0)
        txtCity.Text = r(1)

        OEntCity = oCityData.SelectSingleRecord(txtCity.Tag)

        If OEntCity IsNot Nothing Then
            txtPinCode.Text = OEntCity.PinCode
        Else
            txtPinCode.Text = ""
        End If


        lblInstructions.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        txtPinCode.Focus()
    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then


            txtCity.Text = ""
            txtCity.Tag = 0
            txtCity.Focus()
            Exit Sub



        End If

    End Sub
End Class