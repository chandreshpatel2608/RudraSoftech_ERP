#Region " Imports "

Imports Business
Imports Entities
Imports System.IO
Imports System.Data.OleDb

#End Region

Public Class frmImportMasters
    Inherits frmParent
    Dim oCityData As New Business.City
    Dim oCityEnt As New Entities.City

    Dim oCustomerData As New Business.CustomerGroup
    Dim oCustomerEnt As New Entities.CustomerGroup

    Dim dtbCity As New DataTable
    Dim dtbCustomerGroup As New DataTable
    Dim myDataView As DataView

    Dim bolCityHelp As Boolean = False
    Dim bolCustomerGroup As Boolean = False

    Dim SupplierCode As String
    Dim SupplierCodePrefix As String
    Dim SupplierCodeSufix As String
    Dim SupplierCodeDigit As Byte
    Dim SupplierCodeFormat As String


#Region " Constants For Excel Columns "
    Private Const Const_Excel_Column_Name As Byte = 0
    Private Const Const_Excel_Column_MobileNo As Byte = 1
    Private Const Const_Excel_Column_Address1 As Byte = 2
    Private Const Const_Excel_Column_Address2 As Byte = 3
    Private Const Const_Excel_Column_City As Byte = 4
    Private Const Const_Excel_Column_PinCode As Byte = 5
    Private Const Const_Excel_Column_PhoneNo As Byte = 6
    Private Const Const_Excel_Column_EmailID As Byte = 7
    Private Const Const_Excel_Column_WebSite As Byte = 8
    Private Const Const_Excel_Column_BirthDate As Byte = 9
    Private Const Const_Excel_Column_AnniversaryDate As Byte = 10

#End Region

#Region " Form Load Event "

    Private Sub frmImportMasters_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dtbCity = oCityData.SelectAllCityHelp()
        dtbCustomerGroup = oCustomerData.SelectAllRecord(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)
        txtCustomerGroup.Tag = 0
        txtCustomerGroup.Text = ""
        txtCity.Tag = 0
        txtCity.Text = ""

        myDataView = New DataView(dtbCity)
        cmbAccountType.SelectedIndex = AccountType.Customer
    End Sub

#End Region

#Region " Import Button Click "


    Private Sub btnImport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImport.Click

        Dim conn As OleDbConnection
        Dim dta As OleDbDataAdapter
        Dim dts As DataSet
        Dim excel As String
        Dim intColCount As Integer

        Try
            lblSuccesfullyImported.Text = ""
            lblFailImported.Text = ""

            Dim fi As New FileInfo(dlgOpenFile.FileName)
            Dim FileName As String = dlgOpenFile.FileName

            excel = fi.FullName
            conn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excel + ";Extended Properties=Excel 12.0;")
            dta = New OleDbDataAdapter("Select * From [Sheet1$]", conn)
            dts = New DataSet
            dta.Fill(dts, "[Sheet1$]")

            For Each column As DataColumn In dts.Tables(0).Columns
                dgPayrollData.Columns(intColCount).DataPropertyName = dts.Tables(0).Columns(intColCount).ToString
                intColCount += 1
            Next

            dgPayrollData.DataSource = dts.Tables(0)

            conn.Close()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Open Dialog Box "


    Private Sub btnOpenPath_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOpenPath.Click
        dlgOpenFile.Filter = "All Files (*.*)|*.*|Excel files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|XLS Files (*.xls)|*xls"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            txtFilePath.Text = dlgOpenFile.FileName
        Else
            txtFilePath.Text = dlgOpenFile.FileName
        End If
    End Sub

#End Region


#Region " TextBox Key Up Event "
    Private Sub txtCustomerGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomerGroup.TextChanged
        If txtCustomerGroup.Text <> "" Then

            bolCityHelp = False
            bolCustomerGroup = True

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbCustomerGroup

            SearchControl.HelpField = "CustomerGroupName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCustomerGroup.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "Customer Group Help"

        Else
            txtCustomerGroup.Tag = 0
        End If
    End Sub
    Private Sub txtCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCity.TextChanged
        If txtCity.Text <> "" Then

            bolCityHelp = True
            bolCustomerGroup = False

            pnlHelpGrid.Visible = True
            pnlHelpGrid.BringToFront()

            SearchControl.dtTable = dtbCity

            SearchControl.HelpField = "CityName"

            SearchControl.LoadDataTableData = True
            SearchControl.SearchGridNew.Columns(0).Visible = False

            SearchControl.txtSearch.Text = txtCity.Text
            SearchControl.txtSearch.Focus()
            lblHelpName.Text = "City Help"

        Else
            txtCity.Tag = 0
        End If
    End Sub



#End Region

