using System.Text.RegularExpressions;
using Microsoft.Playwright;
using eAgenda.Testes.E2E.Compartilhado;

namespace eAgenda.Testes.E2E.Modulos.ModuloTarefa;

[TestClass]
public sealed class TarefaE2ETests : E2ETestsBase
{
    [TestMethod]
    public async Task DeveCadastrar_Tarefa_ComDadosValidos()
    {
        // Arrange (CT-TAR-001)
        TarefaFormPage formPage = new(Page, UrlBase);
        TarefaListarPage listarPage = new(Page, UrlBase);

        // Act
        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync("Estudar para a prova", "Alta");
        await formPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.TituloDaTarefa("Estudar para a prova")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveConcluirTarefaSemItens_AtravesDoBotaoConcluir()
    {
        // Arrange (CT-TAR-011)
        await CadastrarTarefaAsync("Estudar para a prova", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);

        // Act
        await listarPage.ConcluirOuReabrirAsync("Estudar para a prova");

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.PercentualDaTarefa("Estudar para a prova", 100)).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveListar_TodasAsTarefas_IndependenteDoStatus()
    {
        // Arrange (CT-TAR-013)
        await CadastrarTarefaAsync("Tarefa pendente", "Normal");
        await CadastrarTarefaAsync("Tarefa concluída", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);

        await listarPage.ConcluirOuReabrirAsync("Tarefa concluída");

        // Act
        await listarPage.IrParaAsync();

        // Assert
        await Expect(listarPage.TituloDaTarefa("Tarefa pendente")).ToBeVisibleAsync();
        await Expect(listarPage.TituloDaTarefa("Tarefa concluída")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveListar_ApenasTarefasPendentes_ComFiltro()
    {
        // Arrange (CT-TAR-014)
        await CadastrarTarefaAsync("Tarefa pendente", "Normal");
        await CadastrarTarefaAsync("Tarefa concluída", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);

        await listarPage.ConcluirOuReabrirAsync("Tarefa concluída");
        await listarPage.IrParaAsync();

        // Act
        await listarPage.FiltroPendentes.ClickAsync();

        // Assert
        await Expect(listarPage.TituloDaTarefa("Tarefa pendente")).ToBeVisibleAsync();
        await Expect(listarPage.TituloDaTarefa("Tarefa concluída")).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveListar_ApenasTarefasConcluidas_ComFiltro()
    {
        // Arrange (CT-TAR-015)
        await CadastrarTarefaAsync("Tarefa pendente", "Normal");
        await CadastrarTarefaAsync("Tarefa concluída", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);

        await listarPage.ConcluirOuReabrirAsync("Tarefa concluída");
        await listarPage.IrParaAsync();

        // Act
        await listarPage.FiltroConcluidas.ClickAsync();

        // Assert
        await Expect(listarPage.TituloDaTarefa("Tarefa concluída")).ToBeVisibleAsync();
        await Expect(listarPage.TituloDaTarefa("Tarefa pendente")).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveAgrupar_TarefasPorPrioridade()
    {
        // Arrange (CT-TAR-016)
        await CadastrarTarefaAsync("Tarefa baixa", "Baixa");
        await CadastrarTarefaAsync("Tarefa normal", "Normal");
        await CadastrarTarefaAsync("Tarefa alta", "Alta");

        TarefaListarPage listarPage = new(Page, UrlBase);

        // Act
        await listarPage.FiltroAgruparPrioridade.ClickAsync();

        // Assert
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Baixa", Exact = true })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Normal", Exact = true })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Alta", Exact = true })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveExcluir_TarefaESeusItensVinculados()
    {
        // Arrange (CT-TAR-018)
        await CadastrarTarefaAsync("Organizar mudança", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);
        TarefaGerenciarItensPage itensPage = new(Page);

        await listarPage.IrParaGerenciarItensAsync("Organizar mudança");
        await itensPage.AdicionarItemAsync("Fazer caixas");

        await listarPage.IrParaAsync();

        TarefaExcluirPage excluirPage = new(Page);

        await listarPage.ExcluirAsync("Organizar mudança");

        // Act
        await Expect(Page).ToHaveURLAsync(
            new Regex($"{Regex.Escape(UrlBase)}/Tarefa/Excluir/.*")
        );

        await Expect(excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await excluirPage.ConfirmarAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.TituloDaTarefa("Organizar mudança")).Not.ToBeVisibleAsync();
        await Expect(listarPage.EstadoVazio).ToBeVisibleAsync();
    }

    #region Testes de Itens de Tarefa (CT-ITT)

    [TestMethod]
    public async Task DeveAdicionar_ItemAUmaTarefaExistente()
    {
        // Arrange (CT-ITT-001)
        await CadastrarTarefaAsync("Organizar mudança", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);
        TarefaGerenciarItensPage itensPage = new(Page);

        await listarPage.IrParaGerenciarItensAsync("Organizar mudança");

        // Act
        await itensPage.AdicionarItemAsync("Fazer caixas");

        // Assert
        await Expect(itensPage.ItemPorTitulo("Fazer caixas")).ToBeVisibleAsync();
        await Expect(itensPage.EstadoSemItens).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveAtualizarPercentual_AoConcluirUmDeQuatroItens()
    {
        // Arrange (CT-ITT-006)
        await CadastrarTarefaAsync("Organizar mudança", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);
        TarefaGerenciarItensPage itensPage = new(Page);

        await listarPage.IrParaGerenciarItensAsync("Organizar mudança");

        for (int i = 1; i <= 4; i++)
            await itensPage.AdicionarItemAsync($"Item {i}");

        // Act
        await itensPage.ConcluirOuReabrirItemAsync("Item 1");

        // Assert
        await Expect(itensPage.PercentualConcluido.GetByText("25%")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveAtualizarParaCemPorCento_AoConcluirTodosOsItens()
    {
        // Arrange (CT-ITT-007)
        await CadastrarTarefaAsync("Organizar mudança", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);
        TarefaGerenciarItensPage itensPage = new(Page);

        await listarPage.IrParaGerenciarItensAsync("Organizar mudança");

        for (int i = 1; i <= 2; i++)
            await itensPage.AdicionarItemAsync($"Item {i}");

        // Act
        await itensPage.ConcluirOuReabrirItemAsync("Item 1");
        await itensPage.ConcluirOuReabrirItemAsync("Item 2");

        // Assert
        await Expect(itensPage.PercentualConcluido.GetByText("100%")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task DeveRecalcularPercentual_AoRemoverUmItem()
    {
        // Arrange (CT-ITT-009)
        await CadastrarTarefaAsync("Organizar mudança", "Normal");

        TarefaListarPage listarPage = new(Page, UrlBase);
        TarefaGerenciarItensPage itensPage = new(Page);

        await listarPage.IrParaGerenciarItensAsync("Organizar mudança");

        for (int i = 1; i <= 4; i++)
            await itensPage.AdicionarItemAsync($"Item {i}");

        await itensPage.ConcluirOuReabrirItemAsync("Item 1");

        // Act — remove um item pendente (restam 3, 1 concluído)
        await itensPage.RemoverItemAsync("Item 2");

        // Assert
        await Expect(itensPage.PercentualConcluido.GetByText("33%")).ToBeVisibleAsync();
        await Expect(itensPage.ItemPorTitulo("Item 2")).Not.ToBeVisibleAsync();
    }

    #endregion

    private async Task CadastrarTarefaAsync(string titulo, string prioridade)
    {
        TarefaFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherAsync(titulo, prioridade);
        await formPage.ConfirmarAsync();

        TarefaListarPage listarPage = new(Page, UrlBase);

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
    }
}
