using System.Text.RegularExpressions;
using eAgenda.Testes.E2E.Compartilhado;
using eAgenda.Testes.E2E.Modulos.ModuloDespesa;

namespace eAgenda.Testes.E2E.Modulos.ModuloCategoria;

[TestClass]
public sealed class CategoriaE2ETests : E2ETestsBase
{
    [TestMethod]
    public async Task DeveCadastrar_Categoria_ComDadosValidos()
    {
        // Arrange (CT-CAT-001)
        CategoriaFormPage formPage = new(Page, UrlBase);
        CategoriaListarPage listarPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherTituloAsync("Alimentação");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.TituloDaCategoria("Alimentação")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task NaoDeveCadastrar_Categoria_ComTituloDuplicado()
    {
        // Arrange (CT-CAT-007)
        await CadastrarCategoriaAsync("Alimentação");

        CategoriaFormPage formPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherTituloAsync("Alimentação");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Categoria/Cadastrar");
    }

    [TestMethod]
    public async Task DeveExibir_DespesasVinculadas_NaTelaDeDetalhes()
    {
        // Arrange (CT-CAT-010)
        await CadastrarCategoriaAsync("Alimentação");

        DespesaFormPage despesaForm = new(Page, UrlBase);

        await despesaForm.IrParaCadastroAsync();
        await despesaForm.PreencherAsync("Almoço", "2026-08-10", "30.00", "Débito", "Alimentação");
        await despesaForm.ConfirmarAsync();

        CategoriaListarPage listarPage = new(Page, UrlBase);
        CategoriaDetalhesPage detalhesPage = new(Page);

        // Act
        await listarPage.IrParaAsync();
        await listarPage.VerDetalhesAsync("Alimentação");

        // Assert
        await Expect(detalhesPage.DescricaoDaDespesa("Almoço")).ToBeVisibleAsync();
        await Expect(detalhesPage.EstadoSemDespesas).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveExibir_EstadoSemDespesas_QuandoCategoriaNaoTemVinculos()
    {
        // Arrange (CT-CAT-010, caminho sem despesas)
        await CadastrarCategoriaAsync("Lazer");

        CategoriaListarPage listarPage = new(Page, UrlBase);
        CategoriaDetalhesPage detalhesPage = new(Page);

        // Act
        await listarPage.IrParaAsync();
        await listarPage.VerDetalhesAsync("Lazer");

        // Assert
        await Expect(detalhesPage.EstadoSemDespesas).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveExcluir_Categoria_SemDespesasVinculadas()
    {
        // Arrange (CT-CAT-012)
        await CadastrarCategoriaAsync("Alimentação");

        CategoriaListarPage listarPage = new(Page, UrlBase);
        CategoriaExcluirPage excluirPage = new(Page);

        await listarPage.ExcluirAsync("Alimentação");

        // Act
        await Expect(Page).ToHaveURLAsync(
            new Regex($"{Regex.Escape(UrlBase)}/Categoria/Excluir/.*")
        );

        await Expect(excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await excluirPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.TituloDaCategoria("Alimentação")).Not.ToBeVisibleAsync();
        await Expect(listarPage.EstadoVazio).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task NaoDeveExcluir_Categoria_VinculadaADespesas()
    {
        // Arrange (CT-CAT-013)
        await CadastrarCategoriaAsync("Alimentação");

        DespesaFormPage despesaForm = new(Page, UrlBase);

        await despesaForm.IrParaCadastroAsync();
        await despesaForm.PreencherAsync("Almoço", "2026-08-10", "30.00", "Débito", "Alimentação");
        await despesaForm.ConfirmarAsync();

        CategoriaListarPage listarPage = new(Page, UrlBase);
        CategoriaExcluirPage excluirPage = new(Page);

        await listarPage.IrParaAsync();
        await listarPage.ExcluirAsync("Alimentação");
        await excluirPage.ConfirmarAsync();

        // Act
        await Expect(Page).ToHaveURLAsync(listarPage.Url);

        // Assert
        await Expect(listarPage.MensagemErro).ToBeVisibleAsync();
        await Expect(listarPage.TituloDaCategoria("Alimentação")).ToBeVisibleAsync();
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
