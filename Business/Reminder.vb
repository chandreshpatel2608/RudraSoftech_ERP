Imports Entities
Public Class Reminder
    Inherits BaseBusinessComponent
    Implements IReminder

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IReminder.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstReminder_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Reminder) As DBError Implements IReminder.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@ReminderDate", SqlDbType.DateTime, ent.ReminderDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReminderTime", SqlDbType.DateTime, ent.ReminderTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@Subject", SqlDbType.NVarChar, ent.Subject, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Description", SqlDbType.NVarChar, ent.Description, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@Status", SqlDbType.TinyInt, ent.Status, ParameterDirection.Input)
            objSQLDal.AddParameter("@Priority", SqlDbType.TinyInt, ent.Priority, ParameterDirection.Input)
            objSQLDal.AddParameter("@Usercode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstReminder_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IReminder.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstReminder_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Reminder Implements IReminder.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Reminder
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstReminder_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Description = CStr(dtb.Rows(0).Item("Description"))
                    .Priority = CByte(dtb.Rows(0).Item("Priority"))
                    .ReminderDate = CDate(dtb.Rows(0).Item("ReminderDate"))
                    .ReminderTime = CDate(dtb.Rows(0).Item("ReminderTime"))
                    .Status = CByte(dtb.Rows(0).Item("Status"))
                    .Subject = CStr(dtb.Rows(0).Item("Subject"))
                    .UserCode = CInt(dtb.Rows(0).Item("Usercode"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Reminder) As DBError Implements IReminder.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try


            objSQLDal.AddParameter("@ReminderDate", SqlDbType.DateTime, ent.ReminderDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReminderTime", SqlDbType.DateTime, ent.ReminderTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@Subject", SqlDbType.NVarChar, ent.Subject, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Description", SqlDbType.NVarChar, ent.Description, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@Status", SqlDbType.TinyInt, ent.Status, ParameterDirection.Input)
            objSQLDal.AddParameter("@Priority", SqlDbType.TinyInt, ent.Priority, ParameterDirection.Input)
            objSQLDal.AddParameter("@Usercode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstReminder_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
End Class
