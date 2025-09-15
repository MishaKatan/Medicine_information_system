using System.ComponentModel.DataAnnotations;

namespace Medicine_information_system.Models
{
    public abstract class Person : BaseEntity
    {
        [Required(ErrorMessage = "Фамилия обязательна")]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        public string Name { get; set; }

        public string? Fathername { get; set; }

        public string? PhoneNumber { get; set; }
    }
}
