#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmFinalReportProfitAndLoss
    Inherits frmParent

    Dim dblLiabilityTotal As Double
    Dim dblAssetsTotal As Double

    Dim dblOpeningBalanceDebit As Double
    Dim dblOpeningBalanceCredit As Double
    Dim dtbPrintAssets As New DataTable
    Dim dtbPrintLiability As New DataTable


#Region " Constants And Variables "
    Dim bolShowDetail As Boolean = False
#End Region

#Region " Constant For Grid "

    Private Const Const_Grid_Code As Byte = 0
    Private Const Const_Grid_UnderCode As Byte = 1
    Private Const Const_Grid_IsAccount As Byte = 2
    Private Const Const_Grid_Name As Byte = 3
    Private Const Const_Grid_Amount As Byte = 4
    Private Const Const_Grid_GroupAmount As Byte = 5

#End Region

#Region " Form Load Event "

    Private Sub frmFinalReportBalanceSheet_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyUp
        If e.KeyCode = Keys.D And e.Modifiers = Keys.Alt Then
            Call CondenceDetailRecords()
        End If
    End Sub

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim dcAssetsCode As DataColumn
        Dim dcAssetsUnderCode As DataColumn
        Dim dcAssetsFixedCode As DataColumn
        Dim dcAssetsName As DataColumn
        Dim dcAssetsLedgerAmount As DataColumn


        dcAssetsCode = New DataColumn("Code", GetType(Int32))
        dcAssetsUnderCode = New DataColumn("UnderCode", GetType(Int32))
        dcAssetsFixedCode = New DataColumn("FixedCode", GetType(Int32))
        dcAssetsName = New DataColumn("Name", GetType(String))
        dcAssetsLedgerAmount = New DataColumn("LedgerAmount", GetType(Double))


        dtbPrintAssets.Columns.Add(dcAssetsCode)
        dtbPrintAssets.Columns.Add(dcAssetsUnderCode)
        dtbPrintAssets.Columns.Add(dcAssetsFixedCode)
        dtbPrintAssets.Columns.Add(dcAssetsName)
        dtbPrintAssets.Columns.Add(dcAssetsLedgerAmount)


        Dim dcLiabilityCode As DataColumn
        Dim dcLiabilityUnderCode As DataColumn
        Dim dcLiabilityFixedCode As DataColumn
        Dim dcLiabilityName As DataColumn
        Dim dcLiabilityLedgerAmount As DataColumn


        dcLiabilityCode = New DataColumn("Code", GetType(Int32))
        dcLiabilityUnderCode = New DataColumn("UnderCode", GetType(Int32))
        dcLiabilityFixedCode = New DataColumn("FixedCode", GetType(Int32))
        dcLiabilityName = New DataColumn("Name", GetType(String))
        dcLiabilityLedgerAmount = New DataColumn("LedgerAmount", GetType(Double))


        dtbPrintLiability.Columns.Add(dcLiabilityCode)
        dtbPrintLiability.Columns.Add(dcLiabilityUnderCode)
        dtbPrintLiability.Columns.Add(dcLiabilityFixedCode)
        dtbPrintLiability.Columns.Add(dcLiabilityName)
        dtbPrintLiability.Columns.Add(dcLiabilityLedgerAmount)


        Call BindExpenseLedgerGroupWithAccouts()
        Call BindIncomeLedgerGroupWithAccouts()
        dgIncome.Rows(0).Selected = False

        Call CheckOpeningBalanceDifference()


        lblExpenseTotal.Text = Format(Math.Abs(dblLiabilityTotal) + dblOpeningBalanceCredit, "#0.00")
        ' lblIncomeTotal.Text = Format(Math.Abs(dblAssetsTotal) + dblOpeningBalanceDebit, "#0.00")
        lblIncomeTotal.Text = Format(Math.Abs(dblAssetsTotal), "#0.00")

        If CDbl(lblIncomeTotal.Text) > CDbl(lblExpenseTotal.Text) Then
            lblLiabilityNetBalance.Text = Format(CDbl(lblIncomeTotal.Text) - CDbl(lblExpenseTotal.Text), "#0.00")
            lblExpenseTotal.Text = Format(CDbl(lblExpenseTotal.Text) + CDbl(lblLiabilityNetBalance.Text), "#0.00")
            lblAssetsNetBalance.Text = Format(0, "#0.00")
        Else
            lblAssetsNetBalance.Text = Format(CDbl(lblExpenseTotal.Text) - CDbl(lblIncomeTotal.Text), "#0.00")
            lblIncomeTotal.Text = Format(CDbl(lblIncomeTotal.Text) + CDbl(lblAssetsNetBalance.Text), "#0.00")
            lblLiabilityNetBalance.Text = Format(0, "#0.00")
        End If

        CalculateTotalOfGroup()
        Call CondenceDetailRecords()

    End Sub
