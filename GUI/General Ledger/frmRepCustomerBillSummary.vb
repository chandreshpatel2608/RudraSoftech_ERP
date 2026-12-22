#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepCustomerBillSummary
    Inherits frmParent

#Region " Private Properties & Methods "
    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account

    Dim dtbCompany As DataTable
    Dim dtbAccount As DataTable

    Dim bolCompanyHelp As Boolean = False
    Dim bolAccountHelp As Boolean = False

    Dim btyEntryType As Byte

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim dblSalesTotal As Double
    Dim dblSalesReturnTotal As Double
    Dim dblReceiptTotal As Double
    Dim dblOpeningBalance As Double

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbAccount = oAccountData.SelectAccountsWithNetLedger(ObjInfoCtl.YearCode, ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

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
            Me.BackColor = Drawing.Color.LightGray
            Me.pnlSelection.BackColor = Drawing.Color.LightGray


            btyEntryType = btyPassEntryType
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlSelection.BackColor = Drawing.Color.RosyBrown


            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = ObjInfoCtl.datYearEndDate

            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            dblSalesTotal = 0
            dblSalesReturnTotal = 0
            dblReceiptTotal = 0
            dblOpeningBalance = 0

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Get Report Data "

    Private Sub GetLegalAccountStatement()

        Dim strSelectedCompany As String
        Dim strSelectedAccount As String

        Try

            strSQL = New System.Text.StringBuilder

            If txtCompany.Tag = 0 Then
                strSelectedCompany = "Select Code From mstCompany"
            Else
                strSelectedCompany = txtCompany.Tag
            End If

            If txtAccount.Tag = 0 Then
                strSelectedAccount = "SELECT Code from mstCustomer "
            Else
                strSelectedAccount = txtAccount.Tag
            End If

            strSQL.Append("SELECT  FinalSource.SequenceNo, " & _
                          "        FinalSource.CompanyName, " & _
                          "        FinalSource.CustomerName, " & _
                          "        FinalSource.CustomerAddress1, " & _
                          "        FinalSource.CustomerAddress2, " & _
                          "        FinalSource.CustomerCity, " & _
                          "        FinalSource.CustomerPhoneNo, " & _
                          "        FinalSource.CustomerMobileNo, " & _
                          "        FinalSource.DocumentDate, " & _
                          "        FinalSource.DocumentNo, " & _
                          "        FinalSource.DiscountAmount, " & _
                          "        FinalSource.NetAmount, " & _
                          "        FinalSource.ItemName, " & _
                          "        FinalSource.Quantity, " & _
                          "        FinalSource.NetRate, " & _
                          "        FinalSource.Amount, " & _
                          "         ISNULL(( SELECT  ISNULL(SUM((CASE WHEN stmLedger.NTType = 1  THEN Amount ELSE Amount * -1 END)),0) " & _
                          "                 FROM    stmLedger " & _
                          "                 WHERE   stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                         And stmLedger.DocumentDate < '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' " & _
                          "                         And stmLedger.CompanyCode = " & txtCompany.Tag & " " & _
                          "                         And stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "                         And stmLedger.AccountCode = FinalSource.AccountCode) ,0) + " & _
                          "         ISNULL(( SELECT  ISNULL(SUM((CASE WHEN stmLedger.NTType = 1  THEN Amount ELSE Amount * -1 END)),0) " & _
                          "                 FROM    stmLedger " & _
                          "                 WHERE   stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                         And stmLedger.CompanyCode = " & txtCompany.Tag & " " & _
                          "                         And stmLedger.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "                         And stmLedger.AccountCode = FinalSource.AccountCode) ,0) + " & _
                          "         ISNULL(( SELECT  ISNULL(SUM((CASE WHEN stmLedgerDuplicate.NTType = 1  THEN Amount ELSE Amount * -1 END)),0) " & _
                          "                 FROM    stmLedgerDuplicate " & _
                          "                 WHERE   " & btyEntryType & " = 1 AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                         And stmLedgerDuplicate.CompanyCode = " & txtCompany.Tag & " " & _
                          "                         And stmLedgerDuplicate.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                          "                         And stmLedgerDuplicate.AccountCode = FinalSource.AccountCode) ,0) + " & _
                          "         ISNULL(( SELECT  ISNULL(SUM((CASE WHEN stmLedgerDuplicate.NTType = 1  THEN Amount ELSE Amount * -1 END)),0) " & _
                          "                 FROM    stmLedgerDuplicate " & _
                          "                 WHERE   " & btyEntryType & " = 1 AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                         And stmLedgerDuplicate.DocumentDate < '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' " & _
                          "                         And stmLedgerDuplicate.CompanyCode = " & txtCompany.Tag & " " & _
                          "                         And stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                          "                         And stmLedgerDuplicate.AccountCode = FinalSource.AccountCode) ,0) As OpeningBalance, " & _
                          "         ISNULL(( SELECT  ISNULL(SUM((CASE WHEN stmLedger.NTType = 1  THEN Amount ELSE Amount * -1 END)),0) " & _
                          "                 FROM    stmLedger " & _
                          "                 WHERE   stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                         And stmLedger.DocumentDate <= '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                          "                         And stmLedger.CompanyCode = " & txtCompany.Tag & " " & _
                          "                         And stmLedger.AccountCode = FinalSource.AccountCode) ,0) + " & _
                          "         ISNULL(( SELECT  ISNULL(SUM((CASE WHEN stmLedgerDuplicate.NTType = 1  THEN Amount ELSE Amount * -1 END)),0) " & _
                          "                 FROM    stmLedgerDuplicate " & _
                          "                 WHERE   " & btyEntryType & " = 1 AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "                         And stmLedgerDuplicate.DocumentDate <= '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                          "                         And stmLedgerDuplicate.CompanyCode = " & txtCompany.Tag & " " & _
                          "                         And stmLedgerDuplicate.AccountCode = FinalSource.AccountCode) ,0) As NetLedger  " & _
                          "FROM    ( ")

            strSQL.Append("select	1 As SequenceNo, " & _
                          "         ISNULL(mstCustomer.Code,0) as AccountCode, " & _
                          "         ISNULL(mstCompany.Name,'') as CompanyName, " & _
                          "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                          "         ISNULL(mstCustomer.Address1,'') As CustomerAddress1, " & _
                          "         ISNULL(mstCustomer.Address2,'') As CustomerAddress2, " & _
                          "         ISNULL(mstCity.Name,'') As CustomerCity, " & _
                          "         ISNULL(mstCustomer.PhoneNo,'') As CustomerPhoneNo, " & _
                          "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "         tranSalesHeader.DocumentDate As DocumentDate,  " & _
                          "         tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix  As DocumentNo, " & _
                          "         tranSalesHeader.DiscountAmount, " & _
                          "         tranSalesHeader.NetAmount, " & _
                          "         ISNULL(mstTagItem.Name,mstItem.Name) As ItemName, " & _
                          "         tranSalesDetail.Quantity, " & _
                          "         tranSalesDetail.NetRate,  " & _
                          "         tranSalesDetail.Amount  " & _
                          "FROM     tranSalesHeader " & _
                          "         LEFT JOIN tranSalesDetail On tranSalesHeader.Code = tranSalesDetail.HeaderCode " & _
                          "         LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                          "         LEFT JOIN mstItem On tranSalesDetail.ItemCode = mstItem.Code " & _
                          "         LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                          "         LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                          "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                          "WHERE    tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' And " & _
                          "         tranSalesDetail.IsReturnItem = 0 And " & _
                          "         tranSalesHeader.Yearcode = " & ObjInfoCtl.YearCode & " And " & _
                          "         tranSalesHeader.CompanyCode In (" & strSelectedCompany & ") AND " & _
                          "         tranSalesHeader.CustomerCode In (" & strSelectedAccount & ") AND " & _
                          "         tranSalesHeader.SalesType = 1 " & _
                          "UNION ALL " & _
                          "select	2 As SequenceNo, " & _
                          "         ISNULL(mstCustomer.Code,0) as AccountCode, " & _
                          "         ISNULL(mstCompany.Name,'') as CompanyName, " & _
                          "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                          "         ISNULL(mstCustomer.Address1,'') As CustomerAddress1, " & _
                          "         ISNULL(mstCustomer.Address2,'') As CustomerAddress2, " & _
                          "         ISNULL(mstCity.Name,'') As CustomerCity, " & _
                          "         ISNULL(mstCustomer.PhoneNo,'') As CustomerPhoneNo, " & _
                          "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "         tranSalesHeader.DocumentDate,  " & _
                          "         tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix  As DocumentNo, " & _
                          "         tranSalesHeader.DiscountAmount, " & _
                          "         tranSalesHeader.NetAmount*-1 As NetAmount, " & _
                          "         ISNULL(mstTagItem.Name,mstItem.Name) As ItemName, " & _
                          "         tranSalesDetail.Quantity*-1 As Quantity, " & _
                          "         tranSalesDetail.NetRate, " & _
                          "         tranSalesDetail.Amount*-1  As Amount " & _
                          "FROM	    tranSalesHeader " & _
                          "         LEFT JOIN tranSalesDetail On tranSalesHeader.Code = tranSalesDetail.HeaderCode " & _
                          "         LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                          "         LEFT JOIN mstItem On tranSalesDetail.ItemCode = mstItem.Code " & _
                          "         LEFT JOIN mstCustomer On tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                          "         LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                          "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                          "WHERE    tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' And " & _
                          "         tranSalesDetail.IsReturnItem = 1 And " & _
                          "         tranSalesHeader.Yearcode = " & ObjInfoCtl.YearCode & " And " & _
                          "         tranSalesHeader.CompanyCode In (" & strSelectedCompany & ") AND " & _
                          "         tranSalesHeader.CustomerCode In (" & strSelectedAccount & ") AND " & _
                          "         tranSalesHeader.SalesType = 1 " & _
                          "UNION ALL " & _
                          "select	3 As SequenceNo, " & _
                          "         ISNULL(mstCustomer.Code,0) as AccountCode, " & _
                          "         ISNULL(mstCompany.Name,'') as CompanyName, " & _
                          "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                          "         ISNULL(mstCustomer.Address1,'') As CustomerAddress1, " & _
                          "         ISNULL(mstCustomer.Address2,'') As CustomerAddress2, " & _
                          "         ISNULL(mstCity.Name,'') As CustomerCity, " & _
                          "         ISNULL(mstCustomer.PhoneNo,'') As CustomerPhoneNo, " & _
                          "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "         tranCashEntry.DocumentDate,  " & _
                          "         tranCashEntry.DocumentNoPrefix+''+tranCashEntry.DocumentNo+''+tranCashEntry.DocumentNoSufix  As DocumentNo, " & _
                          "         0 As DiscountAmount, " & _
                          "         tranCashEntry.Amount As NetAmount, " & _
                          "         tranCashEntry.Notes As ItemName, " & _
                          "         0 As Quantity, " & _
                          "         0 As NetRate, " & _
                          "         tranCashEntry.Amount As Amount  " & _
                          "FROM	    tranCashEntry " & _
                          "         LEFT JOIN mstCustomer On tranCashEntry.AccountCode = mstCustomer.Code " & _
                          "         LEFT JOIN mstCompany ON tranCashEntry.CompanyCode = mstCompany.Code " & _
                          "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                          "WHERE    tranCashEntry.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' And " & _
                          "         tranCashEntry.Yearcode = " & ObjInfoCtl.YearCode & " And " & _
                          "         tranCashEntry.CompanyCode In (" & strSelectedCompany & ") AND " & _
                          "         tranCashEntry.AccountCode In (" & strSelectedAccount & ") AND " & _
                          "         tranCashEntry.VoucherTypeCode = 401 " & _
                          "UNION ALL " & _
                          "select	3 As SequenceNo, " & _
                          "         ISNULL(mstCustomer.Code,0) as AccountCode, " & _
                          "         ISNULL(mstCompany.Name,'') as CompanyName, " & _
                          "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                          "         ISNULL(mstCustomer.Address1,'') As CustomerAddress1, " & _
                          "         ISNULL(mstCustomer.Address2,'') As CustomerAddress2, " & _
                          "         ISNULL(mstCity.Name,'') As CustomerCity, " & _
                          "         ISNULL(mstCustomer.PhoneNo,'') As CustomerPhoneNo, " & _
                          "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo,  " & _
                          "         tranBankEntry.DocumentDate,  " & _
                          "         tranBankEntry.DocumentNoPrefix+''+tranBankEntry.DocumentNo+''+tranBankEntry.DocumentNoSufix  As DocumentNo, " & _
                          "         0 As DiscountAmount, " & _
                          "         tranBankEntry.Amount As NetAmount, " & _
                          "         tranBankEntry.ChequeNo As ItemName, " & _
                          "         0 As Quantity, " & _
                          "         0 As NetRate, " & _
                          "         tranBankEntry.Amount As Amount  " & _
                          "from	    tranBankEntry " & _
                          "         LEFT JOIN mstCustomer On tranBankEntry.AccountCode = mstCustomer.Code " & _
                          "         LEFT JOIN mstCompany ON tranBankEntry.CompanyCode = mstCompany.Code " & _
                          "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                          "WHERE    tranBankEntry.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' And " & _
                          "         tranBankEntry.Yearcode = " & ObjInfoCtl.YearCode & " And " & _
                          "         tranBankEntry.CompanyCode In (" & strSelectedCompany & ") AND " & _
                          "         tranBankEntry.AccountCode In (" & strSelectedAccount & ") AND " & _
                          "         tranBankEntry.VoucherTypeCode = 301")

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then

                strSQL.Append(" UNION ALL " & _
                              "SELECT	1 As SequenceNo, " & _
                              "         ISNULL(mstCustomer.Code,0) as AccountCode, " & _
                              "         ISNULL(mstCompany.Name,'') as CompanyName, " & _
                              "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                              "         ISNULL(mstCustomer.Address1,'') As CustomerAddress1, " & _
                              "         ISNULL(mstCustomer.Address2,'') As CustomerAddress2, " & _
                              "         ISNULL(mstCity.Name,'') As CustomerCity, " & _
                              "         ISNULL(mstCustomer.PhoneNo,'') As CustomerPhoneNo, " & _
                              "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                              "         tranSalesHeaderI.DocumentDate,  " & _
                              "         tranSalesHeaderI.DocumentNoPrefix+''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix  As DocumentNo, " & _
                              "         tranSalesHeaderI.DiscountAmount, " & _
                              "         tranSalesHeaderI.NetAmount, " & _
                              "         ISNULL(mstTagItem.Name,mstItem.Name) As ItemName, " & _
                              "         tranSalesDetailI.Quantity, " & _
                              "         tranSalesDetailI.NetRate,  " & _
                              "         tranSalesDetailI.Amount " & _
                              "from     tranSalesHeaderI " & _
                              "         LEFT JOIN tranSalesDetailI On tranSalesHeaderI.Code = tranSalesDetailI.HeaderCode " & _
                              "         LEFT JOIN mstTagItem ON tranSalesDetailI.TagItemCode = mstTagItem.Code " & _
                              "         LEFT JOIN mstItem On tranSalesDetailI.ItemCode = mstItem.Code " & _
                              "         LEFT JOIN mstCustomer On tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                              "         LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code " & _
                              "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                              "WHERE    tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' And " & _
                              "         tranSalesDetailI.IsReturnItem = 0 And " & _
                              "         tranSalesHeaderI.Yearcode = " & ObjInfoCtl.YearCode & " And " & _
                              "         tranSalesHeaderI.CompanyCode In (" & strSelectedCompany & ") AND " & _
                              "         tranSalesHeaderI.CustomerCode In (" & strSelectedAccount & ") AND " & _
                              "         tranSalesHeaderI.SalesType = 1 " & _
                              "UNION ALL " & _
                              "SELECT	2 As SequenceNo, " & _
                              "         ISNULL(mstCustomer.Code,0) as AccountCode, " & _
                              "         ISNULL(mstCompany.Name,'') as CompanyName, " & _
                              "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                              "         ISNULL(mstCustomer.Address1,'') As CustomerAddress1, " & _
                              "         ISNULL(mstCustomer.Address2,'') As CustomerAddress2, " & _
                              "         ISNULL(mstCity.Name,'') As CustomerCity, " & _
                              "         ISNULL(mstCustomer.PhoneNo,'') As CustomerPhoneNo, " & _
                              "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                              "         tranSalesHeaderI.DocumentDate,  " & _
                              "         tranSalesHeaderI.DocumentNoPrefix+''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix  As DocumentNo, " & _
                              "         tranSalesHeaderI.DiscountAmount, " & _
                              "         tranSalesHeaderI.NetAmount*-1 As NetAmount, " & _
                              "         ISNULL(mstTagItem.Name,mstItem.Name) As ItemName, " & _
                              "         tranSalesDetailI.Quantity*-1 As Quantity, " & _
                              "         tranSalesDetailI.NetRate, " & _
                              "         tranSalesDetailI.Amount*-1 As Amount " & _
                              "FROM	    tranSalesHeaderI " & _
                              "         LEFT JOIN tranSalesDetailI On tranSalesHeaderI.Code = tranSalesDetailI.HeaderCode " & _
                              "         LEFT JOIN mstTagItem ON tranSalesDetailI.TagItemCode = mstTagItem.Code " & _
                              "         LEFT JOIN mstItem On tranSalesDetailI.ItemCode = mstItem.Code " & _
                              "         LEFT JOIN mstCustomer On tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                              "         LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code " & _
                              "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                              "WHERE    tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' And " & _
                              "         tranSalesDetailI.IsReturnItem = 1 And " & _
                              "         tranSalesHeaderI.Yearcode = " & ObjInfoCtl.YearCode & " And " & _
                              "         tranSalesHeaderI.CompanyCode In (" & strSelectedCompany & ") AND " & _
                              "         tranSalesHeaderI.CustomerCode In (" & strSelectedAccount & ") AND " & _
                              "         tranSalesHeaderI.SalesType = 1 " & _
                              "UNION ALL " & _
                              "select	3 As SequenceNo, " & _
                              "         ISNULL(mstCustomer.Code,0) as AccountCode, " & _
                              "         ISNULL(mstCompany.Name,'') as CompanyName, " & _
                              "         ISNULL(mstCustomer.Name,'') As CustomerName, " & _
                              "         ISNULL(mstCustomer.Address1,'') As CustomerAddress1, " & _
                              "         ISNULL(mstCustomer.Address2,'') As CustomerAddress2, " & _
                              "         ISNULL(mstCity.Name,'') As CustomerCity, " & _
                              "         ISNULL(mstCustomer.PhoneNo,'') As CustomerPhoneNo, " & _
                              "         ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                              "         tranCashEntry.DocumentDate,  " & _
                              "         tranCashEntry.DocumentNoPrefix+''+tranCashEntry.DocumentNo+''+tranCashEntry.DocumentNoSufix  As DocumentNo, " & _
                              "         0 As DiscountAmount, " & _
                              "         tranCashEntry.Amount As NetAmount, " & _
                              "         tranCashEntry.Notes As ItemName, " & _
                              "         0 As Quantity, " & _
                              "         0 As NetRate, " & _
                              "         tranCashEntry.Amount As Amount " & _
                              "from	    tranCashEntry " & _
                              "         LEFT JOIN mstCustomer On tranCashEntry.AccountCode = mstCustomer.Code " & _
                              "         LEFT JOIN mstCompany ON tranCashEntry.CompanyCode = mstCompany.Code " & _
                              "         LEFT JOIN mstCity On mstCustomer.CityCode = mstCity.Code " & _
                              "WHERE    tranCashEntry.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' And '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' And " & _
                              "         tranCashEntry.Yearcode = " & ObjInfoCtl.YearCode & " And " & _
                              "         tranCashEntry.CompanyCode In (" & strSelectedCompany & ") AND " & _
                              "         tranCashEntry.AccountCode In (" & strSelectedAccount & ") AND " & _
                              "         tranCashEntry.VoucherTypeCode = 403 ")

            End If

            strSQL.Append(" ) As FinalSource Order by FinalSource.SequenceNo, FinalSource.DocumentDate ASC")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            If dtbReportData.Rows.Count > 0 Then

                dblSalesTotal = Format((From p As DataRow In dtbReportData.Rows _
                                                   Where p("SequenceNo") = 1 _
                                                Select CType(p("Amount"), Double)).Sum(), "#0.00")

                dblSalesReturnTotal = Format((From p As DataRow In dtbReportData.Rows _
                                                   Where p("SequenceNo") = 2 _
                                                Select CType(p("Amount"), Double)).Sum(), "#0.00")

                dblReceiptTotal = Format((From p As DataRow In dtbReportData.Rows _
                                                   Where p("SequenceNo") = 3 _
                                                Select CType(p("Amount"), Double)).Sum(), "#0.00")

                dblOpeningBalance = dtbReportData.Rows(0)("OpeningBalance")

            Else
                dblSalesTotal = 0
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region


