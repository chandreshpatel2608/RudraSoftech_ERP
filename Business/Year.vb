Imports Entities
Public Class Year
    Inherits BaseBusinessComponent
    Implements IYear

    Public Function DeleteRecorsd(ByVal PassCode As Integer) As DBError Implements IYear.DeleteRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstYear_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Year) As DBError Implements IYear.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@StartDate", SqlDbType.DateTime, ent.StartDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EndDate", SqlDbType.DateTime, ent.EndDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@NextYearCode", SqlDbType.Int, ent.NextYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PreviousYearCode", SqlDbType.Int, ent.PreviousYearCode, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("mstYear_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IYear.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstYear_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Year Implements IYear.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Year
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstYear_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent

                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))
                    .StartDate = CDate(dtb.Rows(0).Item("StartDate"))
                    .EndDate = CDate(dtb.Rows(0).Item("EndDate"))
                    .NextYearCode = CInt(dtb.Rows(0).Item("NextYearCode"))
                    .PreviousYearCode = CInt(dtb.Rows(0).Item("PreviousYearCode"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Year) As DBError Implements IYear.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@StartDate", SqlDbType.Date, ent.StartDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EndDate", SqlDbType.Date, ent.EndDate, ParameterDirection.Input)


            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstYear_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

End Class
