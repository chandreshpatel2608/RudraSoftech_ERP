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

Public Class frmJobIssue
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim myDataView As DataView

    Dim oHeaderData As New Business.JobOutHeader
    Dim oHeaderEnt As New Entities.JobOutHeader

    Dim oItemIssueData As New Business.JobOutItemIssueDetail
    Dim oItemIssueEnt As New Entities.JobOutItemIssueDetail

    Dim oItemReceivedData As New Business.JobOutItemRecievedDetail
    Dim oItemReceivedEnt As New Entities.JobOutItemRecievedDetail

    Dim oTagItemEnt As New Entities.TagItem
    Dim oTagItemData As New Business.TagItem

    Dim oPurchaseEnt As New Entities.PurchaseHeader
    Dim oPurchaseData As New Business.PurchaseHeader

    Dim oItemData As New Business.Item
    Dim oItemEnt As New Entities.Item

    Dim oWorkerData As New Business.Worker
    Dim oWorkerEnt As New Entities.Worker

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

    Dim oVoucherData As New Business.VoucherType
    Dim OVoucherEnt As New Entities.VoucherType

    Dim oJobOrderData As New Business.JobOrderHeader
    Dim OJobOrderEnt As New Entities.JobOrderHeader

    Dim dtbTagItem As New DataTable
    Dim dtbItem As New DataTable
    Dim dtbWorker As New DataTable
    Dim dtbProcess As New DataTable
    Dim dtbSize As New DataTable
    Dim dtbColor As New DataTable
    Dim dtbDesignNo As New DataTable
    Dim dtbPurchaseData As New DataTable
    Dim dtbLotNo As New DataTable
    Dim dtbPendingJobReceivedItems As New DataTable

    Dim dtbJobOrder As New DataTable

    Dim dtbSeach As New DataTable
    Dim dtbItemIssueDetail As New DataTable
    Dim dtbItemReceivedDetail As New DataTable

    Dim bolTagItemIssueHelp As Boolean = False
    Dim bolItemIssueHelp As Boolean = False
    Dim bolItemReceivedHelp As Boolean = False
    Dim bolWorkerHelp As Boolean = False
    Dim bolProcessHelp As Boolean = False
    Dim bolPurchaseBillHelp As Boolean = False
    Dim bolIssueColorHelp As Boolean = False
    Dim bolProductionColorHelp As Boolean = False
    Dim bolJobOrderHelp As Boolean = False

    Dim bolIssueSizeHelp As Boolean = False
    Dim bolProductionSizeHelp As Boolean = False

    Dim bolPendingJobReceivedItemHelp As Boolean = False
    Dim dblItemIssueRate As Double
    Dim dblItemIssueStock As Double
    Dim intItemIssueItemCode As Integer
    Dim intItemIssueTagItemCode As Integer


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

    'Printing 
    Dim m_streams As IList(Of IO.Stream)
    Dim ps As Printing.PrinterSettings ' populated with a return from a PrintDialog
    Dim m_currentPageIndex As Integer

    Dim bolPanelHideByEscape As Boolean = False

#End Region

#Region " Constants For Grid "

    Const Cons_Grid_Search_Code As Byte = 0
    Const Cons_Grid_Search_DocumentDate As Byte = 1
    Const Cons_Grid_Search_DocumentNo As Byte = 2
    Const Cons_Grid_Search_Worker As Byte = 3
    Const Cons_Grid_Search_Process As Byte = 4
    Const Cons_Grid_Search_ReferenceNo As Byte = 5
    Const Cons_Grid_Search_Status As Byte = 6

#End Region

#Region " Constant for Item Issue Grid "

    Private Const CONST_GRID_ISSUE_ROWSTATUS As Byte = 0
    Private Const CONST_GRID_ISSUE_CODE As Byte = 1
    Private Const CONST_GRID_ISSUE_HEADERCODE As Byte = 2
    Private Const CONST_GRID_ISSUE_ITEMCODE As Byte = 3
    Private Const CONST_GRID_ISSUE_TAGITEMCODE As Byte = 4
    Private Const CONST_GRID_ISSUE_ITEMNAME As Byte = 5

    Private Const CONST_GRID_ISSUE_DESIGNCODE As Byte = 6
    Private Const CONST_GRID_ISSUE_DESIGNNO As Byte = 7

    Private Const CONST_GRID_ISSUE_SIZECODE As Byte = 8
    Private Const CONST_GRID_ISSUE_SIZENAME As Byte = 9

    Private Const CONST_GRID_ISSUE_COLORCODE As Byte = 10
    Private Const CONST_GRID_ISSUE_COLORNAME As Byte = 11

    Private Const CONST_GRID_ISSUE_QUANTITY As Byte = 12
    Private Const CONST_GRID_ISSUE_PCS As Byte = 13
    Private Const CONST_GRID_ISSUE_COSTRATE As Byte = 14
    Private Const CONST_GRID_ISSUE_AMOUNT As Byte = 15
    Private Const CONST_GRID_ISSUE_CHECKFORAVERAGE As Byte = 16

#End Region

#Region " Constant for Item Received Grid "
    Private Const CONST_GRID_RECEIVED_ROWSTATUS As Byte = 0
    Private Const CONST_GRID_RECEIVED_CODE As Byte = 1
    Private Const CONST_GRID_RECEIVED_HEADERCODE As Byte = 2
    Private Const CONST_GRID_RECEIVED_ITEMCODE As Byte = 3
    Private Const CONST_GRID_RECEIVED_ITEMNAME As Byte = 4
    Private Const CONST_GRID_RECEIVED_DESIGNNO_CODE As Byte = 5
    Private Const CONST_GRID_RECEIVED_DESIGNNO_NAME As Byte = 6
    Private Const CONST_GRID_RECEIVED_LOTNO_CODE As Byte = 7
    Private Const CONST_GRID_RECEIVED_LOTNO_NAME As Byte = 8
    Private Const CONST_GRID_RECEIVED_SIZECODE As Byte = 9
    Private Const CONST_GRID_RECEIVED_SIZENAME As Byte = 10
    Private Const CONST_GRID_RECEIVED_COLORCODE As Byte = 11
    Private Const CONST_GRID_RECEIVED_COLORNAME As Byte = 12
    Private Const CONST_GRID_RECEIVED_QUANTITY As Byte = 13
    Private Const CONST_GRID_RECEIVED_LABOURPERQUANTITY As Byte = 14
    Private Const CONST_GRID_RECEIVED_JOBORDERDETAIL_CODE As Byte = 15
#End Region

#Region " Form Load Event "

    Private Sub frmJobOut_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbTagItem = oTagItemData.SelectAllForSalesRecord(0, ObjInfoCtl.CompanyCode)
            dtbItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbColor = oColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbWorker = oWorkerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbProcess = oProcessData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbJobOrder = oJobOrderData.SelectAllRecordForJobIssue(ObjInfoCtl.CompanyCode)

            Call GetPendingJobReceivedItems()
            'BindColorAutoTextBox()
            'BindSizeAutoTextBox()

            ResetHeaderControls()
            ResetItemIssueDetail()
            ResetItemReceivedDetail()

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

        'If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
        '    dtbPurchaseData = oPurchaseData.SelectCompanyYearWiseRecord(ObjInfoCtl.YearCode)
        'Else
        '    dtbPurchaseData = oPurchaseData.SelectCompanyYearWiseIllegalRecord(ObjInfoCtl.YearCode)
        'End If

        dtbPurchaseData = oHeaderData.GetNotIssuedPurchaseBill(btyEntryType, ObjInfoCtl.YearCode)

        If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_JOB_ORDER_OUT)
            intVoucherType = CONST_VOUCHERTYPE_JOB_ORDER_OUT
        Else
            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_JOB_ORDER_OUT_OTHER)
            intVoucherType = CONST_VOUCHERTYPE_JOB_ORDER_OUT_OTHER
        End If

        Call GetVoucherTypeDetail()

    End Sub

#End Region

