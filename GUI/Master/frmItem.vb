#Region " Imports "

Imports Business
Imports Entities

Imports System.IO
Imports System.Data.OleDb

#End Region

Public Class frmItem

    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_ITEM_CODE As Byte = 0
    Const GRID_COLUMN_ITEM_Cat As Byte = 1
    Const GRID_COLUMN_ITEM_NAME As Byte = 2
    Const GRID_COLUMN_CATEGORY As Byte = 3
    Const GRID_COLUMN_DEPARTMENT As Byte = 4
    Const GRID_COLUMN_BRAND As Byte = 5
    Const GRID_COLUMN_STYLE As Byte = 6
    Const GRID_COLUMN_PATTERN As Byte = 7

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Item
    Dim oEnt As New Entities.Item
    Dim dtbItem As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

     
    Dim oCustData As New Business.Customer
    Dim oCustEnt As New Entities.Customer

     Dim oItemCategoryData As New Business.ItemCategory
    Dim oItemCategoryEnt As New Entities.ItemCategory
 

    Dim dtbCust As New DataTable 
    Dim dtbItemCategory As New DataTable
     
    Dim bolItemCategoryHelp As Boolean = False
    
    Dim IsItemExist As Boolean

    Dim myDataView As DataView


    Dim strItemCategoryShortName As String
    Dim strBrandShortName As String
    Dim strPatternShortName As String
    Dim strStyleShortName As String

    Dim bolPanelHideByEscape As Boolean = False

    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
#End Region

