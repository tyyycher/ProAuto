using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProAutoApi.Models
{
    [Table("Staff")]
    public class Staff
    {
        [Key]
        [Column("ID_Staff")]
        public int IdStaff { get; set; }

        [Required]
        [MaxLength(50)]
        public string Surname { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string Email { get; set; }

        [Required]
        [MaxLength(12)]
        public string Number { get; set; }

        [Required]
        [MaxLength(30)]
        public string Password { get; set; }

        [Required]
        [MaxLength(30)]
        public string Login { get; set; }

        [Required]
        [MaxLength(50)]
        public string Position { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}
