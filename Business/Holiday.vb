Imports Entities
Public Class Holiday
    Inherits BaseBusinessComponent
    Implements IHoliday

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IHoliday.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstHoliday_Delete", CommandType.StoredProcedure, False) 
            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Holiday) As DBError Implements IHoliday.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@HolidayDt", SqlDbType.DateTime, ent.HolidayDt, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstHoliday_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IHoliday.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstHoliday_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Holiday Implements IHoliday.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Holiday
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstHoliday_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .HolidayDt = CDate(dtb.Rows(0).Item("HolidayDt"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Holiday) As DBError Implements IHoliday.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try 
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@HolidayDt", SqlDbType.DateTime, ent.HolidayDt, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstHoliday_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
