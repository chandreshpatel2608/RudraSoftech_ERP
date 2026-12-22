#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmSupplier

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_SUPPLIER_CODE As Byte = 0
    Const GRID_COLUMN_SUPPLIER_NAME As Byte = 1
    Const GRID_COLUMN_SUPPLIER_CITY As Byte = 2
    Const GRID_COLUMN_SUPPLIER_UDFCODE As Byte = 3

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Supplier
    Dim oEnt As New Entities.Supplier
    Dim dtbSupplier As DataTable

    Public bolAddRecord As Boolean = True
    Public bolEditRecord As Boolean = False

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City
    Dim dtbCity As New DataTable

    Dim oAgentData As New Business.Agent
    Dim oAgentEnt As New Entities.Agent
    Dim dtbAgent As New DataTable

    Dim bolCityHelp As Boolean = False
    Dim bolAgentHelp As Boolean = False

    Dim myDataView As DataView

    'Supplier Code

    Dim SupplierCode As String
    Dim SupplierCodePrefix As String
    Dim SupplierCodeSufix As String
    Dim SupplierCodeDigit As Byte
    Dim SupplierCodeFormat As String

    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType

    Dim bolPanelHideByEscape As Boolean = False
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim dtbSelfData As New DataTable

        Try
            dtbCity = oCityData.SelectAllCityHelp()

            dtbAgent = oAgentData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControls()
            SetToolBarButton(frmMode.Add)


            ''***AutoComplete TextBox
            'dtbSelfData = oData.SelectAllRecord()

            'txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            'txtName.AutoCompleteSource = AutoCompleteSource.CustomSource
            'Dim Suggestions As AutoCompleteStringCollection = New AutoCompleteStringCollection
            'Dim i As Integer = 0
            'For i = 0 To dtbSelfData.Rows.Count - 1
            '    Suggestions.Add(dtbSelfData.Rows(i)("SupplierName").ToString)
            'Next
            'txtName.AutoCompleteCustomSource = Suggestions

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub frmCustomer_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then

            If bolCityHelp Then


                Dim dlgResult As DialogResult
                Dim frmMaster As System.Windows.Forms.Form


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

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "City Help"

                End If


            ElseIf bolAgentHelp Then

                Dim dlgResult As DialogResult
                Dim frmMaster As System.Windows.Forms.Form


                frmMaster = New frmAgent
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbAgent = oAgentData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbAgent
                    SearchControl.HelpField = "AgentName"

                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = " Agent Help"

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

    Public Sub ResetControls()
        With Me
            .txtName.Text = ""
            .txtCity.Text = ""
            .txtCity.Tag = 0
            .txtAgent.Text = ""
            .txtAgent.Tag = 0
            .txtAddress1.Text = ""
            .txtAddress2.Text = ""
            .txtPinCode.Text = ""
            .txtPhoneNo1.Text = ""
            .txtMobileNo1.Text = ""
            .txtEmailID.Text = ""
            .txtWebSite.Text = ""

            .txtAccountNo.Text = ""
            .txtBank.Text = ""
            .txtBankBranch.Text = ""
            .txtIFSCCode.Text = ""

            .txtSTNo.Text = ""
            .txtCSTNo.Text = ""
            .txtPANNo.Text = ""

            .dtpSTNo.Value = Date.Today
            .dtpCSTNo.Value = Date.Today
            .dtpPANNo.Value = Date.Today

            .dtpSTNo.Checked = False
            .dtpCSTNo.Checked = False
            .dtpPANNo.Checked = False

            .dtpSTNo.Checked = False
            .dtpCSTNo.Checked = False
            .dtpPANNo.Checked = False

            .txtBankAccountName.Text = ""


            .txtContactPerson.Text = ""
            .txtDefaultMRPPercentage.Text = 0
            .cmbPaymentMode.SelectedIndex = ObjInfoCtl.CreditorsPaymentMode
            .txtDueDays.Text = 0

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            Call GetMaxSupplierCode()
            .txtName.Focus()
            .txtName.Select()
        End With
    End Sub

    Private Sub GetMaxSupplierCode()
        Dim intI As Byte
        Try

            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_MASTER_SUPPLIER)

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    SupplierCodePrefix = .Prefix
                    SupplierCodeSufix = .Sufix
                    SupplierCodeDigit = .Digit
                    SupplierCodeFormat = "#"
                    For intI = 1 To SupplierCodeDigit
                        SupplierCodeFormat = SupplierCodeFormat & "0"
                    Next

                End With


                SupplierCode = Format(CInt(oData.SelectMaxSupplierCode()), SupplierCodeFormat)


                txtSupplierCode.Text = SupplierCodePrefix.Trim & SupplierCode & SupplierCodeSufix.Trim


            Else
                MessageBox.Show("VoucherType Records Not Found For Supplier..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        'btnAddSeparator.Visible = True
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
            btnPrint.Enabled = False
            ' btnPrintSeparator.Visible = False

        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            'btnEditSeparator.Visible = False
            btnSave.Enabled = False
            btnCancel.Enabled = False
            'btnCancelSeparator.Visible = False
        ElseIf mode = frmMode.View Then
            btnAdd.Enabled = False
            'btnAddSeparator.Visible = False
            btnSave.Enabled = False
            'btnSaveSeparator.Visible = False
            btnCancel.Enabled = False
            'btnCancelSeparator.Visible = False
        End If
    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me

                .txtSupplierCode.Text = oEnt.SupplierCodePrefix & oEnt.SupplierCode & oEnt.SupplierCodeSufix
                intSelectedCode = intPassCode
                .txtName.Text = oEnt.Name

                .txtCity.Tag = oEnt.CityCode
                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)

                If oCityEnt IsNot Nothing Then
                    .txtCity.Text = oCityEnt.Name
                Else
                    .txtCity.Text = ""
                End If


                .txtAgent.Tag = oEnt.AgentCode
                oAgentEnt = oAgentData.SelectSingleRecord(oEnt.AgentCode)

                If oAgentEnt IsNot Nothing Then
                    .txtAgent.Text = oAgentEnt.Name
                Else
                    .txtAgent.Text = ""
                End If

                .txtAddress1.Text = oEnt.Address1
                .txtAddress2.Text = oEnt.Address2
                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo1.Text = oEnt.PhoneNo
                .txtMobileNo1.Text = oEnt.MobileNo
                .txtEmailID.Text = oEnt.EmailID
                .txtWebSite.Text = oEnt.WebSite

                .txtSTNo.Text = oEnt.STNo
                .txtCSTNo.Text = oEnt.CSTNo
                .txtPANNo.Text = oEnt.PANNo

                .dtpSTNo.Value = oEnt.STNoDate
                If oEnt.STNoDate <> "1900-01-01" Then
                    .dtpSTNo.Checked = True
                Else
                    .dtpSTNo.Checked = False
                End If

                .dtpCSTNo.Value = oEnt.CSTNoDate
                If oEnt.CSTNoDate <> "1900-01-01" Then
                    .dtpCSTNo.Checked = True
                Else
                    .dtpCSTNo.Checked = False
                End If

                .dtpPANNo.Value = oEnt.PANNoDate
                If oEnt.PANNoDate <> "1900-01-01" Then
                    .dtpPANNo.Checked = True
                Else
                    .dtpPANNo.Checked = False
                End If

                .txtBankAccountName.Text = oEnt.BankAccountName
                .txtAccountNo.Text = oEnt.AccountNo
                .txtBankBranch.Text = oEnt.BankBranchName
                .txtBank.Text = oEnt.BankName
                .txtIFSCCode.Text = oEnt.IFSCCode

                .txtContactPerson.Text = oEnt.ContactPerson
                .cmbPaymentMode.SelectedIndex = oEnt.PaymentMode
                .txtDueDays.Text = oEnt.DueDays
                .txtDefaultMRPPercentage.Text = Format(oEnt.DefaultMRPPercentage, "#0.00")
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True

        If txtCity.Text = "" Then
            Call MsgBox("Please Select City..!", MsgBoxStyle.Information, Me.Text)
            'btnCityHelp.Focus()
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

                If bolAddRecord Then
                    Call GetMaxSupplierCode()
                End If

                With oEnt
                    .SupplierCodePrefix = SupplierCodePrefix
                    .SupplierCode = SupplierCode
                    .SupplierCodeSufix = SupplierCodeSufix

                    .Name = Me.txtName.Text


                    .CityCode = Me.txtCity.Tag
                    .AgentCode = Me.txtAgent.Tag
                    .Address1 = Me.txtAddress1.Text
                    .Address2 = Me.txtAddress2.Text
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo1.Text

                    .MobileNo = Me.txtMobileNo1.Text

                    .EmailID = Me.txtEmailID.Text
                    .WebSite = Me.txtWebSite.Text

                    .STNo = Me.txtSTNo.Text
                    .CSTNo = Me.txtCSTNo.Text
                    .PANNo = Me.txtPANNo.Text

                    .BankAccountName = Me.txtBankAccountName.Text

                    If dtpSTNo.Checked Then
                        .STNoDate = Format(Me.dtpSTNo.Value, "yyyy-MM-dd")
                    Else
                        .STNoDate = "1900-01-01"
                    End If

                    If dtpCSTNo.Checked Then
                        .CSTNoDate = Format(Me.dtpCSTNo.Value, "yyyy-MM-dd")
                    Else
                        .CSTNoDate = "1900-01-01"
                    End If

                    If dtpPANNo.Checked Then
                        .PANNoDate = Format(Me.dtpPANNo.Value, "yyyy-MM-dd")
                    Else
                        .PANNoDate = "1900-01-01"
                    End If


                    .AccountNo = txtAccountNo.Text
                    .BankName = txtBank.Text
                    .BankBranchName = txtBankBranch.Text
                    .IFSCCode = txtIFSCCode.Text
                    .ContactPerson = txtContactPerson.Text

                    .DefaultMRPPercentage = Val(txtDefaultMRPPercentage.Text)
                    .PaymentMode = cmbPaymentMode.SelectedIndex
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .DueDays = Val(txtDueDays.Text)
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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SUPPLIER_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SUPPLIER_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_SUPPLIER_NAME, dgSearch.CurrentRow.Index).Value

            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                objDBError = oData.DeleteRecord(intSelectedCode)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    'Call LoadDataInGrid()
                    ''manthan
                    'If dgSearch.Rows.Count > 0 Then
                    '    SetToolBarButton(frmMode.View)
                    'Else
                    '    SetToolBarButton(frmMode.Search)
                    'End If
                    'Call LoadDataInGrid()
                    Call btnCancel_Click(sender, e)

                End If

            End If
        End If
    End Sub

