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
    Console.WriteLine("4. Sair");

    Console.Write("Escolha uma opção: ");

    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.WriteLine("Tipos de Meta:");
            Console.WriteLine("1. Meta Simples");
            Console.WriteLine("2. Meta Eterna");
            Console.WriteLine("3. Meta Checklist");

            string tipo = Console.ReadLine();

            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Descrição: ");
            string descricao = Console.ReadLine();

            Console.Write("Pontos: ");
            int pontos = int.Parse(Console.ReadLine());

            if (tipo == "1")
            {
                gerenciador.AdicionarMeta(
                    new MetaSimples(nome, descricao, pontos));
            }
            else if (tipo == "2")
            {
                gerenciador.AdicionarMeta(
                    new MetaEterna(nome, descricao, pontos));
            }
            else
            {
                Console.Write("Número de vezes para concluir: ");
                int alvo = int.Parse(Console.ReadLine());

                Console.Write("Bônus ao concluir: ");
                int bonus = int.Parse(Console.ReadLine());

                gerenciador.AdicionarMeta(
                    new MetaChecklist(
                        nome,
                        descricao,
                        pontos,
                        alvo,
                        bonus));
            }
            break;

        case "2":
            gerenciador.MostrarMetas();
            Console.ReadKey();
            break;

        case "3":
            gerenciador.MostrarMetas();

            Console.Write("Qual meta deseja registrar? ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            gerenciador.RegistrarMeta(indice);

            Console.ReadKey();
            break;

        case "4":
            return;
    }
}