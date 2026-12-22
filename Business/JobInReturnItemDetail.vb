Imports Entities
Public Class JobInReturnItemDetail
    Inherits BaseBusinessComponent
    Implements IJobInReturnItemDetail

    Public Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError Implements IJobInReturnItemDetail.DeleteSingleRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranJobInReturnItemDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.JobInReturnItemDetail) As DBError Implements IJobInReturnItemDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOutItemIssueDetailCode", SqlDbType.Int, ent.JobOutItemIssueDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IssueQuantity", SqlDbType.Float, ent.IssueQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@UsedQuantity", SqlDbType.Float, ent.UsedQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReturnQuantity", SqlDbType.Float, ent.ReturnQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemStatus", SqlDbType.TinyInt, ent.ItemStatus, ParameterDirection.Input)
            objSQLDal.AddParameter("@IssueRate", SqlDbType.Float, ent.IssueRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@IssueAmount", SqlDbType.Float, ent.IssueAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CalculateInAverageQuantity", SqlDbType.TinyInt, ent.CalculateInAverageQuantity, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobInReturnItemDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecords(ByVal intHeaderCode As Integer) As System.Data.DataTable Implements IJobInReturnItemDetail.SelectAllRecords
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranJobInReturnItemDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.JobInReturnItemDetail) As DBError Implements IJobInReturnItemDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@IssueQuantity", SqlDbType.Float, ent.IssueQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@UsedQuantity", SqlDbType.Float, ent.UsedQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReturnQuantity", SqlDbType.Float, ent.ReturnQuantity, ParameterDirection.Input)
            

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobInReturnItemDetail_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class
