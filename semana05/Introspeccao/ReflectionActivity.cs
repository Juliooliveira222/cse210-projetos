using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts = new List<string>()
    {
        "Pense em uma ocasião em que você ajudou alguém.",
        "Pense em uma ocasião em que você superou um desafio.",
        "Pense em uma ocasião em que você demonstrou coragem.",
        "Pense em uma ocasião em que você serviu ao próximo."
    };

    private List<string> _questions = new List<string>()
    {
        "O que você sentiu nesse momento?",
        "Por que essa experiência foi importante?",
        "O que você aprendeu sobre si mesmo?",
        "Quais foram os desafios enfrentados?",
        "Como você conseguiu ter sucesso?",
        "O que você faria de forma diferente hoje?",
        "Como essa experiência ajudará no futuro?",
        "O que essa experiência ensinou sobre outras pessoas?"
    };

    private Random _random = new Random();

    public ReflectionActivity()
        : base(
            "Atividade de Reflexão",
            "Esta atividade ajudará você a refletir sobre experiências positivas da sua vida.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        string prompt = _prompts[_random.Next(_prompts.Count)];

        Console.WriteLine();
        Console.WriteLine("Considere o seguinte:");
        Console.WriteLine("--------------------------------");
        Console.WriteLine(prompt);
        Console.WriteLine("--------------------------------");

        Console.WriteLine("\nPressione ENTER quando estiver pronto.");
        Console.ReadLine();

        Console.WriteLine("\nReflita sobre as seguintes perguntas:");

        List<string> availableQuestions =
            new List<string>(_questions);

        DateTime endTime =
            DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            if (availableQuestions.Count == 0)
            {
                availableQuestions =
                    new List<string>(_questions);
            }

            int index =
                _random.Next(availableQuestions.Count);

            string question =
                availableQuestions[index];

            availableQuestions.RemoveAt(index);

            Console.WriteLine();
            Console.Write($"> {question} ");

            ShowSpinner(5);
        }

        DisplayEndingMessage();
    }
}