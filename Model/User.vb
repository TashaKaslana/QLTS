Namespace Model
    Public Class User
    Public Property Id As Integer
    Public Property Username As String
    Public Property Password As String
    Public Property FullName As String
    Public Property Email As String
    Public Property PhoneNumber As String
    Public Property Role As String ' "Admin" or "Client"
    Public Property Status As String = "Hoạt động" ' "Hoạt động", "Không hoạt động", "Đã khóa"
    Public Property AvatarPath As String
    Public Property DepartmentId As Integer?
    Public Property DepartmentName As String

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, username As String, password As String, fullName As String, role As String, Optional email As String = "", Optional phoneNumber As String = "")
        Me.Id = id
        Me.Username = username
        Me.Password = password
        Me.FullName = fullName
        Me.Role = role
        Me.Email = email
        Me.PhoneNumber = phoneNumber
    End Sub
End Class
End Namespace
