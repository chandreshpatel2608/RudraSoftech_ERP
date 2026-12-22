#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmLoan
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_CODE As Byte = 0
    Const GRID_COLUMN_NAME As Byte = 1
    Const GRID_COLUMN_LOANAMT As Byte = 2
    Const GRID_COLUMN_LOANTYPE As Byte = 3
    Const GRID_COLUMN_LOANSTATUS As Byte = 4
#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer
    Dim oData As New Business.Loan
    Dim oEnt As New Entities.Loan
    Dim dtbSearch As DataTable

    Dim oPRDeptData As New Business.PayrollDepartment
    Dim oPRDeptEnt As New Entities.PayrollDepartment
    Dim dtbPRDept As New DataTable


    Dim oEmpData As New Business.Employee
    Dim oEmpEnt As New Entities.Employee
    Dim dtbEmp As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False


    'Document No Variables

    Dim strLoanNo As String
    'Dim DocumentNoPrefix As String
    'Dim DocumentNoSufix As String
    'Dim DocumentNoDigit As Byte
    'Dim strDocumentNoFormat As String
    Dim LoanIDPrefix As String
    Dim LoanIDSufix As String
    Dim LoanIDDigit As Byte
    Dim LoanIDFormat As String

    Dim intVoucherType As Integer
    Dim myDataView As DataView
    Dim bolEmpHelp As Boolean
    Dim bolDeptHelp As Boolean

    Dim LoanAccNo As Integer
    Dim intI As Integer
    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType
#End Region


