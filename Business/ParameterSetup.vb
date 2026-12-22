Imports Entities

Public Class ParameterSetup
    Inherits BaseBusinessComponent
    Implements IParameterSetup

    Public Function SelectAllRecord() As System.Data.DataTable Implements IParameterSetup.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("stmParameterSetup_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal ParamterCode As Integer) As Entities.ParameterSetup Implements IParameterSetup.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.ParameterSetup
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@ParamterCode", SqlDbType.Int, ParamterCode, ParameterDirection.Input)

            dtb = objSQLDal.ExecuteDataTable("stmParameterSetup_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .ParameterName = CStr(dtb.Rows(0).Item("ParameterName"))
                    .Value = CStr(dtb.Rows(0).Item("Value"))
                End With
                Return ent
            End If

            Return Nothing

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal ent As Entities.ParameterSetup) As DBError Implements IParameterSetup.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try


            objSQLDal.AddParameter("@Value", SqlDbType.NVarChar, ent.Value, ParameterDirection.Input, 1000)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("stmParameterSetup_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
End Class
