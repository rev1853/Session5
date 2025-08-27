namespace Session5_LoyaltyApp.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Promotion
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Promotion()
        {
            QuantityBasedRuleDetails = new HashSet<QuantityBasedRuleDetail>();
        }

        public int PromotionId { get; set; }

        [Required]
        [StringLength(100)]
        public string PromotionName { get; set; }

        [Required]
        [StringLength(20)]
        public string DiscountType { get; set; }

        public decimal DiscountValue { get; set; }

        public string ApplicableProducts { get; set; }

        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }

        public decimal? MinimumOrderValue { get; set; }

        public int Priority { get; set; }

        public string QuantityBasedRules { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<QuantityBasedRuleDetail> QuantityBasedRuleDetails { get; set; }
    }
}
