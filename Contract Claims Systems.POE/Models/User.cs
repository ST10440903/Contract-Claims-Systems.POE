using System.ComponentModel.DataAnnotations;

namespace Contract_Claims_Systems.POE.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string EmployeeId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Faculty { get; set; }

        [Required]
        public string Role { get; set; } // "Lecturer" or "Coordinator"

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
