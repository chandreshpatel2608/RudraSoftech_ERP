#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmGeneralAccount

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_GENERALACCOUNT_CODE As Byte = 0
    Const GRID_COLUMN_GENERALACCOUNT_NAME As Byte = 1
    Const GRID_COLUMN_GENERALACCOUNT_GROUP As Byte = 2
    Const GRID_COLUMN_GENERALACCOUNT_CITY As Byte = 3

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.GeneralAccount
    Dim oEnt As New Entities.GeneralAccount
    Dim dtbGeneralAccount As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim oCityData As New Business.City
    Dim OEntCity As New Entities.City

    Dim oScheduleData As New Business.AccountGroup
    Dim OScheduleEnt As New Entities.AccountGroup
    Dim dtbSchedule As New DataTable

    Dim bolCityHelp As Boolean = False
    Dim bolScheduleHelp As Boolean = False

    Dim myDataView As DataView

    Dim bolPanelHideByEscape As Boolean = False
    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
#End Region

#Region " Form_Load "

    Private Sub frmAgent_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmCityMaster As New frmCity

            dlgResult = frmCityMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then

                frmCityMaster.Close()
                frmCityMaster.Dispose()



                SearchCityControl.dtTable = ObjInfoCtl.dtbCityHelp
                SearchCityControl.HelpField = "CityName"
                SearchCityControl.LoadDataTableData = True
                SearchCityControl.SearchGridNew.Columns(0).Visible = False

                SearchCityControl.txtSearch.Focus()
                lblHelp.Text = " City Help"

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

            dtbSchedule = oScheduleData.SelectAllRecord()
            Call ResetControls()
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

            .txtAddress1.Text = ""

            .txtAddress2.Text = ""

            .txtPinCode.Text = ""

            .txtPhoneNo.Text = ""
            .txtMobileNo.Text = ""

            .txtAccountGroup.Tag = 0
            .txtAccountGroup.Text = ""
            .chkIsInternalAccount.Checked = False

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)

        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        ' btnAddNewSeparator.Visible = True
        btnEdit.Enabled = True
        ' btnEditNewSeparator.Visible = True
        btnSave.Enabled = True
        ' btnSaveNewSeparator.Visible = True
        btnDelete.Enabled = True
        ' btnDeleteNewSeparator.Visible = True
        btnCancel.Enabled = True
        ' btnCancelNewSeparator.Visible = True
        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False
            '    btnAddNewSeparator.Visible = False
            btnEdit.Enabled = False
            '   btnEditNewSeparator.Visible = False
            btnDelete.Enabled = False
            '  btnDeleteNewSeparator.Visible = False
        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            ' btnEditNewSeparator.Visible = False
            btnSave.Enabled = False
            'btnSaveNewSeparator.Visible = False
            btnDelete.Enabled = False
            'btnDeleteNewSeparator.Visible = False
            btnCancel.Enabled = False
            'btnCancelNewSeparator.Visible = False
        ElseIf mode = frmMode.View Then
            btnAdd.Enabled = False
            'btnAddNewSeparator.Visible = False
            btnSave.Enabled = False
            ' btnSaveNewSeparator.Visible = False
            btnCancel.Enabled = False
            ' btnCancelNewSeparator.Visible = False
        End If
    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Try

            oEnt = oData.SelectSingleRecord(intPassCode)

            With Me

                .txtName.Text = oEnt.Name
                .txtAddress1.Text = oEnt.Address1
                .txtAddress2.Text = oEnt.Address2
                .txtCity.Tag = oEnt.CityCode

                OEntCity = oCityData.SelectSingleRecord(oEnt.CityCode)

                If OEntCity IsNot Nothing Then
                    .txtCity.Text = OEntCity.Name
                Else
                    .txtCity.Text = ""
                End If

                .txtAccountGroup.Tag = oEnt.ScheduleCode
                OScheduleEnt = oScheduleData.SelectSingleRecord(oEnt.ScheduleCode)
                If OScheduleEnt IsNot Nothing Then
                    .txtAccountGroup.Text = OScheduleEnt.Name
                Else
                    .txtAccountGroup.Text = ""
                End If

                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo

                .chkIsInternalAccount.Checked = IIf(oEnt.IsInternalAccount = 0, False, True)
                .cmbMainGroup.SelectedIndex = oEnt.ChartTypeCode
                .cmbCompany.SelectedValue = oEnt.CompanyCode
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True

        If txtAccountGroup.Tag = 0 Then
            Call MsgBox("Please Select Account Group..!", MsgBoxStyle.Information, Me.Text)

            'btnAccountGroupHelp.Focus()
            txtAccountGroup.Focus()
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

        Try


            If ValidateData() Then

                With oEnt

                    .Name = Me.txtName.Text
                    .Address1 = Me.txtAddress1.Text
                    .Address2 = Me.txtAddress2.Text
                    .CityCode = Me.txtCity.Tag
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo.Text
                    .MobileNo = Me.txtMobileNo.Text
                    .ScheduleCode = Me.txtAccountGroup.Tag
                    .Notes = ""
                    .IsInternalAccount = IIf(chkIsInternalAccount.Checked, 1, 0)
                    .ChartTypeCode = cmbMainGroup.SelectedIndex
                    .CompanyCode = Me.cmbCompany.SelectedValue
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Error : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        Call ResetControls()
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

    End Sub
