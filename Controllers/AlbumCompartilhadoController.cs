using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MTBMusics.DTO;
using MTBMusics.Interfaces;
using MTBMusics.Models;

namespace MTBMusics.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AlbumCompartilhadoController : ControllerBase
{
    private readonly IAlbumCompartilhadoRepository _albumRepository;

    public AlbumCompartilhadoController(IAlbumCompartilhadoRepository albumRepository)
    {
        _albumRepository = albumRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        if (!int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var idUsuario))
            return Unauthorized();

        var lista = await _albumRepository.ListarDoUsuario(idUsuario);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        var detalhes = await _albumRepository.BuscarDetalhes(id);
        return detalhes is null ? NotFound() : Ok(detalhes);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] AlbumCompartilhadoDTO dto)
    {
        if (!int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var idUsuario))
            return Unauthorized();

        var codigo = $"MTB-{Random.Shared.Next(1000, 9999)}";
        var album = new AlbumCompartilhado
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            CodigoConvite = codigo,
            IdCriador = idUsuario
        };

        var criado = await _albumRepository.Criar(album);
        return Ok(criado);
    }

    [HttpPost("entrar")]
    public async Task<IActionResult> Entrar([FromBody] EntrarAlbumDTO dto)
    {
        if (!int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var idUsuario))
            return Unauthorized();

        var album = await _albumRepository.EntrarPorCodigo(dto.CodigoConvite, idUsuario);
        if (album is null) return NotFound("Código de convite não encontrado.");

        return Ok(album);
    }

    [HttpPost("{id:int}/musica")]
    public async Task<IActionResult> AdicionarMusica(int id, [FromBody] AdicionarMusicaAlbumDTO dto)
    {
        if (!int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var idUsuario))
            return Unauthorized();

        var ok = await _albumRepository.AdicionarMusica(id, dto.IdMusica, idUsuario);
        return ok ? Ok() : NotFound("Álbum ou música não encontrada.");
    }

    [HttpDelete("{id:int}/musica/{idMusica:int}")]
    public async Task<IActionResult> RemoverMusica(int id, int idMusica)
    {
        var ok = await _albumRepository.RemoverMusica(id, idMusica);
        return ok ? NoContent() : NotFound();
    }
}
