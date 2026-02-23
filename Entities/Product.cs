using System.ComponentModel.DataAnnotations;
using Doan1.Dto;
using Doan1.Repositories.Repository;

namespace Doan1.Entities;

public class Categorymanagement: IEntity

{
  
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    [MaxLength(255)] public string CategorymanagementCode { get; set; } = string.Empty;
    public List<CategorymanagementLine> CategorymanagementLines { get; set; } = [];
  
}

public class CategorymanagementLine
{
    public int Id { get; set; }
    public int FatherId { get; set; }
    [MaxLength(255)] public string ProductName { get; set; } = string.Empty;
    public decimal  Price { get; set; }
    public decimal Quantity { get; set; }
 
}

