Imports Entities
Public Class Customer

    Inherits BaseBusinessComponent
    Implements ICustomer

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ICustomer.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("MSTCUSTOMER_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Customer) As DBError Implements ICustomer.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_MASTER, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CustomerGroupCode", SqlDbType.Int, ent.CustomerGroupCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@GSTNo", SqlDbType.NVarChar, ent.GSTNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CSTNo", SqlDbType.NVarChar, ent.CSTNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@RefCustomerCode", SqlDbType.Int, ent.RefCustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BirthDate", SqlDbType.DateTime, ent.BirthDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@AnniversaryDate", SqlDbType.DateTime, ent.AnniversaryDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerID", SqlDbType.Int, ent.CustomerID, ParameterDirection.Input)

            objSQLDal.AddParameter("@CreditLimit", SqlDbType.Float, ent.CreditLimit, ParameterDirection.Input)
            objSQLDal.AddParameter("@CreditDays", SqlDbType.Int, ent.CreditDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@PANNo", SqlDbType.NVarChar, ent.PANNo, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@ReceiptMode", SqlDbType.TinyInt, ent.ReceiptMode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ContactPerson", SqlDbType.NVarChar, ent.ContactPerson, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsDND", SqlDbType.TinyInt, ent.IsDebtor, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("MSTCUSTOMER_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ICustomer.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("MSTCUSTOMER_ALL", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Customer Implements ICustomer.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.Customer
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("MSTCUSTOMER_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .CustomerID = CInt(dtb.Rows(0).Item("CustomerID"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .CustomerGroupCode = CInt(dtb.Rows(0).Item("CustomerGroupCode"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .EmailID = CStr(dtb.Rows(0).Item("EmailID"))
                    .WebSite = CStr(dtb.Rows(0).Item("WebSite"))
                    .GSTNo = CStr(dtb.Rows(0).Item("GSTNo"))
                    .CSTNo = CStr(dtb.Rows(0).Item("CSTNo"))
                    .InterestRate = CDbl(dtb.Rows(0).Item("InterestRate"))
                    .RefCustomerCode = CInt(dtb.Rows(0).Item("RefCustomerCode"))

                    If Not IsDBNull(dtb.Rows(0).Item("Photo")) Then
                        .Photo = dtb.Rows(0).Item("Photo")
                    End If

                    If Not IsDBNull(dtb.Rows(0).Item("BirthDate")) Then
                        .BirthDate = CDate(dtb.Rows(0).Item("BirthDate"))
                    End If

                    If Not IsDBNull(dtb.Rows(0).Item("AnniversaryDate")) Then
                        .AnniversaryDate = CDate(dtb.Rows(0).Item("AnniversaryDate"))
                    End If

                    .CreditLimit = CDbl(dtb.Rows(0).Item("CreditLimit"))
                    .CreditDays = CInt(dtb.Rows(0).Item("CreditDays"))
                    .PANNo = CStr(dtb.Rows(0).Item("PANNo"))
                    .ReceiptMode = CByte(dtb.Rows(0).Item("ReceiptMode"))
                    .ContactPerson = CStr(dtb.Rows(0).Item("ContactPerson"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .AgentCode = CInt(dtb.Rows(0).Item("AgentCode"))
                    .IsDebtor = CByte(dtb.Rows(0).Item("IsDND"))
                End With
                Return ent
            End If

            Return Nothing
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal ent As Entities.Customer) As DBError Implements ICustomer.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CustomerGroupCode", SqlDbType.Int, ent.CustomerGroupCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@GSTNo", SqlDbType.NVarChar, ent.GSTNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CSTNo", SqlDbType.NVarChar, ent.CSTNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@RefCustomerCode", SqlDbType.Int, ent.RefCustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BirthDate", SqlDbType.DateTime, ent.BirthDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@AnniversaryDate", SqlDbType.DateTime, ent.AnniversaryDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CreditLimit", SqlDbType.Float, ent.CreditLimit, ParameterDirection.Input)
            objSQLDal.AddParameter("@CreditDays", SqlDbType.Int, ent.CreditDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@PANNo", SqlDbType.NVarChar, ent.PANNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ReceiptMode", SqlDbType.TinyInt, ent.ReceiptMode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ContactPerson", SqlDbType.NVarChar, ent.ContactPerson, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsDND", SqlDbType.TinyInt, ent.IsDebtor, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)  

            objDBError = objSQLDal.ExecuteNonQuery("MSTCUSTOMER_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ICustomer.SelectRecordForHelp

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstCustomer_Help", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectItemRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer, ByVal intPartyCodeCode As Integer) As System.Data.DataTable Implements ICustomer.SelectItemRecordForHelp

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PartyCode", SqlDbType.Int, intPartyCodeCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstCustomerItem_Help", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function UpdateCustomerPhoto(ByVal ent As Entities.Customer) As DBError Implements ICustomer.UpdateCustomerPhoto

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Photo", SqlDbType.Image, ent.Photo, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstCustomer_UpdatePhoto", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectMaxCustomerID(ByVal intCompanyCode As Integer) As Integer Implements ICustomer.SelectMaxCustomerID
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstCustomer_GetMaxCustomerID", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
