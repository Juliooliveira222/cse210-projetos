using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Atividade> atividades = new();

        atividades.Add(
            new Corrida(
                new DateTime(2026, 12, 1),
                30,
                4.8));

        atividades.Add(
            new Ciclismo(
                new DateTime(2026, 12, 1),
                45,
                20.0));

        atividades.Add(
            new Natacao(
                new DateTime(2026, 12, 1),
                40,
                30));

        Console.WriteLine("=== PROGRAMA DE FUNDAMENTOS ===");
        Console.WriteLine();

        foreach (Atividade atividade in atividades)
        {
            Console.WriteLine(
                atividade.ObterResumo());
        }
    }
}
