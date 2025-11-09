using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rekrutacja.Models;

public class Vacation
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public DateTime DateSince { get; set; }
    
    [Required]
    public DateTime DateUntil { get; set; }
    
    [Range(0,8)]
    public int NumberOfHours { get; set; }
    
    [Range(0,1)]
    public int IsPartialVacation { get; set; }
    
    [Required]
    public int EmployeeId { get; set; }
    
    [ForeignKey(nameof(EmployeeId))]
    public Employee Employee { get; set; }
}