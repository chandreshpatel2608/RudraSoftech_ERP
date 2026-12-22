#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms

#End Region



Public Class frmFinalReportTrialBalance
    Inherits frmParent

#Region " Constants And Variables "
    Dim bolShowDetail As Boolean = False

    Dim dblTotalCreditAmount As Double
    Dim dblTotalDebitAmount As Double

    Dim dtbTrialBalanceData As New DataTable

    Dim dblOpeningBalanceDebit As Double
    Dim dblOpeningBalanceCredit As Double

#End Region

#Region " Constant For Trial Balance Grid "

    Private Const Const_Grid_Code As Byte = 0
    Private Const Const_Grid_UnderCode As Byte = 1
    Private Const Const_Grid_IsAccount As Byte = 2
    Private Const Const_Grid_Name As Byte = 3
    Private Const Const_Grid_DebitAmount As Byte = 4
    Private Const Const_Grid_CreditAmount As Byte = 5


#End Region

#Region " Form Load Event "
    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        lblHeading.Text = "Trial Balance For " & ObjInfoCtl.strCompanyName & " Period : " & Format(ObjInfoCtl.datYearStartDate, "dd-MMM-yy") & " To " & Format(ObjInfoCtl.datYearEndDate, "dd-MMM-yy")

        Call BindTrialBalanceData()

        dgTrialBalance.Rows(0).Selected = False
        CheckOpeningBalanceDifference()

        'CalculateTotalOfGroup()
        CondenceDetailRecords()

        dblTotalDebitAmount = (From p As DataRow In dtbTrialBalanceData.Rows _
                                           Select CType(p("DebitAmount"), Double)).Sum()

        dblTotalCreditAmount = (From p As DataRow In dtbTrialBalanceData.Rows _
                                           Select CType(p("CreditAmount"), Double)).Sum()

        dgSummary.Columns(Const_Grid_DebitAmount).HeaderText = Format(dblTotalDebitAmount + dblOpeningBalanceDebit, "#0.00")
        dgSummary.Columns(Const_Grid_CreditAmount).HeaderText = Format(dblTotalCreditAmount + dblOpeningBalanceCredit, "#0.00")


    End Sub
#End Region

