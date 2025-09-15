using System.ComponentModel.DataAnnotations;

namespace Medicine_information_system.Models
{
    public class Disease : BaseEntity
    {
        [Required(ErrorMessage = "Название обязательно")]
        public string Name { get; set; }

        public string? Description { get; set; }

        public string ICDCode { get; set; } = string.Empty;

        public ICollection<PatientDisease> PatientDiseases { get; set; } = new List<PatientDisease>();
    }
}
