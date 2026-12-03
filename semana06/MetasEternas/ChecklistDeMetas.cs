public class MetaChecklist : Meta
{
    private int _quantidadeAtual;
    private int _quantidadeNecessaria;
    private int _bonus;

    public MetaChecklist(
        string nome,
        string descricao,
        int pontos,
        int quantidadeNecessaria,
        int bonus)
        : base(nome, descricao, pontos)
    {
        _quantidadeNecessaria = quantidadeNecessaria;
        _bonus = bonus;
        _quantidadeAtual = 0;
    }

    // Construtor para carregamento
    public MetaChecklist(
        string nome,
        string descricao,
        int pontos,
        int quantidadeNecessaria,
        int bonus,
        int quantidadeAtual)
        : base(nome, descricao, pontos)
    {
        _quantidadeNecessaria = quantidadeNecessaria;
        _bonus = bonus;
        _quantidadeAtual = quantidadeAtual;
    }

    public override int RegistrarEvento()
    {
        _quantidadeAtual++;

        if (_quantidadeAtual == _quantidadeNecessaria)
        {
            return _pontos + _bonus;
        }

        return _pontos;
    }

    public override bool EstaConcluida()
    {
        return _quantidadeAtual >= _quantidadeNecessaria;
    }

    public override string ObterDetalhes()
    {
        string status = EstaConcluida() ? "X" : " ";

        return $"[{status}] {_nome} -- Atualmente concluída: {_quantidadeAtual}/{_quantidadeNecessaria}";
    }

    public override string Salvar()
    {
        return $"MetaChecklist|{_nome}|{_descricao}|{_pontos}|{_bonus}|{_quantidadeNecessaria}|{_quantidadeAtual}";
    }
}