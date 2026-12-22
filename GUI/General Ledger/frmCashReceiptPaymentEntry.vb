#Region " Imports "

Imports Business
Imports Entities
Imports System.Collections.Generic
Imports System.IO

#End Region

Public Class frmCashReceiptPaymentEntry
    Inherits frmParent

#Region " Constants For Grid "

    Const GRID_COLUMN_VOUCHERTYPECODE As Byte = 0
    Const GRID_COLUMN_TYPE As Byte = 1
    Const GRID_COLUMN_ACCOUNTCODE As Byte = 2
    Const GRID_COLUMN_ACCOUNTNAME As Byte = 3
    Const GRID_COLUMN_AMOUNT As Byte = 4
    Const GRID_COLUMN_KASAR As Byte = 5
    Const GRID_COLUMN_NOTES As Byte = 6

#End Region

#Region " Private Properties & Methods "

    Dim btyEntryType As Byte

    Dim oCashReceiptData As New Business.CashReceipt
    Dim oCashReceiptEnt As New Entities.CashReceipt

    Dim oCashPaymentData As New Business.CashPayment
    Dim oCashPaymentEnt As New Entities.CashPayment

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account

    Dim dtbAccount As New DataTable

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim dtbCompany As New DataTable

    Dim bolCompanyHelp As Boolean = False
    Dim bolAccountHelp As Boolean = False

    Dim bolPanelHideByEscape As Boolean = False


    Dim dblTotalReceipt As Double
    Dim dblTotalPayment As Double
    Dim intCashAccountCode As Integer
    Dim oAccountSetupData As New Business.AccountSetup

    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim strDocumentNo As String
    Dim intBadDebtsAccount As Integer
    

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try


            dtbCompany = oCompanyData.SelectAllRecord()


            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

            intCashAccountCode = oAccountSetupData.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, txtCompany.Tag)
            intBadDebtsAccount = oAccountSetupData.SelectSingleRecord(AccountSetupDescCode.BadDebtsAccount, txtCompany.Tag)

            cmbType.SelectedIndex = 0

            dtpDocumentDate.Text = Format(Date.Today, "dd-MM-yyyy")

            Call ResetHeaderControls()
            Call ResetDetailControls()

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)



        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Form Keydown Event "

    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            btyEntryType = CONST_ENTRYTYPE_ILLEGAL
            Call SetEntryType(btyEntryType)

            Exit Sub

        ElseIf e.KeyCode = Keys.F9 Then

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Exit Sub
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

#Region " Reset Control "
    Public Sub ResetHeaderControls()
        With Me
            .dgDetail.RowCount = 0
            .dgDetail.Rows.Clear()

            .dtpDocumentDate.Text = Format(Date.Today, "dd/MM/yyyy")
            dtpDocumentDate.Focus()
        End With
    End Sub
    Public Sub ResetDetailControls()
        With Me
            .txtAccount.Tag = 0
            .txtAccount.Text = ""
            .txtAmount.Text = ""
            .txtKasar.Text = ""
            .txtNotes.Text = ""
        End With
    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)
        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.pnlHelpGrid.BackColor = Drawing.Color.LightGray
            Me.grpHeader.BackColor = Drawing.Color.LightGray
            Me.grpDetail.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlHelpGrid.BackColor = Drawing.Color.RosyBrown
            Me.grpHeader.BackColor = Drawing.Color.RosyBrown
            Me.grpDetail.BackColor = Drawing.Color.RosyBrown
            btyEntryType = btyPassEntryType

        End If
    End Sub
#End Region

#Region " Text Box Key Up Event "

    Private Sub txtCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCompany.KeyUp
        If e.KeyCode <> Keys.Tab And txtCompany.Text <> "" And e.KeyCode = Keys.Enter Then

            bolCompanyHelp = True
            bolAccountHelp = False

            SearchControl.dtTable = dtbCompany
            SearchControl.HelpField = "CompanyName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Company Help"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchControl.txtSearch.Text = txtCompany.Text
            SearchControl.txtSearch.Focus()

        End If

    End Sub

    Private Sub txtAccount_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAccount.KeyUp
        If e.KeyCode <> Keys.Tab And txtAccount.Text <> "" And e.KeyCode <> Keys.Enter Then
            bolCompanyHelp = False
            bolAccountHelp = True

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            lblHelpName.Text = "Account Help"

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            SearchControl.txtSearch.Text = txtAccount.Text
            SearchControl.txtSearch.Focus()

        End If
    End Sub

