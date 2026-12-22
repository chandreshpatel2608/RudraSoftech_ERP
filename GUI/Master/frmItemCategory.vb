#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmItemCategory

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_ITEMCATEGORY_CODE As Byte = 0
    Const GRID_COLUMN_ITEMCATEGORY_NAME As Byte = 1
    Const GRID_COLUMN_ITEMCATEGORY_UOM As Byte = 2
    Const GRID_COLUMN_ITEMCATEGORY_SHORTNAME As Byte = 3

#End Region

#Region "Constant For Tax Grid "
    Const GRID_TAX_ROWSTATUS As Byte = 0
    Const GRID_TAX_CODE As Byte = 1
    Const GRID_TAX_HEADERCODE As Byte = 2
    Const GRID_TAX_TAXCODE As Byte = 3
    Const GRID_TAX_TAXDETAILCODE As Byte = 4
    Const GRID_TAX_TAXNAME As Byte = 5
    Const GRID_TAX_PERCENTAGE As Byte = 6
    Const GRID_TAX_EFFECTIVEDATE As Byte = 7
#End Region

#Region "Constant For Size Grid "
    Const GRID_SIZE_ROWSTATUS As Byte = 0
    Const GRID_SIZE_CODE As Byte = 1
    Const GRID_SIZE_HEADERCODE As Byte = 2
    Const GRID_SIZE_SIZECODE As Byte = 3
    Const GRID_SIZE_NAME As Byte = 4
    Const GRID_SIZE_SELECTUNSELECT As Byte = 5
#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.ItemCategory
    Dim oEnt As New Entities.ItemCategory

    Dim oDetailData As New Business.ItemCategoryTaxDetail
    Dim oDetailEnt As New Entities.ItemCategoryTaxDetail
    Dim dtbTaxDetailData As DataTable


    Dim dtbItemCategory As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim dtbTaxMaster As DataTable
    Dim oDataTaxDetail As New Business.TaxDetail
    Dim oEntTaxDetail As New Entities.TaxDetail

    Dim myDataView As DataView

    Dim bolUOMHelp As Boolean = False
    Dim bolTaxHelp As Boolean = False

    Dim oUOMData As New Business.UOM
    Dim oUOMEnt As New Entities.UOM
    Dim dtbUOM As New DataTable

    Dim intTaxDetailCode As Integer
    Dim bolPanelHideByEscape As Boolean = False

    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
#End Region

