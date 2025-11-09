using System.ComponentModel.DataAnnotations;

namespace Rekrutacja.Models;

public class VacationPackage
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public String Name { get; set; }
    
    [Range(0,26)]
    public int GrantedDays { get; set; }
    
    [Range(2000,2050)]
    public int Year { get; set; }
}