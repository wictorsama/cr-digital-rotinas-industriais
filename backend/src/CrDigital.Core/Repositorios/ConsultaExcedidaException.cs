namespace CrDigital.Core.Repositorios;

/// <summary>O banco aceitou a conexão, mas a consulta não terminou dentro do tempo limite.</summary>
public sealed class ConsultaExcedidaException(Exception causa) : Exception("Consulta excedeu o tempo limite", causa);
