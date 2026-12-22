Imports Entities
Public Interface IUser
    Function InsertRecord(ByVal ent As Entities.User) As DBError
    Function UpdateRecord(ByVal ent As Entities.User) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.User
    Function SelectAllRecord() As DataTable
    Function SelectAllRecordForHelp() As DataTable
    Function CheckUserIDPassword(ByVal strUserID As String, ByVal strPassword As String) As Integer
    Function SetUserLoginOnOff(ByVal btyLoginOpen As Byte, ByVal intUserCode As Integer) As DBError
    Function CheckUserLogin(ByVal intUserCode As Integer) As Byte
    Function SelectAllActiveUser() As DataTable
    Function SetUserLoginOff(ByVal intUserCode As Integer) As DBError
End Interface
