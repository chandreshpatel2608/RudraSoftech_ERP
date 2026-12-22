#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepSupOutStanding
    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer

    Dim oCustomerGroupData As New Business.CustomerGroup
    Dim oCustomerGroupEnt As New Entities.CustomerGroup

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim oData As New Business.Supplier
    Dim oEnt As New Entities.Supplier
    Dim dtbSup As New DataTable
    Dim dtbCity As New DataTable
    Dim dtbCustomerGroup As New DataTable

    Dim btyEntryType As Byte

    Dim bolCompanyHelp As Boolean = False
    Dim bolAgentHelp As Boolean = False
    Dim bolCustomerHelp As Boolean = False
    Dim bolCityHelp As Boolean = False
    Dim bolCustomerGroupHelp As Boolean = False

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try


            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbSup = oData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            Call ResetControl()

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me


            .dtpAsOnDate.Text = Format(Date.Today, "dd/MM/yyyy") 
            .txtCustomer.Name = ""
            .txtCustomer.Tag = 0 
            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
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
            Me.Panel1.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack() 
        If bolCustomerHelp Then
            txtCustomer.Tag = 0
            txtCustomer.Text = ""
        End If

        If bolCityHelp Then
            txtCity.Tag = 0
            txtCity.Text = ""
        End If


        If bolCompanyHelp Then
            txtCompany.Tag = 0
            txtCompany.Text = ""

        End If 

    End Sub

    Private Sub txtCity_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCity.KeyUp
        If e.KeyCode <> Keys.Tab And txtCity.Text <> "" Then


            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCompanyHelp = False
            bolCustomerHelp = False
            bolAgentHelp = False
            bolCityHelp = True
            bolCustomerGroupHelp = False


            SearchControl.dtTable = ObjInfoCtl.dtbCityHelp
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = txtCity.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"

        End If
    End Sub 
    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        bolCompanyHelp = True
        bolCustomerHelp = False
        bolAgentHelp = False
        bolCityHelp = False
        bolCustomerGroupHelp = False

        SearchControl.dtTable = dtbCompany
        SearchControl.HelpField = "CompanyName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Company Help"

    End Sub


    Private Sub btnCustomerHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCustomerHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
        bolCompanyHelp = False
        bolCustomerHelp = True
        bolAgentHelp = False
        bolCityHelp = False
        bolCustomerGroupHelp = False

        SearchControl.dtTable = dtbSup
        SearchControl.HelpField = "SupplierName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False
        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Supplier Help"

    End Sub



     

#End Region

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then
            txtCompany.Text = r(1)
            txtCompany.Tag = r(0)

            dtpAsOnDate.Focus()
        End If
        If bolCustomerHelp Then
            txtCustomer.Tag = r(0)
            txtCustomer.Text = r(1) 
        End If 

        If bolCityHelp Then
            txtCity.Tag = r(0)
            txtCity.Text = r(1)
            txtCustomer.Focus()
        End If 
        pnlHelpGrid.Visible = False

    End Sub
