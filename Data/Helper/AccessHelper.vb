
'AccessHelper ver. 1.0.0.0 (beta)
'---------------------------------------------------------------

#Region " Imports "
Imports System.Data
Imports System.Data.OleDb
Imports System.Xml
Imports System.Text
#End Region

Public NotInheritable Class AccessHelper

#Region " Private Utility Methods & Constructors "

    ' This method opens (if necessary) and assigns a connection,  commandText to the provided command.
    ' Parameters:
    ' -command - the OleDbCommand to be prepared
    ' -connection - a valid OleDbConnection, on which to execute this command
    ' -commandText - valid SQL Statement

    Public Enum AccessCommand
        [Text]
        [Query]
    End Enum

    Const QuerySize As Integer = 1000

    Private Shared Sub PrepareCommand(ByVal command As OleDbCommand, _
                                      ByVal connection As OleDbConnection, _
                                      ByVal commandType As CommandType, _
                                      ByVal commandText As String, _
                                      ByRef mustCloseConnection As Boolean)

        If (command Is Nothing) Then Throw New ArgumentNullException("command")
        If (commandText Is Nothing OrElse commandText.Length = 0) Then Throw New ArgumentNullException("commandText")

        ' If the provided connection is not open, we will open it
        If connection.State <> ConnectionState.Open Then
            connection.Open()
            mustCloseConnection = True
        Else
            mustCloseConnection = False
        End If

        ' Associate the connection with the command
        command.Connection = connection

        ' Set the command text (stored procedure name or SQL statement)
        command.CommandText = commandText

        ' Set the command type
        command.CommandType = commandType

        Return
    End Sub ' PrepareCommand

    ' This method construct SQL Select from provided parameters

    Private Shared Function PrepareSQLSelect(ByVal strSQL As SQLSelect) As String

        If (strSQL Is Nothing) Then
            Throw New ArgumentNullException("strSQL")
        Else
            If strSQL.TableName = "" Then
                Throw New ArgumentNullException("strSQL.TableName")
            End If
        End If

        'create SQL Select
        Dim str As New StringBuilder(QuerySize)
        With strSQL
            If .FieldName <> "" Then
                str.Append("SELECT ")
                str.Append(.FieldName)
                str.Append(" FROM ")
                str.Append(.TableName)
            Else
                str.Append("SELECT * FROM ")
                str.Append(.TableName)
            End If

            If .Join <> "" Then
                str.Append(.Join)
            End If

            If .CmdWhere <> "" Then
                str.Append(" WHERE ")
                str.Append(.CmdWhere)
            End If
            If .SortBy <> "" Then
                str.Append(" ORDER BY ")
                str.Append(.SortBy)
            End If
        End With
        Return str.ToString

    End Function 'PrepareSQLSelect

    ' This method construct SQL Insert from provided parameters

    Private Shared Function PrepareSQLInsert(ByVal tableName As String, ByVal params() As AccessParameter) As String

        If (params Is Nothing) Then Throw New ArgumentNullException("params")
        If (tableName Is Nothing OrElse tableName.Length = 0) Then Throw New ArgumentNullException("params")

        'create SQL Insert
        Dim i As Integer
        Dim n As Integer = params.Length - 1
        Dim str As New StringBuilder(QuerySize)
        str.Append("INSERT INTO " & tableName & " (")
        'loop param name
        For i = 0 To n
            With params(i)
                str.Append(.Name)
                If i = n Then
                    str.Append(") VALUES (")
                Else
                    str.Append(", ")
                End If
            End With
        Next
        'loop param value
        For i = 0 To n
            With params(i)
                If .Type = AccessParameter.AccessType.Text Or _
                   .Type = AccessParameter.AccessType.Memo Or _
                   .Type = AccessParameter.AccessType.DateTime Then
                    str.Append("'" & .Value & "'")
                Else
                    str.Append(CStr(.Value))
                End If
                If i = n Then
                    str.Append(")")
                Else
                    str.Append(", ")
                End If
            End With
        Next
        Return str.ToString

    End Function 'PrepareSQLInsert

    ' This method construct SQL Update from provided parameters

    Private Shared Function PrepareSQLUpdate(ByVal tableName As String, ByVal params() As AccessParameter, ByVal cmdWhere As String) As String

        If (params Is Nothing) Then Throw New ArgumentNullException("params")
        If (tableName Is Nothing OrElse tableName.Length = 0) Then Throw New ArgumentNullException("params")
        If (cmdWhere Is Nothing OrElse cmdWhere.Length = 0) Then Throw New ArgumentNullException("cmdWhere")

        'create SQL Update
        Dim i As Integer
        Dim n As Integer = params.Length - 1
        Dim str As New StringBuilder(QuerySize)
        str.Append("UPDATE " & tableName & " SET ")
        'loop param name
        For i = 0 To n
            With params(i)
                str.Append(.Name & " = ")
                If .Type = AccessParameter.AccessType.Text Or _
                   .Type = AccessParameter.AccessType.Memo Or _
                   .Type = AccessParameter.AccessType.DateTime Then
                    str.Append("'" & .Value & "'")
                Else
                    str.Append(CStr(.Value))
                End If
                If i < n Then
                    str.Append(", ")
                End If
            End With
        Next
        'where clause
        str.Append(" WHERE " & cmdWhere)

        Return str.ToString

    End Function 'PrepareSQLUpdate

    ' This method construct SQL Delete from provided parameters

    Private Shared Function PrepareSQLDelete(ByVal tableName As String, ByVal cmdWhere As String) As String

        If (tableName Is Nothing OrElse tableName.Length = 0) Then Throw New ArgumentNullException("params")
        If (cmdWhere Is Nothing OrElse cmdWhere.Length = 0) Then Throw New ArgumentNullException("cmdWhere")

        'create SQL Delete
        Dim str As New StringBuilder(QuerySize)
        str.Append("DELETE FROM " & tableName & " WHERE " & cmdWhere)

        Return str.ToString

    End Function 'PrepareSQLDelete

    Private Shared Function PrepareSQLTruncate(ByVal tableName As String) As String

        If (tableName Is Nothing OrElse tableName.Length = 0) Then Throw New ArgumentNullException("params")

        'create SQL Truncate
        Dim str As New StringBuilder(QuerySize)
        str.Append("Truncate Table " & tableName)

        Return str.ToString

    End Function 'PrepareSQLDelete


