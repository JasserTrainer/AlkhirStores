using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace AlkhirStores.Models
{
    public partial class Items
    {
        public Items()
        {
            CartItem = new HashSet<CartItem>();
        }

        public int ItemId { get; set; }
        public string Name { get; set; }
        public double? Price { get; set; }
        public int? Quantity { get; set; }
        public string Description { get; set; }
        public int? ItemCategoryId { get; set; }
        public string ImagePath { get; set; }

        public virtual ItemCategory ItemCategory { get; set; }
        public virtual ICollection<CartItem> CartItem { get; set; }
    }
}
