Imports Entities
Public Class Department
    Inherits BaseBusinessComponent
    Implements IDepartment
    Public Function SelectAllRecords() As System.Data.DataTable Implements IDepartment.SelectAllRecords
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstPayrollDepartment_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectDesignRecord() As System.Data.DataTable Implements IDepartment.SelectDesignRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstPayrollDesignation_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IDepartment.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstDepartment_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Department) As DBError Implements IDepartment.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstDepartment_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IDepartment.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstDepartment_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Department Implements IDepartment.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Department
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstDepartment_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))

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

    Public Function UpdateRecord(ByVal ent As Entities.Department) As DBError Implements IDepartment.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try


            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstDepartment_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function GetListByName() As System.Data.DataTable Implements IDepartment.GetListByName
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstDepartment_GetHelpByName", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
