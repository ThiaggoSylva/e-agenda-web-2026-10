using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloDespesa;

public sealed class DespesaFormPage(
    IPage page,
    string urlBase
)
{
    public string UrlCadastrar => $"{urlBase}/Despesa/Cadastrar";

    public async Task IrParaCadastroAsync()
    {
        await page.GotoAsync(UrlCadastrar);
    }

    public async Task PreencherAsync(
        string descricao,
        string data,
        string valor,
        string formaPagamento,
        params string[] categorias
    )
    {
        await page.GetByLabel("Descrição").FillAsync(descricao);
        await page.GetByLabel("Data de Ocorrência").FillAsync(data);
        await page.GetByLabel("Valor").FillAsync(valor);
        await page.GetByLabel("Forma de Pagamento").SelectOptionAsync(new SelectOptionValue { Label = formaPagamento });

        if (categorias.Length > 0)
        {
            await page.GetByLabel("Categorias").SelectOptionAsync(
                categorias.Select(c => new SelectOptionValue { Label = c }).ToArray()
            );
        }
    }

    public async Task ConfirmarAsync()
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" })
            .ClickAsync();
    }
}
