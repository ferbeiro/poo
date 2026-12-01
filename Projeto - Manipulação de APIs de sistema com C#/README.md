## ⏱️ Time Tracker

Monitor de atividades em console que ajuda a acompanhar o tempo gasto em cada aplicação.

### Funcionalidades
- Identifica a janela em uso
- Registra o tempo de uso em um arquivo de log
- Exibe um resumo ao encerrar
- Envia o relatório para o e-mail do próprio usuário

### Tecnologias
- C# / .NET 10
- `user32.dll` (APIs do Windows)
- SMTP (`System.Net.Mail`)

### Como executar
1. No Windows, abra o `TimeTracker.slnx` no Visual Studio.
2. Pressione `Ctrl+F5` e digite `S` para iniciar o monitoramento.
3. Pressione `Q` para encerrar e ver o resumo.
4. Para enviar por e-mail, use um Gmail com senha de app.

> 🔒 O monitoramento só começa com o consentimento do usuário. A senha de app é digitada durante a execução e não é salva.
