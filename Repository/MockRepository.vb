Imports QLTS.Model

Namespace Repository
    Public Class MockRepository
    Public Shared Users As New List(Of User)
    Public Shared Assets As New List(Of Asset)
    Public Shared Departments As New List(Of Department)
    ' Public Shared CurrentUser As User ' Moved to Session

    Shared Sub New()
        ' Seed Data
        Users.Add(New User(1, "admin", "admin", "Administrator", "Admin", "admin@qlts.com", "0123456789"))
        Users.Add(New User(2, "user", "user", "Normal User", "Client", "user@qlts.com", "0987654321"))

        Departments.Add(New Department() With {.Id = 1, .Name = "CNTT", .Description = "Công nghệ thông tin"})
        Departments.Add(New Department() With {.Id = 2, .Name = "Nhân sự", .Description = "Quản lý nhân sự"})

        Assets.Add(New Asset() With {.Id = 1, .Name = "Laptop Dell", .Price = 1500, .Status = "Hoạt động", .DepartmentId = 1})
        Assets.Add(New Asset() With {.Id = 2, .Name = "Máy in HP", .Price = 300, .Status = "Bảo trì", .DepartmentId = 2})
        
        ' CurrentUser will be set on Login
        ' CurrentUser = Users(0)
    End Sub
    End Class
End Namespace