#Region " Form_Load "
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            dtbPRDept = oPRDeptData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbEmp = oEmpData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_PAYROLL_Loan)

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    LoanIDPrefix = .Prefix
                    LoanIDSufix = .Sufix
                    LoanIDDigit = .Digit
                    LoanIDFormat = "#"
                    LoanAccNo = .Code
                    For intI = 1 To LoanIDDigit
                        LoanIDFormat = LoanIDFormat & "0"
                    Next
                End With
            Else
                MessageBox.Show("VoucherType Records Not Found For Loan..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If
            Call ResetControls()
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
            .txtEmployeeName.Text = ""
            .txtLoanAmt.Text = ""
            .txtMonthly.Text = ""
            .txtDescription.Text = ""
            .txtDepartment.Text = ""
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            cmbLoanStatus.SelectedIndex = 0
            cmbLoanType.SelectedIndex = 0
        End With
        If bolAddRecord = True Then
            Call GetMaxLoanID()
        End If
        txtEmployeeName.Focus()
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
    Private Sub GetMaxLoanID()
        Try
            strLoanNo = Format(CInt(oData.SelectMaxLoanID()), LoanIDFormat)
            lblDocumentNo.Text = LoanIDPrefix.Trim & strLoanNo & LoanIDSufix.Trim

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me
                lblDocumentNo.Text = LoanIDPrefix & Format(oEnt.Code, LoanIDFormat) & LoanIDSufix
                strLoanNo = oEnt.Code
                .txtLoanAmt.Text = oEnt.LoanAmount
                .txtDescription.Text = oEnt.Description
                .txtEmployeeName.Tag = oEnt.EmployeeCode
                oEmpEnt = oEmpData.SelectSingleRecord(oEnt.EmployeeCode)
                If oEmpEnt IsNot Nothing Then
                    .txtEmployeeName.Text = oEmpEnt.Name
                Else
                    .txtEmployeeName.Text = ""
                End If
                .txtDepartment.Tag = oEnt.DepartmentCode
                oPRDeptEnt = oPRDeptData.SelectSingleRecord(oEnt.DepartmentCode)
                If oPRDeptEnt IsNot Nothing Then
                    .txtDepartment.Text = oPRDeptEnt.Department_Name
                Else
                    .txtDepartment.Text = ""
                End If
                .txtMonthly.Text = oEnt.MonthlyDeduction
                .cmbLoanStatus.SelectedValue = oEnt.Status
                .cmbLoanType.SelectedValue = oEnt.LoanType
                .dtpStartDate.Text = oEnt.StartDate
                .dtpEndDate.Text = oEnt.EndDate

                .dtpDocDate.Text = Format(oEnt.DocumentDate, "dd/MM/yyyy")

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
        Try
            If ValidateData() Then
                intVoucherType = CONST_VOUCHERTYPE_PAYROLL_Loan
                With oEnt
                    .EmployeeCode = Me.txtEmployeeName.Tag
                    .Description = Me.txtDescription.Text
                    .LoanAmount = Me.txtLoanAmt.Text
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .DepartmentCode = IIf(IsDBNull(Me.txtDepartment.Tag), 0, Me.txtDepartment.Tag)
                    .StartDate = Me.dtpStartDate.Text
                    .EndDate = Me.dtpEndDate.Text
                    .LoanType = Me.cmbLoanType.Text
                    .MonthlyDeduction = IIf(IsDBNull(Me.txtMonthly.Text), 0, Me.txtMonthly.Text)
                    .Status = Me.cmbLoanStatus.Text
                    .UserCode = ObjInfoCtl.UserCode
                    .DocumentDate = Format(CDate(dtpDocDate.Text), "yyyy-MM-dd")
                    .DocumentNo = strLoanNo
                    .DocumentNoPrefix = LoanIDPrefix
                    .DocumentNoSufix = LoanIDSufix
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode
                    .Loanaccount = LoanAccNo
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
                End If

            End If
        End If
    End Sub

#End Region

#Region "Cancel Click"


    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        ResetControls()

        TabControlMain.SelectTab(1)


        btnAdd.Enabled = True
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
            dgSearch.Columns(GRID_COLUMN_LOANAMT).DataPropertyName = dtbSearch.Columns("loanAmount").ToString
            dgSearch.Columns(GRID_COLUMN_LOANTYPE).DataPropertyName = dtbSearch.Columns("loanType").ToString
            dgSearch.Columns(GRID_COLUMN_LOANSTATUS).DataPropertyName = dtbSearch.Columns("Status").ToString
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

    Private Sub txtEmployeeName_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtEmployeeName.KeyUp
        If e.KeyCode <> Keys.Tab And txtEmployeeName.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolEmpHelp = True
            bolDeptHelp = False

            SearchControl.dtTable = dtbEmp
            SearchControl.HelpField = "EmployeeName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtEmployeeName.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Employee Help"
            lblInstructions.Text = "Press F7 To Add New Employee"
        End If
    End Sub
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
            txtEmployeeName.Text = ""
            txtEmployeeName.Tag = 0
            txtEmployeeName.Focus()
        ElseIf bolDeptHelp Then
            txtDepartment.Text = ""
            txtDepartment.Tag = 0
            txtDepartment.Focus()
        End If
        lblInstructions.Text = ""
    End Sub
#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolDeptHelp Then
            txtDepartment.Tag = r(0)
            txtDepartment.Text = r(1)

            oPRDeptEnt = oPRDeptData.SelectSingleRecord(txtDepartment.Tag)
            lblInstructions.Text = ""
            txtLoanAmt.Focus()
        ElseIf bolEmpHelp Then
            txtEmployeeName.Tag = r(0)
            txtEmployeeName.Text = r(1)

            oEmpEnt = oEmpData.SelectSingleRecord(txtEmployeeName.Tag)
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

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Try
            Dim OGetRecordSet As New Business.GetRecordSet
            Dim dtpPrint As New DataTable
            dtpPrint = OGetRecordSet.OpenRecordSet("select * from VIEW_LOANdetail where Code=" & intSelectedCode)
            If dtpPrint.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptLoan.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptLoan.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptLoan.rdlc"
                End If

                Dim p As ReportParameter() = New ReportParameter(1) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text))
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_LOANdetail", dtpPrint))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
End Class
