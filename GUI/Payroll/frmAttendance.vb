#Region " Imports "

Imports Demo.Business
Imports Demo.Entities

#End Region

Public Class frmAttendance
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

    Dim reqTotalCols As Integer
    Dim reqTotalRows As Integer
    Dim reqFixCol As Integer = 3
    Const CONST_No As Byte = 0
    Const CONST_Employee As Byte = 1
    Const CONST_InTime As Byte = 2
    Const CONST_LaunchIn As Byte = 3
    Const CONST_LaunchOut As Byte = 4
    Const CONST_OutTime As Byte = 5
    Const CONST_ExtraIn As Byte = 6
    Const CONST_ExtraOut As Byte = 7
    Const CONST_Total As Byte = 8



#End Region

#Region " Form_Load "

    Private Sub frmDepartment_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        'Abhishek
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
        dt = oDat.OpenRecordSet("SELECT mstEmployee.Code, mstEmployee.Name,'' as InTime, '' as LaunchIn, '' as LaunchOut,'' as OutTime, '' as [Extra In],'' as [Extra Out],'' as [Total]  FROM  mstEmployee")
        FillGrid(dt)
    End Sub
    Private Sub FillGrid(ByVal dt As DataTable)
        Attendance.DataSource = dt

        Attendance.Cols(CONST_Employee).Caption = "Name"
        Attendance.Cols(CONST_InTime).Caption = "InTime"
        Attendance.Cols(CONST_LaunchIn).Caption = "LaunchIn"
        Attendance.Cols(CONST_LaunchOut).Caption = "LaunchOut"
        Attendance.Cols(CONST_OutTime).Caption = "OutTime"
        Attendance.Cols(CONST_ExtraIn).Caption = "Extra In"
        Attendance.Cols(CONST_ExtraOut).Caption = "Extra Out"
        Attendance.Cols(CONST_Total).Caption = "Total"
        Attendance.Cols(CONST_Employee).Width = 250
        Attendance.Cols(0).Visible = False
        Attendance.AllowEditing = True 
        Attendance.Cols(8).AllowEditing = False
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
 
    Private Sub CLEAR()
        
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
                    For i = 0 To Attendance.Rows.Count - 2
                        .HeaderCode = intSelectedCode
                        .EmpCode = Me.Attendance.Item(0, i).Value
                        If Me.Attendance.Item(2, i).Value = Nothing Then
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
                            .InTime = Me.Attendance.Item(2, i).Value
                            .LaunchIn = Me.Attendance.Item(3, i).Value
                            .LaunchOut = Me.Attendance.Item(4, i).Value
                            .InOutTime = Me.Attendance.Item(5, i).Value
                            .extraIn = Me.Attendance.Item(6, i).Value
                            .Out = Me.Attendance.Item(7, i).Value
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
                            .workingHr = Me.Attendance.Item(6, i).Value.ToString().Replace(".00", "")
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
        WebSysTextbox.WebSysTextBox.cancelrequiredFieldsCheck(Me)
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If WebSysTextbox.WebSysTextBox.requiredFieldsCheck(Me) = True Then
            Call SaveData()
            SetToolBarButton(frmMode.Add)
            bolAddRecord = True
            bolEditRecord = False
            CLEAR()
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

    Private Sub Attendance_Leave(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Attendance_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Attendance.Enter
        Attendance.Col = CONST_Employee
        GridEnter = True
    End Sub

    Private Sub Attendance_EnterCell(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Attendance.EnterCell
        If Attendance.Row < 0 Then
            Return
        End If 
        Select Case Attendance.Col
            Case CONST_Employee
                If Attendance.GetData(Attendance.Row - 1, CONST_Employee) = "" Then 
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_InTime
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_LaunchIn
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_LaunchOut
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_OutTime
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                Else
                    Attendance.AllowEditing = True

                End If
            Case CONST_ExtraIn
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_ExtraOut
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_Total
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
                '(string.IsNullOrEmpty(Convert.ToString(grdPurchase.GetData(grdPurchase.Row, I_ITEM_NAME))))
        End Select
    End Sub

    Private Sub Attendance_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Attendance.KeyUp
        If Attendance.Row = Attendance.Rows.Count - 1 Then
            Attendance.Rows.Add()
        End If
         
        If Attendance.Col = CONST_Employee Then
            Attendance.Col = CONST_InTime
        ElseIf Attendance.Col = CONST_InTime Then
            Attendance.Col = CONST_LaunchIn
        ElseIf Attendance.Col = CONST_LaunchIn Then
            Attendance.Col = CONST_LaunchOut
        ElseIf Attendance.Col = CONST_LaunchOut Then
            Attendance.Col = CONST_OutTime
        ElseIf Attendance.Col = CONST_OutTime Then
            Attendance.Col = CONST_ExtraIn
        ElseIf Attendance.Col = CONST_ExtraIn Then
            Attendance.Col = CONST_ExtraOut
        ElseIf Attendance.Col = CONST_ExtraOut Then
            Attendance.Col = CONST_Total
        End If



    End Sub

    Private Sub Attendance_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Attendance.KeyDown
        If e.KeyCode = Keys.Escape Then
            Return
        End If
        If e.KeyCode = Keys.Enter Then
            Attendance.AllowEditing = False
            Return
        End If
        If (Attendance.Row < 0) Then
            Return
        End If

        Select Case Attendance.Col
            Case CONST_Employee
                If Attendance.GetData(Attendance.Row - 1, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_InTime
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_LaunchIn
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_LaunchOut
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_OutTime
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_ExtraIn
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_ExtraOut
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
            Case CONST_Total
                If Attendance.GetData(Attendance.Row, CONST_Employee) = "" Then
                    Attendance.AllowEditing = False
                    Return
                Else
                    Attendance.AllowEditing = True
                End If
                '(string.IsNullOrEmpty(Convert.ToString(grdPurchase.GetData(grdPurchase.Row, I_ITEM_NAME))))
        End Select
    End Sub

    Private Sub Attendance_SetupEditor(ByVal sender As System.Object, ByVal e As C1.Win.C1FlexGrid.RowColEventArgs) Handles Attendance.SetupEditor

    End Sub

    Private Sub Attendance_ValidateEdit(ByVal sender As System.Object, ByVal e As C1.Win.C1FlexGrid.ValidateEditEventArgs) Handles Attendance.ValidateEdit

        Select Case Attendance.Col
            Case CONST_OutTime
                If Not IsDBNull(Attendance.Editor.Text.Trim()) Then
                    Dim dt1 As Date = Convert.ToDateTime("1/1/1900 " + Attendance.GetData(Attendance.Row, CONST_InTime).ToString().Replace(".", ":"))
                    Dim dt2 As Date = Convert.ToDateTime("1/1/1900 " + Attendance.GetData(Attendance.Row, CONST_OutTime).ToString().Replace(".", ":"))
                    Dim dt3 As Date = Convert.ToDateTime("1/1/1900 " + Attendance.GetData(Attendance.Row, CONST_LaunchIn).ToString().Replace(".", ":"))
                    Dim dt4 As Date = Convert.ToDateTime("1/1/1900 " + Attendance.GetData(Attendance.Row, CONST_LaunchOut).ToString().Replace(".", ":"))
                    Dim a, b, c As TimeSpan
                    '  Dim TotalHr As TimeSpan
                    ' a = DateDiff(DateInterval.Second, dt1, dt2)
                    a = dt2.Subtract(dt1)
                    If Attendance.GetData(Attendance.Row, CONST_LaunchOut).ToString() <> "" AndAlso Attendance.GetData(Attendance.Row, CONST_LaunchOut).ToString() <> "0" Then
                        Dim dt5 As Date = Convert.ToDateTime("1/1/1900 " + Attendance.GetData(Attendance.Row, CONST_ExtraIn).ToString().Replace(".", ":"))
                        Dim dt6 As Date = Convert.ToDateTime("1/1/1900 " + Attendance.GetData(Attendance.Row, CONST_ExtraOut).ToString().Replace(".", ":"))
                        c = dt6.Subtract(dt5)
                    End If
                    b = dt4.Subtract(dt3)
                    a = a + b + c
                    If dt4 = "#1/1/1900#" Then
                        a = -a
                    End If
                    Attendance.SetData(Attendance.Row, CONST_Total, a.ToString().Replace(":", "."))
                End If
            Case CONST_ExtraOut
        End Select 
    End Sub
End Class
