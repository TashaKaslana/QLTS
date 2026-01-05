Imports QLTS.Model
Imports QLTS.Repository.Interfaces
Imports System.Linq

Namespace Repository.Implements.Mock
    Public Class MockAssetRepository
        Implements IAssetRepository

        Public Sub Add(entity As Asset) Implements IRepository(Of Asset).Add
            entity.Id = If(MockRepository.Assets.Count > 0, MockRepository.Assets.Max(Function(a) a.Id) + 1, 1)
            MockRepository.Assets.Add(entity)
        End Sub

        Public Sub Delete(id As Integer) Implements IRepository(Of Asset).Delete
            Dim asset = GetById(id)
            If asset IsNot Nothing Then
                MockRepository.Assets.Remove(asset)
            End If
        End Sub

        Public Function GetAll() As List(Of Asset) Implements IRepository(Of Asset).GetAll
            Return MockRepository.Assets.ToList()
        End Function

        Public Function GetById(id As Integer) As Asset Implements IRepository(Of Asset).GetById
            Return MockRepository.Assets.FirstOrDefault(Function(a) a.Id = id)
        End Function

        Public Function GetCountByDepartment(deptId As Integer) As Integer Implements IAssetRepository.GetCountByDepartment
            Return MockRepository.Assets.Where(Function(a) a.DepartmentId.HasValue AndAlso a.DepartmentId.Value = deptId).Count()
        End Function

        Public Function GetCountByStatus(status As String) As Integer Implements IAssetRepository.GetCountByStatus
            Return MockRepository.Assets.Where(Function(a) a.Status = status).Count()
        End Function

        Public Function GetTotalValue() As Decimal Implements IAssetRepository.GetTotalValue
            Return MockRepository.Assets.Sum(Function(a) a.Price)
        End Function

        Public Function Search(keyword As String, userId As Integer?, role As String) As List(Of Asset) Implements IAssetRepository.Search
            Dim query = MockRepository.Assets.AsEnumerable()

            If role = "Client" AndAlso userId.HasValue Then
                query = query.Where(Function(a) a.UserId.HasValue AndAlso a.UserId.Value = userId.Value)
            End If

            If Not String.IsNullOrEmpty(keyword) Then
                query = query.Where(Function(a) a.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            End If

            Return query.ToList()
        End Function

        Public Sub Update(entity As Asset) Implements IRepository(Of Asset).Update
            Dim existing = GetById(entity.Id)
            If existing IsNot Nothing Then
                existing.Name = entity.Name
                existing.Description = entity.Description
                existing.Price = entity.Price
                existing.Status = entity.Status
                existing.DepartmentId = entity.DepartmentId
                existing.UserId = entity.UserId
            End If
        End Sub
    End Class
End Namespace
