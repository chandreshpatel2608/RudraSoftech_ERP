Imports Entities
Public Class GroupLevel3
    Inherits BaseBusinessComponent
    Implements IGroupLevel3


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IGroupLevel3.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL3_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.GroupLevel3) As DBError Implements IGroupLevel3.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@GroupLevel2Code", SqlDbType.Int, ent.GroupLevel2Code, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)

            objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL3_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal intGroupLevel2Code As Integer) As System.Data.DataTable Implements IGroupLevel3.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@GroupLevel2Code", SqlDbType.Int, intGroupLevel2Code, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("MSTGROUPLEVEL3_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordForHelp() As System.Data.DataTable Implements IGroupLevel3.SelectAllRecordForHelp

        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("MSTGROUPLEVEL3_ALL_FOR_HELP", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GroupLevel3 Implements IGroupLevel3.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.GroupLevel3
        Dim objSQLDal As New SQLDAL


        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("MSTGROUPLEVEL3_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .GroupLevel2Code = CInt(dtb.Rows(0).Item("GroupLevel2Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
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

    'Public Function UpdateRecord(ByVal ent As Entities.GroupLevel3) As DBError Implements IGroupLevel3.UpdateRecord
    '    Dim objSQLDal As New SQLDAL
    '    Dim objDBError As New DBError
    '    Try

    '        objSQLDal.AddParameter("@GroupLevel2Code", SqlDbType.Int, ent.GroupLevel2Code, ParameterDirection.Input)
    '        objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
    '        objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

    '        objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL3_UPDATE", CommandType.StoredProcedure, False)

    '        Return objDBError

    '    Catch ex As Exception
    '        Throw New ApplicationException(ex.Message)
    '    Finally
    '        objSQLDal = Nothing
    '    End Try

    'End Function


End Class
