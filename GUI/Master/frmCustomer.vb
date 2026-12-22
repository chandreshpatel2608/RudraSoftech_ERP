#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Data.OleDb
Imports System.Collections.Generic

#End Region

Public Class frmCustomer

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_CUSTOMER_CODE As Byte = 0
    Const GRID_COLUMN_CUSTOMER_NAME As Byte = 1
    Const GRID_COLUMN_CUSTOMER_MOBILENO As Byte = 2
    Const GRID_COLUMN_CUSTOMER_CITY As Byte = 3

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer
    Dim blnform As Boolean
    Dim oData As New Business.Customer
    Dim oEnt As New Entities.Customer
    Dim dtbCustomer As New DataTable

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim dtbCompany As New DataTable

    Dim oCustomerGruopData As New Business.CustomerGroup
    Dim oCustomerGroupEnt As New Entities.CustomerGroup

    Dim oAgentData As New Business.Agent
    Dim oAgentEnt As New Entities.Agent
    Dim dtbAgent As New DataTable


    Dim oTranData As New Business.Transport
    Dim oTransEnt As New Entities.Transport
    Dim dtbTrans As New DataTable

    Dim dtbCustomerGroup As New DataTable

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim dtbCity As New DataTable

    Dim oCustomerData As New Business.Customer
    Dim oRefCustomerEnt As New Entities.Customer

    Dim dtbRefCustomer As New DataTable

    Public bolAddRecord As Boolean = True
    Public bolEditRecord As Boolean = False

    'Help Constants
    Dim bolCityHelp As Boolean = False
    Dim bolTransHelp As Boolean = False
    Dim bolReferenceCustomerHelp As Boolean = False
    Dim boItemPerHelp As Boolean = False
    Dim bolAgentHelp As Boolean = False
    Dim bolCompanyHelp As Boolean = False

    Dim myDataView As DataView

    Dim oAccount As New Business.Account
    Dim dtbAccount As DataTable

    'Supplier Code
    Dim SelectedCustomerID As Integer
    Dim CustomerID As String
    Dim CustomerIDPrefix As String
    Dim CustomerIDSufix As String
    Dim CustomerIDDigit As Byte
    Dim CustomerIDFormat As String

    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType

    Dim bolPanelHideByEscape As Boolean = False

#End Region

