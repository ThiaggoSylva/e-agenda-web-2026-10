using FizzWare.NBuilder;
using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;
using eAgenda.Testes.Integracao.Compartilhado.Orm;

namespace eAgenda.Testes.Integracao.Modulos;

[TestClass]
public sealed class RepositorioDespesaEmOrmTests : RepositorioBaseEmOrmTests
{
    [TestMethod]
    public void CadastrarESelecionarPorId_CarregaCategoriasVinculadas()
    {
        // Arranjo (CT-DES-002) — despesa vinculada a múltiplas categorias
        Categoria alimentacao = Builder<Categoria>.CreateNew().With(c => c.Titulo = "Alimentação").Persist();
        Categoria lazer = Builder<Categoria>.CreateNew().With(c => c.Titulo = "Lazer").Persist();

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Jantar de negócios")
            .With(d => d.Valor = 80m)
            .Do(d => d.Categorias = [alimentacao, lazer])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        Despesa? despesaSelecionada = repositorioDespesa.SelecionarPorId(despesa.Id);

        // Asserção
        Assert.IsNotNull(despesaSelecionada);
        Assert.HasCount(2, despesaSelecionada.Categorias);
        Assert.IsTrue(despesaSelecionada.Categorias.Any(c => c.Titulo == "Alimentação"));
        Assert.IsTrue(despesaSelecionada.Categorias.Any(c => c.Titulo == "Lazer"));
    }

    [TestMethod]
    public void Editar_AtualizaValorDaDespesa()
    {
        // Arranjo (CT-DES-014)
        Categoria categoria = Builder<Categoria>.CreateNew().Persist();

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .With(d => d.Valor = 30m)
            .Do(d => d.Categorias = [categoria])
            .Persist();

        Despesa despesaAtualizada = Builder<Despesa>
            .CreateNew()
            .With(d => d.Valor = 45m)
            .Do(d => d.Categorias = [categoria])
            .Build();

        // Ação
        bool conseguiuEditar = repositorioDespesa.Editar(despesa.Id, despesaAtualizada);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuEditar);
        Assert.AreEqual(45m, repositorioDespesa.SelecionarPorId(despesa.Id)!.Valor);
    }

    [TestMethod]
    public void Excluir_RemoveDespesaEDesfazVinculosComCategorias()
    {
        // Arranjo (CT-DES-018)
        Categoria categoria = Builder<Categoria>.CreateNew().Persist();

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .Do(d => d.Categorias = [categoria])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        bool conseguiuExcluir = repositorioDespesa.Excluir(despesa.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioDespesa.SelecionarPorId(despesa.Id));

        Categoria? categoriaAindaExiste = repositorioCategoria.SelecionarPorId(categoria.Id);
        Assert.IsNotNull(categoriaAindaExiste);
    }

    [TestMethod]
    public void SelecionarTodos_RetornaOrdenadasPorDataDecrescente()
    {
        // Arranjo (CT-DES-017)
        Categoria categoria = Builder<Categoria>.CreateNew().Persist();

        Builder<Despesa>
            .CreateNew()
            .With(d => d.DataOcorrencia = new DateTime(2026, 8, 1))
            .With(d => d.Descricao = "Despesa antiga")
            .Do(d => d.Categorias = [categoria])
            .Persist();

        Builder<Despesa>
            .CreateNew()
            .With(d => d.DataOcorrencia = new DateTime(2026, 8, 10))
            .With(d => d.Descricao = "Despesa recente")
            .Do(d => d.Categorias = [categoria])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Despesa> despesas = repositorioDespesa.SelecionarTodos();

        // Asserção
        Assert.HasCount(2, despesas);
        Assert.AreEqual("Despesa recente", despesas[0].Descricao);
        Assert.AreEqual("Despesa antiga", despesas[1].Descricao);
    }
}
