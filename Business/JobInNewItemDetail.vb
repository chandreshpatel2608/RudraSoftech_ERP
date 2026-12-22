Imports Entities
Public Class JobInNewItemDetail
    Inherits BaseBusinessComponent
    Implements IJobInNewItemDetail

    Public Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError Implements IJobInNewItemDetail.DeleteSingleRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobInNewItemDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.JobInNewItemDetail) As DBError Implements IJobInNewItemDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            
            objSQLDal.AddParameter("@CostRate", SqlDbType.Float, ent.CostRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignCode", SqlDbType.Int, ent.DesignCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ColorCode", SqlDbType.Int, ent.ColorCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOutItemReceivedDetailCode", SqlDbType.Int, ent.JobOutItemReceivedDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LabourCharges", SqlDbType.Float, ent.LabourCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalLabourCharges", SqlDbType.Float, ent.TotalLabourCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@UsedQuantity", SqlDbType.Float, ent.UsedQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@UsedItemRate", SqlDbType.Float, ent.UsedItemRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@SizeCode", SqlDbType.Int, ent.SizeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate", SqlDbType.Float, ent.SellRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@LotNoCode", SqlDbType.Int, ent.LotNoCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOrderDetailCode", SqlDbType.Int, ent.JobOrderDetailCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobInNewItemDetail_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecords(ByVal intHeaderCode As Integer) As System.Data.DataTable Implements IJobInNewItemDetail.SelectAllRecords
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranJobInNewItemDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.JobInNewItemDetail) As DBError Implements IJobInNewItemDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CostRate", SqlDbType.Float, ent.CostRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@LabourCharges", SqlDbType.Float, ent.LabourCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalLabourCharges", SqlDbType.Float, ent.TotalLabourCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@UsedQuantity", SqlDbType.Float, ent.UsedQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@UsedItemRate", SqlDbType.Float, ent.UsedItemRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate", SqlDbType.Float, ent.SellRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobInNewItemDetail_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class
