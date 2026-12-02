namespace LancamentoObliquo;

public sealed class Lancamento
{
    public double VelocidadeInicial { get; }
    public double AnguloGraus { get; }
    public double Gravidade { get; }

    public double Vx { get; }          
    public double Vy0 { get; }           
    public double TempoVoo { get; }
    public double AlturaMaxima { get; }
    public double Alcance { get; }

    public Lancamento(double velocidadeInicial, double anguloGraus, double gravidade)
    {
        if (velocidadeInicial <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(velocidadeInicial), "Velocidade inválida.");
        }

        if (anguloGraus <= 0 || anguloGraus >= 90)
        {
            throw new ArgumentOutOfRangeException(nameof(anguloGraus), "O ângulo deve estar entre 0° e 90°.");
        }

        if (gravidade <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(gravidade), "Gravidade inválida.");
        }

        VelocidadeInicial = velocidadeInicial;
        AnguloGraus = anguloGraus;
        Gravidade = gravidade;

        double radianos = anguloGraus * Math.PI / 180.0;
        Vx = velocidadeInicial * Math.Cos(radianos);
        Vy0 = velocidadeInicial * Math.Sin(radianos);

        TempoVoo = 2 * Vy0 / gravidade;
        AlturaMaxima = Vy0 * Vy0 / (2 * gravidade);
        Alcance = Vx * TempoVoo;
    }

    public PointF PosicaoEm(double t)
    {
        t = Math.Clamp(t, 0, TempoVoo);

        double x = Vx * t;
        double y = Vy0 * t - 0.5 * Gravidade * t * t;

        return new PointF((float)x, (float)Math.Max(0, y));
    }

    public double VelocidadeVerticalEm(double t)
    {
        return Vy0 - Gravidade * t;
    }
}