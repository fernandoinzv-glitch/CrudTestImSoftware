

using System.ComponentModel.DataAnnotations;

namespace CrudTestImSoftware.Core.Application.Dto
{
    public class UserDto
    {
        [StringLength(50, ErrorMessage = "Name must be max 50 characters long.")]
        public string Name { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; }
        public int Age { get; set; }
    }
}
