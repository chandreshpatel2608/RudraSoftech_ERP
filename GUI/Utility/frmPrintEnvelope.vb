#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmPrintEnvelope

    Inherits frmParent


#Region " Private Properties & Methods "


    Dim bolCompanyHelp As Boolean = False
    Dim bolAccountHelp As Boolean = False

    Dim oCompanyData As New Business.Company
    Dim oCompanyEnt As New Entities.Company

    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim oAccountData As New Business.Account
    Dim dtbAccount As DataTable



    Dim strEnvelopeHeading As String
    Dim strCustomerName As String
    Dim strAddress1 As String
    Dim strAddress2 As String

    Dim strCity As String
    Dim strContactNo As String
    Dim strNotes As String
    Dim strCompanyName As String
    Dim strCompanyAddress As String
    Dim strCompanyPhoneNo As String
    Dim btyOnBlankCover As Byte

    Dim dtbCompany As DataTable
    Dim dtbReportData As DataTable
    Dim bolPrintOnBlankCover As Boolean = True
    Dim bolPrintOnPrintedCover As Boolean = False

#End Region

#Region " Form Load "

    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            dtbCompany = oCompanyData.SelectAllRecord()

            Call ResetControl()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Reset Control "

    Private Sub ResetControl()
        With Me
            .txtCompany.Tag = ObjInfoCtl.CompanyCode
            .txtCompany.Text = ObjInfoCtl.strCompanyName

            .txtCustomer.Tag = 0
            .txtCustomer.Text = ""
            'cmbAccountType.SelectedIndex = AccountType.Customer

            .txtPrintName.Text = ""
            .txtPrintAddress1.Text = ""
            .txtPrintAddress2.Text = ""
            .txtPrintCity.Text = ""
            .txtPrintPinCode.Text = ""
            .txtPrintState.Text = ""
            .txtPrintCountry.Text = ""
            .txtPrintPhoneNo.Text = ""
            .txtPrintMobileNo.Text = ""

            oCompanyEnt = oCompanyData.SelectSingleRecord(txtCompany.Tag)
            If oCompanyEnt IsNot Nothing Then
                strCompanyName = txtCompany.Text
                strCompanyAddress = oCompanyEnt.Address1 & " " & oCompanyEnt.Address2

                oCityEnt = oCityData.SelectSingleRecord(oCompanyEnt.CityCode)
                If oCityEnt IsNot Nothing Then
                    strCompanyAddress = strCompanyAddress & " " & oCityEnt.Name
                End If

                strCompanyAddress = strCompanyAddress & " " & oCompanyEnt.PinCode
                strCompanyPhoneNo = oCompanyEnt.PhoneNo & " " & oCompanyEnt.MobileNo


            Else

                strCompanyName = ""
                strCompanyAddress = ""
                strCompanyPhoneNo = ""
            End If


        End With
    End Sub

#End Region

#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Get Print Data "

    Private Sub GetPrintData()
        Dim strSql As String
        Dim OReportData As New Business.GetRecordSet



        Dim strSearchMaster As String = String.Empty

        Try


            strSql = "SELECT    mstAccount.Name As CustomerName, " & _
                  "          mstAccount.Address1 As Address1, " & _
                  "          mstAccount.Address2 As Address2, " & _
                  "          mstAccount.PinCode As PinCode, " & _
                  "          ISNULL(mstCity.Name,'') As CityName, " & _
                  "          ISNULL(mstState.Name,'') As StateName, " & _
                  "          mstAccount.PhoneNo, " & _
                  "          mstAccount.MobileNo, " & _
                  "          mstCompany.Name As CompanyName, " & _
                  "          mstCompany.Address1 As CompanyAddress1, " & _
                  "          mstCompany.Address2 As CompanyAddress2, " & _
                  "          mstCompany.PhoneNo As CompanyPhoneNo, " & _
                  "          CompanyCity.Name As CompanyCityName, " & _
                  "          CompanyCity.STDCode As CompanyCitySTDCode " & _
                  "FROM      mstAccount " & _
                  "          LEFT JOIN mstCity On mstAccount.CityCode = mstCity.Code " & _
                  "          LEFT JOIN mstState On mstCity.StateCode = mstState.Code " & _
                  "          LEFT JOIN mstCompany On mstCompany.Code = " & txtCompany.Tag & " " & _
                  "          LEFT JOIN mstCity CompanyCity On mstCompany.CityCode = CompanyCity.Code " & _
                  "WHERE     mstAccount.Code = " & txtCustomer.Tag



            dtbReportData = OReportData.OpenRecordSet(strSql)

            If dtbReportData.Rows.Count > 0 Then

                txtPrintName.Text = dtbReportData.Rows(0)("CustomerName")
                txtPrintAddress1.Text = dtbReportData.Rows(0)("Address1")
                txtPrintAddress2.Text = dtbReportData.Rows(0)("Address2")
                txtPrintCity.Text = dtbReportData.Rows(0)("CityName")
                txtPrintPinCode.Text = dtbReportData.Rows(0)("PinCode")
                txtPrintState.Text = dtbReportData.Rows(0)("StateName")
                txtPrintPhoneNo.Text = dtbReportData.Rows(0)("PhoneNo")
                txtPrintMobileNo.Text = dtbReportData.Rows(0)("MobileNo")

                strCompanyName = dtbReportData.Rows(0)("CompanyName")
                strCompanyAddress = dtbReportData.Rows(0)("CompanyAddress1") & " " & dtbReportData.Rows(0)("CompanyAddress2") & " " & dtbReportData.Rows(0)("CompanyCityName")
                strCompanyPhoneNo = "Phone No : " & dtbReportData.Rows(0)("CompanyPhoneNo")


            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try


    End Sub
