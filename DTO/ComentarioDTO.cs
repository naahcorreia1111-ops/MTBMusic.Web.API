using System;
using System.ComponentModel.DataAnnotations;

namespace MTBMusics.DTO;

public class ComentarioDTO
{
    [Required]
    public int IdMusica { get; set; }

    [Required(ErrorMessage = "O comentário não pode estar vazio.")]
    [StringLength(500, ErrorMessage = "Máximo de 500 caracteres.")]
    public string Texto { get; set; } = string.Empty;
}

public record ComentarioRespostaDTO(
    int IdComentario,
    int IdMusica,
    int IdUsuario,
    string NomeUsuario,
    string Texto,
    DateTime DataCadastro
);
