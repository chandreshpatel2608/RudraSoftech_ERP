#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmFinalReportBalanceSheet

    Inherits frmParent

    Dim dblLiabilityTotal As Double
    Dim dblAssetsTotal As Double

    Dim dblOpeningBalanceDebit As Double
    Dim dblOpeningBalanceCredit As Double

    Dim dblcalExpenseTotal As Double
    Dim dblcalIncomeTotal As Double


    Dim dtbPrintAssets As New DataTable
    Dim dtbPrintLiability As New DataTable

#Region " Constants And Variables "
    Dim bolShowDetail As Boolean = False
#End Region

#Region " Constant For Liablity Grid "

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

        dtpFromDate.Value = ObjInfoCtl.datYearStartDate
        dtpToDate.Value = ObjInfoCtl.datYearEndDate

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



        Call BindLiabilityLedgerGroupWithAccouts()
        Call BindAssetsLedgerGroupWithAccouts()
        dgAssets.Rows(0).Selected = False

        Call CheckOpeningBalanceDifference()

        CalculateTotalOfGroup()

        Call CalculateProfitLoss()
        lblNetProfit.Text = 0
        lblNetLoss.Text = 0

        'If Math.Abs(dblcalExpenseTotal) < Math.Abs(dblcalIncomeTotal) Then
        '    lblNetProfit.Text = Format(Math.Abs(dblcalIncomeTotal) - Math.Abs(dblcalExpenseTotal), "#0.00")
        '    lblNetLoss.Text = Format(0, "#0.00")

        'Else
        '    lblNetLoss.Text = Format(Math.Abs(dblcalExpenseTotal) - Math.Abs(dblcalIncomeTotal), "#0.00")
        '    'lblAssetsNetBalance.Text = Format(CDbl(lblExpenseTotal.Text) - CDbl(lblIncomeTotal.Text), "#0.00")
        '    lblNetProfit.Text = Format(0, "#0.00")

        'End If
        lblNetLoss.Text = Format(0, "#0.00")
        lblNetProfit.Text = Format(0, "#0.00")
        ' lblAssetsTotal.Text = dblAssetsTotal + CDbl(lblNetLoss.Text)
        lblLiabilityTotal.Text = dblLiabilityTotal + CDbl(lblNetProfit.Text)
        lblAssetsTotal.Text = lblLiabilityTotal.Text
        'lblAssetsTotal.Text = dblAssetsTotal
        'lblLiabilityTotal.Text = dblLiabilityTotal


        CondenceDetailRecords()

    End Sub
#End Region

