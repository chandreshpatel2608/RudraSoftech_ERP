Imports Entities
Public Class UDFEntry
    Inherits BaseBusinessComponent
    Implements IUDFEntry

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IUDFEntry.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranUDFEntry_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.UDFEntry) As DBError Implements IUDFEntry.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            
            objSQLDal.AddParameter("@FieldAmount", SqlDbType.Float, ent.FieldAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@FieldCode", SqlDbType.Int, ent.FieldCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FieldValue", SqlDbType.NVarChar, ent.FieldValue, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranUDFEntry_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intHeaderCode As Integer) As System.Data.DataTable Implements IUDFEntry.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranUDFEntry_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.UDFEntry) As DBError Implements IUDFEntry.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try


            objSQLDal.AddParameter("@FieldValue", SqlDbType.NVarChar, ent.FieldValue, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@FieldAmount", SqlDbType.Float, ent.FieldAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.TinyInt, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranUDFEntry_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
