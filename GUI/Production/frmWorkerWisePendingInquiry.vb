#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmWorkerWisePendingInquiry

    Inherits frmParent

#Region " Constants For Job Issue Grid "

    Private Const Cons_Grid_Issue_Date As Byte = 0
    Private Const Cons_Grid_Issue_JobNo As Byte = 1
    Private Const Cons_Grid_Issue_ItemName As Byte = 2
    Private Const Cons_Grid_Issue_DesignNo As Byte = 3
    Private Const Cons_Grid_Issue_Quantity As Byte = 4
    Private Const Cons_Grid_Issue_Rate As Byte = 5
    Private Const Cons_Grid_Issue_Amount As Byte = 6
    Private Const Cons_Grid_Issue_ReferenceNo As Byte = 7

#End Region

#Region " Private Properties & Methods "
    Dim oGetRecordSet As New Business.GetRecordSet

    Dim oWorkerData As New Business.Worker
    Dim oWorkerEnt As New Entities.Worker
    Dim dtbWorker As New DataTable

    Dim strSql As String

    Dim btyEntryType As Byte
    Dim bolFormLoad As Boolean = True
    Dim myDataView As DataView

    Dim dtbPendingData As DataTable

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            dtbWorker = oWorkerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            Call ResetControl()
            bolFormLoad = False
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
            Me.pnlHeader.BackColor = Drawing.Color.LightGray
            Me.pnlDetail.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
            If Not bolFormLoad Then
                Call LoadDataInGrid()
            End If

        Else

            Me.BackColor = Drawing.Color.RosyBrown
            Me.pnlHeader.BackColor = Drawing.Color.RosyBrown
            Me.pnlDetail.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
            If Not bolFormLoad Then
                Call LoadDataInGrid()
            End If


        End If
    End Sub
#End Region

#Region " Reset Control "
    Private Sub ResetControl()
        With Me
            .txtWorker.Tag = 0
            .txtWorker.Text = ""

            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

            txtWorker.Focus()
        End With
    End Sub
#End Region

#Region " Help Button Click "
    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        pnlHelpGrid.Visible = False
        txtWorker.Tag = 0
        txtWorker.Text = ""

        txtWorker.Focus()
    End Sub

#End Region

    Private Sub txtWorker_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtWorker.KeyUp
        If e.KeyCode <> Keys.Tab And txtWorker.Text <> "" Then
            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbWorker
            SearchControl.HelpField = "WorkerName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False
            SearchControl.txtSearch.Text = txtWorker.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Process Help"
        End If
    End Sub

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
        Try


            txtWorker.Text = r(1)
            txtWorker.Tag = r(0)

            dtpFromDate.Focus()

            Call LoadDataInGrid()

            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Process Button Click "

    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        Call LoadDataInGrid()
    End Sub

#End Region

#Region " Load Data In Grid "

    Private Sub LoadDataInGrid()

        Dim intColCount As Integer
        Dim dblTotalQuantity As Double
        Dim dblTotalAmount As Double

        Try
            strSql = "SELECT    tranJobOutHeader.DocumentDate, " & _
                     "       tranJobOutHeader.DocumentNoPrefix+''+tranJobOutHeader.DocumentNo+''+tranJobOutHeader.DocumentNoSufix As DocumentNo, " & _
                     "       ISNULL(mstTagItem.Name,mstItem.Name) As ItemName,  " & _
                     "       ISNULL(mstDesignNo.Name,'') As DesignNo,  " & _
                     "       ISNULL(tranJobOutItemIssueDetail.Quantity,0) - ISNULL((SELECT SUM(Quantity) fROM tranJobInNewItemDetail Where tranJobInNewItemDetail.JobOutItemReceivedDetailCode = tranJobOutItemIssueDetail.Code),0) As Quantity,  " & _
                     "       ISNULL(tranJobOutItemIssueDetail.CostRate,0) As Rate,  " & _
                     "       (ISNULL(tranJobOutItemIssueDetail.Quantity,0) - ISNULL((SELECT SUM(Quantity) fROM tranJobInNewItemDetail Where tranJobInNewItemDetail.JobOutItemReceivedDetailCode = tranJobOutItemIssueDetail.Code),0)) *  ISNULL(tranJobOutItemIssueDetail.CostRate,0) As Amount,  " & _
                     "       tranJobOutHeader.ReferenceNo As ReferenceNo " & _
                     "FROM   tranJobOutHeader " & _
                     "       INNER JOIN tranJobOutItemIssueDetail ON tranJobOutHeader.Code = tranJobOutItemIssueDetail.HeaderCode And tranJobOutItemIssueDetail.ItemStatus = " & ProductionItemStatus.Pending & "  " & _
                     "       LEFT JOIN mstTagItem ON tranJobOutItemIssueDetail.TagItemCode = mstTagItem.Code " & _
                     "       LEFT JOIN mstItem ON tranJobOutItemIssueDetail.ItemCode = mstItem.Code " & _
                     "       LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                     "WHERE   ((" & btyEntryType & " = 0 And tranJobOutHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_JOB_ORDER_OUT & ") Or (" & btyEntryType & " = 1 And tranJobOutHeader.VoucherTypeCode = " & CONST_VOUCHERTYPE_JOB_ORDER_OUT_OTHER & ")) "

            If txtWorker.Tag <> 0 Then
                strSql = strSql & " And tranJobOutHeader.WorkerCode = " & txtWorker.Tag & " "
            End If

            strSql = strSql & "       And tranJobOutHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' " & _
                              "       And tranJobOutHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " "

            dtbPendingData = oGetRecordSet.OpenRecordSet(strSql)

            For Each column As DataColumn In dtbPendingData.Columns
                dgIssueDetail.Columns(intColCount).DataPropertyName = dtbPendingData.Columns(intColCount).ToString
                intColCount += 1
            Next

            myDataView = New DataView(dtbPendingData)

            dgIssueDetail.DataSource = myDataView

            If dtbPendingData.Rows.Count > 0 Then
                dblTotalQuantity = Format((From p As DataRow In dtbPendingData.Rows _
                                                Select CType(p("Quantity"), Double)).Sum(), "#0.00")


                dblTotalAmount = Format((From p As DataRow In dtbPendingData.Rows _
                                                Select CType(p("Amount"), Double)).Sum(), "#0.00")

            Else
                dblTotalQuantity = 0
            End If

            dgSummary.Columns(Cons_Grid_Issue_Quantity).HeaderText = Format(dblTotalQuantity, "#0.00")
            dgSummary.Columns(Cons_Grid_Issue_Amount).HeaderText = Format(dblTotalAmount, "#0.00")


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Tool Exit Click "
    Private Sub btnToolExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Tool Print Click "
    Private Sub btnToolPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Try
            If dtbPendingData.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer
                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_PRODUCTION_PROCESSWISE_PENDING_LIST.rdlc"

                If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_PRODUCTION_PROCESSWISE_PENDING_LIST.rdlc") Then
                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_PRODUCTION_PROCESSWISE_PENDING_LIST.rdlc"
                Else
                    ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_PRODUCTION_PROCESSWISE_PENDING_LIST.rdlc"
                End If


                Dim p As ReportParameter() = New ReportParameter(3) {}
                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", CStr(Me.Text))
                p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))
                p(3) = New ReportParameter("ReportType", "Worker : " & CStr(txtWorker.Text))

                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PRODUCTION_PROCESSWISE_PENDING_LIST", dtbPendingData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

End Class