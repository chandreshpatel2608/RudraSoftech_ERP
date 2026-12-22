#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmEmployee

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_Employee_CODE As Byte = 0
    Const GRID_COLUMN_Employee_NAME As Byte = 1
    Const GRID_COLUMN_Employee_CITY As Byte = 2
    Const GRID_COLUMN_Employee_MOBILENO As Byte = 3


#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Employee
    Dim oEnt As New Entities.Employee
    'Dim dtbEmployee As DataTable
    Dim strImageName As String = String.Empty


    Dim oPRDeptData As New Business.PayrollDepartment
    Dim oPRDeptEnt As New Entities.PayrollDepartment
    Dim dtbPRDept As New DataTable


    Dim oPRDesignData As New Business.PayrollDesignation
    Dim oPRDesignEnt As New Entities.PayrollDesignation
    Dim dtbPRDesign As New DataTable

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim dtbCompany As New DataTable

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City
    Dim dtbCity As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Help Constants
    Dim bolCityHelp As Boolean = False 
    Dim bolPRDeptHelp As Boolean = False
    Dim bolPRDesiHelp As Boolean = False

    Dim myDataView As DataView
    Dim dtbEmployeeHelp As New DataTable
    'Supplier Code

    Dim EmployeeID As String
    Dim EmployeeIDPrefix As String
    Dim EmployeeIDSufix As String
    Dim EmployeeIDDigit As Byte
    Dim EmployeeIDFormat As String

    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType

#End Region