#Region " Form_Load "

    Private Sub frmItemCategory_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then
            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolUOMHelp Then
                frmMaster = New frmUOM
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbUOM = oUOMData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchControl.dtTable = dtbUOM
                    SearchControl.HelpField = "UOMName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False


                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = " Unit Help"

                End If

            End If
        End If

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
        If e.Modifiers = Keys.Alt And e.KeyCode = Keys.X Then
            Me.Close()
            Me.Dispose()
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

            If dtbCompany IsNot Nothing Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .ValueMember = "CompanyCode"
                    .DisplayMember = "CompanyName"
                    .SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If
            dtbUOM = oUOMData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbTaxMaster = oDataTaxDetail.SelectAllTaxDetailRecords(ObjInfoCtl.CompanyCode)

            dgTaxDetail.Rows.Clear()
            dgTaxDetail.RowCount = 0

            Call ResetControls()
            Call ResetTaxDetailControls()


            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()

        With Me

            .txtName.Text = ""
            .txtUOM.Tag = 0
            .txtUOM.Text = ""
            .txtShortName.Text = ""
            .cmbBarCodeStyle.SelectedIndex = 0



            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .dtpEffectiveDate.Value = ObjInfoCtl.datYearStartDate

            .txtShortName.Focus()
            .txtShortName.Select()
            dgTaxDetail.RowCount = 0
            dgTaxDetail.Rows.Clear()
        End With
    End Sub

    Public Sub ResetTaxDetailControls()
        With Me
            .txtTax.Tag = 0
            .txtTax.Text = ""
            intTaxDetailCode = 0
            .txtTaxRate.Text = Format(0, "#0.00")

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
            '  btnCancelSeparator.Visible = False
        ElseIf mode = frmMode.View Then
            btnAdd.Enabled = False
            ' btnAddSeparator.Visible = False
            btnSave.Enabled = False
            'btnSaveSeparator.Visible = False
            btnCancel.Enabled = False
            ' btnCancelSeparator.Visible = False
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
                .txtShortName.Text = oEnt.ShortName
                .txtUOM.Tag = oEnt.UOMCode

                oUOMEnt = oUOMData.SelectSingleRecord(oEnt.UOMCode)
                If oUOMEnt IsNot Nothing Then
                    .txtUOM.Text = oUOMEnt.Name
                Else
                    .txtUOM.Text = ""
                End If

                .cmbBarCodeStyle.SelectedIndex = oEnt.BarCodeStyle
                .cmbCompany.SelectedValue = oEnt.CompanyCode
                dtbTaxDetailData = oDetailData.SelectAllRecordsForItemCategory(oEnt.Code)

                dgTaxDetail.RowCount = 0
                dgTaxDetail.Rows.Clear()

                If dtbTaxDetailData.Rows.Count > 0 Then

                    dgTaxDetail.Rows.Add(dtbTaxDetailData.Rows.Count)

                    For intI = 0 To dtbTaxDetailData.Rows.Count - 1
                        dgTaxDetail.Item(GRID_TAX_ROWSTATUS, intI).Value = 0
                        dgTaxDetail.Item(GRID_TAX_CODE, intI).Value = dtbTaxDetailData.Rows(intI)("Code")
                        dgTaxDetail.Item(GRID_TAX_HEADERCODE, intI).Value = dtbTaxDetailData.Rows(intI)("HeaderCode")
                        dgTaxDetail.Item(GRID_TAX_TAXCODE, intI).Value = dtbTaxDetailData.Rows(intI)("TaxCode")
                        dgTaxDetail.Item(GRID_TAX_TAXDETAILCODE, intI).Value = dtbTaxDetailData.Rows(intI)("TaxDetailCode")
                        dgTaxDetail.Item(GRID_TAX_TAXNAME, intI).Value = dtbTaxDetailData.Rows(intI)("TaxName")
                        dgTaxDetail.Item(GRID_TAX_PERCENTAGE, intI).Value = dtbTaxDetailData.Rows(intI)("TaxRate")
                        dgTaxDetail.Item(GRID_TAX_EFFECTIVEDATE, intI).Value = dtbTaxDetailData.Rows(intI)("EffectiveDate")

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
            Call MsgBox("Please Enter Item Category Name..!", MsgBoxStyle.Information, Me.Text)
            txtName.Focus()
            RetVal = False
            Return RetVal
        End If


        If txtUOM.Text = "" Then
            Call MsgBox("Please Enter Unit..!", MsgBoxStyle.Information, Me.Text)
            'btnUOMHelp.Focus()
            txtUOM.Focus()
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
                    .ShortName = Trim(Me.txtShortName.Text)
                    .Name = Trim(Me.txtName.Text)
                    .UOMCode = Me.txtUOM.Tag
                    .UserCode = ObjInfoCtl.UserCode
                    .BarCodeStyle = cmbBarCodeStyle.SelectedIndex
                    .CompanyCode = cmbCompany.SelectedValue
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode

                        For intLoop = 0 To dgTaxDetail.RowCount - 1
                            With oDetailEnt
                                .HeaderCode = intSelectedCode
                                .TaxCode = dgTaxDetail.Item(GRID_TAX_TAXCODE, intLoop).Value
                                .TaxDetailCode = dgTaxDetail.Item(GRID_TAX_TAXDETAILCODE, intLoop).Value
                                .TaxRate = dgTaxDetail.Item(GRID_TAX_PERCENTAGE, intLoop).Value
                                .EffectiveDate = dgTaxDetail.Item(GRID_TAX_EFFECTIVEDATE, intLoop).Value
                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Tax Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Function
                            End If
                        Next

                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        'If MsgBox("Do You Want To Keep Tax Detail ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then
                        '    dgTaxDetail.Rows.Clear()
                        '    dgTaxDetail.RowCount = 0
                        'End If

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

                        For intLoop = 0 To dgTaxDetail.RowCount - 1

                            btyRowStatus = dgTaxDetail.Item(GRID_TAX_ROWSTATUS, intLoop).Value

                            Select Case btyRowStatus

                                Case GridRowStatus.Add

                                    With oDetailEnt
                                        .HeaderCode = intSelectedCode
                                        .TaxCode = dgTaxDetail.Item(GRID_TAX_TAXCODE, intLoop).Value
                                        .TaxDetailCode = dgTaxDetail.Item(GRID_TAX_TAXDETAILCODE, intLoop).Value
                                        .TaxRate = dgTaxDetail.Item(GRID_TAX_PERCENTAGE, intLoop).Value
                                        .EffectiveDate = dgTaxDetail.Item(GRID_TAX_EFFECTIVEDATE, intLoop).Value
                                    End With

                                    objDBError = oDetailData.InsertRecord(oDetailEnt)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Tax Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If

                                Case GridRowStatus.Delete

                                    objDBError = oDetailData.DeleteRecord(dgTaxDetail.Item(GRID_TAX_CODE, intLoop).Value)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Tax Detail Delete : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If

                                Case GridRowStatus.Ideal

                            End Select

                        Next

                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        Call ResetTaxDetailControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                End If
            End If
            dgTaxDetail.RowCount = 0
            dgTaxDetail.Rows.Clear()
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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_ITEMCATEGORY_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_ITEMCATEGORY_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_ITEMCATEGORY_NAME, dgSearch.CurrentRow.Index).Value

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
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
        TabControlMain.SelectTab(1)
        ' SetToolBarButton(frmMode.Search)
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
            MsgBox("There are required fields in the Item Category!", MsgBoxStyle.Exclamation, Me.Text)
        End If

    End Sub
