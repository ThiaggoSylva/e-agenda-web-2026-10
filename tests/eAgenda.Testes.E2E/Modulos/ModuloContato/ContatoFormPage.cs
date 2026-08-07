using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloContato;

public sealed class ContatoFormPage(
    IPage page,
    string urlBase
)
{
    public string UrlCadastrar => $"{urlBase}/Contato/Cadastrar";

    public ILocator ErroDeValidacao(string mensagem) => page.GetByText(mensagem, new() { Exact = true });

    public async Task IrParaCadastroAsync()
    {
        await page.GotoAsync(UrlCadastrar);
    }

    public async Task PreencherAsync(
        string nome,
        string email,
        string telefone,
        string? cargo = null,
        string? empresa = null
    )
    {
        await page.GetByLabel("Nome").FillAsync(nome);
        await page.GetByLabel("E-mail").FillAsync(email);
        await page.GetByLabel("Telefone").FillAsync(telefone);

        if (cargo is not null)
            await page.GetByLabel("Cargo").FillAsync(cargo);

        if (empresa is not null)
            await page.GetByLabel("Empresa").FillAsync(empresa);
    }

    public async Task ConfirmarAsync()
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" })
            .ClickAsync();
    }
}
