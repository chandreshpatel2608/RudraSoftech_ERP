#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmProcessTemplate

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_SEARCH_CODE As Byte = 0
    Const GRID_COLUMN_SEARCH_NAME As Byte = 1

#End Region

#Region "Constant For Tax Grid "
    Const GRID_PROCESS_ROWSTATUS As Byte = 0
    Const GRID_PROCESS_CODE As Byte = 1
    Const GRID_PROCESS_HEADERCODE As Byte = 2
    Const GRID_PROCESS_PROCESSCODE As Byte = 3
    Const GRID_PROCESS_PROCESSNAME As Byte = 4
    Const GRID_PROCESS_SEQUENCE As Byte = 5
#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.ProcessTemplateHeader
    Dim oEnt As New Entities.ProcessTemplateHeader

    Dim oDetailData As New Business.ProcessTemplateDetail
    Dim oDetailEnt As New Entities.ProcessTemplateDetail

    Dim dtbSearchData As DataTable

    Dim oDataProcessTemplateDetail As New Business.ProcessTemplateDetail
    Dim oEntProcessTemplateDetail As New Entities.ProcessTemplateDetail
    Dim dtbProcessTemplateDetail As DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim dtbProcess As DataTable
    Dim oDataProcess As New Business.Process
    Dim oEntProcess As New Entities.Process

    Dim myDataView As DataView

    Dim intProcessDetailCode As Integer

    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

#End Region

#Region " Form_Load "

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
    End Sub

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
            dtbProcess = oDataProcess.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControls()
            Call ResetProcessDetail()


            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()

        With Me
            .txtName.Text = ""

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtName.Focus()
            .txtName.Select()
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            dgDetail.Rows.Clear()
            dgDetail.RowCount = 0

        End With
    End Sub


    Public Sub ResetProcessDetail()
        With Me
            .txtProcess.Text = ""
            .txtProcess.Tag = 0
        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Visible = True
        btnAddSeparator.Visible = True
        btnEdit.Visible = True
        btnEditSeparator.Visible = True
        btnSave.Visible = True
        btnSaveSeparator.Visible = True
        btnDelete.Visible = True
        btnDeleteSeparator.Visible = True
        btnCancel.Visible = True
        btnCancelSeparator.Visible = True
        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False
        ElseIf mode = frmMode.Search Then
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            'btnDelete.Visible = False
            'btnDeleteSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False
        ElseIf mode = frmMode.View Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False
        End If
    End Sub

#End Region


#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Dim intI As Integer

        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me

                .txtName.Text = oEnt.Name
                .cmbCompany.SelectedValue = oEnt.CompanyCode
                dtbProcessTemplateDetail = oDetailData.SelectAllRecords(oEnt.Code)

                dgDetail.RowCount = 0
                dgDetail.Rows.Clear()

                If dtbProcessTemplateDetail.Rows.Count > 0 Then
                    dgDetail.Rows.Add(dtbProcessTemplateDetail.Rows.Count)

                    For intI = 0 To dtbProcessTemplateDetail.Rows.Count - 1
                        dgDetail.Item(GRID_PROCESS_ROWSTATUS, intI).Value = 0
                        dgDetail.Item(GRID_PROCESS_CODE, intI).Value = dtbProcessTemplateDetail.Rows(intI)("Code")
                        dgDetail.Item(GRID_PROCESS_HEADERCODE, intI).Value = dtbProcessTemplateDetail.Rows(intI)("HeaderCode")
                        dgDetail.Item(GRID_PROCESS_PROCESSCODE, intI).Value = dtbProcessTemplateDetail.Rows(intI)("ProcessCode")
                        dgDetail.Item(GRID_PROCESS_PROCESSNAME, intI).Value = dtbProcessTemplateDetail.Rows(intI)("ProcessName")
                        dgDetail.Item(GRID_PROCESS_SEQUENCE, intI).Value = dtbProcessTemplateDetail.Rows(intI)("SequenceNo")
                    Next
               
                End If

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

        Return RetVal
    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim intLoop As Integer
        Dim btyRowStatus As Byte

        Try
            If ValidateData() Then


                With oEnt

                    .Name = Me.txtName.Text
                    .CompanyCode = cmbCompany.SelectedValue
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode

                        For intLoop = 0 To dgDetail.RowCount - 1
                            With oDetailEnt
                                .HeaderCode = intSelectedCode
                                .ProcessCode = dgDetail.Item(GRID_PROCESS_PROCESSCODE, intLoop).Value
                                .SequenceNo = dgDetail.Item(GRID_PROCESS_SEQUENCE, intLoop).Value
                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Process Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Function
                            End If
                        Next

                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        Call ResetProcessDetail()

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

                        For intLoop = 0 To dgDetail.RowCount - 1

                            btyRowStatus = dgDetail.Item(GRID_PROCESS_ROWSTATUS, intLoop).Value

                            Select Case btyRowStatus

                                Case GridRowStatus.Add

                                    With oDetailEnt
                                        .HeaderCode = intSelectedCode
                                        .ProcessCode = dgDetail.Item(GRID_PROCESS_PROCESSCODE, intLoop).Value
                                        .SequenceNo = dgDetail.Item(GRID_PROCESS_SEQUENCE, intLoop).Value
                                    End With

                                    objDBError = oDetailData.InsertRecord(oDetailEnt)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Process Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If

                                Case GridRowStatus.Delete

                                    objDBError = oDetailData.DeleteRecord(dgDetail.Item(GRID_PROCESS_CODE, intLoop).Value)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Process Detail Delete : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If

                                Case GridRowStatus.Ideal

                            End Select

                        Next

                      

                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        Call ResetProcessDetail()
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
                End If

            End If
        End If
    End Sub

