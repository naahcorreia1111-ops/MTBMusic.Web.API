using System.Collections.Generic;
using System.Threading.Tasks;
using MTBMusics.Models;

namespace MTBMusics.Interfaces;

public interface IAlbumCompartilhadoRepository
{
    Task<List<object>> ListarDoUsuario(int idUsuario);
    Task<object?> BuscarDetalhes(int idAlbum);
    Task<AlbumCompartilhado> Criar(AlbumCompartilhado album);
    Task<AlbumCompartilhado?> EntrarPorCodigo(string codigoConvite, int idUsuario);
    Task<bool> AdicionarMusica(int idAlbum, int idMusica, int idUsuario);
    Task<bool> RemoverMusica(int idAlbum, int idMusica);
}
