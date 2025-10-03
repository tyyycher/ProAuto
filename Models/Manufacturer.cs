using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProAutoApi.Models
{
    [Table("Manufacturer")]
    public class Manufacturer
    {
        [Key]
        [Column("ID_Manufacturer")]
        public int IdManufacturer { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("Company_Name")]
        public string CompanyName { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