#End Region

#Region " Exit Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        pnlHelpGrid.Visible = False


        If bolCompanyHelp Then
            txtCompany.Tag = 0
            txtCompany.Text = ""
            txtCompany.Focus()
            Exit Sub
        End If

        If bolAccountHelp Then
            txtAccount.Tag = 0
            txtAccount.Text = ""
            txtAccount.Focus()
            Exit Sub
        End If

    End Sub

#End Region

#Region " Search Control Grid Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

      If bolCompanyHelp Then

            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)

            lblInstruction.Text = ""
            txtAccount.Focus()


        ElseIf bolAccountHelp Then
            txtAccount.Tag = r(0)
            txtAccount.Text = r(1)

            txtAmount.Focus()
            lblInstruction.Text = ""

        Else
            Exit Sub
        End If

        lblInstruction.Text = ""
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region

#Region " Toolbar Button Click Event "

    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Dim intLoop As Integer
        Dim objDBError As New Business.DBError

        Try

            For intLoop = 0 To dgDetail.Rows.Count - 1

                If dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intLoop).Value = CONST_VOUCHERTYPE_CASH_RECEIPT Or dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intLoop).Value = CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL Then

                    Call GetCashReceiptVoucherType(CInt(dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intLoop).Value))

                    With oCashReceiptEnt
                        .AccountCode = dgDetail.Item(GRID_COLUMN_ACCOUNTCODE, intLoop).Value
                        .AgainstBillCode = 0
                        .Amount = dgDetail.Item(GRID_COLUMN_AMOUNT, intLoop).Value
                        .CashCode = intCashAccountCode
                        .CashCollectedUserCode = ObjInfoCtl.UserCode
                        .CompanyCode = txtCompany.Tag
                        .DocumentDate = dtpDocumentDate.Text
                        .DocumentNo = strDocumentNo
                        .DocumentNoPrefix = DocumentNoPrefix
                        .DocumentNoSufix = DocumentNoSufix
                        .KasarAmount = dgDetail.Item(GRID_COLUMN_KASAR, intLoop).Value
                        .Notes = dgDetail.Item(GRID_COLUMN_NOTES, intLoop).Value
                        .ReceiptCode = 0
                        .UserCode = ObjInfoCtl.UserCode
                        .VoucherTypeCode = dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intLoop).Value
                        .YearCode = ObjInfoCtl.YearCode
                    End With


                    objDBError = oCashReceiptData.InsertRecord(btyEntryType, intBadDebtsAccount, oCashReceiptEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                Else
                    Call GetCashPaymentVoucherType(CInt(dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intLoop).Value))

                    With oCashPaymentEnt
                        .AccountCode = dgDetail.Item(GRID_COLUMN_ACCOUNTCODE, intLoop).Value
                        .AgainstBillCode = 0
                        .Amount = dgDetail.Item(GRID_COLUMN_AMOUNT, intLoop).Value
                        .CashCode = intCashAccountCode
                        .CashCollectedUserCode = ObjInfoCtl.UserCode
                        .CompanyCode = txtCompany.Tag
                        .DocumentDate = dtpDocumentDate.Text
                        .DocumentNo = strDocumentNo
                        .DocumentNoPrefix = DocumentNoPrefix
                        .DocumentNoSufix = DocumentNoSufix
                        .KasarAmount = dgDetail.Item(GRID_COLUMN_KASAR, intLoop).Value
                        .Notes = dgDetail.Item(GRID_COLUMN_NOTES, intLoop).Value
                        .ReceiptCode = 0
                        .UserCode = ObjInfoCtl.UserCode
                        .VoucherTypeCode = dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intLoop).Value
                        .YearCode = ObjInfoCtl.YearCode
                    End With


                    objDBError = oCashPaymentData.InsertRecord(btyEntryType, intBadDebtsAccount, oCashPaymentEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                End If

            Next

            Call MsgBox("Record Saved Successfully...!", MsgBoxStyle.Information, Me.Text)
            Call ResetHeaderControls()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region


#Region " Button Detail Add "
    Private Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click

        Dim intRowPosition As Integer

        Try

            If txtAccount.Tag = 0 Then
                Call MsgBox("Please Select Account...!", MsgBoxStyle.Information, Me.Text)
                txtAccount.Focus()
                Exit Sub
            End If

            If Val(txtAmount.Text) = 0 Then
                Call MsgBox("Please Enter Amount...!", MsgBoxStyle.Information, Me.Text)
                txtAmount.Focus()
                Exit Sub
            End If


            dgDetail.Rows.Add(1)

            intRowPosition = dgDetail.Rows.Count - 1


            If cmbType.SelectedIndex = 0 Then
                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intRowPosition).Value = CONST_VOUCHERTYPE_CASH_RECEIPT
                Else
                    dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intRowPosition).Value = CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL
                End If

            Else
                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intRowPosition).Value = CONST_VOUCHERTYPE_CASH_PAYMENT
                Else
                    dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intRowPosition).Value = CONST_VOUCHERTYPE_CASH_PAYMENT_ILLEGAL
                End If
            End If

            dgDetail.Item(GRID_COLUMN_TYPE, intRowPosition).Value = cmbType.Text
            dgDetail.Item(GRID_COLUMN_ACCOUNTCODE, intRowPosition).Value = txtAccount.Tag
            dgDetail.Item(GRID_COLUMN_ACCOUNTNAME, intRowPosition).Value = txtAccount.Text
            dgDetail.Item(GRID_COLUMN_AMOUNT, intRowPosition).Value = Val(txtAmount.Text)

            dgDetail.Item(GRID_COLUMN_KASAR, intRowPosition).Value = Val(txtKasar.Text)
            dgDetail.Item(GRID_COLUMN_NOTES, intRowPosition).Value = Trim(txtNotes.Text)


            Call ResetDetailControls()

            txtAccount.Focus()
            CalculateGridTotal()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Calculate Total "
    Private Sub CalculateGridTotal()
        Try
            dblTotalPayment = 0
            dblTotalReceipt = 0

            For intI As Integer = 0 To dgDetail.RowCount - 1
                If dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intI).Value = CONST_VOUCHERTYPE_CASH_RECEIPT Or dgDetail.Item(GRID_COLUMN_VOUCHERTYPECODE, intI).Value = CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL Then
                    dblTotalReceipt += dgDetail.Item(GRID_COLUMN_AMOUNT, intI).Value
                Else
                    dblTotalPayment += dgDetail.Item(GRID_COLUMN_AMOUNT, intI).Value
                End If
            Next

            lblTotalPayment.Text = "Total Payment : " & Format(dblTotalPayment, "#0.00")
            lblTotalReceipt.Text = "Total Receipt : " & Format(dblTotalReceipt, "#0.00")
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region


    Private Sub GetCashReceiptVoucherType(ByVal intVoucherTypeCode As Integer)

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                OVoucherEnt = oVoucherData.SelectSingleRecord(txtCompany.Tag, intVoucherTypeCode)
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(txtCompany.Tag, intVoucherTypeCode)
            End If


            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"
                    For intI = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With
            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

            strDocumentNo = Format(CInt(oCashReceiptData.SelectMaxBillNo(txtCompany.Tag, ObjInfoCtl.YearCode, intVoucherTypeCode)), strDocumentNoFormat)


        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try

    End Sub

    Private Sub GetCashPaymentVoucherType(ByVal intVoucherTypeCode As Integer)

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                OVoucherEnt = oVoucherData.SelectSingleRecord(txtCompany.Tag, intVoucherTypeCode)
            Else
                OVoucherEnt = oVoucherData.SelectSingleRecord(txtCompany.Tag, intVoucherTypeCode)
            End If


            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"
                    For intI = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With
            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

            strDocumentNo = Format(CInt(oCashPaymentData.SelectMaxBillNo(txtCompany.Tag, ObjInfoCtl.YearCode, intVoucherTypeCode)), strDocumentNoFormat)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try

    End Sub

    Private Sub dgDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgDetail.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Do You Want To Delete Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                dgDetail.Rows.Remove(dgDetail.CurrentRow)

                Call CalculateGridTotal()
            End If
        End If
    End Sub

    Private Sub pnlHelpGrid_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles pnlHelpGrid.VisibleChanged

        If bolPanelHideByEscape Then


            If bolCompanyHelp Then
                txtCompany.Tag = 0
                txtCompany.Text = ""
                txtCompany.Focus()
                Exit Sub
            End If

            If bolAccountHelp Then
                txtAccount.Tag = 0
                txtAccount.Text = ""
                txtAccount.Focus()
                Exit Sub
            End If


        End If

    End Sub
    Private Sub dtpDocumentDate_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDocumentDate.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            cmbType.Focus()
        End If
    End Sub
End Class