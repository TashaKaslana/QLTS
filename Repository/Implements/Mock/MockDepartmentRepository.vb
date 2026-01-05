Imports QLTS.Model
Imports QLTS.Repository.Interfaces
Imports System.Linq

Namespace Repository.Implements.Mock
    Public Class MockDepartmentRepository
        Implements IDepartmentRepository

        Public Sub Add(entity As Department) Implements IRepository(Of Department).Add
            entity.Id = If(MockRepository.Departments.Count > 0, MockRepository.Departments.Max(Function(d) d.Id) + 1, 1)
            MockRepository.Departments.Add(entity)
        End Sub

        Public Sub Delete(id As Integer) Implements IRepository(Of Department).Delete
            Dim dept = GetById(id)
            If dept IsNot Nothing Then
                MockRepository.Departments.Remove(dept)
            End If
        End Sub

        Public Function GetAll() As List(Of Department) Implements IRepository(Of Department).GetAll
            Return MockRepository.Departments.ToList()
        End Function

        Public Function GetById(id As Integer) As Department Implements IRepository(Of Department).GetById
            Return MockRepository.Departments.FirstOrDefault(Function(d) d.Id = id)
        End Function

        Public Function GetTopDepartments(top As Integer) As List(Of DepartmentStatistic) Implements IDepartmentRepository.GetTopDepartments
            Return MockRepository.Departments.
                Select(Function(d) New DepartmentStatistic With {
                    .Name = d.Name,
                    .AssetCount = MockRepository.Assets.Where(Function(a) a.DepartmentId.HasValue AndAlso a.DepartmentId.Value = d.Id).Count()
                }).
                OrderByDescending(Function(x) x.AssetCount).
                Take(top).
                ToList()
        End Function

        Public Function Search(keyword As String) As List(Of Department) Implements IDepartmentRepository.Search
            If String.IsNullOrWhiteSpace(keyword) Then Return GetAll()
            Return MockRepository.Departments.Where(Function(d) d.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList()
        End Function

        Public Sub Update(entity As Department) Implements IRepository(Of Department).Update
            Dim existing = GetById(entity.Id)
            If existing IsNot Nothing Then
                existing.Name = entity.Name
                existing.Description = entity.Description
            End If
        End Sub
    End Class
End Namespace
