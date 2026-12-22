Imports Entities
Public Class PayrollHeader
    Inherits BaseBusinessComponent
    Implements IPayrollHeader


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IPayrollHeader.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("PayrollHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.PayrollHeader, ByVal intSalaryAccount As Integer) As DBError Implements IPayrollHeader.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BasicSalary", SqlDbType.Float, ent.BasicSalary, ParameterDirection.Input)
            objSQLDal.AddParameter("@ESI", SqlDbType.Float, ent.ESI, ParameterDirection.Input)
            objSQLDal.AddParameter("@Upad", SqlDbType.Float, ent.Upad, ParameterDirection.Input)
            objSQLDal.AddParameter("@Loan", SqlDbType.Float, ent.Loan, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@SalaryType", SqlDbType.TinyInt, ent.SalaryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkingDays", SqlDbType.Int, ent.WorkingDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkingHours", SqlDbType.Float, ent.WorkingHours, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalaryAccount", SqlDbType.Int, intSalaryAccount, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("PayrollHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IPayrollHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.NVarChar, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PayrollHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer Implements IPayrollHeader.SelectMaxBillNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("PayrollHeader_GetMaxDocumentNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PayrollHeader Implements IPayrollHeader.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.PayrollHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("PayrollHeader_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .AccountCode = CInt(dtb.Rows(0).Item("AccountCode"))
                    .BasicSalary = CDbl(dtb.Rows(0).Item("BasicSalary"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .FromDate = CDate(dtb.Rows(0).Item("FromDate"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .SalaryType = CByte(dtb.Rows(0).Item("SalaryType"))
                    .ToDate = CDate(dtb.Rows(0).Item("ToDate"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .WorkingDays = CInt(dtb.Rows(0).Item("WorkingDays"))
                    .WorkingHours = CDbl(dtb.Rows(0).Item("WorkingHours"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))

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

    Public Function UpdateRecord(ByVal ent As Entities.PayrollHeader, ByVal intSalaryAccount As Integer) As DBError Implements IPayrollHeader.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, ent.FromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@SalaryType", SqlDbType.TinyInt, ent.SalaryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, ent.ToDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkingDays", SqlDbType.Int, ent.WorkingDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkingHours", SqlDbType.Float, ent.WorkingHours, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("PayrollHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function GetSalaryData(ByVal datFromDate As Date, ByVal datToDate As Date, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IPayrollHeader.GetSalaryData
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, datToDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PayrollSalary_GetData", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function GetDataForPosting(ByVal datFromDate As Date, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IPayrollHeader.GetDataForPosting
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PayrollSalary_GetDataForPosting", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