#Region " Form_Load "

    Private Sub frmCustomer_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown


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
            ElseIf bolAgentHelp Then

                frmMaster = New frmAgent
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then
                    frmMaster.Close()
                    frmMaster.Dispose()


                    dtbAgent = oAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbAgent
                    SearchControl.HelpField = "AgentName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False


                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Agent Help"
                    lblInstructions.Text = "Press F7 To Add New Record"

                End If
            ElseIf bolTransHelp Then

                frmMaster = New frmTransport
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then
                    frmMaster.Close()
                    frmMaster.Dispose()


                    dtbAgent = oTranData.SelectAllTransportForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbAgent
                    SearchControl.HelpField = "TransportName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False


                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Transport Help"
                    lblInstructions.Text = "Press F7 To Add New Record"

                End If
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
        Dim intI As Byte

        Try

            dtbCompany = oCompanyData.SelectAllRecord()

            dtbTrans = oTranData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbCity = oCityData.SelectAllCityHelp()
            dtbRefCustomer = oCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbAgent = oAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_MASTER_CUSTOMER)

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    CustomerIDPrefix = .Prefix
                    CustomerIDSufix = .Sufix
                    CustomerIDDigit = .Digit
                    CustomerIDFormat = "#"
                    For intI = 1 To CustomerIDDigit
                        CustomerIDFormat = CustomerIDFormat & "0"
                    Next
                End With
            Else
                MessageBox.Show("VoucherType Records Not Found For Customer..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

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

            .txtTransport.Tag = 0
            .txtTransport.Text = ""

            .txtAgent.Tag = 0
            .txtAgent.Text = ""

            .txtReferenceCustomer.Text = ""
            .txtReferenceCustomer.Tag = 0

            .txtAddress1.Text = ""
            .txtPinCode.Text = ""
            .txtPhoneNo1.Text = ""
            .txtMobileNo.Text = ""

            .txtEmailID.Text = ""

            .txtLSTNo.Text = ""
            .txtCSTNo.Text = ""

            .txtCustomerID.Text = ""

            .txtInterestRate.Text = 0


            txtSearchMobileNo.Text = ""
            txtSearchCity.Text = ""
            txtSearchCustomer.Text = ""

            .dlgOpenFile.FileName = ""
            .picCustomerImage.BackgroundImage = Nothing

            .dtpBirthDate.Value = Date.Today
            .dtpBirthDate.Checked = False

            .txtCreditDays.Text = 0
            .txtCreditLimit.Text = Format(0, "#0.00")
            .txtPANNo.Text = ""
            .cmbReceiptMode.SelectedIndex = ObjInfoCtl.DebtorsReceiptMode
            .cmbRegType.SelectedIndex = 0
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            TabControlDetail.SelectedTab = TabControlDetail.TabPages(0)

            Call GetMaxCustomerID()
            .txtContactPerson.Text = ""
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
            btnPrint.Enabled = False
            ' btnPrintSeperator.Visible = False

        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            'btnEditSeparator.Visible = False
            btnSave.Enabled = False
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

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me
                intSelectedCode = intPassCode
                SelectedCustomerID = oEnt.Code
                .txtCustomerID.Text = CustomerIDPrefix & Format(oEnt.CustomerID, CustomerIDFormat) & CustomerIDSufix
                .txtName.Text = oEnt.Name


                .txtCity.Tag = oEnt.CityCode

                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)

                If oCityEnt IsNot Nothing Then
                    .txtCity.Text = oCityEnt.Name
                Else
                    .txtCity.Text = ""
                End If

                .txtCompany.Tag = oEnt.CompanyCode
                oCompanyEnt = oCompanyData.SelectSingleRecord(oEnt.CompanyCode)
                If oCompanyEnt IsNot Nothing Then
                    .txtCompany.Text = oCompanyEnt.Name
                Else
                    .txtCompany.Text = ""
                    oCompanyEnt = New Entities.Company

                End If
                .txtAgent.Tag = oEnt.AgentCode

                oAgentEnt = oAgentData.SelectSingleRecord(oEnt.AgentCode)

                If oAgentEnt IsNot Nothing Then
                    .txtAgent.Text = oAgentEnt.Name
                Else
                    .txtAgent.Text = ""
                    oAgentEnt = New Entities.Agent
                End If
                .txtTransport.Tag = oEnt.CustomerGroupCode

                oTransEnt = oTranData.SelectSingleRecord(oEnt.CustomerGroupCode)

                If oTransEnt IsNot Nothing Then
                    .txtTransport.Text = oTransEnt.Name
                Else
                    .txtTransport.Text = ""
                    oTransEnt = New Entities.Transport
                End If
                .txtAddress1.Text = oEnt.Address1
                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo1.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo


                .txtEmailID.Text = oEnt.EmailID
                If oEnt.WebSite = "" Then
                    .cmbRegType.SelectedIndex = 0
                Else
                    .cmbRegType.Text = oEnt.WebSite
                End If
                '.txtCustomerID.Text = oEnt.AccountNo
                .txtInterestRate.Text = Format(oEnt.InterestRate, "#0.00")

                .txtReferenceCustomer.Tag = oEnt.RefCustomerCode
                oRefCustomerEnt = oCustomerData.SelectSingleRecord(oEnt.RefCustomerCode)
                If oRefCustomerEnt IsNot Nothing Then
                    .txtReferenceCustomer.Text = oRefCustomerEnt.Name
                Else
                    .txtReferenceCustomer.Text = ""
                End If

                'Customer Photo
                If oEnt.Photo IsNot Nothing Then
                    Using ms As New IO.MemoryStream(CType(oEnt.Photo, Byte()))
                        Dim img As Image = Image.FromStream(ms)
                        picCustomerImage.BackgroundImage = img
                        picCustomerImage.BackgroundImageLayout = ImageLayout.Stretch
                    End Using
                End If

                If oEnt.BirthDate <> "1900-01-01" Then
                    dtpBirthDate.Value = oEnt.BirthDate
                    dtpBirthDate.Checked = True
                Else
                    dtpBirthDate.Value = "1900-01-01"
                    dtpBirthDate.Checked = False
                End If

                If oEnt.AnniversaryDate <> "1900-01-01" Then
                    dtpAnniversaryDate.Value = oEnt.AnniversaryDate
                    dtpAnniversaryDate.Checked = True
                Else
                    dtpAnniversaryDate.Value = "1900-01-01"
                    dtpAnniversaryDate.Checked = False
                End If

                .txtLSTNo.Text = oEnt.GSTNo

                .txtCreditDays.Text = oEnt.CreditDays
                .txtCreditLimit.Text = Format(oEnt.CreditLimit, "#0.00")
                .txtPANNo.Text = oEnt.PANNo
                .cmbReceiptMode.SelectedIndex = oEnt.ReceiptMode
                .txtContactPerson.Text = oEnt.ContactPerson
                .txtCSTNo.Text = oEnt.CSTNo
                .txtLSTNo.Text = oEnt.GSTNo

            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True
        Dim dtCnt As New DataTable
        Dim oData As New Business.GetRecordSet
        If txtName.Text = "" Then
            Call MsgBox("Please Enter Name..!", MsgBoxStyle.Information, Me.Text)
            txtName.Focus()
            RetVal = False
            Return RetVal
        End If
        'If bolAddRecord = True Then
        '    dtCnt = oData.OpenRecordSet("select count(*) from mstcustomer where Name ='" & txtName.Text & "' AND COMPANYCODE=" & ObjInfoCtl.CompanyCode & "")
        '    If dtCnt.Rows(0)(0).ToString > 0 Then
        '        RetVal = False
        '        Call MsgBox("Customer Already Exists...!")
        '        Return RetVal
        '    End If
        'End If
        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then

                With oEnt

                    .Name = Me.txtName.Text
                    .CustomerGroupCode = txtTransport.Tag
                    .CityCode = Me.txtCity.Tag
                    .Address1 = Me.txtAddress1.Text
                    .Address2 = ""
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo1.Text
                    .MobileNo = Me.txtMobileNo.Text
                    .EmailID = Me.txtEmailID.Text
                    .WebSite = Me.cmbRegType.Text
                    .GSTNo = Me.txtLSTNo.Text
                    .CSTNo = Me.txtCSTNo.Text

                    If Val(Me.txtInterestRate.Text) <> 0 Then
                        .InterestRate = CDbl(Me.txtInterestRate.Text)
                    Else
                        .InterestRate = 0
                    End If

                    .RefCustomerCode = Me.txtReferenceCustomer.Tag


                    If dtpBirthDate.Checked Then
                        .BirthDate = dtpBirthDate.Value
                    Else
                        .BirthDate = "1900-01-01"
                    End If

                    If dtpAnniversaryDate.Checked Then
                        .AnniversaryDate = dtpAnniversaryDate.Value
                    Else
                        .AnniversaryDate = "1900-01-01"
                    End If

                    .PANNo = Me.txtPANNo.Text
                    .CreditDays = Val(txtCreditDays.Text)
                    .CreditLimit = Val(txtCreditLimit.Text)
                    .ReceiptMode = cmbReceiptMode.SelectedIndex
                    .CustomerID = CustomerID
                    .ContactPerson = txtContactPerson.Text
                    .CompanyCode = txtCompany.Tag
                    .AgentCode = txtAgent.Tag
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else

                        intSelectedCode = objDBError.ReturnCode

                        If dlgOpenFile.FileName <> "" Then

                            oEnt = oData.SelectSingleRecord(intSelectedCode)

                            With oEnt
                                .Photo = System.IO.File.ReadAllBytes(dlgOpenFile.FileName)
                            End With

                            objDBError = oData.UpdateCustomerPhoto(oEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                DialogResult = Windows.Forms.DialogResult.Cancel
                                Exit Function
                            End If

                        End If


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


                ObjInfoCtl.dtbCustomerHelp = New DataTable
                ObjInfoCtl.dtbCustomerHelp = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_CODE, dgSearch.CurrentRow.Index).Value)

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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_CODE, dgSearch.CurrentRow.Index).Value)


            If intSelectedCode > 0 Then
                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_NAME, dgSearch.CurrentRow.Index).Value

                dtbAccount = oAccount.AccountBalanceBoth(intSelectedCode, ObjInfoCtl.YearCode, Date.Today, ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
                If dtbAccount IsNot Nothing Then
                    If dtbAccount.Rows(0)("NetAmount") <> 0 Then
                        Call MsgBox("Account Balance is not Zero. You Can Not Delete This Account !", MsgBoxStyle.Critical, Me.Text)
                        Exit Sub
                    End If
                End If
                If ObjInfoCtl.UserType <> 0 Then
                    MsgBox("Please contact admin for delete record")
                    Exit Sub
                End If
                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = oData.DeleteRecord(intSelectedCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record Failed To Delete" & vbNewLine & _
                                        "Reason : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        ObjInfoCtl.dtbCustomerHelp = New DataTable
                        ObjInfoCtl.dtbCustomerHelp = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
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

        End Try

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

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Call SaveData()
        SetToolBarButton(frmMode.Add)
        If blnform = True Then
            Me.Close()
        End If
    End Sub
#End Region

#End Region

#Region " Print Click"

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim strSql As String
        Dim dtbPrintMasterData As New DataTable
        Dim oGetData As New Business.GetRecordSet

        Try

            strSql = "SELECT	mstCustomer.Code As Code, " & _
                     "          mstCustomer.CustomerID as UniqueID, " & _
                     "          mstCustomer.Name as Name, " & _
                     "          ISNULL(mstCustomerGroup.Name,'') as GroupName, " & _
                     "          mstCustomer.Address1 As Address1, " & _
                     "          mstCustomer.Address2 AS Address2, " & _
                     "          mstCustomer.CityCode As CityCode, " & _
                     "          ISNULL(mstCity.Name ,'') As City,  " & _
                     "          ISNULL(mstState.Name ,'') As State, " & _
                     "          mstCustomer.PinCode As PinCode, " & _
                     "          mstCustomer.PhoneNo, " & _
                     "          mstCustomer.MobileNo, " & _
                     "          mstCustomer.EmailID, " & _
                     "          mstCustomer.Website " & _
                     "FROM      mstCustomer " & _
                     "          LEFT JOIN mstCustomerGroup On mstCustomer.CustomerGroupCode = mstCustomerGroup.Code " & _
                     "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstState ON mstCity.StateCode = mstState.Code " & _
                     "ORDER BY  mstCustomer.CustomerID"

            dtbPrintMasterData = oGetData.OpenRecordSet(strSql)

            If dtbPrintMasterData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_MASTER_CUSTOMER.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_CUSTOMER.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_MASTER_CUSTOMER.rdlc"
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

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged

        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then

            Call LoadDataInGrid()

            If ObjInfoCtl.dtbCustomerHelp.Rows.Count > 0 Then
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

            'myDataView = New DataView(ObjInfoCtl.dtbCustomerHelp)
            dtbCustomer = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbCustomer)
            dgSearch.Columns(GRID_COLUMN_CUSTOMER_CODE).DataPropertyName = ObjInfoCtl.dtbCustomerHelp.Columns("CustomerCode").ToString
            dgSearch.Columns(GRID_COLUMN_CUSTOMER_NAME).DataPropertyName = ObjInfoCtl.dtbCustomerHelp.Columns("CustomerName").ToString
            dgSearch.Columns(GRID_COLUMN_CUSTOMER_CITY).DataPropertyName = ObjInfoCtl.dtbCustomerHelp.Columns("City").ToString
            dgSearch.Columns(GRID_COLUMN_CUSTOMER_MOBILENO).DataPropertyName = ObjInfoCtl.dtbCustomerHelp.Columns("MobileNo").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

        ObjInfoCtl.dtbCustomerHelp = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

        Call LoadDataInGrid()

        txtSearchMobileNo.Text = ""
        txtSearchCity.Text = ""
        txtSearchCustomer.Text = ""

    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick

        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        'manthan
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_CODE, e.RowIndex).Value)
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
            bolTransHelp = False
            bolReferenceCustomerHelp = False
            boItemPerHelp = False
            bolCompanyHelp = False
            dtbCity = oCityData.SelectAllCityHelp()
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

    Private Sub btnReferenceCustomerHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbRefCustomer.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCityHelp = False
            bolTransHelp = False
            bolReferenceCustomerHelp = True
            boItemPerHelp = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbRefCustomer
            SearchControl.HelpField = "CustomerName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Customer Help"

        Else
            Call MsgBox("No Records Found for Reference Customer...!!!")
            Exit Sub
        End If

    End Sub

    Private Sub txtReferenceCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtReferenceCustomer.KeyUp
        If e.KeyCode <> Keys.Tab And txtReferenceCustomer.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTransHelp = False
            bolReferenceCustomerHelp = True
            boItemPerHelp = False
            bolCompanyHelp = False


            SearchControl.dtTable = dtbRefCustomer
            SearchControl.HelpField = "CustomerName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtReferenceCustomer.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Customer Help"
            lblInstructions.Text = ""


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

        ElseIf bolReferenceCustomerHelp Then
            txtReferenceCustomer.Text = ""
            txtReferenceCustomer.Tag = 0
            txtReferenceCustomer.Focus()
        ElseIf bolAgentHelp Then
            txtAgent.Text = ""
            txtAgent.Tag = 0
            txtAgent.Focus()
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

        ElseIf bolTransHelp Then
            txtTransport.Tag = r(0)
            txtTransport.Text = r(1)
            lblInstructions.Text = ""


        ElseIf bolCompanyHelp Then
            txtCompany.Tag = r(0)
            txtCompany.Text = r(1)
            lblInstructions.Text = ""


        ElseIf bolAgentHelp Then
            txtAgent.Tag = r(0)
            txtAgent.Text = r(1)
            lblInstructions.Text = ""
        ElseIf bolReferenceCustomerHelp Then

            txtReferenceCustomer.Text = r(1)
            txtReferenceCustomer.Tag = r(0)

            txtAddress1.Focus()
            lblInstructions.Text = ""

        Else
            Exit Sub
        End If


        lblInstructions.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCustomer.TextChanged


        myDataView.RowFilter = "Customername Like '%" & txtSearchCustomer.Text & "%'"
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

    Private Sub ToolbtnPicBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolbtnPicBrowse.Click
        dlgOpenFile.Filter = "Image Files|*.jpg"
        dlgOpenFile.FileName = ""

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picCustomerImage.BackgroundImage = Image.FromFile(dlgOpenFile.FileName)
            picCustomerImage.BackgroundImageLayout = ImageLayout.Stretch

        Else
            picCustomerImage.BackgroundImage = Nothing
        End If
    End Sub

    Private Sub ToolbtnPicRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolbtnPicRemove.Click
        picCustomerImage.BackgroundImage = Nothing
    End Sub

    Private Sub GetMaxCustomerID()

        Try

            CustomerID = Format(CInt(oData.SelectMaxCustomerID(ObjInfoCtl.CompanyCode)), CustomerIDFormat)
            txtCustomerID.Text = CustomerIDPrefix.Trim & CustomerID & CustomerIDSufix.Trim

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtName.LostFocus
        If txtContactPerson.Text <> "" Then
            txtContactPerson.Text = txtName.Text
        End If
    End Sub

    Private Sub txtCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If txtCompany.Text <> "" And e.KeyCode <> Keys.Tab Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTransHelp = False
            bolReferenceCustomerHelp = False
            boItemPerHelp = False
            bolCompanyHelp = True

            SearchControl.dtTable = dtbCompany
            SearchControl.HelpField = "CompanyName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = txtCompany.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Company Help"
        End If

    End Sub


    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged


        If bolPanelHideByEscape Then

            If bolCityHelp Then
                txtCity.Text = ""
                txtCity.Tag = 0
                txtCity.Focus()

            ElseIf bolReferenceCustomerHelp Then
                txtReferenceCustomer.Text = ""
                txtReferenceCustomer.Tag = 0
                txtReferenceCustomer.Focus()


            End If


        End If

    End Sub
    Public Sub New(Optional ByVal form As Integer = 0)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        blnform = form
        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim tra As New frmCity
        tra.Show()
    End Sub

