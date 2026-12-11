using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MTBMusics.Models;

[Table("Comentario")]
public class Comentario
{
    [Key]
    public int IdComentario { get; set; }

    public int IdMusica { get; set; }

    public int IdUsuario { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Texto { get; set; } = null!;

    public DateTime DataCadastro { get; set; }

    [ForeignKey("IdMusica")]
    public virtual Musica? Musica { get; set; }

    [ForeignKey("IdUsuario")]
    public virtual Usuario? Usuario { get; set; }
}
