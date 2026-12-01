using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace TimeTracker
{
    internal class ActivityTracker
    {
        // Tempo total acumulado por aplicação
        private readonly Dictionary<string, TimeSpan> totals =
            new Dictionary<string, TimeSpan>();
        private readonly Stopwatch stopwatch = new();
        private WindowInfo? current;
        private DateTime startTime;

        public string LogPath { get; }

        public ActivityTracker(string logPath)
        {
            LogPath = Path.GetFullPath(logPath);
            // Cria um log novo a cada execução
            File.WriteAllText(LogPath,
                "Início;Fim;Duração;Aplicação;Título" + Environment.NewLine, Encoding.UTF8);
        }

        // Quando a janela muda, registra a anterior e começa a contar a nova
        public void Update(WindowInfo window)
        {
            if (this.current != null)
            {
                if (window.Application == this.current.Application &&
                    window.Title == this.current.Title)
                {
                    return;
                }
            }

            SaveCurrent();
            current = window;
            startTime = DateTime.Now;
            stopwatch.Restart();
            Console.WriteLine($"[{startTime:HH:mm:ss}] {window.Application} - {window.Title}");
        }

        // Registra a última janela ao encerrar o programa
        public void Finish()
        {
            SaveCurrent();
            current = null;
            stopwatch.Stop();
        }

        private void SaveCurrent()
        {
            if (current == null)
                return;

            TimeSpan duration = stopwatch.Elapsed;

            totals.TryGetValue(current.Application, out TimeSpan total);
            totals[current.Application] = total + duration;

            string title = current.Title.Replace(';', ',');
            string line = $"{startTime:dd/MM/yyyy HH:mm:ss};{DateTime.Now:dd/MM/yyyy HH:mm:ss};" +
                          $"{duration:hh\\:mm\\:ss};{current.Application};{title}";
            File.AppendAllText(LogPath, line + Environment.NewLine, Encoding.UTF8);
        }

        // Monta o resumo, da aplicação mais usada para a menos usada
        public string BuildSummary()
        {
            var summary = new StringBuilder();
            summary.AppendLine();
            summary.AppendLine("===== RESUMO DE USO =====");

            TimeSpan sum = TimeSpan.Zero;

            foreach (KeyValuePair<string, TimeSpan> item in this.totals)
            {
                summary.AppendLine(
                    item.Key + " - " + item.Value.ToString(@"hh\:mm\:ss")
                );

                sum = sum + item.Value;
            }
            summary.AppendLine($"{"TOTAL",-25} {sum:hh\\:mm\\:ss}");
            return summary.ToString();
        }
    }
}