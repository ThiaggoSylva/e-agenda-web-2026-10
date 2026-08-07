using FluentResults;
using Moq;
using eAgenda.Aplicacao.Modulos.ModuloTarefa;
using eAgenda.Dominio.Modulos.ModuloTarefa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloTarefa;

[TestClass]
public sealed class ServicoTarefaTests
{
    [TestMethod]
    public void Cadastrar_DadosValidos_CadastraTarefa()
    {
        // Arrange (CT-TAR-001)
        Mock<IRepositorioTarefa> repositorioTarefa = new();

        Tarefa? tarefaCadastrada = null;

        repositorioTarefa
            .Setup(r => r.Cadastrar(It.IsAny<Tarefa>()))
            .Callback<Tarefa>(t => tarefaCadastrada = t);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.Cadastrar(new CadastrarTarefaDto("Estudar para a prova", PrioridadeTarefa.Alta));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.IsNotNull(tarefaCadastrada);
        Assert.AreEqual("Estudar para a prova", tarefaCadastrada.Titulo);
        repositorioTarefa.Verify(r => r.Cadastrar(It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void Editar_DadosValidos_AtualizaTarefa()
    {
        // Arrange (CT-TAR-010)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);
        repositorioTarefa.Setup(r => r.Editar(tarefa.Id, It.IsAny<Tarefa>())).Returns(true);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.Editar(new EditarTarefaDto(tarefa.Id, "Estudar para a prova final", PrioridadeTarefa.Alta));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual("Estudar para a prova final", tarefa.Titulo);
        Assert.AreEqual(PrioridadeTarefa.Alta, tarefa.Prioridade);
        repositorioTarefa.Verify(r => r.Editar(tarefa.Id, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void AlterarConclusao_ConcluirTarefaPendenteSemItens_RegistraDataEStatus()
    {
        // Arrange (CT-TAR-011)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.AlterarConclusao(new AlterarConclusaoTarefaDto(tarefa.Id, true));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.IsTrue(tarefa.Concluida);
        Assert.AreEqual(100, tarefa.PercentualConcluido);
        Assert.AreEqual(DateTime.Today, tarefa.DataConclusao);
        repositorioTarefa.Verify(r => r.Editar(tarefa.Id, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void AlterarConclusao_ReabrirTarefaConcluida_VoltaParaPendente()
    {
        // Arrange (CT-TAR-012)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);
        tarefa.AlterarConclusaoManual(true);

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.AlterarConclusao(new AlterarConclusaoTarefaDto(tarefa.Id, false));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.IsFalse(tarefa.Concluida);
        Assert.IsNull(tarefa.DataConclusao);
    }

    [TestMethod]
    public void SelecionarTodos_ComFiltroPendentes_RetornaApenasPendentes()
    {
        // Arrange (CT-TAR-014)
        Tarefa pendente = new("Tarefa pendente", PrioridadeTarefa.Normal);
        Tarefa concluida = new("Tarefa concluída", PrioridadeTarefa.Normal);
        concluida.AlterarConclusaoManual(true);

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarTodos()).Returns([pendente, concluida]);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        List<ListarTarefasDto> resultado = servico.SelecionarTodos("Pendentes");

        // Assert
        Assert.HasCount(1, resultado);
        Assert.AreEqual("Tarefa pendente", resultado.Single().Titulo);
    }

    [TestMethod]
    public void SelecionarTodos_ComFiltroConcluidas_RetornaApenasConcluidas()
    {
        // Arrange (CT-TAR-015)
        Tarefa pendente = new("Tarefa pendente", PrioridadeTarefa.Normal);
        Tarefa concluida = new("Tarefa concluída", PrioridadeTarefa.Normal);
        concluida.AlterarConclusaoManual(true);

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarTodos()).Returns([pendente, concluida]);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        List<ListarTarefasDto> resultado = servico.SelecionarTodos("Concluidas");

        // Assert
        Assert.HasCount(1, resultado);
        Assert.AreEqual("Tarefa concluída", resultado.Single().Titulo);
    }

    [TestMethod]
    public void Excluir_TarefaInexistente_RetornaFalha()
    {
        // Arrange
        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(It.IsAny<Guid>())).Returns((Tarefa?)null);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.Excluir(Guid.CreateVersion7());

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioTarefa.Verify(r => r.Excluir(It.IsAny<Guid>()), Times.Never);
    }

    #region Testes de Itens de Tarefa (CT-ITT)

    [TestMethod]
    public void AdicionarItem_TarefaExistente_AdicionaOItem()
    {
        // Arrange (CT-ITT-001)
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.AdicionarItem(new AdicionarItemTarefaDto(tarefa.Id, "Fazer caixas"));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.HasCount(1, tarefa.Itens);
        Assert.AreEqual("Fazer caixas", tarefa.Itens[0].Titulo);
        repositorioTarefa.Verify(r => r.Editar(tarefa.Id, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void AdicionarItem_SemInformarOTitulo_RetornaFalha()
    {
        // Arrange (CT-ITT-002)
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.AdicionarItem(new AdicionarItemTarefaDto(tarefa.Id, string.Empty));

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.IsEmpty(tarefa.Itens);
        repositorioTarefa.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    [TestMethod]
    public void AdicionarItem_SemVinculoComUmaTarefa_RetornaFalha()
    {
        // Arrange (CT-ITT-005) — tarefa inexistente
        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(It.IsAny<Guid>())).Returns((Tarefa?)null);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.AdicionarItem(new AdicionarItemTarefaDto(Guid.CreateVersion7(), "Item qualquer"));

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.Contains("Tarefa não encontrada", resultado.Errors.Single().Message);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ConcluirUmDeQuatroItens_AtualizaPercentualDaTarefa()
    {
        // Arrange (CT-ITT-006)
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        for (int i = 1; i <= 4; i++)
            tarefa.AdicionarItem(new ItemTarefa($"Item {i}"));

        Guid itemId = tarefa.Itens[0].Id;

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.AlterarConclusaoItem(new AlterarConclusaoItemTarefaDto(tarefa.Id, itemId, true));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual(25, tarefa.PercentualConcluido);
        repositorioTarefa.Verify(r => r.Editar(tarefa.Id, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ItemInexistente_RetornaFalha()
    {
        // Arrange
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.AlterarConclusaoItem(
            new AlterarConclusaoItemTarefaDto(tarefa.Id, Guid.CreateVersion7(), true)
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioTarefa.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    [TestMethod]
    public void RemoverItem_ComUmItemConcluidoDeQuatro_RecalculaPercentualDaTarefa()
    {
        // Arrange (CT-ITT-009)
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        for (int i = 1; i <= 4; i++)
            tarefa.AdicionarItem(new ItemTarefa($"Item {i}"));

        tarefa.AlterarConclusaoItem(tarefa.Itens[0].Id, true);

        Guid itemParaRemover = tarefa.Itens[1].Id;

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.RemoverItem(new RemoverItemTarefaDto(tarefa.Id, itemParaRemover));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.HasCount(3, tarefa.Itens);
        Assert.AreEqual(33, tarefa.PercentualConcluido);
        repositorioTarefa.Verify(r => r.Editar(tarefa.Id, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void EditarItem_ItemExistente_AtualizaOTitulo()
    {
        // Arrange (CT-ITT-011)
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);
        tarefa.AdicionarItem(new ItemTarefa("Item original"));

        Guid itemId = tarefa.Itens[0].Id;

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.EditarItem(new EditarItemTarefaDto(tarefa.Id, itemId, "Item renomeado"));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual("Item renomeado", tarefa.Itens[0].Titulo);
        repositorioTarefa.Verify(r => r.Editar(tarefa.Id, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void EditarItem_TituloAbaixoDoMinimo_RetornaFalha()
    {
        // Arrange — variação de limite na edição do item
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);
        tarefa.AdicionarItem(new ItemTarefa("Item original"));

        Guid itemId = tarefa.Itens[0].Id;

        Mock<IRepositorioTarefa> repositorioTarefa = new();

        repositorioTarefa.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        ServicoTarefa servico = new(repositorioTarefa.Object);

        // Act
        Result resultado = servico.EditarItem(new EditarItemTarefaDto(tarefa.Id, itemId, "A"));

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Item original", tarefa.Itens[0].Titulo);
        repositorioTarefa.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    #endregion
}
