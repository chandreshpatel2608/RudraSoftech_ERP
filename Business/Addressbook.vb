Imports Entities

Public Class Addressbook
    Inherits BaseBusinessComponent
    Implements IAddressBook

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IAddressBook.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstAddressBook_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.AddressBook) As DBError Implements IAddressBook.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 6)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            

            objDBError = objSQLDal.ExecuteNonQuery("mstAddressBook_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IAddressBook.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstAddressBook_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.AddressBook Implements IAddressBook.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.AddressBook
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstAddressBook_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .EmailID = CStr(dtb.Rows(0).Item("EmailID"))
                    .WebSite = CStr(dtb.Rows(0).Item("WebSite"))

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

    Public Function UpdateRecord(ByVal ent As Entities.AddressBook) As DBError Implements IAddressBook.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 6)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstAdressBook_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
