#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmUDFTemplate

    Inherits frmParent

#Region "Constant For Detail Grid "
    Const CONST_GRID_ROWSTATUS As Byte = 0
    Const CONST_GRID_CODE As Byte = 1
    Const CONST_GRID_FIELD_CODE As Byte = 2
    Const CONST_GRID_FIELD_NAME As Byte = 3
    Const CONST_GRID_SEQUENCENO As Byte = 4
#End Region

#Region " Private Properties & Methods "

    Dim oData As New Business.UDFTemplateDetail
    Dim oEnt As New Entities.UDFTemplateDetail
    Dim dtbData As DataTable

    Dim oFieldsData As New Business.Fields
    Dim oFieldsEnt As New Entities.Fields
    Dim dtbFields As New DataTable

    Dim oTemplateData As New Business.UDFTemplate
    Dim oTemplateEnt As New Entities.UDFTemplate
    Dim dtbTemplate As New DataTable

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim bolCompanyHelp As Boolean = False
    Dim bolFieldsHelp As Boolean = False
    Dim bolTemplateHelp As Boolean = False

    Dim intTaxDetailCode As Integer
    Dim bolPanelHideByEscape As Boolean = False

#End Region

#Region " Form_Load "

    Private Sub frmItemCategory_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolFieldsHelp Then
                frmMaster = New frmFields
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbFields = oFieldsData.SelectAllRecord()

                    SearchControl.dtTable = dtbFields
                    SearchControl.HelpField = "FieldName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = " Field Help"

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

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbFields = oFieldsData.SelectAllRecord()
            dtbTemplate = oTemplateData.SelectAllRecord()

           

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            Call ResetControls()
            'Call ResetDetailControls()

            txtTemplate.Focus()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()

        With Me

            .txtTemplate.Tag = 0
            .txtTemplate.Text = ""
            .txtFields.Tag = 0
            .txtFields.Text = ""
            .dgFields.Rows.Clear()
            .dgFields.RowCount = 0

        End With
    End Sub

    Public Sub ResetDetailControls()
        With Me
            .txtFields.Tag = 0
            .txtFields.Text = ""
            txtFields.Focus()
        End With
    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail()
        Dim intI As Integer

        Try
            dgFields.RowCount = 0
            dgFields.Rows.Clear()

            dtbData = oData.SelectAllRecord(txtCompany.Tag, txtTemplate.Tag)

            If dtbData.Rows.Count > 0 Then

                dgFields.Rows.Add(dtbData.Rows.Count)

                For intI = 0 To dtbData.Rows.Count - 1
                    dgFields.Item(CONST_GRID_ROWSTATUS, intI).Value = GridRowStatus.Ideal
                    dgFields.Item(CONST_GRID_CODE, intI).Value = dtbData.Rows(intI)("Code")
                    dgFields.Item(CONST_GRID_FIELD_CODE, intI).Value = dtbData.Rows(intI)("FieldCode")
                    dgFields.Item(CONST_GRID_FIELD_NAME, intI).Value = dtbData.Rows(intI)("FieldName")
                    dgFields.Item(CONST_GRID_SEQUENCENO, intI).Value = dtbData.Rows(intI)("SequenceNo")
                Next

            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Dim btyRowStatus As Byte

        Try

            For intLoop As Integer = 0 To dgFields.RowCount - 1

                btyRowStatus = dgFields.Item(CONST_GRID_ROWSTATUS, intLoop).Value

                Select Case btyRowStatus

                    Case GridRowStatus.Add

                        With oEnt
                            .CompanyCode = txtCompany.Tag
                            .FieldCode = dgFields.Item(CONST_GRID_FIELD_CODE, intLoop).Value
                            .FieldName = dgFields.Item(CONST_GRID_FIELD_NAME, intLoop).Value
                            .TemplateCode = txtTemplate.Tag
                            .SequenceNo = dgFields.Item(CONST_GRID_SEQUENCENO, intLoop).Value
                        End With

                        objDBError = oData.InsertRecord(oEnt)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("Save Data : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Function
                        End If

                    Case GridRowStatus.Delete

                        objDBError = oData.DeleteRecord(dgFields.Item(CONST_GRID_CODE, intLoop).Value)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("Detail Delete : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Function
                        End If

                    Case GridRowStatus.Ideal

                End Select

            Next

            Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
            DialogResult = Windows.Forms.DialogResult.OK
            Call ResetControls()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function

#End Region

#Region " Toolbar Button Events "

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Call SaveData()
    End Sub
#End Region

#End Region

#Region " Help Open for KeyUp "

    Private Sub txtCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCompany.KeyUp
        If e.KeyCode <> Keys.Tab Or e.KeyCode <> Keys.Enter Then

            If txtCompany.Text <> "" Then

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCompanyHelp = True
                bolFieldsHelp = False
                bolPanelHideByEscape = False
                bolTemplateHelp = False

                SearchControl.dtTable = dtbCompany
                SearchControl.HelpField = "CompanyName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False

                SearchControl.txtSearch.Text = txtCompany.Text

                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "Company Help"
                lblInstructions.Text = ""

            End If
        End If
    End Sub

    Private Sub txtFields_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFields.KeyUp
        If e.KeyCode <> Keys.Tab Or e.KeyCode <> Keys.Enter Then

            If txtFields.Text <> "" Then

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCompanyHelp = False
                bolFieldsHelp = True
                bolPanelHideByEscape = False
                bolTemplateHelp = False

                SearchControl.dtTable = dtbFields
                SearchControl.HelpField = "FieldName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False

                SearchControl.txtSearch.Text = txtFields.Text

                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "Field Help"
                lblInstructions.Text = ""

            End If
        End If
    End Sub

    Private Sub txtTemplate_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTemplate.KeyUp
        If e.KeyCode <> Keys.Tab Or e.KeyCode <> Keys.Enter Then

            If txtTemplate.Text <> "" Then

                pnlHelpGrid.Visible = True
                pnlHelpGrid.BringToFront()

                bolCompanyHelp = False
                bolFieldsHelp = False
                bolPanelHideByEscape = False
                bolTemplateHelp = True

                SearchControl.dtTable = dtbTemplate
                SearchControl.HelpField = "TemplateName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False

                SearchControl.txtSearch.Text = txtTemplate.Text

                SearchControl.txtSearch.Focus()
                lblHelpName.Text = "Template Help"
                lblInstructions.Text = ""

            End If
        End If
    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolCompanyHelp Then

            txtCompany.Focus()

        ElseIf bolFieldsHelp Then
            txtFields.Tag = 0
            txtFields.Text = ""
            txtFields.Focus()
        ElseIf bolTemplateHelp Then
            txtTemplate.Tag = 0
            txtTemplate.Text = ""
            txtTemplate.Focus()
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchControl_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolCompanyHelp Then
            txtCompany.Tag = r(0)
            txtCompany.Text = r(1)
            txtTemplate.Focus()

        ElseIf bolTemplateHelp Then

            txtTemplate.Tag = r(0)
            txtTemplate.Text = r(1)

            Call GetRecordDetail()

            txtFields.Focus()

        ElseIf bolFieldsHelp Then
            txtFields.Tag = r(0)
            txtFields.Text = r(1)

            btnDetailAdd.Focus()
        End If
    End Sub

#End Region


#Region " Grid Detail Add "

    Private Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click
        Dim dbError As New Business.DBError
        Dim intRowPosition As Integer
        Try
            If txtFields.Tag > 0 Then
                dgFields.Rows.Add(1)
                intRowPosition = dgFields.RowCount - 1

                dgFields.Item(CONST_GRID_ROWSTATUS, intRowPosition).Value = GridRowStatus.Add
                dgFields.Item(CONST_GRID_CODE, intRowPosition).Value = 0
                dgFields.Item(CONST_GRID_FIELD_CODE, intRowPosition).Value = txtFields.Tag
                dgFields.Item(CONST_GRID_FIELD_NAME, intRowPosition).Value = txtFields.Text
                dgFields.Item(CONST_GRID_SEQUENCENO, intRowPosition).Value = intRowPosition + 1

                Call ResetDetailControls()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Grid KeyDown Event "
    Private Sub dgFields_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgFields.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dgFields.Item(CONST_GRID_ROWSTATUS, dgFields.CurrentRow.Index).Value = GridRowStatus.Delete
                dgFields.Rows(dgFields.CurrentRow.Index).Visible = False
            End If
        End If
    End Sub

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged

        If bolPanelHideByEscape Then

            If bolFieldsHelp Then
                txtFields.Text = ""
                txtFields.Tag = 0
                txtFields.Focus()
                Exit Sub
            End If

            If bolTemplateHelp Then
                txtTemplate.Text = ""
                txtTemplate.Tag = 0
                txtTemplate.Focus()
                Exit Sub
            End If
        End If

    End Sub

End Class