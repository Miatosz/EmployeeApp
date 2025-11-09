using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rekrutacja.Models;

public class Employee
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public String Name { get; set; }
    
    public int? SuperiorId { get; set; }
    
    [ForeignKey(nameof(SuperiorId))]
    public virtual Employee Superior { get; set; } 
}