using System;
using estudantes_codigo;

class Program
{
    static void Main(string[] args)
    {
        Estudante estudante = new Estudante("Rafael Saraiva", "Engenharia de Software", 241803741);

        estudante.ExibirInfo();

        Console.WriteLine($"Nome do estudante: {estudante.Nome}");
    }
}
