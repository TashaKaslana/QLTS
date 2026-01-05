Imports QLTS.Model
Imports QLTS.Repository.Interfaces
Imports Microsoft.Data.SqlClient

Namespace Repository.Implements.Sql
    Public Class SqlDepartmentRepository
        Inherits BaseSqlRepository
        Implements IDepartmentRepository

        Public Sub Add(entity As Department) Implements IRepository(Of Department).Add
            Dim query As String = "INSERT INTO Departments (Name, Description) VALUES (@Name, @Description)"
            Dim params As New Dictionary(Of String, Object) From {
                {"@Name", entity.Name},
                {"@Description", entity.Description}
            }
            ExecuteNonQuery(query, params)
        End Sub

        Public Sub Delete(id As Integer) Implements IRepository(Of Department).Delete
            Dim query As String = "DELETE FROM Departments WHERE Id = @Id"
            Dim params As New Dictionary(Of String, Object) From {{"@Id", id}}
            ExecuteNonQuery(query, params)
        End Sub

        Public Function GetAll() As List(Of Department) Implements IRepository(Of Department).GetAll
            Dim query As String = "SELECT * FROM Departments"
            Dim dt = ExecuteReader(query, Nothing)
            Return MapDataTableToDepartments(dt)
        End Function

        Public Function GetById(id As Integer) As Department Implements IRepository(Of Department).GetById
            Dim query As String = "SELECT * FROM Departments WHERE Id = @Id"
            Dim params As New Dictionary(Of String, Object) From {{"@Id", id}}
            Dim dt = ExecuteReader(query, params)
            If dt.Rows.Count > 0 Then
                Return MapDataRowToDepartment(dt.Rows(0))
            End If
            Return Nothing
        End Function

        Public Function GetTopDepartments(top As Integer) As List(Of DepartmentStatistic) Implements IDepartmentRepository.GetTopDepartments
            Dim query As String = "SELECT TOP (@Top) d.Name, COUNT(a.Id) as AssetCount " &
                                  "FROM Departments d LEFT JOIN Assets a ON d.Id = a.DepartmentId " &
                                  "GROUP BY d.Name " &
                                  "ORDER BY AssetCount DESC"
            Dim params As New Dictionary(Of String, Object) From {{"@Top", top}}
            Dim dt = ExecuteReader(query, params)
            
            Dim list As New List(Of DepartmentStatistic)
            For Each row As DataRow In dt.Rows
                list.Add(New DepartmentStatistic With {
                    .Name = row("Name").ToString(),
                    .AssetCount = Convert.ToInt32(row("AssetCount"))
                })
            Next
            Return list
        End Function

        Public Function Search(keyword As String) As List(Of Department) Implements IDepartmentRepository.Search
            Dim query As String = "SELECT * FROM Departments WHERE Name LIKE @Keyword"
            Dim params As New Dictionary(Of String, Object) From {{"@Keyword", "%" & keyword & "%"}}
            Dim dt = ExecuteReader(query, params)
            Return MapDataTableToDepartments(dt)
        End Function

        Public Sub Update(entity As Department) Implements IRepository(Of Department).Update
            Dim query As String = "UPDATE Departments SET Name=@Name, Description=@Description WHERE Id=@Id"
            Dim params As New Dictionary(Of String, Object) From {
                {"@Id", entity.Id},
                {"@Name", entity.Name},
                {"@Description", entity.Description}
            }
            ExecuteNonQuery(query, params)
        End Sub

        Private Function MapDataTableToDepartments(dt As DataTable) As List(Of Department)
            Dim list As New List(Of Department)
            For Each row As DataRow In dt.Rows
                list.Add(MapDataRowToDepartment(row))
            Next
            Return list
        End Function

        Private Function MapDataRowToDepartment(row As DataRow) As Department
            Dim d As New Department()
            d.Id = Convert.ToInt32(row("Id"))
            d.Name = row("Name").ToString()
            d.Description = If(IsDBNull(row("Description")), "", row("Description").ToString())
            Return d
        End Function
    End Class
End Namespace
