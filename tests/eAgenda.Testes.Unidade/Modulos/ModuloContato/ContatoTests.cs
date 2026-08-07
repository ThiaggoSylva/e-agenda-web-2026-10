using eAgenda.Dominio.Modulos.ModuloContato;

namespace eAgenda.Testes.Unidade.Modulos.ModuloContato;

[TestClass]
public sealed class ContatoTests
{
    #region Testes da Validação de Contato

    [TestMethod]
    public void Validar_ComTodosOsCamposPreenchidos_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CON-001)
        Contato contato = new(
            "Ana Souza",
            "ana@email.com",
            "(49) 99999-0001",
            "Analista",
            "Empresa X"
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ApenasComCamposObrigatorios_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CON-002) — Cargo e Empresa são opcionais
        Contato contato = new(
            "Ana Souza",
            "ana@email.com",
            "(49) 99999-0001",
            null,
            null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComCamposObrigatoriosEmBranco_DeveRetornarErros()
    {
        // Arranjo (CT-CON-003)
        Contato contato = new(string.Empty, string.Empty, string.Empty, null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.HasCount(3, erros);
    }

    [TestMethod]
    public void Validar_ComNomeAbaixoDoMinimo_DeveRetornarErro()
    {
        // Arranjo (CT-CON-004)
        Contato contato = new(new string('A', 1), "ana@email.com", "(49) 99999-0001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.Contains("O campo \"Nome\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComNomeNoLimiteMinimo_NaoDeveRetornarErroDeNome()
    {
        // Arranjo (CT-CON-005)
        Contato contato = new(new string('A', 2), "ana@email.com", "(49) 99999-0001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComNomeNoLimiteMaximo_NaoDeveRetornarErroDeNome()
    {
        // Arranjo (CT-CON-006)
        Contato contato = new(new string('A', 100), "ana@email.com", "(49) 99999-0001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComNomeAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo (CT-CON-007)
        Contato contato = new(new string('A', 101), "ana@email.com", "(49) 99999-0001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.Contains("O campo \"Nome\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComEmailEmFormatoInvalido_DeveRetornarErro()
    {
        // Arranjo (CT-CON-008)
        Contato contato = new("Ana Souza", "email-invalido", "(49) 99999-0001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.Contains("O campo \"E-mail\" deve conter um endereço de e-mail válido.", erros);
    }

    [TestMethod]
    public void Validar_ComEmailSemDominio_DeveRetornarErro()
    {
        // Arranjo (CT-CON-009)
        Contato contato = new("Ana Souza", "ana@", "(49) 99999-0001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.Contains("O campo \"E-mail\" deve conter um endereço de e-mail válido.", erros);
    }

    [TestMethod]
    public void Validar_ComTelefoneFixoValido_NaoDeveRetornarErroDeTelefone()
    {
        // Arranjo (CT-CON-011)
        Contato contato = new("Ana Souza", "ana@email.com", "(49) 3333-0001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComTelefoneCelularValido_NaoDeveRetornarErroDeTelefone()
    {
        // Arranjo (CT-CON-012)
        Contato contato = new("Ana Souza", "ana@email.com", "(49) 99999-0001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComTelefoneEmFormatoInvalido_DeveRetornarErro()
    {
        // Arranjo (CT-CON-013)
        Contato contato = new("Ana Souza", "ana@email.com", "49999990001", null, null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.Contains(
            "O campo \"Telefone\" deve estar no formato (XX) XXXX-XXXX ou (XX) XXXXX-XXXX.",
            erros
        );
    }

    [TestMethod]
    public void Validar_ComCargoAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo — variação de limite do campo opcional "Cargo"
        Contato contato = new("Ana Souza", "ana@email.com", "(49) 99999-0001", new string('A', 101), null);

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.Contains("O campo \"Cargo\" deve conter no máximo 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComEmpresaAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo — variação de limite do campo opcional "Empresa"
        Contato contato = new("Ana Souza", "ana@email.com", "(49) 99999-0001", null, new string('A', 101));

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.Contains("O campo \"Empresa\" deve conter no máximo 100 caracteres.", erros);
    }

    #endregion

    #region Testes de Atualizar

    [TestMethod]
    public void Atualizar_DeveSubstituirTodosOsCampos()
    {
        // Arranjo (CT-CON-015)
        Contato contato = new("Ana Souza", "ana@email.com", "(49) 99999-0001", "Analista", "Empresa X");

        Contato contatoAtualizado = new("Bruno Lima", "bruno@email.com", "(49) 98888-0002", "Gerente", "Empresa Y");

        // Ação
        contato.Atualizar(contatoAtualizado);

        // Asserção
        Assert.AreEqual("Bruno Lima", contato.Nome);
        Assert.AreEqual("bruno@email.com", contato.Email);
        Assert.AreEqual("(49) 98888-0002", contato.Telefone);
        Assert.AreEqual("Gerente", contato.Cargo);
        Assert.AreEqual("Empresa Y", contato.Empresa);
    }

    #endregion
}
