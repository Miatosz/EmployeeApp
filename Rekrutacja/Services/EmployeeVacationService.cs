using Rekrutacja.Models;
using Rekrutacja.Services.Interfaces;

namespace Rekrutacja.Services;

public class EmployeeVacationService : IEmployeeVacationService
{
    
    public int CountFreeDaysForEmployee(Employee employee, List<Vacation>? vacations, VacationPackage vacationPackage)
    {
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));
        if (vacationPackage == null)
            throw new ArgumentNullException(nameof(vacationPackage));
        if (vacations == null)
            vacations = new List<Vacation>();
        
        var currentYear = DateTime.Now.Year;
        
        if (vacationPackage.Year != currentYear)
            throw new InvalidOperationException($"Vacation package is for year: {vacationPackage.Year}, but current year is: {currentYear}.");
        
        var pastVacations = CalculatePastVacations(vacations, employee);

        var usedVacationDays = pastVacations.Sum(CalculateVacationDays); 
        
        var vacationDaysLeft = vacationPackage.GrantedDays - usedVacationDays;
        
        return vacationDaysLeft > 0 ? vacationDaysLeft : 0;
    }

    
    public bool IfEmployeeCanRequestVacation(Employee employee, List<Vacation> vacations, VacationPackage vacationPackage) 
        => CountFreeDaysForEmployee(employee, vacations, vacationPackage) > 0;


    private static List<Vacation> CalculatePastVacations(List<Vacation> vacations, Employee employee)
    {
        return vacations.Where(x =>
            (x.EmployeeId == employee.Id || x.Employee?.Id == employee.Id) &&
            x.DateUntil.Year == DateTime.Now.Year &&
            x.DateUntil < DateTime.Now
        ).ToList();
    }
    
    
    private static int CalculateVacationDays(Vacation vacation)
    {
        if (vacation.IsPartialVacation == 1)
            return (int)Math.Ceiling(vacation.NumberOfHours / 8.0);

        return (vacation.DateUntil - vacation.DateSince).Days + 1;
    }
}