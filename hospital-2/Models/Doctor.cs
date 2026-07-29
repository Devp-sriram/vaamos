using System.ComponentModel.DataAnnotations;

namespace hospital_2.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorID { get; set; }

        public string? DoctorName { get; set; }

        public string? Specialization { get; set; }

        public string? Qualification { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }
    
        public int Experience { get; set; }

        public int ConsultationFee { get; set; }

        public bool IsActive { get; set; }    
}
}
