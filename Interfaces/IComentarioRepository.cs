using System.Collections.Generic;
using System.Threading.Tasks;
using MTBMusics.DTO;
using MTBMusics.Models;

namespace MTBMusics.Interfaces;

public interface IComentarioRepository
{
    Task<List<ComentarioRespostaDTO>> ListarPorMusica(int idMusica);
    Task<Comentario?> BuscarPorId(int id);
    Task Cadastrar(Comentario comentario);
    Task Excluir(int id);
}
