#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmShift
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_CODE As Byte = 0
    Const GRID_COLUMN_NAME As Byte = 1
    Const GRID_COLUMN_PAYROLL_COMPANY_CODE As Byte = 2
    Const GRID_COLUMN_PAYROLL_USER_CODE As Byte = 3
#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Shift
    Dim oEnt As New Entities.Shift
    Dim dtbShift As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim myDataView As DataView


    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

#End Region

#Region " Form_Load "

    Private Sub frmShift_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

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
            Call ResetControls()

            SetToolBarButton(frmMode.Add)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()
        With Me
            .txtHrs.Text = ""
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtHrs.Focus()
            .txtHrs.Select()
            .cmbCompany.SelectedIndex = 0
            .cmbEndTime.SelectedIndex = 0
            .cmbShift.SelectedIndex = 0
            .cmbStartTime.SelectedIndex = 0
            .cmbLunchTime.SelectedIndex = 0

        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        '   btnAddSeparator.Visible = True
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
            '  btnCancelSeparator.Visible = False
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
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me

                .txtHrs.Text = oEnt.TotalHrs
                .cmbLunchTime.Text = oEnt.LunchTime
                .cmbStartTime.Text = oEnt.StartTime
                .cmbEndTime.Text = oEnt.EndTime
                .cmbShift.Text = oEnt.ShiftCode
                .cmbCompany.SelectedValue = oEnt.CompanyCode
                .chkDaylst.Text = oEnt.DayName
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim strday As String
        Dim i As Integer
        Try
            'For Each i In chkDaylst.Items.Count
            '    strday = chkDaylst.Items(i).ToString()
            'Next
            With oEnt
                .DayName = "Monday"
                .CompanyCode = cmbCompany.SelectedValue
                .UserCode = ObjInfoCtl.UserCode
                .StartTime = cmbStartTime.Text
                .EndTime = cmbEndTime.Text
                .LunchTime = cmbLunchTime.Text
                .ShiftCode = cmbShift.Text
                .TotalHrs = txtHrs.Text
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
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    DialogResult = Windows.Forms.DialogResult.Cancel
                Else
                    Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                    DialogResult = Windows.Forms.DialogResult.OK
                    Call ResetControls()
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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_NAME, dgSearch.CurrentRow.Index).Value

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
        bolAddRecord = True
        bolEditRecord = False
        'ResetControls()

        'If bolAddRecord Then
        '    TabControlMain.SelectTab(0)
        '    SetToolBarButton(frmMode.Add)
        'Else
        '    TabControlMain.SelectTab(1)
        '    SetToolBarButton(frmMode.Search)
        'End If

        'bolAddRecord = True
        'bolEditRecord = False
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
            MsgBox("There are required fields in the Department!", MsgBoxStyle.Exclamation, Me.Text)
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

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try
            dtbShift = New DataTable
            dtbShift = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbShift)

            dgSearch.Columns(GRID_COLUMN_CODE).DataPropertyName = dtbShift.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_NAME).DataPropertyName = dtbShift.Columns("ShiftCode").ToString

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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    'Private Sub dgSupplier_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
    '    If e.RowIndex >= 0 Then
    '        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CODE, e.RowIndex).Value)
    '        If intSelectedCode > 0 Then
    '            bolAddRecord = False
    '            bolEditRecord = True
    '            Call GetRecordDetail(intSelectedCode)
    '            TabControlMain.SelectTab(0)
    '            SetToolBarButton(frmMode.Edit)
    '        End If
    '    End If
    'End Sub

    Private Sub dgSearch_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnEdit_Click(sender, e)
        ElseIf e.KeyCode = Keys.Delete Then
            Me.btnDelete_Click(sender, e)
        End If
    End Sub
#End Region


#Region " Search Textbox Event "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged

        myDataView.RowFilter = "ShiftCode Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

End Class
