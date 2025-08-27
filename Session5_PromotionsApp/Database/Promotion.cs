namespace Session5_PromotionsApp.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Linq;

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


        [NotMapped]
        public IEnumerable<Product> Products
        {
            get
            {
                var ids = ApplicableProducts?.Split(',') ?? new string[] { };
                return Helper.db.Products.Where(x => ids.Contains(x.ProductId.ToString())).ToList();
            }
            set
            {
                ApplicableProducts = string.Join(",", value.Select(x => x.ProductId));
            }
        }

        public string ProductsFormatted => string.Join(",", Products.Select(x => x.ProductName));

        public string DiscountFormatted => $"{DiscountType} {DiscountValue}{(DiscountType == "Percentage" ? "%" : "")}";
        public string DateRangeFormatted => $"{StartDate:d} - {EndDate:d}";
        
        public IEnumerable<Product> ConflictedProducts(IEnumerable<Product> products)
        {
            return Products.Where(x => products.Any(f => f.ProductId == x.ProductId)).ToList();
        }

        public string ConflictedProductsFormatted(IEnumerable<Product> products)
        {
            return string.Join(",", ConflictedProducts(products).Select(x => x.ProductName));

        }
    }
}
