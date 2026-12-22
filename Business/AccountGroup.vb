Imports Entities

Public Class AccountGroup
    Inherits BaseBusinessComponent
    Implements IAccountGroup

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IAccountGroup.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstAccountGroup_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.AccountGroup) As DBError Implements IAccountGroup.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@UnderGroupCode", SqlDbType.Int, ent.UnderGroupCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsFixedGroup", SqlDbType.TinyInt, ent.IsFixedGroup, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChartType", SqlDbType.TinyInt, ent.ChartType, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstAccountGroup_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IAccountGroup.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstAccountGroup_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.AccountGroup Implements IAccountGroup.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.AccountGroup
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstAccountGroup_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .UnderGroupCode = CInt(dtb.Rows(0).Item("UnderGroupCode"))
                    .IsFixedGroup = CByte(dtb.Rows(0).Item("IsFixedGroup"))
                    .ChartType = CByte(dtb.Rows(0).Item("ChartType"))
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

    Public Function UpdateRecord(ByVal ent As Entities.AccountGroup) As DBError Implements IAccountGroup.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@UnderGroupCode", SqlDbType.Int, ent.UnderGroupCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChartType", SqlDbType.TinyInt, ent.ChartType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstAccountGroup_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectChartTypeData() As System.Data.DataTable Implements IAccountGroup.SelectChartTypeData
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstAccountGroup_ChartType", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class