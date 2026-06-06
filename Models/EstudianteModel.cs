using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Evaluacion_Parcial_1.Models
{
    public class EstudianteModel
    {
        [Key]
        public int EstudianteId { get; set; }

        [Display(Name = "Nombre")]
        [Required]
        public string Nombre { get; set; }

        [Display(Name = "Apellido")]
        [Required]
        public string Apellido { get; set; }

        [Display(Name = "Fecha de Nacimiento")]
        [Required]
        public DateTime FechaNacimiento { get; set; }

        [Display(Name = "Clase")]
        [Required]
        public int ClaseId { get; set; }

        [ForeignKey("ClaseId")]
        public ClaseModel? Clase { get; set; }
    }
}
