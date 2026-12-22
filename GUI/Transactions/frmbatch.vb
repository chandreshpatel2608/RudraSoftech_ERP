#Region " Imports "
Imports System.Net.Mail
Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.Configuration.ConfigurationManager
Imports System.Collections.Generic
Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Drawing.Imaging
Imports System.Drawing.Printing
Imports System.Net
#End Region


Public Class frmbatch
    Dim MyDClass As New MyDataClass
    Dim P_K As New ArrayList(5)
    Dim P_V As New ArrayList(5)
    'Printing 
    Dim m_streams As IList(Of IO.Stream)
    Dim ps As Printing.PrinterSettings ' populated with a return from a PrintDialog
    Dim m_currentPageIndex As Integer

#Region " Constants For Grid "
    Dim intForm As Integer 
    Const GRID_COLUMN_Rowstatus As Byte = 0
    Const GRID_COLUMN_CODE As Byte = 1
    Const GRID_COLUMN_NAME As Byte = 2
    Const GRID_COLUMN_Model As Byte = 3
#End Region

#Region " Private Properties & Methods "
    'Document No Variables
    Dim intVoucherType As Integer
    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim intSelectedCode As Integer


    Dim dtbSale As New DataTable

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim myDataView As DataView

#End Region

#Region " Form_Load "

    Private Sub frmDepartment_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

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
    End Sub

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            Call ResetControls()
            SetToolBarButton(frmMode.Add)
            DocNo()
            Dim dt As New DataTable
            dt = get_Datatable("select  DISTINCT Name +' '+ BARCODE AS Name,Code   from mstTagItem WHERE BARCODE <> '0' AND  IsDeleted <> 1")
            cmbItem.DataSource = dt
            cmbItem.DisplayMember = "Name"
            cmbItem.ValueMember = "Code"
            cmbItem.SelectedIndex = 0
            dt = New DataTable
            dt = get_Datatable("select  DISTINCT Name,Code   from mstItem")
            cmbFinal.DataSource = dt
            cmbFinal.DisplayMember = "Name"
            cmbFinal.ValueMember = "Code"
            cmbFinal.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub ResetControls()
        With Me
            TabControlMain.SelectedTab = TabControlMain.TabPages(0)
            .txtQuantity.Text = ""
            .txtGross.Text = ""
            .txtSrNo.Text = ""
            DocNo()
        End With
    End Sub

    Public Sub SetToolBarButton(ByVal mode As frmMode)
        btnAdd.Enabled = True
        '   btnAddSeparator.Visible = True
        btnEdit.Enabled = True
        '  btnEditSeparator.Visible = True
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
            ' btnSaveSeparator.Visible = False
            btnCancel.Enabled = False
            ' btnCancelSeparator.Visible = False
        End If
    End Sub