#Region " Form_Load "

    Private Sub frmEmployee_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown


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

            If bolCityHelp Then
                frmMaster = New frmCity
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbCity = oCityData.SelectAllCityHelp()

                    SearchControl.dtTable = dtbCity
                    SearchControl.HelpField = "CityName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = " City Help"

                End If
            ElseIf bolPRDeptHelp Then

                frmMaster = New frmPayrollDepartment
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then
                    frmMaster.Close()
                    frmMaster.Dispose()


                    dtbPRDept = oPRDeptData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbPRDept
                    SearchControl.HelpField = "Department_Name"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Pay Roll Department Help"
                    lblInstructions.Text = "Press F7 To Add New Payroll Department"

                End If
            ElseIf bolPRDesiHelp Then

                frmMaster = New frmPayrollDesignation
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then
                    frmMaster.Close()
                    frmMaster.Dispose()


                    dtbPRDesign = oPRDesignData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbPRDesign
                    SearchControl.HelpField = "DesignationName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Pay Roll Designation Help"
                    lblInstructions.Text = "Press F7 To Add New Payroll Designation"

                End If
            End If
        End If
    End Sub

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim intI As Byte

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
            dtbPRDept = oPRDeptData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbPRDesign = oPRDesignData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_MASTER_EMPLOYEE)

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    EmployeeIDPrefix = .Prefix
                    EmployeeIDSufix = .Sufix
                    EmployeeIDDigit = .Digit
                    EmployeeIDFormat = "#"
                    For intI = 1 To EmployeeIDDigit
                        EmployeeIDFormat = EmployeeIDFormat & "0"
                    Next
                End With
            Else
                MessageBox.Show("VoucherType Records Not Found For Employee..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

            txtCity.Text = ""
            txtCity.Tag = 0

            Call ResetControls()

            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()
        With Me
            .txtName.Text = ""
            .txtAddress1.Text = ""
            .txtAddress2.Text = ""
            .txtSalary.Text = ""
            .txtPinCode.Text = ""
            .txtPhoneNo1.Text = ""
            .txtMobileNo.Text = ""
            .txtEmailID.Text = ""
            .txtBank.Text = ""
            .txtQualification.Text = ""
            txtSearchMobileNo.Text = ""
            txtSearchCity.Text = ""
            .dlgOpenFile.FileName = ""
            .dtpBirthDate.Value = Date.Today
            .dtpBirthDate.Checked = False
            .dtpHireDate.Value = Date.Today
            .dtpHireDate.Checked = False
            .cmbMode.SelectedIndex = 0
            .cmbGender.SelectedIndex = 0
            .txtDesignation.Text = ""
            .txtDepartment.Text = ""
            .txtCity.Text = ""
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            'picCustomerImage.BackgroundImage = Nothing
            'strImageName = ""
            .txtAccNo.Text = ""
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            TabControlDetail.SelectedTab = TabControlDetail.TabPages(0)
            If bolAddRecord = True Then
                Call GetMaxEmployeeID()
            End If

            .txtName.Focus()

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
        '  btnDeleteSeparator.Visible = True
        btnCancel.Enabled = True
        ' btnCancelSeparator.Visible = True
        btnPrint.Enabled = True
        ' btnPrintSeperator.Visible = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False
            '    btnAddSeparator.Visible = False
            btnEdit.Enabled = False
            '   btnEditSeparator.Visible = False
            btnDelete.Enabled = False
            '  btnDeleteSeparator.Visible = False

            btnPrint.Enabled = False
            ' btnPrintSeperator.Visible = False

        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            'btnEditSeparator.Visible = False
            btnSave.Enabled = False
            'btnSaveSeparator.Visible = False
            btnDelete.Enabled = False
            'btnDeleteSeparator.Visible = False
            btnCancel.Enabled = False
            'btnCancelSeparator.Visible = False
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
    Private Sub GetMaxEmployeeID()

        Try

            EmployeeID = Format(CInt(oData.SelectMaxEmployeeID()), EmployeeIDFormat)
            txtEmployeeID.Text = EmployeeIDPrefix.Trim & EmployeeID & EmployeeIDSufix.Trim

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Dim strStartUpPath As String
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me
                .txtEmployeeID.Text = EmployeeIDPrefix & Format(oEnt.EmployeeCode, EmployeeIDFormat) & EmployeeIDSufix
                .txtName.Text = oEnt.Name

                .txtCity.Tag = oEnt.CityCode
                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)
                If oCityEnt IsNot Nothing Then
                    .txtCity.Text = oCityEnt.Name
                Else
                    .txtCity.Text = ""
                End If
                .txtDepartment.Tag = oEnt.DeptCode
                oPRDeptEnt = oPRDeptData.SelectSingleRecord(oEnt.DeptCode)
                If oPRDeptEnt IsNot Nothing Then
                    .txtDepartment.Text = oPRDeptEnt.Department_Name
                Else
                    .txtDepartment.Text = ""
                End If
                .txtDesignation.Tag = oEnt.DesignationCode
                oPRDesignEnt = oPRDesignData.SelectSingleRecord(oEnt.DesignationCode)
                If oPRDesignEnt IsNot Nothing Then
                    .txtDesignation.Text = oPRDesignEnt.DesignationName
                Else
                    .txtDesignation.Text = ""
                End If
                .cmbCompany.SelectedValue = oEnt.CompanyCode
                .txtAddress1.Text = oEnt.Address1
                .txtAddress2.Text = oEnt.Address2
                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo1.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo
                .txtEmailID.Text = oEnt.Email
                'Employee Photo 
                strStartUpPath = Application.StartupPath

                If File.Exists(strStartUpPath & "\" & ObjInfoCtl.EmployeeImagePath & oEnt.UploadPic) Then
                    picCustomerImage.BackgroundImage = New Bitmap(strStartUpPath & "\" & ObjInfoCtl.EmployeeImagePath & oEnt.UploadPic)
                    picCustomerImage.BackgroundImageLayout = ImageLayout.Stretch
                Else
                    picCustomerImage.BackgroundImage = Nothing
                End If
                If oEnt.BirthDate <> "1900-01-01" Then
                    dtpBirthDate.Value = oEnt.BirthDate
                    dtpBirthDate.Checked = True
                Else
                    dtpBirthDate.Value = "1900-01-01"
                    dtpBirthDate.Checked = False
                End If

                If oEnt.HireDate <> "1900-01-01" Then
                    dtpHireDate.Value = oEnt.HireDate
                    dtpHireDate.Checked = True
                Else
                    dtpHireDate.Value = "1900-01-01"
                    dtpHireDate.Checked = False
                End If

                .txtQualification.Text = oEnt.Qualification
                .txtSalary.Text = oEnt.Salary
                txtDepartment.Tag = oEnt.DeptCode
                txtDesignation.Tag = oEnt.DesignationCode
                .txtBank.Text = oEnt.Bank
                .txtAccNo.Text = oEnt.BankAccount

            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True
        If txtCity.Text = "" Then
            Call MsgBox("Please Select City..!", MsgBoxStyle.Information, Me.Text)

            txtCity.Focus()
            RetVal = False
            Return RetVal
        End If

        If txtName.Text = "" Then
            Call MsgBox("Please Enter Name..!", MsgBoxStyle.Information, Me.Text)
            txtName.Focus()
            RetVal = False
            Return RetVal
        End If

        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then

                With oEnt
                    .EmployeeCode = EmployeeID
                    .Name = Me.txtName.Text
                    If dtpHireDate.Checked Then
                        .HireDate = dtpHireDate.Value
                    Else
                        .HireDate = "1900-01-01"
                    End If
                    If dtpBirthDate.Checked Then
                        .BirthDate = dtpBirthDate.Value
                    Else
                        .BirthDate = "1900-01-01"
                    End If
                    .Qualification = txtQualification.Text
                    .CompanyCode = cmbCompany.SelectedValue
                    .DeptCode = txtDepartment.Tag
                    .DesignationCode = txtDesignation.Tag
                    .UserCode = ObjInfoCtl.UserCode
                    If cmbGender.Text = "Male" Then
                        .Gender = "M"
                    Else
                        .Gender = "F"
                    End If
                    .Address1 = Me.txtAddress1.Text
                    .Address2 = Me.txtAddress2.Text
                    .CityCode = Me.txtCity.Tag
                    .PinCode = Me.txtPinCode.Text
                    .MobileNo = Me.txtMobileNo.Text
                    .PhoneNo = Me.txtPhoneNo1.Text
                    .PaymentMode = cmbMode.Text
                    .Bank = Me.txtBank.Text
                    .BankAccount = Me.txtAccNo.Text
                    .Email = Me.txtEmailID.Text
                    .UploadPic = strImageName
                    .Salary = IIf(IsDBNull(txtSalary.Text) Or txtSalary.Text = "", 0, txtSalary.Text)

                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        intSelectedCode = objDBError.ReturnCode
                        'If dlgOpenFile.FileName <> "" Then

                        '    oEnt = oData.SelectSingleRecord(intSelectedCode)

                        '    With oEnt
                        '        .UploadedPic = dlgOpenFile.FileName
                        '    End With

                        '    objDBError = oData.UpdateEmployeePhoto(oEnt)
                        '    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        '        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        '        DialogResult = Windows.Forms.DialogResult.Cancel
                        '        Exit Function
                        '    End If
                        'End If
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
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                End If


                ObjInfoCtl.dtbEmployeeHelp = New DataTable
                ObjInfoCtl.dtbEmployeeHelp = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_Employee_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_Employee_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_Employee_NAME, dgSearch.CurrentRow.Index).Value

            'dtbAccount = oAccount.AccountBalanceBoth(intSelectedCode, ObjInfoCtl.YearCode)
            'If dtbAccount IsNot Nothing Then
            '    If dtbAccount.Rows(0)("NetAmount") <> 0 Then
            '        Call MsgBox("Account Balance is not Zero. You Can Not Delete This Account !", MsgBoxStyle.Critical, Me.Text)
            '        Exit Sub
            '    End If
            'End If

            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                objDBError = oData.DeleteRecord(intSelectedCode)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Record Failed To Delete" & vbNewLine & _
                                    "Reason : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    ObjInfoCtl.dtbEmployeeHelp = New DataTable
                    ObjInfoCtl.dtbEmployeeHelp = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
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
        'manthan
        ResetControls()
        TabControlMain.SelectTab(1)
        ' SetToolBarButton(frmMode.Search)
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
    Private Sub ToolbtnPicBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolbtnPicBrowse.Click

        dlgOpenFile.Filter = "Image Files|*.jpg"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.EmployeeImagePath

        If bolEditRecord Then
            dlgOpenFile.FileName = Application.StartupPath & "\" & ObjInfoCtl.EmployeeImagePath & oEnt.UploadPic
        Else
            dlgOpenFile.FileName = ""
        End If

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picCustomerImage.BackgroundImage = Image.FromFile(dlgOpenFile.FileName)
            picCustomerImage.BackgroundImageLayout = ImageLayout.Stretch
            strImageName = dlgOpenFile.SafeFileName
        Else
            picCustomerImage.BackgroundImage = Nothing
            strImageName = ""
        End If
    End Sub

    Private Sub ToolbtnPicRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolbtnPicRemove.Click
        picCustomerImage.BackgroundImage = Nothing
        strImageName = ""
    End Sub

#End Region


#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Call SaveData()
        SetToolBarButton(frmMode.Add)

    End Sub
#End Region

#Region " Print Click"

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim strSql As String
        Dim dtbPrintMasterData As New DataTable
        Dim oGetData As New Business.GetRecordSet

        Try

            strSql = "SELECT	mstEmployee.Code As Code, " & _
                     "          mstEmployee.EmployeeID as UniqueID, " & _
                     "          mstEmployee.Name as Name, " & _
                     "          ISNULL(mstEmployeeGroup.Name,'') as GroupName, " & _
                     "          mstEmployee.Address1 As Address1, " & _
                     "          mstEmployee.Address2 AS Address2, " & _
                     "          mstEmployee.CityCode As CityCode, " & _
                     "          ISNULL(mstCity.Name ,'') As City,  " & _
                     "          ISNULL(mstState.Name ,'') As State, " & _
                     "          mstEmployee.PinCode As PinCode, " & _
                     "          mstEmployee.PhoneNo, " & _
                     "          mstEmployee.MobileNo, " & _
                     "          mstEmployee.EmailID, " & _
                     "          mstEmployee.Website " & _
                     "FROM      mstEmployee " & _
                     "          LEFT JOIN mstEmployeeGroup On mstEmployee.EmployeeGroupCode = mstEmployeeGroup.Code " & _
                     "          LEFT JOIN mstCity ON mstEmployee.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstState ON mstCity.StateCode = mstState.Code " & _
                     "ORDER BY  mstEmployee.EmployeeID"

            dtbPrintMasterData = oGetData.OpenRecordSet(strSql)

            If dtbPrintMasterData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_MASTER_Employee.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_Employee.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_MASTER_Employee.rdlc"
                End If


                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_MASTER_DATA", dtbPrintMasterData))
                ShowViewer.Show()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "Control Events"
    Private Sub txtName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtName.LostFocus
        If txtBank.Text <> "" Then
            txtBank.Text = txtName.Text
        End If
    End Sub
    Private Sub cmbMode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbMode.SelectedIndexChanged
        If cmbMode.SelectedIndex > 0 Then
            If cmbMode.Text = "Cheque" Then
                lblAccNo.Visible = True
                lblBank.Visible = True
                txtAccNo.Visible = True
                txtBank.Visible = True
            Else
                lblAccNo.Visible = False
                lblBank.Visible = False
                txtAccNo.Visible = False
                txtBank.Visible = False
            End If
        End If
    End Sub

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged

        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then

            If ObjInfoCtl.dtbEmployeeHelp.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
                Call LoadDataInGrid()
            Else
                SetToolBarButton(frmMode.Search)
                Call LoadDataInGrid()
            End If



        Else
            SetToolBarButton(frmMode.Add)

        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try
            dtbEmployeeHelp = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbEmployeeHelp)

            dgSearch.Columns(GRID_COLUMN_Employee_CODE).DataPropertyName = dtbEmployeeHelp.Columns("EmployeeCode").ToString
            dgSearch.Columns(GRID_COLUMN_Employee_NAME).DataPropertyName = dtbEmployeeHelp.Columns("EmployeeName").ToString
            dgSearch.Columns(GRID_COLUMN_Employee_CITY).DataPropertyName = dtbEmployeeHelp.Columns("CityName").ToString
            dgSearch.Columns(GRID_COLUMN_Employee_MOBILENO).DataPropertyName = dtbEmployeeHelp.Columns("MobileNo").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

        'ObjInfoCtl.dtbEmployeeHelp = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

        Call LoadDataInGrid()

        txtSearchMobileNo.Text = ""
        txtSearchCity.Text = ""
        txtSearchEmp.Text = ""

    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick

        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_Employee_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        'manthan
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_Employee_CODE, e.RowIndex).Value)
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

