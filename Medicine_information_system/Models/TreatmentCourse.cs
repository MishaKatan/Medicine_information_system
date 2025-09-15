using System.ComponentModel.DataAnnotations;

namespace Medicine_information_system.Models
{
    public class TreatmentCourse : BaseEntity
    {
        public int PatientDiseaseId { get; set; }
        public PatientDisease PatientDisease { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public DateTime StartDate { get; set; } = DateTime.Now;

        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Описание лечения обязательно")]
        [MaxLength(1000)]
        public string Description { get; set; } = null!;
    }
}
