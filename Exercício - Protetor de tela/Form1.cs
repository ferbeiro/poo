using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace ProtetorDeTela;

public partial class Form1 : Form
{
    private const int QuantidadeDeBrilhos = 140;

    private static readonly Color Agua = Color.FromArgb(45, 212, 191);

    private readonly List<Particula> _particulas = new();
    private readonly Random _sorteio = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };
    private readonly Stopwatch _cronometro = Stopwatch.StartNew();

    private Bitmap? _fundo;
    private TimeSpan _instanteAnterior = TimeSpan.Zero;
    private bool _pausado;

    public Form1()
    {
        InitializeComponent();

        Text = "Protetor de Tela";
        BackColor = Color.FromArgb(20, 20, 40);
        ClientSize = new Size(1000, 620);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        DoubleBuffered = true;

        KeyUp += AoSoltarTecla;
        _timer.Tick += AoQuadro;

        Recomecar();
        _timer.Start();
    }


    private void Recomecar()
    {
        _particulas.Clear();
        _particulas.AddRange(Particula.ConjuntoInicial());

        GerarFundo();
        _pausado = false;
        Invalidate();
    }

    private void AoQuadro(object? sender, EventArgs e)
    {
        TimeSpan agora = _cronometro.Elapsed;
        float segundos = (float)(agora - _instanteAnterior).TotalSeconds;
        _instanteAnterior = agora;

        if (_pausado)
        {
            return;
        }

        segundos = Math.Min(segundos, 0.05f);

        foreach (Particula particula in _particulas)
        {
            particula.Atualizar(segundos, ClientSize);
        }

        Invalidate();
    }

    private void AoSoltarTecla(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
                _pausado = !_pausado;
                Invalidate();
                break;

            case Keys.R:
                Recomecar();
                break;

            case Keys.Escape:
                Close();
                break;
        }
    }

    private void GerarFundo()
    {
        int largura = ClientSize.Width;
        int altura = ClientSize.Height;

        _fundo?.Dispose();
        _fundo = new Bitmap(largura, altura);

        using Graphics g = Graphics.FromImage(_fundo);

        using (var degrade = new LinearGradientBrush(
            new Rectangle(0, 0, largura, altura),
            Color.FromArgb(34, 12, 66),
            Color.FromArgb(8, 38, 58),
            90f))
        {
            g.FillRectangle(degrade, 0, 0, largura, altura);
        }

        using var traco = new Pen(Color.FromArgb(120, Color.White), 1f);
        for (int i = 0; i < QuantidadeDeBrilhos; i++)
        {
            int x = _sorteio.Next(largura);
            int y = _sorteio.Next(altura);
            int t = _sorteio.Next(2, 5);

            g.DrawLine(traco, x - t, y, x + t, y);
            g.DrawLine(traco, x, y - t, x, y + t);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (_fundo is not null)
        {
            g.DrawImageUnscaled(_fundo, 0, 0);
        }

        foreach (Particula particula in _particulas)
        {
            particula.Desenhar(g);
        }

        DesenharTextos(g);

        if (_pausado)
        {
            DesenharCartaoDePausa(g);
        }
    }

    private void DesenharTextos(Graphics g)
    {
        using var fonteTitulo = new Font("Consolas", 24f, FontStyle.Bold);
        using var fonteSub = new Font("Consolas", 11f);
        using var fonteAtalhos = new Font("Consolas", 10f);
        using var branco = new SolidBrush(Color.FromArgb(230, Color.White));
        using var cinza = new SolidBrush(Color.FromArgb(170, 190, 200));
        using var direita = new StringFormat { Alignment = StringAlignment.Far };

        g.DrawString("universe", fonteTitulo, branco, 24, ClientSize.Height - 66);
        g.DrawString("// protetor de tela", fonteSub, cinza, 28, ClientSize.Height - 28);

        g.DrawString("[espaço] pausar    [r] reiniciar    [esc] sair",
                     fonteAtalhos, cinza, ClientSize.Width - 20, 16, direita);
    }

    private void DesenharCartaoDePausa(Graphics g)
    {
        using var vidro = new SolidBrush(Color.FromArgb(120, 0, 0, 0));
        using var fundoCartao = new SolidBrush(Color.FromArgb(235, 18, 18, 40));
        using var borda = new Pen(Agua, 2f);
        using var barra = new SolidBrush(Agua);
        using var branco = new SolidBrush(Color.White);
        using var fonteGrande = new Font("Consolas", 20f, FontStyle.Bold);
        using var fontePequena = new Font("Consolas", 11f);
        using var centro = new StringFormat { Alignment = StringAlignment.Center };

        g.FillRectangle(vidro, ClientRectangle);

        int cx = ClientSize.Width / 2;
        int cy = ClientSize.Height / 2;
        var cartao = new Rectangle(cx - 190, cy - 80, 380, 160);

        g.FillRectangle(fundoCartao, cartao);
        g.DrawRectangle(borda, cartao);

        g.FillRectangle(barra, cx - 20, cy - 62, 12, 34);
        g.FillRectangle(barra, cx + 8, cy - 62, 12, 34);

        g.DrawString("pausado", fonteGrande, branco, cx, cy - 18, centro);
        g.DrawString("aperte espaço para continuar", fontePequena, branco, cx, cy + 24, centro);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        _fundo?.Dispose();
        base.OnFormClosed(e);
    }
}