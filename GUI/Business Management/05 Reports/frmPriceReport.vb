#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmPriceReport

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oItemCategoryData As New Business.ItemCategory
    Dim oItemCategoryEnt As New Entities.ItemCategory

    Dim oSupplierData As New Business.Customer
    Dim oSupplierEnt As New Entities.Customer

    '  Dim dtbItemCategory As DataTable
    Dim dtbSupplier As DataTable

    'Dim bolItemCategoryHelp As Boolean = False
    Dim bolSupplierHelp As Boolean = False

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim btyEntryType As Byte

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '  dtbItemCategory = oItemCategoryData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            dtbSupplier = oSupplierData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            Call ResetControl()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me 
            .txtSupplier.Tag = 0
            .txtSupplier.Text = ""
            .picWaiting.Visible = False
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
    Private Sub PrintPriceList() 
        Dim oGetData As New Business.GetRecordSet
        Try
            If ObjInfoCtl.CompanyCode = 4 Then
                If txtSupplier.Text = "" Then
                    dtbReportData = oGetData.OpenRecordSet("select * from view_Partywise_PriceList")
                Else
                    dtbReportData = oGetData.OpenRecordSet("select * from view_Partywise_PriceList where partyName='" & txtSupplier.Text.Replace("'", "''") & "'")
                End If

            Else
                If txtSupplier.Text = "" Then
                    dtbReportData = oGetData.OpenRecordSet("select * from view_PriceList")
                Else
                    dtbReportData = oGetData.OpenRecordSet("select * from view_PriceList where partyName='" & txtSupplier.Text.Replace("'", "''") & "'")
                End If

            End If
           

        Catch ex As Exception
            Call MsgBox(ex.Message)

        End Try
    End Sub
    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Dim objDBError As New Business.DBError
        Try

            picWaiting.Visible = True

            Me.Refresh()

            PrintPriceList()
            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local 
                    If txtSupplier.Text = "" Then
                        Dim p As ReportParameter() = New ReportParameter(1) {}


                        p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                        p(1) = New ReportParameter("ReportName", "Price List")

                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptPriceList.rdlc"
                        ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_View_PriceList", dtbReportData))
                        ShowViewer.RViewer.LocalReport.SetParameters(p)
                        ShowViewer.Show()
                    Else
                        Dim p As ReportParameter() = New ReportParameter(2) {} 
                        p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                        p(1) = New ReportParameter("ReportName", "Price List")
                        p(2) = New ReportParameter("Party", Val(txtSupplier.Text.Replace("'", "''")))
                        If ObjInfoCtl.CompanyCode = 4 Then
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "accountPartyPriceList.rdlc"
                            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet1_view_Partywise_PriceList", dtbReportData))
                        Else
                            ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptPartyPriceList.rdlc"
                            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_View_PriceList", dtbReportData))
                        End If 
                        ShowViewer.RViewer.LocalReport.SetParameters(p)
                        ShowViewer.Show()

                    End If
                    
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                picWaiting.Visible = False

                Me.Refresh()

                Call ResetControl()

            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

 

#Region " Help Button Click "
    Private Sub btnSupplierGroupHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupplierGroupHelp.Click


        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        bolSupplierHelp = True


        SearchControl.dtTable = dtbSupplier
        SearchControl.HelpField = "CustomerName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = ""
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Party Help"

    End Sub

     

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click
 

            txtSupplier.Tag = r(0)
            txtSupplier.Text = r(1)
         

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region




    Private Sub txtSupplier_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSupplier.KeyUp
        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()


        bolSupplierHelp = False


        SearchControl.dtTable = dtbSupplier
        SearchControl.HelpField = "CustomerName"
        SearchControl.LoadDataTableData = True
        SearchControl.SearchGridNew.Columns(0).Visible = False

        SearchControl.txtSearch.Text = txtSupplier.Text
        SearchControl.txtSearch.Focus()
        lblHelpName.Text = "Help"
    End Sub
End Class