#Region " Form Keydown Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form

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

            ElseIf bolProductionColorHelp Then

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

            ElseIf bolIssueColorHelp Then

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

            ElseIf bolProductionSizeHelp Then

                frmMaster = New frmSize
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbSize
                    SearchGrid.HelpField = "SizeName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Size Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolIssueSizeHelp Then

                frmMaster = New frmSize
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbSize
                    SearchGrid.HelpField = "SizeName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Size Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If


            ElseIf bolProcessHelp Then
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

            ElseIf bolItemIssueHelp Then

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

            ElseIf bolTagItemIssueHelp Then

                frmMaster = New frmStock
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbItem = oTagItemData.SelectAllForSalesRecord(0, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbItem
                    SearchGrid.HelpField = "ItemName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Item Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolItemReceivedHelp Then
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
#End Region

#Region " Reset Controls "

    Private Sub ResetHeaderControls()

        With Me

            .dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpDeliveryDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .txtWorker.Tag = 0
            .txtWorker.Text = ""
            .txtProcess.Tag = 0
            .txtProcess.Text = ""
            .txtPurchaseBillNo.Tag = 0
            .txtPurchaseBillNo.Text = ""

            .txtJobOrder.Tag = 0
            .txtJobOrder.Text = ""

            .txtNotes.Text = ""
            .cmbStatus.SelectedIndex = CONST_STATUS_PENDING

            .dgItemIssueDetail.RowCount = 0
            .dgItemIssueDetail.Rows.Clear()

            .dgItemReceivedDetail.RowCount = 0
            .dgItemReceivedDetail.Rows.Clear()

            .txtItemReceived.Tag = 0
            .txtItemReceived.Text = ""
            .chkCalculateAverage.Checked = True
            .txtReferenceNo.Text = ""
            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub

    Private Sub ResetItemIssueDetail()
        With Me
            .txtItemIssue.Tag = 0
            .txtItemIssue.Text = ""
            .txtIssueQuantity.Text = ""
            .txtIssueRate.Text = ""
            .txtIssueAmount.Text = ""
            .dblItemIssueRate = 0
            .dblItemIssueStock = 0
            .intItemIssueItemCode = 0
            .intItemIssueTagItemCode = 0
        End With
    End Sub
    Private Sub ResetItemReceivedDetail()
        With Me
            .txtProductionColor.Tag = 0
            .txtProductionColor.Text = ""
            '.txtProductionDesignNo.Tag = 0
            '.txtProductionDesignNo.Text = ""
            .txtProductionLotNo.Tag = 0
            .txtProductionLotNo.Text = ""
            .txtProductionSize.Tag = 0
            .txtProductionSize.Text = ""
            .txtLabourPerQuantity.Text = 0
            .txtReceivedQuantity.Text = ""
        End With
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

#Region " Got Pending Job Received Item"
    Private Sub GetPendingJobReceivedItems()
        Dim strSql As String
        Dim oGetData As New Business.GetRecordSet

        Try

            strSql = "SELECT    tranJobInHeader.Code, " & _
                     "          tranJobInHeader.DocumentDate, " & _
                     "          tranJobInHeader.DocumentNo,  " & _
                     "          ISNULL(mstWorker.Name,'') as WorkerName " & _
                     "FROM      tranJobInHeader " & _
                     "          LEFT JOIN mstWorker ON tranJobInHeader.WorkerCode = mstWorker.Code " & _
                     "WHERE     tranJobInHeader.ProcessStatus = 0 And tranJobInHeader.NextProcessCode = 0 And tranJobInHeader.NextProcessWorkerCode = 0 " & _
                     "ORDER BY  tranJobInHeader.DocumentDate DESC, tranJobInHeader.DocumentNo DESC "

            dtbPendingJobReceivedItems = oGetData.OpenRecordSet(strSql)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Text Box Key Up Event "

    Private Sub txtWorker_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtWorker.KeyUp

        If e.KeyCode <> Keys.Tab And txtWorker.Text <> "" Then

            bolWorkerHelp = True
            bolTagItemIssueHelp = False
            bolIssueColorHelp = False
            bolProductionColorHelp = False
            bolItemIssueHelp = False
            bolItemReceivedHelp = False
            bolProcessHelp = False
            bolPurchaseBillHelp = False
            bolProductionColorHelp = False
            bolIssueSizeHelp = False
            bolProductionSizeHelp = False
            bolJobOrderHelp = False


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
    Private Sub txtIssueSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtIssueSize.KeyUp
        If e.KeyCode <> Keys.Tab And txtIssueSize.Text <> "" Then
            bolTagItemIssueHelp = False
            bolItemIssueHelp = False
            bolWorkerHelp = False
            bolItemReceivedHelp = False
            bolProcessHelp = False
            bolPurchaseBillHelp = False
            bolIssueColorHelp = False
            bolProductionColorHelp = False
            bolIssueSizeHelp = True
            bolProductionSizeHelp = False
            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"


            SearchGrid.dtTable = dtbSize
            SearchGrid.HelpField = "SizeName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtIssueSize.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Size Help"
        End If
    End Sub

    Private Sub txtProductionSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProductionSize.KeyUp
        If e.KeyCode <> Keys.Tab And txtProductionSize.Text <> "" Then
            bolTagItemIssueHelp = False
            bolItemIssueHelp = False
            bolWorkerHelp = False
            bolItemReceivedHelp = False
            bolProcessHelp = False
            bolPurchaseBillHelp = False
            bolIssueColorHelp = False
            bolProductionColorHelp = False
            bolIssueSizeHelp = False
            bolProductionSizeHelp = True
            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"


            SearchGrid.dtTable = dtbSize
            SearchGrid.HelpField = "SizeName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtProductionSize.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Size Help"
        End If
    End Sub

    Private Sub txtIssueColor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtIssueColor.KeyUp

        If e.KeyCode <> Keys.Tab And txtIssueColor.Text <> "" Then
            bolTagItemIssueHelp = False
            bolItemIssueHelp = False
            bolWorkerHelp = False
            bolItemReceivedHelp = False
            bolProcessHelp = False
            bolPurchaseBillHelp = False
            bolIssueColorHelp = True
            bolProductionColorHelp = False
            bolIssueSizeHelp = False
            bolProductionSizeHelp = False

            bolJobOrderHelp = False
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"


            SearchGrid.dtTable = dtbColor
            SearchGrid.HelpField = "ColorName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtIssueColor.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Color Help"
        End If
    End Sub
    Private Sub txtProductionColor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProductionColor.KeyUp
        If e.KeyCode <> Keys.Tab And txtProductionColor.Text <> "" Then

            bolTagItemIssueHelp = False
            bolItemIssueHelp = False
            bolWorkerHelp = False
            bolItemReceivedHelp = False
            bolProcessHelp = False
            bolPurchaseBillHelp = False
            bolIssueColorHelp = False
            bolProductionColorHelp = True
            bolIssueSizeHelp = False
            bolProductionSizeHelp = False
            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"


            SearchGrid.dtTable = dtbColor
            SearchGrid.HelpField = "ColorName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtProductionColor.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Color Help"
        End If
    End Sub

    Private Sub txtItemIssue_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItemIssue.KeyUp

        If e.KeyCode <> Keys.Tab And txtItemIssue.Text <> "" And e.KeyCode <> Keys.F4 Then

            bolTagItemIssueHelp = True
            bolItemIssueHelp = False
            bolWorkerHelp = False
            bolItemReceivedHelp = False
            bolProcessHelp = False
            bolPurchaseBillHelp = False
            bolIssueColorHelp = False
            bolProductionColorHelp = False
            bolIssueSizeHelp = False
            bolProductionSizeHelp = False
            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"


            SearchGrid.dtTable = dtbTagItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtItemIssue.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Issue Item Help"
        ElseIf e.KeyCode = Keys.F4 Then
            bolTagItemIssueHelp = False
            bolItemIssueHelp = True
            bolWorkerHelp = False
            bolItemReceivedHelp = False
            bolProcessHelp = False
            bolPurchaseBillHelp = False
            bolIssueColorHelp = False
            bolProductionColorHelp = False
            bolIssueSizeHelp = False
            bolProductionSizeHelp = False

            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"


            SearchGrid.dtTable = dtbItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtItemIssue.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Issue Item Help"
        End If
    End Sub

    Private Sub txtItemReceived_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItemReceived.KeyUp
        If e.KeyCode <> Keys.Tab And txtItemReceived.Text <> "" Then

            bolTagItemIssueHelp = False
            bolItemIssueHelp = False
            bolWorkerHelp = False
            bolItemReceivedHelp = True
            bolProcessHelp = False
            bolPurchaseBillHelp = False
            bolIssueColorHelp = False
            bolProductionColorHelp = False
            bolIssueSizeHelp = False
            bolProductionSizeHelp = False
            bolJobOrderHelp = False


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            If dtbItem.Rows.Count > 0 Then
                SearchGrid.dtTable = dtbItem
                SearchGrid.HelpField = "ItemName"
                SearchGrid.LoadDataTableData = True
                SearchGrid.SearchGridNew.Columns(0).Visible = False

                SearchGrid.txtSearch.Text = txtItemReceived.Text
                SearchGrid.txtSearch.Focus()
                lblHelpName.Text = "Received Item Help"
            End If
        End If
    End Sub

    Private Sub txtProcess_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProcess.KeyUp

        If e.KeyCode <> Keys.Tab And txtProcess.Text <> "" Then

            bolTagItemIssueHelp = False
            bolItemIssueHelp = False
            bolWorkerHelp = False
            bolItemReceivedHelp = False
            bolProcessHelp = True
            bolPurchaseBillHelp = False
            bolIssueColorHelp = False
            bolProductionColorHelp = False
            bolIssueSizeHelp = False
            bolProductionSizeHelp = False
            bolJobOrderHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            If dtbProcess.Rows.Count > 0 Then
                SearchGrid.dtTable = dtbProcess
                SearchGrid.HelpField = "ProcessName"
                SearchGrid.LoadDataTableData = True
                SearchGrid.SearchGridNew.Columns(0).Visible = False
                SearchGrid.txtSearch.Text = txtProcess.Text
                SearchGrid.txtSearch.Focus()
                lblHelpName.Text = "Process Help"
            End If
        End If
    End Sub

    Private Sub btnPurchaseBillHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPurchaseBillHelp.Click
        bolTagItemIssueHelp = False
        bolItemIssueHelp = False
        bolWorkerHelp = False
        bolItemReceivedHelp = False
        bolProcessHelp = False
        bolPurchaseBillHelp = True
        bolIssueColorHelp = False
        bolProductionColorHelp = False
        bolIssueSizeHelp = False
        bolProductionSizeHelp = False
        bolJobOrderHelp = False

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        'lblInstruction.Text = "Press F7 To Add New Master"

        If dtbPurchaseData.Rows.Count > 0 Then
            SearchGrid.dtTable = dtbPurchaseData
            SearchGrid.HelpField = "DocumentNo"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtProcess.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Purchase Bill Help"
        End If
    End Sub

    Private Sub btnJobOrderHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnJobOrderHelp.Click
        bolTagItemIssueHelp = False
        bolItemIssueHelp = False
        bolWorkerHelp = False
        bolItemReceivedHelp = False
        bolProcessHelp = False
        bolPurchaseBillHelp = False
        bolIssueColorHelp = False
        bolProductionColorHelp = False
        bolIssueSizeHelp = False
        bolProductionSizeHelp = False
        bolJobOrderHelp = True

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        'lblInstruction.Text = "Press F7 To Add New Master"


        SearchGrid.dtTable = dtbJobOrder
        SearchGrid.HelpField = "DocumentNo"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(0).Visible = False
        SearchGrid.txtSearch.Text = ""
        SearchGrid.txtSearch.Focus()
        lblHelpName.Text = "Job ORder Help"

    End Sub

#End Region

#Region " Size, LotNo, Design No Validated "

    Private Sub txtIssueDesignNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIssueDesignNo.Validated

        Dim myDataView As DataView
        Dim objDBError As New Business.DBError

        Try

            If txtIssueDesignNo.Text <> "" Then

                myDataView = New DataView(dtbDesignNo)
                myDataView.RowFilter = "DesignNoName Like '" & txtIssueDesignNo.Text & "'"

                If myDataView.Count > 0 Then
                    txtIssueDesignNo.Tag = myDataView.Item(0)("DesignNoCode")
                Else
                    If MsgBox("Do You Want To Add New Design No ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                        With oDesignNoEnt
                            .Name = txtIssueDesignNo.Text
                        End With

                        objDBError = oDesignNoData.InsertRecord(oDesignNoEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            txtIssueDesignNo.Tag = objDBError.ReturnCode
                        End If

                        dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    Else
                        txtIssueDesignNo.Text = ""
                    End If

                End If

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtProductionDesignNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProductionDesignNo.Validated

        Dim myDataView As DataView
        Dim objDBError As New Business.DBError
        oDesignNoData = New Business.DesignNo
        oDesignNoEnt = New Entities.DesignNo

        Try

            If txtProductionDesignNo.Text <> "" Then

                myDataView = New DataView(dtbDesignNo)
                myDataView.RowFilter = "DesignNoName Like '" & txtProductionDesignNo.Text & "'"

                If myDataView.Count > 0 Then
                    txtProductionDesignNo.Tag = myDataView.Item(0)("DesignNoCode")
                Else
                    If MsgBox("Do You Want To Add New Design No ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                        With oDesignNoEnt
                            .Name = txtProductionDesignNo.Text
                        End With

                        objDBError = oDesignNoData.InsertRecord(oDesignNoEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            txtProductionDesignNo.Tag = objDBError.ReturnCode
                        End If

                        dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    Else
                        txtProductionDesignNo.Text = ""
                    End If

                End If
            Else
                txtProductionDesignNo.Tag = 0
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtProductionLotNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProductionLotNo.Validated

        Dim myDataView As DataView
        Dim objDBError As New Business.DBError

        Try

            If txtProductionLotNo.Text <> "" Then

                myDataView = New DataView(dtbLotNo)
                myDataView.RowFilter = "LotNoName Like '" & txtProductionLotNo.Text & "'"

                If myDataView.Count > 0 Then
                    txtProductionLotNo.Tag = myDataView.Item(0)("DesignNoCode")
                Else
                    If MsgBox("Do You Want To Add New Lot No ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                        With oLotNoEnt
                            .Name = txtProductionLotNo.Text
                        End With

                        objDBError = oLotNoData.InsertRecord(oLotNoEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            txtProductionLotNo.Tag = objDBError.ReturnCode
                        End If

                        dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    Else
                        txtProductionLotNo.Text = ""
                    End If

                End If
            Else
                txtProductionLotNo.Tag = 0
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub


#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click
        Try
            If bolTagItemIssueHelp Then

                txtItemIssue.Tag = r(0)
                txtItemIssue.Text = r(3)

                oTagItemEnt = oTagItemData.SelectSingleRecord(txtItemIssue.Tag)

                If oTagItemEnt IsNot Nothing Then

                    txtIssueRate.Text = Format(oTagItemEnt.CostPrice, "#0.00")
                    dblItemIssueStock = oTagItemEnt.CurrentStock

                    intItemIssueItemCode = oTagItemEnt.ItemCode
                    intItemIssueTagItemCode = oTagItemEnt.Code

                    txtIssueDesignNo.Tag = oTagItemEnt.DesignCode
                    oDesignNoEnt = oDesignNoData.SelectSingleRecord(oTagItemEnt.DesignCode)

                    If oDesignNoEnt IsNot Nothing Then
                        txtIssueDesignNo.Text = oDesignNoEnt.Name
                    Else
                        txtIssueDesignNo.Text = ""
                    End If

                    txtIssueColor.Tag = oTagItemEnt.ColorCode
                    oColorEnt = oColorData.SelectSingleRecord(oTagItemEnt.ColorCode)
                    If oColorEnt IsNot Nothing Then
                        txtIssueColor.Text = oColorEnt.Name
                    Else
                        txtIssueColor.Text = ""
                    End If

                    txtIssueSize.Tag = oTagItemEnt.SizeCode
                    oSizeEnt = oSizeData.SelectSingleRecord(oTagItemEnt.SizeCode)
                    If oSizeEnt IsNot Nothing Then
                        txtIssueSize.Text = oSizeEnt.Name
                    Else
                        txtIssueSize.Text = ""
                    End If

                    txtIssueQuantity.Text = dblItemIssueStock
                    txtIssueQuantity.Focus()

                Else
                    dblItemIssueRate = 0
                    dblItemIssueStock = 0
                End If


            ElseIf bolItemIssueHelp Then
                txtItemIssue.Tag = r(0)
                txtItemIssue.Text = r(1)
                intItemIssueItemCode = r(0)
                txtIssueDesignNo.Focus()

            ElseIf bolProcessHelp Then
                txtProcess.Tag = r(0)
                txtProcess.Text = r(1)

                dtpDeliveryDate.Focus()

            ElseIf bolIssueColorHelp Then
                txtIssueColor.Tag = r(0)
                txtIssueColor.Text = r(1)
                txtIssueQuantity.Focus()


            ElseIf bolJobOrderHelp Then
                txtJobOrder.Tag = r(0)
                txtJobOrder.Text = r(2)
                Call GetJobOrderData()
                txtWorker.Focus()

            ElseIf bolProductionColorHelp Then
                txtProductionColor.Tag = r(0)
                txtProductionColor.Text = r(1)
                txtReceivedQuantity.Focus()

            ElseIf bolIssueSizeHelp Then
                txtIssueSize.Tag = r(0)
                txtIssueSize.Text = r(1)
                txtIssueColor.Focus()
            ElseIf bolProductionSizeHelp Then
                txtProductionSize.Tag = r(0)
                txtProductionSize.Text = r(1)
                txtProductionColor.Focus()

            ElseIf bolItemReceivedHelp Then
                txtItemReceived.Tag = r(0)
                txtItemReceived.Text = r(1)

                txtProductionDesignNo.Focus()

            ElseIf bolPurchaseBillHelp Then

                txtPurchaseBillNo.Tag = r(0)
                txtPurchaseBillNo.Text = r(3)
                Call GetPurchaseBillWiseIssueItems()

                txtWorker.Focus()

            ElseIf bolPendingJobReceivedItemHelp Then
                txtPendingJobRecievedEntry.Tag = r(0)
                txtPendingJobRecievedEntry.Text = r(1)

                Call GetJobReceivedBillWiseIssueItems()

                txtWorker.Focus()

            ElseIf bolWorkerHelp Then
                txtWorker.Tag = r(0)
                txtWorker.Text = r(1)

                oWorkerEnt = oWorkerData.SelectSingleRecord(txtWorker.Tag)
                If oWorkerEnt IsNot Nothing Then
                    txtProcess.Tag = oWorkerEnt.ProcessCode
                    oProcessEnt = oProcessData.SelectSingleRecord(oWorkerEnt.ProcessCode)
                    If oProcessEnt IsNot Nothing Then
                        txtProcess.Tag = oProcessEnt.Code
                        txtProcess.Text = oProcessEnt.Name
                        dtpDeliveryDate.Focus()
                    Else
                        txtProcess.Focus()
                    End If
                Else
                    txtProcess.Focus()
                End If

            End If

            lblInstruction.Text = ""
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#Region " Get Job Received Wise Issue Items "
    Private Sub GetJobReceivedBillWiseIssueItems()
        Dim intRowPosition As Integer
        Dim strSql As String
        Dim dtbJobReceivedItems As New DataTable
        Dim oGetData As New Business.GetRecordSet

        Try

            strSql = "SELECT	tranJobInNewItemDetail.ItemCode AS ItemCode, " & _
                     "          0 As TagItemCode, " & _
                     "          ISNULL(mstItem.Name,'') As ItemName, " & _
                     "          ISNULL(tranJobInNewItemDetail.DesignCode,0) As DesignCode, " & _
                     "          ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                     "          ISNULL(tranJobInNewItemDetail.SizeCode,0) As SizeCode, " & _
                     "          ISNULL(mstSize.Name,'') As SizeName, " & _
                     "          ISNULL(tranJobInNewItemDetail.ColorCode,0) As ColorCode, " & _
                     "          ISNULL(mstColor.Name,'') As ColorName, " & _
                     "          ISNULL(tranJobInNewItemDetail.Quantity,0) As Quantity, " & _
                     "          ISNULL(tranJobInNewItemDetail.CostRate,0) As CostRate, " & _
                     "          ISNULL(tranJobInNewItemDetail.Quantity * tranJobInNewItemDetail.CostRate,0) As Amount " & _
                     "FROM      tranJobInNewItemDetail " & _
                     "          LEFT JOIN mstDesignNo On tranJobInNewItemDetail.DesignCode = mstDesignNo.Code " & _
                     "          LEFT JOIN mstSize On tranJobInNewItemDetail.SizeCode = mstSize.Code " & _
                     "          LEFT JOIN mstColor On tranJobInNewItemDetail.ColorCode = mstColor.Code " & _
                     "          LEFT JOIN mstItem ON tranJobInNewItemDetail.ItemCode = mstItem.Code " & _
                     "WHERE     tranJobInNewItemDetail.HeaderCode = " & txtPendingJobRecievedEntry.Tag

            dtbJobReceivedItems = oGetData.OpenRecordSet(strSql)
            If dtbJobReceivedItems.Rows.Count > 0 Then
                For intI As Integer = 0 To dtbJobReceivedItems.Rows.Count - 1
                    dgItemIssueDetail.Rows.Add(1)
                    intRowPosition = dgItemIssueDetail.Rows.Count - 1

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, intRowPosition).Value = GridRowStatus.Add
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_CODE, intRowPosition).Value = 0

                    If bolEditRecord Then
                        dgItemIssueDetail.Item(CONST_GRID_ISSUE_HEADERCODE, intRowPosition).Value = intSelectedCode
                    Else
                        dgItemIssueDetail.Item(CONST_GRID_ISSUE_HEADERCODE, intRowPosition).Value = 0
                    End If

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMCODE, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("ItemCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_TAGITEMCODE, intRowPosition).Value = 0
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMNAME, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("ItemName")

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNCODE, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("DesignCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNNO, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("DesignNo")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_SIZECODE, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("SizeCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_SIZENAME, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("SizeName")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORNAME, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("ColorName")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORCODE, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("ColorCode")

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_QUANTITY, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("Quantity")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_PCS, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("Quantity")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COSTRATE, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("CostRate")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_AMOUNT, intRowPosition).Value = dtbJobReceivedItems.Rows(intI)("Amount")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_CHECKFORAVERAGE, intRowPosition).Value = 1

                Next
            End If

            Call GetTotalOfGrid()

            Call ResetItemIssueDetail()
            txtItemIssue.Focus()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Get Purchase Bill Wise Issue Items "
    Private Sub GetPurchaseBillWiseIssueItems()
        Dim intRowPosition As Integer
        Dim strSql As String
        Dim dtbPurchaseBillItems As New DataTable
        Dim oGetData As New Business.GetRecordSet

        Try

            strSql = "SELECT	tranPurchaseDetail.ItemCode AS ItemCode, " & _
                     "          ISNULL(mstTagItem.Code,0) As TagItemCode, " & _
                     "          ISNULL(mstItem.Name,'') As ItemName, " & _
                     "          ISNULL(mstTagItem.DesignCode,0) As DesignCode, " & _
                     "          ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                     "          ISNULL(mstTagItem.SizeCode,0) As SizeCode, " & _
                     "          ISNULL(mstSize.Name,'') As SizeName, " & _
                     "          ISNULL(mstTagItem.ColorCode,0) As ColorCode, " & _
                     "          ISNULL(mstColor.Name,'') As ColorName, " & _
                     "          ISNULL(mstTagItem.CurrentStock,0) As Quantity, " & _
                     "          ISNULL(mstTagItem.CostPrice,0) As CostRate, " & _
                     "          ISNULL(mstTagItem.CurrentStock * mstTagItem.CostPrice,0) As Amount " & _
                     "FROM      tranPurchaseDetail " & _
                     "          LEFT JOIN mstTagItem On tranPurchaseDetail.Code = mstTagItem.PurchaseDetailCode " & _
                     "          LEFT JOIN mstDesignNo On mstTagItem.DesignCode = mstDesignNo.Code " & _
                     "          LEFT JOIN mstSize On mstTagItem.SizeCode = mstSize.Code " & _
                     "          LEFT JOIN mstColor On mstTagItem.ColorCode = mstColor.Code " & _
                     "          LEFT JOIN mstItem ON tranPurchaseDetail.ItemCode = mstItem.Code " & _
                     "WHERE     tranPurchaseDetail.HeaderCode = " & txtPurchaseBillNo.Tag

            dtbPurchaseBillItems = oGetData.OpenRecordSet(strSql)
            If dtbPurchaseBillItems.Rows.Count > 0 Then
                For intI As Integer = 0 To dtbPurchaseBillItems.Rows.Count - 1
                    dgItemIssueDetail.Rows.Add(1)
                    intRowPosition = dgItemIssueDetail.Rows.Count - 1

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, intRowPosition).Value = GridRowStatus.Add
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_CODE, intRowPosition).Value = 0

                    If bolEditRecord Then
                        dgItemIssueDetail.Item(CONST_GRID_ISSUE_HEADERCODE, intRowPosition).Value = intSelectedCode
                    Else
                        dgItemIssueDetail.Item(CONST_GRID_ISSUE_HEADERCODE, intRowPosition).Value = 0
                    End If

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMCODE, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("ItemCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_TAGITEMCODE, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("TagItemCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMNAME, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("ItemName")

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNCODE, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("DesignCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNNO, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("DesignNo")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_SIZECODE, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("SizeCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_SIZENAME, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("SizeName")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORNAME, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("ColorName")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORCODE, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("ColorCode")

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_QUANTITY, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("Quantity")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_PCS, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("Quantity")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COSTRATE, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("CostRate")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_AMOUNT, intRowPosition).Value = dtbPurchaseBillItems.Rows(intI)("Amount")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_CHECKFORAVERAGE, intRowPosition).Value = 1

                Next
            End If

            Call GetTotalOfGrid()

            Call ResetItemIssueDetail()
            txtItemIssue.Focus()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Help Exit Button "


    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
        lblInstruction.Text = ""
        If bolItemReceivedHelp Then
            txtItemReceived.Tag = 0
            txtItemReceived.Text = ""
            txtItemReceived.Focus()
        ElseIf bolProcessHelp Then
            txtProcess.Focus()
            txtProcess.Tag = 0
            txtProcess.Text = ""
        ElseIf bolTagItemIssueHelp Then
            txtItemIssue.Focus()
            txtItemIssue.Tag = 0
            txtItemIssue.Text = ""
        ElseIf bolItemIssueHelp Then
            txtItemIssue.Focus()
            txtItemIssue.Tag = 0
            txtItemIssue.Text = ""
        ElseIf bolWorkerHelp Then
            txtWorker.Tag = 0
            txtWorker.Text = ""
            txtWorker.Focus()
        ElseIf bolPurchaseBillHelp Then
            txtPurchaseBillNo.Tag = 0
            txtPurchaseBillNo.Text = ""
            btnPurchaseBillHelp.Focus()
        End If
    End Sub

#End Region

#End Region

#Region " Quantity Text Box Validated "

    Private Sub txtIssueQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIssueQuantity.Validated
        If Val(txtIssueQuantity.Text) > 0 Then
            txtIssueQuantity.Text = Format(CDbl(txtIssueQuantity.Text), "#0.00")
            If Val(txtIssueRate.Text) > 0 Then
                txtIssueAmount.Text = Format(CDbl(txtIssueQuantity.Text) * CDbl(txtIssueRate.Text), "#0.00")
            Else
                txtIssueAmount.Text = 0
            End If

            txtIssueRate.Focus()
        End If
    End Sub

    Private Sub txtIssueRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIssueRate.Validated
        If Val(txtIssueRate.Text) <> 0 Then
            txtIssueRate.Text = Format(CDbl(txtIssueRate.Text), "#0.00")
            If Val(txtIssueQuantity.Text) > 0 Then
                txtIssueAmount.Text = Format(CDbl(txtIssueQuantity.Text) * CDbl(txtIssueRate.Text), "#0.00")
            Else
                txtIssueAmount.Text = 0
            End If

            btnIssueAdd.Focus()
        End If
    End Sub

    Private Sub txtReceivedQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReceivedQuantity.Validated
        If Val(txtReceivedQuantity.Text) > 0 Then
            txtReceivedQuantity.Text = Format(CDbl(txtReceivedQuantity.Text), "#0.00")
        End If
    End Sub


#End Region

#Region " Button Add Item Issue Detail "

    Private Sub btnIssueAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnIssueAdd.Click
        Dim objDBError As New Business.DBError
        Dim intRowPosition As Integer

        Try

            If txtItemIssue.Tag > 0 And Val(txtIssueQuantity.Text) > 0 Then

                dgItemIssueDetail.Rows.Add(1)
                intRowPosition = dgItemIssueDetail.Rows.Count - 1

                dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, intRowPosition).Value = GridRowStatus.Add
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_CODE, intRowPosition).Value = 0

                If bolEditRecord Then
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_HEADERCODE, intRowPosition).Value = intSelectedCode
                Else
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_HEADERCODE, intRowPosition).Value = 0
                End If

                dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMCODE, intRowPosition).Value = intItemIssueItemCode
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_TAGITEMCODE, intRowPosition).Value = intItemIssueTagItemCode
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMNAME, intRowPosition).Value = txtItemIssue.Text

                dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNCODE, intRowPosition).Value = txtIssueDesignNo.Tag
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNNO, intRowPosition).Value = txtIssueDesignNo.Text
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_SIZECODE, intRowPosition).Value = txtIssueSize.Tag
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_SIZENAME, intRowPosition).Value = txtIssueSize.Text
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORCODE, intRowPosition).Value = txtIssueColor.Tag
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORNAME, intRowPosition).Value = txtIssueColor.Text

                dgItemIssueDetail.Item(CONST_GRID_ISSUE_QUANTITY, intRowPosition).Value = txtIssueQuantity.Text
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_PCS, intRowPosition).Value = txtIssueRate.Text
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_COSTRATE, intRowPosition).Value = txtIssueRate.Text
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_AMOUNT, intRowPosition).Value = txtIssueAmount.Text
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_CHECKFORAVERAGE, intRowPosition).Value = IIf(chkCalculateAverage.Checked, 1, 0)

                Call GetTotalOfGrid()

                Call ResetItemIssueDetail()
                txtItemIssue.Focus()

            Else
                Call MsgBox("Please Select Issue Item Or Quantity...!", MsgBoxStyle.Information, Me.Text)
                txtItemIssue.Focus()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Button Add Item Received Detail "

    Private Sub btnReceivedAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReceivedAdd.Click

        Dim objDBError As New Business.DBError
        Dim intRowPosition As Integer
        Try

            If txtItemReceived.Tag > 0 And Val(txtReceivedQuantity.Text) > 0 Then
                dgItemReceivedDetail.Rows.Add(1)
                intRowPosition = dgItemReceivedDetail.Rows.Count - 1

                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ROWSTATUS, intRowPosition).Value = GridRowStatus.Add
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_CODE, intRowPosition).Value = 0

                If bolEditRecord Then
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_HEADERCODE, intRowPosition).Value = intSelectedCode
                Else
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_HEADERCODE, intRowPosition).Value = 0
                End If

                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMCODE, intRowPosition).Value = txtItemReceived.Tag
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMNAME, intRowPosition).Value = txtItemReceived.Text
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_CODE, intRowPosition).Value = txtProductionDesignNo.Tag
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_NAME, intRowPosition).Value = txtProductionDesignNo.Text

                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_CODE, intRowPosition).Value = txtProductionLotNo.Tag
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_NAME, intRowPosition).Value = txtProductionLotNo.Text

                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZECODE, intRowPosition).Value = txtProductionSize.Tag
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZENAME, intRowPosition).Value = txtProductionSize.Text

                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORCODE, intRowPosition).Value = txtProductionColor.Tag
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORNAME, intRowPosition).Value = txtProductionColor.Text

                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_QUANTITY, intRowPosition).Value = txtReceivedQuantity.Text
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LABOURPERQUANTITY, intRowPosition).Value = Format(CDbl(txtLabourPerQuantity.Text), "#0.00")
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_JOBORDERDETAIL_CODE, intRowPosition).Value = 0

                Call GetTotalOfGrid()
                Call ResetItemReceivedDetail()
                txtProductionSize.Focus()

            Else

                Call MsgBox("Please Select Received Item Or Quantity...!", MsgBoxStyle.Information, Me.Text)
                txtItemReceived.Focus()

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region "Toolbar Button Events"

