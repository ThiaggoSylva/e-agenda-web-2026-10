using FluentResults;
using Moq;
using eAgenda.Aplicacao.Modulos.ModuloDespesa;
using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloDespesa;

[TestClass]
public sealed class ServicoDespesaTests
{
    [TestMethod]
    public void Cadastrar_DadosValidosComUmaCategoria_CadastraDespesa()
    {
        // Arrange (CT-DES-001)
        Categoria categoria = new("Alimentação");

        Mock<IRepositorioDespesa> repositorioDespesa = new();
        Mock<IRepositorioCategoria> repositorioCategoria = new();

        repositorioCategoria.Setup(r => r.SelecionarTodos()).Returns([categoria]);

        Despesa? despesaCadastrada = null;

        repositorioDespesa
            .Setup(r => r.Cadastrar(It.IsAny<Despesa>()))
            .Callback<Despesa>(d => despesaCadastrada = d);

        ServicoDespesa servico = new(repositorioDespesa.Object, repositorioCategoria.Object);

        // Act
        Result resultado = servico.Cadastrar(
            new CadastrarDespesaDto("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [categoria.Id])
        );

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.IsNotNull(despesaCadastrada);
        Assert.HasCount(1, despesaCadastrada.Categorias);
        repositorioDespesa.Verify(r => r.Cadastrar(It.IsAny<Despesa>()), Times.Once);
    }

    [TestMethod]
    public void Cadastrar_SemInformarDataDeOcorrencia_AssumeDataDeCadastro()
    {
        // Arrange (CT-DES-003)
        Categoria categoria = new("Alimentação");

        Mock<IRepositorioDespesa> repositorioDespesa = new();
        Mock<IRepositorioCategoria> repositorioCategoria = new();

        repositorioCategoria.Setup(r => r.SelecionarTodos()).Returns([categoria]);

        Despesa? despesaCadastrada = null;

        repositorioDespesa
            .Setup(r => r.Cadastrar(It.IsAny<Despesa>()))
            .Callback<Despesa>(d => despesaCadastrada = d);

        ServicoDespesa servico = new(repositorioDespesa.Object, repositorioCategoria.Object);

        // Act
        Result resultado = servico.Cadastrar(
            new CadastrarDespesaDto("Almoço", null, 30m, FormaPagamento.Debito, [categoria.Id])
        );

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.IsNotNull(despesaCadastrada);
        Assert.AreEqual(DateTime.Today, despesaCadastrada.DataOcorrencia);
    }

    [TestMethod]
    public void Cadastrar_ComFormaDePagamentoForaDaListaPermitida_RetornaFalha()
    {
        // Arrange (CT-DES-012)
        Categoria categoria = new("Alimentação");

        Mock<IRepositorioDespesa> repositorioDespesa = new();
        Mock<IRepositorioCategoria> repositorioCategoria = new();

        repositorioCategoria.Setup(r => r.SelecionarTodos()).Returns([categoria]);

        ServicoDespesa servico = new(repositorioDespesa.Object, repositorioCategoria.Object);

        // Act
        Result resultado = servico.Cadastrar(
            new CadastrarDespesaDto("Almoço", DateTime.Today, 30m, (FormaPagamento)99, [categoria.Id])
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioDespesa.Verify(r => r.Cadastrar(It.IsAny<Despesa>()), Times.Never);
    }

    [TestMethod]
    public void Cadastrar_SemSelecionarNenhumaCategoria_RetornaFalha()
    {
        // Arrange (CT-DES-013)
        Mock<IRepositorioDespesa> repositorioDespesa = new();
        Mock<IRepositorioCategoria> repositorioCategoria = new();

        ServicoDespesa servico = new(repositorioDespesa.Object, repositorioCategoria.Object);

        // Act
        Result resultado = servico.Cadastrar(
            new CadastrarDespesaDto("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [])
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("CategoriaIds", resultado.Errors.Single().Metadata["Campo"]);
        repositorioDespesa.Verify(r => r.Cadastrar(It.IsAny<Despesa>()), Times.Never);
    }

    [TestMethod]
    public void Editar_AlterandoValorECategorias_AtualizaVinculos()
    {
        // Arrange (CT-DES-014)
        Categoria alimentacao = new("Alimentação");
        Categoria transporte = new("Transporte");

        Despesa despesa = new("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [alimentacao]);

        Mock<IRepositorioDespesa> repositorioDespesa = new();
        Mock<IRepositorioCategoria> repositorioCategoria = new();

        repositorioCategoria.Setup(r => r.SelecionarTodos()).Returns([alimentacao, transporte]);
        repositorioDespesa.Setup(r => r.Editar(despesa.Id, It.IsAny<Despesa>())).Returns(true);

        ServicoDespesa servico = new(repositorioDespesa.Object, repositorioCategoria.Object);

        // Act
        Result resultado = servico.Editar(
            new EditarDespesaDto(despesa.Id, "Almoço", DateTime.Today, 45m, FormaPagamento.Credito, [alimentacao.Id, transporte.Id])
        );

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioDespesa.Verify(r => r.Editar(despesa.Id, It.IsAny<Despesa>()), Times.Once);
    }

    [TestMethod]
    public void Editar_RemovendoTodasAsCategorias_RetornaFalha()
    {
        // Arrange (CT-DES-015)
        Despesa despesa = new("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [new Categoria("Alimentação")]);

        Mock<IRepositorioDespesa> repositorioDespesa = new();
        Mock<IRepositorioCategoria> repositorioCategoria = new();

        ServicoDespesa servico = new(repositorioDespesa.Object, repositorioCategoria.Object);

        // Act
        Result resultado = servico.Editar(
            new EditarDespesaDto(despesa.Id, "Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [])
        );

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioDespesa.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Despesa>()), Times.Never);
    }

    [TestMethod]
    public void Excluir_DespesaExistente_ExcluiComSucesso()
    {
        // Arrange (CT-DES-018)
        Despesa despesa = new("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [new Categoria("Alimentação")]);

        Mock<IRepositorioDespesa> repositorioDespesa = new();
        Mock<IRepositorioCategoria> repositorioCategoria = new();

        repositorioDespesa.Setup(r => r.SelecionarPorId(despesa.Id)).Returns(despesa);

        ServicoDespesa servico = new(repositorioDespesa.Object, repositorioCategoria.Object);

        // Act
        Result resultado = servico.Excluir(despesa.Id);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioDespesa.Verify(r => r.Excluir(despesa.Id), Times.Once);
    }
}
