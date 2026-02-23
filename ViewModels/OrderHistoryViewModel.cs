using MobileStore.Models;
using System.Collections.Generic;

namespace MobileStore.ViewModels
{
    public class OrderHistoryViewModel
    {
        public IEnumerable<Order> Orders { get; set; }
    }
}