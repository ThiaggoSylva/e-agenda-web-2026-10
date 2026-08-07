using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCompromisso;

public sealed class CompromissoFormPage(
    IPage page,
    string urlBase
)
{
    public string UrlCadastrar => $"{urlBase}/Compromisso/Cadastrar";

    public async Task IrParaCadastroAsync()
    {
        await page.GotoAsync(UrlCadastrar);
    }

    public async Task PreencherPresencialAsync(
        string assunto,
        string data,
        string horaInicio,
        string horaTermino,
        string local,
        string? contato = null
    )
    {
        await page.GetByLabel("Assunto").FillAsync(assunto);
        await page.GetByLabel("Data de Ocorrência").FillAsync(data);
        await page.GetByLabel("Hora de Início").FillAsync(horaInicio);
        await page.GetByLabel("Hora de Término").FillAsync(horaTermino);
        await page.GetByLabel("Tipo de Compromisso").SelectOptionAsync(new SelectOptionValue { Label = "Presencial" });
        await page.GetByLabel("Local").FillAsync(local);

        if (contato is not null)
            await page.GetByLabel("Contato").SelectOptionAsync(new SelectOptionValue { Label = contato });
    }

    public async Task PreencherRemotoAsync(
        string assunto,
        string data,
        string horaInicio,
        string horaTermino,
        string link,
        string? contato = null
    )
    {
        await page.GetByLabel("Assunto").FillAsync(assunto);
        await page.GetByLabel("Data de Ocorrência").FillAsync(data);
        await page.GetByLabel("Hora de Início").FillAsync(horaInicio);
        await page.GetByLabel("Hora de Término").FillAsync(horaTermino);
        await page.GetByLabel("Tipo de Compromisso").SelectOptionAsync(new SelectOptionValue { Label = "Remoto" });
        await page.GetByLabel("Link").FillAsync(link);

        if (contato is not null)
            await page.GetByLabel("Contato").SelectOptionAsync(new SelectOptionValue { Label = contato });
    }

    public async Task ConfirmarAsync()
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" })
            .ClickAsync();
    }
}
