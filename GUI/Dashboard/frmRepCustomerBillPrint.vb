#Region " Imports "

Imports Business
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports Microsoft.Office.Interop

#End Region

Public Class frmRepCustomerBillPrint
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim dtbReportData As New DataTable
    Dim OReportData As New Business.GetRecordSet
    Dim strSQL As New System.Text.StringBuilder

    Dim myDataView As DataView

    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer
    Dim dtbCustomer As DataTable

    Dim btyEntryType As Byte

#End Region

#Region " Constants For Grid "

    Const GRID_COLUMN_CODE As Byte = 0
    Const GRID_COLUMN_DATE As Byte = 1
    Const GRID_COLUMN_DOCUMENTNO As Byte = 2
    Const GRID_COLUMN_NETAMOUNT As Byte = 3
    Const GRID_COLUMN_NOTES As Byte = 4
    Const GRID_COLUMN_PRINT As Byte = 5

#End Region

#Region " Form Load "
    Private Sub frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbCustomer = oCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
            Call ResetControl()
            txtCustomer.Focus()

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
            Call GetCustomerBillData()
        ElseIf e.KeyCode = Keys.F9 Then
            Call SetEntryType(CONST_ENTRYTYPE_LEGAL)
            Call GetCustomerBillData()
        End If
    End Sub
#End Region

#Region " Reset Controls "

    Private Sub ResetControl()

        With Me

            .txtCustomer.Tag = 0
            .txtCustomer.Text = "" 
            .dtpFromDate.Text = ObjInfoCtl.datYearStartDate
            .dtpToDate.Text = ObjInfoCtl.datYearEndDate
            btyEntryType = CONST_ENTRYTYPE_LEGAL
            Call SetEntryType(btyEntryType)

        End With
    End Sub

#End Region

#Region " Set Entry Type "
    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.grpMain.BackColor = Drawing.Color.LightGray
            Me.pnlReportData.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else

            Me.BackColor = Drawing.Color.RosyBrown

            Me.grpMain.BackColor = Drawing.Color.RosyBrown
            Me.pnlReportData.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If

    End Sub
#End Region

