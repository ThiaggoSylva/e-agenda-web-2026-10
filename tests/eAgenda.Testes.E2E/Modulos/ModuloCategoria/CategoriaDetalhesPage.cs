using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCategoria;

public sealed class CategoriaDetalhesPage(IPage page)
{
    public ILocator EstadoSemDespesas => page.GetByText(
        "Nenhuma despesa vinculada a esta categoria.",
        new() { Exact = true }
    );

    public ILocator DescricaoDaDespesa(string descricao) => page.GetByRole(
        AriaRole.Cell,
        new() { Name = descricao, Exact = true }
    );
}
