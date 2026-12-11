using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MTBMusics.Models;

[Table("AlbumCompartilhado")]
public class AlbumCompartilhado
{
    [Key]
    public int IdAlbum { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? Descricao { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string CodigoConvite { get; set; } = null!;

    public int IdCriador { get; set; }

    public DateTime DataCriacao { get; set; }

    [ForeignKey("IdCriador")]
    public virtual Usuario? Criador { get; set; }

    public virtual ICollection<AlbumCompartilhadoMembro> Membros { get; set; } = new List<AlbumCompartilhadoMembro>();
    public virtual ICollection<AlbumCompartilhadoMusica> Musicas { get; set; } = new List<AlbumCompartilhadoMusica>();
}

[Table("AlbumCompartilhadoMembro")]
public class AlbumCompartilhadoMembro
{
    public int IdAlbum { get; set; }
    public int IdUsuario { get; set; }

    [ForeignKey("IdAlbum")]
    public virtual AlbumCompartilhado? Album { get; set; }

    [ForeignKey("IdUsuario")]
    public virtual Usuario? Usuario { get; set; }
}

[Table("AlbumCompartilhadoMusica")]
public class AlbumCompartilhadoMusica
{
    public int IdAlbum { get; set; }
    public int IdMusica { get; set; }
    public int IdUsuarioAdicionou { get; set; }
    public DateTime DataAdicao { get; set; }

    [ForeignKey("IdAlbum")]
    public virtual AlbumCompartilhado? Album { get; set; }

    [ForeignKey("IdMusica")]
    public virtual Musica? Musica { get; set; }

    [ForeignKey("IdUsuarioAdicionou")]
    public virtual Usuario? UsuarioAdicionou { get; set; }
}
