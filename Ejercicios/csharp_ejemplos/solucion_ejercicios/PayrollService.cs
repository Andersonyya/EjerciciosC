public class FileOutput : IOutput
{
    private readonly string _path;
    public FileOutput(string path) => _path = path;

    public void WriteLine(string text)
    {
        using var w = new StreamWriter(_path, append: true);
        w.WriteLine(text);
    }
}

public class OvertimeCalculator : IPaymentCalculator
{
    public decimal Calc(IPayable e)
    {
        if (e is Hourly h)
        {
            var basePay = h.CalculatePayment();
            var overtime = h.Hours > 160 ? (h.Hours - 160) * h.Rate * 1.5m : 0;
            return basePay + overtime;
        }
        return e.CalculatePayment();
    }
}
