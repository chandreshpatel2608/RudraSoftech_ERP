Imports Entities
Public Class GroupLevel2
    Inherits BaseBusinessComponent
    Implements IGroupLevel2


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IGroupLevel2.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL2_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.GroupLevel2) As DBError Implements IGroupLevel2.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@GroupLevel1Code", SqlDbType.Int, ent.GroupLevel1Code, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)

            objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL2_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal intGroupLevel1Code As Integer) As System.Data.DataTable Implements IGroupLevel2.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@GroupLevel1Code", SqlDbType.Int, intGroupLevel1Code, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("MSTGROUPLEVEL2_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    'Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GroupLevel2 Implements IGroupLevel2.SelectSingleRecord
    '    Dim params As New SqlSelect
    '    Dim dtb As New DataTable
    '    Dim ent As New Entities.GroupLevel2
    '    Dim objSQLDal As New SQLDAL

    '    Try

    '        objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
    '        dtb = objSQLDal.ExecuteDataTable("MSTGROUPLEVEL2_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

    '        If dtb.Rows.Count > 0 Then
    '            With ent
    '                .Code = CInt(dtb.Rows(0).Item("Code"))
    '                .GroupLevel1Code = CInt(dtb.Rows(0).Item("GroupLevel1Code"))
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

    'Public Function UpdateRecord(ByVal ent As Entities.GroupLevel2) As DBError Implements IGroupLevel2.UpdateRecord
    '    Dim objSQLDal As New SQLDAL
    '    Dim objDBError As New DBError
    '    Try

    '        objSQLDal.AddParameter("@GroupLevel1Code", SqlDbType.Int, ent.GroupLevel1Code, ParameterDirection.Input)
    '        objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
    '        objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

    '        objDBError = objSQLDal.ExecuteNonQuery("MSTGROUPLEVEL2_UPDATE", CommandType.StoredProcedure, False)

    '        Return objDBError

    '    Catch ex As Exception
    '        Throw New ApplicationException(ex.Message)
    '    Finally
    '        objSQLDal = Nothing
    '    End Try

    'End Function
End Class
