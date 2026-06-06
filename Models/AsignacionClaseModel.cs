using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Evaluacion_Parcial_1.Models
{
    public class AsignacionClaseModel
    {
        [Key]
        public int AsignacionId { get; set; }

        [Display(Name = "Profesor")]
        [Required]
        public int ProfesorId { get; set; }

        [ForeignKey("ProfesorId")]
        public ProfesorModel? Profesor { get; set; }

        [Display(Name = "Clase")]
        [Required]
        public int ClaseId { get; set; }

        [ForeignKey("ClaseId")]
        public ClaseModel? Clase { get; set; }
    }
}
