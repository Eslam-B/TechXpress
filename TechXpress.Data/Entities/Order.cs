using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechXpress.Data.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Shipped, Delivered

        [Required, MaxLength(250)]
        public string ShippingAddress { get; set; } = string.Empty;

        // ربط الطلب بالمستخدم الذي قام بالشراء
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        // العلاقة: الطلب الواحد يحتوي على عدة تفاصيل (منتجات)
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
