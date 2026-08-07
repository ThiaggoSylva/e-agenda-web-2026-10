using eAgenda.Infra.Compartilhado.Orm;
using eAgenda.Dominio.Modulos.ModuloCategoria;
using Microsoft.EntityFrameworkCore;

namespace eAgenda.Infra.Modulos.ModuloCategoria;

public sealed class RepositorioCategoriaEmOrm(EAgendaDbContext dbContext) :
    RepositorioBaseEmOrm<Categoria>(dbContext), IRepositorioCategoria
{
    public override Categoria? SelecionarPorId(Guid idSelecionado)
    {
        Categoria? categoria = registros
            .Include(c => c.Despesas)
            .SingleOrDefault(c => c.Id == idSelecionado);

        OrdenarDespesas(categoria);

        return categoria;
    }

    public override List<Categoria> SelecionarTodos()
    {
        List<Categoria> categorias = registros
            .Include(c => c.Despesas)
            .OrderBy(c => c.Titulo)
            .ToList();

        foreach (Categoria categoria in categorias)
            OrdenarDespesas(categoria);

        return categorias;
    }

    public override List<Categoria> Filtrar(Func<Categoria, bool> filtro)
    {
        List<Categoria> categorias = registros
            .Include(c => c.Despesas)
            .OrderBy(c => c.Titulo)
            .Where(filtro)
            .ToList();

        foreach (Categoria categoria in categorias)
            OrdenarDespesas(categoria);

        return categorias;
    }

    private static void OrdenarDespesas(Categoria? categoria)
    {
        if (categoria == null)
            return;

        categoria.Despesas = categoria.Despesas
            .OrderByDescending(d => d.DataOcorrencia)
            .ThenBy(d => d.Descricao)
            .ToList();
    }
}
