Imports Entities
Public Class Salary
    Inherits BaseBusinessComponent
    Implements ISalary 
    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ISalary.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try 
            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranSalary_Delete", CommandType.StoredProcedure, False)
            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Salary) As DBError Implements ISalary.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DepartmentCode", SqlDbType.Int, ent.DepartmentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmployeeCode", SqlDbType.Int, ent.EmployeeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input) 
            objSQLDal.AddParameter("@Present", SqlDbType.Int, ent.Present, ParameterDirection.Input)
            objSQLDal.AddParameter("@Salary", SqlDbType.Float, ent.Salary, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.Date, ent.DocDate, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@StartDate", SqlDbType.Date, ent.StartDate, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@EndDate", SqlDbType.Date, ent.EndDate, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Description", SqlDbType.VarChar, ent.Description, ParameterDirection.Input, 150) 
            objDBError = objSQLDal.ExecuteNonQuery("tranSalary_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ISalary.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranSalary_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Salary Implements ISalary.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Salary
        Dim objSQLDal As New SQLDAL 
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranSalary_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = Convert.ToInt32(dtb.Rows(0).Item("Code"))
                    .Description = CStr(dtb.Rows(0).Item("Description"))
                    .CompanyCode = Convert.ToInt32(dtb.Rows(0).Item("CompanyCode"))
                    .DepartmentCode = Convert.ToInt32(dtb.Rows(0).Item("DepartmentCode"))
                    .EmployeeCode = Convert.ToInt32(dtb.Rows(0).Item("EmployeeCode"))
                    .EndDate = Convert.ToDateTime(dtb.Rows(0).Item("EndDate"))
                    .StartDate = Convert.ToDateTime(dtb.Rows(0).Item("StartDate"))
                    .Salary = Convert.ToDouble(dtb.Rows(0).Item("Salary"))
                    .Present = Convert.ToInt32(dtb.Rows(0).Item("Present"))
                    .DocDate = Convert.ToDateTime(dtb.Rows(0).Item("DocumentDate"))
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
    Public Function UpdateRecord(ByVal ent As Entities.Salary) As DBError Implements ISalary.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DepartmentCode", SqlDbType.Int, ent.DepartmentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmployeeCode", SqlDbType.Int, ent.EmployeeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Salary", SqlDbType.Int, ent.Salary, ParameterDirection.Input)
            objSQLDal.AddParameter("@Present", SqlDbType.Int, ent.Present, ParameterDirection.Input)
            objSQLDal.AddParameter("@StartDate", SqlDbType.Date, ent.StartDate, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@EndDate", SqlDbType.Date, ent.EndDate, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.Date, ent.DocDate, ParameterDirection.Input, 20) 
            objSQLDal.AddParameter("@Description", SqlDbType.VarChar, ent.Description, ParameterDirection.Input, 150)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranSalary_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
