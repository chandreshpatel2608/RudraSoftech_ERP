Imports Entities
Public Class JobOutItemRecievedDetail
    Inherits BaseBusinessComponent
    Implements IJobOutItemRecievedDetail

    Public Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError Implements IJobOutItemRecievedDetail.DeleteSingleRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOutItemReceivedDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.JobOutItemRecievedDetail) As DBError Implements IJobOutItemRecievedDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignCode", SqlDbType.Int, ent.DesignCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SizeCode", SqlDbType.Int, ent.SizeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ColorCode", SqlDbType.Int, ent.ColorCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@LotNoCode", SqlDbType.Int, ent.LotNoCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LabourPerQuantity", SqlDbType.Float, ent.LabourPerQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOrderDetailCode", SqlDbType.Int, ent.JobOrderDetailCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOutItemReceivedDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecords(ByVal intHeaderCode As Integer) As System.Data.DataTable Implements IJobOutItemRecievedDetail.SelectAllRecords
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranJobOutItemReceivedDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.JobOutItemRecievedDetail) As DBError Implements IJobOutItemRecievedDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@LabourPerQuantity", SqlDbType.Float, ent.LabourPerQuantity, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOutItemReceivedDetail_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
