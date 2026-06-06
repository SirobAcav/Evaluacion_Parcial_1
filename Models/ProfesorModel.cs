using System.ComponentModel.DataAnnotations;

namespace Evaluacion_Parcial_1.Models
{
    public class ProfesorModel
    {
        [Key]
        public int ProfesorId { get; set; }

        [Display(Name = "Nombre")]
        [Required]
        public string Nombre { get; set; }

        [Display(Name = "Apellido")]
        [Required]
        public string Apellido { get; set; }

        [Display(Name = "Especialidad")]
        [Required]
        public string Especialidad { get; set; }

        [Display(Name = "Email")]
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public ICollection<AsignacionClaseModel>? Asignaciones { get; set; }
    }
}
