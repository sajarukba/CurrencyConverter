namespace CurrencyConverter.Models
{
    public class RateRow
    {
        public string Code { get; private set; }
        public string Name { get; private set; }
        public decimal Rate { get; private set; }

        public RateRow(string code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }
    }
}
