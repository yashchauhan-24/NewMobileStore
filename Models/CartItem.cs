using System.ComponentModel.DataAnnotations;

namespace MobileStore.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; }

        public int MobileId { get; set; }
        public Mobile Mobile { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; } // snapshot price
    }
}