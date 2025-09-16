
using Bai2_MVCCodeFirst1.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai2_MVCCodeFirst1.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public string Description { get; set; }

        // Khóa ngoại
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
