#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmReportAccountStatement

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

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbAccount = oAccountData.SelectAllCustomerSupplierGeneralAccount(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)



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

         

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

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

#Region " Get Legal Account Statement "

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
                strSelectedAccount = "SELECT Code from mstAccount Where MasterTypeCode IN (1,2,3)"
            Else
                strSelectedAccount = txtAccount.Tag
            End If


            strSQL.Append("SELECT FinalSource.Sequence, " & _
                      "       FinalSource.AccountCode, " & _
                      "       FinalSource.CityName, " & _
                      "       FinalSource.AccountName, " & _
                      "       FinalSource.DocumentDate, " & _
                      "       FinalSource.DocumentNo, " & _
                      "       FinalSource.VoucherType, " & _
                      "       FinalSource.CompanyCode, " & _
                      "       FinalSource.CompanyName, " & _
                      "       FinalSource.Notes, " & _
                      "       SUM(FinalSource.Debit) As Debit, " & _
                      "       SUM(FinalSource.Credit) As Credit " & _
                      "FROM   ( ")

            strSQL.Append("Select   1 As Sequence, " & _
                          "         stmLedger.AccountCode, " & _
                          "         ISNULL(mstCity.Name,'') As CityName,  " & _
                          "         mstAccount.Name As AccountName, " & _
                          "         '" & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & "' aS DocumentDate, " & _
                          "         'Opening Balance' As DocumentNo, " & _
                          "         'Opening Balance' As VoucherType, " & _
                          "         SUM((Case When stmLedger.NTType = 0 Then stmLedger.Amount Else 0 End)) As Debit, " & _
                          "         SUM((Case When stmLedger.NTType = 1 Then stmLedger.Amount Else 0 End)) As Credit, " & _
                          "         stmLedger.CompanyCode,  " & _
                          "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "         '' As Notes  " & _
                          "FROM     stmLedger " & _
                          "         INNER JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code " & _
                          "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                          "         INNER JOIN mstCompany ON stmLedger.CompanyCode = mstCompany.Code " & _
                          "WHERE    stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "         AND stmLedger.Amount <> 0 " & _
                          "         AND stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "         AND stmLedger.CompanyCode IN (" & strSelectedCompany & ") " & _
                          "         AND stmLedger.AccountCode IN (" & strSelectedAccount & ") " & _
                          "         AND stmLedger.DocumentDate < '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "'  " & _
                          "GROUP BY stmLedger.AccountCode,  " & _
                          "         mstCity.Name,  " & _
                          "         mstAccount.Name,  " & _
                          "         stmLedger.CompanyCode, " & _
                          "         mstCompany.Name, " & _
                          "         stmLedger.Notes  " & _
                          "UNION ALL " & _
                          "Select   1 As Sequence, " & _
                          "         stmLedger.AccountCode, " & _
                          "         ISNULL(mstCity.Name,'') As CityName,  " & _
                          "         mstAccount.Name As AccountName, " & _
                          "         '" & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & "' aS DocumentDate, " & _
                          "         'Opening Balance' As DocumentNo, " & _
                          "         'Opening Balance' As VoucherType, " & _
                          "         SUM((Case When stmLedger.NTType = 0 Then stmLedger.Amount Else 0 End)) As Debit, " & _
                          "         SUM((Case When stmLedger.NTType = 1 Then stmLedger.Amount Else 0 End)) As Credit, " & _
                          "         stmLedger.CompanyCode,  " & _
                          "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "         '' As Notes  " & _
                          "FROM     stmLedger " & _
                          "         INNER JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code " & _
                          "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                          "         INNER JOIN mstCompany ON stmLedger.CompanyCode = mstCompany.Code " & _
                          "WHERE    stmLedger.YearCode = " & ObjInfoCtl.YearCode & " " & _
                          "         AND stmLedger.Amount <> 0 " & _
                          "         AND stmLedger.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "         AND stmLedger.CompanyCode IN (" & strSelectedCompany & ") " & _
                          "         AND stmLedger.AccountCode IN (" & strSelectedAccount & ") " & _
                          "GROUP BY stmLedger.AccountCode,  " & _
                          "         mstCity.Name,  " & _
                          "         mstAccount.Name,  " & _
                          "         stmLedger.CompanyCode, " & _
                          "         mstCompany.Name, " & _
                          "         stmLedger.Notes  " & _
                          "UNION ALL " & _
                          "Select   2 As Sequence,  " & _
                          "         stmLedger.AccountCode,  " & _
                          "         ISNULL(mstCity.Name,'') As CityName,  " & _
                          "         mstAccount.Name As AccountName,  " & _
                          "         stmLedger.DocumentDate,  " & _
                          "         stmLedger.DocumentNo,  " & _
                          "         ISNULL(stmVoucherType.Name,'') As VoucherType,  " & _
                          "         (Case When stmLedger.NTType = 0 Then stmLedger.Amount Else 0 End) As Debit,  " & _
                          "         (Case When stmLedger.NTType = 1 Then stmLedger.Amount Else 0 End) As Credit,  " & _
                          "         stmLedger.CompanyCode,  " & _
                          "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "         stmLedger.Notes  " & _
                          "FROM     stmLedger  " & _
                          "         INNER JOIN mstAccount On stmLedger.AccountCode = mstAccount.Code  " & _
                          "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                          "         INNER JOIN mstCompany ON stmLedger.CompanyCode = mstCompany.Code " & _
                          "         LEFT JOIN stmVoucherType On stmLedger.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = stmLedger.CompanyCode " & _
                          "WHERE    stmLedger.YearCode = " & ObjInfoCtl.YearCode & "   " & _
                          "         AND stmLedger.Amount <> 0 " & _
                          "         AND stmLedger.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                          "         AND stmLedger.CompanyCode IN (" & strSelectedCompany & ") " & _
                          "         AND stmLedger.AccountCode IN (" & strSelectedAccount & ") " & _
                          "         AND stmLedger.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' ")

            If btyEntryType = CONST_ENTRYTYPE_ILLEGAL Then

                strSQL.Append(" UNION ALL Select   1 As Sequence, " & _
                              "         stmLedgerDuplicate.AccountCode, " & _
                              "         ISNULL(mstCity.Name,'') As CityName,  " & _
                              "         mstAccount.Name As AccountName, " & _
                              "         '" & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & "' aS DocumentDate, " & _
                              "         'Opening Balance' As DocumentNo, " & _
                              "         'Opening Balance' As VoucherType, " & _
                              "         SUM((Case When stmLedgerDuplicate.NTType = 0 Then stmLedgerDuplicate.Amount Else 0 End)) As Debit, " & _
                              "         SUM((Case When stmLedgerDuplicate.NTType = 1 Then stmLedgerDuplicate.Amount Else 0 End)) As Credit, " & _
                              "         stmLedgerDuplicate.CompanyCode,  " & _
                              "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                              "         '' As Notes  " & _
                              "FROM     stmLedgerDuplicate " & _
                              "         INNER JOIN mstAccount On stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                              "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                              "         INNER JOIN mstCompany ON stmLedgerDuplicate.CompanyCode = mstCompany.Code " & _
                              "WHERE    stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                              "         AND stmLedgerDuplicate.Amount <> 0 " & _
                              "         AND stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                              "         AND stmLedgerDuplicate.CompanyCode IN (" & strSelectedCompany & ")" & _
                              "         AND stmLedgerDuplicate.AccountCode IN (" & strSelectedAccount & ") " & _
                              "         AND stmLedgerDuplicate.DocumentDate < '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "'  " & _
                              "GROUP BY stmLedgerDuplicate.AccountCode,  " & _
                              "         mstCity.Name,  " & _
                              "         mstAccount.Name,  " & _
                              "         stmLedgerDuplicate.CompanyCode, " & _
                              "         mstCompany.Name, " & _
                              "         stmLedgerDuplicate.Notes " & _
                              " UNION ALL Select   1 As Sequence, " & _
                              "         stmLedgerDuplicate.AccountCode, " & _
                              "         ISNULL(mstCity.Name,'') As CityName,  " & _
                              "         mstAccount.Name As AccountName, " & _
                              "         '" & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & "' aS DocumentDate, " & _
                              "         'Opening Balance' As DocumentNo, " & _
                              "         'Opening Balance' As VoucherType, " & _
                              "         SUM((Case When stmLedgerDuplicate.NTType = 0 Then stmLedgerDuplicate.Amount Else 0 End)) As Debit, " & _
                              "         SUM((Case When stmLedgerDuplicate.NTType = 1 Then stmLedgerDuplicate.Amount Else 0 End)) As Credit, " & _
                              "         stmLedgerDuplicate.CompanyCode,  " & _
                              "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                              "         '' As Notes  " & _
                              "FROM     stmLedgerDuplicate " & _
                              "         INNER JOIN mstAccount On stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                              "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                              "         INNER JOIN mstCompany ON stmLedgerDuplicate.CompanyCode = mstCompany.Code " & _
                              "WHERE    stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & " " & _
                              "         AND stmLedgerDuplicate.Amount <> 0 " & _
                              "         AND stmLedgerDuplicate.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                              "         AND stmLedgerDuplicate.CompanyCode IN (" & strSelectedCompany & ")" & _
                              "         AND stmLedgerDuplicate.AccountCode IN (" & strSelectedAccount & ") " & _
                              "GROUP BY stmLedgerDuplicate.AccountCode,  " & _
                              "         mstCity.Name,  " & _
                              "         mstAccount.Name,  " & _
                              "         stmLedgerDuplicate.CompanyCode, " & _
                              "         mstCompany.Name, " & _
                              "         stmLedgerDuplicate.Notes " & _
                              "UNION ALL " & _
                              "Select   2 As Sequence,  " & _
                              "         stmLedgerDuplicate.AccountCode,  " & _
                              "         ISNULL(mstCity.Name,'') As CityName,  " & _
                              "         mstAccount.Name As AccountName,  " & _
                              "         stmLedgerDuplicate.DocumentDate,  " & _
                              "         stmLedgerDuplicate.DocumentNo,  " & _
                              "         ISNULL(stmVoucherType.Name,'') As VoucherType,  " & _
                              "         (Case When stmLedgerDuplicate.NTType = 0 Then stmLedgerDuplicate.Amount Else 0 End) As Debit,  " & _
                              "         (Case When stmLedgerDuplicate.NTType = 1 Then stmLedgerDuplicate.Amount Else 0 End) As Credit,  " & _
                              "         stmLedgerDuplicate.CompanyCode,  " & _
                              "         ISNULL(mstCompany.Name,'') As CompanyName, " & _
                              "         stmLedgerDuplicate.Notes  " & _
                              "FROM     stmLedgerDuplicate  " & _
                              "         INNER JOIN mstAccount On stmLedgerDuplicate.AccountCode = mstAccount.Code  " & _
                              "         LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code  " & _
                              "         INNER JOIN mstCompany ON stmLedgerDuplicate.CompanyCode = mstCompany.Code " & _
                              "         LEFT JOIN stmVoucherType On stmLedgerDuplicate.VoucherTypeCode = stmVoucherType.Code And stmVoucherType.CompanyCode = stmLedgerDuplicate.CompanyCode " & _
                              "WHERE    stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & "   " & _
                              "         AND stmLedgerDuplicate.Amount <> 0 " & _
                              "         AND stmLedgerDuplicate.VoucherTypeCode <> " & CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL & " " & _
                              "         AND stmLedgerDuplicate.CompanyCode IN (" & strSelectedCompany & ") " & _
                              "         AND stmLedgerDuplicate.AccountCode IN (" & strSelectedAccount & ") " & _
                              "         AND stmLedgerDuplicate.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' ")
            End If

            strSQL.Append(") As FinalSource " & _
                          " Group By FinalSource.Sequence, " & _
                          "          FinalSource.AccountCode, " & _
                          "          FinalSource.CityName, " & _
                          "          FinalSource.AccountName, " & _
                          "          FinalSource.DocumentDate, " & _
                          "          FinalSource.DocumentNo," & _
                          "          FinalSource.VoucherType, " & _
                          "          FinalSource.CompanyCode, " & _
                          "          FinalSource.Notes, " & _
                          "          FinalSource.CompanyName " & _
                          "Order by  FinalSource.DocumentDate ")



            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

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

            Call GetLegalAccountStatement()

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local


                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_ACCOUNTSTATEMENT.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_ACCOUNTSTATEMENT.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_ACCOUNTSTATEMENT.rdlc"
                    End If

                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_ACCOUNT_LEDGER", dtbReportData))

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

        If dtbAccount.Rows.Count > 0 Then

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

        Else
            Call MsgBox("No Records Found for Account...!!!")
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


            bolAccountHelp = False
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