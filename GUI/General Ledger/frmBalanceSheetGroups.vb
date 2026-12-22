#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmBalanceSheetGroups

    Inherits frmParent


    Dim intSelectedGroupLevel1Code As Integer
    Dim intSelectedGroupLevel2Code As Integer
    Dim intSelectedGroupLevel3Code As Integer

    Dim oEntGroupLevel1 As New Entities.GroupLevel1
    Dim oEntGroupLevel2 As New Entities.GroupLevel2
    Dim oEntGroupLevel3 As New Entities.GroupLevel3

    Dim ODataGroupLevel1 As New Business.GroupLevel1
    Dim ODataGroupLevel2 As New Business.GroupLevel2
    Dim ODataGroupLevel3 As New Business.GroupLevel3

#Region " Constants For Group Level 1 Grid"

    Const GRID_COLUMN_GROUPLEVEL1_CODE As Byte = 0
    Const GRID_COLUMN_GROUPLEVEL1_NAME As Byte = 1

#End Region

#Region " Constants For Group Level 2 Grid"

    Const GRID_COLUMN_GROUPLEVEL2_CODE As Byte = 0
    Const GRID_COLUMN_GROUPLEVEL2_NAME As Byte = 1

#End Region

#Region " Constants For Group Level 3 Grid"

    Const GRID_COLUMN_GROUPLEVEL3_CODE As Byte = 0
    Const GRID_COLUMN_GROUPLEVEL3_NAME As Byte = 1

#End Region

#Region " Form Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call LoadDataInGrid()
    End Sub

    Private Sub LoadDataInGrid()
        Call LoadGroupLevel1Data()
        Call LoadGroupLevel2Data(intSelectedGroupLevel1Code)
        Call LoadGroupLevel3Data(intSelectedGroupLevel2Code)

        btnGroupLevel2Add.Enabled = False
        btnGroupLevel2Delete.Enabled = False

        btnGroupLevel3Add.Enabled = False
        btnGroupLevel3Delete.Enabled = False

    End Sub

    Private Sub LoadGroupLevel1Data()
        Dim dtb As New DataTable
        Dim intI As Integer
        Try
            dtb = ODataGroupLevel1.SelectAllRecord()
            If dtb.Rows.Count > 0 Then
                dgGroupLevel1.Rows.Clear()
                dgGroupLevel1.Columns(GRID_COLUMN_GROUPLEVEL1_CODE).DataPropertyName = dtb.Columns("Code").ToString
                dgGroupLevel1.Columns(GRID_COLUMN_GROUPLEVEL1_NAME).DataPropertyName = dtb.Columns("Name").ToString
                For intI = 0 To dtb.Rows.Count - 1
                    dgGroupLevel1.Rows.Add(dtb.Rows(intI)("Code"), _
                                   dtb.Rows(intI)("Name") _
                                   )

                Next
                intSelectedGroupLevel1Code = CInt(Me.dgGroupLevel1.Item(GRID_COLUMN_GROUPLEVEL1_CODE, dgGroupLevel1.CurrentRow.Index).Value)
                txtGroupLevel1.Text = CStr(Me.dgGroupLevel1.Item(GRID_COLUMN_GROUPLEVEL1_NAME, dgGroupLevel1.CurrentRow.Index).Value)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadGroupLevel2Data(ByVal intGroupLevel1Code As Integer)
        Dim dtb As New DataTable
        Dim intI As Integer
        Try
            dtb = ODataGroupLevel2.SelectAllRecord(intGroupLevel1Code)
            If dtb.Rows.Count > 0 Then
                dgGroupLevel2.Rows.Clear()
                dgGroupLevel2.Columns(GRID_COLUMN_GROUPLEVEL2_CODE).DataPropertyName = dtb.Columns("Code").ToString
                dgGroupLevel2.Columns(GRID_COLUMN_GROUPLEVEL2_NAME).DataPropertyName = dtb.Columns("Name").ToString
                For intI = 0 To dtb.Rows.Count - 1
                    dgGroupLevel2.Rows.Add(dtb.Rows(intI)("Code"), _
                                   dtb.Rows(intI)("Name") _
                                   )

                Next

                intSelectedGroupLevel2Code = CInt(Me.dgGroupLevel2.Item(GRID_COLUMN_GROUPLEVEL2_CODE, dgGroupLevel2.CurrentRow.Index).Value)
                txtGroupLevel2.Text = CStr(Me.dgGroupLevel2.Item(GRID_COLUMN_GROUPLEVEL2_NAME, dgGroupLevel2.CurrentRow.Index).Value)
            Else
                intSelectedGroupLevel2Code = 0
                txtGroupLevel2.Text = ""
                dgGroupLevel2.Rows.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadGroupLevel3Data(ByVal intGroupLevel2Code As Integer)
        Dim dtb As New DataTable
        Dim intI As Integer
        Try
            dtb = ODataGroupLevel3.SelectAllRecord(intGroupLevel2Code)
            If dtb.Rows.Count > 0 Then
                dgGroupLevel3.Rows.Clear()
                dgGroupLevel3.Columns(GRID_COLUMN_GROUPLEVEL3_CODE).DataPropertyName = dtb.Columns("Code").ToString
                dgGroupLevel3.Columns(GRID_COLUMN_GROUPLEVEL3_NAME).DataPropertyName = dtb.Columns("Name").ToString
                For intI = 0 To dtb.Rows.Count - 1
                    dgGroupLevel3.Rows.Add(dtb.Rows(intI)("Code"), _
                                   dtb.Rows(intI)("Name") _
                                   )

                Next
                txtGroupLevel3.Text = CStr(Me.dgGroupLevel3.Item(GRID_COLUMN_GROUPLEVEL3_NAME, dgGroupLevel3.CurrentRow.Index).Value)
            Else
                dgGroupLevel3.Rows.Clear()
                txtGroupLevel3.Text = ""
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


