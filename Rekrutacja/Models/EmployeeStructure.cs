using System.ComponentModel.DataAnnotations;

namespace Rekrutacja.Models;

public class EmployeeStructure
{
    [Required]
    public int EmployeeId { get; set; }
    
    [Required]
    public int SuperiorId { get; set; }
    
    public int Level { get; set; }
}