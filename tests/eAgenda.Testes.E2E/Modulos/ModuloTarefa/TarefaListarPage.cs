using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloTarefa;

public sealed class TarefaListarPage(
    IPage page,
    string urlBase
)
{
    public string Url => $"{urlBase}/Tarefa/Listar";
    public string UrlPendentes => $"{urlBase}/Tarefa/Listar?filtro=Pendentes";
    public string UrlConcluidas => $"{urlBase}/Tarefa/Listar?filtro=Concluidas";

    public ILocator EstadoVazio => page.GetByText(
        "Nenhuma tarefa cadastrada.",
        new() { Exact = true }
    );

    public ILocator TituloDaTarefa(string titulo) => page.GetByRole(
        AriaRole.Heading,
        new() { Name = titulo, Exact = true }
    );

    public ILocator FiltroPendentes => page.GetByRole(AriaRole.Link, new() { Name = "Pendentes", Exact = true });
    public ILocator FiltroConcluidas => page.GetByRole(AriaRole.Link, new() { Name = "Concluídas", Exact = true });
    public ILocator FiltroAgruparPrioridade => page.GetByRole(AriaRole.Link, new() { Name = "Prioridade", Exact = true });

    public async Task IrParaAsync()
    {
        await page.GotoAsync(Url);
    }

    public async Task IrParaGerenciarItensAsync(string titulo)
    {
        await CardPorTitulo(titulo).GetByRole(
            AriaRole.Link,
            new() { Name = "Itens", Exact = true }
        ).ClickAsync();
    }

    public async Task ConcluirOuReabrirAsync(string titulo)
    {
        await CardPorTitulo(titulo).GetByRole(
            AriaRole.Button,
            new() { NameRegex = new System.Text.RegularExpressions.Regex("Concluir|Reabrir") }
        ).ClickAsync();
    }

    public async Task ExcluirAsync(string titulo)
    {
        await CardPorTitulo(titulo).GetByRole(
            AriaRole.Link,
            new() { Name = "Excluir", Exact = true }
        ).ClickAsync();
    }

    public ILocator PercentualDaTarefa(string titulo, int percentual) =>
        CardPorTitulo(titulo).GetByText($"{percentual}%").First;

    private ILocator CardPorTitulo(string titulo)
    {
        ILocator tituloDaTarefa = TituloDaTarefa(titulo);

        return page.Locator(".card").Filter(new() { Has = tituloDaTarefa });
    }
}
