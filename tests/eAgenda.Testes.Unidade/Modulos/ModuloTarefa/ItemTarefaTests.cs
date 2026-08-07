using eAgenda.Dominio.Modulos.ModuloTarefa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloTarefa;

[TestClass]
public sealed class ItemTarefaTests
{
    #region Testes da Validação de ItemTarefa

    [TestMethod]
    public void Validar_ComDadosValidos_NaoDeveRetornarErros()
    {
        // Arranjo (CT-ITT-001)
        ItemTarefa item = new("Ler capítulo 1");

        // Ação
        List<string> erros = item.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_SemTitulo_DeveRetornarErro()
    {
        // Arranjo (CT-ITT-002)
        ItemTarefa item = new(string.Empty);

        // Ação
        List<string> erros = item.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_ComTituloAbaixoDoMinimo_DeveRetornarErro()
    {
        // Arranjo (CT-ITT-003)
        ItemTarefa item = new(new string('A', 1));

        // Ação
        List<string> erros = item.Validar();

        // Asserção
        Assert.Contains("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComTituloAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo (CT-ITT-004)
        ItemTarefa item = new(new string('A', 101));

        // Ação
        List<string> erros = item.Validar();

        // Asserção
        Assert.Contains("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros);
    }

    #endregion

    #region Testes de Atualizar

    [TestMethod]
    public void Atualizar_DeveSubstituirTituloEConclusao()
    {
        // Arranjo (CT-ITT-011)
        ItemTarefa item = new("Ler capítulo 1");

        // Ação
        item.Atualizar(new ItemTarefa("Ler capítulo 1 e 2") { Concluido = true });

        // Asserção
        Assert.AreEqual("Ler capítulo 1 e 2", item.Titulo);
        Assert.IsTrue(item.Concluido);
    }

    #endregion
}
