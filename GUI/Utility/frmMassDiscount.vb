#Region " Imports "

Imports Business

#End Region

Public Class frmMassDiscount

    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oGetRecordSet As New Business.GetRecordSet
    Dim strSql As String
    Dim dtbSalesData As DataTable

    Dim dtbAccountData As DataTable
    Dim dblTotalSales As Double
    Dim dblAfterDiscountSales As Double
    Dim bolFormload As Boolean = False
#End Region

#Region " Constant For Sales Grid "
    Private Const Const_Sales_Code As Byte = 0
    Private Const Const_Sales_DocumentDate As Byte = 1
    Private Const Const_Sales_DocumentNo As Byte = 2
    Private Const Const_Sales_CustomerName As Byte = 3
    Private Const Const_Sales_GrossAmount As Byte = 4
    Private Const Const_Sales_DiscountPercentage As Byte = 5
    Private Const Const_Sales_DiscountAmount As Byte = 6
    Private Const Const_Sales_NetAmount As Byte = 7
    Private Const Const_Sales_Check As Byte = 8
#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Call ResetControls()
            Call LoadDataInGrid()
            bolFormload = True
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Reset Control "
    Private Sub ResetControls()

        txtDiscountPercentage.Text = Format(0, "#0.00")
        cmbMonth.SelectedIndex = Month(Today.Date)
        txtDiscountPercentage.Focus()
        txtDiscountPercentage.SelectAll()
        cmbSalesType.SelectedIndex = 0
    End Sub
#End Region

#Region " Process Button Click "

    Private Sub LoadDataInGrid()

        Dim intLoop As Integer
        dblTotalSales = 0

        Try

            strSql = "SELECT    tranSalesHeader.Code, " & _
                     "          tranSalesHeader.DocumentDate, " & _
                     "          tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                     "          tranSalesHeader.CustomerName As AccountName, " & _
                     "          tranSalesHeader.GrossAmount,  " & _
                     "          tranSalesHeader.DiscountPercentage,  " & _
                     "          tranSalesHeader.DiscountAmount, " & _
                     "          tranSalesHeader.NetAmount, " & _
                     "          1 As Selected " & _
                     "FROM      tranSalesHeader " & _
                     "WHERE     tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & _
                     "          AND Month(tranSalesHeader.DocumentDate) = " & cmbMonth.SelectedIndex & " " & _
                     "          AND tranSalesHeader.OutStandingAmount = 0  "
            '"          AND tranSalesHeader.ReceivedAmountCard = 0 " & _
            '"          AND tranSalesHeader.ReceivedAmount > 0 " & _
            If cmbSalesType.SelectedIndex = 0 Then
                strSql = strSql & " AND tranSalesHeader.ReceivedAmountCard = 0 " & _
                                  " AND tranSalesHeader.ReceivedAmount > 0 "
            Else
                strSql = strSql & " AND tranSalesHeader.ReceivedAmountCard > 0 " & _
                                  " AND tranSalesHeader.ReceivedAmount = 0 "
            End If

            strSql = strSql & " ORDER BY  tranSalesHeader.DocumentDate, tranSalesHeader.DocumentNo "

            dtbSalesData = oGetRecordSet.OpenRecordSet(strSql)

            If dtbSalesData.Rows.Count > 0 Then
                dgSales.RowCount = 0
                dgSales.Rows.Clear()

                dgSales.Rows.Add(dtbSalesData.Rows.Count)

                For intLoop = 0 To dtbSalesData.Rows.Count - 1
                    dgSales.Item(Const_Sales_Code, intLoop).Value = dtbSalesData.Rows(intLoop)("Code")
                    dgSales.Item(Const_Sales_DocumentDate, intLoop).Value = dtbSalesData.Rows(intLoop)("DocumentDate")
                    dgSales.Item(Const_Sales_DocumentNo, intLoop).Value = dtbSalesData.Rows(intLoop)("DocumentNo")
                    dgSales.Item(Const_Sales_CustomerName, intLoop).Value = dtbSalesData.Rows(intLoop)("AccountName")
                    dgSales.Item(Const_Sales_GrossAmount, intLoop).Value = dtbSalesData.Rows(intLoop)("GrossAmount")
                    dgSales.Item(Const_Sales_DiscountPercentage, intLoop).Value = dtbSalesData.Rows(intLoop)("DiscountPercentage")
                    dgSales.Item(Const_Sales_DiscountAmount, intLoop).Value = dtbSalesData.Rows(intLoop)("DiscountAmount")
                    dgSales.Item(Const_Sales_NetAmount, intLoop).Value = dtbSalesData.Rows(intLoop)("NetAmount")
                    dgSales.Item(Const_Sales_Check, intLoop).Value = dtbSalesData.Rows(intLoop)("Selected")

                    dblTotalSales += dtbSalesData.Rows(intLoop)("NetAmount")
                Next

                lblTotalSales.Text = Format(dblTotalSales, "#0.00")
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " ToolBar Button Click "
    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.Close()
        Me.Dispose()
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call SaveData()
    End Sub
