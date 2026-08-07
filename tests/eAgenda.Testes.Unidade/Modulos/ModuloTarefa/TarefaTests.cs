using eAgenda.Dominio.Modulos.ModuloTarefa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloTarefa;

[TestClass]
public sealed class TarefaTests
{
    #region Testes da Validação de Tarefa

    [TestMethod]
    public void Validar_ComDadosValidos_NaoDeveRetornarErros()
    {
        // Arranjo (CT-TAR-001)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Alta);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Construtor_TarefaRecemCriada_NascePendenteComZeroPorCentoESemDataDeConclusao()
    {
        // Arranjo / Ação (CT-TAR-002)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        // Asserção
        Assert.IsFalse(tarefa.Concluida);
        Assert.AreEqual(0, tarefa.PercentualConcluido);
        Assert.AreEqual(DateTime.Today, tarefa.DataCriacao);
        Assert.IsNull(tarefa.DataConclusao);
    }

    [TestMethod]
    public void Construtor_SemItens_CadastraComSucesso()
    {
        // Arranjo / Ação (CT-TAR-003)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        // Asserção
        Assert.IsEmpty(tarefa.Itens);
        Assert.IsEmpty(tarefa.Validar());
    }

    [TestMethod]
    public void AdicionarItem_TarefaComDoisItens_VinculaOsItensEZeraPercentual()
    {
        // Arranjo (CT-TAR-004)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        // Ação
        tarefa.AdicionarItem(new ItemTarefa("Ler capítulo 1"));
        tarefa.AdicionarItem(new ItemTarefa("Ler capítulo 2"));

        // Asserção
        Assert.HasCount(2, tarefa.Itens);
        Assert.AreEqual(0, tarefa.PercentualConcluido);
    }

    [TestMethod]
    public void Validar_ComCamposObrigatoriosEmBranco_DeveRetornarErros()
    {
        // Arranjo (CT-TAR-005)
        Tarefa tarefa = new(string.Empty, (PrioridadeTarefa)99);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.IsNotEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComTituloAbaixoDoMinimo_DeveRetornarErro()
    {
        // Arranjo (CT-TAR-006)
        Tarefa tarefa = new(new string('A', 1), PrioridadeTarefa.Baixa);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.Contains("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComTituloNoLimiteMaximo_NaoDeveRetornarErroDeTitulo()
    {
        // Arranjo (CT-TAR-007)
        Tarefa tarefa = new(new string('A', 100), PrioridadeTarefa.Baixa);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComTituloAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo (CT-TAR-008)
        Tarefa tarefa = new(new string('A', 101), PrioridadeTarefa.Baixa);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.Contains("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComPrioridadeForaDaListaPermitida_DeveRetornarErro()
    {
        // Arranjo (CT-TAR-009)
        Tarefa tarefa = new("Estudar para a prova", (PrioridadeTarefa)99);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.Contains("O campo \"Prioridade\" deve ser preenchido.", erros);
    }

    #endregion

    #region Testes de Conclusão

    [TestMethod]
    public void AlterarConclusaoManual_TarefaPendenteSemItens_ConcluiRegistraDataEPercentual()
    {
        // Arranjo (CT-TAR-011)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        // Ação
        bool conseguiuAlterar = tarefa.AlterarConclusaoManual(true);

        // Asserção
        Assert.IsTrue(conseguiuAlterar);
        Assert.IsTrue(tarefa.Concluida);
        Assert.AreEqual(100, tarefa.PercentualConcluido);
        Assert.AreEqual(DateTime.Today, tarefa.DataConclusao);
    }

    [TestMethod]
    public void AlterarConclusaoManual_ReabrirTarefaConcluida_VoltaParaPendenteELimpaData()
    {
        // Arranjo (CT-TAR-012)
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);
        tarefa.AlterarConclusaoManual(true);

        // Ação
        bool conseguiuAlterar = tarefa.AlterarConclusaoManual(false);

        // Asserção
        Assert.IsTrue(conseguiuAlterar);
        Assert.IsFalse(tarefa.Concluida);
        Assert.AreEqual(0, tarefa.PercentualConcluido);
        Assert.IsNull(tarefa.DataConclusao);
    }

    #endregion

    #region Testes de AlterarConclusaoItem (CT-ITT-006 a CT-ITT-008)

    [TestMethod]
    public void AlterarConclusaoItem_ConcluirUmDeQuatroItens_AtualizaPercentualParaVinteECincoPorCento()
    {
        // Arranjo (CT-ITT-006) — tarefa com 4 itens pendentes
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        for (int i = 1; i <= 4; i++)
            tarefa.AdicionarItem(new ItemTarefa($"Item {i}"));

        Guid primeiroItemId = tarefa.Itens[0].Id;

        // Ação
        bool itemEncontrado = tarefa.AlterarConclusaoItem(primeiroItemId, true);

        // Asserção
        Assert.IsTrue(itemEncontrado);
        Assert.AreEqual(25, tarefa.PercentualConcluido);
        Assert.IsFalse(tarefa.Concluida);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ConcluirTodosOsItens_AtualizaParaCemPorCentoEStatusConcluida()
    {
        // Arranjo (CT-ITT-007) — tarefa com 4 itens, 3 já concluídos
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        for (int i = 1; i <= 4; i++)
            tarefa.AdicionarItem(new ItemTarefa($"Item {i}"));

        tarefa.AlterarConclusaoItem(tarefa.Itens[0].Id, true);
        tarefa.AlterarConclusaoItem(tarefa.Itens[1].Id, true);
        tarefa.AlterarConclusaoItem(tarefa.Itens[2].Id, true);

        // Ação — conclui o último item
        bool itemEncontrado = tarefa.AlterarConclusaoItem(tarefa.Itens[3].Id, true);

        // Asserção
        Assert.IsTrue(itemEncontrado);
        Assert.AreEqual(100, tarefa.PercentualConcluido);
        Assert.IsTrue(tarefa.Concluida);
        Assert.AreEqual(DateTime.Today, tarefa.DataConclusao);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ReabrirItemConcluido_ReduzPercentualEVoltaParaPendente()
    {
        // Arranjo (CT-ITT-008) — tarefa com 4 itens, todos concluídos (100%)
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        for (int i = 1; i <= 4; i++)
            tarefa.AdicionarItem(new ItemTarefa($"Item {i}"));

        foreach (ItemTarefa item in tarefa.Itens)
            tarefa.AlterarConclusaoItem(item.Id, true);

        // Ação — reabre um item
        bool itemEncontrado = tarefa.AlterarConclusaoItem(tarefa.Itens[0].Id, false);

        // Asserção
        Assert.IsTrue(itemEncontrado);
        Assert.AreEqual(75, tarefa.PercentualConcluido);
        Assert.IsFalse(tarefa.Concluida);
        Assert.IsNull(tarefa.DataConclusao);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ItemInexistente_RetornaFalse()
    {
        // Arranjo
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        // Ação
        bool itemEncontrado = tarefa.AlterarConclusaoItem(Guid.CreateVersion7(), true);

        // Asserção
        Assert.IsFalse(itemEncontrado);
    }

    #endregion

    #region Testes de RemoverItem (CT-ITT-009 e CT-ITT-010)

    [TestMethod]
    public void RemoverItem_ComUmItemConcluidoDeQuatro_RecalculaPercentual()
    {
        // Arranjo (CT-ITT-009) — tarefa com 4 itens, 1 concluído (25%)
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);

        for (int i = 1; i <= 4; i++)
            tarefa.AdicionarItem(new ItemTarefa($"Item {i}"));

        tarefa.AlterarConclusaoItem(tarefa.Itens[0].Id, true);

        Guid itemParaRemover = tarefa.Itens[1].Id;

        // Ação — remove um item pendente (restam 3, 1 concluído)
        bool removeu = tarefa.RemoverItem(itemParaRemover);

        // Asserção
        Assert.IsTrue(removeu);
        Assert.HasCount(3, tarefa.Itens);
        Assert.AreEqual(33, tarefa.PercentualConcluido);
    }

    [TestMethod]
    public void RemoverItem_UltimoItemDaTarefa_FicaSemItensEPercentualVoltaAZero()
    {
        // Arranjo (CT-ITT-010) — tarefa com apenas 1 item
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);
        tarefa.AdicionarItem(new ItemTarefa("Único item"));

        Guid itemId = tarefa.Itens[0].Id;

        // Ação
        bool removeu = tarefa.RemoverItem(itemId);

        // Asserção
        Assert.IsTrue(removeu);
        Assert.IsEmpty(tarefa.Itens);
        Assert.AreEqual(0, tarefa.PercentualConcluido);
        Assert.IsFalse(tarefa.Concluida);
    }

    [TestMethod]
    public void RemoverItem_ItemInexistente_RetornaFalse()
    {
        // Arranjo
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        // Ação
        bool removeu = tarefa.RemoverItem(Guid.CreateVersion7());

        // Asserção
        Assert.IsFalse(removeu);
    }

    #endregion

    #region Testes de EditarItem (CT-ITT-011)

    [TestMethod]
    public void EditarItem_ItemExistente_AtualizaOTitulo()
    {
        // Arranjo (CT-ITT-011)
        Tarefa tarefa = new("Organizar mudança", PrioridadeTarefa.Normal);
        tarefa.AdicionarItem(new ItemTarefa("Item original"));

        Guid itemId = tarefa.Itens[0].Id;

        // Ação
        bool itemEncontrado = tarefa.EditarItem(itemId, "Item renomeado");

        // Asserção
        Assert.IsTrue(itemEncontrado);
        Assert.AreEqual("Item renomeado", tarefa.Itens[0].Titulo);
    }

    [TestMethod]
    public void EditarItem_ItemInexistente_RetornaFalse()
    {
        // Arranjo
        Tarefa tarefa = new("Estudar para a prova", PrioridadeTarefa.Normal);

        // Ação
        bool itemEncontrado = tarefa.EditarItem(Guid.CreateVersion7(), "Novo título");

        // Asserção
        Assert.IsFalse(itemEncontrado);
    }

    #endregion
}
