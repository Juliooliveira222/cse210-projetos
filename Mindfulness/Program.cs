

// Programa de Introspecção
// Desenvolvido para ajudar o usuário a praticar
// respiração, reflexão, gratidão e listagem de pensamentos positivos.

using System;

class Program
{
    static void Main(string[] args)
    {
        bool executando = true;

        while (executando)
        {
            Console.Clear();

            Console.WriteLine("===== PROGRAMA DE INTROSPECÇÃO =====");
            Console.WriteLine();

            Console.WriteLine("1. Atividade de Respiração");
            Console.WriteLine("2. Atividade de Reflexão");
            Console.WriteLine("3. Atividade de Listagem");
            Console.WriteLine("4. Atividade de Gratidão");
            Console.WriteLine("5. Sair");

            Console.WriteLine();

            Console.Write("Escolha uma opção: ");

            string? opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    new AtividadeRespiracao().Executar();
                    break;

                case "2":
                    new AtividadeReflexao().Executar();
                    break;

                case "3":
                    new AtividadeListagem().Executar();
                    break;

                case "4":
                    new AtividadeGratidao().Executar();
                    break;

                case "5":
                    executando = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (executando)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }
}