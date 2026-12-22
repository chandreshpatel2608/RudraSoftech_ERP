#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmUser

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_EMPLOYEE_CODE As Byte = 0
    Const GRID_COLUMN_EMPLOYEE_NAME As Byte = 1
    Const GRID_COLUMN_EMPLOYEE_NAMEGUJARATI As Byte = 2
    
#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.User
    Dim oEnt As New Entities.User
    Dim dtbUser As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim dtMenuCurrent As New DataTable

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City
    Dim oDashBoardData As New Business.DashBoard
    Dim oDashBoardEnt As New Entities.DashBoard

    Dim dtbCity As New DataTable
    Dim dtbDashBoard As New DataTable

    'Help Constants
    Dim bolCityHelp As Boolean = False
    Dim bolTopLeftDashBoardHelp As Boolean = False
    Dim bolTopRightDashBoardHelp As Boolean = False
    Dim bolBottomLeftDashBoardHelp As Boolean = False
    Dim bolBottomRightDashBoardHelp As Boolean = False

    Dim myDataView As DataView
    Dim bolPanelHideByEscape As Boolean = False
#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbCity = oCityData.SelectAllCityHelp()

            If ObjInfoCtl.DashBoardActivated = CONST_YES Then
                dtbDashBoard = oDashBoardData.SelectAllDashBoardHelp()
                pnlDashBoard.Visible = True
            End If

            Call ResetControls()
            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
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

            .chkAllowBackDatedEntry.Checked = True
            .txtName.Text = ""

            .txtCity.Text = ""
            .txtCity.Tag = 0

            .txtTopLeftDashBoard.Text = ""
            .txtTopLeftDashBoard.Tag = 0

            .txtTopRightDashBoard.Text = ""
            .txtTopRightDashBoard.Tag = 0

            .txtBottomLeftDashBoard.Text = ""
            .txtBottomLeftDashBoard.Tag = 0

            .txtBottomRightDashBoard.Text = ""
            .txtBottomRightDashBoard.Tag = 0

            .txtLoginID.Text = ""
            .txtPassword.Text = ""

            .txtAddress1.Text = ""

            .txtAddress2.Text = ""

            .txtPinCode.Text = ""

            .txtPhoneNo.Text = ""
            .txtMobileNo.Text = ""

            .txtPhoneNo2.Text = ""
            .txtMobileNo2.Text = ""
            .cmbUserType.SelectedIndex = 0

            .chkLoginActive.Checked = True

            Call BindMenuList()

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtName.Focus()
            .txtName.Select()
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

            With Me

                intSelectedCode = oEnt.Code

                .txtName.Text = oEnt.Name
                .chkAllowBackDatedEntry.Checked = IIf(oEnt.AllowBackDatedEntry = 0, False, True)
                .txtLoginID.Text = oEnt.LoginID
                .txtPassword.Text = oEnt.Password
                .txtAddress1.Text = oEnt.Address1
                .txtAddress2.Text = oEnt.Address2
                .txtCity.Tag = oEnt.CityCode
                .txtTopLeftDashBoard.Tag = oEnt.TopLeftDashBoardCode
                .txtTopRightDashBoard.Tag = oEnt.TopRightDashBoardCode
                .txtBottomLeftDashBoard.Tag = oEnt.BottomLeftDashBoardCode
                .txtBottomRightDashBoard.Tag = oEnt.BottomRightDashBoardCode

                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)
                If oCityEnt IsNot Nothing Then
                    .txtCity.Text = oCityEnt.Name
                Else
                    .txtCity.Text = ""
                End If

                oDashBoardEnt = oDashBoardData.SelectSingleRecord(oEnt.TopLeftDashBoardCode)
                If oDashBoardEnt IsNot Nothing Then
                    .txtTopLeftDashBoard.Text = oDashBoardEnt.Name
                Else
                    .txtTopLeftDashBoard.Text = ""
                End If

                oDashBoardEnt = oDashBoardData.SelectSingleRecord(oEnt.TopRightDashBoardCode)
                If oDashBoardEnt IsNot Nothing Then
                    .txtTopRightDashBoard.Text = oDashBoardEnt.Name
                Else
                    .txtTopRightDashBoard.Text = ""
                End If

                oDashBoardEnt = oDashBoardData.SelectSingleRecord(oEnt.BottomLeftDashBoardCode)
                If oDashBoardEnt IsNot Nothing Then
                    .txtBottomLeftDashBoard.Text = oDashBoardEnt.Name
                Else
                    .txtBottomLeftDashBoard.Text = ""
                End If

                oDashBoardEnt = oDashBoardData.SelectSingleRecord(oEnt.BottomRightDashBoardCode)
                If oDashBoardEnt IsNot Nothing Then
                    .txtBottomRightDashBoard.Text = oDashBoardEnt.Name
                Else
                    .txtBottomRightDashBoard.Text = ""
                End If

                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo
                .cmbUserType.SelectedIndex = oEnt.UserType
                .chkLoginActive.Checked = IIf(oEnt.LoginActive = CONST_YES, True, False)

                'If ObjInfoCtl.UserType = CONST_USERTYPE_ADMIN Then
                '    cmbUserType.Enabled = True
                'Else
                '    cmbUserType.Enabled = False
                'End If

                Call BindMenuList()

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


                With oEnt

                    .Name = Me.txtName.Text


                    .LoginID = Me.txtLoginID.Text
                    .Password = Me.txtPassword.Text

                    .Address1 = Me.txtAddress1.Text


                    .Address2 = Me.txtAddress2.Text


                    .CityCode = Me.txtCity.Tag
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo.Text
                    .MobileNo = Me.txtMobileNo.Text

                    .TopLeftDashBoardCode = Me.txtTopLeftDashBoard.Tag
                    .TopRightDashBoardCode = Me.txtTopRightDashBoard.Tag
                    .BottomLeftDashBoardCode = Me.txtBottomLeftDashBoard.Tag
                    .BottomRightDashBoardCode = Me.txtBottomRightDashBoard.Tag

                    .UserType = Me.cmbUserType.SelectedIndex
                    .LoginActive = IIf(Me.chkLoginActive.Checked, CONST_YES, CONST_NO)
                    .AllowBackDatedEntry = IIf(chkAllowBackDatedEntry.Checked, 1, 0)
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        intSelectedCode = objDBError.ReturnCode
                        SaveMenuSetting()
                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        Call ResetControls()

                    End If

                Else

                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(oEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else

                        SaveMenuSetting()




                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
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


    Private Sub SaveMenuSetting()

        Dim strMenuID As String = String.Empty
        For i As Integer = 0 To tvMenu.Nodes.Count - 1
            If tvMenu.Nodes(i).Checked And tvMenu.Nodes(i).Nodes.Count = 0 Then
                strMenuID &= tvMenu.Nodes(i).Tag & ","
            End If
            SetMenuString(tvMenu.Nodes(i), strMenuID)
        Next
        Dim oData As New Business.Menu
        Dim oEnt As New Entities.Menu
        oData.InsertUserMenuRecords(intSelectedCode, strMenuID)

        For i As Integer = 0 To dtMenuCurrent.Rows.Count - 1
            With dtMenuCurrent
                oData.UpdateUserMenuRecord(.Rows(i).Item("intMenuId"), intSelectedCode, .Rows(i).Item("blnAdd"), .Rows(i).Item("blnView"), .Rows(i).Item("blnDelete"), .Rows(i).Item("blnEdit"), False)
            End With
        Next
    End Sub

    Private Sub SetMenuString(ByVal node As TreeNode, ByRef strMenuID As String)
        If node.Checked And node.Nodes.Count = 0 Then
            strMenuID &= node.Tag & ","
        End If
        For i As Integer = 0 To node.Nodes.Count - 1
            SetMenuString(node.Nodes(i), strMenuID)
        Next
    End Sub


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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_EMPLOYEE_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_EMPLOYEE_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_EMPLOYEE_NAME, dgSearch.CurrentRow.Index).Value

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

