Imports Entities
Public Class PayrollDesignation
    Inherits BaseBusinessComponent
    Implements IPayrollDesignation

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IPayrollDesignation.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstPayRollDesignation_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.PayrollDesignation) As DBError Implements IPayrollDesignation.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignationName", SqlDbType.NVarChar, ent.DesignationName, ParameterDirection.Input, 50)
            objDBError = objSQLDal.ExecuteNonQuery("mstPayRollDesignation_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IPayrollDesignation.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstPayRollDesignation_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PayrollDesignation Implements IPayrollDesignation.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.PayrollDesignation
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstPayRollDesignation_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DesignationName = CStr(dtb.Rows(0).Item("DesignationName"))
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

    Public Function UpdateRecord(ByVal ent As Entities.PayrollDesignation) As DBError Implements IPayrollDesignation.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignationName", SqlDbType.NVarChar, ent.DesignationName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstPayRollDesignation_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
