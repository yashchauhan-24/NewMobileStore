using System.ComponentModel.DataAnnotations;

namespace MobileStore.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int MobileId { get; set; }
        public Mobile Mobile { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; } // snapshot price
    }
}