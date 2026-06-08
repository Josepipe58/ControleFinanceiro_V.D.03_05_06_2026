using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class DespesaRepositorio : Repositorio<Despesa>
{
    public static ObservableCollection<Despesa> ObterDespesaPorAno(int ano)
    {
        try
        {
            using Contexto contexto = new();
            var listaDeDespesas = contexto.TDespesa.Select(x => new Despesa()
            {
                Id = x.Id,
                NomeCategoria = x.NomeCategoria,
                NomeSubcategoria = x.NomeSubcategoria,
                Valor = x.Valor,
                Tipo = x.Tipo,
                Data = x.Data,
            }).Where(x => x.Data.Year == ano).OrderByDescending(x => x.Id).ToList();

            return [.. listaDeDespesas];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterDespesaPorAno";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }
}
