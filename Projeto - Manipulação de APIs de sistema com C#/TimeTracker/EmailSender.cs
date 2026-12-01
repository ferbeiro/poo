using System;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace TimeTracker
{
    internal static class EmailSender
    {
        // Servidor SMTP do Gmail com conexão criptografada
        private const string Host = "smtp.gmail.com";
        private const int Port = 587;

        public static void Send(string report, string logPath)
        {
            Console.Write("Seu e-mail (Gmail): ");
            string email = (Console.ReadLine() ?? "").Trim();
            Console.Write("Senha de app: ");
            // O Google mostra a senha de app com espaços; eles são removidos
            string password = ReadPassword().Replace(" ", "");

            try
            {
                // Remetente e destinatário são o próprio usuário
                using var message = new MailMessage(email, email)
                {
                    Subject = $"Relatório de uso - {DateTime.Now:dd/MM/yyyy HH:mm}",
                    Body = report,
                    BodyEncoding = Encoding.UTF8,
                    SubjectEncoding = Encoding.UTF8
                };
                message.Attachments.Add(new Attachment(logPath));

                using var client = new SmtpClient(Host, Port)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(email, password)
                };
                client.Send(message);

                Console.WriteLine("E-mail enviado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar o e-mail: {ex.Message}");
            }
        }

        // Lê a senha sem exibi-la na tela (ela não é salva em arquivo)
        private static string ReadPassword()
        {
            var password = new StringBuilder();
            ConsoleKeyInfo key;

            while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                        password.Length--;
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                }
            }

            Console.WriteLine();
            return password.ToString();
        }
    }
}