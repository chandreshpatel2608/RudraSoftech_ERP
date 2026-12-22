Imports Entities
Public Class GeneralExpence
    Inherits BaseBusinessComponent
    Implements IGeneralExpence

    Public Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError Implements IGeneralExpence.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranExpenceEntry_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.GeneralExpence) As DBError Implements IGeneralExpence.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ExpenceAccountCode", SqlDbType.Int, ent.ExpenceAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceDate", SqlDbType.DateTime, CDate(ent.ReferenceDate), ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, ent.VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, ent.AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TAXAmount", SqlDbType.Int, ent.TAXAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Percentage", SqlDbType.Int, ent.Percentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranExpenceEntry_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intYearCode As Integer, ByVal btyEntryType As Byte) As System.Data.DataTable Implements IGeneralExpence.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@btyEntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            '

            Return objSQLDal.ExecuteDataTable("tranExpenceEntry_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer Implements IGeneralExpence.SelectMaxBillNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranExpenceEntry_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GeneralExpence Implements IGeneralExpence.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.GeneralExpence
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranExpenceEntry_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .AccountCode = CInt(dtb.Rows(0).Item("AccountCode"))
                    .Amount = CDbl(dtb.Rows(0).Item("Amount"))
                    .ExpenceAccountCode = CInt(dtb.Rows(0).Item("ExpenceAccountCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .ReferenceDate = CDate(dtb.Rows(0).Item("ReferenceDate"))
                    .ReferenceNo = CStr(dtb.Rows(0).Item("ReferenceNo"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .TAXAmount = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .Percentage = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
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

    Public Function UpdateRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.GeneralExpence) As DBError Implements IGeneralExpence.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceDate", SqlDbType.DateTime, ent.ReferenceDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ExpenceAccountCode", SqlDbType.Int, ent.ExpenceAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, ent.VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, ent.AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TAXAmount", SqlDbType.Int, ent.TAXAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Percentage", SqlDbType.Int, ent.Percentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranExpenceEntry_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError Implements IGeneralExpence.UpdateDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, intCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, strDocumentNo, ParameterDirection.Input, 25)
            objDBError = objSQLDal.ExecuteNonQuery("Expense_UpdateDocumentNo", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