#Region " Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        ' platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
        TabControlMain.SelectTab(1)
        'SetToolBarButton(frmMode.Search)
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
            MsgBox("There are required fields in the Employee!", MsgBoxStyle.Exclamation, Me.Text)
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
            dtbUser = New DataTable
            dtbUser = oData.SelectAllRecord()

            myDataView = New DataView(dtbUser)

            dgSearch.Columns(GRID_COLUMN_EMPLOYEE_CODE).DataPropertyName = dtbUser.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_EMPLOYEE_NAME).DataPropertyName = dtbUser.Columns("Name").ToString

            dgSearch.DataSource = myDataView

            ' SetToolBarButton(frmMode.Search)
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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_EMPLOYEE_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick

        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_EMPLOYEE_CODE, e.RowIndex).Value)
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

    Private Sub BindMenuList()

        tvMenu.Nodes.Clear()

        Dim oData As New Business.Menu
        Dim oEnt As New Entities.Menu

        dtMenuCurrent = oData.SelectByUserCode(intSelectedCode)

        Dim dtMenu As DataTable = oData.SelectAllRecord()
        Dim drMenu() As DataRow = dtMenu.Select("fkMenuID=0")
        Dim itm As TreeNode
        If drMenu.Length > 0 Then
            For i As Integer = 0 To drMenu.Length - 1
                itm = New TreeNode
                itm.Text = drMenu(i).Item("strMenuText").ToString().Replace("&", "")
                itm.Tag = drMenu(i).Item("intMenuID")
                If intSelectedCode = 0 Then
                    itm.Checked = True
                Else
                    SetMenu(itm)
                End If


                BindChildMenuItem(itm, drMenu(i).Item("intMenuID"), dtMenu)
                tvMenu.Nodes.Add(itm)
            Next
        End If

    End Sub

    Private Sub SetMenu(ByRef itm As TreeNode)
        Dim dr As DataRow() = dtMenuCurrent.Select("intMenuID = " & itm.Tag)
        If dr.Length > 0 Then
            itm.Checked = True
        End If
    End Sub

    Private Sub BindChildMenuItem(ByVal itm As TreeNode, ByVal fkMenuId As Integer, ByVal dtMenu As DataTable)
        Dim drMenu() As DataRow = dtMenu.Select("fkMenuID=" & fkMenuId)
        Dim subItm As TreeNode
        If drMenu.Length > 0 Then
            For i As Integer = 0 To drMenu.Length - 1
                subItm = New TreeNode
                subItm.Text = drMenu(i).Item("strMenuText").ToString().Replace("&", "")
                subItm.Tag = drMenu(i).Item("intMenuID")
                If intSelectedCode = 0 Then
                    subItm.Checked = True
                Else
                    SetMenu(subItm)
                End If
                BindChildMenuItem(subItm, drMenu(i).Item("intMenuID"), dtMenu)
                itm.Nodes.Add(subItm)
            Next
        End If
    End Sub

    Private Sub SetNode(ByVal node As TreeNode, ByVal val As Boolean)
        For Each nd As TreeNode In node.Nodes
            nd.Checked = val
            SetNode(nd, nd.Checked)
        Next
    End Sub

    Private Sub tvMenu_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'pnlRights.Visible = False
        'If Not IsNothing(tvMenu.SelectedNode) Then
        '    If tvMenu.SelectedNode.Checked And tvMenu.SelectedNode.Nodes.Count = 0 Then
        '        Dim dr As DataRow() = dtMenuCurrent.Select("intMenuID = " & tvMenu.SelectedNode.Tag)
        '        If dr.Length > 0 Then
        '            pnlRights.Visible = True
        '            chkAdd.Checked = Convert.ToBoolean(dr(0)("blnAdd"))
        '            chkEdit.Checked = Convert.ToBoolean(dr(0)("blnEdit"))
        '            chkDelete.Checked = Convert.ToBoolean(dr(0)("blnDelete"))
        '            chkView.Checked = Convert.ToBoolean(dr(0)("blnView"))
        '        Else
        '            pnlRights.Visible = True
        '            chkAdd.Checked = True
        '            chkEdit.Checked = True
        '            chkDelete.Checked = True
        '            chkView.Checked = True
        '        End If
        '    Else
        '        MessageBox.Show("Please first select the menu.")
        '    End If

        'End If
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Not IsNothing(tvMenu.SelectedNode) Then
            If tvMenu.SelectedNode.Checked AndAlso tvMenu.SelectedNode.Nodes.Count = 0 Then
                Dim oData As New Business.Menu
                oData.UpdateUserMenuRecord(tvMenu.SelectedNode.Tag, intSelectedCode, chkAdd.Checked, chkView.Checked, chkDelete.Checked, chkEdit.Checked)
                dtMenuCurrent = oData.SelectByUserCode(intSelectedCode)
            End If
        End If
    End Sub

