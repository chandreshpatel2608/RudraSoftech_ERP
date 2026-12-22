#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmJobOrder

    Inherits frmParent

#Region " Constants For Search Grid "

    Private Const Cons_Grid_Search_Code As Byte = 0
    Private Const Cons_Grid_Search_BillDate As Byte = 1
    Private Const Cons_Grid_Search_DocumentNo As Byte = 2
    Private Const Cons_Grid_Search_CustomerName As Byte = 3
    Private Const Cons_Grid_Search_NetAmount As Byte = 4

#End Region

#Region " Constants Detail For Grid "

    Private Const Cons_Grid_Detail_RowStatus As Byte = 0
    Private Const Cons_Grid_Detail_Code As Byte = 1
    Private Const Cons_Grid_Detail_HeaderCode As Byte = 2
    Private Const Cons_Grid_Detail_ItemCode As Byte = 3
    Private Const Cons_Grid_Detail_ItemName As Byte = 4
    Private Const Cons_Grid_Detail_DesignCode As Byte = 5
    Private Const Cons_Grid_Detail_DesignNo As Byte = 6
    Private Const Cons_Grid_Detail_SizeCode As Byte = 7
    Private Const Cons_Grid_Detail_SizeName As Byte = 8
    Private Const Cons_Grid_Detail_ColorCode As Byte = 9
    Private Const Cons_Grid_Detail_ColorName As Byte = 10
    Private Const Cons_Grid_Detail_LotNoCode As Byte = 11
    Private Const Cons_Grid_Detail_LotNoName As Byte = 12

    Private Const Cons_Grid_Detail_Quantity As Byte = 13
    Private Const Cons_Grid_Detail_UOM As Byte = 14
    Private Const Cons_Grid_Detail_Pcs As Byte = 15
    Private Const Cons_Grid_Detail_Rate As Byte = 16
    Private Const Cons_Grid_Detail_TotalAmount As Byte = 17

#End Region

#Region " Private Properties & Methods "

    Dim myDataView As DataView


    Dim intSelectedCode As Integer
    Dim dtbPurchaseEntry As DataTable

    Dim OAccountData As New Business.Account

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolAddRecord As Boolean = True
    Dim bolEditRecord As Boolean = False

    'Grid Row Position
    Dim intRowPosition As Integer

    'Data Tables
    Dim dtbCustomer As New DataTable
    Dim dtbItem As New DataTable
    Dim dtbColor As New DataTable
    Dim dtbDesignNo As New DataTable
    Dim dtbSize As New DataTable
    Dim dtbAgent As New DataTable
    Dim dtbAccountLedger As New DataTable
    Dim dtbLotNo As New DataTable
    Dim dtbReceivedByUser As New DataTable
    Dim dtbWorker As New DataTable

    'Help Constants
    Dim bolCustomerHelp As Boolean = False
    Dim bolItemHelp As Boolean = False
    Dim bolAgentHelp As Boolean = False
    Dim bolColorHelp As Boolean = False
    Dim bolDesignNoHelp As Boolean = False
    Dim bolSizeHelp As Boolean = False
    Dim bolLotNoHelp As Boolean = False
    Dim bolReceivedByUserHelp As Boolean = False
    Dim bolWorkerHelp As Boolean = False

    'Business Objects
    Dim oHeaderData As New Business.JobOrderHeader
    Dim oHeaderEnt As New Entities.JobOrderHeader

    Dim oDetailData As New Business.JobOrderDetail
    Dim oDetailEnt As New Entities.JobOrderDetail

    Dim oItemCategoryEnt As New Entities.ItemCategory
    Dim oItemCategoryData As New Business.ItemCategory

    Dim oUOMEnt As New Entities.UOM
    Dim oUOMData As New Business.UOM

    Dim OCustomerData As New Business.Customer
    Dim OCustomerEnt As New Entities.Customer

    Dim OItemData As New Business.Item
    Dim oItemEnt As New Entities.Item

    Dim oDesignNoData As New Business.DesignNo
    Dim oDesignNoEnt As New Entities.DesignNo

    Dim OColorData As New Business.Color

    Dim oSizeData As New Business.Size
    Dim oSizeEnt As New Entities.Size

    Dim oLotNoData As New Business.LotNo
    Dim oLotNoEnt As New Entities.LotNo

    Dim oAgentData As New Business.Agent
    Dim OAgentEnt As New Entities.Agent

    Dim oUserData As New Business.User
    Dim OUserEnt As New Entities.User

    Dim oWorkerData As New Business.Worker
    Dim OWorkerEnt As New Entities.Worker

    Dim btyEntryType As Byte
    Dim intVoucherType As Integer

    Dim intSizeSequenceNo As Integer

    Dim btyCalculatorRequired As Byte
    Dim dblCalculatorFactor As Double

    Dim dblTotalGrossAmount As Double
    Dim dblTotalQuantity As Double
    Dim dblTotalPCs As Double

    Dim bolPanelHideByEscape As Boolean = False
    Dim dtbCompany As New DataTable
    Dim oCompanyData As New Business.Company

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

            dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbColor = OColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbCustomer = ObjInfoCtl.dtbCustomerHelp
            dtbAgent = oAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
            dtbItem = OItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            dtbReceivedByUser = oUserData.SelectAllRecordForHelp()
            dtbWorker = oWorkerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

            Call ResetHeaderControl()
            Call ResetDetailControl()

            SetToolBarButton(frmMode.Add)

            txtCustomer.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Form Keydown Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F7 Then

            Dim dlgResult As DialogResult
            Dim frmMaster As System.Windows.Forms.Form

            If bolAgentHelp Then

                frmMaster = New frmAgent
                dlgResult = frmMaster.ShowDialog()
                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbAgent = oAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

                    SearchGrid.dtTable = dtbAgent
                    SearchGrid.HelpField = "AgentName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Agent Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolColorHelp Then

                frmMaster = New frmColor
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbColor = OColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbColor
                    SearchGrid.HelpField = "ColorName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = " Color Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolLotNoHelp Then

                frmMaster = New frmLotNo
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbLotNo = oLotNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbLotNo
                    SearchGrid.HelpField = "LotNoName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = " Lot No Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If

            ElseIf bolItemHelp Then

                frmMaster = New frmItem
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbItem = OItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbItem
                    SearchGrid.HelpField = "ItemName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Item Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If


            ElseIf bolSizeHelp Then

                frmMaster = New frmSize
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbSize = oSizeData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    SearchGrid.dtTable = dtbSize
                    SearchGrid.HelpField = "SizeName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Size Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"

                End If


            ElseIf bolCustomerHelp Then

                frmMaster = New frmCustomer
                dlgResult = frmMaster.ShowDialog()

                If dlgResult = Windows.Forms.DialogResult.OK Then

                    frmMaster.Close()
                    frmMaster.Dispose()

                    dtbCustomer = ObjInfoCtl.dtbCustomerHelp

                    SearchGrid.dtTable = dtbCustomer
                    SearchGrid.HelpField = "CustomerName"
                    SearchGrid.LoadDataTableData = True
                    SearchGrid.SearchGridNew.Columns(0).Visible = False

                    SearchGrid.txtSearch.Focus()
                    lblHelpName.Text = "Customer Help"
                    lblInstruction.Text = "Press F7 To Add New Master Record"


                End If

            End If

        End If



        If e.KeyCode = Keys.F4 Then
            Call DesignNoHelp()
        End If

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

