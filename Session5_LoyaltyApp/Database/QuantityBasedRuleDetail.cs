namespace Session5_LoyaltyApp.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class QuantityBasedRuleDetail
    {
        [Key]
        public int RuleId { get; set; }

        public int? PromotionId { get; set; }

        public int MinQuantity { get; set; }

        public decimal DiscountValue { get; set; }

        public virtual Promotion Promotion { get; set; }
    }
}
