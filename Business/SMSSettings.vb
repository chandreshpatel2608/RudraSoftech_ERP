Imports Entities

Public Class SMSSettings

    Inherits BaseBusinessComponent
    Implements ISMSSettings

    Public Function SelectAllRecord() As System.Data.DataTable Implements ISMSSettings.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstSMSSettings_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal SMSCode As Integer) As Entities.SMSSettings Implements ISMSSettings.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.SMSSettings
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@SMSCode", SqlDbType.Int, SMSCode, ParameterDirection.Input)

            dtb = objSQLDal.ExecuteDataTable("mstSMSSettings_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .SMSText = CStr(dtb.Rows(0).Item("SMSText"))
                    .Active = CByte(dtb.Rows(0).Item("Active"))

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

    Public Function UpdateRecord(ByVal ent As Entities.SMSSettings) As DBError Implements ISMSSettings.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@SMSText", SqlDbType.NVarChar, ent.SMSText, ParameterDirection.Input, 500)
            objSQLDal.AddParameter("@Active", SqlDbType.TinyInt, ent.Active, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstSMSSettings_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
