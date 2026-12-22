Imports Entities
Public Class AccountSetup
    Inherits BaseBusinessComponent


    Public Function UpdateAccount(ByVal AccountSetupDescCode As Integer, _
                                  ByVal AccountCode As Integer, _
                                  ByVal CompanyCode As Integer) As DBError

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@AccountSetupDescCode", SqlDbType.Int, AccountSetupDescCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, CompanyCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("STMACCOUNTSETUP_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal AccountSetupDescCode As Integer, _
                                       ByVal CompanyCode As Integer) As Integer
        Dim dtb As New DataTable
        Dim objSQLDal As New SQLDAL
        Dim RetVal As Integer

        Try

            objSQLDal.AddParameter("@AccountSetupDescCode", SqlDbType.Int, AccountSetupDescCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, CompanyCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("STMACCOUNTSETUP_SINGLE", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                RetVal = dtb.Rows(0)("AccountCode")
            Else
                RetVal = 0
            End If

            Return RetVal

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal CompanyCode As Integer) As DataTable
        Dim dtb As New DataTable
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, CompanyCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("STMACCOUNTSETUP_ALL", CommandType.StoredProcedure)

            Return dtb

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

End Class
