using System.Drawing.Drawing2D;

namespace QuerNamorarComigo2;

public partial class Form1 : Form
{
    private static readonly Color NoiteFundo = Color.FromArgb(22, 22, 46);
    private static readonly Color CorDoPalco = Color.FromArgb(34, 34, 70);
    private static readonly Color Creme = Color.FromArgb(253, 246, 227);
    private static readonly Color Tinta = Color.FromArgb(24, 24, 48);
    private static readonly Color Roxo = Color.FromArgb(91, 67, 160);
    private static readonly Color Ouro = Color.FromArgb(245, 183, 49);
    private static readonly Color Acinzentado = Color.FromArgb(120, 113, 150);
    private static readonly Color LilasClaro = Color.FromArgb(196, 181, 253);

    private static readonly Color[] PaletaDosCoracoes =
    {
        Color.FromArgb(196, 181, 253),
        Color.FromArgb(251, 191, 36),
        Color.FromArgb(251, 146, 160),
        Color.FromArgb(167, 139, 250),
        Color.FromArgb(253, 224, 71)
    };

    private readonly record struct Textos(string Titulo, string Introducao, string Pergunta, Color CorDaMensagem);

    private static readonly Textos TextosIniciais = new(
        "Um bilhete para você",
        "Guardei uma pergunta por um bom tempo, e hoje encontrei coragem.",
        "Quer namorar comigo?",
        Roxo);

    private static readonly Textos TextosAceito = new(
        "Combinado!",
        "Obrigado por transformar este dia em algo especial.",
        "Agora é oficial!",
        Roxo);

    private static readonly Textos TextosRecusado = new(
        "Tudo certo",
        "Obrigado pela sinceridade, isso vale muito.",
        "Resposta recebida",
        Acinzentado);

    private readonly Convite _convite = new();
    private readonly Random _sorteio = new();
    private readonly List<Coracao> _coracoes = new();
    private readonly System.Windows.Forms.Timer _quadro = new() { Interval = 16 };

    private readonly Point _posicaoInicialDoNao = new(175, 215);
    private Point _ultimoDestino = new(-1000, -1000);
    private bool _emFuga;

    private PainelSemCintilacao _palco = null!;
    private Panel _cartao = null!;
    private Label _lblTitulo = null!;
    private Label _lblIntroducao = null!;
    private Label _lblPergunta = null!;
    private Label _lblMensagem = null!;
    private Label _lblTentativas = null!;
    private Button _btnSim = null!;
    private Button _btnNao = null!;
    private Button _btnReiniciar = null!;

    public Form1()
    {
        InitializeComponent();
        MontarInterface();

        _palco.Paint += DesenharPalco;
        _btnSim.Click += (_, _) => Responder(Decisao.Aceito);
        _btnNao.Click += (_, _) => Responder(Decisao.Recusado);
        _btnNao.MouseEnter += AoAproximarDoNao;
        _btnReiniciar.Click += (_, _) => Recomecar();

        _quadro.Tick += (_, _) =>
        {
            foreach (Coracao coracao in _coracoes)
            {
                coracao.Cair(_palco.ClientSize, _sorteio);
            }

            _palco.Invalidate();
        };

        Recomecar();
        _quadro.Start();
    }