#Region " Help Button Click "

    Private Sub btnCityHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


        If dtbCity.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = True
            bolTopLeftDashBoardHelp = False
            bolTopRightDashBoardHelp = False
            bolBottomLeftDashBoardHelp = False
            bolBottomRightDashBoardHelp = False

            SearchControl.dtTable = dtbCity
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"

        Else
            Call MsgBox("No Records Found for City...!!!")
            Exit Sub

        End If

    End Sub
    Private Sub txtCity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCity.KeyUp
        Call ValidateData()

        If e.KeyCode <> Keys.Tab And txtCity.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = True
            bolTopLeftDashBoardHelp = False
            bolTopRightDashBoardHelp = False
            bolBottomLeftDashBoardHelp = False
            bolBottomRightDashBoardHelp = False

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


    Private Sub btnTopLeftDashBoardHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbDashBoard.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTopLeftDashBoardHelp = True
            bolTopRightDashBoardHelp = False
            bolBottomLeftDashBoardHelp = False
            bolBottomRightDashBoardHelp = False

            SearchControl.dtTable = dtbDashBoard
            SearchControl.HelpField = "DashBoardName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "DashBoard Help"

        Else
            Call MsgBox("No Records Found for DashBoard...!!!")
            Exit Sub

        End If
    End Sub
    Private Sub txtTopLeftDashBoard_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTopLeftDashBoard.KeyUp

        If e.KeyCode <> Keys.Tab And txtTopLeftDashBoard.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTopLeftDashBoardHelp = True
            bolTopRightDashBoardHelp = False
            bolBottomLeftDashBoardHelp = False
            bolBottomRightDashBoardHelp = False

            SearchControl.dtTable = dtbDashBoard
            SearchControl.HelpField = "DashBoardName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtTopLeftDashBoard.Text

            SearchControl.txtSearch.Focus()
            'txtBottomLeftDashBoard.Focus()

            lblHelpName.Text = "DashBoard Help"
            lblInstructions.Text = ""

        End If

    End Sub

    Private Sub btnTopRightDashBoardHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbDashBoard.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTopLeftDashBoardHelp = False
            bolTopRightDashBoardHelp = True
            bolBottomLeftDashBoardHelp = False
            bolBottomRightDashBoardHelp = False

            SearchControl.dtTable = dtbDashBoard
            SearchControl.HelpField = "DashBoardName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "DashBoard Help"

        Else
            Call MsgBox("No Records Found for DashBoard...!!!")
            Exit Sub

        End If
    End Sub
    Private Sub txtTopRightDashBoard_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTopRightDashBoard.KeyUp

        If e.KeyCode <> Keys.Tab And txtTopRightDashBoard.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTopLeftDashBoardHelp = False
            bolTopRightDashBoardHelp = True
            bolBottomLeftDashBoardHelp = False
            bolBottomRightDashBoardHelp = False

            SearchControl.dtTable = dtbDashBoard
            SearchControl.HelpField = "DashBoardName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtTopRightDashBoard.Text

            SearchControl.txtSearch.Focus()
            'txtBottomRightDashBoard.Focus()
            lblHelpName.Text = "DashBoard Help"
            lblInstructions.Text = ""

        End If

    End Sub

    Private Sub btnBottomLeftDashBoardHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If dtbDashBoard.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTopLeftDashBoardHelp = False
            bolTopRightDashBoardHelp = False
            bolBottomLeftDashBoardHelp = True
            bolBottomRightDashBoardHelp = False

            SearchControl.dtTable = dtbDashBoard
            SearchControl.HelpField = "DashBoardName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "DashBoard Help"

        Else
            Call MsgBox("No Records Found for DashBoard...!!!")
            Exit Sub

        End If
    End Sub
    Private Sub txtBottomLeftDashBoard_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBottomLeftDashBoard.KeyUp

        If e.KeyCode <> Keys.Tab And txtBottomLeftDashBoard.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTopLeftDashBoardHelp = False
            bolTopRightDashBoardHelp = False
            bolBottomLeftDashBoardHelp = True
            bolBottomRightDashBoardHelp = False

            SearchControl.dtTable = dtbDashBoard
            SearchControl.HelpField = "DashBoardName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtBottomLeftDashBoard.Text

            SearchControl.txtSearch.Focus()
            'txtTopRightDashBoard.Focus()
            lblHelpName.Text = "DashBoard Help"
            lblInstructions.Text = ""

        End If

    End Sub

    Private Sub btnBottomRightDashBoardHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbDashBoard.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTopLeftDashBoardHelp = False
            bolTopRightDashBoardHelp = False
            bolBottomLeftDashBoardHelp = False
            bolBottomRightDashBoardHelp = True

            SearchControl.dtTable = dtbDashBoard
            SearchControl.HelpField = "DashBoardName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "DashBoard Help"

        Else
            Call MsgBox("No Records Found for DashBoard...!!!")
            Exit Sub

        End If

    End Sub
    Private Sub txtBottomRightDashBoard_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBottomRightDashBoard.KeyUp

        If e.KeyCode <> Keys.Tab And txtBottomRightDashBoard.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolTopLeftDashBoardHelp = False
            bolTopRightDashBoardHelp = False
            bolBottomLeftDashBoardHelp = False
            bolBottomRightDashBoardHelp = True

            SearchControl.dtTable = dtbDashBoard
            SearchControl.HelpField = "DashBoardName"
            SearchControl.LoadDataTableData = True

            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtBottomRightDashBoard.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "DashBoard Help"
            'lblInstructions.Text = "Press F7 To Add New City"

        End If

    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolCityHelp Then
            txtCity.Tag = 0
            txtCity.Text = ""
            'btnCityHelp.Focus()
            txtCity.Focus()
        ElseIf bolTopLeftDashBoardHelp Then
            txtTopLeftDashBoard.Tag = 0
            txtTopLeftDashBoard.Text = ""
            'btnTopLeftDashBoardHelp.Focus()
            txtTopLeftDashBoard.Focus()
        ElseIf bolTopRightDashBoardHelp Then
            txtTopRightDashBoard.Tag = 0
            txtTopRightDashBoard.Text = ""
            'btnTopLeftDashBoardHelp.Focus()
            txtTopRightDashBoard.Focus()
        ElseIf bolBottomLeftDashBoardHelp Then
            txtBottomLeftDashBoard.Tag = 0
            txtBottomLeftDashBoard.Text = ""
            'btnBottomLeftDashBoardHelp.Focus()
            txtBottomLeftDashBoard.Focus()
        ElseIf bolBottomRightDashBoardHelp Then
            txtBottomRightDashBoard.Tag = 0
            txtBottomRightDashBoard.Text = ""
            'btnBottomRightDashBoardHelp.Focus()
            txtBottomRightDashBoard.Focus()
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

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
            txtPhoneNo.Focus()

        ElseIf bolTopLeftDashBoardHelp Then
            txtTopLeftDashBoard.Tag = r(0)
            txtTopLeftDashBoard.Text = r(1)
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
            'btnTopRightDashBoardHelp.Focus()
            txtTopRightDashBoard.Focus()
        ElseIf bolTopRightDashBoardHelp Then
            txtTopRightDashBoard.Tag = r(0)
            txtTopRightDashBoard.Text = r(1)
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
            ' btnBottomLeftDashBoardHelp.Focus()
            txtBottomLeftDashBoard.Focus()
        ElseIf bolBottomLeftDashBoardHelp Then
            txtBottomLeftDashBoard.Tag = r(0)
            txtBottomLeftDashBoard.Text = r(1)
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
            'btnBottomRightDashBoardHelp.Focus()
            txtBottomRightDashBoard.Focus()
        ElseIf bolBottomRightDashBoardHelp Then
            txtBottomRightDashBoard.Tag = r(0)
            txtBottomRightDashBoard.Text = r(1)
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
            btnSave.Focus()
        End If

    End Sub

