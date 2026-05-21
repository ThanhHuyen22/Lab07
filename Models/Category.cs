using System.ComponentModel.DataAnnotations;

namespace Lab07.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Không được để trống tên loại")]
        public string CategoryName { get; set; }
    }
}