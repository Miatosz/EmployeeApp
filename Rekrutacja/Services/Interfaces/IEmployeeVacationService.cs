using Rekrutacja.Models;

namespace Rekrutacja.Services.Interfaces;

public interface IEmployeeVacationService
{
    public int CountFreeDaysForEmployee(Employee employee, List<Vacation> vacations, VacationPackage vacationPackage);

    public bool IfEmployeeCanRequestVacation(Employee employee, List<Vacation> vacations,
        VacationPackage vacationPackage);
}