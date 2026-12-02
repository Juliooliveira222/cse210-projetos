using System;
using System.Collections.Generic;

public class AtividadeListagem : Atividade
{
    private List<string> _perguntas = new List<string>()
    {
        "Quem são as pessoas pelas quais você é grato?",
        "Quais são seus talentos?",
        "Quais bênçãos você recebeu esta semana?",
        "Quem você ajudou recentemente?",
        "Quais foram suas conquistas recentemente?"
    };

    private Random _aleatorio = new Random();

    public AtividadeListagem()
        : base(
            "Atividade de Listagem",
            "Liste o máximo de respostas possíveis para a pergunta apresentada.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        string pergunta =
            _perguntas[_aleatorio.Next(_perguntas.Count)];

        Console.WriteLine();
        Console.WriteLine(pergunta);

        Console.Write("Começando em: ");

        MostrarContagemRegressiva(5);

        Console.WriteLine();

        List<string> respostas =
            new List<string>();

        DateTime horarioFinal =
            DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horarioFinal)
        {
            Console.Write("> ");

            string? resposta = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(resposta))
            {
                respostas.Add(resposta);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Você listou {respostas.Count} itens.");

        ExibirMensagemFinal();
    }
}