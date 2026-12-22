Imports Entities
Public Class UDFTemplateDetail
    Inherits BaseBusinessComponent
    Implements IUDFTemplateDetail

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IUDFTemplateDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstUDFTemplateDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.UDFTemplateDetail) As DBError Implements IUDFTemplateDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FieldCode", SqlDbType.Int, ent.FieldCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FieldName", SqlDbType.NVarChar, ent.FieldName, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@TemplateCode", SqlDbType.Int, ent.TemplateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SequenceNo", SqlDbType.TinyInt, ent.SequenceNo, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstUDFTemplateDetail_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intCompanyCode As Integer, ByVal intUDFTemplateCode As Integer) As System.Data.DataTable Implements IUDFTemplateDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TemplateCode", SqlDbType.Int, intUDFTemplateCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstUDFTemplateDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
