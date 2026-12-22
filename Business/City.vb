Imports Entities
Public Class City
    Inherits BaseBusinessComponent
    Implements ICity

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ICity.DeleteRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstCity_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.City) As DBError Implements ICity.InsertRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@StateCode", SqlDbType.Int, ent.StateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DistrictCode", SqlDbType.Int, ent.DistrictCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@STDCode", SqlDbType.NVarChar, ent.STDCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)

            objDBError = objSQLDal.ExecuteNonQuery("mstCity_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements ICity.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("MSTCITY_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.City Implements ICity.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.City
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("MSTCITY_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .StateCode = CInt(dtb.Rows(0).Item("StateCode"))
                    .DistrictCode = CInt(dtb.Rows(0).Item("DistrictCode"))
                    .STDCode = CStr(dtb.Rows(0).Item("STDCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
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

    Public Function UpdateRecord(ByVal ent As Entities.City) As DBError Implements ICity.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try


            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@StateCode", SqlDbType.Int, ent.StateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DistrictCode", SqlDbType.Int, ent.DistrictCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@STDCode", SqlDbType.NVarChar, ent.STDCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstCity_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllCityHelp() As System.Data.DataTable Implements ICity.SelectAllCityHelp

        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstCityHelp_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
