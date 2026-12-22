Public Class ProcedureInfo
    Inherits BaseBusinessComponent
    Implements IProcedureInfo

    Public Function GetProcedureName(ByVal intProcedureId As Integer) As System.Data.DataTable Implements IProcedureInfo.GetProcedureName
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@Code", SqlDbType.Int, intProcedureId, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("stmProcedureInfo_GetProcedureName", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
