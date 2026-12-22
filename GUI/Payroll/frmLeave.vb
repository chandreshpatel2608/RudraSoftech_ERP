#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmLeave
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_CODE As Byte = 0
    Const GRID_COLUMN_NAME As Byte = 1
    Const GRID_COLUMN_STARTDATE As Byte = 2
    Const GRID_COLUMN_ENDDATE As Byte = 3
#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Leave
    Dim oEnt As New Entities.Leave
    Dim dtbSearch As DataTable


    Dim oEmpData As New Business.Employee
    Dim oEmpEnt As New Entities.Employee
    Dim dtbEmp As New DataTable

    Dim oPRDeptData As New Business.PayrollDepartment
    Dim oPRDeptEnt As New Entities.PayrollDepartment
    Dim dtbPRDept As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False
    'Help Constants
    Dim bolEmpHelp As Boolean = False
    Dim bolDeptHelp As Boolean = False
    Dim myDataView As DataView

#End Region
     
#Region " Form_Load " 
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load 
        Try 
            Call ResetControls()
            dtbPRDept = oPRDeptData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbEmp = oEmpData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
         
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

        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolEmpHelp Then
                frmMaster = New frmEmployee
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbEmp = oEmpData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbEmp
                    SearchControl.HelpField = "EmployeeName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = " Employee Help"

                End If
            ElseIf bolDeptHelp Then

                frmMaster = New frmPayrollDepartment
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then
                    frmMaster.Close()
                    frmMaster.Dispose()


                    dtbPRDept = oPRDeptData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbPRDept
                    SearchControl.HelpField = "DepartmentName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Pay Roll Department Help"
                    lblInstructions.Text = "Press F7 To Add New Payroll Department"

                End If
            End If
        End If
    End Sub  
    Public Sub ResetControls()
        With Me
            .txtName.Text = ""
            .txtDepartment.Text = ""
            .txtDescription.Text = ""
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            cmbLeaveType.SelectedIndex = 0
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
        ElseIf mode = frmMode.Search Then

            btnEdit.Enabled = False
            '  btnEditSeparator.Visible = False
            btnSave.Enabled = False
            '  btnSaveSeparator.Visible = False
            btnCancel.Enabled = False
            '  btnCancelSeparator.Visible = False

        ElseIf mode = frmMode.View Then

            btnAdd.Enabled = False
            ' btnAddSeparator.Visible = False

            btnSave.Enabled = False
            ' btnSaveSeparator.Visible = False

            btnCancel.Enabled = False
            '  btnCancelSeparator.Visible = False

        End If

    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me

                .txtDescription.Text = oEnt.LeaveDesc
                .txtName.Tag = oEnt.EmployeeCode
                oEmpEnt = oEmpData.SelectSingleRecord(oEnt.EmployeeCode)
                If oEmpEnt IsNot Nothing Then
                    .txtName.Text = oEmpEnt.Name
                Else
                    .txtName.Text = ""
                End If
                .txtDepartment.Tag = oEnt.DepartmentCode
                oPRDeptEnt = oPRDeptData.SelectSingleRecord(oEnt.DepartmentCode)
                If oPRDeptEnt IsNot Nothing Then
                    .txtDepartment.Text = oPRDeptEnt.Department_Name
                Else
                    .txtDepartment.Text = ""
                End If
                .cmbLeaveType.Text = oEnt.LeaveType 
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

#Region " Validate Data "

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True

        If txtDescription.Text.ToString.Trim() = "" Then
            Call MsgBox("Please Enter Leave description...!", MsgBoxStyle.Critical, Me.Text)
            txtDescription.Focus()
            RetVal = False
            Return RetVal
        End If

        Return RetVal

    End Function

