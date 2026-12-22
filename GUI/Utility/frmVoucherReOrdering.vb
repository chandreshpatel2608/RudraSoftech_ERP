Imports Entities
Imports Business

Public Class frmVoucherReOrdering

    Inherits frmParent

    Private Const Const_Grid_Code As Byte = 0
    Private Const Const_Grid_Date As Byte = 1
    Private Const Const_Grid_DocumentNo As Byte = 2
    Private Const Const_Grid_Amount As Byte = 3
    Private Const Const_Grid_NewDocumentNo As Byte = 4

#Region " Private Property & Mothods "

    Private oCashReceiptData As New Business.CashReceipt
    Private oCashPaymentData As New Business.CashPayment

    Private oBankReceiptData As New Business.BankReceipt
    Private oBankPaymentData As New Business.BankPayment

    Private oCreditNoteData As New Business.CreditNote
    Private oDebitNoteData As New Business.DebitNote

    Private oExpenseData As New Business.GeneralExpence
    Private oIncomeData As New Business.IncomeEntry

    Private oJournalVoucherData As New Business.JVHeader

    Dim oGetRecordDetail As New Business.GetRecordSet
    Dim dtbData As New DataTable
    Dim strSql As String
    Dim myDataView As DataView

    Private Const Const_Cash_Receipt As Byte = 0
    Private Const Const_Cash_Payment As Byte = 1
    Private Const Const_Bank_Receipt As Byte = 2
    Private Const Const_Bank_Payment As Byte = 3
    Private Const Const_Credit_Note As Byte = 4
    Private Const Const_Debite_Note As Byte = 5
    Private Const Const_Journal_Voucher As Byte = 6
    Private Const Const_Expence_Entry As Byte = 7
    Private Const Const_Income_Entry As Byte = 8

#End Region

#Region " Button Process Click "

    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click

        Select Case cmbVoucherType.SelectedIndex
            Case Const_Cash_Receipt
                Call LoadCashReceiptData()
            Case Const_Cash_Payment
                Call LoadCashPaymentData()
            Case Const_Bank_Receipt
                Call LoadBankReceiptData()
            Case Const_Bank_Payment
                Call LoadBankPaymentData()
            Case Const_Credit_Note
                Call LoadCreditNoteData()
            Case Const_Debite_Note
                Call LoadDebitNoteData()
            Case Const_Journal_Voucher
                Call LoadJVData()
            Case Const_Expence_Entry
                Call LoadExpenseEntryData()
            Case Const_Income_Entry
                Call LoadIncomeEntryData()
        End Select

    End Sub

#End Region

