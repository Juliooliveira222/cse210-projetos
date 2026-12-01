using System;
using System.Collections.Generic;

public class GratitudeActivity : Activity
{
    public GratitudeActivity()
        : base(
            "Atividade de Gratidão",
            "Esta atividade ajudará você a reconhecer as coisas boas da sua vida.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Escreva coisas pelas quais você é grato.");

        Console.WriteLine();
        Console.Write("Começando em: ");

        ShowCountDown(5);

        List<string> gratidoes =
            new List<string>();

        DateTime endTime =
            DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");

            string? item = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(item))
            {
                gratidoes.Add(item);
            }
        }

        Console.WriteLine();
        Console.WriteLine(
            $"Você registrou {gratidoes.Count} motivos de gratidão!");

        Console.WriteLine();

        foreach (string item in gratidoes)
        {
            Console.WriteLine($"• {item}");
        }

        DisplayEndingMessage();
    }
}