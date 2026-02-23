using System.ComponentModel.DataAnnotations;

namespace Doan1.Dto;

public class CreateBrandmanagement
{
    [MaxLength(255)]public string BrandmanagementCode  { get; set; } = string.Empty;
    public int UserId { get; set; }
    public List<CreateBrandmanagementLine> BrandmanagementLines { get; set; } = [];
}

public class CreateBrandmanagementLine
{
    [MaxLength(255)]public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
}