#End Region

#Region " ExecuteReader "

    ' this enum is used to indicate whether the connection was provided by the caller, or created by AccessHelper, so that
    ' we can set the appropriate CommandBehavior when calling ExecuteReader()
    Private Enum OleDbConnectionOwnership
        ' Connection is owned and managed by AccessHelper
        Internal
        ' Connection is owned and managed by the caller
        [External]
    End Enum ' OleDbConnectionOwnership

    ' Execute a OleDbCommand (that returns a resultset) against the database specified in the connection string 
    ' using the provided parameters.

    Private Overloads Shared Function ExecuteReader(ByVal connection As OleDbConnection, _
                                                    ByVal commandType As CommandType, _
                                                    ByVal commandText As String, _
                                                    ByVal connectionOwnership As OleDbConnectionOwnership) As OleDbDataReader

        If (connection Is Nothing) Then Throw New ArgumentNullException("connection")

        Dim mustCloseConnection As Boolean = False
        Dim cmd As New OleDbCommand

        Try
            'create a reader
            Dim dataReader As OleDbDataReader

            'prepare command
            PrepareCommand(cmd, connection, commandType, commandText, mustCloseConnection)

            ' Call ExecuteReader with the appropriate CommandBehavior
            If connectionOwnership = OleDbConnectionOwnership.External Then
                dataReader = cmd.ExecuteReader()
            Else
                dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            End If

            Return dataReader
        Catch
            'close connection
            If (mustCloseConnection) Then connection.Close()
            Throw
        End Try

    End Function 'ExecuteReader(1)

    Public Overloads Shared Function ExecuteReader(ByVal connection As OleDbConnection, ByVal commandText As SqlSelect) As OleDbDataReader

        'prepare SQLSelect
        Dim str As String
        str = PrepareSQLSelect(commandText)

        'pass the call to ExecuteReader(1)
        Return ExecuteReader(connection, CommandType.Text, str, OleDbConnectionOwnership.External)

    End Function 'ExecuteReader(2)

    Public Overloads Shared Function ExecuteReader(ByVal connectionString As String, ByVal commandText As SqlSelect) As OleDbDataReader

        If (connectionString Is Nothing OrElse connectionString.Length = 0) Then Throw New ArgumentNullException("connectionString")

        'Create & open a SqlConnection
        Dim connection As OleDbConnection

        'prepare SQLSelect
        Dim str As String
        str = PrepareSQLSelect(commandText)

        Try
            connection = New OleDbConnection(connectionString)
            connection.Open()
            ' Call the private overload that takes an internally owned connection in place of the connection string
            Return ExecuteReader(connection, CommandType.Text, str, OleDbConnectionOwnership.Internal)
        Catch
            ' If we fail, we need to close the connection ourselves
            If Not connection Is Nothing Then connection.Dispose()
            Throw
        End Try

    End Function 'ExecuteReader(3)

    Public Overloads Shared Function ExecuteReader(ByVal connectionString As String, ByVal commandType As AccessCommand, ByVal commandText As String) As OleDbDataReader

        If (connectionString Is Nothing OrElse connectionString.Length = 0) Then Throw New ArgumentNullException("connectionString")

        'Create & open a SqlConnection
        Dim connection As OleDbConnection

        Try
            connection = New OleDbConnection(connectionString)
            connection.Open()
            ' Call the private overload that takes an internally owned connection in place of the connection string
            If commandType = AccessCommand.Text Then
                Return ExecuteReader(connection, System.Data.CommandType.Text, commandText, OleDbConnectionOwnership.Internal)
            Else
                Return ExecuteReader(connection, System.Data.CommandType.StoredProcedure, commandText, OleDbConnectionOwnership.Internal)
            End If

        Catch
            ' If we fail, we need to close the connection ourselves
            If Not connection Is Nothing Then connection.Dispose()
            Throw
        End Try

    End Function 'ExecuteReader(4)

    Public Overloads Shared Function ExecuteReader(ByVal connection As OleDbConnection, ByVal commandType As AccessCommand, ByVal commandText As String) As OleDbDataReader

        If commandType = AccessCommand.Text Then
            Return ExecuteReader(connection, System.Data.CommandType.Text, commandText, OleDbConnectionOwnership.Internal)
        Else
            Return ExecuteReader(connection, System.Data.CommandType.StoredProcedure, commandText, OleDbConnectionOwnership.Internal)
        End If

    End Function 'ExecuteReader(5)

