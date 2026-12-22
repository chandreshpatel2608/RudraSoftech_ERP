Imports Entities
Public Class SetupInfo
    Inherits BaseBusinessComponent
    Implements ISetupInfo

    Public Function InsertRecord(ByVal ent As Entities.SetupInfo) As DBError Implements ISetupInfo.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@AMCAmount", SqlDbType.Float, ent.AMCAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AMCDueDate", SqlDbType.DateTime, ent.AMCDueDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@AMCPercentage", SqlDbType.TinyInt, ent.AMCPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AMCReceived", SqlDbType.TinyInt, ent.AMCReceived, ParameterDirection.Input)
            objSQLDal.AddParameter("@SetupAmount", SqlDbType.Float, ent.SetupAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SetupDate", SqlDbType.DateTime, ent.SetupDate, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("stmSetupInfo_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements ISetupInfo.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("stmSetupInfo_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.SetupInfo) As DBError Implements ISetupInfo.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try


            objSQLDal.AddParameter("@AMCAmount", SqlDbType.Float, ent.AMCAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AMCDueDate", SqlDbType.DateTime, ent.AMCDueDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@AMCPercentage", SqlDbType.TinyInt, ent.AMCPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AMCReceived", SqlDbType.TinyInt, ent.AMCReceived, ParameterDirection.Input)
            objSQLDal.AddParameter("@SetupAmount", SqlDbType.Float, ent.SetupAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SetupDate", SqlDbType.DateTime, ent.SetupDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("stmSetupInfo_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
