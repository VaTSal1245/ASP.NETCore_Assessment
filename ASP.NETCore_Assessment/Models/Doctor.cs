using System.ComponentModel.DataAnnotations;

namespace ASP.NETCore_Assessment.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        public string? Doctor_name { get; set; }

        [Required]
        public int age { get; set; }

        [Required]
        public string? specialisation { get; set; }

        [Required]
        public string? patient_name { get; set; }
    }
}