#End Region

#Region " ExecuteDataset "

    ' Execute a SqlCommand (that returns a resultset and takes no parameters) against the database specified in 
    ' the connection string. 

    Private Overloads Shared Function ExecuteDataset(ByVal connection As OleDbConnection, _
                                                    ByVal commandType As CommandType, _
                                                    ByVal commandText As String) As DataSet
        If (connection Is Nothing) Then Throw New ArgumentNullException("connection")

        'Create a command and prepare it for execution
        Dim cmd As New OleDbCommand
        Dim ds As New DataSet
        Dim odda As OleDbDataAdapter
        Dim mustCloseConnection As Boolean = False

        'prepare command
        PrepareCommand(cmd, connection, commandType, commandText, mustCloseConnection)
        Try
            'Create the DataAdapter & DataSet
            odda = New OleDbDataAdapter(cmd)

            'Fill the DataSet using default values for DataTable names, etc
            odda.Fill(ds)
        Finally
            If (Not odda Is Nothing) Then odda.Dispose()
        End Try
        If (mustCloseConnection) Then connection.Close()

        'Return the dataset
        Return ds
    End Function 'ExecuteDataset(1)

    Public Overloads Shared Function ExecuteDataset(ByVal connection As OleDbConnection, ByVal commandText As SqlSelect) As DataSet

        'prepare SQLSelect
        Dim str As String
        str = PrepareSQLSelect(commandText)

        'pass the call to ExecuteReader(1)
        Return ExecuteDataset(connection, CommandType.Text, str)

    End Function 'ExecuteDataset(2)

    Public Overloads Shared Function ExecuteDataset(ByVal connectionString As String, ByVal commandText As SqlSelect) As DataSet

        If (connectionString Is Nothing OrElse connectionString.Length = 0) Then Throw New ArgumentNullException("connectionString")

        'Create & open a SqlConnection
        Dim connection As OleDbConnection

        'prepare SQLSelect
        Dim str As String
        str = PrepareSQLSelect(commandText)

        Try
            connection = New OleDbConnection(connectionString)
            connection.Open()
            ' Call the private overload that takes an internally owned connection in place of the connection string
            Return ExecuteDataset(connection, CommandType.Text, str)
        Catch
            ' If we fail, we need to close the connection ourselves
            If Not connection Is Nothing Then connection.Dispose()
            Throw
        End Try

    End Function 'ExecuteDataset(3)

    Public Overloads Shared Function ExecuteDataset(ByVal connectionString As String, ByVal commandType As AccessCommand, ByVal commandText As String) As DataSet

        If (connectionString Is Nothing OrElse connectionString.Length = 0) Then Throw New ArgumentNullException("connectionString")

        'Create & open a SqlConnection
        Dim connection As OleDbConnection

        Try
            connection = New OleDbConnection(connectionString)
            connection.Open()
            ' Call the private overload that takes an internally owned connection in place of the connection string
            If commandType = AccessCommand.Text Then
                Return ExecuteDataset(connection, System.Data.CommandType.Text, commandText)
            Else
                Return ExecuteDataset(connection, System.Data.CommandType.StoredProcedure, commandText)
            End If

        Catch
            ' If we fail, we need to close the connection ourselves
            If Not connection Is Nothing Then connection.Dispose()
            Throw
        End Try

    End Function 'ExecuteDataset(4)

    Public Overloads Shared Function ExecuteDataset(ByVal connection As OleDbConnection, ByVal commandType As AccessCommand, ByVal commandText As String) As DataSet

        If commandType = AccessCommand.Text Then
            Return ExecuteDataset(connection, System.Data.CommandType.Text, commandText)
        Else
            Return ExecuteDataset(connection, System.Data.CommandType.StoredProcedure, commandText)
        End If

    End Function 'ExecuteDataset(5)