#Region " Agent Textbox "

    Private Sub txtAgent_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAgent.KeyUp

        If e.KeyCode <> Keys.Tab And txtAgent.Text <> "" Then

            bolCityHelp = False
            bolTransHelp = False
            bolReferenceCustomerHelp = False
            bolAgentHelp = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstructions.Text = "Press F7 To Add New Master"

            SearchControl.dtTable = dtbAgent
            SearchControl.HelpField = "AgentName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtAgent.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Agent Help"

        End If
    End Sub

#End Region

    Private Sub txtTransport_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTransport.KeyUp
        If e.KeyCode <> Keys.Tab And txtTransport.Text <> "" Then

            bolCityHelp = False
            bolTransHelp = True
            bolReferenceCustomerHelp = False
            bolAgentHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstructions.Text = "Press F7 To Add New Master"

            SearchControl.dtTable = dtbTrans
            SearchControl.HelpField = "TransportName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtTransport.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Transport Help"

        End If
    End Sub

    Private Sub btnCityHelp_Click(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Button1.KeyUp
        If dtbCity.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCityHelp = True
            bolTransHelp = False
            bolReferenceCustomerHelp = False
            boItemPerHelp = False
            bolCompanyHelp = False

            SearchControl.dtTable = dtbCity
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"
            lblInstructions.Text = "Press F7 To Add New City"

        Else
            Call MsgBox("No Records Found for City...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim tra As New frmAgent
        tra.Show()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim tra As New frmTransport
        tra.Show()
    End Sub

#Region " Import Excel "

    Private Sub btnImport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImport.Click

        Using dlg As New OpenFileDialog
            dlg.Filter = "Excel Files|*.xlsx;*.xls"
            dlg.Title = "Select Customer Excel File"
            If dlg.ShowDialog() <> Windows.Forms.DialogResult.OK Then Exit Sub

            Try
                Me.Cursor = Cursors.WaitCursor
                Dim dtbExcel As DataTable = ReadExcelFile(dlg.FileName)
                ImportCustomers(dtbExcel)
            Catch ex As Exception
                MessageBox.Show("Import Failed: " & ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                Me.Cursor = Cursors.Default
            End Try
        End Using

    End Sub

    Private Function ReadExcelFile(ByVal strFilePath As String) As DataTable

        Dim strExtendedProps As String = If(Path.GetExtension(strFilePath).ToLower() = ".xls", "Excel 8.0", "Excel 12.0 Xml")
        Dim builder As New OleDbConnectionStringBuilder()
        builder.Provider = "Microsoft.ACE.OLEDB.12.0"
        builder.DataSource = strFilePath
        ' IMEX=1 reads mixed columns (e.g. MobileNo, GSTNo) as text
        builder("Extended Properties") = strExtendedProps & ";HDR=YES;IMEX=1"

        Dim dtbExcel As New DataTable

        Using con As New OleDbConnection(builder.ConnectionString)
            con.Open()

            Dim dtbSheets As DataTable = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
            Dim strSheetName As String = ""
            For Each drSheet As DataRow In dtbSheets.Rows
                Dim strName As String = drSheet("TABLE_NAME").ToString()
                If strName.EndsWith("$") OrElse strName.EndsWith("$'") Then
                    strSheetName = strName
                    Exit For
                End If
            Next

            If strSheetName = "" Then
                Throw New Exception("No sheet found in the Excel file.")
            End If

            Using cmd As New OleDbCommand("SELECT * FROM [" & strSheetName.Replace("]", "") & "]", con)
                Using da As New OleDbDataAdapter(cmd)
                    da.Fill(dtbExcel)
                End Using
            End Using
        End Using

        Dim arrRequired() As String = {"Name", "Address1", "Address2", "MobileNo", "GSTNo"}
        For Each strCol As String In arrRequired
            If Not dtbExcel.Columns.Contains(strCol) Then
                Throw New Exception("Column '" & strCol & "' not found in Excel. Required columns: Name, Address1, Address2, MobileNo, GSTNo")
            End If
        Next

        Return dtbExcel

    End Function

    Private Sub ImportCustomers(ByVal dtbExcel As DataTable)

        Dim intInserted As Integer = 0
        Dim intUpdated As Integer = 0
        Dim intSkipped As Integer = 0
        Dim sbErrors As New System.Text.StringBuilder
        Dim objDBError As DBError

        ' Existing customers keyed by Name (case-insensitive) for the current company
        Dim dicExisting As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Dim dtbExisting As DataTable = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
        For Each drExisting As DataRow In dtbExisting.Rows
            Dim strKey As String = drExisting("CustomerName").ToString().Trim()
            If strKey <> "" AndAlso Not dicExisting.ContainsKey(strKey) Then
                dicExisting.Add(strKey, CInt(drExisting("CustomerCode")))
            End If
        Next

        For intRow As Integer = 0 To dtbExcel.Rows.Count - 1
            Dim dr As DataRow = dtbExcel.Rows(intRow)
            Dim strName As String = dr("Name").ToString().Trim()

            If strName = "" Then
                intSkipped += 1
                Continue For
            End If

            Try
                Dim ent As Entities.Customer
                Dim bolExists As Boolean = dicExisting.ContainsKey(strName)

                If bolExists Then
                    ent = oData.SelectSingleRecord(dicExisting(strName))
                    ent.Code = dicExisting(strName)
                Else
                    ent = New Entities.Customer
                    With ent
                        .CustomerGroupCode = 0
                        .CityCode = 0
                        .PinCode = ""
                        .PhoneNo = ""
                        .EmailID = ""
                        .WebSite = ""
                        .CSTNo = ""
                        .InterestRate = 0
                        .RefCustomerCode = 0
                        .BirthDate = "1900-01-01"
                        .AnniversaryDate = "1900-01-01"
                        .PANNo = ""
                        .CreditDays = 0
                        .CreditLimit = 0
                        .ReceiptMode = ObjInfoCtl.DebtorsReceiptMode
                        .CustomerID = Format(CInt(oData.SelectMaxCustomerID(ObjInfoCtl.CompanyCode)), CustomerIDFormat)
                        .ContactPerson = strName
                        .CompanyCode = ObjInfoCtl.CompanyCode
                        .AgentCode = 0
                    End With
                End If

                With ent
                    .Name = strName
                    .Address1 = dr("Address1").ToString().Trim()
                    .Address2 = dr("Address2").ToString().Trim()
                    .MobileNo = dr("MobileNo").ToString().Trim()
                    .GSTNo = dr("GSTNo").ToString().Trim()
                End With

                If bolExists Then
                    objDBError = oData.UpdateRecord(ent)
                Else
                    objDBError = oData.InsertRecord(ent)
                End If

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    sbErrors.AppendLine("Row " & (intRow + 2) & " (" & strName & "): " & objDBError.ErrorDesc)
                ElseIf bolExists Then
                    intUpdated += 1
                Else
                    intInserted += 1
                    ' Duplicate names later in the same file will update this new record
                    dicExisting(strName) = objDBError.ReturnCode
                End If

            Catch ex As Exception
                sbErrors.AppendLine("Row " & (intRow + 2) & " (" & strName & "): " & ex.Message)
            End Try
        Next

        ObjInfoCtl.dtbCustomerHelp = oData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
        dtbRefCustomer = ObjInfoCtl.dtbCustomerHelp
        Call GetMaxCustomerID()
        If TabControlMain.SelectedIndex = 1 Then
            Call LoadDataInGrid()
        End If

        Dim strMsg As String = "Import Completed." & vbNewLine & _
                               "Inserted : " & intInserted & vbNewLine & _
                               "Updated  : " & intUpdated & vbNewLine & _
                               "Skipped (blank name) : " & intSkipped
        If sbErrors.Length > 0 Then
            strMsg &= vbNewLine & vbNewLine & "Errors:" & vbNewLine & sbErrors.ToString()
        End If

        MessageBox.Show(strMsg, Me.Text, MessageBoxButtons.OK, If(sbErrors.Length > 0, MessageBoxIcon.Warning, MessageBoxIcon.Information))

    End Sub

#End Region

End Class