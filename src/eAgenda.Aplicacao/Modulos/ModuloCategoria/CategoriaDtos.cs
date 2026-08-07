namespace eAgenda.Aplicacao.Modulos.ModuloCategoria;

public record ListarCategoriasDto(
    Guid Id,
    string Titulo
);

public record CadastrarCategoriaDto(string Titulo);

public record EditarCategoriaDto(
    Guid Id,
    string Titulo
);

public record DetalhesCategoriaDto(
    Guid Id,
    string Titulo
);

public record DespesaResumoDto(
    Guid Id,
    string Descricao,
    DateTime DataOcorrencia,
    decimal Valor
);

public record DetalhesCategoriaComDespesasDto(
    Guid Id,
    string Titulo,
    List<DespesaResumoDto> Despesas
);
