Imports Entities

Public Class GroupLevel1
    Inherits BaseBusinessComponent
    Implements IGroupLevel1


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IGroupLevel1.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL1_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.GroupLevel1) As DBError Implements IGroupLevel1.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)

            objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL1_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IGroupLevel1.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("MSTGROUPLEVEL1_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    'Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GroupLevel1 Implements IGroupLevel1.SelectSingleRecord
    '    Dim params As New SqlSelect
    '    Dim dtb As New DataTable
    '    Dim ent As New Entities.GroupLevel1
    '    Dim objSQLDal As New SQLDAL

    '    Try

    '        objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
    '        dtb = objSQLDal.ExecuteDataTable("MSTGROUPLEVEL1_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

    '        If dtb.Rows.Count > 0 Then
    '            With ent
    '                .Code = CInt(dtb.Rows(0).Item("Code"))
    '                .Name = CStr(dtb.Rows(0).Item("Name"))
    '            End With
    '            Return ent
    '        End If

    '        Return Nothing

    '    Catch ex As Exception
    '        Throw New ApplicationException(ex.Message)
    '    Finally
    '        objSQLDal = Nothing
    '    End Try
    'End Function

    'Public Function UpdateRecord(ByVal ent As Entities.GroupLevel1) As DBError Implements IGroupLevel1.UpdateRecord
    '    Dim objSQLDal As New SQLDAL
    '    Dim objDBError As New DBError
    '    Try

    '        objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
    '        objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

    '        objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL1_UPDATE", CommandType.StoredProcedure, False)

    '        Return objDBError

    '    Catch ex As Exception
    '        Throw New ApplicationException(ex.Message)
    '    Finally
    '        objSQLDal = Nothing
    '    End Try

    'End Function
End Class
