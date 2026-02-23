using System.ComponentModel.DataAnnotations;

namespace Doan1.Dto;

public class UpdateBrandmanagement
{
    public string BrandmanagementCode { get; set; } =  String.Empty;
    public int UserId { get; set; }
    public List<UpdateBrandmanagementLine> BrandmanagementLines { get; set; } = [];

}

public class UpdateBrandmanagementLine
{
    public int? Id { get; set; }
    [MaxLength(255)]public string ProductName { get; set; } = String.Empty;
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
}