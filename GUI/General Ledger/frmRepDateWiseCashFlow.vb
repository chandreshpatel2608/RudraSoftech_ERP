#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region


Public Class frmRepDateWiseCashFlow
    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCashData As New Business.CashMaster
    Dim oCashEnt As New Entities.CashMaster
    Dim dtbCash As New DataTable

    Dim dtbDateWiseData As DataTable

    Dim btyEntryType As Byte

    Dim bolFormLoad As Boolean = True

#End Region

#Region " Constant For Ledger Detail Grid "

    Private Const Const_LedgerDetail_Date As Byte = 0
    Private Const Const_LedgerDetail_Balance As Byte = 1
    Private Const Const_LedgerDetail_DRCR As Byte = 2

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try


            dtbCash = oCashData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControl()

            Call FillAccountLedgerData(txtCashAc.Tag)
            bolFormLoad = False
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 1 And ObjInfoCtl.IsSensorActivated = True) Or _
           (e.KeyCode = Keys.F12 And ObjInfoCtl.SensorDetection = 0) Then

            Call SetEntryType(CONST_ENTRYTYPE_ILLEGAL)
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
        End If

    End Sub
#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.pnlHeader.BackColor = Drawing.Color.LightGray
            Me.pnlTransactionDetail.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlHeader.BackColor = Drawing.Color.RosyBrown
            Me.pnlTransactionDetail.BackColor = Drawing.Color.RosyBrown


            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = ObjInfoCtl.datYearEndDate

            .txtCashAc.Tag = dtbCash.Rows(0)("CashCode")
            .txtCashAc.Text = dtbCash.Rows(0)("CashName")

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)


        End With
    End Sub

#End Region

#Region " Fill Account Ledger Data "
    Private Sub FillAccountLedgerData(ByVal intPassCode As Integer)

        Dim strSql As String
        Dim oGetRecordSet As New Business.GetRecordSet

        Try

            strSql = "Select    mstYearDetail.YearDate, " & _
                     "          ISNULL((Select SUM((CASE WHEN Nttype = 0 THEN Amount ELSE Amount *- 1 END)) " & _
                     "                  FROM   stmLedger " & _
                     "                  WHERE   AccountCode = " & txtCashAc.Tag & " And " & _
                     "                          YearCode = mstYearDetail.YearCode And " & _
                     "                          CompanyCode = " & ObjInfoCtl.CompanyCode & " And " & _
                     "                          DocumentDate <= mstYearDetail.YearDate),0) As Balance " & _
                     "FROM      mstYearDetail " & _
                     "WHERE     mstYearDetail.YearCode = " & ObjInfoCtl.YearCode & " " & _
                     "          AND mstYearDetail.YearDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

            If cmbFilter.SelectedIndex = 1 Then

                strSql = strSql & " AND ISNULL((Select SUM((CASE WHEN Nttype = 0 THEN Amount ELSE Amount *- 1 END)) " & _
                                  "                  FROM   stmLedger " & _
                                  "                  WHERE   AccountCode = " & txtCashAc.Tag & " And " & _
                                  "                          YearCode = mstYearDetail.YearCode And " & _
                                  "                          CompanyCode = " & ObjInfoCtl.CompanyCode & " And " & _
                                  "                          DocumentDate <= mstYearDetail.YearDate),0) > 0 "

            ElseIf cmbFilter.SelectedIndex = 2 Then

                strSql = strSql & " AND ISNULL((Select SUM((CASE WHEN Nttype = 0 THEN Amount ELSE Amount *- 1 END)) " & _
                                  "                  FROM   stmLedger " & _
                                  "                  WHERE   AccountCode = " & txtCashAc.Tag & " And " & _
                                  "                          YearCode = mstYearDetail.YearCode And " & _
                                  "                          CompanyCode = " & ObjInfoCtl.CompanyCode & " And " & _
                                  "                          DocumentDate <= mstYearDetail.YearDate),0) < 0 "

            End If

            strSql = strSql & " ORDER BY  mstYearDetail.YearDate"

            dtbDateWiseData = oGetRecordSet.OpenRecordSet(strSql)

            If dtbDateWiseData.Rows.Count > 0 Then

                dgCashFlow.RowCount = 0
                dgCashFlow.Rows.Clear()

                dgCashFlow.Rows.Add(dtbDateWiseData.Rows.Count)

                For intLoop As Integer = 0 To dtbDateWiseData.Rows.Count - 1

                    dgCashFlow.Item(Const_LedgerDetail_Date, intLoop).Value = dtbDateWiseData.Rows(intLoop)("YearDate")
                    dgCashFlow.Item(Const_LedgerDetail_Balance, intLoop).Value = Math.Abs(dtbDateWiseData.Rows(intLoop)("Balance"))
                    dgCashFlow.Item(Const_LedgerDetail_DRCR, intLoop).Value = IIf(CDbl(dtbDateWiseData.Rows(intLoop)("Balance")) < 0, "Cr.", "Dr.")

                    dgCashFlow.Rows(intLoop).Selected = False

                Next

            Else
                dgCashFlow.RowCount = 0
                dgCashFlow.Rows.Clear()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region
#Region " Help Button Click "


    Private Sub btnCashHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCashHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        
        SearchControl.dtTable = dtbCash
        SearchControl.HelpField = "CashName"

        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Cash Help"

    End Sub

#End Region

#Region " Search Double Click "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        
        txtCashAc.Tag = r(0)
        txtCashAc.Text = r(1)

        Call FillAccountLedgerData(txtCashAc.Tag)

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

    Private Sub dtpFromDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpFromDate.Validated
        If Not bolFormLoad Then
            Call FillAccountLedgerData(txtCashAc.Tag)
        End If
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpToDate.Validated
        If Not bolFormLoad Then
            Call FillAccountLedgerData(txtCashAc.Tag)
        End If
    End Sub


    Private Sub cmbFilter_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbFilter.SelectedIndexChanged
        Call FillAccountLedgerData(txtCashAc.Tag)
    End Sub
End Class