#End Region

#Region "Cancel Click"


    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
        TabControlMain.SelectTab(1)
        SetToolBarButton(frmMode.Search)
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

            dtbSearchData = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            myDataView = New DataView(dtbSearchData)

            dgSearch.Columns(GRID_COLUMN_SEARCH_CODE).DataPropertyName = dtbSearchData.Columns("ProcessTemplateHeaderCode").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_NAME).DataPropertyName = dtbSearchData.Columns("ProcessTemplateHeaderName").ToString


            dgSearch.DataSource = myDataView

            SetToolBarButton(frmMode.Search)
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
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_SEARCH_CODE, e.RowIndex).Value)
        If intSelectedCode > 0 Then
            bolAddRecord = False
            bolEditRecord = True
            Call GetRecordDetail(intSelectedCode)
            TabControlMain.SelectTab(0)
            SetToolBarButton(frmMode.Edit)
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

        myDataView.RowFilter = "ProcessTemplateHeaderName Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

#Region " Help Button Click Event "

    Private Sub btnProcessHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcessHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl.dtTable = dtbProcess
        SearchControl.HelpField = "ProcessName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Focus()
        lblHelpName.Text = " Process Help"

    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        btnProcessHelp.Focus()

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchControl_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Dim intRowPosition As Integer

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        dgDetail.Rows.Add(1)
        intRowPosition = dgDetail.RowCount - 1

        dgDetail.Item(GRID_PROCESS_ROWSTATUS, intRowPosition).Value = GridRowStatus.Add
        dgDetail.Item(GRID_PROCESS_CODE, intRowPosition).Value = 0

        If bolEditRecord Then
            dgDetail.Item(GRID_PROCESS_HEADERCODE, intRowPosition).Value = intSelectedCode
        Else
            dgDetail.Item(GRID_PROCESS_HEADERCODE, intRowPosition).Value = 0
        End If

        dgDetail.Item(GRID_PROCESS_PROCESSCODE, intRowPosition).Value = r(0)
        dgDetail.Item(GRID_PROCESS_PROCESSNAME, intRowPosition).Value = r(1)
        dgDetail.Item(GRID_PROCESS_SEQUENCE, intRowPosition).Value = dgDetail.RowCount

        Call ResetProcessDetail()

        btnProcessHelp.Focus()

    End Sub
#End Region

#Region " Grid KeyDown Event "
    Private Sub dgDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgDetail.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dgDetail.Item(GRID_PROCESS_CODE, dgDetail.CurrentRow.Index).Value = GridRowStatus.Delete
                dgDetail.Rows(dgDetail.CurrentRow.Index).Visible = False
            End If
        End If
    End Sub

#End Region

End Class