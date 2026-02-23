using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Collections.Generic;


namespace MobileStore.Models
{
    public class Brand
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public ICollection<Mobile> Mobiles { get; set; }
    }
}
