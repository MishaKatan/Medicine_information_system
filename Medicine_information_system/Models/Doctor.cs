using Medicine_information_system.Enums;

namespace Medicine_information_system.Models
{
    public class Doctor : Person
    {
        public DoctorSpecialty Specialty { get; set; }
    }
}
