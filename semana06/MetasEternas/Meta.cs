public abstract class Meta
{
    protected string _nome;
    protected string _descricao;
    protected int _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public string GetNome() => _nome;

    public abstract int RegistrarEvento();
    public abstract bool EstaConcluida();
    public abstract string ObterDetalhes();
    public abstract string Salvar();
}