#End Region

#Region " ExecuteNonQuery "

    ' Execute a OleDbCommand (that returns no resultset) against the specified OleDbConnection 
    ' using the provided parameters. 

    Public Overloads Shared Function ExecuteNonQuery(ByVal connection As OleDbConnection, _
                                                      ByVal commandText As String) As Integer
        If (connection Is Nothing) Then Throw New ArgumentNullException("connection")

        'Create a command and prepare it for execution
        Dim cmd As New OleDbCommand
        Dim retval As Integer
        Dim mustCloseConnection As Boolean = False

        'prepare command
        PrepareCommand(cmd, connection, CommandType.Text, commandText, mustCloseConnection)

        ' Finally, execute the command
        retval = cmd.ExecuteNonQuery()

        If (mustCloseConnection) Then connection.Close()

        Return retval
    End Function 'ExecuteNonQuery(1)

    Public Overloads Shared Function ExecuteNonQuery(ByVal connectionString As String, ByVal commandText As String) As Integer

        If (connectionString Is Nothing OrElse connectionString.Length = 0) Then Throw New ArgumentNullException("connectionString")

        'Create & open a SqlConnection
        Dim connection As OleDbConnection

        Try
            connection = New OleDbConnection(connectionString)
            connection.Open()
            ' Call the private overload that takes an internally owned connection in place of the connection string
            Return ExecuteNonQuery(connection, commandText)
        Catch
            ' If we fail, we need to close the connection ourselves
            If Not connection Is Nothing Then connection.Dispose()
            Throw
        End Try

    End Function 'ExecuteNonQuery(2)

#End Region

    '*** Single Table Operation

#Region " InsertRecord "

    Public Overloads Shared Function InsertRecord(ByVal connection As OleDbConnection, _
                                                   ByVal tableName As String, _
                                                   ByVal params() As AccessParameter) As Integer

        Dim cmdText As String = PrepareSQLInsert(tableName, params)
        Return AccessHelper.ExecuteNonQuery(connection, cmdText)

    End Function

    Public Overloads Shared Function InsertRecord(ByVal connection As String, _
                                                   ByVal tableName As String, _
                                                   ByVal params() As AccessParameter) As Integer

        Dim cmdText As String = PrepareSQLInsert(tableName, params)
        Return AccessHelper.ExecuteNonQuery(connection, cmdText)

    End Function

#End Region

#Region " UpdateRecord "

    Public Overloads Shared Function UpdateRecord(ByVal connection As OleDbConnection, _
                                                       ByVal tableName As String, _
                                                       ByVal params() As AccessParameter, _
                                                       ByVal cmdWhere As String) As Integer

        Dim cmdText As String = PrepareSQLUpdate(tableName, params, cmdWhere)
        Return AccessHelper.ExecuteNonQuery(connection, cmdText)

    End Function

    Public Overloads Shared Function UpdateRecord(ByVal connection As String, _
                                                       ByVal tableName As String, _
                                                       ByVal params() As AccessParameter, _
                                                       ByVal cmdWhere As String) As Integer

        Dim cmdText As String = PrepareSQLUpdate(tableName, params, cmdWhere)
        Return AccessHelper.ExecuteNonQuery(connection, cmdText)

    End Function

