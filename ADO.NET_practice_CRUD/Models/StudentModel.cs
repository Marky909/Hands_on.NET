using System.ComponentModel.DataAnnotations;

namespace ADO.NET_practice_CRUD.Models
{
    public class StudentModel
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = "";
        [Required]
        [Range(18,60)]
        public int Age { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
        
    }
}
