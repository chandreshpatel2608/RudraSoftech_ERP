#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmShowReminder

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_SEARCH_CODE As Byte = 0
    Const GRID_COLUMN_SEARCH_DATE As Byte = 1
    Const GRID_COLUMN_SEARCH_TIME As Byte = 2
    Const GRID_COLUMN_SEARCH_SUBJECT As Byte = 3
    Const GRID_COLUMN_SEARCH_PRIORITY As Byte = 4
    Const GRID_COLUMN_SEARCH_STATUS As Byte = 5

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Reminder
    Dim oEnt As New Entities.Reminder
    Dim dtbSearch As New DataTable

    Dim myDataView As DataView
    Dim bolFormLoad As Boolean = True

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            Call LoadDataInGrid()
            bolFormLoad = False
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

#End Region

#Region " Load Data In Grid "

    Private Sub LoadDataInGrid()

        Dim strSql As String
        Dim OGetRecordSet As New Business.GetRecordSet

        Try
            strSql = "SELECT FS.Code, FS.ReminderDate, FS.ReminderTime, FS.Subject, FS.Priority, FS.Status From (SELECT    Code, " & _
                     "          ReminderDate, " & _
                     "          ReminderTime, " & _
                     "          Subject, " & _
                     "          (Case Priority	WHEN 0 THEN 'Low'		WHEN 1 Then 'Medium' ELSE 'High' END) As Priority, " & _
                     "          (Case Status	WHEN 0 THEN 'Pending'	WHEN 1 Then 'Completed'	ELSE '' END) As Status " & _
                     "FROM      mstReminder " & _
                     "WHERE     mstReminder.ReminderDate <= '" & Format(dtpUpToDate.Value, "yyyy-MM-dd") & "' " & _
                     "          AND mstReminder.UserCode = 0 " & _
                     "          AND mstReminder.Status = 0 " & _
                     "UNION ALL " & _
                     "SELECT    Code, " & _
                     "          ReminderDate, " & _
                     "          ReminderTime, " & _
                     "          Subject, " & _
                     "          (Case Priority	WHEN 0 THEN 'Low'		WHEN 1 Then 'Medium' ELSE 'High' END) As Priority, " & _
                     "          (Case Status	WHEN 0 THEN 'Pending'	WHEN 1 Then 'Completed'	ELSE '' END) As Status " & _
                     "FROM      mstReminder " & _
                     "WHERE     mstReminder.ReminderDate <= '" & Format(dtpUpToDate.Value, "yyyy-MM-dd") & "' " & _
                     "          AND mstReminder.UserCode = " & ObjInfoCtl.UserCode & " " & _
                     "          AND mstReminder.Status = 0 ) As FS Order By Fs.ReminderDate"


            dtbSearch = OGetRecordSet.OpenRecordSet(strSql)

            myDataView = New DataView(dtbSearch)
            dgSearch.Columns(GRID_COLUMN_SEARCH_CODE).DataPropertyName = dtbSearch.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_DATE).DataPropertyName = dtbSearch.Columns("ReminderDate").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_TIME).DataPropertyName = dtbSearch.Columns("ReminderTime").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_SUBJECT).DataPropertyName = dtbSearch.Columns("Subject").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_PRIORITY).DataPropertyName = dtbSearch.Columns("Priority").ToString
            dgSearch.Columns(GRID_COLUMN_SEARCH_STATUS).DataPropertyName = dtbSearch.Columns("Status").ToString

            dgSearch.DataSource = myDataView

            Dim _contextmenu As New ContextMenuStrip
            _contextmenu.Items.Add("Complete")
            _contextmenu.Items.Add("-")
            _contextmenu.Items.Add("Set For Next Day")
            _contextmenu.Items.Add("Set For Next Month")
            _contextmenu.Items.Add("Set For Next Year")

            AddHandler _contextmenu.ItemClicked, AddressOf contextmenu_click
            For Each rw As DataGridViewRow In dgSearch.Rows
                For Each c As DataGridViewCell In rw.Cells
                    c.ContextMenuStrip = _contextmenu
                Next
            Next

            dgSearch.Refresh()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Date Values Change "

    Private Sub dtpUpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpUpToDate.ValueChanged
        If Not bolFormLoad Then
            Call LoadDataInGrid()
        End If
    End Sub

#End Region

#Region " Button Exit Click "

    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Button Exit Click "
    Private Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form

        frmMaster = New frmReminder
        dlgResult = frmMaster.ShowDialog()
        If dlgResult = Windows.Forms.DialogResult.OK Then

            frmMaster.Close()
            frmMaster.Dispose()

            Call LoadDataInGrid()
        End If
    End Sub
#End Region

#Region " Contest Menu "

    Private Sub dgSearch_CellMouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles dgSearch.CellMouseDown
        If e.RowIndex <> -1 And e.ColumnIndex <> -1 Then
            If e.Button = MouseButtons.Right Then
                Dim clickCell As DataGridViewCell = sender.Rows(e.RowIndex).Cells(e.ColumnIndex)
                clickCell.Selected = True
            End If
        End If
    End Sub

    Private Sub contextmenu_click(ByVal sender As System.Object, _
                                  ByVal e As ToolStripItemClickedEventArgs)

        Dim clickCell As DataGridViewCell = dgSearch.SelectedCells(0)
        Dim intSelectedConvertCode As Integer
        Dim objDBError As New Business.DBError

        Try

            intSelectedConvertCode = dgSearch.Item(GRID_COLUMN_SEARCH_CODE, dgSearch.CurrentRow.Index).Value
            oEnt = oData.SelectSingleRecord(intSelectedConvertCode)

            Select Case e.ClickedItem.Text

                Case "Complete"

                    If oEnt IsNot Nothing Then
                        With oEnt
                            .Status = CONST_STATUS_FINISH
                        End With

                        objDBError = oData.UpdateRecord(oEnt)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            Call MsgBox("Reminder Updated Successfully...!")
                            Call LoadDataInGrid()
                        End If
                    End If

                Case "Set For Next Day"

                    If oEnt IsNot Nothing Then
                        With oEnt
                            .ReminderDate = .ReminderDate.AddDays(1)
                            .ReminderTime = .ReminderTime.AddDays(1)
                        End With

                        objDBError = oData.UpdateRecord(oEnt)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            Call MsgBox("Reminder Updated Successfully...!")
                            Call LoadDataInGrid()
                        End If
                    End If

                Case "Set For Next Month"

                    If oEnt IsNot Nothing Then
                        With oEnt
                            .ReminderDate = .ReminderDate.AddMonths(1)
                            .ReminderTime = .ReminderTime.AddMonths(1)
                        End With

                        objDBError = oData.UpdateRecord(oEnt)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            Call MsgBox("Reminder Updated Successfully...!")
                            Call LoadDataInGrid()
                        End If
                    End If


                Case "Set For Next Year"
                    If oEnt IsNot Nothing Then
                        With oEnt
                            .ReminderDate = .ReminderDate.AddYears(1)
                            .ReminderTime = .ReminderTime.AddYears(1)
                        End With

                        objDBError = oData.UpdateRecord(oEnt)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            Call MsgBox("Reminder Updated Successfully...!")
                            Call LoadDataInGrid()
                        End If
                    End If

            End Select

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

End Class