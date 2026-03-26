using System.ComponentModel.DataAnnotations;

namespace UserApi.Models
{
     public class User
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        public string Name { get; set; }
    }
}