#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        Try
            picWaiting.Visible = True
            StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
            Me.Refresh()
            If txtAccount.Tag <> 0 Then
                Call GetLegalAccountStatement()
            Else
                Call MsgBox("Please Select Customer Account ...!", MsgBoxStyle.Information, Me.Text)
                btnAccountHelp.Focus()
                Exit Sub
            End If

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_CUSTOMERBILL_SUMMARY.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_CUSTOMERBILL_SUMMARY.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_CUSTOMERBILL_SUMMARY.rdlc"
                    End If

                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_CUSTOMERBILL_SUMMARY.rdlc"

                    Dim p As ReportParameter() = New ReportParameter(6) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "Customer Bill Summary")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    p(3) = New ReportParameter("SalesTotal", dblSalesTotal)
                    p(4) = New ReportParameter("SalesReturnTotal", dblSalesReturnTotal)
                    p(5) = New ReportParameter("ReceiptTotal", dblReceiptTotal)
                    p(6) = New ReportParameter("OpeningBalance", dblOpeningBalance)

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_GL_CUSTOMER_BILL_SUMMARY", dtbReportData))
                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False
                StatusLabelInstruction.Text = ""
                Me.Refresh()

                Call ResetControl()


            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Help Button Click "


    Private Sub btnCityHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAccountHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        bolAccountHelp = True
        bolCompanyHelp = False


        SearchControl.dtTable = dtbAccount
        SearchControl.HelpField = "AccountName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Account Help"


    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click


        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        bolAccountHelp = False
        bolCompanyHelp = True


        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Company Help"


    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolAccountHelp Then

            txtAccount.Tag = r(0)
            txtAccount.Text = r(1)

        ElseIf bolCompanyHelp Then

            txtCompany.Tag = r(0)
            txtCompany.Text = r(1)

            btnAccountHelp.Focus()

        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


    End Sub

#End Region

End Class