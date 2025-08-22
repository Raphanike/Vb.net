Public Class Produto
    Private _idProduto As Integer
    Public Property IdProduto() As Integer
        Get
            Return _idProduto
        End Get
        Set(ByVal value As Integer)
            _idProduto = value
        End Set
    End Property

    Public Sub New(_idProduto As Integer)
        Me._idProduto = IdProduto
    End Sub

    Public Sub New()

    End Sub
End Class
