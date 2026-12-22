#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmStockPoint

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_SEARCH_CODE As Byte = 0
    Const GRID_COLUMN_SEARCH_NAME As Byte = 1

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.StockPoint
    Dim oEnt As New Entities.StockPoint
    Dim dtbSearch As New DataTable

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim bolCityHelp As Boolean = False
    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim myDataView As DataView

    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim bolPanelHideByEscape As Boolean = False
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

            If bolCityHelp Then
                frmMaster = New frmCity
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
                    SearchControl.HelpField = "CityName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Text = ""
                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "City Help"
                End If
            End If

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
            .txtAddress1.Text = ""
            .txtAddress2.Text = ""
            .txtCity.Tag = 0
            .txtCity.Text = ""
            .txtPinCode.Text = ""
            .txtPhoneNo.Text = ""
            .txtMobileNo.Text = ""
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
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


                .txtName.Text = oEnt.Name
                .txtAddress1.Text = oEnt.Address1
                .txtAddress2.Text = oEnt.Address2
                .txtCity.Tag = oEnt.CityCode
                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)


                If oCityEnt IsNot Nothing Then
                    .txtCity.Text = oCityEnt.Name
                Else
                    .txtCity.Text = ""
                    oCityEnt = New Entities.City
                End If

                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo
                .cmbCompany.SelectedValue = oEnt.CompanyCode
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

                    .Name = Me.txtName.Text
                    .Address1 = Me.txtAddress1.Text
                    .Address2 = Me.txtAddress2.Text
                    .CityCode = Me.txtCity.Tag
                    .PhoneNo = Me.txtPhoneNo.Text
                    .MobileNo = Me.txtMobileNo.Text
                    .PinCode = Me.txtPinCode.Text
                    .UserCode = ObjInfoCtl.UserCode
                    .CompanyCode = cmbCompany.SelectedValue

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

        If txtName.Text = "" Then
            Call MsgBox("Please Enter Name..!", MsgBoxStyle.Information, Me.Text)
            txtName.Focus()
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
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_SEARCH_NAME, dgSearch.CurrentRow.Index).Value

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
            txtName.Focus()
            txtName.Select()
        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try
            dtbSearch = New DataTable
            dtbSearch = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbSearch)
            dgSearch.Columns(GRID_COLUMN_SEARCH_CODE).DataPropertyName = dtbSearch.Columns("StockPointCode").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_NAME).DataPropertyName = dtbSearch.Columns("StockPointName").ToString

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

    Private Sub dgSupplier_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        'manthan
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SEARCH_CODE, e.RowIndex).Value)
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

#Region " Exit Help Button Click "
    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        txtCity.Text = ""
        txtCity.Tag = 0
        txtCity.Focus()
    End Sub
#End Region

#Region " Search Control Grid Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Try

            txtCity.Tag = r(0)
            txtCity.Text = r(1)

            oCityEnt = oCityData.SelectSingleRecord(txtCity.Tag)

            If oCityEnt IsNot Nothing Then
                txtPinCode.Text = oCityEnt.PinCode
            Else
                txtPinCode.Text = ""
            End If

            lblInstructions.Text = ""
            bolCityHelp = False
            txtPinCode.Focus()

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " City textbox Keyup Event "

    Private Sub txtCity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCity.KeyUp
        If txtCity.Text <> "" And e.KeyCode <> Keys.Tab Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = True
            SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCity.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"
            lblInstructions.Text = "Press F7 To Add New Master"

        Else
            txtCity.Tag = 0
        End If

    End Sub

#End Region

#Region " Search Textbox Event "
    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged

        myDataView.RowFilter = "StockPointName Like '%" & txtSearchName.Text & "%'"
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