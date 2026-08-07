using System.Text.RegularExpressions;
using Microsoft.Playwright;
using eAgenda.Testes.E2E.Compartilhado;

namespace eAgenda.Testes.E2E.Modulos.ModuloContato;

[TestClass]
public sealed class ContatoE2ETests : E2ETestsBase
{
    [TestMethod]
    public async Task DeveExibir_ListagemVazia_QuandoNaoHaContatos()
    {
        // Arrange
        ContatoListarPage listarPage = new(Page, UrlBase);

        // Act
        await listarPage.IrParaAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.Titulo).ToBeVisibleAsync();
        await Expect(listarPage.EstadoVazio).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveCadastrar_Contato_ComTodosOsCamposPreenchidos()
    {
        // Arrange (CT-CON-001)
        ContatoFormPage formPage = new(Page, UrlBase);
        ContatoListarPage listarPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Ana Souza", "ana@email.com", "(49) 99999-0001", "Analista", "Empresa X");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.NomeDoContato("Ana Souza")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveCadastrar_Contato_ApenasComCamposObrigatorios()
    {
        // Arrange (CT-CON-002) — cargo e empresa são opcionais
        ContatoFormPage formPage = new(Page, UrlBase);
        ContatoListarPage listarPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Bruno Lima", "bruno@email.com", "(49) 98888-0002");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.NomeDoContato("Bruno Lima")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_Contato_ComEmailDuplicado()
    {
        // Arrange (CT-CON-010)
        await CadastrarContatoAsync("Ana Souza", "ana@email.com", "(49) 99999-0001");

        ContatoFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Outra Ana", "ana@email.com", "(49) 98888-0002");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Contato/Cadastrar");
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_Contato_ComTelefoneEmFormatoInvalido()
    {
        // Arrange (CT-CON-013)
        ContatoFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Ana Souza", "ana@email.com", "49999990001");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Contato/Cadastrar");
    }

    [TestMethod]
    public async Task DeveEditar_Contato_ComDadosValidos()
    {
        // Arrange (CT-CON-015)
        await CadastrarContatoAsync("Ana Souza", "ana@email.com", "(49) 99999-0001");

        ContatoFormPage formPage = new(Page, UrlBase);
        ContatoListarPage listarPage = new(Page, UrlBase);

        await listarPage.EditarAsync("Ana Souza");

        // Act
        await formPage.PreencherAsync("Ana Lima", "ana.lima@email.com", "(49) 98888-0003");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.NomeDoContato("Ana Lima")).ToBeVisibleAsync();
        await Expect(listarPage.NomeDoContato("Ana Souza")).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveListar_TodosOsContatosCadastrados()
    {
        // Arrange (CT-CON-019)
        await CadastrarContatoAsync("Ana Souza", "ana@email.com", "(49) 99999-0001");
        await CadastrarContatoAsync("Bruno Lima", "bruno@email.com", "(49) 98888-0002");

        ContatoListarPage listarPage = new(Page, UrlBase);

        // Act
        await listarPage.IrParaAsync();

        // Assert
        await Expect(listarPage.NomeDoContato("Ana Souza")).ToBeVisibleAsync();
        await Expect(listarPage.NomeDoContato("Bruno Lima")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveExcluir_Contato_SemCompromissosVinculados()
    {
        // Arrange (CT-CON-020)
        await CadastrarContatoAsync("Ana Souza", "ana@email.com", "(49) 99999-0001");

        ContatoListarPage listarPage = new(Page, UrlBase);
        ContatoExcluirPage excluirPage = new(Page);

        await listarPage.ExcluirAsync("Ana Souza");

        // Act
        await Expect(Page).ToHaveURLAsync(
            new Regex($"{Regex.Escape(UrlBase)}/Contato/Excluir/.*")
        );

        await Expect(excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await excluirPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.NomeDoContato("Ana Souza")).Not.ToBeVisibleAsync();
        await Expect(listarPage.EstadoVazio).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task NaoDeveExcluir_Contato_ComCompromissosVinculados()
    {
        // Arrange (CT-CON-021)
        await CadastrarContatoAsync("Ana Souza", "ana@email.com", "(49) 99999-0001");
        await CadastrarCompromissoVinculadoAsync("Ana Souza");

        ContatoListarPage listarPage = new(Page, UrlBase);
        ContatoExcluirPage excluirPage = new(Page);

        await listarPage.IrParaAsync();
        await listarPage.ExcluirAsync("Ana Souza");
        await excluirPage.ConfirmarAsync();

        // Act
        await Expect(Page).ToHaveURLAsync(listarPage.Url);

        // Assert
        await Expect(listarPage.MensagemErro).ToBeVisibleAsync();
        await Expect(listarPage.NomeDoContato("Ana Souza")).ToBeVisibleAsync();
    }

    private async Task CadastrarContatoAsync(string nome, string email, string telefone)
    {
        ContatoFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync(nome, email, telefone);
        await formPage.ConfirmarAsync();

        ContatoListarPage listarPage = new(Page, UrlBase);

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
    }

    private async Task CadastrarCompromissoVinculadoAsync(string nomeContato)
    {
        await Page.GotoAsync($"{UrlBase}/Compromisso/Cadastrar");

        await Page.GetByLabel("Assunto").FillAsync("Reunião");
        await Page.GetByLabel("Data de Ocorrência").FillAsync("2026-08-10");
        await Page.GetByLabel("Hora de Início").FillAsync("09:00");
        await Page.GetByLabel("Hora de Término").FillAsync("10:00");
        await Page.GetByLabel("Local").FillAsync("Sala 1");
        await Page.GetByLabel("Contato").SelectOptionAsync(new SelectOptionValue { Label = nomeContato });

        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();
    }
}
