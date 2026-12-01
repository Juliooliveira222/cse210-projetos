using System;


public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Atividade de Respiração",
            "Esta atividade ajudará você a relaxar controlando sua respiração.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write("Inspire profundamente... ");
            ShowCountDown(4);

            Console.WriteLine();
            Console.Write("Expire lentamente... ");
            ShowCountDown(6);

            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}