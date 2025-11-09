using Rekrutacja.Models;
using Rekrutacja.Services.Interfaces;

namespace Rekrutacja.Services;

public class EmployeeStructureService : IEmployeeStructureService
{
    public List<EmployeeStructure> FillEmployeesStructure(List<Employee> employees)
    {
        if (employees == null)
            throw new ArgumentNullException(nameof(employees));
        if (!employees.Any())
            return new List<EmployeeStructure>();
        
        var list = employees.SelectMany(BuildHierarchy).ToList();
        
        return list;
    }

    public int? GetSuperiorLevel(int employeeId, int superiorId, List<EmployeeStructure> employees)
        => employees.FirstOrDefault(x => x.EmployeeId == employeeId && x.SuperiorId == superiorId)?.Level;

    private static IEnumerable<EmployeeStructure> BuildHierarchy(Employee employee)
    {
        var result = new List<EmployeeStructure>();
        var superior = employee.Superior;
        var level = 1;

        while (superior != null)
        {
            result.Add(new EmployeeStructure
            {
                EmployeeId = employee.Id,
                SuperiorId = superior.Id,
                Level = level
            });
            superior = superior.Superior;
            level++;
        }
        return result;
    }
    
}