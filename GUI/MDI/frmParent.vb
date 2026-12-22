Imports Business
Imports Entities

Public Class frmParent

    Private Sub frmParent_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'Dim dtAccess As New DataTable
        'Dim OUserData As New Business.UserMenu


        'If ObjInfoCtl.UserCode = 1 Then
        '    AddGridHandler()
        'End If

        'If Not IsNothing(Me.Tag) AndAlso Not String.IsNullOrEmpty(Me.Tag) Then
        '    AddGridHandler()
        '    dtAccess = OUserData.SelectMenuByFormName(ObjInfoCtl.UserCode, Me.Tag)

        '    If dtAccess.Rows.Count > 0 Then
        '        If Not (dtAccess.Rows(0).Item("blnAdd")) Then
        '            SetButtonControl("btnAdd")
        '            SetSepratorControl("sepAdd")
        '        End If
        '        If Not (dtAccess.Rows(0).Item("blnEdit")) Then
        '            SetButtonControl("btnEdit")
        '            SetSepratorControl("sepEdit")
        '        End If
        '        If Not (dtAccess.Rows(0).Item("blnDelete")) Then
        '            SetButtonControl("btnDelete")
        '            SetSepratorControl("sepDelete")
        '        End If
        '        If Not (dtAccess.Rows(0).Item("blnView")) Then
        '            SetButtonControl("btnView")
        '            SetSepratorControl("sepView")
        '        End If
        '    End If
        'End If
    End Sub

    'Private Sub AddGridHandler()
    '    For Each ctl As Control In Me.Controls
    '        If Me.Controls.Count > 0 Then
    '            AddGridHandler(ctl)
    '        End If
    '    Next
    'End Sub

    'Private Sub AddGridHandler(ByVal objCtl As Control)

    '    If TypeOf (objCtl) Is DataGridView Then
    '        If (CType(objCtl, DataGridView).Name.ToLower() = "dgSearch".ToLower()) Then
    '            AddHandler CType(objCtl, DataGridView).CellDoubleClick, AddressOf dgSearch_CellDoubleClick
    '        End If
    '    End If
    '    For Each ctl As Control In objCtl.Controls
    '        If TypeOf (ctl) Is DataGridView Then
    '            If (CType(ctl, DataGridView).Name.ToLower() = "dgSearch".ToLower()) Then
    '                AddHandler CType(ctl, DataGridView).CellDoubleClick, AddressOf dgSearch_CellDoubleClick
    '            End If
    '        End If
    '        If ctl.Controls.Count > 0 Then
    '            AddGridHandler(ctl)
    '        End If
    '    Next
    'End Sub

    'Private Sub SetButtonControl(ByVal strName As String)
    '    For Each ctl As Control In Me.Controls
    '        If Me.Controls.Count > 0 Then
    '            SetButtonControl(strName, ctl)
    '        End If
    '    Next
    'End Sub

    'Private Sub SetButtonControl(ByVal strName As String, ByVal objCtl As Control)

    '    If TypeOf (objCtl) Is ToolStrip Then
    '        For i As Integer = 0 To CType(objCtl, ToolStrip).Items.Count - 1
    '            If (CType(objCtl, ToolStrip).Items(i).Name.ToLower() = strName.ToLower()) Then
    '                CType(objCtl, ToolStrip).Items(i).Visible = False
    '            End If
    '        Next
    '    End If
    '    If TypeOf (objCtl) Is DataGridView Then
    '        If strName.ToLower() = "btnEdit".ToLower() Then
    '            If (CType(objCtl, DataGridView).Name.ToLower() = "dgSearch".ToLower()) Then
    '                RemoveHandler CType(objCtl, DataGridView).CellDoubleClick, AddressOf dgSearch_CellDoubleClick
    '            End If
    '        End If
    '    End If


    '    For Each ctl As Control In objCtl.Controls

    '        If TypeOf (ctl) Is ToolStrip Then
    '            For i As Integer = 0 To CType(ctl, ToolStrip).Items.Count - 1
    '                If (CType(ctl, ToolStrip).Items(i).Name.ToLower() = strName.ToLower()) Then
    '                    CType(ctl, ToolStrip).Items(i).Visible = False
    '                End If
    '            Next
    '        End If

    '        If TypeOf (ctl) Is DataGridView Then
    '            If strName.ToLower = "btnEdit".ToLower() Then
    '                If (CType(ctl, DataGridView).Name.ToLower() = "dgSearch".ToLower()) Then
    '                    RemoveHandler CType(ctl, DataGridView).CellDoubleClick, AddressOf dgSearch_CellDoubleClick
    '                End If
    '            End If
    '        End If

    '        If ctl.Controls.Count > 0 Then
    '            SetButtonControl(strName, ctl)
    '        End If
    '    Next
    'End Sub

    'Private Sub SetSepratorControl(ByVal strName As String)
    '    For Each ctl As Control In Me.Controls
    '        If Me.Controls.Count > 0 Then
    '            SetSepratorControl(strName, ctl)
    '        End If
    '    Next
    'End Sub
    'Private Sub SetSepratorControl(ByVal strName As String, ByVal objCtl As Control)

    '    If TypeOf (objCtl) Is ToolStrip Then
    '        For i As Integer = 0 To CType(objCtl, ToolStrip).Items.Count - 1
    '            If (CType(objCtl, ToolStrip).Items(i).Name.ToLower() = strName.ToLower()) Then
    '                CType(objCtl, ToolStrip).Items(i).Visible = False
    '            End If
    '        Next
    '    End If

    '    For Each ctl As Control In objCtl.Controls
    '        If TypeOf (ctl) Is ToolStrip Then
    '            For i As Integer = 0 To CType(ctl, ToolStrip).Items.Count - 1
    '                If (CType(ctl, ToolStrip).Items(i).Name.ToLower() = strName.ToLower()) Then
    '                    CType(ctl, ToolStrip).Items(i).Visible = False
    '                End If
    '            Next
    '        End If

    '        If ctl.Controls.Count > 0 Then
    '            SetSepratorControl(strName, ctl)
    '        End If
    '    Next
    'End Sub

    'Public Overridable Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    'End Sub

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        'If e.KeyCode = Keys.Escape Then
        '    If MsgBox("Do You Want To Quit ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
        '        Me.Close()
        '        Me.Dispose()
        '    End If
        'End If
    End Sub

End Class