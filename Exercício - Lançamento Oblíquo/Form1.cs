using LancamentoObliquo;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace LancamentoObliquo;

public partial class Form1 : Form
{
    private enum Estado
    {
        Pronto,
        Executando,
        Pausado
    }

    private static readonly Color Papel = Color.FromArgb(244, 241, 234);
    private static readonly Color Tinta = Color.FromArgb(15, 23, 42);
    private static readonly Color Ardosia = Color.FromArgb(100, 116, 139);
    private static readonly Color Laranja = Color.FromArgb(234, 88, 12);
    private static readonly Color Verde = Color.FromArgb(15, 118, 110);
    private static readonly Color Roxo = Color.FromArgb(124, 58, 237);
    private static readonly Color Azul = Color.FromArgb(37, 99, 235);
    private static readonly Color Vermelho = Color.FromArgb(220, 38, 38);

    private Lancamento _lancamento = new(30, 45, 9.81);
    private readonly Percurso _percurso = new();
    private readonly PlanoCartesiano _plano = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };

    private Estado _estado = Estado.Pronto;
    private double _tempoSimulado;
    private long _ultimoTick;

    private NumericUpDown _nudVelocidade = null!;
    private NumericUpDown _nudAngulo = null!;
    private ComboBox _cmbGravidade = null!;
    private Button _btnLancar = null!;
    private Button _btnPausar = null!;
    private Button _btnReiniciar = null!;
    private Label _lblAlcance = null!;
    private Label _lblAltura = null!;
    private Label _lblTempo = null!;
    private Label _lblStatus = null!;
    private PainelSemCintilacao _painelGrafico = null!;

    public Form1()
    {
        InitializeComponent();
        MontarInterface();

        _nudVelocidade.ValueChanged += ParametrosAlterados;
        _nudAngulo.ValueChanged += ParametrosAlterados;
        _cmbGravidade.SelectedIndexChanged += ParametrosAlterados;

        _btnLancar.Click += (_, _) => Lancar();
        _btnPausar.Click += (_, _) => AlternarPausa();
        _btnReiniciar.Click += (_, _) => Preparar();

        _painelGrafico.Paint += DesenharGrafico;
        _timer.Tick += AoTick;

        Preparar();
    }


    private void MontarInterface()
    {
        Text = "Lançamento Oblíquo";
        BackColor = Papel;
        ForeColor = Tinta;
        Font = new Font("Segoe UI", 10f);
        ClientSize = new Size(1000, 650);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(NovoRotulo("Lançamento Oblíquo", new Rectangle(20, 12, 600, 40),
                                "Georgia", 22f, Tinta, FontStyle.Bold));
        Controls.Add(NovoRotulo("Simulador de trajetórias, sem resistência do ar",
                                new Rectangle(22, 50, 600, 22), "Segoe UI", 10f, Ardosia));

        var barra = new Panel { Bounds = new Rectangle(20, 80, 960, 84), BackColor = Color.White };

        _nudVelocidade = NovoNumerico(15, minimo: 5, maximo: 60, valor: 30);
        _nudAngulo = NovoNumerico(185, minimo: 10, maximo: 80, valor: 45);

        _cmbGravidade = new ComboBox
        {
            Bounds = new Rectangle(355, 34, 200, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10.5f),
            DisplayMember = nameof(Ambiente.Descricao),
            DataSource = Ambiente.Todos
        };

        _btnLancar = NovoBotao("Lançar", new Rectangle(590, 20, 120, 44), Laranja, true);
        _btnPausar = NovoBotao("Pausar", new Rectangle(720, 20, 110, 44), Tinta, false);
        _btnReiniciar = NovoBotao("Reiniciar", new Rectangle(840, 20, 105, 44), Tinta, false);

        barra.Controls.AddRange(new Control[]
        {
            NovoRotulo("Velocidade (m/s)", new Rectangle(15, 8, 150, 22), "Segoe UI", 9f, Ardosia, FontStyle.Bold),
            _nudVelocidade,
            NovoRotulo("Ângulo (°)", new Rectangle(185, 8, 150, 22), "Segoe UI", 9f, Ardosia, FontStyle.Bold),
            _nudAngulo,
            NovoRotulo("Gravidade", new Rectangle(355, 8, 200, 22), "Segoe UI", 9f, Ardosia, FontStyle.Bold),
            _cmbGravidade,
            _btnLancar, _btnPausar, _btnReiniciar
        });
        Controls.Add(barra);

        _painelGrafico = new PainelSemCintilacao
        {
            Bounds = new Rectangle(20, 178, 690, 410),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(_painelGrafico);

        _lblAlcance = AdicionarCartao("ALCANCE", 178, Verde);
        _lblAltura = AdicionarCartao("ALTURA MÁXIMA", 318, Roxo);
        _lblTempo = AdicionarCartao("TEMPO DE VOO", 458, Azul);

        _lblStatus = NovoRotulo("", new Rectangle(20, 598, 960, 32), "Segoe UI", 10f, Tinta);
        _lblStatus.BackColor = Color.White;
        _lblStatus.Padding = new Padding(12, 0, 0, 0);
        Controls.Add(_lblStatus);
    }

    private Label AdicionarCartao(string titulo, int y, Color cor)
    {
        var cartao = new Panel { Bounds = new Rectangle(730, y, 250, 130), BackColor = Color.White };

        cartao.Controls.Add(new Panel { Bounds = new Rectangle(0, 0, 6, 130), BackColor = cor });
        cartao.Controls.Add(NovoRotulo(titulo, new Rectangle(22, 14, 220, 22), "Segoe UI", 9f, Ardosia, FontStyle.Bold));

        Label valor = NovoRotulo("", new Rectangle(22, 44, 220, 64), "Consolas", 26f, cor, FontStyle.Bold);
        cartao.Controls.Add(valor);

        Controls.Add(cartao);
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

    private static NumericUpDown NovoNumerico(int x, int minimo, int maximo, int valor)
    {
        return new NumericUpDown
        {
            Bounds = new Rectangle(x, 34, 150, 32),
            Minimum = minimo,
            Maximum = maximo,
            Value = valor,
            Font = new Font("Consolas", 12f),
            BackColor = Color.White,
            ForeColor = Tinta
        };
    }

    private static Button NovoBotao(string texto, Rectangle area, Color cor, bool preenchido)
    {
        var botao = new Button
        {
            Text = texto,
            Bounds = area,
            BackColor = preenchido ? cor : Color.White,
            ForeColor = preenchido ? Color.White : cor,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        botao.FlatAppearance.BorderSize = 2;
        botao.FlatAppearance.BorderColor = cor;
        return botao;
    }

  

    private void ParametrosAlterados(object? sender, EventArgs e)
    {
        if (_estado == Estado.Pronto)
        {
            Preparar();
        }
    }

    private void Preparar()
    {
        _timer.Stop();

        if (_cmbGravidade.SelectedItem == null)
        {
            if (_cmbGravidade.Items.Count == 0)
            {
                MessageBox.Show("Nenhum ambiente de gravidade foi carregado.");
                return;
            }

            _cmbGravidade.SelectedIndex = 0;
        }

        var ambiente = (Ambiente)_cmbGravidade.SelectedItem!;
        _lancamento = new Lancamento(
            (double)_nudVelocidade.Value,
            (double)_nudAngulo.Value,
            ambiente.Gravidade);

        _estado = Estado.Pronto;
        _tempoSimulado = 0;

        _percurso.Limpar();
        _percurso.Adicionar(_lancamento.PosicaoEm(0));

        _lblAlcance.Text = $"{_lancamento.Alcance:0.00} m";
        _lblAltura.Text = $"{_lancamento.AlturaMaxima:0.00} m";
        _lblTempo.Text = $"{_lancamento.TempoVoo:0.00} s";

        _btnLancar.Enabled = true;
        _btnPausar.Enabled = false;
        _btnPausar.Text = "Pausar";
        HabilitarParametros(true);

        _lblStatus.Text = "Ajuste os parâmetros acima e clique em Lançar.";
        _painelGrafico.Invalidate();
    }

    private void Lancar()
    {
        Preparar();

        _estado = Estado.Executando;
        _btnLancar.Enabled = false;
        _btnPausar.Enabled = true;
        HabilitarParametros(false);
        AtualizarStatus();

        _ultimoTick = Stopwatch.GetTimestamp();
        _timer.Start();
    }

    private void AlternarPausa()
    {
        if (_estado == Estado.Executando)
        {
            _estado = Estado.Pausado;
            _timer.Stop();
            _btnPausar.Text = "Continuar";
        }
        else if (_estado == Estado.Pausado)
        {
            _estado = Estado.Executando;
            _btnPausar.Text = "Pausar";
            _ultimoTick = Stopwatch.GetTimestamp();
            _timer.Start();
        }
        else
        {
            return;
        }

        AtualizarStatus();
        _painelGrafico.Invalidate();
    }

    private void AoTick(object? sender, EventArgs e)
    {
        long agora = Stopwatch.GetTimestamp();
        double segundosReais = Stopwatch.GetElapsedTime(_ultimoTick, agora).TotalSeconds;
        _ultimoTick = agora;

        double aceleracao = Math.Max(1.0, _lancamento.TempoVoo / 8.0);

        _tempoSimulado = Math.Min(_lancamento.TempoVoo, _tempoSimulado + segundosReais * aceleracao);
        _percurso.Adicionar(_lancamento.PosicaoEm(_tempoSimulado));

        if (_tempoSimulado >= _lancamento.TempoVoo)
        {
            Concluir();
        }
        else
        {
            AtualizarStatus();
        }

        _painelGrafico.Invalidate();
    }

    private void Concluir()
    {
        _timer.Stop();
        _estado = Estado.Pronto;

        _btnLancar.Enabled = true;
        _btnPausar.Enabled = false;
        _btnPausar.Text = "Pausar";
        HabilitarParametros(true);

        _lblStatus.Text = $"Lançamento concluído. Alcance: {_lancamento.Alcance:0.00} m";
    }

    private void AtualizarStatus()
    {
        string situacao = _estado == Estado.Pausado ? "Pausado" : "Em andamento";
        _lblStatus.Text = $"{situacao}  |  t = {_tempoSimulado:0.00} s";
    }

    private void HabilitarParametros(bool habilitar)
    {
        _nudVelocidade.Enabled = habilitar;
        _nudAngulo.Enabled = habilitar;
        _cmbGravidade.Enabled = habilitar;
    }


    private void DesenharGrafico(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        _plano.Ajustar(_painelGrafico.ClientSize, _lancamento.Alcance, _lancamento.AlturaMaxima);

        _plano.DesenharGrade(g);
        DesenharPrevisao(g);
        DesenharApice(g);
        _percurso.Desenhar(g, _plano, Laranja);
        DesenharProjetil(g);

        if (_estado == Estado.Pausado)
        {
            DesenharAvisoDePausa(g);
        }
    }

    private void DesenharPrevisao(Graphics g)
    {
        const int trechos = 120;
        var pontos = new PointF[trechos + 1];

        for (int i = 0; i <= trechos; i++)
        {
            double t = _lancamento.TempoVoo * i / trechos;
            pontos[i] = _plano.ParaTela(_lancamento.PosicaoEm(t));
        }

        using var tracejado = new Pen(Color.FromArgb(170, Ardosia), 1.5f) { DashStyle = DashStyle.Dash };
        g.DrawLines(tracejado, pontos);
    }

    private void DesenharApice(Graphics g)
    {
        PointF apice = _plano.ParaTela(_lancamento.PosicaoEm(_lancamento.TempoVoo / 2));

        using (var guia = new Pen(Color.FromArgb(140, Roxo), 1f) { DashStyle = DashStyle.Dot })
        {
            g.DrawLine(guia, apice.X, apice.Y, apice.X, _plano.Origem.Y);
            g.DrawLine(guia, _plano.Origem.X, apice.Y, apice.X, apice.Y);
        }

        using var ponto = new SolidBrush(Roxo);
        g.FillEllipse(ponto, apice.X - 4, apice.Y - 4, 8, 8);
    }

    private void DesenharProjetil(Graphics g)
    {
        PointF centro = _plano.ParaTela(_lancamento.PosicaoEm(_tempoSimulado));

        using (var halo = new SolidBrush(Color.FromArgb(50, Vermelho)))
        {
            g.FillEllipse(halo, centro.X - 14, centro.Y - 14, 28, 28);
        }

        using (var corpo = new SolidBrush(Vermelho))
        {
            g.FillEllipse(corpo, centro.X - 7, centro.Y - 7, 14, 14);
        }

        using (var borda = new Pen(Color.White, 1.5f))
        {
            g.DrawEllipse(borda, centro.X - 7, centro.Y - 7, 14, 14);
        }

        if (_tempoSimulado < _lancamento.TempoVoo)
        {
            DesenharVetorVelocidade(g, centro);
        }
    }

    private void DesenharVetorVelocidade(Graphics g, PointF origem)
    {
        double dx = _lancamento.Vx * _plano.EscalaX;
        double dy = -_lancamento.VelocidadeVerticalEm(_tempoSimulado) * _plano.EscalaY;
        double modulo = Math.Sqrt(dx * dx + dy * dy);

        if (modulo < 1e-9)
        {
            return;
        }

        const float comprimento = 30f;
        var ponta = new PointF(
            origem.X + (float)(dx / modulo) * comprimento,
            origem.Y + (float)(dy / modulo) * comprimento);

        using var seta = new Pen(Tinta, 2f) { EndCap = LineCap.ArrowAnchor };
        g.DrawLine(seta, origem, ponta);
    }

    private void DesenharAvisoDePausa(Graphics g)
    {
        using var vidro = new SolidBrush(Color.FromArgb(170, 244, 241, 234));
        using var fonte = new Font("Georgia", 20f, FontStyle.Bold);
        using var texto = new SolidBrush(Tinta);
        using var meio = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        g.FillRectangle(vidro, _painelGrafico.ClientRectangle);
        g.DrawString("Simulação pausada", fonte, texto, _painelGrafico.ClientRectangle, meio);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        base.OnFormClosed(e);
    }
}