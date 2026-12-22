#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports Newtonsoft.Json.Linq

#End Region

Public Class frmGSTR3B

    Inherits frmParent

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Call DetailReport()
        Call ResetControl()
    End Sub

#End Region

#Region " Detail Report "
    Private Sub DetailReport()

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String
        Dim g As Double
        Dim s As Double
        Dim i As Double
        Dim c As Double
        Dim txtAmt, samt, camt, iamt As Double
        Try

            strSQL = " SELECT sum(tranPurchaseHeader.GrossAmount) as GrossAmount,  sum(tranPurchaseHeader.VatAmount) as SGST,  sum(tranPurchaseHeader.AdditionalVatAmount) as CGST,  sum(tranPurchaseHeader.CSTAmount) AS IGST,  sum( tranPurchaseHeader.NetAmount) AS NetAmount " & _
                        " FROM tranPurchaseHeader  WHERE " & _
                     "          tranPurchaseHeader.YearCode = " & ObjInfoCtl.YearCode & "  AND " & _
                     "          tranPurchaseHeader.CompanyCode = " & txtCompany.Tag & "  AND " & _
                     "          MONTH(tranPurchaseHeader.DocumentDate)= '" & cmbMonth.Text & "'"


            dtbDetail = OReportData.OpenRecordSet(strSQL)
            Dim dt As New DataTable
            strSQL = " SELECT (sum(tranSalesHeader.GrossAmount)-sum(tranSalesHeader.DiscountAmount)) as GrossAmount,sum(vatamount) as s,sum(additionalvat) as c,sum(cstamount) as i,sum(NetAmount) as net FROM transalesheader WHERE" & _
                   "          transalesheader.YearCode = " & ObjInfoCtl.YearCode & "  AND " & _
                   "          transalesheader.CompanyCode = " & txtCompany.Tag & "  AND " & _
                   "          MONTH(transalesheader.DocumentDate) = '" & cmbMonth.Text & "'"
            dt = OReportData.OpenRecordSet(strSQL)

            Dim dtExpense As New DataTable
            strSQL = " SELECT sum(amount) as GrossAmount  FROM tranExpenceEntry WHERE" & _
                   "          tranExpenceEntry.YearCode = " & ObjInfoCtl.YearCode & "  AND " & _
                   "          tranExpenceEntry.CompanyCode = " & txtCompany.Tag & "  AND " & _
                  "          MONTH(tranExpenceEntry.DocumentDate) = '" & cmbMonth.Text & "'"
            dtExpense = OReportData.OpenRecordSet(strSQL)

            Dim dtPurreturn As New DataTable
            strSQL = "select sum(TotalVATAmount) as samt,sum(TotalAddVATAmount) as camt,sum(TotalCSTAmount) as iamt from tranPurchaseReturnHeader " & _
               " where tranPurchaseReturnHeader.CompanyCode = " & txtCompany.Tag & " AND tranPurchaseReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " AND MONTH(tranPurchaseReturnHeader.DocumentDate) = '" & cmbMonth.Text & "' "
            dtPurreturn = OReportData.OpenRecordSet(strSQL)


            Dim dtReturn As New DataTable
            strSQL = "SELECT SUM(GrossAmount) as val,SUM(GrossAmount) as txval,sum(TotalVatAmount) as samt,sum(TotalAddVatAmount) as camt  FROM tranSalesReturnHeader INNER JOIN mstcustomer on mstcustomer.code=tranSalesReturnHeader.customercode " & _
              " where tranSalesReturnHeader.CompanyCode = " & txtCompany.Tag & " And tranSalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " AND MONTH(tranSalesReturnHeader.DocumentDate) = '" & cmbMonth.Text & "' AND mstcustomer.GSTNO <> ''"
            dtReturn = OReportData.OpenRecordSet(strSQL)
            If dtReturn.Rows.Count > 0 Then
                txtAmt = CDbl(dt.Rows(0)(0).ToString()) - CDbl(dtReturn.Rows(0)("txval").ToString())
                samt = CDbl(dt.Rows(0)(1).ToString()) - CDbl(dtReturn.Rows(0)("samt").ToString())
                camt = CDbl(dt.Rows(0)(2).ToString()) - CDbl(dtReturn.Rows(0)("camt").ToString())
                iamt = CDbl(dt.Rows(0)(3).ToString())
            Else
                txtAmt = CDbl(dt.Rows(0)(0).ToString())
                samt = CDbl(dt.Rows(0)(1).ToString())
                camt = CDbl(dt.Rows(0)(2).ToString())
                iamt = CDbl(dt.Rows(0)(3).ToString())
            End If

            If dtbDetail IsNot Nothing Then

                If dtbDetail.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "aGSTR3B.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "aGSTR3B.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "aGSTR3B.rdlc"
                    End If


                    Dim p As ReportParameter() = New ReportParameter(19) {}

                    p(0) = New ReportParameter("CompanyName", txtCompany.Text)
                    p(1) = New ReportParameter("ReportName", Me.Text)
                    p(2) = New ReportParameter("ReportOptions", "Month:" & cmbMonth.Text)
                    p(3) = New ReportParameter("dblInwardSGSTAmount", dtbDetail.Rows(0)(1).ToString())
                    p(4) = New ReportParameter("dblInwardCGSTAmount", dtbDetail.Rows(0)(2).ToString())
                    p(5) = New ReportParameter("dblInwardIGSTAmount", dtbDetail.Rows(0)(3).ToString())
                    p(6) = New ReportParameter("MonthOfReport", cmbMonth.Text)
                    p(7) = New ReportParameter("YearOfReport", ObjInfoCtl.strYearName)
                    p(8) = New ReportParameter("CompanyGSTNo", "")
                    If dtExpense.Rows(0)(0).ToString() = "" Then
                        p(9) = New ReportParameter("PurchaseRCMTaxableAmount", 0)
                    Else
                        p(9) = New ReportParameter("PurchaseRCMTaxableAmount", dtExpense.Rows(0)(0).ToString())
                    End If
                    p(10) = New ReportParameter("PurchaseRCMIGSTAmount", 0)
                    p(11) = New ReportParameter("PurchaseRCMCGSTAmount", 0)
                    p(12) = New ReportParameter("PurchaseRCMSGSTAmount", 0)
                    p(13) = New ReportParameter("G", txtAmt)
                    p(14) = New ReportParameter("I", iamt)
                    p(15) = New ReportParameter("C", camt)
                    p(16) = New ReportParameter("S", samt)
                    p(17) = New ReportParameter("PR_S", dtPurreturn.Rows(0)(0).ToString())
                    p(18) = New ReportParameter("PR_C", dtPurreturn.Rows(0)(1).ToString())
                    p(19) = New ReportParameter("PR_I", dtPurreturn.Rows(0)(2).ToString())

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_GSTR3B", dtbDetail))

                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()

                Else
                    Call MsgBox("No Data Found...!!!")
                End If
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Private Variables And Constants "

    Dim oCompanyData As New Business.Company

    Dim dtbCompany As New DataTable

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Try

            dtbCompany = oCompanyData.SelectAllRecord()
            picWaiting.Visible = False
            StatusLabelInstruction.Text = ""

            Call ResetControl()
            btnCompanyHelp.Focus()
            Me.cmbMonth.SelectedIndex = DateTime.Now.Month.ToString() - 1
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me


            txtCompany.Tag = ObjInfoCtl.CompanyCode
            txtCompany.Text = ObjInfoCtl.strCompanyName

        End With
    End Sub

