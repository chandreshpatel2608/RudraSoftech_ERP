Imports Business
Imports Entities
Imports System.Threading
Imports System.IO.Ports
Imports System.IO
Imports System.Net
Imports Microsoft.Reporting.WinForms

Public NotInheritable Class InfoCenter

    Private _UserCode As Integer
    Private _UserName As String
    Private _LoginID As String
    Private _UserType As Byte
    Private _AllowUserBackDatedEntry As Byte

    Private _CompanyCode As Integer
    Private _CompanyName As String
    Private _CompanyCityCode As Integer
    Private _CompanyStateCode As Integer
    Private _CompanyCityName As String


    Private _SalesBillReportName As String

    Private _YearCode As Integer
    Private _YearName As String
    Private _YearShortName As String

    Private _ReportPath As String
    Private _StockImagePath As String
    Private _EmployeeImagePath As String

    Private _YearStartDate As Date
    Private _YearEndDate As Date
    Private _NextYearCode As Integer
    Private _PreviousYearCode As Integer

    Private _InvoiceDocumentNoPrefix As String
    Private _InvoiceDocumentNoSufix As String
    Private _InvoiceDocumentNoDigit As Byte

    Private _dtbAppParameter As New DataTable

    Private _NoOfCompaniesLicence As Byte

    Private _DefaultEntryType As Byte
    Private _ShowZeroStock As Byte
    Private _CompanyWiseSellItem As Byte
    Private _DefaultBarCodeSize As Byte
    Private _ShowPrintPreview As Byte
    Private _BillPrintMode As Byte
    Private _CustomerID As Integer
    Private _WholeSalesItemSearchBy As Byte
    Private _WholeSalesTaxInRate As Byte


    Private _SMSEnabled As Byte

    Private _SMSVia As Integer
    Private _SMSWebURL As String
    Private _SMSWebUserID As String
    Private _SMSWebPassword As String
    Private _SMSWebSenderID As String



    Private _ProductionEnable As Byte
    Private _PayrollEnable As Byte
    Private _CRMEnable As Byte
    Private _PortName As String
    Private _DashBoardActivated As Byte
    Private _AskBackupOnExit As Byte

    Private _SensorDetection As Byte
    Private _IsSensorActivated As Boolean
    Private _ShowCostRateInRetailSales As Byte

    Private _WholeSalesDefaultSalesType As Byte

    Private _ShowExchangeAmountPanelInRetailBill As Byte
    Private _CashDiscountOnWholeSaleBill As Byte

    Private _ShowRetailSalesLastBill As Byte
    Private _ManageStockGroupWise As Byte


    Private _ProcedureNameSalesBill As String

    Private _BackupPath As String
    Private _CheckReturnItemIsSold As String

    Private _DebtorsReceiptMode As Byte
    Private _CreditorsPaymentMode As Byte

    Private _ShowCompanyWiseMasters As Byte

    Private _ManualConfigureSalesBill As Byte

    Private _ShowItemWiseSalesMan As Byte
    Private _ActivateCompanyBarcode As Byte

    Private _SetItemWiseTaxInWholeSales As Byte

    Private _AutoIncrementSizeInPurchase As Byte
    Private _RecordSearchType As Byte

    Private _RetailSalesDefaultNotes As String


    Dim oDataUser As New Business.User
    Dim oEntUser As New Entities.User

    Dim oDataCompany As New Business.Company
    Dim oEntCompany As New Entities.Company

    Dim oDateCity As New Business.City
    Dim oEntCity As New Entities.City

    Dim oDataYear As New Business.Year
    Dim oEntYear As New Entities.Year


    'Help DataTable
    Private _dtbCityHelp As New DataTable
    Private _dtbCustomerHelp As New DataTable
    Private _dtbEmployeeHelp As New DataTable
    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal value As Integer)
            _UserCode = value

            oEntUser = oDataUser.SelectSingleRecord(_UserCode)
            _UserName = oEntUser.Name
            _LoginID = oEntUser.LoginID

            _UserType = oEntUser.UserType
            _AllowUserBackDatedEntry = oEntUser.AllowBackDatedEntry

        End Set
    End Property

    Public Property ReportPath() As String
        Get
            Return _ReportPath
        End Get
        Set(ByVal value As String)
            _ReportPath = value
        End Set
    End Property

    Public Property StockImagePath() As String
        Get
            Return _StockImagePath
        End Get
        Set(ByVal value As String)
            _StockImagePath = value
        End Set
    End Property
    Public Property EmployeeImagePath() As String
        Get
            Return _EmployeeImagePath
        End Get
        Set(ByVal value As String)
            _EmployeeImagePath = value
        End Set
    End Property

    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal value As Integer)
            _CompanyCode = value

            oEntCompany = oDataCompany.SelectSingleRecord(_CompanyCode)
            If oEntCompany IsNot Nothing Then


                _CompanyName = oEntCompany.Name
                _CompanyCityCode = oEntCompany.CityCode

                oEntCity = oDateCity.SelectSingleRecord(oEntCompany.CityCode)
                If oEntCity IsNot Nothing Then
                    _CompanyStateCode = oEntCity.StateCode
                    _CompanyCityName = oEntCity.Name
                Else
                    _CompanyStateCode = 0
                    _CompanyCityName = ""
                End If

                _SalesBillReportName = oEntCompany.SalesBillFileName
            Else
                _CompanyName = ""
                _CompanyCityName = ""
                _CompanyCityCode = 0
                _CompanyStateCode = 0
                _SalesBillReportName = ""
            End If

        End Set
    End Property

    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal value As Integer)
            _YearCode = value

            oEntYear = oDataYear.SelectSingleRecord(_YearCode)
            _YearName = oEntYear.Name
            _YearShortName = oEntYear.ShortName
            _YearStartDate = oEntYear.StartDate
            _YearEndDate = oEntYear.EndDate
            _NextYearCode = oEntYear.NextYearCode
            _PreviousYearCode = oEntYear.PreviousYearCode

        End Set
    End Property

    Public Property dtbAppParameter() As DataTable
        Get
            Return _dtbAppParameter
        End Get
        Set(ByVal value As DataTable)
            _dtbAppParameter = value

        End Set
    End Property

    Public ReadOnly Property strUserName() As String
        Get
            strUserName = Trim(_UserName)
        End Get
    End Property

    Public ReadOnly Property strLoginID() As String
        Get
            strLoginID = Trim(_LoginID)
        End Get
    End Property

    Public ReadOnly Property UserType() As Byte
        Get
            UserType = _UserType
        End Get
    End Property

    Public ReadOnly Property AllowUserBackDatedEntry() As Byte
        Get
            AllowUserBackDatedEntry = _AllowUserBackDatedEntry
        End Get
    End Property

    Public ReadOnly Property CompanyStateCode() As Integer
        Get
            CompanyStateCode = Trim(_CompanyStateCode)
        End Get
    End Property

    Public ReadOnly Property CompanyCityCode() As Integer
        Get
            CompanyCityCode = Trim(_CompanyCityCode)
        End Get
    End Property


    Public ReadOnly Property strCompanyName() As String
        Get
            strCompanyName = Trim(_CompanyName)
        End Get
    End Property


    Public ReadOnly Property strCompanyCityName() As String
        Get
            strCompanyCityName = Trim(_CompanyCityName)
        End Get
    End Property

    Public ReadOnly Property strSalesBillReportName() As String
        Get
            strSalesBillReportName = Trim(_SalesBillReportName)
        End Get
    End Property

    Public ReadOnly Property strYearName() As String
        Get
            strYearName = Trim(_YearName)

        End Get
    End Property

    Public ReadOnly Property strYearShortName() As String

        Get
            strYearShortName = Trim(_YearShortName)
        End Get

    End Property

    Public ReadOnly Property datYearStartDate() As Date
        Get
            datYearStartDate = _YearStartDate
        End Get
    End Property

    Public ReadOnly Property datYearEndDate() As Date
        Get
            datYearEndDate = _YearEndDate
        End Get
    End Property

    Public ReadOnly Property intNextYearCode() As Integer
        Get
            intNextYearCode = _NextYearCode
        End Get
    End Property

    Public ReadOnly Property intPreviousYearCode() As Integer
        Get
            intPreviousYearCode = _PreviousYearCode
        End Get
    End Property


    Public Property InvoiceDocumentNoPrefix() As String
        Get
            InvoiceDocumentNoPrefix = _InvoiceDocumentNoPrefix
        End Get
        Set(ByVal value As String)
            _InvoiceDocumentNoPrefix = value
        End Set
    End Property

    Public Property InvoiceDocumentNoSufix() As String
        Get
            InvoiceDocumentNoSufix = _InvoiceDocumentNoSufix
        End Get
        Set(ByVal value As String)
            _InvoiceDocumentNoSufix = value
        End Set
    End Property

    Public Property InvoiceDocumentNoDigit() As Byte
        Get
            InvoiceDocumentNoDigit = _InvoiceDocumentNoDigit
        End Get
        Set(ByVal value As Byte)
            _InvoiceDocumentNoDigit = value
        End Set

    End Property

    Public Property dtbCityHelp() As DataTable
        Get
            Return _dtbCityHelp
        End Get
        Set(ByVal value As DataTable)
            _dtbCityHelp = value
        End Set
    End Property

    Public Property dtbEmployeeHelp() As DataTable
        Get
            Return _dtbEmployeeHelp
        End Get
        Set(ByVal value As DataTable)
            _dtbEmployeeHelp = value
        End Set
    End Property
    Public Property dtbCustomerHelp() As DataTable
        Get
            Return _dtbCustomerHelp
        End Get
        Set(ByVal value As DataTable)
            _dtbCustomerHelp = value
        End Set
    End Property


    Public Property DefaultEntryType() As Byte
        Get
            Return _DefaultEntryType
        End Get
        Set(ByVal value As Byte)
            _DefaultEntryType = value
        End Set
    End Property

    Public Property WholeSalesItemSearchBy() As Byte
        Get
            Return _WholeSalesItemSearchBy
        End Get
        Set(ByVal value As Byte)
            _WholeSalesItemSearchBy = value
        End Set
    End Property

    Public Property WholeSalesTaxInRate() As Byte
        Get
            Return _WholeSalesTaxInRate
        End Get
        Set(ByVal value As Byte)
            _WholeSalesTaxInRate = value
        End Set
    End Property



    Public Property NoOfCompaniesLicence() As Byte
        Get
            Return _NoOfCompaniesLicence
        End Get
        Set(ByVal value As Byte)
            _NoOfCompaniesLicence = value
        End Set
    End Property


    Public Property ShowZeroStock() As Byte
        Get
            Return _ShowZeroStock
        End Get
        Set(ByVal value As Byte)
            _ShowZeroStock = value
        End Set
    End Property

    Public Property CompanyWiseSellItem() As Byte
        Get
            Return _CompanyWiseSellItem
        End Get
        Set(ByVal value As Byte)
            _CompanyWiseSellItem = value
        End Set
    End Property

    Public Property DefaultBarCodeSize() As Byte
        Get
            Return _DefaultBarCodeSize
        End Get
        Set(ByVal value As Byte)
            _DefaultBarCodeSize = value
        End Set
    End Property

    Public Property ShowPrintPreview() As Byte
        Get
            Return _ShowPrintPreview
        End Get
        Set(ByVal value As Byte)
            _ShowPrintPreview = value
        End Set
    End Property

    Public Property BillPrintMode() As Byte
        Get
            Return _BillPrintMode
        End Get
        Set(ByVal value As Byte)
            _BillPrintMode = value
        End Set
    End Property

    Public Property SMSEnabled() As Byte
        Get
            Return _SMSEnabled
        End Get
        Set(ByVal value As Byte)
            _SMSEnabled = value
        End Set
    End Property

    Public Property SMSVia() As Byte
        Get
            Return _SMSVia
        End Get
        Set(ByVal value As Byte)
            _SMSVia = value
        End Set
    End Property

    Public Property SMSWebURL() As String
        Get
            Return _SMSWebURL
        End Get
        Set(ByVal value As String)
            _SMSWebURL = value
        End Set
    End Property

    Public Property SMSWebUserID() As String
        Get
            Return _SMSWebUserID
        End Get
        Set(ByVal value As String)
            _SMSWebUserID = value
        End Set
    End Property

    Public Property SMSWebPassword() As String
        Get
            Return _SMSWebPassword
        End Get
        Set(ByVal value As String)
            _SMSWebPassword = value
        End Set
    End Property

    Public Property SMSWebsSenderID() As String
        Get
            Return _SMSWebSenderID
        End Get
        Set(ByVal value As String)
            _SMSWebSenderID = value
        End Set
    End Property


    Public Property ProductionEnable() As Byte
        Get
            Return _ProductionEnable
        End Get
        Set(ByVal value As Byte)
            _ProductionEnable = value
        End Set
    End Property

    Public Property PayrollEnable() As Byte
        Get
            Return _PayrollEnable
        End Get
        Set(ByVal value As Byte)
            _PayrollEnable = value
        End Set
    End Property

    Public Property CRMEnable() As Byte
        Get
            Return _CRMEnable
        End Get
        Set(ByVal value As Byte)
            _CRMEnable = value
        End Set
    End Property


    Public Property DashBoardActivated() As Byte
        Get
            Return _DashBoardActivated
        End Get
        Set(ByVal value As Byte)
            _DashBoardActivated = value
        End Set
    End Property

    Public Property AskBackupOnExit() As Byte
        Get
            Return _AskBackupOnExit
        End Get
        Set(ByVal value As Byte)
            _AskBackupOnExit = value
        End Set
    End Property

    Public Property SensorDetection() As Byte
        Get
            Return _SensorDetection
        End Get
        Set(ByVal value As Byte)
            _SensorDetection = value
        End Set
    End Property

    Public Property ShowCostRateInRetailSales() As Byte
        Get
            Return _ShowCostRateInRetailSales
        End Get
        Set(ByVal value As Byte)
            _ShowCostRateInRetailSales = value
        End Set
    End Property

    Public Property WholeSalesDefaultSalesType() As Byte
        Get
            Return _WholeSalesDefaultSalesType
        End Get
        Set(ByVal value As Byte)
            _WholeSalesDefaultSalesType = value
        End Set
    End Property

    Public Property ShowExchangeAmountPanelInRetailBill() As Byte
        Get
            Return _ShowExchangeAmountPanelInRetailBill
        End Get
        Set(ByVal value As Byte)
            _ShowExchangeAmountPanelInRetailBill = value
        End Set
    End Property

    Public Property CashDiscountOnWholeSaleBill() As Byte
        Get
            Return _CashDiscountOnWholeSaleBill
        End Get
        Set(ByVal value As Byte)
            _CashDiscountOnWholeSaleBill = value
        End Set
    End Property

    Public Property ShowRetailSalesLastBill() As Byte
        Get
            Return _ShowRetailSalesLastBill
        End Get
        Set(ByVal value As Byte)
            _ShowRetailSalesLastBill = value
        End Set
    End Property

    Public Property ManageStockGroupWise() As Byte
        Get
            Return _ManageStockGroupWise
        End Get
        Set(ByVal value As Byte)
            _ManageStockGroupWise = value
        End Set
    End Property



    Public Property IsSensorActivated() As Boolean
        Get
            Return _IsSensorActivated
        End Get
        Set(ByVal value As Boolean)
            _IsSensorActivated = value
        End Set
    End Property

    Public Property BackupPath() As String
        Get
            Return _BackupPath
        End Get
        Set(ByVal value As String)
            _BackupPath = value
        End Set
    End Property

    Public Property ProcedureNameSalesBill() As String
        Get
            Return _ProcedureNameSalesBill
        End Get
        Set(ByVal value As String)
            _ProcedureNameSalesBill = value
        End Set
    End Property


    Public Property CheckReturnItemIsSold() As String
        Get
            Return _CheckReturnItemIsSold
        End Get
        Set(ByVal value As String)
            _CheckReturnItemIsSold = value
        End Set
    End Property



    Public Property DebtorsReceiptMode() As Byte
        Get
            Return _DebtorsReceiptMode
        End Get
        Set(ByVal value As Byte)
            _DebtorsReceiptMode = value
        End Set
    End Property


    Public Property CreditorsPaymentMode() As Byte
        Get
            Return _CreditorsPaymentMode
        End Get
        Set(ByVal value As Byte)
            _CreditorsPaymentMode = value
        End Set
    End Property


    Public Property ShowCompanyWiseMasters() As Byte
        Get
            Return _ShowCompanyWiseMasters
        End Get
        Set(ByVal value As Byte)
            _ShowCompanyWiseMasters = value
        End Set
    End Property

    Public Property ManualConfigureSalesBill() As Byte
        Get
            Return _ManualConfigureSalesBill
        End Get
        Set(ByVal value As Byte)
            _ManualConfigureSalesBill = value
        End Set
    End Property

    Public Property ShowItemWiseSalesMan() As Byte
        Get
            Return _ShowItemWiseSalesMan
        End Get
        Set(ByVal value As Byte)
            _ShowItemWiseSalesMan = value
        End Set
    End Property

    Public Property ActivateCompanyBarcode() As Byte
        Get
            Return _ActivateCompanyBarcode
        End Get
        Set(ByVal value As Byte)
            _ActivateCompanyBarcode = value
        End Set
    End Property

    Public Property SetItemWiseTaxInWholeSales() As Byte
        Get
            Return _SetItemWiseTaxInWholeSales
        End Get
        Set(ByVal value As Byte)
            _SetItemWiseTaxInWholeSales = value
        End Set
    End Property

    Public Property AutoIncrementSizeInPurchase() As Byte
        Get
            Return _AutoIncrementSizeInPurchase
        End Get
        Set(ByVal value As Byte)
            _AutoIncrementSizeInPurchase = value
        End Set
    End Property

    Public Property RecordSearchType() As Byte
        Get
            Return _RecordSearchType
        End Get
        Set(ByVal value As Byte)
            _RecordSearchType = value
        End Set
    End Property

    Public Property RetailSalesDefaultNotes() As String
        Get
            Return _RetailSalesDefaultNotes
        End Get
        Set(ByVal value As String)
            _RetailSalesDefaultNotes = value
        End Set
    End Property



    Public Property PortName() As String
        Get
            Return _PortName
        End Get
        Set(ByVal value As String)
            _PortName = value
        End Set
    End Property


    Public Property CustomerID() As Integer
        Get
            Return _CustomerID
        End Get
        Set(ByVal value As Integer)
            _CustomerID = value
        End Set
    End Property
    Public Function SendSMSViaInternet(ByVal strMobileNo As String, ByVal strSMSText As String, ByVal route As String) As Boolean
        Dim strSMSString As New System.Text.StringBuilder

        Try
            Dim client As New WebClient()
            strSMSString.Append(_SMSWebURL)

            strSMSString.Replace("<UserID>", _SMSWebUserID)
            strSMSString.Replace("<Password>", _SMSWebPassword)
            strSMSString.Replace("<SenderID>", _SMSWebSenderID)
            strSMSString.Replace("<MobileNos>", strMobileNo)
            strSMSString.Replace("<MessageString>", strSMSText)
            strSMSString.Replace("<route>", route)

            Dim data As Stream = client.OpenRead(strSMSString.ToString)
            Dim reader As New StreamReader(data)
            Dim s As String = reader.ReadToEnd()

            data.Close()
            reader.Close()

            Return True

        Catch ex As Exception
            Call MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function SendSMSViaSIM(ByVal strMobileNo As String, ByVal strSMSText As String) As Boolean
        Dim bolReturnValue As Boolean = True
        Dim Incoming, SubStr As String
        Dim MessageNo, N As Integer

        Try

            Using comm As IO.Ports.SerialPort = My.Computer.Ports.OpenSerialPort(_PortName, 9600)

                If comm.IsOpen Then

                    comm.DtrEnable = True
                    comm.Write("AT" & vbCrLf)
                    Thread.Sleep(1000)
                    comm.Write("AT+CMGF=1" & vbCrLf)
                    Thread.Sleep(1000)
                    comm.Write("AT+CMGS=" & Chr(34) & strMobileNo & Chr(34) & vbCrLf)
                    Thread.Sleep(1000)
                    comm.Write(strSMSText.ToString.Trim & Chr(26)) ' Ctrl-Z Character
                    Thread.Sleep(1000)

                    'Find the Message No. in Mobile Memory
                    Incoming = comm.ReadExisting
                    'Call MsgBox(Incoming)

                    N = Incoming.IndexOf("+CMGW:")
                    N = N + 6
                    SubStr = Incoming.Substring(N)
                    MessageNo = Val(SubStr)
                    comm.WriteLine("AT+CMSS=" & MessageNo & vbCrLf)
                    Thread.Sleep(2000)

                    comm.Close()
                    'Thread.Sleep(1000)
                    bolReturnValue = True

                End If
            End Using
            'Next

            Return bolReturnValue

        Catch ex As Exception
            bolReturnValue = False
        End Try
    End Function
    Private Sub PrintPriceList()

        Dim ShowViewer As New frmReportViewer
        Dim oGetData As New Business.GetRecordSet
        Dim dtbReportData As New DataTable
        Dim p As ReportParameter()

        Try

            dtbReportData = oGetData.OpenRecordSet("select * from view_PriceList group by PartyName,itemcode,Name,defaultMRP")

            If dtbReportData IsNot Nothing Then



                p = New ReportParameter(1) {}

                p(0) = New ReportParameter("CompanyName", ObjInfoCtl.strCompanyName)
                p(1) = New ReportParameter("ReportName", "Price List")

                ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "rptPriceList.rdlc"
                ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_View_PriceList", dtbReportData))
                ShowViewer.RViewer.LocalReport.SetParameters(p)
                ShowViewer.Show()
            Else
                Call MsgBox("No Data Found...!!!")
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)

        End Try
    End Sub
    Public Function GetFormObject(ByVal iMenuId As Integer) As Object

        Dim frm As Object
        Try

            Select Case iMenuId

                Case CONST_MENU_COMPANY
                    frm = New frmCompany
                    Return frm

                Case CONST_MENU_EMPLOYEE
                    frm = New frmUser
                    Return frm


                Case CONST_MENU_COUNTRY
                    frm = New frmCountry
                    Return frm

                Case CONST_MENU_STATE
                    frm = New frmState

                    Return frm

                Case CONST_MENU_CITY
                    frm = New frmCity

                    Return frm


                Case CONST_MENU_VOUCHERTYPE
                    frm = New frmVoucherType

                    Return frm

                Case CONST_MENU_TAXSETUP
                    frm = New frmTaxSetup

                    Return frm

                Case CONST_MENU_ACCOUNTSETUP
                    frm = New frmAccountSetup

                    Return frm

                Case CONST_MENU_PARAMETERSETUP
                    frm = New frmParameterSetup

                    Return frm

                Case CONST_MENU_CHANGEPASSWORD
                    frm = New FrmChangePassword

                    Return frm

                Case CONST_MENU_LOGOFF

                    Dim dlgLogOff As DialogResult
                    Dim frmLoginShow As New frmLogin
                    Dim OData As New Business.User

                    OData.SetUserLoginOnOff(CONST_USER_LOGIN_OFF, ObjInfoCtl.UserCode)

                    dlgLogOff = frmLoginShow.ShowDialog()

                    frmLoginShow.txtUserName.Text = ObjInfoCtl.strUserName
                    frmLoginShow.txtUserName.Enabled = False
                    frmLoginShow.txtPassword.Focus()

                Case CONST_MENU_UTILITY_MASSDISCOUNT
                    frm = New frmMassDiscount
                    Return frm

                Case CONST_MENU_EXIT
                    If MessageBox.Show("Are You Sure you want to Exit?", "WebSys", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        frmMain.Close()
                        frmMain.Dispose()
                    End If


                Case CONST_MENU_CUSTOMERGROUP
                    frm = New frmCustomerGroup

                    Return frm

                Case CONST_MENU_CUSTOMER
                    frm = New frmCustomer

                    Return frm

                Case CONST_MENU_SUPPLIERGROUP


                Case CONST_MENU_SUPPLIER
                    frm = New frmSupplier

                    Return frm

                Case CONST_MENU_SALESMAN
                    frm = New frmNarration

                    Return frm

                Case CONST_MENU_AGENT
                    frm = New frmAgent

                    Return frm

                Case CONST_MENU_TRANSPORT
                    frm = New frmTransport

                    Return frm


                Case CONST_MENU_MESUREMENT
                    frm = New frmUOM

                    Return frm

                Case CONST_MENU_BRAND
                    frm = New frmNarration

                    Return frm

                Case CONST_MENU_DEPARTMENT
                    frm = New frmDepartment

                    Return frm

                Case CONST_MENU_STYLE
                    frm = New frmStyle

                    Return frm

                Case CONST_MENU_PATTERN
                    frm = New frmPattern

                    Return frm

                Case CONST_MENU_SIZE
                    frm = New frmSize

                    Return frm

                Case CONST_MENU_COLOR
                    frm = New frmColor

                    Return frm

                Case CONST_MENU_ITEMCATEGORY
                    frm = New frmItemCategory

                    Return frm

                Case CONST_MENU_ITEM
                    frm = New frmItem

                    Return frm

                Case CONST_MENU_ITEMNOTES
                    frm = New frmItemNotes

                    Return frm

                Case CONST_MENU_OPENINGSTOCK
                    frm = New frmStock

                    Return frm


                Case CONST_MENU_PURCHASE
                    frm = New frmNewPurchase

                    Return frm

                Case CONST_MENU_SALES
                    frm = New frmItem

                    Return frm

                Case CONST_MENU_PURCHASERETURN
                    frm = New frmPurchaseReturn

                    Return frm

                Case CONST_MENU_SALESRETURN
                    frm = New frmSalesReturn

                    Return frm



                Case CONST_MENU_PURCHASE_REGISTER
                    frm = New frmPurchaseRegister

                    Return frm

                Case CONST_MENU_SALES_REGISTER
                    frm = New frmSalesRegister

                    Return frm

                Case CONST_MENU_PURCHASE_RETURN_REGISTER
                    frm = New frmPurchaseReturnRegister
                    Return frm

                Case CONST_MENU_SALES_RETURN_REGISTER
                    frm = New frmSalesReturnRegister

                    Return frm



                Case CONST_MENU_SUPPLIERGROUPWISE_PURCHASE
                    frm = New frmSupplierGroupWisePurchase

                    Return frm

                Case CONST_MENU_SUPPLIERWISE_PURCHASE
                    'frm = New frmSupplierGroupWisePurchase
                    'Return frm

                Case CONST_MENU_CUSTOMERGROUPWISE_SALES
                    'frm = New frmCustomer
                    'Return frm

                Case CONST_MENU_CUSTOMERWISE_SALES
                    'frm = New frmSupplierGroupWisePurchase
                    'Return frm
                Case CONST_MENU_ITEMWISE_PURCHASE
                Case CONST_MENU_ITEMWISE_SALES
                Case CONST_MENU_DEPARTMENTWISE_SALES
                Case CONST_MENU_BRANDWISE_SALES
                Case CONST_MENU_SALESMANWISE_SALES

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_AGENTWISE_PURCHASE

                    frm = New frmAgentWisePurchase
                    Return frm

                Case CONST_MENU_VATREPORT
                Case CONST_MENU_ADDVATREPORT



                Case CONST_MENU_BALANCESHEETGROUP
                    frm = New frmAccountGroup

                    Return frm

                Case CONST_MENU_GENERALACCOUNT
                    frm = New frmGeneralAccount

                    Return frm

                Case CONST_MENU_BANK
                    frm = New frmBank

                    Return frm


                Case CONST_MENU_CASH
                    frm = New frmCash

                    Return frm

                Case CONST_MENU_RECEIPTBOOKISSUE
                    frm = New frmReceiptBookIssue

                    Return frm


                Case CONST_MENU_OPENINGBALANCE
                    frm = New frmOpeningBalance

                    Return frm

                Case CONST_MENU_BANK_RECEIPT
                    frm = New frmBankReceipt

                    Return frm

                Case CONST_MENU_BANK_PAYMENT
                    frm = New frmBankPayment

                    Return frm

                Case CONST_MENU_BANK_RECONSILE



                Case CONST_MENU_CASH_RECEIPT
                    frm = New frmCashReceipt

                    Return frm

                Case CONST_MENU_CASH_PAYMENT
                    frm = New frmCashPayment

                    Return frm

                    'Case CONST_MENU_JOURNAL_VOUCHER

                Case CONST_MENU_CREDIT_NOTE

                    frm = New frmCreditNote
                    Return frm

                Case CONST_MENU_DEBIT_NOTE
                    frm = New frmDebitNote
                    Return frm

                Case CONST_MENU_DOCUMENT_ALLOCATION
                    frm = New frmDocumentAllocation
                    Return frm

                Case CONST_MENU_GENERAL_EXPENCE
                    frm = New frmGeneralExpence

                    Return frm


                Case CONST_MENU_INQUIRY_ACCOUNT_INQUIRY
                    frm = New frmAccountInquiry

                    Return frm

                Case CONST_MENU_OPENING_BALANCE_REGISTER
                    frm = New frmRepOpeningBalanceRegister
                    Return frm

                    'Bank Receipt Register
                Case CONST_MENU_BANK_RECEIPT_REGISTER
                    frm = New frmRegBankReceipt
                    Return frm


                Case CONST_MENU_BANK_PAYMENT_REGISTER
                    frm = New frmRepBankPaymentRegister
                    Return frm


                Case CONST_MENU_CASH_RECEIPT_REGISTER
                    frm = New frmCashReceiptRegister

                    Return frm

                Case CONST_MENU_CASH_PAYMENT_REGISTER
                    frm = New frmRepCashPaymentRegister

                    Return frm


                Case CONST_MENU_CREDIT_NOTE_REGISTER
                Case CONST_MENU_DEBIT_NOTE_REGISTER
                Case CONST_MENU_JV_REGISTER


                Case CONST_MENU_ACCOUNTSTATEMENT
                    frm = New frmReportAccountStatement

                    Return frm

                Case CONST_MENU_PARTYLEDGER_SUMMARY
                    frm = New frmPartyLedgerSummary

                    Return frm

                Case CONST_MENU_OUTSTANDING_CITYWISE_CUSTOMERWISE
                    'frm = New frmCitywiseCustomerwiseOutStanding

                    'Return frm

                Case CONST_MENU_BILLWISE

                    'UTITLITY

                    'Case CONST_MENU_UTILITY_BARCODEPRINT
                    '    frm = New frmBarcodePrint

                    '    Return frm

                Case CONST_MENU_UTILITY_CHEQUEPRINT
                    frm = New frmChequePrint
                    Return frm

                Case CONST_MENU_UTILITY_ENVELOPEPRINT
                    frm = New frmPrintEnvelope

                    Return frm

                Case CONST_MENU_UTILITY_YEARENDPROCESS
                    frm = New frmYearEndProcess

                    Return frm

                Case CONST_MENU_UTILITY_COMPLAINTBOOK


                Case CONST_MENU_UTILITY_BACKUP_DATABASE
                    frm = New frmBackupRestore

                    Return frm

                    'ABOUT US
                     

                Case CONST_MENU_STOCK_ANALYSIS_REPORT
                    frm = New frmStockAnalysis

                    Return frm

                Case CONST_MENU_SETUP_COST_ENCRYPT_METHOD
                    frm = New frmCostEncryptMethod

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_ITEMWISE_SALES
                    frm = New frmRepItemWiseSales

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_CUSTOMERWISE_SALES
                    frm = New frmRepCustomerWiseSales

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_ITEMCATEGORYWISE_SALES
                    frm = New frmRepItemCategoryWiseSales

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_ITEMWISE_PURCHASE
                    frm = New frmItemWisePurchase

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_ITEMCATEGORYWISE_PURCHASE
                    frm = New frmItemCategoryWisePurchase
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_SUPPLIERWISE_SALES
                    frm = New frmRepSupplierWiseSales

                    Return frm


                Case CONST_MENU_BUSINESS_MANAGEMENT_INQUIRY_END_OF_DAY
                    frm = New frmEndOfDay

                    Return frm

                Case CONST_MENU_UTILITY_ADDRESS_LABEL_PRINT
                    frm = New frmPrintAddressLabel

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_MIS_PURCHASEWISEVAT
                    frm = New frmRepPurchaseWiseVAT

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_MIS_SALESWISEVAT
                    frm = New frmRepSalesWiseVAT

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_SALESMANWISE_SALES
                    frm = New frmRepSalesmanWiseSales

                    Return frm

                Case CONST_MENU_UTILITY_TICKET_ISSUE



                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_FAST_MOVING_ITEMS
                    frm = New frmRepFastMovingItems

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_SLOW_MOVING_ITEMS
                    frm = New frmRepSlowMovingItem

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_PROFIT_ANALYSIS_BILLWISE_PROFIT
                    frm = New frmRepBillWiseProfit
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_STOCK_SUPPLIERWISE_ITEMCATEGORYWISE_STOCK
                    frm = New frmRepSupplierWiseItemCategoryWiseStock

                    Return frm

                Case CONST_MENU_UTILITY_SLIDESHOW_ADD_ITEM
                    frm = New frmSlideShowItems

                    Return frm


                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_STOCK_SUPPLIERWISE_ITEMCATEGORYWISE_STOCK
                    Dim dlgShow As DialogResult
                    Dim frmShow As New frmShowSlideShow
                    dlgShow = frmShow.ShowDialog()

                Case CONST_MENU_BUSINESS_MANAGEMENT_INQUIRY_SALES
                    frm = New frmSalesInquiry

                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REG_DELIVERYDATE
                    PrintPriceList()

                    'SMS MENU
                Case CONST_MENU_SMS_SETTING
                    frm = New frmSMSSettings

                    Return frm

                Case CONST_MENU_SMS_CUSTOMIZED_SMS
                    frm = New frmCustomizedSMS

                    Return frm

                Case CONST_MENU_SMS_OUTSTANDING_SMS
                    frm = New frmOutStandingSMS
                    Return frm



                Case CONST_MENU_BUSINESS_TRANSACTION_WHOLESALES
                    frm = New frmWholeSales

                    Return frm
                Case CONST_MENU_BUSINESS_TRANSACTION_ESTIMATE
                    frm = New frmEstimate
                    Return frm

                Case CONST_MENU_BUSINESS_REPORT_STOCK_ASONDATE_STOCKLEDGER
                    frm = New frmAsOnDateStockLedger
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_INQUIRY_STOCK
                    frm = New frmStockInquiry
                    Return frm

                Case CONST_MENU_GENERAL_LEDGER_REP_DAILYACTIVITYSTATEMENT
                    frm = New frmRepDailyActivityStatement
                    Return frm

                Case CONST_MENU_UTILITY_STOCK_BULKSTOCK_UPDATE
                    frm = New frmStockUpdate
                    Return frm

                Case CONST_MENU_ABOUTUS_CHECK_FOR_UPDATES


                Case CONST_MENU_UTILITY_STOCK_SET_ITEM_IMAGE
                    frm = New frmStockImageUpdates
                    Return frm

                Case CONST_MENU_BUSINESS_TRANSACTION_PURCHASEORDERWITHSALES
                    'frm = New frmPurchaseOrderWithSales
                    'Return frm


                Case CONST_MENU_BUSINESS_TRANSACTION_PURCHASEORDERAUTHRIZED
                    'frm = New frmPurchaseOrderAuthorized
                    'Return frm

                Case CONST_MENU_BUSINESS_REP_SALES_MONTHWISE_SALES
                    frm = New frmRepMonthWiseSales
                    Return frm


                Case CONST_MENU_BUSINESS_REP_SALES_MONTHWISE_PURCHASE
                    frm = New frmRepMonthWisePurchase
                    Return frm

                Case CONST_MENU_DASHBOARD_SHOW_DASHBOARD
                    frm = New frmDashboard
                    Return frm

                Case CONST_MENU_BUSINESS_REP_MIS_PURCHASE_CST
                    frm = New frmRepPurchaseWiseCST
                    Return frm

                Case CONST_MENU_BUSINESS_TRANSACTION_OPENINGSTOCKENTRY
                    frm = New frmOpeningStock
                    Return frm

                Case CONST_MENU_GL_TRANSACTION_INCOMEENTRY
                    frm = New frmIncomeEntry
                    Return frm



                Case CONST_MENU_GL_REP_CUSTOMERBILL_SUMMARY
                    frm = New frmRepCustomerBillSummary
                    Return frm

                Case CONST_MENU_GL_TRANSACTION_JOURNALVOUCHER
                    frm = New frmJournalVoucher
                    Return frm

                Case CONST_MENU_BUSINESS_REP_PROFITANALYSIS_SUPPLIERWISEPROFIT
                    frm = New frmRepSupplierWiseProfit
                    Return frm

                Case CONST_MENU_UTILITY_MANUAL_LABEL_PRINT
                    frm = New frmManualLabelPrint
                    Return frm

                Case CONST_MENU_BHUSINESS_REP_STOCK_SUPPLIERWISE_ITEMCATEGORYWISE
                    frm = frmRepSupplierWiseItemCategoryWiseStock
                    Return frm

                Case CONST_MENU_BHUSINESS_REP_STOCK_LOW_STOCK
                    frm = frmRepLowStockAnalysis
                    Return frm

                Case CONST_MENU_PRODUCTION_MASTER_WORKER
                    frm = frmWorker
                    Return frm

                Case CONST_MENU_PRODUCTION_MASTER_PROCESS
                    frm = frmProcess
                    Return frm

                Case CONST_MENU_PRODUCTION_MASTER_LOTNO
                    frm = frmLotNo
                    Return frm

                Case CONST_MENU_PRODUCTION_TRANSACTION_JOBWORK_ISSUE
                    frm = frmJobIssue
                    Return frm

                Case CONST_MENU_PRODUCTION_TRANSACTION_JOBWORK_RECEIVED
                    frm = frmJobReceived
                    Return frm

                Case CONST_MENU_PRODUCTION_INQUIRY_PROCESSWISE_PENDING
                    frm = frmProcessWisePendingInquiry
                    Return frm

                Case CONST_MENU_PRODUCTION_INQUIRY_WORKERWISE_PENDING
                    frm = frmWorkerWisePendingInquiry
                    Return frm

                Case CONST_MENU_BUSINESS_REP_OUTSTANDING_CUSTOMERWISE
                    frm = frmRepCustomerWiseOutStanding
                    Return frm

                Case CONST_MENU_BUSINESS_MASTER_STOCK_ITEM_CREATION_UTILITY
                    frm = frmItemCreateUtility
                    Return frm

                Case CONST_MENU_BUSINESS_MIS_FORM201B
                    frm = frmRepFORM201B
                    Return frm

                Case CONST_MENU_BUSINESS_MASTER_STOCK_DESIGNNO
                    frm = frmDesignNo
                    Return frm

                Case CONST_MENU_PAYROLL_TRANSACTIONS_DAILY_ATTENDANCE_ENTRY
                    frm = frmAttendance1
                    Return frm

                Case CONST_MENU_UTILITY_SLIDE_MULTIIMAGE_SHOW
                    frm = frmMultiImageSlideShow
                    Return frm

                Case CONST_MENU_BUSINESS_REP_STOCK_ITEMCATEGORYWISE
                    frm = frmRepItemCategoryWiseStock
                    Return frm

                Case CONST_MENU_BUSINESS_REP_STOCK_DEPARTMENTWISE
                    frm = frmRepDepartmentWiseStock
                    Return frm
                Case CONST_MENU_BUSINESS_REP_STOCK_BRANDWISE
                    frm = frmStockItemwise
                    Return frm
                Case CONST_MENU_BUSINESS_REP_STOCK_STYLEWISE
                    'frm = frmMultiImageSlideShow
                    'Return frm
                Case CONST_MENU_BUSINESS_REP_STOCK_PATTERNWISE
                    'frm = frmMultiImageSlideShow
                    'Return frm

                Case CONST_MENU_PAYROLL_REGISTERS_DATEWISE_ATTANDANCE
                    frm = frmRepDateWiseAttendance
                    Return frm
                Case CONST_MENU_BUSINESS_REP_SALES_CUSTOMER_BILL_PRINT
                    frm = frmRepCustomerBillPrint
                    Return frm

                Case CONST_MENU_PAYRLL_TRANSACTION_SALARY_POSTING_HOURLY
                    frm = frmHourlySalaryPosting
                    Return frm
                Case CONST_MENU_UTILITY_IMPORT_MASTERS
                    frm = frmImportMasters
                    Return frm

                Case CONST_MENU_BUSINESS_TRANSACTION_ITEMMERGE
                    frm = frmItemMerge
                    Return frm

                Case CONST_MENU_BUSINESS_INQUIRY_SALES_UTILITY
                    frm = frmSalesUtility
                    Return frm

                Case CONST_MENU_SMS_BIRTHDAY_SMS
                    frm = frmBirthdaySMS
                    Return frm
                Case CONST_MENU_GL_INQUIRY_GROUPWISE_LEDGER
                    frm = frmGroupWiseOutStanding
                    Return frm

                Case CONST_MENU_GL_REPORT_CASH_BOOK
                    frm = frmRepCashBook
                    Return frm

                Case CONST_MENU_GL_REPORT_BANK_BOOK
                    frm = frmRepBankBook
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_OUTSTANDING_AGENTWISECUSTOMERWISE
                    '    frm = frmRepAgentWiseOutStanding
                    '    Return frm

                Case CONST_MENU_TRIAL_BALANCE
                    frm = frmFinalReportTrialBalance
                    Return frm

                Case CONST_MENU_PROFIT_LOSS
                    frm = frmFinalReportProfitAndLoss
                    Return frm

                Case CONST_MENU_BALANCE_SHEET
                    frm = frmFinalReportBalanceSheet
                    Return frm

                Case CONST_MENU_GL_REPORT_CASHBANKBOOK
                    frm = frmCashAndBankBook
                    Return frm


                Case CONST_MENU_BUSINESS_MANAGEMENT_REG_OPENINGSTOCK_REGISTER
                    frm = frmRegOpeningStock
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_SALES_SALES_ANALYSIS
                    frm = frmRepSalesAnalysis
                    Return frm

                Case CONST_MENU_PRODUCTION_REG_JOB_ISSUE
                    frm = frmRegJobIssue
                    Return frm

                Case CONST_MENU_PRODUCTION_REG_JOB_RECEIVED
                    frm = frmRegJobReceived
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_INQUIRY_ITEMDELIVERY
                    frm = frmItemDeliveryInquiry
                    Return frm

                Case CONST_MENU_PRODUCTION_TRANSACTION_JOB_ORDER
                    frm = frmJobOrder
                    Return frm

                Case CONST_MENU_UTILITY_ADDRESSBOOK
                    frm = frmAddressBook
                    Return frm

                Case CONST_MENU_SMS_IMPORT_DND_NUMBERS
                    frm = frmUpdateDNDList
                    Return frm


                Case CONST_MENU_BUSINESS_MANAGEMENT_MASTER_STOCKPOINT
                    frm = frmStockPoint
                    Return frm

                Case CONST_MENU_UTILITY_REMINDER
                    frm = frmReminder
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REP_SALESMANWISE_TARGET
                    frm = frmRepSalesmanTarget
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_MASTER_MESUREMENT_TYPE
                    frm = frmMesurementType
                    Return frm

                Case CONST_MENU_ABOUTUS_REMOTE_ASSISTANCE
                    If File.Exists(Application.StartupPath & "\Remote.exe") Then
                        System.Diagnostics.Process.Start(Application.StartupPath & "\Remote.exe")
                    Else
                        Call MsgBox("Remote Assistance Not Found...!")
                    End If


                Case CONST_MENU_ADMIN_MISC_DISTRICT
                    frm = frmDistrict
                    Return frm

                Case CONST_MENU_MAINTENANCE_LEDGER_REBUILD
                    frm = frmLedgerRebuild
                    Return frm

                Case CONST_MENU_GL_REPORT_CASH_FLOW
                    frm = frmRepDateWiseCashFlow
                    Return frm

                Case CONST_MENU_MAINTAINANCE_VOUCHER_RENUMBERING
                    frm = frmVoucherReOrdering
                    Return frm


                Case CONST_MENU_CRM_MASTER_CREATECOUPON
                    frm = frmCoupons
                    Return frm

                Case CONST_MENU_CRM_TRANSACTIONS_COUPONISSUE
                    frm = frmCouponIssue
                    Return frm

                Case CONST_MENU_CRM_MASTER_FIELDS
                    frm = frmFields
                    Return frm

                Case CONST_MENU_CRM_MASTER_TEMPLATE
                    frm = frmUDFTemplate
                    Return frm

                Case CONST_MENU_BUSINESS_MANAGEMENT_REPORTS_CUSTOMERWISE_ITEM_MOVEMENT
                    frm = frmRepCustomerWiseItemMovement
                    Return frm

                Case CONST_MENU_GL_TRANSACTION_CASH_ENTRY
                    frm = frmCashReceiptPaymentEntry
                    Return frm


                Case CONST_MENU_GL_TRANSACTION_CASH_ENTRY
                    frm = frmCashReceiptPaymentEntry
                    Return frm

                    'PAYROLL CHANDRESH
                Case CONST_MENU_PAYRLL_Department
                    frm = frmPriceReport
                    Return frm

                Case CONST_MENU_PAYRLL_Designation
                    frm = frmPayrollDesignation
                    Return frm

                Case CONST_MENU_PAYRLL_Employee
                    frm = frmEmployee
                    Return frm

                Case CONST_MENU_PAYRLL_Shift
                    frm = frmShift
                    Return frm

                Case CONST_MENU_PAYRLL_Holiday
                    frm = frmHoliday
                    Return frm
                Case CONST_MENU_PAYRLL_Salary
                    frm = frmHourlySalaryPosting
                    Return frm
                Case CONST_MENU_PAYRLL_Leave
                    frm = frmLeave
                    Return frm
                Case CONST_MENU_PAYRLL_Loan
                    frm = frmLoan
                    Return frm
                Case CONST_MENU_PAYRLL_Payment
                    frm = frmUpadEntry
                    Return frm
                Case CONST_MENU_PAYROLL_PAYRLL_HolidayRpt
                    frm = frmEmployeeSummary
                    Return frm
                Case CONST_MENU_PAYROLL_PaymentRpt
                    frm = frmEmployeeSummary
                    Return frm
                Case CONST_MENU_PAYROLL_AttendanceRpt
                    frm = frmEmployeeSummary
                    Return frm
                Case CONST_MENU_PAYROLL_SalaryRpt
                    frm = frmEmployeeSummary
                    Return frm
                Case CONST_MENU_PAYROLL_LoanRpt
                    frm = frmEmployeeSummary
                    Return frm
                Case CONST_MENU_PAYROLL_LeaveRpt
                    frm = frmEmployeeSummary
                    Return frm
                Case CONST_MENU_PAYRLL_Department
                    frm = frmDepartment
                    Return frm


                Case Else
                    Return Nothing
            End Select
        Catch ex As Exception
            Call MsgBox(ex.Message)
            Return Nothing
        End Try

    End Function

    Public Function setCostEncryptCharacter(ByVal dblValue As Double) As String
        Dim strValue As String
        Dim i As Byte
        Dim strEncryptValue As String = String.Empty
        Dim btyValue As Byte
        Dim oCostMethodEnt As New Entities.CostEncryptMethod
        Dim oCostMethodData As New Business.CostEncryptMethod

        Try
            oCostMethodEnt = oCostMethodData.SelectAllRecord()
            strValue = CStr(CInt(dblValue))

            ' Split the string into separate 
            Dim arrayLetters As Array = strValue.ToCharArray()

            'Show each digit in a popup
            For i = 0 To arrayLetters.Length - 1
                btyValue = arrayLetters(i).ToString
                Select Case btyValue
                    Case 0
                        strEncryptValue &= oCostMethodEnt.Num0
                    Case 1
                        strEncryptValue &= oCostMethodEnt.Num1
                    Case 2
                        strEncryptValue &= oCostMethodEnt.Num2
                    Case 3
                        strEncryptValue &= oCostMethodEnt.Num3
                    Case 4
                        strEncryptValue &= oCostMethodEnt.Num4
                    Case 5
                        strEncryptValue &= oCostMethodEnt.Num5
                    Case 6
                        strEncryptValue &= oCostMethodEnt.Num6
                    Case 7
                        strEncryptValue &= oCostMethodEnt.Num7
                    Case 8
                        strEncryptValue &= oCostMethodEnt.Num8
                    Case 9
                        strEncryptValue &= oCostMethodEnt.Num9
                End Select

            Next

            Return strEncryptValue

        Catch ex As Exception
            Call MsgBox(ex.Message)
            Return Nothing
        End Try
    End Function


    Public Function PadR(ByVal passString As String, ByVal PassLen As Integer, Optional ByVal passPadChar As Object = "") As String

        Dim strPadString As String
        Dim RetVal As String
        Try
            If passPadChar = "" Then
                passPadChar = " "
            Else
                passPadChar = CStr(passPadChar)
            End If

            If Len(passString) > PassLen Then
                RetVal = Mid(passString, 1, PassLen)
            Else

                strPadString = Space(PassLen - Len(passString))
                strPadString = Replace(strPadString, Space(1), passPadChar)
                RetVal = passString + strPadString
            End If


            PadR = RetVal
        Catch objEx As Exception
            Throw objEx
        End Try

    End Function

    Public Function PadL(ByVal passString As String, ByVal PassLen As Integer, Optional ByVal passPadChar As Object = "") As String

        Dim strPadString As String
        Dim RetVal As String
        Try
            If passPadChar = "" Then
                passPadChar = " "
            Else
                passPadChar = CStr(passPadChar)
            End If

            If Len(passString) > PassLen Then
                RetVal = Mid(passString, 1, PassLen)
            Else
                strPadString = Space(PassLen - Len(passString))
                strPadString = Replace(strPadString, Space(1), passPadChar)
                RetVal = strPadString + passString
            End If

            PadL = RetVal
        Catch objEx As Exception
            Throw objEx
        End Try

    End Function

    Public Function PadC(ByVal passString As String, ByVal PassLen As Integer, Optional ByVal passPadChar As Object = "") As String

        Dim strPadString As String
        Dim RetVal As String
        Dim intPadLen As Integer
        Try
            If passPadChar = "" Then
                passPadChar = " "
            Else
                passPadChar = CStr(passPadChar)
            End If

            If Len(passString) > PassLen Then
                RetVal = Mid(passString, 1, PassLen)
            Else
                strPadString = Space(PassLen - Len(passString))
                strPadString = Replace(strPadString, Space(1), passPadChar)
                intPadLen = (PassLen - Len(passString))
                RetVal = Mid(strPadString, 1, Int(intPadLen / 2)) + passString + Mid(strPadString, 1, Int(intPadLen / 2))
            End If

            PadC = RetVal
        Catch objEx As Exception
            Throw objEx
        End Try

    End Function

End Class



