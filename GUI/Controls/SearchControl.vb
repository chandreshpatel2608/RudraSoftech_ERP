Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class SearchControl

    Private _TableQuery As String
    Private _TableName As String
    Private _HelpField As String
    Private _bolRun As Boolean
    Dim Current_Row As Integer
    Dim Column As Integer

    Dim _dtTable As DataTable

    Dim dtview As DataView


    Public strColumnType As String = "system.string"

    Public Event SearchGridNew_Click(ByVal r() As String) 'Raised the event on click of Datagrid

    Public Property LoadDataTableData() As Boolean
        Get
            Return _bolRun
        End Get
        Set(ByVal value As Boolean)
            _bolRun = value

            If _bolRun Then
                If _dtTable IsNot Nothing Then

                    FillDataTableData(_dtTable)
                Else
                    _bolRun = False
                End If
            Else
                SearchGridNew.DataSource = Nothing
            End If

        End Set
    End Property

    Public Property LoadData() As Boolean 'Used to load the data in data grid
        Get
            Return _bolRun
        End Get
        Set(ByVal value As Boolean)
            _bolRun = value
            If _bolRun = True Then

                If _TableQuery = "" Or _HelpField = "" Or _TableName = "" Then
                    If _TableQuery = "" Then
                        MsgBox("Please write Query... !")
                    ElseIf _HelpField = "" Then
                        MsgBox("Please Give Help Field.. .!")
                    ElseIf _TableName = "" Then
                        MsgBox("Please Give Table Name.. .!")
                    End If
                    _bolRun = False
                Else
                    FillData(_TableQuery, _HelpField, _TableName)
                End If
            Else
                SearchGridNew.DataSource = Nothing
            End If
        End Set
    End Property

    Public Property HelpField() As String 'Gets or Sets the Field name on which help is to be given.
        Get
            Return _HelpField
        End Get
        Set(ByVal Value As String)
            _HelpField = Value
        End Set
    End Property

    Public Property TableName() As String 'Gets or Sets the table name
        Get
            Return _TableName
        End Get
        Set(ByVal Value As String)
            _TableName = Value
        End Set
    End Property

    Public Property dtTable() As DataTable
        Get
            Return _dtTable
        End Get
        Set(ByVal value As DataTable)
            _dtTable = value
        End Set
    End Property

    Public Property TableQuery() As String 'Gets or Sets the table query
        Get
            Return _TableQuery
        End Get
        Set(ByVal Value As String)
            _TableQuery = Value
        End Set
    End Property


    Private Sub FillDataTableData(ByVal dtbPassTable As DataTable)

        Try
            dtview = New DataView(dtbPassTable)

            Column = dtbPassTable.Columns.Count
            Call ShowDataInGrid(_HelpField)
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub FillData(ByVal Query As String, ByVal Field As String, ByVal Table As String)

        Dim oGetData As New Business.GetRecordSet
        Dim dtb As New DataTable

        Try
            dtb = oGetData.OpenRecordSet(Query)
            dtview = New DataView(dtb)
            Column = dtb.Columns.Count
            Call ShowDataInGrid(_HelpField)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub ShowDataInGrid(ByVal PassField As String)

        Dim myList As New List(Of String)()
        Dim strFilter As String = String.Empty

        Try

            If txtSearch.Text <> "" Then

                If strColumnType = "system.string" Then
                    If ObjInfoCtl.RecordSearchType = CONST_RECORD_SEARCHTYPE_SMART Then
                        dtview.RowFilter = PassField & " Like '%" & txtSearch.Text & "%'"
                    Else
                        dtview.RowFilter = PassField & " Like '" & txtSearch.Text & "%'"
                    End If
                Else
                    If Val(txtSearch.Text) <> 0 Then
                        dtview.RowFilter = PassField & " = " & txtSearch.Text & ""
                    Else
                        dtview.RowFilter = ""
                    End If

                End If
            Else
                dtview.RowFilter = " 1 = 1 "
            End If

            SearchGridNew.ReadOnly = True
            SearchGridNew.DataSource = dtview

            txtTotalRecords.Text = dtview.Count & " Records"

            'Dim searchIndex As Integer = 0
            'SearchGridNew.ClearSelection()
            'For Each row As DataGridViewRow In SearchGridNew.Rows
            '    For Each cell As DataGridViewCell In row.Cells
            '        If CStr(cell.Value).Contains(txtSearch.Text) Then
            '            If searchIndex = m_CurrentSearchIndex Then
            '                'This is the cell we want to select
            '                cell.Selected = True
            '            End If
            '            'Yellow background for all matches
            '            cell.Style.BackColor = Color.Yellow
            '            searchIndex += 1
            '        End If
            '    Next
            'Next
            'Dim someText As String = txtSearch.Text
            'Dim gridRow As Integer = 0
            'Dim gridColumn As Integer = 0
            'For Each Row As DataGridViewRow In SearchGridNew.Rows
            '    For Each column As DataGridViewColumn In SearchGridNew.Columns
            '        Dim cell As DataGridViewCell = (SearchGridNew.Rows(gridRow).Cells(gridColumn))
            '        If cell.Value.ToString.ToLower.Contains(someText.ToLower) Then
            '            cell.Style.BackColor = Color.Yellow
            '        End If
            '        gridColumn += 1
            '    Next column
            '    gridColumn = 0
            '    gridRow += 1
            'Next Row

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtSearch_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearch.Enter
        Dim position As Integer = txtSearch.Text.Length
        txtSearch.Select(position, position)
    End Sub

    Private Sub txtSearch_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            Call SearchGridNew_DoubleClick(sender, e)
        ElseIf e.KeyCode = Keys.Down Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        ShowDataInGrid(_HelpField)
    End Sub

    Private Sub SearchGridNew_ColumnHeaderMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles SearchGridNew.ColumnHeaderMouseClick
        strColumnType = dtview.ToTable().Columns(e.ColumnIndex).DataType.ToString.ToLower

        If strColumnType = "system.string" Then
            _HelpField = "[" & dtview.ToTable().Columns(e.ColumnIndex).ToString() & "]"
        Else
            _HelpField = dtview.ToTable().Columns(e.ColumnIndex).ToString()
        End If

        txtSearch.Text = ""
        txtSearch.Focus()

    End Sub

    Private Sub SearchGridNew_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles SearchGridNew.DoubleClick

        Dim row(Column) As String

        If SearchGridNew.RowCount > 0 Then
            If SearchGridNew.CurrentRow IsNot Nothing Then
                Current_Row = SearchGridNew.CurrentRow.Index
            Else
                Current_Row = 0
            End If

            Dim i As Integer
            For i = 0 To Column - 1
                row(i) = CStr(IIf(IsDBNull(SearchGridNew.Item(i, Current_Row).Value), "", SearchGridNew.Item(i, Current_Row).Value))
            Next

            RaiseEvent SearchGridNew_Click(row)
            txtSearch.Text = ""

        End If

    End Sub

    Private Sub SearchGrid_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles SearchGridNew.KeyDown

        If e.KeyCode = Keys.Enter Then
            Dim row(Column) As String
            If SearchGridNew.RowCount > 0 Then
                Current_Row = SearchGridNew.CurrentRow.Index

                Dim i As Integer
                For i = 0 To Column - 1
                    row(i) = CStr(SearchGridNew.Item(i, Current_Row).Value)
                Next
                RaiseEvent SearchGridNew_Click(row)
                txtSearch.Text = ""
            End If

        End If
    End Sub

End Class