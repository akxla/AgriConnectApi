using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.Entities;

public class Product
{
    [Key]
    public int ProductID {get; set;}

    [Required]
    [MaxLength(100)]
    public string ProductName {get; set;} = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Category {get; set;} = string.Empty;
}