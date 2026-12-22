#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmCoupons

    Inherits frmParent

#Region " Constants For Grid "

    Const SEARCH_GRID_COLUMN_CODE As Byte = 0
    Const SEARCH_GRID_COLUMN_DOCUMENTDATE As Byte = 1
    Const SEARCH_GRID_COLUMN_DOCUMENTNO As Byte = 2
    Const SEARCH_GRID_COLUMN_FROMCOUPONNO As Byte = 3
    Const SEARCH_GRID_COLUMN_TOCOUPONNO As Byte = 4

#End Region

#Region "Constant For Detail Grid "
    Const DETAIL_GRID_CODE As Byte = 0
    Const DETAIL_GRID_COUPONNO As Byte = 1
    Const DETAIL_GRID_AMOUNT As Byte = 2

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.CouponHeader
    Dim oEnt As New Entities.CouponHeader

    Dim oDetailData As New Business.CouponDetail
    Dim oDetailEnt As New Entities.CouponDetail
    Dim dtbDetailData As DataTable

    Dim dtbSearch As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim myDataView As DataView

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

           

            Call ResetControls()
            Call ResetDetailControls()


            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()

        With Me
            .dgCouponDetail.Rows.Clear()
            .dgCouponDetail.RowCount = 0
            .txtDocumentNo.Text = Format(oData.GetDocumentNo(ObjInfoCtl.CompanyCode, ObjInfoCtl.YearCode), "#0000")
            .dtpDocumentDate.Value = Date.Today

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)

        End With
    End Sub

    Public Sub ResetDetailControls()
        With Me
            .txtFromCouponNo.Text = ""
            .txtToCouponNo.Text = ""
            .txtCouponAmount.Text = Format(0, "#0.00")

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

                .txtDocumentNo.Text = oEnt.DocumentNo
                .dtpDocumentDate.Value = oEnt.DocumentDate
                .txtFromCouponNo.Text = oEnt.FromCouponNo
                .txtToCouponNo.Text = oEnt.ToCouponNo
                .txtCouponAmount.Text = Format(oEnt.CouponAmount, "#0.00")

                dgCouponDetail.RowCount = 0
                dgCouponDetail.Rows.Clear()

                dtbDetailData = oDetailData.SelectAllRecord(intPassCode)

                If dtbDetailData.Rows.Count > 0 Then

                    dgCouponDetail.Rows.Add(dtbDetailData.Rows.Count)

                    For intI = 0 To dtbDetailData.Rows.Count - 1
                        dgCouponDetail.Item(DETAIL_GRID_CODE, intI).Value = dtbDetailData.Rows(intI)("Code")
                        dgCouponDetail.Item(DETAIL_GRID_COUPONNO, intI).Value = dtbDetailData.Rows(intI)("CouponCode")
                        dgCouponDetail.Item(DETAIL_GRID_AMOUNT, intI).Value = dtbDetailData.Rows(intI)("CouponAmount")

                    Next

                End If

            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True


        'If txtName.Text = "" Then
        '    Call MsgBox("Please Enter Item Category Name..!", MsgBoxStyle.Information, Me.Text)
        '    txtName.Focus()
        '    RetVal = False
        '    Return RetVal
        'End If


        'If txtUOM.Tag = 0 Then
        '    Call MsgBox("Please Enter Unit..!", MsgBoxStyle.Information, Me.Text)
        '    btnUOMHelp.Focus()
        '    RetVal = False
        '    Return RetVal
        'End If

        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim intLoop As Integer
        Dim btyRowStatus As Byte

        Try
            If ValidateData() Then


                With oEnt
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .CouponAmount = txtCouponAmount.Text
                    .DocumentDate = dtpDocumentDate.Value
                    .DocumentNo = txtDocumentNo.Text
                    .FromCouponNo = txtFromCouponNo.Text
                    .ToCouponNo = txtToCouponNo.Text
                    .UserCode = ObjInfoCtl.UserCode
                    .YearCode = ObjInfoCtl.YearCode
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        intSelectedCode = objDBError.ReturnCode

                        For intLoop = 0 To dgCouponDetail.RowCount - 1
                            With oDetailEnt
                                .HeaderCode = intSelectedCode
                                .CouponAmount = dgCouponDetail.Item(DETAIL_GRID_AMOUNT, intLoop).Value
                                .CouponCode = dgCouponDetail.Item(DETAIL_GRID_COUPONNO, intLoop).Value
                                .IssueStatus = 0
                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Coupon Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Function
                            End If
                        Next

                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()

                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                    'Else
                    '    oEnt.Code = intSelectedCode

                    '    objDBError = oData.UpdateRecord(oEnt)
                    '    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    '        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '        DialogResult = Windows.Forms.DialogResult.Cancel
                    '    Else

                    '        For intLoop = 0 To dgTaxDetail.RowCount - 1

                    '            btyRowStatus = dgTaxDetail.Item(GRID_TAX_ROWSTATUS, intLoop).Value

                    '            Select Case btyRowStatus

                    '                Case GridRowStatus.Add

                    '                    With oDetailEnt
                    '                        .HeaderCode = intSelectedCode
                    '                        .TaxCode = dgTaxDetail.Item(GRID_TAX_TAXCODE, intLoop).Value
                    '                        .TaxDetailCode = dgTaxDetail.Item(GRID_TAX_TAXDETAILCODE, intLoop).Value
                    '                        .TaxRate = dgTaxDetail.Item(GRID_TAX_PERCENTAGE, intLoop).Value
                    '                        .EffectiveDate = dgTaxDetail.Item(GRID_TAX_EFFECTIVEDATE, intLoop).Value
                    '                    End With

                    '                    objDBError = oDetailData.InsertRecord(oDetailEnt)
                    '                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    '                        MessageBox.Show("Tax Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '                        Exit Function
                    '                    End If

                    '                Case GridRowStatus.Delete

                    '                    objDBError = oDetailData.DeleteRecord(dgTaxDetail.Item(GRID_TAX_CODE, intLoop).Value)
                    '                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    '                        MessageBox.Show("Tax Detail Delete : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '                        Exit Function
                    '                    End If

                    '                Case GridRowStatus.Ideal

                    '            End Select

                    '        Next

                    '        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                    '        DialogResult = Windows.Forms.DialogResult.OK
                    '        Call ResetControls()

                    '        bolAddRecord = True
                    '        bolEditRecord = False
                    '    End If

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

        intSelectedCode = CInt(Me.dgSearch.Item(SEARCH_GRID_COLUMN_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(SEARCH_GRID_COLUMN_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(SEARCH_GRID_COLUMN_DOCUMENTNO, dgSearch.CurrentRow.Index).Value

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
            Call LoadDataInGrid()

            If dtbSearch.Rows.Count > 0 Then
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
            dtbSearch = New DataTable
            dtbSearch = oData.SelectAllRecord(ObjInfoCtl.CompanyCode, ObjInfoCtl.YearCode)

            myDataView = New DataView(dtbSearch)

            dgSearch.Columns(SEARCH_GRID_COLUMN_CODE).DataPropertyName = dtbSearch.Columns("Code").ToString
            dgSearch.Columns(SEARCH_GRID_COLUMN_DOCUMENTDATE).DataPropertyName = dtbSearch.Columns("DocumentDate").ToString
            dgSearch.Columns(SEARCH_GRID_COLUMN_DOCUMENTNO).DataPropertyName = dtbSearch.Columns("DocumentNo").ToString
            dgSearch.Columns(SEARCH_GRID_COLUMN_FROMCOUPONNO).DataPropertyName = dtbSearch.Columns("FromCouponNo").ToString
            dgSearch.Columns(SEARCH_GRID_COLUMN_TOCOUPONNO).DataPropertyName = dtbSearch.Columns("ToCouponNo").ToString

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
            intSelectedCode = CInt(Me.dgSearch.Item(SEARCH_GRID_COLUMN_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(SEARCH_GRID_COLUMN_CODE, e.RowIndex).Value)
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

#Region " Grid Detail Add "

    Private Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click
        Dim dbError As New Business.DBError
        Dim intRowPosition As Integer

        Dim intFromCouponNo As Integer
        Dim intToCouponNo As Integer

        Try
            intFromCouponNo = txtFromCouponNo.Text
            intToCouponNo = txtToCouponNo.Text

            If txtFromCouponNo.Text < txtToCouponNo.Text Then
                For intX As Integer = intFromCouponNo To intToCouponNo

                    dgCouponDetail.Rows.Add(1)
                    intRowPosition = dgCouponDetail.RowCount - 1

                    dgCouponDetail.Item(DETAIL_GRID_CODE, intRowPosition).Value = GridRowStatus.Add
                    dgCouponDetail.Item(DETAIL_GRID_COUPONNO, intRowPosition).Value = intX
                    dgCouponDetail.Item(DETAIL_GRID_AMOUNT, intRowPosition).Value = txtCouponAmount.Text


                Next

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

End Class
