using System.ComponentModel.DataAnnotations;


namespace CrudTestImSoftware.Core.Domain.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public int Age { get; set; }
        public string Email { get; set; } = null!;
        [MaxLength(50)]
        public string Name { get; set; } = null!;
    }
}
