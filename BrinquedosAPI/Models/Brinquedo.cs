using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BrinquedosAPI.Models
{
    [Table("TDS_TB_Brinquedos")]
    public class Brinquedo
    {
        [Key]
        [Column("Id_brinquedo")]
        public int Id_brinquedo { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("Nome_brinquedo")]
        public string Nome_brinquedo { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        [Column("Tipo_brinquedo")]
        public string Tipo_brinquedo { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Column("Classificacao")]
        public string Classificacao { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Column("Tamanho")]
        public string Tamanho { get; set; } = string.Empty;

        [Required]
        [Column("Preco")]
        public decimal Preco { get; set; }
    }
}
