using System.ComponentModel.DataAnnotations;
using Doan1.Repositories.Repository;

namespace Doan1.Entities;

public class Brandmanagement: IEntity
{
    public int Id { get; set; }
    [MaxLength(255)]public string BrandmanagementCode { get; set; } = string.Empty;
    public int UserId { get; set; }
    public  User? User { get; set; }
    public IEnumerable<BrandmanagementLine> BrandmanagementLines { get; set; } = [];



}

public class BrandmanagementLine
{
    public int Id { get; set; }
    public int FatherId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
}