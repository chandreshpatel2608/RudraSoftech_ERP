Imports Entities
Public Class ItemCategorySizeDetail
    Inherits BaseBusinessComponent
    Implements IItemCategorySizeDetail


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IItemCategorySizeDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstItemCategorySizeDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.ItemCategorySizeDetail) As DBError Implements IItemCategorySizeDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SizeCode", SqlDbType.Int, ent.SizeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstItemCategorySizeDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordsForItemCategory(ByVal intItemCategoryCode As Integer) As System.Data.DataTable Implements IItemCategorySizeDetail.SelectAllRecordsForItemCategory
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ItemCategoryCode", SqlDbType.Int, intItemCategoryCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstItemCategorySizeDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteAllRecord(ByVal PassCode As Integer) As DBError Implements IItemCategorySizeDetail.DeleteAllRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstItemCategorySizeDetail_Delete_All", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
