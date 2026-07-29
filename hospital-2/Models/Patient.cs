using System.ComponentModel.DataAnnotations;

namespace hospital_2.Models
{
    public class Patient
    {
        [Key]
        public int PatientID { get; set; }

        public string? PatientName { get; set; }

        public string? Gender { get; set; }

        public string? DateOfBirth { get; set; }

        public string? Phone { get; set; }


        public string? Address { get; set; }

        public bool IsActive { get; set; }

    }
}
