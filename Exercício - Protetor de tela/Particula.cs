using System.Drawing.Drawing2D;
using System.Numerics;

namespace ProtetorDeTela;

public class Particula
{
    private const int TamanhoMaximoDaCauda = 24;

    private readonly Queue<Vector2> _cauda = new();

    public Vector2 Posicao { get; private set; }
    public Vector2 Velocidade { get; private set; }
    public float Raio { get; }
    public Color Cor { get; }

    public Particula(Vector2 centro, float diametro, Vector2 velocidade, Color cor)
    {
        if (diametro <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(diametro), "O diâmetro deve ser positivo.");
        }

        Posicao = centro;
        Velocidade = velocidade;
        Raio = diametro / 2f;
        Cor = cor;
    }

    public static IEnumerable<Particula> ConjuntoInicial()
    {
        (float x, float y, float d, float vx, float vy, Color cor)[] modelos =
        {
            (120,  90, 46,  3,  4, Color.FromArgb(255, 138, 76)),    
            (340, 220, 64, -2,  3, Color.FromArgb(45, 212, 191)),    
            (560, 380, 30,  5, -3, Color.FromArgb(190, 242, 100)),   
            (220, 330, 38, -4, -2, Color.FromArgb(244, 114, 182)),   
            (700, 140, 52,  3, -3, Color.FromArgb(250, 204, 21))    
        };

        return modelos.Select(m => new Particula(
            new Vector2(m.x + m.d / 2f, m.y + m.d / 2f),
            m.d,
            new Vector2(m.vx, m.vy) * 60f,
            m.cor));
    }

    public void Atualizar(float segundos, SizeF limites)
    {
        _cauda.Enqueue(Posicao);
        while (_cauda.Count > TamanhoMaximoDaCauda)
        {
            _cauda.Dequeue();
        }

        Vector2 pos = Posicao + Velocidade * segundos;
        Vector2 vel = Velocidade;

        if (pos.X - Raio < 0)
        {
            pos.X = Raio;
            vel.X = Math.Abs(vel.X);
        }
        else if (pos.X + Raio > limites.Width)
        {
            pos.X = limites.Width - Raio;
            vel.X = -Math.Abs(vel.X);
        }

        if (pos.Y - Raio < 0)
        {
            pos.Y = Raio;
            vel.Y = Math.Abs(vel.Y);
        }
        else if (pos.Y + Raio > limites.Height)
        {
            pos.Y = limites.Height - Raio;
            vel.Y = -Math.Abs(vel.Y);
        }

        Posicao = pos;
        Velocidade = vel;
    }

    public void Desenhar(Graphics g)
    {
        DesenharCauda(g);
        DesenharAura(g);

        float diametro = Raio * 2f;

        using (var interior = new SolidBrush(Color.FromArgb(45, Cor)))
        {
            g.FillEllipse(interior, Posicao.X - Raio, Posicao.Y - Raio, diametro, diametro);
        }

        using (var aro = new Pen(Cor, 3f))
        {
            g.DrawEllipse(aro, Posicao.X - Raio, Posicao.Y - Raio, diametro, diametro);
        }

        float r = Math.Max(2f, Raio * 0.25f);
        using var ponto = new SolidBrush(Color.FromArgb(230, Color.White));
        g.FillEllipse(ponto, Posicao.X - r, Posicao.Y - r, r * 2, r * 2);
    }

    private void DesenharCauda(Graphics g)
    {
        if (_cauda.Count < 2)
        {
            return;
        }

        Vector2[] pontos = _cauda.ToArray();

        for (int i = 1; i < pontos.Length; i++)
        {
            float progresso = (float)i / pontos.Length;
            int opacidade = (int)(20 + 150 * progresso);
            float espessura = 1f + Raio * 1.2f * progresso;

            using var caneta = new Pen(Color.FromArgb(opacidade, Cor), espessura)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            g.DrawLine(caneta, pontos[i - 1].X, pontos[i - 1].Y, pontos[i].X, pontos[i].Y);
        }
    }

    private void DesenharAura(Graphics g)
    {
        float raioAura = Raio + 10f;

        using var caminho = new GraphicsPath();
        caminho.AddEllipse(Posicao.X - raioAura, Posicao.Y - raioAura, raioAura * 2, raioAura * 2);

        using var aura = new PathGradientBrush(caminho)
        {
            CenterColor = Color.FromArgb(90, Cor),
            SurroundColors = new[] { Color.FromArgb(0, Cor) }
        };

        g.FillPath(aura, caminho);
    }
}