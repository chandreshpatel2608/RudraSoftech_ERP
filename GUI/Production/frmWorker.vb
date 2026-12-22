#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmWorker

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_CODE As Byte = 0
    Const GRID_COLUMN_NAME As Byte = 1
    Const GRID_COLUMN_MOBILE As Byte = 2
    Const GRID_COLUMN_CITY As Byte = 3

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Worker
    Dim oEnt As New Entities.Worker
    Dim dtbSearch As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim bolCityHelp As Boolean = False
    Dim bolProcessHelp As Boolean = False

    Dim myDataView As DataView

    'Master Code

    Dim WorkerCode As String
    Dim WorkerCodePrefix As String
    Dim WorkerCodeSufix As String
    Dim WorkerCodeDigit As Byte
    Dim WorkerCodeFormat As String

    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType

    Dim oProcessData As New Business.Process
    Dim oProcessEnt As New Entities.Process
    Dim dtbProcess As DataTable

    Dim bolPanelHideByEscape As Boolean = False

    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company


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

            dtbProcess = oProcessData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_MASTER_WORKER)

            Call ResetControls()
            SetToolBarButton(frmMode.Add)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then

            If bolCityHelp Then


                Dim dlgResult As DialogResult
                Dim frmMaster As System.Windows.Forms.Form


                frmMaster = New frmCity
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
                    SearchControl.HelpField = "CityName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "City Help"

                End If
            ElseIf bolProcessHelp Then

                Dim dlgResult As DialogResult
                Dim frmMaster As System.Windows.Forms.Form


                frmMaster = New frmProcess
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbProcess = oProcessData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchControl.dtTable = dtbProcess
                    SearchControl.HelpField = "ProcessName"

                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = " Process Help"

                End If

            End If

        End If


        If e.KeyCode = Keys.S And _
           e.Modifiers = Keys.Control Then

            TabControlMain.SelectTab(1)
            Exit Sub
        End If

        If e.KeyCode = Keys.E And _
               e.Modifiers = Keys.Control Then
            TabControlMain.SelectTab(0)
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

    Public Sub ResetControls()
        With Me
            .txtName.Text = ""

            .txtCity.Text = ""
            .txtCity.Tag = 0

            .txtProcess.Text = ""
            .txtProcess.Tag = 0

            .txtAddress1.Text = ""
            .txtAddress2.Text = ""
            .txtPinCode.Text = ""
            .txtPhoneNo.Text = ""
            .txtMobileNo.Text = ""
            .txtEmailId.Text = ""
            .txtWebSite.Text = ""
            .txtDefaultLabourCharge.Text = Format(0, "#0.00")
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            .cmbSalaryType.SelectedIndex = 0
            .chkManagePayroll.Checked = False
            .dtpInTime.Value = "1900-01-01 10:00:00"
            .dtpOutTime.Value = "1900-01-01 19:00:00"
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)


            Call GetMaxCode()

            .txtName.Focus()
            .txtName.Select()
        End With
    End Sub

    Private Sub GetMaxCode()
        Dim intI As Byte
        Try

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    WorkerCodePrefix = .Prefix
                    WorkerCodeSufix = .Sufix
                    WorkerCodeDigit = .Digit
                    WorkerCodeFormat = "#"

                    For intI = 1 To WorkerCodeDigit
                        WorkerCodeFormat = WorkerCodeFormat & "0"
                    Next

                End With


                WorkerCode = Format(CInt(oData.SelectMaxCode()), WorkerCodeFormat)
                txtUDFCode.Text = WorkerCodePrefix.Trim & WorkerCode & WorkerCodeSufix.Trim

            Else

                MessageBox.Show("VoucherType Records Not Found For " & Me.Text & "..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        '  btnAddSeparator.Visible = True
        btnEdit.Enabled = True
        ' btnEditSeparator.Visible = True
        btnSave.Enabled = True
        ' btnSaveSeparator.Visible = True
        btnDelete.Enabled = True
        ' btnDeleteSeparator.Visible = True
        btnCancel.Enabled = True
        ' btnCancelSeparator.Visible = True
        btnPrint.Enabled = True
        ' btnPrintSeparator.Visible = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False
            '    btnAddSeparator.Visible = False
            btnEdit.Enabled = False
            '   btnEditSeparator.Visible = False
            btnDelete.Enabled = False
            '  btnDeleteSeparator.Visible = False

            btnPrint.Enabled = False
            '  btnPrintSeparator.Visible = False

        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            '  btnEditSeparator.Visible = False
            btnSave.Enabled = False
            '  btnSaveSeparator.Visible = False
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
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)



            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    WorkerCodePrefix = .Prefix
                    WorkerCodeSufix = .Sufix
                    WorkerCodeDigit = .Digit
                    WorkerCodeFormat = "#"

                    For intI As Integer = 1 To WorkerCodeDigit
                        WorkerCodeFormat = WorkerCodeFormat & "0"
                    Next

                End With

                txtUDFCode.Text = WorkerCodePrefix.Trim & oEnt.UDFCode & WorkerCodeSufix.Trim

            Else

                txtUDFCode.Text = oEnt.UDFCode

            End If

            With Me


                .txtName.Text = oEnt.Name
                .txtShortName.Text = oEnt.ShortName

                .txtCity.Tag = oEnt.CityCode
                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)

                If oCityEnt IsNot Nothing Then
                    .txtCity.Text = oCityEnt.Name
                Else
                    .txtCity.Text = ""
                End If


                .txtAddress1.Text = oEnt.Address1
                .txtAddress2.Text = oEnt.Address2
                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo


                .txtEmailId.Text = oEnt.EmailID
                .txtWebsite.Text = oEnt.WebSite


                .txtProcess.Tag = oEnt.ProcessCode
                oProcessEnt = oProcessData.SelectSingleRecord(oEnt.ProcessCode)
                If oProcessEnt IsNot Nothing Then
                    .txtProcess.Text = oProcessEnt.Name
                Else
                    .txtProcess.Text = ""
                End If
                .txtDefaultLabourCharge.Text = Format(oEnt.DefaultLabourCharge, "#0.00")

                .chkManagePayroll.Checked = IIf(oEnt.ManagePayroll = 1, True, False)
                .cmbSalaryType.SelectedIndex = oEnt.SalaryType
                .dtpInTime.Value = oEnt.InTime
                .dtpOutTime.Value = oEnt.OutTime
                .cmbCompany.SelectedValue = oEnt.CompanyCode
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
        End If


        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then

                If bolAddRecord Then
                    Call GetMaxCode()
                End If

                With oEnt


                    .UDFCode = WorkerCode
                    .Name = Me.txtName.Text
                    .ShortName = Me.txtShortName.Text
                    .CityCode = Me.txtCity.Tag
                    .Address1 = Me.txtAddress1.Text
                    .Address2 = Me.txtAddress2.Text
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo.Text
                    .MobileNo = Me.txtMobileNo.Text
                    .EmailID = Me.txtEmailId.Text
                    .WebSite = Me.txtWebsite.Text
                    .ProcessCode = Me.txtProcess.Tag
                    .DefaultLabourCharge = Val(Me.txtDefaultLabourCharge.Text)

                    .ManagePayroll = IIf(chkManagePayroll.Checked, 1, 0)
                    .SalaryType = cmbSalaryType.SelectedIndex
                    .InTime = dtpInTime.Value
                    .OutTime = dtpOutTime.Value
                    .CompanyCode = Me.cmbCompany.SelectedValue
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

