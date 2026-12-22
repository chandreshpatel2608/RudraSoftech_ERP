#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmCashReceiptRegister

    Inherits frmParent


#Region " Exit Button Click "
    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        picWaiting.Visible = True
        StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
        Me.Refresh()

        Dim dtb As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String

        Try


            strSQL = "SELECT	tranCashEntry.Code, " & _
                     "          tranCashEntry.CompanyCode,  " & _
                     "          mstCompany.Name AS CompanyName, " & _
                     "          tranCashEntry.DocumentDate, " & _
                     "          tranCashEntry.DocumentNoPrefix+''+tranCashEntry.DocumentNo+''+tranCashEntry.DocumentNoSufix AS DocumentNo, " & _
                     "          ISNULL(mstAccount.Name,'') As CustomerName, " & _
                     "          ISNULL(mstCity.Name,'') As CityName, " & _
                     "          ISNULL(mstUser.Name,'') As ReceivedUserName, " & _
                     "          ISNULL(mstReceiptBookIssue.ReceiptNo,'') As ReceiptNo, " & _
                     "          tranCashEntry.Amount As Amount " & _
                     "FROM      tranCashEntry " & _
                     "          LEFT JOIN mstAccount ON tranCashEntry.AccountCode = mstAccount.Code " & _
                     "          LEFT JOIN mstCity ON mstAccount.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstReceiptBookIssue ON tranCashEntry.ReceiptCode = mstReceiptBookIssue.Code " & _
                     "          LEFT JOIN mstUser ON tranCashEntry.CashCollectedUserCode = mstUser.Code " & _
                     "          LEFT JOIN mstCompany ON tranCashEntry.CompanyCode = mstCompany.Code " & _
                     "WHERE     tranCashEntry.YearCode = " & ObjInfoCtl.YearCode & _
                     "          And tranCashEntry.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "


            If txtCompany.Tag <> 0 Then
                strSQL = strSQL & " AND tranCashEntry.CompanyCode = " & txtCompany.Tag
            End If

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL = strSQL & " AND tranCashEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_CASH_RECEIPT
            Else
                strSQL = strSQL & " AND tranCashEntry.VoucherTypeCode = " & CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL
            End If

            strSQL = strSQL & " Order By tranCashEntry.DocumentDate, tranCashEntry.DocumentNo"

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then
                If dtb.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_CASH_RECEIPT.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_CASH_RECEIPT.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_CASH_RECEIPT.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Cash Receipt Register")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REG_CASH_RECEIPT", dtb))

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

#Region " Private Properties & Objects"

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company
    Dim dtbCompany As New DataTable

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()

            Call ResetControl()

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

        Catch ex As Exception
            MessageBox.Show(ex.Message)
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
            Me.Panel1.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me
            .txtCompany.Tag = 0
            .txtCompany.Text = ""

            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY

            btyEntryType = CONST_ENTRYTYPE_LEGAL

            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        pnlHelpGrid.Visible = False
    End Sub

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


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

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtCompany.Text = r(1)
        txtCompany.Tag = r(0)

        dtpFromDate.Focus()

        pnlHelpGrid.Visible = False

    End Sub
#End Region

End Class