using CrDigital.Core.Regras;

namespace CrDigital.UnitTests.Regras;

public class IndicadoresTests
{
    [Theory]
    [InlineData("4.49", 4.49)]
    [InlineData("4,49", 4.49)]
    [InlineData(" 7 ", 7)]
    public void Converte_texto_numerico(string texto, double esperado)
    {
        Assert.True(Numeros.TentarConverter(texto, out var valor));
        Assert.Equal(esperado, valor, 6);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("1.234,5")]
    public void Recusa_texto_invalido(string? texto) => Assert.False(Numeros.TentarConverter(texto, out _));

    [Fact]
    public void Override_numerico_substitui_o_real() =>
        Assert.Equal((4.49, 4.49), Indicadores.ValorEfetivo(7.05, "4.49"));

    [Fact]
    public void Override_ilegivel_e_ignorado() =>
        Assert.Equal(((double?)null, 7.05), Indicadores.ValorEfetivo(7.05, "abc"));

    [Theory]
    [InlineData(85, "VERDE")]
    [InlineData(84.99, "AMARELO")]
    [InlineData(75, "AMARELO")]
    [InlineData(74.99, "VERMELHO")]
    public void Semaforo_do_oee_maior_e_melhor(double valor, string esperado) =>
        Assert.Equal(esperado, Semaforo.Calcular("OEE", valor, 85, 75));

    [Theory]
    [InlineData(4, "VERDE")]
    [InlineData(4.01, "AMARELO")]
    [InlineData(8, "AMARELO")]
    [InlineData(8.01, "VERMELHO")]
    public void Semaforo_dos_demais_menor_e_melhor(double valor, string esperado) =>
        Assert.Equal(esperado, Semaforo.Calcular("Delay", valor, 4, 8));

    [Theory]
    [InlineData("8,5", 8.5)]
    [InlineData("x", 10)]
    [InlineData(null, 10)]
    public void Meta_usa_o_padrao_quando_nao_e_numero(string? meta, double esperado) =>
        Assert.Equal(esperado, Metas.Resolver(meta, 10));

    [Theory]
    [InlineData("{\"tendencia\":\"QUEDA\"}", 80, null, "QUEDA")]
    [InlineData("{\"trend\":\"MELHORA\"}", 80, null, "MELHORA")]
    [InlineData(null, 80, 79.0, "ESTAVEL")]
    [InlineData("{}", 80, 79.0, "ESTAVEL")]
    [InlineData("[1]", 80, 79.0, "ESTAVEL")]
    [InlineData("{\"tendencia\":5}", 80, 79.0, "MELHORA")]
    [InlineData("{invalido", 80, 79.0, "MELHORA")]
    [InlineData("{invalido", 80, 81.0, "QUEDA")]
    [InlineData("{invalido", 80, 80.5, "ESTAVEL")]
    [InlineData("{invalido", 80, null, "ESTAVEL")]
    public void Tendencia(string? json, double oee, double? anterior, string esperado) =>
        Assert.Equal(esperado, CrDigital.Core.Regras.Tendencia.Calcular(json, oee, anterior));
}