#End Region

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged

        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            Call LoadDataInGrid()

            If dtbItemCategory.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)

            End If

            txtSearchName.Focus()
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try
            dtbItemCategory = New DataTable
            dtbItemCategory = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbItemCategory)

            dgSearch.Columns(GRID_COLUMN_ITEMCATEGORY_CODE).DataPropertyName = dtbItemCategory.Columns("ItemCategoryCode").ToString
            dgSearch.Columns(GRID_COLUMN_ITEMCATEGORY_NAME).DataPropertyName = dtbItemCategory.Columns("ItemCategoryName").ToString
            dgSearch.Columns(GRID_COLUMN_ITEMCATEGORY_UOM).DataPropertyName = dtbItemCategory.Columns("UOMName").ToString
            dgSearch.Columns(GRID_COLUMN_ITEMCATEGORY_SHORTNAME).DataPropertyName = dtbItemCategory.Columns("ShortName").ToString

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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_ITEMCATEGORY_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_ITEMCATEGORY_CODE, e.RowIndex).Value)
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

        myDataView.RowFilter = "ItemCategoryName Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchUOM_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchUOM.TextChanged

        myDataView.RowFilter = "UOMName Like '%" & txtSearchUOM.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

#Region " Help Button Click Event "

    Private Sub btnUOMHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbUOM.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolUOMHelp = True
            bolTaxHelp = False


            SearchControl.dtTable = dtbUOM
            SearchControl.HelpField = "UOMName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " UOM Help"

        Else
            Call MsgBox("No Records Found for UOM...!!!")
            Exit Sub
        End If

    End Sub
    Private Sub txtUOM_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtUOM.KeyUp
        If e.KeyCode <> Keys.Tab And txtUOM.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolUOMHelp = True
            bolTaxHelp = False

            SearchControl.dtTable = dtbUOM
            SearchControl.HelpField = "UOMName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtUOM.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "UOM Help"
            lblInstructions.Text = ""

        End If
    End Sub

    Private Sub btnTaxHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dtbTaxMaster.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolUOMHelp = False

            bolTaxHelp = True

            SearchControl.dtTable = dtbTaxMaster
            SearchControl.HelpField = "TaxName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(1).Visible = False

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = " Tax Help"

        Else
            Call MsgBox("No Records Found for Tax...!!!")
            Exit Sub
        End If

    End Sub
    Private Sub txtTax_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTax.KeyUp
        If e.KeyCode <> Keys.Tab And txtTax.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolUOMHelp = False
            bolTaxHelp = True

            SearchControl.dtTable = dtbTaxMaster
            SearchControl.HelpField = "TaxName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.SearchGridNew.Columns(1).Visible = False

            SearchControl.txtSearch.Text = txtTax.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Tax Help"
            lblInstructions.Text = ""


        End If
    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolUOMHelp Then
            'btnUOMHelp.Focus()
            txtUOM.Focus()
        ElseIf bolTaxHelp Then
            'btnTaxHelp.Focus()
            txtTax.Focus()
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchControl_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolUOMHelp Then
            txtUOM.Tag = r(0)
            txtUOM.Text = r(1)
            txtTax.Focus()
            'btnTaxHelp.Focus()

        ElseIf bolTaxHelp Then

            txtTax.Tag = r(1)
            txtTax.Text = r(2)

            intTaxDetailCode = r(0)

            txtTaxRate.Text = Format(CDbl(r(3)), "#0.00")
            dtpEffectiveDate.Focus()

        End If
    End Sub