#End Region

    Private Sub dgGroupLevel1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgGroupLevel1.KeyDown

        If e.KeyCode = Keys.Tab Then

            btnGroupLevel1Add.Enabled = False
            btnGroupLevel1Delete.Enabled = False

            btnGroupLevel2Add.Enabled = True
            btnGroupLevel2Delete.Enabled = True
            dgGroupLevel2.Focus()

            btnGroupLevel3Add.Enabled = False
            btnGroupLevel3Delete.Enabled = False

        End If
    End Sub

    Private Sub dgGroupLevel2_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgGroupLevel2.KeyDown
        If e.KeyCode = Keys.Tab Then

            btnGroupLevel2Add.Enabled = False
            btnGroupLevel2Delete.Enabled = False

            btnGroupLevel3Add.Enabled = True
            btnGroupLevel3Delete.Enabled = True
            dgGroupLevel3.Focus()

            btnGroupLevel1Add.Enabled = False
            btnGroupLevel1Delete.Enabled = False

        End If
    End Sub

    Private Sub dgGroupLevel3_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgGroupLevel3.KeyDown
        If e.KeyCode = Keys.Tab Then

            btnGroupLevel3Add.Enabled = False
            btnGroupLevel3Delete.Enabled = False

            btnGroupLevel1Add.Enabled = True
            btnGroupLevel1Delete.Enabled = True
            dgGroupLevel1.Focus()

            btnGroupLevel2Add.Enabled = False
            btnGroupLevel2Delete.Enabled = False

        End If
    End Sub

    Private Sub dgGroupLevel1_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgGroupLevel1.SelectionChanged
        intSelectedGroupLevel1Code = CInt(Me.dgGroupLevel1.Item(GRID_COLUMN_GROUPLEVEL1_CODE, Me.dgGroupLevel1.CurrentRow.Index).Value)
        txtGroupLevel1.Text = CStr(Me.dgGroupLevel1.Item(GRID_COLUMN_GROUPLEVEL1_NAME, Me.dgGroupLevel1.CurrentRow.Index).Value)

        Call LoadGroupLevel2Data(intSelectedGroupLevel1Code)

    End Sub

    Private Sub dgGroupLevel2_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgGroupLevel2.SelectionChanged
        intSelectedGroupLevel2Code = CInt(Me.dgGroupLevel2.Item(GRID_COLUMN_GROUPLEVEL2_CODE, Me.dgGroupLevel2.CurrentRow.Index).Value)
        txtGroupLevel2.Text = CStr(Me.dgGroupLevel2.Item(GRID_COLUMN_GROUPLEVEL2_NAME, Me.dgGroupLevel2.CurrentRow.Index).Value)

        Call LoadGroupLevel3Data(intSelectedGroupLevel2Code)
    End Sub

    Private Sub dgGroupLevel3_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgGroupLevel3.SelectionChanged
        intSelectedGroupLevel3Code = CInt(Me.dgGroupLevel3.Item(GRID_COLUMN_GROUPLEVEL3_CODE, Me.dgGroupLevel3.CurrentRow.Index).Value)
        txtGroupLevel3.Text = CStr(Me.dgGroupLevel3.Item(GRID_COLUMN_GROUPLEVEL3_NAME, Me.dgGroupLevel3.CurrentRow.Index).Value)
    End Sub

