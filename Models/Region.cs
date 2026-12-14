using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.Models;

// Regions prefers duplication to satisfy farmer addresses' independence
// Tolerable, but assumes that there wouldn't be duplicate real world regions
// Tolerable, but assumes both supply request and region All the Users don't do Mistakes  
    public class Region
    {
        [Key]
        public int RegionID { get; set; }

        [Required]
        [MaxLength(100)]
        public string RegionName { get; set; } = string.Empty;//lowercase in the db 

        public ICollection<SupplierRegionScope>? SupplierScopes { get; set; }

    }