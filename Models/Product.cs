using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab07.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Không được để trống tên sản phẩm")]
        public string ProductName { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Phải chọn loại sản phẩm")]
        public int CategoryId { get; set; }

        public string? ImageUrl { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}