using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MTBMusics.Context;
using MTBMusics.DTO;
using MTBMusics.Interfaces;
using MTBMusics.Models;

namespace MTBMusics.Repositories;

public class ComentarioRepository : IComentarioRepository
{
    private readonly MTBMusicsContext _context;

    public ComentarioRepository(MTBMusicsContext context)
    {
        _context = context;
    }

    public async Task<Comentario?> BuscarPorId(int id)
    {
        return await _context.Comentario.AsNoTracking().FirstOrDefaultAsync(c => c.IdComentario == id);
    }

    public async Task Cadastrar(Comentario comentario)
    {
        if (comentario.DataCadastro == default)
        {
            comentario.DataCadastro = DateTime.Now;
        }

        await _context.Comentario.AddAsync(comentario);
        await _context.SaveChangesAsync();
    }

    public async Task Excluir(int id)
    {
        var comentario = await _context.Comentario.FindAsync(id);
        if (comentario != null)
        {
            _context.Comentario.Remove(comentario);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<ComentarioRespostaDTO>> ListarPorMusica(int idMusica)
    {
        return await _context.Comentario
            .AsNoTracking()
            .Include(c => c.Usuario)
            .Where(c => c.IdMusica == idMusica)
            .OrderByDescending(c => c.DataCadastro)
            .Select(c => new ComentarioRespostaDTO(
                c.IdComentario,
                c.IdMusica,
                c.IdUsuario,
                c.Usuario != null ? c.Usuario.Nome : "Usuário",
                c.Texto,
                c.DataCadastro
            ))
            .ToListAsync();
    }
}
