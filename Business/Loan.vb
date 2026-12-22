Imports Entities
Public Class Loan
    Inherits BaseBusinessComponent
    Implements ILoan
    Public Function SelectMaxLoanID() As Integer Implements ILoan.SelectMaxLoanID
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objDBError = objSQLDal.ExecuteNonQuery("tranLoan_GetMaxLoanID", CommandType.StoredProcedure, True)
            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ILoan.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranLoan_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Loan) As DBError Implements ILoan.InsertRecord 
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmployeeCode", SqlDbType.Int, ent.EmployeeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DepartmentCode", SqlDbType.Int, ent.DepartmentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LoanType", SqlDbType.VarChar, ent.LoanType, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@LoanAmount", SqlDbType.Decimal, ent.LoanAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@StartDate", SqlDbType.DateTime, ent.StartDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EndDate", SqlDbType.DateTime, ent.EndDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@MonthlyDeduction", SqlDbType.Int, ent.MonthlyDeduction, ParameterDirection.Input)
            objSQLDal.AddParameter("@Description", SqlDbType.VarChar, ent.Description, ParameterDirection.Input, 150)
            objSQLDal.AddParameter("@Status", SqlDbType.VarChar, ent.Status, ParameterDirection.Input, 150)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 8)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@LoanAccount", SqlDbType.Int, ent.Loanaccount, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranLoan_Add", CommandType.StoredProcedure, True)
            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ILoan.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranLoan_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Loan Implements ILoan.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Loan
        Dim objSQLDal As New SQLDAL 
        Try 
            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranLoan_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = Convert.ToInt32(dtb.Rows(0).Item("Code"))
                    .Description = CStr(dtb.Rows(0).Item("Description"))
                    .CompanyCode = Convert.ToInt32(dtb.Rows(0).Item("CompanyCode"))
                    .DepartmentCode = Convert.ToInt32(dtb.Rows(0).Item("DepartmentCode"))
                    .EmployeeCode = Convert.ToInt32(dtb.Rows(0).Item("EmployeeCode"))
                    .EndDate = Convert.ToDateTime(dtb.Rows(0).Item("EndDate"))
                    .StartDate = Convert.ToDateTime(dtb.Rows(0).Item("StartDate"))
                    .LoanAmount = Convert.ToDouble(dtb.Rows(0).Item("LoanAmount"))
                    .LoanType = CStr(dtb.Rows(0).Item("LoanType"))
                    .DocumentDate = Convert.ToDateTime(dtb.Rows(0).Item("DocumentDate"))
                    .MonthlyDeduction = Convert.ToInt32(dtb.Rows(0).Item("MonthlyDeduction"))
                    .Status = CStr(dtb.Rows(0).Item("Status"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Loan) As DBError Implements ILoan.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input) 
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DepartmentCode", SqlDbType.Int, ent.DepartmentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmployeeCode", SqlDbType.Int, ent.EmployeeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LoanAmount", SqlDbType.Float, ent.LoanAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@StartDate", SqlDbType.DateTime, ent.StartDate, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@EndDate", SqlDbType.DateTime, ent.EndDate, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Description", SqlDbType.VarChar, ent.Description, ParameterDirection.Input, 150)
            objSQLDal.AddParameter("@LoanType", SqlDbType.VarChar, ent.LoanType, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MonthlyDeduction", SqlDbType.Int, ent.MonthlyDeduction, ParameterDirection.Input)
            objSQLDal.AddParameter("@Status", SqlDbType.VarChar, ent.Status, ParameterDirection.Input, 150)
            objSQLDal.AddParameter("@LoanAccount", SqlDbType.Int, ent.Loanaccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input) 
            objDBError = objSQLDal.ExecuteNonQuery("tranLoan_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class 