    private void MontarInterface()
    {
        Text = "Convite Especial";
        BackColor = NoiteFundo;
        ClientSize = new Size(760, 490);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        _palco = new PainelSemCintilacao
        {
            Bounds = new Rectangle(20, 30, 360, 400),
            BackColor = CorDoPalco
        };

        _cartao = new Panel
        {
            Bounds = new Rectangle(400, 30, 340, 400),
            BackColor = Creme
        };

        _lblTitulo = NovoRotulo("", new Rectangle(10, 18, 320, 40), "Georgia", 19f, Tinta, FontStyle.Bold);
        _lblIntroducao = NovoRotulo("", new Rectangle(25, 66, 290, 70), "Georgia", 11f, Roxo, FontStyle.Italic);
        _lblPergunta = NovoRotulo("", new Rectangle(10, 145, 320, 56), "Georgia", 17f, Tinta, FontStyle.Bold);
        _lblMensagem = NovoRotulo("", new Rectangle(20, 290, 300, 50), "Segoe UI", 11.5f, Roxo);
        _lblTentativas = NovoRotulo("", new Rectangle(20, 350, 300, 24), "Segoe UI", 9.5f, Acinzentado);

        _btnSim = NovoBotao("SIM, QUERO!", new Rectangle(25, 215, 140, 52), Ouro, Tinta, Ouro);
        _btnNao = NovoBotao("Não", new Rectangle(175, 215, 140, 52), Creme, Tinta, Tinta);

        _cartao.Controls.AddRange(new Control[]
        {
            _lblTitulo, _lblIntroducao, _lblPergunta, _btnSim, _btnNao, _lblMensagem, _lblTentativas
        });

        _btnReiniciar = new Button
        {
            Text = "↺  recomeçar",
            Bounds = new Rectangle(20, 445, 160, 28),
            BackColor = NoiteFundo,
            ForeColor = LilasClaro,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Underline),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _btnReiniciar.FlatAppearance.BorderSize = 0;
        _btnReiniciar.FlatAppearance.MouseOverBackColor = NoiteFundo;
        _btnReiniciar.FlatAppearance.MouseDownBackColor = NoiteFundo;

        Label rodape = NovoRotulo("Feito à mão, em C#.", new Rectangle(400, 445, 340, 28),
                                  "Georgia", 9f, Acinzentado, FontStyle.Italic, ContentAlignment.MiddleRight);

        Controls.AddRange(new Control[] { _palco, _cartao, _btnReiniciar, rodape });
    }

    private static Label NovoRotulo(string texto, Rectangle area, string fonte, float tamanho, Color cor,
                                    FontStyle estilo = FontStyle.Regular,
                                    ContentAlignment alinhamento = ContentAlignment.MiddleCenter)
    {
        return new Label
        {
            AutoSize = false,
            Text = texto,
            Bounds = area,
            ForeColor = cor,
            BackColor = Color.Transparent,
            Font = new Font(fonte, tamanho, estilo),
            TextAlign = alinhamento
        };
    }

