using System;

public class AtividadeRespiracao : Atividade
{
    public AtividadeRespiracao()
        : base(
            "Atividade de Respiração",
            "Esta atividade ajudará você a relaxar controlando sua respiração e focando sua atenção.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime horarioFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horarioFinal)
        {
            Console.WriteLine();

            Console.Write("Inspire profundamente... ");
            MostrarContagemRegressiva(4);

            Console.WriteLine();

            Console.Write("Expire lentamente... ");
            MostrarContagemRegressiva(6);

            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}