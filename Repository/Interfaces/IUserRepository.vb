Imports QLTS.Model

Namespace Repository.Interfaces
    Public Interface IUserRepository
        Inherits IRepository(Of User)
        
        Function GetByUsername(username As String) As User
        Function Exists(username As String) As Boolean
        Function Search(keyword As String) As List(Of User)
    End Interface
End Namespace