#End Region
    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged

        If bolPanelHideByEscape Then

            If bolCityHelp Then
                txtCity.Tag = 0
                txtCity.Text = ""
                'btnCityHelp.Focus()
                txtCity.Focus()
            ElseIf bolTopLeftDashBoardHelp Then
                txtTopLeftDashBoard.Tag = 0
                txtTopLeftDashBoard.Text = ""
                'btnTopLeftDashBoardHelp.Focus()
                txtTopLeftDashBoard.Focus()
            ElseIf bolTopRightDashBoardHelp Then
                txtTopRightDashBoard.Tag = 0
                txtTopRightDashBoard.Text = ""
                'btnTopLeftDashBoardHelp.Focus()
                txtTopRightDashBoard.Focus()
            ElseIf bolBottomLeftDashBoardHelp Then
                txtBottomLeftDashBoard.Tag = 0
                txtBottomLeftDashBoard.Text = ""
                'btnBottomLeftDashBoardHelp.Focus()
                txtBottomLeftDashBoard.Focus()
            ElseIf bolBottomRightDashBoardHelp Then
                txtBottomRightDashBoard.Tag = 0
                txtBottomRightDashBoard.Text = ""
                'btnBottomRightDashBoardHelp.Focus()
                txtBottomRightDashBoard.Focus()
            End If

            Exit Sub
        End If

    End Sub