#End Region

#Region " Fill Assets Data "

    Private Sub BindIncomeLedgerGroupWithAccouts()

        Dim strSql As String
        Dim OGetData As New Business.GetRecordSet
        Dim dtbAssetsData As New DataTable
        Dim intRowPosition As Integer

        Try

            strSql = "SELECT FinalGroup.FixedCode, FinalGroup.Code, FinalGroup.UnderGroupCode, FinalGroup.Name, FinalGroup.LedgerAmount FROM ( " & _
                     "Select    1 As FixedCode, " & _
                     "          mstAccountGroup.Code, " & _
                     "          mstAccountGroup.UnderGroupCode, " & _
                     "          LTRIM(RTRIM(mstAccountGroup.Name))  as Name, " & _
                     "          0 As LedgerAmount " & _
                     "FROM      mstAccountGroup " & _
                     "UNION ALL " & _
                     "SELECT    A.FixedCode, " & _
                     "          A.Code, " & _
                     "          A.UnderGroupCode, " & _
                     "          A.Name, " & _
                     "          Round(A.LedgerAmount,2) As LedgerAmount " & _
                     "FROM      " & _
                     "          (Select 0 As FixedCode, mstAccount.code, " & _
                     "                  mstAccount.ScheduleCode As UnderGroupCode, " & _
                     "                  LTRIM(RTRIM(mstAccount.Name)) As Name, " & _
                     "                  Convert(Decimal(15, 2), ISNULL((SELECT  SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount * -1 END)) " & _
                     "                                                  FROM    stmLedger " & _
                     "                                                  Where   AccountCode = mstAccount.Code And YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "                                                          CompanyCode = " & ObjInfoCtl.CompanyCode & "),0)) As LedgerAmount " & _
                     "          From    mstAccount " & _
                     "          ) AS A " & _
                     "WHERE A.LedgerAmount <> 0 ) As FinalGroup Order By FinalGroup.FixedCode DESC, FinalGroup.Name DESC"

            dtbAssetsData = OGetData.OpenRecordSet(strSql)

            Dim drAssets() As DataRow = dtbAssetsData.Select("UnderGroupCode = " & AccountGroup.Income & " OR (UnderGroupCode=5 AND CODE=30)  OR (UnderGroupCode = 0 And Code = 0)", "Name DESC")
            dgIncome.RowCount = 0
            dgIncome.Rows.Clear()
            For i As Integer = 0 To drAssets.Length - 1


                dgIncome.Rows.Add(1)
                intRowPosition = dgIncome.Rows.Count - 1
                dgIncome.Item(Const_Grid_Code, intRowPosition).Value = drAssets(i).Item("Code")
                dgIncome.Item(Const_Grid_UnderCode, intRowPosition).Value = drAssets(i).Item("UnderGroupCode")
                dgIncome.Item(Const_Grid_IsAccount, intRowPosition).Value = drAssets(i).Item("FixedCode")
                dgIncome.Item(Const_Grid_Name, intRowPosition).Value = drAssets(i).Item("Name")
                dgIncome.Item(Const_Grid_Amount, intRowPosition).Value = ""
                dgIncome.Item(Const_Grid_GroupAmount, intRowPosition).Value = drAssets(i).Item("LedgerAmount")

                dtbPrintAssets.Rows.Add(drAssets(i).Item("Code"), _
                                       drAssets(i).Item("UnderGroupCode"), _
                                       drAssets(i).Item("FixedCode"), _
                                       drAssets(i).Item("Name"), _
                                       drAssets(i).Item("LedgerAmount") _
                                       )

                If drAssets(i).Item("FixedCode") = 1 And drAssets(i).Item("Code") <> 0 Then
                    BindAssetsChildMenuGrid(drAssets(i).Item("Code"), dtbAssetsData)
                End If

            Next

            lblIncomeTotal.Text = Format(dblAssetsTotal, "#0.00")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BindAssetsChildMenuGrid(ByVal fkMenuId As Integer, ByVal dtbPassAssetsData As DataTable)

        Dim drMenu() As DataRow = dtbPassAssetsData.Select("UnderGroupCode=" & fkMenuId)
        Dim strName As String = String.Empty
        Dim intRowPosition As Integer

        If drMenu.Length > 0 Then

            For i As Integer = 0 To drMenu.Length - 1

                strName = StrConv(drMenu(i).Item("Name").ToString().Trim(), VbStrConv.ProperCase)

                If drMenu(i).Item("FixedCode") = 0 Then
                    strName = Space(10) & strName
                Else
                    strName = Space(5) & strName
                End If

                dgIncome.Rows.Add(1)
                intRowPosition = dgIncome.Rows.Count - 1
                dgIncome.Item(Const_Grid_Code, intRowPosition).Value = drMenu(i).Item("Code")
                dgIncome.Item(Const_Grid_UnderCode, intRowPosition).Value = drMenu(i).Item("UnderGroupCode")
                dgIncome.Item(Const_Grid_IsAccount, intRowPosition).Value = drMenu(i).Item("FixedCode")
                dgIncome.Item(Const_Grid_Name, intRowPosition).Value = strName

                dtbPrintAssets.Rows.Add(drMenu(i).Item("Code"), _
                                    drMenu(i).Item("UnderGroupCode"), _
                                    drMenu(i).Item("FixedCode"), _
                                    strName, _
                                    drMenu(i).Item("LedgerAmount") _
                                    )

                If drMenu(i).Item("FixedCode") = 0 Then
                    dgIncome.Item(Const_Grid_Amount, intRowPosition).Value = Math.Abs(drMenu(i).Item("LedgerAmount"))
                    dgIncome.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                    dgIncome.Rows(intRowPosition).DefaultCellStyle.Font = New Font(Me.Font, FontStyle.Regular)
                    dblAssetsTotal += drMenu(i).Item("LedgerAmount")
                Else
                    dgIncome.Item(Const_Grid_Amount, intRowPosition).Value = ""
                    dgIncome.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                End If

                'If drMenu(i).Item("FixedCode") = 0 Then
                '    dgIncome.Rows(dgIncome.Rows.Count - 1).Visible = False
                'End If

                If drMenu(i).Item("FixedCode") = 1 Then
                    BindAssetsChildMenuGrid(drMenu(i).Item("Code"), dtbPassAssetsData)
                End If

            Next

        End If

    End Sub

