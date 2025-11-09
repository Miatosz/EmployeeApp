using Microsoft.Extensions.DependencyInjection;
using Rekrutacja.Models;
using Rekrutacja.Services;
using Rekrutacja.Services.Interfaces;

var services = new ServiceCollection();

services.AddScoped<IEmployeeStructureService, EmployeeStructureService>();
services.AddScoped<IEmployeeVacationService, EmployeeVacationService>();

var serviceProvider = services.BuildServiceProvider();
var service = serviceProvider.GetRequiredService<IEmployeeStructureService>();


var employees = new List<Employee>
{
    new() { Id = 1, Name = "Jan Jankowski" },
    new() { Id = 2, Name = "Kamil Kamilowski", SuperiorId = 1 },
    new() { Id = 3, Name = "Andrzej Andrzejewski", SuperiorId = 2 },
    new() { Id = 4, Name = "Tomek Tomkowski" }
};

foreach (var e in employees)
    e.Superior = employees.FirstOrDefault(x => x.Id == e.SuperiorId);

var structure = service.FillEmployeesStructure(employees);

var row1 = service.GetSuperiorLevel(2, 1, structure);
var row2 = service.GetSuperiorLevel(4, 3, structure);
var row3 = service.GetSuperiorLevel(3, 1, structure);

Console.WriteLine($"row1 = {row1}");
Console.WriteLine($"row2 = {row2}");
Console.WriteLine($"row3 = {row3}");