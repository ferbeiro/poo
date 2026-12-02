
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace LancamentoObliquo
{
    public class PlanoCartesiano
    {
        public PointF Origem { get; private set; }

        public float AlturaUtil { get; private set; }
        public float LarguraUtil { get; private set; }

        public int DivisoesX { get; private set; } = 5;
        public int DivisoesY { get; private set; } = 4;

        public float LimiteX { get; private set; }
        public float LimiteY { get; private set; }

        public float EscalaX { get; private set; }
        public float EscalaY { get; private set; }

        private Size _tamanhoPainel;

        public PlanoCartesiano()
        {
        }

        public void Ajustar(Size tamanho, double alcance, double alturaMaxima)
        {
            _tamanhoPainel = tamanho;

            float margemEsquerda = 65f;
            float margemDireita = 25f;
            float margemSuperior = 25f;
            float margemInferior = 50f;

            LarguraUtil = tamanho.Width - margemEsquerda - margemDireita;
            AlturaUtil = tamanho.Height - margemSuperior - margemInferior;

            LimiteX = (float)Math.Max(alcance * 1.10, 1.0);
            LimiteY = (float)Math.Max(alturaMaxima * 1.20, 1.0);

            Origem = new PointF(
                margemEsquerda,
                tamanho.Height - margemInferior
            );

            EscalaX = LarguraUtil / LimiteX;
            EscalaY = AlturaUtil / LimiteY;
        }

        public PointF ParaTela(PointF pontoFisico)
        {
            return new PointF(
                Origem.X + pontoFisico.X * EscalaX,
                Origem.Y - pontoFisico.Y * EscalaY
            );
        }

        public void DesenharGrade(Graphics g)
        {
            float topo = Origem.Y - AlturaUtil;
            float direita = Origem.X + LarguraUtil;

            using var grade = new Pen(Color.FromArgb(226, 232, 240), 1f);
            using var eixo = new Pen(Color.FromArgb(71, 85, 105), 1.5f);
            using var texto = new SolidBrush(Color.FromArgb(71, 85, 105));
            using var fonte = new Font("Consolas", 8.5f);

            using var centralizado = new StringFormat
            {
                Alignment = StringAlignment.Center
            };

            using var alinhadoADireita = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center
            };

            for (int i = 0; i <= DivisoesX; i++)
            {
                float x = Origem.X + LarguraUtil * i / DivisoesX;

                g.DrawLine(grade, x, topo, x, Origem.Y);

                string rotulo = (LimiteX * i / DivisoesX).ToString("0.##");

                g.DrawString(
                    rotulo,
                    fonte,
                    texto,
                    x,
                    Origem.Y + 5,
                    centralizado
                );
            }

            for (int i = 0; i <= DivisoesY; i++)
            {
                float y = Origem.Y - AlturaUtil * i / DivisoesY;

                g.DrawLine(grade, Origem.X, y, direita, y);

                string rotulo = (LimiteY * i / DivisoesY).ToString("0.##");

                g.DrawString(
                    rotulo,
                    fonte,
                    texto,
                    Origem.X - 6,
                    y,
                    alinhadoADireita
                );
            }

            g.DrawLine(eixo, Origem.X, Origem.Y, direita, Origem.Y);
            g.DrawLine(eixo, Origem.X, Origem.Y, Origem.X, topo);

            g.DrawString(
                "x: distância horizontal (m)",
                fonte,
                texto,
                Origem.X + LarguraUtil / 2f,
                _tamanhoPainel.Height - 19,
                centralizado
            );

            GraphicsState estado = g.Save();

            g.TranslateTransform(
                13,
                Origem.Y - AlturaUtil / 2f
            );

            g.RotateTransform(-90);

            g.DrawString(
                "y: altura (m)",
                fonte,
                texto,
                0,
                0,
                centralizado
            );

            g.Restore(estado);
        }
    }
}