#End Region

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim leaveBal As Integer
        Dim TotalLeave As Integer = 12
        Dim intLeaveCount As Integer
        Try
            If ValidateData() Then
                intLeaveCount = DateDiff(DateInterval.Day, Convert.ToDateTime(dtpStartDate.Text), Convert.ToDateTime(dtpEndDate.Text))
                With oEnt
                    If intLeaveCount > 0 Then
                        .NofDaysLeave = intLeaveCount
                    Else
                        .NofDaysLeave = 1
                    End If 
                    .LeaveDesc = Me.txtDescription.Text
                    .DepartmentCode = Me.txtDepartment.Tag
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .EmployeeCode = txtName.Tag
                    .StartDate = dtpStartDate.Value
                    .EndDate = dtpEndDate.Value
                    .LeaveBalance = TotalLeave - intLeaveCount
                    .LeaveType = cmbLeaveType.Text
                    .Status = "Pending"
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Error : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                        MessageBox.Show("Error : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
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
                    Call btnCancel_Click(sender, e)
                    'Call LoadDataInGrid()
                    ''manthan
                    'If dgSearch.Rows.Count > 0 Then
                    '    SetToolBarButton(frmMode.View)
                    'Else
                    '    SetToolBarButton(frmMode.Search)
                    'End If
                    'Call LoadDataInGrid()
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
            MsgBox("There are required fields in the City!", MsgBoxStyle.Exclamation, Me.Text)
        End If

    End Sub
#End Region

#End Region


#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged

        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then

            If ObjInfoCtl.dtbCityHelp.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)

            End If

            Call LoadDataInGrid()
            txtSearchName.Focus()
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub


#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid() 
        Try
            dtbSearch = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbSearch)

            dgSearch.Columns(GRID_COLUMN_CODE).DataPropertyName = dtbSearch.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_NAME).DataPropertyName = dtbSearch.Columns("Name").ToString
            dgSearch.Columns(GRID_COLUMN_STARTDATE).DataPropertyName = dtbSearch.Columns("LeavestartDate").ToString
            dgSearch.Columns(GRID_COLUMN_ENDDATE).DataPropertyName = dtbSearch.Columns("LeaveEndDate").ToString
            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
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

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CODE, e.RowIndex).Value)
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

#Region " Search Textbox Event "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged
        myDataView.RowFilter = "ProcessName Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolEmpHelp Then
            txtName.Text = ""
            txtName.Tag = 0
            txtName.Focus()
        ElseIf bolDeptHelp Then
            txtDepartment.Text = ""
            txtDepartment.Tag = 0
            txtDepartment.Focus()
        End If
        lblInstructions.Text = ""
    End Sub
#End Region

#Region " Help Button Click "
    Private Sub txtDepartment_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDepartment.KeyUp
        If e.KeyCode <> Keys.Tab And txtDepartment.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolEmpHelp = False
            bolDeptHelp = True

            SearchControl.dtTable = dtbPRDept
            SearchControl.HelpField = "DepartmentName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtDepartment.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Payroll Department Help"
            lblInstructions.Text = "Press F7 To Add New Payroll Department"
        End If
    End Sub
    Private Sub txtName_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtName.KeyUp
        If e.KeyCode <> Keys.Tab And txtName.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolEmpHelp = True

            SearchControl.dtTable = dtbEmp
            SearchControl.HelpField = "EmployeeName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = txtName.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Employee Help"
            lblInstructions.Text = "Press F7 To Add New Employee"
        End If
    End Sub
#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolDeptHelp Then
            txtDepartment.Tag = r(0)
            txtDepartment.Text = r(1)

            oPRDeptEnt = oPRDeptData.SelectSingleRecord(txtDepartment.Tag)
            lblInstructions.Text = ""
            cmbLeaveType.Focus()
        ElseIf bolEmpHelp Then
            txtName.Tag = r(0)
            txtName.Text = r(1)

            oEmpEnt = oEmpData.SelectSingleRecord(txtName.Tag)
            lblInstructions.Text = ""
            txtDepartment.Focus()

        Else
            Exit Sub
        End If



        lblInstructions.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region 
End Class
