Imports Entities

Public Class AccountLedgerPosting
    Inherits BaseBusinessComponent

    Private result As Integer

    Public Function SalesPosting(ByVal ent As Entities.SalesHeader) As DBError

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("STMLEDGER_DELETE", CommandType.StoredProcedure, False)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                Throw New ApplicationException("Delete Ledger Failed" & vbNewLine & _
                                               "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                               "ErrorDesc: " & objDBError.ErrorDesc)
                Exit Function
            End If

            Dim objAccountSetupData As New Business.AccountSetup
            'Dim objAccountSetupEnt As New Entities.AccountSetup
            Dim dtb As New DataTable

            dtb = objAccountSetupData.SelectAllRecord(ent.CompanyCode)

            'VAT POSTING
            If ent.VATAmount > 0 Then
                Dim intVATAccount As Integer
                objSQLDal = New SQLDAL

                'intVATAccount = (From p As DataRow In dtb.AsEnumerable() _
                '                Where p("AccountSetupDescCode") = AccountSetupDescCode.VATAccount _
                '                Select p("AccountCode")).Single


                Dim dv As DataView = dtb.DefaultView
                dv.RowFilter = "AccountSetupDescCode = " & AccountSetupDescCode.VATAccount
                intVATAccount = dv(0)("AccountCode")

                objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.Code, ParameterDirection.Input)
                objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
                objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNoPrefix & ent.DocumentNo & ent.DocumentNoSufix, ParameterDirection.Input, 20)
                objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
                objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, intVATAccount, ParameterDirection.Input)
                objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.VATAmount * -1, ParameterDirection.Input)
                objSQLDal.AddParameter("@NTType", SqlDbType.TinyInt, AXS_CREDIT, ParameterDirection.Input)
                objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
                objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
                objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)


                objDBError = objSQLDal.ExecuteNonQuery("STMLEDGER_ADD", CommandType.StoredProcedure, False)


            End If


            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

End Class
