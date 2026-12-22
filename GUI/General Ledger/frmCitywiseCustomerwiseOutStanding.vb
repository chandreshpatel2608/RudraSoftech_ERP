#Region " Imports "

Imports Demo.Business
Imports Microsoft.Reporting.WinForms

#End Region

Public Class frmCitywiseCustomerwiseOutStanding

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer

    Dim dtbCompany As DataTable
    Dim dtbCity As DataTable
    Dim dtbCustomer As DataTable

    Dim bolCompanyHelp As Boolean = False
    Dim bolCityHelp As Boolean = False
    Dim bolCustomerHelp As Boolean = False

    'Dim strSelectedCity As New System.Text.StringBuilder
    'Dim strSelectedCustomer As New System.Text.StringBuilder
    Dim strSelectedCompany As New System.Text.StringBuilder

    Dim btyEntryType As Byte

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbCity = oCityData.SelectAllCityHelp()

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            Call ResetControl()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub


#End Region

#Region " Form Key Down Event "
    Private Sub frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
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
            Me.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlSelection.BackColor = Drawing.Color.LightSteelBlue
            Me.pnlSelectionDetail.BackColor = Drawing.Color.LightSteelBlue

            btyEntryType = btyPassEntryType
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlSelection.BackColor = Drawing.Color.RosyBrown
            Me.pnlSelectionDetail.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
            .txtCompany.Tag = 0
            .txtCompany.Text = ""

            .txtCity.Tag = 0
            .txtCity.Text = ""

            .dtpAsOnDate.Value = ObjInfoCtl.datYearEndDate

            strSelectedCompany = New System.Text.StringBuilder

            dgCity.RowCount = 0
            dgCity.Rows.Clear()

            dgCustomer.RowCount = 0
            dgCustomer.Rows.Clear()

            dgCompany.RowCount = 0
            dgCompany.Rows.Clear()

        End With
    End Sub

