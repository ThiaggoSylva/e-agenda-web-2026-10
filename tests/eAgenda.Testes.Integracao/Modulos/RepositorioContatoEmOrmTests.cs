using FizzWare.NBuilder;
using eAgenda.Dominio.Modulos.ModuloContato;
using eAgenda.Testes.Integracao.Compartilhado.Orm;

namespace eAgenda.Testes.Integracao.Modulos;

[TestClass]
public sealed class RepositorioContatoEmOrmTests : RepositorioBaseEmOrmTests
{
    [TestMethod]
    public void CadastrarESelecionarPorId_RetornaContatoPersistido()
    {
        // Arranjo (CT-CON-001)
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "Ana Souza")
            .With(c => c.Email = "ana@email.com")
            .With(c => c.Telefone = "(49) 99999-0001")
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        Contato? contatoSelecionado = repositorioContato.SelecionarPorId(contato.Id);

        // Asserção
        Assert.IsNotNull(contatoSelecionado);
        Assert.AreEqual("Ana Souza", contatoSelecionado.Nome);
        Assert.AreEqual("ana@email.com", contatoSelecionado.Email);
    }

    [TestMethod]
    public void Editar_AtualizaContatoExistente()
    {
        // Arranjo (CT-CON-015)
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "Ana Souza")
            .Persist();

        Contato contatoAtualizado = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "Ana Lima")
            .With(c => c.Email = "ana.lima@email.com")
            .Build();

        // Ação
        bool conseguiuEditar = repositorioContato.Editar(contato.Id, contatoAtualizado);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuEditar);
        Assert.AreEqual("Ana Lima", repositorioContato.SelecionarPorId(contato.Id)!.Nome);
    }

    [TestMethod]
    public void Excluir_RemoveContatoExistente()
    {
        // Arranjo (CT-CON-020)
        Contato contato = Builder<Contato>.CreateNew().Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        bool conseguiuExcluir = repositorioContato.Excluir(contato.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioContato.SelecionarPorId(contato.Id));
    }

    [TestMethod]
    public void SelecionarTodos_RetornaContatosOrdenadosPorNome()
    {
        // Arranjo (CT-CON-019)
        Builder<Contato>.CreateNew().With(c => c.Nome = "Carlos").Persist();
        Builder<Contato>.CreateNew().With(c => c.Nome = "Ana").Persist();
        Builder<Contato>.CreateNew().With(c => c.Nome = "Bruno").Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Contato> contatos = repositorioContato.SelecionarTodos();

        // Asserção
        Assert.HasCount(3, contatos);
        Assert.AreEqual("Ana", contatos[0].Nome);
        Assert.AreEqual("Bruno", contatos[1].Nome);
        Assert.AreEqual("Carlos", contatos[2].Nome);
    }
}
