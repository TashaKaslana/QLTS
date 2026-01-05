Namespace Model
    Public Class Asset
    Public Property Id As Integer
    Public Property Name As String
    Public Property Description As String
    Public Property PurchaseDate As Date
    Public Property Price As Decimal
    Public Property Status As String ' "Hoạt động", "Hỏng", "Bảo trì", "Thanh lý"
    Public Property DepartmentId As Integer?
    Public Property DepartmentName As String
    Public Property UserId As Integer?
    Public Property UserName As String

    Public Sub New()
    End Sub
    End Class
End Namespace
