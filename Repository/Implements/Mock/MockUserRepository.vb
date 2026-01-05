Imports QLTS.Model
Imports QLTS.Repository.Interfaces
Imports System.Linq

Namespace Repository.Implements.Mock
    Public Class MockUserRepository
        Implements IUserRepository

        Public Sub Add(entity As User) Implements IRepository(Of User).Add
            entity.Id = If(MockRepository.Users.Count > 0, MockRepository.Users.Max(Function(u) u.Id) + 1, 1)
            MockRepository.Users.Add(entity)
        End Sub

        Public Sub Delete(id As Integer) Implements IRepository(Of User).Delete
            Dim user = GetById(id)
            If user IsNot Nothing Then
                MockRepository.Users.Remove(user)
            End If
        End Sub

        Public Function Exists(username As String) As Boolean Implements IUserRepository.Exists
            Return MockRepository.Users.Any(Function(u) u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
        End Function

        Public Function GetAll() As List(Of User) Implements IRepository(Of User).GetAll
            Return MockRepository.Users.ToList()
        End Function

        Public Function GetById(id As Integer) As User Implements IRepository(Of User).GetById
            Return MockRepository.Users.FirstOrDefault(Function(u) u.Id = id)
        End Function

        Public Function GetByUsername(username As String) As User Implements IUserRepository.GetByUsername
            Return MockRepository.Users.FirstOrDefault(Function(u) u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
        End Function

        Public Function Search(keyword As String) As List(Of User) Implements IUserRepository.Search
            If String.IsNullOrWhiteSpace(keyword) Then Return GetAll()
            Return MockRepository.Users.Where(Function(u) u.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase) OrElse u.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList()
        End Function

        Public Sub Update(entity As User) Implements IRepository(Of User).Update
            Dim existing = GetById(entity.Id)
            If existing IsNot Nothing Then
                existing.Username = entity.Username
                existing.Password = entity.Password
                existing.FullName = entity.FullName
                existing.Email = entity.Email
                existing.PhoneNumber = entity.PhoneNumber
                existing.Role = entity.Role
                existing.Status = entity.Status
                existing.AvatarPath = entity.AvatarPath
            End If
        End Sub
    End Class
End Namespace
