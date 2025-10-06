using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Ejercicio 1 ===");
        var p1 = new Product(1, "Teclado", 120_000m, 10);
        var p2 = new Product(2, "Mouse", 5);
        Console.WriteLine(p1);
        Console.WriteLine(p2);

        Console.WriteLine("\n=== Ejercicio 2 ===");
        var person = new Person("Pedro");
        var emp = new EmployeeFullTime("María", 3_000_000m);
        var manager = new Manager("Laura", 5_000_000m, 8);
        var contractor = new Contractor("José", 80_000m);
        Console.WriteLine(person.Describe());
        Console.WriteLine(emp.Describe());
        Console.WriteLine(manager.Describe());
        Console.WriteLine(contractor.Describe());

        Console.WriteLine("\n=== Ejercicio 3 ===");
        var reports = new List<IReportable>
        {
            new FullTime("Ana", 4_200_000m),
            new Hourly("Luis", 60_000m, 80)
        };
        foreach (var r in reports)
            Console.WriteLine(r.BuildReport());

        Console.WriteLine("\n=== Ejercicio 4 ===");
        var items = new List<IPayable>
        {
            new FullTime("Ana", 4_000_000m),
            new Hourly("Luis", 50_000m, 170)
        };

        var service = new PayrollService(new OvertimeCalculator(), new FileOutput("pagos.txt"));
        service.Run(items);
        Console.WriteLine("Pagos exportados a pagos.txt");
    }
}
