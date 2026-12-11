using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MTBMusics.Context;
using MTBMusics.Interfaces;
using MTBMusics.Models;

namespace MTBMusics.Repositories;

public class AlbumCompartilhadoRepository : IAlbumCompartilhadoRepository
{
    private readonly MTBMusicsContext _context;

    public AlbumCompartilhadoRepository(MTBMusicsContext context)
    {
        _context = context;
    }

    public async Task<bool> AdicionarMusica(int idAlbum, int idMusica, int idUsuario)
    {
        var albumExiste = await _context.AlbumCompartilhado.AnyAsync(a => a.IdAlbum == idAlbum);
        var musicaExiste = await _context.Musica.AnyAsync(m => m.IdMusica == idMusica);
        if (!albumExiste || !musicaExiste) return false;

        var jaExiste = await _context.AlbumCompartilhadoMusica
            .AnyAsync(am => am.IdAlbum == idAlbum && am.IdMusica == idMusica);

        if (!jaExiste)
        {
            await _context.AlbumCompartilhadoMusica.AddAsync(new AlbumCompartilhadoMusica
            {
                IdAlbum = idAlbum,
                IdMusica = idMusica,
                IdUsuarioAdicionou = idUsuario,
                DataAdicao = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<object?> BuscarDetalhes(int idAlbum)
    {
        var album = await _context.AlbumCompartilhado
            .AsNoTracking()
            .Include(a => a.Criador)
            .Include(a => a.Membros).ThenInclude(m => m.Usuario)
            .Include(a => a.Musicas).ThenInclude(mu => mu.Musica).ThenInclude(m => m!.IdGenero)
            .Include(a => a.Musicas).ThenInclude(mu => mu.UsuarioAdicionou)
            .FirstOrDefaultAsync(a => a.IdAlbum == idAlbum);

        if (album is null) return null;

        var idsMembros = album.Membros.Select(m => m.IdUsuario).ToList();
        var idsMusicas = album.Musicas.Select(m => m.IdMusica).ToList();

        var historicoGrupo = await _context.HistoricoReproducao
            .AsNoTracking()
            .Include(h => h.Usuario)
            .Where(h => idsMembros.Contains(h.IdUsuario) && idsMusicas.Contains(h.IdMusica))
            .ToListAsync();

        var musicasDetalhadas = album.Musicas
            .OrderByDescending(m => m.DataAdicao)
            .Select(m =>
            {
                var ouvintesDaMusica = historicoGrupo
                    .Where(h => h.IdMusica == m.IdMusica)
                    .GroupBy(h => new { h.IdUsuario, Nome = h.Usuario?.Nome ?? "Amigo" })
                    .Select(g => new { g.Key.Nome, Total = g.Count() })
                    .OrderByDescending(x => x.Total)
                    .ToList();

                var maiorOuvinte = ouvintesDaMusica.FirstOrDefault();

                return new
                {
                    m.IdMusica,
                    Titulo = m.Musica?.Titulo ?? "",
                    Artista = m.Musica?.Artista ?? "",
                    CapaUrl = m.Musica?.CapaUrl,
                    DuracaoSegundos = m.Musica?.DuracaoSegundos ?? 0,
                    AdicionadoPor = m.UsuarioAdicionou?.Nome ?? "Amigo",
                    TotalOuvidasGrupo = historicoGrupo.Count(h => h.IdMusica == m.IdMusica),
                    QuemMaisOuviu = maiorOuvinte != null ? $"{maiorOuvinte.Nome} ({maiorOuvinte.Total}x)" : null,
                    Ouvintes = ouvintesDaMusica
                };
            })
            .ToList();

        var maisOuvidasGrupo = musicasDetalhadas
            .Where(m => m.TotalOuvidasGrupo > 0)
            .OrderByDescending(m => m.TotalOuvidasGrupo)
            .Take(5)
            .ToList();

        var rankingMembros = historicoGrupo
            .GroupBy(h => new { h.IdUsuario, Nome = h.Usuario?.Nome ?? "Amigo" })
            .Select(g => new { g.Key.Nome, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .ToList();

        return new
        {
            album.IdAlbum,
            album.Nome,
            album.Descricao,
            album.CodigoConvite,
            Criador = album.Criador?.Nome ?? "Usuário",
            Membros = album.Membros.Select(m => m.Usuario?.Nome ?? "Amigo").ToList(),
            Musicas = musicasDetalhadas,
            MaisOuvidasGrupo = maisOuvidasGrupo,
            RankingMembros = rankingMembros
        };
    }

    public async Task<AlbumCompartilhado> Criar(AlbumCompartilhado album)
    {
        album.DataCriacao = DateTime.Now;
        await _context.AlbumCompartilhado.AddAsync(album);
        await _context.SaveChangesAsync();

        await _context.AlbumCompartilhadoMembro.AddAsync(new AlbumCompartilhadoMembro
        {
            IdAlbum = album.IdAlbum,
            IdUsuario = album.IdCriador
        });
        await _context.SaveChangesAsync();

        return album;
    }

    public async Task<AlbumCompartilhado?> EntrarPorCodigo(string codigoConvite, int idUsuario)
    {
        var codigo = codigoConvite.Trim().ToUpper();
        var album = await _context.AlbumCompartilhado
            .FirstOrDefaultAsync(a => a.CodigoConvite == codigo);

        if (album is null) return null;

        var jaMembro = await _context.AlbumCompartilhadoMembro
            .AnyAsync(m => m.IdAlbum == album.IdAlbum && m.IdUsuario == idUsuario);

        if (!jaMembro)
        {
            await _context.AlbumCompartilhadoMembro.AddAsync(new AlbumCompartilhadoMembro
            {
                IdAlbum = album.IdAlbum,
                IdUsuario = idUsuario
            });
            await _context.SaveChangesAsync();
        }

        return album;
    }

    public async Task<List<object>> ListarDoUsuario(int idUsuario)
    {
        var albuns = await _context.AlbumCompartilhado
            .AsNoTracking()
            .Include(a => a.Criador)
            .Include(a => a.Membros)
            .Include(a => a.Musicas)
            .Where(a => a.IdCriador == idUsuario || a.Membros.Any(m => m.IdUsuario == idUsuario))
            .OrderByDescending(a => a.DataCriacao)
            .ToListAsync();

        return albuns.Select(a => (object)new
        {
            a.IdAlbum,
            a.Nome,
            a.Descricao,
            a.CodigoConvite,
            Criador = a.Criador?.Nome ?? "Usuário",
            TotalMembros = a.Membros.Count,
            TotalMusicas = a.Musicas.Count
        }).ToList();
    }

    public async Task<bool> RemoverMusica(int idAlbum, int idMusica)
    {
        var item = await _context.AlbumCompartilhadoMusica
            .FirstOrDefaultAsync(am => am.IdAlbum == idAlbum && am.IdMusica == idMusica);

        if (item is null) return false;

        _context.AlbumCompartilhadoMusica.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
}