#End Region

#Region " Fill Liability Data "

    Private Sub BindExpenseLedgerGroupWithAccouts()

        Dim strSql As String
        Dim OGetData As New Business.GetRecordSet
        Dim dtbLiabilityData As New DataTable
        Dim intRowPosition As Integer

        Try



            strSql = "SELECT FinalGroup.FixedCode, FinalGroup.Code, FinalGroup.UnderGroupCode, FinalGroup.Name, FinalGroup.LedgerAmount FROM ( " & _
                     "Select    1 As FixedCode, " & _
                     "          mstAccountGroup.Code, " & _
                     "          mstAccountGroup.UnderGroupCode, " & _
                     "          LTRIM(RTRIM(mstAccountGroup.Name))  as Name, " & _
                     "          0 As LedgerAmount " & _
                     "FROM      mstAccountGroup " & _
                     "UNION ALL " & _
                     "SELECT    A.FixedCode, " & _
                     "          A.Code, " & _
                     "          A.UnderGroupCode, " & _
                     "          A.Name, " & _
                     "          A.LedgerAmount " & _
                     "FROM      " & _
                     "          (Select 0 As FixedCode, mstAccount.code, " & _
                     "                  mstAccount.ScheduleCode As UnderGroupCode, " & _
                     "                  LTRIM(RTRIM(mstAccount.Name)) As Name, " & _
                     "                  Round(Convert(Decimal(15, 2), ISNULL((SELECT SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount * -1 END)) " & _
                     "                                                        FROM   stmLedger " & _
                     "                                                        WHERE  AccountCode = mstAccount.Code And " & _
                     "                                                               YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "                                                               CompanyCode = " & ObjInfoCtl.CompanyCode & "),0)),2) As LedgerAmount " & _
                     "          From    mstAccount " & _
                     "          ) AS A " & _
                     "WHERE A.LedgerAmount <> 0 ) As FinalGroup Order By FinalGroup.FixedCode DESC, FinalGroup.Name DESC"

            dtbLiabilityData = OGetData.OpenRecordSet(strSql)

            Dim drLiability() As DataRow = dtbLiabilityData.Select("UnderGroupCode = " & AccountGroup.Expenses & " OR (UnderGroupCode = 0 And Code = 0)", "Name Desc")

            dgExpence.RowCount = 0
            dgExpence.Rows.Clear()
            For i As Integer = 0 To drLiability.Length - 1


                dgExpence.Rows.Add(1)
                intRowPosition = dgExpence.Rows.Count - 1
                dgExpence.Item(Const_Grid_Code, intRowPosition).Value = drLiability(i).Item("Code")
                dgExpence.Item(Const_Grid_UnderCode, intRowPosition).Value = drLiability(i).Item("UnderGroupCode")
                dgExpence.Item(Const_Grid_IsAccount, intRowPosition).Value = drLiability(i).Item("FixedCode")
                dgExpence.Item(Const_Grid_Name, intRowPosition).Value = drLiability(i).Item("Name")
                dgExpence.Item(Const_Grid_Amount, intRowPosition).Value = ""
                dgExpence.Item(Const_Grid_GroupAmount, intRowPosition).Value = drLiability(i).Item("LedgerAmount")

                dtbPrintLiability.Rows.Add(drLiability(i).Item("Code"), _
                                      drLiability(i).Item("UnderGroupCode"), _
                                      drLiability(i).Item("FixedCode"), _
                                      drLiability(i).Item("Name"), _
                                      drLiability(i).Item("LedgerAmount") _
                                      )

                If drLiability(i).Item("FixedCode") = 1 And drLiability(i).Item("Code") <> 0 Then
                    BindLiabilityChildMenuGrid(drLiability(i).Item("Code"), dtbLiabilityData)
                End If

            Next

            lblExpenseTotal.Text = Format(dblLiabilityTotal, "#0.00")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BindLiabilityChildMenuGrid(ByVal fkMenuId As Integer, ByVal dtbPassLiabilityData As DataTable)
        Dim drMenu() As DataRow = dtbPassLiabilityData.Select("UnderGroupCode=" & fkMenuId)
        Dim strName As String = String.Empty
        Dim intRowPosition As Integer

        If drMenu.Length > 0 Then

            For i As Integer = 0 To drMenu.Length - 1

                strName = StrConv(drMenu(i).Item("Name").ToString().Trim(), VbStrConv.ProperCase)

                If drMenu(i).Item("FixedCode") = 0 Then
                    strName = Space(10) & strName
                Else
                    strName = Space(5) & strName
                End If

                dgExpence.Rows.Add(1)
                intRowPosition = dgExpence.Rows.Count - 1
                dgExpence.Item(Const_Grid_Code, intRowPosition).Value = drMenu(i).Item("Code")
                dgExpence.Item(Const_Grid_UnderCode, intRowPosition).Value = drMenu(i).Item("UnderGroupCode")
                dgExpence.Item(Const_Grid_IsAccount, intRowPosition).Value = drMenu(i).Item("FixedCode")
                dgExpence.Item(Const_Grid_Name, intRowPosition).Value = strName

                dtbPrintLiability.Rows.Add(drMenu(i).Item("Code"), _
                                    drMenu(i).Item("UnderGroupCode"), _
                                    drMenu(i).Item("FixedCode"), _
                                    strName, _
                                    drMenu(i).Item("LedgerAmount") _
                                    )

                If drMenu(i).Item("FixedCode") = 0 Then
                    dgExpence.Item(Const_Grid_Amount, intRowPosition).Value = Math.Abs(drMenu(i).Item("LedgerAmount"))
                    dgExpence.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                    dgExpence.Rows(intRowPosition).DefaultCellStyle.Font = New Font(Me.Font, FontStyle.Regular)
                    dblLiabilityTotal += drMenu(i).Item("LedgerAmount")
                Else
                    dgExpence.Item(Const_Grid_Amount, intRowPosition).Value = ""
                    dgExpence.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                End If

                'If drMenu(i).Item("FixedCode") = 0 Then
                '    dgExpence.Rows(dgExpence.Rows.Count - 1).Visible = False
                'End If

                If drMenu(i).Item("FixedCode") = 1 Then
                    BindLiabilityChildMenuGrid(drMenu(i).Item("Code"), dtbPassLiabilityData)
                End If

            Next
        End If
    End Sub

