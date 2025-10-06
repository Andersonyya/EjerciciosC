public class Employee
{
    private string _document;
    public int Id { get; }
    public string FullName { get; set; } = "";
    public decimal BaseSalary { get; private set; }

    public string Document
    {
        get => _document;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Documento requerido");
            _document = value.Trim();
        }
    }

    public Employee(int id, string fullName, decimal baseSalary, string document)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        Id = id;
        FullName = fullName;
        SetBaseSalary(baseSalary);
        Document = document;
    }

    public void SetBaseSalary(decimal amount)
    {
        if (amount < 1_000_000m) throw new ArgumentException("Salario mínimo no válido");
        BaseSalary = amount;
    }
}

/* Ejercicio 1
    Crea Product con: Id (solo lectura), Name (valida no vacío), Price (>= 0), Stock (>= 0).
    Agrega dos constructores: uno completo y otro con precio 0 por defecto.
    Crea 2 instancias en Main y muéstralas por consola.
    Criterio pedagógico: observa si validan datos en propiedades (no en la UI), y si los mensajes de error son claros.
 */
