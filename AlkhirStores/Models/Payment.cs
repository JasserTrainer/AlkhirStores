using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace AlkhirStores.Models
{
    public partial class Payment
    {
        public int PaymentDetailsId { get; set; }
        public string Visa { get; set; }
        public string Cvv { get; set; }
        public DateTime? Expire { get; set; }
        public int? UserId { get; set; }
        public double? Balance { get; set; }

        public virtual User User { get; set; }
    }
}
