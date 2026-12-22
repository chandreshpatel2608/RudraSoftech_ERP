#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmYearEndProcess

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer

    Dim dtbCustomer As DataTable
    Dim dtbCompany As DataTable

    Dim oYearData As New Business.Year
    Dim oYearEnt As New Entities.Year

    Dim btyEntryType As Byte

    Dim dtbAccountData As New DataTable
    Dim OAccountData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim oOpeningBalanceData As New Business.OpeningBalance
    Dim oOpeningBalanceEnt As New Entities.OpeningBalance
    Dim intNewYearCode As Integer

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
    

            dtbCompany = oCompanyData.SelectAllRecord()
            If dtbCompany.Rows.Count > 0 Then
                With Me.cmbCompany
                    .DataSource = dtbCompany
                    .DisplayMember = "CompanyName"
                    .ValueMember = "CompanyCode"
                End With

                
            End If

            dtbCustomer = oCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call ResetControl()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Grid Constants "
    Private Const CONST_GRID_ACCOUNTCODE As Byte = 0
    Private Const CONST_GRID_ACCOUNTNAME As Byte = 1
    Private Const CONST_GRID_CITY As Byte = 2
    Private Const CONST_GRID_NTTYPE As Byte = 3
    Private Const CONST_GRID_AMOUNT As Byte = 4
    Private Const CONST_GRID_DEBITCREDIT As Byte = 5
#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If btnProcess.Enabled Then
            If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

                Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
            ElseIf e.KeyCode = Keys.F9 Then
                Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            End If
        End If
    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)
        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.Panel1.BackColor = Drawing.Color.LightGray
            Me.pnlYearCreate.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown
            Me.pnlYearCreate.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
            pgBar.Visible = False

        End With
    End Sub

