Imports Entities
Public Class JVDetail

    Inherits BaseBusinessComponent
    Implements IJVDetail

    Public Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryTypeCode As Byte) As DBError Implements IJVDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryTypeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJVDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal HeaderEnt As Entities.JVHeader, ByVal ent As Entities.JVDetail, ByVal btyEntryTypeCode As Byte) As DBError Implements IJVDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NTType", SqlDbType.TinyInt, ent.NTType, ParameterDirection.Input)

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, HeaderEnt.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, HeaderEnt.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, HeaderEnt.DocumentNoPrefix & HeaderEnt.DocumentNo & HeaderEnt.DocumentNoSufix, ParameterDirection.Input, 35)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, HeaderEnt.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, HeaderEnt.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, HeaderEnt.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, HeaderEnt.YearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJVDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    'Public Function UpdateRecord(ByVal ent As Entities.JVDetail, ByVal btyEntryTypeCode As Byte) As DBError Implements IJVDetail.UpdateRecord

    'End Function

    Public Function UpdateAgainstAccountCode(ByVal intHeaderCode As Integer) As DBError Implements IJVDetail.UpdateAgainstAccountCode
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJVDetail_UpdateAgainstAccountCode", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
