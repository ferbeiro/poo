
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace LancamentoObliquo
{
    public sealed class Percurso
    {
        private readonly List<PointF> _pontos = new();

        public void Adicionar(PointF pontoFisico)
        {
            _pontos.Add(pontoFisico);
        }

        public void Limpar()
        {
            _pontos.Clear();
        }

        public void Desenhar(Graphics g, PlanoCartesiano plano, Color cor)
        {
            if (_pontos.Count < 2)
            {
                return;
            }

            PointF[] naTela = _pontos
                .Select(plano.ParaTela)
                .ToArray();

            using var aura = new Pen(
                Color.FromArgb(40, cor), 7f)
            {
                LineJoin = LineJoin.Round
            };

            using var linha = new Pen(cor, 2.5f)
            {
                LineJoin = LineJoin.Round
            };

            g.DrawLines(aura, naTela);
            g.DrawLines(linha, naTela);
        }
    }
}
