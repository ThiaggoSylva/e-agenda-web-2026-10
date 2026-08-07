using FluentResults;
using Moq;
using eAgenda.Aplicacao.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloCategoria;

[TestClass]
public sealed class ServicoCategoriaTests
{
    [TestMethod]
    public void Cadastrar_DadosValidos_CadastraCategoria()
    {
        // Arrange (CT-CAT-001)
        Mock<IRepositorioCategoria> repositorioCategoria = new();
        Mock<IRepositorioDespesa> repositorioDespesa = new();

        repositorioCategoria.Setup(r => r.SelecionarTodos()).Returns([]);

        Categoria? categoriaCadastrada = null;

        repositorioCategoria
            .Setup(r => r.Cadastrar(It.IsAny<Categoria>()))
            .Callback<Categoria>(c => categoriaCadastrada = c);

        ServicoCategoria servico = new(repositorioCategoria.Object, repositorioDespesa.Object);

        // Act
        Result resultado = servico.Cadastrar(new CadastrarCategoriaDto("Alimentação"));

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.IsNotNull(categoriaCadastrada);
        Assert.AreEqual("Alimentação", categoriaCadastrada.Titulo);
        repositorioCategoria.Verify(r => r.Cadastrar(It.IsAny<Categoria>()), Times.Once);
    }

    [TestMethod]
    public void Cadastrar_TituloDuplicado_RetornaFalha()
    {
        // Arrange (CT-CAT-007)
        Mock<IRepositorioCategoria> repositorioCategoria = new();
        Mock<IRepositorioDespesa> repositorioDespesa = new();

        repositorioCategoria.Setup(r => r.SelecionarTodos()).Returns([new Categoria("Alimentação")]);

        ServicoCategoria servico = new(repositorioCategoria.Object, repositorioDespesa.Object);

        // Act
        Result resultado = servico.Cadastrar(new CadastrarCategoriaDto(" alimentação "));

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Titulo", resultado.Errors.Single().Metadata["Campo"]);
        repositorioCategoria.Verify(r => r.Cadastrar(It.IsAny<Categoria>()), Times.Never);
    }

    [TestMethod]
    public void Editar_ParaTituloJaExistente_RetornaFalha()
    {
        // Arrange (CT-CAT-009)
        Categoria alimentacao = new("Alimentação");
        Categoria transporte = new("Transporte");

        Mock<IRepositorioCategoria> repositorioCategoria = new();
        Mock<IRepositorioDespesa> repositorioDespesa = new();

        repositorioCategoria.Setup(r => r.SelecionarTodos()).Returns([alimentacao, transporte]);

        ServicoCategoria servico = new(repositorioCategoria.Object, repositorioDespesa.Object);

        // Act
        Result resultado = servico.Editar(new EditarCategoriaDto(transporte.Id, "Alimentação"));

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioCategoria.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Categoria>()), Times.Never);
    }

    [TestMethod]
    public void SelecionarComDespesas_CategoriaComDuasDespesasVinculadas_RetornaTodasAsDespesas()
    {
        // Arrange (CT-CAT-010)
        Categoria categoria = new("Alimentação");

        Despesa despesa1 = new("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [categoria]);
        Despesa despesa2 = new("Jantar", DateTime.Today, 50m, FormaPagamento.Credito, [categoria]);
        Despesa despesaDeOutraCategoria = new("Transporte", DateTime.Today, 20m, FormaPagamento.AVista, [new Categoria("Transporte")]);

        Mock<IRepositorioCategoria> repositorioCategoria = new();
        Mock<IRepositorioDespesa> repositorioDespesa = new();

        repositorioCategoria.Setup(r => r.SelecionarPorId(categoria.Id)).Returns(categoria);

        repositorioDespesa
            .Setup(r => r.Filtrar(It.IsAny<Func<Despesa, bool>>()))
            .Returns((Func<Despesa, bool> filtro) =>
                new List<Despesa> { despesa1, despesa2, despesaDeOutraCategoria }.Where(filtro).ToList()
            );

        ServicoCategoria servico = new(repositorioCategoria.Object, repositorioDespesa.Object);

        // Act
        Result<DetalhesCategoriaComDespesasDto> resultado = servico.SelecionarComDespesas(categoria.Id);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.HasCount(2, resultado.Value.Despesas);
        Assert.IsTrue(resultado.Value.Despesas.Any(d => d.Descricao == "Almoço"));
        Assert.IsTrue(resultado.Value.Despesas.Any(d => d.Descricao == "Jantar"));
    }

    [TestMethod]
    public void SelecionarComDespesas_CategoriaInexistente_RetornaFalha()
    {
        // Arrange
        Mock<IRepositorioCategoria> repositorioCategoria = new();
        Mock<IRepositorioDespesa> repositorioDespesa = new();

        repositorioCategoria.Setup(r => r.SelecionarPorId(It.IsAny<Guid>())).Returns((Categoria?)null);

        ServicoCategoria servico = new(repositorioCategoria.Object, repositorioDespesa.Object);

        // Act
        Result<DetalhesCategoriaComDespesasDto> resultado = servico.SelecionarComDespesas(Guid.CreateVersion7());

        // Assert
        Assert.IsTrue(resultado.IsFailed);
    }

    [TestMethod]
    public void Excluir_SemDespesasVinculadas_ExcluiComSucesso()
    {
        // Arrange (CT-CAT-012)
        Categoria categoria = new("Alimentação");

        Mock<IRepositorioCategoria> repositorioCategoria = new();
        Mock<IRepositorioDespesa> repositorioDespesa = new();

        repositorioCategoria.Setup(r => r.SelecionarPorId(categoria.Id)).Returns(categoria);
        repositorioDespesa.Setup(r => r.SelecionarTodos()).Returns([]);

        ServicoCategoria servico = new(repositorioCategoria.Object, repositorioDespesa.Object);

        // Act
        Result resultado = servico.Excluir(categoria.Id);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioCategoria.Verify(r => r.Excluir(categoria.Id), Times.Once);
    }

    [TestMethod]
    public void Excluir_VinculadaADespesas_RetornaFalha()
    {
        // Arrange (CT-CAT-013)
        Categoria categoria = new("Alimentação");
        Despesa despesa = new("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [categoria]);

        Mock<IRepositorioCategoria> repositorioCategoria = new();
        Mock<IRepositorioDespesa> repositorioDespesa = new();

        repositorioCategoria.Setup(r => r.SelecionarPorId(categoria.Id)).Returns(categoria);
        repositorioDespesa.Setup(r => r.SelecionarTodos()).Returns([despesa]);

        ServicoCategoria servico = new(repositorioCategoria.Object, repositorioDespesa.Object);

        // Act
        Result resultado = servico.Excluir(categoria.Id);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.Contains("possui despesas vinculadas", resultado.Errors.Single().Message);
        repositorioCategoria.Verify(r => r.Excluir(It.IsAny<Guid>()), Times.Never);
    }
}
