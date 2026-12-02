namespace ApiUsuarios.DTOs;

public sealed record ApiEnvelope<T>(
    T DadosResposta,
    string TimestampResposta,
    string TempoDaResposta);

public sealed record ErroResposta(string Codigo, string Mensagem);
