namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            calculator.PrintWelcome();
            int Sum = calculator.Add(10, 20);
            Console.WriteLine(Sum);

            int multi=calculator.Multiply(20);
            Console.WriteLine(multi);

            Console.ReadLine();

        }
    }
}
