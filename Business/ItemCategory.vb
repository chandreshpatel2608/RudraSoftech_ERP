Imports Entities
Public Class ItemCategory
    Inherits BaseBusinessComponent
    Implements IItemCategory


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IItemCategory.DeleteRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstItemCategory_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.ItemCategory) As DBError Implements IItemCategory.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@UOMCode", SqlDbType.Int, ent.UOMCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BarCodeStyle", SqlDbType.TinyInt, ent.BarCodeStyle, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstItemCategory_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IItemCategory.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstItemCategory_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.ItemCategory Implements IItemCategory.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.ItemCategory
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstItemCategory_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))
                    .UOMCode = CInt(dtb.Rows(0).Item("UOMCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .BarCodeStyle = CInt(dtb.Rows(0).Item("BarCodeStyle"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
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

    Public Function UpdateRecord(ByVal ent As Entities.ItemCategory) As DBError Implements IItemCategory.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@UOMCode", SqlDbType.Int, ent.UOMCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BarCodeStyle", SqlDbType.TinyInt, ent.BarCodeStyle, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstItemCategory_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function GetListByName() As System.Data.DataTable Implements IItemCategory.GetListByName
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstItemCategory_GetHelpByName", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