#End Region

#Region " Grid Key Up Event "


    Private Sub dgLiability_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgExpence.KeyUp
        If e.KeyCode = Keys.Right Then
            dgIncome.Focus()
        End If

        If e.KeyCode = Keys.D And e.Modifiers = Keys.Alt Then

            Call CondenceDetailRecords()

        End If
    End Sub

    Private Sub dgAssets_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgIncome.KeyUp
        If e.KeyCode = Keys.Left Then
            dgExpence.Focus()
        End If

        If e.KeyCode = Keys.D And e.Modifiers = Keys.Alt Then

            Call CondenceDetailRecords()

        End If

    End Sub

#End Region

#Region " Condence And Detail Report "


    Private Sub CondenceDetailRecords()
        Try
            If bolShowDetail Then
                btnDetailCondence.Text = "&Detail Show"
            Else
                btnDetailCondence.Text = "&Detail Hide"
            End If

            For intLoop As Integer = 0 To dgIncome.Rows.Count - 1
                If bolShowDetail Then
                    If dgIncome.Item(Const_Grid_IsAccount, intLoop).Value = 0 Then
                        dgIncome.Rows(intLoop).Visible = False
                    End If
                Else
                    dgIncome.Rows(intLoop).Visible = True
                End If
            Next

            For intLoop As Integer = 0 To dgExpence.Rows.Count - 1
                If bolShowDetail Then
                    If dgExpence.Item(Const_Grid_IsAccount, intLoop).Value = 0 Then
                        dgExpence.Rows(intLoop).Visible = False
                    End If
                Else
                    dgExpence.Rows(intLoop).Visible = True
                End If
            Next
            If bolShowDetail Then
                bolShowDetail = False
            Else
                bolShowDetail = True
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnDetailCondence_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailCondence.Click
        Call CondenceDetailRecords()
    End Sub

