#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Data.OleDb

#End Region

Public Class frmHourlySalaryPosting
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim myDataView As DataView

    Dim oAccountData As New Business.Account
    Dim oAccountEnt As New Entities.Account
    Dim dtbAccount As DataTable

    Dim oPayrollData As New Business.PayrollHeader
    Dim oPayrollEnt As New Entities.PayrollHeader
    Dim dtbPayrollData As New DataTable

    Dim strDocumentNo As String
    Dim DocumentNoPrefix As String
    Dim DocumentNoSufix As String
    Dim DocumentNoDigit As Byte
    Dim strDocumentNoFormat As String

    Dim bolFormLoad As Boolean = True
    Dim intSalaryAccount As Integer

#End Region

#Region " Constants For Grid "
    Const CONS_GRID_ROWSTATUS As Byte = 0
    Const CONS_GRID_ACCOUNTCODE As Byte = 1
    Const CONS_GRID_NAME As Byte = 2
    Const CONS_GRID_HOURS As Byte = 3
    Const CONS_GRID_SALARY As Byte = 4
    Const CONS_GRID_TOTAL As Byte = 5
    Const CONS_GRID_ESI As Byte = 6
    Const CONS_GRID_UPAD As Byte = 7
    Const CONS_GRID_LOAN As Byte = 8
    Const CONS_GRID_NETAMOUNT As Byte = 9