#Region " Button Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

    Private Sub btnGroupLevel1Add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGroupLevel1Add.Click
        txtGroupLevel1.ReadOnly = False
        txtGroupLevel1.Text = ""
        txtGroupLevel1.BackColor = Drawing.Color.LightYellow
        dgGroupLevel1.Enabled = False
        txtGroupLevel1.Focus()
    End Sub

    Private Sub btnGroupLevel1Delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGroupLevel1Delete.Click
        Dim objDBError As New DBError
        Try

            If intSelectedGroupLevel1Code > 0 Then
                Dim dlgResult As DialogResult

                Dim strName As String = Me.txtGroupLevel1.Text

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If dlgResult = DialogResult.Yes Then
                    objDBError = ODataGroupLevel1.DeleteRecord(intSelectedGroupLevel1Code)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Main Group", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call LoadGroupLevel1Data()
                    End If
                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnGroupLevel2Add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGroupLevel2Add.Click
        txtGroupLevel2.ReadOnly = False
        txtGroupLevel2.Text = ""
        txtGroupLevel2.BackColor = Drawing.Color.LightYellow
        dgGroupLevel2.Enabled = False
        txtGroupLevel2.Focus()
    End Sub

    Private Sub btnGroupLevel2Delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGroupLevel2Delete.Click
        Dim objDBError As New DBError
        Try

            If intSelectedGroupLevel2Code > 0 Then
                Dim dlgResult As DialogResult

                Dim strName As String = Me.txtGroupLevel2.Text

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = ODataGroupLevel2.DeleteRecord(intSelectedGroupLevel2Code)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Sub Group", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call LoadGroupLevel2Data(intSelectedGroupLevel1Code)
                    End If
                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnGroupLevel3Add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGroupLevel3Add.Click
        txtGroupLevel3.ReadOnly = False
        txtGroupLevel3.Text = ""
        txtGroupLevel3.BackColor = Drawing.Color.LightYellow
        dgGroupLevel3.Enabled = False
        txtGroupLevel3.Focus()

    End Sub

    Private Sub btnGroupLevel3Delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGroupLevel3Delete.Click
        Dim objDBError As New DBError
        Try

            If intSelectedGroupLevel3Code > 0 Then
                Dim dlgResult As DialogResult

                Dim strName As String = Me.txtGroupLevel3.Text

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = ODataGroupLevel3.DeleteRecord(intSelectedGroupLevel2Code)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call LoadGroupLevel3Data(intSelectedGroupLevel2Code)
                    End If
                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtGroupLevel1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGroupLevel1.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtGroupLevel1.Text <> "" Then
                Dim objDBError As New DBError

                With oEntGroupLevel1
                    .Name = txtGroupLevel1.Text.ToString.Trim
                End With

                objDBError = ODataGroupLevel1.InsertRecord(oEntGroupLevel1)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Main Group", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    dgGroupLevel1.Enabled = True
                    Call LoadGroupLevel1Data()
                    txtGroupLevel1.BackColor = Drawing.Color.White
                    txtGroupLevel1.ReadOnly = True
                End If
            End If
        ElseIf e.KeyCode = Keys.Escape Then
            dgGroupLevel1.Enabled = True
            dgGroupLevel1.Focus()
            txtGroupLevel1.BackColor = Drawing.Color.White
            txtGroupLevel1.ReadOnly = True
            txtGroupLevel1.Text = CStr(Me.dgGroupLevel1.Item(GRID_COLUMN_GROUPLEVEL1_NAME, Me.dgGroupLevel1.CurrentRow.Index).Value)
        End If
    End Sub


    Private Sub txtGroupLevel2_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGroupLevel2.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtGroupLevel2.Text <> "" Then
                Dim objDBError As New DBError

                With oEntGroupLevel2
                    .GroupLevel1Code = intSelectedGroupLevel1Code
                    .Name = txtGroupLevel2.Text.ToString.Trim
                End With

                objDBError = ODataGroupLevel2.InsertRecord(oEntGroupLevel2)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Sub Group", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    dgGroupLevel2.Enabled = True
                    Call LoadGroupLevel2Data(intSelectedGroupLevel1Code)
                    txtGroupLevel2.BackColor = Drawing.Color.White
                    txtGroupLevel2.ReadOnly = True
                End If
            
            End If
        ElseIf e.KeyCode = Keys.Escape Then
            dgGroupLevel2.Enabled = True
            dgGroupLevel2.Focus()
            txtGroupLevel2.BackColor = Drawing.Color.White
            txtGroupLevel2.ReadOnly = True
            txtGroupLevel2.Text = CStr(Me.dgGroupLevel2.Item(GRID_COLUMN_GROUPLEVEL2_NAME, Me.dgGroupLevel2.CurrentRow.Index).Value)

        End If
    End Sub


    Private Sub txtGroupLevel3_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGroupLevel3.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtGroupLevel3.Text <> "" Then
                Dim objDBError As New DBError

                With oEntGroupLevel3
                    .GroupLevel2Code = intSelectedGroupLevel2Code
                    .Name = txtGroupLevel3.Text.ToString.Trim
                End With

                objDBError = ODataGroupLevel3.InsertRecord(oEntGroupLevel3)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Shedule", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    dgGroupLevel3.Enabled = True
                    Call LoadGroupLevel3Data(intSelectedGroupLevel2Code)
                    txtGroupLevel3.BackColor = Drawing.Color.White
                    txtGroupLevel3.ReadOnly = True
                End If
           
            End If
        ElseIf e.KeyCode = Keys.Escape Then
            dgGroupLevel3.Enabled = True
            dgGroupLevel3.Focus()
            txtGroupLevel3.BackColor = Drawing.Color.White
            txtGroupLevel3.ReadOnly = True
            txtGroupLevel3.Text = CStr(Me.dgGroupLevel3.Item(GRID_COLUMN_GROUPLEVEL3_NAME, Me.dgGroupLevel3.CurrentRow.Index).Value)
        End If
    End Sub
End Class