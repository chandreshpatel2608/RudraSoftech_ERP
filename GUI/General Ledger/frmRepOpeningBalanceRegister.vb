#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepOpeningBalanceRegister

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim dtbAccount As DataTable
    Dim dtbCompany As DataTable

    Dim btyEntryType As Byte

    Dim bolCompanyHelp As Boolean = False
    Dim bolAccountHelp As Boolean = False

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
            dtbAccount = oAccountData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)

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
            Me.BackColor = Drawing.Color.LightGray
            btyEntryType = btyPassEntryType
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .txtAccount.Tag = 0
            .txtAccount.Text = ""

            

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""
            Me.Refresh()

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

    Private Sub GetOpeningBalance()
        Try
            strSQL = New System.Text.StringBuilder
            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then

                strSQL.Append("SELECT   stmLedger.CompanyCode, " & _
                              "         ISNULL(mstAccount.Name,'') As CustomerName, " & _
                              "         mstCompany.Name AS CompanyName, " & _
                              "         ISNULL(mstCity.Name,'') As CityName, " & _
                              "         (Case When stmLedger.NTType = 0 Then stmLedger.Amount Else 0 End) As DebitAmount, " & _
                              "         (Case When stmLedger.NTType = 1 Then stmLedger.Amount Else 0 End) As CreditAmount " & _
                              "FROM     stmLedger " & _
                              "         LEFT JOIN mstAccount ON stmLedger.AccountCode = mstAccount.Code " & _
                              "         LEFT JOIN mstCity On mstAccount.CityCode = mstCity.Code " & _
                              "         LEFT JOIN mstCompany ON stmLedger.CompanyCode = mstCompany.Code " & _
                              "WHERE    stmLedger.CompanyCode = " & txtCompany.Tag & " " & _
                              "         AND stmLedger.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                              "         AND stmLedger.YearCode = " & ObjInfoCtl.YearCode & "")

                If txtAccount.Tag <> 0 Then
                    strSQL.Append(" AND stmLedger.AccountCode = " & txtAccount.Tag)
                End If

            Else

                strSQL.Append("SELECT   stmLedgerDuplicate.CompanyCode, " & _
                              "         ISNULL(mstAccount.Name,'') As CustomerName, " & _
                              "         mstCompany.Name AS CompanyName, " & _
                              "         ISNULL(mstCity.Name,'') As CityName, " & _
                              "         (Case When stmLedgerDuplicate.NTType = 0 Then stmLedgerDuplicate.Amount Else 0 End) As DebitAmount, " & _
                              "         (Case When stmLedgerDuplicate.NTType = 1 Then stmLedgerDuplicate.Amount Else 0 End) As CreditAmount " & _
                              "FROM     stmLedgerDuplicate " & _
                              "         LEFT JOIN mstAccount ON stmLedgerDuplicate.AccountCode = mstAccount.Code " & _
                              "         LEFT JOIN mstCity On mstAccount.CityCode = mstCity.Code " & _
                              "         LEFT JOIN mstCompany ON stmLedgerDuplicate.CompanyCode = mstCompany.Code " & _
                              "WHERE    stmLedgerDuplicate.CompanyCode = " & txtCompany.Tag & " " & _
                              "         AND stmLedgerDuplicate.VoucherTypeCode = " & CONST_VOUCHERTYPE_OPENINGBALANCE & " " & _
                              "         AND stmLedgerDuplicate.YearCode = " & ObjInfoCtl.YearCode & "")

                If txtAccount.Tag <> 0 Then
                    strSQL.Append(" AND stmLedgerDuplicate.AccountCode = " & txtAccount.Tag)
                End If

            End If

            strSQL.Append(" ORDER BY mstAccount.Name")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Print Button Click "
    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click


        Dim objDBError As New Business.DBError

        Try

            picWaiting.Visible = True
            StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
            Me.Refresh()

            Call GetOpeningBalance()


            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_REG_OPENINGBALANCE.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_REG_OPENINGBALANCE.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_REG_OPENINGBALANCE.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", "Opening Balance Register")
                    p(2) = New ReportParameter("ReportOptions", "For Year - " & ObjInfoCtl.strYearShortName)

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REG_OPENING_BALANCE", dtbReportData))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()

                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                Call ResetControl()

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

    Private Sub btnAccountHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAccountHelp.Click
        bolCompanyHelp = False
        bolAccountHelp = True

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl.dtTable = dtbAccount
        SearchControl.HelpField = "AccountName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Account Help"

    End Sub
    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        bolCompanyHelp = True
        bolAccountHelp = False

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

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

        If bolCompanyHelp Then
            txtCompany.Tag = r(0)
            txtCompany.Text = r(1)
        End If

        If bolAccountHelp Then
            txtAccount.Tag = r(0)
            txtAccount.Text = r(1)
        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

End Class