Option Explicit On

Public Module Constants

    Public Const CONST_REPORTTYPE_DETAIL As Byte = 0
    Public Const CONST_REPORTTYPE_SUMMARY As Byte = 1

#Region " ENUM "

    Public Enum ProcedureName As Integer
        SalesBill = 1
    End Enum
    Public Const CONST_SMS_VIA_SIM As Byte = 0
    Public Const CONST_SMS_VIA_INTERNET As Byte = 1

    Public Enum UDFEntryTemplate As Byte
        Purchase = 1
        RetailSales = 2
        WhoeSales = 3
    End Enum

    Public Enum AccountGroup As Integer
        Assets = 1
        Liability = 2
        Income = 3
        Expenses = 4
        Current_Assets = 5
        Bank_Accounts = 6
        Bank_OD_Ac = 8
        Bank_OCC_Ac = 9
        Branch_Divisions = 10
        Capital_Account = 11
        Cash_In_Hand = 12
        Current_Liability = 13
        Deposits_Asset = 14
        Direct_Expenses = 15
        Direct_Income = 16
        Duties_Taxes = 17
        Fixed_Assets = 18
        Indirect_Expenses = 19
        Indirect_Income = 20
        Investments = 21
        Loans_Advances_Asset = 22
        Loans_Liability = 23
        Misc_Expenses_Asset = 24
        Provisions = 25
        Purchase_Accounts = 26
        Reservs_Surplus = 27
        Sales_Accounts = 28
        Secured_Loans = 29
        Stock_In_Hand = 30
        Sundry_Creditors = 31
        Sundry_Debtors = 32
        Suspense_Ac = 33
        Unsecured_Loans = 34
    End Enum
    Public Enum ProductionItemStatus As Byte
        Pending = 0
        Returned = 1
        Used = 2
    End Enum

    Public Enum CouponPaymentType As Byte
        Cash = 0
        Credit = 1
        Free = 2
    End Enum

    Public Enum DashBoard As Integer
        AccountBalance = 1
        DailySales = 2
        TopSales = 3
        TopPurchase = 4
        StockSearch = 5
    End Enum

    Public Enum AccountType As Byte
        Customer = 1
        Supplier = 2
        GeneralAccount = 3
        Cash = 4
        Bank = 5
        SalesMan = 6
        Agent = 7
        Employee = 8
        Worker = 9
    End Enum

    Public Enum frmMode As Integer
        Add = 1
        Edit = 2
        Search = 3
        View = 4
    End Enum

    Public Enum WholeSalesItemSearchBy As Byte
        None = 0
        Barcode = 1
        ItemNme = 2
        DesignNo = 3
        LotNo = 4
    End Enum

    Public Enum SalaryType As Byte
        Monthly = 0
        Daily = 1
        Hourly = 2
        Other = 3
    End Enum
#End Region

#Region " Print Mode "
    Public Const CONST_PRINT_MODE_DOS As Byte = 0
    Public Const CONST_PRINT_MODE_WINDOWS As Byte = 1
#End Region

#Region " Receipt Payment Mode "
    Public Const CONST_RECEIPT_PAYMENT_MODE_ON_ACCOUNT As Byte = 0
    Public Const CONST_RECEIPT_PAYMENT_MODE_BILLTOBILL As Byte = 1
#End Region
    