#Region " Fill Assets Data "
    Private Sub BindAssetsLedgerGroupWithAccouts()
        Dim strSql As String
        Dim OGetData As New Business.GetRecordSet
        Dim dtbAssetsData As New DataTable
        Dim intRowPosition As Integer
        Try

            strSql = "Select    1 As FixedCode, " & _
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
                     "                  Convert(Decimal(15, 2), ISNULL((SELECT  SUM((CASE WHEN stmLedger.NTType = 0 THEN Amount ELSE Amount * -1 END)) " & _
                     "                                                  FROM    stmLedger " & _
                     "                                                  Where   AccountCode = mstAccount.Code And YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "                                                               DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' AND   " & _
                     "                                                          CompanyCode = " & ObjInfoCtl.CompanyCode & "),0)) As LedgerAmount " & _
                     "          From    mstAccount " & _
                     "          ) AS A " & _
                     "WHERE A.LedgerAmount <> 0"

            dtbAssetsData = OGetData.OpenRecordSet(strSql)

            Dim drAssets() As DataRow = dtbAssetsData.Select("UnderGroupCode=" & AccountGroup.Assets)

            dgAssets.RowCount = 0
            dgAssets.Rows.Clear()
            For i As Integer = 0 To drAssets.Length - 1


                dgAssets.Rows.Add(1)
                intRowPosition = dgAssets.Rows.Count - 1
                dgAssets.Item(Const_Grid_Code, intRowPosition).Value = drAssets(i).Item("Code")
                dgAssets.Item(Const_Grid_UnderCode, intRowPosition).Value = drAssets(i).Item("UnderGroupCode")
                dgAssets.Item(Const_Grid_IsAccount, intRowPosition).Value = drAssets(i).Item("FixedCode")
                dgAssets.Item(Const_Grid_Name, intRowPosition).Value = drAssets(i).Item("Name")
                dgAssets.Item(Const_Grid_Amount, intRowPosition).Value = drAssets(i).Item("LedgerAmount")



                dtbPrintAssets.Rows.Add(drAssets(i).Item("Code"), _
                                        drAssets(i).Item("UnderGroupCode"), _
                                        drAssets(i).Item("FixedCode"), _
                                        drAssets(i).Item("Name"), _
                                        drAssets(i).Item("LedgerAmount") _
                                        )

                If drAssets(i).Item("FixedCode") = 1 Then
                    BindAssetsChildMenuGrid(drAssets(i).Item("Code"), dtbAssetsData)
                End If

            Next

            lblAssetsTotal.Text = Format(dblAssetsTotal, "#0.00")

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

                dgAssets.Rows.Add(1)
                intRowPosition = dgAssets.Rows.Count - 1
                dgAssets.Item(Const_Grid_Code, intRowPosition).Value = drMenu(i).Item("Code")
                dgAssets.Item(Const_Grid_UnderCode, intRowPosition).Value = drMenu(i).Item("UnderGroupCode")
                dgAssets.Item(Const_Grid_IsAccount, intRowPosition).Value = drMenu(i).Item("FixedCode")
                dgAssets.Item(Const_Grid_Name, intRowPosition).Value = strName



                dtbPrintAssets.Rows.Add(drMenu(i).Item("Code"), _
                                     drMenu(i).Item("UnderGroupCode"), _
                                     drMenu(i).Item("FixedCode"), _
                                     strName, _
                                     drMenu(i).Item("LedgerAmount") _
                                     )


                If drMenu(i).Item("FixedCode") = 0 Then
                    dgAssets.Item(Const_Grid_Amount, intRowPosition).Value = drMenu(i).Item("LedgerAmount")
                    dgAssets.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                    dgAssets.Rows(intRowPosition).DefaultCellStyle.Font = New Font(Me.Font, FontStyle.Regular)
                    dblAssetsTotal += drMenu(i).Item("LedgerAmount")

                Else
                    dgAssets.Item(Const_Grid_Amount, intRowPosition).Value = ""
                    dgAssets.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                End If

                If drMenu(i).Item("FixedCode") = 1 Then
                    BindAssetsChildMenuGrid(drMenu(i).Item("Code"), dtbPassAssetsData)
                End If

            Next


        End If

    End Sub

#End Region

