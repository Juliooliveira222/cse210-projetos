using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>()
    {
        "Quem são as pessoas pelas quais você é grato?",
        "Quais são seus talentos?",
        "Quais bênçãos você recebeu esta semana?",
        "Quem você ajudou recentemente?",
        "Quais foram suas conquistas recentemente?"
    };

    private Random _random = new Random();

    public ListingActivity()
        : base(
            "Atividade de Listagem",
            "Liste o máximo de respostas possíveis para a pergunta apresentada.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        string prompt =
            _prompts[_random.Next(_prompts.Count)];

        Console.WriteLine();
        Console.WriteLine(prompt);

        Console.Write("Começando em: ");

        ShowCountDown(5);

        Console.WriteLine();

        List<string> respostas =
            new List<string>();

        DateTime endTime =
            DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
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

        DisplayEndingMessage();
    }
}