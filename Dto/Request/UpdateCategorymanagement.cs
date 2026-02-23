using System.ComponentModel.DataAnnotations;
using Doan1.Entities;

namespace Doan1.Dto;

public class UpdateCategorymanagement
{
    [MaxLength(255)]public string CategorymanagementCode { get; set; }
    public int UserId { get; set; }
    public List<UpdateCategorymanagementLine> CategorymanagementsLine { get; set; } = [];

}

public abstract class UpdateCategorymanagementLine
{
    public int? Id { get; set; }
   [MaxLength(255)] public string ProductName { get; set; }
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
}
