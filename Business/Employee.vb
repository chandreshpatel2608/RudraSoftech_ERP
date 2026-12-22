Imports Entities
Public Class Employee

    Inherits BaseBusinessComponent
    Implements IEmployee

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IEmployee.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstEmployee_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Employee) As DBError Implements IEmployee.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try 
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_MASTER, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmpCode", SqlDbType.TinyInt, ent.EmployeeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.VarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@HireDate", SqlDbType.DateTime, ent.HireDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DateOfBirth", SqlDbType.DateTime, ent.BirthDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Qualification", SqlDbType.VarChar, ent.Qualification, ParameterDirection.Input, 200)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.TinyInt, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DeptCode", SqlDbType.Int, ent.DeptCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignationCode", SqlDbType.Int, ent.DesignationCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Gender", SqlDbType.VarChar, ent.Gender, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@UploadedPic", SqlDbType.VarChar, ent.UploadPic, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@Address1", SqlDbType.VarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.VarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.VarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.VarChar, ent.MobileNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.VarChar, ent.PhoneNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@PaymentMode", SqlDbType.VarChar, ent.PaymentMode, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@Salary", SqlDbType.Decimal, ent.Salary, ParameterDirection.Input)
            objSQLDal.AddParameter("@Bank", SqlDbType.VarChar, ent.Bank, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@BankAccount", SqlDbType.VarChar, ent.BankAccount, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Email", SqlDbType.VarChar, ent.Email, ParameterDirection.Input, 100)
            objDBError = objSQLDal.ExecuteNonQuery("mstEmployee_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IEmployee.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstEmployee_ALL", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Employee Implements IEmployee.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.Employee
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstEmployee_Single", CommandType.StoredProcedure)   
            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .EmployeeCode = CInt(dtb.Rows(0).Item("EmployeeCode"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    If Not IsDBNull(dtb.Rows(0).Item("HireDate")) Then
                        .HireDate = CDate(dtb.Rows(0).Item("HireDate"))
                    End If
                    If Not IsDBNull(dtb.Rows(0).Item("DateOfBirth")) Then
                        .BirthDate = CDate(dtb.Rows(0).Item("DateOfBirth"))
                    End If
                    .Qualification = CStr(dtb.Rows(0).Item("Qualification"))
                    .CompanyCode = CDbl(dtb.Rows(0).Item("CompanyCode"))
                    .DeptCode = CInt(dtb.Rows(0).Item("DepartmentCode"))
                    .DesignationCode = CInt(dtb.Rows(0).Item("DesignationCode"))
                    .Gender = CStr(dtb.Rows(0).Item("Gender"))
                    If Not IsDBNull(dtb.Rows(0).Item("UploadPic")) Then
                        .UploadPic = dtb.Rows(0).Item("UploadPic")
                    End If
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .Email = CStr(dtb.Rows(0).Item("Email"))
                    .Bank = CStr(dtb.Rows(0).Item("Bank"))
                    .BankAccount = CStr(dtb.Rows(0).Item("BankAccount"))
                    .CityCode = CStr(dtb.Rows(0).Item("CityCode"))
                    .PaymentMode = CStr(dtb.Rows(0).Item("PaymentType"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode")) 
                    .Salary = CDbl(dtb.Rows(0).Item("Salary"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Employee) As DBError Implements IEmployee.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@Name", SqlDbType.VarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.VarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.VarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.VarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.VarChar, ent.PhoneNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.VarChar, ent.MobileNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Email", SqlDbType.VarChar, ent.Email, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@BirthDate", SqlDbType.DateTime, ent.BirthDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@HireDate", SqlDbType.DateTime, ent.HireDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmployeeCode", SqlDbType.Int, ent.EmployeeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Qualification", SqlDbType.VarChar, ent.Qualification, ParameterDirection.Input, 200)
            objSQLDal.AddParameter("@DeptCode", SqlDbType.Int, ent.DeptCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignationCode", SqlDbType.Int, ent.DesignationCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Gender", SqlDbType.VarChar, ent.Gender, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@UploadedPic", SqlDbType.VarChar, ent.UploadPic, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@PaymentMode", SqlDbType.VarChar, ent.PaymentMode, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@Bank", SqlDbType.VarChar, ent.Bank, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@BankAccount", SqlDbType.VarChar, ent.BankAccount, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objSQLDal.AddParameter("@Salary", SqlDbType.Decimal, ent.Salary, ParameterDirection.Input) 
            objDBError = objSQLDal.ExecuteNonQuery("mstEmployee_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IEmployee.SelectRecordForHelp

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstEmployee_Help", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateEmployeePhoto(ByVal ent As Entities.Employee) As DBError Implements IEmployee.UpdateEmployeePhoto

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError 
        Try 
            objSQLDal.AddParameter("@Photo", SqlDbType.VarChar, ent.UploadPic, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstEmployee_UpdatePhoto", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectMaxEmployeeID() As Integer Implements IEmployee.SelectMaxEmployeeID
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError 
        Try 
            objDBError = objSQLDal.ExecuteNonQuery("mstEmployee_GetMaxEmployeeID", CommandType.StoredProcedure, True)
            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
