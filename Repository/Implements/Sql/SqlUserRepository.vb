Imports QLTS.Model
Imports QLTS.Repository.Interfaces
Imports Microsoft.Data.SqlClient

Namespace Repository.Implements.Sql
    Public Class SqlUserRepository
        Inherits BaseSqlRepository
        Implements IUserRepository

        Public Sub Add(entity As User) Implements IRepository(Of User).Add
            Dim query As String = "INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role, Status, AvatarPath) VALUES (@Username, @Password, @FullName, @Email, @PhoneNumber, @Role, @Status, @AvatarPath)"
            Dim params As New Dictionary(Of String, Object) From {
                {"@Username", entity.Username},
                {"@Password", entity.Password},
                {"@FullName", entity.FullName},
                {"@Email", entity.Email},
                {"@PhoneNumber", entity.PhoneNumber},
                {"@Role", entity.Role},
                {"@Status", entity.Status},
                {"@AvatarPath", entity.AvatarPath}
            }
            ExecuteNonQuery(query, params)
        End Sub

        Public Sub Delete(id As Integer) Implements IRepository(Of User).Delete
            Dim query As String = "DELETE FROM Users WHERE Id = @Id"
            Dim params As New Dictionary(Of String, Object) From {{"@Id", id}}
            ExecuteNonQuery(query, params)
        End Sub

        Public Function Exists(username As String) As Boolean Implements IUserRepository.Exists
            Dim query As String = "SELECT COUNT(1) FROM Users WHERE Username = @Username"
            Dim params As New Dictionary(Of String, Object) From {{"@Username", username}}
            Dim result = ExecuteScalar(query, params)
            Return Convert.ToInt32(result) > 0
        End Function

        Public Function GetAll() As List(Of User) Implements IRepository(Of User).GetAll
            Dim query As String = "SELECT * FROM Users"
            Dim dt = ExecuteReader(query, Nothing)
            Return MapDataTableToUsers(dt)
        End Function

        Public Function GetById(id As Integer) As User Implements IRepository(Of User).GetById
            Dim query As String = "SELECT * FROM Users WHERE Id = @Id"
            Dim params As New Dictionary(Of String, Object) From {{"@Id", id}}
            Dim dt = ExecuteReader(query, params)
            If dt.Rows.Count > 0 Then
                Return MapDataRowToUser(dt.Rows(0))
            End If
            Return Nothing
        End Function

        Public Function GetByUsername(username As String) As User Implements IUserRepository.GetByUsername
            Dim query As String = "SELECT * FROM Users WHERE Username = @Username"
            Dim params As New Dictionary(Of String, Object) From {{"@Username", username}}
            Dim dt = ExecuteReader(query, params)
            If dt.Rows.Count > 0 Then
                Return MapDataRowToUser(dt.Rows(0))
            End If
            Return Nothing
        End Function

        Public Function Search(keyword As String) As List(Of User) Implements IUserRepository.Search
            Dim query As String = "SELECT * FROM Users WHERE Username LIKE @Keyword OR FullName LIKE @Keyword"
            Dim params As New Dictionary(Of String, Object) From {{"@Keyword", "%" & keyword & "%"}}
            Dim dt = ExecuteReader(query, params)
            Return MapDataTableToUsers(dt)
        End Function

        Public Sub Update(entity As User) Implements IRepository(Of User).Update
            Dim query As String = "UPDATE Users SET Username=@Username, Password=@Password, FullName=@FullName, Email=@Email, PhoneNumber=@PhoneNumber, Role=@Role, Status=@Status, AvatarPath=@AvatarPath WHERE Id=@Id"
            Dim params As New Dictionary(Of String, Object) From {
                {"@Id", entity.Id},
                {"@Username", entity.Username},
                {"@Password", entity.Password},
                {"@FullName", entity.FullName},
                {"@Email", entity.Email},
                {"@PhoneNumber", entity.PhoneNumber},
                {"@Role", entity.Role},
                {"@Status", entity.Status},
                {"@AvatarPath", entity.AvatarPath}
            }
            ExecuteNonQuery(query, params)
        End Sub

        Private Function MapDataTableToUsers(dt As DataTable) As List(Of User)
            Dim list As New List(Of User)
            For Each row As DataRow In dt.Rows
                list.Add(MapDataRowToUser(row))
            Next
            Return list
        End Function

        Private Function MapDataRowToUser(row As DataRow) As User
            Dim u As New User()
            u.Id = Convert.ToInt32(row("Id"))
            u.Username = row("Username").ToString()
            u.Password = row("Password").ToString()
            u.FullName = row("FullName").ToString()
            u.Email = If(IsDBNull(row("Email")), "", row("Email").ToString())
            u.PhoneNumber = If(IsDBNull(row("PhoneNumber")), "", row("PhoneNumber").ToString())
            u.Role = row("Role").ToString()
            u.Status = row("Status").ToString()
            u.AvatarPath = If(IsDBNull(row("AvatarPath")), "", row("AvatarPath").ToString())
            Return u
        End Function
    End Class
End Namespace