#Region " Fill Assets Data "
    Private Sub BindTrialBalanceData()
        Dim strSql As String
        Dim OGetData As New Business.GetRecordSet

        Dim intRowPosition As Integer
        Try

            strSql = "Select    1 As FixedCode, " & _
                     "          mstAccountGroup.Code, " & _
                     "          mstAccountGroup.UnderGroupCode, " & _
                     "          LTRIM(RTRIM(mstAccountGroup.Name))  as Name, " & _
                     "          0 As DebitAmount, " & _
                     "          0 As CreditAmount " & _
                     "FROM      mstAccountGroup " & _
                     "UNION ALL " & _
                     "SELECT    A.FixedCode, " & _
                     "          A.Code, " & _
                     "          A.UnderGroupCode, " & _
                     "          A.Name, " & _
                     "          (CASE WHEN Round(A.LedgerAmount,2) < 0 THEN ABS(Round(A.LedgerAmount,2)) ELSE 0 END)  As DebitAmount, " & _
                     "          (CASE WHEN Round(A.LedgerAmount,2) > 0 THEN ABS(Round(A.LedgerAmount,2)) ELSE 0 END)  As CreditAmount " & _
                     "FROM      " & _
                     "          (Select 0 As FixedCode, " & _
                     "                  mstAccount.code, " & _
                     "                  mstAccount.ScheduleCode As UnderGroupCode, " & _
                     "                  LTRIM(RTRIM(mstAccount.Name)) As Name, " & _
                     "                  Convert(Decimal(15, 2), ISNULL((SELECT  SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount*-1 END)) " & _
                     "                                                  FROM    stmLedger " & _
                     "                                                  Where   AccountCode = mstAccount.Code And YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "                                                          CompanyCode = " & ObjInfoCtl.CompanyCode & "),0)) As LedgerAmount " & _
                     "          From    mstAccount " & _
                     "          ) AS A " & _
                     "WHERE A.LedgerAmount <> 0 "


            dtbTrialBalanceData = OGetData.OpenRecordSet(strSql)

            Dim drTrialBalance() As DataRow = dtbTrialBalanceData.Select(" 1 = 1 ")

            For i As Integer = 0 To drTrialBalance.Length - 1

                If drTrialBalance(i).Item("FixedCode") = 1 Then

                    dgTrialBalance.Rows.Add(1)
                    intRowPosition = dgTrialBalance.Rows.Count - 1
                    dgTrialBalance.Item(Const_Grid_Code, intRowPosition).Value = drTrialBalance(i).Item("Code")
                    dgTrialBalance.Item(Const_Grid_UnderCode, intRowPosition).Value = drTrialBalance(i).Item("UnderGroupCode")
                    dgTrialBalance.Item(Const_Grid_IsAccount, intRowPosition).Value = drTrialBalance(i).Item("FixedCode")
                    dgTrialBalance.Item(Const_Grid_Name, intRowPosition).Value = drTrialBalance(i).Item("Name")
                    dgTrialBalance.Item(Const_Grid_DebitAmount, intRowPosition).Value = ""
                    dgTrialBalance.Item(Const_Grid_CreditAmount, intRowPosition).Value = ""

                    If drTrialBalance(i).Item("FixedCode") = 1 Then
                        BindAssetsChildMenuGrid(drTrialBalance(i).Item("Code"), dtbTrialBalanceData)
                    End If

                End If
            Next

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

                dgTrialBalance.Rows.Add(1)
                intRowPosition = dgTrialBalance.Rows.Count - 1
                dgTrialBalance.Item(Const_Grid_Code, intRowPosition).Value = drMenu(i).Item("Code")
                dgTrialBalance.Item(Const_Grid_UnderCode, intRowPosition).Value = drMenu(i).Item("UnderGroupCode")
                dgTrialBalance.Item(Const_Grid_IsAccount, intRowPosition).Value = drMenu(i).Item("FixedCode")
                dgTrialBalance.Item(Const_Grid_Name, intRowPosition).Value = strName

                If drMenu(i).Item("FixedCode") = 0 Then
                    dgTrialBalance.Item(Const_Grid_DebitAmount, intRowPosition).Value = IIf(CDbl(drMenu(i).Item("DebitAmount")) = 0, "", drMenu(i).Item("DebitAmount"))
                    dgTrialBalance.Item(Const_Grid_CreditAmount, intRowPosition).Value = IIf(CDbl(drMenu(i).Item("CreditAmount")) = 0, "", drMenu(i).Item("CreditAmount"))
                    dgTrialBalance.Rows(intRowPosition).DefaultCellStyle.Font = New Font(Me.Font, FontStyle.Regular)

                Else
                    dgTrialBalance.Item(Const_Grid_DebitAmount, intRowPosition).Value = ""
                    dgTrialBalance.Item(Const_Grid_CreditAmount, intRowPosition).Value = ""

                End If

                If drMenu(i).Item("FixedCode") = 1 Then
                    BindAssetsChildMenuGrid(drMenu(i).Item("Code"), dtbPassAssetsData)
                End If

            Next


        End If

    End Sub

#End Region

#Region " Condence And Detail Report "


    Private Sub CondenceDetailRecords()
        Try
            'If bolShowDetail Then
            '    btnDetailCondence.Text = "&Detail Show"
            'Else
            '    btnDetailCondence.Text = "&Detail Hide"
            'End If

            For intLoop As Integer = 0 To dgTrialBalance.Rows.Count - 1
                If bolShowDetail Then
                    If dgTrialBalance.Item(Const_Grid_IsAccount, intLoop).Value = 0 Then
                        dgTrialBalance.Rows(intLoop).Visible = False
                    End If
                Else
                    dgTrialBalance.Rows(intLoop).Visible = True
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

    'Private Sub btnDetailCondence_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailCondence.Click
    '    Call CondenceDetailRecords()
    'End Sub

#End Region

#Region " Calculate Total Of Group "
    Private Sub CalculateTotalOfGroup()
        Dim dblDebitTotal As Double
        Dim dblCreditTotal As Double

        For intLoop As Integer = 0 To dgTrialBalance.Rows.Count - 1
            If dgTrialBalance.Item(Const_Grid_IsAccount, intLoop).Value = 1 Then

                dblDebitTotal = 0
                dblCreditTotal = 0

                For intInnerLoop As Integer = 0 To dgTrialBalance.Rows.Count - 1

                    If (dgTrialBalance.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgTrialBalance.Item(Const_Grid_Code, intLoop).Value) And _
                        dgTrialBalance.Item(Const_Grid_IsAccount, intInnerLoop).Value = 0 Then

                        dblDebitTotal += Val(dgTrialBalance.Item(Const_Grid_DebitAmount, intInnerLoop).Value)
                        dblCreditTotal += Val(dgTrialBalance.Item(Const_Grid_CreditAmount, intInnerLoop).Value)

                    End If
                Next

                If Math.Abs(dblDebitTotal) > Math.Abs(dblCreditTotal) Then
                    dgTrialBalance.Item(Const_Grid_DebitAmount, intLoop).Value = Math.Abs(dblDebitTotal) - Math.Abs(dblCreditTotal)
                Else
                    dgTrialBalance.Item(Const_Grid_CreditAmount, intLoop).Value = Math.Abs(dblCreditTotal) - Math.Abs(dblDebitTotal)
                End If

            End If
        Next

        dgTrialBalance.Refresh()

    End Sub
