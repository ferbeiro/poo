using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace TimeTracker
{

    internal static class ActiveWindow
    {
        // Retorna o identificador (handle) da janela em primeiro plano
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        // Copia o título da janela para o StringBuilder
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);

        // Obtém o ID do processo dono da janela
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        public static WindowInfo GetCurrent()
        {
            IntPtr handle = GetForegroundWindow();
            if (handle == IntPtr.Zero)
                return new WindowInfo("Nenhuma", "Sem janela ativa");

            var title = new StringBuilder(512);
            GetWindowText(handle, title, title.Capacity);

            GetWindowThreadProcessId(handle, out uint processId);
            string application = "Desconhecido";
            try
            {
                using Process process = Process.GetProcessById((int)processId);
                application = process.ProcessName;
            }
            catch (Exception)
            {
                // O processo pode ter sido encerrado durante a consulta
            }

            return new WindowInfo(application, title.ToString());
        }
    }
}