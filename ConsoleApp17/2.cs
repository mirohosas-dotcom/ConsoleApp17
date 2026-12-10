using System;
namespace ConsoleApp17
{
    class Fraction
    {
        private int numerator;
        private int denominator;

        public int Numerator
        {
            get { return numerator; }
            set { numerator = value; }
        }

        public int Denominator
        {
            get { return denominator; }
            set
            {
                if (value == 0)
                    throw new ArgumentException("Знаменник не може бути нулем!");

                denominator = value;
            }
        }

        public Fraction(int n, int d)
        {
            Numerator = n;
            Denominator = d;
        }

        public void Reduce()
        {
            int a = Math.Abs(Numerator);
            int b = Math.Abs(Denominator);

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            Numerator /= a;
            Denominator /= a;

            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            Fraction result = new Fraction(
                a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                a.Denominator * b.Denominator);

            result.Reduce();
            return result;
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            Fraction result = new Fraction(
                a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                a.Denominator * b.Denominator);

            result.Reduce();
            return result;
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            Fraction result = new Fraction(
                a.Numerator * b.Numerator,
                a.Denominator * b.Denominator);

            result.Reduce();
            return result;
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException();

            Fraction result = new Fraction(
                a.Numerator * b.Denominator,
                a.Denominator * b.Numerator);

            result.Reduce();
            return result;
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (a is null || b is null)
                return false;

            return a.Numerator * b.Denominator ==
                   b.Numerator * a.Denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        public override string ToString()
        {
            return Numerator + "/" + Denominator;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Fraction f1 = new Fraction(1, 2);
            Fraction f2 = new Fraction(1, 3);

            Console.WriteLine("Перший дріб: " + f1);
            Console.WriteLine("Другий дріб: " + f2);

            Console.WriteLine("Додавання: " + (f1 + f2));
            Console.WriteLine("Віднімання: " + (f1 - f2));
            Console.WriteLine("Множення: " + (f1 * f2));
            Console.WriteLine("Ділення: " + (f1 / f2));

            Console.WriteLine("Рівні: " + (f1 == f2));
            Console.WriteLine("Не рівні: " + (f1 != f2));

            Fraction f3 = new Fraction(2, 4);
            f3.Reduce();

            Console.WriteLine("Скорочений дріб: " + f3);
        }
    }
}using System;

namespace ConsoleApp17
{
    class Fraction
    {
        private int numerator;
        private int denominator;

        public int Numerator
        {
            get { return numerator; }
            set { numerator = value; }
        }

        public int Denominator
        {
            get { return denominator; }
            set
            {
                if (value == 0)
                    throw new ArgumentException("Знаменник не може бути нулем!");

                denominator = value;
            }
        }

        public Fraction(int n, int d)
        {
            Numerator = n;
            Denominator = d;
        }

        public void Reduce()
        {
            int a = Math.Abs(Numerator);
            int b = Math.Abs(Denominator);

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            Numerator /= a;
            Denominator /= a;

            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            Fraction result = new Fraction(
                a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                a.Denominator * b.Denominator);

            result.Reduce();
            return result;
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            Fraction result = new Fraction(
                a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                a.Denominator * b.Denominator);

            result.Reduce();
            return result;
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            Fraction result = new Fraction(
                a.Numerator * b.Numerator,
                a.Denominator * b.Denominator);

            result.Reduce();
            return result;
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException();

            Fraction result = new Fraction(
                a.Numerator * b.Denominator,
                a.Denominator * b.Numerator);

            result.Reduce();
            return result;
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (a is null || b is null)
                return false;

            return a.Numerator * b.Denominator ==
                   b.Numerator * a.Denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        public override string ToString()
        {
            return Numerator + "/" + Denominator;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Fraction f1 = new Fraction(1, 2);
            Fraction f2 = new Fraction(1, 3);

            Console.WriteLine("Перший дріб: " + f1);
            Console.WriteLine("Другий дріб: " + f2);

            Console.WriteLine("Додавання: " + (f1 + f2));
            Console.WriteLine("Віднімання: " + (f1 - f2));
            Console.WriteLine("Множення: " + (f1 * f2));
            Console.WriteLine("Ділення: " + (f1 / f2));

            Console.WriteLine("Рівні: " + (f1 == f2));
            Console.WriteLine("Не рівні: " + (f1 != f2));

            Fraction f3 = new Fraction(2, 4);
            f3.Reduce();

            Console.WriteLine("Скорочений дріб: " + f3);
        }
    }
}