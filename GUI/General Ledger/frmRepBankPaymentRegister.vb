#Region "Imports"
Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepBankPaymentRegister

    Inherits frmParent

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim oBankData As New Business.BankMaster
    Dim oBankEnt As New Entities.BankMaster
    Dim dtbBank As New DataTable

    Dim bolCompanyHelp As Boolean = False
    Dim bolBankHelp As Boolean = False

#End Region

#Region " Form Load "
    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbCompany = oCompanyData.SelectAllRecord()


            Call ResetControl()
            dtbBank = oBankData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, txtCompany.Tag)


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
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName
            .txtBank.Tag = 0
            .txtBank.Text = ""

            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

        End With
    End Sub
#End Region

#Region " Exit Button Click "
    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Print Button Click "
    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        picWaiting.Visible = True
        StatusLabelInstruction.Text = "Please Wait While Report Is Generated..."
        Me.Refresh()

        Dim dtb As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try
            strSQL = "  SELECT      tranBankEntry.Code,  " & _
                        "           tranBankEntry.ChequeNo,  " & _
                        "           tranBankEntry.ChequeDate,  " & _
                        "           tranBankEntry.CompanyCode, " & _
                        "           tranBankEntry.VoucherTypeCode As VoucherTypeCode, " & _
                        "           tranBankEntry.BankCode As BankCode, " & _
                        "           mstCompany.Name AS CompanyName,   " & _
                        "           mstBank.Name As BankName, " & _
                        "           tranBankEntry.DocumentDate,  " & _
                        "           (tranBankEntry.DocumentNoPrefix + tranBankEntry.DocumentNo + tranBankEntry.DocumentNoSufix) AS DocumentNo,  " & _
                        "           tranBankEntry.AccountCode As AccountCode, " & _
                        "           ISNULL(mstAccount.Name,'') As AccountName,   " & _
                        "           ISNULL(mstCity.Name,'') As CityName,    " & _
                        "           ISNULL(mstUser.Name,'') As PaymentUserName,   " & _
                        "           tranBankEntry.Amount " & _
                        "   FROM    tranBankEntry " & _
                        "       LEFT JOIN mstAccount ON tranBankEntry.AccountCode = mstAccount.Code   " & _
                        "       LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code   " & _
                        "       LEFT JOIN mstUser ON tranBankEntry.UserCode = mstUser.Code  " & _
                        "       LEFT JOIN mstBank ON tranBankEntry.BankCode = mstBank.Code  " & _
                        "       LEFT JOIN mstCompany ON tranBankEntry.CompanyCode = mstCompany.Code  " & _
                        "   WHERE tranBankEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_BANK_PAYMENT & " AND  tranBankEntry.YearCode = " & ObjInfoCtl.YearCode & " AND " & _
                        "           tranBankEntry.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND tranBankEntry.CompanyCode = " & txtCompany.Tag
            End If

            If txtBank.Tag <> 0 Then
                strSQL = strSQL & " AND tranBankEntry.BankCode = " & txtBank.Tag
            End If

            strSQL = strSQL & " Order By tranBankEntry.DocumentDate, tranBankEntry.BankCode"

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then
                If dtb.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_BANK_PAYMENT.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_BANK_PAYMENT.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_BANK_PAYMENT.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Bank Payment")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_BANK_PAYMENT_REGISTER", dtb))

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

#Region " Text Keyup "

    Private Sub txtBank_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBank.KeyUp
        If e.KeyCode <> Keys.Tab And txtBank.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBankHelp = True
            bolCompanyHelp = False

            SearchControl.dtTable = dtbBank
            SearchControl.HelpField = "BankName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Bank Help"

        End If
    End Sub


    Private Sub txtCompany_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCompany.KeyUp
        If e.KeyCode <> Keys.Tab And txtBank.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolBankHelp = False
            bolCompanyHelp = True

            SearchControl.dtTable = dtbCompany
            SearchControl.HelpField = "CompanyName"


            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Company Help"

        End If
    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolBankHelp Then
            txtBank.Tag = 0
            txtBank.Text = ""
            txtBank.Focus()
        End If
        If bolCompanyHelp Then
            txtCompany.Tag = 0
            txtCompany.Text = ""
            txtCompany.Focus()
        End If


    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        If bolCompanyHelp Then

            txtCompany.Tag = r(0)
            txtCompany.Text = r(1)

            dtpFromDate.Focus()

        ElseIf bolBankHelp Then

            txtBank.Tag = r(0)
            txtBank.Text = r(1)

            HeaderToolBar.Focus()

        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


    End Sub

#End Region

End Class