#End Region
#Region " Form_Load "
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            dtbAccount = oAccountData.SelectAllRecordsForAttendance(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            Call ResetControls()
            bolFormLoad = False

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
#End Region

#Region " Button Process Click "
    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click

        Try
            dtbPayrollData = oPayrollData.GetDataForPosting(dtpDocumentDate.Value, ObjInfoCtl.CompanyCode)
            'For Each column As DataColumn In dtbPayrollData.Columns
            '    dgPayrollData.Columns(intColCount).DataPropertyName = dtbPayrollData.Columns(intColCount).ToString
            '    intColCount += 1
            'Next
            dgPayrollData.Rows.Clear()
            If dtbPayrollData.Rows.Count > 0 Then 
                dgPayrollData.Rows.Add(dtbPayrollData.Rows.Count)
                For IntLoop As Integer = 0 To dtbPayrollData.Rows.Count - 1
                    Dim dblTotal As Double = 0
                    Dim dblLoan As Double = 0
                    Dim dblUpad As Double = 0
                    dgPayrollData.Item(CONS_GRID_ROWSTATUS, IntLoop).Value = dtbPayrollData.Rows(IntLoop)("RowStatus")
                    dgPayrollData.Item(CONS_GRID_ACCOUNTCODE, IntLoop).Value = dtbPayrollData.Rows(IntLoop)("Code")
                    dgPayrollData.Item(CONS_GRID_NAME, IntLoop).Value = dtbPayrollData.Rows(IntLoop)("Name")
                    If Not IsDBNull(dtbPayrollData.Rows(IntLoop)("Hours")) Then
                        dgPayrollData.Item(CONS_GRID_HOURS, IntLoop).Value = Format(CDbl(dtbPayrollData.Rows(IntLoop)("Hours")), "#0.00")
                    Else
                        dgPayrollData.Item(CONS_GRID_HOURS, IntLoop).Value = 0
                    End If
                    dgPayrollData.Item(CONS_GRID_SALARY, IntLoop).Value = dtbPayrollData.Rows(IntLoop)("Salary")

                    If Not IsDBNull(dtbPayrollData.Rows(IntLoop)("Hours")) Then
                        'dblTotal = dtbPayrollData.Rows(IntLoop)("Salary") * Format(CDbl(dtbPayrollData.Rows(IntLoop)("Hours")), "#0.00")
                        dgPayrollData.Item(CONS_GRID_TOTAL, IntLoop).Value = dtbPayrollData.Rows(IntLoop)("Total")
                    Else
                        dgPayrollData.Item(CONS_GRID_TOTAL, IntLoop).Value = 0
                    End If
                    If Not IsDBNull(dtbPayrollData.Rows(IntLoop)("esi")) Then
                        dgPayrollData.Item(CONS_GRID_ESI, IntLoop).Value = dtbPayrollData.Rows(IntLoop)("esi")
                    Else
                        dgPayrollData.Item(CONS_GRID_ESI, IntLoop).Value = 0
                    End If

                    If Not IsDBNull(dtbPayrollData.Rows(IntLoop)("Upad")) Then
                        dblUpad = Format(dtbPayrollData.Rows(IntLoop)("Upad"), "#0.00")
                        dgPayrollData.Item(CONS_GRID_UPAD, IntLoop).Value = dblUpad
                    Else
                        dgPayrollData.Item(CONS_GRID_UPAD, IntLoop).Value = 0
                    End If
                    If Not IsDBNull(dtbPayrollData.Rows(IntLoop)("Loan")) Then
                        dblLoan = Format(Math.Round(dtbPayrollData.Rows(IntLoop)("Loan"), 0), "#0.00")
                        dgPayrollData.Item(CONS_GRID_LOAN, IntLoop).Value = dblLoan
                    Else
                        dgPayrollData.Item(CONS_GRID_UPAD, IntLoop).Value = 0
                    End If
                    If Not IsDBNull(dtbPayrollData.Rows(IntLoop)("Hours")) Then
                        If dtbPayrollData.Rows(IntLoop)("Hours") = "0.00" Then
                            dgPayrollData.Item(CONS_GRID_NETAMOUNT, IntLoop).Value = "0.00"
                        Else
                            dgPayrollData.Item(CONS_GRID_NETAMOUNT, IntLoop).Value = Format(dtbPayrollData.Rows(IntLoop)("NetAmount"), "#0.00")
                        End If
                    End If


                Next

                txtNotes.Text = "Salary Posted for the Month " & Format(dtpDocumentDate.Value, "dd-MM-yyyy")
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Reset Controls "
    Private Sub ResetControls()
        With Me

            .dgPayrollData.RowCount = 0
            .dgPayrollData.Rows.Clear()

            .dtpDocumentDate.Value = Date.Today
            .txtNotes.Text = ""

        End With
    End Sub
#End Region

#Region " Get VoucherType Detail "

    Private Sub GetVoucherTypeDetail()

        Dim oVoucherData As New Business.VoucherType
        Dim OVoucherEnt As New Entities.VoucherType
        Dim intI As Byte

        Try

            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_PAYROLL_SALARY_POSTING)

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    DocumentNoPrefix = .Prefix
                    DocumentNoSufix = .Sufix
                    DocumentNoDigit = .Digit
                    strDocumentNoFormat = "#"
                    For intI = 1 To DocumentNoDigit
                        strDocumentNoFormat = strDocumentNoFormat & "0"
                    Next

                End With

                strDocumentNo = Format(CInt(oPayrollData.SelectMaxBillNo(ObjInfoCtl.CompanyCode, _
                                                                         ObjInfoCtl.YearCode, _
                                                                         CONST_VOUCHERTYPE_PAYROLL_SALARY_POSTING _
                                                                         )), strDocumentNoFormat)

            Else
                MessageBox.Show("VoucherType Records Not Found For Company..!!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
                Me.Dispose()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        Finally
            oVoucherData = Nothing
            OVoucherEnt = Nothing
        End Try

    End Sub

#End Region




#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Button Click "

    Private Sub btnToolSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolSave.Click
        Dim objDBError As New Business.DBError
        Dim oAccountSetup As New Business.AccountSetup

        Try

            intSalaryAccount = oAccountSetup.SelectSingleRecord(AccountSetupDescCode.SalaryAccount, ObjInfoCtl.CompanyCode)
            If intSalaryAccount <= 0 Then
                Call MsgBox("Account Setup Not Set For Salary Account...!")
                Exit Sub
            End If

            If MsgBox("Are You Sure To Save Data ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                For IntLoop As Integer = 0 To dgPayrollData.RowCount - 1
                    With oPayrollEnt
                        .AccountCode = dgPayrollData.Item(CONS_GRID_ACCOUNTCODE, IntLoop).Value
                        .BasicSalary = dgPayrollData.Item(CONS_GRID_SALARY, IntLoop).Value
                        .ESI = IIf(dgPayrollData.Item(CONS_GRID_ESI, IntLoop).Value = "", 0, dgPayrollData.Item(CONS_GRID_ESI, IntLoop).Value)
                        .Upad = dgPayrollData.Item(CONS_GRID_UPAD, IntLoop).Value
                        .Loan = dgPayrollData.Item(CONS_GRID_LOAN, IntLoop).Value
                        .CompanyCode = ObjInfoCtl.CompanyCode
                        .DocumentDate = Format(CDate(dtpDocumentDate.Value), "yyyy-MM-dd")

                        Call GetVoucherTypeDetail()

                        .DocumentNo = strDocumentNo
                        .DocumentNoPrefix = DocumentNoPrefix
                        .DocumentNoSufix = DocumentNoSufix
                        .NetAmount = dgPayrollData.Item(CONS_GRID_NETAMOUNT, IntLoop).Value
                        .Notes = txtNotes.Text
                        .SalaryType = SalaryType.Hourly
                        .UserCode = ObjInfoCtl.UserCode
                        .VoucherTypeCode = CONST_VOUCHERTYPE_PAYROLL_SALARY_POSTING
                        .WorkingDays = 0
                        .WorkingHours = dgPayrollData.Item(CONS_GRID_HOURS, IntLoop).Value
                        .YearCode = ObjInfoCtl.YearCode
                    End With

                    objDBError = oPayrollData.InsertRecord(oPayrollEnt, intSalaryAccount)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                Next

                Call MsgBox("Salary Posted Successfully...!", MsgBoxStyle.Information, Me.Text)

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Try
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
            Else
                MsgBox("No Record Found For this Month", MsgBoxStyle.Information, "Dynamic")
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
     
    Private Sub btnOpenPath_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOpenPath.Click
        dlgOpenFile.Filter = "All Files (*.*)|*.*|Excel files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|XLS Files (*.xls)|*xls"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            txtFilePath.Text = dlgOpenFile.FileName
        Else
            txtFilePath.Text = dlgOpenFile.FileName
        End If
    End Sub

    Private Sub btnImportProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImportProcess.Click
        Dim conn As OleDbConnection
        Dim dta As OleDb.OleDbDataAdapter
        Dim dts As New DataSet
        Dim excel As String

        Try
            Dim fi As New FileInfo(dlgOpenFile.FileName)
            Dim FileName As String = dlgOpenFile.FileName

            excel = fi.FullName
            conn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excel + ";Extended Properties=Excel 12.0;")
            dta = New OleDbDataAdapter("Select * From [Sheet1$]", conn)

            dta.Fill(dts, "[Sheet1$]")
            SaveData(dts.Tables(0))
            conn.Close()

            MsgBox("Attendance Imported Successfully", MsgBoxStyle.Information, "Dynamic")
            pnlImport.Visible = False

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#Region " Import Button Click "
  
    Private Function SaveData(ByVal dt As DataTable) As Boolean
        Dim objDBError As New DBError
        Dim i As Integer
        Dim dtDate As Date
        Dim WorkingHr As String
        Dim oData As New Business.AttendanceDetail
        Dim oEnt As New Entities.AttendanceDetail
        Dim HeaderCode As Integer
        Dim dtEmp As New DataTable
        Dim a As TimeSpan
        Try
            oData.DeleteMonthRecord(Format(System.DateTime.Now, "dd/MM/yyyy"))
            For i = 0 To dt.Rows.Count - 1
                If dt.Rows(i)(0).ToString <> "" Then

                    If Convert.ToDateTime(dt.Rows(i)(0).ToString) <> dtDate Then

                        dtDate = Convert.ToDateTime(dt.Rows(i)(0).ToString)
                        With oEnt
                            .DocumentDate = dtDate
                            .CompanyCode = ObjInfoCtl.CompanyCode
                            .UserCode = ObjInfoCtl.UserCode
                        End With
                        objDBError = oData.InsertRecord(oEnt)
                        HeaderCode = objDBError.ReturnCode
                    Else
                        dtDate = Convert.ToDateTime(dt.Rows(i)(0).ToString)
                    End If
 

                    Dim dt1 As Date
                    Dim dt2 As Date  
                    If Not String.IsNullOrEmpty(dt.Rows(i)(2).ToString()) Then
                        dt1 = Convert.ToDateTime("1/1/1900 " + Convert.ToDouble(dt.Rows(i)(2)).ToString("00.00").Replace(".", ":"))
                    Else
                        dt1 = Convert.ToDateTime("1/1/1900 00:00:00")
                    End If
                    If Not String.IsNullOrEmpty(dt.Rows(i)(3).ToString()) Then
                        If Not String.IsNullOrEmpty(dt.Rows(i)(3).ToString()) Then
                            dt2 = Convert.ToDateTime("1/1/1900 " + Convert.ToDouble(dt.Rows(i)(3)).ToString("00.00").Replace(".", ":"))
                        End If
                    Else
                        dt2 = Convert.ToDateTime("1/1/1900 00:00:00")
                    End If
                    a = dt2.Subtract(dt1)
                    'If dt4 = "#1/1/1900#" AndAlso dt.Rows(i)(4).ToString() <> "" Then
                    '    a = -a
                    'End If
                    WorkingHr = a.ToString().Replace(":", ".").ToString()

                    If dt.Rows(i)(1).ToString() <> "" Then
                        dtEmp = get_Datatable("select  Code   from mstEmployee where Name ='" & dt.Rows(i)(1).ToString() & "'")
                        With oEnt
                            .HeaderCode = HeaderCode
                            .EmpCode = Convert.ToInt32(dtEmp.Rows(0)(0).ToString()) 
                            .InTime = IIf(String.IsNullOrEmpty(dt.Rows(i)(2).ToString()), 0, dt.Rows(i)(2).ToString())
                            .LaunchIn = 0
                            .LaunchOut = 0
                            .InOutTime = IIf(String.IsNullOrEmpty(dt.Rows(i)(3).ToString()), 0, dt.Rows(i)(3).ToString())
                            .extraIn = 0
                            .Out = 0
                            .workingHr = WorkingHr.Replace(".00", "")
                            objDBError = oData.InsertRecordDetail(oEnt)

                        End With
                    End If
                End If
            Next
            Return True

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function
    Private Sub btnImport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImport.Click

        pnlImport.Visible = True
        pnlImport.BringToFront()
        btnOpenPath.Focus()
      
    End Sub

#End Region
End Class