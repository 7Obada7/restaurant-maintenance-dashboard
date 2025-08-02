using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace final_web_project.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string? FoodItemName { get; set; }

        public decimal Price { get; set; }
    }
}