#Region " Constant Menu ID "

    Public CONST_MENU_ADMIN As Integer = 1
    Public CONST_MENU_ORGANIZATION As Integer = 2
    Public CONST_MENU_COMPANY As Integer = 3
    Public CONST_MENU_EMPLOYEE As Integer = 4
    Public CONST_MENU_MISCELLANEOUS As Integer = 5
    Public CONST_MENU_COUNTRY As Integer = 6
    Public CONST_MENU_STATE As Integer = 7
    Public CONST_MENU_CITY As Integer = 8
    Public CONST_MENU_SETUP As Integer = 9
    Public CONST_MENU_VOUCHERTYPE As Integer = 10
    Public CONST_MENU_TAXSETUP As Integer = 11
    Public CONST_MENU_ACCOUNTSETUP As Integer = 12
    Public CONST_MENU_PARAMETERSETUP As Integer = 13
    Public CONST_MENU_CHANGEPASSWORD As Integer = 14
    Public CONST_MENU_LOGOFF As Integer = 15
    Public CONST_MENU_EXIT As Integer = 16

    Public CONST_MENU_BUSINESSMANAGEMENT As Integer = 17
    Public CONST_MENU_MASTER_BUSINESSMANAGEMENT As Integer = 18
    Public CONST_MENU_CUSTOMERGROUP As Integer = 19
    Public CONST_MENU_CUSTOMER As Integer = 20
    Public CONST_MENU_SUPPLIERGROUP As Integer = 21
    Public CONST_MENU_SUPPLIER As Integer = 22
    Public CONST_MENU_SALESMAN As Integer = 23
    Public CONST_MENU_AGENT As Integer = 24
    Public CONST_MENU_TRANSPORT As Integer = 25
    Public CONST_MENU_STOCK As Integer = 26
    Public CONST_MENU_MESUREMENT As Integer = 27
    Public CONST_MENU_BRAND As Integer = 28
    Public CONST_MENU_DEPARTMENT As Integer = 29
    Public CONST_MENU_STYLE As Integer = 30
    Public CONST_MENU_PATTERN As Integer = 31
    Public CONST_MENU_SIZE As Integer = 32
    Public CONST_MENU_COLOR As Integer = 33
    Public CONST_MENU_ITEMCATEGORY As Integer = 34
    Public CONST_MENU_ITEM As Integer = 35
    Public CONST_MENU_ITEMNOTES As Integer = 36
    Public CONST_MENU_TRANSACTION_BUSINESSMANAGEMENT As Integer = 37
    Public CONST_MENU_OPENINGSTOCK As Integer = 38
    Public CONST_MENU_PURCHASE As Integer = 39
    Public CONST_MENU_SALES As Integer = 40
    Public CONST_MENU_PURCHASERETURN As Integer = 41
    Public CONST_MENU_SALESRETURN As Integer = 42
    Public CONST_MENU_INQUIRY_BUSINESSMANAGEMENT As Integer = 43
    Public CONST_MENU_REGISTER_BUSINESSMANAGEMENT As Integer = 44
    Public CONST_MENU_PURCHASE_REGISTER As Integer = 45
    Public CONST_MENU_SALES_REGISTER As Integer = 46
    Public CONST_MENU_PURCHASE_RETURN_REGISTER As Integer = 47
    Public CONST_MENU_SALES_RETURN_REGISTER As Integer = 48
    Public CONST_MENU_REPORTS_BUSINESSMANAGEMENT As Integer = 49

    Public CONST_MENU_SUPPLIERGROUPWISE_PURCHASE As Integer = 50
    Public CONST_MENU_SUPPLIERWISE_PURCHASE As Integer = 51
    Public CONST_MENU_CUSTOMERGROUPWISE_SALES As Integer = 52
    Public CONST_MENU_CUSTOMERWISE_SALES As Integer = 53
    Public CONST_MENU_ITEMWISE_PURCHASE As Integer = 54
    Public CONST_MENU_ITEMWISE_SALES As Integer = 55
    Public CONST_MENU_DEPARTMENTWISE_SALES As Integer = 56
    Public CONST_MENU_BRANDWISE_SALES As Integer = 57
    Public CONST_MENU_SALESMANWISE_SALES As Integer = 58
    Public CONST_MENU_AGENTWISE_PURCHASE As Integer = 59
    Public CONST_MENU_STOCK_ANALYSIS_REPORTS As Integer = 60
    Public CONST_MENU_MIS As Integer = 61
    Public CONST_MENU_VATREPORT As Integer = 62
    Public CONST_MENU_ADDVATREPORT As Integer = 63

    Public CONST_MENU_GENERALLEDGER As Integer = 64
    Public CONST_MENU_MASTER_GENERALLEDGER As Integer = 65
    Public CONST_MENU_BALANCESHEETGROUP As Integer = 66
    Public CONST_MENU_GENERALACCOUNT As Integer = 67
    Public CONST_MENU_BANK As Integer = 68
    Public CONST_MENU_CASH As Integer = 69
    Public CONST_MENU_RECEIPTBOOKISSUE As Integer = 70

    Public CONST_MENU_TRANSACTION_GENERALLEDGER As Integer = 71
    Public CONST_MENU_OPENINGBALANCE As Integer = 72
    Public CONST_MENU_BANK_TRANSACTIONS As Integer = 73
    Public CONST_MENU_BANK_RECEIPT As Integer = 74
    Public CONST_MENU_BANK_PAYMENT As Integer = 75
    Public CONST_MENU_BANK_RECONSILE As Integer = 76

    Public CONST_MENU_CASH_TRANSACTIONS As Integer = 77
    Public CONST_MENU_CASH_RECEIPT As Integer = 78
    Public CONST_MENU_CASH_PAYMENT As Integer = 79
    'Public CONST_MENU_JOURNAL_VOUCHER As Integer = 80
    Public CONST_MENU_CREDIT_NOTE As Integer = 81
    Public CONST_MENU_DEBIT_NOTE As Integer = 82
    Public CONST_MENU_DOCUMENT_ALLOCATION As Integer = 83
    Public CONST_MENU_GENERAL_EXPENCE As Integer = 84

    Public CONST_MENU_INQUIRY_GENERALLEDGER As Integer = 85
    Public CONST_MENU_INQUIRY_ACCOUNT_INQUIRY As Integer = 86

    Public CONST_MENU_REGISTER_GENERALLEDGER As Integer = 87
    Public CONST_MENU_OPENING_BALANCE_REGISTER As Integer = 88
    Public CONST_MENU_BANK_RECEIPT_REGISTER As Integer = 89
    Public CONST_MENU_BANK_PAYMENT_REGISTER As Integer = 90

    Public CONST_MENU_CASH_RECEIPT_REGISTER As Integer = 91
    Public CONST_MENU_CASH_PAYMENT_REGISTER As Integer = 92

    Public CONST_MENU_CREDIT_NOTE_REGISTER As Integer = 93
    Public CONST_MENU_DEBIT_NOTE_REGISTER As Integer = 94
    Public CONST_MENU_JV_REGISTER As Integer = 95

    Public CONST_MENU_REPORTS_GENERALLEDGER As Integer = 96

    Public CONST_MENU_ACCOUNTSTATEMENT As Integer = 97
    Public CONST_MENU_PARTYLEDGER_SUMMARY As Integer = 98
    Public CONST_MENU_TRIAL_BALANCE As Integer = 99
    Public CONST_MENU_PROFIT_LOSS As Integer = 100
    Public CONST_MENU_BALANCE_SHEET As Integer = 101
    Public CONST_MENU_OUTSTANDING As Integer = 102
    Public CONST_MENU_OUTSTANDING_CITYWISE_CUSTOMERWISE As Integer = 103
    Public CONST_MENU_BILLWISE As Integer = 104

    'UTITLITY
    Public CONST_MENU_UTILITY As Integer = 105
    Public CONST_MENU_UTILITY_BARCODEPRINT As Integer = 106
    Public CONST_MENU_UTILITY_CHEQUEPRINT As Integer = 107
    Public CONST_MENU_UTILITY_ENVELOPEPRINT As Integer = 108
    Public CONST_MENU_UTILITY_YEARENDPROCESS As Integer = 109
    Public CONST_MENU_UTILITY_COMPLAINTBOOK As Integer = 110
    Public CONST_MENU_UTILITY_REMINDER As Integer = 111
    Public CONST_MENU_UTILITY_MASSDISCOUNT As Integer = 112

    Public CONST_MENU_UTILITY_BACKUP_DATABASE As Integer = 113
    'ABOUT US
    Public CONST_MENU_ABOUTUS As Integer = 114
    Public CONST_MENU_CONTACTUS As Integer = 115
    Public CONST_MENU_STOCK_ANALYSIS_REPORT As Integer = 116
    Public CONST_MENU_SETUP_COST_ENCRYPT_METHOD As Integer = 117

    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_PURCHASE_ANALYSIS As Integer = 118
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_SALES_ANALYSIS As Integer = 119

    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_ITEMCATEGORYWISE_PURCHASE As Integer = 120
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_ITEMWISE_PURCHASE As Integer = 121
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_AGENTWISE_PURCHASE As Integer = 122

    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_CUSTOMERWISE_SALES As Integer = 123
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_ITEMCATEGORYWISE_SALES As Integer = 124
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_ITEMWISE_SALES As Integer = 125
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_SUPPLIERWISE_SALES As Integer = 126

    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_FAST_MOVING_ITEMS As Integer = 127
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_SLOW_MOVING_ITEMS As Integer = 128

    Public CONST_MENU_BUSINESS_MANAGEMENT_INQUIRY_END_OF_DAY As Integer = 129
    Public CONST_MENU_UTILITY_ADDRESS_LABEL_PRINT As Integer = 130

    Public CONST_MENU_BUSINESS_MANAGEMENT_MIS_PURCHASEWISEVAT As Integer = 131
    Public CONST_MENU_BUSINESS_MANAGEMENT_MIS_SALESWISEVAT As Integer = 132

    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_SALESMANWISE_SALES As Integer = 133
    Public CONST_MENU_UTILITY_TICKET_ISSUE As Integer = 134

    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_PROFIT_ANALYSIS As Integer = 135
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_PROFIT_ANALYSIS_BILLWISE_PROFIT As Integer = 136
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_STOCK_SUPPLIERWISE_ITEMCATEGORYWISE_STOCK As Integer = 137

    Public CONST_MENU_UTILITY_SLIDESHOW As Integer = 138
    Public CONST_MENU_UTILITY_SLIDESHOW_ADD_ITEM As Integer = 139
    Public CONST_MENU_UTILITY_SLIDESHOW_SHOW As Integer = 140

    Public CONST_MENU_BUSINESS_MANAGEMENT_INQUIRY_SALES As Integer = 141
    Public CONST_MENU_BUSINESS_MANAGEMENT_REG_DELIVERYDATE As Integer = 142
    Public CONST_MENU_SMS As Integer = 143
    Public CONST_MENU_SMS_SETTING As Integer = 144
    Public CONST_MENU_SMS_CUSTOMIZED_SMS As Integer = 145

    Public CONST_MENU_BUSINESS_TRANSACTION_WHOLESALES As Integer = 146
    Public CONST_MENU_BUSINESS_TRANSACTION_ESTIMATE As Integer = 147
    Public CONST_MENU_BUSINESS_REPORT_STOCK_ASONDATE_STOCKLEDGER As Integer = 148

    Public CONST_MENU_SMS_OUTSTANDING_SMS As Integer = 149
    Public CONST_MENU_BUSINESS_MANAGEMENT_INQUIRY_STOCK As Integer = 150
    Public CONST_MENU_GENERAL_LEDGER_REP_DAILYACTIVITYSTATEMENT As Integer = 151

    Public CONST_MENU_ABOUTUS_CHECK_FOR_UPDATES As Integer = 152

    Public CONST_MENU_UTILITY_STOCK As Integer = 153
    Public CONST_MENU_UTILITY_STOCK_BULKSTOCK_UPDATE As Integer = 154
    Public CONST_MENU_UTILITY_STOCK_SET_ITEM_IMAGE As Integer = 155

    Public CONST_MENU_BUSINESS_TRANSACTION_PURCHASEORDERWITHSALES As Integer = 156
    Public CONST_MENU_BUSINESS_TRANSACTION_PURCHASEORDERAUTHRIZED As Integer = 157

    Public CONST_MENU_BUSINESS_REP_SALES_MONTHWISE_SALES As Integer = 158
    'Dash Board
    Public CONST_MENU_DASHBOARD As Integer = 159

    Public CONST_MENU_BUSINESS_REP_SALES_MONTHWISE_PURCHASE As Integer = 160
    Public CONST_MENU_DASHBOARD_SHOW_DASHBOARD As Integer = 161
    Public CONST_MENU_BUSINESS_REP_MIS_PURCHASE_CST As Integer = 162
    Public CONST_MENU_BUSINESS_TRANSACTION_OPENINGSTOCKENTRY As Integer = 163

    Public CONST_MENU_GL_TRANSACTION_INCOMEENTRY As Integer = 164
    Public CONST_MENU_GL_REP_CUSTOMERBILL_SUMMARY As Integer = 165

    Public CONST_MENU_GL_TRANSACTION_JOURNALVOUCHER As Integer = 166
    Public CONST_MENU_BUSINESS_REP_PROFITANALYSIS_SUPPLIERWISEPROFIT As Integer = 167

    Public CONST_MENU_UTILITY_MANUAL_LABEL_PRINT As Integer = 168

    Public CONST_MENU_BHUSINESS_REP_STOCK_SUPPLIERWISE_ITEMCATEGORYWISE As Integer = 169
    Public CONST_MENU_BHUSINESS_REP_STOCK_LOW_STOCK As Integer = 170


    'PRODUCTION MENU
    Public CONST_MENU_PRODUCTION As Integer = 171

    Public CONST_MENU_PRODUCTION_MASTER As Integer = 172
    Public CONST_MENU_PRODUCTION_TRANSACTION As Integer = 173
    Public CONST_MENU_PRODUCTION_INQUIRY As Integer = 174
    Public CONST_MENU_PRODUCTION_REGISTERS As Integer = 175
    Public CONST_MENU_PRODUCTION_REPORTS As Integer = 176

    Public CONST_MENU_PRODUCTION_MASTER_WORKER As Integer = 177
    Public CONST_MENU_PRODUCTION_MASTER_PROCESS As Integer = 178
    Public CONST_MENU_PRODUCTION_MASTER_LOTNO As Integer = 179

    Public CONST_MENU_PRODUCTION_TRANSACTION_JOBWORK As Integer = 180

    Public CONST_MENU_PRODUCTION_TRANSACTION_JOBWORK_ISSUE As Integer = 181
    Public CONST_MENU_PRODUCTION_TRANSACTION_JOBWORK_RECEIVED As Integer = 182

    Public CONST_MENU_PRODUCTION_INQUIRY_PROCESSWISE_PENDING As Integer = 183
    Public CONST_MENU_PRODUCTION_INQUIRY_WORKERWISE_PENDING As Integer = 184

    Public CONST_MENU_BUSINESS_REP_OUTSTANDING_ANALYSIS As Integer = 185
    Public CONST_MENU_BUSINESS_REP_OUTSTANDING_CUSTOMERWISE As Integer = 186

    Public CONST_MENU_BUSINESS_MASTER_STOCK_ITEM_CREATION_UTILITY As Integer = 187

    Public CONST_MENU_BUSINESS_MIS_FORM201B As Integer = 188
    Public CONST_MENU_BUSINESS_MASTER_STOCK_DESIGNNO As Integer = 189

    Public CONST_MENU_PAYROLL As Integer = 190

    Public CONST_MENU_PAYROLL_MASTERS As Integer = 191
    Public CONST_MENU_PAYROLL_TRANSACTIONS As Integer = 192
    Public CONST_MENU_PAYROLL_INQUIRY As Integer = 193
    Public CONST_MENU_PAYROLL_REGISTERS As Integer = 194
    Public CONST_MENU_PAYROLL_REPORTS As Integer = 195

    Public CONST_MENU_PAYROLL_TRANSACTIONS_DAILY_ATTENDANCE_ENTRY As Integer = 196

    Public CONST_MENU_UTILITY_SLIDE_MULTIIMAGE_SHOW As Integer = 197

    Public CONST_MENU_BUSINESS_REP_STOCK_ITEMCATEGORYWISE As Integer = 198
    Public CONST_MENU_BUSINESS_REP_STOCK_DEPARTMENTWISE As Integer = 199
    Public CONST_MENU_BUSINESS_REP_STOCK_BRANDWISE As Integer = 200
    Public CONST_MENU_BUSINESS_REP_STOCK_STYLEWISE As Integer = 201
    Public CONST_MENU_BUSINESS_REP_STOCK_PATTERNWISE As Integer = 202

    Public CONST_MENU_PAYROLL_REGISTERS_DATEWISE_ATTANDANCE As Integer = 203
    Public CONST_MENU_BUSINESS_REP_SALES_CUSTOMER_BILL_PRINT As Integer = 204

    Public CONST_MENU_PAYRLL_TRANSACTION_SALARY_POSTING_HOURLY As Integer = 205

    Public CONST_MENU_UTILITY_IMPORT As Integer = 206
    Public CONST_MENU_UTILITY_IMPORT_MASTERS As Integer = 207

    Public CONST_MENU_BUSINESS_TRANSACTION_ITEMMERGE As Integer = 208
    Public CONST_MENU_BUSINESS_INQUIRY_SALES_UTILITY As Integer = 209

    Public CONST_MENU_SMS_BIRTHDAY_SMS As Integer = 210
    Public CONST_MENU_GL_INQUIRY_GROUPWISE_LEDGER As Integer = 211

    Public CONST_MENU_GL_REPORT_CASH_BOOK As Integer = 212
    Public CONST_MENU_GL_REPORT_BANK_BOOK As Integer = 213

    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_OUTSTANDING_AGENTWISECUSTOMERWISE As Integer = 214
    Public CONST_MENU_GL_REPORT_CASHBANKBOOK As Integer = 215

    Public CONST_MENU_BUSINESS_MANAGEMENT_REG_OPENINGSTOCK_REGISTER As Integer = 216
    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_SALES_SALES_ANALYSIS As Integer = 217

    Public CONST_MENU_PRODUCTION_REG_JOB_ISSUE As Integer = 218
    Public CONST_MENU_PRODUCTION_REG_JOB_RECEIVED As Integer = 219

    Public CONST_MENU_BUSINESS_MANAGEMENT_INQUIRY_ITEMDELIVERY As Integer = 220

    Public CONST_MENU_PRODUCTION_TRANSACTION_JOB_ORDER As Integer = 221
    Public CONST_MENU_UTILITY_ADDRESSBOOK As Integer = 222

    Public CONST_MENU_SMS_IMPORT_DND_NUMBERS As Integer = 223

    Public CONST_MENU_BUSINESS_MANAGEMENT_MASTER_STOCKPOINT As Integer = 224

    Public CONST_MENU_BUSINESS_MANAGEMENT_REP_SALESMANWISE_TARGET As Integer = 225
    Public CONST_MENU_BUSINESS_MANAGEMENT_MASTER_MESUREMENT_TYPE As Integer = 226

    Public CONST_MENU_ABOUTUS_REMOTE_ASSISTANCE As Integer = 227
    Public CONST_MENU_ADMIN_MISC_DISTRICT As Integer = 228

    Public CONST_MENU_MAINTENANCE As Integer = 229
    Public CONST_MENU_MAINTENANCE_LEDGER_REBUILD As Integer = 230

    Public CONST_MENU_GL_REPORT_CASH_FLOW As Integer = 231


    Public CONST_MENU_MAINTAINANCE_VOUCHER_RENUMBERING As Integer = 232

    Public CONST_MENU_CRM As Integer = 234

    Public CONST_MENU_CRM_MASTER As Integer = 235
    Public CONST_MENU_CRM_TRANSACTIONS As Integer = 236
    Public CONST_MENU_CRM_INQUIRY As Integer = 237
    Public CONST_MENU_CRM_REGISTER As Integer = 238
    Public CONST_MENU_CRM_REPORTS As Integer = 239

    Public CONST_MENU_CRM_MASTER_CREATECOUPON As Integer = 240
    Public CONST_MENU_CRM_TRANSACTIONS_COUPONISSUE As Integer = 241

    Public CONST_MENU_CRM_MASTER_UDF As Integer = 242
    Public CONST_MENU_CRM_MASTER_FIELDS As Integer = 243
    Public CONST_MENU_CRM_MASTER_TEMPLATE As Integer = 244

    Public CONST_MENU_BUSINESS_MANAGEMENT_REPORTS_CUSTOMERWISE_ITEM_MOVEMENT As Integer = 245
    Public CONST_MENU_GL_TRANSACTION_CASH_ENTRY As Integer = 246


    'PAYROLL CHANDRESH
    Public CONST_MENU_PAYRLL_Department As Integer = 248
    Public CONST_MENU_PAYRLL_Designation As Integer = 249
    Public CONST_MENU_PAYRLL_Employee As Integer = 250
    Public CONST_MENU_PAYRLL_Shift As Integer = 251
    Public CONST_MENU_PAYRLL_Holiday As Integer = 252
    Public CONST_MENU_PAYRLL_Salary As Integer = 253
    Public CONST_MENU_PAYRLL_Leave As Integer = 254
    Public CONST_MENU_PAYRLL_Loan As Integer = 255
    Public CONST_MENU_PAYRLL_Payment As Integer = 256
    Public CONST_MENU_PAYROLL_PAYRLL_HolidayRpt As Integer = 258
    Public CONST_MENU_PAYROLL_PaymentRpt As Integer = 259
    Public CONST_MENU_PAYROLL_AttendanceRpt As Integer = 260
    Public CONST_MENU_PAYROLL_SalaryRpt As Integer = 261
    Public CONST_MENU_PAYROLL_LoanRpt As Integer = 262
    Public CONST_MENU_PAYROLL_LeaveRpt As Integer = 263


