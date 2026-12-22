Imports Entities
Public Class UDFTemplate
    Inherits BaseBusinessComponent
    Implements IUDFTemplate

    Public Function SelectAllRecord() As System.Data.DataTable Implements IUDFTemplate.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstUDFTemplate_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class
