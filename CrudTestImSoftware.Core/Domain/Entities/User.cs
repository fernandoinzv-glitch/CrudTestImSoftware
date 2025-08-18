using System.ComponentModel.DataAnnotations;


namespace CrudTestImSoftware.Core.Domain.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public int Age { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; } = null!;
        [StringLength(50, ErrorMessage = "Name must be max 50 characters long.")]
        public string Name { get; set; } = null!;
    }
}