#Region " Add Click "

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetHeaderControls()
        Call ResetItemIssueDetail()
        Call ResetItemReceivedDetail()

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

        ResetHeaderControls()
        ResetItemIssueDetail()
        ResetItemReceivedDetail()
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

        Call SaveData()
        SetToolBarButton(frmMode.Add)
        bolAddRecord = True
        bolEditRecord = False

    End Sub
#End Region

#Region "Print Click"
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Call PrintJobIssueDetail()

        If TabControlMain.SelectedTab.TabIndex = 0 Then
            Call ResetHeaderControls()
            Call ResetItemIssueDetail()
            Call ResetItemReceivedDetail()
            SetToolBarButton(frmMode.Add)

            bolAddRecord = True
            bolEditRecord = False

        End If

    End Sub

    Private Sub PrintJobIssueDetail()

        Dim ShowViewer As New frmReportViewer
        Dim dtbReportData As New DataTable

        Try
            dtbReportData = oHeaderData.PrintBill(intSelectedCode)
            If dtbReportData IsNot Nothing Then
                If ObjInfoCtl.ShowPrintPreview = CONST_NO Then
                    'Print Directly Start
                    Dim report As LocalReport = New LocalReport()
                    report.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_JOBWORK_ISSUE.rdlc"

                    report.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_JobIssuePrint", dtbReportData))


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
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_JOBWORK_ISSUE.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "VOUCHER_JOBWORK_ISSUE.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_JOBWORK_ISSUE.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "VOUCHER_JOBWORK_ISSUE.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_JobIssuePrint", dtbReportData))


                    ShowViewer.Show()


                End If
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

