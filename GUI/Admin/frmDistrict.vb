#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmDistrict
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_DISTRICT_CODE As Byte = 0
    Const GRID_COLUMN_DISTRICT_NAME As Byte = 1

#End Region

#Region " Private Properties & Methods "
    Dim intSelectedCode As Integer

    Dim oData As New Business.District
    Dim oEnt As New Entities.District
    Dim dtbDistrict As DataTable

    'Agam
    Dim oStateData As New Business.State
    Dim oStateEnt As New Entities.State
    Dim dtbState As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim bolPanelHideByEscape As Boolean = False
#End Region

#Region " Form_Load "
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            dtbState = oStateData.SelectAllRecord()
            'Agam
            dtbDistrict = oData.SelectAllRecord()
            Call ResetControls()
            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()
        With Me
            .txtName.Text = ""
            .txtState.Text = ""
            '.txtState.Enabled = False
            .lblInstructions.Visible = False

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtName.Focus()
            .txtName.Select()
        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        ' btnAddSeparator.Visible = True
        btnEdit.Enabled = True
        ' btnEditSeparator.Visible = True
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
            'btnCancelSeparator.Visible = False
        End If
    End Sub

    'Agam
    Private Sub frmState_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F7 Then
            Dim dlgResult As DialogResult
            Dim frmStateMaster As New frmState

            dlgResult = frmStateMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then

                frmStateMaster.Close()
                frmStateMaster.Dispose()

                dtbState = oStateData.SelectAllRecord()

                SearchControl.dtTable = dtbState
                SearchControl.HelpField = "StateName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False
                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "State Help"
            End If
            Exit Sub
        End If

        'Agam
        If e.KeyCode = Keys.E And _
           e.Modifiers = Keys.Control Then
            TabControlMain.SelectTab(0)
            Exit Sub
        End If

        If e.KeyCode = Keys.S And _
           e.Modifiers = Keys.Control Then

            TabControlMain.SelectTab(1)
            Exit Sub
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

    Private Sub btnStateHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If dtbState.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbState
            SearchControl.HelpField = "StateName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "State Help"
            lblInstructions.Visible = True
            lblInstructions.Text = "Press F7 To Add New Master Record"
        Else
            Call MsgBox("No Records Found for Country...!!!")
            Exit Sub
        End If
    End Sub 'edited the whole sub.
    Private Sub txtState_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtState.KeyUp
        If e.KeyCode <> Keys.Tab And txtState.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchControl.dtTable = dtbState
            SearchControl.HelpField = "StateName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtState.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "State Help"
            lblInstructions.Visible = True
            lblInstructions.Text = "Press F7 To Add New State"

        End If
    End Sub

#Region "Methods"
    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me
                .txtName.Text = oEnt.Name

                'Agam Edited below code to get the name of the country from the code of State Table.
                oStateEnt = oStateData.SelectSingleRecord(oEnt.StateCode)
                If oStateEnt IsNot Nothing Then
                    .txtState.Text = oStateEnt.Name
                Else
                    .txtState.Text = ""
                End If 'Edited until here to get the Country Name.
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

#Region " Validate Data "
    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True

        If txtName.Text.ToString.Trim() = "" Then
            Call MsgBox("Please Enter Name...!", MsgBoxStyle.Critical, Me.Text)
            txtName.Focus()
            RetVal = False
            Return RetVal
        End If

        'Agam To validate that the Country Name field is not empty.
        If txtState.Text.ToString.Trim() = "" Then
            Call MsgBox("Please Select State Name...!", MsgBoxStyle.Critical, Me.Text)
            txtState.Focus()
            RetVal = False
            Return RetVal
        End If 'Edit end.

        Return RetVal

    End Function
#End Region

#Region " Save Data "
    Public Function SaveData() As Boolean
        Dim objDBError As New DBError

        Try
            If ValidateData() Then
                With oEnt
                    .Name = Me.txtName.Text
                    .StateCode = Me.txtState.Tag
                End With

                If bolAddRecord Then
                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else
                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                Else
                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(oEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        DialogResult = Windows.Forms.DialogResult.Cancel
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_DISTRICT_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_DISTRICT_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_DISTRICT_NAME, dgSearch.CurrentRow.Index).Value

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
        'manthan
        ResetControls()
        TabControlMain.SelectTab(1)
        btnAdd.Enabled = True
        bolAddRecord = True
        bolEditRecord = False
        'Agam To make sure that Tab related functions works upon clicking on cancel
        'ResetControls()
        'If bolAddRecord Then
        '    TabControlMain.SelectTab(0)
        '    SetToolBarButton(frmMode.Add)
        'Else
        '    TabControlMain.SelectTab(1)
        '    SetToolBarButton(frmMode.Search)
        'End If
        'bolAddRecord = True
        'bolEditRecord = False 'Edit end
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
            MsgBox("There are required fields in the Item State!", MsgBoxStyle.Exclamation, Me.Text)
        End If
    End Sub
#End Region
#End Region

#Region "Control Events"
    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged
        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            Call LoadDataInGrid()
            'Agam - To load data when clicked on Search Tab.
            If dtbState.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)
            End If


            txtSearchName.Focus() 'Edit End
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub
#End Region

#Region " Search Control Grid Double Click "
    Private Sub SearchControl_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        txtState.Tag = r(0)
        txtState.Text = r(1)

        lblInstructions.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        btnSave.Focus()

    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        lblInstructions.Text = ""
        txtState.Focus()
    End Sub
#End Region

#Region "Search Tab"
    Private Sub LoadDataInGrid()
        Dim intI As Integer
        Try
            'dtbState = New DataTable
            dtbDistrict = oData.SelectAllRecord()
            If dtbState.Rows.Count > 0 Then
                dgSearch.Rows.Clear()
                dgSearch.Columns(GRID_COLUMN_DISTRICT_CODE).DataPropertyName = dtbDistrict.Columns("DistrictCode").ToString
                dgSearch.Columns(GRID_COLUMN_DISTRICT_NAME).DataPropertyName = dtbDistrict.Columns("DistrictName").ToString

                For intI = 0 To dtbDistrict.Rows.Count - 1
                    dgSearch.Rows.Add(dtbDistrict.Rows(intI)("DistrictCode"), _
                                       dtbDistrict.Rows(intI)("DistrictName") _
                                       )
                Next
                SetToolBarButton(frmMode.Search)
                dgSearch.Focus()
            Else
                MessageBox.Show("No Records Found", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                dgSearch.RowCount = 0
                dgSearch.Rows.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Call LoadDataInGrid()
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick

        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_DISTRICT_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If
    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_DISTRICT_CODE, e.RowIndex).Value)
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

    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        'Agam
        'dtbState = oData.SelectAllRecord()
        Call LoadDataInGrid()
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            txtState.Text = ""
            txtState.Tag = 0
            txtState.Focus()
            Exit Sub

        End If

    End Sub
End Class