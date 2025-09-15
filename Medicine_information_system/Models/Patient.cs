using Medicine_information_system.Enums;
using System.Reflection;

namespace Medicine_information_system.Models
{
    public class Patient : Person
    {
        public string? Address { get; set; } = string.Empty;

        public Gender Gender { get; set; } = Gender.Unknown;

    }
}
