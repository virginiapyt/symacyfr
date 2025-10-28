namespace symacyfr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("badanie pierwszej metody suma cyfr");
            int n = 123456;
            int suma = Sumy.SumaCyfr(n);
            Console.WriteLine(suma);

        }
    }
}
