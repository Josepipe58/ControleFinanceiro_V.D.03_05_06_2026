using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

/// <summary>
/// Repositório genérico.
/// Cada operação cria e descarta o seu próprio <see cref="Contexto"/>,
/// evitando conexões abertas por tempo indeterminado.
/// </summary>
public abstract class Repositorio<T> where T : class
{
    public ObservableCollection<T> ObterListaDeTodos()
    {
        using Contexto contexto = new();
        return [.. contexto.Set<T>().AsNoTracking()];
    }

    /// <summary>
    /// Consulta compartilhada pelos repositórios concretos: todos os registros
    /// cujo < see cref="EntidadeBase.Data"/> pertence ao ano informado.
    /// </summary>
    protected static ObservableCollection<T> ObterPorAno(int ano)
    {
        using Contexto contexto = new();
        return [.. contexto.Set<T>()
            .AsNoTracking()
            .Where(x => EF.Property<DateTime>(x, nameof(EntidadeBase.Data)).Year == ano)
            .OrderByDescending(x => EF.Property<int>(x, nameof(EntidadeBase.Id)))];
    }

    public void Adicionar(T entity)
    {
        using Contexto contexto = new();
        contexto.Set<T>().Add(entity);
        contexto.SaveChanges();
    }

    public void Editar(T entity)
    {
        using Contexto contexto = new();
        contexto.Entry(entity).State = EntityState.Modified;
        contexto.SaveChanges();
    }

    public void Excluir(T entity)
    {
        using Contexto contexto = new();
        contexto.Set<T>().Remove(entity);
        contexto.SaveChanges();
    }
}