#End Region

#Region " Check Opening Balance Difference "
    Private Sub CheckOpeningBalanceDifference()

        Dim dtbOpeningDifference As New DataTable
        Dim OLedgerData As New Business.Ledger

        Try

            dtbOpeningDifference = OLedgerData.GetOpeningBalanceDifference(ObjInfoCtl.CompanyCode, ObjInfoCtl.YearCode)
            If IsDBNull(dtbOpeningDifference.Rows(0)("Credit")) Then
                Exit Sub
            End If
            If dtbOpeningDifference.Rows(0)("Debit") <> dtbOpeningDifference.Rows(0)("Credit") Then
                If dtbOpeningDifference.Rows(0)("Debit") > dtbOpeningDifference.Rows(0)("Credit") Then
                    dgOpeningBalanceDifference.Columns(Const_Grid_CreditAmount).HeaderText = Format(dtbOpeningDifference.Rows(0)("Debit") - dtbOpeningDifference.Rows(0)("Credit"), "#0.00")
                    dgOpeningBalanceDifference.Columns(Const_Grid_DebitAmount).HeaderText = Format(0, "#0.00")
                Else
                    dgOpeningBalanceDifference.Columns(Const_Grid_DebitAmount).HeaderText = Format(dtbOpeningDifference.Rows(0)("Credit") - dtbOpeningDifference.Rows(0)("Debit"), "#0.00")
                    dgOpeningBalanceDifference.Columns(Const_Grid_CreditAmount).HeaderText = Format(0, "#0.00")
                End If
            Else
                dgOpeningBalanceDifference.Columns(Const_Grid_CreditAmount).HeaderText = Format(0, "#0.00")
                dgOpeningBalanceDifference.Columns(Const_Grid_DebitAmount).HeaderText = Format(0, "#0.00")
            End If


            dblOpeningBalanceDebit = CDbl(dgOpeningBalanceDifference.Columns(Const_Grid_DebitAmount).HeaderText)
            dblOpeningBalanceCredit = CDbl(dgOpeningBalanceDifference.Columns(Const_Grid_CreditAmount).HeaderText)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim p As ReportParameter() = New ReportParameter(1) {}
        Dim ShowViewer As New frmReportViewer
        Dim dtb As New DataTable
        Dim str As String
        Dim OGetData As New Business.GetRecordSet
        str = " Select FinalSource.AccountCode, FinalSource.AccountName, (CASE WHEN FinalSource.LedgerAmount < 0 " & _
                " THEN ABS(FinalSource.LedgerAmount) ELSE 0 END) As DebitAmount, (CASE WHEN FinalSource.LedgerAmount > 0 " & _
                " THEN FinalSource.LedgerAmount ELSE 0 END) As CreditAmount FROM (   Select stmLedger.AccountCode As AccountCode,       " & _
                " ISNULL(mstAccount.Name,'') As AccountName,     " & _
                " Round(SUM((case when NTType = 1 then Amount else Amount * - 1 end)),2) As LedgerAmount FROM    " & _
                " stmLedger        LEFT JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code  " & _
                " Where  stmLedger.YearCode = " & ObjInfoCtl.YearCode & " AND   stmLedger.CompanyCode = " & ObjInfoCtl.CompanyCode & "  And  stmLedger.DocumentDate Between '" & Format(ObjInfoCtl.datYearStartDate, "MM/dd/yyyy") & "' AND '" & Format(ObjInfoCtl.datYearEndDate, "MM/dd/yyyy") & "'" & _
                " Group By stmLedger.AccountCode , mstAccount.Name Having Round(SUM((case when NTType = 1 then Amount else Amount * - 1 end)),2) <> 0 ) As FinalSource "

        dtb = OGetData.OpenRecordSet(str)
        ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_FINAL_REPORT_TRIAL_BALANCE.rdlc"

        p(0) = New ReportParameter("ReportName", "Trial Balance Statement " & Format(ObjInfoCtl.datYearStartDate, "dd-MM-yyyy") & " To " & Format(ObjInfoCtl.datYearEndDate, "dd-MM-yyyy"))
        p(1) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
        ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_TRIAL_BALANCE", dtb))

        ShowViewer.RViewer.LocalReport.SetParameters(p)

        ShowViewer.Show()
    End Sub

End Class