#End Region

    Private Sub SaveData()

        Dim intLoop As Integer = 0

        Dim oSalesHeaderData As New Business.SalesHeader
        Dim oSalesHeaderEnt As New Entities.SalesHeader
        Dim objDBError As New Business.DBError
        Dim intSalesLedgerAccount As Integer
        Dim intCashLedgerAccount As Integer
        Dim intCardLedgerAccount As Integer
        Dim intVATAccount As Integer
        Dim intAddVATAccount As Integer
        Dim intCSTAccount As Integer
        Dim intDiscountAccount As Integer
        Dim intCardChargesLedgerAccount As Integer


        Dim intExciseAccount As Integer
        Dim intCessAccount As Integer
        Dim intHigherAccount As Integer
        Dim oAccountSetup As New Business.AccountSetup


        Try

            intSalesLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesAccount, ObjInfoCtl.CompanyCode)
            intCashLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CashSalesAccount, ObjInfoCtl.CompanyCode)
            intCardLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CardSalesAccount, ObjInfoCtl.CompanyCode)
            intVATAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesVATAccount, ObjInfoCtl.CompanyCode)
            intAddVATAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesAddVATAccount, ObjInfoCtl.CompanyCode)
            intCSTAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalesCSTAccount, ObjInfoCtl.CompanyCode)
            intDiscountAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.DiscountAccount, ObjInfoCtl.CompanyCode)
            intExciseAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.ExciseAccount, ObjInfoCtl.CompanyCode)
            intCessAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CessAccount, ObjInfoCtl.CompanyCode)
            intHigherAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.HigherCessAccount, ObjInfoCtl.CompanyCode)
            intCardChargesLedgerAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.CardChargesAccount, ObjInfoCtl.CompanyCode)


            If dgSales.Rows.Count > 0 Then

                For intLoop = 0 To dgSales.Rows.Count - 1


                    'Dim frm As New frmSale(dgSales.Item(Const_Sales_Code, intLoop).Value, CONST_ENTRYTYPE_ILLEGAL)
                    'frm.Form_Load(Nothing, Nothing)

                    'frm.btnEdit.PerformClick()
                    'frm.txtFinalDiscountPercentage.Text = dgSales.Item(Const_Sales_DiscountPercentage, intLoop).Value
                    'frm.dblFinalDiscountPercentage = dgSales.Item(Const_Sales_DiscountPercentage, intLoop).Value
                    'frm.CalculateNetBillAmount()

                    'frm.btnSave.PerformClick()

                Next
            End If


            Call MsgBox("Records Updates Successfully...", MsgBoxStyle.Information, Me.Text)

            Me.Close()
            Me.Dispose()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnGo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGo.Click

        Dim dblDiscountPercentage As Double
        Dim intLoop As Integer

        Try

            If Val(txtDiscountPercentage.Text) > 0 Then
                dblDiscountPercentage = CDbl(txtDiscountPercentage.Text)

                For intLoop = 0 To dgSales.Rows.Count - 1
                    If dblDiscountPercentage > dgSales.Item(Const_Sales_DiscountPercentage, intLoop).Value Then
                        dgSales.Item(Const_Sales_DiscountPercentage, intLoop).Value = dblDiscountPercentage
                        dgSales.Item(Const_Sales_DiscountAmount, intLoop).Value = Math.Round(dblDiscountPercentage * dgSales.Item(Const_Sales_NetAmount, intLoop).Value * 0.01)
                        dgSales.Item(Const_Sales_NetAmount, intLoop).Value = CDbl(dgSales.Item(Const_Sales_NetAmount, intLoop).Value) - CDbl(dgSales.Item(Const_Sales_DiscountAmount, intLoop).Value)
                    End If
                Next

                lblAfterDiscountAmount.Text = Format(Math.Round(dblTotalSales - (dblTotalSales * dblDiscountPercentage * 0.01), 0), "#0.00")

                dgSales.Refresh()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#Region " Grid Cell End Edit "

    Private Sub dgSales_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSales.CellEndEdit

        Dim dblGrossAmount As Double
        Dim dblDiscountPercentage As Double
        Dim dblDiscountAmount As Double
        Dim dblNetAmount As Double

        Try

            dblGrossAmount = CDbl(dgSales.Item(Const_Sales_GrossAmount, dgSales.CurrentRow.Index).Value)

            If e.ColumnIndex = Const_Sales_DiscountPercentage Then
                dblDiscountPercentage = CDbl(dgSales.Item(Const_Sales_DiscountPercentage, dgSales.CurrentRow.Index).Value)
                dblDiscountAmount = Math.Round(dblDiscountPercentage * dblGrossAmount * 0.01, 2)

            ElseIf e.ColumnIndex = Const_Sales_DiscountAmount Then
                dblDiscountAmount = CDbl(dgSales.Item(Const_Sales_DiscountAmount, dgSales.CurrentRow.Index).Value)
                dblDiscountPercentage = Math.Round(100 * dblDiscountAmount / dblGrossAmount, 0)
            End If

            dblNetAmount = dblGrossAmount - dblDiscountAmount


            dgSales.Item(Const_Sales_DiscountPercentage, dgSales.CurrentRow.Index).Value = Format(dblDiscountPercentage, "#0.00")
            dgSales.Item(Const_Sales_DiscountAmount, dgSales.CurrentRow.Index).Value = Format(dblDiscountAmount, "#0.00")
            dgSales.Item(Const_Sales_NetAmount, dgSales.CurrentRow.Index).Value = Format(dblNetAmount, "#0.00")


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub cmbMonth_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbMonth.SelectedIndexChanged
        If bolFormload Then
            Call LoadDataInGrid()
        End If

    End Sub

    Private Sub cmbSalesType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbSalesType.SelectedIndexChanged
        If bolFormload Then
            Call LoadDataInGrid()
        End If
    End Sub


End Class