using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProAutoApi.Models
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        [Column("ID_Order")]
        public int IdOrder { get; set; }

        [Required]
        [Column("ID_Client")]
        public int IdClient { get; set; }

        [Required]
        [Column("ID_Staff")]
        public int IdStaff { get; set; }

        [Required]
        [Column("Date_Orders")]
        public DateTime DateOrders { get; set; }

        [Required]
        [Column("General_sume", TypeName = "decimal(10,2)")]
        public decimal GeneralSume { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; }

        [ForeignKey("IdClient")]
        public virtual Client Client { get; set; }

        [ForeignKey("IdStaff")]
        public virtual Staff Staff { get; set; }

        public virtual ICollection<DetailsOrder> DetailsOrders { get; set; }
    }
}
