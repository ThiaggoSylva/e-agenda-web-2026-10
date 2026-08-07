using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloTarefa;

public sealed class TarefaGerenciarItensPage(IPage page)
{
    public ILocator EstadoSemItens => page.GetByText(
        "Nenhum item cadastrado.",
        new() { Exact = true }
    );

    public ILocator PercentualConcluido => page.Locator(".badge.text-bg-primary.rounded-pill");

    public ILocator ItemPorTitulo(string titulo) => page.GetByText(titulo, new() { Exact = true });

    public async Task AdicionarItemAsync(string titulo)
    {
        await page.Locator("#Titulo").FillAsync(titulo);
        await page.GetByRole(AriaRole.Button, new() { Name = "Adicionar" }).ClickAsync();
    }

    public async Task ConcluirOuReabrirItemAsync(string titulo)
    {
        await ItemLinhaPorTitulo(titulo).GetByRole(
            AriaRole.Button,
            new() { NameRegex = new System.Text.RegularExpressions.Regex("Concluir|Reabrir") }
        ).ClickAsync();
    }

    public async Task RemoverItemAsync(string titulo)
    {
        await ItemLinhaPorTitulo(titulo).GetByRole(
            AriaRole.Button,
            new() { Name = "Remover", Exact = true }
        ).ClickAsync();
    }

    private ILocator ItemLinhaPorTitulo(string titulo)
    {
        ILocator item = ItemPorTitulo(titulo);

        return page.Locator(".list-group-item").Filter(new() { Has = item });
    }
}
