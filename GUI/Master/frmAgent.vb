#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmAgent

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_AGENT_CODE As Byte = 0
    Const GRID_COLUMN_AGENT_NAME As Byte = 1
    Const GRID_COLUMN_AGENT_CITY As Byte = 2
    

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Agent
    Dim oEnt As New Entities.Agent
    Dim dtbAgent As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim oCityData As New Business.City
    Dim OEntCity As New Entities.City
    Dim dtbCity As New DataTable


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

                dtbCity = oCityData.SelectAllCityHelp()

                SearchCityControl.dtTable = dtbCity
                SearchCityControl.HelpField = "CityName"
                SearchCityControl.LoadDataTableData = True
                SearchCityControl.SearchGridNew.Columns(0).Visible = False

                

                SearchCityControl.txtSearch.Focus()
                lblHelpName.Text = " City Help"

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
            dtbCity = oCityData.SelectAllCityHelp()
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
            .txtName.Text = ""

            .txtCity.Text = ""
            .txtCity.Tag = 0

            .txtAddress1.Text = ""
            .txtAddress2.Text = ""
            .txtPinCode.Text = ""

            .txtPhoneNo.Text = ""
            .txtMobileNo.Text = ""

            .txtEmailID.Text = ""

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtName.Focus()
            .txtName.Select()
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
        btnPrint.Enabled = True
        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False
            'btnAddSeparator.Enabled = False
            btnEdit.Enabled = False
            'btnEditSeparator.Enabled = False
            btnDelete.Enabled = False
            'btnDeleteSeparator.Enabled = False
            btnPrint.Enabled = False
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

                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo

                .txtEmailID.Text = oEnt.EmailID
                .cmbCompany.SelectedValue = oEnt.CompanyCode
                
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

        If txtName.Text.ToString.Trim = "" Then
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

                    .Name = Me.txtName.Text

                    .Address1 = Me.txtAddress1.Text

                    .Address2 = Me.txtAddress2.Text

                    .CityCode = Me.txtCity.Tag

                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo.Text

                    .MobileNo = Me.txtMobileNo.Text

                    .EmailID = Me.txtEmailID.Text
                    .CompanyCode = Me.cmbCompany.SelectedValue

                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Error : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AGENT_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AGENT_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_AGENT_NAME, dgSearch.CurrentRow.Index).Value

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
        '  platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()

        TabControlMain.SelectTab(1)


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
            MsgBox("There are required fields in the Agent!", MsgBoxStyle.Exclamation, Me.Text)
        End If

    End Sub
#End Region
#Region " Delete Click"
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim strSql As String
        Dim dtbPrintMasterData As New DataTable
        Dim oGetData As New Business.GetRecordSet
        Try
            strSql = "Select   mstAgent.Code as Code, " & _
                     "         mstAgent.Name as Name, " & _
                     "         mstAgent.Address1 As Address1, " & _
                     "         mstAgent.Address2 As Address2, " & _
                     "         mstAgent.CityCode As CityCode, " & _
                     "         ISnull(mstCity.Name,'') AS City, " & _
                     "         ISnull(mstState.Name,'')AS State, " & _
                     "         mstAgent.PinCode, " & _
                     "         mstAgent.PhoneNo, " & _
                     "         mstAgent.MobileNo, " & _
                     "         mstAgent.EmailID " & _
                     "From     mstAgent" & _
                     "         LEFT JOIN mstCity on mstAgent.CityCode = mstCity.Code" & _
                     "         LEFT JOIN mstState on mstCity.StateCode = mstState.Code" & _
                     " ORDER  BY  mstAgent.Code"


            dtbPrintMasterData = oGetData.OpenRecordSet(strSql)

            If dtbPrintMasterData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_MASTER_AGENT.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_AGENT.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_MASTER_AGENT.rdlc"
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

    'Private Sub cmbCity_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
    '    cmbCity.DroppedDown = True
    '    lblInstruction.Text = "Press F7 To Add City"
    'End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try

            dtbAgent = New DataTable
            dtbAgent = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbAgent)

            dgSearch.Columns(GRID_COLUMN_AGENT_CODE).DataPropertyName = dtbAgent.Columns("AgentCode").ToString
            dgSearch.Columns(GRID_COLUMN_AGENT_NAME).DataPropertyName = dtbAgent.Columns("AgentName").ToString
            dgSearch.Columns(GRID_COLUMN_AGENT_CITY).DataPropertyName = dtbAgent.Columns("City").ToString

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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AGENT_CODE, e.RowIndex).Value)
        End If
    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        'manthan
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_AGENT_CODE, e.RowIndex).Value)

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

    Private Sub tabSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
    End Sub


    Private Sub btnCityHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If dtbCity.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchCityControl.dtTable = dtbCity
            SearchCityControl.HelpField = "CityName"
            SearchCityControl.LoadDataTableData = True
            SearchCityControl.SearchGridNew.Columns(0).Visible = False

            SearchCityControl.txtSearch.Focus()
            lblHelpName.Text = " City Help"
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


            SearchCityControl.dtTable = dtbCity
            SearchCityControl.HelpField = "CityName"
            SearchCityControl.LoadDataTableData = True
            SearchCityControl.SearchGridNew.Columns(0).Visible = False

            SearchCityControl.txtSearch.Text = txtCity.Text

            SearchCityControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"
            lblInstructions.Text = "Press F7 To Add New City"

        End If
    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        lblInstructions.Text = ""
    End Sub

#Region " Search Control Grid Double Click "

    Private Sub SearchCityControl_grid_click(ByVal r() As String) Handles SearchCityControl.SearchGridNew_Click

        Try

            txtCity.Tag = r(0)
            txtCity.Text = r(1)

            OEntCity = oCityData.SelectSingleRecord(txtCity.Tag)

            If OEntCity IsNot Nothing Then
                txtPinCode.Text = OEntCity.PinCode
            Else
                txtPinCode.Text = ""
            End If

            lblInstructions.Text = ""
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

            txtPinCode.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            OEntCity = Nothing
        End Try
    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged

        myDataView.RowFilter = "AgentName Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView

    End Sub

    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged
        myDataView.RowFilter = "City Like '%" & txtSearchCity.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub


#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged


        If bolPanelHideByEscape Then


            txtCity.Text = ""
            txtCity.Tag = 0
            txtCity.Focus()
            Exit Sub

        End If

    End Sub
   
End Class
