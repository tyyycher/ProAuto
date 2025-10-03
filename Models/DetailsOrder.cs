using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProAutoApi.Models
{
    [Table("Details_Order")]
    public class DetailsOrder
    {
        [Key]
        [Column("ID_Order_Detail")]
        public int IdOrderDetail { get; set; }

        [Required]
        [Column("ID_Order")]
        public int IdOrder { get; set; }

        [Required]
        [Column("ID_Product")]
        public int IdProduct { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Required]
        [Column("Total_price", TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        [ForeignKey("IdOrder")]
        public virtual Order Order { get; set; }

        [ForeignKey("IdProduct")]
        public virtual Product Product { get; set; }
    }
}
