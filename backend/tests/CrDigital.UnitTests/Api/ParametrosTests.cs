using CrDigital.Api;
using CrDigital.Core.Contratos;

namespace CrDigital.UnitTests.Api;

public class ParametrosTests
{
    private static ErroResposta Erro(Action acao) => Assert.Throws<ParametroInvalidoException>(acao).Corpo;

    [Fact]
    public void Pagina_padrao() => Assert.Equal(new Pagina(12, 0, false), Parametros.LerPagina(null, null, null, 12));

    [Fact]
    public void Pagina_informada() => Assert.Equal(new Pagina(100, 5, true), Parametros.LerPagina("100", "5", "desc", 12));

    [Theory]
    [InlineData("0", null, null, "limit inválido")]
    [InlineData("101", null, null, "limit inválido")]
    [InlineData("a", null, null, "limit inválido")]
    [InlineData(null, "-1", null, "offset inválido")]
    [InlineData(null, "99999999999", null, "offset inválido")]
    [InlineData(null, null, "x", "ordem inválida")]
    public void Pagina_invalida(string? limit, string? offset, string? ordem, string mensagem) =>
        Assert.Equal(mensagem, Erro(() => Parametros.LerPagina(limit, offset, ordem, 12)).Erro);

    [Theory]
    [InlineData("abc")]
    [InlineData("-1")]
    [InlineData("99999999999")]
    public void PlantaId_opcional_invalido(string texto)
    {
        var erro = Erro(() => Parametros.PlantaIdOpcional(texto));
        Assert.Equal("plantaId inválido", erro.Erro);
        Assert.Equal(texto, erro.ValorRecebido);
    }

    [Fact]
    public void PlantaId_opcional_vazio_e_nulo()
    {
        Assert.Null(Parametros.PlantaIdOpcional(" "));
        Assert.Equal(7, Parametros.PlantaIdOpcional(" 7 "));
    }

    [Fact]
    public void Nivel_normalizado_e_validado()
    {
        Assert.Equal("N2", Parametros.Nivel(" n2 ", "nivel inválido"));
        Assert.Null(Parametros.Nivel(null, "nivel inválido"));
        var erro = Erro(() => Parametros.Nivel("N6", "nivel inválido"));
        Assert.Equal("nivel inválido", erro.Erro);
        Assert.Equal(["N1", "N2", "N3", "N4", "N5"], erro.ValoresAceitos!);
    }

    [Fact]
    public void Identificadores_obrigatorios()
    {
        Assert.Equal(3000000000L, Parametros.ReuniaoId("3000000000"));
        Assert.Equal("ID de reunião inválido", Erro(() => Parametros.ReuniaoId("abc")).Erro);
        Assert.Equal("ID de planta inválido", Erro(() => Parametros.PlantaId("1.5", "ID de planta inválido")).Erro);
    }
}
