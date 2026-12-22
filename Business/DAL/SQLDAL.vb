Imports System.Data.SqlClient
Imports Data

Public Class SQLDAL
    Inherits BaseDataComponent

    Dim SQLComm As New SqlCommand
    Dim SQLTransaction As SqlTransaction

    Public Sub AddParameter(ByVal ParaName As String, _
                            ByVal ParaType As SqlDbType, _
                            ByVal ParaValue As Object, _
                            ByVal Direction As System.Data.ParameterDirection, _
                            Optional ByVal ParaSize As Integer = 0)

        Dim SqlPara As New SqlParameter
        SqlPara.ParameterName = ParaName
        SqlPara.SqlDbType = ParaType
        If ParaSize > 0 Then
            SqlPara.Size = ParaSize
        End If
        SqlPara.Value = ParaValue
        SqlPara.Direction = Direction

        SQLComm.Parameters.Add(SqlPara)

        SqlPara = Nothing

    End Sub

    Public Function ExecuteNonQuery(ByVal CommandText As String, _
                                   ByVal CommandType As System.Data.CommandType, _
                                   ByVal IsNewCodeRequired As Boolean) As DBError

        Dim SQLConn As SqlConnection = New SqlConnection(Me.SQLConnectionString)
        Dim objDBError As New DBError
        Try

            If CommandType = System.Data.CommandType.StoredProcedure Then
                If IsNewCodeRequired Then
                    Call AddParameter("@NewCode", SqlDbType.Float, 0, ParameterDirection.Output)
                End If

                Call AddParameter("@ErrorCode", SqlDbType.Int, 0, ParameterDirection.Output)
                Call AddParameter("@ErrorDesc", SqlDbType.NVarChar, "", ParameterDirection.Output, 1000)
            End If

            SQLConn.Open()

            SQLComm.Connection = SQLConn
            SQLComm.CommandText = CommandText
            SQLComm.CommandType = CommandType

            If SQLComm.CommandType <> System.Data.CommandType.Text Then
                SQLTransaction = SQLConn.BeginTransaction()
                SQLComm.Transaction = SQLTransaction
            End If

            SQLComm.ExecuteNonQuery()

            If IsNewCodeRequired Then
                objDBError.ReturnCode = IIf(SQLComm.Parameters("@NewCode").Value.GetType().Equals(GetType(DBNull)) = True, 0, SQLComm.Parameters("@NewCode").Value)
            End If

            If CommandType = System.Data.CommandType.StoredProcedure Then
                objDBError.ErrorCode = IIf(SQLComm.Parameters("@ErrorCode").Value.GetType().Equals(GetType(DBNull)) = True, 0, SQLComm.Parameters("@ErrorCode").Value)
                objDBError.ErrorDesc = IIf(SQLComm.Parameters("@ErrorDesc").Value.GetType().Equals(GetType(DBNull)) = True, "", SQLComm.Parameters("@ErrorDesc").Value)
            End If
            

            If SQLComm.CommandType <> System.Data.CommandType.Text Then
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    SQLTransaction.Rollback()
                Else
                    SQLTransaction.Commit()
                End If
            End If

            Return objDBError

        Catch ex As Exception
            SQLTransaction.Rollback()
            Throw New ApplicationException(ex.Message)
        Finally
            SQLConn.Close()
            SQLConn.Dispose()
        End Try

    End Function

    Public Function ExecuteDataTable(ByVal CommandText As String, _
                                     ByVal CommandType As System.Data.CommandType) As DataTable

        Dim SQLConn As SqlConnection = New SqlConnection(Me.SQLConnectionString)
        Dim SQLDataAdapter As SqlDataAdapter
        Dim SQLDataSet As DataSet

        Try

            SQLConn.Open()
            SQLComm.Connection = SQLConn
            SQLComm.CommandText = CommandText
            SQLComm.CommandType = CommandType

            SQLDataAdapter = New SqlDataAdapter(SQLComm)
            SQLDataSet = New DataSet

            SQLDataAdapter.Fill(SQLDataSet)

            Return SQLDataSet.Tables(0)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            SQLConn.Close()
            SQLConn.Dispose()
        End Try

    End Function

    Protected Overrides Sub Finalize()
        SQLComm.Dispose()
        MyBase.Finalize()
    End Sub
End Class