#Region " Print Click"

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim strSql As String
        Dim dtbPrintMasterData As New DataTable
        Dim oGetData As New Business.GetRecordSet

        Try

            strSql = "SELECT	mstWorker.UDFCode As Code, " & _
                     "          mstWorker.Name as Name, " & _
                     "          mstWorker.Address1 As Address1, " & _
                     "          mstWorker.Address2 AS Address2, " & _
                     "          mstWorker.CityCode As CityCode, " & _
                     "          ISNULL(mstCity.Name ,'') As City,  " & _
                     "          ISNULL(mstState.Name ,'') As State, " & _
                     "          mstWorker.PinCode As PinCode, " & _
                     "          mstWorker.PhoneNo, " & _
                     "          mstWorker.MobileNo, " & _
                     "          mstWorker.EmailID, " & _
                     "          mstWorker.Website " & _
                     "FROM      mstWorker " & _
                     "          LEFT JOIN mstCity ON mstWorker.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstState ON mstCity.StateCode = mstState.Code " & _
                     "ORDER BY  mstWorker.Name"

            dtbPrintMasterData = oGetData.OpenRecordSet(strSql)

            If dtbPrintMasterData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_WORKER.rdlc"
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_MASTER_WORKER.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_WORKER.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_MASTER_WORKER.rdlc"
                End If

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_MASTER_DATA", dtbPrintMasterData))
                ShowViewer.Show()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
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

            dgSearch.Columns(GRID_COLUMN_CODE).DataPropertyName = dtbSearch.Columns("WorkerCode").ToString
            dgSearch.Columns(GRID_COLUMN_NAME).DataPropertyName = dtbSearch.Columns("WorkerName").ToString
            dgSearch.Columns(GRID_COLUMN_MOBILE).DataPropertyName = dtbSearch.Columns("MobileNo").ToString
            dgSearch.Columns(GRID_COLUMN_CITY).DataPropertyName = dtbSearch.Columns("CityName").ToString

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

