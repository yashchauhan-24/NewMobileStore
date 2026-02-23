using MobileStore.Models;
using System.Collections.Generic;

namespace MobileStore.ViewModels
{
    public class MobileListViewModel
    {
        public IEnumerable<Mobile> Mobiles { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Brand> Brands { get; set; }
        public int? SelectedCategoryId { get; set; }
        public int? SelectedBrandId { get; set; }
        public string SearchTerm { get; set; }
    }
}