namespace Session5_LoyaltyApp.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Order
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Order()
        {
            OrderItems = new HashSet<OrderItem>();
        }

        [Key]
        public int TransactionId { get; set; }

        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [Required]
        [StringLength(20)]
        public string Channel { get; set; }

        public int? StoreId { get; set; }

        public int? PromotionId { get; set; }

        public decimal? DiscountAmount { get; set; }

        public virtual Customer Customer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderItem> OrderItems { get; set; }


        public string AmountSpentFormatted => (TotalAmount - DiscountAmount)?.ToString("€ #.##0,00");
        public int PointEarned
        {
            get
            {
                var mul = 10;
                if (Customer.MembershipStatus == "Silver") mul = 12;
                if (Customer.MembershipStatus == "Gold") mul = 15;
                return (int)Math.Floor((TotalAmount - (DiscountAmount ?? 0)) / 10m) * mul;
            }
        }


        public int BonusPoints
        {
            get
            {
                var bonus = 0;

                if (OrderDate.Month == Customer.JoinDate?.Month && OrderDate.Day == Customer.JoinDate?.Day) bonus += 25;
                if (PromotionId != null) bonus += 5;

                return bonus;
            }
        }
    }
}
