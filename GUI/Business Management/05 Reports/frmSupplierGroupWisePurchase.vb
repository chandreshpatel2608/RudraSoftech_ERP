#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmSupplierGroupWisePurchase

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim oSupplierData As New Business.Supplier
    Dim oSupplierEnt As New Entities.Supplier

    Dim dtbCity As DataTable
    Dim dtbSupplier As DataTable

    Dim bolCityHelp As Boolean = False
    Dim bolSupplierHelp As Boolean = False

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder
    Dim btyEntryType As Byte
#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            dtbCity = oCityData.SelectAllCityHelp()
            dtbSupplier = oSupplierData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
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

            .txtCity.Tag = 0
            .txtCity.Text = ""

            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""

            .dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
            .dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")

            .picWaiting.Visible = False
            .StatusLabelInstruction.Text = ""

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

#Region " Print Button Click "
    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Dim objDBError As New Business.DBError
        Try

            picWaiting.Visible = True
            StatusLabelInstruction.Text = "Please Wait Report Is Generated..."
            Me.Refresh()

            Call GetReportData()

            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_SUPPLIERGROUPWISE_PURCHASE.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_SUPPLIERGROUPWISE_PURCHASE.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_SUPPLIERGROUPWISE_PURCHASE.rdlc"
                    End If



                    Dim p As ReportParameter() = New ReportParameter(2) {}

                    p(0) = New ReportParameter("CompanyName", "")
                    p(1) = New ReportParameter("ReportName", "Supplier Wise Purchase")
                    p(2) = New ReportParameter("ReportOptions", "From Date : " & Format(CDate(dtpFromDate.Text), "dd-MM-yyyy") & " To Date : " & Format(CDate(dtpToDate.Text), "dd-MM-yyyy"))

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_SUPPLIERGROUPWISE_PURCHASE", dtbReportData))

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

#Region " Get Report Data "
    Private Sub GetReportData()
        Try
            strSQL = New System.Text.StringBuilder

            strSQL.Append("SELECT   mstTagItem.SupplierGroupCode, " & _
                          "         ISNULL(mstSupplierGroup.Name,'') As SupplierGroupName, " & _
                          "         ISNULL(mstSupplier.Name,'') As SupplierName, " & _
                          "         ISNULL(mstSupplierGroup.CityCode,0) As CityCode, " & _
                          "         ISNULL(mstCity.Name,'') As CityName,  " & _
                          "         mstTagItem.SupplierCode, " & _
                          "         mstTagItem.ItemCode, " & _
                          "         ISNULL(mstItem.Name,'') As ItemName, " & _
                          "         mstTagItem.PurchaseDate, " & _
                          "         mstTagItem.Name, " & _
                          "         mstTagItem.Quantity, " & _
                          "         mstTagItem.SaleQuantity, " & _
                          "         mstTagItem.PurchasePrice, " & _
                          "         mstTagItem.TagPrice,  " & _
                          "         mstTagItem.ReferenceNo " & _
                          "FROM     mstTagItem " & _
                          "         LEFT JOIN mstSupplierGroup ON mstTagItem.SupplierGroupCode  = mstSupplierGroup.Code  " & _
                          "         LEFT JOIN mstSupplier ON mstTagItem.SupplierCode = mstSupplier.Code  " & _
                          "         LEFT JOIN mstCity ON mstSupplierGroup.CityCode = mstCity.Code  " & _
                          "         LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                          "WHERE    mstTagItem.PurchaseDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' ")

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSQL.Append(" And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL)
            Else
                strSQL.Append(" And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_ILLEGAL)
            End If

            If txtCity.Tag > 0 Then
                strSQL.Append(" AND mstSupplier.CityCode = " & txtCity.Tag & "  ")
            End If

            If txtSupplier.Tag > 0 Then
                strSQL.Append(" AND mstSupplier.Code = " & txtSupplier.Tag & "  ")
            End If

            strSQL.Append("ORDER BY mstCity.Name, " & _
                          "         mstSupplier.Name, " & _
                          "         mstTagItem.Name, " & _
                          "         mstTagItem.PurchaseDate")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Help Button Click "
    Private Sub btnCityHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCityHelp.Click

        If dtbCity.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = True
            bolSupplierHelp = False


            SearchControl.dtTable = dtbCity
            SearchControl.HelpField = "CityName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"

        Else
            Call MsgBox("No Records Found for City...!!!")
            Exit Sub

        End If

    End Sub

    Private Sub btnSupplierGroupHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSupplierGroupHelp.Click

        If dtbSupplier.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            bolCityHelp = False
            bolSupplierHelp = True



            SearchControl.dtTable = dtbSupplier
            SearchControl.HelpField = "SupplierName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False


            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Supplier Help"

        Else
            Call MsgBox("No Records Found for Supplier ...!!!")
            Exit Sub

        End If


    End Sub

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolCityHelp Then

            txtCity.Tag = r(0)
            txtCity.Text = r(1)

            dtbSupplier = oSupplierData.SelectCityWiseSupplierForHelp(txtCity.Tag)

            btnSupplierGroupHelp.Focus()

        ElseIf bolSupplierHelp Then

            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)


        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region



End Class