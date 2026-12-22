Imports Entities
Public Class Menu

    Inherits BaseBusinessComponent
    Implements IMenu


    Public Function SelectAllRecord() As System.Data.DataTable Implements IMenu.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstMenu_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectByUserCode(ByVal UserCode As Integer) As System.Data.DataTable Implements IMenu.SelectByUserCode
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@Code", SqlDbType.Int, UserCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstMenu_ByUserCode", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertUserMenuRecords(ByVal UserCode As Integer, ByVal strMenuCode As String) As DBError Implements IMenu.InsertUserMenuRecords

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, UserCode, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@strMenuCode", SqlDbType.NVarChar, strMenuCode, ParameterDirection.Input, 1000)

            objDBError = objSQLDal.ExecuteNonQuery("MSTUSERMENU_ADD", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function


    Public Function UpdateUserMenuRecord(ByVal intMenuId As Integer, ByVal intUserId As Integer, ByVal blnAdd As Boolean, ByVal blnView As Boolean, ByVal blnDelete As Boolean, ByVal blnEdit As Boolean, Optional ByVal bDelete As Boolean = True) As DBError



        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@intMenuId", SqlDbType.Int, intMenuId, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@intUserId", SqlDbType.Int, intUserId, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@blnAdd", SqlDbType.Bit, blnAdd, ParameterDirection.Input)
            objSQLDal.AddParameter("@blnView", SqlDbType.Bit, blnView, ParameterDirection.Input)
            objSQLDal.AddParameter("@blnDelete", SqlDbType.Bit, blnDelete, ParameterDirection.Input)
            objSQLDal.AddParameter("@blnEdit", SqlDbType.Bit, blnEdit, ParameterDirection.Input)
            objSQLDal.AddParameter("@bDelete", SqlDbType.Bit, bDelete, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("MSTUSERMENU_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function



    Public Function UpdateMenuStatus(ByVal intMenuID As Integer, ByVal btyStatus As Byte) As DBError Implements IMenu.UpdateMenuStatus
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MenuID", SqlDbType.Int, intMenuID, ParameterDirection.Input)
            objSQLDal.AddParameter("@Status", SqlDbType.TinyInt, btyStatus, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstMenu_UpdateStatus", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
