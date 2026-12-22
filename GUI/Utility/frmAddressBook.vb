#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmAddressBook
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_CUSTOMER_CODE As Byte = 0
    Const GRID_COLUMN_CUSTOMER_NAME As Byte = 1
    Const GRID_COLUMN_CUSTOMER_MOBILENO As Byte = 2
    Const GRID_COLUMN_CUSTOMER_CITY As Byte = 3

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.Addressbook
    Dim oEnt As New Entities.AddressBook

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City
    Dim dtbCity As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Help Constants
    Dim bolCityHelp As Boolean = False

    Dim myDataView As DataView
    Dim dtbCustomerData As New DataTable

#End Region


#Region " Form_Load "

    Private Sub frmCustomer_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown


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

        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form


            frmMaster = New frmCity
            dlgResult = frmMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then

                frmMaster.Close()
                frmMaster.Dispose()

                dtbCity = oCityData.SelectAllCityHelp()

                SearchControl.dtTable = dtbCity
                SearchControl.HelpField = "CityName"
                SearchControl.LoadDataTableData = True
                SearchControl.SearchGridNew.Columns(0).Visible = False

                SearchControl.txtSearch.Text = ""
                SearchControl.txtSearch.Focus()
                lblHelpName.Text = " City Help"

            End If

        End If

    End Sub

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try


            dtbCity = oCityData.SelectAllCityHelp()

            Call ResetControls()

            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()
        With Me
            .txtName.Text = ""

            .txtCity.Text = ""
            .txtCity.Tag = 0

            .txtAddress1.Text = ""
            .txtAddress2.Text = ""

            .txtPinCode.Text = ""
            .txtPhoneNo1.Text = ""
            .txtMobileNo.Text = ""

            .txtEmailID.Text = ""
            .txtWebSite.Text = ""
            .txtName.Focus()

        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Visible = True
        btnAddSeparator.Visible = True
        btnEdit.Visible = True
        btnEditSeparator.Visible = True
        btnSave.Visible = True
        btnSaveSeparator.Visible = True
        btnDelete.Visible = True
        btnDeleteSeparator.Visible = True
        btnCancel.Visible = True
        btnCancelSeparator.Visible = True
        btnPrint.Visible = True
        btnPrintSeperator.Visible = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False

            btnPrint.Visible = False
            btnPrintSeperator.Visible = False

        ElseIf mode = frmMode.Search Then
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            'btnDelete.Visible = False
            'btnDeleteSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False
        ElseIf mode = frmMode.View Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False
        End If
    End Sub


#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)

            With Me


                .txtName.Text = oEnt.Name
                .txtCity.Tag = oEnt.CityCode

                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)

                If oCityEnt IsNot Nothing Then
                    .txtCity.Text = oCityEnt.Name
                Else
                    oCityEnt = New Entities.City
                    .txtCity.Text = ""
                End If

                .txtAddress1.Text = oEnt.Address1
                .txtAddress2.Text = oEnt.Address2
                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo1.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo


                .txtEmailID.Text = oEnt.EmailID
                .txtWebSite.Text = oEnt.WebSite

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

        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then

                With oEnt

                    .Name = Me.txtName.Text
                    .CityCode = Me.txtCity.Tag
                    .Address1 = Me.txtAddress1.Text
                    .Address2 = Me.txtAddress2.Text
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo1.Text
                    .MobileNo = Me.txtMobileNo.Text
                    .EmailID = Me.txtEmailID.Text
                    .WebSite = Me.txtWebSite.Text

                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Me.Close()
                        Me.Dispose()
                    Else
                        Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False
                    End If


                Else
                    oEnt.Code = intSelectedCode

                    objDBError = oData.UpdateRecord(oEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Me.Close()
                        Me.Dispose()
                    Else

                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                        Call ResetControls()
                        bolAddRecord = True
                        bolEditRecord = False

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_CODE, dgSearch.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_NAME, dgSearch.CurrentRow.Index).Value


            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                objDBError = oData.DeleteRecord(intSelectedCode)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Record Failed To Delete" & vbNewLine & _
                                    "Reason : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    Call LoadDataInGrid()
                End If

            End If
        End If
    End Sub

#End Region

#Region "Cancel Click"


    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        ResetControls()

        If bolAddRecord Then
            TabControlMain.SelectTab(0)
            SetToolBarButton(frmMode.Add)
        Else
            TabControlMain.SelectTab(1)
            SetToolBarButton(frmMode.Search)
        End If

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

    End Sub