#End Region

    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click

        If ObjInfoCtl.intNextYearCode = 0 Then
            If MsgBox("New Year Not Created !!!! Do You Want To Create Now ? ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                pnlYearCreate.BringToFront()
                pnlYearCreate.Visible = True

                Panel1.SendToBack()
                Panel1.Visible = False
                txtYearShortName.Text = ""
                txtYearName.Text = ""
                dtpStartDate.Text = ObjInfoCtl.datYearEndDate.AddDays(1)
                dtpEndDate.Text = ObjInfoCtl.datYearEndDate.AddYears(1)
                txtYearShortName.Focus()
                Exit Sub
            Else
                MsgBox("New Year Not Created !!! ")
                Exit Sub
            End If
        Else

            cmbCompany.Enabled = False
            btnProcess.Enabled = False
            intNewYearCode = ObjInfoCtl.intNextYearCode

            If MsgBox("Are You Sure To Make Year End Process ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                Call YearEndProcess()
            End If

        End If

    End Sub

#Region " Year End Process "
    Private Sub YearEndProcess()
        Dim objDBError As New Business.DBError
        Dim intLoop As Integer
        Dim intOpeningVoucherType As Integer

        Try

            pnlYearCreate.Visible = False
            pnlYearCreate.SendToBack()

            Panel1.BringToFront()
            Panel1.Visible = True


            strSQL = New System.Text.StringBuilder

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then

                strSQL.Append("SELECT   stmLedger.AccountCode, " & _
                              "         ISNULL(SUM((Case When stmLedger.NTType = 1 Then Amount Else Amount * -1 End)),0) As Amount  " & _
                              "FROM     stmLedger " & _
                              "         INNER JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code And mstAccount.IsInternalAccount = 0 AND " & _
                              "         mstAccount.ChartTypeCode Not IN (" & AccountGroup.Income & ", " & AccountGroup.Expenses & ") " & _
                              "WHERE    stmLedger.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                              "         stmLedger.CompanyCode = " & cmbCompany.SelectedValue & " " & _
                             "GROUP BY stmLedger.AccountCode " & _
                             "HAVING    ISNULL(SUM((Case When stmLedger.NTType = 1 Then Amount Else Amount * -1 End)),0) <> 0  " & _
                             "ORDER BY stmLedger.AccountCode")
            Else

                strSQL.Append("SELECT   stmLedgerDuplicate.AccountCode, " & _
                              "         ISNULL(SUM((Case When stmLedgerDuplicate.NTType = 1 Then Amount Else Amount * -1 End)),0) As Amount  " & _
                              "FROM     stmLedgerDuplicate " & _
                              "         INNER JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code And mstAccount.IsInternalAccount = 0 AND " & _
                              "         mstAccount.ChartTypeCode Not IN (" & AccountGroup.Income & ", " & AccountGroup.Expenses & ") " & _
                              "WHERE    stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                              "         stmLedgerDuplicate.CompanyCode = " & cmbCompany.SelectedValue & " " & _
                              "GROUP BY stmLedgerDuplicate.AccountCode " & _
                              "HAVING   ISNULL(SUM((Case When stmLedgerDuplicate.NTType = 1 Then Amount Else Amount * -1 End)),0) <> 0  " & _
                              "ORDER BY stmLedgerDuplicate.AccountCode")

            End If

            dtbAccountData = OAccountData.OpenRecordSet(strSQL.ToString)

            'Delete Existing New Year Opening Balance

            objDBError = oOpeningBalanceData.DeleteYearRecords(intNewYearCode, btyEntryType, cmbCompany.SelectedValue)

            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                intOpeningVoucherType = CONST_VOUCHERTYPE_OPENINGBALANCE
            Else
                intOpeningVoucherType = CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL
            End If

            pgBar.Minimum = 0
            pgBar.Maximum = dtbAccountData.Rows.Count
            pgBar.Step = 1
            pgBar.Visible = True

            For intLoop = 0 To dtbAccountData.Rows.Count - 1

                pgBar.PerformStep()

                With oOpeningBalanceEnt

                    .AccountCode = dtbAccountData.Rows(intLoop)("AccountCode")
                    .Amount = Math.Abs(dtbAccountData.Rows(intLoop)("Amount"))
                    .CompanyCode = cmbCompany.SelectedValue
                    .DocumentDate = CDate(ObjInfoCtl.datYearEndDate.AddDays(1))
                    .IsSettle = 0
                    .Notes = "Year End Process"
                    .NTType = IIf(dtbAccountData.Rows(intLoop)("Amount") > 0, CONST_CREDIT, CONST_DEBIT)
                    .UserCode = ObjInfoCtl.UserCode
                    .VoucherTypeCode = intOpeningVoucherType
                    .YearCode = intNewYearCode

                End With

                objDBError = oOpeningBalanceData.InsertRecord(btyEntryType, oOpeningBalanceEnt)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                '  ObjInfoCtl.YearCode = frmMain.cmbChangeYear.ComboBox.SelectedValue
                'Thread.Sleep(500)

            Next

            Call MsgBox("Opening Balance Posted Successfully For Company : " & cmbCompany.Text)
            Me.Close()
            Me.Dispose()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    

    Private Sub btnYearCreate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnYearCreate.Click
        Dim objDBError As New Business.DBError

        Try


            If txtYearName.Text <> "" Then
                With oYearEnt
                    .EndDate = dtpEndDate.Value
                    .Name = txtYearName.Text
                    .NextYearCode = 0
                    .PreviousYearCode = ObjInfoCtl.YearCode
                    .ShortName = txtYearShortName.Text
                    .StartDate = dtpStartDate.Value
                End With

                objDBError = oYearData.InsertRecord(oYearEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Create Year ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else

                    pnlYearCreate.Visible = False
                    pnlYearCreate.SendToBack()

                    If MsgBox("New Year Created Sucessfully..." & vbCrLf & "Are You Sure To Make Year End Process ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                        intNewYearCode = objDBError.ReturnCode
                        Call YearEndProcess()
                    End If

                End If


            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub


    Private Sub btnYearCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnYearCancel.Click
        pnlYearCreate.Visible = False
        pnlYearCreate.SendToBack()
    End Sub

   
End Class