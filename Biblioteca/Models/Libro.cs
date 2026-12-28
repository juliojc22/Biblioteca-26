using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Libro
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Debe colocar un título")]
        [StringLength(150,ErrorMessage ="Supera la cantidad de caracteres")]
        [Display(Name ="Titulo")]
        public string Titulo { get; set; } = "";


        

        [Display(Name ="Autor")]
        public int AutorId { get; set; }
        public Autor? Autor { get; set; }




        [Range(1400,2080, ErrorMessage ="El año debería estar en el rango de 1400 a 2080")]
        [Display(Name = "Año de Publicación")]
        public int AnioPublicacion { get; set; }
    }
}
