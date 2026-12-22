Imports Entities

Public Class CostEncryptMethod
    Inherits BaseBusinessComponent
    Implements ICostEncryptMethod

    Public Function SelectAllRecord() As Entities.CostEncryptMethod Implements ICostEncryptMethod.SelectAllRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.CostEncryptMethod
        Dim objSQLDal As New SQLDAL

        Try

            dtb = objSQLDal.ExecuteDataTable("mstCostEncryptMethod_All", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent
                    .Num0 = CStr(dtb.Rows(0).Item("Num0"))
                    .Num1 = CStr(dtb.Rows(0).Item("Num1"))
                    .Num2 = CStr(dtb.Rows(0).Item("Num2"))
                    .Num3 = CStr(dtb.Rows(0).Item("Num3"))
                    .Num4 = CStr(dtb.Rows(0).Item("Num4"))
                    .Num5 = CStr(dtb.Rows(0).Item("Num5"))
                    .Num6 = CStr(dtb.Rows(0).Item("Num6"))
                    .Num7 = CStr(dtb.Rows(0).Item("Num7"))
                    .Num8 = CStr(dtb.Rows(0).Item("Num8"))
                    .Num9 = CStr(dtb.Rows(0).Item("Num9"))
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

    Public Function UpdateRecord(ByVal Num0 As String, ByVal Num1 As String, ByVal Num2 As String, ByVal Num3 As String, ByVal Num4 As String, ByVal Num5 As String, ByVal Num6 As String, ByVal Num7 As String, ByVal Num8 As String, ByVal Num9 As String) As DBError Implements ICostEncryptMethod.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Num0", SqlDbType.NVarChar, Num0, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num1", SqlDbType.NVarChar, Num1, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num2", SqlDbType.NVarChar, Num2, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num3", SqlDbType.NVarChar, Num3, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num4", SqlDbType.NVarChar, Num4, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num5", SqlDbType.NVarChar, Num5, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num6", SqlDbType.NVarChar, Num6, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num7", SqlDbType.NVarChar, Num7, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num8", SqlDbType.NVarChar, Num8, ParameterDirection.Input, 1)
            objSQLDal.AddParameter("@Num9", SqlDbType.NVarChar, Num9, ParameterDirection.Input, 1)


            objDBError = objSQLDal.ExecuteNonQuery("mstCostEncryptMethod_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
End Class
