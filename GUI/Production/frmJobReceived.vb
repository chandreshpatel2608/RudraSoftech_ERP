#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms

Imports System.Collections.Generic

Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Drawing.Imaging
Imports System.Drawing.Printing

Imports System.Net

#End Region

Public Class frmJobReceived

    Inherits frmParent

#Region " Private Properties, Variable And Business Objects "

    Dim myDataView As DataView

    Dim oHeaderData As New Business.JobInHeader
    Dim oHeaderEnt As New Entities.JobInHeader
    Dim intJobOrderCode As Integer
    Dim strSecreatCode As String
    Dim strBarCode As String

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem

    Dim oJobOutHeaderData As New Business.JobOutHeader
    Dim oJobOutHeaderEnt As New Entities.JobOutHeader

    Dim oProductoinAccountData As New Business.Account
    Dim oProductoinAccountEnt As New Entities.Account
    Dim dtbProductionData As New DataTable

    Dim oJobOutNewProductionItemData As New Business.JobOutItemRecievedDetail
    Dim oJobOutNewProductionItemEnt As New Entities.JobOutItemRecievedDetail

    Dim oJobOutIssuedItemData As New Business.JobOutItemIssueDetail
    Dim oJobOutIssuedItemEnt As New Entities.JobOutItemIssueDetail

    Dim oJobInNewItemData As New Business.JobInNewItemDetail
    Dim oJobInNewItemEnt As New Entities.JobInNewItemDetail

    Dim oJobInReturnItemData As New Business.JobInReturnItemDetail
    Dim oJobInReturnItemEnt As New Entities.JobInReturnItemDetail

    Dim oWorkerData As New Business.Worker
    Dim oWorkerEnt As New Entities.Worker

    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType

    Dim oAccountSetup As New Business.AccountSetup
    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account

    Dim oItemData As New Business.Item
    Dim oItemEnt As New Entities.Item

    Dim oProcessData As New Business.Process
    Dim oProcessEnt As New Entities.Process

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size

    Dim oColorData As New Business.Color
    Dim oColorEnt As New Entities.Color

    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo

    Dim dtbPendingJobOutData As New DataTable
    Dim dtbItem As New DataTable
    Dim dtbWorker As New DataTable
    Dim dtbProcess As New DataTable
    Dim dtbSize As New DataTable
    Dim dtbColor As New DataTable
    Dim dtbDesignNo As New DataTable
    Dim dtbLotNo As New DataTable
    Dim dtbSeach As New DataTable

    Dim dtbJobOutNewProductionItemData As New DataTable
    Dim dtbJobOutIssuedItemData As New DataTable

    Dim dtbNewItemDetail As New DataTable
    Dim dtbReturnItemDetail As New DataTable

    Dim bolWorkerHelp As Boolean = False
    Dim bolToWorkerHelp As Boolean = False
    Dim bolSizeHelp As Boolean = False
    Dim bolColorHelp As Boolean = False
    Dim bolDesignNoHelp As Boolean = False
    Dim bolItemHelp As Boolean = False
    Dim bolJobIssueHelp As Boolean = False
    Dim bolNextProcessHelp As Boolean = False
    Dim bolLotNoHelp As Boolean = False
    Dim bolNewDesignNo As Boolean = False
    Dim bolProductionAcHelp As Boolean = False

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    Dim intSelectedCode As Integer

    Dim intVoucherType As Integer
    Dim btyEntryType As Byte

    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String
    Dim strDocumentNo As String

    Dim dblTotalCostingOfItemIssue As Double
    Dim dblPerQuantityCostingOfItemIssue As Double
    Dim dblAverageUsedQuantity As Double

    Dim intSizeSequenceNo As Integer

    'Ledger Posting
    Dim intProductionLedgerAccount As Integer
    Dim intCashLedgerAccount As Integer


    Dim dblDefaultLabourCharge As Double
    Dim strImageName As String = String.Empty

    'Printing 
    Dim m_streams As IList(Of IO.Stream)
    Dim ps As Printing.PrinterSettings ' populated with a return from a PrintDialog
    Dim m_currentPageIndex As Integer

    'Dim btyCalculateAverageQuantity As Byte
    Dim bolPanelHideByEscape As Boolean = False
#End Region

#Region " Constants For Grid "

    Const Cons_Grid_Search_Code As Byte = 0
    Const Cons_Grid_Search_DocumentDate As Byte = 1
    Const Cons_Grid_Search_DocumentNo As Byte = 2
    Const Cons_Grid_Search_Worker As Byte = 3
    Const Cons_Grid_Search_Amount As Byte = 4

#End Region

#Region " Constants For New Production Item Grid "
    Const Cons_Grid_Production_RowStatus As Byte = 0
    Const Cons_Grid_Production_Code As Byte = 1
    Const Cons_Grid_Production_HeaderCode As Byte = 2
    Const Cons_Grid_Production_JobOutItemReceivedDetailCode As Byte = 3
    Const Cons_Grid_Production_ItemCode As Byte = 4
    Const Cons_Grid_Production_ItemName As Byte = 5
    Const Cons_Grid_Production_DesignNoCode As Byte = 6
    Const Cons_Grid_Production_DesignNo As Byte = 7
    Const Cons_Grid_Production_LotNoCode As Byte = 8
    Const Cons_Grid_Production_LotNoName As Byte = 9
    Const Cons_Grid_Production_SizeCode As Byte = 10
    Const Cons_Grid_Production_Size As Byte = 11
    Const Cons_Grid_Production_ColorCode As Byte = 12
    Const Cons_Grid_Production_Color As Byte = 13
    Const Cons_Grid_Production_Quantity As Byte = 14
    Const Cons_Grid_Production_UsedQuantity As Byte = 15
    Const Cons_Grid_Production_ItemCost As Byte = 16
    Const Cons_Grid_Production_Labour As Byte = 17
    Const Cons_Grid_Production_AdditionalCharges As Byte = 18
    Const Cons_Grid_Production_NetCost As Byte = 19
    Const Cons_Grid_Production_TotalLabour As Byte = 20
    Const Cons_Grid_Production_MRP As Byte = 21
    Const Cons_Grid_Production_JobOrderDetailCode As Byte = 22
#End Region

#Region " Constants For Return Item Grid "
    Const Cons_Grid_Return_RowStatus As Byte = 0
    Const Cons_Grid_Return_Code As Byte = 1
    Const Cons_Grid_Return_HeaderCode As Byte = 2
    Const Cons_Grid_Return_JobOutItemIssueDetailCode As Byte = 3
    Const Cons_Grid_Return_ItemCode As Byte = 4
    Const Cons_Grid_Return_TagItemCode As Byte = 5
    Const Cons_Grid_Return_ItemName As Byte = 6
    Const Cons_Grid_Return_DesignNo As Byte = 7
    Const Cons_Grid_Return_Color As Byte = 8
    Const Cons_Grid_Return_IssueQuantity As Byte = 9
    Const Cons_Grid_Return_UsedQuantity As Byte = 10
    Const Cons_Grid_Return_ReturnQuantity As Byte = 11
    Const Cons_Grid_Return_IssueRate As Byte = 12
    Const Cons_Grid_Return_IssueAmount As Byte = 13
    Const Cons_Grid_Return_ItemStatus As Byte = 14
    Const Cons_Grid_Return_CalculateForAverageQuantity As Byte = 15
#End Region

#Region " Form Load Event "
    Private Sub frmJobReceived_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbWorker = oWorkerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbProcess = oProcessData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbProductionData = oProductoinAccountData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetHeaderControl()
            Call ResetProductionDetailControl()

            SetToolBarButton(frmMode.Add)

            dtpDocumentDate.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then

            Me.BackColor = Drawing.Color.LightGray
            Me.tabEntry.BackColor = Drawing.Color.LightGray
            Me.tabSearch.BackColor = Drawing.Color.LightGray
            Me.pnlHelpGrid.BackColor = Drawing.Color.LightGray
            Me.pnlSearch.BackColor = Drawing.Color.LightGray
            Me.pnlHeader.BackColor = Drawing.Color.LightGray


            btyEntryType = btyPassEntryType


            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
            End If

        Else

            Me.BackColor = Drawing.Color.RosyBrown

            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlHelpGrid.BackColor = Drawing.Color.RosyBrown
            Me.pnlSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlHeader.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
            End If

        End If

        If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_JOB_ORDER_IN)
            intVoucherType = CONST_VOUCHERTYPE_JOB_ORDER_IN
        Else
            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_JOB_ORDER_IN_OTHER)
            intVoucherType = CONST_VOUCHERTYPE_JOB_ORDER_IN_OTHER
        End If

        Call GetVoucherTypeDetail()

    End Sub

#End Region