#End Region

#Region " Bank Receipt Payment Type "
    Public Enum BankReceiptPaymentType As Byte
        Cash = 0
        Cheque = 1
        DD = 2
        NEFT = 3
        RTGS = 4
        Card = 5
    End Enum
#End Region

#Region " Yes / No "
    Public Const CONST_YES As Byte = 1
    Public Const CONST_NO As Byte = 0
#End Region

#Region " BarCode Style "
    Public Const CONST_BARCODESTYLE_SAME As Byte = 0
    Public Const CONST_BARCODESTYLE_UNIQUE As Byte = 1
#End Region
#Region " JOB Status "
    Public Const CONST_STATUS_PENDING As Byte = 0
    Public Const CONST_STATUS_FINISH As Byte = 1
#End Region

#Region " Form Mode Style "
    Public Enum FormModeStyle
        [ADD]
        [EDIT]
    End Enum
#End Region

#Region " Detail Grid Row Status "
    Public Enum GridRowStatus As Byte
        Ideal = 0
        Add = 1
        Edit = 2
        Delete = 3
    End Enum
#End Region

#Region " Payment Mode "
    Public Enum PaymentMode
        PaymentMode_Cash = 1
        PaymentMode_CreditCard = 2
        PaymentMode_Debit = 3
        PaymentMode_PartialPayment = 4
    End Enum
