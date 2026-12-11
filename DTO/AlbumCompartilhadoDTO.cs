using System.ComponentModel.DataAnnotations;

namespace MTBMusics.DTO;

public class AlbumCompartilhadoDTO
{
    [Required(ErrorMessage = "O nome do álbum é obrigatório.")]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Descricao { get; set; }
}

public class EntrarAlbumDTO
{
    [Required(ErrorMessage = "Informe o código do álbum.")]
    public string CodigoConvite { get; set; } = string.Empty;
}

public class AdicionarMusicaAlbumDTO
{
    [Required]
    public int IdMusica { get; set; }
}
