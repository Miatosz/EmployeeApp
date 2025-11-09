using Rekrutacja.Models;
using Rekrutacja.Services;

namespace RekrutacjaTests;

public class UnitTest1
{
    private readonly EmployeeVacationService _service = new EmployeeVacationService();
    
    [Fact]
    public void employee_can_request_vacation()
    {
        var employee = new Employee { Id = 1, Name = "test emp"};
        var vacationPackage = new VacationPackage { GrantedDays = 26, Year = DateTime.Now.Year };
        var vacations = new List<Vacation>
        {
            new Vacation { Employee = employee, DateSince = new DateTime(DateTime.Now.Year, 1, 1), DateUntil = new DateTime(DateTime.Now.Year, 1, 5), }
        };
        
        var res = _service.IfEmployeeCanRequestVacation(employee, vacations, vacationPackage);

        Assert.True(res);
    }

    [Fact]
    public void employee_cant_request_vacation()
    {
        var employee = new Employee { Id = 1, Name = "test emp"};
        var vacationPackage = new VacationPackage { GrantedDays = 26, Year = DateTime.Now.Year };
        var vacations = new List<Vacation>
        {
            new Vacation { Employee = employee, DateSince = new DateTime(DateTime.Now.Year, 1, 1), DateUntil = new DateTime(DateTime.Now.Year, 2, 5) },
            new Vacation { Employee = employee, DateSince = new DateTime(DateTime.Now.Year, 3, 1), DateUntil = new DateTime(DateTime.Now.Year, 4, 10) },
        };
        
        var res = _service.IfEmployeeCanRequestVacation(employee, vacations, vacationPackage);

        Assert.False(res);
    }
    
    [Fact]
    public void Employee_WithUsedVacationDays_HasCorrectRemaining()
    {
        var employee = new Employee { Id = 1 };
        var package = new VacationPackage { GrantedDays = 26, Year = DateTime.Now.Year };
        var vacations = new List<Vacation>
        {
            new Vacation { Employee = employee, DateSince = new DateTime(DateTime.Now.Year, 1, 1), DateUntil = new DateTime(DateTime.Now.Year, 1, 5) },
            new Vacation { Employee = employee, DateSince = new DateTime(DateTime.Now.Year, 3, 1), DateUntil = new DateTime(DateTime.Now.Year, 3, 3) }
        };

        var daysLeft = _service.CountFreeDaysForEmployee(employee, vacations, package);
        Assert.Equal(26 - 8, daysLeft);
    }
    
    [Fact]
    public void Employee_CannotUsePackageFromDifferentYear()
    {
        var employee = new Employee { Id = 1 };
        var package = new VacationPackage { GrantedDays = 26, Year = DateTime.Now.Year + 1 };
        var vacations = new List<Vacation>();

        Assert.Throws<InvalidOperationException>(() =>
            _service.CountFreeDaysForEmployee(employee, vacations, package)
        );
    }
    
    
}