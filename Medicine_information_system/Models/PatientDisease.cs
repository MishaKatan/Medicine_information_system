namespace Medicine_information_system.Models
{
    public class PatientDisease : BaseEntity
    {
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DiseaseId { get; set; }
        public Disease Disease { get; set; } = null!;

        public DateTime DateDiagnosed { get; set; } = DateTime.UtcNow;

        public string? Notes { get; set; }

        public List<TreatmentCourse> TreatmentCourses { get; set; } = new();
    }
}
