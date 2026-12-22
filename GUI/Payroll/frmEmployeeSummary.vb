#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmEmployeeSummary

    Inherits frmParent

#Region " Private Properties & Methods "
    Dim strReportName As String
    Dim strAccountCode As String
    Dim strCompanyCode As String

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    
    Dim oEmpData As New Business.Employee
    Dim oEmpEnt As New Entities.Employee

    Dim dtbCompany As DataTable

    Dim dtbEmp As DataTable

    Dim bolCompanyHelp As Boolean = False
    Dim bolAccountHelp As Boolean = False


    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As String = String.Empty

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            dtbEmp = oEmpData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)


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

#Region " Reset Controls "

    Private Sub ResetControl()
        With Me
            
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .txtEmployee.Tag = 0
            .txtEmployee.Text = ""

            .cmbReportType.SelectedIndex = 1
            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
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

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Get Party Ledger Summary "

    Private Sub GetEmployeeSummary()

        Try

            If strReportName = CONST_PAYROLL_ADVANCEPAYMENT Then
                If txtEmployee.Text = "" Then
                    strSQL = "SELECT * FROM VIEW_ADVANCEPAYMENTdetail WHERE CompanyCode=" & txtCompany.Tag & ""
                Else
                    strSQL = "SELECT * FROM VIEW_ADVANCEPAYMENTdetail WHERE EmployeeCode=" & txtEmployee.Tag & " AND  CompanyCode=" & txtCompany.Tag & ""
                End If

            ElseIf strReportName = CONST_PAYROLL_ATTENDANCE Then
                If txtEmployee.Text = "" Then
                    strSQL = "SELECT * FROM VIEW_Attendance WHERE CompanyCode=" & txtCompany.Tag & ""
                Else
                    strSQL = "SELECT * FROM VIEW_Attendance WHERE EmployeeCode=" & txtEmployee.Tag & " AND  CompanyCode=" & txtCompany.Tag & ""
                End If

            ElseIf strReportName = CONST_PAYROLL_LEAVE Then
                If txtEmployee.Text = "" Then
                    strSQL = "SELECT * FROM VIEW_Leavedetail  WHERE CompanyCode=" & txtCompany.Tag & ""
                Else
                    strSQL = "SELECT * FROM VIEW_Leavedetail  WHERE EmployeeCode=" & txtEmployee.Tag & " AND  CompanyCode=" & txtCompany.Tag & ""
                End If

            ElseIf strReportName = CONST_PAYROLL_LOAN Then
                If txtEmployee.Text = "" Then
                    strSQL = "SELECT * FROM VIEW_LOANdetail  WHERE CompanyCode=" & txtCompany.Tag & ""
                Else
                    strSQL = "SELECT * FROM VIEW_LOANdetail  WHERE EmployeeCode=" & txtEmployee.Tag & " AND  CompanyCode=" & txtCompany.Tag & ""
                End If

            ElseIf strReportName = CONST_PAYROLL_SALARY Then
                If txtEmployee.Text = "" Then
                    strSQL = "SELECT * FROM VIEW_SALARYEntry  WHERE CompanyCode=" & txtCompany.Tag & ""
                Else
                    strSQL = "SELECT * FROM VIEW_SALARYEntry  WHERE EmployeeCode=" & txtEmployee.Tag & " AND  CompanyCode=" & txtCompany.Tag & ""
                End If

            End If
            If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
                dtbReportData = OReportData.OpenRecordSet(strSQL.ToString())
            Else
                dtbReportData = OReportData.OpenRecordSet(strSQL.ToString())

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

            Call GetEmployeeSummary()

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then
                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    Dim p As ReportParameter() = New ReportParameter(1) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
                        If strReportName = CONST_PAYROLL_ADVANCEPAYMENT Then
                            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptAdvancePayment.rdlc") Then
                                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptAdvancePayment.rdlc"
                            Else
                                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptAdvancePayment.rdlc"
                            End If
                            p(1) = New ReportParameter("ReportName", "PAYROLL ADVANCEPAYMENT")
                            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_ADVANCEPAYMENTdetail", dtbReportData))
                        ElseIf strReportName = CONST_PAYROLL_ATTENDANCE Then
                            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptAttendance.rdlc") Then
                                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptAttendance.rdlc"
                            Else
                                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptAttendance.rdlc"
                            End If
                            p(1) = New ReportParameter("ReportName", "PAYROLL ATTENDANCE")
                            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet1_VIEW_Attendance", dtbReportData))
                        ElseIf strReportName = CONST_PAYROLL_LEAVE Then
                            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptLeave.rdlc") Then
                                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptLeave.rdlc"
                            Else
                                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptLeave.rdlc"
                            End If
                            p(1) = New ReportParameter("ReportName", "PAYROLL LEAVE")
                            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_Leavedetail", dtbReportData))
                        ElseIf strReportName = CONST_PAYROLL_LOAN Then
                            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptLoan.rdlc") Then
                                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptLoan.rdlc"
                            Else
                                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptLoan.rdlc"
                            End If
                            p(1) = New ReportParameter("ReportName", "PAYROLL LOAN")
                            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_LOANdetail", dtbReportData))
                        ElseIf strReportName = CONST_PAYROLL_SALARY Then
                            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptSalary.rdlc") Then
                                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptSalary.rdlc"
                            Else
                                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptSalary.rdlc"
                            End If
                            p(1) = New ReportParameter("ReportName", "PAYROLL SALARY")
                            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet1_VIEW_SALARYEntry", dtbReportData))
                        End If
                    End If
                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()

                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False
                StatusLabelInstruction.Text = ""
                Me.Refresh()

            Else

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

    Private Sub btnAccountHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAccountHelp.Click

        If dtbEmp.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()
            bolAccountHelp = True
            bolCompanyHelp = False

            SearchControl.dtTable = dtbEmp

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

        If bolAccountHelp Then
            txtEmployee.Tag = 0
            txtEmployee.Text = ""
            btnAccountHelp.Focus()
        End If
        If bolCompanyHelp Then
            txtCompany.Tag = 0
            txtCompany.Text = ""
            btnCompanyHelp.Focus()
        End If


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
        If bolCompanyHelp Then

            txtCompany.Tag = r(0)
            txtCompany.Text = r(1)

            txtEmployee.Focus()

        ElseIf bolAccountHelp Then

            txtEmployee.Tag = r(0)
            txtEmployee.Text = r(1)

            cmbReportType.Focus()

        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


    End Sub

#End Region

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Sub New(ByVal ReportName As String)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        strReportName = ReportName
        ' Add any initialization after the InitializeComponent() call.

    End Sub
End Class