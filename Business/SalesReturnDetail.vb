Imports Entities
Public Class SalesReturnDetail
    Inherits BaseBusinessComponent
    Implements ISalesReturnDetail


    Public Function DeleteAllRecord(ByVal PassCode As Integer) As DBError Implements ISalesReturnDetail.DeleteAllRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnDetail_DeleteAll", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteSingleRecord(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double) As DBError Implements ISalesReturnDetail.DeleteSingleRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, Quantity, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnDetail_DeleteSingleRecord", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.SalesReturnDetail) As DBError Implements ISalesReturnDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesCode", SqlDbType.Int, ent.SalesCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Int, ent.Pcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)

            objSQLDal.AddParameter("@LessPercentage", SqlDbType.Float, ent.LessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@LessAmount", SqlDbType.Float, ent.LessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal PassCode As Integer) As System.Data.DataTable Implements ISalesReturnDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranSalesReturnDetail_All", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    'Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SalesReturnDetail Implements ISalesReturnDetail.SelectSingleRecord

    'End Function

    Public Function UpdateRecord(ByVal ent As Entities.SalesReturnDetail) As DBError Implements ISalesReturnDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesCode", SqlDbType.Int, ent.SalesCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)

            objSQLDal.AddParameter("@LessPercentage", SqlDbType.Float, ent.LessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@LessAmount", SqlDbType.Float, ent.LessAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnDetail_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertIllegalRecord(ByVal ent As Entities.SalesReturnDetail) As DBError Implements ISalesReturnDetail.InsertIllegalRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesCode", SqlDbType.Int, ent.SalesCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Int, ent.Pcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)

            objSQLDal.AddParameter("@LessPercentage", SqlDbType.Float, ent.LessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@LessAmount", SqlDbType.Float, ent.LessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnDetailI_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteSingleRecordIllegal(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double) As DBError Implements ISalesReturnDetail.DeleteSingleRecordIllegal
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, Quantity, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnDetailI_DeleteSingleRecord", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordWithIllegal(ByVal PassCode As Integer) As System.Data.DataTable Implements ISalesReturnDetail.SelectAllRecordWithIllegal
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranSalesReturnDetail_All_WithIllegal", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