#Region " Form Keydown Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form
        Try

        
            If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

                If bolAddRecord Then
                    Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
                    btyEntryType = CONST_ENTRYTYPE_ILLEGAL
                    Call GetVoucherTypeDetail()
                End If

            ElseIf e.KeyCode = Keys.F9 Then
                If bolAddRecord Then
                    Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
                    btyEntryType = CONST_ENTRYTYPE_LEGAL
                    Call GetVoucherTypeDetail()
                End If
            End If

            If e.KeyCode = Keys.F7 Then
                If bolNewDesignNo Then
                    frmMaster = New frmDesignNo
                    dlgResult = frmMaster.ShowDialog()

                    If dlgResult = Windows.Forms.DialogResult.OK Then

                        frmMaster.Close()
                        frmMaster.Dispose()

                        dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                        SearchGrid.dtTable = dtbDesignNo
                        SearchGrid.HelpField = "DesignNoName"
                        SearchGrid.LoadDataTableData = True
                        SearchGrid.SearchGridNew.Columns(0).Visible = False

                        SearchGrid.txtSearch.Focus()
                        lblHelpName.Text = "Design No Help"
                        lblInstruction.Text = "Press F7 To Add New Master Record"

                    End If
                    Exit Sub
                End If


                If bolColorHelp Then
                    frmMaster = New frmColor
                    dlgResult = frmMaster.ShowDialog()

                    If dlgResult = Windows.Forms.DialogResult.OK Then

                        frmMaster.Close()
                        frmMaster.Dispose()

                        dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                        SearchGrid.dtTable = dtbColor
                        SearchGrid.HelpField = "ColorName"
                        SearchGrid.LoadDataTableData = True
                        SearchGrid.SearchGridNew.Columns(0).Visible = False

                        SearchGrid.txtSearch.Focus()
                        lblHelpName.Text = "Color Help"
                        lblInstruction.Text = "Press F7 To Add New Master Record"

                    End If
                    Exit Sub
                End If
                
                If bolItemHelp Then
                    frmMaster = New frmItem
                    dlgResult = frmMaster.ShowDialog()

                    If dlgResult = Windows.Forms.DialogResult.OK Then

                        frmMaster.Close()
                        frmMaster.Dispose()

                        dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                        SearchGrid.dtTable = dtbItem
                        SearchGrid.HelpField = "ItemName"
                        SearchGrid.LoadDataTableData = True
                        SearchGrid.SearchGridNew.Columns(0).Visible = False

                        SearchGrid.txtSearch.Focus()
                        lblHelpName.Text = "Item Help"
                        lblInstruction.Text = "Press F7 To Add New Master Record"

                    End If
                    Exit Sub
                End If
                If bolNextProcessHelp Then
                    frmMaster = New frmProcess
                    dlgResult = frmMaster.ShowDialog()

                    If dlgResult = Windows.Forms.DialogResult.OK Then

                        frmMaster.Close()
                        frmMaster.Dispose()

                        dtbProcess = oProcessData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                        SearchGrid.dtTable = dtbProcess
                        SearchGrid.HelpField = "ProcessName"
                        SearchGrid.LoadDataTableData = True
                        SearchGrid.SearchGridNew.Columns(0).Visible = False

                        SearchGrid.txtSearch.Focus()
                        lblHelpName.Text = "Process Help"
                        lblInstruction.Text = "Press F7 To Add New Master Record"

                    End If
                    Exit Sub
                End If

                If bolSizeHelp Then
                    Exit Sub
                End If

                If bolToWorkerHelp Then
                    frmMaster = New frmWorker
                    dlgResult = frmMaster.ShowDialog()

                    If dlgResult = Windows.Forms.DialogResult.OK Then

                        frmMaster.Close()
                        frmMaster.Dispose()

                        dtbWorker = oWorkerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                        SearchGrid.dtTable = dtbWorker
                        SearchGrid.HelpField = "WorkerName"
                        SearchGrid.LoadDataTableData = True
                        SearchGrid.SearchGridNew.Columns(0).Visible = False

                        SearchGrid.txtSearch.Focus()
                        lblHelpName.Text = "Worker Help"
                        lblInstruction.Text = "Press F7 To Add New Master Record"

                    End If
                    Exit Sub
                End If
                If bolWorkerHelp Then
                    frmMaster = New frmWorker
                    dlgResult = frmMaster.ShowDialog()

                    If dlgResult = Windows.Forms.DialogResult.OK Then

                        frmMaster.Close()
                        frmMaster.Dispose()

                        dtbWorker = oWorkerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                        SearchGrid.dtTable = dtbWorker
                        SearchGrid.HelpField = "WorkerName"
                        SearchGrid.LoadDataTableData = True
                        SearchGrid.SearchGridNew.Columns(0).Visible = False

                        SearchGrid.txtSearch.Focus()
                        lblHelpName.Text = "Worker Help"
                        lblInstruction.Text = "Press F7 To Add New Master Record"

                    End If
                    Exit Sub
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

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Get VoucherType Detail "

    Private Sub GetVoucherTypeDetail()

        Try

            If OVoucherEnt IsNot Nothing Then

                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix & "/" & ObjInfoCtl.strYearShortName
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"

                    For intI As Integer = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    strDocumentNo = Format(CInt(oHeaderData.SelectMaxDocumentNo(ObjInfoCtl.CompanyCode, ObjInfoCtl.YearCode)), strDocumentNoFormat)
                Else
                    strDocumentNo = Format(Now(), "ddMMHHmm")
                End If

                lblDocumentNo.Text = DocumentNoPrefix.Trim & strDocumentNo & DocumentNoSufix.Trim

            Else
                MessageBox.Show("VoucherType Not Define...!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetHeaderControl()
        With Me



            .txtBillNo.Text = ""
            .dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpNextprocessDueDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .txtWorker.Tag = 0
            .txtWorker.Text = ""
            dblDefaultLabourCharge = 0
            .txtToWorker.Tag = 0
            .txtToWorker.Text = ""

            .txtNextProcess.Tag = 0
            .txtNextProcess.Text = ""

            .txtJobIssueNo.Tag = 0
            .txtJobIssueNo.Text = ""

            .dgProductionItemDetail.RowCount = 0
            .dgProductionItemDetail.Rows.Clear()

            .dgReturnItemDetail.RowCount = 0
            .dgReturnItemDetail.Rows.Clear()
            .txtItemName.Tag = 0
            .txtItemName.Text = ""
            .txtDesignNo.Tag = 0
            .txtDesignNo.Text = ""

            .txtLotNo.Tag = 0
            .txtLotNo.Text = ""

            .txtColor.Tag = 0
            .txtColor.Text = ""
            .txtSize.Tag = 0
            .txtSize.Text = ""
            .txtItemCost.Text = ""
            .txtUsedItemQuantity.Text = 1
            .txtReceivedQuantity.Text = ""
            .txtLabourCharges.Text = ""
            .txtAdditionalCharges.Text = ""
            .txtMRP.Text = ""
            .txtNetCost.Text = ""
            .txtGrossAmount.Text = Format(0, "#0.00")
            .txtFinalDiscount.Text = Format(0, "#0.00")
            .txtFinalDiscountPercentage.Text = Format(0, "#0.00")
            .txtNetBillAmount.Text = Format(0, "#0.00")
            .txtNextProcess.Tag = 0
            .txtNextProcess.Text = ""
            .txtNotes.Text = ""

            .cmbProductionStatus.SelectedIndex = CONST_STATUS_PENDING
            .grpNextProcess.Visible = True
            .grpNextProcess.BringToFront()
            .cmbBillType.SelectedIndex = CONST_CREDIT
            dblAverageUsedQuantity = 0
            strImageName = ""
            grpImage.Visible = False
            picItemImage.BackgroundImage = Nothing

            chkCalculateAverage.Checked = False
            btnSetImage.Text = "Set Image"

            intJobOrderCode = 0


            intProductionLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.ProductionAccount, ObjInfoCtl.CompanyCode)
            If intProductionLedgerAccount <= 0 Then
                Call MsgBox("Account Setup Not Set For Production Account...!")
            Else
                txtProductionAccount.Tag = intProductionLedgerAccount
                oProductoinAccountEnt = oProductoinAccountData.SelectSingleRecord(intProductionLedgerAccount)
                txtProductionAccount.Text = oProductoinAccountEnt.Name
            End If


            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub

    Private Sub ResetProductionDetailControl()
        With Me
            .txtReceivedQuantity.Text = ""
            .txtColor.Tag = 0
            .txtColor.Text = ""
        End With
    End Sub

#End Region

#Region "Toolbar Button Events"

#Region " Add Click "

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetHeaderControl()
        Call ResetProductionDetailControl()


    End Sub
#End Region

#Region " Edit Click "
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If dgSearch.RowCount > 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)

            If intSelectedCode > 0 Then
                bolEditRecord = True
                bolAddRecord = False
                SetToolBarButton(frmMode.Edit)
                Call GetRecordDetail(intSelectedCode)
                TabControlMain.SelectTab(0)
            End If
        End If

    End Sub
#End Region

