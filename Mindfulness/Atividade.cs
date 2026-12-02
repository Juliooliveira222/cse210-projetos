using System;

public class Atividade
{
    private string _nome;
    private string _descricao;
    protected int _duracao;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public void ExibirMensagemInicial()
    {
        Console.Clear();

        Console.WriteLine($"===== {_nome} =====");
        Console.WriteLine();
        Console.WriteLine(_descricao);

        Console.Write("\nDigite a duração da atividade em segundos: ");

        if (!int.TryParse(Console.ReadLine(), out _duracao))
        {
            _duracao = 30;
        }

        Console.WriteLine("\nPrepare-se...");
        MostrarAnimacao(3);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine("\nParabéns!");
        Console.WriteLine($"Você concluiu {_duracao} segundos da atividade.");

        MostrarAnimacao(3);
    }

    protected void MostrarAnimacao(int segundos)
    {
        string[] animacao = { "|", "/", "-", "\\" };

        DateTime horarioFinal = DateTime.Now.AddSeconds(segundos);

        int i = 0;

        while (DateTime.Now < horarioFinal)
        {
            Console.Write(animacao[i]);

            System.Threading.Thread.Sleep(250);

            Console.Write("\b \b");

            i++;

            if (i >= animacao.Length)
            {
                i = 0;
            }
        }
    }

    protected void MostrarContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);

            System.Threading.Thread.Sleep(1000);

            Console.Write("\b \b");
        }
    }
}