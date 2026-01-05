Imports QLTS.Model

Namespace Repository.Interfaces
    Public Interface IDepartmentRepository
        Inherits IRepository(Of Department)
        
        Function Search(keyword As String) As List(Of Department)
        Function GetTopDepartments(top As Integer) As List(Of DepartmentStatistic)
    End Interface
    
    Public Class DepartmentStatistic
        Public Property Name As String
        Public Property AssetCount As Integer
    End Class
End Namespace
