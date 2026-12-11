using System.Collections.Generic;
using System.Threading.Tasks;
using MTBMusics.Models;

namespace MTBMusics.Interfaces;

public interface IMusicaRepository
{
    Task Cadastrar(Musica musica);
    Task Atualizar(int id, Musica musica);
    Task Excluir(int id);
    Task<Musica?> BuscarPorId(int id);
    Task<(List<Musica> musicas, int total)> ListarPaginado(int pagina = 1, int tamanhoPagina = 10, string? busca = null);
    Task<List<Musica>> ListarMaisOuvidas(int quantidade = 5);
    Task<List<object>> ListarMaisOuvidasDoUsuario(int idUsuario, int quantidade = 5);
    Task<int?> RegistrarReproducao(int id, int? idUsuario = null);
}
