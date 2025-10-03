using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProAutoApi.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [Column("ID_Product")]
        public int IdProduct { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; }

        [Required]
        [Column("ID_Manufacturer")]
        public int IdManufacturer { get; set; }

        [Required]
        [Column("ID_Categories")]
        public int IdCategories { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [ForeignKey("IdManufacturer")]
        public virtual Manufacturer Manufacturer { get; set; }

        [ForeignKey("IdCategories")]
        public virtual Category Category { get; set; }

        public virtual ICollection<DetailsOrder> DetailsOrders { get; set; }
    }
}
