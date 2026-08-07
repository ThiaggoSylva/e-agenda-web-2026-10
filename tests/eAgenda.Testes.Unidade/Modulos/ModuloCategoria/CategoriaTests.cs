using eAgenda.Dominio.Modulos.ModuloCategoria;

namespace eAgenda.Testes.Unidade.Modulos.ModuloCategoria;

[TestClass]
public sealed class CategoriaTests
{
    #region Testes da Validação de Categoria

    [TestMethod]
    public void Validar_ComDadosValidos_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CAT-001)
        Categoria categoria = new("Alimentação");

        // Ação
        List<string> erros = categoria.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_SemTitulo_DeveRetornarErro()
    {
        // Arranjo (CT-CAT-002)
        Categoria categoria = new(string.Empty);

        // Ação
        List<string> erros = categoria.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_ComTituloAbaixoDoMinimo_DeveRetornarErro()
    {
        // Arranjo (CT-CAT-003)
        Categoria categoria = new(new string('A', 1));

        // Ação
        List<string> erros = categoria.Validar();

        // Asserção
        Assert.HasCount(1, erros);
    }

    [TestMethod]
    public void Validar_ComTituloNoLimiteMinimo_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CAT-004)
        Categoria categoria = new(new string('A', 2));

        // Ação
        List<string> erros = categoria.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComTituloNoLimiteMaximo_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CAT-005)
        Categoria categoria = new(new string('A', 100));

        // Ação
        List<string> erros = categoria.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComTituloAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo (CT-CAT-006)
        Categoria categoria = new(new string('A', 101));

        // Ação
        List<string> erros = categoria.Validar();

        // Asserção
        Assert.HasCount(1, erros);
    }

    #endregion

    #region Testes de Atualizar

    [TestMethod]
    public void Atualizar_DeveSubstituirOTitulo()
    {
        // Arranjo (CT-CAT-008)
        Categoria categoria = new("Alimentação");

        // Ação
        categoria.Atualizar(new Categoria("Transporte"));

        // Asserção
        Assert.AreEqual("Transporte", categoria.Titulo);
    }

    #endregion
}
