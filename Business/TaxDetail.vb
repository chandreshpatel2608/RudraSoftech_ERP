Imports Entities
Public Class TaxDetail
    Inherits BaseBusinessComponent
    Implements ITaxDetail


    Public Function InsertRecord(ByVal ent As Entities.TaxDetail) As DBError Implements ITaxDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Value", SqlDbType.Float, ent.Value, ParameterDirection.Input)
            objSQLDal.AddParameter("@EffectiveDate", SqlDbType.DateTime, Format(ent.EffectiveDate, "yyyy-MM-dd"), ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsDefaultTax", SqlDbType.TinyInt, ent.IsDefaultTax, ParameterDirection.Input)
            '

            objDBError = objSQLDal.ExecuteNonQuery("mstTaxDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordByTaxType(ByVal intTaxCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ITaxDetail.SelectAllRecordByTaxType
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intTaxCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstTaxDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectLatestTaxRate(ByVal intTaxCode As Integer, ByVal datEffectiveDate As Date, ByVal intCompanyCode As Integer) As Double Implements ITaxDetail.SelectLatestTaxRate
        Dim dblTaxRate As Double
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intTaxCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EffectiveDate", SqlDbType.DateTime, datEffectiveDate, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstTaxDetail_LatestTaxRate", CommandType.StoredProcedure, True)

            dblTaxRate = objDBError.ReturnCode

            Return dblTaxRate
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllTaxRecords() As System.Data.DataTable Implements ITaxDetail.SelectAllTaxRecords
        Dim objSQLDal As New SQLDAL
        Try

            Return objSQLDal.ExecuteDataTable("mstTaxHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function GetAsOnDateTaxRate(ByVal EffectiveDate As Date, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ITaxDetail.GetAsOnDateTaxRate
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EffectiveDate", SqlDbType.DateTime, EffectiveDate, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("GetAsOnDateTaxRate", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllTaxDetailRecords(ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ITaxDetail.SelectAllTaxDetailRecords
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstTaxDetail_AllRecords", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ITaxDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstTaxDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