#Region " Reset Header Control "

    Private Sub ResetHeaderControl()

        With Me

            .dlgOpenFile.FileName = ""

            .picBillImage.BackgroundImage = Nothing

            .dtpBillDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpDeliveryDate.Text = Format(Date.Today, "dd/MM/yyyy")

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)
            Call GetVoucherTypeDetail()

            .txtAgent.Tag = 0
            .txtAgent.Text = ""

            .txtReceivedUser.Tag = 0
            .txtReceivedUser.Text = ""

            .txtWorker.Tag = 0
            .txtWorker.Text = ""

            .txtAmount.Text = Format(0, "#0.00")
            .txtFinalDiscount.Text = Format(0, "#0.00")
            .txtFinalDiscountPercentage.Text = Format(0, "#0.00")

            .txtGrossAmount.Text = Format(0, "#0.00")

            .txtItem.Tag = 0
            .txtItem.Text = ""

            .txtLotNo.Tag = 0
            .txtLotNo.Text = ""

            .txtNetBillAmount.Text = Format(0, "#0.00")
            .txtNotes.Text = ""
            .txtQuantity.Text = Format(0, "#0.00")
            .txtPcs.Text = Format(0, "#0.00")
            .txtRate.Text = Format(0, "#0.00")
            .txtRoundOffAmount.Text = Format(0, "#0.00")
            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""


            .dgItemDetail.Rows.Clear()
            .dgItemDetail.RowCount = 0

            .txtColor.Tag = 0
            .txtColor.Text = ""

            .txtSize.Text = ""
            .txtSize.Tag = 0
            .txtItem.Tag = 0
            .txtItem.Text = ""
            .txtRate.Text = ""
            .txtAmount.Text = ""
            .txtDesignNo.Tag = 0
            .txtDesignNo.Text = ""

            .lblCustomerBalance.Text = ""

            bolAddRecord = True


        End With
    End Sub

#End Region

#Region " Reset Detail Control "
    Private Sub ResetDetailControl()
        With Me

            .txtItem.Tag = 0
            .txtItem.Text = ""
            .txtDesignNo.Tag = 0
            .txtDesignNo.Text = ""
            .txtSize.Tag = 0
            .txtSize.Text = ""
            .txtColor.Tag = 0
            .txtColor.Text = ""
            .txtQuantity.Text = ""
            .txtPcs.Text = ""
            .txtRate.Text = ""
            .txtAmount.Text = ""

        End With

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
            Me.grpBillSummary.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType

            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.tabEntry.BackColor = Drawing.Color.RosyBrown
            Me.tabSearch.BackColor = Drawing.Color.RosyBrown
            Me.pnlHelpGrid.BackColor = Drawing.Color.RosyBrown

            Me.pnlSearch.BackColor = Drawing.Color.RosyBrown
            Me.grpBillSummary.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
            'Call SetTaxDetail()
            If TabControlMain.SelectedTab.TabIndex = 1 Then
                Call LoadDataInGrid()
                Call ResetSearchControl()
            End If

        End If

    End Sub

#End Region

#Region " Reset Search TextBox "

    Private Sub ResetSearchControl()

        txtSearchBillNo.Enabled = True
        txtSearchDate.Enabled = True
        txtSearchNetAmount.Enabled = True
        txtSearchCustomer.Enabled = True

        txtSearchDate.Text = ""
        txtSearchCustomer.Text = ""
        txtSearchNetAmount.Text = ""
        txtSearchBillNo.Text = ""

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
            Call ResetSearchControl()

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

