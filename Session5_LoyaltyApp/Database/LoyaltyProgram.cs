namespace Session5_LoyaltyApp.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LoyaltyProgram")]
    public partial class LoyaltyProgram
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CustomerId { get; set; }

        public int Points { get; set; }

        [Required]
        [StringLength(20)]
        public string MembershipTier { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
