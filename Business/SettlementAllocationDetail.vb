Imports Entities
Public Class SettlementAllocationDetail

    Inherits BaseBusinessComponent
    Implements ISettlementAllocationDetail

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ISettlementAllocationDetail.DeleteRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstSettlementAllocationDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function InsertRecord(ByVal ent As Entities.SettlementAllocationDetail) As DBError Implements ISettlementAllocationDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@AgainstCode", SqlDbType.Int, ent.AgainstCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgainstVoucherTypeCode", SqlDbType.Int, ent.AgainstVoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@KasarAmount", SqlDbType.Float, ent.KasarAmount, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstSettlementAllocationDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal HeaderCode As Integer, ByVal VoucherTypeCode As Integer) As System.Data.DataTable Implements ISettlementAllocationDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, VoucherTypeCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstSettlementAllocationDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SettlementAllocationDetail Implements ISettlementAllocationDetail.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.SettlementAllocationDetail
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstSettlementAllocationDetail_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .HeaderCode = CInt(dtb.Rows(0).Item("HeaderCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .AgainstCode = CInt(dtb.Rows(0).Item("AgainstCode"))
                    .AgainstVoucherTypeCode = CInt(dtb.Rows(0).Item("AgainstVoucherTypeCode"))
                    .Amount = CDbl(dtb.Rows(0).Item("Amount"))
                    .KasarAmount = CDbl(dtb.Rows(0).Item("KasarAmount"))
                End With
                Return ent
            End If

            Return Nothing

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
            dtb = Nothing
        End Try
    End Function

    'Public Function DeleteAllTempSettleBill(ByVal intUserCode As Integer) As DBError Implements ISettlementAllocationDetail.DeleteAllTempSettleBill
    '    Dim objSQLDal As New SQLDAL
    '    Dim objDBError As New DBError
    '    Try

    '        objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

    '        objDBError = objSQLDal.ExecuteNonQuery("tmpSettleBillAll_Delete", CommandType.StoredProcedure, False)

    '        Return objDBError

    '    Catch ex As Exception
    '        Throw New ApplicationException(ex.Message)
    '    Finally
    '        objSQLDal = Nothing
    '    End Try

    'End Function

    'Public Function DeleteTempSettleBill(ByVal intBillCode As Integer, ByVal intUserCode As Integer) As DBError Implements ISettlementAllocationDetail.DeleteTempSettleBill
    '    Dim objSQLDal As New SQLDAL
    '    Dim objDBError As New DBError
    '    Try

    '        objSQLDal.AddParameter("@BillCode", SqlDbType.Int, intBillCode, ParameterDirection.Input)
    '        objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

    '        objDBError = objSQLDal.ExecuteNonQuery("tmpSettleBill_Delete", CommandType.StoredProcedure, False)

    '        Return objDBError

    '    Catch ex As Exception
    '        Throw New ApplicationException(ex.Message)
    '    Finally
    '        objSQLDal = Nothing
    '    End Try
    'End Function

    'Public Function InsertTempSettleBill(ByVal intVoucherTypeCode As Integer, ByVal intBillCode As Integer, ByVal dblAmount As Double, ByVal intUserCode As Integer) As DBError Implements ISettlementAllocationDetail.InsertTempSettleBill
    '    Dim objSQLDal As New SQLDAL
    '    Dim objDBError As New DBError
    '    Try

    '        objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)
    '        objSQLDal.AddParameter("@BillCode", SqlDbType.Int, intBillCode, ParameterDirection.Input)
    '        objSQLDal.AddParameter("@Amount", SqlDbType.Float, dblAmount, ParameterDirection.Input)
    '        objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

    '        objDBError = objSQLDal.ExecuteNonQuery("tmpSettleBill_Add", CommandType.StoredProcedure, False)

    '        Return objDBError

    '    Catch ex As Exception
    '        Throw New ApplicationException(ex.Message)
    '    Finally
    '        objSQLDal = Nothing
    '    End Try
    'End Function

    Public Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError Implements ISettlementAllocationDetail.DeleteSingleRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstSettlementAllocationDetail_DeleteSingle", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class

