using E_Commerce_Skincare_Beauty_Care.Models;
using System.Collections.Generic;

namespace E_Commerce_Skincare_Beauty_Care.ViewModels
{
    public class CustomerProfileViewModel
    {
        public ApplicationUser User { get; set; }
        public List<Order> Orders { get; set; }
        public List<Notification> Notifications { get; set; }
        public List<Review> Reviews { get; set; }
        public List<Wishlist> Wishlists { get; set; }

        public decimal TotalSpent { get; set; }
        public int TotalOrders { get; set; }
    }
}