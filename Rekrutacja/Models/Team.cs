using System.ComponentModel.DataAnnotations;

namespace Rekrutacja.Models;

public class Team
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public String Name { get; set; }
}