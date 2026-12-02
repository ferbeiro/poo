namespace LancamentoObliquo;

public sealed record Ambiente(string Nome, double Gravidade)
{
    public string Descricao => $"{Nome} - {Gravidade:0.00} m/s²";

    public static Ambiente[] Todos { get; } =
    {
        new Ambiente("Terra", 9.81),
        new Ambiente("Lua", 1.62),
        new Ambiente("Marte", 3.71),
        new Ambiente("Júpiter", 24.79)
    };
}