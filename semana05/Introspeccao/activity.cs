using System;

public class Activity
{
    private string _name;
    private string _description;
    protected int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();

        Console.WriteLine($"===== {_name} =====");
        Console.WriteLine();
        Console.WriteLine(_description);

        Console.Write("\nDigite a duração da atividade em segundos: ");
        if (!int.TryParse(Console.ReadLine(), out _duration))
            {
                _duration = 30;
            }

        Console.WriteLine("\nPrepare-se...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nParabéns!");
        Console.WriteLine($"Você concluiu {_duration} segundos da atividade.");

        ShowSpinner(3);
    }

    protected void ShowSpinner(int seconds)
    {
        string[] animation = { "|", "/", "-", "\\" };

        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int i = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(animation[i]);

            System.Threading.Thread.Sleep(250);

            Console.Write("\b \b");

            i++;

            if (i >= animation.Length)
            {
                i = 0;
            }
        }
    }

    protected void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);

            System.Threading.Thread.Sleep(1000);

            Console.Write("\b \b");
        }
    }
}