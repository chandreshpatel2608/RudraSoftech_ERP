#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmCashAndBankBook
    Inherits frmParent


#Region " Constants And Variables "
    Dim bolShowDetail As Boolean = False
    Dim dblGrandTotal As Double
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
        Call BindCashBankAccouts()
        dgCashBank.Rows(0).Selected = False
        CalculateTotalOfGroup()
        dtpFromDate.Text = ObjInfoCtl.datYearStartDate
        dtpToDate.Text = ObjInfoCtl.datYearEndDate
    End Sub
#End Region

#Region " Fill Assets Data "

    Private Sub BindCashBankAccouts()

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
                     "WHERE     mstAccountGroup.Code IN (" & AccountGroup.Cash_In_Hand & "," & AccountGroup.Bank_Accounts & ") " & _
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
                     "                                                          CompanyCode = " & ObjInfoCtl.CompanyCode & "),0)) As LedgerAmount " & _
                     "          From    mstAccount " & _
                     "          WHERE   mstAccount.ScheduleCode IN (" & AccountGroup.Cash_In_Hand & "," & AccountGroup.Bank_Accounts & ") " & _
                     "          ) AS A " & _
                     "WHERE A.LedgerAmount <> 0"

            dtbAssetsData = OGetData.OpenRecordSet(strSql)

            Dim drAssets() As DataRow = dtbAssetsData.Select("FixedCode=1")

            For i As Integer = 0 To drAssets.Length - 1

                dgCashBank.Rows.Add(1)

                intRowPosition = dgCashBank.Rows.Count - 1
                dgCashBank.Item(Const_Grid_Code, intRowPosition).Value = drAssets(i).Item("Code")
                dgCashBank.Item(Const_Grid_UnderCode, intRowPosition).Value = drAssets(i).Item("UnderGroupCode")
                dgCashBank.Item(Const_Grid_IsAccount, intRowPosition).Value = drAssets(i).Item("FixedCode")
                dgCashBank.Item(Const_Grid_Name, intRowPosition).Value = drAssets(i).Item("Name")
                dgCashBank.Item(Const_Grid_Amount, intRowPosition).Value = ""
                dgCashBank.Item(Const_Grid_GroupAmount, intRowPosition).Value = drAssets(i).Item("LedgerAmount")

                If drAssets(i).Item("FixedCode") = 1 Then
                    BindAssetsChildMenuGrid(drAssets(i).Item("Code"), dtbAssetsData)
                End If

            Next

            dgSummary.Columns(Const_Grid_GroupAmount).HeaderText = Format(dblGrandTotal, "#0.00")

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

                dgCashBank.Rows.Add(1)
                intRowPosition = dgCashBank.Rows.Count - 1
                dgCashBank.Item(Const_Grid_Code, intRowPosition).Value = drMenu(i).Item("Code")
                dgCashBank.Item(Const_Grid_UnderCode, intRowPosition).Value = drMenu(i).Item("UnderGroupCode")
                dgCashBank.Item(Const_Grid_IsAccount, intRowPosition).Value = drMenu(i).Item("FixedCode")
                dgCashBank.Item(Const_Grid_Name, intRowPosition).Value = strName

                If drMenu(i).Item("FixedCode") = 0 Then
                    dgCashBank.Item(Const_Grid_Amount, intRowPosition).Value = drMenu(i).Item("LedgerAmount")
                    dgCashBank.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                    dgCashBank.Rows(intRowPosition).DefaultCellStyle.Font = New Font(Me.Font, FontStyle.Regular)
                    dblGrandTotal += drMenu(i).Item("LedgerAmount")
                Else
                    dgCashBank.Item(Const_Grid_Amount, intRowPosition).Value = ""
                    dgCashBank.Item(Const_Grid_GroupAmount, intRowPosition).Value = ""
                End If

                If drMenu(i).Item("FixedCode") = 0 Then
                    dgCashBank.Rows(dgCashBank.Rows.Count - 1).Visible = False
                End If

                If drMenu(i).Item("FixedCode") = 1 Then
                    BindAssetsChildMenuGrid(drMenu(i).Item("Code"), dtbPassAssetsData)
                End If

            Next


        End If

    End Sub

#End Region

#Region " Grid Key Up Event "

    Private Sub dgCashBank_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgCashBank.KeyUp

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

            For intLoop As Integer = 0 To dgCashBank.Rows.Count - 1
                If bolShowDetail Then
                    If dgCashBank.Item(Const_Grid_IsAccount, intLoop).Value = 0 Then
                        dgCashBank.Rows(intLoop).Visible = False
                    End If
                Else
                    dgCashBank.Rows(intLoop).Visible = True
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
        For intLoop As Integer = 0 To dgCashBank.Rows.Count - 1
            If dgCashBank.Item(Const_Grid_IsAccount, intLoop).Value = 1 Then
                dblGroupTotal = 0
                For intInnerLoop As Integer = 0 To dgCashBank.Rows.Count - 1
                    If (dgCashBank.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgCashBank.Item(Const_Grid_Code, intLoop).Value) And _
                        dgCashBank.Item(Const_Grid_IsAccount, intInnerLoop).Value = 0 Then

                        dblGroupTotal += dgCashBank.Item(Const_Grid_Amount, intInnerLoop).Value

                    End If
                Next
                dgCashBank.Item(Const_Grid_GroupAmount, intLoop).Value = dblGroupTotal
            End If
        Next

        'Calulcate Total For Group
        For intLoop As Integer = 0 To dgCashBank.Rows.Count - 1
            If dgCashBank.Item(Const_Grid_IsAccount, intLoop).Value = 1 Then

                If Val(dgCashBank.Item(Const_Grid_GroupAmount, intLoop).Value) = 0 Then
                    dblGroupTotal = 0
                    For intInnerLoop As Integer = 0 To dgCashBank.Rows.Count - 1
                        If (dgCashBank.Item(Const_Grid_UnderCode, intInnerLoop).Value = dgCashBank.Item(Const_Grid_Code, intLoop).Value) And _
                            dgCashBank.Item(Const_Grid_IsAccount, intInnerLoop).Value = 1 Then

                            dblGroupTotal += Math.Round(CDbl(dgCashBank.Item(Const_Grid_GroupAmount, intInnerLoop).Value), 2)

                        End If
                    Next
                    dgCashBank.Item(Const_Grid_GroupAmount, intLoop).Value = Math.Round(dblGroupTotal, 2)
                End If

            End If
        Next

        dgCashBank.Refresh()


    End Sub
#End Region



End Class