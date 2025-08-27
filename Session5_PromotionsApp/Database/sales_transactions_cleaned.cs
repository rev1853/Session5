namespace Session5_PromotionsApp.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class sales_transactions_cleaned
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short transaction_id { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short customer_id { get; set; }

        [Key]
        [Column(Order = 2)]
        public string date { get; set; }

        [Key]
        [Column(Order = 3)]
        public string time { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte product_id { get; set; }

        [Key]
        [Column(Order = 5)]
        public byte quantity { get; set; }

        [Key]
        [Column(Order = 6)]
        public string price { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string payment_method { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(50)]
        public string channel { get; set; }

        public byte? store_id { get; set; }

        public byte? promotion_id { get; set; }

        [Key]
        [Column(Order = 9)]
        public string discount_amount { get; set; }
    }
}