#End Region

#End Region

#Region " Help Button Click "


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

#Region " Help Close Button Click "

    Private Sub btnHelpClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        SearchControl.Visible = False
    End Sub

#End Region

#Region " Search Double Click "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        txtCompany.Text = r(1)
        txtCompany.Tag = r(0)
        pnlHelpGrid.Visible = False

    End Sub
#End Region

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        JSONReport()
    End Sub
    Private Sub JSONReport()

        Dim dtbDetail, dtPur, dtReturn, dtPurreturn As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL, strPurchase As String
        Dim str As String
        Dim s As String
        Dim txtAmt, samt, camt, Pursamt, Purcamt, Puriamt As Double
        Dim json As String = "{'gstin':"
        Dim returnPer As String = cmbMonth.Text & "    " & Format(DateTime.Now(), "yyyy")
        Try

            strSQL = "SELECT ISNULL(mstCompany.STNo,'') As gstin,(sum(tranSalesHeader.GrossAmount)-sum(tranSalesHeader.DiscountAmount)) As val,(sum(tranSalesHeader.GrossAmount)-sum(tranSalesHeader.DiscountAmount)) As txval,sum(tranSalesHeader.VatAmount) As samt, sum(tranSalesHeader.AdditionalVAT) as camt," & _
                    " sum(tranSalesHeader.CSTAmount) as iamt,0 AS csamt FROM tranSalesHeader " & _
                    " LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                    " WHERE    tranSalesHeader.CompanyCode = " & txtCompany.Tag & " " & _
                  "          AND tranSalesHeader.YearCode = " & ObjInfoCtl.YearCode & " " & _
                  "          AND tranSalesHeader.VoucherTypeCode IN (" & CONST_VOUCHERTYPE_WHOLESALES_TAX & ") " & _
                  "          AND MONTH(tranSalesHeader.DocumentDate) = '" & cmbMonth.Text & "' and tranSalesHeader.CompanyCode =" & ObjInfoCtl.CompanyCode & " " & _
                " GROUP BY  mstCompany.STNo "





            ' json = json & "'osup_det': {'txval':" & dtbDetail.Rows(0)("txval").ToString() & ",'iamt':" & dtbDetail.Rows(0)("iamt").ToString() & ",'camt':" & dtbDetail.Rows(0)("camt").ToString() & ",'samt' :" & dtbDetail.Rows(0)("samt") & ",'csamt':0},'osup_zero':{'txval':0,'iamt':0,'camt':0,'samt':0,'csamt':0},'osup_nil_exmp':{'txval':0,'iamt':0,'camt':0,'samt':0,'csamt':0} ,"

            dtbDetail = OReportData.OpenRecordSet(strSQL)



            str = "SELECT SUM(GrossAmount) as val,SUM(GrossAmount) as txval,sum(TotalVatAmount) as samt,sum(TotalAddVatAmount) as camt  FROM tranSalesReturnHeader " & _
                " where tranSalesReturnHeader.CompanyCode = " & txtCompany.Tag & " And tranSalesReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " AND MONTH(tranSalesReturnHeader.DocumentDate) = '" & cmbMonth.Text & "'  "
            dtReturn = OReportData.OpenRecordSet(str)


            s = "SELECT    isnull( sum(dbo.tranPurchaseHeader.VATAmount),0) as samt, isnull(sum(dbo.tranPurchaseHeader.AdditionalVATAmount),0) as camt,  isnull(sum(dbo.tranPurchaseHeader.CSTAmount),0) as iamt " & _
                " FROM tranPurchaseHeader INNER JOIN dbo.mstCompany ON dbo.tranPurchaseHeader.CompanyCode = dbo.mstCompany.Code where tranPurchaseHeader.CompanyCode = " & txtCompany.Tag & "" & _
                " AND tranPurchaseHeader.YearCode = " & ObjInfoCtl.YearCode & " AND MONTH(tranPurchaseHeader.DocumentDate) = '" & cmbMonth.Text & "' "
            dtPur = OReportData.OpenRecordSet(s)


            strPurchase = "select sum(TotalVATAmount) as samt,sum(TotalAddVATAmount) as camt,sum(TotalCSTAmount) as iamt from tranPurchaseReturnHeader " & _
                " where tranPurchaseReturnHeader.CompanyCode = " & txtCompany.Tag & "  AND tranPurchaseReturnHeader.YearCode = " & ObjInfoCtl.YearCode & " AND MONTH(tranPurchaseReturnHeader.DocumentDate) = '" & cmbMonth.Text & "' "
            dtPurreturn = OReportData.OpenRecordSet(strPurchase)

            If dtbDetail IsNot Nothing Then
                If dtbDetail.Rows.Count > 0 Then


                    If dtReturn.Rows.Count > 0 Then
                        txtAmt = CDbl(dtbDetail.Rows(0)("txval").ToString()) - CDbl(dtReturn.Rows(0)("txval").ToString())
                        samt = CDbl(dtbDetail.Rows(0)("samt").ToString()) - CDbl(dtReturn.Rows(0)("samt").ToString())
                        camt = CDbl(dtbDetail.Rows(0)("camt").ToString()) - CDbl(dtReturn.Rows(0)("camt").ToString())
                    Else
                        txtAmt = CDbl(dtbDetail.Rows(0)("txval").ToString())
                        samt = CDbl(dtbDetail.Rows(0)("samt").ToString())
                        camt = CDbl(dtbDetail.Rows(0)("camt").ToString())
                    End If
                    If dtPurreturn.Rows.Count > 0 Then
                        Pursamt = dtPur.Rows(0)("samt") - dtPurreturn.Rows(0)("samt")
                        Purcamt = dtPur.Rows(0)("camt") - dtPurreturn.Rows(0)("camt")
                        Puriamt = dtPur.Rows(0)("iamt") - dtPurreturn.Rows(0)("iamt")
                    Else
                        Pursamt = dtPur.Rows(0)("samt")
                        Purcamt = dtPur.Rows(0)("camt")
                        Puriamt = dtPur.Rows(0)("iamt")
                    End If

                    json = json & "'" & dtbDetail.Rows(0)("gstin").ToString() & "'" & ",'ret_period':" & "'" & returnPer & "'" & ",'sup_details': { "
                    json = json & "'osup_det': {'txval':" & txtAmt & ",'iamt':" & dtbDetail.Rows(0)("iamt").ToString() & ",'camt':" & camt & ",'samt' :" & samt & ",'csamt':0} ,"
                    json = json & "'isup_rev': {'txval':0,'iamt':0,'camt':0,'samt' :0,'csamt':0},'osup_zero':{'txval':0,'iamt':0,'camt':0,'samt':0,'csamt':0},'osup_nil_exmp':{'txval':0,'iamt':0,'camt':0,'samt':0,'csamt':0} ,"
                    json = json & "'osup_nongst':{'txval':0,'iamt':0,'camt':0,'samt':0,'csamt':0}} ,"
                    json = json & "'itc_elg':{'itc_avl':[{'ty':'IMPG',},"
                    json = json & "{'ty':'IMPG','iamt':0,'camt':0,'samt':0,'csamt':0},"
                    json = json & "{'ty':'IMPS','iamt':0,'camt':0,'samt':0,'csamt':0},"
                    json = json & "{'ty':'ISRC','iamt':0,'camt':0,'samt':0,'csamt':0},"
                    json = json & "{'ty':'ISD','iamt':0,'camt':0,'samt':0,'csamt':0},"
                    json = json & "{'ty':'OTH','iamt':0,'camt':0,'samt':0,'csamt':0}],"


                    json = json & "'itc_rev':[{'ty':'RUL','iamt':0,'camt':0,'samt':0,'csamt':0},"
                    json = json & "{'ty':'OTH','iamt':" & dtPurreturn.Rows(0)("iamt").ToString() & ",'samt' :" & dtPurreturn.Rows(0)("samt") & ",'camt':" & dtPurreturn.Rows(0)("camt").ToString() & ",'csamt':0 }],"
                    json = json & "'itc_net':{'iamt':" & Puriamt & ",'camt':" & Purcamt & ",'samt' :" & Pursamt & ",'csamt':0} ,"
                    json = json & "'itc_inelg':[{'ty':'RUL','iamt':0,'camt':0,'samt':0,'csamt':0},{'ty':'OTH','iamt':0,'camt':0,'samt':0,'csamt':0}]},"
                    json = json & "'inward_sup':{ 'isup_details':[{'ty':'GST','inter':0,'intra':0},{'ty':'NONGST','inter':0,'intra':0}]},'intr_ltfee':{'intr_details':{'iamt':0,'camt':0,'samt':0,'csamt':0},'ltfee_details':{}},"
                    json = json & "'inter_sup':{'unreg_details':[],'comp_details':[],'uin_details':[]}"
                    json = json & "}"
                    Dim read1 = JObject.Parse(json)
                    Dim SaveFileDialog1 As New SaveFileDialog
                    SaveFileDialog1.Filter = "JSON Files (*.json*)|*.json"
                    If SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
                        My.Computer.FileSystem.WriteAllText _
                        (SaveFileDialog1.FileName, read1.ToString(), True)
                    End If
                End If
            Else
                Call MsgBox("No Data Found...!!!")

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
End Class