#Region " TreeView Nodes Check UnCheck "

    ' Updates all child tree nodes recursively.
    Private Sub CheckAllChildNodes(ByVal treeNode As TreeNode, ByVal nodeChecked As Boolean)
        Dim node As TreeNode
        For Each node In treeNode.Nodes
            node.Checked = nodeChecked
            If node.Nodes.Count > 0 Then
                ' If the current node has child nodes, call the CheckAllChildsNodes method recursively.
                Me.CheckAllChildNodes(node, nodeChecked)
            End If
        Next node
    End Sub

    ' NOTE   This code can be added to the BeforeCheck event handler instead of the AfterCheck event.
    ' After a tree node's Checked property is changed, all its child nodes are updated to the same value.
    Private Sub node_AfterCheck(ByVal sender As Object, ByVal e As TreeViewEventArgs) Handles tvMenu.AfterCheck
        ' The code only executes if the user caused the checked state to change.
        If e.Action <> TreeViewAction.Unknown Then
            If e.Node.Nodes.Count > 0 Then
                ' Calls the CheckAllChildNodes method, passing in the current 
                ' Checked value of the TreeNode whose checked state changed. 
                Me.CheckAllChildNodes(e.Node, e.Node.Checked)
            End If
        End If
    End Sub

#End Region



End Class