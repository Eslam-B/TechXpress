using System.ComponentModel.DataAnnotations;

namespace TechXpress.Data.Entities
{
    public class Category
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        // العلاقة: القسم الواحد يحتوي على قائمة من المنتجات
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
