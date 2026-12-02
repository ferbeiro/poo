namespace CaraouCoroa;

public class Placar
{
    public int Rodadas { get; private set; }
    public int Acertos { get; private set; }
    public int Erros => Rodadas - Acertos;

    public void Registrar(bool acertou)
    {
        Rodadas++;
        if (acertou)
        {
            Acertos++;
        }
    }

    public void Zerar()
    {
        Rodadas = 0;
        Acertos = 0;
    }
}