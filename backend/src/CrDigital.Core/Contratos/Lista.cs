namespace CrDigital.Core.Contratos;

public record ListaPaginada<T>(int Total, long TempoMs, int ConsultasSql, int Limit, int Offset, bool TemMais, IReadOnlyList<T> Itens);
