public class Product
{
    public int Id { get; }
    private string _name;
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre no puede estar vacío");
            _name = value.Trim();
        }
    }

    private decimal _price;
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0) throw new ArgumentException("El precio no puede ser negativo");
            _price = value;
        }
    }

    private int _stock;
    public int Stock
    {
        get => _stock;
        set
        {
            if (value < 0) throw new ArgumentException("El stock no puede ser negativo");
            _stock = value;
        }
    }

    public Product(int id, string name, decimal price, int stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public Product(int id, string name, int stock) : this(id, name, 0, stock) { }

    public override string ToString() => $"[{Id}] {Name} - ${Price:N0} (Stock: {Stock})";
}
