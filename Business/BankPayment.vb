Imports Entities

Public Class BankPayment
    Inherits BaseBusinessComponent
    Implements IBankPayment


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IBankPayment.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("BankPayment_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.BankPayment, ByVal intBankChargesAccount As Integer, ByVal intBadDebtsAccount As Integer) As DBError Implements IBankPayment.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankCode", SqlDbType.Int, ent.BankCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChequeDate", SqlDbType.DateTime, ent.ChequeDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChequeCode", SqlDbType.Int, ent.ChequeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChequeNo", SqlDbType.NVarChar, ent.ChequeNo, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 8)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Mode", SqlDbType.TinyInt, ent.Mode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankCharges", SqlDbType.Float, ent.BankCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankChargesAccount", SqlDbType.Int, intBankChargesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@KasarAmount", SqlDbType.Float, ent.KasarAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, intBadDebtsAccount, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("BankPayment_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IBankPayment.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("BankPayment_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer Implements IBankPayment.SelectMaxBillNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranBankEntry_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.BankPayment Implements IBankPayment.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.BankPayment
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("BankPayment_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .AccountCode = CInt(dtb.Rows(0).Item("AccountCode"))
                    .Amount = CDbl(dtb.Rows(0).Item("Amount"))
                    .BankCode = CInt(dtb.Rows(0).Item("BankCode"))
                    .ChequeCode = CInt(dtb.Rows(0).Item("ChequeCode"))
                    .ChequeDate = CDate(dtb.Rows(0).Item("ChequeDate"))
                    .ChequeNo = CStr(dtb.Rows(0).Item("ChequeNo"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .Mode = CByte(dtb.Rows(0).Item("Mode"))
                    .BankCharges = CDbl(dtb.Rows(0).Item("BankCharges"))
                    .KasarAmount = CDbl(dtb.Rows(0).Item("KasarAmount"))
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

    Public Function UpdateRecord(ByVal ent As Entities.BankPayment, ByVal intBankChargesAccount As Integer, ByVal intBadDebtsAccount As Integer) As DBError Implements IBankPayment.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 15)

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankCode", SqlDbType.Int, ent.BankCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@ChequeDate", SqlDbType.DateTime, ent.ChequeDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChequeCode", SqlDbType.Int, ent.ChequeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChequeNo", SqlDbType.NVarChar, ent.ChequeNo, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input)

            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Mode", SqlDbType.TinyInt, ent.Mode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankCharges", SqlDbType.Float, ent.BankCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankChargesAccount", SqlDbType.Float, intBankChargesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@KasarAmount", SqlDbType.Float, ent.KasarAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, intBadDebtsAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("BankPayment_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError Implements IBankPayment.UpdateDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, intCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, strDocumentNo, ParameterDirection.Input, 25)
            objDBError = objSQLDal.ExecuteNonQuery("BankPayment_UpdateDocumentNo", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
