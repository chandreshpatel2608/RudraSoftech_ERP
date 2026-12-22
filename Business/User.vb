Imports Entities
Public Class User
    Inherits BaseBusinessComponent
    Implements IUser


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IUser.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstUser_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.User) As DBError Implements IUser.InsertRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@LoginID", SqlDbType.NVarChar, ent.LoginID, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@Password", SqlDbType.NVarChar, ent.Password, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@UserType", SqlDbType.TinyInt, ent.UserType, ParameterDirection.Input)
            objSQLDal.AddParameter("@LoginOpen", SqlDbType.TinyInt, ent.LoginOpen, ParameterDirection.Input)
            objSQLDal.AddParameter("@LoginActive", SqlDbType.TinyInt, ent.LoginActive, ParameterDirection.Input)
            objSQLDal.AddParameter("@TopLeftDashBoardCode", SqlDbType.Int, ent.TopLeftDashBoardCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TopRightDashBoardCode", SqlDbType.Int, ent.TopRightDashBoardCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BottomLeftDashBoardCode", SqlDbType.Int, ent.BottomLeftDashBoardCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BottomRightDashBoardCode", SqlDbType.Int, ent.BottomRightDashBoardCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AllowBackDatedEntry", SqlDbType.TinyInt, ent.AllowBackDatedEntry, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstUser_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IUser.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstUser_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.User Implements IUser.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.User
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstUser_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent

                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .LoginID = CStr(dtb.Rows(0).Item("LoginID"))
                    .Password = CStr(dtb.Rows(0).Item("Password"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .UserType = CByte(dtb.Rows(0).Item("UserType"))
                    .LoginActive = CByte(dtb.Rows(0).Item("LoginActive"))
                    .TopLeftDashBoardCode = CInt(dtb.Rows(0).Item("TopLeftDashBoardCode"))
                    .TopRightDashBoardCode = CInt(dtb.Rows(0).Item("TopRightDashBoardCode"))
                    .BottomLeftDashBoardCode = CInt(dtb.Rows(0).Item("BottomLeftDashBoardCode"))
                    .BottomRightDashBoardCode = CInt(dtb.Rows(0).Item("BottomRightDashBoardCode"))
                    .AllowBackDatedEntry = CByte(dtb.Rows(0).Item("AllowBackDatedEntry"))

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

    Public Function UpdateRecord(ByVal ent As Entities.User) As DBError Implements IUser.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@LoginID", SqlDbType.NVarChar, ent.LoginID, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@Password", SqlDbType.NVarChar, ent.Password, ParameterDirection.Input, 15)

            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@UserType", SqlDbType.TinyInt, ent.UserType, ParameterDirection.Input)
            objSQLDal.AddParameter("@LoginActive", SqlDbType.TinyInt, ent.LoginActive, ParameterDirection.Input)
            objSQLDal.AddParameter("@TopLeftDashBoardCode", SqlDbType.Int, ent.TopLeftDashBoardCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TopRightDashBoardCode", SqlDbType.Int, ent.TopRightDashBoardCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BottomLeftDashBoardCode", SqlDbType.Int, ent.BottomLeftDashBoardCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BottomRightDashBoardCode", SqlDbType.Int, ent.BottomRightDashBoardCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AllowBackDatedEntry", SqlDbType.TinyInt, ent.AllowBackDatedEntry, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstUser_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function CheckUserIDPassword(ByVal strUserID As String, ByVal strPassword As String) As Integer Implements IUser.CheckUserIDPassword
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@UserID", SqlDbType.NVarChar, strUserID, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@Password", SqlDbType.NVarChar, strPassword, ParameterDirection.Input, 15)

            objDBError = objSQLDal.ExecuteNonQuery("mstUser_Login", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordForHelp() As System.Data.DataTable Implements IUser.SelectAllRecordForHelp
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstUserForHelp_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SetUserLoginOnOff(ByVal btyLoginOpen As Byte, ByVal intUserCode As Integer) As DBError Implements IUser.SetUserLoginOnOff

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@LoginOpen", SqlDbType.Int, btyLoginOpen, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstUser_SetUserLoginOnOff", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function CheckUserLogin(ByVal intUserCode As Integer) As Byte Implements IUser.CheckUserLogin
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstUser_CheckUserLogin", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllActiveUser() As System.Data.DataTable Implements IUser.SelectAllActiveUser
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstUser_All_Active", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SetUserLoginOff(ByVal intUserCode As Integer) As DBError Implements IUser.SetUserLoginOff
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstUser_ResetLogin", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    
End Class