#End Region

#Region " Cheque Status "

    Public Enum ChequeStatus
        UnIssued = 0
        Issued = 1
        Void = 2
    End Enum

#End Region

#Region " UOM "
    Public Enum UOM
        UOM_Pcs = 1
        UOM_Meter = 2
    End Enum
#End Region

#Region " Default Error Code and Description "
    Public Const AXS_DEFAULT_ERRORCODE As Integer = 0
    Public Const AXS_DEFAULT_ERRORDESC As String = ""
#End Region

#Region " Voucher Type "


    Public Const CONST_VOUCHERTYPE_MASTER_SUPPLIER As Integer = 1
    Public Const CONST_VOUCHERTYPE_MASTER_SALESMAN As Integer = 2
    Public Const CONST_VOUCHERTYPE_MASTER_WORKER As Integer = 3
    Public Const CONST_VOUCHERTYPE_MASTER_CUSTOMER As Integer = 4
    Public Const CONST_VOUCHERTYPE_MASTER_EMPLOYEE As Integer = 5

    Public Const CONST_VOUCHERTYPE_OPENINGBALANCE_ILLEGAL As Integer = 99
    Public Const CONST_VOUCHERTYPE_OPENINGBALANCE As Integer = 100

    Public Const CONST_VOUCHERTYPE_SALES_RETAIL As Integer = 101
    Public Const CONST_VOUCHERTYPE_SALES_TAX As Integer = 102
    Public Const CONST_VOUCHERTYPE_ESTIMATE As Integer = 103

    Public Const CONST_VOUCHERTYPE_WHOLESALES_RETAIL As Integer = 104
    Public Const CONST_VOUCHERTYPE_WHOLESALES_TAX As Integer = 105
    Public Const CONST_VOUCHERTYPE_WHOLESALES_OTHER As Integer = 106

    Public Const CONST_VOUCHERTYPE_QUOTATION As Integer = 107

    Public Const CONST_VOUCHERTYPE_SALES_RETAIL_OTHER As Integer = 108
    'Public Const CONST_VOUCHERTYPE_WHOLESALES_RETAIL_OTHER As Integer = 109

    Public Const CONST_VOUCHERTYPE_SALES_RETURN_CASH As Integer = 110
    Public Const CONST_VOUCHERTYPE_SALES_RETURN_CREDIT As Integer = 111

    Public Const CONST_VOUCHERTYPE_WHOLESALES_SEVICEINVOICE As Integer = 112

    Public Const CONST_VOUCHERTYPE_PURCHASE As Integer = 201
    Public Const CONST_VOUCHERTYPE_PURCHASE_ILLEGAL As Integer = 202

    Public Const CONST_VOUCHERTYPE_PURCHASE_RETURN As Integer = 203
    Public Const CONST_VOUCHERTYPE_PURCHASE_RETURN_ILLEGAL As Integer = 204
    Public Const CONST_VOUCHERTYPE_PURCHASE_ORDER_WITH_SALES As Integer = 205

    Public Const CONST_VOUCHERTYPE_BANK_RECEIPT As Integer = 301
    Public Const CONST_VOUCHERTYPE_BANK_PAYMENT As Integer = 302

    Public Const CONST_VOUCHERTYPE_CASH_RECEIPT As Integer = 401
    Public Const CONST_VOUCHERTYPE_CASH_PAYMENT As Integer = 402

    Public Const CONST_VOUCHERTYPE_CASH_RECEIPT_ILLEGAL As Integer = 403
    Public Const CONST_VOUCHERTYPE_CASH_PAYMENT_ILLEGAL As Integer = 404

    Public Const CONST_VOUCHERTYPE_KASAR_BADDEPTH_TRANSACTION As Integer = 999

    Public Const CONST_VOUCHERTYPE_EXPENCE_ENTRY_LEGAL As Integer = 405
    Public Const CONST_VOUCHERTYPE_EXPENCE_ENTRY_ILLEGAL As Integer = 406

    Public Const CONST_VOUCHERTYPE_CREDITNOTE_LEGAL As Integer = 407
    Public Const CONST_VOUCHERTYPE_CREDITNOTE_OTHER As Integer = 408
    Public Const CONST_VOUCHERTYPE_DEBITNOTE_LEGAL As Integer = 409
    Public Const CONST_VOUCHERTYPE_DEBITNOTE_OTHER As Integer = 410

    Public Const CONST_VOUCHERTYPE_INCOME_LEGAL As Integer = 411
    Public Const CONST_VOUCHERTYPE_INCOME_OTHER As Integer = 412

    Public Const CONST_VOUCHERTYPE_JV_LEGAL As Integer = 413
    Public Const CONST_VOUCHERTYPE_JV_OTHER As Integer = 414


    Public Const CONST_VOUCHERTYPE_JOB_ORDER_OUT As Integer = 501
    Public Const CONST_VOUCHERTYPE_JOB_ORDER_OUT_OTHER As Integer = 502
    Public Const CONST_VOUCHERTYPE_JOB_ORDER_IN As Integer = 503
    Public Const CONST_VOUCHERTYPE_JOB_ORDER_IN_OTHER As Integer = 504


    Public Const CONST_VOUCHERTYPE_JOB_ORDER As Integer = 505
    Public Const CONST_VOUCHERTYPE_JOB_ORDER_OTHER As Integer = 506

    'Payroll
    Public Const CONST_VOUCHERTYPE_PAYROLL_SALARY_POSTING As Integer = 601 
    'CRM
    Public Const CONST_VOUCHERTYPE_CRM_COUPONISSUE As Integer = 602
    'Payroll Loan
    Public Const CONST_VOUCHERTYPE_PAYROLL_Loan As Integer = 603
    'Payroll Advance Payment
    Public Const CONST_VOUCHERTYPE_PAYROLL_AdvancePayment As Integer = 604
    Public Const CONST_VOUCHERTYPE_PAYROLL_AdvancePayment_ILLEGAL As Integer = 605