#Region " Delete Click "
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

        Dim objDBError As New DBError
        If dgSearch.RowCount > 0 Then


            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, dgSearch.CurrentRow.Index).Value)


            If intSelectedCode > 0 Then
                Dim dlgResult As DialogResult
                Dim strName As String = Me.dgSearch.Item(Cons_Grid_Search_DocumentNo, dgSearch.CurrentRow.Index).Value

                dlgResult = MessageBox.Show("Delete this record: " & strName & " ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dlgResult = DialogResult.Yes Then
                    objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Record deletion has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        Call LoadDataInGrid()
                    End If

                End If
            End If

        End If
    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        Call ResetHeaderControl()
        Call ResetProductionDetailControl()
        TabControlMain.SelectTab(1)
        SetToolBarButton(frmMode.Search)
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

        If MsgBox("Are You Sure To Save With Process Status : " & cmbProductionStatus.Text & " ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
            Call SaveData()
            SetToolBarButton(frmMode.Add)
            bolAddRecord = True
            bolEditRecord = False
        End If

    End Sub
#End Region

#Region " Print Click "
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Call PrintJobReceivedDetail()

        If TabControlMain.SelectedTab.TabIndex = 0 Then
            Call ResetHeaderControl()
            Call ResetProductionDetailControl()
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

#Region " Set Tool Bar Buttons "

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


        btnPrint.Visible = False
        btnPrintSeparator.Visible = False

        If mode = frmMode.Add Or mode = frmMode.Edit Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnEdit.Visible = False
            btnEditSeparator.Visible = False
            btnDelete.Visible = False
            btnDeleteSeparator.Visible = False


            btnPrint.Visible = False
            btnPrintSeparator.Visible = False

        ElseIf mode = frmMode.Search Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False

            btnPrint.Visible = True
            btnPrintSeparator.Visible = True

            Call LoadDataInGrid()

        ElseIf mode = frmMode.View Then
            btnAdd.Visible = False
            btnAddSeparator.Visible = False
            btnSave.Visible = False
            btnSaveSeparator.Visible = False
            btnCancel.Visible = False
            btnCancelSeparator.Visible = False

            btnPrint.Visible = False
            btnPrintSeparator.Visible = False
        End If
    End Sub

#End Region

#Region " Get Data And Save Data Methods "

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Dim dblTotalLabourCharges As Double
        Dim dblTotalQuantity As Double
        Dim dblTotalNewQuantity As Double
        Dim strStartUpPath As String

        Try
            oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)
            With Me

                .txtProductionAccount.Tag = oHeaderEnt.ProductionAccountCode

                oAccountent = oAccountData.SelectSingleRecord(oHeaderEnt.ProductionAccountCode)
                If oAccountent IsNot Nothing Then
                    .txtProductionAccount.Text = oAccountent.Name
                Else
                    .txtProductionAccount.Text = ""
                    oAccountent = New Entities.Account
                End If

                .txtBillNo.Text = oHeaderEnt.BillNo
                .cmbBillType.SelectedIndex = oHeaderEnt.BillType
                .txtFinalDiscount.Text = Format(oHeaderEnt.DiscountAmount, "#0.00")
                .txtFinalDiscountPercentage.Text = Format(oHeaderEnt.DiscountPercentage, "#0.00")
                .dtpDocumentDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                .lblDocumentNo.Text = oHeaderEnt.DocumentNoPrefix & oHeaderEnt.DocumentNo & oHeaderEnt.DocumentNoSufix
                .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                .txtJobIssueNo.Tag = oHeaderEnt.JobOutHeaderCode
                oJobOutHeaderEnt = oJobOutHeaderData.SelectSingleRecord(oHeaderEnt.JobOutHeaderCode)
                If oJobOutHeaderEnt IsNot Nothing Then
                    .txtJobIssueNo.Text = oJobOutHeaderEnt.DocumentNoPrefix & oJobOutHeaderEnt.DocumentNo & oJobOutHeaderEnt.DocumentNoPrefix
                    'btyCalculateAverageQuantity = oJobOutHeaderEnt.CalculateAverageQuantity
                Else
                    .txtJobIssueNo.Text = ""
                    'btyCalculateAverageQuantity = 0
                End If

                .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")

                .txtNextProcess.Tag = oHeaderEnt.NextProcessCode
                oProcessEnt = oProcessData.SelectSingleRecord(oHeaderEnt.NextProcessCode)
                If oProcessEnt IsNot Nothing Then
                    .txtNextProcess.Text = oProcessEnt.Name
                Else
                    .txtNextProcess.Text = ""
                End If

                .txtNotes.Text = oHeaderEnt.Notes
                .cmbProductionStatus.SelectedIndex = oHeaderEnt.ProcessStatus
                .grpNextProcess.Visible = True
                .txtWorker.Tag = oHeaderEnt.WorkerCode
                oWorkerEnt = oWorkerData.SelectSingleRecord(oHeaderEnt.WorkerCode)
                If oWorkerEnt IsNot Nothing Then
                    .txtWorker.Text = oWorkerEnt.Name
                Else
                    .txtWorker.Text = ""
                End If

                .txtToWorker.Tag = oHeaderEnt.NextProcessWorkerCode
                oWorkerEnt = oWorkerData.SelectSingleRecord(oHeaderEnt.NextProcessWorkerCode)
                If oWorkerEnt IsNot Nothing Then
                    .txtToWorker.Text = oWorkerEnt.Name
                Else
                    .txtToWorker.Text = ""
                End If
                .txtReferecenNo.Text = oHeaderEnt.ReferenceNo

                If oHeaderEnt.ImageName <> "" Then
                    btnSetImage.Text = "Show Image"
                Else
                    btnSetImage.Text = "Set Image"
                End If

                strStartUpPath = Application.StartupPath

                If File.Exists(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oHeaderEnt.ImageName) Then
                    picItemImage.BackgroundImage = New Bitmap(strStartUpPath & "\" & ObjInfoCtl.StockImagePath & oHeaderEnt.ImageName)
                    picItemImage.BackgroundImageLayout = ImageLayout.Stretch
                Else
                    picItemImage.BackgroundImage = Nothing
                End If


                'Production Item Detail
                dtbNewItemDetail = oJobInNewItemData.SelectAllRecords(intPassCode)
                dgProductionItemDetail.RowCount = 0
                dgProductionItemDetail.Rows.Clear()
                If dtbNewItemDetail.Rows.Count > 0 Then
                    dgProductionItemDetail.Rows.Add(dtbNewItemDetail.Rows.Count)
                    For intDetail As Integer = 0 To dtbNewItemDetail.Rows.Count - 1

                        dgProductionItemDetail.Item(Cons_Grid_Production_RowStatus, intDetail).Value = GridRowStatus.Ideal
                        dgProductionItemDetail.Item(Cons_Grid_Production_Code, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("Code")
                        dgProductionItemDetail.Item(Cons_Grid_Production_HeaderCode, intDetail).Value = intPassCode
                        dgProductionItemDetail.Item(Cons_Grid_Production_JobOutItemReceivedDetailCode, intDetail).Value = 0
                        dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("ItemCode")
                        dgProductionItemDetail.Item(Cons_Grid_Production_ItemName, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("ItemName")
                        dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("DesignCode")
                        dgProductionItemDetail.Item(Cons_Grid_Production_DesignNo, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("DesignNo")

                        dgProductionItemDetail.Item(Cons_Grid_Production_LotNoCode, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("LotNoCode")
                        dgProductionItemDetail.Item(Cons_Grid_Production_LotNoName, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("LotNoName")

                        dgProductionItemDetail.Item(Cons_Grid_Production_SizeCode, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("SizeCode")
                        dgProductionItemDetail.Item(Cons_Grid_Production_Size, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("SizeName")
                        dgProductionItemDetail.Item(Cons_Grid_Production_ColorCode, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("ColorCode")
                        dgProductionItemDetail.Item(Cons_Grid_Production_Color, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("ColorName")
                        dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("Quantity")
                        dgProductionItemDetail.Item(Cons_Grid_Production_AdditionalCharges, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("AdditionalCharges")
                        dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("UsedQuantity")
                        dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("UsedItemRate")
                        dgProductionItemDetail.Item(Cons_Grid_Production_Labour, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("LabourCharges")
                        dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("TotalLabourCharges")
                        dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("CostRate")
                        dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("SellRate")
                        dgProductionItemDetail.Item(Cons_Grid_Production_JobOrderDetailCode, intDetail).Value = dtbNewItemDetail.Rows(intDetail)("JobOrderDetailCode")
                    Next

                    For intX As Integer = 0 To dgProductionItemDetail.Rows.Count - 1
                        dblTotalLabourCharges += CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intX).Value)
                        dblTotalNewQuantity += CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intX).Value)
                        dblTotalQuantity += CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intX).Value) * CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intX).Value)
                    Next

                    dgProductionItemSummary.Columns(Cons_Grid_Production_TotalLabour).HeaderText = Format(dblTotalLabourCharges, "#0.00")
                    dgProductionItemSummary.Columns(Cons_Grid_Production_UsedQuantity).HeaderText = Format(dblTotalQuantity, "#0.00")
                    dgProductionItemSummary.Columns(Cons_Grid_Production_Quantity).HeaderText = Format(dblTotalNewQuantity, "#0.00")


                End If

                'Return Item Detail
                dtbReturnItemDetail = oJobInReturnItemData.SelectAllRecords(intPassCode)
                dgReturnItemDetail.RowCount = 0
                dgReturnItemDetail.Rows.Clear()

                If dtbReturnItemDetail.Rows.Count > 0 Then
                    dgReturnItemDetail.Rows.Add(dtbReturnItemDetail.Rows.Count)
                    For intDetail As Integer = 0 To dtbReturnItemDetail.Rows.Count - 1

                        dgReturnItemDetail.Item(Cons_Grid_Return_RowStatus, intDetail).Value = GridRowStatus.Ideal
                        dgReturnItemDetail.Item(Cons_Grid_Return_Code, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("Code")
                        dgReturnItemDetail.Item(Cons_Grid_Return_HeaderCode, intDetail).Value = intPassCode

                        dgReturnItemDetail.Item(Cons_Grid_Return_JobOutItemIssueDetailCode, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("JobOutItemIssueDetailCode")
                        dgReturnItemDetail.Item(Cons_Grid_Return_ItemCode, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("ItemCode")
                        dgReturnItemDetail.Item(Cons_Grid_Return_TagItemCode, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("TagItemCode")
                        dgReturnItemDetail.Item(Cons_Grid_Return_ItemName, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("ItemName")
                        dgReturnItemDetail.Item(Cons_Grid_Return_DesignNo, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("DesignNo")
                        dgReturnItemDetail.Item(Cons_Grid_Return_Color, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("ColorName")

                        dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("IssueQuantity")
                        dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("UsedQuantity")
                        dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("ReturnQuantity")

                        If dtbReturnItemDetail.Rows(intDetail)("ReturnQuantity") > 0 Then
                            dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intDetail).Value = "Pending"
                        Else
                            dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intDetail).Value = "Used"
                        End If

                        dgReturnItemDetail.Item(Cons_Grid_Return_IssueRate, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("IssueRate")
                        dgReturnItemDetail.Item(Cons_Grid_Return_IssueAmount, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("IssueAmount")
                        dgReturnItemDetail.Item(Cons_Grid_Return_CalculateForAverageQuantity, intDetail).Value = dtbReturnItemDetail.Rows(intDetail)("CalculateInAverageQuantity")

                    Next
                End If
            End With
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#Region " Validate Data "

    Private Function ValidateData() As Boolean

        Dim RetVal As Boolean = True

        If txtWorker.Tag = 0 Then
            RetVal = False
            Call MsgBox("Plesae Select Worker")
            txtWorker.Focus()
            Return RetVal
        End If

        If CDate(dtpDocumentDate.Text) < ObjInfoCtl.datYearStartDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpDocumentDate.Focus()
            Return RetVal
        End If

        If CDate(dtpDocumentDate.Text) > ObjInfoCtl.datYearEndDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpDocumentDate.Focus()
            Return RetVal
        End If

        intCashLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, ObjInfoCtl.CompanyCode)
        If intCashLedgerAccount <= 0 Then
            RetVal = False
            Call MsgBox("Account Setup Not Set For Cash Purchase Account...!")
            Return RetVal
        End If

        Return RetVal

    End Function
#End Region

    Public Function SaveData() As Boolean
        Dim objDBError As New DBError

        Try
            If ValidateData() Then

                If bolAddRecord Then
                    Call GetVoucherTypeDetail()

                    If cmbProductionStatus.SelectedIndex = CONST_STATUS_PENDING Then
                        If txtToWorker.Tag <> 0 And txtNextProcess.Tag <> 0 Then
                            IssueToNextProcess()
                            'Else
                            '    Call MsgBox("Please Select Worker Or Process .. !", MsgBoxStyle.Information, Me.Text)
                            '    Exit Function
                        End If
                    End If

                End If

                With oHeaderEnt
                    .BillNo = txtBillNo.Text
                    .BillType = cmbBillType.SelectedIndex
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .DiscountAmount = CDbl(txtFinalDiscount.Text)
                    .DiscountPercentage = CDbl(txtFinalDiscountPercentage.Text)
                    .DocumentDate = CDate(dtpDocumentDate.Text)
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix
                    .GrossAmount = CDbl(txtGrossAmount.Text)
                    .JobOutHeaderCode = txtJobIssueNo.Tag
                    .NetAmount = CDbl(txtNetBillAmount.Text)
                    .NextProcessCode = txtNextProcess.Tag
                    .Notes = txtNotes.Text
                    .ProcessStatus = cmbProductionStatus.SelectedIndex
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intVoucherType
                    .WorkerCode = txtWorker.Tag
                    .YearCode = ObjInfoCtl.YearCode
                    .NextProcessWorkerCode = txtToWorker.Tag
                    .ReferenceNo = txtReferecenNo.Text
                    .ImageName = strImageName
                    .ProductionAccountCode = txtProductionAccount.Tag
                End With

                If bolAddRecord Then
                    objDBError = oHeaderData.InsertRecord(oHeaderEnt, intCashLedgerAccount, txtProductionAccount.Tag)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Function
                    Else
                        intSelectedCode = objDBError.ReturnCode

                        For intLoop As Integer = 0 To dgProductionItemDetail.RowCount - 1
                            With oJobInNewItemEnt
                                .CostRate = dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intLoop).Value
                                .DesignCode = dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intLoop).Value
                                .HeaderCode = intSelectedCode
                                .ColorCode = dgProductionItemDetail.Item(Cons_Grid_Production_ColorCode, intLoop).Value
                                .LotNoCode = dgProductionItemDetail.Item(Cons_Grid_Production_LotNoCode, intLoop).Value
                                .ItemCode = dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intLoop).Value
                                .JobOutItemReceivedDetailCode = dgProductionItemDetail.Item(Cons_Grid_Production_JobOutItemReceivedDetailCode, intLoop).Value
                                .LabourCharges = dgProductionItemDetail.Item(Cons_Grid_Production_Labour, intLoop).Value
                                .AdditionalCharges = dgProductionItemDetail.Item(Cons_Grid_Production_AdditionalCharges, intLoop).Value
                                .TotalLabourCharges = dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intLoop).Value
                                .Quantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value
                                .SellRate = dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intLoop).Value
                                .JobOrderDetailCode = dgProductionItemDetail.Item(Cons_Grid_Production_JobOrderDetailCode, intLoop).Value
                                .SizeCode = dgProductionItemDetail.Item(Cons_Grid_Production_SizeCode, intLoop).Value
                                .UsedItemRate = dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intLoop).Value
                                .UsedQuantity = dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intLoop).Value
                            End With
                            objDBError = oJobInNewItemData.InsertRecord(oJobInNewItemEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Insert New Item Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                                Exit Function
                            Else
                                dgProductionItemDetail.Item(Cons_Grid_Production_Code, intLoop).Value = objDBError.ReturnCode
                            End If

                        Next
                        For intLoop As Integer = 0 To dgReturnItemDetail.RowCount - 1
                            With oJobInReturnItemEnt
                                .HeaderCode = intSelectedCode
                                .IssueQuantity = dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intLoop).Value
                                .ItemCode = dgReturnItemDetail.Item(Cons_Grid_Return_ItemCode, intLoop).Value
                                .JobOutItemIssueDetailCode = dgReturnItemDetail.Item(Cons_Grid_Return_JobOutItemIssueDetailCode, intLoop).Value
                                .ReturnQuantity = dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value
                                .TagItemCode = dgReturnItemDetail.Item(Cons_Grid_Return_TagItemCode, intLoop).Value
                                .UsedQuantity = dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value

                                If dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Pending" Then
                                    .ItemStatus = ProductionItemStatus.Pending
                                ElseIf dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Return" Then
                                    .ItemStatus = ProductionItemStatus.Returned
                                Else
                                    .ItemStatus = ProductionItemStatus.Used
                                End If

                                .IssueRate = dgReturnItemDetail.Item(Cons_Grid_Return_IssueRate, intLoop).Value
                                .IssueAmount = dgReturnItemDetail.Item(Cons_Grid_Return_IssueAmount, intLoop).Value
                                .CalculateInAverageQuantity = dgReturnItemDetail.Item(Cons_Grid_Return_CalculateForAverageQuantity, intLoop).Value

                            End With

                            objDBError = oJobInReturnItemData.InsertRecord(oJobInReturnItemEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Insert Return Item Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                                Exit Function
                            End If
                        Next

                        If cmbProductionStatus.SelectedIndex = CONST_STATUS_FINISH Then

                            For intLoop As Integer = 0 To dgProductionItemDetail.Rows.Count - 1

                                With oTagItemEnt

                                    Call GenerateBarCode()

                                    .AllowSellAsFree = CONST_NO
                                    .BarCode = strBarCode
                                    .BarCodePrinted = CONST_NO
                                    .ColorCode = dgProductionItemDetail.Item(Cons_Grid_Production_ColorCode, intLoop).Value
                                    .LotNoCode = dgProductionItemDetail.Item(Cons_Grid_Production_LotNoCode, intLoop).Value
                                    .CompanyCode = ObjInfoCtl.CompanyCode
                                    .CostPrice = dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intLoop).Value
                                    .DesignCode = dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intLoop).Value
                                    .DiscountPercentage = 0
                                    .IsDeleted = CONST_NO
                                    .IsWeightable = CONST_NO
                                    .ItemCode = dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intLoop).Value
                                    .MarkUpPercentage = 0
                                    .MarkUpValue = CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intLoop).Value) - CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intLoop).Value)
                                    .MaxQuantity = 0
                                    .MinQuantity = 0
                                    .MinReOrderQuantity = 0
                                    .Name = dgProductionItemDetail.Item(Cons_Grid_Production_ItemName, intLoop).Value
                                    .Notes = ""
                                    .Pcs = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value
                                    .ProductionQuantity = 0
                                    .SalesReturnQuantity = 0
                                    .PurchaseReturnQuantity = 0
                                    .PurchaseCode = 0
                                    .PurchaseDate = CDate(dtpDocumentDate.Text)
                                    .PurchaseDetailCode = 0
                                    .PurchasePrice = dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intLoop).Value
                                    .Quantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value
                                    .ReferenceNo = ""
                                    .ReOrderQuantityLevel = 0
                                    .SaleQuantity = 0
                                    .SalesManCommission = 0

                                    strSecreatCode = ObjInfoCtl.setCostEncryptCharacter(Val(dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intLoop).Value))

                                    .SecreatCode = strSecreatCode
                                    .SellRate = dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intLoop).Value

                                    oItemEnt = oItemData.SelectSingleRecord(dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intLoop).Value)
                                    If oItemEnt IsNot Nothing Then
                                        .ShortName = oItemEnt.ShortName
                                    Else
                                        .ShortName = ""
                                        oItemEnt = New Entities.Item
                                    End If

                                    .SizeCode = dgProductionItemDetail.Item(Cons_Grid_Production_SizeCode, intLoop).Value
                                    .StockEntryType = btyEntryType
                                    .SupplierCode = 0
                                    .SupplierGroupCode = 0
                                    .TagPrice = dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intLoop).Value
                                    .UserCode = ObjInfoCtl.UserCode
                                    .Weight = 0
                                    .YearCode = ObjInfoCtl.YearCode
                                    .ImageName = ""

                                    .ProductionHeaderCode = intSelectedCode
                                    .ProductionDetailCode = dgProductionItemDetail.Item(Cons_Grid_Production_Code, intLoop).Value
                                    .JobOrderDetailCode = dgProductionItemDetail.Item(Cons_Grid_Production_JobOrderDetailCode, intLoop).Value

                                End With

                                objDBError = oTagItemData.InsertManualRecord(oTagItemEnt)

                                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Me.Close()
                                    Me.Dispose()
                                End If
                            Next
                        End If

                        If MsgBox("Record Added Successfully...! Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                            PrintJobReceivedDetail()
                        End If

                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetHeaderControl()
                        Call ResetProductionDetailControl()

                    End If

                Else 'Bol Edit Record

                    objDBError = oHeaderData.UpdateRecord(oHeaderEnt, intCashLedgerAccount, txtProductionAccount.Tag)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: Update " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Me.Close()
                        Me.Dispose()
                    Else

                        If MsgBox("Record Updated Successfully...! Do You Want To Print Bill ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                            PrintJobReceivedDetail()
                        End If

                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetHeaderControl()
                        Call ResetProductionDetailControl()

                    End If
                End If

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Function

#Region " Generate BarCode "

    Private Sub GenerateBarCode()
        Dim intMaxCode As Integer
        intMaxCode = oTagItemData.SelectMaxCode()

        strBarCode = Format(Month(CDate(dtpDocumentDate.Text)), "#00") & _
                     Format(CDate(dtpDocumentDate.Text).Year.ToString.Substring(2, 2), "#00") & _
                     Format(intMaxCode, "#00000000")

    End Sub

#End Region

#End Region

#Region " Issue To Next Process "

    Private Sub IssueToNextProcess()
        Dim objDBError As New Business.DBError
        Dim oJobOutVoucherTypeEnt As New Entities.VoucherType
        Dim oJobOutVoucherTypeData As New Business.VoucherType
        Dim intJobOutVoucherType As Integer

        Dim strJobOutDocumentNoPrefix As String = String.Empty
        Dim strJobOutDocumentNo As String = String.Empty
        Dim strJobOutDocumentNoSufix As String = String.Empty
        Dim btyDocumentNoDigit As Byte = 0
        Dim strJobOutDocumentNoFormat As String = String.Empty

        Dim intNewJobOutIssueCode As Integer

        Try
            'Get Job Out VoucherType and Max Document No
            oJobOutVoucherTypeEnt = oJobOutVoucherTypeData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_JOB_ORDER_OUT)

            If oJobOutVoucherTypeEnt IsNot Nothing Then
                strJobOutDocumentNoPrefix = oJobOutVoucherTypeEnt.Prefix
                strJobOutDocumentNoSufix = oJobOutVoucherTypeEnt.Sufix & "/" & ObjInfoCtl.strYearShortName
                btyDocumentNoDigit = oJobOutVoucherTypeEnt.Digit

                strJobOutDocumentNoFormat = "#"
                For intLoop As Byte = 1 To btyDocumentNoDigit
                    strJobOutDocumentNoFormat = strJobOutDocumentNoFormat & "0"
                Next

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    intJobOutVoucherType = CONST_VOUCHERTYPE_JOB_ORDER_OUT
                    strJobOutDocumentNo = Format(CInt(oJobOutHeaderData.SelectMaxDocumentNo(ObjInfoCtl.CompanyCode, ObjInfoCtl.YearCode)), strJobOutDocumentNoFormat)
                Else
                    intJobOutVoucherType = CONST_VOUCHERTYPE_JOB_ORDER_OUT_OTHER
                    strJobOutDocumentNo = Format(Now(), "ddMMHHmm")
                End If

            End If


            With oJobOutHeaderEnt
                .CompanyCode = ObjInfoCtl.CompanyCode
                .DeliveryDate = CDate(dtpNextprocessDueDate.Text)
                .DocumentDate = CDate(dtpDocumentDate.Text)
                .DocumentNo = strJobOutDocumentNo
                .DocumentNoPrefix = strJobOutDocumentNoPrefix
                .DocumentNoSufix = strJobOutDocumentNoSufix
                .Notes = txtNotes.Text
                .ProcessCode = txtNextProcess.Tag
                .Status = CONST_STATUS_PENDING
                .UserCode = ObjInfoCtl.UserCode
                .VoucherTypeCode = intJobOutVoucherType
                .WorkerCode = txtToWorker.Tag
                .YearCode = ObjInfoCtl.YearCode
                .ReferenceNo = txtReferecenNo.Text
                .CalculateAverageQuantity = IIf(chkCalculateAverage.Checked, 1, 0)
                .JobOrderCode = intJobOrderCode
            End With

            objDBError = oJobOutHeaderData.InsertRecord(oJobOutHeaderEnt)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            Else

                intNewJobOutIssueCode = objDBError.ReturnCode

                'Save Item Issue
                For intLoop As Integer = 0 To dgProductionItemDetail.RowCount - 1
                    With oJobOutIssuedItemEnt


                        .Amount = CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intLoop).Value) * CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value)
                        .CostRate = CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intLoop).Value)
                        .HeaderCode = intNewJobOutIssueCode
                        .ItemCode = dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intLoop).Value
                        .Pcs = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value
                        .Quantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value
                        .TagItemCode = 0
                        .ColorCode = dgProductionItemDetail.Item(Cons_Grid_Production_ColorCode, intLoop).Value
                        .DesignCode = dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intLoop).Value
                        .LotNoCode = dgProductionItemDetail.Item(Cons_Grid_Production_LotNoCode, intLoop).Value
                        .SizeCode = dgProductionItemDetail.Item(Cons_Grid_Production_SizeCode, intLoop).Value
                        .CalculateInAverageQuantity = IIf(chkCalculateAverage.Checked, 1, 0)

                    End With

                    objDBError = oJobOutIssuedItemData.InsertRecord(oJobOutIssuedItemEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Issue Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                        Exit Sub
                    End If
                Next

                'Save Item Received
                For intLoop As Integer = 0 To dgProductionItemDetail.RowCount - 1
                    With oJobOutNewProductionItemEnt
                        .LotNoCode = dgProductionItemDetail.Item(Cons_Grid_Production_LotNoCode, intLoop).Value
                        .ColorCode = dgProductionItemDetail.Item(Cons_Grid_Production_ColorCode, intLoop).Value
                        .DesignCode = dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intLoop).Value
                        .HeaderCode = intNewJobOutIssueCode
                        .ItemCode = dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intLoop).Value
                        .Quantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value
                        .SizeCode = dgProductionItemDetail.Item(Cons_Grid_Production_SizeCode, intLoop).Value
                        .LabourPerQuantity = 0
                        .JobOrderDetailCode = 0
                    End With

                    objDBError = oJobOutNewProductionItemData.InsertRecord(oJobOutNewProductionItemEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Received Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                        Exit Sub
                    End If
                Next

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Search Tab "

    Private Sub LoadDataInGrid()
        Dim intColCount As Integer

        Try
            dtbSeach = New DataTable
            dtbSeach = oHeaderData.SelectAllRecord(ObjInfoCtl.YearCode, btyEntryType)

            myDataView = New DataView(dtbSeach)

            For Each column As DataColumn In dtbSeach.Columns
                dgSearch.Columns(intColCount).DataPropertyName = dtbSeach.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgSearch.DataSource = dtbSeach.DefaultView
            dgSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub



    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
    End Sub

#Region " Search Textbox Event "

    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBillNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchBillNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchWorker_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchWorker.TextChanged
        myDataView.RowFilter = "WorkerName LIKE '%" & txtSearchWorker.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchDate.Validated
        If txtSearchDate.Text <> "" Then
            myDataView.RowFilter = "DocumentDate = '" & txtSearchDate.Text & "'"
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If
    End Sub

#End Region

    Private Sub dgSearch_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellClick
        If e.RowIndex >= 0 Then
            intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)
            If intSelectedCode > 0 Then
                btnEdit.Enabled = True
                btnDelete.Enabled = True
            End If
        End If

    End Sub

    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        intSelectedCode = CInt(Me.dgSearch.Item(Cons_Grid_Search_Code, e.RowIndex).Value)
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

