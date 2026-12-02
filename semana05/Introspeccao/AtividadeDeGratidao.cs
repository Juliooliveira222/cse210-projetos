using System;
using System.Collections.Generic;

public class AtividadeGratidao : Atividade
{
    public AtividadeGratidao()
        : base(
            "Atividade de Gratidão",
            "Esta atividade ajudará você a reconhecer as coisas boas da sua vida.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine();
        Console.WriteLine("Escreva coisas pelas quais você é grato.");

        Console.WriteLine();
        Console.Write("Começando em: ");

        MostrarContagemRegressiva(5);

        List<string> gratidoes = new List<string>();

        DateTime horarioFinal =
            DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horarioFinal)
        {
            Console.Write("> ");

            string? item = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(item))
            {
                gratidoes.Add(item);
            }
        }

        Console.WriteLine();
        Console.WriteLine( $"Durante esta atividade, você identificou {gratidoes.Count} motivos de gratidão.");

        Console.WriteLine();

        foreach (string item in gratidoes)
        {
            Console.WriteLine($"• {item}");
        }

        ExibirMensagemFinal();
    }
}