Imports System.Windows.Forms
Imports System.IO
Imports System
Imports System.ServiceProcess
Imports System.Management
Imports Business
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Microsoft.Reporting.WinForms
Public Class frmMain

    Dim intUsageTime As Integer
    Dim intTotalUsageTime As Integer

    Dim oParameterData As New Business.ParameterSetup
    Dim OParameterEnt As New Entities.ParameterSetup

    Dim Hours, Minutes, Seconds As Integer
    Dim bolFormLoad As Boolean = True
    Dim myDataView As DataView

    Dim bolYearChangeCancel As Boolean = False
    Dim bolCompanyChangeCancel As Boolean = False

    Dim dtbDBStockSearch As DataTable

    Const CONS_WRMS_SP_NO As Integer = 106


    Dim oCityData As New Business.City
    Dim oCustomerData As New Business.Customer

    Dim strCurrentVersion As String = "101.0"
    Dim bolShowReminder As Boolean = False

    'Dim CurrentDatabaseVersion As Integer

#Region " Form Close Event "

    Private Sub frmMain_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        If ObjInfoCtl.UserCode <> 1 Then

            Dim objDBError As New Business.DBError

            If intUsageTime > 0 Then
                With OParameterEnt
                    .Code = ParameterSetup.TotalUsage
                    .Value = intTotalUsageTime - intUsageTime
                End With

                objDBError = oParameterData.UpdateRecord(OParameterEnt)
            End If



        End If

        If ObjInfoCtl.AskBackupOnExit = CONST_YES Then
            If MsgBox("Do You Want To Take Database Backup ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                TakeDatabaseBackup()
            End If
        End If

        If m_MediaConnectWatcher IsNot Nothing Then
            m_MediaConnectWatcher.Stop()
            m_MediaConnectWatcher.Dispose()
        End If

    End Sub

#End Region

#Region " Form Load Event "

    Private Sub frmMain_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim dtbCompany As DataTable
        Dim dtbYear As DataTable
        Dim dtbParameterSetup As New DataTable

        Dim oDataCompany As New Business.Company
        Dim oDataYear As New Business.Year

        Dim oDataParameter As New Business.ParameterSetup

        Dim frmLoginShow As New frmLogin
        Dim frmLoading As New SplashScreen1

        Dim dlgResult As DialogResult
        Dim dlgLoading As DialogResult

        'Dim strSQL As String

        'If File.Exists("C:\Windows\setuprudrasoftech.txt") = False Then
        '    'If File.Exists(Application.StartupPath & "\setuprudrasoftech.txt") = False Then
        '    Call MsgBox("You Are Not Authorized To Use This Application...!", MsgBoxStyle.Critical, "Rudra softech...")
        '    Me.Close()
        '    Me.Dispose()
        '    Exit Sub 
        'End If

        Call ChangeSystemDateFormat()
        ' Call CheckVersionUpdates()
        Call CheckSQLService()

        'SERVICE PACK VERSION UPDATE

        MenuStrip.Visible = False

        ToolStripAccouting.Visible = False
        ToolStripCompanyYear.Visible = False

        dlgResult = frmLoginShow.ShowDialog()

        If dlgResult = Windows.Forms.DialogResult.Cancel Then
            Me.Close()
            Me.Dispose()
            Exit Sub
        End If

        ObjInfoCtl.dtbAppParameter = oDataParameter.SelectAllRecord()

        'dlgLoading = frmLoading.ShowDialog

        'If dlgLoading = Windows.Forms.DialogResult.OK Then

        Dim ctl As Control
        Dim ctlMDI As MdiClient

        For Each ctl In Me.Controls
            Try
                ctlMDI = CType(ctl, MdiClient)
                ctlMDI.BackColor = Me.BackColor
            Catch exc As InvalidCastException
            End Try
        Next

        Me.BackgroundImage = New Bitmap(Application.StartupPath & "\GoldGuysWork.jpg")
        Me.BackgroundImageLayout = ImageLayout.Stretch
        'StatusStrip.Visible = True

        'Dim frm As New frmBrowser
        'frm.MdiParent = Me
        'frm.StartPosition = FormStartPosition.CenterScreen
        'frm.Show()

        'Currently dynamic menu is not load for admin user.

        'If ObjInfoCtl.UserCode <> 1 Then
        '    LoadMenu()
        'Else
        bolShowReminder = True
        btnToolCashPayment.Enabled = True
        btnToolReceipt.Enabled = True
        btnToolSalesRetail.Enabled = True
        btnToolCustomer.Enabled = True
        btnToolSupplier.Enabled = True
        btnToolPurchase.Enabled = True
        btnToolPrintBarcode.Enabled = True
        btnToolBankPayment.Enabled = True
        btntoolJV.Enabled = True
        btnToolBankReceipt.Enabled = True
        btnToolAccountInquiry.Enabled = True
        btnToolDayBook.Enabled = True
        btnToolWholeSales.Enabled = True
        ToolStripButton1.Enabled = True
        ToolStripButton2.Enabled = True

        myDataView = New DataView(ObjInfoCtl.dtbAppParameter)

        myDataView.RowFilter = "Code = " & ParameterSetup.BusinessType
        intParaValue = CInt(myDataView.Item(0)("Value"))

        Me.Text = ObjInfoCtl.strCompanyName
        myDataView.RowFilter = "Code = " & ParameterSetup.PanelColor

        MenuStrip.BackColor = Drawing.Color.FromArgb(myDataView.Item(0)("Value"))
        StatusStrip.BackColor = Drawing.Color.FromArgb(myDataView.Item(0)("Value"))

        MenuStrip.Visible = True
        StatusStrip.Visible = True
        ToolStripAccouting.Visible = True
        ToolStripCompanyYear.Visible = True

        lblStatusStripUser.Text = "User : " & ObjInfoCtl.strUserName
        'ToolStripLabelUser.Text = "  User : " & ObjInfoCtl.strUserName
        'ToolStripLabelVersion.Text = " | Version : " & strCurrentVersion
        lblStatusStripVersion.Text = "Version : " & strCurrentVersion

        myDataView.RowFilter = "Code = " & ParameterSetup.LicenceType

        If myDataView.Item(0)("Value") = CONST_LICENCETYPE_DEMO Then

            myDataView.RowFilter = "Code = " & ParameterSetup.TotalUsage
            intTotalUsageTime = myDataView.Item(0)("Value")

            StatusStrip.Visible = True

            If ObjInfoCtl.UserCode <> 1 Then
                If intTotalUsageTime <= 0 Then
                    Call MsgBox("Your Demo Time Has Been Expired.....! " & vbCrLf & vbCrLf & "Contact Rudra softech For Full Version...", MsgBoxStyle.Information, Me.Text)
                    Me.Close()
                    Exit Sub
                End If
            End If

            tmDateTime.Enabled = True
            tmDateTime.Start()

        Else
            tmDateTime.Enabled = False
        End If

        dtbCompany = oDataCompany.SelectAllRecord()

        myDataView.RowFilter = "Code = " & ParameterSetup.DefaultCompanyCode

        With cmbChangeCompany
            .ComboBox.DataSource = dtbCompany
            .ComboBox.DisplayMember = "CompanyName"
            .ComboBox.ValueMember = "CompanyCode"
            .ComboBox.SelectedValue = myDataView.Item(0)("Value")
            ObjInfoCtl.CompanyCode = myDataView.Item(0)("Value")
        End With

        dtbYear = oDataYear.SelectAllRecord()

        With cmbChangeYear
            .ComboBox.DataSource = dtbYear
            .ComboBox.DisplayMember = "ShortName"
            .ComboBox.ValueMember = "Code"
            .ComboBox.SelectedIndex = 0
            ObjInfoCtl.YearCode = cmbChangeYear.ComboBox.SelectedValue
        End With

        Call SetGlobalParameters()
        Call GetGlobalDatabase()
        Call StartDetection()
        Call CheckForReminder()
        cmbHideShowPanel.Visible = True
        cmbHideShowPanel.SelectedIndex = 1
        If ObjInfoCtl.WholeSalesItemSearchBy = 0 Then
            FinalStock.Enabled = False
            FinalStock.Visible = False
            btnToolStock.Enabled = False
            btnToolStock.Visible = False
            openstock.Visible = False
        Else
            FinalStock.Enabled = True
            FinalStock.Visible = True
            btnToolStock.Enabled = True
            btnToolStock.Visible = True
            openstock.Visible = True
        End If
        bolFormLoad = False
        Call CheckAMCDate()
        Me.Refresh()
        If bolShowReminder Then
            Call CheckForReminder()
        End If

    End Sub
    Private Sub ChangeSystemDateFormat()
        If System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern <> "dd/MM/yyyy" Then
            System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("en-US")
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyDecimalSeparator = "."
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator = "."
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyGroupSeparator = ","
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberGroupSeparator = ","
            System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy"
            Microsoft.Win32.Registry.SetValue("HKEY_CURRENT_USER\Control Panel\International", "sShortDate", "dd/MM/yyyy")
        End If


    End Sub
    Private Sub CheckAMCDate()

        Dim strSQL As String
        Dim dtbAMCCheck As DataTable
        Dim oGetData As New Business.GetRecordSet()
        Dim strAMCDueDate As String = String.Empty
        Dim dblAMCAmount As Double

        Try
            strSQL = "SELECT    AMCDueDate, " & _
                     "          AMCAmount " & _
                     "FROM      stmsetupinfo " & _
                     "WHERE     AMCReceived = 0 AND " & _
                     "          (Month(AMCDueDate) <= Month(GetDate())) AND " & _
                     "          (Year(AMCDueDate) = year(GetDate())) "
            dtbAMCCheck = oGetData.OpenRecordSet(strSQL)
            If dtbAMCCheck.Rows.Count > 0 Then
                strAMCDueDate = Format(dtbAMCCheck.Rows(0)("AMCDueDate"), "dd-MM-yyyy")
                dblAMCAmount = dtbAMCCheck.Rows(0)("AMCAmount")

                MessageBox.Show("Dear Customer Your Annual Maintainance Charge Of " & vbCrLf & vbCrLf & "Rs. " & Format(dblAMCAmount, "#0.00") & " Is Pending" & vbCrLf & vbCrLf & "Due Date : " & strAMCDueDate & ".", "Rudra softech", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification)
                If ObjInfoCtl.strUserName <> "Administrator" Then
                    End
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub CheckVersionUpdates()

        Dim strSQL As String
        Dim dtVersionInfo As DataTable
        Dim oGetData As New Business.GetRecordSet()

        Try

            strSQL = "SELECT    Top 1 ServicePackNo, " & _
                     "          PatchNO " & _
                     "FROM      stmWRMSVersionInfo " & _
                     "ORDER BY  ServicePackNo desc"

            dtVersionInfo = oGetData.OpenRecordSet(strSQL)

            If dtVersionInfo IsNot Nothing AndAlso _
               dtVersionInfo.Rows.Count > 0 Then

                strCurrentVersion = dtVersionInfo.Rows(0)("ServicePackNo") & "." & dtVersionInfo.Rows(0)("PatchNo")

                If dtVersionInfo.Rows(0)("ServicePackNo") <> CONS_WRMS_SP_NO Then



                    'If MsgBox("Are You Running Older Version, Do You Want To Update?", MsgBoxStyle.YesNo, "Version Update") = MsgBoxResult.Yes Then
                    '    If File.Exists(Application.StartupPath & "\AutoUpdateApps.exe") Then
                    '        System.Diagnostics.Process.Start(Application.StartupPath & "\AutoUpdateApps.exe")
                    '        End
                    '    Else
                    '        End
                    '    End If
                    'Else
                    '    End
                    'End If

                End If
            Else
                End
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetGlobalDatabase()

        Try

            ObjInfoCtl.dtbCityHelp = oCityData.SelectAllCityHelp()
            ObjInfoCtl.dtbCustomerHelp = oCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

        Catch ex As Exception
            Call MsgBox(ex.Message)

        End Try
    End Sub

    Private Sub SetGlobalParameters()
        Dim OProcedureInfo As New Business.ProcedureInfo
        Dim dtbProcedureName As New DataTable

        Try

            dtbProcedureName = OProcedureInfo.GetProcedureName(ProcedureName.SalesBill)
            If dtbProcedureName.Rows.Count > 0 Then
                ObjInfoCtl.ProcedureNameSalesBill = dtbProcedureName.Rows(0)("ProcedureName")
            End If

            myDataView = New DataView(ObjInfoCtl.dtbAppParameter)

            myDataView.RowFilter = "Code = " & ParameterSetup.NoOfCompanies
            ObjInfoCtl.NoOfCompaniesLicence = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ReportPath
            ObjInfoCtl.ReportPath = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.StockImagePath
            ObjInfoCtl.StockImagePath = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.EmployeeImagePath
            ObjInfoCtl.EmployeeImagePath = myDataView.Item(0)("Value")


            myDataView.RowFilter = "Code = " & ParameterSetup.DefaultEntryType
            ObjInfoCtl.DefaultEntryType = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowZeroStock
            ObjInfoCtl.ShowZeroStock = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CompanyWiseItemSell
            ObjInfoCtl.CompanyWiseSellItem = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.DefaultBarCodeSize
            ObjInfoCtl.DefaultBarCodeSize = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowPrintPreview
            ObjInfoCtl.ShowPrintPreview = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SalesBillPrintMode
            ObjInfoCtl.BillPrintMode = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CustomerID
            ObjInfoCtl.CustomerID = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSEnable
            ObjInfoCtl.SMSEnabled = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ProductionEnable
            ObjInfoCtl.ProductionEnable = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.PortName
            ObjInfoCtl.PortName = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.AnalyticsActivated
            ObjInfoCtl.DashBoardActivated = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.AskBackupOnExit
            ObjInfoCtl.AskBackupOnExit = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.BackupPath
            ObjInfoCtl.BackupPath = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CheckReturnItemSold
            ObjInfoCtl.CheckReturnItemIsSold = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.DebtorsReceiptMode
            ObjInfoCtl.DebtorsReceiptMode = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CreditorsPaymentMode
            ObjInfoCtl.CreditorsPaymentMode = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowCompanyWiseMasters
            ObjInfoCtl.ShowCompanyWiseMasters = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.WholesalesItemSearchBy
            ObjInfoCtl.WholeSalesItemSearchBy = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.WholeSaleTaxInRate
            ObjInfoCtl.WholeSalesTaxInRate = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SensorDetection
            ObjInfoCtl.SensorDetection = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CostRateInSalesBill
            ObjInfoCtl.ShowCostRateInRetailSales = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.WholeSalesDefaultSalesType
            ObjInfoCtl.WholeSalesDefaultSalesType = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowExchangeAmountPanel
            ObjInfoCtl.ShowExchangeAmountPanelInRetailBill = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CashDiscountOnWholeSaleBill
            ObjInfoCtl.CashDiscountOnWholeSaleBill = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSVia
            ObjInfoCtl.SMSVia = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebURL
            ObjInfoCtl.SMSWebURL = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebUserID
            ObjInfoCtl.SMSWebUserID = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebPassword
            ObjInfoCtl.SMSWebPassword = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebSenderID
            ObjInfoCtl.SMSWebsSenderID = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowRetailSalesLastBill
            ObjInfoCtl.ShowRetailSalesLastBill = myDataView.Item(0)("Value")

            'myDataView.RowFilter = "Code = " & ParameterSetup.ManageStockGroupWise
            'ObjInfoCtl.ManageStockGroupWise = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ManualConfigureRetailSales
            ObjInfoCtl.ManualConfigureSalesBill = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ShowItemWiseSalesManInRetailSales
            ObjInfoCtl.ShowItemWiseSalesMan = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.ActivateCompanyBarcode
            ObjInfoCtl.ActivateCompanyBarcode = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.SetItemWiseTaxInWholeSaleBill
            ObjInfoCtl.SetItemWiseTaxInWholeSales = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.CRMEnable
            ObjInfoCtl.CRMEnable = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.AutoSizeIncrementInPurchase
            ObjInfoCtl.AutoIncrementSizeInPurchase = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.RecordSearchType
            ObjInfoCtl.RecordSearchType = myDataView.Item(0)("Value")

            myDataView.RowFilter = "Code = " & ParameterSetup.RetailSalesDefaultNotes
            ObjInfoCtl.RetailSalesDefaultNotes = myDataView.Item(0)("Value")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    'Private Sub ChangeSystemDateFormat()
    '    If System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern <> "dd/MM/yyyy" Then


    '        System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("en-US")
    '        System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyDecimalSeparator = "."
    '        System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator = "."
    '        System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyGroupSeparator = ","
    '        System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberGroupSeparator = ","
    '        System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy"

    '        End

    '    End If


    'End Sub

    Private Sub frmMain_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        'If e.KeyCode = Keys.O And _
        '    e.Modifiers = Keys.Control + Keys.Alt Then
        '    Call MsgBox("Your Data Removed")
        'End If

        'If e.KeyCode = Keys.I And _
        '    e.Modifiers = Keys.Control + Keys.Alt Then
        '    Call MsgBox("Your Data Back")
        'End If

        If e.KeyCode = Keys.F1 Then
            If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
                Dim objfrmMChild As New frmPurchase1
                objfrmMChild.MdiParent = Me
                objfrmMChild.Show()
            ElseIf intParaValue = CONST_BUSINESSTYPE_BARCODE Then
                Dim objfrmMChild As New frmPurchaseBarcode
                objfrmMChild.MdiParent = Me
                objfrmMChild.Show()
            Else
                Dim objfrmMChild As New frmNewPurchase()
                objfrmMChild.MdiParent = Me
                objfrmMChild.Show()
            End If

        ElseIf e.KeyCode = Keys.F2 Then
            If btnToolStock.Enabled Then
                If Not CheckIfOpen("frmStockItemwise") Then
                    Dim frm As New frmStockItemwise
                    frm.MdiParent = Me
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.Show()
                End If
            End If

        ElseIf e.KeyCode = Keys.F3 Then

            If Not CheckIfOpen("frmEstimate") Then
                Dim frm As New frmEstimate
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            End If

        ElseIf e.KeyCode = Keys.F4 Then


            Dim frm As New frmItem
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()

        ElseIf e.KeyCode = Keys.F5 Then
            If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
                Dim frm As New frmTax
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            ElseIf intParaValue = CONST_BUSINESSTYPE_ICECREAM Then
                Dim frm As New frmIceCream
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            ElseIf intParaValue = CONST_BUSINESSTYPE_AGENT Then
                Dim frm As New frmAgentbill
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            ElseIf intParaValue = CONST_BUSINESSTYPE_OTHER Then
                Dim frm As New frmSmallbill
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            ElseIf intParaValue = CONST_BUSINESSTYPE_BARCODE Then
                Dim frm As New frmSalesBarcode
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            ElseIf intParaValue = CONST_BUSINESSTYPE_GARMENT Then
                Dim frm As New frmRedimaid
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            ElseIf intParaValue = CONST_BUSINESSTYPE_Fera Then
                Dim frm As New frmFeraSales
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            ElseIf intParaValue = 9 Then
                Dim frm As New frmlotSales
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            Else
                Dim frm As New frmWholeSales
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            End If

        ElseIf e.KeyCode = Keys.F6 Then
            If btnToolCashPayment.Enabled Then
                If Not CheckIfOpen("frmCashPayment") Then
                    Dim frm As New frmCashPayment
                    frm.MdiParent = Me
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.Show()
                End If
            End If

        ElseIf e.Modifiers = Keys.Control And e.KeyCode = Keys.F7 Then
            If btnToolReceipt.Enabled Then
                If Not CheckIfOpen("frmCashReceipt") Then
                    Dim frm As New frmCashReceipt
                    frm.MdiParent = Me
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.Show()
                End If
            End If

        ElseIf e.KeyCode = Keys.F8 Then
            If btnToolBankReceipt.Enabled Then
                If Not CheckIfOpen("frmBankReceipt") Then
                    Dim frm As New frmBankReceipt
                    frm.MdiParent = Me
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.Show()
                End If
            End If

        ElseIf e.KeyCode = Keys.F9 Then
            If btnToolBankPayment.Enabled Then
                If Not CheckIfOpen("frmBankPayment") Then
                    Dim frm As New frmBankPayment
                    frm.MdiParent = Me
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.Show()
                End If
            End If

        ElseIf e.KeyCode = Keys.F10 Then
            If btntoolJV.Enabled Then
                If Not CheckIfOpen("frmGroupWiseOutStanding") Then
                    Dim frm As New frmGroupWiseOutStanding
                    frm.MdiParent = Me
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.Show()
                End If
            End If

        ElseIf e.KeyCode = Keys.F11 Then
            If btnToolAccountInquiry.Enabled Then
                If Not CheckIfOpen("frmAccountInquiry") Then
                    Dim frm As New frmAccountInquiry
                    frm.MdiParent = Me
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.Show()
                End If
            End If

            'ElseIf e.KeyCode = Keys.F12 Then
            '    If btnToolDayBook.Enabled Then
            '        If Not CheckIfOpen("frmRepDailyActivityStatement") Then
            '            Dim frm As New frmRepDailyActivityStatement
            '            frm.MdiParent = Me
            '            frm.StartPosition = FormStartPosition.CenterScreen
            '            frm.Show()
            '        End If
            '    End If

        End If

    End Sub

#End Region

#Region " Check whether Page is open or not "

    Private Function CheckIfOpen(ByVal frmName As String) As Boolean
        Dim frm As Form
        For Each frm In Me.MdiChildren
            If frm.Name = frmName Then
                frm.Focus()
                Return True
                Exit Function
            End If
        Next
        Return False
    End Function

#End Region

    Private Sub mnuCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmItemCategory") Then
            Dim frm As New frmItemCategory
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub mnuExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExit.Click
        If MsgBox("Do You Want To Close Application ? ", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
            Me.Close()
            Me.Dispose()
        End If
    End Sub

#Region " Report Menu "
    Private Sub SalesRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmSalesRegister") Then
            Dim frm As New frmSalesRegister
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub PurchaseRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseRegisterToolStripMenuItem.Click
        Dim frm As New frmPurchaseRegister
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.dtpFromDate.Text = Format(Date.Today, "dd/MM/yyyy")
        frm.dtpToDate.Text = Format(Date.Today, "dd/MM/yyyy")
        frm.Show()
    End Sub

#End Region

    Private Sub mnuGLAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuGLAccount.Click
        If Not CheckIfOpen("frmGeneralAccount") Then
            Dim frm As New frmGeneralAccount
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ChartOfAccountToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChartOfAccountToolStripMenuItem.Click
        If Not CheckIfOpen("frmAccountGroup") Then
            Dim frm As New frmAccountGroup
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub
    Private Sub CompanyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompanyToolStripMenuItem.Click
        If Not CheckIfOpen("frmCompany") Then
            Dim frm As New frmCompany
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub UserToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UserToolStripMenuItem.Click
        If Not CheckIfOpen("frmUser") Then
            Dim frm As New frmUser
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CountryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CountryToolStripMenuItem.Click
        If Not CheckIfOpen("frmCountry") Then
            Dim frm As New frmCountry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub StateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StateToolStripMenuItem.Click
        If Not CheckIfOpen("frmState") Then
            Dim frm As New frmState
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub CityToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CityToolStripMenuItem.Click
        If Not CheckIfOpen("frmCity") Then
            Dim frm As New frmCity
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub VoucherTypeSetupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VoucherTypeSetupToolStripMenuItem.Click
        If Not CheckIfOpen("frmVoucherType") Then
            Dim frm As New frmVoucherType
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub CustomerGroupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmCustomerGroup") Then
            Dim frm As New frmCustomerGroup
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub CustomerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerToolStripMenuItem.Click
        If Not CheckIfOpen("frmCustomer") Then
            Dim frm As New frmCustomer
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.BringToFront()
            frm.Show()
        End If

    End Sub

    Private Sub SupplierToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupplierToolStripMenuItem.Click
        If Not CheckIfOpen("frmSupplier") Then
            Dim frm As New frmSupplier
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub SalesManToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesManToolStripMenuItem.Click
        If Not CheckIfOpen("frmSalesMan") Then
            Dim frm As New frmNarration
            frm.MdiParent = Me
            frm.Tag = 5
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub MeasurementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MeasurementToolStripMenuItem.Click
        If Not CheckIfOpen("frmUOM") Then
            Dim frm As New frmUOM
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub BrandToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmBrand") Then
            Dim frm As New frmNarration
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub DepartmentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmDepartment") Then
            Dim frm As New frmDepartment
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub StyleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmStyle") Then
            Dim frm As New frmStyle
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub SizeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmSize") Then
            Dim frm As New frmSize
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ColorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmColor") Then
            Dim frm As New frmColor
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ItemCategoryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemCategoryToolStripMenuItem.Click
        If Not CheckIfOpen("frmItemCategory") Then
            Dim frm As New frmItemCategory
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub ItemToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemToolStripMenuItem.Click
        If Not CheckIfOpen("frmItem") Then
            Dim frm As New frmItem
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub BandToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BandToolStripMenuItem.Click
        'Dim frm As New frmBankMasterMain
        If Not CheckIfOpen("frmBank") Then
            Dim frm As New frmBank
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CashToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashToolStripMenuItem.Click
        If Not CheckIfOpen("frmCash") Then
            Dim frm As New frmCash
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub PurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
            Dim frm As New frmPurchase1
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_BARCODE Then
            Dim frm As New frmPurchaseBarcode
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_GARMENT Then
            Dim frm As New frmNewPurchaseG
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        Else
            Dim frm As New frmNewPurchase
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

#Region " Load Menu "

    Private Sub LoadMenu()
        MenuStrip.Items.Clear()
        Dim oData As New Business.Menu
        Dim oEnt As New Entities.Menu

        Dim dtMenu As DataTable = oData.SelectByUserCode(ObjInfoCtl.UserCode)
        Dim drMenu() As DataRow = dtMenu.Select("fkMenuID=0")
        Dim itm As ToolStripMenuItem
        If drMenu.Length > 0 Then
            For i As Integer = 0 To drMenu.Length - 1
                itm = New ToolStripMenuItem
                itm.Text = drMenu(i).Item("strMenuText")
                itm.Tag = drMenu(i).Item("intMenuId")
                If (itm.Tag <> 0) Then
                    AddHandler itm.Click, AddressOf MenuItem_Click
                End If
                BindMenuItem(itm, drMenu(i).Item("intMenuID"), dtMenu)
                MenuStrip.Items.Add(itm)

            Next
        End If

    End Sub

    Private Sub BindMenuItem(ByVal itm As ToolStripMenuItem, ByVal fkMenuId As Integer, ByVal dtMenu As DataTable)
        Dim drMenu() As DataRow = dtMenu.Select("fkMenuID=" & fkMenuId)
        Dim subItm As ToolStripMenuItem
        Dim subItmSep As ToolStripSeparator
        If drMenu.Length > 0 Then
            For i As Integer = 0 To drMenu.Length - 1

                If drMenu(i).Item("blnActive") Then
                    subItm = New ToolStripMenuItem
                    subItm.Text = drMenu(i).Item("strMenuText")
                    subItm.Tag = drMenu(i).Item("intMenuId")

                    If (subItm.Tag <> 0) Then
                        AddHandler subItm.Click, AddressOf MenuItem_Click
                    End If

                    If subItm.Tag = CONST_MENU_SALES Then
                        btnToolSalesRetail.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_STOCK Then
                        btnToolStock.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_PURCHASE Then
                        btnToolPurchase.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_UTILITY_BARCODEPRINT Then
                        btnToolPrintBarcode.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_CASH_RECEIPT Then
                        btnToolReceipt.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_CASH_PAYMENT Then
                        btnToolCashPayment.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_CUSTOMER Then
                        btnToolCustomer.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_SUPPLIER Then
                        btnToolSupplier.Enabled = True
                    End If
                    If subItm.Tag = CONST_MENU_BANK_PAYMENT Then
                        btnToolBankPayment.Enabled = True
                    End If
                    If subItm.Tag = CONST_MENU_GL_TRANSACTION_JOURNALVOUCHER Then
                        btntoolJV.Enabled = True
                    End If
                    If subItm.Tag = CONST_MENU_BANK_RECEIPT Then
                        btnToolBankReceipt.Enabled = True
                    End If
                    If subItm.Tag = CONST_MENU_BUSINESS_TRANSACTION_WHOLESALES Then
                        btnToolWholeSales.Enabled = True
                    End If
                    If subItm.Tag = CONST_MENU_INQUIRY_ACCOUNT_INQUIRY Then
                        btnToolAccountInquiry.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_GENERAL_LEDGER_REP_DAILYACTIVITYSTATEMENT Then
                        btnToolDayBook.Enabled = True
                    End If

                    If subItm.Tag = CONST_MENU_UTILITY_REMINDER Then
                        bolShowReminder = True
                    End If



                    BindMenuItem(subItm, drMenu(i).Item("intMenuID"), dtMenu)
                    itm.DropDownItems.Add(subItm)

                    If drMenu(i).Item("SeperatorAfter") Then
                        subItmSep = New ToolStripSeparator
                        itm.DropDownItems.Add(subItmSep)
                    End If

                End If

            Next
        End If
    End Sub

#End Region

#Region " Menu Click Event "

    Private Sub MenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim itm As New ToolStripMenuItem
        itm = CType(sender, ToolStripMenuItem)

        Dim frmopen As Form
        frmopen = ObjInfoCtl.GetFormObject(itm.Tag)
        If Not frmopen Is Nothing Then
            frmopen.MdiParent = Me
            frmopen.StartPosition = FormStartPosition.CenterScreen
            frmopen.Show()
        End If

    End Sub

#End Region

    Private Sub AgentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmAgent") Then
            Dim frm As New frmAgent
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub TransportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TransportToolStripMenuItem.Click
        If Not CheckIfOpen("frmTransport") Then
            Dim frm As New frmTransport
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ChangePasswordToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChangePasswordToolStripMenuItem.Click
        If Not CheckIfOpen("FrmChangePassword") Then
            Dim frm As New FrmChangePassword
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub TaxSetupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TaxSetupToolStripMenuItem.Click
        If Not CheckIfOpen("frmTaxSetup") Then
            Dim frm As New frmTaxSetup
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub ItemNotesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemNotesToolStripMenuItem.Click
        If Not CheckIfOpen("frmItemNotes") Then
            Dim frm As New frmItemNotes
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub PatternsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmPattern") Then
            Dim frm As New frmPattern
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ParameterSetupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ParameterSetupToolStripMenuItem.Click
        If Not CheckIfOpen("frmParameterSetup") Then
            Dim frm As New frmParameterSetup
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub LogOffToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LogOffToolStripMenuItem.Click
        Dim dlgLogOff As DialogResult
        Dim frmLoginShow As New frmLogin
        Dim OData As New Business.User

        Try

            OData.SetUserLoginOnOff(CONST_USER_LOGIN_OFF, ObjInfoCtl.UserCode)

            dlgLogOff = frmLoginShow.ShowDialog()

            frmLoginShow.txtUserName.Text = ObjInfoCtl.strUserName
            frmLoginShow.txtUserName.Enabled = False
            frmLoginShow.txtPassword.Focus()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub OpeningBalanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpeningBalanceToolStripMenuItem.Click
        If Not CheckIfOpen("frmOpeningBalance") Then
            Dim frm As New frmOpeningBalance
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub
    Private Sub OpeningStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpeningStockToolStripMenuItem.Click
        If Not CheckIfOpen("frmStock") Then
            Dim frm As New frmStock
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ReceiptIssueToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReceiptIssueToolStripMenuItem.Click
        If Not CheckIfOpen("frmReceiptBookIssue") Then
            Dim frm As New frmReceiptBookIssue
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ReceiptToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReceiptToolStripMenuItem1.Click
        If Not CheckIfOpen("frmCashReceipt") Then
            Dim frm As New frmCashReceipt
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AccountSetupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountSetupToolStripMenuItem.Click
        If Not CheckIfOpen("frmAccountSetup") Then
            Dim frm As New frmAccountSetup
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub EnvelopePrintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnvelopePrintToolStripMenuItem.Click
        If Not CheckIfOpen("frmPrintEnvelope") Then
            Dim frm As New frmPrintEnvelope
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ResetLoginToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmResetLogin") Then
            Dim frm As New frmResetLogin
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AccountStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountStatementToolStripMenuItem.Click
        If Not CheckIfOpen("frmReportAccountStatement") Then
            Dim frm As New frmReportAccountStatement
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SalesReturnToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesReturnToolStripMenuItem.Click
        If intParaValue = CONST_BUSINESSTYPE_OTHER Or intParaValue = CONST_BUSINESSTYPE_AGENT Then
            Dim frm As New frmReturnSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_GARMENT Then
            Dim frm As New frmNewPurchaseG
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        Else
            Dim frm As New frmSalesReturn
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DocumentAllocationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not CheckIfOpen("frmDocumentAllocationNew") Then
        '    Dim frm As New frmDocumentAllocationNew
        '    frm.MdiParent = Me
        '    frm.StartPosition = FormStartPosition.CenterScreen
        '    frm.Show()
        'End If
    End Sub

    Private Sub ToolStripButtonSales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolSalesRetail.Click
        Dim objfrmMChild As New frmItem()
        objfrmMChild.MdiParent = Me
        objfrmMChild.StartPosition = FormStartPosition.CenterScreen
        objfrmMChild.Show()
    End Sub

    Private Sub btnToolWholeSales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolWholeSales.Click
        If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
            Dim frm As New frmTax
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_ICECREAM Then
            Dim frm As New frmIceCream
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_AGENT Then
            Dim frm As New frmAgentbill
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_OTHER Then
            Dim frm As New frmSmallbill
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_BARCODE Then
            Dim frm As New frmSalesBarcode
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_GARMENT Then
            Dim frm As New frmRedimaid
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_Local Then
            Dim frm As New frmShop
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_Fera Then
            Dim frm As New frmFeraSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = 9 Then
            Dim frm As New frmlotSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        Else
            Dim frm As New frmWholeSales
            'Dim frm As New frm2Embrodary
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If


    End Sub

    Private Sub btnToolCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolCustomer.Click
        If Not CheckIfOpen("frmCustomer") Then
            Dim frm As New frmCustomer
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnToolPurchase_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPurchase.Click
        If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
            Dim frm As New frmPurchase1
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_BARCODE Then
            Dim frm As New frmPurchaseBarcode
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_GARMENT Then
            Dim frm As New frmNewPurchaseG
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        Else
            Dim frm As New frmNewPurchase
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnToolPrintBarcode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolPrintBarcode.Click
        If Not CheckIfOpen("frmEstimate") Then
            Dim frm As New frmEstimate
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnToolSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolSupplier.Click
        If Not CheckIfOpen("frmSupplier") Then
            Dim frm As New frmSupplier
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub ToolStripButtonCashReceipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolReceipt.Click
        If Not CheckIfOpen("frmCashReceipt") Then
            Dim frm As New frmCashReceipt
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnToolCashPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolCashPayment.Click
        If Not CheckIfOpen("frmCashPayment") Then
            Dim frm As New frmCashPayment
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnToolBankPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolBankPayment.Click
        If Not CheckIfOpen("frmBankPayment") Then
            Dim frm As New frmBankPayment
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub
    Private Sub btntoolJV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btntoolJV.Click
        If Not CheckIfOpen("frmGroupWiseOutStanding") Then
            Dim frm As New frmGroupWiseOutStanding
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub
    Private Sub btnToolBankReceipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolBankReceipt.Click
        If Not CheckIfOpen("frmBankReceipt") Then
            Dim frm As New frmBankReceipt
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnToolAccountInquiry_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolAccountInquiry.Click
        If Not CheckIfOpen("frmAccountInquiry") Then
            Dim frm As New frmAccountInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnToolDayBook_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolDayBook.Click
        If Not CheckIfOpen("frmRepDailyActivityStatement") Then
            Dim frm As New frmRepDailyActivityStatement
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub



    Private Sub ToolStripButtonStock_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolStock.Click
        If Not CheckIfOpen("frmStockItemwise") Then
            Dim frm As New frmStockItemwise
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub YearEndProcessToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles YearEndProcessToolStripMenuItem.Click
        If Not CheckIfOpen("frmYearEndProcess") Then
            Dim frm As New frmYearEndProcess
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub OpeningBalanceRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpeningBalanceRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepOpeningBalanceRegister") Then
            Dim frm As New frmRepOpeningBalanceRegister
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub BackupRestoreDatabaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackupRestoreDatabaseToolStripMenuItem.Click
        If Not CheckIfOpen("frmBackupRestore") Then
            Dim frm As New frmBackupRestore
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub tmDateTime_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles tmDateTime.Tick
        intUsageTime += 1

        Dim ts As New TimeSpan(0, 0, intTotalUsageTime - intUsageTime)
        StatusStripLableMain.Text = "Remaining Time : " & ts.ToString

        If intUsageTime = intTotalUsageTime Then
            tmDateTime.Stop()
            tmDateTime.Enabled = False
            Call MsgBox("Your Demo Time Has Been Expired.....! " & vbCrLf & vbCrLf & "Contact Rudra softech For Full Version...", MsgBoxStyle.Information, Me.Text)
            Me.Close()
            Me.Dispose()
        End If

    End Sub

    Private Sub cmbChangeCompany_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbChangeCompany.SelectedIndexChanged
        If Not bolFormLoad Then

            If Not bolCompanyChangeCancel Then

                If Me.MdiChildren.Length <> 0 Then


                    If MsgBox("All The Forms Will Be Closed... Continue..?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                        Dim frmChild As Form

                        For Each frmChild In Me.MdiChildren
                            frmChild.Close()
                        Next

                        ObjInfoCtl.CompanyCode = cmbChangeCompany.ComboBox.SelectedValue
                        Call GetGlobalDatabase()
                        MenuStrip.Focus()


                    Else
                        bolCompanyChangeCancel = True
                        cmbChangeCompany.ComboBox.SelectedValue = ObjInfoCtl.CompanyCode
                        bolCompanyChangeCancel = False
                    End If

                Else
                    ObjInfoCtl.CompanyCode = cmbChangeCompany.ComboBox.SelectedValue
                    Call GetGlobalDatabase()
                    MenuStrip.Focus()
                End If

            End If

        End If
    End Sub


    Private Sub cmbChangeYear_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbChangeYear.SelectedIndexChanged

        If Not bolFormLoad Then

            If Not bolYearChangeCancel Then

                If Me.MdiChildren.Length <> 0 Then


                    If MsgBox("All The Forms Will Be Closed... Continue..?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                        Dim frmChild As Form



                        For Each frmChild In Me.MdiChildren
                            frmChild.Close()
                        Next

                        ObjInfoCtl.YearCode = cmbChangeYear.ComboBox.SelectedValue
                        MenuStrip.Focus()

                    Else
                        bolYearChangeCancel = True
                        cmbChangeYear.ComboBox.SelectedValue = ObjInfoCtl.YearCode
                        bolYearChangeCancel = False
                    End If
                Else
                    ObjInfoCtl.YearCode = cmbChangeYear.ComboBox.SelectedValue
                    MenuStrip.Focus()
                End If

            End If

        End If
    End Sub

    Private Sub SalesReturnRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesReturnRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmSalesReturnRegister") Then
            Dim frm As New frmSalesReturnRegister
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CashReceiptRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashReceiptRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmCashReceiptRegister") Then
            Dim frm As New frmCashReceiptRegister
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub GeneralExpenceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GeneralExpenceToolStripMenuItem.Click
        If Not CheckIfOpen("frmGeneralExpence") Then
            Dim frm As New frmGeneralExpence
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub PaymentToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PaymentToolStripMenuItem1.Click
        If Not CheckIfOpen("frmCashPayment") Then
            Dim frm As New frmCashPayment
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub PaymentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PaymentToolStripMenuItem.Click
        If Not CheckIfOpen("frmBankPayment") Then
            Dim frm As New frmBankPayment
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DepartmentWiseStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepartmentWiseStockToolStripMenuItem.Click
        If Not CheckIfOpen("frmStockAnalysis") Then
            Dim frm As New frmStockAnalysis
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub PartyLedgerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PartyLedgerToolStripMenuItem.Click
        If Not CheckIfOpen("frmPartyLedgerSummary") Then
            Dim frm As New frmPartyLedgerSummary
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub PurchaseReturnToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmPurchaseReturn") Then
            Dim frm As New frmPurchaseReturn
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub ReceiptToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReceiptToolStripMenuItem.Click
        If Not CheckIfOpen("frmBankReceipt") Then
            Dim frm As New frmBankReceipt
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub BankPaymentRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankPaymentRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepBankPaymentRegister") Then
            Dim frm As New frmRepBankPaymentRegister
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub BankReceiptRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankReceiptRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmRegBankReceipt") Then
            Dim frm As New frmRegBankReceipt
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CashPaymentRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashPaymentRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepCashPaymentRegister") Then
            Dim frm As New frmRepCashPaymentRegister
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CostEncryptMethodToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CostEncryptMethodToolStripMenuItem.Click
        If Not CheckIfOpen("frmCostEncryptMethod") Then
            Dim frm As New frmCostEncryptMethod
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SupplierWisePurchaseToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupplierWisePurchaseToolStripMenuItem1.Click
        If Not CheckIfOpen("frmSupplierGroupWisePurchase") Then
            Dim frm As New frmSupplierGroupWisePurchase
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ItemWiseSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemWiseSalesToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepItemWiseSales") Then
            Dim frm As New frmRepItemWiseSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CustomerWiseSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerWiseSalesToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepCustomerWiseSales") Then
            Dim frm As New frmRepCustomerWiseSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ItemCategoryWiseSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemCategoryWiseSalesToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepItemCategoryWiseSales") Then
            Dim frm As New frmRepItemCategoryWiseSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SupplierWiseSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupplierWiseSalesToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepSupplierWiseSales") Then
            Dim frm As New frmRepSupplierWiseSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub EndOfDayToolStripMenuItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndOfDayToolStripMenuItem.Click
        If Not CheckIfOpen("frmEndOfDay") Then
            Dim frm As New frmEndOfDay
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AddressLabelPrintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddressLabelPrintToolStripMenuItem.Click
        If Not CheckIfOpen("frmPrintAddressLabel") Then
            Dim frm As New frmPrintAddressLabel
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub VATReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VATReportToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepPurchaseWiseVAT") Then
            Dim frm As New frmRepPurchaseWiseVAT
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SalesBillWiseVATReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesBillWiseVATReportToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepSalesWiseVAT") Then
            Dim frm As New frmRepSalesWiseVAT
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SupportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmSupportLog") Then
            'Dim frm As New frmSupportLog
            'frm.MdiParent = Me
            'frm.StartPosition = FormStartPosition.CenterScreen
            'frm.Show()
        End If
    End Sub

    Private Sub SalesmanWiseSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesmanWiseSalesToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepSalesmanWiseSales") Then
            Dim frm As New frmRepSalesmanWiseSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub FastMovingItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FastMovingItemsToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepFastMovingItems") Then
            Dim frm As New frmRepFastMovingItems
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SlowMovingItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SlowMovingItemsToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepSlowMovingItem") Then
            Dim frm As New frmRepSlowMovingItem
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub BillWiseProfitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BillWiseProfitToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepBillWiseProfit") Then
            Dim frm As New frmRepBillWiseProfit
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SupplierWiseItemCategoryWiseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupplierWiseItemCategoryWiseToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepSupplierWiseItemCategoryWiseStock") Then
            Dim frm As New frmRepSupplierWiseItemCategoryWiseStock
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AccountInquiryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountInquiryToolStripMenuItem.Click
        If Not CheckIfOpen("frmAccountInquiry") Then
            Dim frm As New frmAccountInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ItemSelectionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmSlideShowItems") Then
            Dim frm As New frmSlideShowItems
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ShowSlideSlowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not CheckIfOpen("frmShowSlideShow") Then
        '    Dim frm As New frmShowSlideShow
        '    frm.MdiParent = Me
        '    frm.StartPosition = FormStartPosition.CenterScreen
        '    frm.Show()
        'End If


        Dim dlgShow As DialogResult
        Dim frmShow As New frmShowSlideShow

        Try

            dlgShow = frmShow.ShowDialog()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub MassDiscountToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MassDiscountToolStripMenuItem.Click
        If Not CheckIfOpen("frmMassDiscount") Then
            Dim frm As New frmMassDiscount
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub TestingToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not CheckIfOpen("frmSMSTest") Then
        '    Dim frm As New frmSMSTest
        '    'Dim frm As New Form1
        '    frm.MdiParent = Me
        '    frm.StartPosition = FormStartPosition.CenterScreen
        '    frm.Show()
        'End If
    End Sub

    Private Sub SalesInquiryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesInquiryToolStripMenuItem.Click
        If Not CheckIfOpen("frmSalesInquiry") Then
            Dim frm As New frmSalesInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub DeliveryDateRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmRegDeliveryDate") Then
            Dim frm As New frmRegDeliveryDate
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SettingsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SettingsToolStripMenuItem.Click
        If Not CheckIfOpen("frmSMSSettings") Then
            Dim frm As New frmSMSSettings
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CustomizedSMSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomizedSMSToolStripMenuItem.Click
        If Not CheckIfOpen("frmCustomizedSMS") Then
            Dim frm As New frmCustomizedSMS
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        'If Me.OwnedForms.Count > 0 Then
        '    For Each objForm As Form In Me.OwnedForms
        '        objForm.WindowState = FormWindowState.Minimized
        '    Next
        '    MsgBox("Please Close All The Forms Before Closing Application...!!!", MsgBoxStyle.Information, Me.Text)
        '    e.Cancel = True
        'End If
    End Sub

    Private Sub WholeSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WholeSalesToolStripMenuItem.Click
        If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
            Dim frm As New frmTax
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_ICECREAM Then
            Dim frm As New frmIceCream
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_AGENT Then
            Dim frm As New frmAgentbill
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_OTHER Then
            Dim frm As New frmSmallbill
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_BARCODE Then
            Dim frm As New frmSalesBarcode
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_GARMENT Then
            Dim frm As New frmRedimaid
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_Local Then
            Dim frm As New frmShop
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = CONST_BUSINESSTYPE_Fera Then
            Dim frm As New frmFeraSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        ElseIf intParaValue = 9 Then
            Dim frm As New frmlotSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        Else
            Dim frm As New frmWholeSales
            'Dim frm As New frm2Embrodary
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub EstimateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EstimateToolStripMenuItem.Click
        If Not CheckIfOpen("frmEstimate") Then
            Dim frm As New frmEstimate
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AsOnDateStockLedgerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AsOnDateStockLedgerToolStripMenuItem.Click
        If Not CheckIfOpen("frmAsOnDateStockLedger") Then
            Dim frm As New frmAsOnDateStockLedger
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub StockInquiryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockInquiryToolStripMenuItem.Click
        If Not CheckIfOpen("frmStockInquiry") Then
            Dim frm As New frmStockInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub OutStandingSMSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OutStandingSMSToolStripMenuItem.Click
        If Not CheckIfOpen("frmOutStandingSMS") Then
            Dim frm As New frmOutStandingSMS
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

#Region " Check SQL Express "

    Private Sub CheckSQLService()
        '
        'Dim SQLServiceName As String = "MSSQLSERVER" 'service name of SQL Server Express
        Dim myServiceName As String = "MSSQL$SQLEXPRESS" 'service name of SQL Server Express
        Dim status As String  'service status (For example, Running or Stopped)
        Dim mySC As ServiceController
        'Dim myNew As ServiceController

        'display service status: For example, Running, Stopped, or Paused
        'myNew = New ServiceController(SQLServiceName)

        'If myNew.Status.Equals(ServiceControllerStatus.Running) Then
        'Exit Sub
        'End If

        mySC = New ServiceController(myServiceName)

        Try
            status = mySC.Status.ToString

        Catch ex As Exception
            Exit Sub
            'Call MsgBox("Service not found. It is probably not installed. [exception=" & ex.Message & "]")
        End Try

        'Call MsgBox("Service status : " & status)

        'if service is Stopped or StopPending, you can run it with the following code.
        If mySC.Status.Equals(ServiceControllerStatus.Stopped) Or mySC.Status.Equals(ServiceControllerStatus.StopPending) Then

            Try
                mySC.Start()
                mySC.WaitForStatus(ServiceControllerStatus.Running)

            Catch ex As Exception
                'Call MsgBox("Error in starting the service: " & ex.Message)
            End Try
        End If

    End Sub

#End Region

    Private Sub PurchaseOrderWIthSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not CheckIfOpen("frmPurchaseOrderWithSales") Then
        '    Dim frm As New frmPurchaseOrderWithSales
        '    frm.MdiParent = Me
        '    frm.StartPosition = FormStartPosition.CenterScreen
        '    frm.Show()
        'End If
    End Sub

    Private Sub CheckForUpdatesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmServicePackUpdates") Then
            'Dim frm As New frmServicePackUpdates
            'frm.MdiParent = Me
            'frm.StartPosition = FormStartPosition.CenterScreen
            'frm.Show()
        End If
    End Sub

    Private Sub ItemWisePurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemWisePurchaseToolStripMenuItem.Click
        If Not CheckIfOpen("frmItemCategoryWisePurchase") Then
            Dim frm As New frmItemCategoryWisePurchase
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ItemWisePurchaseToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemWisePurchaseToolStripMenuItem1.Click
        If Not CheckIfOpen("frmItemWisePurchase") Then
            Dim frm As New frmItemWisePurchase
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DailyActivityStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DailyActivityStatementToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepDailyActivityStatement") Then
            Dim frm As New frmRepDailyActivityStatement
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub PurchaseOrderAuthorizationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not CheckIfOpen("frmPurchaseOrderAuthorized") Then
        '    Dim frm As New frmPurchaseOrderAuthorized
        '    frm.MdiParent = Me
        '    frm.StartPosition = FormStartPosition.CenterScreen
        '    frm.Show()
        'End If
    End Sub

    Private Sub BulkStockUpdateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BulkStockUpdateToolStripMenuItem.Click
        If Not CheckIfOpen("frmStockUpdate") Then
            Dim frm As New frmStockUpdate
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub SetItemImageToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SetItemImageToolStripMenuItem.Click
        If Not CheckIfOpen("frmStockImageUpdates") Then
            Dim frm As New frmStockImageUpdates
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub MonthWiseSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MonthWiseSalesToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepMonthWiseSales") Then
            Dim frm As New frmRepMonthWiseSales
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub MonthWisePurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MonthWisePurchaseToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepMonthWisePurchase") Then
            Dim frm As New frmRepMonthWisePurchase
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ShowDashboardToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmDashboard") Then
            Dim frm As New frmDashboard
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ProcessToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProcessToolStripMenuItem.Click
        If Not CheckIfOpen("frmProcess") Then
            Dim frm As New frmProcess
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub WorkerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WorkerToolStripMenuItem.Click
        If Not CheckIfOpen("frmWorker") Then
            Dim frm As New frmWorker
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ProcessSequenceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProcessSequenceToolStripMenuItem.Click
        If Not CheckIfOpen("frmProcessTemplate") Then
            Dim frm As New frmProcessTemplate
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DesignToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmDesignNo") Then
            Dim frm As New frmDesignNo
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub PurchaseWiseCSTReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseWiseCSTReportToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepPurchaseWiseCST") Then
            Dim frm As New frmRepPurchaseWiseCST
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DebitNoteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DebitNoteToolStripMenuItem.Click
        If Not CheckIfOpen("frmDebitNote") Then
            Dim frm As New frmDebitNote
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CreditNoteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CreditNoteToolStripMenuItem.Click
        If Not CheckIfOpen("frmCreditNote") Then
            Dim frm As New frmCreditNote
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub IssueToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IssueToolStripMenuItem.Click
        If Not CheckIfOpen("frmJobIssue") Then
            Dim frm As New frmJobIssue
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ReceiveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReceiveToolStripMenuItem.Click
        If Not CheckIfOpen("frmJobReceived") Then
            Dim frm As New frmJobReceived
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub OpeningStockToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpeningStockToolStripMenuItem1.Click
        If Not CheckIfOpen("frmOpeningStock") Then
            Dim frm As New frmOpeningStock
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub IncomeEntryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IncomeEntryToolStripMenuItem.Click
        If Not CheckIfOpen("frmIncomeEntry") Then
            Dim frm As New frmIncomeEntry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CustomerBillSummaryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerBillSummaryToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepCustomerBillSummary") Then
            Dim frm As New frmRepCustomerBillSummary
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub TakeDatabaseBackup()
        Try
            Dim objSQLDal As New SQLDAL
            Dim objDBError As New DBError
            Dim strCmd As String
            Dim strBackupPath As String
            strBackupPath = ObjInfoCtl.BackupPath

            'strCmd = "BACKUP DATABASE WRMS TO DISK='" & strBackupPath & "\" & "WRMS" & Format(DateTime.Now(), "ddMMyyHHmmss") & ".bak' WITH INIT"
            strCmd = "BACKUP DATABASE ERP TO DISK='" & strBackupPath & "\" & "ERP" & Format(DateTime.Now(), "ddMMyy") & ".bak' WITH INIT"

            Try

                objDBError = objSQLDal.ExecuteNonQuery(strCmd, CommandType.Text, False)

                Call MessageBox.Show("Database Backup Completed Successfully...!" & vbCrLf & vbCrLf & "Backup Path : " & strBackupPath, "Database Backup", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As ApplicationException

                Call MsgBox("Database backup failed")

            Catch ex As AccessViolationException

                Call MsgBox("Database backup failed")


            Catch ex As Exception

                Call MsgBox("Database backup failed" & vbCrLf & vbCrLf)

            End Try


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#Region " Hide Show Panle Toggle Button "

    Private Sub cmbHideShowPanel_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbHideShowPanel.SelectedIndexChanged
        If cmbHideShowPanel.SelectedIndex = 0 Then
            ToolStripAccouting.Visible = False
            'ToolStripInventory.Visible = False
        ElseIf cmbHideShowPanel.SelectedIndex = 1 Then 'Accouting
            ToolStripAccouting.Visible = True
            'ToolStripInventory.Visible = False 
        End If
    End Sub


#End Region

    Private Sub JournalVoucherToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles JournalVoucherToolStripMenuItem.Click
        If Not CheckIfOpen("frmJournalVoucher") Then
            Dim frm As New frmJournalVoucher
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub PurchaseReturnRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseReturnRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmPurchaseReturnRegister") Then
            Dim frm As New frmPurchaseReturnRegister
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SupplierWiseProfitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupplierWiseProfitToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepSupplierWiseProfit") Then
            Dim frm As New frmRepSupplierWiseProfit
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ManualLabelPrintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ManualLabelPrintToolStripMenuItem.Click
        If Not CheckIfOpen("frmManualLabelPrint") Then
            Dim frm As New frmManualLabelPrint
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub LowStockAnalysisToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LowStockAnalysisToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepLowStockAnalysis") Then
            Dim frm As New frmRepLowStockAnalysis
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub LotNoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LotNoToolStripMenuItem.Click
        If Not CheckIfOpen("frmLotNo") Then
            Dim frm As New frmLotNo
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AccountGroupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmAccountGroup") Then
            Dim frm As New frmAccountGroup
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ProcessWisePendingItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProcessWisePendingItemsToolStripMenuItem.Click
        If Not CheckIfOpen("frmProcessWisePendingInquiry") Then
            Dim frm As New frmProcessWisePendingInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub WorkerWisePendingItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WorkerWisePendingItemsToolStripMenuItem.Click
        If Not CheckIfOpen("frmWorkerWisePendingInquiry") Then
            Dim frm As New frmWorkerWisePendingInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub



    Private Sub CustomerWiseOutStandingToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerWiseOutStandingToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepCustomerWiseOutStanding") Then
            Dim frm As New frmRepCustomerWiseOutStanding
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ItemCreationUtilityToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemCreationUtilityToolStripMenuItem.Click
        If Not CheckIfOpen("frmItemCreateUtility") Then
            Dim frm As New frmItemCreateUtility
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ChequePrintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChequePrintToolStripMenuItem.Click
        If Not CheckIfOpen("frmChequePrint") Then
            Dim frm As New frmChequePrint
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub FORM201BToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FORM201BToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepFORM201B") Then
            Dim frm As New frmRepFORM201B
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DailyAttendanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DailyAttendanceToolStripMenuItem.Click
        If Not CheckIfOpen("frmAttendance1") Then
            Dim frm As New frmAttendance1
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub MultiImageSlideToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmMultiImageSlideShow") Then
            Dim frm As New frmMultiImageSlideShow
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If

    End Sub

    Private Sub ItemCategoryWiseStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemCategoryWiseStockToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepItemCategoryWiseStock") Then
            Dim frm As New frmRepItemCategoryWiseStock
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DepartmentWiseStockToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmRepDepartmentWiseStock") Then
            Dim frm As New frmRepDepartmentWiseStock
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub BrandWiseStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmRepBrandWiseStock") Then
            Dim frm As New frmStockItemwise
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DateWiseAttendanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateWiseAttendanceToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepDateWiseAttendance") Then
            Dim frm As New frmRepDateWiseAttendance
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CustomerBillPrintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerBillPrintToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepCustomerBillPrint") Then
            Dim frm As New frmRepCustomerBillPrint
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

#Region " Sensor Detection "

    Private WithEvents m_MediaConnectWatcher As ManagementEventWatcher
    Public USBDriveName As String
    Public USBDriveLetter As String

    Public Sub StartDetection()
        If ObjInfoCtl.SensorDetection = 1 Then
            Dim query2 As New WqlEventQuery("SELECT * FROM __InstanceOperationEvent WITHIN 1 " & "WHERE TargetInstance ISA 'Win32_DiskDrive'")

            m_MediaConnectWatcher = New ManagementEventWatcher
            m_MediaConnectWatcher.Query = query2
            m_MediaConnectWatcher.Start()
        End If

    End Sub

    Private Sub Arrived(ByVal sender As Object, ByVal e As System.Management.EventArrivedEventArgs) Handles m_MediaConnectWatcher.EventArrived

        Dim mbo As ManagementBaseObject
        Dim obj As ManagementBaseObject

        mbo = CType(e.NewEvent, ManagementBaseObject)
        obj = CType(mbo("TargetInstance"), ManagementBaseObject)

        If ObjInfoCtl.SensorDetection = 1 Then

            Select Case mbo.ClassPath.ClassName

                Case "__InstanceCreationEvent"

                    If obj.Item("InterfaceType").ToString = "USB" Then

                        USBDriveName = obj.Item("Caption").ToString
                        USBDriveLetter = GetDriveLetterFromDisk(obj.Item("Name").ToString)

                        'MessageBox.Show(USBDriveName & " (Drive letter " & USBDriveLetter & ") has been plugged in")

                        If IO.File.Exists(IO.Path.Combine(USBDriveLetter, "WRMS.exe")) Then
                            ObjInfoCtl.IsSensorActivated = True

                            'SensorIndicator.BackColor = Drawing.Color.Red
                            ToolStripCompanyYear.BackColor = Drawing.Color.Red
                            Me.Refresh()
                        Else
                            ObjInfoCtl.IsSensorActivated = False
                            'SensorIndicator.BackColor = Drawing.Color.LightGray
                            ToolStripCompanyYear.BackColor = Drawing.Color.White
                            Me.Refresh()

                        End If

                    End If

                Case "__InstanceDeletionEvent"

                    If obj.Item("InterfaceType").ToString = "USB" Then
                        ObjInfoCtl.IsSensorActivated = False
                        'SensorIndicator.BackColor = Drawing.Color.LightGray
                        ToolStripCompanyYear.BackColor = Drawing.Color.White
                        'MessageBox.Show(USBDriveName & " was disconnected. " & USBDriveLetter & " is now inaccessible.") 'GetDriveLetterFromDisk(obj.Item("Name").ToString))
                        If obj.Item("Caption").ToString = USBDriveName Then
                            USBDriveLetter = ""
                            USBDriveName = ""
                        End If
                    End If

                Case Else
                    ObjInfoCtl.IsSensorActivated = False
            End Select


        End If

    End Sub

    Private Function GetDriveLetterFromDisk(ByVal Name As String) As String
        Dim oq_part, oq_disk As ObjectQuery
        Dim mos_part, mos_disk As ManagementObjectSearcher
        Dim obj_part, obj_disk As ManagementObject
        Dim ans As String = ""

        Name = Replace(Name, "\", "\\")

        oq_part = New ObjectQuery("ASSOCIATORS OF {Win32_DiskDrive.DeviceID=""" & Name & """} WHERE AssocClass = Win32_DiskDriveToDiskPartition")
        mos_part = New ManagementObjectSearcher(oq_part)
        For Each obj_part In mos_part.Get()

            oq_disk = New ObjectQuery("ASSOCIATORS OF {Win32_DiskPartition.DeviceID=""" & obj_part.Item("DeviceID").ToString & """} WHERE AssocClass = Win32_LogicalDiskToPartition")
            mos_disk = New ManagementObjectSearcher(oq_disk)
            For Each obj_disk In mos_disk.Get()
                ans &= obj_disk.Item("Name").ToString & ","
            Next
        Next

        Return ans.Trim(","c)
    End Function

#End Region

    Private Sub MasterDataImportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MasterDataImportToolStripMenuItem.Click
        If Not CheckIfOpen("frmImportMasters") Then
            Dim frm As New frmImportMasters
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SalesUtilityToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesUtilityToolStripMenuItem.Click
        If Not CheckIfOpen("frmSalesUtility") Then
            Dim frm As New frmSalesUtility
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ItemMergeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemMergeToolStripMenuItem.Click
        If Not CheckIfOpen("frmItemMerge") Then
            Dim frm As New frmItemMerge
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub BirthdaySMSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BirthdaySMSToolStripMenuItem.Click
        If Not CheckIfOpen("frmBirthdaySMS") Then
            Dim frm As New frmBirthdaySMS
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub GroupWiseLedgerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupWiseLedgerToolStripMenuItem.Click
        If Not CheckIfOpen("frmGroupWiseOutStanding") Then
            Dim frm As New frmGroupWiseOutStanding
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CashBookToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashBookToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepCashBook") Then
            Dim frm As New frmRepCashBook
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub BankBookToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankBookToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepBankBook") Then
            Dim frm As New frmRepBankBook
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub BalanceSheetToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalanceSheetToolStripMenuItem.Click
        If Not CheckIfOpen("frmFinalReportBalanceSheet") Then
            Dim frm As New frmFinalReportBalanceSheet
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ProfitLossToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProfitLossToolStripMenuItem.Click
        If Not CheckIfOpen("frmFinalReportProfitAndLoss") Then
            Dim frm As New frmFinalReportProfitAndLoss
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CashAndBankBookToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashAndBankBookToolStripMenuItem.Click
        If Not CheckIfOpen("frmCashAndBankBook") Then
            Dim frm As New frmCashAndBankBook
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub OpeningStockRegisterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpeningStockRegisterToolStripMenuItem.Click
        If Not CheckIfOpen("frmRegOpeningStock") Then
            Dim frm As New frmRegOpeningStock
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SalesAnalysisToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesAnalysisToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepSalesAnalysis") Then
            Dim frm As New frmRepSalesAnalysis
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub JobIssueToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles JobIssueToolStripMenuItem.Click
        If Not CheckIfOpen("frmRegJobIssue") Then
            Dim frm As New frmRegJobIssue
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub JobReceivedToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles JobReceivedToolStripMenuItem.Click
        If Not CheckIfOpen("frmRegJobReceived") Then
            Dim frm As New frmRegJobReceived
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ItemDeliveryInquiryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemDeliveryInquiryToolStripMenuItem.Click
        If Not CheckIfOpen("frmItemDeliveryInquiry") Then
            Dim frm As New frmItemDeliveryInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub JobOrderToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles JobOrderToolStripMenuItem.Click
        If Not CheckIfOpen("frmJobOrder") Then
            Dim frm As New frmJobOrder
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AddressBookToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddressBookToolStripMenuItem.Click
        If Not CheckIfOpen("frmAddressBook") Then
            Dim frm As New frmAddressBook
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ImportDNDNumbesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ImportDNDNumbesToolStripMenuItem.Click
        If Not CheckIfOpen("frmUpdateDNDList") Then
            Dim frm As New frmUpdateDNDList
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub StockPointToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockPointToolStripMenuItem.Click
        If Not CheckIfOpen("frmStockPoint") Then
            Dim frm As New frmStockPoint
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub EmergencyContactToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmergencyContactToolStripMenuItem.Click
        If Not CheckIfOpen("frmReminder") Then
            Dim frm As New frmReminder
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


#Region " Check For Reminder "
    Private Sub CheckForReminder()
        Dim strSql As String
        Dim dtbReminderData As DataTable
        Dim oGetReminderData As New Business.GetRecordSet
        Try
            strSql = "SELECT    Code, " & _
                  "          ReminderDate, " & _
                  "          ReminderTime, " & _
                  "          Subject, " & _
                  "          (Case Priority	WHEN 0 THEN 'Low'		WHEN 1 Then 'Medium' ELSE 'High' END) As Priority, " & _
                  "          (Case Status	WHEN 0 THEN 'Pending'	WHEN 1 Then 'Completed'	ELSE '' END) As Status " & _
                  "FROM      mstReminder " & _
                  "WHERE     mstReminder.ReminderDate <= '" & Format(Date.Today, "yyyy-MM-dd") & "' " & _
                  "          AND mstReminder.UserCode = 0 " & _
                  "          AND mstReminder.Status = 0 " & _
                  "UNION ALL " & _
                  "SELECT    Code, " & _
                  "          ReminderDate, " & _
                  "          ReminderTime, " & _
                  "          Subject, " & _
                  "          (Case Priority	WHEN 0 THEN 'Low'		WHEN 1 Then 'Medium' ELSE 'High' END) As Priority, " & _
                  "          (Case Status	WHEN 0 THEN 'Pending'	WHEN 1 Then 'Completed'	ELSE '' END) As Status " & _
                  "FROM      mstReminder " & _
                  "WHERE     mstReminder.ReminderDate <= '" & Format(Date.Today, "yyyy-MM-dd") & "' " & _
                  "          AND mstReminder.UserCode = " & ObjInfoCtl.UserCode & " " & _
                  "          AND mstReminder.Status = 0 "

            dtbReminderData = oGetReminderData.OpenRecordSet(strSql)

            If dtbReminderData.Rows.Count > 0 Then
                Dim frm As New frmShowReminder
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub SalesManTargetToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmRepSalesmanTarget") Then
            Dim frm As New frmRepSalesmanTarget
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SettlementAllocationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SettlementAllocationToolStripMenuItem.Click
        If Not CheckIfOpen("frmDocumentAllocation") Then
            Dim frm As New frmDocumentAllocation
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub MesurementTypeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmMesurementType") Then
            Dim frm As New frmMesurementType
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub RemoteAssistanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If File.Exists(Application.StartupPath & "\Remote.exe") Then
            System.Diagnostics.Process.Start(Application.StartupPath & "\Remote.exe")
        Else
            Call MsgBox("Remote Assistance Not Found...!")
        End If
    End Sub

    Private Sub LedgerRebuildToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LedgerRebuildToolStripMenuItem.Click
        If Not CheckIfOpen("frmLedgerRebuild") Then
            Dim frm As New frmLedgerRebuild
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub



    Private Sub DistrictToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DistrictToolStripMenuItem.Click
        If Not CheckIfOpen("frmDistrict") Then
            Dim frm As New frmDistrict
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub TrialBalanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TrialBalanceToolStripMenuItem.Click
        If Not CheckIfOpen("frmFinalReportTrialBalance") Then
            Dim frm As New frmFinalReportTrialBalance
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CashFlowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashFlowToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepDateWiseCashFlow") Then
            Dim frm As New frmRepDateWiseCashFlow
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub VoucherRenumberingToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VoucherRenumberingToolStripMenuItem1.Click
        If Not CheckIfOpen("frmVoucherReOrdering") Then
            Dim frm As New frmVoucherReOrdering
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub WithoutTaxPurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WithoutTaxPurchaseToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepMISWithoutTaxPurchase") Then
            Dim frm As New frmRepMISWithoutTaxPurchase
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CoupenToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmCoupons") Then
            Dim frm As New frmCoupons
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AgentWisePurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmAgentWisePurchase") Then
            Dim frm As New frmAgentWisePurchase
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CouponIssueToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CouponIssueToolStripMenuItem.Click

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String
        strSQL = "select * from VIEW_Replacements"
        dtbDetail = OReportData.OpenRecordSet(strSQL)

        If dtbDetail.Rows.Count > 0 Then

            Dim ShowViewer As New frmReportViewer

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "aReplace.rdlc"


            Dim p As ReportParameter() = New ReportParameter(1) {}

            p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
            p(1) = New ReportParameter("RptName", "ReplaceMent List")

            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet1_VIEW_Replacements", dtbDetail))

            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.Show()

        Else
            Call MsgBox("No Data Found...!!!")
        End If

    End Sub

    Private Sub CustomerWiseItemMovementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerWiseItemMovementToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepCustomerWiseItemMovement") Then
            Dim frm As New frmRepCustomerWiseItemMovement
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub CashEntryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashEntryToolStripMenuItem.Click
        If Not CheckIfOpen("frmCashReceiptPaymentEntry") Then
            Dim frm As New frmCashReceiptPaymentEntry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub


    Private Sub DeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeToolStripMenuItem.Click
        If Not CheckIfOpen("frmPayrollDepartment") Then
            Dim frm As New frmPayrollDepartment
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub DesignationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DesignationToolStripMenuItem.Click
        If Not CheckIfOpen("frmPayrollDesignation") Then
            Dim frm As New frmPayrollDesignation
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub EmployeeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeToolStripMenuItem.Click
        If Not CheckIfOpen("frmEmployee") Then
            Dim frm As New frmEmployee
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub LeaveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaveToolStripMenuItem.Click
        If Not CheckIfOpen("frmLeave") Then
            Dim frm As New frmLeave
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub LoanToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoanToolStripMenuItem.Click
        If Not CheckIfOpen("frmLoan") Then
            Dim frm As New frmLoan
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub SalaryPostingHourlyToolStripMenuItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalaryPostingHourlyToolStripMenuItem.Click
        If Not CheckIfOpen("frmHourlySalaryPosting") Then
            Dim frm As New frmHourlySalaryPosting
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ShiftToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ShiftToolStripMenuItem.Click
        If Not CheckIfOpen("frmShift") Then
            Dim frm As New frmShift
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub HolidayToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HolidayToolStripMenuItem.Click
        If Not CheckIfOpen("frmHoliday") Then
            Dim frm As New frmHoliday
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub UpadEntryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpadEntryToolStripMenuItem.Click
        If Not CheckIfOpen("frmUpadEntry") Then
            Dim frm As New frmUpadEntry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub HolidayListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HolidayListToolStripMenuItem.Click

        Dim dtbDetail As New DataTable
        Dim OReportData As New Business.GetRecordSet
        Dim strSQL As String
        strSQL = "select * from VIEW_HOLIDAY"
        dtbDetail = OReportData.OpenRecordSet(strSQL)

        If dtbDetail.Rows.Count > 0 Then

            Dim ShowViewer As New frmReportViewer

            ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local

            If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "rptHoliday.rdlc") Then
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptHoliday.rdlc"
            Else
                ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "rptHoliday.rdlc"
            End If


            Dim p As ReportParameter() = New ReportParameter(1) {}

            p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
            p(1) = New ReportParameter("ReportName", "Holiday List")

            ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_VIEW_HOLIDAY", dtbDetail))

            ShowViewer.RViewer.LocalReport.SetParameters(p)
            ShowViewer.Show()

        Else
            Call MsgBox("No Data Found...!!!")
        End If

    End Sub

    Private Sub SalaryReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalaryReportToolStripMenuItem.Click
        If Not CheckIfOpen("frmEmployeeSummary") Then
            Dim frm As New frmEmployeeSummary(CONST_PAYROLL_SALARY)
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub LoanReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoanReportToolStripMenuItem.Click
        If Not CheckIfOpen("frmEmployeeSummary") Then
            Dim frm As New frmEmployeeSummary(CONST_PAYROLL_LOAN)
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub UpadReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpadReportToolStripMenuItem.Click
        If Not CheckIfOpen("frmEmployeeSummary") Then
            Dim frm As New frmEmployeeSummary(CONST_PAYROLL_ADVANCEPAYMENT)
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub AttendanceReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AttendanceReportToolStripMenuItem.Click
        If Not CheckIfOpen("frmEmployeeSummary") Then
            Dim frm As New frmEmployeeSummary(CONST_PAYROLL_ATTENDANCE)
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub LeaveReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaveReportToolStripMenuItem.Click
        If Not CheckIfOpen("frmEmployeeSummary") Then
            Dim frm As New frmEmployeeSummary(CONST_PAYROLL_LEAVE)
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub
    Private Sub PriceListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PriceListToolStripMenuItem.Click, DeliveryDateRegisterToolStripMenuItem.Click

        Dim dtbReportData As New DataTable
        Dim oGetData As New Business.GetRecordSet
        Dim objDBError As New Business.DBError
        Try

            Me.Refresh()


            dtbReportData = oGetData.OpenRecordSet("select * from view_PriceList")
            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    Dim p As ReportParameter() = New ReportParameter(1) {}


                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "Price List")

                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptPriceList.rdlc"
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_View_PriceList", dtbReportData))
                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                '  picWaiting.Visible = False

                Me.Refresh()


            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub ItemWiseStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemWiseStockToolStripMenuItem.Click
        If Not CheckIfOpen("frmRepBrandWiseStock") Then
            Dim frm As New frmStockItemwise
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub
    Private Sub mnureplace_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnureplace.Click
        Dim frm As New frmReplacements
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        Dim frm As New frmPopup()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub btnInq_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInq.Click
        If Not CheckIfOpen("frmDashboard") Then
            Dim frm As New frmDashboard
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnMultiplebill_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMultiplebill.Click
        If Not CheckIfOpen("frmRepCustomerBillPrint") Then
            Dim frm As New frmRepCustomerBillPrint
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub btnItemInq_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmItemDeliveryInquiry") Then
            Dim frm As New frmItemDeliveryInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ContractEntryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub GatePassEntryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not CheckIfOpen("frmGatepassentry") Then
            Dim frm As New frmGatepassentry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub InwardToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub FinishMaterialPOToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not CheckIfOpen("frmPurchase") Then
        '    Dim frm As New frmPurchase
        '    frm.MdiParent = Me
        '    frm.StartPosition = FormStartPosition.CenterScreen
        '    frm.Show()
        'End If
    End Sub

    Private Sub DispatchInformationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        If Not CheckIfOpen("frmGeneralExpence") Then
            Dim frm As New frmGeneralExpence
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        If Not CheckIfOpen("frmGeneralAccount") Then
            Dim frm As New frmGeneralAccount
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FinalStock.Click
        If intParaValue = CONST_BUSINESSTYPE_BARCODE Then
            If Not CheckIfOpen("frmBarcodeStockInquiry") Then
                Dim frm As New frmBarcodeStockInquiry
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            End If
        Else
            If Not CheckIfOpen("frmStockInquiry") Then
                Dim frm As New frmStockInquiry
                frm.MdiParent = Me
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            End If
        End If

    End Sub

    Private Sub ToolStripButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles openstock.Click
        Dim frm As New frmOpeningStock
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub HelpToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HelpToolStripMenuItem1.Click
        Dim frm As New frmBrowser
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub AboutUsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutUsToolStripMenuItem.Click
        Dim frm As New About
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        Dim frm As New frmGSTR3B
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub BatchEntryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BatchEntryToolStripMenuItem.Click
        Dim frm As New frmbatch
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub PurchaseReturnToolStripMenuItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseReturnToolStripMenuItem.Click
        If intParaValue = CONST_BUSINESSTYPE_Including_TAX Then
            Dim frm As New frmtaxPurchaseReturn
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        Else 
            Dim frm As New frmPurchaseReturn
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem3.Click
        Dim frm As New frmAgentOutStanding
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem4.Click
        If Not CheckIfOpen("frmfollowup") Then
            Dim frm As New frmfollowup
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ToolStripMenuItem5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem5.Click
        If Not CheckIfOpen("frmInquiry") Then
            Dim frm As New frmInquiry
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ToolStripMenuItem6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem6.Click
        If Not CheckIfOpen("frmfollowup") Then
            Dim frm As New frmfollowup
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ToolStripMenuItem7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem7.Click
        Dim frm As New frmGSTEntry
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub HistoryReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HistoryReportToolStripMenuItem.Click

        Dim dtbReportData As New DataTable
        Dim oGetData As New Business.GetRecordSet
        Dim objDBError As New Business.DBError
        Try

            Me.Refresh()
            dtbReportData = oGetData.OpenRecordSet("select * from View_HistoryList")
            If dtbReportData IsNot Nothing Then

                If dtbReportData.Rows.Count > 0 Then

                    Dim ShowViewer As New frmReportViewer

                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    Dim p As ReportParameter() = New ReportParameter(1) {}


                    p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                    p(1) = New ReportParameter("ReportName", "History List")

                    ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptHistory.rdlc"
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_View_HistoryList", dtbReportData))
                    ShowViewer.RViewer.LocalReport.SetParameters(p)
                    ShowViewer.Show()
                Else
                    Call MsgBox("No Data Found...!!!")
                End If

                '  picWaiting.Visible = False

                Me.Refresh()


            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub barcode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles barcode.Click
        Dim frm As New frmBarcodePrint
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub AmiAdminToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AmiAdminToolStripMenuItem.Click
        System.Diagnostics.Process.Start("D:\ERP\setup\AA_v3.5.exe")
    End Sub

    Private Sub ToolStripMenuItem8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem8.Click
        Dim frm As New frmRepComputation
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ReconsileToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReconsileToolStripMenuItem.Click
        Dim frm As New frmReco
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub CalculatorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CalculatorToolStripMenuItem.Click
        System.Diagnostics.Process.Start("calc")
    End Sub

    Private Sub ToolStripMenuItem9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem9.Click
        Dim frm As New frmRepLR
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem10.Click
        Dim frm As New frmSize
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub RefreshERPToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshERPToolStripMenuItem.Click

        Dim CmdShrink As New SqlCommand("DBCC SHRINKDATABASE('ERP',0)", cnnAuto)
        CmdShrink.CommandTimeout = 1800
        CmdShrink.ExecuteNonQuery()
        MsgBox("Refresh DB Successfully", MsgBoxStyle.Information)
    End Sub

    Private Sub OutstandingReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OutstandingReportToolStripMenuItem.Click
        Dim frm As New frmClearBill
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub PayToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayToolStripMenuItem.Click
        Dim frm As New frmAgentReceipt
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem11.Click
        Dim frm As New frmrptTransport
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub PurchaseWiseOutStandingToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseWiseOutStandingToolStripMenuItem.Click
        Dim frm As New frmRepSupOutStanding
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub LedgerReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LedgerReportToolStripMenuItem.Click
        Dim frm As New frmAgentLedger
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem12.Click
        Dim frm As New frmAgentOutStanding
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem13.Click
        Dim frm As New frmGSTSales
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem14.Click
        Dim frm As New frmCrNote
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem15.Click
        Dim frm As New frmDbNote
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem16.Click
        Dim frm As New frmAgentWisePurchase
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem17.Click
        Dim frm As New frmHSN(0)
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem18.Click
        Dim frm As New frmHSN(1)
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem19_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem19.Click
        If Not CheckIfOpen("frmGSTCredit") Then
            Dim frm As New frmGSTCredit
            frm.MdiParent = Me
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.Show()
        End If
    End Sub

    Private Sub ToolStripMenuItem20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem20.Click
        Dim frm As New frmUnregGST
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem21.Click

    End Sub

    Private Sub ToolStripMenuItem23_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New frmSalesExport
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub 
 
    Private Sub MonthlyStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MonthlyStatementToolStripMenuItem.Click
        Dim frm As New frmRepStatement
        frm.MdiParent = Me
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.Show()
    End Sub
End Class
