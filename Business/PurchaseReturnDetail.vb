Imports Entities
Public Class PurchaseReturnDetail

    Inherits BaseBusinessComponent

    Implements IPurchaseReturnDetail

    Public Function DeleteAllRecord(ByVal PassCode As Integer) As DBError Implements IPurchaseReturnDetail.DeleteAllRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseReturnDetail_DeleteAll", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteAllTempPurchaseReturnItemRecords(ByVal intUserCode As Integer) As DBError Implements IPurchaseReturnDetail.DeleteAllTempPurchaseReturnItemRecords
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tmpItemPurchaseReturnAll_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteSingleRecord(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double) As DBError Implements IPurchaseReturnDetail.DeleteSingleRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, Quantity, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseReturnDetail_DeleteSingleRecord", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteTempPurchaseReturnItemRecord(ByVal intItemCode As Integer, ByVal intUserCode As Integer) As DBError Implements IPurchaseReturnDetail.DeleteTempPurchaseReturnItemRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, intItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tmpItemPurchaseReturn_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.PurchaseReturnDetail) As DBError Implements IPurchaseReturnDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseDetailCode", SqlDbType.Int, ent.PurchaseDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseHeaderCode", SqlDbType.Int, ent.PurchaseHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@GSTPer", SqlDbType.Float, ent.GSTPer, ParameterDirection.Input)
            objSQLDal.AddParameter("@GSTAmount", SqlDbType.Float, ent.GSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@IGSTPer", SqlDbType.Float, ent.IGSTPer, ParameterDirection.Input)
            objSQLDal.AddParameter("@IGST", SqlDbType.Float, ent.IGSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseReturnDetail_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertTempPurchaseItemRecord(ByVal intPurchaseCode As Integer, ByVal intItemCode As Integer, ByVal intUserCode As Integer, ByVal dblQuantity As Double) As DBError Implements IPurchaseReturnDetail.InsertTempPurchaseItemRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@PurchaseCode", SqlDbType.Int, intPurchaseCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, intItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, dblQuantity, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tmpItemPurchaseReturn_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal PassCode As Integer) As System.Data.DataTable Implements IPurchaseReturnDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranPurchaseReturnDetail_All", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.PurchaseReturnDetail) As DBError Implements IPurchaseReturnDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseDetailCode", SqlDbType.Int, ent.PurchaseDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseHeaderCode", SqlDbType.Int, ent.PurchaseHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseReturnDetail_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