#Region " Form_Load "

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

            dtbItem = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

           
            dtbItemCategory = oItemCategoryData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            
            txtItemCategory.Text = ""
            txtItemCategory.Tag = 0

            Call ResetControls()

            SetToolBarButton(frmMode.Add)
            If ObjInfoCtl.CompanyCode = 1 Then
                txtItemCategory.Text = "Pcs"
                txtItemCategory.Tag = 3
                txtName.Focus()   
            End If
            txtItemCategory.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frmCustomer_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form
             If bolItemCategoryHelp Then

                frmMaster = New frmItemCategory
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbItemCategory = oItemCategoryData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchControl.dtTable = dtbItemCategory
                    SearchControl.HelpField = "ItemCategoryName"
                    SearchControl.LoadDataTableData = True
                    SearchControl.SearchGridNew.Columns(0).Visible = False

                    SearchControl.txtSearch.Focus()
                    lblHelpName.Text = "Item Category Help"
                    lblInstructions.Text = "Press F7 To Add New Item Category"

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

    Public Sub ResetControls()
        With Me
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            .txtNameGujarati.Text = ""

            .txtShortName.Text = ""
            .txtName.Text = ""
            .txtPurchaseMRP.Text = Format(0, "#0.00")
            .txtDiscountPercentage.Text = Format(0, "#0.00")
            .txtDefaultMRP.Text = Format(0, "#0.00")

            .txtMinSellQty.Text = Format(1, "#0.00")
            .txtItemCategory.Text = ""
            picBillImage.BackgroundImage = Nothing
            strBrandShortName = ""
            strPatternShortName = ""
            strStyleShortName = ""

            TabControlMain.SelectedTab = TabControlMain.TabPages(0)



        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        btnEdit.Enabled = True
        btnSave.Enabled = True
        btnDelete.Enabled = True
        btnCancel.Enabled = True
        btnImport.Enabled = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False
            btnEdit.Enabled = False
            btnImport.Enabled = False

        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            btnSave.Enabled = False
            btnDelete.Enabled = False
            btnCancel.Enabled = False

        ElseIf mode = frmMode.View Then
            btnAdd.Enabled = False
            btnSave.Enabled = False
            btnCancel.Enabled = False


        End If
    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me

                'Bill Image
                If oEnt.BillImage IsNot Nothing Then
                    Using ms As New IO.MemoryStream(CType(oEnt.BillImage, Byte()))
                        Dim img As Image = Image.FromStream(ms)
                        picBillImage.BackgroundImage = img
                        picBillImage.BackgroundImageLayout = ImageLayout.Stretch
                    End Using
                End If

                .txtShortName.Text = oEnt.ShortName

                .txtName.Text = oEnt.Name
                .txtNameGujarati.Text = oEnt.ItemNameGujarati


                .txtItemCategory.Tag = oEnt.ItemCategoryCode
                oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oEnt.ItemCategoryCode)

                If oItemCategoryEnt IsNot Nothing Then
                    .txtItemCategory.Text = oItemCategoryEnt.Name
                Else
                    .txtItemCategory.Text = ""
                End If

                .txtPurchaseMRP.Text = Format(CDbl(oEnt.PatternCode), "#0.00")
                .txtDiscountPercentage.Text = Format(CDbl(oEnt.DiscountPercentage), "#0.00")
                .txtMinSellQty.Text = Format(CDbl(oEnt.MinSellQuantity), "#0.00")
                .txtDefaultMRP.Text = Format(CDbl(oEnt.DefaultMRP), "#0.00")
                .cmbCompany.SelectedValue = oEnt.CompanyCode
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then

                With oEnt

                    .ShortName = Trim(Me.txtShortName.Text)
                    .Name = Trim(Me.txtName.Text)
                    .ItemNameGujarati = Me.txtNameGujarati.Text
                    .BrandCode = 0
                    .DepartmentCode = 0
                    .ItemCategoryCode = Me.txtItemCategory.Tag
                    .StyleCode = 0
                    If txtPurchaseMRP.Text = "" Then
                        .PatternCode = 0
                    Else
                        .PatternCode = Me.txtPurchaseMRP.Text
                    End If
                    .DiscountPercentage = Me.txtDiscountPercentage.Text
                    .MinSellQuantity = Me.txtMinSellQty.Text
                    .DefaultMRP = Val(Me.txtDefaultMRP.Text)
                    .CompanyCode = cmbCompany.SelectedValue
                    .UserCode = ObjInfoCtl.UserCode
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)
                    'If ObjInfoCtl.CompanyCode = 4 Then
                    '    objDBError = oData.UpdateRecord(oEnt, True)
                    'End If

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        If dlgOpenFile.FileName <> "" AndAlso dlgOpenFile.FileName <> "OpenFileDialog1" Then


                            With oEnt
                                .BillImage = System.IO.File.ReadAllBytes(dlgOpenFile.FileName)
                                .Code = objDBError.ReturnCode
                            End With

                            objDBError = oData.UpdateBillImage(oEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Function
                                DialogResult = Windows.Forms.DialogResult.Cancel
                            End If
                        End If
                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If



                Else
                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(oEnt)
                    If dlgOpenFile.FileName <> "" AndAlso dlgOpenFile.FileName <> "OpenFileDialog1" Then
                        oEnt = oData.SelectSingleRecord(intSelectedCode)
                        With oEnt
                            .BillImage = System.IO.File.ReadAllBytes(dlgOpenFile.FileName)
                            .Code = intSelectedCode
                        End With

                        objDBError = oData.UpdateBillImage(oEnt)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Function
                            DialogResult = Windows.Forms.DialogResult.Cancel
                        End If
                    End If
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If

                End If
                txtItemCategory.Focus()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function

#End Region

#Region " Validate Data "

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True
        Dim dtCnt As New DataTable
        Dim oGet As New Business.GetRecordSet
        If txtItemCategory.Tag = 0 Then
            Call MsgBox("Please Select Item Category..!", MsgBoxStyle.Information, Me.Text)
            txtItemCategory.Focus()
            RetVal = False
            Return RetVal
        End If

        If txtName.Text = "" Then
            Call MsgBox("Please Enter Item Name..!", MsgBoxStyle.Information, Me.Text)
            txtName.Focus()
            RetVal = False
            Return RetVal
        End If

        If Val(txtMinSellQty.Text) = 0 Then
            Call MsgBox("Min. Sell Quantity Not Valid..!", MsgBoxStyle.Information, Me.Text)
            txtMinSellQty.Focus()
            RetVal = False
            Return RetVal
        End If
        'If bolAddRecord = True Then
        '    dtCnt = oGet.OpenRecordSet("select count(*) from mstitem where ShortName ='" & txtShortName.Text & "' and CompanyCode=" & ObjInfoCtl.CompanyCode & "")
        '    If dtCnt.Rows(0)(0).ToString > 0 Then
        '        RetVal = False
        '        Call MsgBox("Item Already Exists...!")
        '        Return RetVal
        '    End If
        'End If

        Return RetVal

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_ITEM_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_ITEM_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_ITEM_NAME, dgSearch.CurrentRow.Index).Value
            If ObjInfoCtl.UserType <> 0 Then
                MsgBox("Please contact admin for delete record")
                Exit Sub
            End If
            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                objDBError = oData.DeleteRecord(intSelectedCode)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    Call btnCancel_Click(sender, e)
                End If

            End If
        End If
    End Sub

#End Region

