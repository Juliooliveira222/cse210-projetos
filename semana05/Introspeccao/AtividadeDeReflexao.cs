using System;
using System.Collections.Generic;

public class AtividadeReflexao : Atividade
{
    private List<string> _situacoes = new List<string>()
    {
        "Pense em uma ocasião em que você ajudou alguém.",
        "Pense em uma ocasião em que você superou um desafio.",
        "Pense em uma ocasião em que você demonstrou coragem.",
        "Pense em uma ocasião em que você serviu ao próximo."
    };

    private List<string> _perguntas = new List<string>()
    {
        "O que você sentiu nesse momento?",
        "Por que essa experiência foi importante?",
        "O que você aprendeu sobre si mesmo?",
        "Quais foram os desafios enfrentados?",
        "Como você conseguiu ter sucesso?",
        "O que você faria de forma diferente hoje?",
        "Como essa experiência ajudará você no futuro?",
        "O que essa experiência ensinou sobre outras pessoas?"
    };

    private Random _aleatorio = new Random();

    public AtividadeReflexao()
        : base(
            "Atividade de Reflexão",
            "Esta atividade ajudará você a refletir sobre experiências positivas da sua vida.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        string situacao =
            _situacoes[_aleatorio.Next(_situacoes.Count)];

        Console.WriteLine();
        Console.WriteLine("Considere a seguinte situação:");
        Console.WriteLine("--------------------------------");
        Console.WriteLine(situacao);
    