#End Region

#Region " Grid Detail Add "

    Private Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click
        Dim dbError As New Business.DBError
        Dim intRowPosition As Integer
        Try
            If txtTax.Tag > 0 Then
                dgTaxDetail.Rows.Add(1)
                intRowPosition = dgTaxDetail.RowCount - 1

                dgTaxDetail.Item(GRID_TAX_ROWSTATUS, intRowPosition).Value = GridRowStatus.Add
                dgTaxDetail.Item(GRID_TAX_CODE, intRowPosition).Value = 0

                If bolEditRecord Then
                    dgTaxDetail.Item(GRID_TAX_HEADERCODE, intRowPosition).Value = intSelectedCode
                Else
                    dgTaxDetail.Item(GRID_TAX_HEADERCODE, intRowPosition).Value = 0
                End If

                dgTaxDetail.Item(GRID_TAX_TAXCODE, intRowPosition).Value = txtTax.Tag
                dgTaxDetail.Item(GRID_TAX_TAXDETAILCODE, intRowPosition).Value = intTaxDetailCode
                dgTaxDetail.Item(GRID_TAX_TAXNAME, intRowPosition).Value = txtTax.Text
                dgTaxDetail.Item(GRID_TAX_PERCENTAGE, intRowPosition).Value = txtTaxRate.Text
                dgTaxDetail.Item(GRID_TAX_EFFECTIVEDATE, intRowPosition).Value = dtpEffectiveDate.Value

                Call ResetTaxDetailControls()

                'btnTaxHelp.Focus()
                txtTax.Focus()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Grid KeyDown Event "
    Private Sub dgTaxDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgTaxDetail.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dgTaxDetail.Item(GRID_TAX_ROWSTATUS, dgTaxDetail.CurrentRow.Index).Value = GridRowStatus.Delete
                dgTaxDetail.Rows(dgTaxDetail.CurrentRow.Index).Visible = False
            End If
        End If
    End Sub

#End Region

    Private Sub txtTaxRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTaxRate.Validated
        If Val(txtTaxRate.Text) > 0 Then
            txtTaxRate.Text = Format(CDbl(txtTaxRate.Text), "#0.00")
        Else
            Call MsgBox("Please Select Tax Rate...!")
            txtTaxRate.Text = ""
            txtTaxRate.Focus()
        End If
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolUOMHelp Then
                txtUOM.Text = ""
                txtUOM.Tag = 0
                txtUOM.Focus()
                Exit Sub
            End If

            If bolTaxHelp Then
                txtTax.Text = ""
                txtTax.Tag = 0
                txtTax.Focus()
                Exit Sub
            End If



        End If

    End Sub

    Private Sub btnItemCat_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemCat.Click
        Dim frm As New frmUOM
        frm.Show()
    End Sub
End Class