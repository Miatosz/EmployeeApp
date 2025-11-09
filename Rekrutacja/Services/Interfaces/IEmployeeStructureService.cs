using Rekrutacja.Models;

namespace Rekrutacja.Services.Interfaces;

public interface IEmployeeStructureService
{
    public List<EmployeeStructure> FillEmployeesStructure(List<Employee> employees);
    public int? GetSuperiorLevel(int employeeId, int superiorId, List<EmployeeStructure> employees);
}