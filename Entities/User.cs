using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Doan1.Repositories.Repository;

namespace Doan1.Entities;

public partial class User : IEntity
{
    public int Id { get; set; }
   [MaxLength(255)] public string FullName {get;set;} = String.Empty;
   [MaxLength(255)] public string Email { get; set; } =  String.Empty;
   [MaxLength(255)] public string Username { get; set; } =  String.Empty;
   [MaxLength(255)] public string Phone { get; set; } = "";
   [MaxLength(255)] public string Address { get; set; } = "";
    
   [JsonIgnore][MaxLength(255)] public string Password { get; set; } = string.Empty;
    public int Age { get; set; }
    
    
}