#Region " Fill Liability Data "

    Private Sub BindLiabilityLedgerGroupWithAccouts()

        Dim strSql As String
        Dim OGetData As New Business.GetRecordSet
        Dim dtbLiabilityData As New DataTable
        Dim intRowPosition As Integer

        Try

            strSql = "Select    1 As FixedCode, " & _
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
                     "                                                               DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' AND   " & _
                     "                                                               CompanyCode = " & ObjInfoCtl.CompanyCode & "),0)),2) As LedgerAmount " & _
                     "          From    mstAccount " & _
                     "          ) AS A " & _
                     "WHERE A.LedgerAmount <> 0"


            dtbLiabilityData = OGetData.OpenRecordSet(strSql)

            Dim drLiability() As DataRow = dtbLiabilityData.Select("UnderGroupCode=" & AccountGroup.Liability)
            dgLiability.RowCount = 0
            dgLiability.Rows.Clear()
            For i As Integer = 0 To drLiability.Length - 1

                dgLiability.Rows.Add(1)
                intRowPosition = dgLiability.Rows.Count - 1
                dgLiability.Item(Const_Grid_Code, intRowPosition).Value = drLiability(i).Item("Code")
                dgLiability.Item(Const_Grid_UnderCode, intRowPosition).Value = drLiability(i).Item("UnderGroupCode")
                dgLiability.Item(Const_Grid_IsAccount, intRowPosition).Value = drLiability(i).Item("FixedCode")
                dgLiability.Item(Const_Grid_Name, intRowPosition).Value = drLiability(i).Item("Name")
                dgLiability.Item(Const_Grid_Amount, intRowPosition).Value = ""
                dgLiability.Item(Const_Grid_GroupAmount, intRowPosition).Value = drLiability(i).Item("LedgerAmount")

                dtbPrintLiability.Rows.Add(drLiability(i).Item("Code"), _
                                      drLiability(i).Item("UnderGroupCode"), _
                                      drLiability(i).Item("FixedCode"), _
                                      drLiability(i).Item("Name"), _
                                      drLiability(i).Item("LedgerAmount") _
                                      )

                If drLiability(i).Item("FixedCode") = 1 Then
                    BindLiabilityChildMenuGrid(drLiability(i).Item("Code"), dtbLiabilityData)
                End If

            Next

            lblLiabilityTotal.Text = Format(dblLiabilityTotal, "#0.00")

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

                dgLiability.Rows.Add(1)
                intRowPosition = dgLiability.Rows.Count - 1
                dgLiability.Item(Const_Grid_Code, intRowPosition).Value = drMenu(i).Item("Code")
                dgLiability.Item(Const_Grid_UnderCode, intRowPosition).Value = drMenu(i).Item("UnderGroupCode")
                dgLiability.Item(Const_Grid_IsAccount, intRowPosition).Value = drMenu(i).Item("FixedCode")
                dgLiability.Item(Const_Grid_Name, intRowPosition).Value = strName

                dtbPrintLiability.Rows.Add(drMenu(i).Item("Code"), _
                                    drMenu(i).Item("UnderGroupCode"), _
                                    drMenu(i).Item("FixedCode"), _
                                    strName, _
                                    drMenu(i).Item("LedgerAmount") _
                                    )

                If drMenu(i).Item("FixedCode") = 0 Then
                    dgLiability.Item(Const_Grid_Amount, intRowPosition).Value = drMenu(i).Item("LedgerAmount")
                    dgLiability.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                    dgLiability.Rows(intRowPosition).DefaultCellStyle.Font = New Font(Me.Font, FontStyle.Regular)
                    dblLiabilityTotal += drMenu(i).Item("LedgerAmount")
                Else
                    dgLiability.Item(Const_Grid_Amount, intRowPosition).Value = ""
                    dgLiability.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                End If

                If drMenu(i).Item("FixedCode") = 1 Then
                    BindLiabilityChildMenuGrid(drMenu(i).Item("Code"), dtbPassLiabilityData)
                End If


            Next


        End If
    End Sub

#End Region

