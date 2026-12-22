Imports Entities
Public Class EstimateDetail
    Inherits BaseBusinessComponent
    Implements IEstimateDetail

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IEstimateDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranEstimateDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.EstimateDetail) As DBError Implements IEstimateDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranEstimateDetail_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal PassCode As Integer) As System.Data.DataTable Implements IEstimateDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranEstimateDetail_All", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.EstimateDetail) As DBError Implements IEstimateDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranEstimateDetail_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteRecordChalan(ByVal PassCode As Integer) As DBError Implements IEstimateDetail.DeleteRecordChalan
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranChalanDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecordChalan(ByVal ent As Entities.EstimateDetail) As DBError Implements IEstimateDetail.InsertRecordChalan
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranChalanDetail_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordChalan(ByVal PassCode As Integer) As System.Data.DataTable Implements IEstimateDetail.SelectAllRecordChalan
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranChalanDetail_All", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecordChalan(ByVal ent As Entities.EstimateDetail) As DBError Implements IEstimateDetail.UpdateRecordChalan
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranChalanaDetail_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class

