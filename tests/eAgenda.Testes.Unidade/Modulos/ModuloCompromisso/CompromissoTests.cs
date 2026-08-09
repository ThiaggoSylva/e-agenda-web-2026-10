using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;

namespace eAgenda.Testes.Unidade.Modulos.ModuloCompromisso;

[TestClass]
public sealed class CompromissoTests
{
    #region Testes da Validação de Compromisso

    [TestMethod]
    public void Validar_PresencialComDadosValidos_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CMP-001)
        Compromisso compromisso = new(
            "Reunião de projeto",
            new DateTime(2026, 8, 10),
            new TimeSpan(9, 0, 0),
            new TimeSpan(10, 0, 0),
            TipoCompromisso.Presencial,
            "Sala 1",
            null,
            null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_RemotoComDadosValidos_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CMP-002)
        Compromisso compromisso = new(
            "Reunião remota",
            new DateTime(2026, 8, 10),
            new TimeSpan(9, 0, 0),
            new TimeSpan(10, 0, 0),
            TipoCompromisso.Remoto,
            null,
            "https://meet.example.com/sala",
            null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_SemContato_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CMP-003) — contato é opcional
        Compromisso compromisso = new(
            "Reunião",
            new DateTime(2026, 8, 10),
            new TimeSpan(9, 0, 0),
            new TimeSpan(10, 0, 0),
            TipoCompromisso.Presencial,
            "Sala 1",
            null,
            null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_VinculadoAUmContato_NaoDeveRetornarErros()
    {
        // Arranjo (CT-CMP-004)
        Contato contato = new("Ana Souza", "ana@email.com", "(49) 99999-0001", null, null);

        Compromisso compromisso = new(
            "Reunião",
            new DateTime(2026, 8, 10),
            new TimeSpan(9, 0, 0),
            new TimeSpan(10, 0, 0),
            TipoCompromisso.Presencial,
            "Sala 1",
            null,
            contato
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.IsEmpty(erros);
        Assert.AreSame(contato, compromisso.Contato);
    }

    [TestMethod]
    public void Validar_ComCamposObrigatoriosEmBranco_DeveRetornarErros()
    {
        // Arranjo (CT-CMP-005)
        Compromisso compromisso = new(
            string.Empty,
            default,
            default,
            default,
            (TipoCompromisso)99,
            null,
            null,
            null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.IsNotEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComAssuntoAbaixoDoMinimo_DeveRetornarErro()
    {
        // Arranjo (CT-CMP-006)
        Compromisso compromisso = CriarCompromissoValido(assunto: new string('A', 1));

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.Contains("O campo \"Assunto\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_ComAssuntoNoLimiteMaximo_NaoDeveRetornarErroDeAssunto()
    {
        // Arranjo (CT-CMP-007)
        Compromisso compromisso = CriarCompromissoValido(assunto: new string('A', 100));

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComAssuntoAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo (CT-CMP-008)
        Compromisso compromisso = CriarCompromissoValido(assunto: new string('A', 101));

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.Contains("O campo \"Assunto\" deve conter entre 2 e 100 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_PresencialSemLocal_DeveRetornarErro()
    {
        // Arranjo (CT-CMP-009)
        Compromisso compromisso = CriarCompromissoValido(tipo: TipoCompromisso.Presencial, local: null);

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.Contains("O campo \"Local\" deve ser preenchido para compromissos presenciais.", erros);
    }

    [TestMethod]
    public void Validar_RemotoSemLink_DeveRetornarErro()
    {
        // Arranjo (CT-CMP-010)
        Compromisso compromisso = CriarCompromissoValido(tipo: TipoCompromisso.Remoto, local: null, link: null);

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.Contains("O campo \"Link\" deve ser preenchido para compromissos remotos.", erros);
    }

    [TestMethod]
    public void Validar_RemotoComLinkAcimaDoMaximo_DeveRetornarErro()
    {
        // Arranjo — variação de tamanho do link (limite de 500 caracteres)
        Compromisso compromisso = CriarCompromissoValido(
            tipo: TipoCompromisso.Remoto,
            local: null,
            link: new string('a', 501)
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.Contains("O campo \"Link\" deve conter no máximo 500 caracteres.", erros);
    }

    [TestMethod]
    public void Validar_RemotoComLinkEmFormatoInvalido_DeveRetornarErro()
    {
        // Arranjo (CT-CMP-011)
        Compromisso compromisso = CriarCompromissoValido(
            tipo: TipoCompromisso.Remoto,
            local: null,
            link: "link-da-reuniao"
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.Contains("O campo \"Link\" deve conter uma URL válida (ex.: https://exemplo.com).", erros);
    }

    [TestMethod]
    public void Validar_RemotoComLinkValido_NaoDeveRetornarErroDeFormato()
    {
        // Arranjo — contraprova de CT-CMP-011
        Compromisso compromisso = CriarCompromissoValido(
            tipo: TipoCompromisso.Remoto,
            local: null,
            link: "https://meet.example.com/sala-123"
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.IsEmpty(erros);
    }

    [TestMethod]
    public void Validar_ComHoraDeTerminoAnteriorAInicio_DeveRetornarErro()
    {
        // Arranjo (CT-CMP-012)
        Compromisso compromisso = CriarCompromissoValido(
            horaInicio: new TimeSpan(10, 0, 0),
            horaTermino: new TimeSpan(9, 0, 0)
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.Contains("A hora de término deve ser posterior à hora de início.", erros);
    }

    [TestMethod]
    public void Validar_ComHoraDeTerminoIgualAInicio_DeveRetornarErro()
    {
        // Arranjo (CT-CMP-013)
        Compromisso compromisso = CriarCompromissoValido(
            horaInicio: new TimeSpan(9, 0, 0),
            horaTermino: new TimeSpan(9, 0, 0)
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.Contains("A hora de término deve ser posterior à hora de início.", erros);
    }

    #endregion

    #region Testes de Atualizar

    [TestMethod]
    public void Atualizar_DeveSubstituirTodosOsCampos()
    {
        // Arranjo (CT-CMP-019)
        Compromisso compromisso = CriarCompromissoValido();

        Compromisso compromissoAtualizado = new(
            "Novo assunto",
            new DateTime(2026, 9, 1),
            new TimeSpan(14, 0, 0),
            new TimeSpan(15, 0, 0),
            TipoCompromisso.Remoto,
            null,
            "https://meet.example.com/nova-sala",
            null
        );

        // Ação
        compromisso.Atualizar(compromissoAtualizado);

        // Asserção
        Assert.AreEqual("Novo assunto", compromisso.Assunto);
        Assert.AreEqual(TipoCompromisso.Remoto, compromisso.Tipo);
        Assert.IsNull(compromisso.Local);
        Assert.AreEqual("https://meet.example.com/nova-sala", compromisso.Link);
    }

    [TestMethod]
    public void Atualizar_AlteraDePresencialParaRemoto_LimpaLocalEExigeLink()
    {
        // Arranjo (CT-CMP-022)
        Compromisso compromisso = CriarCompromissoValido(tipo: TipoCompromisso.Presencial, local: "Sala 1", link: null);

        Compromisso compromissoAtualizado = new(
            compromisso.Assunto,
            compromisso.DataOcorrencia,
            compromisso.HoraInicio,
            compromisso.HoraTermino,
            TipoCompromisso.Remoto,
            null,
            "https://meet.example.com/sala",
            null
        );

        // Ação
        compromisso.Atualizar(compromissoAtualizado);
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(TipoCompromisso.Remoto, compromisso.Tipo);
        Assert.IsNull(compromisso.Local);
        Assert.AreEqual("https://meet.example.com/sala", compromisso.Link);
        Assert.IsEmpty(erros);
    }


    #endregion

    private static Compromisso CriarCompromissoValido(
        string assunto = "Reunião de projeto",
        DateTime? dataOcorrencia = null,
        TimeSpan? horaInicio = null,
        TimeSpan? horaTermino = null,
        TipoCompromisso tipo = TipoCompromisso.Presencial,
        string? local = "Sala 1",
        string? link = null
    )
    {
        return new Compromisso(
            assunto,
            dataOcorrencia ?? new DateTime(2026, 8, 10),
            horaInicio ?? new TimeSpan(9, 0, 0),
            horaTermino ?? new TimeSpan(10, 0, 0),
            tipo,
            local,
            link,
            null
        );
    }
}