#End Region

#Region "Account Setup Description Code"
    Public Enum AccountSetupDescCode
        PurchaseAccount = 1
        SalesAccount = 2
        PurchaseVATAccount = 3
        CashSalesAccount = 4
        CashPurchaseAccount = 5
        BadDebtsAccount = 6
        CardSalesAccount = 7
        PurchaseAddVATAccount = 8
        DiscountAccount = 9
        ExciseAccount = 10
        CessAccount = 11
        HigherCessAccount = 12
        CardChargesAccount = 13
        PurchaseCSTAccount = 14
        FreightAccount = 15
        SalaryAccount = 16
        ProductionAccount = 17
        SalesVATAccount = 18
        SalesAddVATAccount = 19
        SalesCSTAccount = 20
        CouponIssueAccount = 21
        CouponExpenseAccount = 22
        ServiceTaxAccount = 23
        LoanAccount = 24
    End Enum
#End Region

#Region " Pre Difined SMS "
    Public Enum SMSSettingFor
        Sales = 1
        SalesOwner = 2
        OutStanding = 3
        Customized = 4
        TrialDate = 5
        DeliveryDate = 6
        WholeSales = 7
        BirthDay = 8
        ItemDelivery = 9
    End Enum
#End Region

#Region " Tax Type "

    Public Enum TaxType
        VAT = 1
        ADDITIONAL_VAT = 2
        EXCISE_DUTY = 3
        SERVICE_TAX = 4
        EDUCATION_CESS = 5
        HIGHER_CESS = 6
        CST = 7
        FREIGHT = 8
        PROFITKEY = 9
    End Enum