#End Region

#Region "Cancel Click"


    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        'platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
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

            strSql = "SELECT	mstSupplier.SupplierCodePrefix+''+mstSupplier.SupplierCode+''+mstSupplier.SupplierCodeSufix As Code, " & _
                     "          mstSupplier.Name as Name, " & _
                     "          mstSupplier.Address1 As Address1, " & _
                     "          mstSupplier.Address2 AS Address2, " & _
                     "          mstSupplier.CityCode As CityCode, " & _
                     "          ISNULL(mstCity.Name ,'') As City,  " & _
                     "          ISNULL(mstState.Name ,'') As State, " & _
                     "          mstSupplier.PinCode As PinCode, " & _
                     "          mstSupplier.PhoneNo, " & _
                     "          mstSupplier.MobileNo, " & _
                     "          mstSupplier.EmailID, " & _
                     "          mstSupplier.Website " & _
                     "FROM      mstSupplier " & _
                     "          LEFT JOIN mstCity ON mstSupplier.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstState ON mstCity.StateCode = mstState.Code " & _
                     "ORDER BY  mstSupplier.Code"

            dtbPrintMasterData = oGetData.OpenRecordSet(strSql)

            If dtbPrintMasterData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_MASTER_SUPPLIER.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_SUPPLIER.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_MASTER_SUPPLIER.rdlc"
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
            txtSearchCode.Focus()
        Else
            SetToolBarButton(frmMode.Add)
        End If

    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try
            dtbSupplier = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbSupplier)

            dgSearch.Columns(GRID_COLUMN_SUPPLIER_CODE).DataPropertyName = dtbSupplier.Columns("SupplierCode").ToString
            dgSearch.Columns(GRID_COLUMN_SUPPLIER_UDFCODE).DataPropertyName = dtbSupplier.Columns("CodeSupplier").ToString
            dgSearch.Columns(GRID_COLUMN_SUPPLIER_NAME).DataPropertyName = dtbSupplier.Columns("SupplierName").ToString
            dgSearch.Columns(GRID_COLUMN_SUPPLIER_CITY).DataPropertyName = dtbSupplier.Columns("CityName").ToString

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

            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SUPPLIER_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If

        End If
    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        'manthan
        If e.RowIndex >= 0 Then

            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SUPPLIER_CODE, e.RowIndex).Value)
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

        bolAgentHelp = False
        bolCityHelp = True

        SearchControl.txtSearch.Text = ""

        SearchControl.dtTable = dtbCity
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

            bolAgentHelp = False
            bolCityHelp = True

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


    Private Sub btnAgentHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCityHelp = False
        bolAgentHelp = True

        SearchControl.txtSearch.Text = ""

        SearchControl.dtTable = dtbAgent
        SearchControl.HelpField = "AgentName"
        SearchControl.LoadDataTableData = True

        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Agent Help"
        lblInstructions.Text = "Press F7 To Add New Agent"

    End Sub
    Private Sub txtAgent_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAgent.KeyUp
        If e.KeyCode <> Keys.Tab And txtAgent.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolAgentHelp = True

            SearchControl.dtTable = dtbAgent
            SearchControl.HelpField = "AgentName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtAgent.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Agent Help"
            lblInstructions.Text = "Press F7 To Add New Agent"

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

        If bolAgentHelp Then
            'btnAgentHelp.Focus()
            txtAgent.Focus()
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


        ElseIf bolAgentHelp Then

            txtAgent.Tag = r(0)
            txtAgent.Text = r(1)

            txtDefaultMRPPercentage.Focus()

        End If


        lblInstructions.Text = ""

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCustomer.TextChanged

        myDataView.RowFilter = "SupplierName Like '%" & txtSearchCustomer.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged

        myDataView.RowFilter = "CityName Like '%" & txtSearchCity.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCode.TextChanged

        myDataView.RowFilter = "CodeSupplier Like '%" & txtSearchCode.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub



#End Region

#Region " txtName Validate Event "

    'Private Sub txtName_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtName.Validated
    '    Dim objCheckNameDBError As New Business.DBError
    '    Try

    '        If txtName.Text.ToString <> "" Then
    '            objCheckNameDBError = oData.CheckNameExist(intSelectedCode, txtName.Text.ToString.Trim)
    '            If objCheckNameDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
    '                Call MsgBox(objCheckNameDBError.ErrorDesc)
    '                txtName.Text = ""
    '                txtName.Focus()
    '            End If

    '        End If
    '    Catch ex As Exception
    '        Call MsgBox(ex.Message)
    '    End Try

    'End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolCityHelp Then
                'btnCityHelp.Focus()
                txtCity.Text = ""
                txtCity.Tag = 0
                txtCity.Focus()
                Exit Sub
            End If

            If bolAgentHelp Then
                'btnAgentHelp.Focus()
                txtAgent.Text = ""
                txtAgent.Tag = 0
                txtAgent.Focus()
                Exit Sub
            End If

        End If

    End Sub


End Class