#Region " Load Data VOucherType Wise "


    Private Sub LoadIncomeEntryData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranIncomeEntry.DocumentDate, " & _
                     "          tranIncomeEntry.DocumentNo, " & _
                     "          tranIncomeEntry.Amount As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranIncomeEntry.DocumentDate Asc, tranIncomeEntry.DocumentNo Asc) " & _
                     "From      tranIncomeEntry " & _
                     "WHERE     tranIncomeEntry.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranIncomeEntry.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranIncomeEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_INCOME_LEGAL & " " & _
                     "ORDER By  tranIncomeEntry.DocumentDate, tranIncomeEntry.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadExpenseEntryData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranExpenceEntry.DocumentDate, " & _
                     "          tranExpenceEntry.DocumentNo, " & _
                     "          tranExpenceEntry.Amount As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranExpenceEntry.DocumentDate Asc, tranExpenceEntry.DocumentNo Asc) " & _
                     "From      tranExpenceEntry " & _
                     "WHERE     tranExpenceEntry.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranExpenceEntry.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranExpenceEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL & " " & _
                     "ORDER By  tranExpenceEntry.DocumentDate, tranExpenceEntry.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadJVData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranJVHeader.DocumentDate, " & _
                     "          tranJVHeader.DocumentNo, " & _
                     "          (ISNULL((SELECT SUM(Amount) From tranJVDetail Where HeaderCode = tranJVHeader.Code),0) / 2) As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranJVHeader.DocumentDate Asc, tranJVHeader.DocumentNo Asc) " & _
                     "From      tranJVHeader " & _
                     "WHERE     tranJVHeader.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranJVHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranJVHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_JV_LEGAL & " " & _
                     "ORDER By  tranJVHeader.DocumentDate, tranJVHeader.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadDebitNoteData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranCrDrNoteHeader.DocumentDate, " & _
                     "          tranCrDrNoteHeader.DocumentNo, " & _
                     "          tranCrDrNoteHeader.Amount As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranCrDrNoteHeader.DocumentDate Asc, tranCrDrNoteHeader.DocumentNo Asc) " & _
                     "From      tranCrDrNoteHeader " & _
                     "WHERE     tranCrDrNoteHeader.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranCrDrNoteHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranCrDrNoteHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_DEBITNOTE_LEGAL & " " & _
                     "ORDER By  tranCrDrNoteHeader.DocumentDate, tranCrDrNoteHeader.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadCreditNoteData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranCrDrNoteHeader.DocumentDate, " & _
                     "          tranCrDrNoteHeader.DocumentNo, " & _
                     "          tranCrDrNoteHeader.Amount As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranCrDrNoteHeader.DocumentDate Asc, tranCrDrNoteHeader.DocumentNo Asc) " & _
                     "From      tranCrDrNoteHeader " & _
                     "WHERE     tranCrDrNoteHeader.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranCrDrNoteHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranCrDrNoteHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_CREDITNOTE_LEGAL & " " & _
                     "ORDER By  tranCrDrNoteHeader.DocumentDate, tranCrDrNoteHeader.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadBankPaymentData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranBankEntry.DocumentDate, " & _
                     "          tranBankEntry.DocumentNo, " & _
                     "          tranBankEntry.Amount As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranBankEntry.DocumentDate Asc, tranBankEntry.DocumentNo Asc) " & _
                     "From      tranBankEntry " & _
                     "WHERE     tranBankEntry.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranBankEntry.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranBankEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_BANK_PAYMENT & " " & _
                     "ORDER By  tranBankEntry.DocumentDate, tranBankEntry.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub LoadBankReceiptData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranBankEntry.DocumentDate, " & _
                     "          tranBankEntry.DocumentNo, " & _
                     "          tranBankEntry.Amount As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranBankEntry.DocumentDate Asc, tranBankEntry.DocumentNo Asc) " & _
                     "From      tranBankEntry " & _
                     "WHERE     tranBankEntry.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranBankEntry.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranBankEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_BANK_RECEIPT & " " & _
                     "ORDER By  tranBankEntry.DocumentDate, tranBankEntry.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadCashPaymentData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranCashEntry.DocumentDate, " & _
                     "          tranCashEntry.DocumentNo, " & _
                     "          tranCashEntry.Amount As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranCashEntry.DocumentDate Asc, tranCashEntry.DocumentNo Asc) " & _
                     "From      tranCashEntry " & _
                     "WHERE     tranCashEntry.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranCashEntry.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranCashEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_CASH_PAYMENT & " " & _
                     "ORDER By  tranCashEntry.DocumentDate, tranCashEntry.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadCashReceiptData()
        Dim intColCount As Integer
        Try

            strSql = "Select    Code, " & _
                     "          tranCashEntry.DocumentDate, " & _
                     "          tranCashEntry.DocumentNo, " & _
                     "          tranCashEntry.Amount As NetAmount, " & _
                     "          Rank() OVER(ORDER BY tranCashEntry.DocumentDate Asc, tranCashEntry.DocumentNo Asc) " & _
                     "From      tranCashEntry " & _
                     "WHERE     tranCashEntry.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                     "          tranCashEntry.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                     "          tranCashEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_CASH_RECEIPT & " " & _
                     "ORDER By  tranCashEntry.DocumentDate, tranCashEntry.DocumentNo "

            dtbData = oGetRecordDetail.OpenRecordSet(strSql)

            myDataView = New DataView(dtbData)

            For Each column As DataColumn In dtbData.Columns
                dgVoucher.Columns(intColCount).DataPropertyName = dtbData.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgVoucher.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If MsgBox("Are You Sure To Re Numbering Data ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
            Select Case cmbVoucherType.SelectedIndex
                Case Const_Cash_Receipt
                    Call RenumberingCashReceiptData()
                Case Const_Cash_Payment
                    Call RenumberingCashPaymentData()
                Case Const_Bank_Receipt
                    Call RenumberingBankReceiptData()
                Case Const_Bank_Payment
                    Call RenumberingBankPaymentData()
                Case Const_Credit_Note
                    Call RenumberingCreditNoteData()
                Case Const_Debite_Note
                    Call RenumberingDebitNoteData()
                Case Const_Journal_Voucher
                    Call RenumberingJVData()
                Case Const_Expence_Entry
                    Call RenumberingExpenseEntryData()
                Case Const_Income_Entry
                    Call RenumberingIncomeEntryData()
            End Select

            Call MsgBox("Renumbering Done Successfully...!", MsgBoxStyle.Information, Me.Text)
            Me.Close()
            Me.Dispose()
        End If

    End Sub

#Region " Renumbering VoucherType Wise Data "
    Private Sub RenumberingCashReceiptData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oCashReceiptData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Cash Receipt : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RenumberingCashPaymentData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oCashPaymentData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Cash Payment : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RenumberingBankReceiptData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oBankReceiptData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Bank Receipt : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RenumberingBankPaymentData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oBankPaymentData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Bank Payment : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RenumberingCreditNoteData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oCreditNoteData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Credit Note : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RenumberingDebitNoteData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oDebitNoteData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Debit Note : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RenumberingJVData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oJournalVoucherData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("JV : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RenumberingExpenseEntryData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oExpenseData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Expense : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RenumberingIncomeEntryData()
        Try

            Dim intCode As Integer
            Dim strDocumentNo As String
            Dim objDBError As New Business.DBError

            For intLoop As Integer = 0 To dgVoucher.RowCount - 1
                intCode = dgVoucher.Item(Const_Grid_Code, intLoop).Value
                strDocumentNo = Format(dgVoucher.Item(Const_Grid_NewDocumentNo, intLoop).Value, "#0000")

                objDBError = oIncomeData.UpdateDocumentNo(intCode, strDocumentNo)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Income : " & objDBError.ErrorDesc)
                End If

            Next
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

End Class