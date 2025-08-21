Imports System

Module Program
    Sub Main(args As String())
        Dim contatofS As New ContatoPessoal
        Dim contatoPr As New ContratoProfissional

        contatofS.ExibirMensagem("teste")
        contatoPr.Nome = "TESTE"
    End Sub
End Module