#Region "Cancel Click"


    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        'manthan
        ResetControls()
        TabControlMain.SelectTab(1)
        bolAddRecord = True
        bolEditRecord = False
        'ResetControls()

        'If bolAddRecord Then
        '    TabControlMain.SelectTab(0)
        '    SetToolBarButton(frmMode.Add)
        'Else
        '    TabControlMain.SelectTab(1)
        '    SetToolBarButton(frmMode.Search)
        'End If

        'bolAddRecord = True
        'bolEditRecord = False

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
            MsgBox("There are required fields in the Item!", MsgBoxStyle.Exclamation, Me.Text)
        End If

    End Sub
#End Region

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged

        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            Call LoadDataInGrid()

            If dtbItem.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)

            End If


            txtSearchItem.Focus()
        Else
            SetToolBarButton(frmMode.Add)
        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try

            dtbItem = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbItem)

            dgSearch.Columns(GRID_COLUMN_ITEM_CODE).DataPropertyName = dtbItem.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_ITEM_NAME).DataPropertyName = dtbItem.Columns("ItemName").ToString
            dgSearch.Columns(GRID_COLUMN_ITEM_Cat).DataPropertyName = dtbItem.Columns("MainCat").ToString
            dgSearch.Columns(GRID_COLUMN_CATEGORY).DataPropertyName = dtbItem.Columns("Category").ToString
            dgSearch.Columns(GRID_COLUMN_DEPARTMENT).DataPropertyName = dtbItem.Columns("Department").ToString
            dgSearch.Columns(GRID_COLUMN_BRAND).DataPropertyName = dtbItem.Columns("Brand").ToString
            dgSearch.Columns(GRID_COLUMN_STYLE).DataPropertyName = dtbItem.Columns("Style").ToString
            dgSearch.Columns(GRID_COLUMN_PATTERN).DataPropertyName = dtbItem.Columns("Pattern").ToString


            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()

        txtSearchItem.Enabled = True
        txtSearchItem.Text = ""
    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_ITEM_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_ITEM_CODE, e.RowIndex).Value)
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

    Private Sub txtDiscountPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscountPercentage.LostFocus
        txtDiscountPercentage.Text = Format(CDbl(txtDiscountPercentage.Text), "#0.00")
    End Sub


#Region " Help Button Click "

     

    Private Sub btnItemCategoryHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemCategoryHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
         
        bolItemCategoryHelp = True
       
        SearchControl.dtTable = dtbItemCategory
        SearchControl.HelpField = "ItemCategoryName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()

        lblHelpName.Text = "Item Category Help"
        lblInstructions.Text = "Press F7 To Add New Item Category"

    End Sub

      
#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        lblInstructions.Text = ""
         

        If bolItemCategoryHelp Then
            txtItemCategory.Tag = 0
            txtItemCategory.Text = ""
            strItemCategoryShortName = ""
            txtItemCategory.Focus()
            Exit Sub
        End If
         

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
         If bolItemCategoryHelp Then

            txtItemCategory.Tag = r(0)
            txtItemCategory.Text = r(1)
            strItemCategoryShortName = r(3)
            lblInstructions.Text = ""

            Call GenerateItemName()
            txtName.Focus()
             

        Else
            Exit Sub
        End If

        lblInstructions.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Check Item Exist "

    Private Sub CheckItemExist()

        'IsItemExist = oData.CheckItemExist(txtItemCategory.Tag, txtBrand.Tag, txtStyle.Tag, txtDepartment.Tag, txtPattern.Tag)

        'If Not IsItemExist Then

        '    txtName.Text = txtBrand.Text & " " & _
        '                   txtItemCategory.Text & _
        '                   IIf(txtStyle.Text <> "", " (", "") & txtStyle.Text & IIf(txtStyle.Text <> "", ")", "") & _
        '                   IIf(txtPattern.Text <> "", "(", "") & txtPattern.Text & IIf(txtPattern.Text <> "", ")", "")


        'Else
        '    Call MsgBox("Item Already Exist For Given Criteria....!", MsgBoxStyle.Information, Me.Text)
        '    btnDepartmentHelp.Focus()
        'End If
    End Sub

#End Region

#Region " Search Textbox Event "
    Private Sub txtSearchCat_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCat.TextChanged
        myDataView.RowFilter = "MainCat Like '%" & txtSearchCat.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub
    Private Sub txtSearchItem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchItem.TextChanged
        myDataView.RowFilter = "ItemName Like '%" & txtSearchItem.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

#Region " Refresh Button Click "

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click
          If bolItemCategoryHelp Then
            dtbItemCategory = oItemCategoryData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call btnItemCategoryHelp_Click(sender, e) 

        End If
    End Sub

#End Region

