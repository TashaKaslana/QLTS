Imports QLTS.Model

Namespace Repository.Interfaces
    Public Interface IAssetRepository
        Inherits IRepository(Of Asset)
        
        Function Search(keyword As String, userId As Integer?, role As String) As List(Of Asset)
        Function GetTotalValue() As Decimal
        Function GetCountByStatus(status As String) As Integer
        Function GetCountByDepartment(deptId As Integer) As Integer
    End Interface
End Namespace
