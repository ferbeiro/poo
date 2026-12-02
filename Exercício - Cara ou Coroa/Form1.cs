using CaraouCoroa;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace CaraouCoroa;

public partial class Form1 : Form
{
    private static readonly Color Papel = Color.FromArgb(245, 243, 238);
    private static readonly Color Marinho = Color.FromArgb(30, 41, 59);
    private static readonly Color Coral = Color.FromArgb(244, 114, 92);
    private static readonly Color Ardosia = Color.FromArgb(100, 116, 139);
    private static readonly Color Acerto = Color.FromArgb(22, 163, 74);
    private static readonly Color Erro = Color.FromArgb(220, 38, 38);

    private const int ColunaX = 410;
    private const int DuracaoMs = 1400;

    private readonly Moeda _moeda = new(200);
    private readonly Placar _placar = new();
    private readonly System.Windows.Forms.Timer _quadro = new() { Interval = 16 };
    private readonly Stopwatch _cronometro = new();

    private Face? _palpite;
    private Face _faceInicial;
    private Face _faceFinal;
    private int _meiasVoltas;
    private float _escala = 1f;
    private bool _girando;

    private PainelSemCintilacao _painelMoeda = null!;
    private Label _lblRodadas = null!;
    private Label _lblAcertos = null!;
    private Label _lblErros = null!;
    private Label _lblEscolha = null!;
    private Label _lblResultado = null!;
    private Button _btnCara = null!;
    private Button _btnCoroa = null!;
    private Button _btnLancar = null!;
    private Button _btnReiniciar = null!;

    public Form1()
    {
        InitializeComponent();
        MontarInterface();

        _quadro.Tick += PassoDaAnimacao;
        ReiniciarTudo();
    }

    private void MontarInterface()
    {
        Text = "Moeda da Sorte";
        BackColor = Papel;
        ClientSize = new Size(780, 510);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(NovoRotulo("Cara ou Coroa?", new Rectangle(30, 18, 420, 48),
                                "Georgia", 26f, Marinho, FontStyle.Bold));
        Controls.Add(NovoRotulo("Escolha um lado e teste a sua sorte", new Rectangle(32, 62, 420, 24),
                                "Segoe UI", 10.5f, Ardosia));

        _painelMoeda = new PainelSemCintilacao
        {
            Bounds = new Rectangle(30, 100, 340, 340),
            BackColor = Color.White
        };
        _painelMoeda.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            _moeda.Desenhar(e.Graphics, _painelMoeda.ClientSize, _escala);
        };
        Controls.Add(_painelMoeda);

        _lblEscolha = NovoRotulo("", new Rectangle(ColunaX, 100, 340, 28),
                                 "Segoe UI", 12f, Marinho, FontStyle.Bold);

        _btnCara = NovoBotaoDeContorno("☺  Cara", new Rectangle(ColunaX, 136, 160, 50));
        _btnCoroa = NovoBotaoDeContorno("★  Coroa", new Rectangle(ColunaX + 180, 136, 160, 50));
        _btnCara.Click += (_, _) => Palpitar(Face.Cara);
        _btnCoroa.Click += (_, _) => Palpitar(Face.Coroa);

        _btnLancar = new Button
        {
            Text = "Lançar a moeda",
            Bounds = new Rectangle(ColunaX, 202, 340, 56),
            BackColor = Coral,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _btnLancar.FlatAppearance.BorderSize = 0;
        _btnLancar.Click += (_, _) => IniciarLancamento();

        _lblResultado = NovoRotulo("", new Rectangle(ColunaX, 268, 340, 50),
                                   "Segoe UI", 11.5f, Marinho);

        Controls.Add(NovoRotulo("PLACAR", new Rectangle(ColunaX, 330, 340, 20),
                                "Segoe UI", 9f, Ardosia, FontStyle.Bold));
        _lblRodadas = AdicionarLinhaDoPlacar("Rodadas", 354, Marinho);
        _lblAcertos = AdicionarLinhaDoPlacar("Acertos", 392, Acerto);
        _lblErros = AdicionarLinhaDoPlacar("Erros", 430, Erro);

        _btnReiniciar = new Button
        {
            Text = "↺  zerar placar",
            Bounds = new Rectangle(ColunaX, 472, 200, 28),
            BackColor = Papel,
            ForeColor = Ardosia,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Underline),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _btnReiniciar.FlatAppearance.BorderSize = 0;
        _btnReiniciar.FlatAppearance.MouseOverBackColor = Papel;
        _btnReiniciar.FlatAppearance.MouseDownBackColor = Papel;
        _btnReiniciar.Click += (_, _) => ReiniciarTudo();

        Controls.AddRange(new Control[]
        {
            _lblEscolha, _btnCara, _btnCoroa, _btnLancar, _lblResultado, _btnReiniciar
        });
    }