#Region " Get VoucherType Detail "

    Private Sub GetVoucherTypeDetail()
        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_JOB_ORDER)
                intVoucherType = CONST_VOUCHERTYPE_JOB_ORDER
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_JOB_ORDER)
                intVoucherType = CONST_VOUCHERTYPE_JOB_ORDER_OTHER
            End If

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix & "/" & ObjInfoCtl.strYearShortName
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"

                    For intI = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With


                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    strDocumentNo = Format(CInt(oHeaderData.SelectMaxDocumentNo(ObjInfoCtl.CompanyCode, _
                                                                            ObjInfoCtl.YearCode, _
                                                                            intVoucherType _
                                                                            )), strDocumentNoFormat)

                Else
                    strDocumentNo = Format(Now(), "ddMMHHmm")
                End If

                txtDocumentNo.Text = strDocumentNo

            Else
                MessageBox.Show("Record not found", "Job ORder VoucherType", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolSizeHelp Then
            txtSize.Tag = 0
            txtSize.Text = ""
            intSizeSequenceNo = 0
            txtSize.Focus()
        End If

        If bolAgentHelp Then
            txtAgent.Tag = 0
            txtAgent.Text = ""
            txtAgent.Focus()
        End If

        If bolColorHelp Then
            txtColor.Tag = 0
            txtColor.Text = ""
            txtColor.Focus()
        End If

        If bolItemHelp Then
            txtItem.Tag = 0
            txtItem.Text = ""
            txtItem.Focus()
        End If

        If bolCustomerHelp Then
            txtCustomer.Tag = 0
            txtCustomer.Text = ""
            txtCustomer.Focus()
        End If

        If bolReceivedByUserHelp Then
            txtReceivedUser.Tag = 0
            txtReceivedUser.Text = ""
            txtReceivedUser.Focus()
        End If

        If bolWorkerHelp Then
            txtWorker.Tag = 0
            txtWorker.Text = ""
            txtWorker.Focus()
        End If

        lblInstruction.Text = ""
    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click

        Try

            If bolColorHelp Then
                txtColor.Tag = r(0)
                txtColor.Text = r(1)
                lblInstruction.Text = ""
                txtLotNo.Focus()

            ElseIf bolSizeHelp Then
                txtSize.Tag = r(0)
                txtSize.Text = r(1)
                intSizeSequenceNo = r(2)
                lblInstruction.Text = ""
                txtColor.Focus()

            ElseIf bolCustomerHelp Then

                txtCustomer.Tag = r(0)
                txtCustomer.Text = r(1)

                dtbAccountLedger = OAccountData.AccountBalanceBoth(txtCustomer.Tag, ObjInfoCtl.YearCode, CDate(dtpBillDate.Text), ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                If dtbAccountLedger IsNot Nothing Then
                    lblCustomerBalance.Visible = True
                    If dtbAccountLedger.Rows(0)("NetAmount") <> 0 Then
                        lblCustomerBalance.Text = Math.Abs(dtbAccountLedger.Rows(0)("NetAmount")) & IIf(dtbAccountLedger.Rows(0)("NetAmount") < 0, " Dr.", " Cr.")
                    Else
                        lblCustomerBalance.Text = ""
                    End If

                End If

                lblInstruction.Text = ""
                dtpBillDate.Focus()

            ElseIf bolItemHelp Then

                txtItem.Text = r(1)
                txtItem.Tag = r(0)

                oItemEnt = OItemData.SelectSingleRecord(txtItem.Tag)

                If oItemEnt IsNot Nothing Then
                    oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(oItemEnt.ItemCategoryCode)
                    If oItemCategoryEnt IsNot Nothing Then

                        'Unit Of Mesurement Detail

                        oUOMEnt = oUOMData.SelectSingleRecord(oItemCategoryEnt.UOMCode)
                        If oUOMEnt IsNot Nothing Then
                            btnInchCalculator.Text = oUOMEnt.Symbol
                            btyCalculatorRequired = oUOMEnt.CalculatorRequired
                            dblCalculatorFactor = oUOMEnt.CalculatorFormula
                        Else
                            btnInchCalculator.Text = ""
                            btyCalculatorRequired = 0
                            dblCalculatorFactor = 0
                        End If

                    End If
                End If

                If btyCalculatorRequired <> 0 Then
                    btnInchCalculator.Enabled = True
                    txtQuantity.Enabled = False
                    txtPcs.Enabled = False
                Else
                    btnInchCalculator.Enabled = False
                    txtQuantity.Enabled = True
                    txtPcs.Enabled = True
                End If

                txtDesignNo.Focus()

            ElseIf bolAgentHelp Then
                txtAgent.Text = r(1)
                txtAgent.Tag = r(0)
                lblInstruction.Text = ""

            ElseIf bolLotNoHelp Then
                txtLotNo.Text = r(1)
                txtLotNo.Tag = r(0)
                lblInstruction.Text = ""
                txtQuantity.Focus()


            ElseIf bolDesignNoHelp Then
                txtDesignNo.Text = r(1)
                txtDesignNo.Tag = r(0)
                lblInstruction.Text = ""
                txtSize.Focus()

            ElseIf bolReceivedByUserHelp Then
                txtReceivedUser.Text = r(1)
                txtReceivedUser.Tag = r(0)
                lblInstruction.Text = ""
                txtItem.Focus()

            ElseIf bolWorkerHelp Then
                txtWorker.Text = r(1)
                txtWorker.Tag = r(0)
                lblInstruction.Text = ""
                txtNotes.Focus()


            Else
                Exit Sub
            End If

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Calculate Net Bill Amount "

    Private Sub CalculateNetBillAmount(ByVal bolByItemDetail As Boolean)
        Try


            If bolByItemDetail Then

                dblTotalGrossAmount = 0
                dblTotalQuantity = 0
                dblTotalPCs = 0

                For intI As Integer = 0 To dgItemDetail.Rows.Count - 1
                    dblTotalGrossAmount += CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intI).Value)
                    dblTotalQuantity += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intI).Value)
                    dblTotalPCs += CDbl(dgItemDetail.Item(Cons_Grid_Detail_Pcs, intI).Value)
                    dgItemDetail.Rows(intI).Selected = False
                Next

                dgSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblTotalQuantity, "#0.00")
                dgSummary.Columns(Cons_Grid_Detail_Pcs).HeaderText = Format(dblTotalPCs, "#0.00")
                dgSummary.Columns(Cons_Grid_Detail_TotalAmount).HeaderText = Format(dblTotalGrossAmount, "#0.00")

                If dgItemDetail.RowCount > 0 Then
                    dgItemDetail.FirstDisplayedScrollingRowIndex = dgItemDetail.RowCount - 1
                End If

                Dim dblNetAmountAfterDiscount As Double
                txtGrossAmount.Text = Format(dblTotalGrossAmount, "#0.00")
                dblNetAmountAfterDiscount = dblTotalGrossAmount - Val(txtFinalDiscount.Text)


            End If

            txtNetBillAmount.Text = Format(dblTotalGrossAmount _
                                           - CDbl(txtFinalDiscount.Text) _
                                           + CDbl(txtRoundOffAmount.Text) _
                                           , "#0.00")
            Dim dblNetBillAmount As Double

            dblNetBillAmount = Math.Floor(CDbl(txtNetBillAmount.Text))
            txtRoundOffAmount.Text = Format(CDbl(txtNetBillAmount.Text) - dblNetBillAmount, "#0.00")
            txtNetBillAmount.Text = Format(dblNetBillAmount, "#0.00")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region "Methods"

    Public Sub GetRecordDetail(ByVal intPassCode As Integer)

        Dim dtbPurchaseDetail As New DataTable
        Dim intPurchaseDetail As Integer

        Dim dviewSupplier As New DataView(dtbCustomer)
        Dim dviewAgent As New DataView(dtbAgent)



        Try
            oHeaderEnt = oHeaderData.SelectSingleRecord(intPassCode)

            With Me

                .dtpBillDate.Text = Format(oHeaderEnt.DocumentDate, "dd/MM/yyyy")
                .dtpDeliveryDate.Text = Format(oHeaderEnt.DeliveryDate, "dd/MM/yyyy")
                .txtDocumentNo.Text = Format(Val(oHeaderEnt.DocumentNo), strDocumentNoFormat)

                .txtAgent.Tag = oHeaderEnt.AgentCode

                dviewAgent.RowFilter = "AgentCode = " & oHeaderEnt.AgentCode
                If dviewAgent.Count > 0 Then
                    txtAgent.Text = dviewAgent.Item(0)(1)
                Else
                    txtAgent.Text = ""
                End If


                .txtReceivedUser.Tag = oHeaderEnt.OrderReceivedUserCode

                OUserEnt = oUserData.SelectSingleRecord(oHeaderEnt.OrderReceivedUserCode)
                If OUserEnt IsNot Nothing Then
                    txtReceivedUser.Text = OUserEnt.Name
                Else
                    txtReceivedUser.Text = ""
                    OUserEnt = New Entities.User
                End If

                .txtWorker.Tag = oHeaderEnt.WorkerCode

                OWorkerEnt = oWorkerData.SelectSingleRecord(oHeaderEnt.WorkerCode)
                If OWorkerEnt IsNot Nothing Then
                    txtWorker.Text = OWorkerEnt.Name
                Else
                    txtWorker.Text = ""
                    OWorkerEnt = New Entities.Worker
                End If




                .txtGrossAmount.Text = Format(oHeaderEnt.GrossAmount, "#0.00")
                .txtFinalDiscount.Text = Format(oHeaderEnt.DiscountAmount, "#0.00")
                .txtFinalDiscountPercentage.Text = Format(Math.Round(100 * oHeaderEnt.DiscountAmount / oHeaderEnt.GrossAmount), "#0.00")

                dblTotalGrossAmount = Format(oHeaderEnt.GrossAmount, "#0.00")


                .txtNetBillAmount.Text = Format(oHeaderEnt.NetAmount, "#0.00")
                .txtNotes.Text = oHeaderEnt.Notes

                .txtRoundOffAmount.Text = Format(oHeaderEnt.RoundOffAmount, "#0.00")
                .txtCustomer.Tag = oHeaderEnt.CustomerCode

                OCustomerEnt = OCustomerData.SelectSingleRecord(txtCustomer.Tag)
                If OCustomerEnt IsNot Nothing Then

                    txtCustomer.Text = OCustomerEnt.Name


                Else
                    txtCustomer.Name = ""

                End If

                'Bill Image
                If oHeaderEnt.BillImage IsNot Nothing Then
                    Using ms As New IO.MemoryStream(CType(oHeaderEnt.BillImage, Byte()))
                        Dim img As Image = Image.FromStream(ms)
                        picBillImage.BackgroundImage = img
                        picBillImage.BackgroundImageLayout = ImageLayout.Stretch
                    End Using
                End If

                'Get Detail Records
                dtbPurchaseDetail = oDetailData.SelectAllRecord(oHeaderEnt.Code)

                dblTotalGrossAmount = 0


                If dtbPurchaseDetail.Rows.Count > 0 Then

                    dgItemDetail.Rows.Clear()
                    dgItemDetail.Rows.Add(dtbPurchaseDetail.Rows.Count)

                    For intPurchaseDetail = 0 To dtbPurchaseDetail.Rows.Count - 1

                        dgItemDetail.Item(Cons_Grid_Detail_RowStatus, intPurchaseDetail).Value = GridRowStatus.Ideal
                        dgItemDetail.Item(Cons_Grid_Detail_Code, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("Code")
                        dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("HeaderCode")
                        dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ItemCode")
                        dgItemDetail.Item(Cons_Grid_Detail_ItemName, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ItemName")
                        dgItemDetail.Item(Cons_Grid_Detail_ColorCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ColorCode")
                        dgItemDetail.Item(Cons_Grid_Detail_ColorName, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("ColorName")
                        dgItemDetail.Item(Cons_Grid_Detail_SizeCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("SizeCode")
                        dgItemDetail.Item(Cons_Grid_Detail_SizeName, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("SizeName")
                        dgItemDetail.Item(Cons_Grid_Detail_DesignCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("DesignCode")
                        dgItemDetail.Item(Cons_Grid_Detail_DesignNo, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("DesignNo")
                        dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("LotNoCode")
                        dgItemDetail.Item(Cons_Grid_Detail_LotNoName, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("LotNoName")
                        dgItemDetail.Item(Cons_Grid_Detail_Quantity, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("Quantity")
                        dgItemDetail.Item(Cons_Grid_Detail_Pcs, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("Quantity")
                        dgItemDetail.Item(Cons_Grid_Detail_Rate, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("Rate")
                        dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intPurchaseDetail).Value = dtbPurchaseDetail.Rows(intPurchaseDetail)("Amount")


                        dblTotalGrossAmount += dtbPurchaseDetail.Rows(intPurchaseDetail)("Amount")
                        dblTotalQuantity += dtbPurchaseDetail.Rows(intPurchaseDetail)("Quantity")
                        dblTotalPCs += dtbPurchaseDetail.Rows(intPurchaseDetail)("Quantity")

                        dgItemDetail.Rows(intPurchaseDetail).Selected = False

                    Next

                    dgSummary.Columns(Cons_Grid_Detail_Quantity).HeaderText = Format(dblTotalQuantity, "#0.00")
                    dgSummary.Columns(Cons_Grid_Detail_Pcs).HeaderText = Format(dblTotalPCs, "#0.00")
                    dgSummary.Columns(Cons_Grid_Detail_TotalAmount).HeaderText = Format(dblTotalGrossAmount, "#0.00")

                    dgItemDetail.FirstDisplayedScrollingRowIndex = dgItemDetail.RowCount - 1


                End If

            End With

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Public Function SaveData() As Boolean

        Dim objDBError As New DBError
        Dim IntX As Integer
        Dim intEntryCode As Integer

        If ValidateData() Then

            Try

                With oHeaderEnt

                    If bolAddRecord Then
                        Call GetVoucherTypeDetail()
                    End If

                    .AgentCode = CInt(txtAgent.Tag)
                    .DocumentNo = CStr(txtDocumentNo.Text)
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .DiscountAmount = CDbl(txtFinalDiscount.Text)
                    .DiscountPercentage = CDbl(Val(txtFinalDiscountPercentage.Text))
                    .DocumentDate = CDate(dtpBillDate.Text)
                    .DocumentNo = strDocumentNo
                    .DocumentNoPrefix = DocumentNoPrefix
                    .DocumentNoSufix = DocumentNoSufix
                    .GrossAmount = dblTotalGrossAmount
                    .NetAmount = CDbl(txtNetBillAmount.Text)
                    .Notes = CStr(txtNotes.Text)
                    .RoundOffAmount = CDbl(txtRoundOffAmount.Text)
                    .CustomerCode = CInt(txtCustomer.Tag)
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intVoucherType
                    .YearCode = ObjInfoCtl.YearCode
                    .SalesManCode = txtSalesMan.Tag

                    .DeliveryDate = CDate(dtpDeliveryDate.Text)
                    .WorkerCode = txtWorker.Tag
                    .OrderReceivedUserCode = txtReceivedUser.Tag
                End With


                If bolAddRecord Then

                    objDBError = oHeaderData.InsertRecord(oHeaderEnt)

                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Function
                    Else


                        intEntryCode = objDBError.ReturnCode
                        intSelectedCode = objDBError.ReturnCode

                        If dlgOpenFile.FileName <> "" Then

                            oHeaderEnt = oHeaderData.SelectSingleRecord(intSelectedCode)

                            With oHeaderEnt
                                .BillImage = System.IO.File.ReadAllBytes(dlgOpenFile.FileName)
                            End With

                            objDBError = oHeaderData.UpdateBillImage(oHeaderEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Function
                                DialogResult = Windows.Forms.DialogResult.Cancel
                            End If
                        End If

                        For IntX = 0 To dgItemDetail.Rows.Count - 1

                            With oDetailEnt

                                .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, IntX).Value)
                                .HeaderCode = intEntryCode
                                .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, IntX).Value)
                                .Quantity = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, IntX).Value)
                                .Rate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, IntX).Value)
                                .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, IntX).Value)
                                .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, IntX).Value)
                                .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, IntX).Value)
                                .Amount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, IntX).Value)

                            End With

                            objDBError = oDetailData.InsertRecord(oDetailEnt)

                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                MessageBox.Show("Add New Iterm Record Has Failed" & vbNewLine & _
                                               "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                               "ErrorDesc: " & objDBError.ErrorDesc, "Job Order Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                objDBError = oHeaderData.DeleteRecord(intEntryCode)

                                Me.Close()
                                Me.Dispose()

                            End If
                        Next

                        If MsgBox("Record Added Successfully...! Do You Want To Print Voucher ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                            PrintJobOrder()
                        End If

                        Call ResetHeaderControl()
                        Call ResetDetailControl()

                        txtCustomer.Focus()

                    End If

                Else 'Edit Record

                    objDBError = oHeaderData.UpdateRecord(oHeaderEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                        Exit Function
                    End If

                    If dlgOpenFile.FileName <> "" Then
                        With oHeaderEnt
                            .BillImage = System.IO.File.ReadAllBytes(dlgOpenFile.FileName)
                        End With

                        objDBError = oHeaderData.UpdateBillImage(oHeaderEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Function
                            DialogResult = Windows.Forms.DialogResult.Cancel
                        End If

                    End If

                    If MsgBox("Record Added Successfully...! Do You Want To Print Voucher ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                        PrintJobOrder()
                    End If


                    Call ResetHeaderControl()
                    Call ResetDetailControl()

                    txtCustomer.Focus()

                End If

            Catch ex As Exception
                Call MsgBox(ex.Message)
            End Try

        End If

    End Function

#End Region

#Region " Validate Data "

    Private Function ValidateData() As Boolean

        Dim RetVal As Boolean = True

        If txtCustomer.Tag = 0 Then
            RetVal = False
            Call MsgBox("Plesae Select Customer")
            txtCustomer.Focus()
            Return RetVal
        End If

        If CDate(dtpBillDate.Text) < ObjInfoCtl.datYearStartDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpBillDate.Focus()
            Return RetVal
        End If

        If CDate(dtpBillDate.Text) > ObjInfoCtl.datYearEndDate Then
            RetVal = False
            Call MsgBox("Bill Date Not In Financial Year")
            dtpBillDate.Focus()
            Return RetVal
        End If

        Return RetVal

    End Function
#End Region

#Region " Toolbar Button Events "

#Region " Add Click "

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        bolAddRecord = True
        bolEditRecord = False
        SetToolBarButton(frmMode.Add)
        Call ResetHeaderControl()
        Call ResetDetailControl()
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
                        Call ResetSearchControl()
                    End If

                End If
            End If

        End If
    End Sub

#End Region

#Region "Cancel Click"

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        ResetHeaderControl()
        ResetDetailControl()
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
        Call PrintJobOrder()

        If TabControlMain.SelectedTab.TabIndex = 0 Then
            Call ResetHeaderControl()
            Call ResetDetailControl()

            SetToolBarButton(frmMode.Add)

            bolAddRecord = True
            bolEditRecord = False

        End If
    End Sub
#End Region

#End Region

#Region " Print Job Order "
    Private Sub PrintJobOrder()
        Dim ShowViewer As New frmReportViewer
        Dim dtbReportData As New DataTable

        Try

            dtbReportData = oHeaderData.PrintJobOrder(intSelectedCode)

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
            'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_JOBORDER.rdlc"

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "VOUCHER_JOBORDER.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "VOUCHER_JOBORDER.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "VOUCHER_JOBORDER.rdlc"
            End If

            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_JobOrderPrint", dtbReportData))

            ShowViewer.Show()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Control Events "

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

#Region " Search Tab "

    Private Sub LoadDataInGrid()

        Try
            dtbPurchaseEntry = New DataTable

            dtbPurchaseEntry = oHeaderData.SelectAllRecord(btyEntryType, ObjInfoCtl.YearCode, ObjInfoCtl.CompanyCode)

            myDataView = New DataView(dtbPurchaseEntry)

            dgSearch.Columns(Cons_Grid_Search_Code).DataPropertyName = dtbPurchaseEntry.Columns("Code").ToString
            dgSearch.Columns(Cons_Grid_Search_BillDate).DataPropertyName = dtbPurchaseEntry.Columns("DocumentDate").ToString
            dgSearch.Columns(Cons_Grid_Search_DocumentNo).DataPropertyName = dtbPurchaseEntry.Columns("DocumentNo").ToString
            dgSearch.Columns(Cons_Grid_Search_CustomerName).DataPropertyName = dtbPurchaseEntry.Columns("CustomerName").ToString
            dgSearch.Columns(Cons_Grid_Search_NetAmount).DataPropertyName = dtbPurchaseEntry.Columns("NetAmount").ToString

            dgSearch.DataSource = myDataView
            dgSearch.Focus()
            'Dim _contextmenu As New ContextMenuStrip
            '_contextmenu.Items.Add("Convert")
            'AddHandler _contextmenu.ItemClicked, AddressOf contextmenu_click
            'For Each rw As DataGridViewRow In dgSearch.Rows
            '    For Each c As DataGridViewCell In rw.Cells
            '        c.ContextMenuStrip = _contextmenu
            '    Next
            'Next

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Call LoadDataInGrid()
        Call ResetSearchControl()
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

#Region " TextBox Validated Event "

    Private Sub txtQuantity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtQuantity.KeyUp
        If e.KeyCode = Keys.Escape Then
            txtQuantity.Text = 0
        End If
    End Sub

    Private Sub txtQuantity_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.Validated
        If txtQuantity.Text <> "" Then
            If Val(txtQuantity.Text) <> 0 Then
                txtQuantity.Text = Format(CDbl(txtQuantity.Text), "#0.00")
                txtPcs.Text = Format(CDbl(txtQuantity.Text), "#0.00")
                txtAmount.Text = Format(CDbl(txtQuantity.Text) * Val(txtRate.Text), "#0.00")

                If btyCalculatorRequired = 0 Then
                    txtRate.Focus()
                Else
                    txtPcs.Focus()
                End If
            Else
                txtNotes.Focus()
            End If

        Else
            txtQuantity.Focus()
        End If

    End Sub

    Private Sub txtRate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRate.Validated
        If Val(txtRate.Text) > 0 Then
            txtRate.Text = Format(CDbl(txtRate.Text), "#0.00")
            txtAmount.Text = Format(CDbl(txtQuantity.Text) * Val(txtRate.Text), "#0.00")

        Else
            txtRate.Text = Format(0, "#0.00")
        End If

    End Sub


    Private Sub txtFinalDiscountPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscountPercentage.LostFocus
        Dim objDBError As New Business.DBError

        Try

            txtFinalDiscount.Text = Math.Round(Val(dgSummary.Columns(Cons_Grid_Detail_TotalAmount).HeaderText) * Val(txtFinalDiscountPercentage.Text) * 0.01)
            txtFinalDiscount.Text = Format(CDbl(txtFinalDiscount.Text), "#0.00")

            Call CalculateNetBillAmount(True)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtFinalDiscount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinalDiscount.LostFocus
        If Val(txtFinalDiscount.Text) > 0 Then
            txtFinalDiscount.Text = Format(CDbl(txtFinalDiscount.Text), "#0.00")
        Else
            txtFinalDiscount.Text = Format(0, "#0.00")
        End If

        Call CalculateNetBillAmount(True)
    End Sub

#End Region

#Region " Button Refresh Click Event "

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If bolCustomerHelp Then
            dtbCustomer = ObjInfoCtl.dtbCustomerHelp
        ElseIf bolColorHelp Then
            dtbColor = OColorData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

        ElseIf bolAgentHelp Then
            dtbAgent = oAgentData.SelectAllAgentForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

        ElseIf bolItemHelp Then
            dtbItem = OItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)
        End If

    End Sub

#End Region

#Region " Search Textbox Event "


    Private Sub txtSearchBillNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBillNo.TextChanged
        myDataView.RowFilter = "DocumentNo LIKE '%" & txtSearchBillNo.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCustomer.TextChanged
        myDataView.RowFilter = "CustomerName LIKE '%" & txtSearchCustomer.Text & "%'"
        dgSearch.DataSource = myDataView
    End Sub

    Private Sub txtSearchNetAmount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchNetAmount.TextChanged
        If txtSearchNetAmount.Text <> "" Then
            myDataView.RowFilter = "NetAmount = " & Val(txtSearchNetAmount.Text) & ""
            dgSearch.DataSource = myDataView
        Else
            myDataView.RowFilter = ""
            dgSearch.DataSource = myDataView
        End If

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

#Region " Data TextBox Key Up Event "

    Private Sub txtWorker_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtWorker.KeyUp

        If e.KeyCode <> Keys.Tab And txtWorker.Text <> "" Then

            bolCustomerHelp = False
            bolDesignNoHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False
            bolWorkerHelp = True
            bolReceivedByUserHelp = False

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

    Private Sub txtReceivedUser_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtReceivedUser.KeyUp

        If e.KeyCode <> Keys.Tab And txtReceivedUser.Text <> "" Then

            bolCustomerHelp = False
            bolDesignNoHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False
            bolWorkerHelp = False
            bolReceivedByUserHelp = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbReceivedByUser
            SearchGrid.HelpField = "UserName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtReceivedUser.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "User Help"

        End If
    End Sub


#Region " Customer Textbox "

    Private Sub txtCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomer.KeyUp

        If e.KeyCode <> Keys.Tab And txtCustomer.Text <> "" Then

            bolCustomerHelp = True
            bolDesignNoHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False
            bolWorkerHelp = False
            bolReceivedByUserHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"



            SearchGrid.dtTable = dtbCustomer
            SearchGrid.HelpField = "CustomerName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtCustomer.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Customer Help"

        End If
    End Sub

#End Region

#Region " Item TextBox "

    Private Sub txtItem_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyUp

        If e.KeyCode <> Keys.Tab And txtItem.Text <> "" Then

            bolItemHelp = True
            bolDesignNoHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolSizeHelp = False
            bolCustomerHelp = False
            bolLotNoHelp = False
            bolWorkerHelp = False
            bolReceivedByUserHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbItem
            SearchGrid.HelpField = "ItemName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtItem.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Item Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub

#End Region

#Region " Lot No Key Up "
    Private Sub DesignNoHelp()
        Try


            bolDesignNoHelp = True
            bolCustomerHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False
            bolWorkerHelp = False
            bolReceivedByUserHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbDesignNo
            SearchGrid.HelpField = "DesignNoName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = ""
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Design No Help"
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub txtLotNo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLotNo.KeyUp

        If e.KeyCode <> Keys.Tab And txtLotNo.Text <> "" Then

            bolItemHelp = False
            bolDesignNoHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolSizeHelp = False
            bolCustomerHelp = False
            bolLotNoHelp = True
            bolWorkerHelp = False
            bolReceivedByUserHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbLotNo
            SearchGrid.HelpField = "LotNoName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False
            SearchGrid.txtSearch.Text = txtLotNo.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Lot Help"
            lblInstruction.Text = "Press F7 To Add New Master Record"

        End If
    End Sub
#End Region

#Region " Design No Textbox "

    Private Sub txtDesignNo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDesignNo.GotFocus
        lblInstruction.Text = "Press F4 For Design No Help"
    End Sub

    Private Sub txtDesignNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDesignNo.LostFocus
        lblInstruction.Text = ""
    End Sub

    Private Sub txtDesignNo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDesignNo.Validated
        Dim myDataView As DataView
        Dim objDBError As New Business.DBError

        Try

            If txtDesignNo.Text <> "" Then

                myDataView = New DataView(dtbDesignNo)
                myDataView.RowFilter = "DesignNoName Like '" & txtDesignNo.Text & "'"

                If myDataView.Count > 0 Then
                    txtDesignNo.Tag = myDataView.Item(0)("DesignNoCode")
                Else
                    If MsgBox("Do You Want To Add New Design No ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                        With oDesignNoEnt
                            .Name = txtDesignNo.Text
                        End With

                        objDBError = oDesignNoData.InsertRecord(oDesignNoEnt)

                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDBError.ErrorDesc)
                        Else
                            txtDesignNo.Tag = objDBError.ReturnCode
                        End If

                        dtbDesignNo = oDesignNoData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, cmbCompany.SelectedValue)

                    Else
                        txtDesignNo.Text = ""
                    End If

                End If
            Else
                txtDesignNo.Tag = 0
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Size Textbox "
    Private Sub txtSize_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSize.LostFocus
        If txtSize.Text = "" Then
            txtSize.Tag = 0
            intSizeSequenceNo = 0
        End If
    End Sub

    Private Sub txtSize_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSize.KeyUp

        If e.KeyCode <> Keys.Tab And txtSize.Text <> "" Then

            bolDesignNoHelp = False
            bolCustomerHelp = False
            bolAgentHelp = False
            bolColorHelp = False
            bolItemHelp = False
            bolSizeHelp = True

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

#End Region

#Region " Color Textbox "

    Private Sub txtColor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtColor.KeyUp

        If e.KeyCode <> Keys.Tab And txtColor.Text <> "" Then

            bolDesignNoHelp = False
            bolCustomerHelp = False
            bolAgentHelp = False
            bolColorHelp = True
            bolItemHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False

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

#End Region

#Region " Agent Textbox "

    Private Sub txtAgent_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAgent.KeyUp

        If e.KeyCode <> Keys.Tab And txtAgent.Text <> "" Then

            bolDesignNoHelp = False
            bolCustomerHelp = False
            bolAgentHelp = True
            bolColorHelp = False
            bolItemHelp = False
            bolSizeHelp = False
            bolLotNoHelp = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            lblInstruction.Text = "Press F7 To Add New Master"

            SearchGrid.dtTable = dtbAgent
            SearchGrid.HelpField = "AgentName"
            SearchGrid.LoadDataTableData = True
            SearchGrid.SearchGridNew.Columns(0).Visible = False

            SearchGrid.txtSearch.Text = txtAgent.Text
            SearchGrid.txtSearch.Focus()
            lblHelpName.Text = "Agent Help"

        End If
    End Sub

#End Region

#End Region

#Region " Detail Add Button "

    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click

        Dim objDBError As New Business.DBError
        Dim intDetailCode As Integer

        Try

            If txtItem.Tag = 0 Then
                MsgBox("Please Select Item...", MsgBoxStyle.OkOnly, "Item Required.")
                txtItem.Focus()
                Exit Sub
            End If

            If Val(txtQuantity.Text) = 0 Then
                MsgBox("Please Enter Quantity...", MsgBoxStyle.OkOnly, "Quantity Required.")
                txtQuantity.Focus()
                Exit Sub
            End If

            dgItemDetail.Rows.Add(1)

            intRowPosition = dgItemDetail.Rows.Count - 1

            dgItemDetail.Item(Cons_Grid_Detail_RowStatus, intRowPosition).Value = GridRowStatus.Add
            dgItemDetail.Item(Cons_Grid_Detail_Code, intRowPosition).Value = 0

            If bolAddRecord Then
                dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = 0
            Else
                dgItemDetail.Item(Cons_Grid_Detail_HeaderCode, intRowPosition).Value = intSelectedCode
            End If

            dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value = txtItem.Tag
            dgItemDetail.Item(Cons_Grid_Detail_ItemName, intRowPosition).Value = txtItem.Text

            dgItemDetail.Item(Cons_Grid_Detail_DesignCode, intRowPosition).Value = txtDesignNo.Tag
            dgItemDetail.Item(Cons_Grid_Detail_DesignNo, intRowPosition).Value = txtDesignNo.Text

            dgItemDetail.Item(Cons_Grid_Detail_SizeCode, intRowPosition).Value = txtSize.Tag
            dgItemDetail.Item(Cons_Grid_Detail_SizeName, intRowPosition).Value = txtSize.Text

            dgItemDetail.Item(Cons_Grid_Detail_ColorCode, intRowPosition).Value = txtColor.Tag
            dgItemDetail.Item(Cons_Grid_Detail_ColorName, intRowPosition).Value = txtColor.Text

            dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, intRowPosition).Value = txtLotNo.Tag
            dgItemDetail.Item(Cons_Grid_Detail_LotNoName, intRowPosition).Value = txtLotNo.Text

            dgItemDetail.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value = txtQuantity.Text
            dgItemDetail.Item(Cons_Grid_Detail_UOM, intRowPosition).Value = btnInchCalculator.Text
            dgItemDetail.Item(Cons_Grid_Detail_Pcs, intRowPosition).Value = txtPcs.Text

            dgItemDetail.Item(Cons_Grid_Detail_Rate, intRowPosition).Value = txtRate.Text
            dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intRowPosition).Value = txtAmount.Text

            If bolEditRecord Then

                With oDetailEnt
                    .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, intRowPosition).Value)
                    .HeaderCode = intSelectedCode
                    .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intRowPosition).Value)
                    .Quantity = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intRowPosition).Value)
                    .Rate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intRowPosition).Value)
                    .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, intRowPosition).Value)
                    .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, intRowPosition).Value)
                    .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, intRowPosition).Value)
                    .Amount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intRowPosition).Value)

                End With

                objDBError = oDetailData.InsertRecord(oDetailEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new detail record has failed" & vbNewLine & _
                                   "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                   "ErrorDesc: " & objDBError.ErrorDesc, "Purchase Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    Exit Sub
                Else
                    intDetailCode = objDBError.ReturnCode

                    dgItemDetail.Item(Cons_Grid_Detail_Code, intRowPosition).Value = intDetailCode
                End If

            End If

            Call CalculateNetBillAmount(True)

            If intSizeSequenceNo <> 0 Then
                oSizeEnt = oSizeData.SelectNextSize(intSizeSequenceNo)
                If oSizeEnt IsNot Nothing Then
                    txtSize.Text = oSizeEnt.Name
                    txtSize.Tag = oSizeEnt.Code
                    intSizeSequenceNo = oSizeEnt.SequenceNo
                End If

            End If

            Call ResetDetailControl()

            txtItem.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Grid Edit Case "

    Private Sub dgItemDetail_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgItemDetail.CellEndEdit

        Dim dblChangePurchasePrice As Double
        Dim dblChangeQuantity As Double


        Dim objDBError As New Business.DBError
        Dim intChangeRowNumber As Integer

        Try

            oDetailEnt = New Entities.JobOrderDetail
            oDetailData = New Business.JobOrderDetail

            intChangeRowNumber = dgItemDetail.CurrentRow.Index

            If e.ColumnIndex = Cons_Grid_Detail_Quantity Then
                dblChangeQuantity = dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value
                dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value = Format(dblChangeQuantity, "#0.00")
                dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value = Format(CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value) * dblChangeQuantity, "#0.00")

            ElseIf e.ColumnIndex = Cons_Grid_Detail_Rate Then
                dblChangePurchasePrice = dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value
                dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value = Format(dblChangePurchasePrice, "#0.00")



                dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value = Format(CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value) * dblChangePurchasePrice, "#0.00")


            End If


            dgItemDetail.RefreshEdit()

            If bolEditRecord Then

                oDetailEnt = oDetailData.SelectSingleRecord(dgItemDetail.Item(Cons_Grid_Detail_Code, intChangeRowNumber).Value)

                With oDetailEnt

                    .ColorCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ColorCode, intChangeRowNumber).Value)
                    .HeaderCode = intSelectedCode
                    .ItemCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_ItemCode, intChangeRowNumber).Value)
                    .Quantity = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Quantity, intChangeRowNumber).Value)
                    .Rate = CDbl(dgItemDetail.Item(Cons_Grid_Detail_Rate, intChangeRowNumber).Value)
                    .SizeCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_SizeCode, intChangeRowNumber).Value)
                    .LotNoCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_LotNoCode, intChangeRowNumber).Value)
                    .DesignCode = CInt(dgItemDetail.Item(Cons_Grid_Detail_DesignCode, intChangeRowNumber).Value)
                    .Amount = CDbl(dgItemDetail.Item(Cons_Grid_Detail_TotalAmount, intChangeRowNumber).Value)

                End With

                objDBError = oDetailData.UpdateRecord(oDetailEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            End If

            Call CalculateNetBillAmount(True)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Grid Key Down "

    Private Sub dgItemDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgItemDetail.KeyDown
        If e.KeyCode = Keys.Escape Then
            dgItemDetail.CancelEdit()
            txtNotes.Focus()
        End If
    End Sub

#End Region

#Region " Detail Button Delete "

    Private Sub btnDetailDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailDelete.Click

        Dim objDbError As New Business.DBError

        Try

            If MsgBox("Do You Want To Delete Current Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                If bolEditRecord Then
                    If CInt(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value) <> 0 Then
                        objDbError = oDetailData.DeleteRecord(dgItemDetail.Item(Cons_Grid_Detail_Code, dgItemDetail.CurrentRow.Index).Value)
                        If objDbError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            Call MsgBox(objDbError.ErrorDesc)
                            Exit Sub
                        End If
                    End If
                End If

                dgItemDetail.Rows.Remove(dgItemDetail.CurrentRow)

                Call CalculateNetBillAmount(True)

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Key Down Event "

    Private Sub dtpBillDate_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtpBillDate.KeyUp
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

#End Region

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

#End Region

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged



        If bolPanelHideByEscape Then

            If bolSizeHelp Then
                txtSize.Tag = 0
                txtSize.Text = ""
                intSizeSequenceNo = 0
                txtSize.Focus()
            End If

            If bolAgentHelp Then
                txtAgent.Tag = 0
                txtAgent.Text = ""
                txtAgent.Focus()
            End If

            If bolColorHelp Then
                txtColor.Tag = 0
                txtColor.Text = ""
                txtColor.Focus()
            End If

            If bolItemHelp Then
                txtItem.Tag = 0
                txtItem.Text = ""
                txtItem.Focus()
            End If

            If bolCustomerHelp Then
                txtCustomer.Tag = 0
                txtCustomer.Text = ""
                txtCustomer.Focus()
            End If

            If bolReceivedByUserHelp Then
                txtReceivedUser.Tag = 0
                txtReceivedUser.Text = ""
                txtReceivedUser.Focus()
            End If

            If bolWorkerHelp Then
                txtWorker.Tag = 0
                txtWorker.Text = ""
                txtWorker.Focus()
            End If

            lblInstruction.Text = ""
        End If

    End Sub
End Class