#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        picWaiting.Visible = True
        StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
        Me.Refresh()

        Try
            'If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
            '    Call PrintSummary()
            'Else
            Call PrintDetail()
            'End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Summary Report "

    Private Sub PrintSummary()

        Dim strSql As String
        Dim dtbSummary As DataTable
        Dim oGetReportData As New Business.GetRecordSet


        Try


            strSql = "SELECT    FinalSource.CustomerName As CustomerName, " & _
                     "          FinalSource.CustomerCityName As CustomerCityName, " & _
                     "          FinalSource.CustomerMobileNo As CustomerMobileNo, " & _
                     "          FinalSource.CustomerPhoneNo As CustomerPhoneNo, " & _
                     "          FinalSource.AgentName As AgentName, " & _
                     "          FinalSource.AgentCityName As AgentCityName, " & _
                     "          FinalSource.AgentMobileNo As AgentMobileNo, " & _
                     "          FinalSource.AgentPhoneNo As AgentPhoneNo, " & _
                     "          Convert(Decimal(10,2), ABS(SUM(FinalSource.Amount))) As Amount, " & _
                     "          Convert(Decimal(10,2), SUM(FinalSource.Amount)) As PureLedger, " & _
                     "          (CASE WHEN SUM(FinalSource.Amount) > 0 THEN 'Cr.' ELSE 'Dr.' END) As DrCr " & _
                     "FROM      ( " & _
                     "          SELECT      ISNULL(mstSupplier.Name,'') As CustomerName, " & _
                     "                      ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                     "                      ISNULL(mstSupplier.MobileNo,'') As CustomerMobileNo, " & _
                     "                      ISNULL(mstSupplier.PhoneNo,'') As CustomerPhoneNo, " & _
                     "                      ISNULL(mstAgent.Name,'') As AgentName, " & _
                     "                      ISNULL(AgentCity.Name,'') As AgentCityName, " & _
                     "                      ISNULL(mstAgent.MobileNo,'') As AgentMobileNo, " & _
                     "                      ISNULL(mstAgent.PhoneNo,'') As AgentPhoneNo, " & _
                     "                      SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount*-1 END)) As Amount " & _
                     "          FROM        stmLedger " & _
                     "                      INNER JOIN mstSupplier On stmLedger.AccountCode = mstSupplier.Code  " & _
                     "                      LEFT JOIN mstAgent On mstSupplier.AgentCode = mstAgent.Code  " & _
                     "                      LEFT JOIN mstCity on mstSupplier.Citycode = mstCity.Code " & _
                     "                      LEFT JOIN mstCity AgentCity on mstAgent.Citycode = AgentCity.Code " & _
                     "          WHERE       stmLedger.Yearcode = " & ObjInfoCtl.YearCode & " "

            If txtCustomer.Tag <> 0 Then
                strSql = strSql & "  AND mstSupplier.Code = " & txtCustomer.Tag & " "
            End If
            If txtCompany.Tag <> 0 Then
                strSql = strSql & "  AND stmLedger.CompanyCode = " & txtCompany.Tag & " "
            End If

            strSql = strSql & " AND stmLedger.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' " & _
                             " GROUP BY mstSupplier.Name, " & _
                             "          mstCity.Name, " & _
                             "          mstSupplier.MobileNo, " & _
                             "          mstSupplier.PhoneNo, " & _
                             "          mstAgent.Name, " & _
                             "          AgentCity.Name, " & _
                             "          mstAgent.MobileNo, " & _
                             "          mstAgent.PhoneNo " & _
                             "  UNION ALL " & _
                             "  SELECT  ISNULL(mstSupplier.Name,'') As CustomerName, " & _
                             "          ISNULL(mstCity.Name,'') As CustomerCityName, " & _
                             "          ISNULL(mstSupplier.MobileNo,'') As CustomerMobileNo, " & _
                             "          ISNULL(mstSupplier.PhoneNo,'') As CustomerPhoneNo, " & _
                             "          ISNULL(mstAgent.Name,'') As AgentName, " & _
                             "          ISNULL(AgentCity.Name,'') As AgentCityName, " & _
                             "          ISNULL(mstAgent.MobileNo,'') As AgentMobileNo, " & _
                             "          ISNULL(mstAgent.PhoneNo,'') As AgentPhoneNo, " & _
                             "          SUM((CASE WHEN stmLedgerDuplicate.NTType = 1 THEN Amount ELSE Amount*-1 END)) As Amount " & _
                             "  FROM    stmLedgerDuplicate " & _
                             "          INNER JOIN mstSupplier On stmLedgerDuplicate.AccountCode = mstSupplier.Code  " & _
                             "          LEFT JOIN mstAgent On mstSupplier.AgentCode = mstAgent.Code  " & _
                             "          LEFT JOIN mstCity on mstSupplier.Citycode = mstCity.Code " & _
                             "          LEFT JOIN mstCity AgentCity on mstAgent.Citycode = AgentCity.Code " & _
                             "  WHERE   1 = " & btyEntryType & " AND " & _
                             "          stmLedgerDuplicate.Yearcode = " & ObjInfoCtl.YearCode & " "



            If txtCustomer.Tag <> 0 Then
                strSql = strSql & "  AND mstSupplier.Code = " & txtCustomer.Tag & " "
            End If

            strSql = strSql & " AND stmLedgerDuplicate.Yearcode = " & ObjInfoCtl.YearCode & " " & _
                              " AND stmLedgerDuplicate.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' " & _
                              " GROUP BY mstSupplier.Name, " & _
                              "          mstCity.Name, " & _
                              "          mstSupplier.MobileNo, " & _
                              "          mstSupplier.PhoneNo, " & _
                              "          mstAgent.Name, " & _
                              "          AgentCity.Name, " & _
                              "          mstAgent.MobileNo, " & _
                              "          mstAgent.PhoneNo " & _
                              "          ) As FinalSource " & _
                              "GROUP BY  FinalSource.CustomerName, " & _
                              "          FinalSource.CustomerCityName, " & _
                              "          FinalSource.CustomerMobileNo, " & _
                              "          FinalSource.CustomerPhoneNo, " & _
                              "          FinalSource.AgentName, " & _
                              "          FinalSource.AgentCityName, " & _
                              "          FinalSource.AgentMobileNo, " & _
                              "          FinalSource.AgentPhoneNo " & _
                              "HAVING   SUM(FinalSource.Amount) <> 0 " & _
                              "ORDER BY FinalSource.AgentName, FinalSource.CustomerName ASC"

            dtbSummary = oGetReportData.OpenRecordSet(strSql)

            If dtbSummary.Rows.Count > 0 Then

                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_ACCOUNT_OUTSTANDING.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_ACCOUNT_OUTSTANDING.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_ACCOUNT_OUTSTANDING.rdlc"
                End If

                Dim p As ReportParameter() = New ReportParameter(2) {}

                p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                p(1) = New ReportParameter("ReportName", Me.Text)
                p(2) = New ReportParameter("ReportOptions", "As On Date : " & Format(CDate(dtpAsOnDate.Text), "dd-MM-yyyy"))

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_ACCOUNT_OUTSTANDING", dtbSummary))

                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()

            End If

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""
            Me.Refresh()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Detail Report "
    Private Sub PrintDetail()

        Dim strSql As String
        Dim dtbDetail As DataTable
        Dim oGetReportData As New Business.GetRecordSet

        Try
            strSql = "SELECT FinalSource.SequenceNo, " & _
                     "       FinalSource.SalesCode, " & _
                     "       FinalSource.CustomerCode, " & _
                     "       FinalSource.CustomerName, " & _
                     "       FinalSource.CustomerCityName, " & _
                     "       FinalSource.CustomerMobileNo, " & _
                     "       FinalSource.CustomerPhoneNo, " & _
                     "       FinalSource.AgentName, " & _
                     "       FinalSource.AgentCityName, " & _
                     "       FinalSource.AgentMobileNo, " & _
                     "       FinalSource.AgentPhoneNo, " & _
                     "       FinalSource.DocumentDate, " & _
                     "       FinalSource.DocumentNo, " & _
                     "       FinalSource.DebitAmount, " & _
                     "       FinalSource.CreditAmount, " & _
                     "       FinalSource.Days, " & _
                     "       FinalSource.Notes, " & _
                     "       (SELECT ISNULL(SUM(AccountBalance.NetAmount),0)  " & _
                     "        FROM  ( " & _
                     "               SELECT ISNULL(SUM((CASE WHEN stmLedger.NTType = 1  THEN Amount ELSE Amount * -1 END)),0) As NetAmount  " & _
                     "               FROM   stmLedger " & _
                     "               WHERE  stmLedger.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "                      And stmLedger.AccountCode = FinalSource.CustomerCode  " & _
                     "               UNION ALL " & _
                     "               SELECT ISNULL(SUM((CASE WHEN stmLedgerDuplicate.NTType = 1  THEN Amount ELSE Amount * -1 END)),0) As NetAmount  " & _
                     "               FROM   stmLedgerDuplicate " & _
                     "               WHERE  1 = " & btyEntryType & " AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                     "                      And stmLedgerDuplicate.AccountCode = FinalSource.CustomerCode  " & _
                     "              ) AS AccountBalance) As NetOutStandingAmount " & _
                     "FROM   ( "

            strSql = strSql & "SELECT	1 As SequenceNo, " & _
                     "          tranOpeningBalance.Code As SalesCode, " & _
                     "          ISNULL(mstSupplier.Code,0) As CustomerCode, " & _
                     "          ISNULL(mstSupplier.Name,'') As CustomerName, " & _
                     "          ISNULL(CustomerCity.Name,'') As CustomerCityName, " & _
                     "          ISNULL(mstSupplier.MobileNo,'') As CustomerMobileNo, " & _
                     "          ISNULL(mstSupplier.PhoneNo,'') As CustomerPhoneNo, " & _
                     "          ISNULL(mstAgent.Name,'') As AgentName, " & _
                     "          ISNULL(AgentCity.Name,'') As AgentCityName, " & _
                     "          ISNULL(mstAgent.MobileNo,'') As AgentMobileNo, " & _
                     "          ISNULL(mstAgent.PhoneNo,'') As AgentPhoneNo, " & _
                     "          tranOpeningBalance.DocumentDate As DocumentDate, " & _
                     "          'Opening Balance' As DocumentNo, " & _
                     "          tranOpeningBalance.Amount As DebitAmount, " & _
                     "          0 As CreditAmount, " & _
                     "          DateDiff(dd,tranOpeningBalance.DocumentDate, '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "') As Days, " & _
                     "          '' As Notes " & _
                     "FROM      tranOpeningBalance " & _
                     "          INNER JOIN mstSupplier ON tranOpeningBalance.AccountCode = mstSupplier.Code " & _
                     "          LEFT JOIN mstCity CustomerCity ON mstSupplier.CityCode = CustomerCity.Code " & _
                     "          LEFT JOIN mstAgent On mstSupplier.AgentCode = mstAgent.Code  " & _
                     "          LEFT JOIN mstCity AgentCity ON mstAgent.CityCode = AgentCity.Code " & _
                     "WHERE	    tranOpeningBalance.YearCode = (Select Top 1 Code From mstYear Order By Code ASC) " & _
                     "          AND tranOpeningBalance.CompanyCode = " & txtCompany.Tag & " " & _
                     "          AND tranOpeningBalance.Amount > ISNULL((SELECT  SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                     "                                                  From    mstSettlementAllocationDetail " & _
                     "                                                  Where   AgainstCode = tranOpeningBalance.Code),0) "
            If txtCustomer.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.Code = " & txtCustomer.Tag
            End If
            If txtCity.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.CityCode = " & txtCity.Tag
            End If

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSql = strSql & " And tranOpeningBalance.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE
            Else
                strSql = strSql & " And tranOpeningBalance.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL
            End If


            strSql = strSql & " UNION ALL " & _
                     "SELECT	1 As SequenceNo, " & _
                     "          tranPurchaseHeader.Code As SalesCode, " & _
                     "          ISNULL(mstSupplier.Code,0) As CustomerCode, " & _
                     "          ISNULL(mstSupplier.Name,'') As CustomerName, " & _
                     "          ISNULL(CustomerCity.Name,'') As CustomerCityName, " & _
                     "          ISNULL(mstSupplier.MobileNo,'') As CustomerMobileNo, " & _
                     "          ISNULL(mstSupplier.PhoneNo,'') As CustomerPhoneNo, " & _
                     "          ISNULL(mstAgent.Name,'') As AgentName, " & _
                     "          ISNULL(AgentCity.Name,'') As AgentCityName, " & _
                     "          ISNULL(mstAgent.MobileNo,'') As AgentMobileNo, " & _
                     "          ISNULL(mstAgent.PhoneNo,'') As AgentPhoneNo, " & _
                     "          tranPurchaseHeader.DocumentDate As DocumentDate, " & _
                     "          tranPurchaseHeader.DocumentNoPrefix+''+tranPurchaseHeader.DocumentNo+''+tranPurchaseHeader.DocumentNoSufix As DocumentNo, " & _
                     "          tranPurchaseHeader.NetAmount As DebitAmount, " & _
                     "          0 As CreditAmount, " & _
                     "          DateDiff(dd,tranPurchaseHeader.DocumentDate, '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "') As Days, " & _
                     "          '' As Notes " & _
                     "FROM      tranPurchaseHeader " & _
                     "          INNER JOIN mstSupplier ON tranPurchaseHeader.SupplierCode = mstSupplier.Code " & _
                     "          LEFT JOIN mstCity CustomerCity ON mstSupplier.CityCode = CustomerCity.Code " & _
                     "          LEFT JOIN mstAgent On mstSupplier.AgentCode = mstAgent.Code  " & _
                     "          LEFT JOIN mstCity AgentCity ON mstAgent.CityCode = AgentCity.Code " & _
                     "WHERE	    tranPurchaseHeader.DocumentDate <= '" & Format(CDate(dtpAsOnDate.Text), "yyyy-MM-dd") & "' " & _
                     "          AND tranPurchaseHeader.CompanyCode = " & txtCompany.Tag & " " & _
                     "          AND tranPurchaseHeader.NetAmount > ISNULL((SELECT  SUM(mstSettlementAllocationDetail.Amount) + SUM(mstSettlementAllocationDetail.KasarAmount) " & _
                     "                                                  From    mstSettlementAllocationDetail " & _
                     "                                                  Where   AgainstCode = tranPurchaseHeader.Code),0) "

            If txtCustomer.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.Code = " & txtCustomer.Tag
            End If

            If txtCity.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.CityCode = " & txtCity.Tag
            End If


            strSql = strSql & " UNION ALL " & _
                     "SELECT    2 As SequenceNo, " & _
                     "          mstSettlementallocationDetail.AgainstCode As SalesCode, " & _
                     "          ISNULL(mstSupplier.Code,0) As CustomerCode, " & _
                     "          ISNULL(mstSupplier.Name,'') As CustomerName, " & _
                     "          ISNULL(CustomerCity.Name,'') As CustomerCityName, " & _
                     "          ISNULL(mstSupplier.MobileNo,'') As CustomerMobileNo, " & _
                     "          ISNULL(mstSupplier.PhoneNo,'') As CustomerPhoneNo, " & _
                     "          ISNULL(mstAgent.Name,'') As AgentName, " & _
                     "          ISNULL(AgentCity.Name,'') As AgentCityName, " & _
                     "          ISNULL(mstAgent.MobileNo,'') As AgentMobileNo, " & _
                     "          ISNULL(mstAgent.PhoneNo,'') As AgentPhoneNo, " & _
                     "          tranCashEntry.DocumentDate AS DocumentDate, " & _
                     "          tranCashEntry.DocumentNoPrefix+''+tranCashEntry.DocumentNo+''+tranCashEntry.DocumentNoSufix As DocumentNo, " & _
                     "          0 As DebitAmount, " & _
                     "          mstSettlementAllocationDetail.Amount + mstSettlementAllocationDetail.KasarAmount As CreditAmount, " & _
                     "          0 As Days, " & _
                     "          'Cash' As Notes " & _
                     "FROM      mstSettlementAllocationDetail " & _
                     "          INNER JOIN tranCashEntry ON mstSettlementAllocationDetail.HeaderCode = tranCashEntry.Code  " & _
                     "          AND mstSettlementAllocationDetail.VoucherTypeCode = tranCashEntry.VoucherTypeCode " & _
                     "          INNER JOIN mstSupplier On tranCashEntry.AccountCode = mstSupplier.Code " & _
                     "          LEFT JOIN mstCity CustomerCity ON mstSupplier.CityCode = CustomerCity.Code " & _
                     "          LEFT JOIN mstAgent On mstSupplier.AgentCode = mstAgent.Code  " & _
                     "          LEFT JOIN mstCity AgentCity ON mstAgent.CityCode = AgentCity.Code " & _
                     "WHERE     1 = 1 "

            If txtCustomer.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.Code = " & txtCustomer.Tag
            End If

            If txtCity.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.CityCode = " & txtCity.Tag
            End If

            strSql = strSql & " UNION ALL " & _
                     "SELECT    2 As SequenceNo, " & _
                     "          mstSettlementallocationDetail.AgainstCode As SalesCode, " & _
                     "          ISNULL(mstSupplier.Code,0) As CustomerCode, " & _
                     "          ISNULL(mstSupplier.Name,'') As CustomerName, " & _
                     "          ISNULL(CustomerCity.Name,'') As CustomerCityName, " & _
                     "          ISNULL(mstSupplier.MobileNo,'') As CustomerMobileNo, " & _
                     "          ISNULL(mstSupplier.PhoneNo,'') As CustomerPhoneNo, " & _
                     "          ISNULL(mstAgent.Name,'') As AgentName, " & _
                     "          ISNULL(AgentCity.Name,'') As AgentCityName, " & _
                     "          ISNULL(mstAgent.MobileNo,'') As AgentMobileNo, " & _
                     "          ISNULL(mstAgent.PhoneNo,'') As AgentPhoneNo, " & _
                     "          tranBankEntry.DocumentDate AS DocumentDate, " & _
                     "          tranBankEntry.DocumentNoPrefix+''+tranBankEntry.DocumentNo+''+tranBankEntry.DocumentNoSufix As DocumentNo, " & _
                     "          0 As DebitAmount, " & _
                     "          mstSettlementAllocationDetail.Amount + mstSettlementAllocationDetail.KasarAmount As CreditAmount, " & _
                     "          0 As Days, " & _
                     "          (CASE WHEN tranBankEntry.Mode = " & BankReceiptPaymentType.Cheque & " THEN 'Cheque' +'-'+ tranBankEntry.ChequeNo ELSE 'Other' END) As Notes " & _
                     "FROM      mstSettlementAllocationDetail " & _
                     "          INNER JOIN tranBankEntry ON mstSettlementAllocationDetail.HeaderCode = tranBankEntry.Code  " & _
                     "          AND mstSettlementAllocationDetail.VoucherTypeCode = tranBankEntry.VoucherTypeCode " & _
                     "          INNER JOIN mstSupplier On tranBankEntry.AccountCode = mstSupplier.Code " & _
                     "          LEFT JOIN mstCity CustomerCity ON mstSupplier.CityCode = CustomerCity.Code " & _
                     "          LEFT JOIN mstAgent On mstSupplier.AgentCode = mstAgent.Code  " & _
                     "          LEFT JOIN mstCity AgentCity ON mstAgent.CityCode = AgentCity.Code " & _
                     "WHERE     1 = 1 "

            If txtCustomer.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.Code = " & txtCustomer.Tag
            End If

            If txtCity.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.CityCode = " & txtCity.Tag
            End If
            strSql = strSql & "UNION ALL SELECT    2 As SequenceNo, " & _
                             "          0 As SalesCode, " & _
                             "          ISNULL(mstSupplier.Code,0) As CustomerCode, " & _
                             "          ISNULL(mstSupplier.Name,'') As CustomerName, " & _
                             "          ISNULL(CustomerCity.Name,'') As CustomerCityName, " & _
                             "          ISNULL(mstSupplier.MobileNo,'') As CustomerMobileNo, " & _
                             "          ISNULL(mstSupplier.PhoneNo,'') As CustomerPhoneNo, " & _
                             "          ISNULL(mstAgent.Name,'') As AgentName, " & _
                             "          ISNULL(AgentCity.Name,'') As AgentCityName, " & _
                             "          ISNULL(mstAgent.MobileNo,'') As AgentMobileNo, " & _
                             "          ISNULL(mstAgent.PhoneNo,'') As AgentPhoneNo, " & _
                             "          tranCashEntry.DocumentDate AS DocumentDate, " & _
                             "          tranCashEntry.DocumentNoPrefix+''+tranCashEntry.DocumentNo+''+tranCashEntry.DocumentNoSufix As DocumentNo, " & _
                             "          0 As DebitAmount, " & _
                             "          tranCashEntry.Amount As CreditAmount, " & _
                             "          0 As Days, " & _
                             "          'Cash' As Notes " & _
                             "FROM      tranCashEntry " & _
                             "          INNER JOIN mstSupplier On tranCashEntry.AccountCode = mstSupplier.Code " & _
                             "          LEFT JOIN mstCity CustomerCity ON mstSupplier.CityCode = CustomerCity.Code " & _
                             "          LEFT JOIN mstAgent On mstSupplier.AgentCode = mstAgent.Code  " & _
                             "          LEFT JOIN mstCity AgentCity ON mstAgent.CityCode = AgentCity.Code " & _
                             "WHERE     tranCashEntry.Code NOT IN (Select HeaderCode From mstSettlementAllocationDetail) "

            If txtCustomer.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.Code = " & txtCustomer.Tag
            End If

            If txtCity.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.CityCode = " & txtCity.Tag
            End If
            strSql = strSql & " UNION ALL " & _
                              "SELECT    2 As SequenceNo, " & _
                              "          0 As SalesCode, " & _
                              "          ISNULL(mstSupplier.Code,0) As CustomerCode, " & _
                              "          ISNULL(mstSupplier.Name,'') As CustomerName, " & _
                              "          ISNULL(CustomerCity.Name,'') As CustomerCityName, " & _
                              "          ISNULL(mstSupplier.MobileNo,'') As CustomerMobileNo, " & _
                              "          ISNULL(mstSupplier.PhoneNo,'') As CustomerPhoneNo, " & _
                              "          ISNULL(mstAgent.Name,'') As AgentName, " & _
                              "          ISNULL(AgentCity.Name,'') As AgentCityName, " & _
                              "          ISNULL(mstAgent.MobileNo,'') As AgentMobileNo, " & _
                              "          ISNULL(mstAgent.PhoneNo,'') As AgentPhoneNo, " & _
                              "          tranBankEntry.DocumentDate AS DocumentDate, " & _
                              "          tranBankEntry.DocumentNoPrefix+''+tranBankEntry.DocumentNo+''+tranBankEntry.DocumentNoSufix As DocumentNo, " & _
                              "          0 As DebitAmount, " & _
                              "          tranBankEntry.Amount As CreditAmount, " & _
                              "          0 As Days, " & _
                              "          (CASE WHEN tranBankEntry.Mode = " & BankReceiptPaymentType.Cheque & " THEN 'Cheque' +'-'+ tranBankEntry.ChequeNo ELSE 'Other' END) As Notes " & _
                              "FROM      tranBankEntry " & _
                              "          INNER JOIN mstSupplier On tranBankEntry.AccountCode = mstSupplier.Code " & _
                              "          LEFT JOIN mstCity CustomerCity ON mstSupplier.CityCode = CustomerCity.Code " & _
                              "          LEFT JOIN mstAgent On mstSupplier.AgentCode = mstAgent.Code  " & _
                              "          LEFT JOIN mstCity AgentCity ON mstAgent.CityCode = AgentCity.Code " & _
                              "WHERE     tranBankEntry.Code NOT IN (Select HeaderCode From mstSettlementAllocationDetail) "

            If txtCustomer.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.Code = " & txtCustomer.Tag
            End If

            If txtCity.Tag <> 0 Then
                strSql = strSql & " And mstSupplier.CityCode = " & txtCity.Tag
            End If
            strSql = strSql & " ) As FinalSource ORDER BY FinalSource.AgentName, FinalSource.CustomerCityName"

            dtbDetail = oGetReportData.OpenRecordSet(strSql)

            If dtbDetail.Rows.Count > 0 Then

                Dim ShowViewer As New frmReportViewer

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_OUTSTANDING_CUSTOMERWISE.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_OUTSTANDING_CUSTOMERWISE.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_OUTSTANDING_CUSTOMERWISE.rdlc"
                End If


                Dim p As ReportParameter() = New ReportParameter(3) {}

                p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                p(1) = New ReportParameter("ReportName", Me.Text)
                p(2) = New ReportParameter("ReportOptions", "As On Date : " & Format(CDate(dtpAsOnDate.Text), "dd-MM-yyyy"))
                p(3) = New ReportParameter("NetLedger", 0)

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REP_OUTSTANDING_CUSTOMERWISE", dtbDetail))


                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            Else
                Call MsgBox("No Data Found...!!!")
            End If


            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""
            Me.Refresh()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region


End Class