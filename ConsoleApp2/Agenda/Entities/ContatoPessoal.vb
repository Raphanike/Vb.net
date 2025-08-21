Public Class ContatoPessoal
    Inherits Agenda

    Private _grupo As String
    Public Property Grupo() As String
        Get
            Return _grupo
        End Get
        Set(ByVal value As String)
            _grupo = value
        End Set
    End Property

    Private _telefoneFixo As String
    Public Property TelefoneFixo() As String
        Get
            Return _telefoneFixo
        End Get
        Set(ByVal value As String)
            _telefoneFixo = value
        End Set
    End Property

    Private _emai As String
    Public Property Email() As String
        Get
            Return _emai
        End Get
        Set(ByVal value As String)
            _emai = value
        End Set
    End Property

    Public Sub New()

    End Sub

    Public Sub New(grupo As String, telefoneFixo As String, email As String)
        Me.Grupo = grupo
        Me.TelefoneFixo = telefoneFixo
        Me.Email = email
    End Sub
End Class