#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try
            Dim dt As New DataTable
            Dim i As Integer
            dt = StartUp.get_Datatable("SELECT tranHeader.code,tranHeader.gross,tranDetail.ItemCode,tranDetail.Qty,tranHeader.dat,tranHeader.item,mstTagItem.Name FROM tranDetail INNER JOIN tranHeader ON tranDetail.Code =tranHeader.id INNER JOIN mstTagItem ON tranDetail.ItemCode =mstTagItem.Code WHERE tranHeader.id =" & intPassCode)
            If dt.Rows.Count > 0 Then
                txtSrNo.Text = dt.Rows(0)("code").ToString
                dtpDate.Text = dt.Rows(0)("dat").ToString
                cmbFinal.Text = dt.Rows(0)("item").ToString
                txtGross.Text = dt.Rows(0)("gross").ToString
                If dt.Rows.Count > 0 Then

                    dgSales.RowCount = 0
                    dgSales.Rows.Clear()
                    dgSales.Rows.Add(dt.Rows.Count)

                    For i = 0 To dt.Rows.Count - 1
                        dgSales.Item(0, i).Value = GridRowStatus.Ideal
                        dgSales.Item(1, i).Value = i + 1
                        dgSales.Item(2, i).Value = dt.Rows(i)("ItemCode")
                        dgSales.Item(4, i).Value = dt.Rows(i)("Qty")
                        dgSales.Item(3, i).Value = dt.Rows(i)("Name")
                    Next
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean
        Dim i As Integer = 0
        Try

            If bolEditRecord Then
                P_K.Clear()
                P_V.Clear()
                P_K.Add("@Code")
                P_V.Add(intSelectedCode)
                i = MyDClass.SPExecute("Batch_Delete", P_K, P_V)
            End If
            P_K.Clear()
            P_V.Clear()
            P_K.Add("@SrNo")
            P_V.Add(txtSrNo.Text)
            P_K.Add("@DocumentDate")
            P_V.Add(Format(CDate(dtpDate.Text), "yyyy-MM-dd"))
            P_K.Add("@Item")
            P_V.Add(cmbFinal.Text)
            P_K.Add("@ItemCode")
            P_V.Add(cmbFinal.SelectedValue)
            P_K.Add("@Gross")
            P_V.Add(txtGross.Text)


            '  If bolAddRecord Then
            i = MyDClass.SPExecute("Batch_ADD", P_K, P_V)
            Dim dt As New DataTable
            dt = get_Datatable("select max(id)  from tranHeader")
            'Insert Sales Records
            For IntX As Integer = 0 To dgSales.Rows.Count - 1

                If dgSales.Item(0, IntX).Value <> GridRowStatus.Delete Then
                    P_K.Clear()
                    P_V.Clear()
                    P_K.Add("@Code")
                    P_V.Add(dt.Rows(0)(0).ToString())
                    P_K.Add("@itemcode")
                    P_V.Add(dgSales.Item(2, IntX).Value)
                    P_K.Add("@qty")
                    P_V.Add(dgSales.Item(4, IntX).Value)
                    i = MyDClass.SPExecute("Batchdetail_ADD", P_K, P_V)
                End If
            Next
            Call MsgBox("Record Added Successfully...!", MsgBoxStyle.Information, Me.Text)
            DialogResult = Windows.Forms.DialogResult.OK
            Call ResetControls()
            bolAddRecord = True
            bolEditRecord = False

            'Else


            'i = MyDClass.SPExecute("Batch_Update", P_K, P_V)
            'Call MsgBox("Record Updated Successfully...!", MsgBoxStyle.Information, Me.Text)
            'DialogResult = Windows.Forms.DialogResult.OK
            'Call ResetControls()

            'bolAddRecord = True
            'bolEditRecord = False

            'End If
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
        DocNo()
        Call ResetControls()

    End Sub
    Private Sub DocNo()

        P_K.Clear()
        P_V.Clear()
        Dim dt As New DataTable
        dt = MyDClass.Get_Result("GetMaxBillNo", P_K, P_V)
        txtSrNo.Text = CInt(dt.Rows(0)(0).ToString())
    End Sub
