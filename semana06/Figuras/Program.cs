using System;

class Program
{
    static void Main(string[] args)
    {
        List<Forma> formas = new List<Forma>();

        Quadrado f1 = new Quadrado("Vermelho", 3);
        formas.Add(f1);

        Retangulo f2 = new Retangulo("Azul", 4, 5);
        formas.Add(f2);

        Circulo f3 = new Circulo("Verde", 6);
        formas.Add(f3);

        foreach (Forma f in formas)
        {
            string cor = f.ObterCor();

            double area = f.ObterArea();

            Console.WriteLine($"A forma {cor} tem uma area de {area}.");
        }
    }
}
