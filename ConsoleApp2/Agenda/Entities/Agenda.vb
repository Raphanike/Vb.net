Public Class Agenda
    Private _idCadastro As Int16
    Public Property Idcadastro() As Int16
        Get
            Return _idCadastro
        End Get
        Set(ByVal value As Int16)
            _idCadastro = value
        End Set
    End Property


    Private _nome As String
    Public Property Nome() As String
        Get
            Return _nome
        End Get
        Set(ByVal value As String)
            _nome = value '
        End Set
    End Property


    Private _sobreNome As String
    Public Property Sobrenome() As String
        Get
            Return _sobreNome
        End Get
        Set(ByVal value As String)
            _sobreNome = value
        End Set
    End Property


    Private _endereco As String
    Public Property Endereco() As String
        Get
            Return _endereco
        End Get
        Set(ByVal value As String)
            _endereco = value
        End Set
    End Property


    Private _telefoneCelular As String
    Public Property TelefoneCelular() As String
        Get
            Return _telefoneCelular
        End Get
        Set(ByVal value As String)
            _telefoneCelular = value
        End Set
    End Property


    'Construtores

    Public Sub New()

    End Sub

    Public Sub New(idcadastro As Short, nome As String, sobrenome As String, endereco As String, telefoneCelular As String)
        Me.Idcadastro = idcadastro
        Me.Nome = nome
        Me.Sobrenome = sobrenome
        Me.Endereco = endereco
        Me.TelefoneCelular = telefoneCelular
    End Sub

    'Metodos

    Public Sub ExibirMensagem(mensagem As String)
        Endereco = mensagem
    End Sub







End Class