#Region " TextBox Key Up Event "
    Private Sub txtToWorker_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtToWorker.KeyUp
        If e.KeyCode <> Keys.Tab And txtToWorker.Text <> "" Then

            bolProductionAcHelp = False
            bolWorkerHelp = False
            bolToWorkerHelp = True
            bolItemHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = False
            bolColorHelp = False
            bolJobIssueHelp = False
            bolNextProcessHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbWorker
            SearchGrid.HelpField = "WorkerName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtToWorker.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Worker Help"

        End If
    End Sub

    Private Sub txtWorker_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtWorker.KeyUp

        If e.KeyCode <> Keys.Tab And txtWorker.Text <> "" Then

            bolProductionAcHelp = False
            bolWorkerHelp = True
            bolToWorkerHelp = False
            bolItemHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = False
            bolColorHelp = False
            bolJobIssueHelp = False
            bolNextProcessHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbWorker
            SearchGrid.HelpField = "WorkerName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtWorker.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Worker Help"

        End If
    End Sub
    Private Sub txtNextProcess_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNextProcess.KeyUp
        If e.KeyCode <> Keys.Tab And txtNextProcess.Text <> "" Then
            bolProductionAcHelp = False
            bolWorkerHelp = False
            bolToWorkerHelp = False
            bolItemHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = False
            bolColorHelp = False
            bolJobIssueHelp = False
            bolNextProcessHelp = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbProcess
            SearchGrid.HelpField = "ProcessName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtNextProcess.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Process Help"

        End If
    End Sub
    Private Sub txtItemName_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItemName.KeyUp

        If e.KeyCode <> Keys.Tab And txtItemName.Text <> "" Then
            bolProductionAcHelp = False
            bolWorkerHelp = False
            bolToWorkerHelp = False
            bolItemHelp = True
            bolDesignNoHelp = False
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = False
            bolColorHelp = False
            bolJobIssueHelp = False
            bolNextProcessHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtItemName.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Item Help"

        End If
    End Sub

    Private Sub txtSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSize.KeyUp

        If e.KeyCode <> Keys.Tab And txtSize.Text <> "" Then
            bolProductionAcHelp = False
            bolWorkerHelp = False
            bolToWorkerHelp = False
            bolItemHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = True
            bolColorHelp = False
            bolJobIssueHelp = False
            bolNextProcessHelp = False


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbSize
            SearchGrid.HelpField = "SizeName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtSize.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Size Help"

        End If
    End Sub

    Private Sub txtSize_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSize.LostFocus
        If txtSize.Text = "" Then
            txtSize.Tag = 0
            intSizeSequenceNo = 0
        End If
    End Sub

    Private Sub txtColor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtColor.KeyUp

        If e.KeyCode <> Keys.Tab And txtColor.Text <> "" Then
            bolProductionAcHelp = False
            bolWorkerHelp = False
            bolToWorkerHelp = False
            bolItemHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = False
            bolColorHelp = True
            bolJobIssueHelp = False
            bolNextProcessHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbColor
            SearchGrid.HelpField = "ColorName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtColor.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Color Help"

        End If
    End Sub
    'Private Sub txtNewDesignNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNewDesignNo.KeyUp
    '    If e.KeyCode <> Keys.Tab And txtNewDesignNo.Text <> "" Then
    '        bolWorkerHelp = False
    '        bolToWorkerHelp = False
    '        bolItemHelp = False
    '        bolDesignNoHelp = False
    '        bolNewDesignNo = True
    '        bolLotNoHelp = False
    '        bolNewDesignNo = False
    '        bolSizeHelp = False
    '        bolColorHelp = False
    '        bolJobIssueHelp = False
    '        bolNextProcessHelp = False


    '        pnlHelpGrid.Visible = True
    '        pnlHelpGrid.BringToFront()

    '        lblInstruction.Text = "Press F7 To Add New Master"

    '        SearchGrid.dtTable = dtbDesignNo
    '        SearchGrid.HelpField = "DesignNoName"
    '        SearchGrid.LoadDataTableData = True
    '        SearchGrid.SearchGridNew.Columns(0).Visible = False

    '        SearchGrid.txtSearch.Text = txtNewDesignNo.Text
    '        SearchGrid.txtSearch.Focus()
    '        lblHelpName.Text = "Design No Help"
    '    End If
    'End Sub

    Private Sub txtProductionAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProductionAccount.KeyUp

        If e.KeyCode <> Keys.Tab And txtProductionAccount.Text <> "" And e.KeyCode <> Keys.Enter Then

            bolProductionAcHelp = True
            bolWorkerHelp = False
            bolToWorkerHelp = False
            bolItemHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = False
            bolColorHelp = False
            bolJobIssueHelp = False
            bolNextProcessHelp = False


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbProductionData
            SearchGrid.HelpField = "AccountName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtProductionAccount.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Account Help"

        End If
    End Sub


    Private Sub txtDesignNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDesignNo.KeyUp

        If e.KeyCode <> Keys.Tab And txtDesignNo.Text <> "" Then

            bolProductionAcHelp = False
            bolWorkerHelp = False
            bolToWorkerHelp = False
            bolItemHelp = False
            bolDesignNoHelp = True
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = False
            bolColorHelp = False
            bolJobIssueHelp = False
            bolNextProcessHelp = False


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbDesignNo
            SearchGrid.HelpField = "DesignNoName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtDesignNo.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Design No Help"

        End If
    End Sub

    Private Sub btnJobIssueNoHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnJobIssueNoHelp.Click
        Try

            bolProductionAcHelp = False
            bolWorkerHelp = False
            bolToWorkerHelp = False
            bolItemHelp = False
            bolDesignNoHelp = False
            bolLotNoHelp = False
            bolNewDesignNo = False
            bolSizeHelp = False
            bolColorHelp = False
            bolJobIssueHelp = True
            bolNextProcessHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            'lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbPendingJobOutData
            SearchGrid.HelpField = "DocumentNo"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Pending Job Issue Order Help"
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        lblInstruction.Text = ""

        If bolToWorkerHelp Then
            txtToWorker.Tag = 0
            txtToWorker.Text = ""
            txtToWorker.Focus()
            Exit Sub
        End If
        If bolWorkerHelp Then
            dtbPendingJobOutData = New DataTable
            txtWorker.Tag = 0
            txtWorker.Text = ""
            txtWorker.Focus()
            Exit Sub
        End If
        If bolSizeHelp Then
            txtSize.Tag = 0
            txtSize.Text = ""
            intSizeSequenceNo = 0
            txtSize.Focus()
        End If
    End Sub

    Private Sub txtNewDesignNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNewDesignNo.LostFocus
        Dim myDataView As DataView
        Dim objDBError As New Business.DBError

        Try

            If txtNewDesignNo.Text <> "" Then

                myDataView = New DataView(dtbDesignNo)
                myDataView.RowFilter = "DesignNoName Like '" & txtNewDesignNo.Text & "'"

                If myDataView.Count > 0 Then
                    txtNewDesignNo.Tag = myDataView.Item(0)("DesignNoCode")
                Else
                    If MsgBox("Do You Want To Add New Design No ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                        With oDesignNoEnt
                            .Name = txtNewDesignNo.Text
                            .Usercode = ObjInfoCtl.UserCode
                        End With

                        objDBError = oDesignNoData.InsertRecord(oDesignNoEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            txtNewDesignNo.Tag = objDBError.ReturnCode
                        End If

                        dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    Else
                        txtNewDesignNo.Text = ""
                    End If

                End If

                For intLoop As Integer = 0 To dgProductionItemDetail.Rows.Count - 1
                    dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intLoop).Value = txtNewDesignNo.Tag
                    dgProductionItemDetail.Item(Cons_Grid_Production_DesignNo, intLoop).Value = txtNewDesignNo.Text
                Next

            Else
                txtNewDesignNo.Tag = 0
                txtNewDesignNo.Text = ""
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtLotNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLotNo.Validated
        Dim myDataView As DataView
        Dim objDBError As New Business.DBError

        Try

            If txtLotNo.Text <> "" Then

                myDataView = New DataView(dtbLotNo)
                myDataView.RowFilter = "LotNoName Like '" & txtLotNo.Text & "'"

                If myDataView.Count > 0 Then
                    txtLotNo.Tag = myDataView.Item(0)("LotNoCode")
                Else
                    If MsgBox("Do You Want To Add New Lot No ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                        With oLotNoEnt
                            .Name = txtLotNo.Text
                            .UserCode = ObjInfoCtl.UserCode
                        End With

                        objDBError = oLotNoData.InsertRecord(oLotNoEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            txtLotNo.Tag = objDBError.ReturnCode
                        End If

                        dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    Else
                        txtLotNo.Text = ""
                    End If

                End If
            Else
                txtLotNo.Tag = 0
                txtLotNo.Text = ""
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Search Control Grid Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click

        Dim dblDesignNoIssueQuantity As Double

        Try

            lblInstruction.Text = ""
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

            If bolToWorkerHelp Then
                txtToWorker.Tag = r(0)
                txtToWorker.Text = r(1)
                Exit Sub
            End If

            If bolWorkerHelp Then

                txtWorker.Tag = r(0)
                txtWorker.Text = r(1)

                oWorkerEnt = oWorkerData.SelectSingleRecord(txtWorker.Tag)

                If oWorkerEnt IsNot Nothing Then
                    If oWorkerEnt.SalaryType = SalaryType.Other Then
                        dblDefaultLabourCharge = oWorkerEnt.DefaultLabourCharge
                    Else
                        dblDefaultLabourCharge = 0
                    End If
                Else
                    dblDefaultLabourCharge = 0
                End If

                txtLabourCharges.Text = Format(dblDefaultLabourCharge, "#0.00")

                dtbPendingJobOutData = oJobOutHeaderData.SelectWorkerWisePendingRecords(btyEntryType, txtWorker.Tag, ObjInfoCtl.CompanyCode)
                txtProductionAccount.Focus()
                Exit Sub
            End If

            If bolJobIssueHelp Then

                txtJobIssueNo.Tag = r(0)
                txtJobIssueNo.Text = r(2)

                dtbJobOutNewProductionItemData = oJobOutNewProductionItemData.SelectAllRecords(txtJobIssueNo.Tag)
                dtbJobOutIssuedItemData = oJobOutIssuedItemData.SelectAllPendingRecords(txtJobIssueNo.Tag)

                oJobOutHeaderEnt = oJobOutHeaderData.SelectSingleRecord(txtJobIssueNo.Tag)


                If oJobOutHeaderEnt IsNot Nothing Then
                    'btyCalculateAverageQuantity = oJobOutHeaderEnt.CalculateAverageQuantity
                    txtReferecenNo.Text = oJobOutHeaderEnt.ReferenceNo
                    txtNotes.Text = oJobOutHeaderEnt.Notes
                    intJobOrderCode = oJobOutHeaderEnt.JobOrderCode

                Else
                    intJobOrderCode = 0
                    'btyCalculateAverageQuantity = 0
                End If

                Call GetIssuedItemDataFromJobIssueNo()
                Call GetReceivedItemDataFromJobIssueNo()

                txtItemName.Focus()

                Exit Sub
            End If

            If bolItemHelp Then
                txtItemName.Tag = r(0)
                txtItemName.Text = r(1)
                txtDesignNo.Focus()
                Exit Sub
            End If

            If bolProductionAcHelp Then
                txtProductionAccount.Tag = r(0)
                txtProductionAccount.Text = r(1)
                btnJobIssueNoHelp.Focus()
            End If

            If bolSizeHelp Then
                txtSize.Tag = r(0)
                txtSize.Text = r(1)
                intSizeSequenceNo = r(2)

                txtColor.Focus()
                Exit Sub
            End If

            If bolDesignNoHelp Then

                txtDesignNo.Tag = r(0)
                txtDesignNo.Text = r(1)


                For intLoop As Integer = 0 To dgReturnItemDetail.Rows.Count - 1
                    If dgReturnItemDetail.Item(Cons_Grid_Return_DesignNo, intLoop).Value = txtDesignNo.Text Then
                        dblDesignNoIssueQuantity = dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intLoop).Value
                    End If
                Next

                dgProductionItemSummary.Columns(Cons_Grid_Production_DesignNo).HeaderText = dblDesignNoIssueQuantity

                txtLotNo.Focus()

                Exit Sub
            End If

            If bolColorHelp Then
                txtColor.Tag = r(0)
                txtColor.Text = r(1)
                txtReceivedQuantity.Focus()
                Exit Sub
            End If

            If bolNextProcessHelp Then
                txtNextProcess.Tag = r(0)
                txtNextProcess.Text = r(1)
                txtToWorker.Focus()
                Exit Sub
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Get Data From Job Issue No "

    Private Sub GetReceivedItemDataFromJobIssueNo()

        Try


            dgProductionItemDetail.RowCount = 0
            dgProductionItemDetail.Rows.Clear()

            If dtbJobOutNewProductionItemData.Rows.Count > 0 Then

                For intLoop As Integer = 0 To dtbJobOutNewProductionItemData.Rows.Count - 1
                    dgProductionItemDetail.Rows.Add(1)
                    dgProductionItemDetail.Item(Cons_Grid_Production_RowStatus, intLoop).Value = GridRowStatus.Add
                    dgProductionItemDetail.Item(Cons_Grid_Production_Code, intLoop).Value = 0
                    If bolAddRecord Then
                        dgProductionItemDetail.Item(Cons_Grid_Production_HeaderCode, intLoop).Value = 0
                    Else
                        dgProductionItemDetail.Item(Cons_Grid_Production_HeaderCode, intLoop).Value = intSelectedCode
                    End If

                    dgProductionItemDetail.Item(Cons_Grid_Production_JobOutItemReceivedDetailCode, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("Code")
                    dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("ItemCode")
                    dgProductionItemDetail.Item(Cons_Grid_Production_ItemName, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("ItemName")
                    dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("DesignCode")
                    dgProductionItemDetail.Item(Cons_Grid_Production_DesignNo, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("DesignNoName")
                    dgProductionItemDetail.Item(Cons_Grid_Production_SizeCode, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("SizeCode")
                    dgProductionItemDetail.Item(Cons_Grid_Production_Size, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("SizeName")
                    dgProductionItemDetail.Item(Cons_Grid_Production_ColorCode, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("ColorCode")
                    dgProductionItemDetail.Item(Cons_Grid_Production_Color, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("ColorName")

                    dgProductionItemDetail.Item(Cons_Grid_Production_LotNoCode, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("LotNoCode")
                    dgProductionItemDetail.Item(Cons_Grid_Production_LotNoName, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("LotNoName")

                    dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("Quantity")
                    dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intLoop).Value = dblAverageUsedQuantity
                    dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intLoop).Value = dblPerQuantityCostingOfItemIssue

                    If dtbJobOutNewProductionItemData.Rows(intLoop)("LabourPerQuantity") <> 0 Then
                        dblDefaultLabourCharge = dtbJobOutNewProductionItemData.Rows(intLoop)("LabourPerQuantity")
                    End If

                    dgProductionItemDetail.Item(Cons_Grid_Production_Labour, intLoop).Value = dblDefaultLabourCharge
                    dgProductionItemDetail.Item(Cons_Grid_Production_AdditionalCharges, intLoop).Value = Format(0, "#0.00")

                    dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intLoop).Value = Math.Round(dblDefaultLabourCharge * CDbl(dtbJobOutNewProductionItemData.Rows(intLoop)("Quantity")), 2)
                    dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intLoop).Value = Format(dblPerQuantityCostingOfItemIssue + dblDefaultLabourCharge, "#0.00")
                    dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intLoop).Value = 0
                    dgProductionItemDetail.Item(Cons_Grid_Production_JobOrderDetailCode, intLoop).Value = dtbJobOutNewProductionItemData.Rows(intLoop)("JobOrderDetailCode")
                Next

                dgProductionItemDetail.Rows(0).Selected = False
                CalculateNetAmount()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub GetIssuedItemDataFromJobIssueNo()
        'Dim dblTotalIssuedQuantity As Double
        Dim bolNewProductionAvailable As Boolean

        Dim dblIssueItemCosting As Double
        Dim dblUsedItemCosting As Double
        Dim dblReturnItemCosting As Double

        Dim dblTotalUsedQuantity As Double
        Dim dblTotalIssueQuantity As Double
        Dim dblTotalReturnQuantity As Double

        Dim dblQuantityForAverageCount As Double

        Try
            If dtbJobOutNewProductionItemData.Rows.Count > 0 Then
                bolNewProductionAvailable = True
            Else
                bolNewProductionAvailable = False
            End If


            dgReturnItemDetail.RowCount = 0
            dgReturnItemDetail.Rows.Clear()

            dblTotalCostingOfItemIssue = 0

            If dtbJobOutIssuedItemData.Rows.Count > 0 Then

                For intLoop As Integer = 0 To dtbJobOutIssuedItemData.Rows.Count - 1

                    dgReturnItemDetail.Rows.Add(1)

                    dgReturnItemDetail.Item(Cons_Grid_Return_RowStatus, intLoop).Value = GridRowStatus.Add
                    dgReturnItemDetail.Item(Cons_Grid_Return_Code, intLoop).Value = 0

                    If bolAddRecord Then
                        dgReturnItemDetail.Item(Cons_Grid_Return_HeaderCode, intLoop).Value = 0
                    Else
                        dgReturnItemDetail.Item(Cons_Grid_Return_HeaderCode, intLoop).Value = intSelectedCode
                    End If

                    dgReturnItemDetail.Item(Cons_Grid_Return_JobOutItemIssueDetailCode, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("Code")
                    dgReturnItemDetail.Item(Cons_Grid_Return_ItemCode, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("ItemCode")
                    dgReturnItemDetail.Item(Cons_Grid_Return_TagItemCode, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("TagItemCode")
                    dgReturnItemDetail.Item(Cons_Grid_Return_ItemName, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("ItemName")
                    dgReturnItemDetail.Item(Cons_Grid_Return_DesignNo, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("DesignNo")
                    dgReturnItemDetail.Item(Cons_Grid_Return_Color, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("ColorName")

                    'dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("Quantity")
                    'dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("Quantity")
                    'dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value = 0
                    'dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Used"
                    'dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value = 0

                    If bolNewProductionAvailable Then

                        dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("Quantity")
                        dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("Quantity")
                        dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Used"
                        dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value = 0

                    Else

                        dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("Quantity")
                        dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value = 0
                        dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Pending"
                        dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("Quantity")

                    End If

                    dgReturnItemDetail.Item(Cons_Grid_Return_IssueRate, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("CostRate")
                    dgReturnItemDetail.Item(Cons_Grid_Return_IssueAmount, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("Amount")
                    dgReturnItemDetail.Item(Cons_Grid_Return_CalculateForAverageQuantity, intLoop).Value = dtbJobOutIssuedItemData.Rows(intLoop)("CalculateInAverageQuantity")

                    dblTotalCostingOfItemIssue += dtbJobOutIssuedItemData.Rows(intLoop)("Amount")
                    'dblTotalIssuedQuantity += dtbJobOutIssuedItemData.Rows(intLoop)("Quantity")

                    dblIssueItemCosting += dtbJobOutIssuedItemData.Rows(intLoop)("Amount")
                    dblUsedItemCosting += dtbJobOutIssuedItemData.Rows(intLoop)("CostRate") * dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value
                    dblReturnItemCosting += dtbJobOutIssuedItemData.Rows(intLoop)("CostRate") * dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value

                    If dtbJobOutIssuedItemData.Rows(intLoop)("CalculateInAverageQuantity") = 1 Then
                        dblQuantityForAverageCount += dtbJobOutIssuedItemData.Rows(intLoop)("Quantity")
                    End If

                    dblTotalIssueQuantity += dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intLoop).Value
                    dblTotalUsedQuantity += dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value
                    dblTotalReturnQuantity += dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value

                Next

                dgReturnItemSummary.Columns(Cons_Grid_Return_IssueQuantity).HeaderText = Format(dblIssueItemCosting, "#0.00")
                dgReturnItemSummary.Columns(Cons_Grid_Return_UsedQuantity).HeaderText = Format(dblUsedItemCosting, "#0.00")
                dgReturnItemSummary.Columns(Cons_Grid_Return_ReturnQuantity).HeaderText = Format(dblReturnItemCosting, "#0.00")

                dgReturnItemDetail.Rows(0).Selected = False

                'dgProductionItemSummary.Columns(Cons_Grid_Production_DesignNo).HeaderText = Format(dblTotalIssuedQuantity, "#0.00")

                If dtbJobOutNewProductionItemData.Rows.Count > 0 Then
                    Dim dblNewQuantity As Double
                    For intTempLoop As Integer = 0 To dtbJobOutNewProductionItemData.Rows.Count - 1
                        dblNewQuantity += dtbJobOutNewProductionItemData.Rows(intTempLoop)("Quantity")
                    Next

                    dblPerQuantityCostingOfItemIssue = Math.Round(dblTotalCostingOfItemIssue / dblNewQuantity, 0)
                    If dblQuantityForAverageCount <> 0 Then
                        dblAverageUsedQuantity = Math.Round(dblQuantityForAverageCount / dblNewQuantity, 2)
                    Else
                        dblAverageUsedQuantity = 1
                    End If
                Else
                    dblPerQuantityCostingOfItemIssue = Math.Round(dblTotalCostingOfItemIssue / dblTotalIssueQuantity, 0)
                End If

                txtUsedItemQuantity.Text = dblAverageUsedQuantity
                txtItemCost.Text = Format(dblPerQuantityCostingOfItemIssue, "#0.00")

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Production Grid Cell End Edit "

    Private Sub dgProductionItemDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgProductionItemDetail.CellEndEdit

        Dim intChangeRowNumber As Integer

        Dim dblChangeQuantity As Double
        Dim dblChangeUsedQuantity As Double
        Dim dblPerItemCost As Double
        Dim dblLabourCharges As Double
        Dim dblAdditionalCharges As Double
        Dim dblTotalLabourCharges As Double
        Dim dblNetCost As Double

        Dim strDesignNo As String
        Dim strColor As String
        Dim dblQuantity As Double

        Dim objDBError As New Business.DBError


        Try

            intChangeRowNumber = dgProductionItemDetail.CurrentRow.Index

            dblChangeQuantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intChangeRowNumber).Value
            dblAdditionalCharges = dgProductionItemDetail.Item(Cons_Grid_Production_AdditionalCharges, intChangeRowNumber).Value
            dblChangeUsedQuantity = dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intChangeRowNumber).Value
            dblPerItemCost = dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intChangeRowNumber).Value
            dblLabourCharges = dgProductionItemDetail.Item(Cons_Grid_Production_Labour, intChangeRowNumber).Value
            dblNetCost = dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intChangeRowNumber).Value
            dblTotalLabourCharges = dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intChangeRowNumber).Value

            dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intChangeRowNumber).Value = Format(dblChangeQuantity, "#0.00")
            dgProductionItemDetail.Item(Cons_Grid_Production_AdditionalCharges, intChangeRowNumber).Value = Format(dblAdditionalCharges, "#0.00")
            dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intChangeRowNumber).Value = Format(dblChangeUsedQuantity, "#0.00")
            dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intChangeRowNumber).Value = Format(dblPerItemCost, "#0.00")
            dgProductionItemDetail.Item(Cons_Grid_Production_Labour, intChangeRowNumber).Value = Format(dblLabourCharges, "#0.00")
            dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intChangeRowNumber).Value = Format((dblPerItemCost) + dblLabourCharges + dblAdditionalCharges, "#0.00")
            dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intChangeRowNumber).Value = Format(Math.Round(dblLabourCharges * dblChangeQuantity, 2), "#0.00")

            'If e.ColumnIndex = Cons_Grid_Production_MRP Then
            '    If MsgBox("Do You Want To Change MRP In All Records ? ", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
            '        dblChangeMRP = dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intChangeRowNumber).Value
            '        For IntLoop As Integer = 0 To dgProductionItemDetail.Rows.Count - 1
            '            dgProductionItemDetail.Item(Cons_Grid_Production_MRP, IntLoop).Value = Format(dblChangeMRP, "#0.00")
            '        Next
            '    End If
            'End If

        
            If e.ColumnIndex = Cons_Grid_Production_Quantity Then

                strDesignNo = dgProductionItemDetail.Item(Cons_Grid_Production_DesignNo, dgProductionItemDetail.CurrentRow.Index).Value
                strColor = dgProductionItemDetail.Item(Cons_Grid_Production_Color, dgProductionItemDetail.CurrentRow.Index).Value
                dblQuantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, dgProductionItemDetail.CurrentRow.Index).Value

                For intLoop As Integer = 0 To dgReturnItemDetail.Rows.Count - 1

                    If dgReturnItemDetail.Item(Cons_Grid_Return_DesignNo, intLoop).Value = strDesignNo _
                                    And dgReturnItemDetail.Item(Cons_Grid_Return_Color, intLoop).Value = strColor Then

                        dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value = dblQuantity
                        dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value = CDbl(dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intLoop).Value) - dblQuantity

                        If CDbl(dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value) > 0 Then
                            dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Pending"
                        Else
                            dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Used"
                        End If

                    End If
                Next
            End If

            CalculateNetAmount()


            If bolEditRecord Then
                With oJobInNewItemEnt
                    .Code = dgProductionItemDetail.Item(Cons_Grid_Production_Code, intChangeRowNumber).Value
                    .CostRate = dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intChangeRowNumber).Value
                    .DesignCode = dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intChangeRowNumber).Value
                    .HeaderCode = intSelectedCode
                    .ColorCode = dgProductionItemDetail.Item(Cons_Grid_Production_ColorCode, intChangeRowNumber).Value
                    .LotNoCode = dgProductionItemDetail.Item(Cons_Grid_Production_LotNoCode, intChangeRowNumber).Value
                    .ItemCode = dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intChangeRowNumber).Value
                    .JobOutItemReceivedDetailCode = dgProductionItemDetail.Item(Cons_Grid_Production_JobOutItemReceivedDetailCode, intChangeRowNumber).Value
                    .LabourCharges = dgProductionItemDetail.Item(Cons_Grid_Production_Labour, intChangeRowNumber).Value
                    .AdditionalCharges = dgProductionItemDetail.Item(Cons_Grid_Production_AdditionalCharges, intChangeRowNumber).Value
                    .TotalLabourCharges = dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intChangeRowNumber).Value
                    .Quantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intChangeRowNumber).Value
                    .SellRate = dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intChangeRowNumber).Value
                    .SizeCode = dgProductionItemDetail.Item(Cons_Grid_Production_SizeCode, intChangeRowNumber).Value
                    .UsedItemRate = dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intChangeRowNumber).Value
                    .UsedQuantity = dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intChangeRowNumber).Value
                End With

                objDBError = oJobInNewItemData.UpdateRecord(oJobInNewItemEnt)

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Calculate Net Amount "

    Private Sub CalculateNetAmount()

        Dim dblTotalLabourCharges As Double
        Dim dblTotalQuantity As Double
        Dim dblTotalNewQuantity As Double

        Try
            For intLoop As Integer = 0 To dgProductionItemDetail.Rows.Count - 1
                dblTotalLabourCharges += CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intLoop).Value)
                dblTotalNewQuantity += CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value)
                dblTotalQuantity += CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intLoop).Value) * CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intLoop).Value)
            Next

            dgProductionItemSummary.Columns(Cons_Grid_Production_TotalLabour).HeaderText = Format(dblTotalLabourCharges, "#0.00")
            dgProductionItemSummary.Columns(Cons_Grid_Production_UsedQuantity).HeaderText = Format(dblTotalQuantity, "#0.00")
            dgProductionItemSummary.Columns(Cons_Grid_Production_Quantity).HeaderText = Format(dblTotalNewQuantity, "#0.00")

            txtGrossAmount.Text = Format(dblTotalLabourCharges, "#0.00")
            If Val(txtFinalDiscount.Text) > 0 Then
                txtNetBillAmount.Text = Format(CDbl(txtGrossAmount.Text) - CDbl(txtFinalDiscount.Text), "#0.00")
            Else
                txtNetBillAmount.Text = Format(CDbl(txtGrossAmount.Text), "#0.00")
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Button Production Add Click "
    Private Sub btnProductionItemAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProductionItemAdd.Click
        Dim objDBError As New Business.DBError
        Dim intRowPosition As Integer
        Try
            If txtItemName.Tag <> 0 And Val(txtReceivedQuantity.Text) <> 0 Then

                dgProductionItemDetail.Rows.Add(1)
                intRowPosition = dgProductionItemDetail.Rows.Count - 1

                dgProductionItemDetail.Item(Cons_Grid_Production_RowStatus, intRowPosition).Value = GridRowStatus.Add
                dgProductionItemDetail.Item(Cons_Grid_Production_Code, intRowPosition).Value = 0

                If bolAddRecord Then
                    dgProductionItemDetail.Item(Cons_Grid_Production_HeaderCode, intRowPosition).Value = 0
                Else
                    dgProductionItemDetail.Item(Cons_Grid_Production_HeaderCode, intRowPosition).Value = intSelectedCode
                End If

                dgProductionItemDetail.Item(Cons_Grid_Production_JobOutItemReceivedDetailCode, intRowPosition).Value = 0
                dgProductionItemDetail.Item(Cons_Grid_Production_ItemCode, intRowPosition).Value = txtItemName.Tag
                dgProductionItemDetail.Item(Cons_Grid_Production_ItemName, intRowPosition).Value = txtItemName.Text
                dgProductionItemDetail.Item(Cons_Grid_Production_DesignNoCode, intRowPosition).Value = txtDesignNo.Tag
                dgProductionItemDetail.Item(Cons_Grid_Production_DesignNo, intRowPosition).Value = txtDesignNo.Text

                dgProductionItemDetail.Item(Cons_Grid_Production_LotNoCode, intRowPosition).Value = txtLotNo.Tag
                dgProductionItemDetail.Item(Cons_Grid_Production_LotNoName, intRowPosition).Value = txtLotNo.Text

                dgProductionItemDetail.Item(Cons_Grid_Production_SizeCode, intRowPosition).Value = txtSize.Tag
                dgProductionItemDetail.Item(Cons_Grid_Production_Size, intRowPosition).Value = txtSize.Text
                dgProductionItemDetail.Item(Cons_Grid_Production_ColorCode, intRowPosition).Value = txtColor.Tag
                dgProductionItemDetail.Item(Cons_Grid_Production_Color, intRowPosition).Value = txtColor.Text
                dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intRowPosition).Value = Format(CDbl(txtReceivedQuantity.Text), "#0.00")
                dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intRowPosition).Value = Format(CDbl(txtUsedItemQuantity.Text), "#0.00")
                dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intRowPosition).Value = Format(CDbl(txtItemCost.Text), "#0.00")
                dgProductionItemDetail.Item(Cons_Grid_Production_Labour, intRowPosition).Value = Format(CDbl(txtLabourCharges.Text), "#0.00")
                dgProductionItemDetail.Item(Cons_Grid_Production_AdditionalCharges, intRowPosition).Value = Format(CDbl(txtAdditionalCharges.Text), "#0.00")
                dgProductionItemDetail.Item(Cons_Grid_Production_TotalLabour, intRowPosition).Value = Format(CDbl(txtTotalLabour.Text), "#0.00")
                dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intRowPosition).Value = Format(CDbl(txtLabourCharges.Text) + CDbl(txtItemCost.Text) + CDbl(txtAdditionalCharges.Text), "#0.00")
                dgProductionItemDetail.Item(Cons_Grid_Production_MRP, intRowPosition).Value = Format(CDbl(txtMRP.Text), "#0.00")
                dgProductionItemDetail.Item(Cons_Grid_Production_JobOrderDetailCode, intRowPosition).Value = 0

                CalculateNetAmount()

                If intSizeSequenceNo <> 0 Then
                    oSizeEnt = oSizeData.SelectNextSize(intSizeSequenceNo)
                    If oSizeEnt IsNot Nothing Then
                        txtSize.Text = oSizeEnt.Name
                        txtSize.Tag = oSizeEnt.Code
                        intSizeSequenceNo = oSizeEnt.SequenceNo
                    End If
                End If
                Dim strDesignNo As String
                Dim dblDesignUsedQuantity As Double
                Dim strColor As String

                strDesignNo = dgProductionItemDetail.Item(Cons_Grid_Production_DesignNo, intRowPosition).Value
                strColor = dgProductionItemDetail.Item(Cons_Grid_Production_Color, intRowPosition).Value

                dblDesignUsedQuantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intRowPosition).Value * dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intRowPosition).Value

                For intLoop As Integer = 0 To dgReturnItemDetail.Rows.Count - 1
                    If dgReturnItemDetail.Item(Cons_Grid_Return_DesignNo, intLoop).Value = strDesignNo And dgReturnItemDetail.Item(Cons_Grid_Return_Color, intLoop).Value = strColor Then

                        dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value += Format(dblDesignUsedQuantity, "#0.00")
                        dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value = CDbl(dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intLoop).Value) - CDbl(dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value)

                        If CDbl(dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value) > 0 Then
                            dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Pending"
                        Else
                            dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Used"
                        End If

                    End If
                Next

                Call ResetProductionDetailControl()
                txtReceivedQuantity.Focus()

            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Text Box Validated "

    Private Sub txtUsedItemQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUsedItemQuantity.Validated
        If Val(txtUsedItemQuantity.Text) > 0 Then
            txtItemCost.Text = CDbl(txtUsedItemQuantity.Text) * dblPerQuantityCostingOfItemIssue
        End If
        Call CalculateNetCost()
        txtUsedItemQuantity.Text = Format(Val(txtUsedItemQuantity.Text), "#0.00")
    End Sub
    Private Sub txtItemCost_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItemCost.Validated
        CalculateNetCost()
        txtItemCost.Text = Format(Val(txtItemCost.Text), "#0.00")
    End Sub
    Private Sub txtLabourCharges_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLabourCharges.Validated
        If Val(txtLabourCharges.Text) > 0 Then
            txtTotalLabour.Text = Format(Math.Round(CDbl(txtLabourCharges.Text) * CDbl(txtReceivedQuantity.Text), 2), "#0.00")
            txtLabourCharges.Text = Format(CDbl(txtLabourCharges.Text), "#0.00")
        Else
            txtTotalLabour.Text = 0
        End If
        CalculateNetCost()

    End Sub

    Private Sub txtAdditionalCharges_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdditionalCharges.Validated
        If Val(txtAdditionalCharges.Text) = 0 Then
            txtAdditionalCharges.Text = 0
        End If
        CalculateNetCost()

    End Sub

    Private Sub CalculateNetCost()
        txtNetCost.Text = Format(CDbl(Val(txtLabourCharges.Text) + Val(txtItemCost.Text) + Val(txtAdditionalCharges.Text)), "#0.00")
    End Sub
    Private Sub txtMRP_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRP.Validated
        txtMRP.Text = Format(Val(txtMRP.Text), "#0.00")
    End Sub

    Private Sub txtFinalDiscountPercentage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscountPercentage.Validated
        If Val(txtGrossAmount.Text) > 0 Then
            If Val(txtFinalDiscountPercentage.Text) > 0 Then
                txtFinalDiscount.Text = Format(Math.Round(CDbl(txtGrossAmount.Text) * Val(txtFinalDiscountPercentage.Text) * 0.01, 0), "#0.00")
                txtNetBillAmount.Text = Format(CDbl(txtGrossAmount.Text) - CDbl(txtFinalDiscount.Text), "#0.00")
            End If
        End If
        txtFinalDiscountPercentage.Text = Format(Val(txtFinalDiscountPercentage.Text), "#0.00")
        HeaderToolBar.Focus()
    End Sub
    Private Sub txtFinalDiscount_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscount.Validated
        If Val(txtGrossAmount.Text) > 0 Then
            If Val(txtFinalDiscount.Text) > 0 Then
                txtFinalDiscountPercentage.Text = Format(Math.Round(100 * Val(txtFinalDiscount.Text) / Val(txtGrossAmount.Text), 2), "#0.00")
                txtNetBillAmount.Text = Format(CDbl(txtGrossAmount.Text) - CDbl(txtFinalDiscount.Text), "#0.00")
            End If
        End If
        txtFinalDiscount.Text = Format(Val(txtFinalDiscount.Text), "#0.00")
        HeaderToolBar.Focus()
    End Sub