#Region " Generate Item Name "
    Private Sub GenerateItemName()
        Try


            '   txtShortName.Text = IIf(chkItemCategory.Checked, strItemCategoryShortName & " ", "")
            'txtName.Text = IIf(chkDepartment.Checked, txtDepartment.Text & " ", "") & IIf(chkItemCategory.Checked, txtItemCategory.Text & " ", "") & IIf(chkBrand.Checked, txtBrand.Text & " ", "") & IIf(chkStyle.Checked, txtStyle.Text & " ", "") & IIf(chkPattern.Checked, txtPattern.Text, "")

            txtName.Text = Trim(txtName.Text)
            '  txtShortName.Text = Trim(txtShortName.Text)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Help Button Got Focus Lost Focus "

    'Private Sub btnPatternHelp_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPatternHelp.GotFocus
    '    txtPattern.BackColor = Drawing.Color.NavajoWhite
    'End Sub
    'Private Sub btnPatternHelp_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPatternHelp.LostFocus
    '    txtPattern.BackColor = Drawing.Color.White
    'End Sub

    'Private Sub btnItemCategoryHelp_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnItemCategoryHelp.GotFocus
    '    txtItemCategory.BackColor = Drawing.Color.NavajoWhite
    'End Sub
    'Private Sub btnItemCategoryHelp_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnItemCategoryHelp.LostFocus
    '    txtItemCategory.BackColor = Drawing.Color.White
    'End Sub

    'Private Sub btnDepartmentHelp_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDepartmentHelp.GotFocus
    '    txtDepartment.BackColor = Drawing.Color.NavajoWhite
    'End Sub
    'Private Sub btnDepartmentHelp_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDepartmentHelp.LostFocus
    '    txtDepartment.BackColor = Drawing.Color.White
    'End Sub

    'Private Sub btnBrandHelp_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBrandHelp.GotFocus
    '    txtBrand.BackColor = Drawing.Color.NavajoWhite
    'End Sub
    'Private Sub btnBrandHelp_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBrandHelp.LostFocus
    '    txtBrand.BackColor = Drawing.Color.White
    'End Sub

    'Private Sub btnStyleHelp_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnStyleHelp.GotFocus
    '    txtStyle.BackColor = Drawing.Color.NavajoWhite
    'End Sub
    'Private Sub btnStyleHelp_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnStyleHelp.LostFocus
    '    txtStyle.BackColor = Drawing.Color.White
    'End Sub

#End Region

    Private Sub txtDefaultMRP_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDefaultMRP.Validated
        If Val(txtDefaultMRP.Text) > 0 Then
            txtDefaultMRP.Text = Format(Val(txtDefaultMRP.Text), "#0.00")
        Else
            txtDefaultMRP.Text = 0
        End If
    End Sub

#Region " Textbox Keyup "

    Private Sub txtItemCategory_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItemCategory.KeyUp

        If e.KeyCode <> Keys.Tab And txtItemCategory.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront() 
            bolItemCategoryHelp = True 

            SearchControl.dtTable = dtbItemCategory
            SearchControl.HelpField = "ItemCategoryName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtItemCategory.Text
            SearchControl.txtSearch.Focus()

            lblHelpName.Text = "Item Category Help"
            lblInstructions.Text = "Press F7 To Add New Item Category"
        End If
    End Sub
     
#End Region


    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then
             

            If bolItemCategoryHelp Then
                txtItemCategory.Text = ""
                txtItemCategory.Tag = 0
                txtItemCategory.Focus()
                Exit Sub
            End If
             

        End If

    End Sub

    Private Sub chkBrand_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkItemCategory.CheckedChanged
        Call GenerateItemName()
    End Sub


#Region " Import Click "
    Private Sub btnImport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnImport.Click
        pnlImport.Visible = True
        pnlImport.BringToFront()
        btnOpenPath.Focus()
    End Sub
#End Region

    Private Sub btnImportClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImportClose.Click
        pnlImport.Visible = False
        pnlImport.SendToBack()
    End Sub

#Region " Open Dialog Box "


    Private Sub btnOpenPath_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOpenPath.Click
        dlgOpenFile.Filter = "All Files (*.*)|*.*|Excel files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|XLS Files (*.xls)|*xls"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            txtFilePath.Text = dlgOpenFile.FileName
        Else
            txtFilePath.Text = dlgOpenFile.FileName
        End If
    End Sub

