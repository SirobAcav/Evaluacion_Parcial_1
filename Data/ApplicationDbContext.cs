using Evaluacion_Parcial_1.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Evaluacion_Parcial_1.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<EstudianteModel> Estudiantes { get; set; }
        public DbSet<ProfesorModel> Profesores { get; set; }
        public DbSet<ClaseModel> Clases { get; set; }
        public DbSet<AsignacionClaseModel> AsignacionesClases { get; set; }
    }
}