#Region " Get Stock Data "

    Private Sub GetCustomerBillData()

        Dim strGroupBy As String = String.Empty
        Dim strSecondGroupBy As String = String.Empty
        If txtCustomer.Text = "" Then
            MsgBox("Please Enter Customer", MsgBoxStyle.Information, "Dynamic")
            txtCustomer.Focus()
            Exit Sub
        End If
        Try

            strSQL = New System.Text.StringBuilder

            strSQL.Append("SELECT   A.Code, " & _
                          "         A.DocumentDate, " & _
                          "         A.DocumentNo, " & _
                          "         SUM(A.NetAmount) AS NetAmount, " & _
                          "         A.Notes As Notes, " & _
                          "         1 As PrintBill " & _
                          "FROM     (SELECT tranSalesHeader.Code, " & _
                          "                 tranSalesHeader.DocumentDate, " & _
                          "                 tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                          "                 tranSalesHeader.NetAmount, " & _
                          "                 tranSalesHeader.Notes " & _
                          "         FROM    tranSalesHeader  " & _
                          "         WHERE   tranSalesHeader.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                          "                 tranSalesHeader.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' AND " & _
                          "                 tranSalesHeader.CustomerCode = " & txtCustomer.Tag & " " & _
                          "         UNION ALL " & _
                          "         SELECT  tranSalesHeaderI.Code, " & _
                          "                 tranSalesHeaderI.DocumentDate, " & _
                          "                 tranSalesHeaderI.DocumentNoPrefix+''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix As DocumentNo, " & _
                          "                 tranSalesHeaderI.NetAmount, " & _
                          "                 tranSalesHeaderI.Notes " & _
                          "         FROM    tranSalesHeaderI " & _
                          "         WHERE   1 = " & btyEntryType & " AND " & _
                          "                 tranSalesHeaderI.CompanyCode = " & ObjInfoCtl.CompanyCode & " AND " & _
                          "                 tranSalesHeaderI.DocumentDate Between '" & Format(CDate(dtpFromDate.Text), "yyyy-MM-dd") & "' AND '" & Format(CDate(dtpToDate.Text), "yyyy-MM-dd") & "' AND " & _
                          "                 tranSalesHeaderI.CustomerCode = " & txtCustomer.Tag & " " & _
                          "         ) AS A " & _
                          "GROUP BY A.Code, " & _
                          "         A.DocumentDate, " & _
                          "         A.DocumentNo, " & _
                          "         A.Notes " & _
                          "ORDER BY A.DocumentDate ASC, A.Code ASC ")


            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            myDataView = New DataView(dtbReportData)

            dgStockData.Columns(GRID_COLUMN_CODE).DataPropertyName = dtbReportData.Columns("Code").ToString
            dgStockData.Columns(GRID_COLUMN_DATE).DataPropertyName = dtbReportData.Columns("DocumentDate").ToString
            dgStockData.Columns(GRID_COLUMN_DOCUMENTNO).DataPropertyName = dtbReportData.Columns("DocumentNo").ToString
            dgStockData.Columns(GRID_COLUMN_NETAMOUNT).DataPropertyName = dtbReportData.Columns("NetAmount").ToString
            dgStockData.Columns(GRID_COLUMN_NOTES).DataPropertyName = dtbReportData.Columns("Notes").ToString
            dgStockData.Columns(GRID_COLUMN_PRINT).DataPropertyName = dtbReportData.Columns("PrintBill").ToString

            dgStockData.DataSource = myDataView

            If dgStockData.Rows.Count > 0 Then
                dgStockData.Rows(0).Selected = False
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " TextBox Key Up Event "
    Private Sub txtCustomer_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustomer.KeyUp
        If e.KeyCode <> Keys.Tab And txtCustomer.Text <> "" Then

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbCustomer

            SearchControl.HelpField = "CustomerName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCustomer.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Customer Help"

        End If
    End Sub

#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click


        txtCustomer.Tag = r(0)
        txtCustomer.Text = r(1)

        dtpFromDate.Focus()

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Help Close "
    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()


        txtCustomer.Tag = 0
        txtCustomer.Text = ""

        txtCustomer.Focus()


    End Sub

#End Region

#Region " Button Process Click "
    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        Call GetCustomerBillData()
    End Sub
#End Region


