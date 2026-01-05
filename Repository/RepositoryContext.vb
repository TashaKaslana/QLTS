Imports QLTS.Repository.Interfaces
Imports QLTS.Repository.Implements.Mock
Imports QLTS.Repository.Implements.Sql

Namespace Repository
    Public Class RepositoryContext
        Public Shared Property UseMock As Boolean = True

        Private Shared _userRepository As IUserRepository
        Private Shared _assetRepository As IAssetRepository
        Private Shared _departmentRepository As IDepartmentRepository

        Public Shared ReadOnly Property UserRepository As IUserRepository
            Get
                If _userRepository Is Nothing OrElse IsMockMismatch(_userRepository) Then
                    If UseMock Then
                        _userRepository = New MockUserRepository()
                    Else
                        _userRepository = New SqlUserRepository()
                    End If
                End If
                Return _userRepository
            End Get
        End Property

        Public Shared ReadOnly Property AssetRepository As IAssetRepository
            Get
                If _assetRepository Is Nothing OrElse IsMockMismatch(_assetRepository) Then
                    If UseMock Then
                        _assetRepository = New MockAssetRepository()
                    Else
                        _assetRepository = New SqlAssetRepository()
                    End If
                End If
                Return _assetRepository
            End Get
        End Property

        Public Shared ReadOnly Property DepartmentRepository As IDepartmentRepository
            Get
                If _departmentRepository Is Nothing OrElse IsMockMismatch(_departmentRepository) Then
                    If UseMock Then
                        _departmentRepository = New MockDepartmentRepository()
                    Else
                        _departmentRepository = New SqlDepartmentRepository()
                    End If
                End If
                Return _departmentRepository
            End Get
        End Property

        Private Shared Function IsMockMismatch(repo As Object) As Boolean
            If UseMock AndAlso Not TypeOf repo Is MockUserRepository AndAlso Not TypeOf repo Is MockAssetRepository AndAlso Not TypeOf repo Is MockDepartmentRepository Then
                Return True
            End If
            If Not UseMock AndAlso (TypeOf repo Is MockUserRepository OrElse TypeOf repo Is MockAssetRepository OrElse TypeOf repo Is MockDepartmentRepository) Then
                Return True
            End If
            Return False
        End Function
    End Class
End Namespace
