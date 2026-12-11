using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTBMusics.Models;

[Table("HistoricoReproducao")]
public class HistoricoReproducao
{
    [Key]
    public int IdReproducao { get; set; }

    public int IdMusica { get; set; }

    public int IdUsuario { get; set; }

    public DateTime DataReproducao { get; set; }

    [ForeignKey("IdMusica")]
    public virtual Musica? Musica { get; set; }

    [ForeignKey("IdUsuario")]
    public virtual Usuario? Usuario { get; set; }
}