#End Region

#Region " Transport Charnges "
    Public Const CONST_TRANSPORTCHARGES_TOPAY As Byte = 0
    Public Const CONST_TRANSPORTCHARGES_PAID As Byte = 1
#End Region

#Region " Debit Credit Constants "
    Public Const CONST_DEBIT As Byte = 0
    Public Const CONST_CREDIT As Byte = 1
#End Region

#Region " Sales Type "
    Public Const CONST_SALESTYPE_CASH As Byte = 0
    Public Const CONST_SALESTYPE_CREDIT As Byte = 1
    Public Const CONST_SALESTYPE_CARD As Byte = 2
#End Region

#Region " Commission Type "
    Public Const CONST_COMMISSION_ON_PROFIT As Byte = 0
    Public Const CONST_COMMISSION_ON_BILLAMOUNT As Byte = 1
#End Region

#Region " Entry Type "
    Public Const CONST_ENTRYTYPE_LEGAL As Byte = 0
    Public Const CONST_ENTRYTYPE_ILLEGAL As Byte = 1
#End Region

#Region " User Type "
    Public Const CONST_USERTYPE_ADMIN As Byte = 0
    Public Const CONST_USERTYPE_EMPLOYEE As Byte = 1
#End Region

#Region " Sales Bill Invoice Type "

    Public Const CONST_INVOICETYPE_RETAIL As Byte = 0
    Public Const CONST_INVOICETYPE_TAX As Byte = 1
    Public Const CONST_INVOICETYPE_SERVICE As Byte = 2
    Public Const CONST_INVOICETYPE_WithCForm As Byte = 3
    Public Const CONST_INVOICETYPE_WithoutCForm As Byte = 4


