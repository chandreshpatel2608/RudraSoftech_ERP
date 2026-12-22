#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmCompany

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_COMPANY_CODE As Byte = 0
    Const GRID_COLUMN_COMPANY_NAME As Byte = 1

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Company
    Dim oEnt As New Entities.Company

    Dim dtbCompany As DataTable

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City


    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim myDataView As DataView
    Dim bolPanelHideByEscape As Boolean = False

#End Region

#Region " Form_Load "
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            Call ResetControls()
            If ObjInfoCtl.NoOfCompaniesLicence = 1 Then
                SetToolBarButton(frmMode.Edit)
                intSelectedCode = ObjInfoCtl.CompanyCode
                Call GetRecordDetail(ObjInfoCtl.CompanyCode)
                bolAddRecord = False
                bolEditRecord = True

            Else
                SetToolBarButton(frmMode.Add)
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F7 Then
            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            frmMaster = New frmCity
            dlgResult = frmMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then
                frmMaster.Close()
                frmMaster.Dispose()


                SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
                SearchControl.HelpField = "CityName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False
                SearchControl.txtSearch.Focus()
                lblHelpName.Text = " City Help"
            End If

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

    Public Sub ResetControls()
        With Me

            .txtShortName.Text = ""

            .txtName.Text = ""
            .txtCity.Tag = 0
            .txtCity.Text = ""

            .txtAddress1.Text = ""
            .txtAddress2.Text = ""
            .txtPinCode.Text = ""

            .txtPhoneNo.Text = ""
            .txtMobileNo.Text = ""
            .txtEmailID.Text = ""
            .txtWebSite.Text = ""
            .txtSTNo.Text = ""
            .txtCSTNo.Text = ""
            .txtSalesBillFileName.Text = "SalesBill.rdlc"
            .txtWholeSaleBillFileName.Text = "WholeSalesBill.rdlc"
            .txtPanNo.Text = ""

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .cmbPrintMode.SelectedIndex = CONST_PRINT_MODE_WINDOWS
            .txtShortName.Focus()

            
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
            ' btnCancelSeparator.Visible = False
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

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbBankDetailData As New DataTable


        Try

            oEnt = oData.SelectSingleRecord(intPassCode)

            With Me

                .txtShortName.Text = oEnt.ShortName

                .txtName.Text = oEnt.Name

                .txtAddress1.Text = oEnt.Address1

                .txtAddress2.Text = oEnt.Address2

                .txtCity.Tag = oEnt.CityCode

                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)
                If oCityEnt IsNot Nothing Then
                    .txtCity.Text = oCityEnt.Name
                Else
                    .txtCity.Text = ""
                End If

                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo
                .txtEmailID.Text = oEnt.EmailID
                .txtWebSite.Text = oEnt.WebSite
                .txtSTNo.Text = oEnt.STNo
                .txtCSTNo.Text = oEnt.CSTNo

                .txtSalesBillFileName.Text = oEnt.SalesBillFileName
                .txtWholeSaleBillFileName.Text = oEnt.WholeSaleBillFileName
                .cmbPrintMode.SelectedIndex = oEnt.PrintMode
                .txtPanNo.Text = oEnt.PanNo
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

        If txtSalesBillFileName.Text = "" Or txtWholeSaleBillFileName.Text = "" Then
            Call MsgBox("Please Enter Sales Bill File Name..!", MsgBoxStyle.Information, Me.Text)

            txtSalesBillFileName.Focus()
            RetVal = False
            Return RetVal
        End If

        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try
            If ValidateData() Then


                With oEnt

                    .ShortName = Me.txtShortName.Text

                    .Name = Me.txtName.Text

                    .Address1 = Me.txtAddress1.Text

                    .Address2 = Me.txtAddress2.Text

                    .CityCode = Me.txtCity.Tag
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo.Text
                    .MobileNo = Me.txtMobileNo.Text

                    .EmailID = Me.txtEmailID.Text
                    .WebSite = Me.txtWebSite.Text
                    .STNo = Me.txtSTNo.Text
                    .CSTNo = Me.txtCSTNo.Text
                    .SalesBillFileName = txtSalesBillFileName.Text
                    .WholeSaleBillFileName = txtWholeSaleBillFileName.Text
                    .PrintMode = Me.cmbPrintMode.SelectedIndex
                    .PanNo = Me.txtPanNo.Text
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else

                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        Call ResetControls()

                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                Else
                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(oEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Update record has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)

                        If ObjInfoCtl.NoOfCompaniesLicence <> 1 Then
                            Call ResetControls()
                        End If
                        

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_COMPANY_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_COMPANY_CODE, dgSearch.CurrentRow.Index).Value)

        If intSelectedCode > 1 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_COMPANY_NAME, dgSearch.CurrentRow.Index).Value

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
        Else
            Call MsgBox("Default Company Can Not Be Deleted...!", MsgBoxStyle.Information, Me.Text)
        End If
    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        ' platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        ResetControls()
        TabControlMain.SelectTab(1)
        'SetToolBarButton(frmMode.Search)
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
        If ObjInfoCtl.NoOfCompaniesLicence <> 1 Then
            SetToolBarButton(frmMode.Add)
            bolAddRecord = True
            bolEditRecord = False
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

            dtbCompany = oData.SelectAllRecord()

            myDataView = New DataView(dtbCompany)

            dgSearch.Columns(GRID_COLUMN_COMPANY_CODE).DataPropertyName = dtbCompany.Columns("CompanyCode").ToString
            dgSearch.Columns(GRID_COLUMN_COMPANY_NAME).DataPropertyName = dtbCompany.Columns("CompanyName").ToString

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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_COMPANY_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_COMPANY_CODE, e.RowIndex).Value)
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

    Private Sub tabSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabSearch.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
    End Sub

    Private Sub txtCity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCity.KeyUp
        If e.KeyCode <> Keys.Tab And txtCity.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCity.Text

            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"
            lblInstructions.Text = "Press F7 To Add New City"

        End If
    End Sub

#Region " Search Control Grid Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        txtCity.Tag = r(0)
        txtCity.Text = r(1)
        txtPinCode.Focus()
        lblInstructions.Text = ""

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region

#Region " Help Close Event "

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        txtCity.Focus()
    End Sub

#End Region
    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            txtCity.Text = ""
            txtCity.Tag = 0
            txtCity.Focus()
            Exit Sub
        End If

    End Sub
    
    Private Sub Label11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label11.Click

    End Sub
End Class