public class MetaSimples : Meta
{
    private bool _concluida;

    public MetaSimples(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _concluida = false;
    }

    // Construtor para carregamento
    public MetaSimples(
        string nome,
        string descricao,
        int pontos,
        bool concluida)
        : base(nome, descricao, pontos)
    {
        _concluida = concluida;
    }

    public override int RegistrarEvento()
    {
        if (!_concluida)
        {
            _concluida = true;
            return _pontos;
        }

        return 0;
    }

    public override bool EstaConcluida()
    {
        return _concluida;
    }

    public override string ObterDetalhes()
    {
        return $"[{(_concluida ? "X" : " ")}] {_nome}";
    }

    public override string Salvar()
    {
        return $"MetaSimples|{_nome}|{_descricao}|{_pontos}|{_concluida}";
    }
}
