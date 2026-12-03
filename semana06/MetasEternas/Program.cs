using System;

GerenciadorDeMetas gerenciador = new();

while (true)
{
    Console.Clear();

    Console.WriteLine($"Sua pontuação é: {gerenciador.ObterPontuacao()}");
    Console.WriteLine();

    Console.WriteLine("Menu Principal");
    Console.WriteLine("1. Criar Nova Meta");
    Console.WriteLine("2. Listar Metas");
    Console.WriteLine("3. Registrar Evento");
    Console.WriteLine("4. Salvar Metas");
    Console.WriteLine("5. Carregar Metas");
    Console.WriteLine("6. Sair");

    Console.Write("\nEscolha uma opção: ");

    string opcao = Console.ReadLine() ?? "";

    switch (opcao)
    {
        case "1":

            Console.WriteLine();
            Console.WriteLine("Tipos de Meta:");
            Console.WriteLine("1. Meta Simples");
            Console.WriteLine("2. Meta Eterna");
            Console.WriteLine("3. Meta Checklist");

            Console.Write("\nEscolha o tipo: ");

            string tipo = Console.ReadLine() ?? "";

            Console.Write("Nome: ");
            string nome = Console.ReadLine() ?? "";

            Console.Write("Descrição: ");
            string descricao = Console.ReadLine() ?? "";

            Console.Write("Pontos: ");
            int pontos = int.Parse(Console.ReadLine() ?? "0");

            if (tipo == "1")
            {
                gerenciador.AdicionarMeta(
                    new MetaSimples(
                        nome,
                        descricao,
                        pontos));
            }
            else if (tipo == "2")
            {
                gerenciador.AdicionarMeta(
                    new MetaEterna(
                        nome,
                        descricao,
                        pontos));
            }
            else if (tipo == "3")
            {
                Console.Write("Número de vezes para concluir: ");
                int alvo =
                    int.Parse(Console.ReadLine() ?? "0");

                Console.Write("Bônus ao concluir: ");
                int bonus =
                    int.Parse(Console.ReadLine() ?? "0");

                gerenciador.AdicionarMeta(
                    new MetaChecklist(
                        nome,
                        descricao,
                        pontos,
                        alvo,
                        bonus));
            }
            else
            {
                Console.WriteLine("Tipo de meta inválido.");
            }

            break;

        case "2":

            Console.WriteLine();
            Console.WriteLine("Suas Metas:");
            Console.WriteLine();

            gerenciador.MostrarMetas();

            Console.WriteLine();
            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();

            break;

        case "3":

            Console.WriteLine();
            Console.WriteLine("Metas Disponíveis:");
            Console.WriteLine();

            gerenciador.MostrarMetas();

            Console.Write("\nQual meta deseja registrar? ");

            int indice =
                int.Parse(Console.ReadLine() ?? "1") - 1;

            gerenciador.RegistrarMeta(indice);

            Console.WriteLine();
            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();

            break;

        case "4":

            Console.Write("Nome do arquivo: ");

            string arquivoSalvar =
                Console.ReadLine() ?? "metas.txt";

            gerenciador.SalvarMetas(arquivoSalvar);

            Console.WriteLine();
            Console.WriteLine("Metas salvas com sucesso!");

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

            break;

        case "5":

            Console.Write("Nome do arquivo: ");

            string arquivoCarregar =
                Console.ReadLine() ?? "metas.txt";

            gerenciador.CarregarMetas(arquivoCarregar);

            Console.WriteLine();
            Console.WriteLine("Metas carregadas com sucesso!");

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

            break;

        case "6":

            Console.WriteLine("\nAté logo!");
            return;

        default:

            Console.WriteLine("\nOpção inválida.");

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

            break;
    }
}