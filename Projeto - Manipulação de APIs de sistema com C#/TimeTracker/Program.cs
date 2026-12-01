using System;
using System.Threading;

namespace TimeTracker
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Monitor de Atividades (Time Tracker) ===");
            Console.WriteLine("Este programa registra o título da janela ativa e o tempo de uso,");
            Console.WriteLine("apenas para o acompanhamento do próprio usuário.");
            Console.Write("Deseja iniciar o monitoramento? (S/N): ");

            string resposta = Console.ReadLine() ?? "";
            if (!resposta.Trim().Equals("S", StringComparison.OrdinalIgnoreCase))
                return;

            var tracker = new ActivityTracker("log_atividades.txt");
            Console.WriteLine("\nMonitorando... Pressione Q nesta janela para encerrar.\n");

            // A cada 1 segundo, verifica qual janela está em uso
            bool monitorando = true;

            while (monitorando)
            {
                if (Console.KeyAvailable)
                {
                    if (Console.ReadKey(true).Key == ConsoleKey.Q)
                    {
                        monitorando = false;
                    }
                }

                if (monitorando)
                {
                    tracker.Update(ActiveWindow.GetCurrent());
                    Thread.Sleep(1000);
                }
            }

            tracker.Finish();

            string resumo = tracker.BuildSummary();
            Console.WriteLine(resumo);

            Console.Write("Enviar o relatório para o seu e-mail? (S/N): ");
            resposta = Console.ReadLine() ?? "";
            if (resposta.Trim().Equals("S", StringComparison.OrdinalIgnoreCase))
                EmailSender.Send(resumo, tracker.LogPath);

            Console.WriteLine("\nPressione ENTER para sair.");
            Console.ReadLine();
        }
    }
}
