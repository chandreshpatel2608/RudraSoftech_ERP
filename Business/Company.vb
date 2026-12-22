Imports Entities
Public Class Company
    Inherits BaseBusinessComponent
    Implements ICompany

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ICompany.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstCompany_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Company) As DBError Implements ICompany.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 20)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@STNo", SqlDbType.NVarChar, ent.STNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CSTNo", SqlDbType.NVarChar, ent.CSTNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@SalesBillFileName", SqlDbType.NVarChar, ent.SalesBillFileName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@PrintMode", SqlDbType.TinyInt, ent.PrintMode, ParameterDirection.Input)
            objSQLDal.AddParameter("@WholeSaleBillFileName", SqlDbType.NVarChar, ent.WholeSaleBillFileName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@PanNo", SqlDbType.NVarChar, ent.PanNo, ParameterDirection.Input, 25)
            objDBError = objSQLDal.ExecuteNonQuery("mstCompany_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(Optional ByVal blnSubComp As Boolean = False) As System.Data.DataTable Implements ICompany.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            If blnSubComp = True Then
                Return objSQLDal.ExecuteDataTable("mstSubCompany_All", CommandType.StoredProcedure)
            Else
                Return objSQLDal.ExecuteDataTable("mstCompany_All", CommandType.StoredProcedure)
            End If 
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Company Implements ICompany.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Company
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstCompany_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent

                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .EmailID = CStr(dtb.Rows(0).Item("EmailID"))
                    .WebSite = CStr(dtb.Rows(0).Item("WebSite"))
                    .STNo = CStr(dtb.Rows(0).Item("STNo"))
                    .CSTNo = CStr(dtb.Rows(0).Item("CSTNo"))
                    .SalesBillFileName = CStr(dtb.Rows(0).Item("SalesBillFileName"))
                    .PrintMode = CByte(dtb.Rows(0).Item("PrintMode"))
                    .WholeSaleBillFileName = CStr(dtb.Rows(0).Item("WholeSaleBillFileName"))
                    .PanNo = CStr(dtb.Rows(0).Item("PanNo"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Company) As DBError Implements ICompany.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@STNo", SqlDbType.NVarChar, ent.STNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@CSTNo", SqlDbType.NVarChar, ent.CSTNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@SalesBillFileName", SqlDbType.NVarChar, ent.SalesBillFileName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@PrintMode", SqlDbType.TinyInt, ent.PrintMode, ParameterDirection.Input)
            objSQLDal.AddParameter("@WholeSaleBillFileName", SqlDbType.NVarChar, ent.WholeSaleBillFileName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@PanNo", SqlDbType.NVarChar, ent.PanNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstCompany_Update", CommandType.StoredProcedure, False)

            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try


    End Function

    Public Function SelectCompanyDetailsByName(ByVal strName As String) As Entities.Company Implements ICompany.SelectCompanyDetailsByName

        Dim dtb As New DataTable
        Dim ent As New Entities.Company
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, strName, ParameterDirection.Input, 100)
            dtb = objSQLDal.ExecuteDataTable("mstCompany_SelectAllByName", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent

                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))

                    .Name = CStr(dtb.Rows(0).Item("Name"))

                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))

                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))

                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .EmailID = CStr(dtb.Rows(0).Item("EmailID"))

                    .WebSite = CStr(dtb.Rows(0).Item("WebSite"))
                    .STNo = CStr(dtb.Rows(0).Item("STNo"))
                    .CSTNo = CStr(dtb.Rows(0).Item("CSTNo"))
                    .PrintMode = CByte(dtb.Rows(0).Item("PrintMode"))
                    .PanNo = CStr(dtb.Rows(0).Item("PanNo"))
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
