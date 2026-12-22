#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmRegJobIssue
    Inherits frmParent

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

            cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY

            Call ResetControl()

            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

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

            If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then

                strSQL = "select	tranJobOutHeader.DocumentDate," & _
                         "          tranJobOutHeader.DocumentNoPrefix+''+tranJobOutHeader.DocumentNo+''+tranJobOutHeader.DocumentNoSufix As DocumentNo," & _
                         "          ISNULL(mstWorker.Name,'') As WorkerName," & _
                         "          ISNULL(mstProcess.Name,'') As ProcessName," & _
                         "          tranJobOutHeader.DeliveryDate," & _
                         "          tranJobOutHeader.Notes," & _
                         "          tranJobOutHeader.Status, " & _
                         "          tranJobOutHeader.ReferenceNo " & _
                         "from      tranJobOutHeader " & _
                         "          LEFT JOIN mstWorker ON tranJobOutHeader.WorkerCode = mstWorker.Code " & _
                         "          LEFT JOIN mstProcess ON tranJobOutHeader.ProcessCode = mstProcess.Code " & _
                         "WHERE     tranJobOutHeader.YearCode = " & ObjInfoCtl.YearCode & " "

                If txtCompany.Tag <> 0 Then
                    strSQL = strSQL & " AND tranJobOutHeader.CompanyCode = " & txtCompany.Tag
                End If

                strSQL = strSQL & " AND tranJobOutHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                                  "ORDER BY  tranJobOutHeader.DocumentDate, tranJobOutHeader.DocumentNo"


            Else


                strSQL = "select	0 As SequenceNo, " & _
                         "          tranJobOutHeader.DocumentDate, " & _
                         "          tranJobOutHeader.DocumentNoPrefix+''+tranJobOutHeader.DocumentNo+''+tranJobOutHeader.DocumentNoSufix As DocumentNo, " & _
                         "          ISNULL(mstWorker.Name,'') As WorkerName, " & _
                         "          ISNULL(mstProcess.Name,'') As ProcessName, " & _
                         "          tranJobOutHeader.DeliveryDate, " & _
                         "          tranJobOutHeader.Notes, " & _
                         "          tranJobOutHeader.Status, " & _
                         "          tranJobOutHeader.ReferenceNo, " & _
                         "          tranJobOutItemIssueDetail.Quantity, " & _
                         "          tranJobOutItemIssueDetail.Amount,  " & _
                         "          tranJobOutItemIssueDetail.ItemStatus, " & _
                         "          0 As ItemLabour, " & _
                         "          ISNULL(mstItem.Name,'') As ItemName, " & _
                         "          ISNULL(mstSize.Name,'') As SizeName, " & _
                         "          ISNULL(mstColor.Name,'') As ColorName, " & _
                         "          ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                         "          ISNULL(mstLotNo.Name,'') As LotNo " & _
                         "from      tranJobOutHeader " & _
                         "          LEFT JOIN mstWorker ON tranJobOutHeader.WorkerCode = mstWorker.Code " & _
                         "          LEFT JOIN mstProcess ON tranJobOutHeader.ProcessCode = mstProcess.Code " & _
                         "          LEFT JOIN tranJobOutItemIssueDetail ON tranJobOutHeader.Code = tranJobOutItemIssueDetail.HeaderCode " & _
                         "          LEFT JOIN mstItem ON tranJobOutItemIssueDetail.ItemCode = mstItem.Code " & _
                         "          LEFT JOIN mstSize ON tranJobOutItemIssueDetail.SizeCode = mstSize.Code " & _
                         "          LEFT JOIN mstColor ON tranJobOutItemIssueDetail.ColorCode = mstColor.Code " & _
                         "          LEFT JOIN mstDesignNo ON tranJobOutItemIssueDetail.DesignCode = mstDesignNo.Code " & _
                         "          LEFT JOIN mstLotNo ON tranJobOutItemIssueDetail.LotNoCode = mstLotNo.Code " & _
                         "WHERE     tranJobOutHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                         "          AND tranJobOutHeader.CompanyCode = " & txtCompany.Tag & "  " & _
                         "          AND tranJobOutHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                         "UNION ALL " & _
                         "select	1 As SequenceNo, " & _
                         "          tranJobOutHeader.DocumentDate, " & _
                         "          tranJobOutHeader.DocumentNoPrefix+''+tranJobOutHeader.DocumentNo+''+tranJobOutHeader.DocumentNoSufix As DocumentNo, " & _
                         "          ISNULL(mstWorker.Name,'') As WorkerName, " & _
                         "          ISNULL(mstProcess.Name,'') As ProcessName, " & _
                         "          tranJobOutHeader.DeliveryDate, " & _
                         "          tranJobOutHeader.Notes, " & _
                         "          tranJobOutHeader.Status, " & _
                         "          tranJobOutHeader.ReferenceNo, " & _
                         "          tranJobOutItemReceivedDetail.Quantity, " & _
                         "          0 As Amount, " & _
                         "          0 As ItemStatus, " & _
                         "          tranJobOutItemReceivedDetail.LabourPerQuantity As ItemLabour, " & _
                         "          ISNULL(mstItem.Name,'') As ItemName, " & _
                         "          ISNULL(mstSize.Name,'') As SizeName, " & _
                         "          ISNULL(mstColor.Name,'') As ColorName, " & _
                         "          ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                         "          ISNULL(mstLotNo.Name,'') As LotNo " & _
                         "from	    tranJobOutHeader " & _
                         "          LEFT JOIN mstWorker ON tranJobOutHeader.WorkerCode = mstWorker.Code " & _
                         "          LEFT JOIN mstProcess ON tranJobOutHeader.ProcessCode = mstProcess.Code " & _
                         "          LEFT JOIN tranJobOutItemReceivedDetail ON tranJobOutHeader.Code = tranJobOutItemReceivedDetail.HeaderCode " & _
                         "          LEFT JOIN mstItem ON tranJobOutItemReceivedDetail.ItemCode = mstItem.Code " & _
                         "          LEFT JOIN mstSize ON tranJobOutItemReceivedDetail.SizeCode = mstSize.Code " & _
                         "          LEFT JOIN mstColor ON tranJobOutItemReceivedDetail.ColorCode = mstColor.Code " & _
                         "          LEFT JOIN mstDesignNo ON tranJobOutItemReceivedDetail.DesignCode = mstDesignNo.Code " & _
                         "          LEFT JOIN mstLotNo ON tranJobOutItemReceivedDetail.LotNoCode = mstLotNo.Code " & _
                         "WHERE     tranJobOutHeader.YearCode = " & ObjInfoCtl.YearCode & "  " & _
                         "          AND tranJobOutHeader.CompanyCode = " & txtCompany.Tag & "  " & _
                         "          AND tranJobOutHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' "

            End If

            dtb = OReportData.OpenRecordSet(strSQL)

            If dtb IsNot Nothing Then

                If dtb.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
                        'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_JOB_ISSUE_SUMMARY.rdlc"
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_JOB_ISSUE_SUMMARY.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_JOB_ISSUE_SUMMARY.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_JOB_ISSUE_SUMMARY.rdlc"
                        End If

                    Else
                        If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REG_JOB_ISSUE_DETAIL.rdlc") Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REG_JOB_ISSUE_DETAIL.rdlc"
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REG_JOB_ISSUE_DETAIL.rdlc"
                        End If
                    End If

                    '
                    Dim p As ReportParameter() = New ReportParameter(3) {}

                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))
                    p(3) = New ReportParameter("ReportType", CStr(cmbReportType.SelectedIndex))

                    If cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY Then
                        ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REG_JOB_ISSUE_SUMMARY", dtb))
                    Else
                        ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_REG_JOB_ISSUE_DETAIL", dtb))
                    End If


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

            .cmbReportType.SelectedIndex = CONST_REPORTTYPE_SUMMARY
            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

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

#Region " Help Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        txtCompany.Tag = 0
        txtCompany.Text = ""

        btnCompanyHelp.Focus()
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