#End Region

    Private Sub btnImportProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImportProcess.Click

        Dim conn As OleDbConnection
        Dim dta As OleDbDataAdapter
        Dim dts As DataSet
        Dim excel As String

        Dim objDBError As New Business.DBError
        Dim dviewItems As DataView

        Try

            Dim fi As New FileInfo(dlgOpenFile.FileName)
            Dim FileName As String = dlgOpenFile.FileName

            excel = fi.FullName
            conn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excel + ";Extended Properties=Excel 12.0;")
            dta = New OleDbDataAdapter("Select * From [Sheet1$]", conn)
            dts = New DataSet
            dta.Fill(dts, "[Sheet1$]")

            For intLoop As Integer = 0 To dts.Tables(0).Rows.Count - 1
                With oEnt

                    .BrandCode = 0
                    If Not IsDBNull(dts.Tables(0).Rows(intLoop)("MRP")) Then
                        .DefaultMRP = dts.Tables(0).Rows(intLoop)("MRP")
                    Else
                        .DefaultMRP = 0
                    End If


                    'Department
                    .DepartmentCode = 0

                    .DiscountPercentage = 0

                    If Not IsDBNull(dts.Tables(0).Rows(intLoop)("ItemCategoryName")) Then


                        dviewItems = New DataView(dtbItemCategory)
                        dviewItems.RowFilter = "ItemCategoryName Like '%" & dts.Tables(0).Rows(intLoop)("ItemCategoryName") & "%'"

                        If dviewItems.Count > 0 Then
                            .ItemCategoryCode = dviewItems.Item(0)("ItemCategoryCode")
                        Else
                            .ItemCategoryCode = 0
                            If dts.Tables(0).Rows(intLoop)("ItemCategoryName") <> "" Then
                                oItemCategoryEnt = New Entities.ItemCategory
                                With oItemCategoryEnt
                                    .Name = dts.Tables(0).Rows(intLoop)("ItemCategoryName")
                                    .BarCodeStyle = CONST_BARCODESTYLE_SAME
                                    .ShortName = ""
                                    .UOMCode = 1
                                    .UserCode = ObjInfoCtl.UserCode
                                End With

                                objDBError = oItemCategoryData.InsertRecord(oItemCategoryEnt)
                                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then

                                Else
                                    .ItemCategoryCode = objDBError.ReturnCode
                                    dtbItemCategory = oItemCategoryData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
                                End If
                            End If

                        End If
                    Else
                        .ItemCategoryCode = 0
                    End If

                    'If Not IsDBNull(dts.Tables(0).Rows(intLoop)("PartyCode")) Then
                    '    .ItemNameGujarati = dts.Tables(0).Rows(intLoop)("PartyCode")
                    'End If
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .MinSellQuantity = 1
                    If Not IsDBNull(dts.Tables(0).Rows(intLoop)("Name")) Then
                        .Name = dts.Tables(0).Rows(intLoop)("Name")
                    Else
                        .Name = ""
                    End If 
                    .PatternCode = 0
                    If Not IsDBNull(dts.Tables(0).Rows(intLoop)("HSNCODE")) Then
                        .ShortName = dts.Tables(0).Rows(intLoop)("HSNCODE")
                    Else
                        .ShortName = ""
                    End If
                    .StyleCode = 0 
                    .UserCode = ObjInfoCtl.UserCode 
                End With

                objDBError = oData.InsertRecord(oEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox(objDBError.ErrorDesc)
                    Exit For
                End If

            Next

            conn.Close()

            Call MsgBox("File Imported Successfully...!")
            pnlImport.SendToBack()
            pnlImport.Visible = False

            Call LoadDataInGrid()
            txtSearchItem.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
     
      
    Private Sub txtSearchCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchCode.TextChanged

        myDataView.RowFilter = "Category Like '%" & txtSearchCode.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub btnItemCat_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemCat.Click
        Dim frm As New frmItemCategory
        frm.Show()
    End Sub

#Region " Image Get Set Clear "

    Private Sub btnSelectImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelectImage.Click
        dlgOpenFile.Filter = "Image Files|*.jpg"
        dlgOpenFile.FileName = ""

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picBillImage.BackgroundImage = Image.FromFile(dlgOpenFile.FileName)
            picBillImage.BackgroundImageLayout = ImageLayout.Stretch
        Else
            picBillImage.BackgroundImage = Nothing
        End If
    End Sub

    Private Sub btnClearImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearImage.Click
        picBillImage.BackgroundImage = Nothing
    End Sub
 
    Private Sub btnEnlargeBillImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEnlargeBillImage.Click
        picViewLargeImage.BackgroundImage = picBillImage.BackgroundImage
        picViewLargeImage.BackgroundImageLayout = ImageLayout.Stretch
        grpViewEnlarge.Visible = True
        grpViewEnlarge.BringToFront()
    End Sub


#End Region

    Private Sub txtDiscountPercentage_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDiscountPercentage.TextChanged

    End Sub
End Class