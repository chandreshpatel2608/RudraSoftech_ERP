Imports Entities
Public Class BankMaster
    Inherits BaseBusinessComponent
    Implements IBankMaster

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IBankMaster.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("MSTBANK_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function InsertRecord(ByVal ent As Entities.BankMaster) As DBError Implements IBankMaster.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_MASTER, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@AccountNo", SqlDbType.NVarChar, ent.AccountNo, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@AccountType", SqlDbType.NVarChar, ent.AccountType, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@Branch", SqlDbType.NVarChar, ent.Branch, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("MSTBANK_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IBankMaster.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("MSTBANK_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.BankMaster Implements IBankMaster.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.BankMaster
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("MSTBANK_SINGLE", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .AccountNo = CStr(dtb.Rows(0).Item("AccountNo"))
                    .AccountType = CStr(dtb.Rows(0).Item("AccountType"))
                    .Branch = CStr(dtb.Rows(0).Item("Branch"))

                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))

                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))

                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .EmailID = CStr(dtb.Rows(0).Item("EmailID"))
                    .WebSite = CStr(dtb.Rows(0).Item("WebSite"))
                    .CardSwapPercentage = CDbl(dtb.Rows(0).Item("CardSwapPercentage"))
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

    Public Function UpdateRecord(ByVal ent As Entities.BankMaster) As DBError Implements IBankMaster.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@AccountNo", SqlDbType.NVarChar, ent.AccountNo, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@AccountType", SqlDbType.NVarChar, ent.AccountType, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@Branch", SqlDbType.NVarChar, ent.Branch, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("MSTBANK_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function


    Public Function SelectBankDetailsByName(ByVal strName As String) As Entities.BankMaster Implements IBankMaster.SelectBankDetailsByName
        Dim dtb As New DataTable
        Dim ent As New Entities.BankMaster
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, strName, ParameterDirection.Input, 100)
            dtb = objSQLDal.ExecuteDataTable("mstBank_SelectAllByName", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent

                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))

                    .AccountNo = CStr(dtb.Rows(0).Item("AccountNo"))
                    .AccountType = CStr(dtb.Rows(0).Item("AccountType"))
                    .Branch = CStr(dtb.Rows(0).Item("Branch"))

                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))

                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))

                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .EmailID = CStr(dtb.Rows(0).Item("EmailID"))
                    .WebSite = CStr(dtb.Rows(0).Item("WebSite"))
                    .CardSwapPercentage = CDbl(dtb.Rows(0).Item("CardSwapPercentage"))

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

End Class

