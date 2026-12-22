#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmSalesMan
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_SALESMAN_CODE As Byte = 0
    Const GRID_COLUMN_SALESMAN_NAME As Byte = 1

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.SalesMan
    Dim oEnt As New Entities.Salesman
    Dim dtbSalesman As DataTable

    Dim oCityEnt As New Entities.City
    Dim oCityData As New Business.City

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Salesman Code

    Dim SalesManCode As String
    Dim SalesManCodePrefix As String
    Dim SalesManCodeSufix As String
    Dim SalesManCodeDigit As Byte
    Dim SalesManCodeFormat As String

    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType


    Dim myDataView As DataView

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

            Call ResetControls()

            SetToolBarButton(frmMode.Add)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub frmSalesman_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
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

                SearchControl.txtSearch.Text = ""
                SearchControl.txtSearch.Focus()
                lblHelpName.Text = " City Help"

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

    Public Sub ResetControls()
        With Me
            .txtName.Text = ""

            .txtAddress1.Text = ""

            .txtAddress2.Text = ""
            .txtAddress2.Text = ""

            .txtCity.Tag = 0
            .txtCity.Text = ""

            .txtPinCode.Text = ""
            .txtPhoneNo.Text = ""
            .txtMobileNo.Text = ""
            .txtEmailID.Text = ""
            .cmbCommissionOn.SelectedIndex = CONST_COMMISSION_ON_PROFIT
            .txtCommission.Text = 0
            .txtMonthlyTarget.Text = 0
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)

            Call GetMaxSalesManCode()

        End With
    End Sub

    Private Sub GetMaxSalesManCode()
        Dim intI As Byte
        Try

            OVoucherEnt = oVoucherData.SelectSingleRecord(0, CONST_VOUCHERTYPE_MASTER_SALESMAN)

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    SalesManCodePrefix = .Prefix
                    SalesManCodeSufix = .Sufix
                    SalesManCodeDigit = .Digit
                    SalesManCodeFormat = "#"
                    For intI = 1 To SalesManCodeDigit
                        SalesManCodeFormat = SalesManCodeFormat & "0"
                    Next

                End With


                SalesManCode = Format(CInt(oData.SelectMaxSalesManCode()), SalesManCodeFormat)


                txtSalesManCode.Text = SalesManCodePrefix.Trim & SalesManCode & SalesManCodeSufix.Trim


            Else
                MessageBox.Show("VoucherType Records Not Found For Supplier..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        ' btnAddSeparator.Visible = True
        btnEdit.Enabled = True
        ' btnEditSeparator.Visible = True
        btnSave.Enabled = True
        ' btnSaveSeparator.Visible = True
        btnDelete.Enabled = True
        '  btnDeleteSeparator.Visible = True
        btnCancel.Enabled = True
        ' btnCancelSeparator.Visible = True
        btnPrint.Enabled = True
        ' btnPrintSeperator.Visible = True

        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Enabled = False
            '    btnAddSeparator.Visible = False
            btnEdit.Enabled = False
            '   btnEditSeparator.Visible = False
            btnDelete.Enabled = False
            '  btnDeleteSeparator.Visible = False

            btnPrint.Enabled = False
            ' btnPrintSeperator.Visible = False

        ElseIf mode = frmMode.Search Then
            btnEdit.Enabled = False
            'btnEditSeparator.Visible = False
            btnSave.Enabled = False
            'btnSaveSeparator.Visible = False
            btnDelete.Enabled = False
            'btnDeleteSeparator.Visible = False
            btnCancel.Enabled = False
            'btnCancelSeparator.Visible = False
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
        Try
            oEnt = oData.SelectSingleRecord(intPassCode)
            With Me

                .txtSalesManCode.Text = oEnt.SalesManCodePrefix & oEnt.SalesManCode & oEnt.SalesManCodeSufix

                .txtName.Text = oEnt.Name
                .txtAddress1.Text = oEnt.Address1
                .txtAddress2.Text = oEnt.Address2
                '.cmbCity.SelectedValue = oEnt.CityCode
                .txtCity.Tag = oEnt.CityCode
                oCityEnt = oCityData.SelectSingleRecord(oEnt.CityCode)
                If oCityEnt IsNot Nothing Then
                    txtCity.Text = oCityEnt.Name
                Else
                    txtCity.Text = ""
                End If

                .txtPinCode.Text = oEnt.PinCode
                .txtPhoneNo.Text = oEnt.PhoneNo
                .txtMobileNo.Text = oEnt.MobileNo
                .txtEmailID.Text = oEnt.EmailID
                .cmbCommissionOn.SelectedIndex = oEnt.CommissionOn
                .txtCommission.Text = oEnt.Commission
                .txtMonthlyTarget.Text = Format(oEnt.MonthlyTarget, "#0.00")
                .cmbCompany.SelectedValue = oEnt.CompanyCode
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function ValidateData() As Boolean
        Dim RetVal As Boolean = True

        If txtCity.Text = "" Then
            Call MsgBox("Please Select City..!", MsgBoxStyle.Information, Me.Text)

            txtCity.Focus()
            RetVal = False
            Return RetVal
        End If
        If txtName.Text = "" Then
            Call MsgBox("Please Enter Name..!", MsgBoxStyle.Information, Me.Text)
            Return RetVal
            txtName.Focus()
            RetVal = False
        End If

        If Val(txtMonthlyTarget.Text) = 0 Then
            txtMonthlyTarget.Text = 0
        End If

        Return RetVal

    End Function

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError

        Try

            If ValidateData() Then

                With oEnt

                    .SalesManCodePrefix = SalesManCodePrefix
                    .SalesManCode = SalesManCode
                    .SalesManCodeSufix = SalesManCodeSufix
                    .Name = Me.txtName.Text
                    .Address1 = Me.txtAddress1.Text
                    .Address2 = Me.txtAddress2.Text
                    .CityCode = Me.txtCity.Tag
                    .PinCode = Me.txtPinCode.Text
                    .PhoneNo = Me.txtPhoneNo.Text
                    .MobileNo = Me.txtMobileNo.Text
                    .EmailID = Me.txtEmailID.Text
                    .CommissionOn = Me.cmbCommissionOn.SelectedIndex
                    .Commission = CDbl(Me.txtCommission.Text)
                    .MonthlyTarget = CDbl(Me.txtMonthlyTarget.Text)
                    .CompanyCode = cmbCompany.SelectedValue
                End With

                If bolAddRecord Then

                    objDBError = oData.InsertRecord(oEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Salesman", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, "Supplier", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
                        DialogResult = Windows.Forms.DialogResult.OK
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

        intSelectedCode = CInt(Me.dgSalesman.Item(GRID_COLUMN_SALESMAN_CODE, dgSalesman.CurrentRow.Index).Value)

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

        intSelectedCode = CInt(Me.dgSalesman.Item(GRID_COLUMN_SALESMAN_CODE, dgSalesman.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSalesman.Item(GRID_COLUMN_SALESMAN_NAME, dgSalesman.CurrentRow.Index).Value

            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                objDBError = oData.DeleteRecord(intSelectedCode)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    Call LoadDataInGrid()
                    'manthan
                    If dgSalesman.Rows.Count > 0 Then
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

#Region " Print Click"

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim strSql As String
        Dim dtbPrintMasterData As New DataTable
        Dim oGetData As New Business.GetRecordSet
        Try
            strSql = "Select   mstSalesman.Code as Code, " & _
                     "         mstSalesman.Name as Name, " & _
                     "         mstSalesman.Address1 As Address1, " & _
                     "         mstSalesman.Address2 As Address2, " & _
                     "         mstSalesman.CityCode As CityCode, " & _
                     "         ISnull(mstCity.Name,'') AS City, " & _
                     "         ISnull(mstState.Name,'')AS State, " & _
                     "         mstSalesman.PinCode, " & _
                     "         mstSalesman.PhoneNo, " & _
                     "         mstSalesman.MobileNo, " & _
                     "         mstSalesman.EmailID, " & _
                     "         mstSalesman.Commission, " & _
                     "         mstSalesman.CommissionOn, " & _
                     "         mstSalesman.SalesManCode, " & _
                     "         mstSalesman.SalesManCodeSufix, " & _
                     "         mstSalesman.SalesManCodePrefix, " & _
                     "         mstSalesman.MonthlyTarget " & _
                     "From     mstSalesman" & _
                     "         LEFT JOIN mstCity on mstSalesman.CityCode = mstCity.Code" & _
                     "         LEFT JOIN mstState on mstCity.StateCode = mstState.Code" & _
                     " ORDER  BY  mstSalesman.SalesManCode"

            dtbPrintMasterData = oGetData.OpenRecordSet(strSql)

            If dtbPrintMasterData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_MASTER_SALESMAN.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_SALESMAN.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_MASTER_SALESMAN.rdlc"
                End If

                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_MASTER_SALESMAN.rdlc"

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_MASTER_DATA", dtbPrintMasterData))
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#End Region

#Region "Control Events"

    Private Sub TabControlMain_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControlMain.SelectedIndexChanged

        If TabControlMain.SelectedTab.Text = TabControlMain.TabPages(1).Text Then
            Call LoadDataInGrid()
            If dgSalesman.Rows.Count > 0 Then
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
        'manthan
        Dim intColCount As Integer
        Try
            dtbSalesman = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            myDataView = New DataView(dtbSalesman)

            For Each column As DataColumn In dtbSalesman.Columns
                dgSalesman.Columns(intColCount).DataPropertyName = dtbSalesman.Columns(intColCount).ToString
                intColCount += 1
            Next
            dgSalesman.DataSource = myDataView
            'dgSalesman.Focus()
            txtSearchSalesMan.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'Dim intI As Integer
        'Try
        '    dtbSalesman = New DataTable
        '    dtbSalesman = oData.SelectAllRecord()
        '    If dtbSalesman.Rows.Count > 0 Then
        '        dgSalesman.Rows.Clear()
        '        dgSalesman.Columns(GRID_COLUMN_SALESMAN_CODE).DataPropertyName = dtbSalesman.Columns("SalesmanCode").ToString
        '        dgSalesman.Columns(GRID_COLUMN_SALESMAN_NAME).DataPropertyName = dtbSalesman.Columns("SalesmanName").ToString


        '        For intI = 0 To dtbSalesman.Rows.Count - 1
        '            dgSalesman.Rows.Add(dtbSalesman.Rows(intI)("SalesmanCode"), _
        '                               dtbSalesman.Rows(intI)("SalesmanName") _
        '                               )

        '        Next
        '        SetToolBarButton(frmMode.Search)
        '        dgSalesman.Focus()
        '    Else
        '        MessageBox.Show("No Records Found", "Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '        dgSalesman.RowCount = 0
        '        dgSalesman.Rows.Clear()
        '    End If

        ' Catch ex As Exception
        '    MessageBox.Show(ex.Message)
        'End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
    End Sub

    Private Sub dgSalesman_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSalesman.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSalesman.Item(GRID_COLUMN_SALESMAN_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSupplier_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSalesman.CellDoubleClick
        'manthan
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSalesman.Item(GRID_COLUMN_SALESMAN_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(intSelectedCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If
        End If
    End Sub

    Private Sub dgSupplier_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgSalesman.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnEdit_Click(sender, e)
        ElseIf e.KeyCode = Keys.Delete Then
            Me.btnDelete_Click(sender, e)
        End If
    End Sub
#End Region

#Region " Help Button Click "
    Private Sub btnCityHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If ObjInfoCtl.dtbCityHelp.Rows.Count > 0 Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"

        Else
            Call MsgBox("No Records Found for City...!!!")
            Exit Sub
        End If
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
#End Region

#Region " Exit Help Button Click "
    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        txtCity.Text = ""
        txtCity.Tag = 0
        'btnCityHelp.Focus()
        txtCity.Focus()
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

        txtPinCode.Focus()

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


    End Sub
#End Region


    Private Sub txtSearchSalesMan_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchSalesMan.TextChanged
        myDataView.RowFilter = "SalesManName Like '%" & txtSearchSalesMan.Text & "%' "
        dgSalesman.DataSource = myDataView
    End Sub


    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then
            txtCity.Text = ""
            txtCity.Tag = 0
            'btnCityHelp.Focus()
            txtCity.Focus()
            Exit Sub
        End If

       

    End Sub


End Class