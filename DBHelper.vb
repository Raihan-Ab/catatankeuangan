Imports System.Data.SQLite

Module DBHelper
    Public conn As SQLiteConnection

    Public Sub OpenConnection()
        If conn Is Nothing Then
            conn = New SQLiteConnection("Data Source=finance.db;Version=3;")
        End If
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Public Sub CloseConnection()
        If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub
End Module
