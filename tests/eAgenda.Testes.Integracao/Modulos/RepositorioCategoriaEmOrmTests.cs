using FizzWare.NBuilder;
using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;
using eAgenda.Testes.Integracao.Compartilhado.Orm;

namespace eAgenda.Testes.Integracao.Modulos;

[TestClass]
public sealed class RepositorioCategoriaEmOrmTests : RepositorioBaseEmOrmTests
{
    [TestMethod]
    public void CadastrarESelecionarPorId_RetornaCategoriaPersistida()
    {
        // Arranjo (CT-CAT-001)
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        Categoria? categoriaSelecionada = repositorioCategoria.SelecionarPorId(categoria.Id);

        // Asserção
        Assert.IsNotNull(categoriaSelecionada);
        Assert.AreEqual("Alimentação", categoriaSelecionada.Titulo);
    }

    [TestMethod]
    public void Excluir_RemoveCategoriaExistente()
    {
        // Arranjo (CT-CAT-012)
        Categoria categoria = Builder<Categoria>.CreateNew().Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        bool conseguiuExcluir = repositorioCategoria.Excluir(categoria.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioCategoria.SelecionarPorId(categoria.Id));
    }

    [TestMethod]
    public void SelecionarTodos_RetornaOrdenadasPorTitulo()
    {
        // Arranjo (CT-CAT-011)
        Builder<Categoria>.CreateNew().With(c => c.Titulo = "Transporte").Persist();
        Builder<Categoria>.CreateNew().With(c => c.Titulo = "Alimentação").Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Categoria> categorias = repositorioCategoria.SelecionarTodos();

        // Asserção
        Assert.HasCount(2, categorias);
        Assert.AreEqual("Alimentação", categorias[0].Titulo);
        Assert.AreEqual("Transporte", categorias[1].Titulo);
    }

    [TestMethod]
    public void Filtrar_PorCategoriaVinculada_RetornaDespesasCorrespondentes()
    {
        // Arranjo (CT-CAT-010) — visualizar despesas de uma categoria específica
        Categoria alimentacao = Builder<Categoria>.CreateNew().With(c => c.Titulo = "Alimentação").Persist();
        Categoria transporte = Builder<Categoria>.CreateNew().With(c => c.Titulo = "Transporte").Persist();

        Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Almoço")
            .Do(d => d.Categorias = [alimentacao])
            .Persist();

        Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Ônibus")
            .Do(d => d.Categorias = [transporte])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Despesa> despesasDaAlimentacao = repositorioDespesa
            .Filtrar(d => d.Categorias.Any(c => c.Id == alimentacao.Id));

        // Asserção
        Assert.HasCount(1, despesasDaAlimentacao);
        Assert.AreEqual("Almoço", despesasDaAlimentacao.Single().Descricao);
    }
}