    private static Button NovoBotao(string texto, Rectangle area, Color fundo, Color letra, Color borda)
    {
        var botao = new Button
        {
            Text = texto,
            Bounds = area,
            BackColor = fundo,
            ForeColor = letra,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        botao.FlatAppearance.BorderSize = 2;
        botao.FlatAppearance.BorderColor = borda;
        return botao;
    }


    private void Responder(Decisao decisao)
    {
        if (_convite.Resposta != Decisao.Pendente)
        {
            return;
        }

        if (decisao == Decisao.Aceito)
        {
            _convite.Aceitar();
            AplicarTextos(TextosAceito);
            SoltarCoracoes(35, 2f);
        }
        else
        {
            _convite.Recusar();
            AplicarTextos(TextosRecusado);
            SoltarCoracoes(5, 1f);
        }

        GuardarBotaoNao();
        _btnSim.Enabled = false;
        _btnNao.Enabled = false;

        AtualizarRotulosDinamicos();
        _palco.Invalidate();
    }

    private void Recomecar()
    {
        _convite.Reiniciar();
        GuardarBotaoNao();

        AplicarTextos(TextosIniciais);
        _btnSim.Enabled = true;
        _btnNao.Enabled = true;

        SoltarCoracoes(14, 1f);
        AtualizarRotulosDinamicos();
        _palco.Invalidate();
    }

    private void AplicarTextos(Textos textos)
    {
        _lblTitulo.Text = textos.Titulo;
        _lblIntroducao.Text = textos.Introducao;
        _lblPergunta.Text = textos.Pergunta;
        _lblMensagem.ForeColor = textos.CorDaMensagem;
    }

    private void AtualizarRotulosDinamicos()
    {
        _lblMensagem.Text = _convite.Mensagem;
        _lblTentativas.Text = $"Tentativas de fuga: {_convite.Fugas}";
    }


    private void AoAproximarDoNao(object? sender, EventArgs e)
    {
        if (_emFuga || !_convite.RegistrarFuga())
        {
            return;
        }

        _emFuga = true;
        TeletransportarNao();
        AtualizarRotulosDinamicos();
        _emFuga = false;
    }

    private void TeletransportarNao()
    {
        _btnNao.Parent = _palco;

        Size area = _palco.ClientSize;
        int maxX = Math.Max(11, area.Width - _btnNao.Width - 10);
        int maxY = Math.Max(9, area.Height - _btnNao.Height - 8);

        Point destino;
        int tentativas = 0;

        do
        {
            destino = new Point(_sorteio.Next(10, maxX), _sorteio.Next(8, maxY));
            tentativas++;
        }
        while (Distancia(destino, _ultimoDestino) < 160 && tentativas < 40);

        _ultimoDestino = destino;
        _btnNao.Location = destino;
        _btnNao.BringToFront();
    }

    private void GuardarBotaoNao()
    {
        _btnNao.Parent = _cartao;
        _btnNao.Location = _posicaoInicialDoNao;
        _btnNao.BringToFront();
        _ultimoDestino = new Point(-1000, -1000);
    }

    private static double Distancia(Point a, Point b)
    {
        return Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }


    private void SoltarCoracoes(int quantidade, float multiplicadorDeVelocidade)
    {
        _coracoes.Clear();
        Size area = _palco.ClientSize;

        for (int i = 0; i < quantidade; i++)
        {
            float tamanho = _sorteio.Next(12, 30);
            float x = _sorteio.Next(0, Math.Max(1, area.Width - (int)tamanho));
            float y = _sorteio.Next(0, Math.Max(1, area.Height));
            float velocidade = _sorteio.Next(8, 20) / 10f * multiplicadorDeVelocidade;
            float balanco = _sorteio.Next(4, 13);
            Color cor = PaletaDosCoracoes[_sorteio.Next(PaletaDosCoracoes.Length)];

            _coracoes.Add(new Coracao(x, y, tamanho, velocidade, cor, balanco));
        }
    }



    private void DesenharPalco(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (Coracao coracao in _coracoes)
        {
            coracao.Desenhar(g);
        }

        switch (_convite.Resposta)
        {
            case Decisao.Pendente:
                DesenharPresente(g);
                break;

            case Decisao.Aceito:
            
                DesenharCoracaoCentral(g, 190, Color.FromArgb(55, Ouro));
                DesenharCoracaoCentral(g, 140, Ouro);
                break;

            default:
                DesenharCoracaoCentral(g, 120, Color.FromArgb(148, 148, 184));
                break;
        }
    }

    private void DesenharPresente(Graphics g)
    {
        Size a = _palco.ClientSize;
        int cx = a.Width / 2;
        int chao = a.Height / 2 + 70;

        using (var sombra = new SolidBrush(Color.FromArgb(50, 0, 0, 0)))
        {
            g.FillEllipse(sombra, cx - 90, chao + 4, 180, 18);
        }

        using (var caixa = new SolidBrush(Color.FromArgb(167, 139, 250)))
        using (var tampa = new SolidBrush(Color.FromArgb(124, 77, 230)))
        using (var fita = new SolidBrush(Ouro))
        using (var contornoLaco = new Pen(Color.FromArgb(200, 140, 20), 2f))
        {
            g.FillRectangle(caixa, cx - 70, chao - 100, 140, 100);
            g.FillRectangle(tampa, cx - 80, chao - 130, 160, 34);
            g.FillRectangle(fita, cx - 12, chao - 130, 24, 130);


            g.FillEllipse(fita, cx - 44, chao - 166, 44, 38);
            g.FillEllipse(fita, cx, chao - 166, 44, 38);
            g.DrawEllipse(contornoLaco, cx - 44, chao - 166, 44, 38);
            g.DrawEllipse(contornoLaco, cx, chao - 166, 44, 38);
            g.FillEllipse(fita, cx - 10, chao - 156, 20, 20);
            g.DrawEllipse(contornoLaco, cx - 10, chao - 156, 20, 20);
        }
    }

    private void DesenharCoracaoCentral(Graphics g, int tamanho, Color cor)
    {
        Size a = _palco.ClientSize;
        new Coracao((a.Width - tamanho) / 2f, (a.Height - tamanho) / 2f, tamanho, 0, cor)
            .Desenhar(g);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _quadro.Stop();
        _quadro.Dispose();
        base.OnFormClosed(e);
    }
}