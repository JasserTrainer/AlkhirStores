using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace AlkhirStores.Models
{
    public partial class Order
    {
        public int OrderId { get; set; }
        public int? CartId { get; set; }
        public double? TotalPrice { get; set; }
        public int? ProviderUserId { get; set; }
        public bool? IsCompleted { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string PymentMethod { get; set; }
        public DateTime? SubmitedDate { get; set; }
        public string Title { get; set; }
        public string Notes { get; set; }

        public virtual Cart Cart { get; set; }
    }
}