#Region " Grid Key Up Event "


    Private Sub dgLiability_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgLiability.KeyUp
        If e.KeyCode = Keys.Right Then
            dgAssets.Focus()
        End If

        If e.KeyCode = Keys.D And e.Modifiers = Keys.Alt Then

            Call CondenceDetailRecords()

        End If
    End Sub



    Private Sub dgAssets_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgAssets.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True

            If dgAssets.Item(Const_Grid_IsAccount, dgAssets.CurrentRow.Index).Value = 0 Then
                Dim frm As New frmMonthlyView(dgAssets.Item(Const_Grid_Code, dgAssets.CurrentRow.Index).Value, CONST_ENTRYTYPE_LEGAL)
                frm.MdiParent = Me.ParentForm
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            End If

        End If

        If e.KeyCode = Keys.Left Then
            dgLiability.Focus()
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

            For intLoop As Integer = 0 To dgAssets.Rows.Count - 1
                If bolShowDetail Then
                    If dgAssets.Item(Const_Grid_IsAccount, intLoop).Value = 0 Then
                        dgAssets.Rows(intLoop).Visible = False
                    End If
                Else
                    dgAssets.Rows(intLoop).Visible = True
                End If
            Next

            For intLoop As Integer = 0 To dgLiability.Rows.Count - 1
                If bolShowDetail Then
                    If dgLiability.Item(Const_Grid_IsAccount, intLoop).Value = 0 Then
                        dgLiability.Rows(intLoop).Visible = False
                    End If
                Else
                    dgLiability.Rows(intLoop).Visible = True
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

        '*******ASSETS
        'Calcluate Total For Inner Loop
        For intLoop As Integer = 0 To dgAssets.Rows.Count - 1
            If dgAssets.Item(Const_Grid_IsAccount, intLoop).Value = 1 Then
                dblGroupTotal = 0
                For intInnerLoop As Integer = 0 To dgAssets.Rows.Count - 1
                    If (dgAssets.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgAssets.Item(Const_Grid_Code, intLoop).Value) And _
                        dgAssets.Item(Const_Grid_IsAccount, intInnerLoop).Value = 0 Then

                        dblGroupTotal += dgAssets.Item(Const_Grid_Amount, intInnerLoop).Value

                    End If
                Next
                dgAssets.Item(Const_Grid_GroupAmount, intLoop).Value = dblGroupTotal
                dtbPrintAssets.Rows(intLoop).Item(Const_Grid_Amount) = dblGroupTotal
            End If
        Next

        'Calulcate Total For Group
        For intLoop As Integer = 0 To dgAssets.Rows.Count - 1
            If dgAssets.Item(Const_Grid_IsAccount, intLoop).Value = 1 Then

                If Val(dgAssets.Item(Const_Grid_GroupAmount, intLoop).Value) = 0 Then
                    dblGroupTotal = 0
                    For intInnerLoop As Integer = 0 To dgAssets.Rows.Count - 1
                        If (dgAssets.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgAssets.Item(Const_Grid_Code, intLoop).Value) And _
                            dgAssets.Item(Const_Grid_IsAccount, intInnerLoop).Value = 1 Then

                            dblGroupTotal += Math.Round(CDbl(dgAssets.Item(Const_Grid_GroupAmount, intInnerLoop).Value), 2)

                        End If
                    Next
                    dgAssets.Item(Const_Grid_GroupAmount, intLoop).Value = Math.Round(dblGroupTotal, 2)
                    dtbPrintAssets.Rows(intLoop).Item(Const_Grid_Amount) = Math.Round(dblGroupTotal, 2)
                End If

            End If
        Next


        '*******LIABILITY
        'Calcluate Total For Inner Loop
        For intLoop As Integer = 0 To dgLiability.Rows.Count - 1
            If dgLiability.Item(Const_Grid_IsAccount, intLoop).Value = 1 Then
                dblGroupTotal = 0
                For intInnerLoop As Integer = 0 To dgLiability.Rows.Count - 1
                    If (dgLiability.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgLiability.Item(Const_Grid_Code, intLoop).Value) And _
                        dgLiability.Item(Const_Grid_IsAccount, intInnerLoop).Value = 0 Then

                        dblGroupTotal += dgLiability.Item(Const_Grid_Amount, intInnerLoop).Value

                    End If
                Next
                dgLiability.Item(Const_Grid_GroupAmount, intLoop).Value = dblGroupTotal
                dtbPrintLiability.Rows(intLoop).Item(Const_Grid_Amount) = dblGroupTotal
            End If
        Next

        'Calulcate Total For Group
        For intLoop As Integer = 0 To dgLiability.Rows.Count - 1
            If dgLiability.Item(Const_Grid_IsAccount, intLoop).Value = 1 Then

                If Val(dgLiability.Item(Const_Grid_GroupAmount, intLoop).Value) = 0 Then
                    dblGroupTotal = 0
                    For intInnerLoop As Integer = 0 To dgLiability.Rows.Count - 1
                        If (dgLiability.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgLiability.Item(Const_Grid_Code, intLoop).Value) And _
                            dgLiability.Item(Const_Grid_IsAccount, intInnerLoop).Value = 1 Then

                            dblGroupTotal += Math.Round(CDbl(dgLiability.Item(Const_Grid_GroupAmount, intInnerLoop).Value), 2)

                        End If
                    Next
                    dgLiability.Item(Const_Grid_GroupAmount, intLoop).Value = Math.Round(dblGroupTotal, 2)
                    dtbPrintLiability.Rows(intLoop).Item(Const_Grid_Amount) = Math.Round(dblGroupTotal, 2)
                End If

            End If
        Next

        dgAssets.Refresh()
        dgLiability.Refresh()

    End Sub
#End Region