#End Region

#End Region

#Region " Print Click"

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim strSql As String
        Dim dtbPrintMasterData As New DataTable
        Dim oGetData As New Business.GetRecordSet

        Try

            strSql = "SELECT	mstAddressBook.Code As Code, " & _
                     "          mstAddressBook.CustomerID as UniqueID, " & _
                     "          mstAddressBook.Name as Name, " & _
                     "          mstAddressBook.Address1 As Address1, " & _
                     "          mstAddressBook.Address2 AS Address2, " & _
                     "          mstAddressBook.CityCode As CityCode, " & _
                     "          ISNULL(mstCity.Name ,'') As City,  " & _
                     "          ISNULL(mstState.Name ,'') As State, " & _
                     "          mstAddressBook.PinCode As PinCode, " & _
                     "          mstAddressBook.PhoneNo, " & _
                     "          mstAddressBook.MobileNo, " & _
                     "          mstAddressBook.EmailID, " & _
                     "          mstAddressBook.Website " & _
                     "FROM      mstAddressBook " & _
                     "          LEFT JOIN mstCity ON mstAddressBook.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstState ON mstCity.StateCode = mstState.Code " & _
                     "ORDER BY  mstAddressBook.CustomerID"

            dtbPrintMasterData = oGetData.OpenRecordSet(strSql)

            If dtbPrintMasterData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_CUSTOMER.rdlc"
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_MASTER_CUSTOMER.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_CUSTOMER.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_MASTER_CUSTOMER.rdlc"
                End If

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_MASTER_DATA", dtbPrintMasterData))
                ShowViewer.Show()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged

        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then

            If ObjInfoCtl.dtbCustomerHelp.Rows.Count > 0 Then
                SetToolBarButton(frmMode.View)
            Else
                SetToolBarButton(frmMode.Search)

            End If

            Call LoadDataInGrid()

        Else
            SetToolBarButton(frmMode.Add)

        End If
    End Sub

#End Region

#Region "Search Tab"

    Private Sub LoadDataInGrid()

        Try
            dtbCustomerData = oData.SelectAllRecord()
            myDataView = New DataView(dtbCustomerData)

            dgSearch.Columns(GRID_COLUMN_CUSTOMER_CODE).DataPropertyName = dtbCustomerData.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_CUSTOMER_NAME).DataPropertyName = dtbCustomerData.Columns("Name").ToString
            dgSearch.Columns(GRID_COLUMN_CUSTOMER_CITY).DataPropertyName = dtbCustomerData.Columns("CityName").ToString
            dgSearch.Columns(GRID_COLUMN_CUSTOMER_MOBILENO).DataPropertyName = dtbCustomerData.Columns("MobileNo").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

        Call LoadDataInGrid()

        txtSearchMobileNo.Text = ""
        txtSearchCity.Text = ""
        txtSearchCustomer.Text = ""

    End Sub

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick

        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CUSTOMER_CODE, e.RowIndex).Value)
        If intSelectedCode > 0 Then
            bolAddRecord = False
            bolEditRecord = True
            Call GetRecordDetail(intSelectedCode)
            TabControlMain.SelectTab(0)
            SetToolBarButton(frmMode.Edit)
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

#Region " Help Button Click "

    Private Sub btnCityHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCityHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        SearchControl.dtTable = dtbCity
        SearchControl.HelpField = "CityName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "City Help"
        lblInstruction.Text = "Press F7 To Add New City"



    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


        txtCity.Text = ""
        txtCity.Tag = 0

        btnCityHelp.Focus()
        lblInstruction.Text = ""
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click


        txtCity.Tag = r(0)
        txtCity.Text = r(1)

        oCityEnt = oCityData.SelectSingleRecord(txtCity.Tag)

        If oCityEnt IsNot Nothing Then
            txtPinCode.Text = oCityEnt.PinCode
        Else
            txtPinCode.Text = ""
        End If

        lblInstruction.Text = ""
        txtPinCode.Focus()

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Search Textbox Event "

    Private Sub txtSearchCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCustomer.TextChanged


        myDataView.RowFilter = "Name Like '%" & txtSearchCustomer.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub


    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged

        myDataView.RowFilter = "CityName Like '%" & txtSearchCity.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchAcno_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchMobileNo.TextChanged

        myDataView.RowFilter = "MobileNo Like '%" & txtSearchMobileNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

#End Region

End Class