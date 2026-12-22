Imports Entities
Public Class Shift
    Inherits BaseBusinessComponent
    Implements IShift 
    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IShift.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try 
            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstShift_Delete", CommandType.StoredProcedure, False)

            Return objDBError 
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Shift) As DBError Implements IShift.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, ent.Code, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShiftCode", SqlDbType.VarChar, ent.ShiftCode, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Day", SqlDbType.VarChar, ent.DayName, ParameterDirection.Input, 12)
            objSQLDal.AddParameter("@StartTime", SqlDbType.VarChar, ent.StartTime, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@EndTime", SqlDbType.VarChar, ent.EndTime, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@LunchTime", SqlDbType.VarChar, ent.LunchTime, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@TotalWorkHrs", SqlDbType.VarChar, ent.TotalHrs, ParameterDirection.Input, 10)
            objDBError = objSQLDal.ExecuteNonQuery("mstShift_Add", CommandType.StoredProcedure, False) 
            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IShift.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstShift_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Shift Implements IShift.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Shift
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstShift_Single", CommandType.StoredProcedure)
            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .ShiftCode = CStr(dtb.Rows(0).Item("ShiftCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .DayName = CStr(dtb.Rows(0).Item("DayName"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Shift) As DBError Implements IShift.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try 
            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, ent.Code, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShiftCode", SqlDbType.VarChar, ent.ShiftCode, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Day", SqlDbType.VarChar, ent.DayName, ParameterDirection.Input, 12)
            objSQLDal.AddParameter("@StartTime", SqlDbType.VarChar, ent.StartTime, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@EndTime", SqlDbType.VarChar, ent.EndTime, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@LunchTime", SqlDbType.VarChar, ent.LunchTime, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@TotalWorkHrs", SqlDbType.VarChar, ent.TotalHrs, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstShift_Update", CommandType.StoredProcedure, False)
            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
