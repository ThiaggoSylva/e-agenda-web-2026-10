using FluentResults;
using Moq;
using eAgenda.Aplicacao.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;

namespace eAgenda.Testes.Unidade.Modulos.ModuloCompromisso;

[TestClass]
public sealed class ServicoCompromissoTests
{
    private static readonly DateTime DataBase = new(2026, 8, 10);

    [TestMethod]
    public void Cadastrar_ComSobreposicaoParcialDeHorario_RetornaFalha()
    {
        // Arrange (CT-CMP-014) — existente 09:00-10:00, novo 09:30-10:30
        Compromisso existente = NovoCompromisso(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0));

        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([existente]);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act
        Result resultado = servico.Cadastrar(NovoDto(new TimeSpan(9, 30, 0), new TimeSpan(10, 30, 0)));

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.Contains("intervalo de horário", resultado.Errors.Single().Message.ToLowerInvariant());
        repositorioCompromisso.Verify(r => r.Cadastrar(It.IsAny<Compromisso>()), Times.Never);
    }

    [TestMethod]
    public void Cadastrar_TotalmenteContidoEmOutroExistente_RetornaFalha()
    {
        // Arrange (CT-CMP-015) — existente 09:00-12:00, novo 09:30-10:00
        Compromisso existente = NovoCompromisso(new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0));

        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([existente]);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act
        Result resultado = servico.Cadastrar(NovoDto(new TimeSpan(9, 30, 0), new TimeSpan(10, 0, 0)));

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioCompromisso.Verify(r => r.Cadastrar(It.IsAny<Compromisso>()), Times.Never);
    }

    [TestMethod]
    public void Cadastrar_QueEnglobaOutroExistente_RetornaFalha()
    {
        // Arrange (CT-CMP-016) — existente 10:00-11:00, novo 09:00-12:00
        Compromisso existente = NovoCompromisso(new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0));

        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([existente]);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act
        Result resultado = servico.Cadastrar(NovoDto(new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0)));

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioCompromisso.Verify(r => r.Cadastrar(It.IsAny<Compromisso>()), Times.Never);
    }

    [TestMethod]
    public void Cadastrar_ImediatamenteAposOutro_CadastraComSucesso()
    {
        // Arrange (CT-CMP-017) — existente 09:00-10:00, novo 10:00-11:00 (sem sobreposição)
        Compromisso existente = NovoCompromisso(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0));

        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([existente]);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act
        Result resultado = servico.Cadastrar(NovoDto(new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0)));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioCompromisso.Verify(r => r.Cadastrar(It.IsAny<Compromisso>()), Times.Once);
    }

    [TestMethod]
    public void Cadastrar_MesmoHorarioEmDataDiferente_CadastraComSucesso()
    {
        // Arrange (CT-CMP-018) — mesmo horário 09:00-10:00, data diferente
        Compromisso existente = NovoCompromisso(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0), DataBase);

        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([existente]);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act
        Result resultado = servico.Cadastrar(
            NovoDto(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0), DataBase.AddDays(1))
        );

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioCompromisso.Verify(r => r.Cadastrar(It.IsAny<Compromisso>()), Times.Once);
    }

    [TestMethod]
    public void Editar_GerandoConflitoComOutroExistente_RetornaFalha()
    {
        // Arrange (CT-CMP-020)
        Compromisso primeiro = NovoCompromisso(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0));
        Compromisso segundo = NovoCompromisso(new TimeSpan(11, 0, 0), new TimeSpan(12, 0, 0));

        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([primeiro, segundo]);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act — tenta mover o segundo para o horário do primeiro
        Result resultado = servico.Editar(
            new EditarCompromissoDto(
                segundo.Id, "Reunião", DataBase, new TimeSpan(9, 30, 0), new TimeSpan(10, 30, 0),
                TipoCompromisso.Presencial, "Sala 1", null, null
            )
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioCompromisso.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Compromisso>()), Times.Never);
    }

    [TestMethod]
    public void Editar_MantendoOProprioHorario_NaoDeveAcusarConflito()
    {
        // Arrange (CT-CMP-021)
        Compromisso compromisso = NovoCompromisso(new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0));

        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([compromisso]);
        repositorioCompromisso.Setup(r => r.Editar(compromisso.Id, It.IsAny<Compromisso>())).Returns(true);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act
        Result resultado = servico.Editar(
            new EditarCompromissoDto(
                compromisso.Id, "Reunião atualizada", DataBase, new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0),
                TipoCompromisso.Presencial, "Sala 1", null, null
            )
        );

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioCompromisso.Verify(r => r.Editar(compromisso.Id, It.IsAny<Compromisso>()), Times.Once);
    }

    [TestMethod]
    public void Cadastrar_ComContatoInvalido_RetornaFalha()
    {
        // Arrange — variação do vínculo com contato (Casos de Uso)
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        Guid contatoInexistente = Guid.CreateVersion7();

        repositorioCompromisso.Setup(r => r.SelecionarTodos()).Returns([]);
        repositorioContato.Setup(r => r.SelecionarPorId(contatoInexistente)).Returns((Contato?)null);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act
        Result resultado = servico.Cadastrar(
            new CadastrarCompromissoDto(
                "Reunião", DataBase, new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0),
                TipoCompromisso.Presencial, "Sala 1", null, contatoInexistente
            )
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioCompromisso.Verify(r => r.Cadastrar(It.IsAny<Compromisso>()), Times.Never);
    }

    [TestMethod]
    public void Excluir_CompromissoInexistente_RetornaFalha()
    {
        // Arrange
        Mock<IRepositorioCompromisso> repositorioCompromisso = new();
        Mock<IRepositorioContato> repositorioContato = new();

        repositorioCompromisso.Setup(r => r.SelecionarPorId(It.IsAny<Guid>())).Returns((Compromisso?)null);

        ServicoCompromisso servico = new(repositorioCompromisso.Object, repositorioContato.Object);

        // Act
        Result resultado = servico.Excluir(Guid.CreateVersion7());

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioCompromisso.Verify(r => r.Excluir(It.IsAny<Guid>()), Times.Never);
    }

    private static Compromisso NovoCompromisso(TimeSpan inicio, TimeSpan termino, DateTime? data = null)
    {
        return new Compromisso(
            "Reunião", data ?? DataBase, inicio, termino, TipoCompromisso.Presencial, "Sala 1", null, null
        );
    }

    private static CadastrarCompromissoDto NovoDto(TimeSpan inicio, TimeSpan termino, DateTime? data = null)
    {
        return new CadastrarCompromissoDto(
            "Reunião", data ?? DataBase, inicio, termino, TipoCompromisso.Presencial, "Sala 1", null, null
        );
    }
}