#End Region

#Region " Business Type "
    Public Const CONST_BUSINESSTYPE_RETAIL As Byte = 0
    Public Const CONST_BUSINESSTYPE_Including_TAX As Byte = 1
    Public Const CONST_BUSINESSTYPE_OTHER As Byte = 2
    Public Const CONST_BUSINESSTYPE_AGENT As Byte = 3
    Public Const CONST_BUSINESSTYPE_BARCODE As Byte = 4
    Public Const CONST_BUSINESSTYPE_GARMENT As Byte = 5 ' (MPM,DEEP) 
    Public Const CONST_BUSINESSTYPE_ICECREAM As Byte = 6
    Public Const CONST_BUSINESSTYPE_Local As Byte = 7
    Public Const CONST_BUSINESSTYPE_Fera As Byte = 8
#End Region

#Region " Tax Apply "
    Public Const CONST_WHOLESALES_TAX_INCLUDE As Byte = 0
    Public Const CONST_WHOLESALES_TAX_EXCLUDE As Byte = 1
#End Region


#Region " Payroll Report Para"
    Public Const CONST_PAYROLL_ATTENDANCE As Byte = 0
    Public Const CONST_PAYROLL_LEAVE As Byte = 1
    Public Const CONST_PAYROLL_LOAN As Byte = 2
    Public Const CONST_PAYROLL_ADVANCEPAYMENT As Byte = 3
    Public Const CONST_PAYROLL_SALARY As Byte = 4
