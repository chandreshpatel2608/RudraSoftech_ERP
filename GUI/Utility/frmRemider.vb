#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmReminder

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_SEARCH_CODE As Byte = 0
    Const GRID_COLUMN_SEARCH_DATE As Byte = 1
    Const GRID_COLUMN_SEARCH_TIME As Byte = 2
    Const GRID_COLUMN_SEARCH_SUBJECT As Byte = 3
    Const GRID_COLUMN_SEARCH_PRIORITY As Byte = 4
    Const GRID_COLUMN_SEARCH_STATUS As Byte = 5

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Reminder
    Dim oEnt As New Entities.Reminder
    Dim dtbSearch As New DataTable

    Dim oUserData As New Business.User
    Dim oUserEnt As New Entities.User
    Dim dtbUser As New DataTable
    Dim bolUserHelp As Boolean = False
    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim myDataView As DataView

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbUser = oUserData.SelectAllRecordForHelp()

            Call ResetControls()

            SetToolBarButton(frmMode.Add)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.E And e.Modifiers = Keys.Control Then
            TabControlMain.SelectTab(0)
            Exit Sub
        End If

        If e.KeyCode = Keys.S And e.Modifiers = Keys.Control Then
            TabControlMain.SelectTab(1)
            Exit Sub
        End If


        If e.KeyCode = Keys.F7 Then


            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolUserHelp Then
                frmMaster = New frmUser
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    SearchControl.dtTable = dtbUser
                    SearchControl.HelpField = "UserName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "User Help"
                End If
            End If

        End If
    End Sub

    Public Sub ResetControls()
        With Me
            .dtpReminderDate.Value = DateTime.Now

            .txtSubject.Text = ""
            .txtDescription.Text = ""
            .cmbPriority.SelectedIndex = 2
            .cmbStatus.SelectedIndex = 0
            .txtUser.Tag = 0
            .txtUser.Text = ""

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .dtpReminderDate.Focus()

        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        'btnAddSeparator.Enabled = True
        btnEdit.Enabled = True
        'btnEditSeparator.Enabled = True
        btnSave.Enabled = True
        'btnSaveSeparator.Enabled = True
        btnDelete.Enabled = True
        'btnDeleteSeparator.Enabled = True
        btnCancel.Enabled = True
        'btnCancelSeparator.Enabled = True
        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False
            'btnAddSeparator.Enabled = False
            btnEdit.Enabled = False
            'btnEditSeparator.Enabled = False
            btnDelete.Enabled = False
            'btnDeleteSeparator.Enabled = False
        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            'btnEditSeparator.Enabled = False
            btnSave.Enabled = False
            'btnSaveSeparator.Enabled = False
            btnDelete.Enabled = False
            'btnDeleteSeparator.Enabled = False
            btnCancel.Enabled = False
            'btnCancelSeparator.Enabled = False
        ElseIf mode = frmMode.View Then
            btnAdd.Enabled = False
            'btnAddSeparator.Enabled = False
            btnSave.Enabled = False
            'btnSaveSeparator.Enabled = False
            btnCancel.Enabled = False
            'btnCancelSeparator.Enabled = False
        End If
    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)

            With Me

                .dtpReminderDate.Value = oEnt.ReminderTime

                .txtSubject.Text = oEnt.Subject
                .txtDescription.Text = oEnt.Description

                .txtUser.Tag = oEnt.UserCode
                .txtUser.Text = ""

                If oEnt.UserCode <> 0 Then
                    oUserEnt = oUserData.SelectSingleRecord(oEnt.UserCode)
                    If oUserEnt IsNot Nothing Then
                        .txtUser.Text = oUserEnt.Name
                    Else
                        .txtUser.Text = ""
                        oUserEnt = New Entities.User
                    End If
                End If

                .cmbPriority.SelectedIndex = oEnt.Priority
                .cmbStatus.SelectedIndex = oEnt.Status

            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then


                With oEnt

                    .Description = txtDescription.Text
                    .Priority = cmbPriority.SelectedIndex
                    .ReminderDate = Format(dtpReminderDate.Value, "yyyy-MM-dd")
                    .ReminderTime = dtpReminderDate.Value
                    .Status = cmbStatus.SelectedIndex
                    .Subject = txtSubject.Text
                    .UserCode = txtUser.Tag

                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

#Region " Validate Data "

    Private Function ValidateData() As Boolean

        Dim RetVal As Boolean = True

        If txtSubject.Text = "" Then
            Call MsgBox("Please Enter Subject..!", MsgBoxStyle.Information, Me.Text)
            txtSubject.Focus()
            RetVal = False
            Return RetVal
        End If

        Return RetVal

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SEARCH_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SEARCH_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_SEARCH_SUBJECT, dgSearch.CurrentRow.Index).Value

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

        ResetControls()
        TabControlMain.SelectTab(1)
        bolAddRecord = True
        bolEditRecord = False
    End Sub

#End Region


#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Call SaveData()
        SetToolBarButton(frmMode.Add)
        bolAddRecord = True
        bolEditRecord = False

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
            dtpReminderDate.Focus()

        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try
            dtbSearch = New DataTable
            dtbSearch = oData.SelectAllRecord()

            myDataView = New DataView(dtbSearch)
            dgSearch.Columns(GRID_COLUMN_SEARCH_CODE).DataPropertyName = dtbSearch.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_DATE).DataPropertyName = dtbSearch.Columns("ReminderDate").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_TIME).DataPropertyName = dtbSearch.Columns("ReminderTime").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_SUBJECT).DataPropertyName = dtbSearch.Columns("Subject").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_PRIORITY).DataPropertyName = dtbSearch.Columns("Priority").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_STATUS).DataPropertyName = dtbSearch.Columns("Status").ToString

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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SEARCH_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SEARCH_CODE, e.RowIndex).Value)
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

#Region " Exit Help Button Click "
    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        txtUser.Text = ""
        txtUser.Tag = 0
        txtUser.Focus()
    End Sub
#End Region

#Region " Search Control Grid Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Try

            txtUser.Tag = r(0)
            txtUser.Text = r(1)

            lblInstructions.Text = ""
            bolUserHelp = False

            btnSave.Focus()

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Textbox Keyup Event "

    Private Sub txtUser_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtUser.KeyUp

        If (e.KeyCode <> Keys.Tab And e.KeyCode <> Keys.Enter) Then

            If txtUser.Text <> "" Then

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolUserHelp = True
                SearchControl.dtTable = dtbUser
                SearchControl.HelpField = "UserName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False

                SearchControl.txtSearch.Text = txtUser.Text
                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "User Help"
                lblInstructions.Text = "Press F7 To Add New Master"

            Else
                txtUser.Tag = 0
            End If
        End If
    End Sub

#End Region

    Private Sub cmbPriority_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbSearchPriority.SelectedIndexChanged
        If cmbPriority.SelectedIndex <> -1 Then
            myDataView.RowFilter = "Priority = '" & cmbSearchPriority.Text & "'"
            dgSearch.DataSource = myDataView
        End If

    End Sub

    Private Sub cmbSearchStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbSearchStatus.SelectedIndexChanged
        If cmbSearchStatus.SelectedIndex <> -1 Then
            myDataView.RowFilter = "Status = '" & cmbSearchStatus.Text & "'"
            dgSearch.DataSource = myDataView
        End If
        
    End Sub

    Private Sub txtSearchDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDate.Validated
        If txtSearchDate.Text <> "" Then
            myDataView.RowFilter = "ReminderDate = '" & txtSearchDate.Text & "'"
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

    End Sub

    Private Sub dtpReminderDate_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtpReminderDate.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

End Class