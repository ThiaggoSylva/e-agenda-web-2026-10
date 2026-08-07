using FizzWare.NBuilder;
using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;
using eAgenda.Testes.Integracao.Compartilhado.Orm;

namespace eAgenda.Testes.Integracao.Modulos;

[TestClass]
public sealed class RepositorioCompromissoEmOrmTests : RepositorioBaseEmOrmTests
{
    [TestMethod]
    public void CadastrarESelecionarPorId_CarregaContatoVinculado()
    {
        // Arranjo (CT-CMP-004)
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "Ana Souza")
            .Persist();

        Compromisso compromisso = Builder<Compromisso>
            .CreateNew()
            .With(c => c.Assunto = "Reunião de projeto")
            .With(c => c.DataOcorrencia = new DateTime(2026, 8, 10))
            .With(c => c.HoraInicio = new TimeSpan(9, 0, 0))
            .With(c => c.HoraTermino = new TimeSpan(10, 0, 0))
            .With(c => c.Tipo = TipoCompromisso.Presencial)
            .With(c => c.Local = "Sala 1")
            .With(c => c.Contato = contato)
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        Compromisso? compromissoSelecionado = repositorioCompromisso.SelecionarPorId(compromisso.Id);

        // Asserção
        Assert.IsNotNull(compromissoSelecionado);
        Assert.AreEqual("Reunião de projeto", compromissoSelecionado.Assunto);
        Assert.IsNotNull(compromissoSelecionado.Contato);
        Assert.AreEqual("Ana Souza", compromissoSelecionado.Contato.Nome);
    }

    [TestMethod]
    public void Excluir_RemoveCompromissoExistente()
    {
        // Arranjo (CT-CMP-025)
        Compromisso compromisso = Builder<Compromisso>
            .CreateNew()
            .With(c => c.Contato = null)
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        bool conseguiuExcluir = repositorioCompromisso.Excluir(compromisso.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioCompromisso.SelecionarPorId(compromisso.Id));
    }

    [TestMethod]
    public void SelecionarTodos_RetornaOrdenadosPorDataEHoraDeInicio()
    {
        // Arranjo (CT-CMP-024)
        Builder<Compromisso>
            .CreateNew()
            .With(c => c.DataOcorrencia = new DateTime(2026, 8, 10))
            .With(c => c.HoraInicio = new TimeSpan(14, 0, 0))
            .With(c => c.Contato = null)
            .Persist();

        Builder<Compromisso>
            .CreateNew()
            .With(c => c.DataOcorrencia = new DateTime(2026, 8, 10))
            .With(c => c.HoraInicio = new TimeSpan(9, 0, 0))
            .With(c => c.Contato = null)
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Compromisso> compromissos = repositorioCompromisso.SelecionarTodos();

        // Asserção
        Assert.HasCount(2, compromissos);
        Assert.AreEqual(new TimeSpan(9, 0, 0), compromissos[0].HoraInicio);
        Assert.AreEqual(new TimeSpan(14, 0, 0), compromissos[1].HoraInicio);
    }

    [TestMethod]
    public void Filtrar_PorData_RetornaApenasCompromissosDaqueleDia()
    {
        // Arranjo — apoio às regras de conflito de horário (CT-CMP-014 a CT-CMP-018)
        Builder<Compromisso>
            .CreateNew()
            .With(c => c.DataOcorrencia = new DateTime(2026, 8, 10))
            .With(c => c.Contato = null)
            .Persist();

        Builder<Compromisso>
            .CreateNew()
            .With(c => c.DataOcorrencia = new DateTime(2026, 8, 11))
            .With(c => c.Contato = null)
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Compromisso> compromissos = repositorioCompromisso
            .Filtrar(c => c.DataOcorrencia.Date == new DateTime(2026, 8, 10));

        // Asserção
        Assert.HasCount(1, compromissos);
    }
}
