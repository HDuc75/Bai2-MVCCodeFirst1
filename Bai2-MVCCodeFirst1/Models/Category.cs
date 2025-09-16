
using Bai2_MVCCodeFirst1.Models;
namespace Bai2_MVCCodeFirst1.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string? Name { get; set; }

        // Quan hệ 1-n với Product
        public ICollection<Product>? Products { get; set; }
    }
}
