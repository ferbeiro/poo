namespace QuerNamorarComigo2;

public enum Decisao
{
    Pendente,
    Aceito,
    Recusado
}

public class Convite
{
    public const int MaximoFugas = 5;

    private static readonly string[] MensagensDeFuga =
    {
        "Opa, escapei!",
        "Você é rápido, mas eu sou mais!",
        "Foi por pouco!",
        "Última escapada...",
        "Ok, cansei de correr. Agora fico aqui."
    };

    public Decisao Resposta { get; private set; } = Decisao.Pendente;
    public int Fugas { get; private set; }

    public bool BotaoPodeFugir => Resposta == Decisao.Pendente && Fugas < MaximoFugas;

    public string Mensagem => Resposta switch
    {
        Decisao.Aceito => "Que alegria! Vamos escrever essa história juntos!",
        Decisao.Recusado => "Respeito a sua decisão.",
        _ => Fugas == 0 ? "Aguardando sua resposta..." : MensagensDeFuga[Fugas - 1]
    };

    public bool RegistrarFuga()
    {
        if (!BotaoPodeFugir)
        {
            return false;
        }

        Fugas++;
        return true;
    }

    public void Aceitar()
    {
        if (Resposta == Decisao.Pendente)
        {
            Resposta = Decisao.Aceito;
        }
    }

    public void Recusar()
    {
        if (Resposta == Decisao.Pendente)
        {
            Resposta = Decisao.Recusado;
        }
    }

    public void Reiniciar()
    {
        Resposta = Decisao.Pendente;
        Fugas = 0;
    }
}