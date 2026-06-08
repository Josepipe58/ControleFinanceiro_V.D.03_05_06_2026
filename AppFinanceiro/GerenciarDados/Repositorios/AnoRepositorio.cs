using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class AnoRepositorio : Repositorio<Ano>
{
    public static ObservableCollection<Ano> ObterListaDeAnos()
    {

        try
        {
            DateTime dataAtual = DateTime.Now;
            string anoAtual = dataAtual.Year.ToString();
            using Contexto contexto = new();
            ObservableCollection<Ano> listaDeAnos = new(contexto.TAno.Select(x => new Ano()
            {
                Id = x.Id,
                AnoDoCadastro = x.AnoDoCadastro,
            }).OrderBy(x => x.AnoDoCadastro).ToList());
            listaDeAnos.Insert(0, new Ano() { Id = 0, AnoDoCadastro = anoAtual });
            return listaDeAnos;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterListaDeAnos";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }
}
