Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("Digite o id do produto: ")

        ' Lê o valor digitado como String e converte para Integer
        Dim produtoDigitado As Integer = Integer.Parse(Console.ReadLine())

        ' Cria um novo objeto Produto com o id digitado
        Dim produto As New Produto(produtoDigitado)

        ' Escreve o valor digitado no console
        Console.WriteLine("O número digitado foi: " & produtoDigitado)
    End Sub
End Module
