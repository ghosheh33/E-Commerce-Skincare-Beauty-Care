using E_Commerce_Skincare_Beauty_Care.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Skincare_Beauty_Care.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required, MaxLength(50)]
        public string State { get; set; } = "Processing";

        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        [ValidateNever]
        public ApplicationUser User { get; set; }


        public int? GovernorateId { get; set; }

        [ForeignKey("GovernorateId")]
        [ValidateNever]
        public Delivery Delivery { get; set; }

        [ValidateNever]
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}