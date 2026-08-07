using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloDespesa;

[TestClass]
public sealed class DespesaTests
{
    #region Testes da Validação de Despesa

    [TestMethod]
    public void Validar_ComDadosValidosEUmaCategoria_NaoDeveRetornarErros()
    {
        // Arranjo (CT-DES-001)
        Categoria categoria = new("Alimentação");
        Despesa despesa = new("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [categoria]);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_VinculadaAMultiplasCategorias_NaoDeveRetornarErros()
    {
        // Arranjo (CT-DES-002)
        Categoria alimentacao = new("Alimentação");
        Categoria lazer = new("Lazer");

        Despesa despesa = new("Jantar de negócios", DateTime.Today, 80m, FormaPagamento.Credito, [alimentacao, lazer]);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.IsEmpty(erros);
        Assert.HasCount(2, despesa.Categorias);
    }

    [TestMethod]
    public void Validar_ComCamposObrigatoriosEmBranco_DeveRetornarErros()
    {
        // Arranjo (CT-DES-004)
        Despesa despesa = new(string.Empty, default, 0m, (FormaPagamento)99, []);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.IsNotEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComDescricaoAbaixoDoMinimo_DeveRetornarErro()
    {
        // Arranjo (CT-DES-005)
        Categoria categoria = new("Alimentação");
        Despesa despesa = new(new string('A', 1), DateTime.Today, 30m, FormaPagamento.Debito, [categoria]);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.Contains("O campo \"Descrição\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComDescricaoNoLimiteMaximo_NaoDeveRetornarErroDeDescricao()
    {
        // Arranjo (CT-DES-006)
        Categoria categoria = new("Alimentação");
        Despesa despesa = new(new string('A', 100), DateTime.Today, 30m, FormaPagamento.Debito, [categoria]);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComDescricaoAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo (CT-DES-007)
        Categoria categoria = new("Alimentação");
        Despesa despesa = new(new string('A', 101), DateTime.Today, 30m, FormaPagamento.Debito, [categoria]);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.Contains("O campo \"Descrição\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComValorIgualAZero_DeveRetornarErro()
    {
        // Arranjo (CT-DES-008)
        Categoria categoria = new("Alimentação");
        Despesa despesa = new("Almoço", DateTime.Today, 0m, FormaPagamento.Debito, [categoria]);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.Contains("O campo \"Valor\" deve ser maior que zero.", erros);
    }

    [TestMethod]
    public void Validar_ComValorNegativo_DeveRetornarErro()
    {
        // Arranjo (CT-DES-009)
        Categoria categoria = new("Alimentação");
        Despesa despesa = new("Almoço", DateTime.Today, -10m, FormaPagamento.Debito, [categoria]);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.Contains("O campo \"Valor\" deve ser maior que zero.", erros);
    }

    [TestMethod]
    public void Validar_ComValorDecimalDeDuasCasas_PreservaAPrecisao()
    {
        // Arranjo (CT-DES-010)
        Categoria categoria = new("Alimentação");
        Despesa despesa = new("Almoço", DateTime.Today, 30.75m, FormaPagamento.Debito, [categoria]);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.IsEmpty(erros);
        Assert.AreEqual(30.75m, despesa.Valor);
    }

    [TestMethod]
    public void Validar_SemCategorias_DeveRetornarErro()
    {
        // Arranjo (CT-DES-013)
        Despesa despesa = new("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, []);

        // Ação
        List<string> erros = despesa.Validar();

        // Asserção
        Assert.Contains("Selecione ao menos uma categoria.", erros);
    }

    #endregion

    #region Testes de Atualizar

    [TestMethod]
    public void Atualizar_AlteraValorECategorias()
    {
        // Arranjo (CT-DES-014)
        Categoria alimentacao = new("Alimentação");
        Categoria transporte = new("Transporte");

        Despesa despesa = new("Almoço", DateTime.Today, 30m, FormaPagamento.Debito, [alimentacao]);

        // Ação
        despesa.Atualizar(new Despesa("Almoço", DateTime.Today, 45m, FormaPagamento.Credito, [alimentacao, transporte]));

        // Asserção
        Assert.AreEqual(45m, despesa.Valor);
        Assert.AreEqual(FormaPagamento.Credito, despesa.FormaPagamento);
        Assert.HasCount(2, despesa.Categorias);
    }

    #endregion
}
