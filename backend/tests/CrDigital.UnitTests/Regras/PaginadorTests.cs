using CrDigital.Core.Contratos;
using CrDigital.Core.Montagem;

namespace CrDigital.UnitTests.Regras;

public class PaginadorTests
{
    [Fact]
    public void Linha_extra_vira_tem_mais()
    {
        var lista = Paginador.Montar([1, 2, 3], new Pagina(2, 4, false), 9, 1);
        Assert.Equal([1, 2], lista.Itens);
        Assert.True(lista.TemMais);
        Assert.Equal((2, 2, 4, 9L, 1), (lista.Total, lista.Limit, lista.Offset, lista.TempoMs, lista.ConsultasSql));
    }

    [Fact]
    public void Sem_linha_extra_nao_ha_mais() => Assert.False(Paginador.Montar([1, 2], new Pagina(2, 0, false), 0, 1).TemMais);
}
