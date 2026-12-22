Imports Entities
Public Class UserMenu
    Inherits BaseBusinessComponent
    Implements IUserMenu

    Public Function SelectMenuByFormName(ByVal intUserCode As Integer, ByVal intMenuCode As Integer) As System.Data.DataTable Implements IUserMenu.SelectMenuByFormName
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@MenuCode", SqlDbType.Int, intMenuCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstUserMenu_ByMenuCode", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