    private Label AdicionarLinhaDoPlacar(string nome, int y, Color corDoValor)
    {
        var linha = new Panel { Bounds = new Rectangle(ColunaX, y, 340, 36), BackColor = Color.White };

        Label valor = NovoRotulo("0", new Rectangle(220, 0, 108, 36), "Georgia", 16f,
                                 corDoValor, FontStyle.Bold, ContentAlignment.MiddleRight);

        linha.Controls.Add(NovoRotulo(nome, new Rectangle(12, 0, 200, 36), "Segoe UI", 11f, Ardosia));
        linha.Controls.Add(valor);

        Controls.Add(linha);
        return valor;
    }

    private static Label NovoRotulo(string texto, Rectangle area, string fonte, float tamanho, Color cor,
                                    FontStyle estilo = FontStyle.Regular,
                                    ContentAlignment alinhamento = ContentAlignment.MiddleLeft)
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

    private static Button NovoBotaoDeContorno(string texto, Rectangle area)
    {
        var botao = new Button
        {
            Text = texto,
            Bounds = area,
            BackColor = Color.White,
            ForeColor = Marinho,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        botao.FlatAppearance.BorderSize = 2;
        botao.FlatAppearance.BorderColor = Marinho;
        return botao;
    }

    private void Palpitar(Face face)
    {
        _palpite = face;
        _lblEscolha.Text = $"Seu palpite: {(face == Face.Cara ? "Cara" : "Coroa")}";
        PintarBotoesDePalpite();
        Mensagem("Palpite registrado. Agora é só lançar!", Marinho);
    }

    private void PintarBotoesDePalpite()
    {
        Estilizar(_btnCara, _palpite == Face.Cara);
        Estilizar(_btnCoroa, _palpite == Face.Coroa);
    }

    private static void Estilizar(Button botao, bool selecionado)
    {
        botao.BackColor = selecionado ? Marinho : Color.White;
        botao.ForeColor = selecionado ? Color.White : Marinho;
    }

    private void IniciarLancamento()
    {
        if (_girando)
        {
            return;
        }

        if (_palpite is null)
        {
            Mensagem("Escolha Cara ou Coroa antes de lançar!", Marinho);
            return;
        }

        _faceFinal = Moeda.Sortear();
        _faceInicial = _moeda.FaceVisivel ?? Face.Cara;

        _meiasVoltas = 6 + (_faceFinal == _faceInicial ? 0 : 1);

        _girando = true;
        TravarControles(true);
        Mensagem("A moeda está no ar...", Ardosia);

        _cronometro.Restart();
        _quadro.Start();
    }

    private void PassoDaAnimacao(object? sender, EventArgs e)
    {
        double progresso = Math.Min(1.0, _cronometro.ElapsedMilliseconds / (double)DuracaoMs);
        double angulo = progresso * _meiasVoltas * Math.PI;

        int lado = (int)((angulo + Math.PI / 2) / Math.PI);
        _moeda.Mostrar(lado % 2 == 0 ? _faceInicial : Moeda.Oposta(_faceInicial));
        _escala = (float)Math.Abs(Math.Cos(angulo));

        if (progresso >= 1.0)
        {
            FinalizarLancamento();
            return;
        }

        _painelMoeda.Invalidate();
    }

    private void FinalizarLancamento()
    {
        _quadro.Stop();
        _girando = false;
        _escala = 1f;
        _moeda.Mostrar(_faceFinal);

        bool acertou = _faceFinal == _palpite;
        _placar.Registrar(acertou);

        if (acertou)
        {
            Mensagem("Acertou! A sorte está do seu lado.", Acerto);
        }
        else
        {
            Mensagem("Errou desta vez. Tente de novo!", Erro);
        }

        AtualizarPlacar();
        TravarControles(false);
        _painelMoeda.Invalidate();
    }

    private void ReiniciarTudo()
    {
        _quadro.Stop();
        _girando = false;
        _escala = 1f;

        _placar.Zerar();
        _palpite = null;
        _moeda.Mostrar(null);

        _lblEscolha.Text = "Seu palpite: nenhum";
        PintarBotoesDePalpite();
        Mensagem("Escolha um lado e lance a moeda.", Marinho);

        TravarControles(false);
        AtualizarPlacar();
        _painelMoeda.Invalidate();
    }


    private void AtualizarPlacar()
    {
        _lblRodadas.Text = _placar.Rodadas.ToString();
        _lblAcertos.Text = _placar.Acertos.ToString();
        _lblErros.Text = _placar.Erros.ToString();
    }

    private void Mensagem(string texto, Color cor)
    {
        _lblResultado.Text = texto;
        _lblResultado.ForeColor = cor;
    }

    private void TravarControles(bool travar)
    {
        foreach (Button botao in new[] { _btnCara, _btnCoroa, _btnLancar, _btnReiniciar })
        {
            botao.Enabled = !travar;
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _quadro.Stop();
        _quadro.Dispose();
        base.OnFormClosed(e);
    }
}