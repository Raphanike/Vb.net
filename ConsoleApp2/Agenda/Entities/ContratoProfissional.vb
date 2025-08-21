Public Class ContratoProfissional
    Inherits Agenda


    Private _empresa As String
    Public Property Empresa() As String
        Get
            Return _empresa
        End Get
        Set(ByVal value As String)
            _empresa = value
        End Set
    End Property


    Private _cargo As String
    Public Property Cargo() As String
        Get
            Return _cargo
        End Get
        Set(ByVal value As String)
            _cargo = value
        End Set
    End Property

    Private _telefoneComercial As String
    Public Property TelefoneComercial() As String
        Get
            Return _telefoneComercial
        End Get
        Set(ByVal value As String)
            _telefoneComercial = value
        End Set
    End Property

    Private _email As String
    Public Property Email() As String
        Get
            Return _email
        End Get
        Set(ByVal value As String)
            _email = value
        End Set
    End Property

    Private _rede1 As String
    Public Property Rede() As String
        Get
            Return _rede1
        End Get
        Set(ByVal value As String)
            _rede1 = value
        End Set
    End Property

    Private _rede2 As String
    Public Property Rede2() As String
        Get
            Return _rede2
        End Get
        Set(ByVal value As String)
            _rede2 = value
        End Set
    End Property

    Public Sub New()

    End Sub

    Public Sub New(empresa As String, cargo As String, telefoneComercial As String, email As String, rede As String, rede2 As String)
        Me.Empresa = empresa
        Me.Cargo = cargo
        Me.TelefoneComercial = telefoneComercial
        Me.Email = email
        Me.Rede = rede
        Me.Rede2 = rede2
    End Sub
End Class