#End Region

#Region " Calculate Total Of Group "
    Private Sub CalculateTotalOfGroup()
        Dim dblGroupTotal As Double
        Dim totIncome As Double = 0
        Dim totExpense As Double = 0
        '*******ASSETS
        'Calcluate Total For Inner Loop
        For intLoop As Integer = 0 To dgIncome.Rows.Count - 1
            If dgIncome.Item(Const_Grid_IsAccount, intLoop).Value = 1 And dgIncome.Item(Const_Grid_Code, intLoop).Value <> 0 Then
                dblGroupTotal = 0
                For intInnerLoop As Integer = 0 To dgIncome.Rows.Count - 1
                    If (dgIncome.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgIncome.Item(Const_Grid_Code, intLoop).Value) And _
                        dgIncome.Item(Const_Grid_IsAccount, intInnerLoop).Value = 0 Then

                        dblGroupTotal += dgIncome.Item(Const_Grid_Amount, intInnerLoop).Value

                    End If
                Next
                dgIncome.Item(Const_Grid_GroupAmount, intLoop).Value = dblGroupTotal
                totIncome += Format(Math.Abs(dblGroupTotal), "#0.00")
                dtbPrintAssets.Rows(intLoop).Item(Const_Grid_Amount) = dblGroupTotal
            End If
        Next
        lblIncomeTotal.Text = totIncome
        'Calulcate Total For Group
        For intLoop As Integer = 0 To dgIncome.Rows.Count - 1
            If dgIncome.Item(Const_Grid_IsAccount, intLoop).Value = 1 And dgIncome.Item(Const_Grid_Code, intLoop).Value <> 0 Then

                If Val(dgIncome.Item(Const_Grid_GroupAmount, intLoop).Value) = 0 Then
                    dblGroupTotal = 0
                    For intInnerLoop As Integer = 0 To dgIncome.Rows.Count - 1
                        If (dgIncome.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgIncome.Item(Const_Grid_Code, intLoop).Value) And _
                            dgIncome.Item(Const_Grid_IsAccount, intInnerLoop).Value = 1 Then

                            dblGroupTotal += Math.Round(CDbl(dgIncome.Item(Const_Grid_GroupAmount, intInnerLoop).Value), 2)

                        End If
                    Next
                    dgIncome.Item(Const_Grid_GroupAmount, intLoop).Value = Math.Round(dblGroupTotal, 2)
                    dtbPrintAssets.Rows(intLoop).Item(Const_Grid_Amount) = Math.Round(dblGroupTotal, 2)
                End If

            End If
        Next

        ' lblIncomeTotal.Text = Format(Math.Abs(dblAssetsTotal) + dblOpeningBalanceDebit, "#0.00")

        '*******LIABILITY
        'Calcluate Total For Inner Loop
        For intLoop As Integer = 0 To dgExpence.Rows.Count - 1
            If dgExpence.Item(Const_Grid_IsAccount, intLoop).Value = 1 And dgExpence.Item(Const_Grid_Code, intLoop).Value <> 0 Then


                dblGroupTotal = 0
                For intInnerLoop As Integer = 0 To dgExpence.Rows.Count - 1
                    If (dgExpence.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgExpence.Item(Const_Grid_Code, intLoop).Value) And _
                        dgExpence.Item(Const_Grid_IsAccount, intInnerLoop).Value = 0 Then 
                        dblGroupTotal += dgExpence.Item(Const_Grid_Amount, intInnerLoop).Value 
                    End If
                Next
                dgExpence.Item(Const_Grid_GroupAmount, intLoop).Value = dblGroupTotal
                totExpense += Format(Math.Abs(dblGroupTotal), "#0.00")
                dtbPrintLiability.Rows(intLoop).Item(Const_Grid_Amount) = dblGroupTotal
            End If


        Next
        lblExpenseTotal.Text = totExpense
        'Calulcate Total For Group
        For intLoop As Integer = 0 To dgExpence.Rows.Count - 1
            If dgExpence.Item(Const_Grid_IsAccount, intLoop).Value = 1 And dgExpence.Item(Const_Grid_Code, intLoop).Value <> 0 Then
                If Val(dgExpence.Item(Const_Grid_GroupAmount, intLoop).Value) = 0 Then
                    dblGroupTotal = 0
                    For intInnerLoop As Integer = 0 To dgExpence.Rows.Count - 1
                        If (dgExpence.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgExpence.Item(Const_Grid_Code, intLoop).Value) And _
                            dgExpence.Item(Const_Grid_IsAccount, intInnerLoop).Value = 1 Then

                            dblGroupTotal += Math.Round(CDbl(dgExpence.Item(Const_Grid_GroupAmount, intInnerLoop).Value), 2)

                        End If
                    Next
                    dgExpence.Item(Const_Grid_GroupAmount, intLoop).Value = Math.Round(dblGroupTotal, 2)
                    dtbPrintLiability.Rows(intLoop).Item(Const_Grid_Amount) = Math.Round(dblGroupTotal, 2)
                End If
            End If
        Next

       

        dgIncome.Refresh()
        If CDbl(lblIncomeTotal.Text) > CDbl(lblExpenseTotal.Text) Then
            lblLiabilityNetBalance.Text = Format(CDbl(lblIncomeTotal.Text) - CDbl(lblExpenseTotal.Text), "#0.00")
            'lblExpenseTotal.Text = Format(CDbl(lblExpenseTotal.Text) + CDbl(lblLiabilityNetBalance.Text), "#0.00")
            lblAssetsNetBalance.Text = Format(0, "#0.00")
        Else
            lblAssetsNetBalance.Text = Format(CDbl(lblExpenseTotal.Text) - CDbl(lblIncomeTotal.Text), "#0.00")
            lblIncomeTotal.Text = Format(CDbl(lblIncomeTotal.Text) + CDbl(lblAssetsNetBalance.Text), "#0.00")
            lblLiabilityNetBalance.Text = Format(0, "#0.00")
        End If
    End Sub
