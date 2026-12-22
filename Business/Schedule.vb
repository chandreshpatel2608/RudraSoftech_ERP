Imports Demo.Data
Imports Demo.Entities
Public Class Schedule
    Inherits BaseBusinessComponent
    Implements ISchedule

    Private result As Integer
    Private oData As New Data.City

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ISchedule.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("MSTSCHEDULE_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Schedule) As DBError Implements ISchedule.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@UDFCode", SqlDbType.NVarChar, ent.UDFCode, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@UnderCode", SqlDbType.Int, ent.UnderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FixCode", SqlDbType.TinyInt, ent.FixCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("MSTSCHEDULE_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements ISchedule.SelectAllRecord
        Dim params As New SqlSelect
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("MSTSCHEDULE_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Schedule Implements ISchedule.SelectSingleRecord
        Dim params As New SqlSelect
        Dim dtb As New DataTable
        Dim ent As New Entities.Schedule
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("MSTSCHEDULE_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .UDFCode = CStr(dtb.Rows(0).Item("UDFCode"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .UnderCode = CInt(dtb.Rows(0).Item("UnderCode"))
                    .FixCode = CByte(dtb.Rows(0).Item("FixCode"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Schedule) As DBError Implements ISchedule.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@UDFCode", SqlDbType.NVarChar, ent.UDFCode, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@UnderCode", SqlDbType.Int, ent.UnderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FixCode", SqlDbType.TinyInt, ent.FixCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("MSTSCHEDULE_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
End Class