#End Region

#Region " Print Button Click "

    Private Sub btnToolPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click

        Try


            strEnvelopeHeading = txtPrintCity.Text
            strCustomerName = txtPrintName.Text
            strAddress1 = txtPrintAddress1.Text
            strAddress2 = txtPrintAddress2.Text
            strCity = txtPrintCity.Text & " " & txtPrintPinCode.Text & " " & txtPrintState.Text
            strContactNo = IIf(txtPrintPhoneNo.Text <> "", "(P) ", "") & txtPrintPhoneNo.Text & IIf(txtPrintMobileNo.Text <> "", " (M) ", "") & txtPrintMobileNo.Text
            strNotes = txtNotesEnglish.Text

            If rdoOnBlankCover.Checked Then
                btyOnBlankCover = CONST_YES
            Else
                btyOnBlankCover = CONST_NO
            End If

            Dim ShowViewer As New frmReportViewer

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local


            'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_UTILITY_ENVELOPE_ENGLISH.rdlc"
            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "REP_UTILITY_ENVELOPE_ENGLISH.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "REP_UTILITY_ENVELOPE_ENGLISH.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "REP_UTILITY_ENVELOPE_ENGLISH.rdlc"
            End If



            Dim p As ReportParameter() = New ReportParameter(10) {}


            p(0) = New ReportParameter("EnvelopeHeading", strEnvelopeHeading)
            p(1) = New ReportParameter("CustomerName", strCustomerName)
            p(2) = New ReportParameter("Address1", strAddress1)
            p(3) = New ReportParameter("Address2", strAddress2)
            p(4) = New ReportParameter("City", strCity)
            p(5) = New ReportParameter("ContactNo", strContactNo)
            p(6) = New ReportParameter("Notes", strNotes)
            p(7) = New ReportParameter("CompanyName", strCompanyName)
            p(8) = New ReportParameter("CompanyAddress", strCompanyAddress)
            p(9) = New ReportParameter("OnBlankCover", btyOnBlankCover)
            p(10) = New ReportParameter("CompanyPhoneNo", strCompanyPhoneNo)

            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_CITYWISE_CUSTOMERWISE_OUTSTANDING", dtbCompany))
            ShowViewer.RViewer.LocalReport.SetParameters(p)

            ShowViewer.Show()

            'Call ResetControl()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region


#Region " Help Button Click "

#Region " Customer  / Supplier Help "

    Private Sub btnCustomerHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCustomerHelp.Click

        Try


            dtbAccount = oAccountData.SelectAllARAPAccounts(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

            bolCompanyHelp = False
            bolAccountHelp = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbAccount
            SearchControl.HelpField = "AccountName"
            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = ""
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Account Help"

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Company Help "

    Private Sub btnCompanyHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompanyHelp.Click

        If dtbCompany.Rows.Count > 0 Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()


            bolCompanyHelp = True
            bolAccountHelp = False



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

#Region " Help Close "

    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolCompanyHelp Then
            btnCustomerHelp.Focus()
            Exit Sub
        End If

    End Sub

#End Region

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolCompanyHelp Then
            txtCompany.Tag = r(0)
            txtCompany.Text = r(1)

            btnCustomerHelp.Focus()
        Else

            txtCustomer.Tag = r(0)
            txtCustomer.Text = r(1)

            Call GetPrintData()


            txtNotesEnglish.Focus()

        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub
#End Region

End Class