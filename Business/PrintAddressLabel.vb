Imports Entities
Public Class PrintAddressLabel
    Inherits BaseBusinessComponent
    Implements IPrintAddressLabel


    Public Function InsertRecord(ByVal ent As Entities.PrintAddressLabel) As DBError Implements IPrintAddressLabel.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name1", SqlDbType.NVarChar, ent.Name1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressFirst1", SqlDbType.NVarChar, ent.AddressFirst1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressSecond1", SqlDbType.NVarChar, ent.AddressSecond1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@City1", SqlDbType.NVarChar, ent.City1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PinCode1", SqlDbType.NVarChar, ent.PinCode1, ParameterDirection.Input, 6)
            objSQLDal.AddParameter("@State1", SqlDbType.NVarChar, ent.State1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Country1", SqlDbType.NVarChar, ent.Country1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MobileNo1", SqlDbType.NVarChar, ent.MobileNo1, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID1", SqlDbType.NVarChar, ent.EmailID1, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite1", SqlDbType.NVarChar, ent.WebSite1, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@Name2", SqlDbType.NVarChar, ent.Name2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressFirst2", SqlDbType.NVarChar, ent.AddressFirst2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressSecond2", SqlDbType.NVarChar, ent.AddressSecond2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@City2", SqlDbType.NVarChar, ent.City2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PinCode2", SqlDbType.NVarChar, ent.PinCode2, ParameterDirection.Input, 6)
            objSQLDal.AddParameter("@State2", SqlDbType.NVarChar, ent.State2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Country2", SqlDbType.NVarChar, ent.Country2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MobileNo2", SqlDbType.NVarChar, ent.MobileNo2, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID2", SqlDbType.NVarChar, ent.EmailID2, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite2", SqlDbType.NVarChar, ent.WebSite2, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@Name3", SqlDbType.NVarChar, ent.Name3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressFirst3", SqlDbType.NVarChar, ent.AddressFirst3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressSecond3", SqlDbType.NVarChar, ent.AddressSecond3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@City3", SqlDbType.NVarChar, ent.City3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PinCode3", SqlDbType.NVarChar, ent.PinCode3, ParameterDirection.Input, 6)
            objSQLDal.AddParameter("@State3", SqlDbType.NVarChar, ent.State3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Country3", SqlDbType.NVarChar, ent.Country3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MobileNo3", SqlDbType.NVarChar, ent.MobileNo3, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID3", SqlDbType.NVarChar, ent.EmailID3, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite3", SqlDbType.NVarChar, ent.WebSite3, ParameterDirection.Input, 50)


            objSQLDal.AddParameter("@Name4", SqlDbType.NVarChar, ent.Name4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressFirst4", SqlDbType.NVarChar, ent.AddressFirst4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressSecond4", SqlDbType.NVarChar, ent.AddressSecond4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@City4", SqlDbType.NVarChar, ent.City4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PinCode4", SqlDbType.NVarChar, ent.PinCode4, ParameterDirection.Input, 6)
            objSQLDal.AddParameter("@State4", SqlDbType.NVarChar, ent.State4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Country4", SqlDbType.NVarChar, ent.Country4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MobileNo4", SqlDbType.NVarChar, ent.MobileNo4, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID4", SqlDbType.NVarChar, ent.EmailID4, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite4", SqlDbType.NVarChar, ent.WebSite4, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@Name5", SqlDbType.NVarChar, ent.Name5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressFirst5", SqlDbType.NVarChar, ent.AddressFirst5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@AddressSecond5", SqlDbType.NVarChar, ent.AddressSecond5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@City5", SqlDbType.NVarChar, ent.City5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PinCode5", SqlDbType.NVarChar, ent.PinCode5, ParameterDirection.Input, 6)
            objSQLDal.AddParameter("@State5", SqlDbType.NVarChar, ent.State5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Country5", SqlDbType.NVarChar, ent.Country5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MobileNo5", SqlDbType.NVarChar, ent.MobileNo5, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID5", SqlDbType.NVarChar, ent.EmailID5, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite5", SqlDbType.NVarChar, ent.WebSite5, ParameterDirection.Input, 50)

            objDBError = objSQLDal.ExecuteNonQuery("mstPrintAddress_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IPrintAddressLabel.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstPrintAddress_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord() As DBError Implements IPrintAddressLabel.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objDBError = objSQLDal.ExecuteNonQuery("mstPrintAddress_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function TruncateTable(ByVal strTableName As String) As DBError Implements IPrintAddressLabel.TruncateTable
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@strTableName", SqlDbType.NVarChar, strTableName, ParameterDirection.Input, 50)
            objDBError = objSQLDal.ExecuteNonQuery("Truncate_mstAddessPrint", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