#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Get legal OutStanding "
    Private Sub GetLegalOutStanding()
        Try

            If Len(strSelectedCompany.ToString) > 2 Then
                strSelectedCompany.Remove(0, 2)
            End If

            strSQL = New System.Text.StringBuilder

            strSQL.Append("Select	0 As SequenceNo, " & _
                          "         tranSalesHeader.Code, " & _
                          "         tranSalesHeader.CompanyCode, " & _
                          "         tranSalesHeader.CustomerCode, " & _
                          "         mstCustomer.CityCode As CustomerCityCode, " & _
                          "         DateDiff(dd,tranSalesHeader.DocumentDate, '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "') As Days,  " & _
                          "         tranSalesHeader.DocumentDate,  " & _
                          "         ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                          "         ISNULL(mstCustomer.Name,'') As CustomerName,  " & _
                          "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "         0 As CustomerSequenceNo,  " & _
                          "         ISNULL(mstCity.Name,'') As CustomerCityName,  " & _
                          "         tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo,  " & _
                          "         tranSalesHeader.NetAmount As NetAmount,  " & _
                          "         ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0) As SettleVoucherTypeCode,  " & _
                          "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                          "                  When " & CONST_VOUCHERTYPE_CASH_RECEIPT & " Then tranCashEntry.DocumentDate  " & _
                          "                  Else tranSalesReturnHeader.DocumentDate " & _
                          "         End),'') As ReceiptDate,  " & _
                          "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                            "                  When " & CONST_VOUCHERTYPE_CASH_RECEIPT & " Then tranCashEntry.Amount  " & _
                            "                  Else tranSalesReturnHeader.NetAmount " & _
                            "         End),'') As TotalReceiptAmount,  " & _
                          "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)   " & _
                          "                 When " & CONST_VOUCHERTYPE_CASH_RECEIPT & " Then ISNULL(mstReceiptBookIssue.ReceiptNo,'')   " & _
                          "                 Else tranSalesReturnHeader.DocumentNoPrefix+''+tranSalesReturnHeader.DocumentNo+''+tranSalesreturnHeader.DocumentNoSufix " & _
                          "         End),'') As ReceiptNo,  " & _
                          "         ISNULL(mstUser.Name,'') As ReceivedUserName,  " & _
                          "         ISNULL(mstSettlementAllocationDetail.Amount,0) As SettleAmount,  " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger  " & _
                          "          WHERE  CompanyLedger.YearCode = tranSalesHeader.YearCode AND  " & _
                          "                 CompanyLedger.AccountCode = tranSalesHeader.CustomerCode AND  " & _
                          "                 CompanyLedger.CompanyCode = tranSalesHeader.CompanyCode " & _
                          "         )  As NetCompanyLedger,  " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger   " & _
                          "          WHERE  CompanyLedger.YearCode = tranSalesHeader.YearCode AND   " & _
                          "                 CompanyLedger.AccountCode = tranSalesHeader.CustomerCode  " & _
                          "         )  As NetPartyLedger, " & _
                          "         tranSalesHeader.TotalProfitAmount, " & _
                          "         ISNULL((SELECT TOP 1 mstTaxDetail.Value  " & _
                          "                 FROM    mstTaxDetail " & _
                          "                 WHERE   mstTaxDetail.HeaderCode = 9  " & _
                          "                         AND mstTaxDetail.EffectiveDate < = tranSalesHeader.DocumentDate   " & _
                          "                 ORDER BY mstTaxDetail.EffectiveDate DESC  " & _
                          "         ),0 ) As ProfitKey, " & _
                          "         ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                          "FROM    tranSalesHeader  " & _
                          "         LEFT JOIN mstSettlementAllocationDetail On tranSalesHeader.Code = mstSettlementAllocationDetail.AgainstCode And  " & _
                          "                   tranSalesHeader.VoucherTypeCode = mstSettlementAllocationDetail.AgainstVoucherTypeCode " & _
                          "         LEFT JOIN tranCashEntry On mstSettlementAllocationDetail.HeaderCode = tranCashEntry.Code " & _
                          "                 AND mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode " & _
                          "         LEFT JOIN tranSalesReturnHeader On mstSettlementAllocationDetail.HeaderCode = tranSalesReturnHeader.Code " & _
                          "                 AND mstSettlementAllocationDetail.VoucherTypeCode = tranSalesReturnHeader.VoucherTypeCode " & _
                          "         LEFT JOIN mstReceiptBookIssue On tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code            " & _
                          "         LEFT JOIN mstUser On tranCashEntry.CashCollectedUserCode = mstUser.Code            " & _
                          "         LEFT JOIN mstCompany On tranSalesHeader.CompanyCode = mstCompany.Code             " & _
                          "         LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
                          "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                          "         INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                          "         INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                          "WHERE    tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "         AND tranSalesHeader.DocumentDate <= '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "' " & _
                          "         And tranSalesHeader.SalesType = " & CONST_SALESTYPE_CREDIT & " " & _
                          "         And tranSalesHeader.IsSettle = " & CONST_NO & " " & _
                          "UNION ALL " & _
                          "Select	0 As SequenceNo, " & _
                          "         tranOpeningBalance.Code, " & _
                          "         tranOpeningBalance.CompanyCode, " & _
                          "         tranOpeningBalance.AccountCode As CustomerCode, " & _
                          "         mstCustomer.CityCode As CustomerCityCode, " & _
                          "         DateDiff(dd,tranOpeningBalance.DocumentDate, '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "') As Days, " & _
                          "         tranOpeningBalance.DocumentDate, " & _
                          "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                          "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "         0 As CustomerSequenceNo,  " & _
                          "         ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                          "         'Opening Balance' As DocumentNo, " & _
                          "         tranOpeningBalance.Amount As NetAmount, " & _
                          "         ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0) As SettleVoucherTypeCode,  " & _
                          "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                          "                 When " & CONST_VOUCHERTYPE_CASH_RECEIPT & " Then tranCashEntry.DocumentDate   " & _
                          "                 Else tranSalesReturnHeader.DocumentDate " & _
                          "         End),'') As ReceiptDate, " & _
                           "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                            "                  When " & CONST_VOUCHERTYPE_CASH_RECEIPT & " Then tranCashEntry.Amount  " & _
                            "                  When " & CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & " Then tranSalesReturnHeader.NetAmount " & _
                            "         End),'') As TotalReceiptAmount,  " & _
                          "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                          "                 When " & CONST_VOUCHERTYPE_CASH_RECEIPT & " Then ISNULL(mstReceiptBookIssue.ReceiptNo,'')   " & _
                          "                 When " & CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & " Then tranSalesReturnHeader.DocumentNoPrefix+''+tranSalesReturnHeader.DocumentNo+''+tranSalesreturnHeader.DocumentNoSufix " & _
                          "         End),'') As ReceiptNo, " & _
                          "         ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                          "         ISNULL(mstSettlementAllocationDetail.Amount,0) As SettleAmount, " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)             " & _
                          "          FROM   stmLedger As CompanyLedger  " & _
                          "          WHERE  CompanyLedger.YearCode = tranOpeningBalance.YearCode AND  " & _
                          "                 CompanyLedger.AccountCode = tranOpeningBalance.AccountCode AND  " & _
                          "                 CompanyLedger.CompanyCode = tranOpeningBalance.CompanyCode  " & _
                          "         )  As NetCompanyLedger,  " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger  " & _
                          "          WHERE  CompanyLedger.YearCode = tranOpeningBalance.YearCode AND  " & _
                          "                 CompanyLedger.AccountCode = tranOpeningBalance.AccountCode " & _
                          "         )  As NetPartyLedger,  " & _
                          "         Convert(Decimal(10,2), 1) AS TotalProfitAmount, " & _
                          "         Convert(Decimal(10,2), 1) As ProfitKey, " & _
                          "         ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                          "FROM     tranOpeningBalance  " & _
                          "         LEFT JOIN mstSettlementAllocationDetail On tranOpeningBalance.Code = mstSettlementAllocationDetail.AgainstCode And  " & _
                          "                 tranOpeningBalance.VoucherTypeCode = mstSettlementAllocationDetail.AgainstVoucherTypeCode  " & _
                          "         LEFT JOIN tranCashEntry On mstSettlementAllocationDetail.HeaderCode = tranCashEntry.Code  " & _
                          "                 AND mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode  " & _
                          "         LEFT JOIN tranSalesReturnHeader On mstSettlementAllocationDetail.HeaderCode = tranSalesReturnHeader.Code  " & _
                          "                 AND mstSettlementAllocationDetail.VoucherTypeCode = tranSalesReturnHeader.VoucherTypeCode  " & _
                          "         LEFT JOIN mstReceiptBookIssue On tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code  " & _
                          "         LEFT JOIN mstUser On tranCashEntry.CashCollectedUserCode = mstUser.Code  " & _
                          "         LEFT JOIN mstCompany On tranOpeningBalance.CompanyCode = mstCompany.Code  " & _
                          "         INNER JOIN mstCustomer ON tranOpeningBalance.AccountCode = mstCustomer.Code  " & _
                          "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code  " & _
                          "         INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                          "         INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                          "WHERE    tranOpeningBalance.VoucherTypecode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & "  " & _
                          "         And tranOpeningBalance.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                          "         And tranOpeningBalance.NTType = 0 " & _
                          "         And ISNULL(tranOpeningBalance.IsSettle,0) = " & CONST_NO & "  " & _
                          "UNION ALL  " & _
                          "SELECT	UnSettle.SequenceNo,  " & _
                          "         UnSettle.Code, " & _
                          "         UnSettle.CompanyCode, " & _
                          "         UnSettle.CustomerCode,  " & _
                          "         UnSettle.CustomerCityCode, " & _
                          "         UnSettle.Days, " & _
                          "         UnSettle.DocumentDate, " & _
                          "         UnSettle.CompanyName,  " & _
                          "         UnSettle.CustomerName, " & _
                          "         UnSettle.CustomerMobileNo, " & _
                          "         UnSettle.SequenceNo As CustomerSequenceNo,  " & _
                          "         UnSettle.CustomerCityName,  " & _
                          "         UnSettle.DocumentNo, " & _
                          "         0 As NetAmount, " & _
                          "         UnSettle.SettleVoucherTypeCode,  " & _
                          "         UnSettle.ReceiptDate,  " & _
                          "         UnSettle.TotalReceiptAmount,  " & _
                          "         UnSettle.ReceiptNo, " & _
                          "         UnSettle.ReceivedUserName, " & _
                          "         UnSettle.NetAmount - UnSettle.SettleAmount As SettleAmount,   " & _
                          "         UnSettle.NetCompanyLedger,  " & _
                          "         UnSettle.NetPartyLedger, " & _
                          "         0 AS TotalProfitAmount, " & _
                          "         1 As ProfitKey, " & _
                          "         UnSettle.CitySequenceCode " & _
                          "FROM     ( " & _
                          "         Select	1 As SequenceNo, " & _
                          "                 0 As Code, " & _
                          "                 tranCashEntry.CompanyCode, " & _
                          "                 tranCashEntry.AccountCode As CustomerCode, " & _
                          "                 mstCustomer.CityCode As CustomerCityCode, " & _
                          "                 0 As Days,             " & _
                          "                 tranCashEntry.DocumentDate As DocumentDate, " & _
                          "                 ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "                 ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                          "                 ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "                 0 As CustomerSequenceNo,  " & _
                          "                 ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                          "                 '' As DocumentNo, " & _
                          "                 tranCashEntry.Amount As NetAmount, " & _
                          "                 0 As SettleVoucherTypeCode, " & _
                          "                 tranCashEntry.DocumentDate As ReceiptDate, " & _
                          "                 tranCashEntry.Amount As TotalReceiptAmount, " & _
                          "                 ISNULL(mstReceiptBookIssue.ReceiptNo,'') as ReceiptNo, " & _
                          "                 ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                          "                 (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)              " & _
                          "                  FROM   mstSettlementAllocationDetail             " & _
                          "                  WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode " & _
                          "                         AND mstSettlementAllocationDetail.HeaderCode = tranCashEntry.Code	" & _
                          "                 ) As SettleAmount, " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger  " & _
                          "          WHERE  CompanyLedger.YearCode = tranCashEntry.YearCode AND  " & _
                          "                 CompanyLedger.AccountCode = tranCashEntry.AccountCode AND  " & _
                          "                 CompanyLedger.CompanyCode = tranCashEntry.CompanyCode " & _
                          "         )  As NetCompanyLedger,  " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger   " & _
                          "          WHERE  CompanyLedger.YearCode = tranCashEntry.YearCode AND   " & _
                          "                 CompanyLedger.AccountCode = tranCashEntry.AccountCode  " & _
                          "         )  As NetPartyLedger,   " & _
                          "                 ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                          "         from	tranCashEntry  " & _
                          "                 LEFT JOIN mstSettlementAllocationDetail On tranCashEntry.Code = mstSettlementAllocationDetail.HeaderCode And " & _
                          "                         tranCashEntry.VoucherTypeCode = mstSettlementAllocationDetail.VoucherTypeCode  " & _
                          "                 LEFT JOIN mstReceiptBookIssue On tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code            " & _
                          "                 LEFT JOIN mstUser On tranCashEntry.CashCollectedUserCode = mstUser.Code        " & _
                          "                 LEFT JOIN mstCompany On tranCashEntry.CompanyCode = mstCompany.Code             " & _
                          "                 LEFT JOIN mstCustomer ON tranCashEntry.AccountCode = mstCustomer.Code                       " & _
                          "                 LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                          "                  INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                          "                 INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                          "         Where   tranCashEntry.VoucherTypecode = " & CONST_VOUCHERTYPE_CASH_RECEIPT & " " & _
                          "                 AND tranCashEntry.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                 AND tranCashEntry.DocumentDate <= '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "' " & _
                          "         UNION ALL " & _
                          "         Select	1 As SequenceNo, " & _
                          "                 0 As Code, " & _
                          "                 tranSalesReturnHeader.CompanyCode, " & _
                          "                 tranSalesReturnHeader.CustomerCode As CustomerCode, " & _
                          "                 mstCustomer.CityCode As CustomerCityCode, " & _
                          "                 0 As Days,             " & _
                          "                 tranSalesReturnHeader.DocumentDate As DocumentDate, " & _
                          "                 ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "                 ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                          "                 ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "                 0 As CustomerSequenceNo,  " & _
                          "                 ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                          "                 '' As DocumentNo, " & _
                          "                 tranSalesReturnHeader.NetAmount As NetAmount, " & _
                          "                 0 As SettleVoucherTypeCode, " & _
                          "                 tranSalesReturnHeader.DocumentDate As ReceiptDate, " & _
                          "                 tranSalesReturnHeader.NetAmount As TotalReceiptAmount, " & _
                          "                 tranSalesReturnHeader.DocumentNoPrefix+''+tranSalesReturnHeader.DocumentNo+''+tranSalesReturnHeader.DocumentNoSufix as ReceiptNo, " & _
                          "                 ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                          "                 (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)              " & _
                          "                 FROM   mstSettlementAllocationDetail             " & _
                          "                 WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranSalesReturnHeader.VoucherTypeCode                   " & _
                          "                         AND mstSettlementAllocationDetail.HeaderCode = tranSalesReturnHeader.Code	            " & _
                          "                 ) As SettleAmount,            " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger  " & _
                          "          WHERE  CompanyLedger.YearCode = tranSalesReturnHeader.YearCode AND  " & _
                          "                 CompanyLedger.AccountCode = tranSalesReturnHeader.CustomerCode AND  " & _
                          "                 CompanyLedger.CompanyCode = tranSalesReturnHeader.CompanyCode " & _
                          "         )  As NetCompanyLedger,  " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger   " & _
                          "          WHERE  CompanyLedger.YearCode = tranSalesReturnHeader.YearCode AND   " & _
                          "                 CompanyLedger.AccountCode = tranSalesReturnHeader.CustomerCode  " & _
                          "         )  As NetPartyLedger,   " & _
                          "                 ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                          "         from	tranSalesReturnHeader  " & _
                          "                 LEFT JOIN mstSettlementAllocationDetail On tranSalesReturnHeader.Code = mstSettlementAllocationDetail.HeaderCode And " & _
                          "                         tranSalesReturnHeader.VoucherTypeCode = mstSettlementAllocationDetail.VoucherTypeCode  " & _
                          "                 LEFT JOIN mstUser On tranSalesReturnHeader.UserCode = mstUser.Code " & _
                          "                 LEFT JOIN mstCompany On tranSalesReturnHeader.CompanyCode = mstCompany.Code " & _
                          "                 LEFT JOIN mstCustomer ON tranSalesReturnHeader.CustomerCode = mstCustomer.Code      " & _
                          "                 LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code  " & _
                          "                  INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                          "                 INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                          "         Where   tranSalesReturnHeader.VoucherTypecode = " & CONST_VOUCHERTYPE_SALES_RETURN_CREDIT & " " & _
                          "                 AND tranSalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                 AND tranSalesReturnHeader.DocumentDate <= '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "' " & _
                          "         UNION ALL " & _
                          "         Select	1 As SequenceNo, " & _
                          "                 0 As Code, " & _
                          "                 tranOpeningBalance.CompanyCode, " & _
                          "                 tranOpeningBalance.AccountCode As CustomerCode, " & _
                          "                 mstCustomer.CityCode As CustomerCityCode, " & _
                          "                 0 As Days,             " & _
                          "                 tranOpeningBalance.DocumentDate As DocumentDate, " & _
                          "                 ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "                 ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                          "                 ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "                 0 As CustomerSequenceNo,  " & _
                          "                 ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                          "                 '' As DocumentNo, " & _
                          "                 tranOpeningBalance.Amount As NetAmount, " & _
                          "                 0 As SettleVoucherTypeCode, " & _
                          "                 tranOpeningBalance.DocumentDate As ReceiptDate, " & _
                          "                 tranOpeningBalance.Amount As TotalReceiptAmount, " & _
                          "                 'Opening Balance' as ReceiptNo, " & _
                          "                 ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                          "                 (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)              " & _
                          "                  FROM   mstSettlementAllocationDetail " & _
                          "                  WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                          "                         AND mstSettlementAllocationDetail.HeaderCode = tranOpeningBalance.Code	            " & _
                          "                 ) As SettleAmount, " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger  " & _
                          "          WHERE  CompanyLedger.YearCode = tranOpeningBalance.YearCode AND  " & _
                          "                 CompanyLedger.AccountCode = tranOpeningBalance.AccountCode AND  " & _
                          "                 CompanyLedger.CompanyCode = tranOpeningBalance.CompanyCode " & _
                          "         )  As NetCompanyLedger,  " & _
                          "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                          "          FROM   stmLedger As CompanyLedger   " & _
                          "          WHERE  CompanyLedger.YearCode = tranOpeningBalance.YearCode AND   " & _
                          "                 CompanyLedger.AccountCode = tranOpeningBalance.AccountCode  " & _
                          "         )  As NetPartyLedger,   " & _
                          "                 ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                          "         from    tranOpeningBalance " & _
                          "                 LEFT JOIN mstSettlementAllocationDetail On tranOpeningBalance.Code = mstSettlementAllocationDetail.HeaderCode And " & _
                          "                         tranOpeningBalance.VoucherTypeCode = mstSettlementAllocationDetail.VoucherTypeCode " & _
                          "                 LEFT JOIN mstUser On tranOpeningBalance.UserCode = mstUser.Code " & _
                          "                 LEFT JOIN mstCompany On tranOpeningBalance.CompanyCode = mstCompany.Code " & _
                          "                 LEFT JOIN mstCustomer ON tranOpeningBalance.AccountCode = mstCustomer.Code " & _
                          "                 LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code  " & _
                          "                  INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                          "                 INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                          "         Where   tranOpeningBalance.VoucherTypecode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "                 And tranOpeningBalance.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                 And tranOpeningBalance.NTType = 1 " & _
                          "     ) As UnSettle " & _
                         "WHERE (UnSettle.SettleAmount = 0 Or UnSettle.NetAmount - UnSettle.SettleAmount > 0) ")

            strSQL.Append(" ORDER BY [CitySequenceCode], [CustomerSequenceNo], [SequenceNo], [DocumentDate], [DocumentNo] ")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Get Illegal OutStanding "
    Private Sub GetIllegalOutStanding()

        Try

            If Len(strSelectedCompany.ToString) > 2 Then
                strSelectedCompany.Remove(0, 2)
            End If

            strSQL = New System.Text.StringBuilder

            strSQL.Append("Select	0 As SequenceNo, " & _
                            "         tranSalesHeader.Code, " & _
                            "         tranSalesHeader.CompanyCode, " & _
                            "         tranSalesHeader.CustomerCode, " & _
                            "         mstCustomer.CityCode As CustomerCityCode, " & _
                            "         DateDiff(dd,tranSalesHeader.DocumentDate, '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "') As Days,  " & _
                            "         tranSalesHeader.DocumentDate,  " & _
                            "         ISNULL(mstCompany.Name,'') As CompanyName,  " & _
                            "         ISNULL(mstCustomer.Name,'') As CustomerName,  " & _
                            "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                            "                 0 As CustomerSequenceNo,  " & _
                            "         ISNULL(mstCity.Name,'') As CustomerCityName,  " & _
                            "         tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo,  " & _
                            "         tranSalesHeader.NetAmount As NetAmount,  " & _
                            "         ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0) As SettleVoucherTypeCode,  " & _
                            "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                            "                  When " & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL & " Then tranCashEntry.DocumentDate  " & _
                            "                  Else tranSalesReturnHeader.DocumentDate " & _
                            "         End),'') As ReceiptDate,  " & _
                            "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                            "                  When " & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL & " Then tranCashEntry.Amount  " & _
                            "                  Else tranSalesReturnHeader.NetAmount " & _
                            "         End),'') As TotalReceiptAmount,  " & _
                            "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)   " & _
                            "                 When " & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL & " Then ISNULL(mstReceiptBookIssue.ReceiptNo,'')   " & _
                            "                 Else tranSalesReturnHeader.DocumentNoPrefix+''+tranSalesReturnHeader.DocumentNo+''+tranSalesreturnHeader.DocumentNoSufix " & _
                            "         End),'') As ReceiptNo,  " & _
                            "         ISNULL(mstUser.Name,'') As ReceivedUserName,  " & _
                            "         ISNULL(mstSettlementAllocationDetail.Amount,0) As SettleAmount,  " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger  " & _
                            "          WHERE  CompanyLedger.YearCode = tranSalesHeader.YearCode AND  " & _
                            "                 CompanyLedger.AccountCode = tranSalesHeader.CustomerCode AND  " & _
                            "                 CompanyLedger.CompanyCode = tranSalesHeader.CompanyCode " & _
                            "         )  As NetCompanyLedger,  " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger   " & _
                            "          WHERE  CompanyLedger.YearCode = tranSalesHeader.YearCode AND   " & _
                            "                 CompanyLedger.AccountCode = tranSalesHeader.CustomerCode  " & _
                            "         )  As NetPartyLedger,   " & _
                            "         tranSalesHeader.TotalProfitAmount, " & _
                            "         ISNULL((SELECT TOP 1 mstTaxDetail.Value  " & _
                            "                 FROM    mstTaxDetail " & _
                            "                 WHERE   mstTaxDetail.HeaderCode = 9  " & _
                            "                         AND mstTaxDetail.EffectiveDate < = tranSalesHeader.DocumentDate   " & _
                            "                 ORDER BY mstTaxDetail.EffectiveDate DESC  " & _
                            "         ),0 ) As ProfitKey, " & _
                            "         ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                            "FROM    tranSalesHeader  " & _
                            "         LEFT JOIN mstSettlementAllocationDetail On tranSalesHeader.Code = mstSettlementAllocationDetail.AgainstCode And  " & _
                            "                   tranSalesHeader.VoucherTypeCode = mstSettlementAllocationDetail.AgainstVoucherTypeCode " & _
                            "         LEFT JOIN tranCashEntry On mstSettlementAllocationDetail.HeaderCode = tranCashEntry.Code " & _
                            "                 AND mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode " & _
                            "         LEFT JOIN tranSalesReturnHeader On mstSettlementAllocationDetail.HeaderCode = tranSalesReturnHeader.Code " & _
                            "                 AND mstSettlementAllocationDetail.VoucherTypeCode = tranSalesReturnHeader.VoucherTypeCode " & _
                            "         LEFT JOIN mstReceiptBookIssue On tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code            " & _
                            "         LEFT JOIN mstUser On tranCashEntry.CashCollectedUserCode = mstUser.Code            " & _
                            "         LEFT JOIN mstCompany On tranSalesHeader.CompanyCode = mstCompany.Code             " & _
                            "         LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code  " & _
                            "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                            "         INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                            "         INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                            "WHERE    AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                            "         AND tranSalesHeader.DocumentDate <= '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "' " & _
                            "         And tranSalesHeader.SalesType = " & CONST_SALESTYPE_CREDIT & " " & _
                            "         And tranSalesHeader.IsSettle = " & CONST_NO & " " & _
                            "UNION ALL " & _
                            "Select	0 As SequenceNo, " & _
                            "         tranOpeningBalance.Code, " & _
                            "         tranOpeningBalance.CompanyCode, " & _
                            "         tranOpeningBalance.AccountCode As CustomerCode, " & _
                            "         mstCustomer.CityCode As CustomerCityCode, " & _
                            "         DateDiff(dd,tranOpeningBalance.DocumentDate, '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "') As Days, " & _
                            "         tranOpeningBalance.DocumentDate, " & _
                            "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                            "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                            "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                            "                 0 As CustomerSequenceNo,  " & _
                            "         ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                            "         'Opening Balance' As DocumentNo, " & _
                            "         tranOpeningBalance.Amount As NetAmount, " & _
                            "         ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0) As SettleVoucherTypeCode,  " & _
                            "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                            "                 When " & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL & " Then tranCashEntry.DocumentDate   " & _
                            "                 Else tranSalesReturnHeader.DocumentDate " & _
                            "         End),'') As ReceiptDate, " & _
                            "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                            "                  When " & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL & " Then tranCashEntry.Amount  " & _
                            "                  Else tranSalesReturnHeader.NetAmount " & _
                            "         End),'') As TotalReceiptAmount,  " & _
                            "         ISNULL((Case ISNULL(mstSettlementAllocationDetail.VoucherTypeCode,0)  " & _
                            "                 When " & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL & " Then ISNULL(mstReceiptBookIssue.ReceiptNo,'')   " & _
                            "                 tranSalesReturnHeader.DocumentNoPrefix+''+tranSalesReturnHeader.DocumentNo+''+tranSalesreturnHeader.DocumentNoSufix " & _
                            "         End),'') As ReceiptNo, " & _
                            "         ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                            "         ISNULL(mstSettlementAllocationDetail.Amount,0) As SettleAmount, " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)             " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger  " & _
                            "          WHERE  CompanyLedger.YearCode = tranOpeningBalance.YearCode AND  " & _
                            "                 CompanyLedger.AccountCode = tranOpeningBalance.AccountCode AND  " & _
                            "                 CompanyLedger.CompanyCode = tranOpeningBalance.CompanyCode  " & _
                            "         )  As NetCompanyLedger,  " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger  " & _
                            "          WHERE  CompanyLedger.YearCode = tranOpeningBalance.YearCode AND  " & _
                            "                 CompanyLedger.AccountCode = tranOpeningBalance.AccountCode " & _
                            "         )  As NetPartyLedger,  " & _
                            "         Convert(Decimal(10,2), 1) AS TotalProfitAmount, " & _
                            "         Convert(Decimal(10,2), 1) As ProfitKey, " & _
                            "         ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                            "FROM     tranOpeningBalance  " & _
                            "         LEFT JOIN mstSettlementAllocationDetail On tranOpeningBalance.Code = mstSettlementAllocationDetail.AgainstCode And  " & _
                            "                 tranOpeningBalance.VoucherTypeCode = mstSettlementAllocationDetail.AgainstVoucherTypeCode  " & _
                            "         LEFT JOIN tranCashEntry On mstSettlementAllocationDetail.HeaderCode = tranCashEntry.Code  " & _
                            "                 AND mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode  " & _
                            "         LEFT JOIN tranSalesReturnHeader On mstSettlementAllocationDetail.HeaderCode = tranSalesReturnHeader.Code  " & _
                            "                 AND mstSettlementAllocationDetail.VoucherTypeCode = tranSalesReturnHeader.VoucherTypeCode  " & _
                            "         LEFT JOIN mstReceiptBookIssue On tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code  " & _
                            "         LEFT JOIN mstUser On tranCashEntry.CashCollectedUserCode = mstUser.Code  " & _
                            "         LEFT JOIN mstCompany On tranOpeningBalance.CompanyCode = mstCompany.Code  " & _
                            "         INNER JOIN mstCustomer ON tranOpeningBalance.AccountCode = mstCustomer.Code  " & _
                            "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code  " & _
                            "         INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                            "         INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                            "WHERE    tranOpeningBalance.VoucherTypecode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & "  " & _
                            "         And tranOpeningBalance.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                            "         And tranOpeningBalance.NTType = 0 " & _
                            "         And tranOpeningBalance.IsSettle = " & CONST_NO & "  " & _
                            "UNION ALL  " & _
                            "SELECT	UnSettle.SequenceNo,  " & _
                            "         UnSettle.Code, " & _
                            "         UnSettle.CompanyCode, " & _
                            "         UnSettle.CustomerCode,  " & _
                            "         UnSettle.CustomerCityCode, " & _
                            "         UnSettle.Days, " & _
                            "         UnSettle.DocumentDate, " & _
                            "         UnSettle.CompanyName,  " & _
                            "         UnSettle.CustomerName, " & _
                            "         UnSettle.CustomerMobileNo, " & _
                            "                 UnSettle.SequenceNo As CustomerSequenceNo,  " & _
                            "         UnSettle.CustomerCityName,  " & _
                            "         UnSettle.DocumentNo, " & _
                            "         0 As NetAmount, " & _
                            "         UnSettle.SettleVoucherTypeCode,  " & _
                            "         UnSettle.ReceiptDate,  " & _
                            "         UnSettle.TotalReceiptAmount,  " & _
                            "         UnSettle.ReceiptNo, " & _
                            "         UnSettle.ReceivedUserName, " & _
                            "         UnSettle.NetAmount - UnSettle.SettleAmount As SettleAmount,   " & _
                            "         UnSettle.NetCompanyLedger,  " & _
                            "         UnSettle.NetPartyLedger, " & _
                            "         Convert(Decimal(10,2), 1) AS TotalProfitAmount, " & _
                            "         Convert(Decimal(10,2), 1) As ProfitKey, " & _
                            "         UnSettle.CitySequenceCode " & _
                            "FROM     ( " & _
                            "         Select	1 As SequenceNo, " & _
                            "                 0 As Code, " & _
                            "                 tranCashEntry.CompanyCode, " & _
                            "                 tranCashEntry.AccountCode As CustomerCode, " & _
                            "                 mstCustomer.CityCode As CustomerCityCode, " & _
                            "                 0 As Days,             " & _
                            "                 tranCashEntry.DocumentDate As DocumentDate, " & _
                            "                 ISNULL(mstCompany.Name,'') As CompanyName, " & _
                            "                 ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                            "                 ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                            "                 0 As CustomerSequenceNo,  " & _
                            "                 ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                            "                 '' As DocumentNo, " & _
                            "                 tranCashEntry.Amount As NetAmount, " & _
                            "                 0 As SettleVoucherTypeCode, " & _
                            "                 tranCashEntry.DocumentDate As ReceiptDate, " & _
                            "                 tranCashEntry.Amount As TotalReceiptAmount, " & _
                            "                 ISNULL(mstReceiptBookIssue.ReceiptNo,'') as ReceiptNo, " & _
                            "                 ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                            "                 (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)              " & _
                            "                  FROM   mstSettlementAllocationDetail             " & _
                            "                  WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode " & _
                            "                         AND mstSettlementAllocationDetail.HeaderCode = tranCashEntry.Code	" & _
                            "                 ) As SettleAmount, " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger  " & _
                            "          WHERE  CompanyLedger.YearCode = tranCashEntry.YearCode AND  " & _
                            "                 CompanyLedger.AccountCode = tranCashEntry.AccountCode AND  " & _
                            "                 CompanyLedger.CompanyCode = tranCashEntry.CompanyCode " & _
                            "         )  As NetCompanyLedger,  " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger   " & _
                            "          WHERE  CompanyLedger.YearCode = tranCashEntry.YearCode AND   " & _
                            "                 CompanyLedger.AccountCode = tranCashEntry.AccountCode  " & _
                            "         )  As NetPartyLedger,   " & _
                            "                 ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                            "         from	tranCashEntry  " & _
                            "                 LEFT JOIN mstSettlementAllocationDetail On tranCashEntry.Code = mstSettlementAllocationDetail.HeaderCode And " & _
                            "                         tranCashEntry.VoucherTypeCode = mstSettlementAllocationDetail.VoucherTypeCode  " & _
                            "                 LEFT JOIN mstReceiptBookIssue On tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code            " & _
                            "                 LEFT JOIN mstUser On tranCashEntry.CashCollectedUserCode = mstUser.Code        " & _
                            "                 LEFT JOIN mstCompany On tranCashEntry.CompanyCode = mstCompany.Code             " & _
                            "                 LEFT JOIN mstCustomer ON tranCashEntry.AccountCode = mstCustomer.Code                       " & _
                            "                 LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                            "                  INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                            "                 INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                            "         Where   tranCashEntry.VoucherTypecode = " & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL & " " & _
                            "                 AND tranCashEntry.YearCode = " & ObjInfoCtl.YearCode & " " & _
                            "                 AND tranCashEntry.DocumentDate <= '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "' " & _
                            "         UNION ALL " & _
                            "         Select	1 As SequenceNo, " & _
                            "                 0 As Code, " & _
                            "                 tranSalesReturnHeader.CompanyCode, " & _
                            "                 tranSalesReturnHeader.CustomerCode As CustomerCode, " & _
                            "                 mstCustomer.CityCode As CustomerCityCode, " & _
                            "                 0 As Days,             " & _
                            "                 tranSalesReturnHeader.DocumentDate As DocumentDate, " & _
                            "                 ISNULL(mstCompany.Name,'') As CompanyName, " & _
                            "                 ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                            "                 ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                            "                 0 As CustomerSequenceNo,  " & _
                            "                 ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                            "                 '' As DocumentNo, " & _
                            "                 tranSalesReturnHeader.NetAmount As NetAmount, " & _
                            "                 0 As SettleVoucherTypeCode, " & _
                            "                 tranSalesReturnHeader.DocumentDate As ReceiptDate, " & _
                            "                 tranSalesReturnHeader.NetAmount As TotalReceiptAmount, " & _
                            "                 tranSalesReturnHeader.DocumentNoPrefix+''+tranSalesReturnHeader.DocumentNo+''+tranSalesReturnHeader.DocumentNoSufix as ReceiptNo, " & _
                            "                 ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                            "                 (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)              " & _
                            "                 FROM   mstSettlementAllocationDetail             " & _
                            "                 WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranSalesReturnHeader.VoucherTypeCode                   " & _
                            "                         AND mstSettlementAllocationDetail.HeaderCode = tranSalesReturnHeader.Code	            " & _
                            "                 ) As SettleAmount,            " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger  " & _
                            "          WHERE  CompanyLedger.YearCode = tranSalesReturnHeader.YearCode AND  " & _
                            "                 CompanyLedger.AccountCode = tranSalesReturnHeader.CustomerCode AND  " & _
                            "                 CompanyLedger.CompanyCode = tranSalesReturnHeader.CompanyCode " & _
                            "         )  As NetCompanyLedger,  " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger   " & _
                            "          WHERE  CompanyLedger.YearCode = tranSalesReturnHeader.YearCode AND   " & _
                            "                 CompanyLedger.AccountCode = tranSalesReturnHeader.CustomerCode  " & _
                            "         )  As NetPartyLedger,   " & _
                            "                 ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                            "         from	tranSalesReturnHeader  " & _
                            "                 LEFT JOIN mstSettlementAllocationDetail On tranSalesReturnHeader.Code = mstSettlementAllocationDetail.HeaderCode And " & _
                            "                         tranSalesReturnHeader.VoucherTypeCode = mstSettlementAllocationDetail.VoucherTypeCode  " & _
                            "                 LEFT JOIN mstUser On tranSalesReturnHeader.UserCode = mstUser.Code " & _
                            "                 LEFT JOIN mstCompany On tranSalesReturnHeader.CompanyCode = mstCompany.Code " & _
                            "                 LEFT JOIN mstCustomer ON tranSalesReturnHeader.CustomerCode = mstCustomer.Code      " & _
                            "                 LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code  " & _
                            "                  INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                            "                 INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                            "         Where   tranSalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                            "                 AND tranSalesReturnHeader.DocumentDate <= '" & Format(dtpAsOnDate.Value, "yyyy-MM-dd") & "' " & _
                            "         UNION ALL " & _
                            "         Select	1 As SequenceNo, " & _
                            "                 0 As Code, " & _
                            "                 tranOpeningBalance.CompanyCode, " & _
                            "                 tranOpeningBalance.AccountCode As CustomerCode, " & _
                            "                 mstCustomer.CityCode As CustomerCityCode, " & _
                            "                 0 As Days,             " & _
                            "                 tranOpeningBalance.DocumentDate As DocumentDate, " & _
                            "                 ISNULL(mstCompany.Name,'') As CompanyName, " & _
                            "                 ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                            "                 ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                            "                 0 As CustomerSequenceNo,  " & _
                            "                 ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                            "                 '' As DocumentNo, " & _
                            "                 tranOpeningBalance.Amount As NetAmount, " & _
                            "                 0 As SettleVoucherTypeCode, " & _
                            "                 tranOpeningBalance.DocumentDate As ReceiptDate, " & _
                            "                 tranOpeningBalance.Amount As TotalReceiptAmount, " & _
                            "                 'Opening Balance' as ReceiptNo, " & _
                            "                 ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                            "                 (SELECT ISNULL(SUM(mstSettlementAllocationDetail.Amount),0)              " & _
                            "                  FROM   mstSettlementAllocationDetail " & _
                            "                  WHERE  mstSettlementAllocationDetail.VoucherTypeCode = tranOpeningBalance.VoucherTypeCode " & _
                            "                         AND mstSettlementAllocationDetail.HeaderCode = tranOpeningBalance.Code	            " & _
                            "                 ) As SettleAmount, " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger  " & _
                            "          WHERE  CompanyLedger.YearCode = tranOpeningBalance.YearCode AND  " & _
                            "                 CompanyLedger.AccountCode = tranOpeningBalance.AccountCode AND  " & _
                            "                 CompanyLedger.CompanyCode = tranOpeningBalance.CompanyCode " & _
                            "         )  As NetCompanyLedger,  " & _
                            "         (SELECT ISNULL(SUM((CASE WHEN CompanyLedger.NTType = 1 Then CompanyLedger.Amount ELSE CompanyLedger.Amount * -1 END)),0)  " & _
                            "          FROM   stmLedgerDuplicate As CompanyLedger   " & _
                            "          WHERE  CompanyLedger.YearCode = tranOpeningBalance.YearCode AND   " & _
                            "                 CompanyLedger.AccountCode = tranOpeningBalance.AccountCode  " & _
                            "         )  As NetPartyLedger,   " & _
                            "                 ISNULL(tmpCitySequence.Code,0) As CitySequenceCode " & _
                            "         from    tranOpeningBalance " & _
                            "                 LEFT JOIN mstSettlementAllocationDetail On tranOpeningBalance.Code = mstSettlementAllocationDetail.HeaderCode And " & _
                            "                         tranOpeningBalance.VoucherTypeCode = mstSettlementAllocationDetail.VoucherTypeCode " & _
                            "                 LEFT JOIN mstUser On tranOpeningBalance.UserCode = mstUser.Code " & _
                            "                 LEFT JOIN mstCompany On tranOpeningBalance.CompanyCode = mstCompany.Code " & _
                            "                 LEFT JOIN mstCustomer ON tranOpeningBalance.AccountCode = mstCustomer.Code " & _
                            "                 LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code  " & _
                            "                  INNER JOIN tmpCitySequence On mstCustomer.CityCode = tmpCitySequence.CityCode " & _
                            "                 INNER JOIN tmpCustomerSequence On mstCustomer.Code = tmpCustomerSequence.CustomerCode " & _
                            "         Where   tranOpeningBalance.VoucherTypecode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                            "                 And tranOpeningBalance.YearCode = " & ObjInfoCtl.YearCode & " " & _
                            "                 And tranOpeningBalance.NTType = 1 " & _
                            "     ) As UnSettle " & _
                           "WHERE (UnSettle.SettleAmount = 0 Or UnSettle.NetAmount - UnSettle.SettleAmount > 0) ")

            strSQL.Append(" ORDER BY [CitySequenceCode], [CustomerSequenceNo], [SequenceNo], [DocumentDate], [DocumentNo] ")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Dim intI As Integer
        Dim oTemp As New Business.GetRecordSet
        Dim objDBError As New Business.DBError
        Dim ShowViewer As New frmReportViewer

        Try

            oTemp.TruncateTable("tmpCitySequence")

            For intI = 0 To dgCity.RowCount - 1
                'strSelectedCity.Append(" ," & dgCity.Item(0, intI).Value)
                objDBError = oTemp.InsertTmpCity(dgCity.Item(0, intI).Value)
            Next


            For intI = 0 To dgCustomer.RowCount - 1
                'strSelectedCustomer.Append(" ," & dgCustomer.Item(0, intI).Value)
                objDBError = oTemp.InsertTmpCustomer(dgCustomer.Item(0, intI).Value)
            Next

            dtbReportData = New DataTable

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                Call GetLegalOutStanding()
            Else
                Call GetIllegalOutStanding()
            End If

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then


                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_OUTSTANDING_ENGLISH _CITYWISE_CUSTOMERWISE.rdlc"

                    Dim p As ReportParameter() = New ReportParameter(3) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "CityWise CustomerWise OutStanding")

                    Dim strEntryType As String

                    If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then
                        strEntryType = " Challan "
                    Else
                        strEntryType = ""
                    End If

                    p(2) = New ReportParameter("ReportOptions", "As On Date : " & Format(dtpAsOnDate.Value, "dd-MM-yyyy") & strEntryType)
                    p(3) = New ReportParameter("ReportYear", "Year : " & ObjInfoCtl.strYearShortName)

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_CITYWISE_CUSTOMERWISE_OUTSTANDING", dtbReportData))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If


                oTemp.TruncateTable("tmpCitySequence")

                btyEntryType = CONST_ENTRYTYPE_LEGAL
                Call SetEntryType(btyEntryType)

                Call ResetControl()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Help Button Click "

    'Private Sub btnCustomerHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCustomerHelp.Click

    '    If dtbCustomer.Rows.Count > 0 Then

    '        pnlHelpGrid.Visible = True
    '        pnlHelpGrid.BringToFront()

    '        bolCityHelp = False
    '        bolCustomerHelp = True
    '        bolCompanyHelp = False

    '        rdoEnglishSearch.Checked = True

    '        SearchControl.dtTable = dtbCustomer
    '        SearchControl.HelpField = "CustomerName"
    '        SearchControl.LoadDataTableData = True
    '        SearchControl.SearchGridNew.Columns(0).Visible = False
    '        SearchControl.SearchGridNew.Columns(2).DefaultCellStyle.Font = GujFont
    '        SearchControl.txtSearch.Text = ""
    '        SearchControl.txtSearch.Focus()
    '        lblHelpName.Text = "Customer Help"

    '    Else
    '        Call MsgBox("No Records Found for Customer...!!!")
    '        Exit Sub
    '    End If


    'End Sub

    Private Sub btnCityHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCityHelp.Click

        If dtbCity.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCityHelp = True
            bolCustomerHelp = False
            bolCompanyHelp = False


            SearchControl.dtTable = dtbCity
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"

        Else
            Call MsgBox("No Records Found for City...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolCustomerHelp = False
            bolCompanyHelp = True


            SearchControl.dtTable = dtbCompany
            SearchControl.HelpField = "CompanyName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Company Help"

        Else
            Call MsgBox("No Records Found for Company...!!!")
            Exit Sub
        End If

    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCityHelp Then

            'lstSelectedCity.Items.Add(r(1))
            dgCity.Rows.Add(1)
            dgCity.Item(0, dgCity.RowCount - 1).Value = r(0)
            dgCity.Item(1, dgCity.RowCount - 1).Value = r(1)

            'strSelectedCity.Append(" ," & r(0))
            dtbCustomer = oCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Dim intLoop As Integer

            For intLoop = 0 To dtbCustomer.Rows.Count - 1
                dgCustomer.Rows.Add(1)
                dgCustomer.Item(0, dgCustomer.RowCount - 1).Value = dtbCustomer.Rows(intLoop)("CustomerCode")
                dgCustomer.Item(1, dgCustomer.RowCount - 1).Value = dtbCustomer.Rows(intLoop)("CustomerName")
                dgCustomer.Item(2, dgCustomer.RowCount - 1).Value = dtbCustomer.Rows(intLoop)("CityName")
            Next

            btnCityHelp.Focus()

            'ElseIf bolCustomerHelp Then

            '    'lstSelectedCustomer.Items.Add(r(1))
            '    dgCustomer.Rows.Add(1)
            '    dgCustomer.Item(0, dgCustomer.RowCount - 1).Value = r(0)
            '    dgCustomer.Item(1, dgCustomer.RowCount - 1).Value = r(1)


            '    'strSelectedCustomer.Append(" ," & r(0))

            '    btnCustomerHelp.Focus()

        ElseIf bolCompanyHelp Then

            'lstSelectedCompany.Items.Add(r(1))
            dgCompany.Rows.Add(1)
            dgCompany.Item(0, dgCompany.RowCount - 1).Value = r(0)
            dgCompany.Item(1, dgCompany.RowCount - 1).Value = r(1)

            strSelectedCompany.Append(" ," & r(0))
            btnCompanyHelp.Focus()

        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


    End Sub

#End Region

    Private Sub dgCustomer_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgCustomer.KeyDown
        Dim intSelectedCode As Integer
        If e.KeyCode = Keys.Delete Then

            intSelectedCode = CInt(Me.dgCustomer.Item(0, dgCustomer.CurrentRow.Index).Value)
            If intSelectedCode > 0 Then
                dgCustomer.Rows.Remove(dgCustomer.CurrentRow)
            End If

        End If
    End Sub
End Class
