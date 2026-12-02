
public abstract class Forma
{
    private string _cor;

    public Forma(string cor)
    {
        _cor = cor;
    }

    public string ObterCor()
    {
        return _cor;
    }

    public void DefinirCor(string cor)
    {
        _cor = cor;
    }

    public abstract double ObterArea();

}