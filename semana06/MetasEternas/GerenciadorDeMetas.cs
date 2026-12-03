using System.IO;

public class GerenciadorDeMetas
{
    private List<Meta> _metas = new();
    private int _pontuacao;

    public void AdicionarMeta(Meta meta)
    {
        _metas.Add(meta);
    }

    public void MostrarMetas()
    {
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_metas[i].ObterDetalhes()}");
        }
    }

    public void RegistrarMeta(int indice)
    {
        int pontos =
            _metas[indice].RegistrarEvento();

        _pontuacao += pontos;

        Console.WriteLine(
            $"Parabéns! Você ganhou {pontos} pontos.");
    }

    public int ObterPontuacao()
    {
        return _pontuacao;
    }

    public List<Meta> ObterMetas()
    {
        return _metas;
    }

    public void SalvarMetas(string nomeArquivo)
    {
        using (StreamWriter arquivo =
            new StreamWriter(nomeArquivo))
        {
            arquivo.WriteLine(_pontuacao);

            foreach (Meta meta in _metas)
            {
                arquivo.WriteLine(meta.Salvar());
            }
        }
    }

    public void CarregarMetas(string nomeArquivo)
    {
        if (!File.Exists(nomeArquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        _metas.Clear();

        string[] linhas = File.ReadAllLines(nomeArquivo);

        _pontuacao = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] partes = linhas[i].Split('|');

            string tipo = partes[0];

            if (tipo == "MetaSimples")
            {
                MetaSimples meta =
                    new MetaSimples(
                        partes[1],
                        partes[2],
                        int.Parse(partes[3]),
                        bool.Parse(partes[4]));

                _metas.Add(meta);
            }
            else if (tipo == "MetaEterna")
            {
                MetaEterna meta =
                    new MetaEterna(
                        partes[1],
                        partes[2],
                        int.Parse(partes[3]));

                _metas.Add(meta);
            }
            else if (tipo == "MetaChecklist")
            {
                MetaChecklist meta =
                    new MetaChecklist(
                        partes[1],
                        partes[2],
                        int.Parse(partes[3]),
                        int.Parse(partes[5]),
                        int.Parse(partes[4]),
                        int.Parse(partes[6]));

                _metas.Add(meta);
            }
        }
    }
}