#Region " Exit Button Click "

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Print "
    Private Sub btnToolPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnToolPrint.Click
        Dim strSelectedCode As New System.Text.StringBuilder

        Try
            For intX As Integer = 0 To dgStockData.RowCount - 1
                If Not IsDBNull(dgStockData.Item(GRID_COLUMN_PRINT, intX).Value) Then
                    If dgStockData.Item(GRID_COLUMN_PRINT, intX).Value Then
                        strSelectedCode.Append(" ," & dgStockData.Item(GRID_COLUMN_CODE, intX).Value)
                    End If
                End If
            Next

            If Len(strSelectedCode.ToString) > 2 Then
                strSelectedCode.Remove(0, 2)
            End If

            strSQL = New System.Text.StringBuilder

            strSQL.Append("SELECT tranSalesHeader.DocumentDate, " & _
                          "     tranSalesHeader.DocumentNoPrefix+''+tranSalesHeader.DocumentNo+''+tranSalesHeader.DocumentNoSufix As DocumentNo, " & _
                          "     tranSalesHeader.CustomerName, " & _
                          "     ISNULL(mstCustomer.Address1,'') As Address1, " & _
                          "     ISNULL(mstCustomer.Address2,'') As Address2, " & _
                          "     ISNULL(CustomerCity.Name,'') AS CityName, " & _
                          "     ISNULL(mstCustomer.PinCode,'') AS PinCode, " & _
                          "     tranSalesHeader.DueDate, " & _
                          "     tranSalesHeader.DeliveryDateTime, " & _
                          "     tranSalesHeader.TrialDateTime, " & _
                          "     tranSalesHeader.Notes, " & _
                          "     tranSalesHeader.VATPercentage, " & _
                          "     tranSalesHeader.AddVATPercentage, " & _
                          "     tranSalesHeader.VATAmount, " & _
                          "     tranSalesHeader.AdditionalVAT, " & _
                          "     tranSalesHeader.CSTPercentage, " & _
                          "     tranSalesHeader.CSTAmount, " & _
                          "     tranSalesHeader.FreightPercentage, " & _
                          "     tranSalesHeader.FreightAmount, " & _
                          "     tranSalesHeader.AdditionalCharges, " & _
                          "     ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "     ISNULL(mstCustomer.GSTNo,'') As CustomerTinNo, " & _
                          "     ISNULL(mstCompany.Name,'') As CompanyName," & _
                          "     ISNULL(mstCompany.Address1,'') As CompanyAddress1, " & _
                          "     ISNULL(mstCompany.Address2,'') As CompanyAddress2, " & _
                          "     ISNULL(mstCity.Name,'') AS CompanyCity, " & _
                          "     ISNULL(mstCompany.PinCode,'') As CompanyPinCode," & _
                          "     ISNULL(mstCompany.PhoneNo,'') As CompanyPhoneNo, " & _
                          "     ISNULL(mstCompany.MobileNo,'') As CompanyMobileNo, " & _
                          "     ISNULL(mstCompany.EmailID,'') As CompanyEmailID, " & _
                          "     ISNULL(mstCompany.WebSite,'') As CompanyWebSite, " & _
                          "     ISNULL(mstCompany.CSTNo,'') As CompanyCSTNo, " & _
                          "     ISNULL(mstCompany.STNo,'') As CompanySTNo, " & _
                          "     ISNULL(mstCompany.PrintMode,1) As PrintMode, " & _
                          "     ISNULL(mstCompany.SalesBillFileName,'') As SalesBillFileName, " & _
                          "     ISNULL(mstUser.Name,'') As BillEntryUserName, " & _
                          "     ISNULL(mstSalesMan.SalesManCodePrefix+''+mstSalesMan.SalesManCode+''+mstSalesMan.SalesManCodeSufix,'') As SalesManCode, " & _
                          "     ISNULL(mstSalesMan.Name,'') As SalesManName, " & _
                          "     ISNULL(mstTagItem.Name,ISNULL(mstItem.Name,tranSalesDetail.ItemName)) As ItemName, " & _
                          "     ISNULL(mstItem.ItemNameGujarati,'') As ItemNameGujarati, " & _
                          "     ISNULL(mstTagItem.ShortName,ISNULL(mstItem.ShortName,'')) As ItemShortName, " & _
                          "     ISNULL(mstTagItem.BarCode,'') As BarCode, " & _
                          "     ISNULL(mstSize.Name,'') As SizeName, " & _
                          "     ISNULL(mstColor.Name,'') As ColorName, " & _
                          "     ISNULL(mstLotNo.Name,'') As LotNo, " & _
                          "     ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                          "     ISNULL(tranSalesDetail.ItemNotes,'') As ItemNotes, " & _
                          "     ISNULL(mstAgent.Name,'') As AgentName, " & _
                          "     ISNULL(mstTransport.Name,'') As TransportName, " & _
                          "     tranSalesHeader.LRNo As LRNo, " & _
                          "     tranSalesHeader.EstimateNo As EstimateNo, " & _
                          "     tranSalesHeader.EstimateDate As EstimateDate, " & _
                          "     tranSalesHeader.BaleNo As BaleNo, " & _
                          "     tranSalesHeader.LRDate As LRDate, " & _
                          "     tranSalesDetail.Quantity As Quantity, " & _
                          "     tranSalesDetail.QuantityDescription As QuantityDescription, " & _
                          "     tranSalesDetail.Pcs As Pcs, " & _
                          "     tranSalesDetail.Rate As Rate, " & _
                          "     tranSalesDetail.NetRate As NetRate, " & _
                          "     tranSalesDetail.VATAmount As ItemVATAmount, " & _
                          "     tranSalesDetail.AddVATAmount As ItemAddVATAmount, " & _
                          "     tranSalesDetail.LessPercentage As LessPercentage, " & _
                          "     tranSalesDetail.LessAmount As LessAmount, " & _
                          "     tranSalesDetail.Amount As Amount, " & _
                          "     tranSalesDetail.IsReturnItem, " & _
                          "     GetDate() As PrintDateTime, " & _
                          "     ISNULL(mstUOM.Symbol,'') As Unit, " & _
                          "     ISNULL(mstUOM.CalculatorRequired,0) As CalculatorRequired, " & _
                          "     ISNULL((SELECT L.GrossAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.GrossAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS GrossAmount, " & _
                          "     ISNULL((SELECT L.VATAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.VATAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS VATAmount, " & _
                          "     ISNULL((SELECT L.AdditionalVAT From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.AdditionalVAT From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS AdditionalVAT, " & _
                          "     ISNULL((SELECT L.DiscountAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.DiscountAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS DiscountAmount, " & _
                          "     ISNULL((SELECT L.RoundOffAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.RoundOffAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS RoundOffAmount, " & _
                          "     ISNULL((SELECT L.NetAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.NetAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS NetAmount, " & _
                          "     ISNULL((SELECT L.ReceivedAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.ReceivedAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS ReceivedAmount, " & _
                          "     ISNULL((SELECT L.OutStandingAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.OutStandingAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS OutStandingAmount, " & _
                          "     ISNULL((SELECT L.ReceivedAmountCard From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.ReceivedAmountCard From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS ReceivedAmountCard, " & _
                          "     ISNULL((SELECT L.SalesReturnAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.SalesReturnAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=" & btyEntryType & ")), 0) AS SalesReturnAmount " & _
                          "FROM tranSalesHeader " & _
                          "     LEFT JOIN tranSalesDetail On transalesheader.code = tranSalesDetail.HeaderCode " & _
                          "     LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code " & _
                          "     LEFT JOIN mstUser On tranSalesHeader.UserCode = mstUser.Code " & _
                          "     LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code " & _
                          "     LEFT JOIN mstCity ON mstCompany.CityCode = mstCity.Code " & _
                          "     LEFT JOIN mstCity CustomerCity On mstCustomer.CityCode = CustomerCity.Code " & _
                          "     LEFT JOIN mstSalesMan ON tranSalesHeader.SalesManCode = mstSalesMan.Code " & _
                          "     LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code " & _
                          "     LEFT JOIN mstItem ON tranSalesDetail.ItemCode = mstItem.Code " & _
                          "     LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                          "     LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                          "     LEFT JOIN mstAgent ON tranSalesHeader.AgentCode = mstAgent.Code " & _
                          "     LEFT JOIN mstTransport ON tranSalesHeader.TransportCode = mstTransport.Code " & _
                          "     LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                          "     LEFT JOIN mstUOM ON mstItemCategory.UOMCode = mstUOM.Code " & _
                          "     LEFT JOIN mstLotNo On mstTagItem.LotNoCode = mstLotNo.Code " & _
                          "     LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                          "Where tranSalesHeader.Code IN (" & strSelectedCode.ToString & ") " & _
                          " UNION ALL " & _
                          "SELECT tranSalesHeaderI.DocumentDate, " & _
                          "     tranSalesHeaderI.DocumentNoPrefix+''+tranSalesHeaderI.DocumentNo+''+tranSalesHeaderI.DocumentNoSufix As DocumentNo, " & _
                          "     tranSalesHeaderI.CustomerName, " & _
                          "     ISNULL(mstCustomer.Address1,'') As Address1, " & _
                          "     ISNULL(mstCustomer.Address2,'') As Address2, " & _
                          "     ISNULL(CustomerCity.Name,'') AS CityName, " & _
                          "     ISNULL(mstCustomer.PinCode,'') AS PinCode, " & _
                          "     tranSalesHeaderI.DueDate, " & _
                          "     tranSalesHeaderI.DeliveryDateTime, " & _
                          "     tranSalesHeaderI.TrialDateTime, " & _
                          "     tranSalesHeaderI.Notes, " & _
                          "     tranSalesHeaderI.VATPercentage, " & _
                          "     tranSalesHeaderI.AddVATPercentage, " & _
                          "     tranSalesHeaderI.VATAmount, " & _
                          "     tranSalesHeaderI.AdditionalVAT, " & _
                          "     tranSalesHeaderI.CSTPercentage, " & _
                          "     tranSalesHeaderI.CSTAmount, " & _
                          "     tranSalesHeaderI.FreightPercentage, " & _
                          "     tranSalesHeaderI.FreightAmount, " & _
                          "     tranSalesHeaderI.AdditionalCharges, " & _
                          "     ISNULL(mstCustomer.MobileNo,'') As CustomerMobileNo, " & _
                          "     ISNULL(mstCustomer.GSTNo,'') As CustomerTinNo, " & _
                          "     ISNULL(mstCompany.Name,'') As CompanyName, " & _
                          "     ISNULL(mstCompany.Address1,'') As CompanyAddress1, " & _
                          "     ISNULL(mstCompany.Address2,'') As CompanyAddress2, " & _
                          "     ISNULL(mstCity.Name,'') AS CompanyCity, " & _
                          "     ISNULL(mstCompany.PinCode,'') As CompanyPinCode, " & _
                          "     ISNULL(mstCompany.PhoneNo,'') As CompanyPhoneNo, " & _
                          "     ISNULL(mstCompany.MobileNo,'') As CompanyMobileNo, " & _
                          "     ISNULL(mstCompany.EmailID,'') As CompanyEmailID, " & _
                          "     ISNULL(mstCompany.WebSite,'') As CompanyWebSite, " & _
                          "     ISNULL(mstCompany.CSTNo,'') As CompanyCSTNo, " & _
                          "     ISNULL(mstCompany.STNo,'') As CompanySTNo, " & _
                          "     ISNULL(mstCompany.PrintMode,1) As PrintMode, " & _
                          "     ISNULL(mstCompany.SalesBillFileName,'') As SalesBillFileName, " & _
                          "     ISNULL(mstUser.Name,'') As BillEntryUserName, " & _
                          "     ISNULL(mstSalesMan.SalesManCodePrefix+''+mstSalesMan.SalesManCode+''+mstSalesMan.SalesManCodeSufix,'') As SalesManCode, " & _
                          "     ISNULL(mstSalesMan.Name,'') As SalesManName, " & _
                          "     ISNULL(mstTagItem.Name,ISNULL(mstItem.Name,tranSalesDetailI.ItemName)) As ItemName, " & _
                          "     ISNULL(mstItem.ItemNameGujarati, '') As ItemNameGujarati, " & _
                          "     ISNULL(mstTagItem.ShortName,ISNULL(mstItem.ShortName,'')) As ItemShortName, " & _
                          "     ISNULL(mstTagItem.BarCode,'') As BarCode, " & _
                          "     ISNULL(mstSize.Name,'') As SizeName, " & _
                          "     ISNULL(mstColor.Name,'') As ColorName, " & _
                          "     ISNULL(mstLotNo.Name,'') As LotNo, " & _
                          "     ISNULL(mstDesignNo.Name,'') As DesignNo, " & _
                          "     ISNULL(tranSalesDetailI.ItemNotes,'') As ItemNotes, " & _
                          "     ISNULL(mstAgent.Name,'') As AgentName, " & _
                          "     ISNULL(mstTransport.Name,'') As TransportName, " & _
                          "     tranSalesHeaderI.LRNo As LRNo, " & _
                          "     tranSalesHeaderI.EstimateNo As EstimateNo, " & _
                          "     tranSalesHeaderI.EstimateDate As EstimateDate, " & _
                          "     tranSalesHeaderI.BaleNo As BaleNo, " & _
                          "     tranSalesHeaderI.LRDate As LRDate, " & _
                          "     tranSalesDetailI.Quantity As Quantity, " & _
                          "     tranSalesDetailI.QuantityDescription As QuantityDescription, " & _
                          "     tranSalesDetaili.Pcs As Pcs, " & _
                          "     tranSalesDetailI.Rate As Rate, " & _
                          "     tranSalesDetailI.NetRate As NetRate, " & _
                          "     tranSalesDetailI.VATAmount As ItemVATAmount, " & _
                          "     tranSalesDetailI.AddVATAmount As ItemAddVATAmount, " & _
                          "     tranSalesDetailI.LessPercentage As LessPercentage, " & _
                          "     tranSalesDetailI.LessAmount As LessAmount, " & _
                          "     tranSalesDetailI.Amount As Amount, " & _
                          "     tranSalesDetailI.IsReturnItem, " & _
                          "      GetDate() As PrintDateTime, " & _
                          "       ISNULL(mstUOM.Symbol,'') As Unit, " & _
                          "     ISNULL(mstUOM.CalculatorRequired,0) As CalculatorRequired, " & _
                         " ISNULL((SELECT L.GrossAmount From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.GrossAmount From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS GrossAmount, " & _
                         " ISNULL((SELECT L.VATAmount From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.VATAmount From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS VATAmount, " & _
                         " ISNULL((SELECT L.AdditionalVAT From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.AdditionalVAT From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS AdditionalVAT, " & _
                         " ISNULL((SELECT L.DiscountAmount From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.DiscountAmount From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS DiscountAmount, " & _
                         " ISNULL((SELECT L.RoundOffAmount From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.RoundOffAmount From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS RoundOffAmount, " & _
                         " ISNULL((SELECT L.NetAmount From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.NetAmount From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS NetAmount, " & _
                         " ISNULL((SELECT L.ReceivedAmount From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.ReceivedAmount From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS ReceivedAmount, " & _
                         " ISNULL((SELECT L.OutStandingAmount From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.OutStandingAmount From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS OutStandingAmount, " & _
                         " ISNULL((SELECT L.ReceivedAmountCard From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.ReceivedAmountCard From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS ReceivedAmountCard, " & _
                         " ISNULL((SELECT L.SalesReturnAmount From tranSalesHeader L Where L.Code = tranSalesHeaderI.Code), 0) +ISNULL((SELECT I.SalesReturnAmount From tranSalesHeaderI I Where I.Code = tranSalesHeaderI.Code And (1=" & btyEntryType & ")), 0) AS SalesReturnAmount " & _
                         "           FROM tranSalesHeaderI  " & _
                          " LEFT JOIN tranSalesDetailI On tranSalesHeaderI.code = transalesdetailI.HeaderCode  " & _
                          " LEFT JOIN mstCompany ON tranSalesHeaderI.CompanyCode = mstCompany.Code " & _
                          " LEFT JOIN mstUser On tranSalesHeaderI.UserCode = mstUser.Code " & _
                          " LEFT JOIN mstCustomer ON tranSalesHeaderI.CustomerCode = mstCustomer.Code " & _
                          " LEFT JOIN mstCity CustomerCity On mstCustomer.CityCode = CustomerCity.Code " & _
                          " LEFT JOIN mstCity ON mstCompany.CityCode = mstCity.Code " & _
                          " LEFT JOIN mstSalesMan ON tranSalesHeaderI.SalesManCode = mstSalesMan.Code " & _
                          " LEFT JOIN mstTagItem ON tranSalesDetailI.TagItemCode = mstTagItem.Code " & _
                          " LEFT JOIN mstItem ON tranSalesDetailI.ItemCode = mstItem.Code " & _
                          " LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                          " LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                         " LEFT JOIN mstAgent ON tranSalesHeaderI.AgentCode = mstAgent.Code " & _
                          " LEFT JOIN mstTransport ON tranSalesHeaderI.TransportCode = mstTransport.Code " & _
                          " LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                          " LEFT JOIN mstUOM ON mstItemCategory.UOMCode = mstUOM.Code " & _
                        " LEFT JOIN mstLotNo On mstTagItem.LotNoCode = mstLotNo.Code " & _
                         " LEFT JOIN mstDesignNo ON mstTagItem.DesignCode = mstDesignNo.Code " & _
                        " Where tranSalesHeaderI.Code IN (" & strSelectedCode.ToString & ") And (1=" & btyEntryType & ")  ")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)

            If dtbReportData.Rows.Count > 0 Then

                Dim ShowViewer As New frmReportViewer
                Dim strCompanyName As String
                Dim dblTotalProfitAmount As Double
                Dim dblProfitKey As Double
                Dim p As ReportParameter()
                Dim strCompanyAddress As String
                Dim strCompanyCity As String
                Dim strContactDetail As String
                Dim strAmountInWord As String
                Dim dtbPendingBills As New DataTable

                strCompanyName = dtbReportData(0)("CompanyName")

                p = New ReportParameter(8) {}

                p(0) = New ReportParameter("CompanyName", strCompanyName)
                p(1) = New ReportParameter("BillType", "")
                p(2) = New ReportParameter("OrigionalDuplicate", "Original")
                p(3) = New ReportParameter("InvoiceType", "Retail Invoice")

                dblTotalProfitAmount = 0
                dblProfitKey = 0

                p(4) = New ReportParameter("TotalProfitCode", dblTotalProfitAmount * dblProfitKey)

                strCompanyAddress = dtbReportData(0)("CompanyAddress1") & dtbReportData(0)("CompanyAddress2")
                strCompanyCity = dtbReportData(0)("CompanyCity")
                strContactDetail = dtbReportData(0)("CompanyPhoneNo") & " " & dtbReportData(0)("CompanyMobileNo")

                p(5) = New ReportParameter("Address", strCompanyAddress)
                p(6) = New ReportParameter("City", strCompanyCity)
                p(7) = New ReportParameter("ContactDetail", strContactDetail)

                strAmountInWord = OReportData.AmtInWord(CDbl(dtbReportData(0)("NetAmount")))

                p(8) = New ReportParameter("AmountInWord", strAmountInWord)

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

                If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "SalesBill.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "SalesBill.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "SalesBill.rdlc"
                    End If

                Else
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "WholeSalesBillDuplicate.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "WholeSalesBillDuplicate.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "WholeSalesBillDuplicate.rdlc"
                    End If

                End If

                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_Proc_SalesBillPrint", dtbReportData))
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_PENDING_WHOLESALE_BILL_SUMMARY", dtbPendingBills))

                ShowViewer.Show()

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub dgStockData_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgStockData.CellContentClick

        If e.ColumnIndex = GRID_COLUMN_PRINT Then
            dgStockData.EndEdit()
        End If

    End Sub
    Private Sub ExportData()
        Dim strSelectedCode As New System.Text.StringBuilder

        Try
            For intX As Integer = 0 To dgStockData.RowCount - 1
                If Not IsDBNull(dgStockData.Item(GRID_COLUMN_PRINT, intX).Value) Then
                    If dgStockData.Item(GRID_COLUMN_PRINT, intX).Value Then
                        strSelectedCode.Append(" ," & dgStockData.Item(GRID_COLUMN_CODE, intX).Value)
                    End If
                End If
            Next

            If Len(strSelectedCode.ToString) > 2 Then
                strSelectedCode.Remove(0, 2)
            End If

            strSQL = New System.Text.StringBuilder

            strSQL.Append("SELECT tranSalesHeader.DocumentNo As  NO,  tranSalesHeader.DocumentDate as BILLDATE,tranSalesHeader.CUSTOMERNAME, " & _
                        " ISNULL(mstTagItem.Name,ISNULL(mstItem.Name,tranSalesDetail.ItemName)) As ITEMNAME, " & _
                        "  tranSalesDetail.Quantity As QUANTITY,      tranSalesDetail.Rate As RATE,tranSalesDetail.Amount as AMOUNT,tranSalesHeader.AdditionalCharges as [TRANS. CHARG],   " & _
                        " ISNULL((SELECT L.GrossAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.GrossAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=0)), 0) AS GROSSAMOUNT, " & _
                         " ISNULL((SELECT L.NetAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.NetAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=0)), 0) AS NETAMOUNT,      ISNULL((SELECT L.ReceivedAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.ReceivedAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=0)), 0) AS RECEVIEDAMOUNT,      ISNULL((SELECT L.OutStandingAmount From tranSalesHeader L Where L.Code = tranSalesHeader.Code), 0) +ISNULL((SELECT I.OutStandingAmount From tranSalesHeaderI I Where I.Code = tranSalesHeader.Code And (1=0)), 0) AS OUTSTANDINGAMOUNT ,'' as [TOTAL PKG] FROM tranSalesHeader      LEFT JOIN tranSalesDetail On transalesheader.code = tranSalesDetail.HeaderCode      LEFT JOIN mstCompany ON tranSalesHeader.CompanyCode = mstCompany.Code      LEFT JOIN mstUser On tranSalesHeader.UserCode = mstUser.Code      LEFT JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code      LEFT JOIN mstCity ON mstCompany.CityCode = mstCity.Code      LEFT JOIN mstCity CustomerCity On mstCustomer.CityCode = CustomerCity.Code     " & _
                        " LEFT JOIN mstTagItem ON tranSalesDetail.TagItemCode = mstTagItem.Code      LEFT JOIN mstItem ON tranSalesDetail.ItemCode = mstItem.Code     " & _
                        " LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code        " & _
                        " Where tranSalesHeader.Code IN (" & strSelectedCode.ToString & ") ")

            dtbReportData = OReportData.OpenRecordSet(strSQL.ToString)  
            Dim oExcel As Excel.Application
            Dim oBook As Excel.Workbook
            Dim oSheet As Excel.Worksheet 

            oExcel = CreateObject("Excel.Application")
            oBook = oExcel.Workbooks.Add(Type.Missing)
            oSheet = oBook.Worksheets(1)
             
            Dim dc As System.Data.DataColumn
            Dim dr As System.Data.DataRow
            Dim colIndex As Integer = 0
            Dim rowIndex As Integer = 0

            'Export the Columns to excel file
            For Each dc In dtbReportData.Columns
                colIndex = colIndex + 1
                oSheet.Cells(1, colIndex) = dc.ColumnName
            Next

            'Export the rows to excel file
            For Each dr In dtbReportData.Rows
                rowIndex = rowIndex + 1
                colIndex = 0
                For Each dc In dtbReportData.Columns
                    colIndex = colIndex + 1
                    oSheet.Cells(rowIndex + 1, colIndex) = dr(dc.ColumnName)
                Next
            Next


            'Set final path
            Dim fileName As String = ObjInfoCtl.StockImagePath & "DrDelearPrice" + ".xls"
            oSheet.Columns.AutoFit()
            'Save file in final path
            oBook.SaveAs(fileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing)

            'Release the objects
            ReleaseObject(oSheet)
            oBook.Close(False, Type.Missing, Type.Missing)
            ReleaseObject(oBook)
            oExcel.Quit()
            ReleaseObject(oExcel)
            'Some time Office application does not quit after automation: so i am calling GC.Collect method.
            GC.Collect()

            MessageBox.Show("Export done successfully!")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub ReleaseObject(ByVal o As Object)
        Try
            While (System.Runtime.InteropServices.Marshal.ReleaseComObject(o) > 0)
            End While
        Catch
        Finally
            o = Nothing
        End Try
    End Sub
    Private Sub export_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles export.Click
        ExportData()
    End Sub
End Class
