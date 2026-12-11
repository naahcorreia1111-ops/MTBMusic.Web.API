using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MTBMusics.Context;
using MTBMusics.Interfaces;
using MTBMusics.Models;

namespace MTBMusics.Repositories;

public class MusicaRepository : IMusicaRepository
{
    private readonly MTBMusicsContext _context;

    public MusicaRepository(MTBMusicsContext context)
    {
        _context = context;
    }

    public async Task Atualizar(int id, Musica musica)
    {
        var musicaExistente = await _context.Musica.Include(m => m.IdGenero).FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musicaExistente != null)
        {
            musicaExistente.Titulo = musica.Titulo;
            musicaExistente.Artista = musica.Artista;
            musicaExistente.DuracaoSegundos = musica.DuracaoSegundos;
            musicaExistente.DataLancamento = musica.DataLancamento;
            musicaExistente.Letra = musica.Letra;
            musicaExistente.CapaUrl = musica.CapaUrl;
            musicaExistente.VideoUrl = musica.VideoUrl;
            musicaExistente.YoutubeId = musica.YoutubeId;
            musicaExistente.DataAtualizacao = DateOnly.FromDateTime(DateTime.UtcNow);

            var novosIds = musica.IdGenero.Select(g => g.IdGenero).ToHashSet();
            var generosParaRemover = musicaExistente.IdGenero.Where(g => !novosIds.Contains(g.IdGenero)).ToList();
            foreach (var genero in generosParaRemover)
            {
                musicaExistente.IdGenero.Remove(genero);
            }

            var idsAtuais = musicaExistente.IdGenero.Select(g => g.IdGenero).ToHashSet();
            foreach (var genero in musica.IdGenero.Where(g => !idsAtuais.Contains(g.IdGenero)))
            {
                var trackedGenero = await _context.Genero.FindAsync(genero.IdGenero);
                if (trackedGenero != null)
                {
                    musicaExistente.IdGenero.Add(trackedGenero);
                }
                else
                {
                    _context.Attach(genero);
                    musicaExistente.IdGenero.Add(genero);
                }
            }

            await _context.SaveChangesAsync();
        }
    }

    public async Task<Musica?> BuscarPorId(int id)
    {
        return await _context.Musica.AsNoTracking().Include(m => m.IdGenero).FirstOrDefaultAsync(m => m.IdMusica == id);
    }

    public async Task Cadastrar(Musica musica)
    {
        if (musica.DataCadastro == default)
        {
            musica.DataCadastro = DateOnly.FromDateTime(DateTime.UtcNow);
        }

        await _context.Musica.AddAsync(musica);

        foreach (var genero in musica.IdGenero)
        {
            _context.Entry(genero).State = EntityState.Unchanged;
        }

        await _context.SaveChangesAsync();
    }

    public async Task Excluir(int id)
    {
        var musicaBuscada = await _context.Musica.Include(m => m.IdGenero).FirstOrDefaultAsync(m => m.IdMusica == id);
        if (musicaBuscada != null)
        {
            musicaBuscada.IdGenero.Clear();
            _context.Musica.Remove(musicaBuscada);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<(List<Musica> musicas, int total)> ListarPaginado(int pagina = 1, int tamanhoPagina = 10, string? busca = null)
    {
        var query = _context.Musica.AsNoTracking().Include(m => m.IdGenero).AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(m => m.Titulo.Contains(busca) || m.Artista.Contains(busca));
        }

        int total = await query.CountAsync();

        var items = await query
            .OrderBy(m => m.Titulo).ThenBy(m => m.IdMusica)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

        return (items, total);
    }

    public async Task<List<Musica>> ListarMaisOuvidas(int quantidade = 5)
    {
        return await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdGenero)
            .OrderByDescending(m => m.Reproducoes)
            .ThenBy(m => m.Titulo)
            .Take(quantidade)
            .ToListAsync();
    }

    public async Task<List<object>> ListarMaisOuvidasDoUsuario(int idUsuario, int quantidade = 5)
    {
        var agrupado = await _context.HistoricoReproducao
            .AsNoTracking()
            .Where(h => h.IdUsuario == idUsuario)
            .GroupBy(h => h.IdMusica)
            .Select(g => new { IdMusica = g.Key, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .Take(quantidade)
            .ToListAsync();

        var ids = agrupado.Select(a => a.IdMusica).ToList();
        var musicas = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdGenero)
            .Where(m => ids.Contains(m.IdMusica))
            .ToListAsync();

        return agrupado.Select(a =>
        {
            var m = musicas.First(x => x.IdMusica == a.IdMusica);
            return (object)new
            {
                m.IdMusica,
                m.Titulo,
                m.Artista,
                m.CapaUrl,
                m.DuracaoSegundos,
                ReproducoesUsuario = a.Total
            };
        }).ToList();
    }

    public async Task<int?> RegistrarReproducao(int id, int? idUsuario = null)
    {
        var musica = await _context.Musica.FindAsync(id);
        if (musica is null) return null;

        musica.Reproducoes += 1;

        if (idUsuario.HasValue)
        {
            await _context.HistoricoReproducao.AddAsync(new HistoricoReproducao
            {
                IdMusica = id,
                IdUsuario = idUsuario.Value,
                DataReproducao = DateTime.Now
            });
        }

        await _context.SaveChangesAsync();
        return musica.Reproducoes;
    }
}