#End Region

    Private Sub cmbProductionStatus_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbProductionStatus.SelectionChangeCommitted
        Dim dblMRPPercentage As Integer
        Try

        
            If cmbProductionStatus.SelectedIndex = CONST_STATUS_PENDING Then
                grpNextProcess.Visible = True
                grpNextProcess.BringToFront()
                txtNextProcess.Focus()
            Else
                grpNextProcess.Visible = False
                grpNextProcess.SendToBack()

                dblMRPPercentage = InputBox("Please Enter MRP Percentage...!", Me.Text, 0)

                If dblMRPPercentage > 0 Then
                    For IntLoop As Integer = 0 To dgProductionItemDetail.Rows.Count - 1
                        dgProductionItemDetail.Item(Cons_Grid_Production_MRP, IntLoop).Value = Format(CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, IntLoop).Value) + Math.Round(CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, IntLoop).Value) * dblMRPPercentage * 0.01, 0), "#0.00")
                    Next
                End If

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    'Private Sub dgReturnItemDetail_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgReturnItemDetail.CellClick
    '    dgReturnItemSummary.Columns(Cons_Grid_Return_ItemName).HeaderText = "Average use : " & Val(dgProductionItemSummary.Columns(Cons_Grid_Production_Quantity).HeaderText) / CDbl(dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, dgReturnItemDetail.CurrentRow.Index).Value)
    'End Sub

    Private Sub dgReturnItemDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgReturnItemDetail.CellEndEdit
        Dim dblTestIssueQuantity As Double
        Dim dblTestUsedQuantity As Double
        Dim dblTestReturnQuantity As Double
        Dim intReturnItemCurrentRow As Integer

        Dim dblIssueItemCosting As Double
        Dim dblUsedItemCosting As Double
        Dim dblReturnItemCosting As Double

        Dim dblTotalUsedQuantity As Double
        Dim dblTotalIssueQuantity As Double
        Dim dblTotalReturnQuantity As Double


        Try
            intReturnItemCurrentRow = dgReturnItemDetail.CurrentRow.Index
            dblTestIssueQuantity = dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intReturnItemCurrentRow).Value
            dblTestUsedQuantity = dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intReturnItemCurrentRow).Value
            dblTestReturnQuantity = dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intReturnItemCurrentRow).Value

            If e.ColumnIndex = Cons_Grid_Return_UsedQuantity Then

                dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intReturnItemCurrentRow).Value = Format(dblTestIssueQuantity - dblTestUsedQuantity, "#0.00")

                If dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intReturnItemCurrentRow).Value <= 0 Then
                    dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intReturnItemCurrentRow).Value = "Used"
                Else
                    dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intReturnItemCurrentRow).Value = "Pending"
                End If

            ElseIf e.ColumnIndex = Cons_Grid_Return_ReturnQuantity Then
                dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intReturnItemCurrentRow).Value = Format(dblTestIssueQuantity - dblTestReturnQuantity, "#0.00")

                If dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intReturnItemCurrentRow).Value <= 0 Then
                    dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intReturnItemCurrentRow).Value = "Used"
                Else
                    dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intReturnItemCurrentRow).Value = "Pending"
                End If

            End If


            For intX As Integer = 0 To dgReturnItemDetail.RowCount - 1
                dblIssueItemCosting += dgReturnItemDetail.Item(Cons_Grid_Return_IssueAmount, intX).Value
                dblUsedItemCosting += dtbJobOutIssuedItemData.Rows(intX)("CostRate") * dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intX).Value
                dblReturnItemCosting += dtbJobOutIssuedItemData.Rows(intX)("CostRate") * dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intX).Value

                dblTotalIssueQuantity += dgReturnItemDetail.Item(Cons_Grid_Return_IssueQuantity, intX).Value
                dblTotalUsedQuantity += dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intX).Value
                dblTotalReturnQuantity += dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intX).Value
            Next

            dgReturnItemSummary.Columns(Cons_Grid_Return_IssueQuantity).HeaderText = Format(dblIssueItemCosting, "#0.00")
            dgReturnItemSummary.Columns(Cons_Grid_Return_UsedQuantity).HeaderText = Format(dblUsedItemCosting, "#0.00")
            dgReturnItemSummary.Columns(Cons_Grid_Return_ReturnQuantity).HeaderText = Format(dblReturnItemCosting, "#0.00")

            If MsgBox("Do You Want To Change Item Cost Rate And Average Quantity ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                Dim dblNewQuantity As Double

                For intX As Integer = 0 To dgProductionItemDetail.RowCount - 1
                    dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intX).Value = Format(dblUsedItemCosting / CDbl(dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intX).Value), "#0.00")
                    dgProductionItemDetail.Item(Cons_Grid_Production_NetCost, intX).Value = Format(dgProductionItemDetail.Item(Cons_Grid_Production_ItemCost, intX).Value + dgProductionItemDetail.Item(Cons_Grid_Production_Labour, intX).Value + dgProductionItemDetail.Item(Cons_Grid_Production_AdditionalCharges, intX).Value, "#0.00")
                    dblNewQuantity += dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, intX).Value
                Next

                Dim dblQuantityForAverageCount As Double

                For IntX As Integer = 0 To dgReturnItemDetail.Rows.Count - 1
                    If dgReturnItemDetail.Item(Cons_Grid_Return_CalculateForAverageQuantity, IntX).Value = 1 Then
                        dblQuantityForAverageCount += dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, IntX).Value
                    End If
                Next

                If dtbJobOutNewProductionItemData.Rows.Count > 0 Then
                    If dblQuantityForAverageCount <> 0 Then
                        dblAverageUsedQuantity = Math.Round(dblQuantityForAverageCount / dblNewQuantity, 2)
                    Else
                        dblAverageUsedQuantity = 1
                    End If
                End If

                txtUsedItemQuantity.Text = dblAverageUsedQuantity

                For intX As Integer = 0 To dgProductionItemDetail.RowCount - 1
                    dgProductionItemDetail.Item(Cons_Grid_Production_UsedQuantity, intX).Value = Format(dblAverageUsedQuantity, "#0.00")
                Next

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub dgProductionItemDetail_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgProductionItemDetail.KeyUp
        Dim strDesignNo As String
        Dim strColor As String
        Dim dblQuantity As Double

        Try

            If e.KeyCode = Keys.Delete Then

                If MsgBox("Do You Want To Delete Current Item ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                    strDesignNo = dgProductionItemDetail.Item(Cons_Grid_Production_DesignNo, dgProductionItemDetail.CurrentRow.Index).Value
                    strColor = dgProductionItemDetail.Item(Cons_Grid_Production_Color, dgProductionItemDetail.CurrentRow.Index).Value
                    dblQuantity = dgProductionItemDetail.Item(Cons_Grid_Production_Quantity, dgProductionItemDetail.CurrentRow.Index).Value


                    For intLoop As Integer = 0 To dgReturnItemDetail.Rows.Count - 1

                        If dgReturnItemDetail.Item(Cons_Grid_Return_DesignNo, intLoop).Value = strDesignNo And dgReturnItemDetail.Item(Cons_Grid_Return_Color, intLoop).Value = strColor Then

                            dgReturnItemDetail.Item(Cons_Grid_Return_UsedQuantity, intLoop).Value = 0
                            dgReturnItemDetail.Item(Cons_Grid_Return_ReturnQuantity, intLoop).Value = Format(dblQuantity, "#0.00")
                            dgReturnItemDetail.Item(Cons_Grid_Return_ItemStatus, intLoop).Value = "Pending"

                        End If
                    Next


                    dgProductionItemDetail.Rows.Remove(dgProductionItemDetail.CurrentRow)

                    Call CalculateNetAmount()
                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#Region " Browse Image "


    Private Sub btnBrowseItemImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowseImage.Click

        dlgOpenFile.Filter = "Image Files|*.jpg"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

        If bolEditRecord Then
            dlgOpenFile.FileName = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath & oHeaderEnt.ImageName
        Else
            dlgOpenFile.FileName = ""
        End If

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picItemImage.BackgroundImage = Image.FromFile(dlgOpenFile.FileName)
            picItemImage.BackgroundImageLayout = ImageLayout.Stretch
            strImageName = dlgOpenFile.SafeFileName
        Else
            picItemImage.BackgroundImage = Nothing
            strImageName = ""
        End If
    End Sub

    Private Sub btnClearImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearImage.Click
        picItemImage.BackgroundImage = Nothing
        strImageName = ""
    End Sub

#End Region

    Private Sub btngrpImgeClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btngrpImgeClose.Click
        grpImage.Visible = False
        grpImage.SendToBack()
    End Sub

    Private Sub btnSetImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSetImage.Click
        grpImage.Visible = True
        grpImage.BringToFront()
    End Sub

#Region " Print Job Received Detail "

    Private Sub PrintJobReceivedDetail()

        Dim ShowViewer As New frmReportViewer
        Dim dtbReportData As New DataTable

        Try
            dtbReportData = oHeaderData.PrintBill(intSelectedCode)
            If dtbReportData IsNot Nothing Then
                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then
                    'Print Directly Start
                    Dim report As LocalReport = New LocalReport()
                    report.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_JOBWORK_RECEIVED.rdlc"

                    report.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_JobReceivedPrint", dtbReportData))


                    Export(report)

                    m_currentPageIndex = 0
                    Print()

                    If m_streams IsNot Nothing Then
                        For Each stream As Stream In m_streams
                            stream.Close()
                        Next
                        m_streams = Nothing
                    End If
                    'Print Directly End

                Else

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_JOBWORK_RECEIVED.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "VOUCHER_JOBWORK_RECEIVED.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_JOBWORK_RECEIVED.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "VOUCHER_JOBWORK_RECEIVED.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_JobReceivedPrint", dtbReportData))


                    ShowViewer.Show()


                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Print Direct To Printer "
    ' Routine to provide to the report renderer, in order to
    ' save an image for each page of the report.

    Private Function CreateStream(ByVal name As String, ByVal fileNameExtension As String, ByVal encoding As Encoding, ByVal mimeType As String, ByVal willSeek As Boolean) As Stream
        Dim stream As Stream = New MemoryStream()
        m_streams.Add(stream)
        Return stream
    End Function


    ' Export the given report as an EMF (Enhanced Metafile) file.
    Private Sub Export(ByVal report As LocalReport)
        'Dim deviceInfo As String = "<DeviceInfo>" & _
        '    "<OutputFormat>EMF</OutputFormat>" & _
        '    "<PageWidth>8.5in</PageWidth>" & _
        '    "<PageHeight>11in</PageHeight>" & _
        '    "<MarginTop>0.25in</MarginTop>" & _
        '    "<MarginLeft>0.25in</MarginLeft>" & _
        '    "<MarginRight>0.25in</MarginRight>" & _
        '    "<MarginBottom>0.25in</MarginBottom>" & _
        '    "</DeviceInfo>"

        Dim deviceInfo As String = "<DeviceInfo>" & _
          "<OutputFormat>EMF</OutputFormat>" & _
          "</DeviceInfo>"

        Dim warnings As Warning()
        m_streams = New List(Of Stream)()
        report.Render("Image", deviceInfo, AddressOf CreateStream, warnings)
        For Each stream As Stream In m_streams
            stream.Position = 0
        Next
    End Sub

    ' Handler for PrintPageEvents
    Private Sub PrintPage(ByVal sender As Object, ByVal ev As PrintPageEventArgs)
        Dim pageImage As New Metafile(m_streams(m_currentPageIndex))

        ' Adjust rectangular area with printer margins.
        Dim adjustedRect As New Rectangle(ev.PageBounds.Left - CInt(ev.PageSettings.HardMarginX), _
                                          ev.PageBounds.Top - CInt(ev.PageSettings.HardMarginY), _
                                          ev.PageBounds.Width, _
                                          ev.PageBounds.Height)

        ' Draw a white background for the report
        ev.Graphics.FillRectangle(Brushes.White, adjustedRect)

        ' Draw the report content
        ev.Graphics.DrawImage(pageImage, adjustedRect)

        ' Prepare for the next page. Make sure we haven't hit the end.
        m_currentPageIndex += 1
        ev.HasMorePages = (m_currentPageIndex < m_streams.Count)
    End Sub

    Private Sub Print()
        If m_streams Is Nothing OrElse m_streams.Count = 0 Then
            Throw New Exception("Error: no stream to print.")
        End If
        Dim printDoc As New PrintDocument()
        If Not printDoc.PrinterSettings.IsValid Then
            Throw New Exception("Error: cannot find the default printer.")
        Else
            AddHandler printDoc.PrintPage, AddressOf PrintPage
            m_currentPageIndex = 0
            printDoc.Print()
        End If
    End Sub

#End Region


    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolToWorkerHelp Then
                txtToWorker.Tag = 0
                txtToWorker.Text = ""
                txtToWorker.Focus()
                Exit Sub
            End If
            If bolWorkerHelp Then
                dtbPendingJobOutData = New DataTable
                txtWorker.Tag = 0
                txtWorker.Text = ""
                txtWorker.Focus()
                Exit Sub
            End If
            If bolSizeHelp Then
                txtSize.Tag = 0
                txtSize.Text = ""
                intSizeSequenceNo = 0
                txtSize.Focus()
            End If
        End If

    End Sub
    
   
End Class