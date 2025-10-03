using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProAutoApi.Models
{
    [Table("Categories")]
    public class Category
    {
        [Key]
        [Column("ID_Categories")]
        public int IdCategories { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
