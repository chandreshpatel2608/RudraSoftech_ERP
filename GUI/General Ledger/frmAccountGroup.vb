#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmAccountGroup

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_SEARCH_CODE As Byte = 0
    Const GRID_COLUMN_SEARCH_NAME As Byte = 1
    Const GRID_COLUMN_SEARCH_UNDERGROUP As Byte = 2
    Const GRID_COLUMN_SEARCH_CHARTTYPE As Byte = 3
    Const GRID_COLUMN_SEARCH_CHARTTYPENAME As Byte = 4

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.AccountGroup
    Dim oEnt As New Entities.AccountGroup

    Dim dtbSearch As DataTable

    Dim oUnderGroupData As New Business.AccountGroup
    Dim oUnderGroupEnt As New Entities.AccountGroup
    Dim dtbUnderGroup As DataTable
    Dim dtbChartType As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim bolUnderGroupHelp As Boolean = False
    Dim bolChartTypeHelp As Boolean = False

    Dim myDataView As DataView

#End Region

#Region " Form_Load "

    Private Sub frmBrand_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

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
            dtbChartType = oUnderGroupData.SelectChartTypeData()
            Call ResetControls()

            SetToolBarButton(frmMode.Add)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()
        With Me
            .txtName.Text = ""
            .txtUnderGroup.Tag = 0
            .txtUnderGroup.Text = ""
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtName.Focus()
            .txtName.Select()

            dtbUnderGroup = oUnderGroupData.SelectAllRecord()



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

                .txtName.Text = oEnt.Name
                .txtUnderGroup.Tag = oEnt.UnderGroupCode

                oUnderGroupEnt = oUnderGroupData.SelectSingleRecord(oEnt.UnderGroupCode)
                If oUnderGroupEnt IsNot Nothing Then
                    .txtUnderGroup.Text = oUnderGroupEnt.Name
                Else
                    oUnderGroupEnt = New Entities.AccountGroup
                    .txtUnderGroup.Text = ""
                End If

                .txtChartType.Tag = oEnt.ChartType
                oUnderGroupEnt = oUnderGroupData.SelectSingleRecord(oEnt.ChartType)
                If oUnderGroupEnt IsNot Nothing Then
                    .txtChartType.Text = oUnderGroupEnt.Name
                Else
                    .txtChartType.Text = ""
                End If


            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            With oEnt
                .Name = Trim(Me.txtName.Text)
                .UnderGroupCode = txtUnderGroup.Tag
                .IsFixedGroup = CONST_NO
                .ChartType = txtChartType.Tag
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
            dtbSearch = New DataTable
            dtbSearch = oData.SelectAllRecord()

            myDataView = New DataView(dtbSearch)

            dgSearch.Columns(GRID_COLUMN_SEARCH_CODE).DataPropertyName = dtbSearch.Columns("AccountGroupCode").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_NAME).DataPropertyName = dtbSearch.Columns("AccountGroupName").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_UNDERGROUP).DataPropertyName = dtbSearch.Columns("UnderGroup").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_CHARTTYPE).DataPropertyName = dtbSearch.Columns("ChartType").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_CHARTTYPENAME).DataPropertyName = dtbSearch.Columns("ChartTypeName").ToString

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

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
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

#Region " Search Textbox Event "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged

        myDataView.RowFilter = "AccountGroupName Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView

    End Sub

    Private Sub txtSearchUnderGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchUnderGroup.TextChanged

        myDataView.RowFilter = "UnderGroup Like '%" & txtSearchUnderGroup.Text & "%'"
        dgSearch.DataSource = myDataView

    End Sub

#End Region

    Private Sub txtUnderGroup_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtUnderGroup.KeyUp
        If e.KeyCode <> Keys.Tab And txtUnderGroup.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolUnderGroupHelp = True
            bolChartTypeHelp = False

            SearchGrid.dtTable = dtbUnderGroup
            SearchGrid.HelpField = "AccountGroupName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtUnderGroup.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Under Group Help"
        End If
    End Sub

    Private Sub txtChartType_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtChartType.KeyUp
        If e.KeyCode <> Keys.Tab And txtChartType.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolUnderGroupHelp = False
            bolChartTypeHelp = True

            SearchGrid.dtTable = dtbChartType
            SearchGrid.HelpField = "AccountGroupName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtChartType.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Chart Type Help"
        End If
    End Sub



    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click
        Try
            If bolUnderGroupHelp Then
                txtUnderGroup.Tag = r(0)
                txtUnderGroup.Text = r(1)

                txtChartType.Tag = r(3)
                txtChartType.Text = r(4)

                If txtChartType.Tag = 0 Then
                    txtChartType.Focus()
                Else
                    btnSave.Focus()
                End If
            End If


            If bolChartTypeHelp Then
                txtChartType.Tag = r(0)
                txtChartType.Text = r(1)

                btnSave.Focus()
            End If


            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

            ' HeaderToolBar.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        txtUnderGroup.Focus()
    End Sub

    
End Class