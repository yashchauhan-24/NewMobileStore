using System.ComponentModel.DataAnnotations;

namespace MobileStore.ViewModels
{
    public class CheckoutViewModel
    {
        [Required]
        [StringLength(200)]
        public string ShippingAddress { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }
    }
}