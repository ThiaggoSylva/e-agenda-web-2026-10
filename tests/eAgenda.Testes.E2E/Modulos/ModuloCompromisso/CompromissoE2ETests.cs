using System.Text.RegularExpressions;
using eAgenda.Testes.E2E.Compartilhado;

namespace eAgenda.Testes.E2E.Modulos.ModuloCompromisso;

[TestClass]
public sealed class CompromissoE2ETests : E2ETestsBase
{
    [TestMethod]
    public async Task DeveCadastrar_Compromisso_PresencialComDadosValidos()
    {
        // Arrange (CT-CMP-001)
        CompromissoFormPage formPage = new(Page, UrlBase);
        CompromissoListarPage listarPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherPresencialAsync("Reunião de projeto", "2026-08-10", "09:00", "10:00", "Sala 1");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.AssuntoDoCompromisso("Reunião de projeto")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveCadastrar_Compromisso_RemotoComDadosValidos()
    {
        // Arrange (CT-CMP-002)
        CompromissoFormPage formPage = new(Page, UrlBase);
        CompromissoListarPage listarPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherRemotoAsync("Reunião remota", "2026-08-10", "09:00", "10:00", "https://meet.example.com/sala");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.AssuntoDoCompromisso("Reunião remota")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_Compromisso_ComCamposObrigatoriosEmBranco()
    {
        // Arrange (CT-CMP-005)
        CompromissoFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Compromisso/Cadastrar");
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_CompromissoPresencial_SemInformarOLocal()
    {
        // Arrange (CT-CMP-009)
        CompromissoFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherPresencialAsync("Reunião", "2026-08-10", "09:00", "10:00", string.Empty);
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Compromisso/Cadastrar");
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_CompromissoRemoto_SemInformarOLink()
    {
        // Arrange (CT-CMP-010)
        CompromissoFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherRemotoAsync("Reunião remota", "2026-08-10", "09:00", "10:00", string.Empty);
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Compromisso/Cadastrar");
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_Compromisso_ComHoraDeTerminoAnteriorAInicio()
    {
        // Arrange (CT-CMP-012)
        CompromissoFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherPresencialAsync("Reunião", "2026-08-10", "10:00", "09:00", "Sala 1");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Compromisso/Cadastrar");
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_Compromisso_ComSobreposicaoParcialDeHorario()
    {
        // Arrange (CT-CMP-014)
        await CadastrarCompromissoPresencialAsync("Reunião existente", "2026-08-10", "09:00", "10:00", "Sala 1");

        CompromissoFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherPresencialAsync("Novo compromisso", "2026-08-10", "09:30", "10:30", "Sala 2");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Compromisso/Cadastrar");
    }

    [TestMethod]
    public async Task DeveEditar_Compromisso_ComDadosValidos()
    {
        // Arrange (CT-CMP-019)
        await CadastrarCompromissoPresencialAsync("Reunião de projeto", "2026-08-10", "09:00", "10:00", "Sala 1");

        CompromissoFormPage formPage = new(Page, UrlBase);
        CompromissoListarPage listarPage = new(Page, UrlBase);

        await listarPage.EditarAsync("Reunião de projeto");

        // Act
        await formPage.PreencherPresencialAsync("Reunião atualizada", "2026-08-10", "14:00", "15:00", "Sala 2");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.AssuntoDoCompromisso("Reunião atualizada")).ToBeVisibleAsync();
        await Expect(listarPage.AssuntoDoCompromisso("Reunião de projeto")).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveListar_TodosOsCompromissosCadastrados()
    {
        // Arrange (CT-CMP-024)
        await CadastrarCompromissoPresencialAsync("Reunião A", "2026-08-10", "09:00", "10:00", "Sala 1");
        await CadastrarCompromissoPresencialAsync("Reunião B", "2026-08-10", "11:00", "12:00", "Sala 2");

        CompromissoListarPage listarPage = new(Page, UrlBase);

        // Act
        await listarPage.IrParaAsync();

        // Assert
        await Expect(listarPage.AssuntoDoCompromisso("Reunião A")).ToBeVisibleAsync();
        await Expect(listarPage.AssuntoDoCompromisso("Reunião B")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveExcluir_CompromissoCadastrado()
    {
        // Arrange (CT-CMP-025)
        await CadastrarCompromissoPresencialAsync("Reunião de projeto", "2026-08-10", "09:00", "10:00", "Sala 1");

        CompromissoListarPage listarPage = new(Page, UrlBase);
        CompromissoExcluirPage excluirPage = new(Page);

        await listarPage.ExcluirAsync("Reunião de projeto");

        // Act
        await Expect(Page).ToHaveURLAsync(
            new Regex($"{Regex.Escape(UrlBase)}/Compromisso/Excluir/.*")
        );

        await Expect(excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await excluirPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.AssuntoDoCompromisso("Reunião de projeto")).Not.ToBeVisibleAsync();
        await Expect(listarPage.EstadoVazio).ToBeVisibleAsync();
    }

    private async Task CadastrarCompromissoPresencialAsync(
        string assunto, string data, string horaInicio, string horaTermino, string local
    )
    {
        CompromissoFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherPresencialAsync(assunto, data, horaInicio, horaTermino, local);
        await formPage.ConfirmarAsync();

        CompromissoListarPage listarPage = new(Page, UrlBase);

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
    }
}
