using CaraouCoroa;
using System.Drawing.Drawing2D;

namespace CaraouCoroa;

public class Moeda
{
    private static readonly Color PrataClara = Color.FromArgb(226, 232, 240);
    private static readonly Color PrataEscura = Color.FromArgb(100, 116, 139);
    private static readonly Color Miolo = Color.FromArgb(203, 213, 225);
    private static readonly Color Anel = Color.FromArgb(71, 85, 105);
    private static readonly Color Tinta = Color.FromArgb(30, 41, 59);

    public int Diametro { get; }

    public Face? FaceVisivel { get; private set; }

    public Moeda(int diametro)
    {
        if (diametro < 60)
        {
            throw new ArgumentOutOfRangeException(nameof(diametro), "O diâmetro mínimo é 60.");
        }

        Diametro = diametro;
    }

    public static Face Sortear()
    {
        return Random.Shared.Next(2) == 0 ? Face.Cara : Face.Coroa;
    }

    public static Face Oposta(Face face)
    {
        return face == Face.Cara ? Face.Coroa : Face.Cara;
    }

    public void Mostrar(Face? face)
    {
        FaceVisivel = face;
    }

    public void Desenhar(Graphics g, Size area, float escalaHorizontal)
    {
        float escala = Math.Clamp(escalaHorizontal, 0.08f, 1f);
        float largura = Diametro * escala;

        var caixa = new RectangleF(
            (area.Width - largura) / 2f,
            (area.Height - Diametro) / 2f,
            largura,
            Diametro);

        using (var sombra = new SolidBrush(Color.FromArgb(40, 15, 23, 42)))
        {
            g.FillEllipse(sombra, area.Width / 2f - largura * 0.42f, caixa.Bottom + 10,
                          largura * 0.84f, 16f);
        }

        using (var degrade = new LinearGradientBrush(caixa, PrataClara, PrataEscura, 45f))
        {
            g.FillEllipse(degrade, caixa);
        }

        RectangleF miolo = RectangleF.Inflate(caixa, -8f * escala, -8f);
        using (var corpo = new SolidBrush(Miolo))
        {
            g.FillEllipse(corpo, miolo);
        }

        RectangleF anel = RectangleF.Inflate(caixa, -20f * escala, -20f);
        using (var caneta = new Pen(Anel, 2f) { DashStyle = DashStyle.Dash })
        {
            g.DrawEllipse(caneta, anel);
        }

        (string simbolo, string legenda) = FaceVisivel switch
        {
            Face.Cara => ("☺", "CARA"),
            Face.Coroa => ("★", "COROA"),
            _ => ("?", "SORTE")
        };

        GraphicsState estado = g.Save();
        g.TranslateTransform(caixa.X + largura / 2f, caixa.Y + Diametro / 2f);
        g.ScaleTransform(escala, 1f);

        using (var fonteSimbolo = new Font("Segoe UI Symbol", 54f))
        using (var fonteLegenda = new Font("Georgia", 13f, FontStyle.Bold))
        using (var pincel = new SolidBrush(Tinta))
        using (var centro = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        })
        {
            g.DrawString(simbolo, fonteSimbolo, pincel, 0f, -16f, centro);
            g.DrawString(legenda, fonteLegenda, pincel, 0f, 58f, centro);
        }

        g.Restore(estado);
    }
}