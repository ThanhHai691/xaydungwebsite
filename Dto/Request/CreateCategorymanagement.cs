using System.ComponentModel.DataAnnotations;
using Doan1.Entities;

namespace Doan1.Dto
{
    public class CreateCategorymanagement
    {
        [MaxLength(255)] public string CategorymanagementCode { get; set; } = string.Empty;
        public int UserId { get; set; }
        public List<CreateCategorymanagementLine> CategorymanagementLines { get; set; }
    }

   

    public class CreateCategorymanagementLine
    {
       [MaxLength(255)] public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
       
    }
}

