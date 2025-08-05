using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace AlkhirStores.Models
{
    public partial class User
    {
        public User()
        {
            Cart = new HashSet<Cart>();
            Payment = new HashSet<Payment>();
        }

        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string NationalId { get; set; }
        public int? NumberOfFamilyMembers { get; set; }
        public double? Salary { get; set; }
        public int? Points { get; set; }
        public int? UserTypeId { get; set; }

        public virtual UserType UserType { get; set; }
        public virtual ICollection<Cart> Cart { get; set; }
        public virtual ICollection<Payment> Payment { get; set; }
    }
}
