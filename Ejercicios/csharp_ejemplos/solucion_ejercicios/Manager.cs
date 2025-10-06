public class Manager : EmployeeFullTime
{
    public int TeamSize { get; }

    public Manager(string name, decimal salary, int teamSize)
        : base(name, salary)
    {
        TeamSize = teamSize;
    }

    public override string Describe() =>
        $"Gerente: {FullName}, salario: {Salary:C0}, equipo: {TeamSize} personas";
}
