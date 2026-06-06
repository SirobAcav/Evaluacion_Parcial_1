using System.ComponentModel.DataAnnotations;

namespace Evaluacion_Parcial_1.Models
{
    public class ClaseModel
    {
        [Key]
        public int ClaseId { get; set; }

        [Display(Name = "Clase")]
        [Required]
        public string NombreClase { get; set; }

        public ICollection<EstudianteModel>? Estudiantes { get; set; }

        public ICollection<AsignacionClaseModel>? Asignaciones { get; set; }
    }
}
