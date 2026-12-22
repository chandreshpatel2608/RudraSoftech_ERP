Imports Entities
Public Class Worker

    Inherits BaseBusinessComponent
    Implements IWorker

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IWorker.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstWorker_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Worker) As DBError Implements IWorker.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_MASTER, ParameterDirection.Input)

            objSQLDal.AddParameter("@UDFCode", SqlDbType.NVarChar, ent.UDFCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ProcessCode", SqlDbType.Int, ent.ProcessCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DefaultLabourCharge", SqlDbType.Float, ent.DefaultLabourCharge, ParameterDirection.Input)

            objSQLDal.AddParameter("@ManagePayroll", SqlDbType.TinyInt, ent.ManagePayroll, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalaryType", SqlDbType.TinyInt, ent.SalaryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InTime", SqlDbType.DateTime, ent.InTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutTime", SqlDbType.DateTime, ent.OutTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstWorker_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IWorker.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstWorker_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IWorker.SelectRecordForHelp
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstWorker_Help", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Worker Implements IWorker.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Worker
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstWorker_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))

                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))
                    .UDFCode = CStr(dtb.Rows(0).Item("UDFCode"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityCode = CInt(dtb.Rows(0).Item("CityCode"))
                    .PinCode = CStr(dtb.Rows(0).Item("PinCode"))
                    .PhoneNo = CStr(dtb.Rows(0).Item("PhoneNo"))
                    .MobileNo = CStr(dtb.Rows(0).Item("MobileNo"))
                    .EmailID = CStr(dtb.Rows(0).Item("EmailID"))
                    .WebSite = CStr(dtb.Rows(0).Item("WebSite"))
                    .ProcessCode = CInt(dtb.Rows(0).Item("ProcessCode"))
                    .DefaultLabourCharge = CDbl(dtb.Rows(0).Item("DefaultLabourCharge"))

                    .ManagePayroll = CByte(dtb.Rows(0).Item("ManagePayroll"))
                    .SalaryType = CByte(dtb.Rows(0).Item("SalaryType"))
                    .InTime = CDate(dtb.Rows(0).Item("InTime"))
                    .OutTime = CDate(dtb.Rows(0).Item("OutTime"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Worker) As DBError Implements IWorker.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityCode", SqlDbType.Int, ent.CityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PinCode", SqlDbType.NVarChar, ent.PinCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@PhoneNo", SqlDbType.NVarChar, ent.PhoneNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@MobileNo", SqlDbType.NVarChar, ent.MobileNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EmailID", SqlDbType.NVarChar, ent.EmailID, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WebSite", SqlDbType.NVarChar, ent.WebSite, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ProcessCode", SqlDbType.Int, ent.ProcessCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DefaultLabourCharge", SqlDbType.Float, ent.DefaultLabourCharge, ParameterDirection.Input)

            objSQLDal.AddParameter("@ManagePayroll", SqlDbType.TinyInt, ent.ManagePayroll, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalaryType", SqlDbType.TinyInt, ent.SalaryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InTime", SqlDbType.DateTime, ent.InTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutTime", SqlDbType.DateTime, ent.OutTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstWorker_Update", CommandType.StoredProcedure, False)

            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxCode() As Integer Implements IWorker.SelectMaxCode
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objDBError = objSQLDal.ExecuteNonQuery("mstWorker_GetMaxCode", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
