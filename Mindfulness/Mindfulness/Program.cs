using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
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

            string? option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    new BreathingActivity().Run();
                    break;

                case "2":
                    new ReflectionActivity().Run();
                    break;

                case "3":
                    new ListingActivity().Run();
                    break;

                case "4":
                    new GratitudeActivity().Run();
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }
}