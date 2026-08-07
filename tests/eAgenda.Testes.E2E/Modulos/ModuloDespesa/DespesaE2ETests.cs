using System.Text.RegularExpressions;
using eAgenda.Testes.E2E.Compartilhado;
using eAgenda.Testes.E2E.Modulos.ModuloCategoria;

namespace eAgenda.Testes.E2E.Modulos.ModuloDespesa;

[TestClass]
public sealed class DespesaE2ETests : E2ETestsBase
{
    [TestMethod]
    public async Task DeveCadastrar_Despesa_ComDadosValidosEUmaCategoria()
    {
        // Arrange (CT-DES-001)
        await CadastrarCategoriaAsync("Alimentação");

        DespesaFormPage formPage = new(Page, UrlBase);
        DespesaListarPage listarPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Almoço", "2026-08-10", "30.00", "Débito", "Alimentação");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.DescricaoDaDespesa("Almoço")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveCadastrar_Despesa_VinculadaAMultiplasCategorias()
    {
        // Arrange (CT-DES-002)
        await CadastrarCategoriaAsync("Alimentação");
        await CadastrarCategoriaAsync("Lazer");

        DespesaFormPage formPage = new(Page, UrlBase);
        DespesaListarPage listarPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Jantar de negócios", "2026-08-10", "80.00", "Crédito", "Alimentação", "Lazer");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.DescricaoDaDespesa("Jantar de negócios")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_Despesa_ComValorIgualAZero()
    {
        // Arrange (CT-DES-008)
        await CadastrarCategoriaAsync("Alimentação");

        DespesaFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Almoço", "2026-08-10", "0", "Débito", "Alimentação");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Despesa/Cadastrar");
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_Despesa_SemSelecionarNenhumaCategoria()
    {
        // Arrange (CT-DES-013)
        DespesaFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Almoço", "2026-08-10", "30.00", "Débito");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Despesa/Cadastrar");
    }

    [TestMethod]
    public async Task DeveListar_TodasAsDespesasCadastradas()
    {
        // Arrange (CT-DES-017)
        await CadastrarCategoriaAsync("Alimentação");

        DespesaFormPage formPage = new(Page, UrlBase);
        DespesaListarPage listarPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Almoço", "2026-08-10", "30.00", "Débito", "Alimentação");
        await formPage.ConfirmarAsync();

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Jantar", "2026-08-11", "50.00", "Crédito", "Alimentação");
        await formPage.ConfirmarAsync();

        // Act
        await listarPage.IrParaAsync();

        // Assert
        await Expect(listarPage.DescricaoDaDespesa("Almoço")).ToBeVisibleAsync();
        await Expect(listarPage.DescricaoDaDespesa("Jantar")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveExcluir_DespesaCadastrada()
    {
        // Arrange (CT-DES-018)
        await CadastrarCategoriaAsync("Alimentação");

        DespesaFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Almoço", "2026-08-10", "30.00", "Débito", "Alimentação");
        await formPage.ConfirmarAsync();

        DespesaListarPage listarPage = new(Page, UrlBase);
        DespesaExcluirPage excluirPage = new(Page);

        await listarPage.ExcluirAsync("Almoço");

        // Act
        await Expect(Page).ToHaveURLAsync(
            new Regex($"{Regex.Escape(UrlBase)}/Despesa/Excluir/.*")
        );

        await Expect(excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await excluirPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.DescricaoDaDespesa("Almoço")).Not.ToBeVisibleAsync();
        await Expect(listarPage.EstadoVazio).ToBeVisibleAsync();
    }

    private async Task CadastrarCategoriaAsync(string titulo)
    {
        CategoriaFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherTituloAsync(titulo);
        await formPage.ConfirmarAsync();

        CategoriaListarPage listarPage = new(Page, UrlBase);

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
    }
}