#Region " Button Refresh Click "
    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click

        dblLiabilityTotal = 0
        dblAssetsTotal = 0

        dblOpeningBalanceDebit = 0
        dblOpeningBalanceCredit = 0

        dblcalExpenseTotal = 0
        dblcalIncomeTotal = 0

        Call BindLiabilityLedgerGroupWithAccouts()
        Call BindAssetsLedgerGroupWithAccouts()
        dgAssets.Rows(0).Selected = False

        Call CheckOpeningBalanceDifference()

        CalculateTotalOfGroup()

        Call CalculateProfitLoss()

        'If dblcalExpenseTotal > dblcalIncomeTotal Then
        'lblNetProfit.Text = Format(Math.Abs(Math.Abs(dblcalExpenseTotal) - Math.Abs(dblcalIncomeTotal)), "#0.00")
        lblNetProfit.Text = Format(0, "#0.00")
        lblNetLoss.Text = Format(0, "#0.00")
        'Else
        'lblNetLoss.Text = Format(Math.Abs(Math.Abs(dblcalIncomeTotal) - Math.Abs(dblcalExpenseTotal)), "#0.00")
        'lblNetProfit.Text = Format(0, "#0.00")
        'End If

        'lblAssetsTotal.Text = dblAssetsTotal + CDbl(lblNetLoss.Text)
        lblLiabilityTotal.Text = dblLiabilityTotal + CDbl(lblNetProfit.Text)

        lblAssetsTotal.Text = lblLiabilityTotal.Text
        CondenceDetailRecords()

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
                    'lblLiabilityOpeningBalanceDifferenc.Text = Format(dtbOpeningDifference.Rows(0)("Debit") - dtbOpeningDifference.Rows(0)("Credit"), "#0.00")
                    lblAssetsOpeningBalanceDifferenc.Text = Format(0, "#0.00")
                    lblLiabilityOpeningBalanceDifferenc.Text = Format(0, "#0.00")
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

#Region " Profit & Loss Calculation "

#End Region
    Private Sub CalculateProfitLoss()
        Try
            Call BindExpenseLedgerGroupWithAccouts()
            Call BindIncomeLedgerGroupWithAccouts()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    

    Private Sub BindExpenseLedgerGroupWithAccouts()

        Dim strSql As String
        Dim OGetData As New Business.GetRecordSet
        Dim dtbExpenseData As New DataTable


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
                     "                                                               DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' AND   " & _
                     "                                                               YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "                                                               CompanyCode = " & ObjInfoCtl.CompanyCode & "),0)),2) As LedgerAmount " & _
                     "          From    mstAccount " & _
                     "          ) AS A " & _
                     "WHERE A.LedgerAmount <> 0 ) As FinalGroup Order By FinalGroup.FixedCode DESC, FinalGroup.Name DESC"

            dtbExpenseData = OGetData.OpenRecordSet(strSql)

            Dim drExpense() As DataRow = dtbExpenseData.Select("UnderGroupCode = " & AccountGroup.Expenses & " OR (UnderGroupCode = 0 And Code = 0)", "Name Desc")

            For i As Integer = 0 To drExpense.Length - 1
                If drExpense(i).Item("FixedCode") = 1 And drExpense(i).Item("Code") <> 0 Then
                    BindExpenseChildMenuGrid(drExpense(i).Item("Code"), dtbExpenseData)
                End If
            Next


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BindExpenseChildMenuGrid(ByVal fkMenuId As Integer, ByVal dtbPassLiabilityData As DataTable)
        Dim drMenu() As DataRow = dtbPassLiabilityData.Select("UnderGroupCode=" & fkMenuId)


        If drMenu.Length > 0 Then

            For i As Integer = 0 To drMenu.Length - 1

                If drMenu(i).Item("FixedCode") = 0 Then
                    dblcalExpenseTotal += drMenu(i).Item("LedgerAmount")
                End If

                If drMenu(i).Item("FixedCode") = 1 Then
                    BindExpenseChildMenuGrid(drMenu(i).Item("Code"), dtbPassLiabilityData)
                End If

            Next
        End If
    End Sub

#Region " Fill Income Data "

    Private Sub BindIncomeLedgerGroupWithAccouts()
        Dim strSql As String
        Dim OGetData As New Business.GetRecordSet
        Dim dtbIncomeData As New DataTable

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
                     "                                                               DocumentDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' AND '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' AND   " & _
                     "                                                          CompanyCode = " & ObjInfoCtl.CompanyCode & "),0)) As LedgerAmount " & _
                     "          From    mstAccount " & _
                     "          ) AS A " & _
                     "WHERE A.LedgerAmount <> 0 ) As FinalGroup Order By FinalGroup.FixedCode DESC, FinalGroup.Name DESC"

            dtbIncomeData = OGetData.OpenRecordSet(strSql)

            Dim drIncome() As DataRow = dtbIncomeData.Select("UnderGroupCode = " & AccountGroup.Income & " OR (UnderGroupCode = 0 And Code = 0)", "Name DESC")
            
            For i As Integer = 0 To drIncome.Length - 1


                If drIncome(i).Item("FixedCode") = 1 And drIncome(i).Item("Code") <> 0 Then
                    BindIncomeChildMenuGrid(drIncome(i).Item("Code"), dtbIncomeData)
                End If

            Next


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BindIncomeChildMenuGrid(ByVal fkMenuId As Integer, ByVal dtbPassAssetsData As DataTable)

        Dim drMenu() As DataRow = dtbPassAssetsData.Select("UnderGroupCode=" & fkMenuId)


        If drMenu.Length > 0 Then

            For i As Integer = 0 To drMenu.Length - 1


                If drMenu(i).Item("FixedCode") = 0 Then
                    dblcalIncomeTotal += drMenu(i).Item("LedgerAmount")
                End If

                If drMenu(i).Item("FixedCode") = 1 Then
                    BindIncomeChildMenuGrid(drMenu(i).Item("Code"), dtbPassAssetsData)
                End If

            Next

        End If

    End Sub