#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click

        intSelectedCode = CInt(Me.dgSearch.Item(0, dgSearch.CurrentRow.Index).Value)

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


        intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CODE, dgSearch.CurrentRow.Index).Value)


        If intSelectedCode > 0 Then
            Dim dlgResult As DialogResult
            Dim strName As String = Me.dgSearch.Item(GRID_COLUMN_NAME, dgSearch.CurrentRow.Index).Value

            dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If dlgResult = DialogResult.Yes Then
                P_K.Clear()
                P_V.Clear()

                P_K.Add("@Code")
                P_V.Add(intSelectedCode)
                Dim i As Integer = 0

                i = MyDClass.SPExecute("Batch_Delete", P_K, P_V)

                If dgSearch.Rows.Count > 0 Then
                    SetToolBarButton(frmMode.View)
                Else
                    SetToolBarButton(frmMode.Search)
                End If
                Call LoadDataInGrid()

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
            MsgBox("There are required fields in the Designation!", MsgBoxStyle.Exclamation, Me.Text)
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
            dtbSale = New DataTable
            P_K.Clear()
            P_V.Clear()

            dtbSale = MyDClass.Get_Result("mstBatch_All", P_K, P_V)

            myDataView = New DataView(dtbSale)
            dgSearch.Columns(0).DataPropertyName = dtbSale.Columns("id").ToString
            dgSearch.Columns(1).DataPropertyName = dtbSale.Columns("code").ToString
            dgSearch.Columns(2).DataPropertyName = dtbSale.Columns("item").ToString
            dgSearch.Columns(3).DataPropertyName = dtbSale.Columns("Gross").ToString
            dgSearch.Columns(4).DataPropertyName = dtbSale.Columns("dat").ToString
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
            intSelectedCode = CInt(Me.dgSearch.Item(GRID_COLUMN_CODE, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        If e.RowIndex >= 0 Then
            'If ObjInfoCtl.UserType = 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(0, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                bolAddRecord = False
                bolEditRecord = True
                Call GetRecordDetail(intSelectedCode)
                TabControlMain.SelectTab(0)
                SetToolBarButton(frmMode.Edit)
            End If
            'End If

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


    Public Sub New(ByVal int As Integer)
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
        If int = 0 Then
            intForm = 0
        Else
            intForm = 1
        End If

        'Add any initialization after the InitializeComponent() call

    End Sub
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub


#Region " Search Textbox Event "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged
        myDataView.RowFilter = "item Like '%" & txtSearchName.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub PlatinumTextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtsNo.TextChanged
        Try
            If txtsNo.Text = "" Then
                dgSearch.DataSource = myDataView
            Else
                myDataView.RowFilter = "code = " & txtsNo.Text & ""
                dgSearch.DataSource = myDataView
            End If
        Catch ex As Exception

        End Try


    End Sub
#End Region

    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click
        Dim intRowPosition As Integer
        Dim objDBError As New Business.DBError

        If cmbItem.Text = "" Then
            MsgBox("Please Enter Item...", MsgBoxStyle.OkOnly, "Item Required.")
            Exit Sub
        End If
        dgSales.Rows.Add(1)

        intRowPosition = dgSales.Rows.Count - 1

        dgSales.Item(0, intRowPosition).Value = GridRowStatus.Add
        dgSales.Item(3, intRowPosition).Value = cmbItem.Text
        dgSales.Item(1, intRowPosition).Value = dgSales.RowCount
        dgSales.Item(2, intRowPosition).Value = cmbItem.SelectedValue
        dgSales.Item(4, intRowPosition).Value = txtQuantity.Text
        dgSales.FirstDisplayedScrollingRowIndex = dgSales.RowCount - 1

        Call CalculateNetBillAmount()
        Call ResetDetailControl()
    End Sub
    Private Sub CalculateNetBillAmount()
        Dim dblGridTotalQuantity As Double
        For intI As Integer = 0 To dgSales.Rows.Count - 1
            dblGridTotalQuantity += CDbl(dgSales.Item(4, intI).Value)
        Next
        dgItemSummary.Columns(1).HeaderText = Format(dblGridTotalQuantity, "#0.00")
        txtGross.Text = dblGridTotalQuantity
    End Sub
    Private Sub ResetDetailControl()
        With Me
            .cmbItem.SelectedIndex = 0
            .txtQuantity.Text = Format(0, "#0.00")
            .cmbFinal.SelectedIndex = 0
        End With

    End Sub
    Private Sub btnItemHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemHelp.Click
        Dim dtbTagItem As New DataTable
        dtbTagItem = get_Datatable("select Name,Code  from mstitem")

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        SearchGrid.txtSearch.Text = ""
        SearchGrid.dtTable = dtbTagItem
        SearchGrid.HelpField = "Name"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(0).Visible = False
        SearchGrid.txtSearch.Focus()
    End Sub
    Private Sub txtItem_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            Call btnItemHelp_Click(sender, e)
            SearchGrid.txtSearch.Focus()
        End If
    End Sub
#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String)
        txtQuantity.Focus()
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

    Private Sub dtpDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDate.ValueChanged

    End Sub

    Private Sub dgSales_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellClick
        Try
            'If e.ColumnIndex = Cons_Grid_Detail_RecordDelete Then
            '    Call btnDetailDelete_Click(sender, e)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgSales_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgSales.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
        ElseIf e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then 
                dgSales.Item(0, dgSales.CurrentRow.Index).Value = GridRowStatus.Delete
                dgSales.Rows(dgSales.CurrentRow.Index).Visible = False
                CalculateNetBillAmount()
            End If
        End If
    End Sub
End Class
