using System.ComponentModel.DataAnnotations;
using Doan1.Repositories.Repository;

namespace Doan1.Entities;

public class UsersClaims : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
   [MaxLength(2000)] 
   public string? Type { get; set; }
   [MaxLength(2000)]
   public string? Payload { get; set; }
   [MaxLength(255)]
   public string? Token { get; set; }
   
   public DateTime Expires { get; set; }
    public bool IsUsed { get; set; }
}