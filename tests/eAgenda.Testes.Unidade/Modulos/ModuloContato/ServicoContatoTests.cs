using FluentResults;
using Moq;
using eAgenda.Aplicacao.Modulos.ModuloContato;
using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;

namespace eAgenda.Testes.Unidade.Modulos.ModuloContato;

[TestClass]
public sealed class ServicoContatoTests
{
    [TestMethod]
    public void Cadastrar_DadosValidos_CadastraContato()
    {
        // Arrange (CT-CON-001)
        Mock<IRepositorioContato> repositorioContato = new();
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();

        repositorioContato.Setup(r => r.SelecionarTodos()).Returns([]);

        Contato? contatoCadastrado = null;

        repositorioContato
            .Setup(r => r.Cadastrar(It.IsAny<Contato>()))
            .Callback<Contato>(c => contatoCadastrado = c);

        ServicoContato servico = new(repositorioContato.Object, repositorioCompromisso.Object);

        // Act
        Result resultado = servico.Cadastrar(
            new CadastrarContatoDto("Ana Souza", "ana@email.com", "(49) 99999-0001", "Analista", "Empresa X")
        );

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.IsNotNull(contatoCadastrado);
        Assert.AreEqual("Ana Souza", contatoCadastrado.Nome);
        repositorioContato.Verify(r => r.Cadastrar(It.IsAny<Contato>()), Times.Once);
    }

    [TestMethod]
    public void Cadastrar_EmailDuplicado_RetornaFalha()
    {
        // Arrange (CT-CON-010)
        Mock<IRepositorioContato> repositorioContato = new();
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();

        repositorioContato.Setup(r => r.SelecionarTodos()).Returns([
            new Contato("Ana Souza", "ana@email.com", "(49) 99999-0001", null, null)
        ]);

        ServicoContato servico = new(repositorioContato.Object, repositorioCompromisso.Object);

        // Act
        Result resultado = servico.Cadastrar(
            new CadastrarContatoDto("Outra Ana", "ANA@EMAIL.COM", "(49) 98888-0002", null, null)
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Email", resultado.Errors.Single().Metadata["Campo"]);
        repositorioContato.Verify(r => r.Cadastrar(It.IsAny<Contato>()), Times.Never);
    }

    [TestMethod]
    public void Cadastrar_TelefoneDuplicado_RetornaFalha()
    {
        // Arrange (CT-CON-014)
        Mock<IRepositorioContato> repositorioContato = new();
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();

        repositorioContato.Setup(r => r.SelecionarTodos()).Returns([
            new Contato("Ana Souza", "ana@email.com", "(49) 99999-0001", null, null)
        ]);

        ServicoContato servico = new(repositorioContato.Object, repositorioCompromisso.Object);

        // Act
        Result resultado = servico.Cadastrar(
            new CadastrarContatoDto("Outra Pessoa", "outra@email.com", "(49) 99999-0001", null, null)
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Telefone", resultado.Errors.Single().Metadata["Campo"]);
        repositorioContato.Verify(r => r.Cadastrar(It.IsAny<Contato>()), Times.Never);
    }

    [TestMethod]
    public void Editar_ParaEmailJaUtilizadoPorOutroContato_RetornaFalha()
    {
        // Arrange (CT-CON-016)
        Contato ana = new("Ana Souza", "ana@email.com", "(49) 99999-0001", null, null);
        Contato bruno = new("Bruno Lima", "bruno@email.com", "(49) 98888-0002", null, null);

        Mock<IRepositorioContato> repositorioContato = new();
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();

        repositorioContato.Setup(r => r.SelecionarTodos()).Returns([ana, bruno]);

        ServicoContato servico = new(repositorioContato.Object, repositorioCompromisso.Object);

        // Act
        Result resultado = servico.Editar(
            new EditarContatoDto(bruno.Id, "Bruno Lima", "ana@email.com", "(49) 98888-0002", null, null)
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Email", resultado.Errors.Single().Metadata["Campo"]);
        repositorioContato.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Contato>()), Times.Never);
    }

    [TestMethod]
    public void Editar_MantendoOProprioEmailETelefone_NaoDeveAcusarConflito()
    {
        // Arrange (CT-CON-017)
        Contato ana = new("Ana Souza", "ana@email.com", "(49) 99999-0001", null, null);

        Mock<IRepositorioContato> repositorioContato = new();
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();

        repositorioContato.Setup(r => r.SelecionarTodos()).Returns([ana]);
        repositorioContato.Setup(r => r.Editar(ana.Id, It.IsAny<Contato>())).Returns(true);

        ServicoContato servico = new(repositorioContato.Object, repositorioCompromisso.Object);

        // Act
        Result resultado = servico.Editar(
            new EditarContatoDto(ana.Id, "Ana Souza", "ana@email.com", "(49) 99999-0001", "Analista", null)
        );

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioContato.Verify(r => r.Editar(ana.Id, It.IsAny<Contato>()), Times.Once);
    }

    [TestMethod]
    public void Excluir_ContatoSemCompromissosVinculados_ExcluiComSucesso()
    {
        // Arrange (CT-CON-020)
        Contato ana = new("Ana Souza", "ana@email.com", "(49) 99999-0001", null, null);

        Mock<IRepositorioContato> repositorioContato = new();
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();

        repositorioContato.Setup(r => r.SelecionarPorId(ana.Id)).Returns(ana);
        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([]);

        ServicoContato servico = new(repositorioContato.Object, repositorioCompromisso.Object);

        // Act
        Result resultado = servico.Excluir(ana.Id);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioContato.Verify(r => r.Excluir(ana.Id), Times.Once);
    }

    [TestMethod]
    public void Excluir_ContatoComCompromissosVinculados_RetornaFalha()
    {
        // Arrange (CT-CON-021)
        Contato ana = new("Ana Souza", "ana@email.com", "(49) 99999-0001", null, null);

        Compromisso compromisso = new(
            "Reunião",
            DateTime.Today,
            new TimeSpan(9, 0, 0),
            new TimeSpan(10, 0, 0),
            TipoCompromisso.Presencial,
            "Sala 1",
            null,
            ana
        );

        Mock<IRepositorioContato> repositorioContato = new();
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();

        repositorioContato.Setup(r => r.SelecionarPorId(ana.Id)).Returns(ana);
        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([compromisso]);

        ServicoContato servico = new(repositorioContato.Object, repositorioCompromisso.Object);

        // Act
        Result resultado = servico.Excluir(ana.Id);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.Contains("possui compromissos vinculados", resultado.Errors.Single().Message);
        repositorioContato.Verify(r => r.Excluir(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void SelecionarPorId_ContatoInexistente_RetornaFalha()
    {
        // Arrange (CT-CON-018, caminho negativo)
        Mock<IRepositorioContato> repositorioContato = new();
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();

        repositorioContato.Setup(r => r.SelecionarPorId(It.IsAny<Guid>())).Returns((Contato?)null);

        ServicoContato servico = new(repositorioContato.Object, repositorioCompromisso.Object);

        // Act
        Result<DetalhesContatoDto> resultado = servico.SelecionarPorId(Guid.CreateVersion7());

        // Assert
        Assert.IsTrue(resultado.IsFailed);
    }
}
