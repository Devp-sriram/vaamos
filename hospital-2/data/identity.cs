using hospital_2.Models;
using Microsoft.EntityFrameworkCore;

namespace hospital_2.data
{
    public class identity:DbContext
    {
        public identity(DbContextOptions<identity> options): base(options) { 
        
        }

        public  DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

    }
}
