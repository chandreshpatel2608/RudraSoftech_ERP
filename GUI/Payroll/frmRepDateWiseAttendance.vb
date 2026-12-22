#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRepDateWiseAttendance

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim myDataView As DataView

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim dtbAccount As DataTable

#End Region


#Region " Constants For Grid "

    Const GRID_COLUMN_DATE As Byte = 0
    Const GRID_COLUMN_NAME As Byte = 1
    Const GRID_COLUMN_INTIME As Byte = 2
    Const GRID_COLUMN_launchIn As Byte = 3
    Const GRID_COLUMN_launchOut As Byte = 4 
    Const GRID_COLUMN_OUTTIME As Byte = 5
    Const GRID_COLUMN_HOURS As Byte = 6

#End Region

#Region " Form Load "
    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbAccount = oAccountData.SelectAllRecordsForAttendance(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            Call ResetControl()
            txtName.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .txtName.Tag = 0
            .txtName.Text = ""
            .dtpFromDate.Value = ObjInfoCtl.datYearStartDate
            .dtpToDate.Value = ObjInfoCtl.datYearEndDate

        End With
    End Sub

#End Region


#Region " Get Report Data "

    Private Sub GetReportData()


        Try

            Dim strSQL As String

            'strSQL.Append("SELECT	FinalSource.WorkingDate, " & _
            '              "         FinalSource.EmployeeName, " & _
            '              "         (CASE When FinalSource.InTime = '2199-12-31 00:00:00.000' THEN '1900-01-01' ELSE FinalSource.InTime End) As InTime, " & _
            '              "         ISNULL(FinalSource.OutTime,'1900-01-01') As OutTime, " & _
            '              "         ISNULL(CONVERT(varchar, FLOOR(DATEDIFF(MINUTE,FinalSource.InTime,FinalSource.OutTime) / 60.0)) + ':' + RIGHT('0' + CONVERT(varchar, DATEDIFF(MINUTE,FinalSource.InTime,FinalSource.OutTime) % 60), 2),0) As WorkingHours " & _
            '              "FROM     ( " & _
            '              "         SELECT  mstYearDetail.YearDate As WorkingDate, " & _
            '              "                 ISNULL(mstAccount.Name,'') as EmployeeName, " & _
            '              "                 MIN(CASE tranAttendanceDetail.InOutType WHEN 0 THEN CONVERT(DATETIME,tranAttendanceDetail.InOutTime) ELSE CONVERT(DATETIME,'31 dec 2199') END) AS InTime, " & _
            '              "                 MAX(CASE tranAttendanceDetail.InOutType WHEN 0 THEN 0 ELSE CONVERT(DATETIME,tranAttendanceDetail.InOutTime) END) AS OutTime " & _
            '              "         FROM    mstYearDetail " & _
            '              "                 LEFT JOIN tranAttendanceDetail ON mstYearDetail.Code = tranAttendanceDetail.YearDetailCode " & _
            '              "                 LEFT JOIN mstAccount ON tranAttendanceDetail.UserCode = mstAccount.Code " & _
            '              "         WHERE   mstYearDetail.YearDate Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' ")

            'If txtName.Tag <> 0 Then
            '    strSQL.Append(" And mstAccount.Code = " & txtName.Tag)
            'End If

            'strSQL.Append("         GROUP BY    mstAccount.Name, " & _
            '              "                     mstYearDetail.YearDate " & _
            '              "         ) As FinalSource " & _
            '              "ORDER BY FinalSource.WorkingDate, FinalSource.EmployeeName")

            If txtName.Text <> "" Then
                strSQL = "SELECT tbl_Attendance.DocDate AS WorkingDate, mstEmployee.Name,convert(decimal(18,2),  tbl_Attendancedetail.InTime) as InTime,convert(decimal(18,2), tbl_Attendancedetail.OutTime) as OutTime,convert(decimal(18,2), tbl_Attendancedetail.LaunchIn) as LaunchIn,convert(decimal(18,2), tbl_Attendancedetail.LaunchOut) as LaunchOut,tbl_Attendancedetail.WorkingHours FROM         tbl_Attendance INNER JOIN tbl_Attendancedetail ON tbl_Attendance.Code = tbl_Attendancedetail.HeaderCode RIGHT OUTER JOIN mstEmployee ON tbl_Attendancedetail.EmpCode = mstEmployee.Code WHERE mstEmployee.Name ='" & txtName.Text & "' And (tbl_Attendance.docdate  Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' ) "
            Else
                strSQL = "SELECT tbl_Attendance.DocDate AS WorkingDate, mstEmployee.Name,convert(decimal(18,2),  tbl_Attendancedetail.InTime) as InTime,convert(decimal(18,2), tbl_Attendancedetail.OutTime) as OutTime,convert(decimal(18,2), tbl_Attendancedetail.LaunchIn) as LaunchIn,convert(decimal(18,2), tbl_Attendancedetail.LaunchOut) as LaunchOut,tbl_Attendancedetail.WorkingHours FROM         tbl_Attendance INNER JOIN tbl_Attendancedetail ON tbl_Attendance.Code = tbl_Attendancedetail.HeaderCode RIGHT OUTER JOIN mstEmployee ON tbl_Attendancedetail.EmpCode = mstEmployee.Code WHERE  tbl_Attendance.docdate  Between '" & Format(dtpFromDate.Value, "yyyy-MM-dd") & "' And '" & Format(dtpToDate.Value, "yyyy-MM-dd") & "' "
            End If

            dtbReportData = OReportData.OpenRecordSet(strSQL)

            myDataView = New DataView(dtbReportData)

            dgReportData.Columns(0).DataPropertyName = dtbReportData.Columns("WorkingDate").ToString
            dgReportData.Columns(1).DataPropertyName = dtbReportData.Columns("Name").ToString
            dgReportData.Columns(2).DataPropertyName = dtbReportData.Columns("InTime").ToString
            dgReportData.Columns(3).DataPropertyName = dtbReportData.Columns("OutTime").ToString
            dgReportData.Columns(4).DataPropertyName = dtbReportData.Columns("LaunchIn").ToString
            dgReportData.Columns(5).DataPropertyName = dtbReportData.Columns("LaunchOut").ToString
            dgReportData.Columns(6).DataPropertyName = dtbReportData.Columns("WorkingHours").ToString

            dgReportData.DataSource = myDataView

            'If dgReportData.Rows.Count > 0 Then
            '    dgReportData.Rows(0).Selected = False
            'End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " TextBox Key Up Event "
    Private Sub txtName_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtName.KeyUp
        If e.KeyCode <> Keys.Tab And txtName.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount

            SearchControl.HelpField = "AccountName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtName.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Staff Help"

        End If
    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click


        txtName.Tag = r(0)
        txtName.Text = r(1)

        dtpFromDate.Focus()

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Help Close "
    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


        txtName.Tag = 0
        txtName.Text = ""

        txtName.Focus()


    End Sub

#End Region

#Region " Button Process Click "
    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        Call GetReportData()
    End Sub
#End Region

#Region " Print "
    Private Sub btnToolPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Try
            If dtbReportData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_PAYROLL_DAILY_ATTENDANCE.rdlc"
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_PAYROLL_DAILY_ATTENDANCE.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_PAYROLL_DAILY_ATTENDANCE.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_PAYROLL_DAILY_ATTENDANCE.rdlc"
                End If

                Dim p As ReportParameter() = New ReportParameter(2) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text))
                p(2) = New ReportParameter("ReportOptions", "From : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To : " & Format(dtpToDate.Value, "dd-MM-yyyy"))
                '
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet1_VIEW_Attendance", dtbReportData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region



    Private Sub btnbonus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnbonus.Click
        Dim dtbBonus As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String
       
        Try
            strSQL = "select * from VIEW_bonus"
            dtbBonus = OReportData.OpenRecordSet(strSQL)
            If dtbBonus.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_PAYROLL_DAILY_ATTENDANCE.rdlc"
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptBonus.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptBonus.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptBonus.rdlc"
                End If

                Dim p As ReportParameter() = New ReportParameter(2) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text))
                p(2) = New ReportParameter("ReportOptions", "From : " & Format(dtpFromDate.Value, "dd-MM-yyyy") & " To : " & Format(dtpToDate.Value, "dd-MM-yyyy"))
                '
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet1_VIEW_Bonus", dtbBonus))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnSalary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalary.Click
        Dim oPayrollData As New Business.PayrollHeader
        Dim oPayrollEnt As New Entities.PayrollHeader
        Dim dtbPayrollData As New DataTable
        Try
            dtbPayrollData = oPayrollData.GetSalaryData(dtpFromDate.Value, dtpToDate.Value, ObjInfoCtl.CompanyCode)
            If dtbPayrollData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_PAYROLL_DAILY_ATTENDANCE.rdlc"
                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptSalary.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptSalary.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptSalary.rdlc"
                End If

                Dim p As ReportParameter() = New ReportParameter(1) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text))
                '
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet1_VIEW_SALARYEntry", dtbPayrollData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
End Class