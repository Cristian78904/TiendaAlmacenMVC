namespace TiendaAlmacenMVC.DTOs
{
    public class ArticleDto
    {
        public int Id { get; set; }
        public required string Descripcion { get; set; } 
        public required decimal Precio { get; set; }  
    }
}