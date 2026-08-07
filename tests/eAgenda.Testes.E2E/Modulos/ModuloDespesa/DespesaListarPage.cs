using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloDespesa;

public sealed class DespesaListarPage(
    IPage page,
    string urlBase
)
{
    public string Url => $"{urlBase}/Despesa/Listar";

    public ILocator EstadoVazio => page.GetByText(
        "Nenhuma despesa cadastrada.",
        new() { Exact = true }
    );

    public ILocator DescricaoDaDespesa(string descricao) => page.GetByRole(
        AriaRole.Heading,
        new() { Name = descricao, Exact = true }
    );

    public async Task IrParaAsync()
    {
        await page.GotoAsync(Url);
    }

    public async Task ExcluirAsync(string descricao)
    {
        await CardPorDescricao(descricao).GetByRole(
            AriaRole.Link,
            new() { Name = "Excluir", Exact = true }
        ).ClickAsync();
    }

    private ILocator CardPorDescricao(string descricao)
    {
        ILocator descricaoDaDespesa = DescricaoDaDespesa(descricao);

        return page.Locator(".card").Filter(new() { Has = descricaoDaDespesa });
    }
}