#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_GENERALACCOUNT_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_GENERALACCOUNT_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_GENERALACCOUNT_NAME, dgSearch.CurrentRow.Index).Value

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
    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        'platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
        'SetToolBarButton(frmMode.Search)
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
            MsgBox("There are required fields in the Form!", MsgBoxStyle.Exclamation, Me.Text)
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


            txtSearchName.Focus()

        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try

            dtbGeneralAccount = New DataTable
            dtbGeneralAccount = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbGeneralAccount)

            dgSearch.Columns(GRID_COLUMN_GENERALACCOUNT_CODE).DataPropertyName = dtbGeneralAccount.Columns("GeneralAccountCode").ToString
            dgSearch.Columns(GRID_COLUMN_GENERALACCOUNT_NAME).DataPropertyName = dtbGeneralAccount.Columns("GeneralAccountName").ToString
            dgSearch.Columns(GRID_COLUMN_GENERALACCOUNT_GROUP).DataPropertyName = dtbGeneralAccount.Columns("GroupName").ToString
            dgSearch.Columns(GRID_COLUMN_GENERALACCOUNT_CITY).DataPropertyName = dtbGeneralAccount.Columns("CityName").ToString

            dgSearch.DataSource = myDataView

            SetToolBarButton(frmMode.Search)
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

            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_GENERALACCOUNT_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If

        End If
    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_GENERALACCOUNT_CODE, e.RowIndex).Value)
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

    Private Sub btnAccountGroupHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        bolCityHelp = False

        bolScheduleHelp = True

        If dtbSchedule.Rows.Count > 0 Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchCityControl.dtTable = dtbSchedule


            SearchCityControl.HelpField = "AccountGroupName"

            SearchCityControl.LoadDataTableData = True
            SearchCityControl.SearchGridNew.Columns(0).Visible = False


            SearchCityControl.txtSearch.Focus()
            lblHelp.Text = " Account Group Help"

        Else
            Call MsgBox("No Records Found for Schedule...!!!")
            Exit Sub
        End If
    End Sub
    Private Sub txtAccountGroup_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccountGroup.KeyUp
        If e.KeyCode <> Keys.Tab And txtAccountGroup.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False

            bolScheduleHelp = True

            SearchCityControl.dtTable = dtbSchedule
            SearchCityControl.HelpField = "AccountGroupName"
            SearchCityControl.LoadDataTableData = True
            SearchCityControl.SearchGridNew.Columns(0).Visible = False

            SearchCityControl.txtSearch.Text = txtAccountGroup.Text

            SearchCityControl.txtSearch.Focus()
            lblHelp.Text = "Account Group Help"
            lblInstructions.Text = ""

        End If
    End Sub
    Private Sub btnCityHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        bolCityHelp = True
        bolScheduleHelp = False

        If ObjInfoCtl.dtbCityHelp.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchCityControl.dtTable = ObjInfoCtl.dtbCityHelp


            SearchCityControl.HelpField = "CityName"

            SearchCityControl.LoadDataTableData = True
            SearchCityControl.SearchGridNew.Columns(0).Visible = False


            SearchCityControl.txtSearch.Focus()
            lblHelp.Text = " City Help"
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

            bolCityHelp = True
            bolScheduleHelp = False

            SearchCityControl.dtTable = ObjInfoCtl.dtbCityHelp
            SearchCityControl.HelpField = "CityName"
            SearchCityControl.LoadDataTableData = True
            SearchCityControl.SearchGridNew.Columns(0).Visible = False

            SearchCityControl.txtSearch.Text = txtCity.Text

            SearchCityControl.txtSearch.Focus()
            lblHelp.Text = "City Help"
            lblInstructions.Text = "Press F7 To Add New City"

        End If
    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        lblInstructions.Text = ""
        If bolCityHelp Then
            txtCity.Text = ""
            txtCity.Tag = 0
            txtCity.Focus()
            Exit Sub
        End If

        If bolScheduleHelp Then
            txtAccountGroup.Text = ""
            txtAccountGroup.Tag = 0
            txtAccountGroup.Focus()
            Exit Sub
        End If
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchCityControl_grid_click(ByVal r() As String) Handles SearchCityControl.SearchGridNew_Click

        Try

            If bolCityHelp Then

                txtCity.Tag = r(0)
                txtCity.Text = r(1)

                OEntCity = oCityData.SelectSingleRecord(txtCity.Tag)

                If OEntCity IsNot Nothing Then
                    txtPinCode.Text = OEntCity.PinCode
                Else
                    txtPinCode.Text = ""
                End If



                txtPinCode.Focus()
            End If

            If bolScheduleHelp Then
                txtAccountGroup.Tag = r(0)
                txtAccountGroup.Text = r(1)

                OScheduleEnt = oScheduleData.SelectSingleRecord(txtAccountGroup.Tag)
                If OScheduleEnt IsNot Nothing Then
                    cmbMainGroup.SelectedIndex = OScheduleEnt.ChartType
                Else
                    OScheduleEnt = New Entities.AccountGroup
                End If

                txtAddress1.Focus()
            End If


            lblInstruction.Text = ""
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            OEntCity = Nothing
        End Try
    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchName.Text.ToString.Replace("[", "")
        myDataView.RowFilter = "GeneralAccountName Like '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView

    End Sub

    Private Sub txtSearchGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchGroup.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchGroup.Text.ToString.Replace("[", "")
        myDataView.RowFilter = "GroupName Like '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView

    End Sub

    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged
        Dim strSearchText As String
        strSearchText = txtSearchCity.Text.ToString.Replace("[", "")

        myDataView.RowFilter = "CityName Like '%" & strSearchText & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolCityHelp Then
                txtCity.Text = ""
                txtCity.Tag = 0
                txtCity.Focus()
                Exit Sub
            End If

            If bolScheduleHelp Then
                txtAccountGroup.Text = ""
                txtAccountGroup.Tag = 0
                txtAccountGroup.Focus()
                Exit Sub
            End If




        End If

    End Sub

End Class