#End Region

#Region " DeleteRecord "

    Public Overloads Shared Function DeleteRecord(ByVal connection As OleDbConnection, _
                                                   ByVal tableName As String, _
                                                    ByVal cmdWhere As String) As Integer

        Dim cmdText As String = PrepareSQLDelete(tableName, cmdWhere)
        Return AccessHelper.ExecuteNonQuery(connection, cmdText)

    End Function

    Public Overloads Shared Function DeleteRecord(ByVal connection As String, _
                                                   ByVal tableName As String, _
                                                    ByVal cmdWhere As String) As Integer

        Dim cmdText As String = PrepareSQLDelete(tableName, cmdWhere)
        Return AccessHelper.ExecuteNonQuery(connection, cmdText)

    End Function

#End Region

#Region " Truncate Table "

    Public Overloads Shared Function TruncateTable(ByVal connection As String, _
                                                   ByVal tableName As String) As Integer

        Dim cmdText As String = PrepareSQLTruncate(tableName)
        Return AccessHelper.ExecuteNonQuery(connection, cmdText)

    End Function

#End Region

End Class 'AccessHelper

Public Class AccessParameter

#Region " Enum "

    Public Enum AccessType
        [Text]
        [Memo]
        [DateTime]
        [Currency]
        [YesNo]
        [Byte]
        [Decimal]
        [Integer]
        [LongInteger]
        [Single]
        [Double]
    End Enum 'AccessType

#End Region

#Region " Private Const "

    Private _Type As AccessType
    Private _Name As String
    Private _Value As Object

#End Region

#Region " Property "

    Public Property Type() As AccessType
        Get
            Return _Type
        End Get
        Set(ByVal Value As AccessType)
            _Type = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
        End Set
    End Property

    Public Property Value() As Object
        Get
            Select Case _Type
                Case AccessType.Text
                    Return CType(_Value, String)
                Case AccessType.Memo
                    Return CType(_Value, String)
                Case AccessType.DateTime
                    Return CType(_Value, Date)
                Case AccessType.Currency
                    Return CType(_Value, Double)
                Case AccessType.YesNo
                    Return CType(_Value, Boolean)
                Case AccessType.Byte
                    Return CType(_Value, Byte)
                Case AccessType.Decimal
                    Return CType(_Value, Decimal)
                Case AccessType.Integer
                    Return CType(_Value, Integer)
                Case AccessType.LongInteger
                    Return CType(_Value, Int64)
                Case AccessType.Single
                    Return CType(_Value, Single)
                Case AccessType.Double
                    Return CType(_Value, Double)
            End Select
        End Get
        Set(ByVal Value As Object)
            _Value = Value
        End Set
    End Property

#End Region

#Region " Class Constructor "

    Public Sub New(ByVal Name As String, ByVal Type As AccessType)
        With Me
            .Name = Name
            .Type = Type
        End With
    End Sub

#End Region

End Class 'AccessParameter

Public Class SqlSelect

#Region " Private Const "

    Private _TableName As String
    Private _FieldName As String
    Private _CmdWhere As String
    Private _Join As String
    Private _SortBy As String

#End Region

#Region " Property "

    Public Property TableName() As String
        Get
            Return _TableName
        End Get
        Set(ByVal Value As String)
            _TableName = Value
        End Set
    End Property
    Public Property FieldName() As String
        Get
            Return _FieldName
        End Get
        Set(ByVal Value As String)
            _FieldName = Value
        End Set
    End Property
    Public Property CmdWhere() As String
        Get
            Return _CmdWhere
        End Get
        Set(ByVal Value As String)
            _CmdWhere = Value
        End Set
    End Property

    Public Property Join() As String
        Get
            Return _Join
        End Get
        Set(ByVal Value As String)
            _Join = Value
        End Set
    End Property

    Public Property SortBy() As String
        Get
            Return _SortBy
        End Get
        Set(ByVal Value As String)
            _SortBy = Value
        End Set
    End Property

#End Region

End Class 'OleDbSelect