#End Region

#Region " Button Refresh "
    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        dblOpeningBalanceDebit = 0
        dblOpeningBalanceCredit = 0
        dblLiabilityTotal = 0
        dblAssetsTotal = 0

        Call BindExpenseLedgerGroupWithAccouts()
        Call BindIncomeLedgerGroupWithAccouts()

        dgIncome.Rows(0).Selected = False

        Call CheckOpeningBalanceDifference()

        bolShowDetail = False
        CalculateTotalOfGroup()

        'lblExpenseTotal.Text = Format(Math.Abs(dblLiabilityTotal) + dblOpeningBalanceCredit, "#0.00")
        'lblIncomeTotal.Text = Format(Math.Abs(dblAssetsTotal) + dblOpeningBalanceDebit, "#0.00")

        

        Call CondenceDetailRecords()

    End Sub
#End Region

#Region " Check Opening Balance Difference "
    Private Sub CheckOpeningBalanceDifference()

        Dim dtbOpeningDifference As New DataTable
        Dim OLedgerData As New Business.Ledger

        Try

            dtbOpeningDifference = OLedgerData.GetOpeningBalanceDifference(ObjInfoCtl.CompanyCode, ObjInfoCtl.YearCode)

            If IIf(IsDBNull(dtbOpeningDifference.Rows(0)("Debit")), 0, dtbOpeningDifference.Rows(0)("Debit")) <> IIf(IsDBNull(dtbOpeningDifference.Rows(0)("Credit")), 0, dtbOpeningDifference.Rows(0)("Credit")) Then
                If dtbOpeningDifference.Rows(0)("Debit") > dtbOpeningDifference.Rows(0)("Credit") Then
                    ' lblLiabilityOpeningBalanceDifferenc.Text = Format(dtbOpeningDifference.Rows(0)("Debit") - dtbOpeningDifference.Rows(0)("Credit"), "#0.00")
                    lblLiabilityOpeningBalanceDifferenc.Text = Format(0, "#0.00")
                    lblAssetsOpeningBalanceDifferenc.Text = Format(0, "#0.00")
                Else
                    lblAssetsOpeningBalanceDifferenc.Text = Format(0, "#0.00")
                    ' lblAssetsOpeningBalanceDifferenc.Text = Format(dtbOpeningDifference.Rows(0)("Credit") - dtbOpeningDifference.Rows(0)("Debit"), "#0.00")
                    lblLiabilityOpeningBalanceDifferenc.Text = Format(0, "#0.00")
                End If
            Else
                lblAssetsOpeningBalanceDifferenc.Text = Format(0, "#0.00")
                lblLiabilityOpeningBalanceDifferenc.Text = Format(0, "#0.00")
            End If


            dblOpeningBalanceDebit = CDbl(lblAssetsOpeningBalanceDifferenc.Text)
            dblOpeningBalanceCredit = CDbl(lblLiabilityOpeningBalanceDifferenc.Text)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim dblPrintOpeningLiabilityTotal As Double
        Dim dblPrintOpeningAssetsTotal As Double

        Dim dblPrintNetLoss As Double
        Dim dblPrintNetProfit As Double

        Dim dblPrintAssetsTotal As Double
        Dim dblPrintLiabilityTotal As Double


        Try

            dblPrintOpeningLiabilityTotal = lblLiabilityOpeningBalanceDifferenc.Text
            dblPrintOpeningAssetsTotal = lblAssetsOpeningBalanceDifferenc.Text

            dblPrintNetLoss = lblAssetsNetBalance.Text
            dblPrintNetProfit = lblLiabilityNetBalance.Text

            dblPrintAssetsTotal = lblIncomeTotal.Text
            dblPrintLiabilityTotal = lblExpenseTotal.Text

            Dim ShowViewer As New frmReportViewer

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_FINAL_REPORT_PROFIT_LOSS.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_FINAL_REPORT_PROFIT_LOSS.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_FINAL_REPORT_PROFIT_LOSS.rdlc"
            End If


            Dim p As ReportParameter() = New ReportParameter(7) {}

            p(0) = New ReportParameter("ReportName", "Profit & Loss Statement " & Format(ObjInfoCtl.datYearStartDate, "dd-MM-yyyy") & " To " & Format(ObjInfoCtl.datYearEndDate, "dd-MM-yyyy"))
            p(1) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
            'p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))


            p(2) = New ReportParameter("PrintOpeningLiabilityTotal", dblPrintOpeningLiabilityTotal)
            p(3) = New ReportParameter("PrintOpeningAssetsTotal", dblPrintOpeningAssetsTotal)
            p(4) = New ReportParameter("PrintNetLoss", dblPrintNetLoss)
            p(5) = New ReportParameter("PrintNetProfit", dblPrintNetProfit)
            p(6) = New ReportParameter("PrintAssetsTotal", dblPrintAssetsTotal)
            p(7) = New ReportParameter("PrintLiabilityTotal", dblPrintLiabilityTotal)


            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_BALANCE_SHEET_ASSETS", dtbPrintAssets))
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_BALANCE_SHEET_LIABILITY", dtbPrintLiability))

            ShowViewer.RViewer.LocalReport.SetParameters(p)

            ShowViewer.Show()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
End Class