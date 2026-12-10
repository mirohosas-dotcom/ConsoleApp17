using System;
namespace ConsoleApp17
{
    class USD
    {
        public double Amount { get; set; }
        public string Name { get; set; } = "USD";
        public double Rate { get; set; } = 1.0;

        public USD(double amount)
        {
            Amount = amount;
        }

        public static implicit operator EUR(USD usd)
        {
            return new EUR(usd.Amount * 0.92);
        }

        public static explicit operator GBP(USD usd)
        {
            return new GBP(usd.Amount * 0.79);
        }

        public override string ToString()
        {
            return Amount.ToString("F2") + " " + Name;
        }
    }

    class EUR
    {
        public double Amount { get; set; }
        public string Name { get; set; } = "EUR";
        public double Rate { get; set; } = 0.92;

        public EUR(double amount)
        {
            Amount = amount;
        }

        public static implicit operator USD(EUR eur)
        {
            return new USD(eur.Amount / 0.92);
        }

        public override string ToString()
        {
            return Amount.ToString("F2") + " " + Name;
        }
    }

    class GBP
    {
        public double Amount { get; set; }
        public string Name { get; set; } = "GBP";
        public double Rate { get; set; } = 0.79;

        public GBP(double amount)
        {
            Amount = amount;
        }

        public override string ToString()
        {
            return Amount.ToString("F2") + " " + Name;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            USD dollars = new USD(100);

            EUR euros = dollars;

            GBP pounds = (GBP)dollars;

            Console.WriteLine("Долари: " + dollars);
            Console.WriteLine("Євро: " + euros);
            Console.WriteLine("Фунти: " + pounds);

            USD dollars2 = euros;

            Console.WriteLine("Євро в долари: " + dollars2);
        }
    }
}