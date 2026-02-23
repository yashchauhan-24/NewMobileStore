using MobileStore.Models;
using System.Collections.Generic;

namespace MobileStore.ViewModels
{
    public class CartViewModel
    {
        public Cart Cart { get; set; }
        public decimal TotalPrice { get; set; }
    }
}