#Region " Get Total Of Grid "
    Private Sub GetTotalOfGrid()
        Dim dblIssueTotalQuantity As Double
        Dim dblIssueTotalPcs As Double
        Dim dblIssueTotalAmount As Double

        Dim dblReceivedTotalQuantity As Double

        Try
            For intLoop As Integer = 0 To dgItemIssueDetail.RowCount - 1
                If dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, intLoop).Value <> GridRowStatus.Delete Then
                    dblIssueTotalAmount += dgItemIssueDetail.Item(CONST_GRID_ISSUE_AMOUNT, intLoop).Value
                    dblIssueTotalPcs += dgItemIssueDetail.Item(CONST_GRID_ISSUE_PCS, intLoop).Value
                    dblIssueTotalQuantity += dgItemIssueDetail.Item(CONST_GRID_ISSUE_QUANTITY, intLoop).Value
                End If
            Next

            lblIssueTotalQuantity.Text = Format(dblIssueTotalQuantity, "#0.00")
            lblIssueTotalPcs.Text = Format(dblIssueTotalPcs, "#0.00")
            lblIssueTotalAmount.Text = Format(dblIssueTotalAmount, "#0.00")


            For intLoop As Integer = 0 To dgItemReceivedDetail.RowCount - 1
                If dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ROWSTATUS, intLoop).Value <> GridRowStatus.Delete Then
                    dblReceivedTotalQuantity += dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_QUANTITY, intLoop).Value
                End If
            Next

            lblReceivedTotalQuantity.Text = Format(dblReceivedTotalQuantity, "#0.00")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Methods "

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)
        Try

            oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)

            With Me
                .dtpDocumentDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                .lblDocumentNo.Text = oHeaderEnt.DocumentNoPrefix & oHeaderEnt.DocumentNo & oHeaderEnt.DocumentNoSufix
                .dtpDeliveryDate.Text = Format(oHeaderEnt.DeliveryDate, "dd/MM/yyyy")
                .txtWorker.Tag = oHeaderEnt.WorkerCode
                oWorkerEnt = oWorkerData.SelectSingleRecord(oHeaderEnt.WorkerCode)
                If oWorkerEnt IsNot Nothing Then
                    .txtWorker.Text = oWorkerEnt.Name
                Else
                    .txtWorker.Text = ""
                End If

                .txtProcess.Tag = oHeaderEnt.ProcessCode
                oProcessEnt = oProcessData.SelectSingleRecord(oHeaderEnt.ProcessCode)
                If oProcessEnt IsNot Nothing Then
                    .txtProcess.Text = oProcessEnt.Name
                Else
                    .txtProcess.Text = ""
                End If

                .txtPurchaseBillNo.Tag = oHeaderEnt.PurchaseHeaderCode
                oPurchaseEnt = oPurchaseData.SelectSingleRecord(oHeaderEnt.PurchaseHeaderCode)
                If oPurchaseEnt IsNot Nothing Then
                    .txtPurchaseBillNo.Text = oPurchaseEnt.DocumentNo
                Else
                    .txtPurchaseBillNo.Text = ""
                End If

                .txtNotes.Text = oHeaderEnt.Notes
                .cmbStatus.SelectedIndex = oHeaderEnt.Status
                .txtReferenceNo.Text = oHeaderEnt.ReferenceNo
                .chkCalculateAverage.Checked = IIf(oHeaderEnt.CalculateAverageQuantity = 1, True, False)
            End With

            'Fill Item Issue Grid
            dtbItemIssueDetail = oItemIssueData.SelectAllRecords(intPassCode)

            dgItemIssueDetail.RowCount = 0
            dgItemIssueDetail.Rows.Clear()

            If dtbItemIssueDetail.Rows.Count > 0 Then


                dgItemIssueDetail.Rows.Add(dtbItemIssueDetail.Rows.Count)
                For intDetail As Integer = 0 To dtbItemIssueDetail.Rows.Count - 1
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, intDetail).Value = GridRowStatus.Ideal
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_CODE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("Code")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COSTRATE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("CostRate")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_HEADERCODE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("HeaderCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMCODE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("ItemCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMNAME, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("ItemName")

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNCODE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("DesignCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNNO, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("DesignNoName")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_SIZECODE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("SizeCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_SIZENAME, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("SizeName")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORCODE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("ColorCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORNAME, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("ColorName")

                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_PCS, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("Pcs")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_QUANTITY, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("Quantity")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_TAGITEMCODE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("TagItemCode")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_AMOUNT, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("Amount")
                    dgItemIssueDetail.Item(CONST_GRID_ISSUE_CHECKFORAVERAGE, intDetail).Value = dtbItemIssueDetail.Rows(intDetail)("CalculateInAverageQuantity")
                Next

            End If


            'Fill Item Received Grid
            dtbItemReceivedDetail = oItemReceivedData.SelectAllRecords(intPassCode)

            dgItemReceivedDetail.RowCount = 0
            dgItemReceivedDetail.Rows.Clear()

            If dtbItemReceivedDetail.Rows.Count > 0 Then

                dgItemReceivedDetail.Rows.Add(dtbItemReceivedDetail.Rows.Count)

                For intDetail As Integer = 0 To dtbItemReceivedDetail.Rows.Count - 1
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ROWSTATUS, intDetail).Value = GridRowStatus.Ideal
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_CODE, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("Code")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORCODE, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("ColorCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORNAME, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("ColorName")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_CODE, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("DesignCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_NAME, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("DesignNoName")

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_CODE, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("LotNoCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_NAME, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("LotNoName")

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_HEADERCODE, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("HeaderCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMCODE, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("ItemCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMNAME, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("ItemName")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_QUANTITY, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("Quantity")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LABOURPERQUANTITY, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("LabourPerQuantity")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_JOBORDERDETAIL_CODE, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("JobOrderDetailCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZECODE, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("SizeCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZENAME, intDetail).Value = dtbItemReceivedDetail.Rows(intDetail)("SizeName")
                Next

            End If

            Call GetTotalOfGrid()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean
        Dim objDBError As New DBError
        Dim btyRowStatus As Byte

        Try
            If ValidateData() Then

                If bolAddRecord Then
                    Call GetVoucherTypeDetail()
                End If

                With oHeaderEnt
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .DeliveryDate = CDate(dtpDeliveryDate.Text)
                    .DocumentDate = CDate(dtpDocumentDate.Text)
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix
                    .Notes = txtNotes.Text
                    .ProcessCode = txtProcess.Tag
                    .Status = cmbStatus.SelectedIndex
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intVoucherType
                    .WorkerCode = txtWorker.Tag
                    .YearCode = ObjInfoCtl.YearCode
                    .ReferenceNo = txtReferenceNo.Text
                    .PurchaseHeaderCode = txtPurchaseBillNo.Tag
                    .CalculateAverageQuantity = IIf(chkCalculateAverage.Checked, 1, 0)
                    .JobOrderCode = txtJobOrder.Tag
                End With


                If bolAddRecord Then
                    objDBError = oHeaderData.InsertRecord(oHeaderEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Function
                    Else
                        intSelectedCode = objDBError.ReturnCode

                        'Save Item Issue
                        For intLoop As Integer = 0 To dgItemIssueDetail.RowCount - 1
                            With oItemIssueEnt
                                .Amount = dgItemIssueDetail.Item(CONST_GRID_ISSUE_AMOUNT, intLoop).Value
                                .CostRate = dgItemIssueDetail.Item(CONST_GRID_ISSUE_COSTRATE, intLoop).Value
                                .HeaderCode = intSelectedCode
                                .ItemCode = dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMCODE, intLoop).Value
                                .Pcs = dgItemIssueDetail.Item(CONST_GRID_ISSUE_PCS, intLoop).Value
                                .Quantity = dgItemIssueDetail.Item(CONST_GRID_ISSUE_QUANTITY, intLoop).Value
                                .TagItemCode = dgItemIssueDetail.Item(CONST_GRID_ISSUE_TAGITEMCODE, intLoop).Value
                                .ColorCode = dgItemIssueDetail.Item(CONST_GRID_ISSUE_COLORCODE, intLoop).Value
                                .DesignCode = dgItemIssueDetail.Item(CONST_GRID_ISSUE_DESIGNCODE, intLoop).Value
                                .LotNoCode = 0
                                If dgItemIssueDetail.Item(CONST_GRID_ISSUE_CHECKFORAVERAGE, intLoop).Value Then
                                    .CalculateInAverageQuantity = CONST_YES
                                Else
                                    .CalculateInAverageQuantity = CONST_NO
                                End If

                            End With

                            objDBError = oItemIssueData.InsertRecord(oItemIssueEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Issue Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                                Exit Function
                            End If
                        Next


                        'Save Item Received
                        For intLoop As Integer = 0 To dgItemReceivedDetail.RowCount - 1
                            With oItemReceivedEnt

                                .ColorCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORCODE, intLoop).Value
                                .DesignCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_CODE, intLoop).Value
                                .LotNoCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_CODE, intLoop).Value
                                .HeaderCode = intSelectedCode
                                .ItemCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMCODE, intLoop).Value
                                .Quantity = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_QUANTITY, intLoop).Value
                                .LabourPerQuantity = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LABOURPERQUANTITY, intLoop).Value
                                .JobOrderDetailCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_JOBORDERDETAIL_CODE, intLoop).Value
                                .SizeCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZECODE, intLoop).Value

                            End With

                            objDBError = oItemReceivedData.InsertRecord(oItemReceivedEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Received Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                objDBError = oHeaderData.DeleteRecord(intSelectedCode)
                                Exit Function
                            End If
                        Next


                        If MsgBox("Record Added Successfully...! Do You Want To Print Voucher ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                            PrintJobIssueDetail()
                        End If

                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetHeaderControls()
                        Call ResetItemIssueDetail()
                        Call ResetItemReceivedDetail()

                    End If
                Else 'Edit Record

                    oHeaderEnt.Code = intSelectedCode

                    objDBError = oHeaderData.UpdateRecord(oHeaderEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    Else

                        'Issue Detail
                        For intLoop As Integer = 0 To dgItemIssueDetail.RowCount - 1

                            btyRowStatus = dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, intLoop).Value

                            Select Case btyRowStatus
                                Case GridRowStatus.Add
                                    With oItemIssueEnt
                                        .Amount = dgItemIssueDetail.Item(CONST_GRID_ISSUE_AMOUNT, intLoop).Value
                                        .CostRate = dgItemIssueDetail.Item(CONST_GRID_ISSUE_COSTRATE, intLoop).Value
                                        .HeaderCode = intSelectedCode
                                        .ItemCode = dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMCODE, intLoop).Value
                                        .Pcs = dgItemIssueDetail.Item(CONST_GRID_ISSUE_PCS, intLoop).Value
                                        .Quantity = dgItemIssueDetail.Item(CONST_GRID_ISSUE_QUANTITY, intLoop).Value
                                        .TagItemCode = dgItemIssueDetail.Item(CONST_GRID_ISSUE_TAGITEMCODE, intLoop).Value
                                        If dgItemIssueDetail.Item(CONST_GRID_ISSUE_CHECKFORAVERAGE, intLoop).Value Then
                                            .CalculateInAverageQuantity = CONST_YES
                                        Else
                                            .CalculateInAverageQuantity = CONST_NO
                                        End If

                                    End With

                                    objDBError = oItemIssueData.InsertRecord(oItemIssueEnt)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Issue Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If
                                Case GridRowStatus.Delete
                                    objDBError = oItemIssueData.DeleteSingleRecord(dgItemIssueDetail.Item(CONST_GRID_ISSUE_CODE, intLoop).Value)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Issude Detail Delete : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If

                                Case GridRowStatus.Edit
                                    With oItemIssueEnt
                                        .Code = dgItemIssueDetail.Item(CONST_GRID_ISSUE_CODE, intLoop).Value
                                        .Amount = dgItemIssueDetail.Item(CONST_GRID_ISSUE_AMOUNT, intLoop).Value
                                        .CostRate = dgItemIssueDetail.Item(CONST_GRID_ISSUE_COSTRATE, intLoop).Value
                                        .HeaderCode = intSelectedCode
                                        .ItemCode = dgItemIssueDetail.Item(CONST_GRID_ISSUE_ITEMCODE, intLoop).Value
                                        .Pcs = dgItemIssueDetail.Item(CONST_GRID_ISSUE_PCS, intLoop).Value
                                        .Quantity = dgItemIssueDetail.Item(CONST_GRID_ISSUE_QUANTITY, intLoop).Value
                                        .TagItemCode = dgItemIssueDetail.Item(CONST_GRID_ISSUE_TAGITEMCODE, intLoop).Value

                                        If Not IsDBNull(dgItemIssueDetail.Item(CONST_GRID_ISSUE_CHECKFORAVERAGE, intLoop).Value) Then
                                            If dgItemIssueDetail.Item(CONST_GRID_ISSUE_CHECKFORAVERAGE, intLoop).Value Then
                                                .CalculateInAverageQuantity = CONST_YES
                                            Else
                                                .CalculateInAverageQuantity = CONST_NO
                                            End If
                                        Else
                                            .CalculateInAverageQuantity = CONST_NO
                                        End If

                                    End With

                                    objDBError = oItemIssueData.UpdateRecord(oItemIssueEnt)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Update Issue Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If
                                Case Else

                            End Select
                        Next

                        'Received Detail
                        For intLoop As Integer = 0 To dgItemReceivedDetail.RowCount - 1

                            btyRowStatus = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ROWSTATUS, intLoop).Value

                            Select Case btyRowStatus
                                Case GridRowStatus.Add
                                    With oItemReceivedEnt
                                        .ColorCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORCODE, intLoop).Value
                                        .DesignCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_CODE, intLoop).Value
                                        .LotNoCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_CODE, intLoop).Value
                                        .HeaderCode = intSelectedCode
                                        .ItemCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMCODE, intLoop).Value
                                        .Quantity = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_QUANTITY, intLoop).Value
                                        .LabourPerQuantity = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LABOURPERQUANTITY, intLoop).Value
                                        .JobOrderDetailCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_JOBORDERDETAIL_CODE, intLoop).Value
                                        .SizeCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZECODE, intLoop).Value
                                    End With

                                    objDBError = oItemReceivedData.InsertRecord(oItemReceivedEnt)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Received Detail Add : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If
                                Case GridRowStatus.Delete
                                    objDBError = oItemReceivedData.DeleteSingleRecord(dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_CODE, intLoop).Value)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Received Detail Delete : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If

                                Case GridRowStatus.Edit
                                    With oItemReceivedEnt
                                        .Code = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_CODE, intLoop).Value
                                        .ColorCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORCODE, intLoop).Value
                                        .DesignCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_CODE, intLoop).Value
                                        .LotNoCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_CODE, intLoop).Value
                                        .HeaderCode = intSelectedCode
                                        .ItemCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMCODE, intLoop).Value
                                        .Quantity = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_QUANTITY, intLoop).Value
                                        .LabourPerQuantity = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LABOURPERQUANTITY, intLoop).Value
                                        .JobOrderDetailCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_JOBORDERDETAIL_CODE, intLoop).Value
                                        .SizeCode = dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZECODE, intLoop).Value
                                    End With

                                    objDBError = oItemReceivedData.UpdateRecord(oItemReceivedEnt)
                                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                        MessageBox.Show("Update Received Detail : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If
                                Case Else

                            End Select
                        Next

                        If MsgBox("Record Updates Successfully...! Do You Want To Print Voucher ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                            PrintJobIssueDetail()
                        End If

                        DialogResult = Windows.Forms.DialogResult.OK
                        Call ResetHeaderControls()
                        Call ResetItemIssueDetail()
                        Call ResetItemReceivedDetail()

                    End If

                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function

#End Region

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

        Return RetVal

    End Function
#End Region

#Region " Search Tab "

    Private Sub LoadDataInGrid()
        Dim intColCount As Integer

        Try
            dtbSeach = New DataTable
            dtbSeach = oHeaderData.SelectAllRecord(btyEntryType)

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

#Region " Search Textbox Event "

    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBillNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchBillNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchWorker_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchWorker.TextChanged
        myDataView.RowFilter = "WorkerName LIKE '%" & txtSearchWorker.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchProcess_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchProcess.TextChanged
        myDataView.RowFilter = "ProcessName LIKE '%" & txtSearchProcess.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchReferenceNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchReferenceNo.TextChanged
        myDataView.RowFilter = "ReferenceNo LIKE '%" & txtSearchReferenceNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchStatus_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchStatus.TextChanged
        myDataView.RowFilter = "Status LIKE '%" & txtSearchStatus.Text & "%'"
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


    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
    End Sub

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

#Region " Grid KeyDown Event "

    Private Sub dgItemIssueDetail_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemIssueDetail.CellContentClick
        If e.ColumnIndex = CONST_GRID_ISSUE_CHECKFORAVERAGE Then
            dgItemIssueDetail.EndEdit()
        End If
    End Sub

    Private Sub dgItemIssueDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemIssueDetail.CellEndEdit
        If bolEditRecord Then
            If dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, e.RowIndex).Value = GridRowStatus.Ideal Then
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, e.RowIndex).Value = GridRowStatus.Edit
            End If
        End If
    End Sub

    Private Sub dgItemReceivedDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemReceivedDetail.CellEndEdit
        If dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ROWSTATUS, e.RowIndex).Value = GridRowStatus.Ideal Then
            dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ROWSTATUS, e.RowIndex).Value = GridRowStatus.Edit
        End If
    End Sub
    Private Sub dgItemIssueDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgItemIssueDetail.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dgItemIssueDetail.Item(CONST_GRID_ISSUE_ROWSTATUS, dgItemIssueDetail.CurrentRow.Index).Value = GridRowStatus.Delete
                dgItemIssueDetail.Rows(dgItemIssueDetail.CurrentRow.Index).Visible = False

                Call GetTotalOfGrid()
            End If


        End If
    End Sub

    Private Sub dgItemReceivedDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgItemReceivedDetail.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ROWSTATUS, dgItemReceivedDetail.CurrentRow.Index).Value = GridRowStatus.Delete
                dgItemReceivedDetail.Rows(dgItemReceivedDetail.CurrentRow.Index).Visible = False

                Call GetTotalOfGrid()

            End If
        End If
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

