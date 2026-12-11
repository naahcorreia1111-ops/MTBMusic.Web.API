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
public class ComentarioController : ControllerBase
{
    private readonly IComentarioRepository _comentarioRepository;

    public ComentarioController(IComentarioRepository comentarioRepository)
    {
        _comentarioRepository = comentarioRepository;
    }

    [HttpGet("musica/{idMusica:int}")]
    public async Task<IActionResult> ListarPorMusica(int idMusica)
    {
        var comentarios = await _comentarioRepository.ListarPorMusica(idMusica);
        return Ok(comentarios);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Cadastrar([FromBody] ComentarioDTO dto)
    {
        if (!int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var idUsuario))
        {
            return Unauthorized();
        }

        var comentario = new Comentario
        {
            IdMusica = dto.IdMusica,
            IdUsuario = idUsuario,
            Texto = dto.Texto.Trim()
        };

        await _comentarioRepository.Cadastrar(comentario);
        return Ok(comentario);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Excluir(int id)
    {
        var comentario = await _comentarioRepository.BuscarPorId(id);
        if (comentario is null) return NotFound();

        int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var idUsuario);
        if (!User.IsInRole("Admin") && comentario.IdUsuario != idUsuario)
        {
            return Forbid();
        }

        await _comentarioRepository.Excluir(id);
        return NoContent();
    }
}