#End Region

    Private Sub btnPeriod_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPeriod.Click
        grpPeriod.Visible = True
        grpPeriod.BringToFront()

        dtpFromDate.Focus()
    End Sub

    Private Sub btnPeriodDone_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPeriodDone.Click
        Try

        
            grpPeriod.Visible = False
            grpPeriod.SendToBack()

            dblLiabilityTotal = 0
            dblAssetsTotal = 0

            dblOpeningBalanceDebit = 0
            dblOpeningBalanceCredit = 0

            dblcalExpenseTotal = 0
            dblcalIncomeTotal = 0


            Call BindLiabilityLedgerGroupWithAccouts()
            Call BindAssetsLedgerGroupWithAccouts()
            dgAssets.Rows(0).Selected = False

            Call CheckOpeningBalanceDifference()

            CalculateTotalOfGroup()

            Call CalculateProfitLoss()

            If dblcalExpenseTotal > dblcalIncomeTotal Then
                lblNetProfit.Text = Format(Math.Abs(Math.Abs(dblcalExpenseTotal) - Math.Abs(dblcalIncomeTotal)), "#0.00")
                lblNetLoss.Text = Format(0, "#0.00")
            Else
                lblNetLoss.Text = Format(Math.Abs(Math.Abs(dblcalIncomeTotal) - Math.Abs(dblcalExpenseTotal)), "#0.00")
                lblNetProfit.Text = Format(0, "#0.00")
            End If

            lblAssetsTotal.Text = dblAssetsTotal + CDbl(lblNetLoss.Text)
            lblLiabilityTotal.Text = dblLiabilityTotal + CDbl(lblNetProfit.Text)
            bolShowDetail = False
            CondenceDetailRecords()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub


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

            dblPrintNetLoss = lblNetLoss.Text
            dblPrintNetProfit = lblNetProfit.Text

            dblPrintAssetsTotal = lblAssetsTotal.Text
            dblPrintLiabilityTotal = lblLiabilityTotal.Text

            Dim ShowViewer As New frmReportViewer

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_FINAL_REPORT_BALANCE_SHEET.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_FINAL_REPORT_BALANCE_SHEET.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_FINAL_REPORT_BALANCE_SHEET.rdlc"
            End If


            Dim p As ReportParameter() = New ReportParameter(8) {}

            p(0) = New ReportParameter("ReportName", "Balance Sheet Statement " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To  " & Format(dtpToDate.Value, "dd-MM-yyyy"))
            p(1) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
            p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To Date : " & Format(dtpToDate.Value, "dd-MM-yyyy"))


            p(3) = New ReportParameter("PrintOpeningLiabilityTotal", dblPrintOpeningLiabilityTotal)
            p(4) = New ReportParameter("PrintOpeningAssetsTotal", dblPrintOpeningAssetsTotal)
            p(5) = New ReportParameter("PrintNetLoss", dblPrintNetLoss)
            p(6) = New ReportParameter("PrintNetProfit", dblPrintNetProfit)
            p(7) = New ReportParameter("PrintAssetsTotal", dblPrintAssetsTotal)
            p(8) = New ReportParameter("PrintLiabilityTotal", dblPrintLiabilityTotal)


            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_BALANCE_SHEET_ASSETS", dtbPrintAssets))
            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_BALANCE_SHEET_LIABILITY", dtbPrintLiability))

            ShowViewer.RViewer.LocalReport.SetParameters(p)

            ShowViewer.Show()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

   

    
End Class

