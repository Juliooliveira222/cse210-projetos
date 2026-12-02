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
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhes()}");
        }
    }

    public void RegistrarMeta(int indice)
    {
        int pontos = _metas[indice].RegistrarEvento();

        _pontuacao += pontos;

        Console.WriteLine($"Parabéns! Você ganhou {pontos} pontos.");
    }

    public int ObterPontuacao()
    {
        return _pontuacao;
    }

    public List<Meta> ObterMetas()
    {
        return _metas;
    }
}