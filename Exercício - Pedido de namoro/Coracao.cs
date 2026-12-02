namespace QuerNamorarComigo2;

public class Coracao
{
    private const int PontosDoContorno = 48;

    private float _fase;  

    public float BaseX { get; set; }
    public float Y { get; set; }
    public float Tamanho { get; }
    public float Velocidade { get; }
    public float Balanco { get; }     
    public Color Cor { get; }

    public float X => BaseX + Balanco * (float)Math.Sin(_fase);

    public Coracao(float x, float y, float tamanho, float velocidade, Color cor, float balanco = 0f)
    {
        if (tamanho <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tamanho), "O tamanho deve ser positivo.");
        }

        BaseX = x;
        Y = y;
        Tamanho = tamanho;
        Velocidade = velocidade;
        Cor = cor;
        Balanco = balanco;
        _fase = (float)(Random.Shared.NextDouble() * Math.PI * 2);
    }

    public void Cair(Size area, Random sorteio)
    {
        Y += Velocidade;
        _fase += 0.05f;

        if (Y > area.Height)
        {
            Y = -Tamanho;
            BaseX = sorteio.Next(0, Math.Max(1, area.Width - (int)Tamanho));
        }
    }

    public void Desenhar(Graphics g)
    {
        float centroX = X + Tamanho / 2f;
        float centroY = Y + Tamanho / 2f;
        float escala = Tamanho / 32f;

        var contorno = new PointF[PontosDoContorno];

        for (int i = 0; i < PontosDoContorno; i++)
        {
            double t = 2 * Math.PI * i / PontosDoContorno;

            double px = 16 * Math.Pow(Math.Sin(t), 3);
            double py = 13 * Math.Cos(t) - 5 * Math.Cos(2 * t) - 2 * Math.Cos(3 * t) - Math.Cos(4 * t);

            contorno[i] = new PointF(
                centroX + (float)px * escala,
                centroY - (float)(py + 3) * escala);
        }

        using var pincel = new SolidBrush(Cor);
        g.FillPolygon(pincel, contorno);
    }
}