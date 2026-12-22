Imports Entities
Public Class ItemCategoryTaxDetail

    Inherits BaseBusinessComponent
    Implements IItemCategoryTaxDetail

    Public Function GetAsOnDateTaxRate(ByVal intTaxCode As Integer, ByVal intItemCategoryCode As Integer, ByVal EffectiveDate As Date) As Double Implements IItemCategoryTaxDetail.GetAsOnDateTaxRate
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Dim dblTaxRate As Double

        Try
            objSQLDal.AddParameter("@TaxCode", SqlDbType.Int, intTaxCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCategoryCode", SqlDbType.Int, intItemCategoryCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EffectiveDate", SqlDbType.DateTime, EffectiveDate, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("GetItemCategoryWiseTaxWiseRate", CommandType.StoredProcedure, True)

            dblTaxRate = objDBError.ReturnCode
            Return dblTaxRate

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.ItemCategoryTaxDetail) As DBError Implements IItemCategoryTaxDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxCode", SqlDbType.Int, ent.TaxCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxDetailCode", SqlDbType.Int, ent.TaxDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxRate", SqlDbType.Float, ent.TaxRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EffectiveDate", SqlDbType.DateTime, Format(ent.EffectiveDate, "yyyy-MM-dd"), ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstItemCategoryTaxDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordsForItemCategory(ByVal intItemCategoryCode As Integer) As DataTable Implements IItemCategoryTaxDetail.SelectAllRecordsForItemCategory
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ItemCategoryCode", SqlDbType.Int, intItemCategoryCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstItemCategoryTaxDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IItemCategoryTaxDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstItemCategoryTaxDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
