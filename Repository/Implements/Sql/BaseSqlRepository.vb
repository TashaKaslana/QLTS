Imports Microsoft.Data.SqlClient
Imports System.Configuration

Namespace Repository.Implements.Sql
    Public MustInherit Class BaseSqlRepository
        ' Replace with your actual connection string or read from config
        Protected ReadOnly ConnectionString As String = "Server=localhost,1433;Database=QLTS;User Id=sa;Password=123456@Password;TrustServerCertificate=True"

        Protected Function GetConnection() As SqlConnection
            Return New SqlConnection(ConnectionString)
        End Function

        Protected Function ExecuteNonQuery(query As String, parameters As Dictionary(Of String, Object)) As Integer
            Using conn = GetConnection()
                Using cmd = New SqlCommand(query, conn)
                    AddParameters(cmd, parameters)
                    conn.Open()
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        End Function

        Protected Function ExecuteScalar(query As String, parameters As Dictionary(Of String, Object)) As Object
            Using conn = GetConnection()
                Using cmd = New SqlCommand(query, conn)
                    AddParameters(cmd, parameters)
                    conn.Open()
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        End Function

        Protected Function ExecuteReader(query As String, parameters As Dictionary(Of String, Object)) As DataTable
            Dim dt As New DataTable()
            Using conn = GetConnection()
                Using cmd = New SqlCommand(query, conn)
                    AddParameters(cmd, parameters)
                    conn.Open()
                    Using reader = cmd.ExecuteReader()
                        dt.Load(reader)
                    End Using
                End Using
            End Using
            Return dt
        End Function

        Private Sub AddParameters(cmd As SqlCommand, parameters As Dictionary(Of String, Object))
            If parameters IsNot Nothing Then
                For Each kvp In parameters
                    cmd.Parameters.AddWithValue(kvp.Key, If(kvp.Value, DBNull.Value))
                Next
            End If
        End Sub
    End Class
End Namespace