#Region " Search Grid Click Event "

    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl.SearchGridNew_Click

        If bolCityHelp Then
            txtCity.Tag = r(0)
            txtCity.Text = r(1)

            btnImport.Focus()
        ElseIf bolCustomerGroup Then
            txtCustomerGroup.Tag = r(0)
            txtCustomerGroup.Text = r(1)
            btnOpenPath.Focus()
        End If

        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

#End Region

#Region " Help Close "
    Private Sub btnHelpClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHelpClose.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

        If bolCityHelp Then
            txtCity.Tag = 0
            txtCity.Text = ""

            txtCity.Focus()
        End If

        If bolCustomerGroup Then
            txtCustomerGroup.Tag = 0
            txtCustomerGroup.Text = ""
            txtCustomerGroup.Focus()
        End If

    End Sub

#End Region

#Region " Exit Button Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Data "
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim objDBError As New Business.DBError
        Try

        
            If MsgBox("Are You Sure To Save Data ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                If cmbAccountType.SelectedIndex = AccountType.Customer Then
                    Call SaveCustomerData()
                End If
                If cmbAccountType.SelectedIndex = AccountType.Cash Then ' Address Book
                    Call SaveAddressBookData()
                End If
                If cmbAccountType.SelectedIndex = AccountType.Supplier Then
                    Call SaveSupplierData()
                End If
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

    Private Sub cmbAccountType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbAccountType.SelectedIndexChanged
        Select Case cmbAccountType.SelectedIndex
            Case AccountType.Customer
                lblMasterType.Text = "Customer Data Import"
            Case AccountType.Supplier
                lblMasterType.Text = "Supplier Data Import"
        End Select
    End Sub

#Region " Save Customer Data "
    Private Sub SaveCustomerData()
        Dim oCustomerEnt As New Entities.Customer
        Dim oCustomerData As New Business.Customer
        Dim objDBError As New Business.DBError
        Dim f As Font = dgPayrollData.DefaultCellStyle.Font

        Dim intSuccessfullyImported As Integer
        Dim intFailImported As Integer
        Dim strCityName As String

        Try


            For intLoop As Integer = 0 To dgPayrollData.RowCount - 1

                With oCustomerEnt
                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_Address1, intLoop).Value) Then
                        .Address1 = CStr(dgPayrollData.Item(Const_Excel_Column_Address1, intLoop).Value)
                    Else
                        .Address1 = ""
                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_Address2, intLoop).Value) Then
                        .Address2 = CStr(dgPayrollData.Item(Const_Excel_Column_Address2, intLoop).Value)
                    Else
                        .Address2 = ""
                    End If

                    .AnniversaryDate = "1900-01-01"
                    .BirthDate = "1900-01-01"

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_City, intLoop).Value) Then
                        strCityName = CStr(dgPayrollData.Item(Const_Excel_Column_City, intLoop).Value)

                        myDataView.RowFilter = "CityName Like '%" & strCityName & "%'"
                        If myDataView.Count > 0 Then
                            .CityCode = myDataView.Item(0)("CityCode")
                        Else
                            .CityCode = 0
                            With oCityEnt
                                .Name = strCityName
                                .PinCode = ""
                                .StateCode = 0
                                .STDCode = ""
                            End With
                            objDBError = oCityData.InsertRecord(oCityEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then

                            Else
                                .CityCode = objDBError.ReturnCode
                                dtbCity = oCityData.SelectAllCityHelp()
                            End If
                        End If

                    Else
                        strCityName = ""
                        .CityCode = 0
                    End If

                    .CSTNo = ""
                    .CustomerGroupCode = txtCustomerGroup.Tag

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_EmailID, intLoop).Value) Then
                        .EmailID = CStr(dgPayrollData.Item(Const_Excel_Column_EmailID, intLoop).Value)
                    Else
                        .EmailID = ""
                    End If

                    .GSTNo = ""
                    .InterestRate = 0

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_MobileNo, intLoop).Value) Then
                        .MobileNo = CStr(dgPayrollData.Item(Const_Excel_Column_MobileNo, intLoop).Value)
                    Else
                        .MobileNo = ""
                    End If

                    .Name = StrConv(CStr(dgPayrollData.Item(Const_Excel_Column_Name, intLoop).Value), VbStrConv.ProperCase)
                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_PhoneNo, intLoop).Value) Then
                        .PhoneNo = CStr(dgPayrollData.Item(Const_Excel_Column_PhoneNo, intLoop).Value)
                    Else
                        .PhoneNo = ""
                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_PinCode, intLoop).Value) Then
                        .PinCode = CStr(dgPayrollData.Item(Const_Excel_Column_PinCode, intLoop).Value)
                    Else
                        .PinCode = ""
                    End If

                    .RefCustomerCode = 0

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_WebSite, intLoop).Value) Then
                        .WebSite = CStr(dgPayrollData.Item(Const_Excel_Column_WebSite, intLoop).Value)
                    Else
                        .WebSite = ""
                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_BirthDate, intLoop).Value) Then
                        If IsDate(dgPayrollData.Item(Const_Excel_Column_BirthDate, intLoop).Value) Then
                            .BirthDate = Format(CDate(dgPayrollData.Item(Const_Excel_Column_BirthDate, intLoop).Value), "yyyy-MM-dd")
                        Else
                            .BirthDate = "1900-01-01"
                        End If

                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_AnniversaryDate, intLoop).Value)  Then
                        If IsDate(dgPayrollData.Item(Const_Excel_Column_AnniversaryDate, intLoop).Value) Then
                            .AnniversaryDate = Format(CDate(dgPayrollData.Item(Const_Excel_Column_AnniversaryDate, intLoop).Value), "yyyy-MM-dd")
                        Else
                            .AnniversaryDate = "1900-01-01"
                        End If

                    End If


                    .PANNo = ""
                    .CreditDays = 0
                    .CreditLimit = 0
                    .ReceiptMode = CONST_RECEIPT_PAYMENT_MODE_ON_ACCOUNT
                    .CustomerID = CInt(oCustomerData.SelectMaxCustomerID(ObjInfoCtl.CompanyCode))
                    .ContactPerson = .Name
                    .CompanyCode = ObjInfoCtl.CompanyCode
                End With

                objDBError = oCustomerData.InsertRecord(oCustomerEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    dgPayrollData.Rows(intLoop).DefaultCellStyle.ForeColor = Drawing.Color.Red
                    intFailImported += 1
                Else
                    dgPayrollData.Rows(intLoop).DefaultCellStyle.ForeColor = Drawing.Color.Green
                    intSuccessfullyImported += 1
                End If

            Next

            lblSuccesfullyImported.Text = "Successfully Customer Data Imported : " & intSuccessfullyImported
            lblFailImported.Text = "Failed Customer Data Imported : " & intFailImported

            Call MsgBox("Data Imported Completed...!")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Save Address Book Data "
    Private Sub SaveAddressBookData()
        Dim oAddressBookEnt As New Entities.AddressBook
        Dim oAddressBookData As New Business.Addressbook
        Dim objDBError As New Business.DBError
        Dim f As Font = dgPayrollData.DefaultCellStyle.Font

        Dim intSuccessfullyImported As Integer
        Dim intFailImported As Integer

        Try


            For intLoop As Integer = 0 To dgPayrollData.RowCount - 1

                With oAddressBookEnt
                    .Address1 = ""
                    .Address2 = ""
                    .CityCode = txtCity.Tag
                    .EmailID = ""
                    .MobileNo = dgPayrollData.Item(1, intLoop).Value
                    .Name = StrConv(CStr(dgPayrollData.Item(0, intLoop).Value), VbStrConv.ProperCase)
                    .PhoneNo = ""
                    .PinCode = ""
                    .WebSite = ""
                End With

                objDBError = oAddressBookData.InsertRecord(oAddressBookEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    dgPayrollData.Rows(intLoop).DefaultCellStyle.ForeColor = Drawing.Color.Red
                    intFailImported += 1
                Else
                    dgPayrollData.Rows(intLoop).DefaultCellStyle.ForeColor = Drawing.Color.Green
                    intSuccessfullyImported += 1
                End If

            Next

            lblSuccesfullyImported.Text = "Successfully Data Imported : " & intSuccessfullyImported
            lblFailImported.Text = "Failed Data Imported : " & intFailImported

            Call MsgBox("Data Imported Completed...!")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Save Supplier Data "
    Private Sub SaveSupplierData()
        Dim oSupplierEnt As New Entities.Supplier
        Dim oSupplierData As New Business.Supplier
        Dim objDBError As New Business.DBError
        Dim f As Font = dgPayrollData.DefaultCellStyle.Font

        Dim intSuccessfullyImported As Integer
        Dim intFailImported As Integer
        Dim strCityName As String

        Try


            For intLoop As Integer = 0 To dgPayrollData.RowCount - 1

                With oSupplierEnt

                    Call GetMaxSupplierCode()

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_Address1, intLoop).Value) Then
                        .Address1 = CStr(dgPayrollData.Item(Const_Excel_Column_Address1, intLoop).Value)
                    Else
                        .Address1 = ""
                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_Address2, intLoop).Value) Then
                        .Address2 = CStr(dgPayrollData.Item(Const_Excel_Column_Address2, intLoop).Value)
                    Else
                        .Address2 = ""
                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_City, intLoop).Value) Then
                        strCityName = CStr(dgPayrollData.Item(Const_Excel_Column_City, intLoop).Value)

                        myDataView.RowFilter = "CityName Like '%" & strCityName & "%'"
                        If myDataView.Count > 0 Then
                            .CityCode = myDataView.Item(0)("CityCode")
                        Else
                            .CityCode = 0
                            With oCityEnt
                                .Name = strCityName
                                .PinCode = ""
                                .StateCode = 0
                                .STDCode = ""
                            End With
                            objDBError = oCityData.InsertRecord(oCityEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then

                            Else
                                .CityCode = objDBError.ReturnCode
                                dtbCity = oCityData.SelectAllCityHelp()
                            End If
                        End If

                    Else
                        strCityName = ""
                        .CityCode = ObjInfoCtl.CompanyCityCode
                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_MobileNo, intLoop).Value) Then
                        .MobileNo = CStr(dgPayrollData.Item(Const_Excel_Column_MobileNo, intLoop).Value)
                    Else
                        .MobileNo = ""
                    End If

                    .Name = StrConv(CStr(dgPayrollData.Item(Const_Excel_Column_Name, intLoop).Value), VbStrConv.ProperCase)
                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_PhoneNo, intLoop).Value) Then
                        .PhoneNo = CStr(dgPayrollData.Item(Const_Excel_Column_PhoneNo, intLoop).Value)
                    Else
                        .PhoneNo = ""
                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_PinCode, intLoop).Value) Then
                        .PinCode = CStr(dgPayrollData.Item(Const_Excel_Column_PinCode, intLoop).Value)
                    Else
                        .PinCode = ""
                    End If


                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_WebSite, intLoop).Value) Then
                        .WebSite = CStr(dgPayrollData.Item(Const_Excel_Column_WebSite, intLoop).Value)
                    Else
                        .WebSite = ""
                    End If

                    If Not IsDBNull(dgPayrollData.Item(Const_Excel_Column_EmailID, intLoop).Value) Then
                        .EmailID = CStr(dgPayrollData.Item(Const_Excel_Column_EmailID, intLoop).Value)
                    Else
                        .EmailID = ""
                    End If


                    .SupplierCodePrefix = ""
                    .SupplierCode = SupplierCode
                    .SupplierCodeSufix = ""



                    .AgentCode = 0
                    
                    .STNo = ""
                    .CSTNo = ""
                    .PANNo = ""

                    .BankAccountName = ""

                    
                    .STNoDate = "1900-01-01"
                    .CSTNoDate = "1900-01-01"
                    .PANNoDate = "1900-01-01"

                    .AccountNo = ""
                    .BankName = ""
                    .BankBranchName = ""
                    .IFSCCode = ""
                    .ContactPerson = ""

                    .DefaultMRPPercentage = 0
                    .PaymentMode = CONST_RECEIPT_PAYMENT_MODE_ON_ACCOUNT
                    .CompanyCode = ObjInfoCtl.CompanyCode

                End With

                objDBError = oSupplierData.InsertRecord(oSupplierEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    dgPayrollData.Rows(intLoop).DefaultCellStyle.ForeColor = Drawing.Color.Red
                    intFailImported += 1
                Else
                    dgPayrollData.Rows(intLoop).DefaultCellStyle.ForeColor = Drawing.Color.Green
                    intSuccessfullyImported += 1
                End If

            Next

            lblSuccesfullyImported.Text = "Successfully Supplier Data Imported : " & intSuccessfullyImported
            lblFailImported.Text = "Failed Supplier Data Imported : " & intFailImported

            Call MsgBox("Data Imported Completed...!")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub GetMaxSupplierCode()
        Dim intI As Byte
        Dim OVoucherEnt As New Entities.VoucherType
        Dim oVoucherData As New Business.VoucherType
        Dim oData As New Business.Supplier

        Try

            OVoucherEnt = oVoucherData.SelectSingleRecord(ObjInfoCtl.CompanyCode, CONST_VOUCHERTYPE_MASTER_SUPPLIER)

            If OVoucherEnt IsNot Nothing Then
                With OVoucherEnt
                    SupplierCodePrefix = .Prefix
                    SupplierCodeSufix = .Sufix
                    SupplierCodeDigit = .Digit
                    SupplierCodeFormat = "#"
                    For intI = 1 To SupplierCodeDigit
                        SupplierCodeFormat = SupplierCodeFormat & "0"
                    Next

                End With

                SupplierCode = Format(CInt(oData.SelectMaxSupplierCode()), SupplierCodeFormat)

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region


    
End Class