using System.ComponentModel.DataAnnotations;

namespace TiendaAlmacenMVC.Models
{
    public class Article
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Descripcion { get; set; }  

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        public required decimal Precio { get; set; }  
    }
}