#Region " Get Job Order Data "
    Private Sub GetJobOrderData()
        Dim dtbGetJobOrderData As New DataTable
        Dim oJobOrderDetail As New Business.JobOrderDetail
        Dim intRowPosition As Integer

        Try

            dtbGetJobOrderData = oJobOrderDetail.SelectAllRecordForJobIssue(txtJobOrder.Tag)

            If dtbGetJobOrderData.Rows.Count > 0 Then

                For intI As Integer = 0 To dtbGetJobOrderData.Rows.Count - 1

                    dgItemReceivedDetail.Rows.Add(1)
                    intRowPosition = dgItemReceivedDetail.Rows.Count - 1

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ROWSTATUS, intRowPosition).Value = GridRowStatus.Add
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_CODE, intRowPosition).Value = 0

                    If bolEditRecord Then
                        dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_HEADERCODE, intRowPosition).Value = intSelectedCode
                    Else
                        dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_HEADERCODE, intRowPosition).Value = 0
                    End If

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMCODE, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("ItemCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_ITEMNAME, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("ItemName")

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_CODE, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("DesignCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_DESIGNNO_NAME, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("DesignNo")

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_CODE, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("LotNoCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LOTNO_NAME, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("LotNoName")

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZECODE, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("SizeCode")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_SIZENAME, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("SizeName")

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORNAME, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("ColorName")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_COLORCODE, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("ColorCode")

                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_QUANTITY, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("Quantity")
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_LABOURPERQUANTITY, intRowPosition).Value = 0
                    dgItemReceivedDetail.Item(CONST_GRID_RECEIVED_JOBORDERDETAIL_CODE, intRowPosition).Value = dtbGetJobOrderData.Rows(intI)("Code")



                Next
            End If

            Call GetTotalOfGrid()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region


    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolItemReceivedHelp Then
                txtItemReceived.Tag = 0
                txtItemReceived.Text = ""
                txtItemReceived.Focus()
            ElseIf bolProcessHelp Then
                txtProcess.Focus()
                txtProcess.Tag = 0
                txtProcess.Text = ""
            ElseIf bolTagItemIssueHelp Then
                txtItemIssue.Focus()
                txtItemIssue.Tag = 0
                txtItemIssue.Text = ""
            ElseIf bolItemIssueHelp Then
                txtItemIssue.Focus()
                txtItemIssue.Tag = 0
                txtItemIssue.Text = ""
            ElseIf bolWorkerHelp Then
                txtWorker.Tag = 0
                txtWorker.Text = ""
                txtWorker.Focus()
            ElseIf bolPurchaseBillHelp Then
                txtPurchaseBillNo.Tag = 0
                txtPurchaseBillNo.Text = ""
                btnPurchaseBillHelp.Focus()
            End If

        End If

    End Sub

 
End Class