#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmAttendance1
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_CODE As Byte = 0
    Const GRID_COLUMN_NAME As Byte = 1


#End Region

#Region " Private Properties & Methods "
    Dim irowindex As Integer
    Dim iColumnindex As Integer
    Dim isEdited As Boolean
    Dim intSelectedCode As Integer
    Dim GridEnter As Boolean = False
    Dim keydw As Boolean
    Dim oData As New Business.AttendanceDetail
    Dim oEnt As New Entities.AttendanceDetail
    Dim dtbAtt As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim myDataView As DataView



#End Region

#Region " Form_Load "

    Private Sub frmDepartment_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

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
            Call ResetControls()
            LoadData()
            SetToolBarButton(frmMode.Add)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub LoadData()
        Dim oDat As New Business.GetRecordSet
        Dim dt As New DataTable
        dt = oDat.OpenRecordSet("SELECT mstEmployee.Code, mstEmployee.Name,'' as InTime, '' as LaunchIn, '' as LaunchOut, '' as OutTime,'' as WorkingHours,'' as [IN],'' as Out FROM  mstEmployee")
        FillGrid(dt)
    End Sub
    Private Sub FillGrid(ByVal dt As DataTable)
        If dt.Rows.Count > 0 Then
            dgReceive.Rows.Add(dt.Rows.Count)
            For i As Integer = 0 To dt.Rows.Count - 1
                dgReceive.Item(0, i).Value = dt.Rows(i)("Code")
                dgReceive.Item(1, i).Value = dt.Rows(i)("Name")
                dgReceive.Item(2, i).Value = dt.Rows(i)("InTime")
                dgReceive.Item(3, i).Value = dt.Rows(i)("LaunchIn")
                dgReceive.Item(4, i).Value = dt.Rows(i)("LaunchOut")
                dgReceive.Item(5, i).Value = dt.Rows(i)("OutTime")
                dgReceive.Item(6, i).Value = IIf(IsDBNull(dt.Rows(i)("In")), 0, dt.Rows(i)("In"))
                dgReceive.Item(7, i).Value = IIf(IsDBNull(dt.Rows(i)("Out")), 0, dt.Rows(i)("Out"))
                If dt.Rows(i)("WorkingHours").ToString() <> "" Then
                    dgReceive.Item(8, i).Value = Format(dt.Rows(i)("WorkingHours"), "#0.00")
                End If
            Next
        End If
    End Sub
    Public Sub ResetControls()
        CLEAR()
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
            ' btnEditSeparator.Visible = False
            btnSave.Enabled = False
            ' btnSaveSeparator.Visible = False
            btnDelete.Enabled = False
            'btnDeleteSeparator.Visible = False
            btnCancel.Enabled = False
            '  btnCancelSeparator.Visible = False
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

    Private Sub dgReceive_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgReceive.CellEndEdit
        Try
            If (e.ColumnIndex = 7 Or e.ColumnIndex = 5 Or e.ColumnIndex = 3) Then
                Dim a, b, c As TimeSpan
                Dim dt2 As Date
                Dim dt3 As Date
                Dim dt4 As Date
                Dim dt1 As Date = Convert.ToDateTime("1/1/1900 " + Me.dgReceive.Item(2, dgReceive.CurrentRow.Index).Value.ToString().Replace(".", ":"))
                If Not String.IsNullOrEmpty(Me.dgReceive.Item(3, dgReceive.CurrentRow.Index).Value.ToString()) Then
                    dt2 = Convert.ToDateTime("1/1/1900 " + Me.dgReceive.Item(3, dgReceive.CurrentRow.Index).Value.ToString().Replace(".", ":"))

                End If
                a = dt2.Subtract(dt1)
                If Not String.IsNullOrEmpty(Me.dgReceive.Item(4, dgReceive.CurrentRow.Index).Value.ToString()) Then
                    dt3 = Convert.ToDateTime("1/1/1900 " + Me.dgReceive.Item(4, dgReceive.CurrentRow.Index).Value.ToString().Replace(".", ":"))
                End If
                If Not String.IsNullOrEmpty(Me.dgReceive.Item(5, dgReceive.CurrentRow.Index).Value.ToString()) Then
                    dt4 = Convert.ToDateTime("1/1/1900 " + Me.dgReceive.Item(5, dgReceive.CurrentRow.Index).Value.ToString().Replace(".", ":"))
                End If

                b = dt4.Subtract(dt3)

                If Me.dgReceive.Item(6, dgReceive.CurrentRow.Index).Value.ToString() <> "" AndAlso Me.dgReceive.Item(6, dgReceive.CurrentRow.Index).Value <> 0 Then
                    If Me.dgReceive.Item(6, dgReceive.CurrentRow.Index).Value.ToString() <> "" AndAlso Me.dgReceive.Item(6, dgReceive.CurrentRow.Index).Value.ToString() <> "0" Then
                        Dim dt5 As Date = Convert.ToDateTime("1/1/1900 " + Me.dgReceive.Item(6, dgReceive.CurrentRow.Index).Value.ToString().Replace(".", ":"))
                        Dim dt6 As Date = Convert.ToDateTime("1/1/1900 " + Me.dgReceive.Item(7, dgReceive.CurrentRow.Index).Value.ToString().Replace(".", ":"))
                        Dim dt7 As Date = Convert.ToDateTime("1/1/1900 " + "00:00:00 PM")
                        Dim d As TimeSpan
                        Dim dt8 As Date 
                        d = dt6.Subtract(dt5)
                        dt8 = dt7.Subtract(d)
                        c = dt8.TimeOfDay
                    End If
                    a = a + b + c
                Else
                    a = a + b
                End If

                If dt4 = "#1/1/1900#" AndAlso Me.dgReceive.Item(4, dgReceive.CurrentRow.Index).Value.ToString() <> "" Then
                    a = -a
                End If
                Me.dgReceive.Item(8, dgReceive.CurrentRow.Index).Value = a.ToString().Replace(":", ".")
            End If
        Catch ex As Exception

        End Try
    End Sub 
    Private Sub dgReceive_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgReceive.CellLeave

    End Sub 
    Private Sub CLEAR()
        dgReceive.ReadOnly = False
        dgReceive.Rows.Clear()
        Griddesign(dgReceive)
        'For i = 0 To 99
        '    If dgReceive.Item(0, 0).Value = "" Then
        '        Me.dgReceive.Item(0, 0).Value = "1"
        '    Else
        '        Me.dgReceive.Item(0, i).Value = dgReceive.Item(0, i - 1).Value + 1
        '    End If
        'Next

    End Sub
    Public Sub Griddesign(ByVal grd As DataGridView)
        With grd
            .BorderStyle = BorderStyle.FixedSingle
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .ColumnHeadersDefaultCellStyle.BackColor = Drawing.Color.LemonChiffon
            .ColumnHeadersDefaultCellStyle.ForeColor = Drawing.Color.Chocolate
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .BackgroundColor = Drawing.Color.SeaShell
            .ForeColor = Drawing.Color.Maroon
            .GridColor = Drawing.Color.Gray
            .DefaultCellStyle.BackColor = Drawing.Color.SeaShell
            .RowHeadersDefaultCellStyle.BackColor = Drawing.Color.MistyRose
        End With
    End Sub



    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Dim dt As New DataTable
        Try
            CLEAR()
            dt = oData.GetData(intPassCode)
            dtpDate.Value = dt.Rows(0)("DocDate")
            FillGrid(dt)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean
        Dim objDBError As New DBError
        Dim i As Integer
        Try
            If bolEditRecord Then
                objDBError = oData.DeleteRecord(intSelectedCode)
            End If
            With oEnt
                .DocumentDate = dtpDate.Text
                .CompanyCode = ObjInfoCtl.CompanyCode
                .UserCode = ObjInfoCtl.UserCode
            End With
            objDBError = oData.InsertRecord(oEnt)

            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                DialogResult = Windows.Forms.DialogResult.Cancel
            Else
                intSelectedCode = objDBError.ReturnCode
                With oEnt
                    For i = 0 To dgReceive.Rows.Count - 2
                        .HeaderCode = intSelectedCode
                        .EmpCode = Me.dgReceive.Item(0, i).Value
                        If Me.dgReceive.Item(2, i).Value = Nothing Then
                            .InTime = 0
                            .InOutTime = 0
                            .LaunchIn = 0
                            .LaunchOut = 0
                            .workingHr = 0
                            .extraIn = 0
                            .Out = 0
                        Else
                            'dblActualMin = 0
                            'dblActualMin1 = 0
                            'mins = 0
                            'mins1 = 0
                            'workingHr = 0
                            'workingHr1 = 0
                            'TotalHr = 0
                            .InTime = IIf(String.IsNullOrEmpty(Me.dgReceive.Item(2, i).Value), 0, Me.dgReceive.Item(2, i).Value)
                            .LaunchIn = IIf(String.IsNullOrEmpty(Me.dgReceive.Item(3, i).Value), 0, Me.dgReceive.Item(3, i).Value)
                            .LaunchOut = IIf(String.IsNullOrEmpty(Me.dgReceive.Item(4, i).Value), 0, Me.dgReceive.Item(4, i).Value)
                            .InOutTime = IIf(String.IsNullOrEmpty(Me.dgReceive.Item(5, i).Value), 0, Me.dgReceive.Item(5, i).Value)
                            .extraIn = IIf(String.IsNullOrEmpty(Me.dgReceive.Item(6, i).Value), 0, Me.dgReceive.Item(6, i).Value)
                            .Out = IIf(String.IsNullOrEmpty(Me.dgReceive.Item(7, i).Value), 0, Me.dgReceive.Item(7, i).Value)
                            'dblActualMin = Math.Round(.LaunchIn - .InTime, MidpointRounding.ToEven, MidpointRounding.ToEven)
                            'mins = Format((.LaunchIn - .InTime) - dblActualMin, "#0.00")
                            'If mins > "0.60" Then
                            '    mins = mins + "0.60"
                            'ElseIf mins < "0.00" Then
                            '    mins = "0.60" + mins
                            '    dblActualMin = dblActualMin - 1
                            'End If
                            'workingHr = dblActualMin + Format(mins, "#0.00")

                            'dblActualMin1 = Math.Round(.InOutTime - .LaunchOut, MidpointRounding.ToEven, MidpointRounding.ToEven)
                            'mins1 = Format((.InOutTime - .LaunchOut) - dblActualMin1, "#0.00")
                            'If mins1 > "0.60" Then
                            '    mins1 = mins1 + "0.60"
                            '    dblActualMin1 = dblActualMin1 + mins1
                            'ElseIf mins1 < "0.00" Then
                            '    mins1 = "0.60" + mins1
                            '    dblActualMin1 = dblActualMin1 - 1
                            'End If
                            'workingHr1 = dblActualMin1 + Format(mins1, "#0.00")
                            'TotalHr = workingHr + workingHr1
                            'dblActualMin1 = TotalHr
                            'mins1 = Format((TotalHr) - dblActualMin1, "#0.00")
                            'If mins1 < "0.00" Then
                            '    TotalHr = TotalHr - 0.6
                            '    .workingHr = TotalHr + 1
                            'End If
                            .workingHr = Me.dgReceive.Item(8, i).Value.ToString().Replace(".00", "")
                        End If
                        objDBError = oData.InsertRecordDetail(oEnt)
                    Next
                End With
            End If
            If bolEditRecord Then
                Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
            Else
                Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
            End If

            DialogResult = Windows.Forms.DialogResult.OK

            Return True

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
        LoadData()
        TabControlMain.SelectTab(0)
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
        bolAddRecord = True
        btnAdd.Enabled = True
        bolEditRecord = False
        CLEAR()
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
            CLEAR()
            LoadData()
        Else
            MsgBox("There are required fields in the Designation!", MsgBoxStyle.Exclamation, Me.Text)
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
            dtbAtt = New DataTable
            dtbAtt = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbAtt)

            dgSearch.Columns(GRID_COLUMN_CODE).DataPropertyName = dtbAtt.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_NAME).DataPropertyName = dtbAtt.Columns("Date").ToString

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

    Private Sub dgSupplier_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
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

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged

        myDataView.RowFilter = "DesignationName Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

    Private Sub dgReceive_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgReceive.Leave

    End Sub

    Private Sub dtpDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDate.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            dgReceive.Focus()
        End If
    End Sub
End Class
