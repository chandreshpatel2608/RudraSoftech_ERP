Imports Entities
Public Class Inquiry 
    Inherits BaseBusinessComponent
    Implements IInquiry

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IInquiry.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstInquiry_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Inquiry) As DBError Implements IInquiry.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50) 
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50) 
            objSQLDal.AddParameter("@Company", SqlDbType.NVarChar, ent.Company, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@InqFor", SqlDbType.NVarChar, ent.InqFor, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@notes", SqlDbType.NVarChar, ent.notes, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@reply", SqlDbType.NVarChar, ent.reply, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@status", SqlDbType.NVarChar, ent.status, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@suggesion", SqlDbType.NVarChar, ent.suggesion, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstInquiry_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IInquiry.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstInquiry_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Inquiry Implements IInquiry.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Inquiry
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstInquiry_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))

                    .Name = CStr(dtb.Rows(0).Item("Name"))


                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))


                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))


                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))

                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .InqFor = CStr(dtb.Rows(0).Item("InqFor"))
                    .suggesion = CStr(dtb.Rows(0).Item("suggesion"))
                    .reply = CStr(dtb.Rows(0).Item("reply"))
                    .notes = CStr(dtb.Rows(0).Item("notes"))
                    .status = CStr(dtb.Rows(0).Item("status"))
                    .Company = CStr(dtb.Rows(0).Item("Company"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Inquiry) As DBError Implements IInquiry.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)


            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Company", SqlDbType.NVarChar, ent.Company, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@InqFor", SqlDbType.NVarChar, ent.InqFor, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@notes", SqlDbType.NVarChar, ent.notes, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@reply", SqlDbType.NVarChar, ent.reply, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@status", SqlDbType.NVarChar, ent.status, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@suggesion", SqlDbType.NVarChar, ent.suggesion, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstInquiry_Update", CommandType.StoredProcedure, False)

            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllInquiryForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IInquiry.SelectAllInquiryForHelp
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstInquiry_Help", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
