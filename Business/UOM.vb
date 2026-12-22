Imports Entities
Public Class UOM
    Inherits BaseBusinessComponent
    Implements IUOM


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IUOM.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstUOM_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.UOM) As DBError Implements IUOM.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@Symbol", SqlDbType.NVarChar, ent.Symbol, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DecimalPlace", SqlDbType.TinyInt, ent.DecimalPlace, ParameterDirection.Input)
            objSQLDal.AddParameter("@CalculatorRequired", SqlDbType.TinyInt, ent.CalculatorRequired, ParameterDirection.Input)
            objSQLDal.AddParameter("@CalculatorFormula", SqlDbType.Float, ent.CalculatorFormula, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstUOM_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IUOM.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstUOM_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.UOM Implements IUOM.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.UOM
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstUOM_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))

                    .Symbol = CStr(dtb.Rows(0).Item("Symbol"))
                    .DecimalPlace = CByte(dtb.Rows(0).Item("DecimalPlace"))
                    .CalculatorRequired = CByte(dtb.Rows(0).Item("CalculatorRequired"))
                    .CalculatorFormula = CDbl(dtb.Rows(0).Item("CalculatorFormula"))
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

    Public Function UpdateRecord(ByVal ent As Entities.UOM) As DBError Implements IUOM.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@Symbol", SqlDbType.NVarChar, ent.Symbol, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DecimalPlace", SqlDbType.TinyInt, ent.DecimalPlace, ParameterDirection.Input)
            objSQLDal.AddParameter("@CalculatorRequired", SqlDbType.TinyInt, ent.CalculatorRequired, ParameterDirection.Input)
            objSQLDal.AddParameter("@CalculatorFormula", SqlDbType.Float, ent.CalculatorFormula, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstUOM_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