#Region " Help Button Click "

    Private Sub btnCityHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolProcessHelp = False
        bolCityHelp = True

        SearchControl.txtSearch.Text = ""

        SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
        SearchControl.HelpField = "CityName"
        SearchControl.LoadDataTableData = True

        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "City Help"
        lblInstructions.Text = "Press F7 To Add New City"

    End Sub
    Private Sub txtCity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCity.KeyUp
        If e.KeyCode <> Keys.Tab And txtCity.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolProcessHelp = False
            bolCityHelp = True

            SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCity.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"
            lblInstructions.Text = "Press F7 To Add New City"

        End If
    End Sub

    Private Sub btnProcessHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolProcessHelp = True
        bolCityHelp = False

        SearchControl.txtSearch.Text = ""

        SearchControl.dtTable = dtbProcess
        SearchControl.HelpField = "ProcessName"
        SearchControl.LoadDataTableData = True

        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Process Help"
        lblInstructions.Text = "Press F7 To Add New Master"
    End Sub
    Private Sub txtProcess_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProcess.KeyUp
        If e.KeyCode <> Keys.Tab And txtProcess.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolProcessHelp = True
            bolCityHelp = False

            SearchControl.dtTable = dtbProcess
            SearchControl.HelpField = "ProcessName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtProcess.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Process Help"
            lblInstructions.Text = "Press F7 To Add New Process"

        End If
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        lblInstructions.Text = ""

        If bolCityHelp Then
            'btnCityHelp.Focus()
            txtCity.Focus()
            Exit Sub
        End If

        If bolProcessHelp Then
            'btnProcessHelp.Focus()
            txtProcess.Focus()
            Exit Sub
        End If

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

            txtPinCode.Focus()

        End If

        If bolProcessHelp Then
            txtProcess.Tag = r(0)
            txtProcess.Text = r(1)

        End If


        lblInstructions.Text = ""

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged

        myDataView.RowFilter = "WorkerName Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged

        myDataView.RowFilter = "CityName Like '%" & txtSearchCity.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchMobileNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchMobileNo.TextChanged

        myDataView.RowFilter = "MobileNo Like '%" & txtSearchMobileNo.Text & "%'"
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

            If bolProcessHelp Then
                txtProcess.Text = ""
                txtProcess.Tag = 0
                txtProcess.Focus()
                Exit Sub
            End If

            

        End If

    End Sub
End Class