Imports QLTS.Model

Namespace Model
    Public Class Session
        Private Shared _currentUser As User

        Public Shared Property CurrentUser As User
            Get
                Return _currentUser
            End Get
            Set(value As User)
                _currentUser = value
            End Set
        End Property

        Public Shared Sub Logout()
            _currentUser = Nothing
        End Sub
    End Class
End Namespace