#End Region

    Public Const CONST_RECORD_SEARCHTYPE_SMART As Byte = 0
    Public Const CONST_RECORD_SEARCHTYPE_STARTWITH As Byte = 1

#Region " Parameter Setup Code "
    Public Enum ParameterSetup
        DefaultCompanyCode = 1
        NoOfCompanies = 2
        ReportPath = 3
        PanelColor = 4
        DatabaseName = 5
        BackupPath = 6
        LicenceType = 7
        TotalUsage = 8
        LicenctTo = 9
        Version = 10
        DefaultEntryType = 11
        ShowZeroStock = 12
        LastUpdatedOn = 13
        CompanyWiseItemSell = 14
        DefaultBarCodeSize = 15
        ShowPrintPreview = 16
        SalesBillPrintMode = 17
        CustomerID = 18
        SMSEnable = 19
        PortName = 20
        AnalyticsActivated = 21
        StockImagePath = 22
        BusinessType = 23
        AskBackupOnExit = 24
        CheckReturnItemSold = 25
        ProductionEnable = 26
        DebtorsReceiptMode = 27
        CreditorsPaymentMode = 28
        ShowCompanyWiseMasters = 29
        WholesalesItemSearchBy = 30
        WholeSaleTaxInRate = 31
        Payroll = 32
        SensorDetection = 33
        CostRateInSalesBill = 34
        WholeSalesDefaultSalesType = 35
        ShowExchangeAmountPanel = 36
        CashDiscountOnWholeSaleBill = 37

        SMSVia = 38
        SMSWebURL = 39
        SMSWebUserID = 40
        SMSWebPassword = 41
        SMSWebSenderID = 42

        ShowRetailSalesLastBill = 43
        'ManageStockGroupWise = 44
        ManualConfigureRetailSales = 45
        ShowItemWiseSalesManInRetailSales = 46
        ActivateCompanyBarcode = 47
        SetItemWiseTaxInWholeSaleBill = 48
        CRMEnable = 49
        AutoSizeIncrementInPurchase = 50
        RecordSearchType = 51

        RetailSalesDefaultNotes = 52
        EmployeeImagePath = 53
    End Enum
#End Region

#Region " Constant For Licence Type "
    Public Const CONST_LICENCETYPE_DEMO As Byte = 0
    Public Const CONST_LICENCETYPE_FULL As Byte = 1
#End Region

#Region " Login On Off Constant "
    Public Const CONST_USER_LOGIN_ON As Byte = 1
    Public Const CONST_USER_LOGIN_OFF As Byte = 0
#End Region

#Region " BarCode Size "

    Public Enum BarCodeSize
        Stickers8 = 1
        Stickers12 = 2
        Stickers16 = 3
        Stickers24 = 4
        Stickers30 = 5
        Stickers40 = 6
        Stickers48 = 7
        Stickers65 = 8
        Stickers84 = 9

        Stickers1 = 10
        Stickers2 = 11
    End Enum


#End Region

End Module