#Region " Help Button Click " 
    Private Sub txtCity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCity.KeyUp
        If e.KeyCode <> Keys.Tab And txtCity.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = True 
            bolPRDeptHelp = False
            bolPRDesiHelp = False

            SearchControl.dtTable = dtbCity
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCity.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"
            lblInstructions.Text = "Press F7 To Add New City"
        End If
    End Sub
    Private Sub txtDepartment_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDepartment.KeyUp
        If e.KeyCode <> Keys.Tab And txtDepartment.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolPRDeptHelp = True
            bolPRDesiHelp = False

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

    Private Sub txtDesignation_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDesignation.KeyUp
        If e.KeyCode <> Keys.Tab And txtDesignation.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolPRDeptHelp = False
            bolPRDesiHelp = True

            SearchControl.dtTable = dtbPRDesign
            SearchControl.HelpField = "DesignationName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtDesignation.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Payroll Designation Help"
            lblInstructions.Text = "Press F7 To Add New Payroll Designation"
        End If
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolCityHelp Then
            txtCity.Text = ""
            txtCity.Tag = 0
            txtCity.Focus()

        End If
        lblInstructions.Text = ""
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolCityHelp Then

            txtCity.Tag = r(0)
            txtCity.Text = r(1)

            oCityEnt = oCityData.SelectSingleRecord(txtCity.Tag)

            If oCityEnt IsNot Nothing Then
                txtPinCode.Text = oCityEnt.PinCode
            Else
                txtPinCode.Text = ""
            End If

            lblInstructions.Text = ""
            txtPinCode.Focus()
        ElseIf bolPRDeptHelp Then
            txtDepartment.Tag = r(0)
            txtDepartment.Text = r(1)

            oPRDeptEnt = oPRDeptData.SelectSingleRecord(txtDepartment.Tag)
            lblInstructions.Text = ""
            txtDesignation.Focus()
        ElseIf bolPRDesiHelp Then
            txtDesignation.Tag = r(0)
            txtDesignation.Text = r(1)

            oPRDesignEnt = oPRDesignData.SelectSingleRecord(txtDesignation.Tag)
            lblInstructions.Text = ""
            cmbGender.Focus()

        Else
            Exit Sub
        End If



        lblInstructions.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchEmp_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchEmp.TextChanged
        myDataView.RowFilter = "Employeename Like '%" & txtSearchEmp.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub


    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged

        myDataView.RowFilter = "City Like '%" & txtSearchCity.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchAcno_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchMobileNo.TextChanged

        myDataView.RowFilter = "MobileNo Like '%" & txtSearchMobileNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region 
    
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
End Class