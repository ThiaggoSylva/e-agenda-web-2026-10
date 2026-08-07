using FizzWare.NBuilder;
using eAgenda.Dominio.Modulos.ModuloTarefa;
using eAgenda.Testes.Integracao.Compartilhado.Orm;

namespace eAgenda.Testes.Integracao.Modulos;

[TestClass]
public sealed class RepositorioTarefaEmOrmTests : RepositorioBaseEmOrmTests
{
    [TestMethod]
    public void CadastrarESelecionarPorId_CarregaItensDaTarefa()
    {
        // Arranjo (CT-TAR-004 / CT-ITT-001) — tarefa já com itens
        Tarefa tarefa = Builder<Tarefa>
            .CreateNew()
            .With(t => t.Titulo = "Organizar mudança")
            .Do(t => t.Itens = [new ItemTarefa("Fazer caixas"), new ItemTarefa("Contratar frete")])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        Tarefa? tarefaSelecionada = repositorioTarefa.SelecionarPorId(tarefa.Id);

        // Asserção
        Assert.IsNotNull(tarefaSelecionada);
        Assert.HasCount(2, tarefaSelecionada.Itens);
        Assert.IsTrue(tarefaSelecionada.Itens.Any(i => i.Titulo == "Fazer caixas"));
        Assert.IsTrue(tarefaSelecionada.Itens.Any(i => i.Titulo == "Contratar frete"));
    }

    [TestMethod]
    public void Editar_PersisteRecalculoDePercentualAposConcluirItem()
    {
        // Arranjo (CT-ITT-006)
        Tarefa tarefa = Builder<Tarefa>
            .CreateNew()
            .Do(t => t.Itens = [
                new ItemTarefa("Item 1"), new ItemTarefa("Item 2"),
                new ItemTarefa("Item 3"), new ItemTarefa("Item 4")
            ])
            .Persist();

        dbContext.ChangeTracker.Clear();

        Tarefa? tarefaCarregada = repositorioTarefa.SelecionarPorId(tarefa.Id);

        // Ação
        tarefaCarregada!.AlterarConclusaoItem(tarefaCarregada.Itens[0].Id, true);
        repositorioTarefa.Editar(tarefa.Id, tarefaCarregada);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Tarefa tarefaFinal = repositorioTarefa.SelecionarPorId(tarefa.Id)!;
        Assert.AreEqual(25, tarefaFinal.PercentualConcluido);
    }

    [TestMethod]
    public void Excluir_RemoveTarefaEItensVinculados()
    {
        // Arranjo (CT-TAR-018)
        Tarefa tarefa = Builder<Tarefa>
            .CreateNew()
            .Do(t => t.Itens = [new ItemTarefa("Item único")])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        bool conseguiuExcluir = repositorioTarefa.Excluir(tarefa.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioTarefa.SelecionarPorId(tarefa.Id));
        Assert.IsEmpty(dbContext.ItensTarefa.Where(i => i.Titulo == "Item único"));
    }

    [TestMethod]
    public void SelecionarTodos_RetornaOrdenadasPorPrioridadeDecrescente()
    {
        // Arranjo (CT-TAR-016) — agrupamento por prioridade
        Builder<Tarefa>.CreateNew().With(t => t.Prioridade = PrioridadeTarefa.Baixa).Persist();
        Builder<Tarefa>.CreateNew().With(t => t.Prioridade = PrioridadeTarefa.Alta).Persist();
        Builder<Tarefa>.CreateNew().With(t => t.Prioridade = PrioridadeTarefa.Normal).Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Tarefa> tarefas = repositorioTarefa.SelecionarTodos();

        // Asserção
        Assert.HasCount(3, tarefas);
        Assert.AreEqual(PrioridadeTarefa.Alta, tarefas[0].Prioridade);
        Assert.AreEqual(PrioridadeTarefa.Normal, tarefas[1].Prioridade);
        Assert.AreEqual(PrioridadeTarefa.Baixa, tarefas[2].Prioridade);
    }

    [TestMethod]
    public void Filtrar_ApenasTarefasConcluidas_RetornaSomenteAsConcluidas()
    {
        // Arranjo (CT-TAR-015)
        Tarefa pendente = Builder<Tarefa>.CreateNew().Persist();

        Tarefa concluida = Builder<Tarefa>.CreateNew().Persist();
        concluida.AlterarConclusaoManual(true);
        repositorioTarefa.Editar(concluida.Id, concluida);

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Tarefa> concluidas = repositorioTarefa.Filtrar(t => t.Concluida);

        // Asserção
        Assert.HasCount(1, concluidas);
        Assert.AreEqual(concluida.Id, concluidas.Single().Id);
    }
}
