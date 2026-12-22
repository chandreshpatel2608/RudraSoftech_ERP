Imports Entities

Public Class Supplier
    Inherits BaseBusinessComponent
    Implements ISupplier


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ISupplier.DeleteRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("MSTSUPPLIER_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function InsertRecord(ByVal ent As Entities.Supplier) As DBError Implements ISupplier.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_MASTER, ParameterDirection.Input)


            objSQLDal.AddParameter("@SupplierCodePrefix", SqlDbType.NVarChar, ent.SupplierCodePrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@SupplierCode", SqlDbType.NVarChar, ent.SupplierCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@SupplierCodeSufix", SqlDbType.NVarChar, ent.SupplierCodeSufix, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountNo", SqlDbType.NVarChar, ent.AccountNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@BankName", SqlDbType.NVarChar, ent.BankName, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@BankBranchName", SqlDbType.NVarChar, ent.BankBranchName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@IFSCCode", SqlDbType.NVarChar, ent.IFSCCode, ParameterDirection.Input, 9)
            objSQLDal.AddParameter("@ContactPerson", SqlDbType.NVarChar, ent.ContactPerson, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@DefaultMRPPercentage", SqlDbType.Float, ent.DefaultMRPPercentage, ParameterDirection.Input)
            '
            objSQLDal.AddParameter("@STNo", SqlDbType.NVarChar, ent.STNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CSTNo", SqlDbType.NVarChar, ent.CSTNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@PANNo", SqlDbType.NVarChar, ent.PANNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@BankAccountName", SqlDbType.NVarChar, ent.BankAccountName, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@STNoDate", SqlDbType.DateTime, ent.STNoDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTNoDate", SqlDbType.DateTime, ent.CSTNoDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PANNoDate", SqlDbType.DateTime, ent.PANNoDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@PaymentMode", SqlDbType.TinyInt, ent.PaymentMode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDays", SqlDbType.TinyInt, ent.DueDays, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("MSTSUPPLIER_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ISupplier.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("MSTSUPPLIER_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Supplier Implements ISupplier.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.Supplier
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("MSTSUPPLIER_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .EmailID = CStr(dtb.Rows(0).Item("EmailID"))
                    .WebSite = CStr(dtb.Rows(0).Item("WebSite"))
                    .STNo = CStr(dtb.Rows(0).Item("STNo"))
                    .CSTNo = CStr(dtb.Rows(0).Item("CSTNo"))
                    .PANNo = CStr(dtb.Rows(0).Item("PANNo"))
                    .BankAccountName = CStr(dtb.Rows(0).Item("BankAccountName"))

                    .STNoDate = CDate(dtb.Rows(0).Item("STNoDate"))
                    .CSTNoDate = CDate(dtb.Rows(0).Item("CSTNoDate"))
                    .PANNoDate = CDate(dtb.Rows(0).Item("PANNoDate"))

                    .AgentCode = CInt(dtb.Rows(0).Item("AgentCode"))
                    .PaymentMode = CByte(dtb.Rows(0).Item("PaymentMode"))

                    .AccountNo = CStr(dtb.Rows(0).Item("AccountNo"))
                    .BankBranchName = CStr(dtb.Rows(0).Item("BankBranchName"))
                    .BankName = CStr(dtb.Rows(0).Item("BankName"))
                    .IFSCCode = CStr(dtb.Rows(0).Item("IFSCCode"))
                    .ContactPerson = CStr(dtb.Rows(0).Item("ContactPerson"))

                    .SupplierCodePrefix = CStr(dtb.Rows(0).Item("SupplierCodePrefix"))
                    .SupplierCode = CStr(dtb.Rows(0).Item("SupplierCode"))
                    .SupplierCodeSufix = CStr(dtb.Rows(0).Item("SupplierCodeSufix"))
                    .DefaultMRPPercentage = CDbl(dtb.Rows(0).Item("DefaultMRPPercentage"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DueDays = CByte(dtb.Rows(0).Item("DueDays"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Supplier) As DBError Implements ISupplier.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountNo", SqlDbType.NVarChar, ent.AccountNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@BankName", SqlDbType.NVarChar, ent.BankName, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@BankBranchName", SqlDbType.NVarChar, ent.BankBranchName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@IFSCCode", SqlDbType.NVarChar, ent.IFSCCode, ParameterDirection.Input, 9)
            objSQLDal.AddParameter("@ContactPerson", SqlDbType.NVarChar, ent.ContactPerson, ParameterDirection.Input, 100)


            objSQLDal.AddParameter("@DefaultMRPPercentage", SqlDbType.Float, ent.DefaultMRPPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@STNo", SqlDbType.NVarChar, ent.STNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CSTNo", SqlDbType.NVarChar, ent.CSTNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@PANNo", SqlDbType.NVarChar, ent.PANNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@BankAccountName", SqlDbType.NVarChar, ent.BankAccountName, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@STNoDate", SqlDbType.DateTime, ent.STNoDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTNoDate", SqlDbType.DateTime, ent.CSTNoDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PANNoDate", SqlDbType.DateTime, ent.PANNoDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PaymentMode", SqlDbType.TinyInt, ent.PaymentMode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDays", SqlDbType.TinyInt, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("MSTSUPPLIER_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ISupplier.SelectRecordForHelp

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstSupplier_Help", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectCityWiseSupplierForHelp(ByVal IntCityCode As Integer) As System.Data.DataTable Implements ISupplier.SelectCityWiseSupplierForHelp
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, IntCityCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstSupplierCityWise_Help", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxSupplierCode() As Integer Implements ISupplier.SelectMaxSupplierCode
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objDBError = objSQLDal.ExecuteNonQuery("mstSupplier_GetMaxCode", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function CheckNameExist(ByVal intCode As Integer, ByVal strName As String) As DBError Implements ISupplier.CheckNameExist

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, intCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, strName, ParameterDirection.Input, 100)

            objDBError = objSQLDal.ExecuteNonQuery("MSTSUPPLIER_CheckNameExist", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
